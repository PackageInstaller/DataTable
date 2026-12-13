using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FreshActivityUIController : UIControllerBase
{
	public int m_curSelectedDay = -1;

	public int m_baseDayIdx;

	public int m_iGroupId = 1;

	public List<ButtonEx> m_btnDayLst = new List<ButtonEx>();

	public bool[] m_dayenable;

	public bool[] m_dayfinished;

	public List<FreshActivityTaskItemUIController> m_waittoconfirmtaskItemList = new List<FreshActivityTaskItemUIController>();

	public List<FreshActivityTaskItemUIController> m_normaltasktemList = new List<FreshActivityTaskItemUIController>();

	public List<FreshActivityTaskItemUIController> m_gettedItemList = new List<FreshActivityTaskItemUIController>();

	public List<FreshActivityTaskItemUIController> m_taskItemList = new List<FreshActivityTaskItemUIController>();

	public List<FreshActivityRewardItemUIController> m_taskRewardList = new List<FreshActivityRewardItemUIController>();

	public Func<MissionCompleteCondInfo, bool> ongotomission;

	public EasyObjectPool m_itemPool;

	public FreshActivityRewardItemUIController m_extraRewardItemCtrl;

	public const string m_strItemPoolName = "taskitem";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./DetailPanel/CharState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_chrState;

	[AutoBind("./DetailPanel/UpButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btn1State;

	[AutoBind("./DetailPanel/BGImages/ButtonBGGroup/Button1BG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_btn1Bk;

	[AutoBind("./DetailPanel/UpButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn1;

	[AutoBind("./DetailPanel/UpButtonGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btn2State;

	[AutoBind("./DetailPanel/BGImages/ButtonBGGroup/Button2BG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_btn2Bk;

	[AutoBind("./DetailPanel/UpButtonGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn2;

	[AutoBind("./DetailPanel/MissionListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scroll;

	[AutoBind("./DetailPanel/MissionListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_taskItemRoot;

	[AutoBind("./DetailPanel/MissionListScrollView/Viewport/Content/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_taskItemProtype;

	[AutoBind("./DetailPanel/DayScrollView/Viewport/DayGroup/Day1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDay1;

	[AutoBind("./DetailPanel/DayScrollView/Viewport/DayGroup/Day2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDay2;

	[AutoBind("./DetailPanel/DayScrollView/Viewport/DayGroup/Day3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDay3;

	[AutoBind("./DetailPanel/DayScrollView/Viewport/DayGroup/Day4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDay4;

	[AutoBind("./DetailPanel/DayScrollView/Viewport/DayGroup/Day5", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDay5;

	[AutoBind("./DetailPanel/DayScrollView/Viewport/DayGroup/Day6", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDay6;

	[AutoBind("./DetailPanel/DayScrollView/Viewport/DayGroup/Day7", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDay7;

	[AutoBind("./DetailPanel/MissionListScrollView/SurplusTimeTitleText/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRemainTime;

	[AutoBind("./DetailPanel/UnderPanel/NowPoint/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCurPoints;

	[AutoBind("./DetailPanel/UnderPanel/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_taskRewardRoot;

	[AutoBind("./DetailPanel/UnderPanel/Text1/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPoints1;

	[AutoBind("./DetailPanel/UnderPanel/Text2/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPoints2;

	[AutoBind("./DetailPanel/UnderPanel/Text3/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPoints3;

	[AutoBind("./DetailPanel/UnderPanel/Text4/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPoints4;

	[AutoBind("./DetailPanel/UnderPanel/Text5/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPoints5;

	[AutoBind("./DetailPanel/UnderPanel/TopItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_extraRewardRoot;

	[AutoBind("./DetailPanel/UnderPanel/TopItemGroup/Text1/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_extraRewardScoreText;

	[AutoBind("./DetailPanel/UnderPanel/TopItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_extraRewardItemRoot;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void InitialProp(Func<MissionCompleteCondInfo, bool> _1)
	{
		ongotomission = _1;
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	public void UpdateView(bool _1 = true, int _1 = -1)
	{
		if (_1)
		{
			if (_1 > 0)
			{
				m_iGroupId = _1;
			}
			else if (PlayerContext.GamePlayer._0024QXD() < 7)
			{
				m_iGroupId = 1;
			}
			else
			{
				m_iGroupId = 2;
			}
		}
		UpdateToggleState();
		m_baseDayIdx = (m_iGroupId - 1) * 7;
		m_txtCurPoints.text = PlayerContext.GamePlayer._0024NXD(m_iGroupId).ToString();
		ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(m_iGroupId);
		if (configDataNoviceMissionRewardInfo.NovicePoints.Count >= 5)
		{
			m_txtPoints1.text = configDataNoviceMissionRewardInfo.NovicePoints.get_Item(0).ToString();
			m_txtPoints2.text = configDataNoviceMissionRewardInfo.NovicePoints.get_Item(1).ToString();
			m_txtPoints3.text = configDataNoviceMissionRewardInfo.NovicePoints.get_Item(2).ToString();
			m_txtPoints4.text = configDataNoviceMissionRewardInfo.NovicePoints.get_Item(3).ToString();
			m_txtPoints5.text = configDataNoviceMissionRewardInfo.NovicePoints.get_Item(4).ToString();
		}
		UpdateAllBtnState();
		if (_1)
		{
			m_curSelectedDay = -1;
		}
		UpdateReward(_1);
	}

	public void UpdateUpBtnRedPt()
	{
		bool flag = false;
		bool flag2 = false;
		Dictionary<int, ConfigDataNoviceMissionRewardInfo> allConfigDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetAllConfigDataNoviceMissionRewardInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataNoviceMissionRewardInfo> item in allConfigDataNoviceMissionRewardInfo)
		{
			for (int i = 0; i < item.Value.DropReward.Count; i++)
			{
				if (PlayerContext.GamePlayer._0024oXD(item.Key, i) == NoviceStageStatus.Reached)
				{
					if (num == 0)
					{
						flag = true;
					}
					else
					{
						flag2 = true;
					}
				}
				if (flag & flag2)
				{
					break;
				}
			}
			num++;
		}
		int num2 = PlayerContext.GamePlayer._0024QXD() + 1;
		for (int j = 1; j <= 14; j++)
		{
			if (flag & flag2)
			{
				break;
			}
			if (num2 < j)
			{
				break;
			}
			List<ILBGamePlayerProcessingMissionBase> list = PlayerContext.GamePlayer._0024OXD(j);
			if (list == null)
			{
				continue;
			}
			foreach (ILBGamePlayerProcessingMissionBase item2 in list)
			{
				if (item2._0024tHe())
				{
					if (j <= 7)
					{
						flag = true;
					}
					else
					{
						flag2 = true;
					}
				}
			}
		}
		Transform transform = m_btn1.transform.Find("RedMark");
		if (transform != null)
		{
			transform.SetActiveSafely(flag);
		}
		transform = m_btn2.transform.Find("RedMark");
		if (transform != null)
		{
			transform.SetActiveSafely(flag2);
		}
	}

	public void UpdateReward(bool _1)
	{
		if (m_curSelectedDay >= 0)
		{
			ChangeToActivityDay(m_curSelectedDay, _1);
		}
		else
		{
			int num = PlayerContext.GamePlayer._0024QXD() - m_baseDayIdx;
			if (num < 0)
			{
				num = 0;
			}
			if (num > m_dayenable.Length - 1)
			{
				num = m_dayenable.Length - 1;
			}
			if (!m_dayenable[num])
			{
				for (int num2 = num; num2 >= 0; num2--)
				{
					if (m_dayenable[num2])
					{
						num = num2;
						break;
					}
				}
			}
			ChangeToActivityDay(num + m_baseDayIdx);
		}
		UpdateNoviceReward();
		UpdateExtraReward();
	}

	public void UpdateMissionState(ILBGamePlayerProcessingMissionBase _1)
	{
		for (int i = 0; i < m_taskItemList.Count; i++)
		{
			m_taskItemList.get_Item(i).OnMissionGetAck(_1);
		}
		UpdateRedPoint(m_curSelectedDay);
		UpdateUpBtnRedPt();
		UpdateNoviceReward();
		UpdateExtraReward();
	}

	public void UpdateNoviceReward()
	{
		ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(m_iGroupId);
		for (int i = 0; i < m_taskRewardList.Count; i++)
		{
			int num = i;
			NoviceStageStatus noviceStageStatus = PlayerContext.GamePlayer._0024oXD(m_iGroupId, num);
			m_taskRewardList.get_Item(i).Show(configDataNoviceMissionRewardInfo, noviceStageStatus, num, m_iGroupId);
		}
		m_txtCurPoints.text = PlayerContext.GamePlayer._0024NXD(m_iGroupId).ToString();
	}

	public void UpdateExtraReward()
	{
		ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(m_iGroupId);
		if (configDataNoviceMissionRewardInfo.ExtraPoints == null || configDataNoviceMissionRewardInfo.ExtraPoints.Count == 0)
		{
			m_extraRewardRoot.SetActiveSafely(_1: false);
			return;
		}
		m_extraRewardRoot.SetActiveSafely(_1: true);
		int num = configDataNoviceMissionRewardInfo.ExtraPoints.Count - 1;
		for (int i = 0; i < configDataNoviceMissionRewardInfo.ExtraPoints.Count; i++)
		{
			if (!GameStaticVar.gamePlayer._0024Cyd(m_iGroupId, configDataNoviceMissionRewardInfo.ExtraPoints.get_Item(i)))
			{
				num = i;
				break;
			}
		}
		int num2 = ((configDataNoviceMissionRewardInfo.ExtraRewards.Count > num) ? configDataNoviceMissionRewardInfo.ExtraRewards.get_Item(num) : 0);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(num2, list);
		m_extraRewardScoreText.SetTextSafely(configDataNoviceMissionRewardInfo.ExtraPoints.get_Item(num).ToString());
		if (list.Count > 0 && m_extraRewardItemCtrl != null)
		{
			m_extraRewardItemCtrl.ShowExtraReward(list.get_Item(0), configDataNoviceMissionRewardInfo.ExtraPoints.get_Item(num), m_iGroupId);
		}
	}

	private void Update()
	{
		if (m_txtRemainTime != null)
		{
			TimeSpan timeSpan = PlayerContext.GamePlayer._0024PXD() - PlayerContext.GetCurrServerTime();
			m_txtRemainTime.text = UIUtility.TimeSpanToString(timeSpan);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn1.onClick.AddListener(() =>
		{
			OnToggleGroup(1);
		});
		m_btn2.onClick.AddListener(() =>
		{
			OnToggleGroup(2);
		});
		m_btnDay1.onClick.AddListener(() =>
		{
			ChangeToActivityDay(m_baseDayIdx);
		});
		m_btnDay2.onClick.AddListener(() =>
		{
			ChangeToActivityDay(1 + m_baseDayIdx);
		});
		m_btnDay3.onClick.AddListener(() =>
		{
			ChangeToActivityDay(2 + m_baseDayIdx);
		});
		m_btnDay4.onClick.AddListener(() =>
		{
			ChangeToActivityDay(3 + m_baseDayIdx);
		});
		m_btnDay5.onClick.AddListener(() =>
		{
			ChangeToActivityDay(4 + m_baseDayIdx);
		});
		m_btnDay6.onClick.AddListener(() =>
		{
			ChangeToActivityDay(5 + m_baseDayIdx);
		});
		m_btnDay7.onClick.AddListener(() =>
		{
			ChangeToActivityDay(6 + m_baseDayIdx);
		});
		m_btnDayLst.Clear();
		m_btnDayLst.Add(m_btnDay1);
		m_btnDayLst.Add(m_btnDay2);
		m_btnDayLst.Add(m_btnDay3);
		m_btnDayLst.Add(m_btnDay4);
		m_btnDayLst.Add(m_btnDay5);
		m_btnDayLst.Add(m_btnDay6);
		m_btnDayLst.Add(m_btnDay7);
		m_dayenable = new bool[m_btnDayLst.Count];
		m_dayfinished = new bool[m_btnDayLst.Count];
		for (int num = 0; num < m_dayenable.Length; num++)
		{
			ConfigDataNoviceMissionInfo configDataNoviceMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(num + 1);
			m_dayenable[num] = configDataNoviceMissionInfo != null && configDataNoviceMissionInfo.AcceptQuest.Count > 0;
		}
		m_curSelectedDay = -1;
		if (m_itemPool == null)
		{
			m_itemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_itemPool == null)
			{
				m_itemPool = gameObject.AddComponent<EasyObjectPool>();
				m_itemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 16,
						poolName = "taskitem",
						prefab = m_taskItemProtype
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
		}
		m_taskItemProtype.SetActiveSafely(_1: false);
		m_taskRewardList.Clear();
		for (int num2 = 0; num2 < m_taskRewardRoot.transform.childCount; num2++)
		{
			Transform child = m_taskRewardRoot.transform.GetChild(num2);
			m_taskRewardList.Add(GameObjectUtility.AddControllerToGameObject<FreshActivityRewardItemUIController>(child.gameObject));
		}
		m_extraRewardItemCtrl = GameObjectUtility.AddControllerToGameObject<FreshActivityRewardItemUIController>(m_extraRewardItemRoot);
	}

	private void GetDayState(int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		ConfigDataNoviceMissionInfo config = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(_1);
		if (config == null)
		{
			return;
		}
		_1 = true;
		List<ILBGamePlayerProcessingMissionBase> list = PlayerContext.GamePlayer._0024OXD(_1);
		List<int> list2 = PlayerContext.GamePlayer._0024pXD(_1);
		int j = 0;
		while (j < config.AcceptQuest.Count)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = list.Find((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2) => iLBGamePlayerProcessingMissionBase2._0024SHe() == config.AcceptQuest.get_Item(j));
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				if (iLBGamePlayerProcessingMissionBase._0024tHe())
				{
					_1 = true;
				}
				_1 = false;
			}
			else if (list2.Find((int num2) => num2 == config.AcceptQuest.get_Item(j)) == 0)
			{
				_1 = false;
			}
			if (!_1 & _1)
			{
				break;
			}
			int num = j + 1;
			j = num;
		}
	}

	private void UpdateAllBtnState()
	{
		int num = PlayerContext.GamePlayer._0024QXD();
		if (num < 7)
		{
			m_btn1.SetActiveSafely(_1: false);
			m_btn2.SetActiveSafely(_1: false);
			m_btn1Bk.SetActiveSafely(_1: false);
			m_btn2Bk.SetActiveSafely(_1: false);
		}
		else
		{
			m_btn1.SetActiveSafely(_1: true);
			m_btn2.SetActiveSafely(_1: true);
			m_btn1Bk.SetActiveSafely(_1: true);
			m_btn2Bk.SetActiveSafely(_1: true);
		}
		for (int i = 0; i < m_btnDayLst.Count; i++)
		{
			int num2 = i + m_baseDayIdx;
			bool flag = num < num2;
			if (m_dayenable[i])
			{
				SetDayButtonText(m_btnDayLst.get_Item(i), num2 + 1);
				Transform transform = m_btnDayLst.get_Item(i).transform.Find("RedMark");
				if (flag)
				{
					if (transform != null)
					{
						transform.SetActiveSafely(_1: false);
					}
					m_btnDayLst.get_Item(i).GetComponent<CommonUIStateController>().SetToUIStateExtra("Lock");
					continue;
				}
				bool  = true;
				bool _2 = false;
				GetDayState(num2 + 1, out , out _2);
				m_dayfinished[i] = ;
				m_btnDayLst.get_Item(i).GetComponent<CommonUIStateController>().SetToUIStateExtra((!) ? "Day" : "Finished");
				if (transform != null)
				{
					transform.SetActiveSafely(_2);
				}
			}
			else
			{
				m_btnDayLst.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		UpdateUpBtnRedPt();
	}

	private void ClearItem()
	{
		for (int num = m_taskItemRoot.transform.childCount - 1; num >= 0; num--)
		{
			m_itemPool.ReturnObjectToPool(m_taskItemRoot.transform.GetChild(num).gameObject);
		}
		m_taskItemList.Clear();
	}

	private void UpdateToggleState()
	{
		if (m_iGroupId == 1)
		{
			m_btn1State.SetToUIStateExtra("Select");
			m_btn2State.SetToUIStateExtra("Unselect");
			m_chrState.SetToUIStateExtra("1125");
		}
		else
		{
			m_btn2State.SetToUIStateExtra("Select");
			m_btn1State.SetToUIStateExtra("Unselect");
			m_chrState.SetToUIStateExtra("1000");
		}
	}

	private void OnToggleGroup(int _1)
	{
		m_iGroupId = _1;
		UpdateToggleState();
		UpdateView(_1: true, m_iGroupId);
	}

	private void ChangeToActivityDay(int _1, bool _1 = false)
	{
		int num = PlayerContext.GamePlayer._0024QXD();
		bool flag = num < _1;
		if (flag)
		{
			return;
		}
		ClearItem();
		int num2 = _1 - m_baseDayIdx;
		m_btnDayLst.get_Item(num2).GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "LockSelect" : "DaySelect");
		if (!flag)
		{
			Transform transform = m_btnDayLst.get_Item(num2).transform.Find("FinishImage");
			if (transform != null)
			{
				transform.SetActiveSafely(m_dayfinished[num2]);
			}
		}
		if (m_curSelectedDay >= 0 && m_curSelectedDay != _1)
		{
			bool flag2 = num < m_curSelectedDay;
			int num3 = m_curSelectedDay - m_baseDayIdx;
			m_btnDayLst.get_Item(num3).GetComponent<CommonUIStateController>().SetToUIStateExtra(flag2 ? "Lock" : "Day");
			if (!flag2)
			{
				Transform transform2 = m_btnDayLst.get_Item(num3).transform.Find("FinishImage");
				if (transform2 != null)
				{
					transform2.SetActiveSafely(m_dayfinished[num3]);
				}
			}
		}
		m_curSelectedDay = _1;
		ConfigDataNoviceMissionInfo config = ConfigDataLoader.Instance.GetConfigDataNoviceMissionInfo(_1 + 1);
		if (config == null)
		{
			return;
		}
		m_waittoconfirmtaskItemList.Clear();
		m_gettedItemList.Clear();
		m_normaltasktemList.Clear();
		bool flag3 = false;
		List<ILBGamePlayerProcessingMissionBase> list = PlayerContext.GamePlayer._0024OXD(_1 + 1);
		List<int> list2 = PlayerContext.GamePlayer._0024pXD(_1 + 1);
		int i = 0;
		while (i < config.AcceptQuest.Count)
		{
			FreshActivityTaskItemUIController freshActivityTaskItemUIController = GameObjectUtility.AddControllerToGameObject<FreshActivityTaskItemUIController>(m_itemPool.GetObjectFromPool("taskitem"));
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = list.Find((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2) => iLBGamePlayerProcessingMissionBase2._0024SHe() == config.AcceptQuest.get_Item(i));
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				freshActivityTaskItemUIController.ShowProcessingTask(iLBGamePlayerProcessingMissionBase, OnGotoTask);
				if (iLBGamePlayerProcessingMissionBase._0024tHe())
				{
					m_waittoconfirmtaskItemList.Add(freshActivityTaskItemUIController);
					flag3 = true;
				}
				else
				{
					m_normaltasktemList.Add(freshActivityTaskItemUIController);
				}
			}
			else
			{
				int num4 = list2.Find((int num9) => num9 == config.AcceptQuest.get_Item(i));
				if (num4 != 0)
				{
					freshActivityTaskItemUIController.ShowFinishTask(num4);
					m_gettedItemList.Add(freshActivityTaskItemUIController);
				}
				else
				{
					freshActivityTaskItemUIController.ShowProcessingTask(config.AcceptQuest.get_Item(i), OnGotoTask);
					m_normaltasktemList.Add(freshActivityTaskItemUIController);
				}
			}
			int num5 = i + 1;
			i = num5;
		}
		for (int num6 = 0; num6 < m_waittoconfirmtaskItemList.Count; num6++)
		{
			m_waittoconfirmtaskItemList.get_Item(num6).transform.SetParent(m_taskItemRoot.transform, worldPositionStays: false);
			m_taskItemList.Add(m_waittoconfirmtaskItemList.get_Item(num6));
		}
		for (int num7 = 0; num7 < m_normaltasktemList.Count; num7++)
		{
			m_normaltasktemList.get_Item(num7).transform.SetParent(m_taskItemRoot.transform, worldPositionStays: false);
			m_taskItemList.Add(m_normaltasktemList.get_Item(num7));
		}
		for (int num8 = 0; num8 < m_gettedItemList.Count; num8++)
		{
			m_gettedItemList.get_Item(num8).transform.SetParent(m_taskItemRoot.transform, worldPositionStays: false);
			m_taskItemList.Add(m_gettedItemList.get_Item(num8));
		}
		if (_1)
		{
			m_scroll.normalizedPosition = new Vector2(0f, 1f);
		}
		Transform transform3 = m_btnDayLst.get_Item(m_curSelectedDay - m_baseDayIdx).transform.Find("RedMark");
		if (transform3 != null)
		{
			transform3.SetActiveSafely(flag3);
		}
	}

	private void UpdateRedPoint(int _1)
	{
		if (PlayerContext.GamePlayer._0024QXD() >= _1)
		{
			bool _2 = true;
			bool _3 = false;
			GetDayState(_1 + 1, out _2, out _3);
			m_dayfinished[_1 - m_baseDayIdx] = _2;
			Transform transform = m_btnDayLst.get_Item(_1 - m_baseDayIdx).transform.Find("RedMark");
			if (transform != null)
			{
				transform.SetActiveSafely(_3);
			}
			Transform transform2 = m_btnDayLst.get_Item(_1 - m_baseDayIdx).transform.Find("FinishImage");
			if (transform2 != null)
			{
				transform2.SetActiveSafely(m_dayfinished[_1 - m_baseDayIdx]);
			}
		}
	}

	private bool OnGotoTask(MissionCompleteCondInfo _1)
	{
		bool flag = false;
		if (ongotomission != null)
		{
			flag = ongotomission(_1);
		}
		if (flag)
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(FreshActivityUITask).Name);
			if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
			{
				uITaskBase.Pause();
			}
		}
		return flag;
	}

	private void SetDayButtonText(ButtonEx _1, int _1)
	{
		string text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_TheDayth), UIUtility.GetChineseNumbers(_1));
		Transform transform = _1.transform.Find("Text");
		if (transform != null)
		{
			Text component = transform.GetComponent<Text>();
			if (component != null)
			{
				component.text = text;
			}
		}
		Transform transform2 = _1.transform.Find("TextSelect");
		if (transform2 != null)
		{
			Text component2 = transform2.GetComponent<Text>();
			if (component2 != null)
			{
				component2.text = text;
			}
		}
	}
}
