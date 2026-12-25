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

	private void OnClick(GameObject p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	public void PlayActiveState(string p1, Action p2)
	{
		if (!string.IsNullOrEmpty(p1) && null != m_activeStateCtrl)
		{
			UpdateSceneStableStateItem(p1: false, p2: false);
			m_activeStateCtrl.SetToUIStateExtra(p1, p2: false, p3: true, (bool flag) =>
			{
				m_activeStateCtrl.gameObject.SetActive(value: false);
				if (p2 != null)
				{
					p2();
				}
			});
		}
		else if (null != m_timelinePlayer)
		{
			PlayTimeLine(p2);
		}
		else if (p2 != null)
		{
			p2();
		}
	}

	public void PlayTimeLine(Action p1)
	{
		if (null != m_timelinePlayer)
		{
			StartCoroutine(WaitTimelinePlayEnd(p1));
		}
		else
		{
			p1?.Invoke();
		}
	}

	public void SetTimeLineVisible(bool p1)
	{
		if (!(null == m_timelinePlayer))
		{
			if (p1)
			{
				m_timelinePlayer.gameObject.SetActive(value: true);
			}
			else if (!(m_timelinePlayer.time < 0.2))
			{
				m_timelinePlayer.gameObject.SetActive(p1);
			}
		}
	}

	private IEnumerator WaitTimelinePlayEnd(Action p1)
	{
		m_timelinePlayer.time = 0.0;
		m_timelinePlayer.Play();
		double duration = m_timelinePlayer.duration;
		while (m_timelinePlayer.time < duration - 0.05)
		{
			yield return null;
		}
		m_timelinePlayer.Pause();
		p1?.Invoke();
	}

	public void UpdateSceneItem(GDTribulationSceneItemData p1)
	{
		Data = p1;
		UpdateSceneStableStateItem(p1.IsComplete, p1.IsUnlock);
	}

	public void UpdateSceneStableStateItem(bool p1, bool p2)
	{
		string p3;
		if (p1)
		{
			p3 = completeState;
		}
		else
		{
			p3 = (p2 ? unlockState : lockState);
		}
		if (null != m_stableStateCtrl)
		{
			m_stableStateCtrl.SetToUIStateExtra(p3);
		}
		float p4 = ((p2 && !IsBossTL) ? 1 : 0);
		PauseTimelineAtTime(p4);
	}

	public void PauseTimelineAtTime(float p1)
	{
		if (null != m_timelinePlayer)
		{
			double num = (double)p1 * m_timelinePlayer.duration - 0.019999999552965164;
			m_timelinePlayer.time = ((num < 0.0) ? 0.0 : num);
			m_timelinePlayer.Evaluate();
			m_timelinePlayer.Pause();
		}
	}
}
