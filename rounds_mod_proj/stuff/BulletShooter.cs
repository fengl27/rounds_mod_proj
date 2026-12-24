using ExtraCardMod.Cards;
using HarmonyLib;
using System.Runtime.CompilerServices;
using UnityEngine;

[HarmonyPatch(typeof(Block), "DoBlock")]
public class BulletShooter
{
    // For the "old-rounds-for-mods" branch:
    static void PostFix(Block __instance)
    {
        
        // Check if the damaged player has your ModsPlus CardEffect
        Player blockingPlayer = __instance.GetComponent<Player>();
        Block pBlock = damagedPlayer.data.block;
        WeaponHandler pGun = damagedPlayer.data.weaponHandler;
        if (pBlock.defensiveSniping && pGun.gun.gunAmmo.currentAmmo > 0)
        {
            ProjectileHit[] allBullets = GameObject.FindObjectsOfType<ProjectileHit>();
            var myBullets = allBullets
            .Where(b => Dot(b.GetComponent<MoveTransform>().velocity,blockingPlayer.GetComponent<MoveTransform>().transform.position- b.GetComponent<MoveTransform>().transform.position) > 0 )
            .ToList();
            int closestId = -1;
            var closestDist = 9999.9f;
            Vector3 closestOffsetVect = new Vector3(0.0f,0.0f,0.0f);
            for(int i = 0; i < myBullets.length; i++)
            {
                var d = (b.GetComponent<MoveTransform>().transform.position - blockingPlayer.GetComponent<MoveTransform>().transform.position).magnitude;
                if (d < closestDist)
                {
                    closestId = i;
                    closestDist = d;
                    closestOffsetVect = b.GetComponent<MoveTransform>().transform.position - blockingPlayer.GetComponent<MoveTransform>().transform.position;
                }
            }
            var x = closestOffsetVect.x;
            var speed = player.GetComponent<Holding>().holdable.GetComponent<Gun>().projectileSpeed;
            var k = (pGun.gun.gravity * 30 - myBullets[closestId].GetComponent<MoveTransform>().gravity) * closestOffsetVect.x * closestOffsetVect.x / 2 / (speed*speed);
            var angle = Mathf.Atan((x - Mathf.Sqrt(x * x - 4 * (closestOffsetVect.y * k + k * k))) / 2 / k);
            Vector3 direction = new Vector3(Mathf.cos(angle),Mathf.sin(angle),0); 
            pGun.gun.Attack(0f, true, 1f, 0.1f, true, direction);
        }
    }
}