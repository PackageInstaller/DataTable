using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public sealed class ActivityIntegrationEntryUITask(string _1) : UITask(typeof(ActivityIntegrationEntryUITask).Name)
{
	public static bool StartRecordIntentPath;

	public static UIIntent ActivityEntryUIIntentWhoStartBattle;

	private int m_entryId;

	private ConfigDataIntegrationActivityJump m_jumpConf;

	private List<UTuple<int, int>> m_cardLevelGroup;

	private ActivityIntegrationEntryUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ActivityIntegrationEntryUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab02_ABS/ActivityEntryUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ActivityIntegrationEntryUI",
			m_attachPath = "./",
			m_ctrlName = "MidAutumnActivityEntryUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ActivityIntegrationEntryUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ActivityIntegrationEntryUITask StartUITask(int _1, UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ActivityIntegrationEntryUITask).Name);
		uIIntentReturnable.SetParam("entryId", _1);
		AudioPlayUtility.PlaySoundIndependently("UI_ShuYingHengXie_ButtonClick");
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as ActivityIntegrationEntryUITask;
	}

	private void ExtractParams(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("entryId");
			Debug.Log("ActivityIntegrationEntryUITask ExtractParams m_entryId: " + m_entryId);
			if (m_entryId == 0)
			{
				m_entryId = GameStaticVar.gamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault()?._0024QIe().OperationalActivityParms.get_Item(0).P2 ?? 1;
			}
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		ExtractParams(_1);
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
		HandleUIAudio();
		ExtractParams(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_jumpConf = ConfigDataLoader.Instance.GetConfigDataIntegrationActivityJump(m_entryId);
		if (m_jumpConf != null && m_layerDescArray.Length != 0)
		{
			m_layerDescArray[0].m_layerResPath = m_jumpConf.PrefabPath;
		}
		if (m_cardLevelGroup == null)
		{
			m_cardLevelGroup = new List<UTuple<int, int>>();
		}
		m_cardLevelGroup.Clear();
		PreviewLevelUIUtility.GetCanPreviewCardGroup(m_cardLevelGroup);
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
		m_mainCtrl = m_uiCtrlArray[0] as ActivityIntegrationEntryUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_mainCtrl.ActionOnGotoBtnClick = OnGotoBtnClick;
			m_mainCtrl.ActionOnGamePlotEntryBtnClick = OnGamePlotEntryBtnClick;
			m_mainCtrl.SetButtonClickListener("m_preBattleBtn", OnPreBattleClick);
			m_mainCtrl.SetButtonClickListener("m_shopBtn", OnShopBtnClick);
			m_mainCtrl.SetButtonClickListener("m_shiLunButton", OnShiLunBtnClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.ShowUI(m_jumpConf, m_entryId, m_cardLevelGroup);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		ActivityIntegrationEntryUtility.UpdateRedPoint(m_entryId);
		StartRecordIntentPath = true;
		new GamePloEntryNetTask(0).Send((GamePloEntryNetTask gamePloEntryNetTask) =>
		{
			if (gamePloEntryNetTask.Result == 0)
			{
				Dictionary<int, ConfigDataStorySumCatalogInfo> allConfigDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetAllConfigDataStorySumCatalogInfo();
				if (allConfigDataStorySumCatalogInfo != null && allConfigDataStorySumCatalogInfo.Count != 0)
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					Dictionary<int, (int, int)> dictionary2 = new Dictionary<int, (int, int)>();
					int num = 0;
					int value = 0;
					foreach (KeyValuePair<int, ConfigDataStorySumCatalogInfo> item in allConfigDataStorySumCatalogInfo)
					{
						if (item.Value.ItemIds != null && item.Value.ItemIds.Count != 0)
						{
							foreach (int itemId in item.Value.ItemIds)
							{
								List<StorySummarySpecialItemInfo> list = GameStaticVar.gamePlayer._0024wcD(itemId);
								if (list != null && list.Count != 0)
								{
									foreach (StorySummarySpecialItemInfo item2 in list)
									{
										if (dictionary2.TryGetValue(item2.ItemId, out var value2))
										{
											dictionary2.set_Item(item2.ItemId, (value2.Item1 + item2.TotalNums, value2.Item2 + item2.GotNums));
										}
										else
										{
											dictionary2.set_Item(item2.ItemId, (item2.TotalNums, item2.GotNums));
										}
									}
								}
							}
						}
					}
					foreach (KeyValuePair<int, (int, int)> item3 in dictionary2)
					{
						int num2 = item3.Value.Item1 - item3.Value.Item2;
						if (num2 > 0)
						{
							dictionary.set_Item(item3.Key, num2);
						}
					}
					int[] priorityItemIds = new int[3] { 400000001, 2, 400000003 };
					int[] array = priorityItemIds;
					foreach (int num3 in array)
					{
						if (dictionary.TryGetValue(num3, out var value3) && value3 > 0)
						{
							num = num3;
							value = value3;
							break;
						}
					}
					if (num == 0 && dictionary.Count > 0)
					{
						List<int> list2 = dictionary.Keys.Where((int nr) => !priorityItemIds.Contains(nr)).ToList();
						if (list2.Count > 0)
						{
							int index = new Random().Next(list2.Count);
							num = list2.get_Item(index);
							dictionary.TryGetValue(num, out value);
						}
					}
					num = ((num == 0) ? priorityItemIds.FirstOrDefault() : num);
					m_mainCtrl.UpdateProgress(Math.Max(0, value), num);
				}
			}
		});
	}

	private void OnCloseBtnClick()
	{
		StartRecordIntentPath = false;
		m_mainCtrl.CloseUI(() =>
		{
			ReturnPrevUITask();
			Stop();
			CommonUtility.FireWorldMapEnterEnd(m_currIntent);
		});
	}

	private void OnGotoBtnClick(JumpInfo _1)
	{
		switch (_1.IntegrationActivityJumpType)
		{
		case IntegrationActivityJumpType.IntegrationActivityJumpType_Activity:
		{
			StringTableId stringTableId = StringTableId.StringTableId_ActivityNotOpen;
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1.JumpId);
			if (activityInfo == null)
			{
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1.JumpId);
				if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_SelectCard)
				{
					stringTableId = StringTableId.StringTableId_SelectHeroNotOpen;
				}
				TipWindowUITask.ShowTipWindow(stringTableId);
				break;
			}
			GameFunctionType gameFunctionType = GameStaticVar.gamePlayer._0024lAe(activityInfo._0024qIe());
			if (gameFunctionType != GameFunctionType.GameFunctionType_OperationalActivity && !GameStaticVar.gamePlayer._0024bUD(gameFunctionType, out var _))
			{
				CommonUtility.ShoGameFunctionOpenMessage(gameFunctionType);
				break;
			}
			if (!OperateActivityUIUtil.IsActivityOpen(activityInfo))
			{
				if (activityInfo._0024qIe() == OperationalActivityType.OperationalActivityType_SelectCard)
				{
					stringTableId = StringTableId.StringTableId_SelectHeroNotOpen;
				}
				TipWindowUITask.ShowTipWindow(stringTableId);
				break;
			}
			if (GameStaticVar.gamePlayer._0024uiD() < activityInfo._0024QIe().ShowPlayerLevel && activityInfo._0024QIe().ShowPlayerLevel <= GameStaticVar.gamePlayer._0024UiD())
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnLockChrAchieve), activityInfo._0024QIe().ShowPlayerLevel));
				break;
			}
			ActivityParam activityParam = null;
			if (activityInfo._0024QIe().OperationalActivityParms.Count > 0)
			{
				activityParam = activityInfo._0024QIe().OperationalActivityParms.get_Item(0);
			}
			OperateActivityUIUtil.OperateActivityJump(activityInfo, activityParam, CurrentIntent, Stop);
			break;
		}
		case IntegrationActivityJumpType.IntegrationActivityJumpType_BossChallenge:
			if (XianJianChallengeUtils.CheckXianJianChallenge(_1: true))
			{
				XianJianChallengeUITask.StartUITask(CurrentIntent);
				Stop();
			}
			break;
		case IntegrationActivityJumpType.IntegrationActivityJumpType_SoulAbyssNewHard:
			if (SoulAbyssNewHardUtil.IsFuncOpen(_1: true))
			{
				SoulAbyssNewHardUITask.StartUITask(CurrentIntent);
				Stop();
			}
			break;
		}
	}

	private void OnGamePlotEntryBtnClick()
	{
		GamePlotEntranceUITask.StartUITask(CurrentIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnShiLunBtnClick(UIControllerBase _1 = null)
	{
		if (ArenaHelper._0024iDb(true, true) && ArenaHelper._0024lDb())
		{
			ArenaRewardUITask.StartUITask(ArenaRewardTabType.ShiLun);
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_YueLuoShenHeng");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}

	private void OnPreBattleClick(UIControllerBase _1)
	{
		if (!m_cardLevelGroup.IsNullOrEmpty())
		{
			SelectCardPreviewLevelUITask.StartUITask(m_cardLevelGroup);
		}
	}

	private void OnShopBtnClick(UIControllerBase _1)
	{
		if (m_jumpConf.StoreID <= 0)
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(m_jumpConf.StoreID, CurrentIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
				Pause();
			});
		});
	}
}
