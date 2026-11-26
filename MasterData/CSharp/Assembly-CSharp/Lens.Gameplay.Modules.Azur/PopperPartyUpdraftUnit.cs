using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyUpdraftUnit : PopperPartyBuffEffectUnit
{
	private ParamReader m_Reader = new ParamReader();

	protected override void RefreshState()
	{
	}

	protected override void OnWorldEntityCreate()
	{
		string text = TDGameTable.QueryString(ConstType.POPPERPARTY_UPDRAFT_RANGE, "1.0,2.0");
		m_Reader.SetStr(text);
		m_InteractRange = m_Reader.ReadFloat();
		m_InteractHeight = m_Reader.ReadFloat();
		SetState(show: true);
	}

	protected override void OnBuffRangeEnter(bool isEnter)
	{
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		if (isEnter)
		{
			ConfigObject element = SkillConfigManager.GetElement(AzurWorld.popperPartyMgr.TryGetElementIDByType(116));
			if (!(element == null))
			{
				IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
				element2.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
				element2.SetExecutor(m_EntityHandle, EntityManager.ControllingEntity);
				entity.Execute(element2);
			}
		}
		else
		{
			ConfigObject element3 = SkillConfigManager.GetElement(705283763);
			if (!(element3 == null))
			{
				IElement element4 = ElementRuntimeTypeMap.ParseToElement(element3);
				element4.Parse(element3, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
				element4.SetExecutor(m_EntityHandle, EntityManager.ControllingEntity);
				entity.Execute(element4);
			}
		}
	}
}
