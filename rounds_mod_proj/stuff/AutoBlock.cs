using ExtraCardMod.Cards;
using HarmonyLib;
using System.Runtime.CompilerServices;
using UnityEngine;

[HarmonyPatch(typeof(HealthHandler), nameof(HealthHandler.DoDamage))]
public class AutoBlock
{
    // For the "old-rounds-for-mods" branch:
    static void Prefix(HealthHandler __instance, ref Vector2 damage, Vector2 position, Color blinkColor, GameObject damagingWeapon, Player damagingPlayer, bool healthRemoval, bool lethal, bool ignoreBlock)
    {
        
        // Check if the damaged player has your ModsPlus CardEffect
        Player damagedPlayer = __instance.GetComponentInParent<Player>();
        Block pBlock = damagedPlayer.data.block;
        if (pBlock.autoBlock && damagedPlayer.data.health < damage.magnitude && !pBlock.IsOnCD())
        {
            pBlock.TryBlock();
            damage = Vector2.zero;
        }
    }
}