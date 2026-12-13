using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpAssistUIController : UIControllerBase
{
	private bool m_leftIsMy;

	private bool m_leftIsBlue;

	private PeakArenaPlusBpAssistDescUIController m_assistDescUICtrl;

	private GameObjectPool<PeakArenaPlusAssistItemUICtrl> m_assistItemPool = new GameObjectPool<PeakArenaPlusAssistItemUICtrl>();

	private List<PeakArenaAssistInfo> m_leftAssistInfoList = new List<PeakArenaAssistInfo>();

	private List<PeakArenaAssistInfo> m_rightAssistInfoList = new List<PeakArenaAssistInfo>();

	private List<PeakArenaAssistInfo> m_currentAssistInfoList;

	private readonly Dictionary<int, int> m_heroAssistCache = new Dictionary<int, int>();

	private bool m_autoSwitchAssist;

	private const string m_inActivateName = "Inactivate";

	private const string m_activateName = "Activate";

	private const string m_mySideName = "MyTurn";

	private const string m_enmySideName = "EnemeyTurn";

	[AutoBind("./ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_assistItemProto;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assistItemRoot;

	[AutoBind("./AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_autoSwitchBtnState;

	[AutoBind("./AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_autoSwitchBtn;

	[AutoBind("./TurnTable", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_whitchSideState;

	[AutoBind("./TurnTable", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_whitchSideBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_assistItemPool.Setup(m_assistItemProto, m_assistItemRoot);
		m_autoSwitchBtn.AddClickListener(OnAssistAutoSwitchBtnClick);
		m_whitchSideBtn.AddClickListener(OnWithSideBtnClick);
	}

	public void InitAssistInfo(PeakArenaPlayerData _1, PeakArenaPlayerData _1, PeakArenaPlusBpAssistDescUIController _1)
	{
		m_assistDescUICtrl = _1;
		m_leftAssistInfoList.Clear();
		foreach (PeakArenaHeroData presentHero in _1.presentHeros)
		{
			int assistId = GetAssistId(presentHero.heroId);
			if (assistId > 0)
			{
				m_leftAssistInfoList.Add(new PeakArenaAssistInfo(assistId, presentHero.heroId));
			}
		}
		m_rightAssistInfoList.Clear();
		foreach (PeakArenaHeroData presentHero2 in _1.presentHeros)
		{
			int assistId2 = GetAssistId(presentHero2.heroId);
			if (assistId2 > 0)
			{
				m_rightAssistInfoList.Add(new PeakArenaAssistInfo(assistId2, presentHero2.heroId));
			}
		}
		m_autoSwitchAssist = false;
		m_autoSwitchBtnState.SetToUIStateExtra("Inactivate");
		m_whitchSideState.SetToUIStateExtra("MyTurn");
		UpdateCurrentAssistInfo();
	}

	public void RefreshAssistInfo(List<int> _1, List<int> _1, List<int> _1, bool _1, bool _1)
	{
		m_leftIsMy = _1;
		m_leftIsBlue = _1;
		UpdateAssistInfos(m_leftAssistInfoList, _1, _1);
		UpdateAssistInfos(m_rightAssistInfoList, _1, _1);
		if (m_autoSwitchAssist || m_currentAssistInfoList == null)
		{
			UpdateCurrentAssistInfo();
		}
		UpdateAssistItems();
	}

	private void UpdateAssistItems()
	{
		m_currentAssistInfoList.Sort(SortAssist);
		int selectedAssistId = m_assistDescUICtrl.ShowingAssistId;
		m_assistItemPool.Deactive();
		foreach (PeakArenaAssistInfo currentAssistInfo in m_currentAssistInfoList)
		{
			PeakArenaPlusAssistItemUICtrl peakArenaPlusAssistItemUICtrl = m_assistItemPool.Allocate();
			peakArenaPlusAssistItemUICtrl.UpdateView(currentAssistInfo);
			peakArenaPlusAssistItemUICtrl.SetSelectState(selectedAssistId == currentAssistInfo.m_configId);
			peakArenaPlusAssistItemUICtrl.ActionOnClick = OnAssistItemClick;
		}
		int num = m_currentAssistInfoList.FindIndex((PeakArenaAssistInfo peakArenaAssistInfo) => peakArenaAssistInfo.m_configId == selectedAssistId);
		if (num >= 0)
		{
			m_assistDescUICtrl.ShowDescPanel(m_currentAssistInfoList.get_Item(num));
		}
		else
		{
			m_assistDescUICtrl.HideDescPanel();
		}
		bool flag = (m_leftIsMy ? (m_currentAssistInfoList == m_leftAssistInfoList) : (m_currentAssistInfoList == m_rightAssistInfoList));
		m_whitchSideState.SetToUIStateExtra(flag ? "MyTurn" : "EnemeyTurn");
	}

	private void UpdateAssistInfos(List<PeakArenaAssistInfo> _1, List<int> _1, List<int> _1)
	{
		List<CharAssistUint> list = _1.Select((int charId) =>
		{
			CharAssistUint charAssistUint = Singleton<ClassPoolManager>.Instance.Fetch<CharAssistUint>();
			charAssistUint.m_charId = charId;
			return charAssistUint;
		}).ToList();
		foreach (PeakArenaAssistInfo assistInfo in _1)
		{
			PeakArenaAssistInfo.StateFlag stateFlag = PeakArenaAssistInfo.StateFlag.Active;
			if (BattleAssistHelper._0024XDb(assistInfo.m_configId, list, out var _))
			{
				assistInfo.m_stateFlag = stateFlag;
				continue;
			}
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(assistInfo.m_configId);
			ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo.AssistActiveCondGroup);
			int num = 0;
			if (configDataBattleAssistActiveCondGroupInfo != null)
			{
				List<int> _3 = _1.Where((int num4) => num4 != assistInfo.m_eyeHeroId).ToList();
				num = configDataBattleAssistActiveCondGroupInfo.ActiveCondList.Count;
				for (int num2 = 0; num2 < num; num2++)
				{
					int num3 = configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(num2);
					ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(num3);
					if (configDataBattleAssistActiveCondInfo != null)
					{
						bool flag = FormationHelper.CheckIsGray(ref _3, configDataBattleAssistActiveCondInfo, out var _);
						assistInfo.m_condData.set_Item(num2, new KeyValuePair<int, bool>(num3, !flag));
					}
				}
			}
			stateFlag = (_1.Contains(assistInfo.m_eyeHeroId) ? PeakArenaAssistInfo.StateFlag.NotActive : (_1.Contains(assistInfo.m_eyeHeroId) ? PeakArenaAssistInfo.StateFlag.Banned : ((assistInfo.CondSatisfiedCnt != num) ? PeakArenaAssistInfo.StateFlag.CantActive : PeakArenaAssistInfo.StateFlag.CanActive)));
			assistInfo.m_stateFlag = stateFlag;
		}
	}

	private void OnAssistAutoSwitchBtnClick()
	{
		m_autoSwitchAssist = !m_autoSwitchAssist;
		m_autoSwitchBtnState.SetToUIStateExtra(m_autoSwitchAssist ? "Activate" : "Inactivate");
		if (m_autoSwitchAssist)
		{
			UpdateCurrentAssistInfo();
			UpdateAssistItems();
		}
	}

	private void OnWithSideBtnClick()
	{
		if (m_whitchSideState.CheckCurrentUIState("EnemeyTurn"))
		{
			UpdateCurrentAssistInfo(m_leftIsMy ? m_leftAssistInfoList : m_rightAssistInfoList);
		}
		else
		{
			UpdateCurrentAssistInfo(m_leftIsMy ? m_rightAssistInfoList : m_leftAssistInfoList);
		}
		UpdateAssistItems();
	}

	private void UpdateCurrentAssistInfo(List<PeakArenaAssistInfo> _1 = null)
	{
		if (_1 != null)
		{
			m_currentAssistInfoList = _1;
			return;
		}
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero || currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero)
		{
			ref List<PeakArenaAssistInfo> currentAssistInfoList = ref m_currentAssistInfoList;
			List<PeakArenaAssistInfo> list;
			if (m_autoSwitchAssist)
			{
				list = (m_leftIsBlue ? m_leftAssistInfoList : m_rightAssistInfoList);
			}
			else
			{
				list = (m_leftIsMy ? m_leftAssistInfoList : m_rightAssistInfoList);
			}
			currentAssistInfoList = list;
		}
		else if (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero || currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero)
		{
			ref List<PeakArenaAssistInfo> currentAssistInfoList2 = ref m_currentAssistInfoList;
			List<PeakArenaAssistInfo> list2;
			if (m_autoSwitchAssist)
			{
				list2 = (m_leftIsBlue ? m_rightAssistInfoList : m_leftAssistInfoList);
			}
			else
			{
				list2 = (m_leftIsMy ? m_leftAssistInfoList : m_rightAssistInfoList);
			}
			currentAssistInfoList2 = list2;
		}
		else if (m_currentAssistInfoList == null)
		{
			m_currentAssistInfoList = (m_leftIsMy ? m_leftAssistInfoList : m_rightAssistInfoList);
		}
		m_currentAssistInfoList.Sort(SortAssist);
	}

	private int SortAssist(PeakArenaAssistInfo _1, PeakArenaAssistInfo _1)
	{
		int stateFlag = (int)_1.m_stateFlag;
		int stateFlag2 = (int)_1.m_stateFlag;
		if (stateFlag != stateFlag2)
		{
			return -stateFlag.CompareTo(stateFlag2);
		}
		int condSatisfiedCnt = _1.CondSatisfiedCnt;
		int condSatisfiedCnt2 = _1.CondSatisfiedCnt;
		if (condSatisfiedCnt != condSatisfiedCnt2)
		{
			return -condSatisfiedCnt.CompareTo(condSatisfiedCnt2);
		}
		if (_1.m_heroOrder != _1.m_heroOrder)
		{
			return -_1.m_heroOrder.CompareTo(_1.m_heroOrder);
		}
		return _1.m_configId.CompareTo(_1.m_configId);
	}

	private int GetAssistId(int _1)
	{
		int value = 0;
		if (m_heroAssistCache.TryGetValue(_1, out value))
		{
			return value;
		}
		value = CharacterUtil.GetBattleAssistByCharId(_1);
		if (value > 0)
		{
			m_heroAssistCache.set_Item(_1, value);
		}
		return value;
	}

	private void OnAssistItemClick(int _1)
	{
		PeakArenaPlusAssistItemUICtrl peakArenaPlusAssistItemUICtrl = null;
		foreach (PeakArenaPlusAssistItemUICtrl item in m_assistItemPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				item.SetSelectState(_1 == item.AssistId);
				if (_1 == item.AssistId)
				{
					peakArenaPlusAssistItemUICtrl = item;
				}
			}
		}
		if (m_assistDescUICtrl.ShowingAssistId == _1)
		{
			m_assistDescUICtrl.HideDescPanel();
			if (peakArenaPlusAssistItemUICtrl != null)
			{
				peakArenaPlusAssistItemUICtrl.SetSelectState(_1: false);
			}
			return;
		}
		int num = m_currentAssistInfoList.FindIndex((PeakArenaAssistInfo peakArenaAssistInfo) => peakArenaAssistInfo.m_configId == _1);
		if (num >= 0)
		{
			m_assistDescUICtrl.ShowDescPanel(m_currentAssistInfoList.get_Item(num));
		}
	}
}
