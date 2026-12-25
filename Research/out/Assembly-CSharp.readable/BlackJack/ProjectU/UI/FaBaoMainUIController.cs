using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoMainUIController : UIControllerBase
{
	public FaBaoItemUIController m_curFaBaoCtrl;

	private GameObjectPool<FaBaoItemUIController> m_pool = new GameObjectPool<FaBaoItemUIController>();

	private FlatActor m_faBaoSpine;

	private FaBaoSkillIconUIController m_skillIconCtrl;

	private List<FaBaoMainPropUIController> m_propList = new List<FaBaoMainPropUIController>();

	public FaBaoMainLockCtrl m_lockCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./LockMag", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockMag;

	[AutoBind("./Main/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Main/Title/Level/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Main/Title/Level/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_levelImg;

	[AutoBind("./Main/Attribute/ItemBig/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummy;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Lock/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	[AutoBind("./Lock", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lockObj;

	[AutoBind("./RemindGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_remindGroup;

	[AutoBind("./RemindGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lvCondText;

	[AutoBind("./HorizontalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_horizontalGroup;

	[AutoBind("./Main/ButtonFa/ShowButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_showButton;

	[AutoBind("./Main/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Main/ScrollRect/ViewPort/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_item;

	[AutoBind("./Main/Attribute/ItemBig/ItemLittleGroup/ItemLittDummy6/ItemHP", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemHP;

	[AutoBind("./Main/Attribute/ItemBig/ItemLittleGroup/ItemLittDummy5/ItemAD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemAD;

	[AutoBind("./Main/Attribute/ItemBig/ItemLittleGroup/ItemLittDummy4/ItemMag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemMag;

	[AutoBind("./Main/Attribute/ItemBig/ItemLittleGroup/ItemLittDummy3/ItemDef", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDef;

	[AutoBind("./Main/Attribute/ItemBig/ItemLittleGroup/ItemLittDummy2/ItemMD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemMD;

	[AutoBind("./Main/Attribute/ItemBig/ItemLittleGroup/ItemLittDummy1/ItemUnder", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemUnder;

	[AutoBind("./Main/ButtonFa/Button", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_buttonFa;

	[AutoBind("./Main/ButtonFa/Button/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buttonFaRedMark;

	[AutoBind("./Main/ButtonFa/ShowButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_redMark;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./Main/Title/PropertyGroup/Fire", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fire;

	public ConfigDataFaBaoInfo CurFaBaoConf
	{
		get
		{
			if (!(m_curFaBaoCtrl != null))
			{
				return null;
			}
			return m_curFaBaoCtrl.ConfFaBaoInfo;
		}
	}

	public FaBaoActor CurFaBaoActor
	{
		get
		{
			if (!(m_curFaBaoCtrl != null))
			{
				return null;
			}
			return m_curFaBaoCtrl.m_faBaoActor;
		}
	}

	public event Action<int> EventOnUnLockCb;

	public event Action<ConfigDataFaBaoInfo> EventOnFaBaoCb;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1 = 0)
	{
		ShowFaBaoList(p1);
		ShowFaBaoDetail();
		ShowProp();
		ShowUnLock();
	}

	public void CleanCache()
	{
		m_curFaBaoCtrl = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		GameObject[] array = new GameObject[6] { m_itemHP, m_itemAD, m_itemMag, m_itemDef, m_itemMD, m_itemUnder };
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject == null))
			{
				FaBaoMainPropUIController item = GameObjectUtility.AddControllerToGameObject<FaBaoMainPropUIController>(gameObject);
				m_propList.Add(item);
			}
		}
		m_pool.Setup(m_item.gameObject, m_content);
		m_item.SetActiveSafely(p2: false);
		m_skillIconCtrl = FaBaoSkillIconUIController.CreateIcon(m_itemDummy.transform);
		m_skillIconCtrl.EventOnClick = OnFaBaoIcnClick;
		m_lockCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoMainLockCtrl>(m_lockMag.gameObject);
		m_lockCtrl.EventOnUnlock = OnUnlockCb;
	}

	private void ShowFaBaoDetail()
	{
		if (m_curFaBaoCtrl == null)
		{
			Debug.LogError("In ShowFaBaoDetail, get conf error!!!");
			return;
		}
		m_nameText.text = ConfigDataUtils._0024Shb(CurFaBaoConf.NameStrKey);
		int p = ((CurFaBaoActor != null) ? CurFaBaoActor._0024QOC() : 0);
		m_levelText.text = UIUtility.GetComplexChineseNumber(p);
		m_levelText.SetActiveSafely(CurFaBaoActor._0024rOC());
		m_levelImg.SetActiveSafely(CurFaBaoActor._0024rOC());
		CreateFaBaoSpine();
		m_skillIconCtrl.ShowIcon(CurFaBaoActor);
		m_buttonFa.SetActiveSafely(CurFaBaoActor._0024rOC());
		m_fire.SetActiveSafely(p2: false);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)CurFaBaoConf.ActorSign);
		if (configDataActorSignInfo != null && CurFaBaoConf.ActorSign != ActorSign.ActorSign_None)
		{
			m_fire.SetActiveSafely(p2: true);
			m_fire.sprite = AssetUtility.GetSprite(configDataActorSignInfo.SmallRectIconPath);
		}
		string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID), CurFaBaoActor._0024qOC());
		int num = Singleton<RedPointSystem>.Instance._0024xPb(p2);
		m_buttonFaRedMark.SetActiveSafely(num > 0);
		int num2 = GameStaticVar.gamePlayer._0024ixd();
		m_redMark.SetActiveSafely(FaBaoUtility.GetFabaoNewCarryId() != num2 && FaBaoUtility.GetFabaoNewCarryId() != 0);
	}

	private void CreateFaBaoSpine()
	{
		ClearFaoBaoActor();
		m_faBaoSpine = FaBaoUtility.CreateSpine(CurFaBaoConf.Spine, m_spineDummy.gameObject);
	}

	private void ClearFaoBaoActor()
	{
		if (m_faBaoSpine != null)
		{
			GameObject obj = m_faBaoSpine.gameObject;
			UnityEngine.Object.Destroy(m_faBaoSpine);
			UnityEngine.Object.DestroyImmediate(obj);
		}
		m_faBaoSpine = null;
	}

	private void ShowFaBaoList(int p1)
	{
		m_pool.Deactive();
		Dictionary<int, ConfigDataFaBaoInfo> allConfigDataFaBaoInfo = ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo();
		List<ConfigDataFaBaoInfo> list = new List<ConfigDataFaBaoInfo>();
		foreach (KeyValuePair<int, ConfigDataFaBaoInfo> item in allConfigDataFaBaoInfo)
		{
			if (item.Value.IsDevType())
			{
				list.Add(item.Value);
			}
		}
		list.Sort(OnBagItemSort);
		foreach (ConfigDataFaBaoInfo item2 in list)
		{
			bool p2 = false;
			FaBaoItemUIController faBaoItemUIController = m_pool.Allocate(out p2);
			if (p2)
			{
				faBaoItemUIController.EventOnClick += OnItemClick;
			}
			faBaoItemUIController.ShowItem(item2);
			if (p1 == 0)
			{
				if (m_curFaBaoCtrl == null)
				{
					m_curFaBaoCtrl = faBaoItemUIController;
				}
			}
			else if (p1 == item2.ID)
			{
				m_curFaBaoCtrl = faBaoItemUIController;
			}
		}
		if ((bool)m_curFaBaoCtrl)
		{
			m_curFaBaoCtrl.SetSelect(p1: true);
		}
	}

	private static int OnBagItemSort(ConfigDataFaBaoInfo p1, ConfigDataFaBaoInfo p2)
	{
		FaBaoActor faBaoActor = GameStaticVar.gamePlayer._0024YtD(p1.ID) as FaBaoActor;
		FaBaoActor obj = GameStaticVar.gamePlayer._0024YtD(p2.ID) as FaBaoActor;
		int num = (faBaoActor._0024rOC() ? 1 : 0);
		int num2 = (obj._0024rOC() ? 1 : 0) - num;
		int num3 = p1.Sort - p2.Sort;
		if (num2 != 0)
		{
			return num2;
		}
		if (num3 != 0)
		{
			return num3;
		}
		return p1.ID - p2.ID;
	}

	private void OnItemClick(FaBaoItemUIController p1)
	{
		if ((bool)m_curFaBaoCtrl)
		{
			m_curFaBaoCtrl.SetSelect(p1: false);
		}
		m_curFaBaoCtrl = p1;
		p1.SetSelect(p1: true);
		ShowFaBaoDetail();
		ShowProp();
		ShowUnLock();
	}

	private void ShowProp()
	{
		if (m_curFaBaoCtrl == null || m_curFaBaoCtrl.m_faBaoActor == null)
		{
			Debug.LogError("In ShowProp,  error!!!");
			return;
		}
		FaBaoActor faBaoActor = m_curFaBaoCtrl.m_faBaoActor;
		PropertiesId[] array = new PropertiesId[5]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_MagicDefend_F
		};
		for (int i = 0; i < array.Length; i++)
		{
			PropertiesId propertiesId = array[i];
			m_propList.get_Item(i).ShowProp(p3: faBaoActor._0024LGC(propertiesId), p1: faBaoActor._0024qOC(), p2: propertiesId);
		}
	}

	private void ShowUnLock()
	{
		if (m_curFaBaoCtrl.IsUnlock)
		{
			m_lockObj.SetActiveSafely(p2: false);
			m_lockCtrl.SetActiveSafely(p2: false);
			m_remindGroup.SetActiveSafely(p2: false);
			return;
		}
		string text = ConfigDataUtils._0024Shb(m_curFaBaoCtrl.ConfFaBaoInfo.UnLockTipStrKey);
		int p = 0;
		bool flag = GameStaticVar.gamePlayer._0024jTD(m_curFaBaoCtrl.m_faBaoActor, m_curFaBaoCtrl.ConfFaBaoInfo.UnlockCondInfoList, out p);
		FaBaoCondInfo p2 = null;
		bool flag2 = FaBaoUtility.IsFaBaoCondMatch(m_curFaBaoCtrl.m_faBaoActor, m_curFaBaoCtrl.m_faBaoActor._0024Fqd().UnlockCondInfoList, FaBaoConditionType.FaBaoConditionType_PlayerLevel, out p, out p2);
		m_remindGroup.SetActiveSafely(p2: false);
		if (!flag2 && p2 != null)
		{
			m_remindGroup.SetToUIStateExtra("Show");
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_HuanShouTip3);
			m_lvCondText.text = string.Format(format, p2.P1);
			m_lockCtrl.SetActiveSafely(p2: false);
		}
		else
		{
			m_lockCtrl.ShowView(m_curFaBaoCtrl.ConfFaBaoInfo, m_curFaBaoCtrl.IsUnlock);
		}
		m_lockObj.SetActiveSafely((!string.IsNullOrEmpty(text) && !flag) & flag2);
		m_lockText.text = text;
	}

	private void OnUnlockCb(int p1)
	{
		FaBaoCondInfo p2 = null;
		int p3 = 0;
		if (!FaBaoUtility.IsFaBaoCondMatch(m_curFaBaoCtrl.m_faBaoActor, m_curFaBaoCtrl.m_faBaoActor._0024Fqd().UnlockCondInfoList, FaBaoConditionType.FaBaoConditionType_PlayerLevel, out p3, out p2) && p2 != null)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HuanShouTip3), p2.P1));
		}
		else if (EventOnUnLockCb != null)
		{
			EventOnUnLockCb(p1);
		}
	}

	private void OnFaBaoIcnClick(ConfigDataFaBaoInfo p1)
	{
		if (EventOnFaBaoCb != null)
		{
			EventOnFaBaoCb(p1);
		}
	}
}
