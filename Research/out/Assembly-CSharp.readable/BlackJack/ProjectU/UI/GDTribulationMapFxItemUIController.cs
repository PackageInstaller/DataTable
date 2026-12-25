using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapFxItemUIController : UIControllerBase
{
	private List<int> m_fxIdList = new List<int>();

	private int m_playingFxId;

	private bool m_playingShow;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	private event Action EventOnStateChangeEnd;

	public void InitItem(int p1)
	{
		m_fxIdList.Add(p1);
	}

	public void UpdateItem(bool p1, Action p2)
	{
		EventOnStateChangeEnd = p2;
		if (m_fxIdList.Count == 0)
		{
			return;
		}
		m_fxIdList.Sort();
		int p3 = m_fxIdList.get_Item(0);
		foreach (int fxId in m_fxIdList)
		{
			if (!GDTribulationMainUtil.IsFxConditionMatch(fxId, p2: false))
			{
				p3 = fxId;
				break;
			}
		}
		bool flag = GDTribulationMainUtil.HasMapFxChange(p3, p2: true);
		if (GDTribulationMainUtil.HasMapFxChange(p3, p2: false))
		{
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("Hide", p1, p3: false, OnStateEnd);
				return;
			}
			gameObject.SetActiveSafely(p2: false);
			OnStateEnd(p1: true);
		}
		else if (flag)
		{
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("ShowAni", p1, p3: false, OnStateEnd);
				return;
			}
			gameObject.SetActiveSafely(p2: true);
			OnStateEnd(p1: true);
		}
		else
		{
			gameObject.SetActiveSafely(p2: false);
			OnStateEnd(p1: true);
		}
	}

	public void SyncFinalStateByConfig(Action p1)
	{
		EventOnStateChangeEnd = p1;
		if (m_fxIdList.Count == 0)
		{
			OnStateEnd(p1: true);
			return;
		}
		if (!TryPrepareProcessAniStartState())
		{
			SetFinalState(GetShowFxId() > 0);
		}
		OnStateEnd(p1: true);
	}

	public void PlayStateByConfig(bool p1, Action p2)
	{
		EventOnStateChangeEnd = p2;
		if (m_fxIdList.Count == 0)
		{
			OnStateEnd(p1: true);
			return;
		}
		int showFxId = GetShowFxId();
		if (showFxId > 0)
		{
			if (NeedPlayProcessAni(showFxId, p2: true))
			{
				PlayProcessAni(showFxId, p2: true, p1);
				return;
			}
			SetFinalState(p1: true);
			OnStateEnd(p1: true);
			return;
		}
		int hideFxId = GetHideFxId();
		if (hideFxId > 0 && NeedPlayProcessAni(hideFxId, p2: false))
		{
			PlayProcessAni(hideFxId, p2: false, p1);
			return;
		}
		SetFinalState(p1: false);
		OnStateEnd(p1: true);
	}

	public void FinishProcessStateByConfig()
	{
		if (m_fxIdList.Count == 0)
		{
			return;
		}
		int showFxId = GetShowFxId();
		if (showFxId > 0)
		{
			SetFinalState(p1: true);
			if (NeedPlayProcessAni(showFxId, p2: true))
			{
				GDTribulationMainUtil.SetMapFxProcessAniPlayed(showFxId, p2: true);
			}
			return;
		}
		int hideFxId = GetHideFxId();
		if (hideFxId > 0)
		{
			SetFinalState(p1: false);
			if (NeedPlayProcessAni(hideFxId, p2: false))
			{
				GDTribulationMainUtil.SetMapFxProcessAniPlayed(hideFxId, p2: false);
			}
		}
		else
		{
			SetFinalState(p1: false);
		}
	}

	private int GetShowFxId()
	{
		m_fxIdList.Sort();
		foreach (int fxId in m_fxIdList)
		{
			if (IsFxShow(fxId))
			{
				return fxId;
			}
		}
		return 0;
	}

	private int GetHideFxId()
	{
		m_fxIdList.Sort();
		foreach (int fxId in m_fxIdList)
		{
			if (GDTribulationMainUtil.IsFxConditionMatch(fxId, p2: false))
			{
				return fxId;
			}
		}
		return 0;
	}

	private bool IsFxShow(int p1)
	{
		if (GDTribulationMainUtil.IsFxConditionMatch(p1, p2: true))
		{
			return !GDTribulationMainUtil.IsFxConditionMatch(p1, p2: false);
		}
		return false;
	}

	private bool TryPrepareProcessAniStartState()
	{
		int showFxId = GetShowFxId();
		if (showFxId > 0)
		{
			if (!NeedPrepareProcessAni(showFxId, p2: true))
			{
				return false;
			}
			SetProcessAniStartState(p1: true);
			return true;
		}
		int hideFxId = GetHideFxId();
		if (hideFxId <= 0 || !NeedPrepareProcessAni(hideFxId, p2: false))
		{
			return false;
		}
		SetProcessAniStartState(p1: false);
		return true;
	}

	private bool NeedPlayProcessAni(int p1, bool p2)
	{
		if (p1 > 0)
		{
			return !GDTribulationMainUtil.HasMapFxProcessAniPlayed(p1, p2);
		}
		return false;
	}

	private bool NeedPrepareProcessAni(int p1, bool p2)
	{
		string p3 = (p2 ? "ShowAni" : "HideAni");
		if (NeedPlayProcessAni(p1, p2))
		{
			return HasUIState(p3);
		}
		return false;
	}

	private void PlayProcessAni(int p1, bool p2, bool p3)
	{
		if (m_stateCtrl == null)
		{
			gameObject.SetActiveSafely(p2);
			GDTribulationMainUtil.SetMapFxProcessAniPlayed(p1, p2);
			OnStateEnd(p1: true);
			return;
		}
		string p4 = (p2 ? "ShowAni" : "HideAni");
		if (!HasUIState(p4))
		{
			SetFinalState(p2);
			GDTribulationMainUtil.SetMapFxProcessAniPlayed(p1, p2);
			OnStateEnd(p1: true);
		}
		else
		{
			SetProcessAniStartState(p2);
			m_playingFxId = p1;
			m_playingShow = p2;
			m_stateCtrl.SetToUIStateExtra(p4, p3, p3: false, OnProcessAniEnd);
		}
	}

	private void SetProcessAniStartState(bool p1)
	{
		SetState(p1 ? "Hide" : "Show", p2: true, p3: true, null);
	}

	private void OnProcessAniEnd(bool p1)
	{
		if (m_playingFxId > 0)
		{
			GDTribulationMainUtil.SetMapFxProcessAniPlayed(m_playingFxId, m_playingShow);
		}
		bool playingShow = m_playingShow;
		m_playingFxId = 0;
		m_playingShow = false;
		SetFinalState(playingShow);
		OnStateEnd(p1);
	}

	private void SetFinalState(bool p1)
	{
		if (m_stateCtrl != null)
		{
			SetState(p1 ? "Show" : "Hide", p2: true, p3: false, null);
		}
		else
		{
			gameObject.SetActiveSafely(p1);
		}
	}

	private void SetState(string p1, bool p2, bool p3, Action<bool> p4)
	{
		if (m_stateCtrl == null || !HasUIState(p1))
		{
			gameObject.SetActiveSafely(p1 != "Hide");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(p1, p2, p3, p4);
		}
	}

	private bool HasUIState(string p1)
	{
		if (m_stateCtrl != null)
		{
			return m_stateCtrl.GetUIStateDescByName(p1) != null;
		}
		return false;
	}

	private void OnStateEnd(bool p1)
	{
		if (EventOnStateChangeEnd != null)
		{
			EventOnStateChangeEnd();
		}
		EventOnStateChangeEnd = null;
	}
}
