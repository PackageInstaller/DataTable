using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouPropUIController : UIControllerBase
{
	private List<Turple<int, int, int>> m_outTermLst = new List<Turple<int, int, int>>();

	private SBSectHuanShouCrystalPlanInfo m_huanShouPlate;

	private List<SBSectHuanShouCrystalInstance> m_crystalInstances = new List<SBSectHuanShouCrystalInstance>();

	private GameObjectPool<HuanShouTermtemUIController> m_termPool = new GameObjectPool<HuanShouTermtemUIController>();

	private List<HuanShouPropSignItemUIController> m_addProp = new List<HuanShouPropSignItemUIController>();

	private List<HuanShouJieJinPropItemCtrl> m_basicProp = new List<HuanShouJieJinPropItemCtrl>();

	[AutoBind("./TopPropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propGroup;

	[AutoBind("./TopPropertyGroup/Fire", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fire;

	[AutoBind("./TopPropertyGroup/Electric", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_electric;

	[AutoBind("./TopPropertyGroup/Ice", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ice;

	[AutoBind("./TopPropertyGroup/Light", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_light;

	[AutoBind("./TopPropertyGroup/Dark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dark;

	[AutoBind("./TopPropertyGroup/Shadow", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shadow;

	[AutoBind("./ScrollView/Viewport/Content/BasicGroup/AttributeGroup/QiXueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_qiXueGroup;

	[AutoBind("./ScrollView/Viewport/Content/BasicGroup/AttributeGroup/WuFangGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wuFangGroup;

	[AutoBind("./ScrollView/Viewport/Content/BasicGroup/AttributeGroup/WuGongGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wuGongGroup;

	[AutoBind("./ScrollView/Viewport/Content/BasicGroup/AttributeGroup/FaFangGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faFangGroup;

	[AutoBind("./ScrollView/Viewport/Content/BasicGroup/AttributeGroup/FaGongGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faGongGroup;

	[AutoBind("./ScrollView/Viewport/Content/BasicGroup/AttributeGroup/HuiXinGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_huiXinGroup;

	[AutoBind("./ScrollView/Viewport/Content/CrystalVocabularyGroup/VertGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_verbGroup;

	[AutoBind("./ScrollView/Viewport/Content/CrystalVocabularyGroup/VertGroup/Verb1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_verb1;

	[AutoBind("./ScrollView/Viewport/Content/CrystalVocabularyGroup/VertGroup/NoneText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noneText;

	public void UpdateRightInfo(SBSectHuanShouCrystalPlanInfo _1)
	{
		m_huanShouPlate = _1;
		m_crystalInstances.Clear();
		if (m_huanShouPlate == null)
		{
			Debug.LogError("in HuanShouPropUIController, get conf error !!!");
			return;
		}
		foreach (long slotCrystalId in m_huanShouPlate.SlotCrystalIdList)
		{
			SBSectHuanShouCrystalInstance item = GameStaticVar.gamePlayer._0024Pde(slotCrystalId);
			m_crystalInstances.Add(item);
		}
		ShowBasicSign();
		ShowProp();
		ShowTerms();
	}

	public void CleanCache()
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		int childCount = m_propGroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = m_propGroup.transform.GetChild(i).gameObject;
			CreateSingCtrl(gameObject);
		}
		CreatePropCtrl(m_qiXueGroup);
		CreatePropCtrl(m_wuFangGroup);
		CreatePropCtrl(m_wuGongGroup);
		CreatePropCtrl(m_faFangGroup);
		CreatePropCtrl(m_faGongGroup);
		CreatePropCtrl(m_huiXinGroup);
		m_termPool.Setup(m_verb1, m_verbGroup);
		m_verb1.SetActiveSafely(_1: false);
	}

	private void CreateSingCtrl(GameObject _1)
	{
		HuanShouPropSignItemUIController item = GameObjectUtility.AddControllerToGameObject<HuanShouPropSignItemUIController>(_1);
		m_addProp.Add(item);
	}

	private void CreatePropCtrl(GameObject _1)
	{
		HuanShouJieJinPropItemCtrl item = GameObjectUtility.AddControllerToGameObject<HuanShouJieJinPropItemCtrl>(_1);
		m_basicProp.Add(item);
	}

	private void ShowBasicSign()
	{
		ActorSign[] array = new ActorSign[6]
		{
			ActorSign.ActorSign_Fire,
			ActorSign.ActorSign_Electricity,
			ActorSign.ActorSign_Ice,
			ActorSign.ActorSign_Light,
			ActorSign.ActorSign_Shadow,
			ActorSign.ActorSign_Dusk
		};
		int num = 0;
		ActorSign[] array2 = array;
		foreach (ActorSign actorSign in array2)
		{
			if (actorSign != ActorSign.ActorSign_None && num < m_addProp.Count)
			{
				m_addProp.get_Item(num).ShowProp(actorSign, HuanShouUtils.GetElementValue(actorSign, m_crystalInstances));
				num++;
			}
		}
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
			m_basicProp.get_Item(i).ShowProp(propertiesId, GetAllBaseById(propertiesId));
		}
	}

	private void ShowTerms()
	{
		m_termPool.Deactive();
		m_noneText.SetActiveSafely(_1: false);
		List<KeyValuePair<int, int>> list = GameStaticVar.gamePlayer._0024vde(m_huanShouPlate.PlanIdx);
		HuanShouUtils.GetCombineTerms(list, ref m_outTermLst);
		foreach (Turple<int, int, int> item in m_outTermLst)
		{
			bool  = false;
			m_termPool.Allocate(out ).ShowItem(item.Elem2, item.Elem3, m_huanShouPlate);
		}
		m_noneText.SetActiveSafely(list.Count == 0);
	}

	public Fix64 GetAllBaseById(PropertiesId _1)
	{
		Fix64 zero = Fix64.Zero;
		long num = ((m_huanShouPlate.SlotCrystalIdList.Count > 0) ? m_huanShouPlate.SlotCrystalIdList.get_Item(0) : 0);
		foreach (SBSectHuanShouCrystalInstance crystalInstance in m_crystalInstances)
		{
			if (crystalInstance != null)
			{
				Fix64 propVal = GetPropVal(_1, crystalInstance);
				if (num == crystalInstance._0024gme())
				{
					propVal *= new Fix64(1) + (Fix64)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalMainBonus) / new Fix64(10000);
				}
				zero += propVal;
			}
		}
		return zero;
	}

	public Fix64 GetPropVal(PropertiesId _1, SBSectHuanShouCrystalInstance _1)
	{
		Fix64 result = Fix64.Zero;
		switch (_1)
		{
		case PropertiesId.PropertiesId_HpMax_F:
			result = _1._0024Lme();
			break;
		case PropertiesId.PropertiesId_PhysicDefend_F:
			result = _1._0024Mme();
			break;
		case PropertiesId.PropertiesId_Attack_F:
			result = _1._0024mme();
			break;
		case PropertiesId.PropertiesId_MagicDefend_F:
			result = _1._0024Nme();
			break;
		case PropertiesId.PropertiesId_Spirit_F:
			result = _1._0024nme();
			break;
		case PropertiesId.PropertiesId_CriticalRate_F:
			result = _1._0024ome();
			break;
		}
		return result;
	}
}
