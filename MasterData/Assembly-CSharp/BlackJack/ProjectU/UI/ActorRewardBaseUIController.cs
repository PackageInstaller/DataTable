using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ActorRewardBaseUIController : UIControllerBase
{
	public Action<ActorRewardBaseUIController> actionOnEnd;

	protected bool m_needPlay;

	protected virtual FillAmountController expCtrl => null;

	public bool needPlay
	{
		get
		{
			if (expCtrl != null && expCtrl.needPlay)
			{
				return m_needPlay;
			}
			return false;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (expCtrl != null)
		{
			expCtrl.funcOnGetMaxValue = GetLevelMaxExp;
			expCtrl.actionOnIdChanged = PlayLevelUp;
			expCtrl.actionOnEnd = OnEnd;
		}
	}

	public void SetInfo(BattleResultDataCollection.ActorResultInfo _1)
	{
		IStaticActor staticActor = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024qmD(_1.id);
		SetIconImage(_1.id);
		SetLevelText(_1.preLevel);
		int maxLevel = GetMaxLevel();
		if (expCtrl != null)
		{
			expCtrl.Ready(_1.preLevel, _1.preExp, staticActor._0024bFC(), staticActor._0024Dld(), maxLevel);
		}
		bool flag = _1.preLevel == maxLevel;
		m_needPlay = !flag;
		if (flag)
		{
			SetMaxValueState();
		}
		else
		{
			SetUIState("Normal");
		}
	}

	public void SetEmptyInfo()
	{
		SetUIState("None");
		m_needPlay = false;
	}

	public void Play()
	{
		if (m_needPlay && expCtrl != null)
		{
			expCtrl.Play(1f);
		}
		else
		{
			OnEnd();
		}
	}

	public void ImmediateEnd()
	{
		if (m_needPlay && expCtrl != null)
		{
			expCtrl.Play(1f);
			expCtrl.ImmediateEnd();
		}
		else
		{
			OnEnd();
		}
	}

	private void PlayLevelUp(bool _1)
	{
		if (_1)
		{
			SetUIState("LevelUp", () =>
			{
				SetMaxValueState();
				SetExpFillCtrlResume();
			});
		}
		else
		{
			SetUIState("LevelUp", SetExpFillCtrlResume);
		}
	}

	private void SetMaxValueState()
	{
		SetLevelText(GetMaxLevel());
		SetUIState("Top");
	}

	private int GetMaxLevel()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataCharacterLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterLevelInfo())
		{
			if (item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}

	private int GetLevelMaxExp(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_1)?.Exp ?? 0;
	}

	protected void SetExpFillCtrlResume()
	{
		if (expCtrl != null)
		{
			expCtrl.Resume();
		}
	}

	private void OnEnd()
	{
		if (actionOnEnd != null)
		{
			actionOnEnd(this);
		}
	}

	protected virtual void SetUIState(string _1, Action _1 = null)
	{
	}

	protected virtual void SetLevelText(int _1)
	{
	}

	protected virtual void SetIconImage(int _1)
	{
	}
}
