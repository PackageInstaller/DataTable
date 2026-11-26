using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyStunEffectUnit : PopperPartyBuffEffectUnit
{
	private Transform m_Root;

	private ParamReader m_Reader = new ParamReader();

	protected override void OnBuffRangeEnter(bool isIn)
	{
		if (isIn)
		{
			OnMsgCb(0, null);
		}
	}

	private void OnMsgCb(int errorcode, object msgdata)
	{
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		ConfigObject element = SkillConfigManager.GetElement(1999501201);
		if (!(element == null))
		{
			IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
			element2.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
			element2.SetExecutor(m_EntityHandle, EntityManager.ControllingEntity);
			entity.Execute(element2);
		}
	}

	protected override void RefreshState()
	{
		if (!(null == m_Root))
		{
			m_Root.gameObject.SetActive(m_Show);
		}
	}

	protected override void OnWorldEntityCreate()
	{
		m_Root = m_Entity.GetTransform().Find("[Effect]");
		string text = TDGameTable.QueryString(ConstType.POPPERPARTY_STUN_EFFECT_RANGE, "1.5,1.5");
		m_Reader.SetStr(text);
		m_InteractRange = m_Reader.ReadFloat();
		m_InteractHeight = m_Reader.ReadFloat();
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
		m_Root = null;
	}
}
