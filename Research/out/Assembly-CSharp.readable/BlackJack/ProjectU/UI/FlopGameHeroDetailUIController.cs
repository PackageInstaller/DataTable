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

	public void ShowView(StaticActor p1)
	{
		m_charInfo = p1;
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
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_charInfo._0024IJC());
		m_charInfo._0024aGC();
		m_charInfo._0024xgC();
		m_heroNameText.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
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
		int num = m_charInfo._0024xpC();
		if (num != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(num);
			m_talentImage.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
		}
		int num2 = 0;
		int num3 = 3;
		m_skillPool.Deactive();
		foreach (int item in m_charInfo._0024giC())
		{
			if (num2 >= num3)
			{
				break;
			}
			CreateOrGetSkillItemCtrl(num2).ShowSkillItemInfo(item, SkillTypeEnum.PositiveSkill);
			num2++;
		}
		foreach (int item2 in m_charInfo._0024JiC())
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
		int p = m_charInfo._0024NiC();
		int p2 = CalcTotalCostFromSkillList();
		UIUtility.SetGameObjectChildrenActive(m_costGroup.gameObject, p2);
		UIUtility.SetGameObjectChildrenActive(m_costBGGroup.gameObject, p);
	}

	private int CalcTotalCostFromSkillList()
	{
		int num = 0;
		StaticActor charInfo = m_charInfo;
		foreach (int item in charInfo._0024giC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			num += configDataSkillInfo.SkillPointsCost;
		}
		foreach (int item2 in charInfo._0024JiC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			num += configDataPassiveSkillInfo.SkillPointsCost;
		}
		return num;
	}

	private CharacterSkillItemUIController CreateOrGetSkillItemCtrl(int p1)
	{
		bool p2 = false;
		CharacterSkillItemUIController characterSkillItemUIController = m_skillPool.Allocate(out p2, m_skillGroup.gameObject);
		if (p2)
		{
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
		}
		return characterSkillItemUIController;
	}

	private void UpdateWeaponInfo()
	{
		m_weaponLvText.text = m_charInfo._0024MjC().ToString();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = m_charInfo._0024ojC();
		m_weaponImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		UpdateSoulInfo();
	}

	private void UpdateEnchantingImg()
	{
		IEnumerable<CharacterEquipInfo> enumerable = m_charInfo._0024gMd();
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

	private FlopHeroDetailsWeaponSlotUIController InitWeaponSlotCtrl(GameObject p1)
	{
		FlopHeroDetailsWeaponSlotUIController flopHeroDetailsWeaponSlotUIController = GameObjectUtility.AddControllerToGameObject<FlopHeroDetailsWeaponSlotUIController>(p1);
		flopHeroDetailsWeaponSlotUIController.EventOnSoulStoneClick = OnEventWeaponSlotClick;
		return flopHeroDetailsWeaponSlotUIController;
	}

	private void OnSkillItemClick(CharacterSkillItemUIController p1, IStaticActor p2)
	{
		if (p1.SkillId > 0)
		{
			CommonSkillDescUITask.StartUITask(p1.SkillId, p1.SkillType);
		}
	}

	private void OnEventWeaponSlotClick(FlopHeroDetailsWeaponSlotUIController p1)
	{
		if (p1.soulItemInfo != null)
		{
			SoulItemInfo obj = p1.soulItemInfo._0024fid() as SoulItemInfo;
			obj.InstanceId = 0L;
			SoulStoneDesTask.StartTask(obj, p1.gameObject, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode);
		}
	}

	private void EquiptEchantingCb(CharacterEquipInfo p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1.ScrollId) != null)
		{
			EnchantmentTipUITask.StartUITask(p1, EnchantmentTipMode.TipMode, m_titleGroup, null, null, m_charInfo);
		}
	}
}
