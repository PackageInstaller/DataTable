using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterStarCrystalUIController : UIControllerBase
{
	private CharacterShowInfo m_showInfo;

	private List<CharacterStarCrystalItemUIController> m_starCryItems = new List<CharacterStarCrystalItemUIController>();

	private CharacterDivineWeaponEnhanceUnitInfo m_centerUnitInfo;

	[AutoBind("./SlotGroup/BGImages/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./WeaponPorpertyGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./WeaponPorpertyGroup/PropertyGroup/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hp;

	[AutoBind("./WeaponPorpertyGroup/PropertyGroup/AT", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_aT;

	[AutoBind("./WeaponPorpertyGroup/PropertyGroup/DF", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dF;

	[AutoBind("./WeaponPorpertyGroup/PropertyGroup/MG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mG;

	[AutoBind("./WeaponPorpertyGroup/PropertyGroup/MD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mD;

	[AutoBind("./WeaponPorpertyGroup/PropertyGroup/CR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cR;

	[AutoBind("./SlotGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_slotBig;

	[AutoBind("./SlotGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotBigBtn;

	[AutoBind("./SlotGroup/SlotBig/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./SlotGroup/SlotBig/SoulImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImageGray;

	[AutoBind("./SlotGroup/SlotBig/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./SlotGroup/SlotBig/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_levelGroup;

	[AutoBind("./SlotGroup/SlotDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotDummy1;

	[AutoBind("./SlotGroup/SlotDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotDummy2;

	[AutoBind("./SlotGroup/SlotDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotDummy3;

	[AutoBind("./SlotGroup/SlotDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotDummy4;

	[AutoBind("./SlotGroup/SlotDummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotDummy5;

	[AutoBind("./SlotGroup/SlotDummy6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotDummy6;

	[AutoBind("./SlotGroup/prefab/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_slot1;

	[AutoBind("./SlotGroup/BGImages/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_centerSkillName;

	[AutoBind("./LevelGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starAllGroup;

	public event Action<CharacterStarCrystalItemUIController> EventItemClick;

	public event Action<CharacterDivineWeaponEnhanceUnitInfo> EventOnCenterClick;

	public void UpdateView(CharacterShowInfo p1, CharacterMode p2 = CharacterMode.MyCharacter)
	{
		m_showInfo = p1;
		if (m_showInfo.m_info._0024vOd() == null || m_showInfo.m_info._0024vOd()._0024wmd() == null)
		{
			Debug.LogError("in CharacterStarCrystalUIController, no  DivineWeapon !!!");
			return;
		}
		ShowStarCrystal();
		ShowCenter();
		ShowPropList();
		UpdateAllStar();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slotBigBtn.onClick.AddListener(OnCenterBtnCb);
		m_slot1.SetActiveSafely(p2: false);
	}

	private void ShowStarCrystal()
	{
		Dictionary<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> enhanceGroupInfoDic = m_showInfo.m_info._0024vOd()._0024wmd().EnhanceGroupInfoDic;
		int num = 0;
		GameObject[] array = new GameObject[6] { m_slotDummy1, m_slotDummy2, m_slotDummy3, m_slotDummy4, m_slotDummy5, m_slotDummy6 };
		m_starCryItems.Clear();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in enhanceGroupInfoDic)
		{
			if (item.Value == null || item.Key == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
			{
				continue;
			}
			_ = item.Value;
			List<ConfigDataDivineWeaponEnhanceUnitInfo> list = item.Value.FindAll((ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo) => configDataDivineWeaponEnhanceUnitInfo.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit);
			list.Sort(FrameListItemCompare);
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in list)
			{
				bool p = false;
				CharacterStarCrystalItemUIController characterStarCrystalItemUIController = CreateAndUpdateItemCtrlByUnitId(array[num], item2, ref p);
				if (p)
				{
					characterStarCrystalItemUIController.EventOnClick += OnEventOnClick;
				}
				m_starCryItems.Add(characterStarCrystalItemUIController);
				num++;
			}
		}
	}

	private CharacterStarCrystalItemUIController CreateAndUpdateItemCtrlByUnitId(GameObject p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, ref bool p3)
	{
		p3 = false;
		CharacterStarCrystalItemUIController characterStarCrystalItemUIController = null;
		characterStarCrystalItemUIController = p1.GetComponentInChildren<CharacterStarCrystalItemUIController>();
		if (characterStarCrystalItemUIController == null)
		{
			p3 = true;
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_slot1.gameObject);
			characterStarCrystalItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterStarCrystalItemUIController>(gameObject);
			gameObject.transform.SetParent(p1.transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
		}
		if (p2 != null)
		{
			Dictionary<int, int> dictionary = m_showInfo.m_info._0024cPC();
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = m_showInfo.m_info._0024Vmd(p2.ID);
			bool p4 = m_showInfo.m_info._0024Xmd(characterDivineWeaponEnhanceUnitInfo);
			int p5 = 0;
			if (dictionary.ContainsKey(p2.ID))
			{
				p5 = dictionary.get_Item(p2.ID);
			}
			_ = characterDivineWeaponEnhanceUnitInfo.Level;
			characterStarCrystalItemUIController.ShowItem(m_showInfo.m_confInfo.ID, p5, p2.ID, characterDivineWeaponEnhanceUnitInfo.Level, p4);
		}
		else
		{
			characterStarCrystalItemUIController.ShowItem(m_showInfo.m_confInfo.ID, 0, 0, 0, p5: false);
		}
		return characterStarCrystalItemUIController;
	}

	private int FrameListItemCompare(ConfigDataDivineWeaponEnhanceUnitInfo p1, ConfigDataDivineWeaponEnhanceUnitInfo p2)
	{
		int num = p1.Index - p2.Index;
		int result = p1.ID - p2.ID;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	private void OnEventOnClick(CharacterStarCrystalItemUIController p1)
	{
		if (EventItemClick != null)
		{
			EventItemClick(p1);
		}
	}

	private void ShowCenter()
	{
		m_centerUnitInfo = null;
		if (m_showInfo.m_info._0024vOd()._0024wmd().EnhanceGroupInfoDic.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, out var value) && value.Count > 0)
		{
			int num = m_showInfo.m_info._0024ApC();
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = value.get_Item(0);
			m_centerUnitInfo = m_showInfo.m_info._0024Vmd(configDataDivineWeaponEnhanceUnitInfo.ID);
			bool flag = m_showInfo.m_info._0024ApC() > 0;
			m_slotBig.SetToUIStateExtra(flag ? "Normal" : "Gray");
			int p = ((num <= 0) ? 1 : num);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = m_centerUnitInfo.GetLevelConf(p);
			m_soulImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			m_soulImageGray.sprite = AssetUtility.GetSprite(levelConf.Icon);
			m_valueText.text = UIUtility.GetChineseNumbers(num);
			m_levelGroup.SetActiveSafely(num > 0);
			string text = ConfigDataUtils._0024Shb(m_centerUnitInfo.Config.NameStrKey);
			if (num > 0)
			{
				text = ConfigDataUtils._0024Shb(m_centerUnitInfo.GetLevelConf(num).NameStrKey);
			}
			m_centerSkillName.text = text;
		}
	}

	private void ShowPropList()
	{
		Dictionary<PropertiesId, int> dictionary = m_showInfo.m_info._0024aNd();
		UIUtility.SetGameObjectChildrenActive(m_propertyGroup, 0);
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpAdditional_S,
			PropertiesId.PropertiesId_AttackAdditional_S,
			PropertiesId.PropertiesId_PhysicDefendAdditional_S,
			PropertiesId.PropertiesId_SpiritAdditional_S,
			PropertiesId.PropertiesId_MagicDefendAdditional_S,
			PropertiesId.PropertiesId_CriticalRateAdditional_S
		};
		int num = 0;
		_ = m_propertyGroup.transform.childCount;
		PropertiesId[] array2 = array;
		foreach (PropertiesId propertiesId in array2)
		{
			Transform child = m_propertyGroup.transform.GetChild(num);
			child.SetActiveSafely(p2: true);
			int value = 0;
			dictionary.TryGetValue(propertiesId, out value);
			CharacterUIUtility.SetPropItem(propertiesId, value, child.gameObject);
			num++;
		}
	}

	private void UpdateAllStar()
	{
		int num = m_showInfo.m_info._0024dPC();
		m_textNum.text = num.ToString();
		m_starAllGroup.SetActiveSafely(num != 0);
	}

	private void OnCenterBtnCb()
	{
		if (EventOnCenterClick != null && m_centerUnitInfo != null)
		{
			EventOnCenterClick(m_centerUnitInfo);
		}
	}
}
