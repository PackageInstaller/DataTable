using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectRankUIController : UIControllerBase
{
	public Action<int> EventOnPlayerItemClick;

	private int m_curViewType = -1;

	private GameObjectPool<SBSectRankRewardItemUIController> m_rewardPool;

	private List<ConfigDataSelfBuildSectWeekRankRewardInfo> m_reputationRewardLst = new List<ConfigDataSelfBuildSectWeekRankRewardInfo>();

	private List<ConfigDataSelfBuildSectSeasonRankRewardInfo> m_rankRewardLst = new List<ConfigDataSelfBuildSectSeasonRankRewardInfo>();

	private List<SBSectRankListUserSummaryInfo> m_rankList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/Down", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchCtrl;

	[AutoBind("./Detail/BGImages/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/ToggleGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./Detail/ToggleGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankRewardBtn;

	[AutoBind("./Detail/ToggleGroup/Item2/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reputationRewardBtn;

	[AutoBind("./Detail/ToggleGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankBtnCtrl;

	[AutoBind("./Detail/ToggleGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankRewardBtnCtrl;

	[AutoBind("./Detail/ToggleGroup/Item2/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reputationRewardBtnCtrl;

	[AutoBind("./Detail/Down/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefabParent;

	[AutoBind("./Detail/Down/Scroll2", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_rankScroll;

	[AutoBind("./Detail/Down/Scroll2", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_rankPool;

	[AutoBind("./Detail/Down/Scroll1", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_rewardScroll;

	[AutoBind("./Detail/Down/Prefab/Item01", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardPrefab;

	[AutoBind("./Detail/Up/IconGroup/HallDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hallDummy;

	[AutoBind("./Detail/Up/IconGroup/PlaqueDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_plaqueDummy;

	[AutoBind("./Detail/Up/ItemGroup/Item1/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankTxt;

	[AutoBind("./Detail/Up/ItemGroup/Item2/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardPool = new GameObjectPool<SBSectRankRewardItemUIController>();
		m_rewardPool.Setup(m_rewardPrefab.gameObject, m_rewardScroll.content.gameObject);
		m_rankPool.CreatePools();
		m_rankPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_rankBtn.OnClick.AddListener(OnRankBtnClick);
		m_rankRewardBtn.OnClick.AddListener(OnRankRewardBtnClick);
		m_reputationRewardBtn.OnClick.AddListener(OnReputationBtnClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1, int p2, List<SBSectRankListUserSummaryInfo> p3)
	{
		m_rankList = p3;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int num = p2;
			m_forceTxt.text = projectUPlayerContext.GamePlayer._0024yEe().ToString();
			m_rankTxt.text = ((num != int.MaxValue && num != 0) ? num.ToString() : ConfigDataUtils._0024thb(StringTableId.StringTableId_NotInRank));
			SBSectHomeUIUtil.AttachHallPrefab(m_hallDummy);
			SBSectHomeUIUtil.AttachPlaquePrefab(m_plaqueDummy);
			if (p1)
			{
				UpdataData();
				m_rankScroll.totalCount = ((m_rankList != null) ? m_rankList.Count : 0);
				ChangeViewTo(0, p2: true);
			}
			else
			{
				ChangeViewTo(m_curViewType);
			}
		}
	}

	private void ChangeViewTo(int p1, bool p2 = false)
	{
		m_curViewType = p1;
		m_switchCtrl.SetToUIStateExtra(p1 switch
		{
			1 => "RankReward", 
			0 => "PowerRank", 
			_ => "PowerReward", 
		});
		m_rankBtnCtrl.SetToUIStateExtra((p1 == 0) ? "Normal" : "Gray");
		m_rankRewardBtnCtrl.SetToUIStateExtra((p1 == 1) ? "Normal" : "Gray");
		m_reputationRewardBtnCtrl.SetToUIStateExtra((p1 == 2) ? "Normal" : "Gray");
		if (p1 == 0)
		{
			float verticalNormalizedPosition = m_rankScroll.verticalNormalizedPosition;
			m_rankScroll.RefillCells((!p2) ? m_rankScroll.StartItemIndex : 0, p2);
			if (!p2)
			{
				m_rankScroll.verticalNormalizedPosition = verticalNormalizedPosition;
			}
			return;
		}
		m_rewardPool.Deactive();
		bool p3 = false;
		if (p1 == 1)
		{
			for (int i = 0; i < m_rankRewardLst.Count; i++)
			{
				m_rewardPool.Allocate(out p3).UpdateView(m_rankRewardLst.get_Item(i), i);
			}
		}
		else
		{
			for (int j = 0; j < m_reputationRewardLst.Count; j++)
			{
				m_rewardPool.Allocate(out p3).UpdateView(m_reputationRewardLst.get_Item(j), j);
			}
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		SBSectRankItemUIController sBSectRankItemUIController = GameObjectUtility.AddControllerToGameObject<SBSectRankItemUIController>(p2);
		sBSectRankItemUIController.Init(sBSectRankItemUIController);
		sBSectRankItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(sBSectRankItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		sBSectRankItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(sBSectRankItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnUIItemClick));
	}

	private void OnUIItemNeedFill(UIControllerBase p1)
	{
		SBSectRankItemUIController sBSectRankItemUIController = p1 as SBSectRankItemUIController;
		sBSectRankItemUIController.UpdateView(m_rankList.get_Item(sBSectRankItemUIController.ItemIndex));
	}

	private void OnUIItemClick(UIControllerBase p1)
	{
		SBSectRankItemUIController sBSectRankItemUIController = p1 as SBSectRankItemUIController;
		if (EventOnPlayerItemClick != null)
		{
			EventOnPlayerItemClick(sBSectRankItemUIController.ItemIndex);
		}
	}

	private void OnRankBtnClick()
	{
		if (m_curViewType != 0)
		{
			ChangeViewTo(0);
		}
	}

	private void OnRankRewardBtnClick()
	{
		if (m_curViewType != 1)
		{
			ChangeViewTo(1);
		}
	}

	private void OnReputationBtnClick()
	{
		if (m_curViewType != 2)
		{
			ChangeViewTo(2);
		}
	}

	private void UpdataData()
	{
		m_reputationRewardLst.Clear();
		m_rankRewardLst.Clear();
		Dictionary<int, ConfigDataSelfBuildSectSeasonRankRewardInfo> allConfigDataSelfBuildSectSeasonRankRewardInfo = ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectSeasonRankRewardInfo();
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectWeekRankRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectWeekRankRewardInfo())
		{
			m_reputationRewardLst.Add(item.Value);
		}
		m_reputationRewardLst.Sort((ConfigDataSelfBuildSectWeekRankRewardInfo p1, ConfigDataSelfBuildSectWeekRankRewardInfo p2) => p2.ForceRange - p1.ForceRange);
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectSeasonRankRewardInfo> item2 in allConfigDataSelfBuildSectSeasonRankRewardInfo)
		{
			if (item2.Value.RewardMailTemplateId >= 1)
			{
				m_rankRewardLst.Add(item2.Value);
			}
		}
		m_rankRewardLst.Sort((ConfigDataSelfBuildSectSeasonRankRewardInfo p1, ConfigDataSelfBuildSectSeasonRankRewardInfo p2) => p1.ID - p2.ID);
	}
}
