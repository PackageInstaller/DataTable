using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameHeroDetailUIController : UIControllerBase
{
	public StaticActor m_charInfo;

	private GameObjectPool<CharacterSkillItemUIController> m_skillPool = new GameObjectPool<CharacterSkillItemUIController>();

	private List<FlopHeroDetailsWeaponSlotUIController> m_slotCtrlLst = new List<FlopHeroDetailsWeaponSlotUIController>();

	private List<CharacterSingleEnhantUIController> m_enhantLst = new List<CharacterSingleEnhantUIController>();

	public Action<StaticActor> EventOnSkillChangeClick;

	public Action<StaticActor> EventOnWeaponChangeClick;

	public Action<StaticActor> EventOnEquipmentChangeClick;

	[AutoBind("./TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroNameText;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./SkillGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_changeButton;

	[AutoBind("./SkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./SkillGroup/BGImages/CostBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_costBGGroup;

	[AutoBind("./SkillGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroup;

	[AutoBind("./SkillGroup/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentImage;

	[AutoBind("./SkillGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skillChangeButton;

	[AutoBind("./WeaponPanel/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_weaponChangeButton;

	[AutoBind("./Enchantment/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_enchantChangeButton;

	[AutoBind("./WeaponPanel/WeaponInfoGroup/WeaponImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponImage;

	[AutoBind("./WeaponPanel/WeaponInfoGroup/SoulLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLvText;

	[AutoBind("./WeaponPanel/SoulGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulGroup;

	[AutoBind("./WeaponPanel/SoulGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot1;

	[AutoBind("./WeaponPanel/SoulGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot2;

	[AutoBind("./WeaponPanel/SoulGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot3;

	[AutoBind("./Enchantment", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enchantment;

	[AutoBind("./Enchantment/IconGroup/EquipItem1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equipItem1;

	[AutoBind("./Enchantment/IconGroup/EquipItem2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equipItem2;

	[AutoBind("./Enchantment/IconGroup/EquipItem3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equipItem3;

	[AutoBind("./Enchantment/IconGroup/EquipItem4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equipItem4;

	[AutoBind("./Enchantment/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_titleGroup;

	public void ShowView(StaticActor _1)
	{
		m_charInfo = _1;
		if (m_charInfo == null)
		{
			Debug.LogError("In FlopGameHeroDetailUIController,get conf error !!!");
		}
		else
		{
			RefreshView();
		}
	}

	public void RefreshView()
	{
		UpdateProp();
		UpdateSkillInfo();
		UpdateWeaponInfo();
		UpdateEnchantingImg();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		m_skillPool.Setup(asset, m_skillGroup);
		m_slotCtrlLst.Add(InitWeaponSlotCtrl(m_slot1.gameObject));
		m_slotCtrlLst.Add(InitWeaponSlotCtrl(m_slot2.gameObject));
		m_slotCtrlLst.Add(InitWeaponSlotCtrl(m_slot3.gameObject));
		Button[] array = new Button[4] { m_equipItem1, m_equipItem2, m_equipItem3, m_equipItem4 };
		for (int i = 0; i < array.Length; i++)
		{
			CharacterSingleEnhantUIController item = GameObjectUtility.AddControllerToGameObject<CharacterSingleEnhantUIController>(array[i].gameObject);
			m_enhantLst.Add(item);
		}
		m_skillChangeButton.onClick.AddListener(OnSkillChangeBtnClick);
		m_weaponChangeButton.onClick.AddListener(OnWeaponChangeBtnClick);
		m_enchantChangeButton.onClick.AddListener(OnEquipChangeBtnClick);
	}

	private void OnSkillChangeBtnClick()
	{
		if (EventOnSkillChangeClick != null)
		{
			EventOnSkillChangeClick(m_charInfo);
		}
	}

	private void OnWeaponChangeBtnClick()
	{
		if (EventOnWeaponChangeClick != null)
		{
			EventOnWeaponChangeClick(m_charInfo);
		}
	}

	private void OnEquipChangeBtnClick()
	{
		if (EventOnEquipmentChangeClick != null)
		{
			EventOnEquipmentChangeClick(m_charInfo);
		}
	}

	private void UpdateProp()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_charInfo._0024MIC());
		m_charInfo._0024EFC();
		m_charInfo._0024BFC();
		m_heroNameText.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey);
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_MagicDefend_F,
			PropertiesId.PropertiesId_CriticalRate_F
		};
		for (int i = 0; i < m_propertyGroup.transform.childCount; i++)
		{
			Transform child = m_propertyGroup.transform.GetChild(i);
			child.SetActiveSafely(i < array.Length);
			if (i < array.Length)
			{
				CharacterAttributeUIController characterAttributeUIController = child.GetComponent<CharacterAttributeUIController>();
				if (characterAttributeUIController == null)
				{
					characterAttributeUIController = GameObjectUtility.AddControllerToGameObject<CharacterAttributeUIController>(child.gameObject);
				}
				if (characterAttributeUIController != null)
				{
					characterAttributeUIController.UpdateAttributeItem(array[i], m_charInfo);
				}
			}
		}
	}

	private void UpdateSkillInfo()
	{
		int num = m_charInfo._0024YoC();
		if (num != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(num);
			m_talentImage.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
		}
		int num2 = 0;
		int num3 = 3;
		m_skillPool.Deactive();
		foreach (int item in m_charInfo._0024khC())
		{
			if (num2 >= num3)
			{
				break;
			}
			CreateOrGetSkillItemCtrl(num2).ShowSkillItemInfo(item, SkillTypeEnum.PositiveSkill);
			num2++;
		}
		foreach (int item2 in m_charInfo._0024NhC())
		{
			if (num2 >= num3)
			{
				break;
			}
			CreateOrGetSkillItemCtrl(num2).ShowSkillItemInfo(item2, SkillTypeEnum.PassiveSkill);
			num2++;
		}
		UpdateSkillCost();
	}

	private void UpdateSkillCost()
	{
		int num = m_charInfo._0024RhC();
		int num2 = CalcTotalCostFromSkillList();
		UIUtility.SetGameObjectChildrenActive(m_costGroup.gameObject, num2);
		UIUtility.SetGameObjectChildrenActive(m_costBGGroup.gameObject, num);
	}

	private int CalcTotalCostFromSkillList()
	{
		int num = 0;
		StaticActor charInfo = m_charInfo;
		foreach (int item in charInfo._0024khC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			num += configDataSkillInfo.SkillPointsCost;
		}
		foreach (int item2 in charInfo._0024NhC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			num += configDataPassiveSkillInfo.SkillPointsCost;
		}
		return num;
	}

	private CharacterSkillItemUIController CreateOrGetSkillItemCtrl(int _1)
	{
		bool _2 = false;
		CharacterSkillItemUIController characterSkillItemUIController = m_skillPool.Allocate(out _2, m_skillGroup.gameObject);
		if (_2)
		{
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
		}
		return characterSkillItemUIController;
	}

	private void UpdateWeaponInfo()
	{
		m_weaponLvText.text = m_charInfo._0024QiC().ToString();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = m_charInfo._0024siC();
		m_weaponImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		UpdateSoulInfo();
	}

	private void UpdateEnchantingImg()
	{
		IEnumerable<CharacterEquipInfo> enumerable = m_charInfo._0024eLd();
		int num = 0;
		int num2 = 0;
		foreach (CharacterEquipInfo item in enumerable)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.ScrollId);
			CharacterSingleEnhantUIController characterSingleEnhantUIController = m_enhantLst.get_Item(num2);
			num2++;
			characterSingleEnhantUIController.ShowView(configDataEnchantmentScrollInfo);
			CharacterEquipInfo info = item;
			characterSingleEnhantUIController.EventOnClick = () =>
			{
				EquiptEchantingCb(info);
			};
			if (configDataEnchantmentScrollInfo != null)
			{
				num++;
			}
		}
		m_enchantment.SetToUIStateExtra((num == 0) ? "None" : "Normal");
	}

	private void UpdateSoulInfo()
	{
		for (int i = 0; i < m_slotCtrlLst.Count; i++)
		{
			m_slotCtrlLst.get_Item(i).RefreshView(i, m_charInfo);
		}
	}

	private FlopHeroDetailsWeaponSlotUIController InitWeaponSlotCtrl(GameObject _1)
	{
		FlopHeroDetailsWeaponSlotUIController flopHeroDetailsWeaponSlotUIController = GameObjectUtility.AddControllerToGameObject<FlopHeroDetailsWeaponSlotUIController>(_1);
		flopHeroDetailsWeaponSlotUIController.EventOnSoulStoneClick = OnEventWeaponSlotClick;
		return flopHeroDetailsWeaponSlotUIController;
	}

	private void OnSkillItemClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if (_1.SkillId > 0)
		{
			CommonSkillDescUITask.StartUITask(_1.SkillId, _1.SkillType);
		}
	}

	private void OnEventWeaponSlotClick(FlopHeroDetailsWeaponSlotUIController _1)
	{
		if (_1.soulItemInfo != null)
		{
			SoulItemInfo obj = _1.soulItemInfo._0024dhd() as SoulItemInfo;
			obj.InstanceId = 0L;
			SoulStoneDesTask.StartTask(obj, _1.gameObject, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode);
		}
	}

	private void EquiptEchantingCb(CharacterEquipInfo _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.ScrollId) != null)
		{
			EnchantmentTipUITask.StartUITask(_1, EnchantmentTipMode.TipMode, m_titleGroup, null, null, m_charInfo);
		}
	}
}
