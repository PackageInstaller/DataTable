using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouListUIController : UIControllerBase
{
	private List<SBSectHuanShouCrystalPlanInfo> m_planInfos = new List<SBSectHuanShouCrystalPlanInfo>();

	private List<SBSectHuanShouPrefabInstance> m_prefabInstances = new List<SBSectHuanShouPrefabInstance>();

	private List<Turple<int, int, int>> m_outTermLst = new List<Turple<int, int, int>>();

	[AutoBind("./Root/CenterGroup/BottomGroup/AttributesPanel/DescriptionPanel/BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buffGroup;

	private HuanShouListUITask.E_HuanShouType m_uiType;

	private ConfigDataSBSectHuanShouBaseInfo m_huanShouBaseInfo;

	private HuanShouPlateUIController m_plateCtrl;

	private GameObjectPool<HuanShouListHeadItemUIController> m_pool = new GameObjectPool<HuanShouListHeadItemUIController>();

	public HuanShouListHeadItemUIController m_curItem;

	private GameObjectPool<HuanShouSkillItemUIController> m_skillPool = new GameObjectPool<HuanShouSkillItemUIController>();

	private GameObjectPool<HuanShouTermtemUIController> m_termPool = new GameObjectPool<HuanShouTermtemUIController>();

	private List<HuanShouPropSignItemUIController> m_addProp = new List<HuanShouPropSignItemUIController>();

	private List<HuanShouPropItemUIController> m_basicProp = new List<HuanShouPropItemUIController>();

	private GameObject m_namePrefabObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/LeftGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/LeftGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./Root/CenterGroup/LeftTopGroup/PaintButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_paintButton;

	[AutoBind("./Root/CenterGroup/LeftTopGroup/RegroupButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_regroupButton;

	[AutoBind("./Root/CenterGroup/LeftTopGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Root/CenterGroup/RightTopGroup/ButtonSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buttonSwitchState;

	[AutoBind("./Root/CenterGroup/RightTopGroup/SwitchButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_switchButton;

	[AutoBind("./Root/CenterGroup/RightTopGroup/NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameDummy;

	[AutoBind("./Root/CenterGroup/RightTopGroup/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_checkButton;

	[AutoBind("./Root/CenterGroup/RightTopGroup/LevelGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Root/CenterGroup/RightTopGroup/AbilityGroup/Description2/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveText;

	[AutoBind("./Root/CenterGroup/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Root/CenterGroup/Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./Root/CenterGroup/BottomGroup/SkillGroup/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_giftImage;

	[AutoBind("./Root/CenterGroup/BottomGroup/SkillGroup/LayoutGroup/Skill1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skill1;

	[AutoBind("./Root/CenterGroup/BottomGroup/SkillGroup/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroup;

	[AutoBind("./Root/CenterGroup/BottomGroup/AttributesPanel/DescriptionPanel/BuffGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Root/CenterGroup/BottomGroup/AttributesPanel/DescriptionPanel/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Root/CenterGroup/BottomGroup/AttributesPanel/DescriptionPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descriptionPanel;

	[AutoBind("./Root/CenterGroup/BottomGroup/HuanShouPlateDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_plateDummy;

	[AutoBind("./Root/CenterGroup/BottomGroup/AttributesPanel/DescriptionPanel/TitleGroup/InactivateGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_inactivateGroup;

	[AutoBind("./Root/CenterGroup/BottomGroup/AttributesPanel/DescriptionPanel/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_planNameText;

	[AutoBind("./Root/CenterGroup/RightButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rightButton;

	[AutoBind("./Root/CenterGroup/LeftButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leftButton;

	[AutoBind("./Root/CenterGroup/BottomGroup/AttributesPanel/DescriptionPanel/AddGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addGroup;

	[AutoBind("./Root/LeftGroup/BottomAmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_amountText;

	[AutoBind("./Root/LeftGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_rect;

	[AutoBind("./Root/LeftGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Root/LeftGroup/ScrollView/Viewport/Content/Plan1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_plan1;

	[AutoBind("./Root/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup;

	[AutoBind("./Root/RightGroup/TopPropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topPropertyGroup;

	[AutoBind("./Root/RightGroup/TopPropertyGroup/Fire", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fire;

	[AutoBind("./Root/RightGroup/TopPropertyGroup/Electric", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_electric;

	[AutoBind("./Root/RightGroup/TopPropertyGroup/Ice", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ice;

	[AutoBind("./Root/RightGroup/TopPropertyGroup/Light", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_light;

	[AutoBind("./Root/RightGroup/TopPropertyGroup/Dark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dark;

	[AutoBind("./Root/RightGroup/TopPropertyGroup/Shadow", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shadow;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/BasicGroup/AttributeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_attributeGroup;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/BasicGroup/AttributeGroup/QiXueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_qiXueGroup;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/BasicGroup/AttributeGroup/WuFangGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wuFangGroup;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/BasicGroup/AttributeGroup/WuGongGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wuGongGroup;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/BasicGroup/AttributeGroup/FaFangGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faFangGroup;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/BasicGroup/AttributeGroup/FaGongGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faGongGroup;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/BasicGroup/AttributeGroup/HuiXinGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_huiXinGroup;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/BasicGroup/TopTitleGroup/GrowButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_growButton;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/TotalVocabularyGroup/VerbGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ciTiaocontent;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/TotalVocabularyGroup/VerbGroup/Verb1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_verb1;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content/TotalVocabularyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_totalVocabularyGroup;

	[AutoBind("./Root/RightGroup/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chooseButton;

	public SBSectHuanShouPrefabInstance HuanShouPrefabIns => m_curItem.m_huanShouInfo;

	public ConfigDataSBSectHuanShouBaseInfo ConfHuanShouInfo
	{
		get
		{
			if (m_huanShouBaseInfo == null || m_huanShouBaseInfo.ID != HuanShouPrefabIns._0024qme())
			{
				m_huanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(HuanShouPrefabIns._0024qme());
				return m_huanShouBaseInfo;
			}
			return m_huanShouBaseInfo;
		}
	}

	public event Action<SBSectHuanShouPrefabInstance, int> EventOnEmptyItemClick;

	public event Action<SBSectHuanShouCrystalPlanInfo, int> EventOnplateClickl;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(HuanShouListUITask.E_HuanShouType _1, List<SBSectHuanShouPrefabInstance> _1, List<SBSectHuanShouCrystalPlanInfo> _1, int _1)
	{
		m_uiType = _1;
		m_prefabInstances = _1;
		m_planInfos = _1;
		ShowList(_1);
		UpdateRightInfo();
		UpdateDetail();
	}

	public void CleanCache()
	{
		m_curItem = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillPool.Setup(m_skill1.gameObject, m_skillGroup);
		m_skill1.SetActiveSafely(_1: false);
		m_pool.Setup(m_plan1.gameObject, m_content);
		m_plan1.SetActiveSafely(_1: false);
		CreateSingCtrl(m_fire);
		CreateSingCtrl(m_electric);
		CreateSingCtrl(m_ice);
		CreateSingCtrl(m_light);
		CreateSingCtrl(m_dark);
		CreateSingCtrl(m_shadow);
		CreatePropCtrl(m_qiXueGroup);
		CreatePropCtrl(m_wuFangGroup);
		CreatePropCtrl(m_wuGongGroup);
		CreatePropCtrl(m_faFangGroup);
		CreatePropCtrl(m_faGongGroup);
		CreatePropCtrl(m_huiXinGroup);
		m_heroWrap.Init(m_staticHeroWrap);
		m_heroWrap.actionOnClick = OnActorClick;
		m_termPool.Setup(m_verb1, m_ciTiaocontent);
		m_verb1.SetActiveSafely(_1: false);
		m_giftImage.onClick.AddListener(OnTalentCb);
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectHuanShouPrefab);
		});
	}

	private void ShowList(int _1)
	{
		m_pool.Deactive();
		int num = 0;
		int num2 = -1;
		foreach (SBSectHuanShouPrefabInstance prefabInstance in m_prefabInstances)
		{
			bool _2 = false;
			HuanShouListHeadItemUIController huanShouListHeadItemUIController = m_pool.Allocate(out _2);
			huanShouListHeadItemUIController.ShowItem(prefabInstance, num, m_uiType);
			if (_2)
			{
				huanShouListHeadItemUIController.EventOnClick += ItemCtrlOnEventOnClick;
			}
			if (prefabInstance != null)
			{
				if (_1 >= 0)
				{
					if (_1 == prefabInstance._0024yhc() && prefabInstance._0024qme() != 0)
					{
						num2 = num;
						m_curItem = huanShouListHeadItemUIController;
					}
				}
				else if (m_curItem == null && prefabInstance._0024qme() != 0)
				{
					num2 = num;
					m_curItem = huanShouListHeadItemUIController;
				}
			}
			num++;
		}
		if (m_curItem == null)
		{
			m_curItem = m_pool.GetList().Find((HuanShouListHeadItemUIController huanShouListHeadItemUIController2) => huanShouListHeadItemUIController2.m_huanShouInfo != null && huanShouListHeadItemUIController2.m_huanShouInfo._0024qme() != 0);
		}
		if (m_curItem != null)
		{
			m_curItem.SetSelect(_1: true);
		}
		if (num2 > 0)
		{
			UIUtility.SetNormalizeOfScrollIndex(m_rect, num2, m_prefabInstances.Count);
		}
		m_amountText.text = m_prefabInstances.FindAll((SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance) => sBSectHuanShouPrefabInstance != null).Count + "/" + m_prefabInstances.Count;
	}

	private void ItemCtrlOnEventOnClick(HuanShouListHeadItemUIController _1)
	{
		if (_1.m_huanShouInfo == null)
		{
			if (EventOnEmptyItemClick != null)
			{
				EventOnEmptyItemClick(_1.m_huanShouInfo, _1.m_index);
			}
		}
		else if (!(_1 == m_curItem))
		{
			m_curItem.SetSelect(_1: false);
			m_curItem = _1;
			m_curItem.SetSelect(_1: true);
			UpdateRightInfo();
			UpdateDetail();
		}
	}

	private void UpdateRightInfo()
	{
		ShowBasicSign();
		ShowProp();
		ShowTerms();
	}

	private void ShowBasicSign()
	{
		int num = 0;
		ActorSign[] array = new ActorSign[6]
		{
			ActorSign.ActorSign_Fire,
			ActorSign.ActorSign_Electricity,
			ActorSign.ActorSign_Ice,
			ActorSign.ActorSign_Light,
			ActorSign.ActorSign_Shadow,
			ActorSign.ActorSign_Dusk
		};
		foreach (ActorSign actorSign in array)
		{
			if (num < m_addProp.Count)
			{
				m_addProp.get_Item(num).ShowProp(actorSign, HuanShouPrefabIns._0024AMe(actorSign));
				num++;
			}
		}
	}

	private void CreateSingCtrl(GameObject _1)
	{
		HuanShouPropSignItemUIController item = GameObjectUtility.AddControllerToGameObject<HuanShouPropSignItemUIController>(_1);
		m_addProp.Add(item);
	}

	private void ShowProp()
	{
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_MagicDefend_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_CriticalRate_F
		};
		for (int i = 0; i < array.Length; i++)
		{
			PropertiesId propertiesId = array[i];
			m_basicProp.get_Item(i).ShowProp(propertiesId, HuanShouPrefabIns);
		}
	}

	private void ShowTerms()
	{
		m_termPool.Deactive();
		HuanShouUtils.GetCombineTerms(HuanShouPrefabIns._0024bMe(), ref m_outTermLst);
		foreach (Turple<int, int, int> item in m_outTermLst)
		{
			bool  = false;
			m_termPool.Allocate(out ).ShowItem(item.Elem2, item.Elem3, null);
		}
		m_totalVocabularyGroup.SetToUIStateExtra((m_outTermLst.Count > 0) ? "Normal" : "None");
	}

	private void CreatePropCtrl(GameObject _1)
	{
		HuanShouPropItemUIController item = GameObjectUtility.AddControllerToGameObject<HuanShouPropItemUIController>(_1);
		m_basicProp.Add(item);
	}

	private void ShowSkill()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(ConfHuanShouInfo.CharId);
		if (configDataCharacterInfo == null)
		{
			Debug.LogError("In ShowSkill , confChar is null, Huanshou id is  + " + ConfHuanShouInfo.CharId);
			return;
		}
		if (configDataCharacterInfo.StarSkillIdList.Count > 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(configDataCharacterInfo.StarSkillIdList.get_Item(0));
			m_giftImage.GetComponent<Image>().sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
		}
		m_skillPool.Deactive();
		int num = 3;
		int num2 = 0;
		foreach (int initSkillId in configDataCharacterInfo.InitSkillIdList)
		{
			if (num2 >= num)
			{
				break;
			}
			HuanShouSkillItemUIController huanShouSkillItemUIController = m_skillPool.Allocate(out var );
			huanShouSkillItemUIController.ShowSkill(initSkillId, SkillTypeEnum.PositiveSkill);
			if ()
			{
				huanShouSkillItemUIController.EventOnSkill += SkillItemCtrlOnEvent;
			}
			num2++;
		}
		foreach (int initPassiveSkillId in configDataCharacterInfo.InitPassiveSkillIdList)
		{
			if (num2 >= num)
			{
				break;
			}
			HuanShouSkillItemUIController huanShouSkillItemUIController2 = m_skillPool.Allocate(out var _2);
			huanShouSkillItemUIController2.ShowSkill(initPassiveSkillId, SkillTypeEnum.PassiveSkill);
			if (_2)
			{
				huanShouSkillItemUIController2.EventOnSkill += SkillItemCtrlOnEvent;
			}
			num2++;
		}
	}

	private void OnTalentCb()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(ConfHuanShouInfo.CharId);
		HuanShouSkillUITask.StartUITask(null, configDataCharacterInfo.StarSkillIdList.get_Item(0), SkillTypeEnum.PassiveSkill, true);
	}

	private void SkillItemCtrlOnEvent(int _1, SkillTypeEnum _1)
	{
		HuanShouSkillUITask.StartUITask(null, _1, _1);
	}

	private void UpdateDetail()
	{
		ShowSkill();
		ShowHuanShouBasic();
		m_chooseButton.SetActiveSafely(m_uiType == HuanShouListUITask.E_HuanShouType.Save && SBSectHomeUIUtil.IsInReward());
		m_buttonSwitchState.SetToUIStateExtra((m_uiType == HuanShouListUITask.E_HuanShouType.Save) ? "CheckButton" : "SwitchButton");
	}

	private void ShowHuanShouBasic()
	{
		int charId = ConfHuanShouInfo.CharId;
		if (charId != 0)
		{
			m_heroWrap.SetActor(charId, EFlatActorRootType.ActorDetail);
			m_heroWrap.SetNormalColor();
			m_heroWrap.Stop(0f);
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		m_nameText.text = HuanShouUtils.GetPrefabName(HuanShouPrefabIns._0024Pme(), HuanShouPrefabIns._0024yhc());
		m_levelText.text = HuanShouPrefabIns._0024Sme().ToString();
		List<SBSectHuanShouPrefabInstance> list = GameStaticVar.gamePlayer._0024Ude().FindAll((SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance) => sBSectHuanShouPrefabInstance != null && sBSectHuanShouPrefabInstance._0024qme() != 0);
		m_regroupButton.SetActiveSafely(list.Count > 1 && m_uiType == HuanShouListUITask.E_HuanShouType.List);
		m_moveText.text = HuanShouPrefabIns.HuanShouMoveRange();
		if (configDataCharacterShowInfo != null && !string.IsNullOrEmpty(configDataCharacterShowInfo.NameImgPrefab))
		{
			if (m_namePrefabObj != null)
			{
				UnityEngine.Object.DestroyImmediate(m_namePrefabObj);
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterShowInfo.NameImgPrefab);
			if ((bool)asset)
			{
				m_namePrefabObj = GameObjectInstanteUtil.Instantiate(asset);
				m_namePrefabObj.transform.SetParent(m_nameDummy.transform, worldPositionStays: false);
			}
		}
		if (m_plateCtrl != null)
		{
			UnityEngine.Object.DestroyImmediate(m_plateCtrl.gameObject);
			m_plateCtrl = null;
		}
		int num = HuanShouPrefabIns._0024rme();
		int planIdx = HuanShouPrefabIns._0024Qme();
		int num2 = m_planInfos.FindIndex((SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo2) => sBSectHuanShouCrystalPlanInfo2.PlanIdx == planIdx);
		if (num == 0)
		{
			m_leftButton.SetActiveSafely(_1: false);
			m_rightButton.SetActiveSafely(_1: false);
			m_descriptionPanel.SetToUIStateExtra("None");
			m_addGroup.SetActiveSafely(_1: true);
			m_leftButton.SetActiveSafely(num2 > 0);
			m_rightButton.SetActiveSafely(num2 < m_planInfos.Count - 1);
			return;
		}
		m_descriptionPanel.SetToUIStateExtra("Normal");
		m_addGroup.SetActiveSafely(_1: true);
		m_leftButton.SetActiveSafely(num2 > 0);
		m_rightButton.SetActiveSafely(num2 < m_planInfos.Count - 1);
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(num);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataSBSectHuanShouCrystalPlateInfo.Icon);
		m_descText.text = (HuanShouPrefabIns._0024Yhc() ? configDataSBSectHuanShouCrystalPlateInfo.FeatureTermStr : configDataSBSectHuanShouCrystalPlateInfo.ActiveConditionStr);
		if (m_plateCtrl == null)
		{
			m_plateCtrl = HuanShouPlateUIController.CreateItemIcon(m_plateDummy.transform, configDataSBSectHuanShouCrystalPlateInfo);
			HuanShouPlateUIController plateCtrl = m_plateCtrl;
			plateCtrl.EventOnClick = (Action<SBSectHuanShouCrystalPlanInfo, int>)Delegate.Combine(plateCtrl.EventOnClick, new Action<SBSectHuanShouCrystalPlanInfo, int>(OnPlateClick));
		}
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = GameStaticVar.gamePlayer._0024ude().get_Item(planIdx);
		m_plateCtrl.ShowView(sBSectHuanShouCrystalPlanInfo);
		m_planNameText.text = HuanShouUtils.GetPlanName(sBSectHuanShouCrystalPlanInfo.Name, planIdx);
		bool flag = HuanShouUtils.IsCrystalPlateActive(sBSectHuanShouCrystalPlanInfo);
		m_inactivateGroup.SetActiveSafely(!flag);
		m_buffGroup.SetToUIStateExtra(flag ? "Normal" : "Gray");
	}

	private void OnActorClick(FlatActorWrap _1)
	{
	}

	private void OnPlateClick(SBSectHuanShouCrystalPlanInfo _1, int _1)
	{
		if (EventOnplateClickl != null)
		{
			EventOnplateClickl(_1, _1);
		}
	}
}
