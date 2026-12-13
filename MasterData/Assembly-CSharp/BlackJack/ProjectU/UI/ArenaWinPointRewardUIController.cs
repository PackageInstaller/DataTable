using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaWinPointRewardUIController : UIControllerBase
{
	private ArenaPlayerInfo m_arenaPlayerInfo;

	private readonly int[] m_rewardLevelIds = new int[3] { 1, 2, 3 };

	[AutoBind("./WinValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currentWinPointValue;

	[AutoBind("./WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_winPointProgressBar;

	[AutoBind("./WinPointGroup/WinLevel1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_winLevelState1;

	[AutoBind("./WinPointGroup/WinLevel1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_winLevelButton1;

	[AutoBind("./WinPointGroup/WinLevel1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winLevelValue1;

	[AutoBind("./WinPointGroup/WinLevel2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_winLevelState2;

	[AutoBind("./WinPointGroup/WinLevel2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_winLevelButton2;

	[AutoBind("./WinPointGroup/WinLevel2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winLevelValue2;

	[AutoBind("./WinPointGroup/WinLevel3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_winLevelState3;

	[AutoBind("./WinPointGroup/WinLevel3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_winLevelButton3;

	[AutoBind("./WinPointGroup/WinLevel3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winLevelValue3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_winLevelButton1.onClick.AddListener(() =>
		{
			EventOnArenaVictoryPointsRewardGain(1);
		});
		m_winLevelButton2.onClick.AddListener(() =>
		{
			EventOnArenaVictoryPointsRewardGain(2);
		});
		m_winLevelButton3.onClick.AddListener(() =>
		{
			EventOnArenaVictoryPointsRewardGain(3);
		});
	}

	public override void Clear()
	{
		base.Clear();
		m_winLevelButton1.onClick.RemoveAllListeners();
		m_winLevelButton2.onClick.RemoveAllListeners();
		m_winLevelButton3.onClick.RemoveAllListeners();
	}

	public void UpdatePointRewardPanel(ArenaPlayerInfo _1)
	{
		m_arenaPlayerInfo = _1;
		m_currentWinPointValue.text = _1.VictoryPoints.ToString();
		int arenaVictoryPointsReward = GetArenaVictoryPointsReward(1);
		bool flag = _1.ReceivedVictoryPointsRewardIndexes.Contains(1);
		m_winLevelValue1.text = arenaVictoryPointsReward.ToString();
		CommonUIStateController winLevelState = m_winLevelState1;
		string text;
		if (flag)
		{
			text = "Open";
		}
		else
		{
			text = ((arenaVictoryPointsReward > _1.VictoryPoints) ? "Normal" : "CanOpen");
		}
		winLevelState.SetToUIStateExtra(text);
		arenaVictoryPointsReward = GetArenaVictoryPointsReward(2);
		flag = _1.ReceivedVictoryPointsRewardIndexes.Contains(2);
		m_winLevelValue2.text = arenaVictoryPointsReward.ToString();
		CommonUIStateController winLevelState2 = m_winLevelState2;
		string text2;
		if (flag)
		{
			text2 = "Open";
		}
		else
		{
			text2 = ((arenaVictoryPointsReward > _1.VictoryPoints) ? "Normal" : "CanOpen");
		}
		winLevelState2.SetToUIStateExtra(text2);
		arenaVictoryPointsReward = GetArenaVictoryPointsReward(3);
		flag = _1.ReceivedVictoryPointsRewardIndexes.Contains(3);
		m_winLevelValue3.text = arenaVictoryPointsReward.ToString();
		CommonUIStateController winLevelState3 = m_winLevelState3;
		string text3;
		if (flag)
		{
			text3 = "Open";
		}
		else
		{
			text3 = ((arenaVictoryPointsReward > _1.VictoryPoints) ? "Normal" : "CanOpen");
		}
		winLevelState3.SetToUIStateExtra(text3);
		m_winPointProgressBar.fillAmount = (float)_1.VictoryPoints * 1f / (float)arenaVictoryPointsReward;
	}

	public int GetArenaVictoryPointsReward(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataArenaVictoryPointsRewardInfo(_1).VictoryPoints;
	}

	private void EventOnArenaVictoryPointsRewardGain(int _1)
	{
		if (m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Contains(_1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyGetRewardTip);
			return;
		}
		if (m_arenaPlayerInfo.VictoryPoints >= GetArenaVictoryPointsReward(_1))
		{
			OnArenaVictoryPointsRewardGainReq(_1);
			return;
		}
		ConfigDataArenaVictoryPointsRewardInfo configDataArenaVictoryPointsRewardInfo = ConfigDataLoader.Instance.GetConfigDataArenaVictoryPointsRewardInfo(_1);
		if (configDataArenaVictoryPointsRewardInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataArenaVictoryPointsRewardInfo.Reward, out var _2);
			PreviewRewardUITask.StartUITask(null, _2);
		}
	}

	private void OnArenaVictoryPointsRewardGainReq(int _1)
	{
		Queue<int> queue = new Queue<int>();
		int[] rewardLevelIds = m_rewardLevelIds;
		foreach (int num in rewardLevelIds)
		{
			if (!m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Contains(num) && m_arenaPlayerInfo.VictoryPoints >= GetArenaVictoryPointsReward(num))
			{
				queue.Enqueue(num);
			}
		}
		Singleton<EventManager>.Instance._0024RNb(EventID.Arena_PauseCurrencyChange);
		List<BagItem> list = new List<BagItem>();
		DoReq(queue, list);
	}

	private void DoReq(Queue<int> _1, List<BagItem> _1)
	{
		ArenaVictoryPointsRewardGainReqNetTask netTask = new ArenaVictoryPointsRewardGainReqNetTask(_1.Dequeue());
		netTask.EventOnStop += (Task task) =>
		{
			if (netTask == task)
			{
				if (task is ArenaVictoryPointsRewardGainReqNetTask { Result: 0 } arenaVictoryPointsRewardGainReqNetTask)
				{
					_1.AddRange(arenaVictoryPointsRewardGainReqNetTask.BagRewards);
				}
				if (_1.Count == 0)
				{
					ShowRewardUITask.StartUITask(BagItemHelper._0024NKB(_1));
					Singleton<EventManager>.Instance._0024RNb(EventID.Arena_ResumeCurrencyChange);
					m_arenaPlayerInfo = GameStaticVar.gamePlayer._0024KBD();
					UpdatePointRewardPanel(m_arenaPlayerInfo);
				}
				else
				{
					DoReq(_1, _1);
				}
			}
		};
		netTask.Start();
	}
}
