using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.World;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillInputUtil
{
	public static bool CheckCanAttack(Lens.Gameplay.World.ESkillType skillType)
	{
		if (AzurWorld.mountMgr.IsRidingAnyMount() && !MountUtil.IsMountHasSkill((int)skillType))
		{
			return false;
		}
		if (!AzurWorld.mountMgr.CheckMountCanSkill())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_mount_unable_castskill"));
			return false;
		}
		if (CheckSkillInAirShip(skillType))
		{
			return false;
		}
		return true;
	}

	public static bool CheckSkillInAirShip(Lens.Gameplay.World.ESkillType skillType)
	{
		bool result = false;
		ForbidTagManager.EForbidType type = ForbidTagManager.EForbidType.AirShip;
		ForbidTagManager instance = Singleton<ForbidTagManager>.GetInstance();
		switch (skillType)
		{
		case Lens.Gameplay.World.ESkillType.Skill1:
			result = instance.CheckForbidden(type, ForbidTagManager.EForbidTagType.KeyCodeQ);
			break;
		case Lens.Gameplay.World.ESkillType.Skill2:
			result = instance.CheckForbidden(type, ForbidTagManager.EForbidTagType.KeyCodeE);
			break;
		case Lens.Gameplay.World.ESkillType.UltraSkill:
			result = instance.CheckForbidden(type, ForbidTagManager.EForbidTagType.KeyCodeR);
			break;
		}
		return result;
	}
}
