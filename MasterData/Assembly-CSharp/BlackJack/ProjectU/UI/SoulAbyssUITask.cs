using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public sealed class SoulAbyssUITask(string _1) : UITask(typeof(SoulAbyssUITask).Name)
{
	private readonly AbysslChallengeLevelCompletedInfo m_emptyCompletedInfo = new AbysslChallengeLevelCompletedInfo();

	private SoulAbyssGroupInfo m_currentAbyssGroupInfo;

	private SoulAbyssUIController m_mainCtrl;

	private SoulAbyssRaidUIController m_raidCtrl;

	private readonly RankingListType m_rankingListType = RankingListType.RankingListType_AbysslChallengeDamage;

	private RankingListInfo m_rankingListInfo;

	public static readonly int SweepExchangeTicketId = 402024910;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "SoulAbyssUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/AbyssOfSoulMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SoulAbyssRaidUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/AbyssRaidUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulAbyssUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulAbyssUIController"),
			m_ctrlName = "SoulAbyssUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SoulAbyssRaidUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulAbyssRaidUIController"),
			m_ctrlName = "SoulAbyssRaidUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulAbyssUITask StartTask(UIIntent _1, int _1 = -1, List<BagItem> _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulAbyssUITask).Name);
		uIIntentReturnable.SetParam("levelId", _1);
		uIIntentReturnable.SetParam("rewards", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is SoulAbyssUITask result))
		{
			Debug.LogError("start SoulAbyssUITask error! ");
			return null;
		}
		return result;
	}

	public static bool IsSoulAbyssLevelsOpen(int _1 = -1, bool _1 = true)
	{
		List<SoulAbyssGroupInfo> openedGroupInfos = GetOpenedGroupInfos();
		bool flag = ((_1 > 0) ? (openedGroupInfos.FindIndex((SoulAbyssGroupInfo soulAbyssGroupInfo) => soulAbyssGroupInfo.LevelId == _1 && soulAbyssGroupInfo.AbyssChangeLevel._0024tEE()) >= 0) : (openedGroupInfos.Count > 0));
		if (!flag & _1)
		{
			TipWindowUITask.ShowTipWindow(12300, TipWindowUITask.TipType.Normal);
		}
		return flag;
	}

	public override void InitlizeBeforeManagerStartIt()
	{
		base.InitlizeBeforeManagerStartIt();
		RegisterModesDefine("Default", "Rank");
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && m_currentAbyssGroupInfo != null)
		{
			return;
		}
		List<SoulAbyssGroupInfo> openedGroupInfos = GetOpenedGroupInfos();
		if (openedGroupInfos == null || openedGroupInfos.Count == 0)
		{
			Debug.LogError("Opened GroupInfos is empty!");
			return;
		}
		UIIntentCustom uIIntentCustom = CurrentIntent as UIIntentCustom;
		int startLevelId = uIIntentCustom.GetStructParam<int>("levelId");
		int num = openedGroupInfos.FindIndex((SoulAbyssGroupInfo soulAbyssGroupInfo) => soulAbyssGroupInfo.LevelId == startLevelId);
		SetCurrentAbyssGroupInfo((num >= 0) ? openedGroupInfos.get_Item(num) : openedGroupInfos.get_Item(0), _1: true);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		CollectHeadIconRes(GameStaticVar.gamePlayer._0024XdD(), list);
		if (m_rankingListInfo != null && m_rankingListInfo.PlayerList != null)
		{
			foreach (RankingListPlayerInfo player in m_rankingListInfo.PlayerList)
			{
				CollectHeadIconRes(player.UserSummary.HeadIcon, list);
			}
		}
		return list;
	}

	private void CollectHeadIconRes(long _1, List<string> _1)
	{
		_1.Add(UIUtility.GetHeadSmallIconNameByHeadIcon(_1));
		_1.Add(UIUtility.GetHeadRarityPathByHeadIcon(_1));
		_1.Add(UIUtility.GetPlayerHeadFrameName(HeadIconTools.GetHeadFrame(_1)));
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShowAnim();
			if (m_currentAbyssGroupInfo.AbyssChangeLevel._0024kEE() && SoulAbyssUtility.NeedTipRankReset())
			{
				SoulAbyssUtility.SetRankResetData();
				MessageBox.Show(StringTableId.StringTableId_SoulAbyssRecordChangeTip, null, null);
			}
		}
		if (m_currentAbyssGroupInfo != null)
		{
			m_mainCtrl.UpdateView(m_currentAbyssGroupInfo);
			TryShowReward();
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		if (m_currentAbyssGroupInfo == null)
		{
			TipWindowUITask.ShowTipWindow(12300, TipWindowUITask.TipType.Normal);
			Stop();
			ReturnPrevUITask();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as SoulAbyssUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnLevelChange = OnLevelChange;
			m_mainCtrl.ActionOnRankBtnClicked = OnRankBtnClick;
			m_mainCtrl.ActionOnChallengeBtnClicked = OnChallengeBtnClick;
			m_mainCtrl.ActionOnSweepBtnClicked = OnSweepBtnClick;
			m_mainCtrl.actionOnReturnBtnClicked = OnReturnBtnClick;
			m_mainCtrl.ActionOnSweepAddBtnClick = ShowExchangePanel;
			m_mainCtrl.ActionOnExchangeSweepTicket = OnExchangeSweepTicketConfirm;
			m_mainCtrl.ActionOnTicketItemClick = OnSweepTicketItemClick;
			m_mainCtrl.actionOnExplainBtnClicked = OnExplainBtnClicked;
			m_mainCtrl.SetButtonClickListener("m_mainButton", delegate
			{
				QuickEnterUITask.SetBelongUITask(this);
			});
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorBtn", OnEquipSeparatorBtnClick);
		}
		m_raidCtrl = m_uiCtrlArray[1] as SoulAbyssRaidUIController;
		if (m_raidCtrl != null)
		{
			SoulAbyssRaidUIController raidCtrl = m_raidCtrl;
			raidCtrl.ActionOnConfirmResult = (Action<bool>)Delegate.Combine(raidCtrl.ActionOnConfirmResult, new Action<bool>(OnSweepRaidPanelOperated));
		}
	}

	private void TryShowReward()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		List<BagItem> classParam = uIIntentCustom.GetClassParam<List<BagItem>>("rewards");
		if (classParam != null)
		{
			uIIntentCustom.RemoveParam("rewards");
			if (classParam.Count > 0)
			{
				ShowRewardUITask.StartUITask(classParam);
			}
		}
	}

	private void ShowExchangePanel()
	{
		if (State == TaskState.Running)
		{
			int num = GameStaticVar.gamePlayer._0024uAD();
			int num2 = GameStaticVar.gamePlayer._0024UAD();
			int num3 = num - num2;
			if (num3 <= 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SweepTimesFull);
			}
			else
			{
				m_mainCtrl.ShowSweepAddPanel(SweepExchangeTicketId, ItemType.ItemType_Item, num3);
			}
		}
	}

	private void OnExchangeSweepTicketConfirm(int _1)
	{
		m_mainCtrl.CloseSweepAddPanel();
		if (_1 <= 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(SweepExchangeTicketId);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ItemNotEnough), ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey)));
			return;
		}
		if (!GameStaticVar.gamePlayer._0024yAD(_1, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			m_mainCtrl.CloseSweepAddPanel();
		}
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(SweepExchangeTicketId, ItemType.ItemType_Item, _1);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			m_mainCtrl.RefreshResourceGroup();
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SweepTimesAlreadySupplement);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
			}
		};
		itemUseNetTask.Start();
	}

	private void OnSweepTicketItemClick()
	{
		ItemGetApproachUITask.StartUITask(ItemType.ItemType_Item, SweepExchangeTicketId, CurrentIntent);
	}

	private void OnReturnBtnClick()
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnLevelChange(int _1)
	{
		(m_currIntent as UIIntentCustom).SetParam("levelId", _1);
		SoulAbyssGroupInfo soulAbyssGroupInfo = Singleton<UnchartedManager>.Instance.GetGroupList(GameFunctionType.GameFunctionType_AbysslChallenge).Cast<SoulAbyssGroupInfo>().ToList()
			.Find((SoulAbyssGroupInfo soulAbyssGroupInfo2) => soulAbyssGroupInfo2.LevelConfig.ID == _1 && soulAbyssGroupInfo2.isOpened);
		if (soulAbyssGroupInfo != null)
		{
			SetCurrentAbyssGroupInfo(soulAbyssGroupInfo);
			StartUpdatePipeLine(m_currIntent);
		}
	}

	private void OnSweepBtnClick()
	{
		if (m_currentAbyssGroupInfo.isOpened && m_currentAbyssGroupInfo.AbyssChangeLevel._0024HEE() != AbysslChallengeType.AbysslChallengeType_Hard && SceneManager.Instance.PushLayer(m_layerArray[1]))
		{
			bool flag = GameStaticVar.gamePlayer._0024abD(m_currentAbyssGroupInfo.AbyssChangeLevel._0024iEE(), 1, out var _);
			int sweepEnergy = m_currentAbyssGroupInfo.AbyssChangeLevel._0024rEE().SweepEnergy;
			m_raidCtrl.Show(m_currentAbyssGroupInfo.AbyssChangeLevel._0024ZaD(), sweepEnergy, GetSweepRewardInfo(), flag);
		}
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase _1)
	{
		EquipSeparatorMainUITask.StartUITask(m_currentAbyssGroupInfo.LevelConfig.ESType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnSweepRaidPanelOperated(bool _1)
	{
		m_raidCtrl.Close(() =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
		if (!_1)
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024abD(m_currentAbyssGroupInfo.LevelId, 1, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		int prevBagSoulCount = GameStaticVar.gamePlayer._0024McD<SoulItemInfo>().Count();
		SoulAbyssSweepNetTask netTask = new SoulAbyssSweepNetTask(m_currentAbyssGroupInfo.LevelId, 1);
		netTask.EventOnStop += delegate
		{
			if (netTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(netTask.Result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				collection.CollectFromTaskAfterReceive(netTask);
				SweepResultUITask.StartSweepTask(SweepResultUITask.ESweepType.SoulAbyss, m_currentAbyssGroupInfo.LevelId, collection, null, (bool flag) =>
				{
					Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
					m_mainCtrl.RefreshResourceGroup();
					if (flag && GameStaticVar.gamePlayer._0024McD<SoulItemInfo>().Count() > prevBagSoulCount)
					{
						BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
					}
				});
			}
		};
		netTask.Start();
	}

	private void OnChallengeBtnClick()
	{
		if (!GameStaticVar.gamePlayer._0024YAD(m_currentAbyssGroupInfo.LevelId, out var ))
		{
			if ( == 12306)
			{
				foreach (ConditionInfo levelConfigCondition in m_currentAbyssGroupInfo.LevelConfig.Conditions)
				{
					if (levelConfigCondition.CondType == ConditionType.ConditionType_AbysslChallengeDamageStage && !GameStaticVar.gamePlayer._0024JkD(levelConfigCondition, out ))
					{
						string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_AbyssChallengeConditionStageLess);
						IAbysslChallengeLevel abysslChallengeLevel = GameStaticVar.gamePlayer._0024tAD<IAbysslChallengeLevel>(levelConfigCondition.P1);
						TipWindowUITask.ShowTipWindow(string.Format(arg1: abysslChallengeLevel._0024QEE().ToList().Find((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => configDataAbysslChallengeDamageInfo.StageIndex == levelConfigCondition.P2)
							.StageDamage, format: format, arg0: abysslChallengeLevel._0024rEE().Name));
						break;
					}
				}
				return;
			}
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
		}
		else if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.AbyssChallengeFirstPassRewardTip, MessageBox.MaskExpireType.ThisWeek))
		{
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulAbyssChallengeRewardTip);
			string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotHintThisWeek);
			MessageBox.Show(text, EnterChallengeBattle, null, (bool flag) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.AbyssChallengeFirstPassRewardTip, !flag, MessageBox.MaskExpireType.ThisWeek);
			}, text2);
		}
		else
		{
			EnterChallengeBattle();
		}
	}

	private void EnterChallengeBattle()
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, m_currentAbyssGroupInfo.LevelConfig.BattleSceneId))
		{
			return;
		}
		SoulAbyssBattleStartNetTask netTask = new SoulAbyssBattleStartNetTask(m_currentAbyssGroupInfo.LevelId);
		netTask.EventOnStop += delegate
		{
			if (netTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(netTask.Result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				Singleton<BattleManager>.Instance.StartBattle(m_currentAbyssGroupInfo.LevelConfig.BattleSceneId);
			}
		};
		BattleResultAbyssChallenge.RegisterReturnUIOnBattleFinish(m_currIntent);
		netTask.Start();
	}

	private void OnExplainBtnClicked()
	{
		FunctionDescUITask.StartTask(UnchartedUIUtility.AdaptGameFunctionType(SecretsCopyType.SecretsCopyType_AbyssChallenge));
	}

	private void OnRankBtnClick()
	{
		SoulAbyssRankUITask.StartUITask(m_currIntent, m_currentAbyssGroupInfo.LevelId);
	}

	private static List<SoulAbyssGroupInfo> GetOpenedGroupInfos()
	{
		Singleton<UnchartedManager>.Instance.UpdateState(GameFunctionType.GameFunctionType_AbysslChallenge);
		IEnumerable<SoulAbyssGroupInfo> enumerable = Singleton<UnchartedManager>.Instance.GetGroupList(GameFunctionType.GameFunctionType_AbysslChallenge).Cast<SoulAbyssGroupInfo>();
		List<SoulAbyssGroupInfo> list = new List<SoulAbyssGroupInfo>();
		foreach (SoulAbyssGroupInfo item in enumerable)
		{
			if (item.isOpened)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<BagItem> GetSweepRewardInfo()
	{
		List<ConfigDataAbysslChallengeDamageInfo> list = m_currentAbyssGroupInfo.AbyssChangeLevel._0024QEE().ToList();
		int num = m_currentAbyssGroupInfo.AbyssChangeLevel._0024OEE();
		if (num >= 0 && num < list.Count)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(list.ElementAt(num).DropId, out var );
			return ;
		}
		return new List<BagItem>(0);
	}

	private void SetCurrentAbyssGroupInfo(SoulAbyssGroupInfo _1, bool _1 = false)
	{
		if (_1 != null && ((m_currentAbyssGroupInfo != _1) | _1))
		{
			EquipSeparatorWrapper.SendEnterEquipSeparator(_1.LevelConfig.ESType);
		}
		m_currentAbyssGroupInfo = _1;
	}
}
