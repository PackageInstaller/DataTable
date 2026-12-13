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

	public void InitItem(int _1)
	{
		m_fxIdList.Add(_1);
	}

	public void UpdateItem(bool _1, Action _1)
	{
		EventOnStateChangeEnd = _1;
		if (m_fxIdList.Count == 0)
		{
			return;
		}
		m_fxIdList.Sort();
		int num = m_fxIdList.get_Item(0);
		foreach (int fxId in m_fxIdList)
		{
			if (!GDTribulationMainUtil.IsFxConditionMatch(fxId, _1: false))
			{
				num = fxId;
				break;
			}
		}
		bool flag = GDTribulationMainUtil.HasMapFxChange(num, _1: true);
		if (GDTribulationMainUtil.HasMapFxChange(num, _1: false))
		{
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("Hide", _1, _1: false, OnStateEnd);
				return;
			}
			gameObject.SetActiveSafely(_1: false);
			OnStateEnd(_1: true);
		}
		else if (flag)
		{
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("ShowAni", _1, _1: false, OnStateEnd);
				return;
			}
			gameObject.SetActiveSafely(_1: true);
			OnStateEnd(_1: true);
		}
		else
		{
			gameObject.SetActiveSafely(_1: false);
			OnStateEnd(_1: true);
		}
	}

	public void SyncFinalStateByConfig(Action _1)
	{
		EventOnStateChangeEnd = _1;
		if (m_fxIdList.Count == 0)
		{
			OnStateEnd(_1: true);
			return;
		}
		if (!TryPrepareProcessAniStartState())
		{
			SetFinalState(GetShowFxId() > 0);
		}
		OnStateEnd(_1: true);
	}

	public void PlayStateByConfig(bool _1, Action _1)
	{
		EventOnStateChangeEnd = _1;
		if (m_fxIdList.Count == 0)
		{
			OnStateEnd(_1: true);
			return;
		}
		int showFxId = GetShowFxId();
		if (showFxId > 0)
		{
			if (NeedPlayProcessAni(showFxId, _1: true))
			{
				PlayProcessAni(showFxId, _1: true, _1);
				return;
			}
			SetFinalState(_1: true);
			OnStateEnd(_1: true);
			return;
		}
		int hideFxId = GetHideFxId();
		if (hideFxId > 0 && NeedPlayProcessAni(hideFxId, _1: false))
		{
			PlayProcessAni(hideFxId, _1: false, _1);
			return;
		}
		SetFinalState(_1: false);
		OnStateEnd(_1: true);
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
			SetFinalState(_1: true);
			if (NeedPlayProcessAni(showFxId, _1: true))
			{
				GDTribulationMainUtil.SetMapFxProcessAniPlayed(showFxId, _1: true);
			}
			return;
		}
		int hideFxId = GetHideFxId();
		if (hideFxId > 0)
		{
			SetFinalState(_1: false);
			if (NeedPlayProcessAni(hideFxId, _1: false))
			{
				GDTribulationMainUtil.SetMapFxProcessAniPlayed(hideFxId, _1: false);
			}
		}
		else
		{
			SetFinalState(_1: false);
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
			if (GDTribulationMainUtil.IsFxConditionMatch(fxId, _1: false))
			{
				return fxId;
			}
		}
		return 0;
	}

	private bool IsFxShow(int _1)
	{
		if (GDTribulationMainUtil.IsFxConditionMatch(_1, _1: true))
		{
			return !GDTribulationMainUtil.IsFxConditionMatch(_1, _1: false);
		}
		return false;
	}

	private bool TryPrepareProcessAniStartState()
	{
		int showFxId = GetShowFxId();
		if (showFxId > 0)
		{
			if (!NeedPrepareProcessAni(showFxId, _1: true))
			{
				return false;
			}
			SetProcessAniStartState(_1: true);
			return true;
		}
		int hideFxId = GetHideFxId();
		if (hideFxId <= 0 || !NeedPrepareProcessAni(hideFxId, _1: false))
		{
			return false;
		}
		SetProcessAniStartState(_1: false);
		return true;
	}

	private bool NeedPlayProcessAni(int _1, bool _1)
	{
		if (_1 > 0)
		{
			return !GDTribulationMainUtil.HasMapFxProcessAniPlayed(_1, _1);
		}
		return false;
	}

	private bool NeedPrepareProcessAni(int _1, bool _1)
	{
		string text = (_1 ? "ShowAni" : "HideAni");
		if (NeedPlayProcessAni(_1, _1))
		{
			return HasUIState(text);
		}
		return false;
	}

	private void PlayProcessAni(int _1, bool _1, bool _1)
	{
		if (m_stateCtrl == null)
		{
			gameObject.SetActiveSafely(_1);
			GDTribulationMainUtil.SetMapFxProcessAniPlayed(_1, _1);
			OnStateEnd(_1: true);
			return;
		}
		string text = (_1 ? "ShowAni" : "HideAni");
		if (!HasUIState(text))
		{
			SetFinalState(_1);
			GDTribulationMainUtil.SetMapFxProcessAniPlayed(_1, _1);
			OnStateEnd(_1: true);
		}
		else
		{
			SetProcessAniStartState(_1);
			m_playingFxId = _1;
			m_playingShow = _1;
			m_stateCtrl.SetToUIStateExtra(text, _1, _1: false, OnProcessAniEnd);
		}
	}

	private void SetProcessAniStartState(bool _1)
	{
		SetState(_1 ? "Hide" : "Show", _1: true, _1: true, null);
	}

	private void OnProcessAniEnd(bool _1)
	{
		if (m_playingFxId > 0)
		{
			GDTribulationMainUtil.SetMapFxProcessAniPlayed(m_playingFxId, m_playingShow);
		}
		bool playingShow = m_playingShow;
		m_playingFxId = 0;
		m_playingShow = false;
		SetFinalState(playingShow);
		OnStateEnd(_1);
	}

	private void SetFinalState(bool _1)
	{
		if (m_stateCtrl != null)
		{
			SetState(_1 ? "Show" : "Hide", _1: true, _1: false, null);
		}
		else
		{
			gameObject.SetActiveSafely(_1);
		}
	}

	private void SetState(string _1, bool _1, bool _1, Action<bool> _1)
	{
		if (m_stateCtrl == null || !HasUIState(_1))
		{
			gameObject.SetActiveSafely(_1 != "Hide");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(_1, _1, _1, _1);
		}
	}

	private bool HasUIState(string _1)
	{
		if (m_stateCtrl != null)
		{
			return m_stateCtrl.GetUIStateDescByName(_1) != null;
		}
		return false;
	}

	private void OnStateEnd(bool _1)
	{
		if (EventOnStateChangeEnd != null)
		{
			EventOnStateChangeEnd();
		}
		EventOnStateChangeEnd = null;
	}
}
