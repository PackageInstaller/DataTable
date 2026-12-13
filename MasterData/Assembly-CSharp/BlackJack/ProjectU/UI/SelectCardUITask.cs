using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class SelectCardUITask(string _1) : UITask(typeof(SelectCardUITask).Name)
{
	public enum ShowState
	{
		SelectCard,
		DrawResultEffect,
		DrawResult,
		SelectCardOpen,
		TimeLine
	}

	private const string CardPoolID = "CardPoolID";

	private const string SpecialTicketWarningKey = "SelectCardSpecialTicketWarning_{0}_{1}_{2}";

	private List<int> cardquality = new List<int>(10);

	private bool m_skipShowEffect;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[5]
	{
		new LayerDesc
		{
			m_layerName = "SelectCardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SelectCardUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SelectCardUILayer_ShowEffect",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SelectCardEffectUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SelectCardUILayer_Result",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SelectCardResultUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SelectCardUILayer_Open",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SelectCardSliderUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SelectCardUILayer_WishSel",
			m_layerResPath = wishPrefabResName,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SelectCardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectCardUIController"),
			m_ctrlName = "SelectCardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SelectCardUILayer_ShowEffect",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectCardUIShowEffectCtrl"),
			m_ctrlName = "SelectCardUIShowEffectCtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SelectCardUILayer_Result",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectCardUIResultCtrl"),
			m_ctrlName = "SelectCardUIResultCtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SelectCardUILayer_Open",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectCardUIOpenCtrl"),
			m_ctrlName = "SelectCardUIOpenCtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SelectCardUILayer_WishSel",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WishBannerSelectPanelUICtrl"),
			m_ctrlName = "SelectCardWishSelCtrl"
		}
	};

	public SelectCardUIController m_mainCtrl;

	public SelectCardUIResultCtrl m_resultCtrl;

	public SelectCardUIShowEffectCtrl m_showeffectCtrl;

	public SelectCardUIOpenCtrl m_openCtrl;

	public WishBannerSelectPanelUICtrl m_wishSelCtrl;

	public List<BagItem> BagItems = new List<BagItem>();

	public List<RewardItem> ExtraItems = new List<RewardItem>();

	public TimelineSceneTask selectCardTimeScnTask;

	public bool m_isTenDraw;

	public int m_iPoolID;

	public ShowState StateToShow;

	private static SelectCardUITask m_instance;

	public static string starPrefabResName = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SelectCardSliderStarUIPrefab.prefab";

	public static string linePrefabResName = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SelectCardSliderStarLinePrefab.prefab";

	public static string cardsceneResName = "Assets/GameProject/RuntimeAssets/Scenes/CardSelect/Map/CardScene.unity";

	public static string wishPrefabResName = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/BannerPrefab/WishSelectPanelUIPrefab.prefab";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public static SelectCardUITask StartTask(UIIntent _1, Action _1, int _1 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SelectCardUITask).Name);
		uIIntentReturnable.SetParam("CardPoolID", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is SelectCardUITask result))
		{
			Debug.LogError("start SelectCardUITask error! ");
			return null;
		}
		return result;
	}

	public static SelectCardUITask Instance()
	{
		return m_instance;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.SelectCard);
		}
		m_instance = this;
		InitParam(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	public void InitParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			if (uIIntentCustom.TryGetParam("CardPoolID", out var _2))
			{
				m_iPoolID = (int)_2;
				uIIntentCustom.RemoveParam("CardPoolID");
				Debug.Log("UISelectCardTask" + m_iPoolID);
			}
			else if (m_mainCtrl != null && m_mainCtrl.m_cardPoolInfo != null)
			{
				m_iPoolID = m_mainCtrl.m_cardPoolInfo.ID;
				Debug.Log("UISelectCardTask 2" + m_iPoolID);
			}
			else
			{
				Debug.Log("UISelectCardTask 3" + m_iPoolID);
			}
		}
	}

	private static void LogVideoString(string _1)
	{
		Debug.LogWarning(_1);
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.SelectCard);
		}
		if (selectCardTimeScnTask != null)
		{
			Debug.Log("ShowDrawCardTimeLine Stop 2");
			AudioPlayUtility.Stop3DSound("UI_Drawcard_After", null, 1000);
			AudioPlayUtility.Stop3DSound("UI_Drawcard_Before", null, 1000);
			selectCardTimeScnTask.Stop();
		}
		m_instance = null;
		ResourceManager.Instance.UnloadUnusedAssets();
		base.OnStop();
	}

	protected override void OnPause()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.SelectCard);
		}
		Singleton<EventManager>.Instance._0024RNb(EventID.SelectCard_Close);
		m_mainCtrl.StopAllVideo();
		ResourceManager.Instance.UnloadUnusedAssets();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.SelectCard);
		}
		InitParam(_1);
		StateToShow = ShowState.SelectCard;
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, ConfigDataCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo())
		{
			ConfigDataCardPoolInfo value = item.Value;
			bool flag = true;
			if (!PlayerContext.GamePlayer._0024iRD(value.ID))
			{
				flag = false;
			}
			if (!flag)
			{
				continue;
			}
			list.Add(value.BannerImageLeft);
			list.Add(value.BannerImageRight);
			list.Add(value.ToggleClickImage);
			list.Add(value.BannerPrefab);
			if (!string.IsNullOrEmpty(value.BannerVideoPrefab))
			{
				list.Add(value.BannerVideoPrefab);
			}
			for (int i = 0; i < value.HeroPreview.Count; i++)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(value.HeroPreview.get_Item(i));
				if (configDataCharacterShowInfo != null)
				{
					list.Add(configDataCharacterShowInfo.Spine);
				}
			}
			if (value.IsCustom && !list.Contains(wishPrefabResName))
			{
				list.Add(wishPrefabResName);
			}
		}
		list.Add(starPrefabResName);
		list.Add(linePrefabResName);
		return list;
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

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnSelectCard -= OnDrawCard;
			m_mainCtrl.StopAllVideo();
		}
		if (m_showeffectCtrl != null)
		{
			m_showeffectCtrl.EventOnEffectEnd -= OnShowEffectEnd;
		}
		if (m_resultCtrl != null)
		{
			m_resultCtrl.EventOnContinueDraw -= OnContinueDraw;
		}
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as SelectCardUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_btnBack", OnQuitBtnCb);
			m_mainCtrl.EventOnSelectCard += OnDrawCard;
			m_mainCtrl.PreviewCharacterFunc = PreviewChar;
			m_mainCtrl.SetButtonClickListener("m_btnRule", OnShowRule);
			m_mainCtrl.SetBelongUITask(this);
			m_mainCtrl.SetButtonClickListener("m_mainButton", delegate
			{
				QuickEnterUITask.SetBelongUITask(this);
			});
			m_mainCtrl.SetButtonClickListener("m_zhaoHuanLiBtn", OnZhaoHuanLiBtnCb);
			m_mainCtrl.SetButtonClickListener("m_shiZhiChenBtn", OnShiZhiChenBtnClick);
		}
		m_showeffectCtrl = m_uiCtrlArray[1] as SelectCardUIShowEffectCtrl;
		if (m_showeffectCtrl != null)
		{
			m_showeffectCtrl.EventOnEffectEnd += OnShowEffectEnd;
			m_showeffectCtrl.ShowOrHideShare = ShowOrHideShareLayer;
		}
		m_resultCtrl = m_uiCtrlArray[2] as SelectCardUIResultCtrl;
		if (m_resultCtrl != null)
		{
			m_resultCtrl.EventOnContinueDraw += OnContinueDraw;
			m_resultCtrl.SetButtonClickListener("m_btnConfirm", OnResultConfirm);
		}
		m_openCtrl = m_uiCtrlArray[3] as SelectCardUIOpenCtrl;
		m_openCtrl.SetDragCallback(DragEndCallBack);
		m_openCtrl.SetOnSkipCallback(OnSkip);
		m_wishSelCtrl = m_uiCtrlArray[4] as WishBannerSelectPanelUICtrl;
		m_wishSelCtrl.BelongTask = this;
	}

	private void ShowLayer(int _1)
	{
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			if (i == _1)
			{
				if (m_layerArray[i].State != SceneLayerBase.LayerState.InStack)
				{
					SceneManager.Instance.PushLayer(m_layerArray[i]);
				}
			}
			else if (m_layerArray[i].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[i]);
			}
		}
	}

	public void ShowWishSel(bool _1)
	{
		if (_1)
		{
			if (m_layerArray[4].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[4]);
			}
		}
		else if (m_layerArray[4].State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_layerArray[4]);
		}
		m_mainCtrl.OnWishSelShow(_1);
	}

	public static void UpdateRedPoint()
	{
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_SELECTCARD, 0);
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int  = 0;
		if (!playerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_CharacterSelect, out ))
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo())
		{
			ConfigDataCardPoolInfo value = item.Value;
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			if (value.SingleSelectTimesMax >= 0)
			{
				num = value.SingleSelectTimesMax - playerContext.GamePlayer._0024Pvd(value.ID, _1: true);
			}
			if (value.TenSelectTimesMax >= 0)
			{
				num2 = value.TenSelectTimesMax - playerContext.GamePlayer._0024Pvd(value.ID, _1: false);
			}
			if ((num > 0 || num2 > 0) && playerContext.GamePlayer._0024iRD(value.ID) && (HasFreeDraw(value) || HasMonthCardFreeDraw(value)))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_SELECTCARD, 1);
				break;
			}
		}
	}

	public static bool HasFreeDraw(ConfigDataCardPoolInfo _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int num = playerContext.GamePlayer._0024Pvd(_1.ID, _1: true);
		if ((_1.SingleSelectTimesMax < 0 || num < _1.SingleSelectTimesMax) && _1.DailyFirstFree && !playerContext.GamePlayer._0024gRD(_1.ID))
		{
			return true;
		}
		return false;
	}

	public static bool HasMonthCardFreeDraw(ConfigDataCardPoolInfo _1)
	{
		return GameStaticVar.gamePlayer._0024FRD(_1.ID, _1: true, GameStaticVar.playerContext.GetCurrServerTime()).CostType == SelectCardCostType.MonthCardSingleSelectFree;
	}

	public static int GetCardPoolIdByCharacterId(int _1)
	{
		Dictionary<int, ConfigDataCardPoolInfo> allConfigDataCardPoolInfo = ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo();
		List<ConfigDataCardPoolInfo> list = new List<ConfigDataCardPoolInfo>();
		foreach (KeyValuePair<int, ConfigDataCardPoolInfo> item in allConfigDataCardPoolInfo)
		{
			ConfigDataCardPoolInfo value = item.Value;
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			if (value.SingleSelectTimesMax >= 0)
			{
				num = value.SingleSelectTimesMax - GameStaticVar.gamePlayer._0024Pvd(value.ID, _1: true);
			}
			if (value.TenSelectTimesMax >= 0)
			{
				num2 = value.TenSelectTimesMax - GameStaticVar.gamePlayer._0024Pvd(value.ID, _1: false);
			}
			if ((num > 0 || num2 > 0) && GameStaticVar.gamePlayer._0024iRD(value.ID) && (value.IsCustom || (value.PoolUpType == CardPoolUpType.CardPoolUpType_Choiceness && value.HeroPreview.Contains(_1)) || (value.PoolUpType == CardPoolUpType.CardPoolUpType_Double && value.HeroPreview.Contains(_1))))
			{
				list.Add(value);
			}
		}
		list.Sort((ConfigDataCardPoolInfo configDataCardPoolInfo, ConfigDataCardPoolInfo configDataCardPoolInfo2) => (configDataCardPoolInfo.IsCustom == configDataCardPoolInfo2.IsCustom) ? ((configDataCardPoolInfo.PoolUpType == configDataCardPoolInfo2.PoolUpType) ? (configDataCardPoolInfo2.PoolUpType - configDataCardPoolInfo.PoolUpType) : (configDataCardPoolInfo.ID - configDataCardPoolInfo2.ID)) : (Convert.ToInt32(configDataCardPoolInfo2.IsCustom) - Convert.ToInt32(configDataCardPoolInfo.IsCustom)));
		if (list.Count <= 0)
		{
			return 0;
		}
		return list.get_Item(0).ID;
	}

	protected override void UpdateView()
	{
		UpdateShowLayer(m_currPipeLineCtx.m_isTaskResume);
	}

	private void UpdateShowLayer(bool _1 = false)
	{
		switch (StateToShow)
		{
		case ShowState.SelectCard:
			ShowLayer(0);
			if (Singleton<GuideManager>.Instance.isGuiding)
			{
				foreach (KeyValuePair<int, ConfigDataCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo())
				{
					if (Singleton<GuideManager>.Instance.NeedSortActorId(item.Key))
					{
						m_iPoolID = item.Key;
						Debug.Log("UISelectCardTask guiding" + m_iPoolID);
					}
				}
			}
			m_mainCtrl.UpdateView(m_iPoolID, _1);
			PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess());
			break;
		case ShowState.DrawResultEffect:
			ShowLayer(1);
			m_showeffectCtrl.ShowDrawReward(BagItems);
			PlayUIProcessSafe(m_showeffectCtrl.CreateShowUIProcess());
			break;
		case ShowState.DrawResult:
			ShowLayer(2);
			m_resultCtrl.ClearItem();
			m_resultCtrl.UpdateResultPanel(m_iPoolID);
			PlayUIProcessSafe(m_resultCtrl.CreateShowUIProcess(m_isTenDraw, m_iPoolID), delegate
			{
				m_resultCtrl.ShowResult(m_iPoolID, BagItems, ExtraItems);
			});
			break;
		case ShowState.SelectCardOpen:
			ShowLayer(3);
			m_skipShowEffect = false;
			PlayUIProcessSafe(m_openCtrl.CreateShowUIProcess());
			break;
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnCb(UIControllerBase _1)
	{
		Singleton<SDKProxy>.Instance.Event(128);
		m_mainCtrl.OnQuit();
		ReturnPrevUITask((bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
		if (MonoSingleton<WorldMapCameraManager>.Instance != null && MonoSingleton<WorldMapCameraManager>.Instance.WorldMapCamera != null && MonoSingleton<WorldMapCameraManager>.Instance.WorldMapCamera.MainCamera != null)
		{
			MonoSingleton<WorldMapCameraManager>.Instance.WorldMapCamera.MainCamera.enabled = true;
		}
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	public void PreviewChar(List<int> _1, int _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CharacterListUITask.StartTask(m_currIntent, _1, _1, () =>
			{
				Pause();
				UIUtility.UITaskLoadAllResCompleted(typeof(CharacterListUITask));
			});
		});
	}

	private void OnShowRule(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CharacterSelect);
	}

	private void OnResultConfirm(UIControllerBase _1)
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.Sound, "UI_Drawcard_ResultItemFrag_Gather");
		Singleton<SDKProxy>.Instance.Event(127);
		StateToShow = ShowState.SelectCard;
		StartUpdatePipeLine();
	}

	private void SelectCardUIController_OnCardSelect(int _1, bool _1)
	{
		m_isTenDraw = !_1;
		m_iPoolID = _1;
		Debug.Log("UISelectCardTask Start" + m_iPoolID);
		ResourceManager.Instance.UnloadUnusedAssets();
		ShowDrawCardTimeLine();
	}

	private void OnSkip(bool _1)
	{
		if (CharacterUtil.IndexURLCollectionInBagItems(BagItems) < 0)
		{
			m_skipShowEffect = _1;
			OnWaitDrawCardTimeline(_1: true);
		}
	}

	private void DragEndCallBack()
	{
		RequestDrawCard();
	}

	private void RequestDrawCard()
	{
		BagItems.Clear();
		ExtraItems.Clear();
		SelectCardNetTask selectCardNetTask = new SelectCardNetTask(m_iPoolID, !m_isTenDraw);
		selectCardNetTask.EventOnSelectCardAck += (int num, int num2, bool flag, List<BagItem> list, List<BagItem> list2, List<BagItem> list3, List<BagItem> list4) =>
		{
			if (num == 0)
			{
				if (list != null)
				{
					BagItems.AddRange(list);
				}
				if (!list2.IsNullOrEmpty())
				{
					foreach (BagItem item in list2)
					{
						ExtraItems.Add(new RewardItem(item, RewardItemWithTagUIController.ERewardState.Plus));
					}
				}
				if (!list3.IsNullOrEmpty())
				{
					foreach (BagItem item2 in list3)
					{
						RewardItemWithTagUIController.ERewardState eRewardState = RewardItemWithTagUIController.ERewardState.Plus | RewardItemWithTagUIController.ERewardState.LiXuZhaoYuan;
						ExtraItems.Add(new RewardItem(item2, eRewardState));
					}
				}
				if (!list4.IsNullOrEmpty())
				{
					foreach (BagItem item3 in list4)
					{
						RewardItemWithTagUIController.ERewardState eRewardState2 = RewardItemWithTagUIController.ERewardState.Plus | RewardItemWithTagUIController.ERewardState.TeXuanFengLi;
						ExtraItems.Add(new RewardItem(item3, eRewardState2));
					}
				}
				OnWaitDrawCardConfirm();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(num);
			}
		};
		selectCardNetTask.Start();
	}

	private void ShowDrawCardTimeLine()
	{
		if (StateToShow != ShowState.TimeLine)
		{
			UIManager.Instance.GlobalUIInputEnable("SelectCard", _1: false);
			Debug.Log("ShowDrawCardTimeLine Start");
			selectCardTimeScnTask = new TimelineSceneTask("CardDraw");
			selectCardTimeScnTask._0024nPb(cardsceneResName);
			selectCardTimeScnTask.EventOnStop += OnDrawCardTimeLineStop;
			selectCardTimeScnTask.EventOnResLoaded += () =>
			{
				ShowLayer(m_layerArray.Length);
			};
			selectCardTimeScnTask.NextSceneId = -1;
			selectCardTimeScnTask.Start();
			AudioPlayUtility.PlaySoundIndependently("UI_Drawcard_Before");
			WorldMapUtil.HideScene();
			Singleton<EventManager>.Instance._0024nNb<bool>(EventID.DrawCard_Wait, OnWaitDrawCardTimeline);
			m_mainCtrl.StopAllVideo();
			StateToShow = ShowState.TimeLine;
		}
	}

	private void OnDrawCardTimeLineStop(Task _1)
	{
		if (State == TaskState.Running)
		{
			Debug.Log("ShowDrawCardTimeLine End 1");
			if (m_skipShowEffect)
			{
				StateToShow = ShowState.DrawResult;
			}
			else
			{
				StateToShow = ShowState.DrawResultEffect;
			}
			UpdateShowLayer();
			WorldMapUtil.ShowScene();
		}
		Debug.Log("ShowDrawCardTimeLine End 2");
		UIManager.Instance.GlobalUIInputEnable("SelectCard", _1: true);
		Singleton<EventManager>.Instance._0024PNb<bool>(EventID.DrawCard_Wait, OnWaitDrawCardTimeline);
		selectCardTimeScnTask = null;
	}

	private void OnWaitDrawCardTimeline(bool _1)
	{
		if (!_1)
		{
			UIManager.Instance.GlobalUIInputEnable("SelectCard", _1: true);
			Debug.Log("ShowDrawCardTimeLine phase");
			StateToShow = ShowState.SelectCardOpen;
			UpdateShowLayer();
		}
		else if (selectCardTimeScnTask != null)
		{
			AudioPlayUtility.Stop3DSound("UI_Drawcard_After", null, 1000);
			AudioPlayUtility.Stop3DSound("UI_Drawcard_Before", null, 1000);
			Debug.Log("ShowDrawCardTimeLine Stop 1");
			selectCardTimeScnTask.Stop();
		}
	}

	private void OnWaitDrawCardConfirm()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Drawcard_After");
		int num = 0;
		cardquality.Clear();
		foreach (BagItem bagItem in BagItems)
		{
			Rarity rarity = Rarity.Rarity_None;
			if (bagItem.m_type != ItemType.ItemType_Character)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(bagItem.m_itemId);
				if (configDataItemInfo == null)
				{
					Debug.LogError("UnValidItemCfg:" + bagItem.m_itemId);
					continue;
				}
				rarity = configDataItemInfo.Rarity;
			}
			else if (bagItem.m_type == ItemType.ItemType_Character)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(bagItem.m_itemId);
				if (configDataCharacterInfo == null)
				{
					Debug.LogError("UnValidCharacterCfg:" + bagItem.m_itemId);
					continue;
				}
				rarity = configDataCharacterInfo.Rarity;
			}
			if (rarity >= Rarity.Rarity_SSR)
			{
				if (num < 2)
				{
					num = 2;
				}
				cardquality.Add(2);
			}
			else if (rarity >= Rarity.Rarity_SR)
			{
				if (num < 1)
				{
					num = 1;
				}
				cardquality.Add(1);
			}
			else
			{
				cardquality.Add(0);
			}
		}
		Singleton<EventManager>.Instance._0024tNb(EventID.DrawCard_Ret, m_isTenDraw, num, cardquality);
	}

	private void OnShowEffectEnd()
	{
		StateToShow = ShowState.DrawResult;
		StartUpdatePipeLine();
	}

	private void ShowOrHideShareLayer(bool _1)
	{
	}

	private void OnContinueDraw()
	{
		OnDrawCard(m_iPoolID, !m_isTenDraw);
	}

	private void OnDrawCard(int _1, bool _1)
	{
		OnDrawCard(_1, _1, _1: false);
	}

	private void OnDrawCard(int _1, bool _1, bool _1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SelectCard, _1))
		{
			return;
		}
		int _2 = 0;
		DateTime dateTime = PlayerContext.GamePlayer._0024Jpd();
		PlayerContext.GamePlayer._0024eRD(_1, _1, dateTime, out var _3, out _2);
		if (!_1 && !_1 && ShowSpecialTicketWarning(_1, _3))
		{
			return;
		}
		switch (_2)
		{
		case 3602:
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectCardCrystalLack), () =>
			{
				Pause();
				StoreUITask.StartUITask(StoreId.StoreId_Recharge, null, m_currIntent);
			}, () =>
			{
			});
			break;
		default:
			CommonUtility.ShowErrorCodeStringInfo(_2);
			break;
		case 0:
		{
			if (!_3.CanSelect)
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectCardCrystalLack), () =>
				{
					Pause();
					StoreUITask.StartUITask(StoreId.StoreId_Recharge, null, m_currIntent);
				}, () =>
				{
				});
				break;
			}
			bool flag = (_3.CostType == SelectCardCostType.ActivityFreeTen) & _1;
			if (_3.CostType == SelectCardCostType.NormalTicketAndCrystal)
			{
				string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectCardBuyTicket);
				ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
				int num = (_1 ? 1 : 10);
				int num2 = PlayerContext.GamePlayer._0024MOd(configDataCardPoolInfo.Ticket, ItemType.ItemType_Item);
				int num3 = num - num2;
				int ticketPrice = configDataCardPoolInfo.TicketPrice;
				MessageBox.Show(string.Format(format, num3 * ticketPrice, num3, PlayerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Crystal)), () =>
				{
					SelectCardUIController_OnCardSelect(_1, _1);
				}, () =>
				{
				});
			}
			else if (flag || _3.CostType == SelectCardCostType.MonthCardSingleSelectFree)
			{
				MessageBox.Show(ConfigDataUtils._0024KGb((_3.CostType == SelectCardCostType.MonthCardSingleSelectFree) ? StringTableId.StringTableId_FreeBlessOneDrawTip : StringTableId.StringTableId_FreeOneDrawTip), () =>
				{
					SelectCardUIController_OnCardSelect(_1, _1);
				}, () =>
				{
				});
			}
			else
			{
				SelectCardUIController_OnCardSelect(_1, _1);
			}
			break;
		}
		}
	}

	private bool ShowSpecialTicketWarning(int _1, SelectCardCostTypeResult _1)
	{
		if (_1 != null && _1.CostType == SelectCardCostType.SpecialTicket)
		{
			return false;
		}
		string key = $"SelectCardSpecialTicketWarning_{PlayerContext.GamePlayer._0024PeD()}_{_1}_{PlayerContext.GamePlayer._0024hRD(_1).Ticks}";
		if (PlayerPrefs.HasKey(key))
		{
			return false;
		}
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		if (configDataCardPoolInfo == null || configDataCardPoolInfo.SpecialTickets == null)
		{
			return false;
		}
		foreach (SpecialTicketInfo specialTicket in configDataCardPoolInfo.SpecialTickets)
		{
			if (!specialTicket.IsSingle)
			{
				continue;
			}
			int num = PlayerContext.GamePlayer._0024MOd(specialTicket.Ticket, ItemType.ItemType_Item);
			if (num <= 0 || num >= 10)
			{
				continue;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(specialTicket.Ticket);
			if (configDataItemInfo != null)
			{
				string arg = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
				string text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LottryWarnTip), arg);
				PlayerPrefs.SetInt(key, 1);
				PlayerPrefs.Save();
				MessageBox.Show(text, () =>
				{
					OnDrawCard(_1, false, true);
				}, () =>
				{
				});
				return true;
			}
		}
		return false;
	}

	private void OnZhaoHuanLiBtnCb(UIControllerBase _1)
	{
		ILBOperationalActivityBase activityInfo = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_AccumulateSelectCard);
		if (activityInfo != null)
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				Pause();
				OperateActivityUITask.StartTask(m_currIntent, activityInfo);
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		}
	}

	private void OnShiZhiChenBtnClick(UIControllerBase _1)
	{
		CommonActivityStoreUITask.StartUITask(CurrentIntent, StoreId.StoreId_DustOfTime, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void PlayUIProcessSafe(UIProcess _1, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1: true, _1);
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_SelectCardBGM));
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
