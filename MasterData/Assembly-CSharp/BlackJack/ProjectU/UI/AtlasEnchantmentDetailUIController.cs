using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasEnchantmentDetailUIController : UIControllerBase
{
	private List<Image> m_equipJobImageList = new List<Image>();

	private GameObjectPool<EnchantmentSuitableCharacterItemUIController> m_suitableHeroItemPool = new GameObjectPool<EnchantmentSuitableCharacterItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./JeweryEffect/HeroNameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText1;

	[AutoBind("./JeweryEffect/HeroNameGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage1;

	[AutoBind("./JeweryEffect/EquipMask/EquipImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage1;

	[AutoBind("./JeweryEffect/EquipMask/EquipQualityBG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityBg1;

	[AutoBind("./JeweryEffect/EquipGroup/LayoutGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_jobIconGroup;

	[AutoBind("./JeweryEffect/EquipIcon/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_equipIconImage;

	[AutoBind("./JeweryEffect/EquipGroup/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_jobStateCtrl;

	[AutoBind("./JeweryEffect/EquipGroup/LayoutGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitTitleText;

	[AutoBind("./JeweryEffect/EquipGroup/LayoutGroup/Text2 (1)", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_suitNameText;

	[AutoBind("./JeweryEffect/EquipGroup/LayoutGroup/ObjToLocationTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tipLocationObj;

	[AutoBind("./JeweryEffect/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./RecommandHero/HeroNameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText2;

	[AutoBind("./RecommandHero/HeroNameGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage2;

	[AutoBind("./RecommandHero/EquipMask/EquipImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage2;

	[AutoBind("./RecommandHero/EquipMask/EquipQualityBG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityBg2;

	[AutoBind("./RecommandHero/EquipGroup/ApproachListScrollView/Viewport/ApproachGroup/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_suitableItemPrefab;

	[AutoBind("./RecommandHero/EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitableGroup;

	[AutoBind("./RecommandHero/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noneGroup;

	protected override void OnBindFiledsCompleted()
	{
		for (int i = 0; i < m_jobIconGroup.childCount; i++)
		{
			Transform child = m_jobIconGroup.GetChild(i).GetChild(0);
			if (!(child == null))
			{
				Image component = child.GetComponent<Image>();
				if (!(child == null))
				{
					m_equipJobImageList.Add(component);
				}
			}
		}
		m_suitableHeroItemPool.Setup(m_suitableItemPrefab, m_suitableItemPrefab.transform.parent.gameObject);
		m_suitNameText.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void RefreshEnchantment(int _1, EAtlasDetailToggle _1)
	{
		switch (_1)
		{
		case EAtlasDetailToggle.EnchantmentDetail:
			RefreshEnchantmentDetail(_1);
			break;
		case EAtlasDetailToggle.EnchantmentRecommandHero:
			RefreshEnchantmentRecommand(_1);
			break;
		}
	}

	public void RefreshEnchantmentDetail(int _1)
	{
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1);
		m_iconImage1.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
		m_nameText1.text = ConfigDataUtils._0024kGb(configDataEnchantmentScrollInfo.NameStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(configDataEnchantmentScrollInfo.DescStrKey);
		UIUtility.SetRareImg(m_qualityImage1, configDataEnchantmentScrollInfo.Rarity);
		AtlasUtils.SetAtlasEnchantmentRareBg(m_qualityBg1, configDataEnchantmentScrollInfo.Rarity);
		foreach (Image equipJobImage in m_equipJobImageList)
		{
			equipJobImage.transform.parent.SetActiveSafely(_1: false);
		}
		int num = 0;
		foreach (CareerType career in configDataEnchantmentScrollInfo.Careers)
		{
			if (num >= m_equipJobImageList.Count)
			{
				break;
			}
			ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(career);
			if (careerShowInfo != null)
			{
				Image image = m_equipJobImageList.get_Item(num);
				image.transform.parent.SetActiveSafely(_1: true);
				image.sprite = AssetUtility.GetSprite(careerShowInfo.CareerImg);
				num++;
			}
		}
		m_jobStateCtrl.SetToUIStateExtra((configDataEnchantmentScrollInfo.Careers.Count > m_equipJobImageList.Count) ? "AllCareer" : "Normal");
		m_equipIconImage.sprite = AssetUtility.GetSprite(CharacterUIUtility.GetEquipTypeImg(configDataEnchantmentScrollInfo.Equip));
		ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(_1);
		bool flag = configDataJewelrySuitInfo != null;
		m_suitTitleText.SetActiveSafely(flag);
		m_suitNameText.SetActiveSafely(flag);
		if (flag)
		{
			m_suitNameText.SetContentText($"「<link type=JewelrySuitInfo value={configDataJewelrySuitInfo.ID} bgcolor=#3a85ffff>{ConfigDataUtils._0024kGb(configDataJewelrySuitInfo.NameStrKey)}</link>」");
		}
	}

	public void RefreshEnchantmentRecommand(int _1)
	{
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1);
		m_iconImage2.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
		m_nameText2.text = ConfigDataUtils._0024kGb(configDataEnchantmentScrollInfo.NameStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(configDataEnchantmentScrollInfo.DescStrKey);
		UIUtility.SetRareImg(m_qualityImage2, configDataEnchantmentScrollInfo.Rarity);
		AtlasUtils.SetAtlasEnchantmentRareBg(m_qualityBg2, configDataEnchantmentScrollInfo.Rarity);
		m_suitableHeroItemPool.Deactive();
		ConfigDataEnchantmentScrollSuitableCharacters configDataEnchantmentScrollSuitableCharacters = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollSuitableCharacters(_1);
		if (configDataEnchantmentScrollSuitableCharacters != null)
		{
			for (int i = 0; i < configDataEnchantmentScrollSuitableCharacters.SuitableCharacterList.Count; i++)
			{
				EnchantmentScrollSuitableCharacterList enchantmentScrollSuitableCharacterList = configDataEnchantmentScrollSuitableCharacters.SuitableCharacterList.get_Item(i);
				m_suitableHeroItemPool.Allocate().Initialize(i, enchantmentScrollSuitableCharacterList);
			}
		}
		bool flag = configDataEnchantmentScrollSuitableCharacters != null && configDataEnchantmentScrollSuitableCharacters.SuitableCharacterList.Count > 0;
		m_suitableGroup.SetActiveSafely(flag);
		m_noneGroup.SetActiveSafely(!flag);
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (_1.Equals("JewelrySuitInfo") && int.TryParse(_1, out var result) && ConfigDataLoader.Instance.GetConfigDataJewelrySuitInfo(result) != null)
		{
			EnchantmentTipUITask.StartUITask(result, null, m_tipLocationObj, 1);
		}
	}
}
