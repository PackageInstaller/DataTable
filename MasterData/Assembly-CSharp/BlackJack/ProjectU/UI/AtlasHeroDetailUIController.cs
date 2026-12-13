using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasHeroDetailUIController : UIControllerBase
{
	private int m_heroId;

	private StaticActor m_staticActor;

	private GameObjectPool<AtlasHeroLocationItemUIController> m_locationItemPool = new GameObjectPool<AtlasHeroLocationItemUIController>();

	[AutoBind("./HeroMask/HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_flatActorWrap;

	[AutoBind("./HeroMask/HeroDummy/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./HeroNameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroName;

	[AutoBind("./HeroNameGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./OriginalCharacterNotice/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_originalText;

	[AutoBind("./MagnifierButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_magnifierButton;

	[AutoBind("./StrategyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_strategyButton;

	[AutoBind("./ScrollView/Viewport/Content/TitleGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_locationTitleGroup;

	[AutoBind("./ScrollView/Viewport/Content/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_locationLayoutGroup;

	[AutoBind("./ScrollView/Viewport/Content/LayoutGroup/Attribute1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_locationAttributePrefab;

	[AutoBind("./ScrollView/Viewport/Content/InfoDetail/FirstGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImage;

	[AutoBind("./ScrollView/Viewport/Content/InfoDetail/TypeGroup/AttackTypeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackTypeText;

	[AutoBind("./ScrollView/Viewport/Content/InfoDetail/TypeGroup/RangeValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeValueText;

	[AutoBind("./ScrollView/Viewport/Content/InfoDetail/TypeGroup/MoveValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveValueText;

	[AutoBind("./ScrollView/Viewport/Content/InfoDetail/TypeGroup/JobText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jobText;

	[AutoBind("./ScrollView/Viewport/Content/InfoDetail/TypeGroup/JobIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobIconImage;

	[AutoBind("./ScrollView/Viewport/Content/InfoDetail/ShenBingGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shenBinButton;

	[AutoBind("./ScrollView/Viewport/Content/InfoDetail/ShenBingGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_shenBinIconImage;

	[AutoBind("./ScrollView/Viewport/Content/PropertyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_statusAttributeObj;

	protected override void OnBindFiledsCompleted()
	{
		m_flatActorWrap.Init(m_staticHeroWrap);
		m_locationItemPool.Setup(m_locationAttributePrefab, m_locationAttributePrefab.transform.parent.gameObject);
	}

	public void RefreshHeroDetail(int _1)
	{
		m_heroId = _1;
		m_staticActor = StaticActor.Builder._0024SnB(_1, StaticActorSourceFromType.AtlasUI) as StaticActor;
		if (m_staticActor == null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = m_staticActor._0024mGd();
		m_heroName.text = ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
		UIUtility.SetRareImg(m_qualityImage, m_staticActor._0024IbC(), m_staticActor._0024QeC());
		ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_staticActor._0024qHd();
		m_attackTypeText.text = ConfigDataUtils._0024kGb(configDataSkillRangeInfo.AttackTypeNameStrKey);
		m_rangeValueText.text = ConfigDataUtils._0024kGb(configDataSkillRangeInfo.CommonSkillSelectRangeStrKey);
		m_moveValueText.text = ((int)(long)m_staticActor._0024AbC() / 1000).ToString();
		ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(configDataCharacterInfo.Career);
		if (careerShowInfo != null)
		{
			if (!string.IsNullOrEmpty(careerShowInfo.CareerImg))
			{
				m_jobIconImage.sprite = AssetUtility.GetSprite(careerShowInfo.CareerImg);
			}
			m_jobText.text = ConfigDataUtils._0024kGb(careerShowInfo.NameStrKey);
		}
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
		if (configDataActorSignInfo != null && !string.IsNullOrEmpty(configDataActorSignInfo.RectIconPath))
		{
			m_propertyImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.RectIconPath);
		}
		m_shenBinButton.SetActiveSafely(m_staticActor._0024TGd());
		m_shenBinIconImage.sprite = AssetUtility.GetSprite(m_staticActor._0024WDC().Icon);
		ConfigDataCharacterAtlasInfo configDataCharacterAtlasInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAtlasInfo(_1);
		ConfigDataCharacterOriginData configDataCharacterOriginData = ConfigDataLoader.Instance.GetConfigDataCharacterOriginData(configDataCharacterAtlasInfo.Origin);
		if (configDataCharacterOriginData != null)
		{
			m_originalText.text = ConfigDataUtils._0024kGb(configDataCharacterOriginData.NameStrKey);
		}
		m_locationItemPool.Deactive();
		foreach (int location in configDataCharacterAtlasInfo.Locations)
		{
			m_locationItemPool.Allocate().Refresh(location);
		}
		m_locationTitleGroup.SetActiveSafely(configDataCharacterAtlasInfo.Locations.Count > 0);
		m_locationLayoutGroup.SetActiveSafely(configDataCharacterAtlasInfo.Locations.Count > 0);
		RefreshSpine();
		RefreshProperty();
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_locationLayoutGroup);
	}

	private void RefreshSpine()
	{
		m_flatActorWrap.SetActor(m_staticActor._0024ReC(), EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
		m_flatActorWrap.SetNormalColor();
		m_flatActorWrap.Stop(0f);
	}

	private void RefreshProperty()
	{
		int childCount = m_statusAttributeObj.transform.childCount;
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_MagicDefend_F,
			PropertiesId.PropertiesId_CriticalRate_F
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (i < childCount)
			{
				GameObjectUtility.AddControllerToGameObject<CharacterAttributeUIController>(m_statusAttributeObj.transform.GetChild(i).gameObject).UpdateAttributeItem(array[i], m_staticActor);
			}
		}
	}
}
