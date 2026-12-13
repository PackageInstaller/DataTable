using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectOrganDecsUIController : UIControllerBase
{
	public BattleActorNpc m_battleActor;

	public bool m_isShowByConfig;

	public SkillDescUIController m_skillDescUIController;

	public int m_organLevelInfoId;

	public ConfigDataSelfBuildSectOrganLevelInfo m_organLevelInfoConfig;

	public ConfigDataSelfBuildSectOrganInfo m_organInfoConfig;

	public ConfigDataFacilitieInfo m_facilitieInfo;

	public ConfigDataCharacterInfo m_characterInfo;

	public ConfigDataCharPropertiesTemplate m_charPropTemplateInfo;

	public CommonUIStateController m_mainUIState;

	public List<CharacterSkillItemUIController> m_skillItemList = new List<CharacterSkillItemUIController>();

	public bool m_isOpenUI;

	public Coroutine m_checkClick;

	public List<RaycastResult> m_raycastResults;

	public PointerEventData m_pointerEventData;

	public bool m_positionIsLeft = true;

	public BattleSkillDescItemUIController m_skillDetailUIController;

	public BuffDescItemUIController m_buffDetailUIController;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailUIState;

	[AutoBind("./Detail/BGGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./Detail/InfoGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_organIcon;

	[AutoBind("./Detail/InfoGroup/PropertyImage1/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_invokeRangeText;

	[AutoBind("./Detail/InfoGroup/PropertyImage2/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_organShapeText;

	[AutoBind("./Detail/InfoGroup/NameAndHp/NameGroup/LevelImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_levelImage;

	[AutoBind("./Detail/InfoGroup/NameAndHp/NameGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_organLevelText;

	[AutoBind("./Detail/InfoGroup/NameAndHp/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_organNameText;

	[AutoBind("./Detail/InfoGroup/NameAndHp/HpGroup/HPValueProgress", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_hPValueProgress;

	[AutoBind("./Detail/InfoGroup/NameAndHp/HpGroup/HpValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hpValueText;

	[AutoBind("./Detail/PropertyGroup/AT", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_aTProperty;

	[AutoBind("./Detail/PropertyGroup/MG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mGProperty;

	[AutoBind("./Detail/PropertyGroup/DF", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dFProperty;

	[AutoBind("./Detail/PropertyGroup/MD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mDProperty;

	[AutoBind("./Detail/DescGroup/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_organDescScrollView;

	[AutoBind("./Detail/DescGroup/DescScrollView/Viewport/Content/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_organDescText;

	[AutoBind("./Detail/SkillGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroupRoot;

	[AutoBind("./Detail/SideState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sideState;

	[AutoBind("./Detail/InfoGroup/NameAndHp/ShieldGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shieldGroupRoot;

	[AutoBind("./Detail/InfoGroup/NameAndHp/ShieldGroup/HPValueProgress", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sheildProgress;

	[AutoBind("./Detail/InfoGroup/NameAndHp/ShieldGroup/HpValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sheildValueText;

	[AutoBind("./SkillDetailRoot/MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillDetailRoot;

	[AutoBind("./SkillDetailRoot/MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_skillPosLeftRightState;

	[AutoBind("./SkillDetailRoot/PosState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillPosUpDownState;

	[AutoBind("./SkillDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	public EmptyImage m_skillDetailBgImage;

	[AutoBind("./BuffDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buffDetailRoot;

	[AutoBind("./BuffDetailRoot/MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buffPosLeftRightState;

	[AutoBind("./BuffDetailRoot/PosState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buffPosUpDownState;

	[AutoBind("./Detail/InfoGroup/NameAndHp/ShieldGroup/ShieldValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shieldLefeTimeText;

	[AutoBind("./BuffDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	public EmptyImage m_buffDetailBgImage;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/OrganAndTrapDescUIPrefab.prefab";

	public event Action EventOnSkillBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelImage.SetActiveSafely(_1: false);
		m_organLevelText.SetActiveSafely(_1: false);
		m_shieldLefeTimeText.SetActiveSafely(_1: false);
		m_mainUIState = GetComponent<CommonUIStateController>();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		for (int i = 0; i < 3; i++)
		{
			CharacterSkillItemUIController characterSkillItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(GameObjectInstanteUtil.Instantiate(asset, m_skillGroupRoot.transform));
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
			m_skillItemList.Add(characterSkillItemUIController);
		}
		EventOnSkillBtnClick += OnSkillBtnClick;
		GameObject gameObject = UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SkillDescListUIPrefab.prefab"), transform);
		m_skillDescUIController = GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(gameObject);
		m_skillDescUIController.EventOnSkillDescCloseBtnClick += OnSkillDescClose;
		m_skillDescUIController.SetActiveSafely(_1: false);
		m_mainUIState.SetToUIStateExtra("Close", true);
		m_skillDetailUIController = GameObjectUtility.AddControllerToGameObject<BattleSkillDescItemUIController>(m_skillDetailRoot.gameObject);
		m_skillDetailBgImage.SetActiveSafely(_1: false);
		m_buffDetailUIController = GameObjectUtility.AddControllerToGameObject<BuffDescItemUIController>(m_buffDetailRoot.gameObject);
		m_organDescText.OnLinkClick.AddListener((string text, string s) =>
		{
			OnSkillLinkTextClickCallBack(text, int.Parse(s));
		});
	}

	private void OnSkillItemClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if (EventOnSkillBtnClick != null)
		{
			EventOnSkillBtnClick();
		}
	}

	public void ShowAndUpdateUIByConfig(int _1, Vector2? _1 = null)
	{
		int num = 0;
		m_organLevelInfoConfig = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(_1);
		if (m_organLevelInfoConfig.CharacterId != 0)
		{
			num = m_organLevelInfoConfig.CharacterId;
		}
		else
		{
			ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(m_organLevelInfoConfig.FacilitieId);
			if (configDataFacilitieInfo != null)
			{
				num = configDataFacilitieInfo.CharacterID;
			}
		}
		m_characterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		SetOrganData(_1, _1: true);
		m_detailUIState.SetToUIStateExtra((m_organLevelInfoConfig.CharacterId != 0) ? "Organ" : "Trap", true);
		HandleScreenPos(_1);
		ShowUI(true, false);
	}

	public void ShowAndUpdateUIByActor(BattleActorChar _1, Vector2? _1 = null)
	{
		m_battleActor = _1 as BattleActorNpc;
		if (!_1._0024ZJC())
		{
			Debug.LogError($"actor 不是门派机关陷阱 actorId:{_1._0024AFC()}");
			return;
		}
		try
		{
			ConfigDataSelfBuildSectOrganLevelInfo organLevelInfoByIdLevel = ConfigDataSelfBuildSectOrganLevelInfo.GetOrganLevelInfoByIdLevel(_1._0024akC(), _1._0024AkC());
			m_characterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1._0024MIC());
			SetOrganData(organLevelInfoByIdLevel.ID, _1: false);
			m_detailUIState.SetToUIStateExtra((m_organLevelInfoConfig.CharacterId != 0) ? "Organ" : "Trap", true);
			HandleScreenPos(_1);
			ShowUI(true, false);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void HandleScreenPos(Vector2? _1)
	{
		if (_1.HasValue)
		{
			m_positionIsLeft = _1.Value.x < (float)Screen.width / 2f;
		}
		else
		{
			m_positionIsLeft = true;
		}
		if (!m_isShowByConfig)
		{
			m_positionIsLeft = !m_positionIsLeft;
		}
		m_sideState.SetToUIStateExtra(m_positionIsLeft ? "Left" : "Right");
	}

	private void SetOrganData(int _1, bool _1)
	{
		m_organLevelInfoId = _1;
		m_isShowByConfig = _1;
		m_organLevelInfoConfig = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(m_organLevelInfoId);
		m_organInfoConfig = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(m_organLevelInfoConfig.OrganId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_organLevelInfoConfig.CharacterId);
		m_charPropTemplateInfo = ((configDataCharacterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0)) : null);
		m_facilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(m_organLevelInfoConfig.FacilitieId);
	}

	public void ShowUI(bool _1, bool _1)
	{
		if (!_1)
		{
			if (m_isOpenUI)
			{
				m_mainUIState.SetToUIStateExtra("Close", _1);
				m_isOpenUI = false;
			}
			if (m_checkClick != null)
			{
				StopCoroutine(m_checkClick);
				m_checkClick = null;
			}
			return;
		}
		if (m_isShowByConfig)
		{
			RefreshUIByConfig();
		}
		else
		{
			RefreshUIByActor();
		}
		m_organDescScrollView.ScrollToTop();
		if (!m_isOpenUI)
		{
			m_mainUIState.SetToUIStateExtra("Show", _1);
			m_isOpenUI = true;
		}
		if (m_checkClick != null)
		{
			StopCoroutine(m_checkClick);
		}
		m_checkClick = StartCoroutine(CheckClickCoroutine());
	}

	private void RefreshBasicInfo()
	{
		if (m_characterInfo == null)
		{
			Debug.LogError("RefreshBasicInfo m_characterInfo==null ");
			return;
		}
		m_organNameText.text = m_characterInfo.Name;
		m_organLevelText.text = m_organLevelInfoConfig.OrganLevel.ToString();
		m_organIcon.sprite = AssetUtility.GetSprite(m_organLevelInfoConfig.Icon);
	}

	private void RefreshFeature()
	{
		int feature = m_organLevelInfoConfig.Feature;
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(feature);
		if (configDataPassiveSkillInfo == null)
		{
			Debug.LogError($"featureInfo==null id:{feature}");
		}
		else
		{
			m_organDescText.text = configDataPassiveSkillInfo.Desc;
		}
	}

	private void RefreshUIByConfig()
	{
		RefreshBasicInfo();
		RefreshInvokeRangeAndShape();
		if (m_organLevelInfoConfig.CharacterId != 0)
		{
			RefreshPropertyUIByConfig();
			RefreshSkillUI();
		}
		RefreshFeature();
	}

	private void RefreshUIByActor()
	{
		RefreshBasicInfo();
		RefreshInvokeRangeAndShape();
		if (m_organLevelInfoConfig.CharacterId != 0)
		{
			RefreshPropertyUIByActor();
			RefreshSkillUI();
		}
		RefreshFeature();
	}

	private IEnumerator CheckClickCoroutine()
	{
		EventSystem eventSystem = EventSystem.current;
		m_pointerEventData = new PointerEventData(eventSystem);
		m_raycastResults = new List<RaycastResult>();
		while (true)
		{
			yield return null;
			if (!DunHuangHelper.IsButtonDown())
			{
				continue;
			}
			if (Input.touchCount > 0)
			{
				m_pointerEventData.position = Input.GetTouch(0).position;
			}
			else
			{
				m_pointerEventData.position = Input.mousePosition;
			}
			_ = m_pointerEventData.position;
			eventSystem.RaycastAll(m_pointerEventData, m_raycastResults);
			bool flag = false;
			if (m_raycastResults.Count == 0)
			{
				flag = false;
			}
			else
			{
				foreach (RaycastResult raycastResult in m_raycastResults)
				{
					if (raycastResult.gameObject == m_bGImage.gameObject || raycastResult.gameObject == m_buffDetailBgImage.gameObject || raycastResult.gameObject == m_skillDetailBgImage.gameObject)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				ShowUI(false, false);
			}
		}
	}

	private void RefreshInvokeRangeAndShape()
	{
		m_invokeRangeText.text = m_organInfoConfig.InvokeRangeText;
		m_organShapeText.text = (m_organInfoConfig.IsGiantism ? "3x3" : "1x1");
	}

	private void RefreshPropertyUIByConfig()
	{
		if (m_organLevelInfoConfig.CharacterId != 0)
		{
			m_hpValueText.text = $"{GetPropertyValue(PropertiesId.PropertiesId_HpBaseMax).ToString()}/{GetPropertyValue(PropertiesId.PropertiesId_HpBaseMax).ToString()}";
			m_hPValueProgress.fillAmount = 1f;
			if (GetPropertyValue(PropertiesId.PropertiesId_ShieldHpBaseMax) > 0)
			{
				m_shieldGroupRoot.SetActiveSafely(_1: true);
				m_sheildValueText.text = $"{GetPropertyValue(PropertiesId.PropertiesId_ShieldHpBaseMax).ToString()}/{GetPropertyValue(PropertiesId.PropertiesId_ShieldHpBaseMax).ToString()}";
				m_sheildProgress.fillAmount = 1f;
			}
			else
			{
				m_shieldGroupRoot.SetActiveSafely(_1: false);
			}
			m_aTProperty.transform.GetChild(3).GetComponent<Text>().text = GetPropertyValue(PropertiesId.PropertiesId_AttackBase).ToString();
			m_mGProperty.transform.GetChild(3).GetComponent<Text>().text = GetPropertyValue(PropertiesId.PropertiesId_SpiritBase).ToString();
			m_dFProperty.transform.GetChild(3).GetComponent<Text>().text = GetPropertyValue(PropertiesId.PropertiesId_PhysicDefendBase).ToString();
			m_mDProperty.transform.GetChild(3).GetComponent<Text>().text = GetPropertyValue(PropertiesId.PropertiesId_MagicDefendBase).ToString();
		}
	}

	private void RefreshPropertyUIByActor()
	{
		m_hpValueText.text = $"{m_battleActor._0024zFC()}/{m_battleActor._0024zFC()}";
		m_hPValueProgress.fillAmount = 1f;
		if (m_battleActor._0024VjC())
		{
			m_shieldGroupRoot.SetActiveSafely(_1: true);
			m_sheildValueText.text = $"{m_battleActor._0024zjC()}/{m_battleActor._0024zjC()}";
			m_sheildProgress.fillAmount = 1f;
		}
		else
		{
			m_shieldGroupRoot.SetActiveSafely(_1: false);
		}
		m_aTProperty.transform.GetChild(3).GetComponent<Text>().text = m_battleActor.GetAttack().ToString();
		m_mGProperty.transform.GetChild(3).GetComponent<Text>().text = m_battleActor.GetSpirit().ToString();
		m_dFProperty.transform.GetChild(3).GetComponent<Text>().text = m_battleActor._0024SfC().ToString();
		m_mDProperty.transform.GetChild(3).GetComponent<Text>().text = m_battleActor._0024TfC().ToString();
	}

	private int GetPropertyValue(PropertiesId _1)
	{
		foreach (CommonPropertyInfo properties in m_charPropTemplateInfo.PropertiesList)
		{
			if (properties.Id == _1)
			{
				return properties.Value;
			}
		}
		return 0;
	}

	private void RefreshSkillUI()
	{
		foreach (CharacterSkillItemUIController skillItem in m_skillItemList)
		{
			skillItem.SetActiveSafely(_1: false);
		}
		for (int i = 0; i < m_organLevelInfoConfig.SkillIdList.Count && i <= 2; i++)
		{
			int num = m_organLevelInfoConfig.SkillIdList.get_Item(i);
			m_skillItemList.get_Item(i).SetActiveSafely(_1: true);
			m_skillItemList.get_Item(i).ShowSkillItemInfo(num, SBSectMechanismUIUtil.GetSkillType(num));
		}
	}

	private void OnSkillBtnClick()
	{
		if (m_checkClick != null)
		{
			StopCoroutine(m_checkClick);
			m_checkClick = null;
		}
		m_skillDescUIController.SetActiveSafely(_1: true);
		m_skillDescUIController.ShowOrganSkillDesc(m_organLevelInfoConfig, _1: true, m_positionIsLeft);
	}

	private void OnSkillDescClose()
	{
		m_checkClick = StartCoroutine(CheckClickCoroutine());
	}

	private void OnSkillLinkTextClickCallBack(string _1, int _1)
	{
		if (_1.Equals("skill"))
		{
			if (m_skillDetailUIController != null)
			{
				m_skillDetailUIController.UpdateSkillInfoWithId(_1, SkillTypeEnum.PositiveSkill, m_characterInfo.IsGiantism);
				m_skillPosLeftRightState.SetToUIStateExtra((!m_positionIsLeft) ? "Left" : "Right");
			}
		}
		else if (_1.Equals("buff") && m_buffDetailUIController != null)
		{
			m_buffDetailUIController.UpdateAndShow(_1);
			m_buffPosLeftRightState.SetToUIStateExtra((!m_positionIsLeft) ? "Left" : "Right");
		}
	}
}
