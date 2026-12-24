using BepInEx;
using UnboundLib;
using UnboundLib.Cards;
using ExtraCardMod.Cards;
using HarmonyLib;
using CardChoiceSpawnUniqueCardPatch.CustomCategories;


namespace ExtraCardMod
{
    // These are the mods required for our mod to work
    [BepInDependency("com.willis.rounds.unbound", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("com.willis.rounds.modsplus", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pykess.rounds.plugins.moddingutils", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pykess.rounds.plugins.cardchoicespawnuniquecardpatch", BepInDependency.DependencyFlags.HardDependency)]
    // Declares our mod to Bepin
    [BepInPlugin(ModId, ModName, Version)]
    // The game our mod is associated with
    [BepInProcess("Rounds.exe")]
    public class ExtraCardMod : BaseUnityPlugin
    {
        private const string ModId = "com.kai.rounds.car";
        private const string ModName = "Extra Car Mod";
        public const string Version = "0.1.1"; // What version are we on (major.minor.patch)?
        public const string ModInitials = "car";


        public static ExtraCardMod instance { get; private set; }

        void Awake()
        {
            // Use this to call any harmony patch files your mod may have
            var harmony = new Harmony(ModId);
            harmony.PatchAll();
        }
        void Start()
        {
            UnityEngine.Debug.Log("hello i am a car");
            CustomCard.BuildCard<EvasiveManeuvers>();
            CustomCard.BuildCard<UltraInstinct>();
            CustomCard.BuildCard<Slug>();
            CustomCard.BuildCard<DefensiveSniping>();
            /*
            var harmony = new Harmony(ModId);
            harmony.PatchAll();
            */
            instance = this;
        }
    }
}
