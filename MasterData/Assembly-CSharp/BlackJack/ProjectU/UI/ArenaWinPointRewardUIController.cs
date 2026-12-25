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

	public void UpdatePointRewardPanel(ArenaPlayerInfo p1)
	{
		m_arenaPlayerInfo = p1;
		m_currentWinPointValue.text = p1.VictoryPoints.ToString();
		int arenaVictoryPointsReward = GetArenaVictoryPointsReward(1);
		bool flag = p1.ReceivedVictoryPointsRewardIndexes.Contains(1);
		m_winLevelValue1.text = arenaVictoryPointsReward.ToString();
		CommonUIStateController winLevelState = m_winLevelState1;
		string p2;
		if (flag)
		{
			p2 = "Open";
		}
		else
		{
			p2 = ((arenaVictoryPointsReward > p1.VictoryPoints) ? "Normal" : "CanOpen");
		}
		winLevelState.SetToUIStateExtra(p2);
		arenaVictoryPointsReward = GetArenaVictoryPointsReward(2);
		flag = p1.ReceivedVictoryPointsRewardIndexes.Contains(2);
		m_winLevelValue2.text = arenaVictoryPointsReward.ToString();
		CommonUIStateController winLevelState2 = m_winLevelState2;
		string p3;
		if (flag)
		{
			p3 = "Open";
		}
		else
		{
			p3 = ((arenaVictoryPointsReward > p1.VictoryPoints) ? "Normal" : "CanOpen");
		}
		winLevelState2.SetToUIStateExtra(p3);
		arenaVictoryPointsReward = GetArenaVictoryPointsReward(3);
		flag = p1.ReceivedVictoryPointsRewardIndexes.Contains(3);
		m_winLevelValue3.text = arenaVictoryPointsReward.ToString();
		CommonUIStateController winLevelState3 = m_winLevelState3;
		string p4;
		if (flag)
		{
			p4 = "Open";
		}
		else
		{
			p4 = ((arenaVictoryPointsReward > p1.VictoryPoints) ? "Normal" : "CanOpen");
		}
		winLevelState3.SetToUIStateExtra(p4);
		m_winPointProgressBar.fillAmount = (float)p1.VictoryPoints * 1f / (float)arenaVictoryPointsReward;
	}

	public int GetArenaVictoryPointsReward(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataArenaVictoryPointsRewardInfo(p1).VictoryPoints;
	}

	private void EventOnArenaVictoryPointsRewardGain(int p1)
	{
		if (m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Contains(p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyGetRewardTip);
			return;
		}
		if (m_arenaPlayerInfo.VictoryPoints >= GetArenaVictoryPointsReward(p1))
		{
			OnArenaVictoryPointsRewardGainReq(p1);
			return;
		}
		ConfigDataArenaVictoryPointsRewardInfo configDataArenaVictoryPointsRewardInfo = ConfigDataLoader.Instance.GetConfigDataArenaVictoryPointsRewardInfo(p1);
		if (configDataArenaVictoryPointsRewardInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataArenaVictoryPointsRewardInfo.Reward, out var p2);
			PreviewRewardUITask.StartUITask(null, p2);
		}
	}

	private void OnArenaVictoryPointsRewardGainReq(int p1)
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
		Singleton<EventManager>.Instance._0024bOb(EventID.Arena_PauseCurrencyChange);
		List<BagItem> p2 = new List<BagItem>();
		DoReq(queue, p2);
	}

	private void DoReq(Queue<int> p1, List<BagItem> p2)
	{
		ArenaVictoryPointsRewardGainReqNetTask netTask = new ArenaVictoryPointsRewardGainReqNetTask(p1.Dequeue());
		netTask.EventOnStop += (Task task) =>
		{
			if (netTask == task)
			{
				if (task is ArenaVictoryPointsRewardGainReqNetTask { Result: 0 } arenaVictoryPointsRewardGainReqNetTask)
				{
					p2.AddRange(arenaVictoryPointsRewardGainReqNetTask.BagRewards);
				}
				if (p1.Count == 0)
				{
					ShowRewardUITask.StartUITask(BagItemHelper._0024vmB(p2));
					Singleton<EventManager>.Instance._0024bOb(EventID.Arena_ResumeCurrencyChange);
					m_arenaPlayerInfo = GameStaticVar.gamePlayer._0024lHD();
					UpdatePointRewardPanel(m_arenaPlayerInfo);
				}
				else
				{
					DoReq(p1, p2);
				}
			}
		};
		netTask.Start();
	}
}
