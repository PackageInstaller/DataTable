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

	public void SetInfo(BattleResultDataCollection.ActorResultInfo p1)
	{
		IStaticActor staticActor = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024snD(p1.id);
		SetIconImage(p1.id);
		SetLevelText(p1.preLevel);
		int maxLevel = GetMaxLevel();
		if (expCtrl != null)
		{
			expCtrl.Ready(p1.preLevel, p1.preExp, staticActor._0024WgC(), staticActor._0024Fmd(), maxLevel);
		}
		bool flag = p1.preLevel == maxLevel;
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

	private void PlayLevelUp(bool p1)
	{
		if (p1)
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

	private int GetLevelMaxExp(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(p1)?.Exp ?? 0;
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

	protected virtual void SetUIState(string p1, Action p2 = null)
	{
	}

	protected virtual void SetLevelText(int p1)
	{
	}

	protected virtual void SetIconImage(int p1)
	{
	}
}
