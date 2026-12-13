using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorHeroDetailUI : UIControllerBase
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

	public EquipSeparatorSkillUI m_skillUI;

	public EquipSeparatorWeaponUI m_weaponUI;

	public EquipSeparatorAccessoriesUI m_accessoriesUI;

	public EquipSeparatorStarCrystalUI m_starCrystalUI;

	public EquipSeparatorStarSoulUI m_starSoulUI;

	private GodDemonHunLianUIController m_hunlianCtrl;

	public Transform m_skillDesDummy;

	[AutoBind("./InfoGroup/JobGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jobNameText;

	[AutoBind("./InfoGroup/AttackTypeGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackTypeText;

	[AutoBind("./InfoGroup/RangeGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackRangeText;

	[AutoBind("./InfoGroup/MovementGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveNumText;

	[AutoBind("./InfoGroup/MovementGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveTypeText;

	[AutoBind("./InfoGroup/LevelGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_LevelNumText;

	[AutoBind("./InfoGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./PropertyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./ScrollRect /ViewPort/Content/SkillPannelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillPannelGroup;

	[AutoBind("./ScrollRect /ViewPort/Content/WeaponPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponPanelGroup;

	[AutoBind("./ScrollRect /ViewPort/Content/EnchantmentPannelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_accesoriesGroup;

	[AutoBind("./ScrollRect /ViewPort/Content/GodWeapon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystalGroup;

	[AutoBind("./ScrollRect /ViewPort/Content/XingHun", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starSoulGroup;

	[AutoBind("./ScrollRect /ViewPort/Content/HunLianPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hunLianPanel;

	[AutoBind("./ScrollRect /ViewPort/Content/HunLianPanelGroup/HunLianDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hunLianDummy;

	[AutoBind("./ScrollRect ", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	public event Action<int, int> EventOnHunLianSlotClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitUIGroup();
	}

	public void RefreshUI(StaticActor _1, bool _1 = false)
	{
		m_staticActor = _1;
		RefreshTopUI();
		RefreshPropertyUI();
		RefreshHunLianGroup();
		m_skillUI.RefreshUI(m_staticActor, m_skillDesDummy);
		m_weaponUI.RefreshUI(m_staticActor);
		m_accessoriesUI.RefreshUI(m_staticActor);
		m_starCrystalUI.RefreshUI(m_staticActor);
		m_starSoulUI.RefreshUI(m_staticActor);
		if (_1)
		{
			m_scrollRect.ScrollToTop();
		}
	}

	public void RefreshTopUI()
	{
		try
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_staticActor._0024QeC());
			if (m_staticActor != null && configDataCharacterInfo != null)
			{
				ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
				m_jobNameText.SetTextSafely(configDataCareerInfo.Name);
				m_LevelNumText.text = m_staticActor._0024fbC().ToString();
				ActorSignCareerCtrl.SetInfo(m_staticActor, m_propertyDummy);
				ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_staticActor._0024qHd();
				if (configDataSkillRangeInfo != null)
				{
					m_attackTypeText.text = ConfigDataUtils._0024kGb(configDataSkillRangeInfo.AttackTypeNameStrKey);
					m_attackRangeText.text = ConfigDataUtils._0024kGb(configDataSkillRangeInfo.CommonSkillSelectRangeStrKey);
					m_moveNumText.text = ((int)(long)m_staticActor._0024AbC() / 1000).ToString();
					m_moveTypeText.text = UIUtility.GetMoveTypeStr(m_staticActor._0024QeC());
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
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

	private void RefreshHunLianGroup()
	{
		bool flag = m_staticActor != null && GodDemonUIUtil.IsGodDemon(m_staticActor._0024gbC());
		m_hunLianPanel.SetActiveSafely(flag);
		if (flag)
		{
			if (null == m_hunlianCtrl)
			{
				m_hunlianCtrl = GodDemonHunLianUIController.Bind(m_hunLianDummy.transform);
				m_hunlianCtrl.EventOnClickSlot = OnHunLianSlotClick;
			}
			m_hunlianCtrl.UpdateView(m_staticActor, CharacterDetailDataType.EquipSeparator);
		}
	}

	private void OnHunLianSlotClick(int _1, int _1)
	{
		if (EventOnHunLianSlotClick != null)
		{
			EventOnHunLianSlotClick(_1, _1);
		}
	}

	private void InitUIGroup()
	{
		m_skillUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorSkillUI>(m_skillPannelGroup);
		m_weaponUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorWeaponUI>(m_weaponPanelGroup);
		m_accessoriesUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorAccessoriesUI>(m_accesoriesGroup);
		m_starCrystalUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorStarCrystalUI>(m_starCrystalGroup);
		m_starSoulUI = GameObjectUtility.AddControllerToGameObject<EquipSeparatorStarSoulUI>(m_starSoulGroup);
	}
}
