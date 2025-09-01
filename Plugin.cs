using BepInEx;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;

namespace NoLeaves
{
    [BepInPlugin("RemoveLeaves.RaiseEvent200", "RemoveLeaves", "1.0.0")]
    public class HarmonyPatches : BaseUnityPlugin
    {
        private void Start()
        {
            var leavesName = LeavesName;
            foreach (var parentName in new[] { "Environment Objects/LocalObjects_Prefab/Forest", "RankedMain/Ranked_Layout/Ranked_Forest_prefab" })
            {
                var parent = GameObject.Find(parentName)?.transform;
                if (parent == null) continue;
                foreach (Transform child in parent)
                {
                    if (child.name.Contains(leavesName))
                    {
                        child.gameObject.SetActive(false);
                    }
                }
            }
        }


        private static string _leavesName;
        public static string LeavesName => _leavesName ??= GameObject.Find("Environment Objects/LocalObjects_Prefab/Forest")
            ?.GetComponentsInChildren<Transform>(true)
            .Where(t => t.name.StartsWith("UnityTempFile"))
            .GroupBy(t => t.name)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault()?.Key ?? "UnityTempFile";
    }
}
