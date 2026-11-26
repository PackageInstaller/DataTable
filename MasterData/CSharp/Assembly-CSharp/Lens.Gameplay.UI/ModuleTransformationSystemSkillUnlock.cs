using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class ModuleTransformationSystemSkillUnlock : BaseUIModulesUnlock
{
	public ModuleTransformationSystemSkillUnlock()
	{
		m_moduleName = "moduleTransformationSystemSkill";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		}
		else
		{
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		}
	}

	public override bool IsUnlock()
	{
		return false;
	}

	private void OnSetMainControl(EPlayerEvent id, VarList args)
	{
		EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
		if (playerMainControl != null && playerMainControl.entity != null)
		{
			isUnlocked = playerMainControl.entity.data.entityType == EEntityType.ControllableEntity;
		}
	}
}
