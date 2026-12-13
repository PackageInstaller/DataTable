using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class ShowRewardUITask(string _1) : UITask(typeof(ShowRewardUITask).Name)
{
	private bool m_canClick;

	private ShowRewardUIController m_mainCtrl;

	private bool m_isFirstReward;

	private List<BagItem> m_showItems = new List<BagItem>();

	private List<BagItem> m_souShenCards = new List<BagItem>();

	private Action m_actionOnFinished;

	private bool m_canItemClick;

	private float m_delayCloseTime;

	private const float DelayCloseTime = 0.45f;

	private bool m_isSort;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ShowRewardLayer",
			m_layerResPath = ConstDefine.m_showRewardUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ShowRewardLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ShowRewardUIController"),
			m_ctrlName = "ShowRewardUIController"
		}
	};

	public static string Param_Items = "BagItems";

	public static string Param_IsFirst = "IsFirst";

	public static string Param_OnFinished = "ActionOnFinished";

	public static string Param_CanItemClick = "CanItemClick";

	public static string Param_IsSort = "IsSort";

	public static string Param_ModeType = "ShowRewardType";

	public const string ModeType_Normal = "Normal";

	public const string ModeType_ItemReturn = "ItemReturn";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ShowRewardUITask StartUITask(List<BagItem> _1, bool _1 = false, Action _1 = null, bool _1 = true, bool _1 = true, string _1 = "Normal")
	{
		List<BagItem> list = new List<BagItem>();
		List<BagItem> list2 = new List<BagItem>();
		foreach (BagItem item in _1)
		{
			if (item.m_type == ItemType.ItemType_SouShenOriginalCard)
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		if (list.Count > 0 && list2.Count == 0)
		{
			List<int> list3 = new List<int>(8);
			foreach (BagItem item2 in list)
			{
				list3.Add(item2.ItemConfig.FunParams.get_Item(0));
			}
			SouShenLotteryUITask.StartTask(list3, list3, _1: false, _1);
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ShowRewardUITask).Name);
		uIIntentCustom.SetParam(Param_Items, _1);
		uIIntentCustom.SetParam(Param_IsFirst, _1);
		uIIntentCustom.SetParam(Param_OnFinished, _1);
		uIIntentCustom.SetParam(Param_CanItemClick, _1);
		uIIntentCustom.SetParam(Param_IsSort, _1);
		uIIntentCustom.SetParam(Param_ModeType, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is ShowRewardUITask result))
		{
			Debug.LogError("start ShowRewardUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1 as UIIntentCustom);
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
		InitDataFromIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isTaskResume)
		{
			return m_currPipeLineCtx.m_isInitPipeLine;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		List<BagItem> list = new List<BagItem>(m_showItems);
		m_souShenCards.Clear();
		m_showItems.Clear();
		foreach (BagItem item in list)
		{
			if (item.m_type == ItemType.ItemType_SouShenOriginalCard)
			{
				m_souShenCards.Add(item);
			}
			else
			{
				m_showItems.Add(item);
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		if (m_showItems != null)
		{
			UIUtility.CollectItemsSprite(m_showItems, m_assets);
		}
		return m_assets;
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

	protected override void OnTick()
	{
		if (m_delayCloseTime > 0f)
		{
			m_delayCloseTime -= Time.deltaTime;
		}
		base.OnTick();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ShowRewardUIController;
		UIUtility.SetLayerProperty(MainLayer, 150);
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnCloseCb += ShowRewardUIController_OnPause;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnCloseCb -= ShowRewardUIController_OnPause;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_canClick = false;
			m_mainCtrl.SetCloseBtnTextActive(_1: false);
			m_mainCtrl.UpdateModeType(m_currMode);
			m_mainCtrl.PlayRewardState(_1: false, m_isFirstReward, () =>
			{
				m_mainCtrl.UpdateRewardBg(m_showItems);
				m_mainCtrl.SetCloseBtnTextActive(_1: true);
				m_canClick = true;
			});
		}
		m_mainCtrl.UpdateReward(m_showItems, m_canItemClick, m_isSort);
		m_mainCtrl.CleanInfo();
	}

	protected override void PostUpdateView()
	{
	}

	private void ShowRewardUIController_OnPause()
	{
		if (!m_mainCtrl.m_clickBtnText.activeSelf)
		{
			m_mainCtrl.SetCloseBtnTextActive(_1: true);
			m_mainCtrl.PlayRewardState(_1: true, m_isFirstReward);
			m_delayCloseTime = 0.45f;
		}
		else
		{
			if (m_delayCloseTime > 0f)
			{
				return;
			}
			m_mainCtrl.CleanInfo();
			Pause();
			m_mainCtrl.gameObject.SetActiveSafely(_1: false);
			if (m_souShenCards.Count > 0)
			{
				List<int> list = new List<int>(8);
				foreach (BagItem souShenCard in m_souShenCards)
				{
					list.Add(souShenCard.ItemConfig.FunParams.get_Item(0));
				}
				SouShenLotteryUITask.StartTask(list, list, _1: false, m_actionOnFinished);
			}
			else if (m_actionOnFinished != null)
			{
				m_actionOnFinished();
				m_actionOnFinished = null;
			}
			else if (HaveNewCampUnlock())
			{
				ShowNewCampUnlockTip();
			}
		}
	}

	private bool HaveNewCampUnlock()
	{
		bool result = false;
		foreach (BagItem showItem in m_showItems)
		{
			if (showItem.ItemConfig != null && showItem.ItemConfig.FunType == ItemFunType.ItemFunType_UnlockCamp)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void ShowNewCampUnlockTip()
	{
		MessageBox.Show(StringTableId.StringTableId_CampNewUnlockTip, () =>
		{
			ChangeCampUITask.StartTask(null, true);
		}, null);
	}

	private bool HaveNewSoulReward()
	{
		foreach (BagItem showItem in m_showItems)
		{
			if (showItem.m_type == ItemType.ItemType_Soul)
			{
				return true;
			}
		}
		return false;
	}

	private void InitDataFromIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_isFirstReward = _1.GetStructParam<bool>(Param_IsFirst);
			List<BagItem> classParam = _1.GetClassParam<List<BagItem>>(Param_Items);
			FliterBagItems(classParam);
			m_actionOnFinished = _1.GetClassParam<Action>(Param_OnFinished);
			m_canItemClick = _1.GetStructParam<bool>(Param_CanItemClick);
			m_isSort = _1.GetStructParam<bool>(Param_IsSort);
			m_currMode = _1.GetClassParam<string>(Param_ModeType);
		}
	}

	private void FliterBagItems(List<BagItem> _1)
	{
		m_showItems.Clear();
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			if (item.ItemConfig != null && item.ItemConfig.DirectUse)
			{
				if (ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId).FunType != ItemFunType.ItemFunType_TreasureBox)
				{
					m_showItems.Add(item);
				}
			}
			else
			{
				m_showItems.Add(item);
			}
		}
	}
}
