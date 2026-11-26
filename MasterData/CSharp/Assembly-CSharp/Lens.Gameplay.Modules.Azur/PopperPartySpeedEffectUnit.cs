using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartySpeedEffectUnit : PopperPartyBuffEffectUnit
{
	private PlayableDirector m_ShowDirector;

	private PlayableDirector m_HideDirector;

	private ParamReader m_Reader = new ParamReader();

	protected override void RefreshState()
	{
		if (!(null == m_ShowDirector) && !(null == m_HideDirector))
		{
			m_ShowDirector.Stop();
			m_HideDirector.Stop();
			if (m_Show)
			{
				m_ShowDirector.Play();
			}
			else
			{
				m_HideDirector.Play();
			}
		}
	}

	protected override void OnBuffRangeEnter(bool isIn)
	{
		if (isIn)
		{
			OnMsgCb(0, null);
		}
	}

	private void OnMsgCb(int errorcode, object msgdata)
	{
		if (errorcode != 0)
		{
			MJLog.LogError("[PopperParty]CSProtoPopperPartyTakeBuff OnMsgCb Fail [{0}]", errorcode, ELogModule.PopperParty);
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		ConfigObject element = SkillConfigManager.GetElement(1999501201);
		if (!(element == null))
		{
			IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
			element2.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
			element2.SetExecutor(m_EntityHandle, EntityManager.ControllingEntity);
			entity.Execute(element2);
			SetState(show: false);
		}
	}

	protected override void OnWorldEntityCreate()
	{
		m_ShowDirector = m_Entity.GetTransform().Find("[Playable1]").GetComponent<PlayableDirector>();
		m_HideDirector = m_Entity.GetTransform().Find("[Playable2]").GetComponent<PlayableDirector>();
		string text = TDGameTable.QueryString(ConstType.POPPER_PARTY_SPEED_EFFECT_RANGE, "1.5,1.5");
		m_Reader.SetStr(text);
		m_InteractRange = m_Reader.ReadFloat();
		m_InteractHeight = m_Reader.ReadFloat();
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
		m_ShowDirector = null;
		m_HideDirector = null;
	}
}
