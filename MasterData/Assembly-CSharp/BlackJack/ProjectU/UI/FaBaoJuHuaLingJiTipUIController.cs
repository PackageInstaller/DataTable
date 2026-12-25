using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoJuHuaLingJiTipUIController : UIControllerBase
{
	public Action<List<ItemInfo>> EventOnOpenGetWay;

	public Action<FaBaoActor, ConfigDataFaBaoForgeSlotInfo> EventOnEquip;

	private FaBaoActor m_fabaoActor;

	private ConfigDataFaBaoForgeSlotInfo m_forgeSlotCfg;

	private ItemInfo m_needMaterial;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/AcquireButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getBtn;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/AssembleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipBtn;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/AssembleButton/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equipNumTxt;

	[AutoBind("./Root/PanelGroup/Detail/UnderButton/EquippedText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipedTip;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/HaveNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hasNumTxt;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/Item/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImg;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconStateCtrl;

	public FaBaoActor fabaoActor => m_fabaoActor;

	public ConfigDataFaBaoForgeSlotInfo forgeSlotCfg => m_forgeSlotCfg;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_getBtn", OnGetBtnClick);
		SetButtonClickListener("m_equipBtn", OnEquipBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnOpenGetWay = null;
		EventOnEquip = null;
		m_fabaoActor = null;
		m_needMaterial = null;
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(FaBaoActor p1, ConfigDataFaBaoForgeSlotInfo p2)
	{
		m_fabaoActor = p1;
		m_forgeSlotCfg = p2;
		m_needMaterial = ((p2 != null && p2.ActiveNeedItems != null && p2.ActiveNeedItems.Count > 0) ? p2.ActiveNeedItems.get_Item(0) : null);
		RefreshInfo();
		RefreshBtns();
	}

	private void RefreshInfo()
	{
		if (m_needMaterial != null && m_fabaoActor != null)
		{
			long itemNum = BagUtilty.GetItemNum(m_needMaterial.ItemId);
			m_hasNumTxt.text = itemNum.ToString();
			UIUtility.SetNumberTextColor(m_equipNumTxt, (int)itemNum, m_needMaterial.Count);
			m_descTxt.text = GetPropertyDesc();
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_needMaterial.ItemId);
			if (configDataItemInfo != null)
			{
				m_iconImg.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
				m_titleTxt.text = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
			}
			else
			{
				m_iconImg.sprite = null;
				m_titleTxt.text = "";
			}
			if (m_fabaoActor._0024ROC(m_forgeSlotCfg.ID))
			{
				m_iconStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			}
			else if (itemNum >= m_needMaterial.Count)
			{
				m_iconStateCtrl.SetToUIStateExtra("GreyWithAdd", p2: true, p3: false);
			}
			else
			{
				m_iconStateCtrl.SetToUIStateExtra("Grey", p2: true, p3: false);
			}
		}
		else
		{
			m_iconImg.sprite = null;
			m_iconStateCtrl.SetToUIStateExtra("Grey", p2: true, p3: false);
			m_titleTxt.text = "";
			m_hasNumTxt.text = "";
			m_descTxt.text = "";
		}
	}

	private void RefreshBtns()
	{
		if (m_needMaterial != null && m_fabaoActor != null)
		{
			bool flag = m_fabaoActor._0024ROC(m_forgeSlotCfg.ID);
			m_getBtn.SetActiveSafely(!flag);
			m_equipBtn.SetActiveSafely(!flag);
			m_equipedTip.SetActiveSafely(flag);
		}
		else
		{
			m_getBtn.SetActiveSafely(p2: false);
			m_equipBtn.SetActiveSafely(p2: false);
			m_equipedTip.SetActiveSafely(p2: false);
		}
	}

	private void OnGetBtnClick(UIControllerBase p1)
	{
		if (EventOnOpenGetWay != null && m_forgeSlotCfg != null)
		{
			EventOnOpenGetWay(m_forgeSlotCfg.ActiveNeedItems);
		}
	}

	private void OnEquipBtnClick(UIControllerBase p1)
	{
		if (EventOnEquip != null)
		{
			EventOnEquip(m_fabaoActor, m_forgeSlotCfg);
		}
	}

	private string GetPropertyDesc()
	{
		if (m_forgeSlotCfg == null || m_forgeSlotCfg.PropertiesList == null || m_forgeSlotCfg.PropertiesList.Count < 1)
		{
			return string.Empty;
		}
		string text = "";
		for (int i = 0; i < m_forgeSlotCfg.PropertiesList.Count; i++)
		{
			if (i != 0)
			{
				text += "\n";
			}
			CommonPropertyInfo commonPropertyInfo = m_forgeSlotCfg.PropertiesList.get_Item(i);
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)commonPropertyInfo.Id);
			if (configDataPropertiesInfo != null)
			{
				text += ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
				if (commonPropertyInfo.Value > 0 && configDataPropertiesInfo.ShowType != PropertyShowType.PropertyShowType_ShowMinusPercent)
				{
					text += "+";
				}
				text += CharacterUtil.GetPropertyValueById((int)commonPropertyInfo.Id, commonPropertyInfo.Value);
			}
		}
		return text;
	}
}
