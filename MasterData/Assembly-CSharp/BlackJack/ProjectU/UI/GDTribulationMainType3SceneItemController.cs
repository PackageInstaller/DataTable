using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainType3SceneItemController : UIControllerBase
{
	public static string lockState = "lock";

	public static string unlockState = "unlock";

	public static string completeState = "complete";

	public static string boss_entry = "BOSS_entry";

	public static string boss_tl = "BOSSTL";

	public static string boss_1 = "BOSS_1";

	public Action<GDTribulationMainType3SceneItemController> EventOnClick;

	public Camera LayerCamera;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public PlayableDirector m_timelinePlayer;

	[AutoBind("./Collition", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_collition;

	[AutoBind("./FxDummy/ActiveStateCtrl", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_activeStateCtrl;

	[AutoBind("./FxDummy/StableStateCtrl", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stableStateCtrl;

	[AutoBind("./UITagRoot", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_heroTagRoot;

	[AutoBind("./HeroRoot", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_heroRoot;

	public bool IsBossEntry => ItemName == boss_entry;

	public bool IsBossTL => ItemName == boss_tl;

	public bool IsBoss1 => ItemName == boss_1;

	public string ItemName { get; private set; }

	public GDTribulationSceneItemData Data { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		ItemName = transform.name;
		if (null != m_collition)
		{
			EventTriggerListener.Get(m_collition.gameObject).onClick = OnClick;
		}
		PauseTimelineAtTime(0f);
	}

	private void OnClick(GameObject _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	public void PlayActiveState(string _1, Action _1)
	{
		if (!string.IsNullOrEmpty(_1) && null != m_activeStateCtrl)
		{
			UpdateSceneStableStateItem(false, false);
			m_activeStateCtrl.SetToUIStateExtra(_1, _1: false, _1: true, delegate
			{
				m_activeStateCtrl.gameObject.SetActive(value: false);
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (null != m_timelinePlayer)
		{
			PlayTimeLine(_1);
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	public void PlayTimeLine(Action _1)
	{
		if (null != m_timelinePlayer)
		{
			StartCoroutine(WaitTimelinePlayEnd(_1));
		}
		else
		{
			_1?.Invoke();
		}
	}

	public void SetTimeLineVisible(bool _1)
	{
		if (!(null == m_timelinePlayer))
		{
			if (_1)
			{
				m_timelinePlayer.gameObject.SetActive(value: true);
			}
			else if (!(m_timelinePlayer.time < 0.2))
			{
				m_timelinePlayer.gameObject.SetActive(_1);
			}
		}
	}

	private IEnumerator WaitTimelinePlayEnd(Action _1)
	{
		m_timelinePlayer.time = 0.0;
		m_timelinePlayer.Play();
		double duration = m_timelinePlayer.duration;
		while (m_timelinePlayer.time < duration - 0.05)
		{
			yield return null;
		}
		m_timelinePlayer.Pause();
		_1?.Invoke();
	}

	public void UpdateSceneItem(GDTribulationSceneItemData _1)
	{
		Data = _1;
		UpdateSceneStableStateItem(_1.IsComplete, _1.IsUnlock);
	}

	public void UpdateSceneStableStateItem(bool _1, bool _1)
	{
		string text;
		if (_1)
		{
			text = completeState;
		}
		else
		{
			text = (_1 ? unlockState : lockState);
		}
		if (null != m_stableStateCtrl)
		{
			m_stableStateCtrl.SetToUIStateExtra(text);
		}
		float num = ((_1 && !IsBossTL) ? 1 : 0);
		PauseTimelineAtTime(num);
	}

	public void PauseTimelineAtTime(float _1)
	{
		if (null != m_timelinePlayer)
		{
			double num = (double)_1 * m_timelinePlayer.duration - 0.019999999552965164;
			m_timelinePlayer.time = ((num < 0.0) ? 0.0 : num);
			m_timelinePlayer.Evaluate();
			m_timelinePlayer.Pause();
		}
	}
}
