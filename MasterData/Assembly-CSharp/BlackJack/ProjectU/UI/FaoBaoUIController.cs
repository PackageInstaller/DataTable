using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaoBaoUIController : UIControllerBase
{
	public FaoBaoUITask m_belongTask;

	private int m_faBaoId;

	private FaoBaoUITask.FaBaoUIType m_uiType;

	private FlatActor m_faBaoSpine;

	private StateToggleGroup m_toggleGroup = new StateToggleGroup();

	private List<ToggleStateBtnUIController> m_toggleList = new List<ToggleStateBtnUIController>();

	private List<FaBaoMainPropUIController> m_propList = new List<FaBaoMainPropUIController>();

	public FaBaoSoulUIController m_soulCtrl;

	public FaBaoJuHuaUIController m_juHuaCtrl;

	public FaBaoFuMoUIController m_fuMoCtrl;

	private CommonCurrencyItemsUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Detail/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/Title/Level/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/Toggle/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_item1;

	[AutoBind("./Detail/Toggle/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_item2;

	[AutoBind("./Detail/Toggle/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_item3;

	[AutoBind("./Detail/Toggle/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private RedPointComponent m_item1RedCmp;

	[AutoBind("./Detail/Toggle/Item1/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1RedPoint;

	[AutoBind("./Detail/Toggle/Item2/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item2RedPoint;

	[AutoBind("./Detail/Toggle/Item3/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item3RedPoint;

	[AutoBind("./Detail/DetailToggle/SoulButtonGroup/Button1/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_button1RedPoint;

	[AutoBind("./Detail/DetailToggle/SoulButtonGroup/Button2/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bagRedPoint;

	[AutoBind("./Detail/DetailToggle/Attribute/ItemLittleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemLittleGroup;

	[AutoBind("./Detail/DetailToggle/SoulButtonGroup/Button1/ImagePattern/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_button1NumTxt;

	[AutoBind("./Detail/DetailToggle/SoulButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button1;

	[AutoBind("./Detail/DetailToggle/SoulButtonGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonBag;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummy;

	[AutoBind("./Detail/DetailToggle", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_detailToggleStateCtrl;

	[AutoBind("./Detail/DetailToggle/ItemGroupSoul", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGroupSoul;

	[AutoBind("./Detail/DetailToggle/ItemGroupHua", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGroupJuHua;

	[AutoBind("./Detail/DetailToggle/ItemGroupMagic", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGroupFuMo;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./PlayerCurrency/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_currency1;

	[AutoBind("./PlayerCurrency/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currency1Txt;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./Detail/Title/PropertyGroup/Fire", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fire;

	[AutoBind("./BlackBGButton/Scene_Fabao2_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public SpineActor m_bgActor;

	[AutoBind("./PlayerCurrency/Currency2/AddButtonSp", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButtonSp;

	public FaoBaoUITask.FaBaoUIType CurUiType => m_uiType;

	public ConfigDataFaBaoInfo CurFaBaoConf { get; set; }

	public FaBaoActor CurFaBaoActor { get; set; }

	public event Action<FaoBaoUITask.FaBaoUIType> EventOnToggleCb;

	public event Action<FaBaoActor> EventOnFaBaoJuHua;

	public event Action<FaBaoActor, ConfigDataFaBaoForgeSlotInfo> EventOnFaBaoLingJiClick;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close", false, true));
	}

	public void UpdateView(int _1, FaoBaoUITask.FaBaoUIType _1)
	{
		m_faBaoId = _1;
		m_uiType = _1;
		CurFaBaoConf = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1);
		CurFaBaoActor = GameStaticVar.gamePlayer._0024WsD(_1) as FaBaoActor;
		if (CurFaBaoActor == null)
		{
			Debug.LogError("In UpdateView, CurFaBaoActor is null ~~~ ");
			return;
		}
		ShowFaBaInfo();
		ShowProp();
		UpdateToggle();
		ShowDetailToggle();
		UpdateCurrency();
		UpdateBottomBtnGroup();
		UpdateRedPoints();
		m_addButtonSp.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBaoLinbaoFragmentExchange, _1: false));
	}

	public void UpdateRedPoints()
	{
		m_item1RedCmp._0024Fpb();
		m_item1RedCmp._0024Gpb(0, CurFaBaoConf.ID.ToString());
		m_item2RedPoint.SetActiveSafely(FaBaoUtility.IsFaBaoJuHuaShowRedPoint(CurFaBaoActor));
		m_item3RedPoint.SetActiveSafely(FaBaoUtility.ClientIsFaBaoFuMoShowRedPoint(CurFaBaoActor));
		m_button1RedPoint.SetActiveSafely(FaBaoUtility.IsFaBaoLingBaoExtractShowRedPoint());
		m_bagRedPoint.SetActiveSafely(FaBaoUtility.m_newLinBaoIds.Count > 0);
	}

	public void CleanCache()
	{
		m_uiType = FaoBaoUITask.FaBaoUIType.Soul;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggleGroup.actionOnSelectionChanged = ActionOnModeChanged;
		AddLinBao(m_item1, FaoBaoUITask.FaBaoUIType.Soul);
		AddLinBao(m_item2, FaoBaoUITask.FaBaoUIType.Hua);
		AddLinBao(m_item3, FaoBaoUITask.FaBaoUIType.Magic);
		foreach (ToggleStateBtnUIController toggle in m_toggleList)
		{
			m_toggleGroup._0024USb(toggle);
		}
		OnAddPropCtrl();
		m_soulCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoSoulUIController>(m_itemGroupSoul);
		m_juHuaCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoJuHuaUIController>(m_itemGroupJuHua);
		m_fuMoCtrl = GameObjectUtility.AddControllerToGameObject<FaBaoFuMoUIController>(m_itemGroupFuMo);
		FaBaoJuHuaUIController juHuaCtrl = m_juHuaCtrl;
		juHuaCtrl.EventOnJuHuaBtnClick = (Action<FaBaoActor>)Delegate.Combine(juHuaCtrl.EventOnJuHuaBtnClick, new Action<FaBaoActor>(OnEventFaBaoJuHua));
		FaBaoJuHuaUIController juHuaCtrl2 = m_juHuaCtrl;
		juHuaCtrl2.EventOnLingJiSlotClick = (Action<FaBaoActor, ConfigDataFaBaoForgeSlotInfo>)Delegate.Combine(juHuaCtrl2.EventOnLingJiSlotClick, new Action<FaBaoActor, ConfigDataFaBaoForgeSlotInfo>(OnEventFaBaoLingJiClick));
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrency);
		m_itemCtrl.RegisterItemClick(OnPastActivityCurrencyItemClick);
		m_addButtonSp.onClick.AddListener(OnShowExangeClick);
		m_bgActor.Init();
	}

	public override void Clear()
	{
		base.Clear();
		m_soulCtrl.Clear();
		m_juHuaCtrl.Clear();
		m_fuMoCtrl.Clear();
	}

	private void AddLinBao(ToggleStateBtnUIController _1, FaoBaoUITask.FaBaoUIType _1)
	{
		m_toggleList.Add(_1);
		_1._0024xSb(_1);
	}

	private void OnAddPropCtrl()
	{
		for (int i = 0; i < m_itemLittleGroup.transform.childCount; i++)
		{
			FaBaoMainPropUIController item = GameObjectUtility.AddControllerToGameObject<FaBaoMainPropUIController>(m_itemLittleGroup.transform.GetChild(i).GetChild(0).gameObject);
			m_propList.Add(item);
		}
	}

	private void OnEventFaBaoLingJiClick(FaBaoActor _1, ConfigDataFaBaoForgeSlotInfo _1)
	{
		if (EventOnFaBaoLingJiClick != null)
		{
			EventOnFaBaoLingJiClick(_1, _1);
		}
	}

	private void OnEventFaBaoJuHua(FaBaoActor _1)
	{
		if (EventOnFaBaoJuHua != null)
		{
			EventOnFaBaoJuHua(_1);
		}
	}

	private void ShowFaBaInfo()
	{
		if (CurFaBaoConf == null)
		{
			Debug.LogError("In ShowFaBaoDetail, get conf error!!!");
			return;
		}
		m_nameText.text = ConfigDataUtils._0024MGb(CurFaBaoConf.NameStrKey);
		m_levelText.text = UIUtility.GetComplexChineseNumber(CurFaBaoActor._0024sNC());
		CreateFaBaoSpine();
		m_fire.SetActiveSafely(_1: false);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)CurFaBaoConf.ActorSign);
		if (configDataActorSignInfo != null && CurFaBaoConf.ActorSign != ActorSign.ActorSign_None)
		{
			m_fire.SetActiveSafely(_1: true);
			m_fire.sprite = AssetUtility.GetSprite(configDataActorSignInfo.SmallRectIconPath);
		}
	}

	private void UpdateToggle()
	{
		ToggleStateBtnUIController toggleStateBtnUIController = m_item1;
		if (m_uiType == FaoBaoUITask.FaBaoUIType.Hua)
		{
			toggleStateBtnUIController = m_item2;
		}
		else if (m_uiType == FaoBaoUITask.FaBaoUIType.Magic)
		{
			toggleStateBtnUIController = m_item3;
		}
		m_toggleGroup._0024tSb(toggleStateBtnUIController, true, false);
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

	private void ShowProp()
	{
		if (CurFaBaoActor == null)
		{
			Debug.LogError("In ShowProp, get conf error!!!");
			return;
		}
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
			FaBaoMainPropUIController faBaoMainPropUIController = m_propList.get_Item(i);
			Fix64 fix = CurFaBaoActor._0024qFC(propertiesId);
			faBaoMainPropUIController.ShowProp(CurFaBaoActor._0024RNC(), propertiesId, fix);
		}
	}

	private void ActionOnModeChanged(ToggleStateBtnUIController _1)
	{
		FaoBaoUITask.FaBaoUIType uiType = (FaoBaoUITask.FaBaoUIType)_1._0024XSb();
		if (uiType == m_uiType)
		{
			return;
		}
		if (uiType == FaoBaoUITask.FaBaoUIType.Magic)
		{
			FaBaoUtility.ClientClearFaBaoFuMoRedPoint(CurFaBaoActor);
		}
		ShowOutAni(() =>
		{
			if (EventOnToggleCb != null)
			{
				EventOnToggleCb(uiType);
			}
		});
	}

	private void ShowDetailToggle()
	{
		m_soulCtrl.SetActiveSafely(_1: false);
		m_juHuaCtrl.SetActiveSafely(_1: false);
		m_fuMoCtrl.SetActiveSafely(_1: false);
		if (m_uiType == FaoBaoUITask.FaBaoUIType.Soul)
		{
			m_detailToggleStateCtrl.SetToUIStateExtra("Soul", false, false);
			m_soulCtrl.SetActiveSafely(_1: true);
			m_soulCtrl.ShowView(CurFaBaoActor);
		}
		else if (m_uiType == FaoBaoUITask.FaBaoUIType.Hua)
		{
			m_detailToggleStateCtrl.SetToUIStateExtra("Hua", false, false);
			m_juHuaCtrl.SetActiveSafely(_1: true);
			m_juHuaCtrl.RefreshView(CurFaBaoActor);
		}
		else if (m_uiType == FaoBaoUITask.FaBaoUIType.Magic)
		{
			m_detailToggleStateCtrl.SetToUIStateExtra("Magic", false, false);
			m_fuMoCtrl.SetActiveSafely(_1: true);
			m_fuMoCtrl.RefreshView(CurFaBaoActor);
		}
	}

	private void UpdateCurrency()
	{
		List<int> list = new List<int>();
		list.Add(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_FaBaoMatPointId));
		list.Add(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_FaBaoLinbaoMaterialId));
		m_itemCtrl.RefreshItems(list);
		m_currency1Txt.text = CurFaBaoActor._0024fpd().ToString();
	}

	private void OnPastActivityCurrencyItemClick(int _1, ItemType _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_belongTask.CurrentIntent);
	}

	private void OnShowExangeClick()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBaoLinbaoFragmentExchange))
		{
			FaBaoExchangeUITask.StartUITask(m_belongTask.CurrentIntent);
		}
	}

	private void UpdateBottomBtnGroup()
	{
		m_button1NumTxt.text = GameStaticVar.gamePlayer._0024aSD().ToString();
		m_buttonBag.SetActiveSafely(GameStaticVar.gamePlayer._0024vsD(out var ));
		m_button1.SetActiveSafely(GameStaticVar.gamePlayer._0024vsD(out ));
		m_item3.SetActiveSafely(GameStaticVar.gamePlayer._0024VsD(out ));
	}

	public string GetBgStr()
	{
		if (m_uiType == FaoBaoUITask.FaBaoUIType.Soul)
		{
			return "Jieqi";
		}
		if (m_uiType == FaoBaoUITask.FaBaoUIType.Hua)
		{
			return "Juhua";
		}
		return "Fumo";
	}

	public void ShowOutAni(Action _1)
	{
		string text = GetBgStr() + "_03";
		m_bgActor.Play(text, 0f, _1: false, _1);
	}

	public void ShowInAni(Action _1)
	{
		string str = GetBgStr();
		m_bgActor.Play(str + "_01", 0f, _1: false, () =>
		{
			m_bgActor.Play(str + "_02", 0f, _1: true, _1);
		});
	}
}
