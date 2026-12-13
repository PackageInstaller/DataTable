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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanelInfo(bool _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			UpdateData();
			m_weeklyReputationTxt.text = projectUPlayerContext.GamePlayer._0024xDe() + "/" + projectUPlayerContext.GamePlayer._0024WDe();
			SBSectHomeUIUtil.GetReputationInfo(out var _2, out var _3, out var _4);
			bool flag = ((SBSectHomeUIUtil.GetMaxReputationLevel() <= _2) ? true : false);
			ConfigDataSBSectReputationInfo configDataSBSectReputationInfo = SBSectHomeUIUtil.LevelToReputationCnf(_2);
			ConfigDataSBSectReputationInfo configDataSBSectReputationInfo2 = (flag ? configDataSBSectReputationInfo : SBSectHomeUIUtil.LevelToReputationCnf(_2 + 1));
			m_progressCtrl.SetToUIStateExtra(flag ? "Max" : "Level");
			m_progress.fillAmount = (float)_3 * 1f / (float)_4;
			m_reputationTxt.text = _3 + "/" + _4;
			m_curLvTxt.text = string.Format("{0}·{1}", (configDataSBSectReputationInfo != null) ? ConfigDataUtils._0024MGb(configDataSBSectReputationInfo.NameStrKey) : string.Empty, (configDataSBSectReputationInfo != null) ? ConfigDataUtils._0024MGb(configDataSBSectReputationInfo.LevelNameStrKey) : "n");
			m_nextLvTxt.text = string.Format("{0}·{1}", (configDataSBSectReputationInfo2 != null) ? ConfigDataUtils._0024MGb(configDataSBSectReputationInfo2.NameStrKey) : string.Empty, (configDataSBSectReputationInfo2 != null) ? ConfigDataUtils._0024MGb(configDataSBSectReputationInfo2.LevelNameStrKey) : "n");
			SBSectHomeUIUtil.AttachHallPrefab(m_hallDummy);
			SBSectHomeUIUtil.AttachPlaquePrefab(m_plaqueDummy);
			if (_1)
			{
				m_summaryScroll.totalCount = m_processingMissions.Count + m_completedMissionList.Count;
				m_reputationScroll.totalCount = m_reputationCnfs.Count;
				ChangeViewTo(0, _1: true);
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

	private void ChangeViewTo(int _1, bool _1 = false)
	{
		m_curViewType = _1;
		m_switchCtrl.SetToUIStateExtra((_1 == 0) ? "Reputation" : "Summary", _1: false, _1);
		if (_1)
		{
			m_summaryScroll.transform.parent.SetActiveSafely(_1 == 1);
			m_reputationScroll.transform.parent.SetActiveSafely(_1 == 0);
		}
		m_reputationBtnCtrl.SetToUIStateExtra((_1 == 0) ? "Select" : "Normal");
		m_summaryBtnCtrl.SetToUIStateExtra((_1 == 0) ? "Normal" : "Select");
		if (_1 == 0)
		{
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			float verticalNormalizedPosition = m_reputationScroll.verticalNormalizedPosition;
			int num = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024UDe() : 0);
			int num2 = ((!_1) ? m_reputationScroll.StartItemIndex : 0);
			if (_1)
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
			m_reputationScroll.RefillCells(num2, _1);
			if (!_1)
			{
				m_reputationScroll.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}
		else
		{
			float verticalNormalizedPosition2 = m_summaryScroll.verticalNormalizedPosition;
			m_summaryScroll.RefillCells((!_1) ? m_summaryScroll.StartItemIndex : 0, _1);
			if (!_1)
			{
				m_summaryScroll.verticalNormalizedPosition = verticalNormalizedPosition2;
			}
		}
	}

	private void OnSummaryPoolObjectCreated(string _1, GameObject _1)
	{
		SBSectReputationSummaryItemUIController sBSectReputationSummaryItemUIController = GameObjectUtility.AddControllerToGameObject<SBSectReputationSummaryItemUIController>(_1);
		sBSectReputationSummaryItemUIController.Init(sBSectReputationSummaryItemUIController, _1: false);
		sBSectReputationSummaryItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(sBSectReputationSummaryItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnSummaryUIItemNeedFill));
		sBSectReputationSummaryItemUIController.EventOnGetMissionReward = OnGetMissionReward;
	}

	private void OnSummaryUIItemNeedFill(UIControllerBase _1)
	{
		SBSectReputationSummaryItemUIController sBSectReputationSummaryItemUIController = _1 as SBSectReputationSummaryItemUIController;
		if (sBSectReputationSummaryItemUIController.ItemIndex < m_processingMissions.Count)
		{
			sBSectReputationSummaryItemUIController.UpdateItem(m_processingMissions.get_Item(sBSectReputationSummaryItemUIController.ItemIndex));
		}
		else if (sBSectReputationSummaryItemUIController.ItemIndex < m_processingMissions.Count + m_completedMissionList.Count)
		{
			sBSectReputationSummaryItemUIController.UpdateItem(m_completedMissionList.get_Item(sBSectReputationSummaryItemUIController.ItemIndex - m_processingMissions.Count));
		}
	}

	private void OnReputationPoolObjectCreated(string _1, GameObject _1)
	{
		SBSectReputationItemUIController sBSectReputationItemUIController = GameObjectUtility.AddControllerToGameObject<SBSectReputationItemUIController>(_1);
		sBSectReputationItemUIController.Init(sBSectReputationItemUIController, _1: false);
		sBSectReputationItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(sBSectReputationItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnReputationUIItemNeedFill));
		sBSectReputationItemUIController.EventOnGetReward = OnGetReputationReward;
		sBSectReputationItemUIController.EventOnUnlockTip = OnUnlockTipClick;
	}

	private void OnReputationUIItemNeedFill(UIControllerBase _1)
	{
		SBSectReputationItemUIController sBSectReputationItemUIController = _1 as SBSectReputationItemUIController;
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
			m_reputationCnfs.Sort((ConfigDataSBSectReputationInfo configDataSBSectReputationInfo, ConfigDataSBSectReputationInfo configDataSBSectReputationInfo2) => configDataSBSectReputationInfo.Level - configDataSBSectReputationInfo2.Level);
		}
		m_tmpMissionIds.AddRange(curSeasonConfig.WeeklyMissionIds);
		m_tmpMissionIds.AddRange(curSeasonConfig.SeasonMissionIds);
		CommonActivityAchievementUITask.GetMissionList(m_tmpMissionIds, ref m_processingMissions, ref m_completedMissionList);
		m_processingMissions.Sort(SortProcessingMissionsFun);
		m_completedMissionList.Sort(SortCompleteMissionFun);
	}

	private int SortProcessingMissionsFun(ILBGamePlayerProcessingMissionBase _1, ILBGamePlayerProcessingMissionBase _1)
	{
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = SBSectHomeUIUtil.GetCurSeasonConfig();
		if (_1._0024tHe() != _1._0024tHe())
		{
			if (!_1._0024tHe())
			{
				return 1;
			}
			return -1;
		}
		int num = curSeasonConfig.WeeklyMissionIds.IndexOf(_1._0024RHe().ID);
		int num2 = curSeasonConfig.WeeklyMissionIds.IndexOf(_1._0024RHe().ID);
		if (num < 0 && num2 < 0)
		{
			return _1._0024RHe().SortId - _1._0024RHe().SortId;
		}
		if (num >= 0 && num2 < 0)
		{
			return -1;
		}
		if (num2 >= 0 && num < 0)
		{
			return 1;
		}
		return _1._0024RHe().SortId - _1._0024RHe().SortId;
	}

	private int SortCompleteMissionFun(ConfigDataMissionInfo _1, ConfigDataMissionInfo _1)
	{
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = SBSectHomeUIUtil.GetCurSeasonConfig();
		int num = curSeasonConfig.WeeklyMissionIds.IndexOf(_1.ID);
		int num2 = curSeasonConfig.WeeklyMissionIds.IndexOf(_1.ID);
		if (num < 0 && num2 < 0)
		{
			return _1.SortId - _1.SortId;
		}
		if (num >= 0 && num2 < 0)
		{
			return -1;
		}
		if (num2 >= 0 && num < 0)
		{
			return 1;
		}
		return _1.SortId - _1.SortId;
	}

	private void OnGetReputationReward(ConfigDataSBSectReputationInfo _1)
	{
		if (SBSectHomeUIUtil.CanGetReputationLevelReward(_1) && EventOnClaimReputationReward != null)
		{
			EventOnClaimReputationReward();
		}
	}

	private void OnUnlockTipClick(ConfigDataSBSectReputationInfo _1, GameObject _1)
	{
		if (_1 != null && !(null == _1))
		{
			Vector3 position = _1.transform.position;
			Vector3 vector = m_tipTrans.transform.InverseTransformPoint(position);
			Transform child = m_tipTrans.transform.GetChild(0);
			m_tipTrans.SetToUIStateExtra("In");
			child.GetComponent<RectTransform>().anchoredPosition = new Vector2(vector.x, vector.y + 90f);
			m_tipTrans.transform.Find("Tips/Text").GetComponent<Text>().text = ConfigDataUtils._0024MGb(_1.UnlockDescStrKey);
		}
	}

	private void OnCloseTipBtnClick()
	{
		m_tipTrans.SetToUIStateExtra("Out");
	}

	private void OnGetMissionReward(int _1)
	{
		if (EventOnClaimMissionReward != null)
		{
			EventOnClaimMissionReward(_1);
		}
	}
}
