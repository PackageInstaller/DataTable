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

	public void ShowView(CharacterEquipInfo _1, List<CommonPropertyInfo> _1, int _1)
	{
		if (!m_isShow)
		{
			m_panelState.SetToUIStateExtra("Show");
		}
		m_isShow = true;
		if (_1 == null && _1 == null)
		{
			Debug.LogError("in EquipEnchanteResultUIController, info is null !");
			return;
		}
		m_equipInfo = _1;
		m_itemScrollId = _1;
		m_properties.Clear();
		m_properties.AddRange(_1);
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
		InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lcD<InstanceBagItem>(m_equipInfo.ScrollInstanceId);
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
		SetAganBtnVisible(_1: true);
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
				component2.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
				component3.text = CharacterUtil.GetPropertyValueById((int)properties.get_Item(i).Id, properties.get_Item(i).Value);
				float fillAmount = CalcPropertyPercent(properties.get_Item(i).Id, properties.get_Item(i).Value);
				component4.fillAmount = fillAmount;
			}
			else
			{
				component.SetToUIStateExtra("Grey");
				component2.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_None);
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
		SetAganBtnVisible(_1: false);
	}

	private IEnumerator Co_PlayNewPropertyEffect(List<CommonPropertyInfo> _1)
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
		stateNameTxt1.SetActiveSafely(_1: true);
		stateNameTxt2.SetActiveSafely(_1: true);
		stateNameTxt3.SetActiveSafely(_1: true);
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
			propNameStringList.Add(ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey));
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
		ShowNextSingleProp(m_newProperty1UIState, _1, 0);
		ShowNextSingleProp(m_newProperty2UIState, _1, 1);
		ShowNextSingleProp(m_newProperty3UIState, _1, 2);
	}

	private void ShowNextSingleProp(CommonUIStateController _1, List<CommonPropertyInfo> _1, int _1)
	{
		Text component = _1.transform.Find("NameText").GetComponent<Text>();
		Text component2 = _1.transform.Find("ValueText").GetComponent<Text>();
		Image component3 = _1.transform.Find("ProgressBar").GetComponent<Image>();
		if (_1.Count > _1)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1.get_Item(_1).Id);
			component.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
			component2.text = CharacterUtil.GetPropertyValueById((int)_1.get_Item(_1).Id, _1.get_Item(_1).Value);
			_1.SetToUIStateExtra("Normal");
			StartCoroutine(Co_DynamicSetPropertyValue(component2, component3, _1.get_Item(_1)));
		}
		else
		{
			_1.SetToUIStateExtra("Grey");
			component.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_None);
			component2.text = "";
			component3.fillAmount = 0f;
		}
	}

	private IEnumerator Co_DynamicSetPropertyValue(Text _1, Image _1, CommonPropertyInfo _1)
	{
		float percent = CalcPropertyPercent(_1.Id, _1.Value);
		float perFrameAddPercent = 1f / (2f / Time.deltaTime);
		float curPercent = 0f;
		while (curPercent <= percent)
		{
			_1.fillAmount = curPercent;
			curPercent += perFrameAddPercent;
			yield return new WaitForSeconds(Time.deltaTime);
		}
		_1.fillAmount = percent;
		SetAganBtnVisible(_1: true);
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
		m_itemIcon.SetItemInfo(ItemType.ItemType_EnchantmentScroll, m_itemScrollId, "", _1: false);
		m_valueText.text = m_playerContext.GamePlayer._0024MOd(m_itemScrollId, ItemType.ItemType_EnchantmentScroll).ToString();
		string text = UIUtility.AddColorTag(configDataEnchantmentScrollInfo.MoneyCost.ToString(), Color.white);
		if (!GameStaticVar.gamePlayer._0024reD(CurrencyType.CurrencyType_Gold, configDataEnchantmentScrollInfo.MoneyCost))
		{
			text = UIUtility.AddColorTag(configDataEnchantmentScrollInfo.MoneyCost.ToString(), UIUtility.ColorYellow);
		}
		m_goldValueText.text = text;
	}

	private void SetAganBtnVisible(bool _1)
	{
		m_againButton.SetActiveSafely(_1);
		m_saveButton.SetActiveSafely(_1);
		m_continueButton.SetActiveSafely(!_1);
	}

	private float CalcPropertyPercent(PropertiesId _1, int _1)
	{
		return 0f;
	}

	private void OnQuitBtnCb(UIControllerBase _1)
	{
		if (m_isPlayAnimation)
		{
			ShowNextInfoImmediate();
		}
		else
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_QQuitWillLoseStonePrintResultConfirm), ClosePanel, null);
		}
	}

	private void ClosePanel()
	{
		m_panelState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
			m_isShow = false;
			m_isPlayAnimation = false;
		});
	}

	private void OnContinueBtnCb(UIControllerBase _1)
	{
		if (m_isPlayAnimation)
		{
			ShowNextInfoImmediate();
		}
	}

	private void OnAgainBtnCb(UIControllerBase _1)
	{
		if (EventOnAgain != null)
		{
			EventOnAgain(m_equipInfo.CharId, m_equipInfo.EquipType, m_itemScrollId);
		}
	}

	private void OnSaveBtnCb(UIControllerBase _1)
	{
	}
}
