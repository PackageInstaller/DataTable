using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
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

public class SBSectReputationUIController : UIControllerBase
{
	public Action EventOnClaimReputationReward;

	public Action<int> EventOnClaimMissionReward;

	private List<ConfigDataSBSectReputationInfo> m_reputationCnfs = new List<ConfigDataSBSectReputationInfo>();

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ConfigDataMissionInfo> m_completedMissionList = new List<ConfigDataMissionInfo>();

	private List<int> m_tmpMissionIds = new List<int>();

	private int m_curViewType = -1;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Zong/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchCtrl;

	[AutoBind("./Zong/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Zong/HintGroup/HintButoon ", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hintBtn;

	[AutoBind("./Zong/HintGroup/Detail/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weeklyReputationTxt;

	[AutoBind("./Zong/Tipsgroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipTrans;

	[AutoBind("./Zong/Tipsgroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tipBtn;

	[AutoBind("./Zong/ListButton/Root1/ReputationButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reputationBtn;

	[AutoBind("./Zong/ListButton/Root1/Root2/SummaryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_summaryBtn;

	[AutoBind("./Zong/ListButton/Root1/ReputationButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reputationBtnCtrl;

	[AutoBind("./Zong/ListButton/Root1/Root2/SummaryButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_summaryBtnCtrl;

	[AutoBind("./Zong/Detail/ReputationGroup/ListScrollGroup/PrefabGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_reputationPrefab;

	[AutoBind("./Zong/Detail/ReputationGroup/ListScrollGroup", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_reputationScroll;

	[AutoBind("./Zong/Detail/ReputationGroup/ListScrollGroup", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_reputationPool;

	[AutoBind("./Zong/Detail/SummaryGroup/ListScrollView/PrefabGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_summaryPrefab;

	[AutoBind("./Zong/Detail/SummaryGroup/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_summaryScroll;

	[AutoBind("./Zong/Detail/SummaryGroup/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_summaryPool;

	[AutoBind("./Zong/Detail/UpGroup/DetailGroup/BarGroup/Bar/Image (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progress;

	[AutoBind("./Zong/Detail/UpGroup/DetailGroup/BarGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_reputationTxt;

	[AutoBind("./Zong/Detail/UpGroup/DetailGroup/AchiveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_progressCtrl;

	[AutoBind("./Zong/Detail/UpGroup/DetailGroup/AchiveGroup/Item01/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curLvTxt;

	[AutoBind("./Zong/Detail/UpGroup/DetailGroup/AchiveGroup/Item02/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nextLvTxt;

	[AutoBind("./Zong/Detail/UpGroup/ItemGroup/HallDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hallDummy;

	[AutoBind("./Zong/Detail/UpGroup/ItemGroup/PlaqueDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_plaqueDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_reputationBtn.OnClick.AddListener(OnReputationClick);
		m_summaryBtn.OnClick.AddListener(OnSummaryClick);
		m_tipBtn.OnClick.AddListener(OnCloseTipBtnClick);
		m_summaryPool.CreatePools();
		m_reputationPool.CreatePools();
		m_summaryPool.EventOnPoolObjectCreated += OnSummaryPoolObjectCreated;
		m_reputationPool.EventOnPoolObjectCreated += OnReputationPoolObjectCreated;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			UpdateData();
			m_weeklyReputationTxt.text = projectUPlayerContext.GamePlayer._0024Ffe() + "/" + projectUPlayerContext.GamePlayer._0024ffe();
			SBSectHomeUIUtil.GetReputationInfo(out var p2, out var p3, out var p4);
			bool flag = ((SBSectHomeUIUtil.GetMaxReputationLevel() <= p2) ? true : false);
			ConfigDataSBSectReputationInfo configDataSBSectReputationInfo = SBSectHomeUIUtil.LevelToReputationCnf(p2);
			ConfigDataSBSectReputationInfo configDataSBSectReputationInfo2 = (flag ? configDataSBSectReputationInfo : SBSectHomeUIUtil.LevelToReputationCnf(p2 + 1));
			m_progressCtrl.SetToUIStateExtra(flag ? "Max" : "Level");
			m_progress.fillAmount = (float)p3 * 1f / (float)p4;
			m_reputationTxt.text = p3 + "/" + p4;
			m_curLvTxt.text = string.Format("{0}·{1}", (configDataSBSectReputationInfo != null) ? ConfigDataUtils._0024Shb(configDataSBSectReputationInfo.NameStrKey) : string.Empty, (configDataSBSectReputationInfo != null) ? ConfigDataUtils._0024Shb(configDataSBSectReputationInfo.LevelNameStrKey) : "n");
			m_nextLvTxt.text = string.Format("{0}·{1}", (configDataSBSectReputationInfo2 != null) ? ConfigDataUtils._0024Shb(configDataSBSectReputationInfo2.NameStrKey) : string.Empty, (configDataSBSectReputationInfo2 != null) ? ConfigDataUtils._0024Shb(configDataSBSectReputationInfo2.LevelNameStrKey) : "n");
			SBSectHomeUIUtil.AttachHallPrefab(m_hallDummy);
			SBSectHomeUIUtil.AttachPlaquePrefab(m_plaqueDummy);
			if (p1)
			{
				m_summaryScroll.totalCount = m_processingMissions.Count + m_completedMissionList.Count;
				m_reputationScroll.totalCount = m_reputationCnfs.Count;
				ChangeViewTo(0, p2: true);
			}
			else
			{
				ChangeViewTo(m_curViewType);
			}
		}
	}

	private void OnReputationClick()
	{
		if (m_curViewType != 0)
		{
			ChangeViewTo(0);
		}
	}

	private void OnSummaryClick()
	{
		if (m_curViewType != 1)
		{
			ChangeViewTo(1);
		}
	}

	private void ChangeViewTo(int p1, bool p2 = false)
	{
		m_curViewType = p1;
		m_switchCtrl.SetToUIStateExtra((p1 == 0) ? "Reputation" : "Summary", p2: false, p2);
		if (p2)
		{
			m_summaryScroll.transform.parent.SetActiveSafely(p1 == 1);
			m_reputationScroll.transform.parent.SetActiveSafely(p1 == 0);
		}
		m_reputationBtnCtrl.SetToUIStateExtra((p1 == 0) ? "Select" : "Normal");
		m_summaryBtnCtrl.SetToUIStateExtra((p1 == 0) ? "Normal" : "Select");
		if (p1 == 0)
		{
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			float verticalNormalizedPosition = m_reputationScroll.verticalNormalizedPosition;
			int num = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024dfe() : 0);
			int num2 = ((!p2) ? m_reputationScroll.StartItemIndex : 0);
			if (p2)
			{
				for (int i = 0; i < m_reputationCnfs.Count; i++)
				{
					ConfigDataSBSectReputationInfo configDataSBSectReputationInfo = m_reputationCnfs.get_Item(i);
					bool flag = configDataSBSectReputationInfo.Level <= num;
					if (SBSectHomeUIUtil.CanGetReputationLevelReward(configDataSBSectReputationInfo))
					{
						num2 = i;
						break;
					}
					if (!flag)
					{
						break;
					}
					num2 = i;
				}
				if (num2 > m_reputationCnfs.Count - 7)
				{
					num2 = m_reputationCnfs.Count - 7;
				}
			}
			m_reputationScroll.RefillCells(num2, p2);
			if (!p2)
			{
				m_reputationScroll.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}
		else
		{
			float verticalNormalizedPosition2 = m_summaryScroll.verticalNormalizedPosition;
			m_summaryScroll.RefillCells((!p2) ? m_summaryScroll.StartItemIndex : 0, p2);
			if (!p2)
			{
				m_summaryScroll.verticalNormalizedPosition = verticalNormalizedPosition2;
			}
		}
	}

	private void OnSummaryPoolObjectCreated(string p1, GameObject p2)
	{
		SBSectReputationSummaryItemUIController sBSectReputationSummaryItemUIController = GameObjectUtility.AddControllerToGameObject<SBSectReputationSummaryItemUIController>(p2);
		sBSectReputationSummaryItemUIController.Init(sBSectReputationSummaryItemUIController, p2: false);
		sBSectReputationSummaryItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(sBSectReputationSummaryItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnSummaryUIItemNeedFill));
		sBSectReputationSummaryItemUIController.EventOnGetMissionReward = OnGetMissionReward;
	}

	private void OnSummaryUIItemNeedFill(UIControllerBase p1)
	{
		SBSectReputationSummaryItemUIController sBSectReputationSummaryItemUIController = p1 as SBSectReputationSummaryItemUIController;
		if (sBSectReputationSummaryItemUIController.ItemIndex < m_processingMissions.Count)
		{
			sBSectReputationSummaryItemUIController.UpdateItem(m_processingMissions.get_Item(sBSectReputationSummaryItemUIController.ItemIndex));
		}
		else if (sBSectReputationSummaryItemUIController.ItemIndex < m_processingMissions.Count + m_completedMissionList.Count)
		{
			sBSectReputationSummaryItemUIController.UpdateItem(m_completedMissionList.get_Item(sBSectReputationSummaryItemUIController.ItemIndex - m_processingMissions.Count));
		}
	}

	private void OnReputationPoolObjectCreated(string p1, GameObject p2)
	{
		SBSectReputationItemUIController sBSectReputationItemUIController = GameObjectUtility.AddControllerToGameObject<SBSectReputationItemUIController>(p2);
		sBSectReputationItemUIController.Init(sBSectReputationItemUIController, p2: false);
		sBSectReputationItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(sBSectReputationItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnReputationUIItemNeedFill));
		sBSectReputationItemUIController.EventOnGetReward = OnGetReputationReward;
		sBSectReputationItemUIController.EventOnUnlockTip = OnUnlockTipClick;
	}

	private void OnReputationUIItemNeedFill(UIControllerBase p1)
	{
		SBSectReputationItemUIController sBSectReputationItemUIController = p1 as SBSectReputationItemUIController;
		sBSectReputationItemUIController.UpdateView(m_reputationCnfs.get_Item(sBSectReputationItemUIController.ItemIndex));
	}

	private void UpdateData()
	{
		m_reputationCnfs.Clear();
		m_processingMissions.Clear();
		m_completedMissionList.Clear();
		m_tmpMissionIds.Clear();
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = SBSectHomeUIUtil.GetCurSeasonConfig();
		if (curSeasonConfig == null)
		{
			return;
		}
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(curSeasonConfig.ID);
		if (sBSectReputationSeasonInfo != null)
		{
			foreach (KeyValuePair<int, ConfigDataSBSectReputationInfo> item in sBSectReputationSeasonInfo.ReputationLevelInfoMap)
			{
				if (item.Value.Level > 0)
				{
					m_reputationCnfs.Add(item.Value);
				}
			}
			m_reputationCnfs.Sort((ConfigDataSBSectReputationInfo p1, ConfigDataSBSectReputationInfo p2) => p1.Level - p2.Level);
		}
		m_tmpMissionIds.AddRange(curSeasonConfig.WeeklyMissionIds);
		m_tmpMissionIds.AddRange(curSeasonConfig.SeasonMissionIds);
		CommonActivityAchievementUITask.GetMissionList(m_tmpMissionIds, ref m_processingMissions, ref m_completedMissionList);
		m_processingMissions.Sort(SortProcessingMissionsFun);
		m_completedMissionList.Sort(SortCompleteMissionFun);
	}

	private int SortProcessingMissionsFun(ILBGamePlayerProcessingMissionBase p1, ILBGamePlayerProcessingMissionBase p2)
	{
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = SBSectHomeUIUtil.GetCurSeasonConfig();
		if (p1._0024ije() != p2._0024ije())
		{
			if (!p1._0024ije())
			{
				return 1;
			}
			return -1;
		}
		int num = curSeasonConfig.WeeklyMissionIds.IndexOf(p1._0024Gje().ID);
		int num2 = curSeasonConfig.WeeklyMissionIds.IndexOf(p2._0024Gje().ID);
		if (num < 0 && num2 < 0)
		{
			return p1._0024Gje().SortId - p2._0024Gje().SortId;
		}
		if (num >= 0 && num2 < 0)
		{
			return -1;
		}
		if (num2 >= 0 && num < 0)
		{
			return 1;
		}
		return p1._0024Gje().SortId - p2._0024Gje().SortId;
	}

	private int SortCompleteMissionFun(ConfigDataMissionInfo p1, ConfigDataMissionInfo p2)
	{
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = SBSectHomeUIUtil.GetCurSeasonConfig();
		int num = curSeasonConfig.WeeklyMissionIds.IndexOf(p1.ID);
		int num2 = curSeasonConfig.WeeklyMissionIds.IndexOf(p2.ID);
		if (num < 0 && num2 < 0)
		{
			return p1.SortId - p2.SortId;
		}
		if (num >= 0 && num2 < 0)
		{
			return -1;
		}
		if (num2 >= 0 && num < 0)
		{
			return 1;
		}
		return p1.SortId - p2.SortId;
	}

	private void OnGetReputationReward(ConfigDataSBSectReputationInfo p1)
	{
		if (SBSectHomeUIUtil.CanGetReputationLevelReward(p1) && EventOnClaimReputationReward != null)
		{
			EventOnClaimReputationReward();
		}
	}

	private void OnUnlockTipClick(ConfigDataSBSectReputationInfo p1, GameObject p2)
	{
		if (p1 != null && !(null == p2))
		{
			Vector3 position = p2.transform.position;
			Vector3 vector = m_tipTrans.transform.InverseTransformPoint(position);
			Transform child = m_tipTrans.transform.GetChild(0);
			m_tipTrans.SetToUIStateExtra("In");
			child.GetComponent<RectTransform>().anchoredPosition = new Vector2(vector.x, vector.y + 90f);
			m_tipTrans.transform.Find("Tips/Text").GetComponent<Text>().text = ConfigDataUtils._0024Shb(p1.UnlockDescStrKey);
		}
	}

	private void OnCloseTipBtnClick()
	{
		m_tipTrans.SetToUIStateExtra("Out");
	}

	private void OnGetMissionReward(int p1)
	{
		if (EventOnClaimMissionReward != null)
		{
			EventOnClaimMissionReward(p1);
		}
	}
}
