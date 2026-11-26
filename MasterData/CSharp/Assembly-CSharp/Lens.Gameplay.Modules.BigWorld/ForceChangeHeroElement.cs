using Azur.Core.MMap;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ForceChangeHeroElement : BaseElement
{
	private ConfigTForceChangeHeroElementParams m_forceChangeHeroElementParams;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void Execute()
	{
		if (!CameraManager.IsCurrentCamera(ECameraType.UltimateSkill))
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(m_forceChangeHeroElementParams.heroIndex, isForce: true, freezeEnterSkill: false, freezeExitSkill: false, ESwitchSource.Battle);
			base.Execute();
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTForceChangeHeroElementParams configTForceChangeHeroElementParams = param.ReadAs<ConfigTForceChangeHeroElementParams>();
		ParseBase(configTForceChangeHeroElementParams, source, verifyInfo);
		m_forceChangeHeroElementParams = configTForceChangeHeroElementParams;
		isLasting = false;
	}

	protected override void OnReset_Internal()
	{
	}
}
