using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class BuyEnegryUIController : UIControllerBase
{
	public Action ActionOnEnergyTabClick;

	public Action ActionOnFoodBoxTabClick;

	private int m_energyMedicineItemId;

	[AutoBind("./Detail/BuyGroup/EnegryValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_useCrystalValueText;

	[AutoBind("./Detail/BuyGroup/UseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_useCrystalText;

	[AutoBind("./Detail/BuyGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useCrystalButton;

	[AutoBind("./Detail/BuyGroup/TitleText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text BuyEnergyTime;

	[AutoBind("./Detail/RecoveryGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_useItemNumText;

	[AutoBind("./Detail/RecoveryGroup/UseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_useItemText;

	[AutoBind("./Detail/RecoveryGroup/UseButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_useItemIconImage;

	[AutoBind("./Detail/RecoveryGroup/EnegryValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_userItemEnegryValueText;

	[AutoBind("./Detail/RecoveryGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useItemButton;

	[AutoBind("./Detail/RecoveryGroup/ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reduceButton;

	[AutoBind("./Detail/RecoveryGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addButton;

	[AutoBind("./Detail/RecoveryGroup/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_maxButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchTab;

	[AutoBind("./Detail/InactivateToggleGroup/TiliButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_energyTab;

	[AutoBind("./Detail/InactivateToggleGroup/ShiHeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_foodBoxTab;

	public int m_useItemCount { get; private set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnCloseCb;

	public event Action<int, ItemType, int> EventOnUseItemCb;

	public event Action EventOnUseCrystalCb;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		UpdateBuyInfo();
		UpdateItemInfo(p1);
	}

	public void SetTab(int p1 = 0)
	{
		switch (p1)
		{
		case 0:
			m_switchTab.SetToUIStateExtra("TiLi");
			break;
		case 1:
			m_switchTab.SetToUIStateExtra("ShiHe");
			break;
		}
	}

	public void UpdateBuyInfo()
	{
		int p = m_playerContext.GamePlayer._0024XJD();
		int p2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCount);
		int num = Math.Max(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyMaxTimes) - m_playerContext.GamePlayer._0024wJD(), 0);
		SetEnergy(p2, p, num <= 0);
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_BuyEnergyTip1);
		BuyEnergyTime.text = string.Format(format, num);
	}

	public void SetEnergy(int p1, int p2, bool p3)
	{
		m_useCrystalValueText.text = p1.ToString();
		m_useCrystalText.text = p2.ToString();
		CommonUIStateController componentInChildren = m_useCrystalText.GetComponentInChildren<CommonUIStateController>();
		if ((bool)componentInChildren)
		{
			long num = m_playerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_Crystal);
			componentInChildren.SetToUIStateExtra((num >= p2) ? "Enough" : "NotEnough");
		}
		m_useCrystalButton.interactable = !p3;
	}

	private void UpdateItemInfo(int p1 = 0)
	{
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_EngeryFishItemId);
		ConfigDataItemInfo configDataItemInfo = null;
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
		foreach (KeyValuePair<int, ConfigDataItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataItemInfo())
		{
			if (item.Value.FunType == ItemFunType.ItemFunType_AddEnergy && item.Value.ItemType == ItemType.ItemType_Item && m_playerContext.GamePlayer._0024Sud(item.Value.ID, ItemType.ItemType_Item) > 0)
			{
				configDataItemInfo = item.Value;
				break;
			}
		}
		if (configDataItemInfo == null)
		{
			configDataItemInfo = configDataItemInfo2;
		}
		if (configDataItemInfo != null)
		{
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
			{
				projectUPlayerContext.GamePlayer._0024Sud(configDataItemInfo.ID, ItemType.ItemType_Item);
			}
			float num2 = ((configDataItemInfo.FunParams.Count <= 0) ? 1 : configDataItemInfo.FunParams.get_Item(0));
			int p2 = ((p1 <= 0 || configDataItemInfo.ID != num) ? 1 : Mathf.CeilToInt((float)p1 / num2));
			SetMedicine(configDataItemInfo.ID, p2);
			UIUtility.SetItemIcon(m_useItemIconImage, configDataItemInfo.ID, ItemType.ItemType_Item);
		}
		else
		{
			SetMedicine(0, 1);
		}
	}

	private void SetMedicine(int p1, int p2)
	{
		m_energyMedicineItemId = p1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		int num = ((configDataItemInfo == null || configDataItemInfo.FunParams.Count <= 0) ? 1 : configDataItemInfo.FunParams.get_Item(0));
		int num2 = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024Sud(p1, ItemType.ItemType_Item) : 0);
		int num3 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_EngeryFishItemId);
		if (p1 == num3)
		{
			p2 = Mathf.Min(p2, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MaxFishPerClick));
		}
		m_useItemCount = (p2 = ((num2 <= 0) ? 1 : Mathf.Min(num2, p2)));
		m_userItemEnegryValueText.text = (p2 * num).ToString();
		m_useItemText.text = p2.ToString();
		m_useItemNumText.text = num2.ToString();
		CommonUIStateController component = m_useItemButton.GetComponent<CommonUIStateController>();
		if (null != component)
		{
			component.SetToUIStateExtra((p2 > 0) ? "Normal" : "Grey");
		}
		m_addButton.SetActiveSafely(p1 == num3 && num2 > 0);
		m_reduceButton.SetActiveSafely(p1 == num3 && num2 > 0);
		m_maxButton.SetActiveSafely(p1 == num3 && num2 > 0);
		if (p1 == num3 && num2 >= 1)
		{
			CommonUIStateController component2 = m_reduceButton.GetComponent<CommonUIStateController>();
			CommonUIStateController component3 = m_addButton.GetComponent<CommonUIStateController>();
			CommonUIStateController component4 = m_maxButton.GetComponent<CommonUIStateController>();
			int a = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MaxFishPerClick);
			a = Mathf.Min(a, num2);
			component2.SetToUIStateExtra((p2 > 1) ? "Normal" : "Grey");
			component3.SetToUIStateExtra((p2 < a) ? "Normal" : "Grey");
			component4.SetToUIStateExtra((p2 < a) ? "Normal" : "Grey");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgButton.onClick.AddListener(OnCloseCb);
		m_useItemButton.onClick.AddListener(OnUseItemCb);
		m_useCrystalButton.onClick.AddListener(OnUseCrystalCb);
		m_reduceButton.OnClick.AddListener(OnReduceButtonCb);
		m_addButton.OnClick.AddListener(OnAddButtonCb);
		m_maxButton.OnClick.AddListener(OnMaxButtonCb);
		m_energyTab.AddClickListener(OnEnergyTabClick);
		m_foodBoxTab.AddClickListener(OnFoodBoxTabClick);
	}

	private void OnCloseCb()
	{
		if (EventOnCloseCb != null)
		{
			EventOnCloseCb();
		}
	}

	private void OnUseItemCb()
	{
		if (EventOnUseItemCb != null && m_useItemCount > 0)
		{
			EventOnUseItemCb(m_energyMedicineItemId, ItemType.ItemType_Item, m_useItemCount);
		}
	}

	private void OnUseCrystalCb()
	{
		if (EventOnUseCrystalCb != null)
		{
			EventOnUseCrystalCb();
		}
	}

	private void OnReduceButtonCb()
	{
		if (m_useItemCount > 1)
		{
			SetMedicine(m_energyMedicineItemId, m_useItemCount - 1);
		}
	}

	private void OnAddButtonCb()
	{
		int num = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024Sud(m_energyMedicineItemId, ItemType.ItemType_Item) : 0);
		int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MaxFishPerClick);
		if (m_useItemCount < num && m_useItemCount < num2)
		{
			SetMedicine(m_energyMedicineItemId, m_useItemCount + 1);
		}
	}

	private void OnMaxButtonCb()
	{
		int num = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024Sud(m_energyMedicineItemId, ItemType.ItemType_Item) : 0);
		if (m_useItemCount < num)
		{
			int p = Mathf.Min(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MaxFishPerClick), num);
			SetMedicine(m_energyMedicineItemId, p);
		}
	}

	private void OnEnergyTabClick()
	{
		ActionOnEnergyTabClick?.Invoke();
		m_switchTab.SetToUIStateExtra("TiLi");
	}

	private void OnFoodBoxTabClick()
	{
		ActionOnFoodBoxTabClick?.Invoke();
		m_switchTab.SetToUIStateExtra("ShiHe");
	}
}
