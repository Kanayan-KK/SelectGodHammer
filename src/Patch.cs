
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SelectGodHammer
{
    [HarmonyPatch]
    public class Patch
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(TraitGodStatue), nameof(TraitGodStatue._OnUse))]
        public static bool OnUse(TraitGodStatue __instance, Chara c)
        {
            var id = __instance.Religion.id;

            // Earth(オパートス)とElement(イツパルトル)のみ対象
            if (id != "earth" && id != "element")
                return true;

            // 元の挙動: 信仰ごとのセリフ再生
            __instance.Religion.Talk("shrine");

            // 神像の情報を取得
            var owner = __instance.owner;

            // レベル計算 (TraitGodStatue._OnUse)
            var lv = ((owner.LV < 200) ? (owner.LV / 2) : (owner.LV % 50 * 2)) + 10;

            // 対象グループの決定
            var targetGroups = new List<string>();
            if (Plugin.EnableGodLimit != null && !Plugin.EnableGodLimit.Value)
            {
                // EnableGodLimitがfalseの場合、すべての素材を候補とする
                targetGroups.Add("metal");
                targetGroups.Add("leather");
            }
            else
            {
                // EnableGodLimitがtrueの場合、神によって素材グループを分ける
                targetGroups.Add((id == "earth") ? "metal" : "leather");
            }

            // Tier計算 (MATERIAL.GetRandomMaterial)
            // ベースのTierを計算
            var baseTier = Mathf.Clamp(lv / 15, 0, 4);

            // 候補素材のリストアップ
            var candidates = new List<SourceMaterial.Row>();

            foreach (var group in targetGroups)
            {
                if (!SourceMaterial.tierMap.TryGetValue(group, out var tierList))
                    continue;

                if (Plugin.EnableTierLimit != null && !Plugin.EnableTierLimit.Value)
                {
                    // EnableTierLimitがfalseの場合、全ティアが対象
                    // ExcludeImpossibleTiersが真 (制限有効) の場合、Tier 5以上を除外
                    bool excludeImpossible = Plugin.ExcludeImpossibleTiers == null || Plugin.ExcludeImpossibleTiers.Value;

                    for (int i = 0; i < tierList.tiers.Length; i++)
                    {
                        if (!excludeImpossible || i < 5)
                        {
                            candidates.AddRange(tierList.tiers[i].list);
                        }
                    }
                }
                else
                {
                    // ランダムで選ばれる可能性のあるTier範囲(-1, 0, +1)を全て候補とする
                    var possibleTiers = new HashSet<int>
                    {
                        Mathf.Clamp(baseTier - 1, 0, 4),
                        Mathf.Clamp(baseTier, 0, 4),
                        Mathf.Clamp(baseTier + 1, 0, 4)
                    };

                    foreach (var t in possibleTiers)
                    {
                        if (t >= 0 && t < tierList.tiers.Length)
                        {
                            candidates.AddRange(tierList.tiers[t].list);
                        }
                    }
                }
            }

            // 重複排除とリスト化
            candidates = candidates.Distinct().ToList();

            // ソート (Tier順 -> 名前順)
            candidates.Sort((a, b) =>
            {
                if (a.tier != b.tier)
                    return a.tier.CompareTo(b.tier);

                var na = a.name ?? "";
                var nb = b.name ?? "";
                return string.CompareOrdinal(na, nb);
            });

            if (candidates.Count == 0)
                return true;

            // 選択UIの表示
            var minTier = candidates.Min(row => row.tier);
            var maxTier = candidates.Max(row => row.tier);
            EClass.ui.AddLayer<LayerList>()
                .SetSize(500) // ティアとグループ表示するため
                .SetList2(
                    candidates,
                    (row) => $"{row.GetName()} (Tier: Lv.{row.tier})",
                    (row, _) =>
                    {
                        // 選択時の処理: ハンマー生成
                        var thing = ThingGen.Create("mathammer");
                        thing.ChangeMaterial(row);
                        thing.noSell = true;
                        EClass.pc.Pick(thing);
                    },
                    (_, _) => { }
                ).SetHeader($"Select God Hammer (Group: {string.Join(",", targetGroups)} Tier: Lv.{minTier} - Lv.{maxTier})");

            // 元の処理をスキップ
            return false;
        }
    }
}