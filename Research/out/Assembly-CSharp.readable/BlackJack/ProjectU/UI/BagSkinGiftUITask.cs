using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class BagSkinGiftUITask(string p1) : UITask(typeof(BagSkinGiftUITask).Name)
{
	public enum BagSkinGiftShowMode
	{
		Use,
		Tip
	}

	public BagSkinGiftUIController m_mainCtrl;

	private OptionalBagSkinGiftUIController m_optionalGiftCtrl;

	private BagItem m_bagItem;

	private bool m_optionalMode;

	private BagSkinGiftShowMode m_giftShowMode;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "BagSkinGiftUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GiftBagUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "OptionalBagSkinGiftUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab02_ABS/OptionalSkinUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BagSkinGiftUILayer",
			m_attachPath = "/",
			m_ctrlName = "BagSkinGiftUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BagSkinGiftUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OptionalBagSkinGiftUILayer",
			m_attachPath = "/",
			m_ctrlName = "OptionalBagSkinGiftUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OptionalBagSkinGiftUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BagSkinGiftUITask StartUITask(BagItem p1, BagSkinGiftShowMode p2 = BagSkinGiftShowMode.Use)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BagSkinGiftUITask).Name);
		uIIntentCustom.SetParam("BagItem", p1);
		uIIntentCustom.SetParam("BagSkinGiftShowMode", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is BagSkinGiftUITask result))
		{
			Debug.LogError("start BagSkinGiftUITask error! ");
			return null;
		}
		return result;
	}

	public static BagSkinGiftUITask StartUITask(ItemType p1, int p2, BagSkinGiftShowMode p3 = BagSkinGiftShowMode.Use)
	{
		BagItem p4 = new BagItem(p1, p2, 0);
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BagSkinGiftUITask).Name);
		uIIntentCustom.SetParam("BagItem", p4);
		uIIntentCustom.SetParam("BagSkinGiftShowMode", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is BagSkinGiftUITask result))
		{
			Debug.LogError("start BagSkinGiftUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		int[] optionalSkinTreasureTags = ((ClientConfigDataLoader)ConfigDataLoader.Instance).GetOptionalSkinTreasureTags(m_bagItem.m_itemId);
		m_optionalMode = optionalSkinTreasureTags != null && optionalSkinTreasureTags.Length != 0;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		m_assets.Add(ConstDefine.m_skinItemResPath);
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		ShowOrHideLayer(m_optionalMode, m_layerArray[1]);
		ShowOrHideLayer(!m_optionalMode, m_layerArray[0]);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BagSkinGiftUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnClose += BagSkinGift_EventOnClose;
				m_mainCtrl.EventOnSelect += BagSkinGift_EventOnSelect;
				m_mainCtrl.EventOnWatchClick += BagSkinGift_EventOnWatch;
				m_mainCtrl.EventOnWatchSkillEffectClick += BagSkinGift_EventOnWatchSkillEffect;
			}
			m_optionalGiftCtrl = m_uiCtrlArray[1] as OptionalBagSkinGiftUIController;
			if (m_optionalGiftCtrl != null)
			{
				m_optionalGiftCtrl.ActionOnClose = BagSkinGift_EventOnClose;
				OptionalBagSkinGiftUIController optionalGiftCtrl = m_optionalGiftCtrl;
				optionalGiftCtrl.ActionOnConfirm = (Action<List<int>>)Delegate.Combine(optionalGiftCtrl.ActionOnConfirm, new Action<List<int>>(BagSkinGift_EventOnSelect));
				OptionalBagSkinGiftUIController optionalGiftCtrl2 = m_optionalGiftCtrl;
				optionalGiftCtrl2.ActionOnPreView = (Action<ConfigDataCharacterSkinInfo>)Delegate.Combine(optionalGiftCtrl2.ActionOnPreView, new Action<ConfigDataCharacterSkinInfo>(BagSkinGift_EventOnWatch));
				OptionalBagSkinGiftUIController optionalGiftCtrl3 = m_optionalGiftCtrl;
				optionalGiftCtrl3.ActionOnPreViewSkillEffect = (Action<ConfigDataCharacterSkillEffectInfo>)Delegate.Combine(optionalGiftCtrl3.ActionOnPreViewSkillEffect, new Action<ConfigDataCharacterSkillEffectInfo>(BagSkinGift_EventOnWatchSkillEffect));
			}
			if (m_optionalMode)
			{
				UIUtility.SetLayerProperty(m_layerArray[1], 150);
			}
			else
			{
				UIUtility.SetLayerProperty(MainLayer, 150);
			}
		}
	}

	private void BagSkinGift_EventOnWatch(ConfigDataCharacterSkinInfo p1)
	{
		if (m_currIntent is UIIntentCustom)
		{
			CharacterSkinUITask.StartTask(p1, m_currIntent, null, CharacterSkinShowMode.SkinShow);
		}
	}

	private void BagSkinGift_EventOnWatchSkillEffect(ConfigDataCharacterSkillEffectInfo p1)
	{
		CharacterSkinUITask.StartTaskForBattleEffectPreview(p1.ID, null);
	}

	private void BagSkinGift_EventOnSelect(List<int> p1)
	{
		if (m_giftShowMode != BagSkinGiftShowMode.Use || UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_ItemLock, m_bagItem.m_itemId))
		{
			return;
		}
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(m_bagItem.m_itemId, m_bagItem.m_type, 1, 0, p1);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemUseNetTask { IsNetworkError: false } itemUseNetTask2)
			{
				if (itemUseNetTask2.Result == 0)
				{
					BagSkinGift_EventOnClose();
					ShowRewardUITask.StartUITask(itemUseNetTask2.Items);
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("CharacterAddExpUIController_OnHeroAddExp is null or error !");
			}
		};
		itemUseNetTask.Start();
	}

	private void BagSkinGift_EventOnClose()
	{
		if (m_optionalMode)
		{
			m_optionalGiftCtrl.CloseUI(Pause);
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}

	protected override void UpdateView()
	{
		if (m_optionalMode)
		{
			SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
			m_optionalGiftCtrl.ShowUI(m_bagItem, m_giftShowMode != BagSkinGiftShowMode.Use, m_currPipeLineCtx.m_isInitPipeLine);
			return;
		}
		SceneManager.Instance.BringLayerToTop(m_layerArray[0] as UISceneLayer);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState());
		}
		m_mainCtrl.ShowView(m_bagItem, m_giftShowMode);
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_bagItem = p1.GetClassParam<BagItem>("BagItem");
			m_giftShowMode = p1.GetStructParam<BagSkinGiftShowMode>("BagSkinGiftShowMode");
		}
	}
}
