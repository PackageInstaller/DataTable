using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceSlotItemUIController : MonoBehaviour
{
	private ENInnerUpgradeForceUnitUIState m_state;

	private int m_charId;

	private int m_slotId;

	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_iconColorCtrl;

	public CommonUIStateController m_bgColorCtrl;

	public CommonUIStateController m_descCtrl;

	public Text m_descTxt;

	public Text m_rateTxt;

	public Image m_icon;

	public Transform m_availableDummy;

	public Transform m_completeDummy;

	public Transform m_resultDummy;

	public Transform m_failDummy;

	public Transform m_availableEffectPrefab;

	public Transform m_completeEffectPrefab;

	public Transform m_resultEffectPrefab;

	public Transform m_failPrefab;

	public InnerForceRefinedUnitInfo UnitInfo => CharacterInnerUIUtil.GetInnerForceUnitInfoBySlotId(m_charId, m_slotId);

	public event Action<InnerForceRefinedUnitInfo> EventOnUpgrade;

	public event Action<InnerForceRefinedUnitInfo> EventOnSelect;

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_iconColorCtrl = transform.Find("IconGroup").GetComponent<CommonUIStateController>();
		m_bgColorCtrl = transform.Find("BG").GetComponent<CommonUIStateController>();
		m_descTxt = transform.Find("DesciptionText").GetComponent<Text>();
		m_descCtrl = m_descTxt.GetComponent<CommonUIStateController>();
		m_icon = transform.Find("IconGroup/IconImage").GetComponent<Image>();
		m_rateTxt = transform.Find("ChooseGroup/Text").GetComponent<Text>();
		m_availableDummy = transform.Find("AvailableDummy");
		m_resultDummy = transform.Find("ResultDummy");
		m_completeDummy = transform.Find("CompleteDummy");
		m_failDummy = transform.Find("FailDummy");
		transform.GetComponent<Button>().onClick.AddListener(OnBtnClick);
	}

	public void SetSlotPrefab(Transform p1, Transform p2, Transform p3, Transform p4)
	{
		m_availableEffectPrefab = p1;
		m_completeEffectPrefab = p2;
		m_resultEffectPrefab = p3;
		m_failPrefab = p4;
	}

	public void UpdateView(int p1, int p2, ENInnerUpgradeForceUnitUIState p3, int p4)
	{
		m_charId = p1;
		m_slotId = p2;
		m_state = p3;
		string text = string.Empty;
		InnerForceRefinedUnitInfo unitInfo = UnitInfo;
		m_availableDummy.SetActiveSafely(p3 == ENInnerUpgradeForceUnitUIState.Available);
		m_completeDummy.SetActiveSafely(p3 == ENInnerUpgradeForceUnitUIState.Complete);
		switch (p3)
		{
		case ENInnerUpgradeForceUnitUIState.Available:
			if (m_availableDummy.childCount < 1)
			{
				GameObjectUtility.CreateObject(m_availableEffectPrefab.gameObject, m_availableDummy);
			}
			break;
		case ENInnerUpgradeForceUnitUIState.Complete:
		{
			if (m_completeDummy.childCount < 1)
			{
				GameObjectUtility.CreateObject(m_completeEffectPrefab.gameObject, m_completeDummy);
			}
			CommonUIStateController component = m_completeDummy.GetChild(0).GetComponent<CommonUIStateController>();
			if (null != component && unitInfo != null && unitInfo.Config != null)
			{
				component.SetToUIStateExtra(Rarity2UIState(unitInfo.Config.Rarity));
			}
			break;
		}
		}
		switch (p3)
		{
		case ENInnerUpgradeForceUnitUIState.Available:
		case ENInnerUpgradeForceUnitUIState.Complete:
		case ENInnerUpgradeForceUnitUIState.PostChoose:
			text = "Normal";
			break;
		case ENInnerUpgradeForceUnitUIState.CantReach:
			text = "Grey";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_stateCtrl.SetToUIStateExtra(text);
		}
		gameObject.SetActiveSafely(p3 != ENInnerUpgradeForceUnitUIState.Hide);
		if (unitInfo == null || unitInfo.Config == null)
		{
			return;
		}
		Select(unitInfo.SlotId == p4);
		if (p3 != ENInnerUpgradeForceUnitUIState.Hide && p3 != ENInnerUpgradeForceUnitUIState.CantReach)
		{
			string p5 = Rarity2UIState(unitInfo.Config.Rarity);
			m_iconColorCtrl.SetToUIStateExtra(p5);
			m_bgColorCtrl.SetToUIStateExtra(p5);
		}
		m_icon.sprite = AssetUtility.GetSprite(unitInfo.Config.Icon);
		m_icon.SetNativeSize();
		m_rateTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSuccessRate), unitInfo.SuccessPercentage);
		StringBuilder stringBuilder = new StringBuilder();
		if (unitInfo.Config.InnerForcePoint > 0)
		{
			stringBuilder.Append(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForce)).Append("+").Append("<size=40>" + unitInfo.Config.InnerForcePoint + "</size>");
		}
		int count = unitInfo.Config.Properties.Count;
		bool flag = count > 0;
		if (count > 0 && stringBuilder.Length > 0)
		{
			stringBuilder.Append(",");
		}
		for (int i = 0; i < count; i++)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)unitInfo.Config.Properties.get_Item(i).Id);
			flag &= CharacterInnerUIUtil.IsInnerForcePropertyMax(p1, unitInfo.Config.Properties.get_Item(i).Id);
			stringBuilder.Append(ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey));
			stringBuilder.Append("+");
			stringBuilder.Append("<size=40>" + unitInfo.Config.Properties.get_Item(i).Value + "</size>");
			if (i != count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		m_descTxt.text = stringBuilder.ToString();
		m_descCtrl.SetToUIStateExtra(flag ? "Grey" : "Normal");
	}

	public void GetActiveEffects(List<UIPlayingEffectInfo> p1, bool p2 = true)
	{
		if (p1 == null)
		{
			return;
		}
		Select(p1: false);
		InnerForceRefinedUnitInfo unitInfo = UnitInfo;
		if (unitInfo != null && unitInfo.IsLight)
		{
			if (m_resultDummy.childCount < 1)
			{
				GameObjectUtility.CreateObject(m_resultEffectPrefab.gameObject, m_resultDummy);
			}
			CommonUIStateController component = m_resultDummy.GetChild(0).GetComponent<CommonUIStateController>();
			if (null != component)
			{
				p1.Add(new UIPlayingEffectInfo(component, IsTopItem() ? "TopSuccess" : "Success", p3: false, p4: true));
			}
		}
		else
		{
			if (m_failDummy.childCount < 1)
			{
				GameObjectUtility.CreateObject(m_failPrefab.gameObject, m_failDummy);
			}
			CommonUIStateController component2 = m_failDummy.GetChild(0).GetComponent<CommonUIStateController>();
			if (null != component2)
			{
				p1.Add(new UIPlayingEffectInfo(component2, "Fail", p3: false, p4: true));
			}
		}
	}

	public void Select(bool p1)
	{
		m_rateTxt.transform.parent.SetActiveSafely(p1);
	}

	private bool IsSelect()
	{
		return m_rateTxt.transform.parent.gameObject.activeInHierarchy;
	}

	private bool IsLockUIState()
	{
		if (null == m_stateCtrl)
		{
			return false;
		}
		if (!m_stateCtrl.CheckCurrentUIState("Available"))
		{
			return m_stateCtrl.CheckCurrentUIState("Grey");
		}
		return true;
	}

	private bool IsTopItem()
	{
		return transform.parent.GetSiblingIndex() == transform.parent.parent.childCount - 1;
	}

	private string Rarity2UIState(Rarity p1)
	{
		string result = "Green";
		if (p1 == Rarity.Rarity_R)
		{
			result = "Blue";
		}
		if (p1 == Rarity.Rarity_SR)
		{
			result = "Yellow";
		}
		if (p1 == Rarity.Rarity_SSR)
		{
			result = "Colorfull";
		}
		return result;
	}

	private void OnBtnClick()
	{
		if (m_state != ENInnerUpgradeForceUnitUIState.CantReach && m_state != ENInnerUpgradeForceUnitUIState.Hide && m_state != ENInnerUpgradeForceUnitUIState.Complete)
		{
			bool flag = IsSelect();
			if (!flag && EventOnSelect != null)
			{
				EventOnSelect(UnitInfo);
			}
			if (flag && m_state == ENInnerUpgradeForceUnitUIState.Available && EventOnUpgrade != null)
			{
				EventOnUpgrade(UnitInfo);
			}
		}
	}
}
