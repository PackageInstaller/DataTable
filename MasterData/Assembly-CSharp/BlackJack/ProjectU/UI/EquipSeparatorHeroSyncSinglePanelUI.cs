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

public class EquipSeparatorHeroSyncSinglePanelUI : UIControllerBase
{
	private PropertiesId[] propertyArr = new PropertiesId[6]
	{
		PropertiesId.PropertiesId_HpMax_F,
		PropertiesId.PropertiesId_Attack_F,
		PropertiesId.PropertiesId_PhysicDefend_F,
		PropertiesId.PropertiesId_Spirit_F,
		PropertiesId.PropertiesId_MagicDefend_F,
		PropertiesId.PropertiesId_CriticalRate_F
	};

	public StaticActor m_staticActor;

	public List<GameObject> m_starImageList = new List<GameObject>();

	public EquipSeparatorSkillUI m_skillUI;

	public EquipSeparatorWeaponUI m_weaponUI;

	public EquipSeparatorAccessoriesUI m_accessoriesUI;

	public EquipSeparatorStarCrystalUI m_starCrystalUI;

	public EquipSeparatorStarSoulUI m_starSoulUI;

	private GodDemonHunLianUIController m_hunlianCtrl;

	[AutoBind("./TitleGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./TitleGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./TitleGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./TitleGroup/WeijieText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./TitleGroup/CombatPowerText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_combatPowerText;

	[AutoBind("./TitleGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./TitleGroup/StarGroup/Image (2)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starImage;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./ScrollRect/ViewPort/Content/SkillPannelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillPannelGroup;

	[AutoBind("./ScrollRect/ViewPort/Content/WeaponPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponPanelGroup;

	[AutoBind("./ScrollRect/ViewPort/Content/EnchantmentPannelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantmentPannelGroup;

	[AutoBind("./ScrollRect/ViewPort/Content/GodWeapon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_godWeapon;

	[AutoBind("./ScrollRect/ViewPort/Content/XingHun", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starSoulGroup;

	[AutoBind("./ScrollRect/ViewPort/Content/HunLianPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hunLianPanel;

	[AutoBind("./ScrollRect/ViewPort/Content/HunLianPanelGroup/HunLianDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hunLianDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_starImageList.Add(UnityEngine.Object.Instantiate(m_starImage, m_starGroup.transform));
		m_starImageList.Add(UnityEngine.Object.Instantiate(m_starImage, m_starGroup.transform));
		m_starImageList.Add(UnityEngine.Object.Instantiate(m_starImage, m_starGroup.transform));
		InitUIGroup();
	}

	public void RefreshUI(StaticActor p1, Transform p2, CharacterDetailDataType p3)
	{
		m_staticActor = p1;
		RefreshTopUI();
		RefreshPropertyUI();
		RefreshHunLianGroup(p3);
		m_skillUI.RefreshUI(m_staticActor, p2);
		m_weaponUI.RefreshUI(m_staticActor);
		m_accessoriesUI.RefreshUI(m_staticActor);
		m_starCrystalUI.RefreshUI(m_staticActor);
		m_starSoulUI.RefreshUI(m_staticActor);
		m_scrollRect.ScrollToTop();
	}

	private void InitUIGroup()
	{
		m_skillUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorSkillUI>(m_skillPannelGroup);
		m_weaponUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorWeaponUI>(m_weaponPanelGroup);
		m_accessoriesUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorAccessoriesUI>(m_enchantmentPannelGroup);
		m_starCrystalUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorStarCrystalUI>(m_godWeapon);
		m_starSoulUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorStarSoulUI>(m_starSoulGroup);
	}

	public void RefreshTopUI()
	{
		try
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_staticActor._0024IJC());
			if (m_staticActor != null && configDataCharacterInfo != null)
			{
				m_levelText.text = m_staticActor._0024WgC().ToString();
				ActorSignCareerCtrl.SetInfo(m_staticActor, m_propertyDummy);
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo(m_staticActor._0024JJC());
				m_heroImage.sprite = AssetUtility.GetSprite(characterShowInfo.Head);
				m_combatPowerText.text = m_staticActor._0024AKC().ToString();
				UIUtility.SetRareImg(m_qualityImage, m_staticActor._0024aGC(), m_staticActor._0024IJC());
				RefreshStarUI();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void RefreshStarUI()
	{
		for (int i = 0; i < m_starImageList.Count; i++)
		{
			m_starImageList.get_Item(i).SetActiveSafely(i < m_staticActor._0024xgC() - 3);
		}
	}

	public void RefreshPropertyUI()
	{
		int childCount = m_propertyGroup.transform.childCount;
		for (int i = 0; i < propertyArr.Length; i++)
		{
			if (i < childCount)
			{
				GameObjectUtility.AddControllerToGameObject<CharacterAttributeUIController>(m_propertyGroup.transform.GetChild(i).gameObject).UpdateAttributeItem(propertyArr[i], m_staticActor);
			}
		}
	}

	private void RefreshHunLianGroup(CharacterDetailDataType p1)
	{
		bool flag = m_staticActor != null && GodDemonUIUtil.IsGodDemon(m_staticActor._0024XgC());
		m_hunLianPanel.SetActiveSafely(flag);
		if (flag)
		{
			if (null == m_hunlianCtrl)
			{
				m_hunlianCtrl = GodDemonHunLianUIController.Bind(m_hunLianDummy);
			}
			m_hunlianCtrl.UpdateView(m_staticActor, p1);
		}
	}
}
