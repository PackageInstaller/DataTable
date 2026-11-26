using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.KiboDuelArena;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class ArenaControlElement : BaseElement
{
	public ConfigTArenaControlElementParams m_ArenaControlConfig;

	private KiBoEntity m_KiboEntity => p_executor.GetEntity<KiBoEntity>();

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf)
	{
		ParseBase(m_ArenaControlConfig = param.ReadAs<ConfigTArenaControlElementParams>(), source, verifyInf);
		kiBoApplyType = 3;
		isLasting = true;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(m_ArenaControlConfig.Duration) / 1000.ToFloat();
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		((ArenaControlElement)element).totalTime = totalTime;
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void Execute()
	{
		base.Execute();
		if (Macro.IsKiboRingSimulator && m_ArenaControlConfig.ArenaControlType.HasFlag(TArenaControlElementParams.EArenaControlType.Recall))
		{
			m_KiboEntity.ForceBackToKiBoCard();
		}
		if (m_ArenaControlConfig.ArenaControlType.HasFlag(TArenaControlElementParams.EArenaControlType.NoRecall))
		{
			m_KiboEntity.data.kiBoCardProperty.DisableBackCard(disable: true, uniqueId);
			AzurWorld.KiboDuelArenaMgr.Dispatch(EKiboDuelArenaEvent.KiBoDisableBackCard, VarList.Get() < m_KiboEntity.data.source_pet_guid < m_KiboEntity.data.kiBoCardProperty.canBackCard < value: true < endTime);
		}
		if (m_ArenaControlConfig.ArenaControlType.HasFlag(TArenaControlElementParams.EArenaControlType.NoSummon))
		{
			m_KiboEntity.data.kiBoCardProperty.DisableEnterBattle(disable: true, uniqueId);
			AzurWorld.KiboDuelArenaMgr.Dispatch(EKiboDuelArenaEvent.KiBoDisableEnterBattle, VarList.Get() < m_KiboEntity.data.source_pet_guid < m_KiboEntity.data.kiBoCardProperty.canEnterBattle < value: true < endTime);
		}
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		if (m_ArenaControlConfig.ArenaControlType.HasFlag(TArenaControlElementParams.EArenaControlType.NoRecall))
		{
			m_KiboEntity.data.kiBoCardProperty.DisableBackCard(disable: true, uniqueId);
			AzurWorld.KiboDuelArenaMgr.Dispatch(EKiboDuelArenaEvent.KiBoDisableBackCard, VarList.Get() < m_KiboEntity.data.source_pet_guid < m_KiboEntity.data.kiBoCardProperty.canBackCard < value: true < endTime);
		}
		if (m_ArenaControlConfig.ArenaControlType.HasFlag(TArenaControlElementParams.EArenaControlType.NoSummon))
		{
			m_KiboEntity.data.kiBoCardProperty.DisableEnterBattle(disable: true, uniqueId);
			AzurWorld.KiboDuelArenaMgr.Dispatch(EKiboDuelArenaEvent.KiBoDisableEnterBattle, VarList.Get() < m_KiboEntity.data.source_pet_guid < m_KiboEntity.data.kiBoCardProperty.canEnterBattle < value: true < endTime);
		}
	}

	public override void OnReset()
	{
		if (m_ArenaControlConfig.ArenaControlType.HasFlag(TArenaControlElementParams.EArenaControlType.NoRecall))
		{
			m_KiboEntity.data.kiBoCardProperty.DisableBackCard(disable: false, uniqueId);
			AzurWorld.KiboDuelArenaMgr.Dispatch(EKiboDuelArenaEvent.KiBoDisableBackCard, VarList.Get() < m_KiboEntity.data.source_pet_guid < m_KiboEntity.data.kiBoCardProperty.canBackCard < value: false < endTime);
		}
		if (m_ArenaControlConfig.ArenaControlType.HasFlag(TArenaControlElementParams.EArenaControlType.NoSummon))
		{
			m_KiboEntity.data.kiBoCardProperty.DisableEnterBattle(disable: false, uniqueId);
			AzurWorld.KiboDuelArenaMgr.Dispatch(EKiboDuelArenaEvent.KiBoDisableEnterBattle, VarList.Get() < m_KiboEntity.data.source_pet_guid < m_KiboEntity.data.kiBoCardProperty.canEnterBattle < value: false < endTime);
		}
		base.OnReset();
	}
}
