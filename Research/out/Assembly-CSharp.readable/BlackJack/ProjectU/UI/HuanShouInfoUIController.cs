using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouInfoUIController : UIControllerBase
{
	public HuanShouInfoUITask.E_HuanShouInfoUIType m_uiType;

	private GameObjectPool<HuanShouInfoHeadItemUIController> m_pool = new GameObjectPool<HuanShouInfoHeadItemUIController>();

	public HuanShouInfoHeadItemUIController m_curItem;

	private List<HuanShouInheritRateItemCtrl> m_rateCtrls = new List<HuanShouInheritRateItemCtrl>();

	private List<HuanShouInheritRateItemCtrl> m_basicCtrl = new List<HuanShouInheritRateItemCtrl>();

	private GameObject m_namePrefabObj;

	private ConfigDataSBSectHuanShouBaseInfo m_singleConf;

	private List<ConfigDataSBSectHuanShouBaseInfo> m_confLst = new List<ConfigDataSBSectHuanShouBaseInfo>();

	private GameObjectPool<HuanShouSkillItemUIController> m_skillPool = new GameObjectPool<HuanShouSkillItemUIController>();

	private GameObjectPool<HuanShouInfoArriveItemCtrl> m_arriPool = new GameObjectPool<HuanShouInfoArriveItemCtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/RightGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_useButton;

	[AutoBind("./Root/RightGroup/ConditionButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_conditionButton;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/LeftGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Root/LeftGroup/ScrollView/Viewport/Content/Plan1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_plan1;

	[AutoBind("./Root/LeftGroup/HuanShouNameGroup/HuanShouNameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_huanShouNameDummy;

	[AutoBind("./Root/RightGroup/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Root/RightGroup/Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/BasicGroup/AttributeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_basicAttributeGroup;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/SuccessRateGroup/AttributeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rateAttributeGroup;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/SkillGroup/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_giftImage;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/SkillGroup/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_giftBtn;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/SkillGroup/LayoutGroup/Skill1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skill1;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/SkillGroup/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroup;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/BefallGroup/VerbLayout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_verbLayout;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/BefallGroup/VerbLayout/Verb1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_verb1;

	[AutoBind("./Root/LeftGroup/ScrollView1/Viewport/Content/BefallGroup/VerbLayout/Verb1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./Root/CenterGroup/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBG;

	[AutoBind("./Root/RightGroup/ButtonChangeState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buttonChangeState;

	public ConfigDataSBSectHuanShouBaseInfo ConfHuanShouInfo
	{
		get
		{
			if (m_uiType == HuanShouInfoUITask.E_HuanShouInfoUIType.List)
			{
				if (m_curItem == null)
				{
					return null;
				}
				return m_curItem.m_huanShouConf;
			}
			return m_singleConf;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1, bool p2)
	{
		string p3;
		if (p1)
		{
			p3 = (p2 ? "Show" : "Show1");
		}
		else
		{
			p3 = (p2 ? "Close" : "Close1");
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p3));
	}

	public void UpdatePanel()
	{
		ShowList();
		if (m_curItem == null || m_curItem.m_huanShouConf == null)
		{
			Debug.LogError("In UpdatePanel, get conf error !");
			return;
		}
		UpdateLstRightInfo(m_curItem.m_huanShouConf);
		UpdateUseBtn();
	}

	public void UpdateSinglePanel(SBSectHuanShouPrefabInstance p1)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = (m_singleConf = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p1._0024fNe()));
		UpdateBasic(configDataSBSectHuanShouBaseInfo, p2: false);
		ShowBasicProp(p1, configDataSBSectHuanShouBaseInfo);
		ShowTalent(configDataSBSectHuanShouBaseInfo);
		UpdateArrDes(configDataSBSectHuanShouBaseInfo);
		UpdateUseBtn();
	}

	public void UpdateSnapPanel(SBSectHuanShouSnapshotInstanceInfo p1)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = (m_singleConf = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p1._0024sNe()));
		UpdateBasic(configDataSBSectHuanShouBaseInfo);
		ShowBasicProp(p1, configDataSBSectHuanShouBaseInfo);
		ShowTalent(configDataSBSectHuanShouBaseInfo);
		UpdateArrDes(configDataSBSectHuanShouBaseInfo);
		UpdateUseBtn();
	}

	private void UpdateUseBtn()
	{
		m_useButton.SetActiveSafely(p2: false);
		m_conditionButton.SetActiveSafely(p2: false);
		m_blackBG.enabled = m_uiType != HuanShouInfoUITask.E_HuanShouInfoUIType.List;
		if (m_uiType == HuanShouInfoUITask.E_HuanShouInfoUIType.List && m_curItem != null)
		{
			bool isUnLock = m_curItem.IsUnLock;
			m_buttonChangeState.SetToUIStateExtra(isUnLock ? "Use" : "Condition");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroWrap.Init(m_staticHeroWrap);
		m_skillPool.Setup(m_skill1.gameObject, m_skillGroup);
		m_skill1.SetActiveSafely(p2: false);
		m_plan1.SetActiveSafely(p2: false);
		m_pool.Setup(m_plan1.gameObject, m_content);
		int childCount = m_rateAttributeGroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			HuanShouInheritRateItemCtrl item = GameObjectUtility.AddControllerToGameObject<HuanShouInheritRateItemCtrl>(m_rateAttributeGroup.transform.GetChild(i).gameObject);
			m_rateCtrls.Add(item);
		}
		childCount = m_basicAttributeGroup.transform.childCount;
		for (int j = 0; j < childCount; j++)
		{
			HuanShouInheritRateItemCtrl item2 = GameObjectUtility.AddControllerToGameObject<HuanShouInheritRateItemCtrl>(m_basicAttributeGroup.transform.GetChild(j).gameObject);
			m_basicCtrl.Add(item2);
		}
		m_arriPool.Setup(m_verb1, m_verbLayout);
		m_verb1.SetActiveSafely(p2: false);
		m_giftBtn.onClick.AddListener(OnTalentCb);
	}

	private void ShowList()
	{
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouBaseInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouBaseInfo())
		{
			m_confLst.Add(item.Value);
		}
		m_pool.Deactive();
		int curSeasonID = SBSectHomeUIUtil.GetCurSeasonID();
		foreach (ConfigDataSBSectHuanShouBaseInfo item2 in m_confLst)
		{
			bool p = false;
			bool p2 = GameStaticVar.gamePlayer._0024Yee(item2.ID);
			if (item2.SeasonId == curSeasonID)
			{
				HuanShouInfoHeadItemUIController huanShouInfoHeadItemUIController = m_pool.Allocate(out p);
				huanShouInfoHeadItemUIController.ShowItem(item2, p2);
				if (p)
				{
					huanShouInfoHeadItemUIController.EventOnClick += ItemCtrlOnEventOnClick;
				}
				if (m_curItem == null)
				{
					m_curItem = huanShouInfoHeadItemUIController;
					m_curItem.SetSelect(p1: true);
				}
			}
		}
	}

	private void ItemCtrlOnEventOnClick(HuanShouInfoHeadItemUIController p1)
	{
		if (p1 == m_curItem)
		{
			Debug.Log("ItemCtrlOnEventOnClick, click the same !!!!");
			return;
		}
		m_curItem.SetSelect(p1: false);
		m_curItem = p1;
		m_curItem.SetSelect(p1: true);
		UpdateLstRightInfo(m_curItem.m_huanShouConf);
	}

	private void UpdateLstRightInfo(ConfigDataSBSectHuanShouBaseInfo p1)
	{
		UpdateBasic(p1);
		ShowBasicProp(p1);
		ShowTalent(p1);
		UpdateArrDes(p1);
		UpdateUseBtn();
	}

	private void ShowBasicProp(SBSectHuanShouPrefabInstance p1, ConfigDataSBSectHuanShouBaseInfo p2)
	{
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpBaseMax,
			PropertiesId.PropertiesId_PhysicDefendBase,
			PropertiesId.PropertiesId_AttackBase,
			PropertiesId.PropertiesId_SpiritBase,
			PropertiesId.PropertiesId_MagicDefendBase,
			PropertiesId.PropertiesId_CriticalRateBase_S
		};
		for (int i = 0; i < array.Length; i++)
		{
			PropertiesId p3 = array[i];
			m_basicCtrl.get_Item(i).ShowProp(p3, p1);
		}
	}

	private void ShowBasicProp(SBSectHuanShouSnapshotInstanceInfo p1, ConfigDataSBSectHuanShouBaseInfo p2)
	{
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpBaseMax,
			PropertiesId.PropertiesId_PhysicDefendBase,
			PropertiesId.PropertiesId_AttackBase,
			PropertiesId.PropertiesId_SpiritBase,
			PropertiesId.PropertiesId_MagicDefendBase,
			PropertiesId.PropertiesId_CriticalRateBase_S
		};
		for (int i = 0; i < array.Length; i++)
		{
			PropertiesId p3 = array[i];
			m_basicCtrl.get_Item(i).ShowProp(p3, p1);
		}
	}

	private void ShowBasicProp(ConfigDataSBSectHuanShouBaseInfo p1)
	{
		PropertiesId[] propIds = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpBaseMax,
			PropertiesId.PropertiesId_PhysicDefendBase,
			PropertiesId.PropertiesId_AttackBase,
			PropertiesId.PropertiesId_SpiritBase,
			PropertiesId.PropertiesId_MagicDefendBase,
			PropertiesId.PropertiesId_CriticalRateBase_S
		};
		PropertiesId[] propGrowthIds = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMaxGrowth,
			PropertiesId.PropertiesId_PhysicDefendGrowth,
			PropertiesId.PropertiesId_AttackGrowth,
			PropertiesId.PropertiesId_SpiritGrowth,
			PropertiesId.PropertiesId_MagicDefendGrowth,
			PropertiesId.PropertiesId_CriticalRateGrowth_S
		};
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		if (configDataCharacterInfo == null)
		{
			Debug.LogError("in ShowBasicProp, conf is null ~~~");
			return;
		}
		RepeatedField<int> propertiesTemplateGroupIds = configDataCharacterInfo.PropertiesTemplateGroupIds;
		if (propertiesTemplateGroupIds.Count <= 0)
		{
			return;
		}
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(propertiesTemplateGroupIds.get_Item(0));
		int i;
		for (i = 0; i < m_basicCtrl.Count; i++)
		{
			HuanShouInheritRateItemCtrl huanShouInheritRateItemCtrl = m_basicCtrl.get_Item(i);
			if (i < configDataCharPropertiesTemplate.PropertiesList.Count)
			{
				RepeatedField<CommonPropertyInfo> propertiesList = configDataCharPropertiesTemplate.PropertiesList;
				CommonPropertyInfo commonPropertyInfo = propertiesList.Find((CommonPropertyInfo commonPropertyInfo2) => commonPropertyInfo2.Id == propIds[i]);
				int num = propertiesList.Find((CommonPropertyInfo commonPropertyInfo2) => commonPropertyInfo2.Id == propGrowthIds[i])?.Value ?? 0;
				num = Mathf.RoundToInt((float)num / 100f);
				int p2 = (commonPropertyInfo?.Value ?? 0) + num;
				huanShouInheritRateItemCtrl.ShowProp(propIds[i], p2);
			}
			else
			{
				huanShouInheritRateItemCtrl.SetActiveSafely(p2: false);
			}
		}
	}

	private void ShowTalent(ConfigDataSBSectHuanShouBaseInfo p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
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
			HuanShouSkillItemUIController huanShouSkillItemUIController = m_skillPool.Allocate(out var p2);
			huanShouSkillItemUIController.ShowSkill(initSkillId, SkillTypeEnum.PositiveSkill);
			if (p2)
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
			HuanShouSkillItemUIController huanShouSkillItemUIController2 = m_skillPool.Allocate(out var p3);
			huanShouSkillItemUIController2.ShowSkill(initPassiveSkillId, SkillTypeEnum.PassiveSkill);
			if (p3)
			{
				huanShouSkillItemUIController2.EventOnSkill += SkillItemCtrlOnEvent;
			}
			num2++;
		}
	}

	private void OnTalentCb()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(ConfHuanShouInfo.CharId);
		HuanShouSkillUITask.StartUITask(null, configDataCharacterInfo.StarSkillIdList.get_Item(0), SkillTypeEnum.PassiveSkill, p4: true);
	}

	private void SkillItemCtrlOnEvent(int p1, SkillTypeEnum p2)
	{
		HuanShouSkillUITask.StartUITask(null, p1, p2);
	}

	private void UpdateBasic(ConfigDataSBSectHuanShouBaseInfo p1, bool p2 = true)
	{
		int charId = p1.CharId;
		if ((charId != 0) & p2)
		{
			m_heroWrap.SetActor(charId, EFlatActorRootType.ActorDetail);
			m_heroWrap.SetNormalColor();
			m_heroWrap.Stop(0f);
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		if (configDataCharacterShowInfo != null && !string.IsNullOrEmpty(configDataCharacterShowInfo.NameImgPrefab))
		{
			if (m_namePrefabObj != null)
			{
				Object.DestroyImmediate(m_namePrefabObj);
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterShowInfo.NameImgPrefab);
			if ((bool)asset)
			{
				m_namePrefabObj = GameObjectInstanteUtil.Instantiate(asset);
				m_namePrefabObj.transform.SetParent(m_huanShouNameDummy.transform, worldPositionStays: false);
			}
		}
	}

	private void UpdateArrDes(ConfigDataSBSectHuanShouBaseInfo p1)
	{
		m_arriPool.Deactive();
		string[] array = new string[3] { p1.ArriveDesc1, p1.ArriveDesc2, p1.ArriveDesc3 };
		for (int i = 0; i < 3; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				m_arriPool.Allocate().ShowItem(array[i]);
			}
		}
	}
}
