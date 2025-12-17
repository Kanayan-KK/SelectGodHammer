using System;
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

            var owner = __instance.owner;

            // レベル計算 (TraitGodStatue._OnUse)
            var lv = ((owner.LV < 200) ? (owner.LV / 2) : (owner.LV % 50 * 2)) + 10;
            var group = (id == "earth") ? "metal" : "leather";

            // Tier計算 (MATERIAL.GetRandomMaterial)
            // Clamp(lv / 15, 0, 4) がベースとなり、さらに +rnd(2)-rnd(2) のランダム幅があります。
            var baseTier = Mathf.Clamp(Mathf.Clamp(lv / 15, 0, 4) + EClass.rnd(2) - EClass.rnd(2), 0, 4);

            // 候補素材のリストアップ
            var candidates = new List<SourceMaterial.Row>();
            if (SourceMaterial.tierMap.TryGetValue(group, out var tierList))
            {
                if (Plugin.EnableTierLimit != null && !Plugin.EnableTierLimit.Value)
                {
                    foreach (var list in tierList.tiers)
                    {
                        candidates.AddRange(list.list);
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

            // 重複排除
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
            var minTier = candidates.Min(c => c.tier);
            var maxTier = candidates.Max(c => c.tier);

            EClass.ui.AddLayer<LayerList>()
                .SetSize(400) // ティアとグループ表示するため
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
                    (SourceMaterial.Row m, ItemGeneral i) => { }
                ).SetHeader($"Select God Hammer (Tier: Lv.{minTier} - Lv.{maxTier})");

            return false; // 元の処理をスキップ
        }
    }
}