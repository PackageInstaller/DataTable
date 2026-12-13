using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using IngameDebugConsole;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CTriditionalStyleMainUITask(string _1) : UITask(typeof(CTriditionalStyleMainUITask).Name)
{
	private int m_entryId;

	private CTriditionalStyleEntryInfo m_entryInfo;

	private CTriditionalStyleMainUIController m_mainCtrl;

	private CTriditionalStyleRankUIController m_rankCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "CTriditionalStyleMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoPrefab_ABS/SanGuoUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CTriditionalStyleRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/AbyssOfSoulRankUIPrefab_01.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CTriditionalStyleMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CTriditionalStyleMainUIController"),
			m_ctrlName = "CTriditionalStyleMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CTriditionalStyleRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CTriditionalStyleRankUIController"),
			m_ctrlName = "CTriditionalStyleRankUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("gfui", "国风玩法主界面", new string[] { })]
	public static CTriditionalStyleMainUITask StartUITask(UIIntent _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "CTriditionalStyleMainUITask");
		uIIntentReturnable.SetParam("EntryId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as CTriditionalStyleMainUITask;
	}

	private void ExtractParams(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_entryId = _1.GetStructParam<int>("EntryId");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParams(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractParams(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryInfo = GameStaticVar.gamePlayer._0024egD(m_entryId);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CTriditionalStyleMainUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnReturnBtnClick = OnReturnBtnClick;
			m_mainCtrl.ActionOnTaskClick = OnTaskClick;
			m_mainCtrl.ActionOnRankingClick = OnRankingClick;
			m_mainCtrl.ActionOnLevelClick = OnLevelClick;
			m_mainCtrl.ActionOnPeizhuangClick = OnPeizhuangClick;
		}
		m_rankCtrl = m_uiCtrlArray[1] as CTriditionalStyleRankUIController;
		if (m_rankCtrl != null)
		{
			m_rankCtrl.ActionOnCloseBtnClick = OnRankCloseBtnClick;
			m_rankCtrl.ActionOnPlayerItemClick = OnRankItemPlayerImgBtnClick;
			m_rankCtrl.ActionOnQueryLevelPassInfo = OnQueryCompletedInfo;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_rankCtrl.HideCompletedLevelInfo();
		m_mainCtrl.ShowUI(m_entryInfo, flag);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		CTriditionalStyleUtil.UpdateRedPoint();
		CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_CTriditionalStyleInfinityDamage, m_entryInfo.Id);
	}

	private void OnReturnBtnClick()
	{
		m_mainCtrl.CloseUI(() =>
		{
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnTaskClick()
	{
		CommonActivityAchievementUITask.StartUITask(CurrentIntent, MissionType.MissionType_CTriditionalStyle, CTriditionalStyleUtil.UpdateRedPoint);
	}

	private void OnRankingClick()
	{
		ShowOrHideLayer(_1: true, m_layerArray[1]);
		m_rankCtrl.ShowUI(m_entryInfo.Id);
	}

	private void OnPeizhuangClick()
	{
		EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_CTriditionalStyle, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnRankCloseBtnClick()
	{
		m_rankCtrl.HideCompletedLevelInfo();
		m_rankCtrl.CloseUI(() =>
		{
			ShowOrHideLayer(_1: false, m_layerArray[1]);
		});
	}

	private void OnLevelClick(int _1)
	{
		int num = 0;
		if (!GameStaticVar.gamePlayer._0024EgD(m_entryInfo.Id, _1, num, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		new CTriditionalStyleStartBattleNetTask(m_entryInfo.Id, _1).Send((CTriditionalStyleStartBattleNetTask cTriditionalStyleStartBattleNetTask) =>
		{
			if (cTriditionalStyleStartBattleNetTask.Result == 0)
			{
				ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(_1);
				Singleton<BattleManager>.Instance.StartBattle(configDataCTriditionalStyleLevelInfo.BattleSceneId);
				BattleStaticVar.PreIntent = CurrentIntent;
			}
		});
	}

	private void OnRankItemPlayerImgBtnClick(int _1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(RankingListType.RankingListType_CTriditionalStyleInfinityDamage, _1, m_entryInfo.Id);
		if (playerSummaryInfo == null)
		{
			Debug.LogError($"CTriditionalStyleRankUIController {RankingListType.RankingListType_CTriditionalStyleInfinityDamage} PlayerClick userSummary Error index={_1}");
		}
		else
		{
			if (playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024PeD())
			{
				return;
			}
			PlayerSimpleInfoUITask.ShowPlayerSimpleInfoWithNet(playerSummaryInfo.UserId, Vector3.zero, PostionType.Left, m_currIntent, PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Friend, () =>
			{
				if (UIManager.Instance.FindUITaskWithName(typeof(PlayerSimpleInfoUITask).Name) is PlayerSimpleInfoUITask playerSimpleInfoUITask)
				{
					playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
					playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
				}
			});
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, _1.UserId);
	}

	private void OnQueryCompletedInfo(RankingListPlayerInfo _1)
	{
		if (_1 == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			return;
		}
		if (_1.Score == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			return;
		}
		CTriditionalStyleCompletedInfoQueryNetTask queryNetTask = new CTriditionalStyleCompletedInfoQueryNetTask(_1.UserSummary.UserId, m_entryInfo.Id);
		queryNetTask.Send(delegate
		{
			if (queryNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			}
			else
			{
				m_rankCtrl.ShowCompletedLevelInfo(queryNetTask.CompletedInfo.CharInfos);
			}
		});
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_ZhaoYun");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
