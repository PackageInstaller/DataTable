using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class FlopGameGridItemUIBaseController : UIControllerBase
{
	public Action<TearlessGateGridInfo> EventOnClick;

	public bool m_isShowOpenAni;

	public TearlessGateGridState m_gateState;

	public bool m_canReveal;

	private Transform m_effTransform;

	public TearlessGateGridInfo m_gridInfo;

	public ConfigDataTearlessGateEventInfo m_gateEventInfoConf;

	public ConfigDataTearlessGateBattleEventInfo m_confBattleEvent;

	public int m_groundId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public TearlessGateMonsterType MonsterType
	{
		get
		{
			if (m_confBattleEvent == null)
			{
				return TearlessGateMonsterType.TearlessGateMonsterType_Invalid;
			}
			return m_confBattleEvent.MonsterType;
		}
	}

	public void ShowView(TearlessGateGridInfo _1)
	{
		m_gridInfo = _1;
		m_gateEventInfoConf = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(m_gridInfo.EventId);
		if (m_gridInfo is TearlessGateBattleGridInfo)
		{
			m_confBattleEvent = (m_gridInfo as TearlessGateBattleGridInfo)._0024aMb();
		}
		m_gateState = m_gridInfo.GridState;
		ShowInternal();
	}

	public virtual void ShowOpenAni(Action _1 = null)
	{
		m_isShowOpenAni = true;
		m_panelState.SetToUIStateExtra("OpenAni", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public virtual void ShowGridChooseSel(bool _1, bool _1)
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	public void OnPlayEfx(int _1)
	{
		if (_1 != 0)
		{
			m_effTransform = Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
			{
				EfxId = _1,
				Offset = gameObject.transform.position,
				AutoRelease = true
			});
		}
	}

	protected virtual void OnClickCb()
	{
		if (m_gridInfo.GridType == TearlessGateGridType.Destination)
		{
			if (EventOnClick != null)
			{
				EventOnClick(m_gridInfo);
			}
		}
		else if ((m_gateState != TearlessGateGridState.Init || m_canReveal) && EventOnClick != null)
		{
			EventOnClick(m_gridInfo);
		}
	}

	protected virtual void ShowInternal()
	{
	}
}
