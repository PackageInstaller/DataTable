using System;
using System.Collections;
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

public sealed class EquipEnchanteResultUIController : UIControllerBase
{
	private bool m_isShow;

	private bool m_isPlayAnimation;

	public CommonItemIconUIController m_itemIcon;

	private int m_itemScrollId;

	private List<CommonPropertyInfo> m_properties = new List<CommonPropertyInfo>();

	private CharacterEquipInfo m_equipInfo;

	private int m_newResonanceId;

	private List<CharacterUtil.EquiptResonanceState> m_nowStateList = new List<CharacterUtil.EquiptResonanceState>();

	private List<CharacterUtil.EquiptResonanceState> m_nextStateList = new List<CharacterUtil.EquiptResonanceState>();

	[AutoBind("./Detail/NewPartPanel/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_saveButton;

	[AutoBind("./Detail/NewPartPanel/PropertyGroup/Property3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_newProperty3UIState;

	[AutoBind("./Detail/NewPartPanel/PropertyGroup/Property2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_newProperty2UIState;

	[AutoBind("./Detail/NewPartPanel/PropertyGroup/Property1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_newProperty1UIState;

	[AutoBind("./Detail/NewPartPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newPartPanelObj;

	[AutoBind("./Detail/OldPartPanel/EnchantmentGroup/AgainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_againButton;

	[AutoBind("./Detail/OldPartPanel/EnchantmentGroup/Gold/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goldValueText;

	[AutoBind("./Detail/OldPartPanel/EnchantmentGroup/Item/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/OldPartPanel/EnchantmentGroup/Item/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Detail/OldPartPanel/EffectDesc/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/OldPartPanel/PropertyGroup/Property3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_property3UIState;

	[AutoBind("./Detail/OldPartPanel/PropertyGroup/Property2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_property2UIState;

	[AutoBind("./Detail/OldPartPanel/PropertyGroup/Property1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_property1UIState;

	[AutoBind("./Detail/OldPartPanel/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroupObj;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	[AutoBind("./Detail/ContinueButon", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_continueButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public event Action<int, CharacterEquipType, int> EventOnAgain;

	public event Action EventOnSave;

	public void ShowView(CharacterEquipInfo p1, List<CommonPropertyInfo> p2, int p3)
	{
		if (!m_isShow)
		{
			m_panelState.SetToUIStateExtra("Show");
		}
		m_isShow = true;
		if (p1 == null && p2 == null)
		{
			Debug.LogError("in EquipEnchanteResultUIController, info is null !");
			return;
		}
		m_equipInfo = p1;
		m_itemScrollId = p3;
		m_properties.Clear();
		m_properties.AddRange(p2);
		ShowCurInfo();
		ShowNextInfo();
		ShowCostGroup();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_bgButton", OnQuitBtnCb);
		SetButtonClickListener("m_againButton", OnAgainBtnCb);
		SetButtonClickListener("m_saveButton", OnSaveBtnCb);
		SetButtonClickListener("m_continueButton", OnContinueBtnCb);
	}

	private void ShowCurInfo()
	{
		InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LiD<InstanceBagItem>(m_equipInfo.ScrollInstanceId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = null;
		if (instanceBagItem != null)
		{
			configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		}
	}

	private void ShowNextInfoImmediate()
	{
		ShowNextBasicInfo();
		m_isPlayAnimation = false;
		SetAganBtnVisible(p1: true);
		StopAllCoroutines();
		List<CommonPropertyInfo> properties = m_properties;
		CommonUIStateController[] array = new CommonUIStateController[3] { m_newProperty1UIState, m_newProperty2UIState, m_newProperty3UIState };
		for (int i = 0; i < array.Length; i++)
		{
			CommonUIStateController obj = array[i];
			CommonUIStateController component = obj.GetComponent<CommonUIStateController>();
			component.SetToUIStateExtra("Normal");
			Text component2 = obj.transform.Find("NameText").GetComponent<Text>();
			Text component3 = obj.transform.Find("ValueText").GetComponent<Text>();
			Image component4 = obj.transform.Find("ProgressBar").GetComponent<Image>();
			if (i < properties.Count)
			{
				ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)properties.get_Item(i).Id);
				component2.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
				component3.text = CharacterUtil.GetPropertyValueById((int)properties.get_Item(i).Id, properties.get_Item(i).Value);
				float fillAmount = CalcPropertyPercent(properties.get_Item(i).Id, properties.get_Item(i).Value);
				component4.fillAmount = fillAmount;
			}
			else
			{
				component.SetToUIStateExtra("Grey");
				component2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_None);
				component3.text = "";
				component4.fillAmount = 0f;
			}
		}
	}

	private void ShowNextBasicInfo()
	{
	}

	private void ShowNextInfo()
	{
		List<CommonPropertyInfo> properties = m_properties;
		StartCoroutine(Co_PlayNewPropertyEffect(properties));
		ShowNextBasicInfo();
		m_isPlayAnimation = true;
		SetAganBtnVisible(p1: false);
	}

	private IEnumerator Co_PlayNewPropertyEffect(List<CommonPropertyInfo> p1)
	{
		m_newProperty1UIState.SetToUIStateExtra("Grey");
		m_newProperty2UIState.SetToUIStateExtra("Grey");
		m_newProperty3UIState.SetToUIStateExtra("Grey");
		CommonUIStateController[] array = new CommonUIStateController[3] { m_newProperty1UIState, m_newProperty2UIState, m_newProperty3UIState };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].transform.Find("ValueText").GetComponent<Text>().text = "--";
		}
		Text stateNameTxt1 = m_newProperty1UIState.transform.Find("NameText").GetComponent<Text>();
		Text stateNameTxt2 = m_newProperty2UIState.transform.Find("NameText").GetComponent<Text>();
		Text stateNameTxt3 = m_newProperty3UIState.transform.Find("NameText").GetComponent<Text>();
		stateNameTxt1.SetActiveSafely(p2: true);
		stateNameTxt2.SetActiveSafely(p2: true);
		stateNameTxt3.SetActiveSafely(p2: true);
		List<PropertiesId> list = new List<PropertiesId>
		{
			PropertiesId.PropertiesId_HpBaseMax,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_MagicDefend_F,
			PropertiesId.PropertiesId_CriticalRate_F
		};
		List<string> propNameStringList = new List<string>();
		for (int j = 0; j < list.Count; j++)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)list.get_Item(j));
			propNameStringList.Add(ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey));
		}
		float deltaTime = 0f;
		int count = 0;
		while (Math.Abs(2f - deltaTime) > 0.05f)
		{
			stateNameTxt1.text = propNameStringList.get_Item(count % 6);
			stateNameTxt2.text = propNameStringList.get_Item((count + 2) % 6);
			stateNameTxt3.text = propNameStringList.get_Item((count + 5) % 6);
			count++;
			deltaTime += Time.deltaTime;
			yield return null;
		}
		ShowNextSingleProp(m_newProperty1UIState, p1, 0);
		ShowNextSingleProp(m_newProperty2UIState, p1, 1);
		ShowNextSingleProp(m_newProperty3UIState, p1, 2);
	}

	private void ShowNextSingleProp(CommonUIStateController p1, List<CommonPropertyInfo> p2, int p3)
	{
		Text component = p1.transform.Find("NameText").GetComponent<Text>();
		Text component2 = p1.transform.Find("ValueText").GetComponent<Text>();
		Image component3 = p1.transform.Find("ProgressBar").GetComponent<Image>();
		if (p2.Count > p3)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p2.get_Item(p3).Id);
			component.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
			component2.text = CharacterUtil.GetPropertyValueById((int)p2.get_Item(p3).Id, p2.get_Item(p3).Value);
			p1.SetToUIStateExtra("Normal");
			StartCoroutine(Co_DynamicSetPropertyValue(component2, component3, p2.get_Item(p3)));
		}
		else
		{
			p1.SetToUIStateExtra("Grey");
			component.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_None);
			component2.text = "";
			component3.fillAmount = 0f;
		}
	}

	private IEnumerator Co_DynamicSetPropertyValue(Text p1, Image p2, CommonPropertyInfo p3)
	{
		float percent = CalcPropertyPercent(p3.Id, p3.Value);
		float perFrameAddPercent = 1f / (2f / Time.deltaTime);
		float curPercent = 0f;
		while (curPercent <= percent)
		{
			p2.fillAmount = curPercent;
			curPercent += perFrameAddPercent;
			yield return new WaitForSeconds(Time.deltaTime);
		}
		p2.fillAmount = percent;
		SetAganBtnVisible(p1: true);
		yield return null;
	}

	private void ShowCostGroup()
	{
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(m_itemScrollId);
		if (m_itemIcon == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemDummy.transform, worldPositionStays: false);
			m_itemIcon = gameObject.GetComponent<CommonItemIconUIController>();
			m_itemIcon.Init();
		}
		m_itemIcon.SetItemInfo(ItemType.ItemType_EnchantmentScroll, m_itemScrollId, "", p4: false);
		m_valueText.text = m_playerContext.GamePlayer._0024Sud(m_itemScrollId, ItemType.ItemType_EnchantmentScroll).ToString();
		string text = UIUtility.AddColorTag(configDataEnchantmentScrollInfo.MoneyCost.ToString(), Color.white);
		if (!GameStaticVar.gamePlayer._0024RkD(CurrencyType.CurrencyType_Gold, configDataEnchantmentScrollInfo.MoneyCost))
		{
			text = UIUtility.AddColorTag(configDataEnchantmentScrollInfo.MoneyCost.ToString(), UIUtility.ColorYellow);
		}
		m_goldValueText.text = text;
	}

	private void SetAganBtnVisible(bool p1)
	{
		m_againButton.SetActiveSafely(p1);
		m_saveButton.SetActiveSafely(p1);
		m_continueButton.SetActiveSafely(!p1);
	}

	private float CalcPropertyPercent(PropertiesId p1, int p2)
	{
		return 0f;
	}

	private void OnQuitBtnCb(UIControllerBase p1)
	{
		if (m_isPlayAnimation)
		{
			ShowNextInfoImmediate();
		}
		else
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_QQuitWillLoseStonePrintResultConfirm), ClosePanel, null);
		}
	}

	private void ClosePanel()
	{
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
			m_isShow = false;
			m_isPlayAnimation = false;
		});
	}

	private void OnContinueBtnCb(UIControllerBase p1)
	{
		if (m_isPlayAnimation)
		{
			ShowNextInfoImmediate();
		}
	}

	private void OnAgainBtnCb(UIControllerBase p1)
	{
		if (EventOnAgain != null)
		{
			EventOnAgain(m_equipInfo.CharId, m_equipInfo.EquipType, m_itemScrollId);
		}
	}

	private void OnSaveBtnCb(UIControllerBase p1)
	{
	}
}
