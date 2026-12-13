using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryHallOfFameUITask(string _1) : UITask(typeof(CelebrifyStoryHallOfFameUITask).Name)
{
	private CelebrifyStoryHallOfFameUICtrl m_mainCtrl;

	public CelebrifyStoryOriginPropType m_rankType;

	private int m_entryId;

	private RankingListInfo m_playerInfo;

	private List<CelebrityStoryBattleCompletedInfo> m_rankListInfo = new List<CelebrityStoryBattleCompletedInfo>();

	public const int CelebrityStoryRankListCount = 5;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CelebrifyStoryHallOfFameUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/LiBai_ABS/LiBaiMingRenTangUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CelebrifyStoryHallOfFameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CelebrifyStoryHallOfFameUICtrl"),
			m_ctrlName = "CelebrifyStoryHallOfFameUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CelebrifyStoryHallOfFameUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CelebrifyStoryHallOfFameUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is CelebrifyStoryHallOfFameUITask result))
		{
			Debug.LogError("start CelebrifyStoryHallOfFameUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(CelebrifyStoryHallOfFameUITask).Name, _1: false) is CelebrifyStoryHallOfFameUITask celebrifyStoryHallOfFameUITask)
		{
			celebrifyStoryHallOfFameUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
		m_entryId = GameStaticVar.gamePlayer._0024KLD();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick -= OnQuitBtnClick;
			m_mainCtrl.EventOnBackRankClick -= OnBackRankListBtnClick;
			m_mainCtrl.EventOnRankListTypeBtnClick -= OnRankListBtnClick;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void OnTick()
	{
		base.OnTick();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CelebrifyStoryHallOfFameUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick += OnQuitBtnClick;
			m_mainCtrl.EventOnBackRankClick += OnBackRankListBtnClick;
			m_mainCtrl.EventOnRankListTypeBtnClick += OnRankListBtnClick;
		}
		m_entryId = GameStaticVar.gamePlayer._0024KLD();
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			Debug.LogError("CelebrifyStoryHallOfFameUITask UpdateView m_mainCtrl = null");
			return;
		}
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_playerInfo, m_rankListInfo, m_rankType, flag);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnClick()
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnBackRankListBtnClick()
	{
		m_rankType = CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow;
		UpdateView();
	}

	private void OnRankListBtnClick(CelebrifyStoryOriginPropType _1)
	{
		if (_1 > CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin)
		{
			m_rankType = _1;
			int num = CelebrityStoryBattleCompletedInfo._0024kFb(m_entryId, (int)m_rankType);
			RankingListHelper._0024Ykb(RankingListType.RankingListType_CelebrityStoryScore, num);
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_CelebrityStoryScore, num, OnRankTaskReturn);
		}
	}

	private void OnRankTaskReturn(bool _1)
	{
		if (!_1)
		{
			Debug.LogError("OnRankListBtnClick OnRankTaskReturn Error");
			return;
		}
		int num = CelebrityStoryBattleCompletedInfo._0024kFb(m_entryId, (int)m_rankType);
		string text = RankingListHelper._0024Ykb(RankingListType.RankingListType_CelebrityStoryScore, num);
		m_playerInfo = GameStaticVar.gamePlayer._0024Lzd(text);
		if (m_playerInfo == null || m_playerInfo.PlayerList == null || m_playerInfo.PlayerList.Count == 0)
		{
			Debug.LogWarning("m_playerInfo PlayerList Null");
			m_rankType = CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow;
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleRankNoRecordTip);
			return;
		}
		List<string> list = new List<string>();
		int reqCount = ((5 < m_playerInfo.PlayerList.Count) ? 5 : m_playerInfo.PlayerList.Count);
		for (int i = 0; i < reqCount; i++)
		{
			list.Add(m_playerInfo.PlayerList.get_Item(i).UserSummary.UserId.ToString());
		}
		new CelebrityStoryBattleRecordInfoReqNetTask(m_entryId, m_rankType, list).Send((CelebrityStoryBattleRecordInfoReqNetTask celebrityStoryBattleRecordInfoReqNetTask) =>
		{
			if (celebrityStoryBattleRecordInfoReqNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(celebrityStoryBattleRecordInfoReqNetTask.Result);
			}
			else if (celebrityStoryBattleRecordInfoReqNetTask.BattleCompletedInfoList.Count == reqCount)
			{
				m_rankListInfo = celebrityStoryBattleRecordInfoReqNetTask.BattleCompletedInfoList;
				UpdateView();
			}
		});
	}
}
