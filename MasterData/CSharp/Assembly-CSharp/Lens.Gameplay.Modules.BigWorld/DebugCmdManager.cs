using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class DebugCmdManager : Singleton<DebugCmdManager>
{
	public static bool blockBattleUI;

	public static bool blockSystemUI;

	public static bool blockHeroEffect;

	public static bool blockKiboEffect;

	public static bool blockEnvironmentEffect;

	public static bool blockHeroSkillEffect;

	public static bool blockHeroElementEffect;

	public static bool blockHeroBulletEffect;

	public static bool blockMonsterSkillEffect;

	public static bool blockMonsterElementEffect;

	public static bool blockMonsterBulletEffect;

	public static bool blockPetSkillEffect;

	public static bool blockPetElementEffect;

	public static bool blockPetBulletEffect;

	public static bool blockCliffProtect;

	public static bool blockTimelineCutin;

	public static bool blockSkillTimelineBehavior;

	public static bool blockDamagePerformance;

	public static bool blockSkillSound;

	public static bool showAllUnlockedModules;

	public static bool blockBattleMovementLod;

	public static bool transferTargetPrint;

	public static void SetDaddyMode(bool everyOneIsDaddy)
	{
	}

	public static void SetIsInfiniteCooldown(bool isInfiniteCooldown)
	{
	}

	public static bool IsDaddy(int entityId)
	{
		return false;
	}

	public static void BecomeDaddy(int entityId)
	{
	}

	public static void RemoveFromDaddy(int entityId)
	{
	}

	public static void SetEntityCoolDownScaler(int id, MyFloat scaler)
	{
	}

	public static void Cmd(string cmd)
	{
	}
}
