using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTree2UIController : UIControllerBase
{
	private List<FlopGameTalentTree2FaBaoListItemUIController> m_faBaoList = new List<FlopGameTalentTree2FaBaoListItemUIController>();

	private GameObjectPool<FlopGameTalentTree2FaBaoListItemUIController> m_pool = new GameObjectPool<FlopGameTalentTree2FaBaoListItemUIController>();

	private FlopGameTalentTree2MissionUIController m_missionCtrl;

	private FlopGameTalentTree2GainUIController m_gainCtrl;

	private FlopGameTalentTree2LevelUIController m_levelCtrl;

	private GameObject m_bgSpine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/MainPageGroup/Detail/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgDummy;

	[AutoBind("./Root/MainPageGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_subStateCtrl;

	[AutoBind("./Root/RightBottomGroup/ShiLianButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionTab;

	[AutoBind("./Root/RightBottomGroup/WeiNengButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gainTab;

	[AutoBind("./Root/RightBottomGroup/ShiLianButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_missionTabStateCtrl;

	[AutoBind("./Root/RightBottomGroup/WeiNengButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_gainTabStateCtrl;

	[AutoBind("./Root/RightBottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tabStateCtrl;

	[AutoBind("./Root/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_noneStateCtrl;

	[AutoBind("./Root/MainPageGroup/Detail/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_centerButton;

	[AutoBind("./Root/RightTopTitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_funcButton;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/ShiLianButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shiLianButton;

	[AutoBind("./Root/MainPageGroup/Detail/SpineItemRollView1", AutoBindAttribute.InitState.NotInit, false)]
	public RollScrollView m_rollScrollView;

	[AutoBind("./Root/MainPageGroup/Detail/SpineItemRollView1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rollScrollViewStateCtrl;

	[AutoBind("./Root/MainPageGroup/Detail/SpineItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoRoot;

	[AutoBind("./Root/MainPageGroup/Detail/SpineItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_faBaoRootStateCtrl;

	[AutoBind("./Root/ShiLianButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shiLianButtonStateCtrl;

	[AutoBind("./Root/Prefab/SpineItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoObj;

	[AutoBind("./Root/Prefab/SpineItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoListItemObj;

	[AutoBind("./Root/MainPageGroup/Detail/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_centerPoint;

	[AutoBind("./Root/MainPageGroup/Detail/CenterGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelPanelRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionPanelRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gainPanelRoot;

	[AutoBind("./Root/NoneGroup/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_faBaoTaskButton;

	public event Action<int> EventOnFaBaoClick;

	public event Action<int> EventOnFaBaoListItemClick;

	public event Action<int, GameObject> EventOnLevelRewardButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_faBaoList.Clear();
		GameObjectUtility.AddControllerToGameObject<FlopGameTalentTree2FaBaoListItemUIController>(m_faBaoObj);
		foreach (GameObject child in m_faBaoRoot.GetChildren())
		{
			if (child.transform.name.Contains("Dummy"))
			{
				FlopGameTalentTree2FaBaoListItemUIController component = GameObjectInstanteUtil.Instantiate(m_faBaoObj, child.transform).GetComponent<FlopGameTalentTree2FaBaoListItemUIController>();
				if (component != null)
				{
					component.Init();
					component.EventOnFaBaoClick += OnFaBaoClick;
					m_faBaoList.Add(component);
				}
			}
		}
		m_pool.Setup(m_faBaoObj, m_rollScrollView.gameObject);
		m_levelCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameTalentTree2LevelUIController>(m_levelPanelRoot);
		m_missionCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameTalentTree2MissionUIController>(m_missionPanelRoot);
		m_gainCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameTalentTree2GainUIController>(m_gainPanelRoot);
		m_levelCtrl.EventOnLevelRewardButtonClick += OnFaBaoLevelRewardButtonClick;
	}

	public override void Clear()
	{
		base.Clear();
		if (m_bgSpine != null)
		{
			UnityEngine.Object.Destroy(m_bgSpine);
			m_bgSpine = null;
		}
	}

	public void CleanComponent()
	{
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1, string _1 = null)
	{
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
		if (_1)
		{
			string empty = string.Empty;
			bool flag = false;
			switch (_1)
			{
			case "Level":
				empty = "ZoomIn";
				flag = false;
				break;
			case "Mission":
			case "Gain":
				empty = "ZoomIn1";
				flag = false;
				break;
			default:
				empty = "ZoomOut";
				flag = true;
				break;
			}
			CommonUIStateEffectProcess commonUIStateEffectProcess2 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_subStateCtrl, empty, flag, _1: true));
			commonUIStateEffectProcess.AddChild(commonUIStateEffectProcess2);
		}
		return commonUIStateEffectProcess;
	}

	public UIProcess GetModeChangeUIProcess(string _1)
	{
		UIStateDesc currentUIState = m_subStateCtrl.GetCurrentUIState();
		string empty = string.Empty;
		switch (_1)
		{
		case "Level":
			empty = ((!(currentUIState.StateName == "ZoomIn1") && !(currentUIState.StateName == "ZoomInToZoomIn1")) ? "ZoomIn" : "ZoomIn1ToZoomIn");
			break;
		case "Mission":
		case "Gain":
			empty = ((!(currentUIState.StateName == "ZoomIn") && !(currentUIState.StateName == "ZoomIn1ToZoomIn") && !(currentUIState.StateName == "ZoomInToZoomIn1")) ? "ZoomIn1" : "ZoomInToZoomIn1");
			break;
		default:
			empty = ((!(currentUIState.StateName == "ZoomIn") && !(currentUIState.StateName == "ZoomIn1ToZoomIn")) ? "ZoomOut1" : "ZoomOut");
			break;
		}
		if (currentUIState.StateName == empty)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_subStateCtrl, empty, false, true));
	}

	public void SwitchPanelState(string _1, bool _1)
	{
		switch (_1)
		{
		case "Level":
			SetShowOrCloseState(m_noneStateCtrl, false, false, false);
			SetShowOrCloseState(m_tabStateCtrl, false, false, false);
			SetShowOrCloseState(m_faBaoRootStateCtrl, false, false, false);
			SetShowOrCloseState(m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_levelCtrl.m_rollScrollViewStateCtrl, true, false, false);
			SetShowOrCloseState(m_missionCtrl.m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_gainCtrl.m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_shiLianButtonStateCtrl, true, false, false);
			break;
		case "Mission":
			SetShowOrCloseState(m_noneStateCtrl, !_1);
			SetShowOrCloseState(m_tabStateCtrl, true, false, false);
			SetShowOrCloseState(m_faBaoRootStateCtrl, false, false, false);
			SetShowOrCloseState(m_rollScrollViewStateCtrl, true, false, false);
			SetShowOrCloseState(m_levelCtrl.m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_missionCtrl.m_rollScrollViewStateCtrl, _1);
			SetShowOrCloseState(m_gainCtrl.m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_shiLianButtonStateCtrl, false, false, false);
			break;
		case "Gain":
			SetShowOrCloseState(m_noneStateCtrl, !_1);
			SetShowOrCloseState(m_tabStateCtrl, true, false, false);
			SetShowOrCloseState(m_faBaoRootStateCtrl, false, false, false);
			SetShowOrCloseState(m_rollScrollViewStateCtrl, true, false, false);
			SetShowOrCloseState(m_levelCtrl.m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_missionCtrl.m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_gainCtrl.m_rollScrollViewStateCtrl, _1);
			SetShowOrCloseState(m_shiLianButtonStateCtrl, false, false, false);
			break;
		default:
			SetShowOrCloseState(m_noneStateCtrl, false, false, false);
			SetShowOrCloseState(m_tabStateCtrl, false, false, false);
			SetShowOrCloseState(m_faBaoRootStateCtrl, true, false, false);
			SetShowOrCloseState(m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_levelCtrl.m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_missionCtrl.m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_gainCtrl.m_rollScrollViewStateCtrl, false, false, false);
			SetShowOrCloseState(m_shiLianButtonStateCtrl, false, false, false);
			break;
		}
	}

	public void RefreshPanelState(string _1, bool _1)
	{
		switch (_1)
		{
		case "Level":
			SetShowOrCloseState(m_noneStateCtrl, false, false, true);
			SetShowOrCloseState(m_levelCtrl.m_rollScrollViewStateCtrl, true, false, true);
			break;
		case "Mission":
			SetShowOrCloseState(m_noneStateCtrl, !_1, _1: false, !_1);
			SetShowOrCloseState(m_missionCtrl.m_rollScrollViewStateCtrl, _1, _1: false, _1);
			break;
		case "Gain":
			SetShowOrCloseState(m_noneStateCtrl, !_1, _1: false, !_1);
			SetShowOrCloseState(m_gainCtrl.m_rollScrollViewStateCtrl, _1, _1: false, _1);
			break;
		}
	}

	public void UpdateMainPanel(int _1)
	{
		m_levelText.text = _1.ToString();
	}

	public void UpdateMissionPanel(int _1, int _1, List<int> _1, bool _1)
	{
		m_missionTabStateCtrl.SetToUIStateExtra("Activate");
		m_gainTabStateCtrl.SetToUIStateExtra("Inactivate");
		FlopGameTalentTree2FaBaoListItemUIController targetItemIndex = m_pool.GetList().Find((FlopGameTalentTree2FaBaoListItemUIController flopGameTalentTree2FaBaoListItemUIController) => flopGameTalentTree2FaBaoListItemUIController.FaBaoId == _1);
		m_rollScrollView.SetTargetItemIndex(targetItemIndex);
		if (_1)
		{
			m_missionCtrl.UpdatePanel(_1, _1);
		}
	}

	public void UpdateLevelPanel(int _1, List<int> _1)
	{
		m_levelCtrl.UpdatePanel(_1, _1);
	}

	public void UpdateGainPanel(int _1, int _1, List<int> _1, bool _1)
	{
		m_missionTabStateCtrl.SetToUIStateExtra("Inactivate");
		m_gainTabStateCtrl.SetToUIStateExtra("Activate");
		FlopGameTalentTree2FaBaoListItemUIController targetItemIndex = m_pool.GetList().Find((FlopGameTalentTree2FaBaoListItemUIController flopGameTalentTree2FaBaoListItemUIController) => flopGameTalentTree2FaBaoListItemUIController.FaBaoId == _1);
		m_rollScrollView.SetTargetItemIndex(targetItemIndex);
		if (_1)
		{
			m_gainCtrl.UpdatePanel(_1, _1);
		}
	}

	public void InitPanel(List<int> _1, string _1)
	{
		if (m_bgSpine == null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
			if (asset != null)
			{
				m_bgSpine = UnityEngine.Object.Instantiate(asset, m_bgDummy.transform);
				m_bgSpine.transform.localPosition = Vector3.zero;
				m_bgSpine.transform.localScale = Vector3.one;
			}
		}
		for (int i = 0; i < m_faBaoList.Count; i++)
		{
			if (i < _1.Count)
			{
				m_faBaoList.get_Item(i).SetActiveSafely(_1: true);
				m_faBaoList.get_Item(i).UpdateItem(_1.get_Item(i), m_centerPoint);
			}
		}
		m_pool.Deactive();
		m_rollScrollView.Clear();
		foreach (int item in _1)
		{
			bool _2 = false;
			FlopGameTalentTree2FaBaoListItemUIController flopGameTalentTree2FaBaoListItemUIController = m_pool.Allocate(out _2);
			if (_2)
			{
				flopGameTalentTree2FaBaoListItemUIController.Init();
				flopGameTalentTree2FaBaoListItemUIController.EventOnFaBaoListItemClick += OnFaBaoListItemClick;
			}
			flopGameTalentTree2FaBaoListItemUIController.UpdateListItem(item, m_centerPoint);
			m_rollScrollView.m_listRollItems.Add(flopGameTalentTree2FaBaoListItemUIController);
		}
		m_rollScrollView.Initlize(1);
		CloseAllPanel(_1: true);
		Canvas componentInChildren = transform.root.GetComponentInChildren<Canvas>();
		if (componentInChildren != null)
		{
			RectTransform component = componentInChildren.GetComponent<RectTransform>();
			if (component != null)
			{
				m_levelCtrl.m_rollScrollView.m_totlalHeight = Mathf.Max(component.rect.height + m_levelCtrl.m_rollScrollView.m_cellHeight, 1200f);
			}
		}
	}

	public void CloseAllPanel(bool _1 = false)
	{
		SetShowOrCloseState(m_tabStateCtrl, _1: false, _1);
		SetShowOrCloseState(m_faBaoRootStateCtrl, _1: false, _1);
		SetShowOrCloseState(m_rollScrollViewStateCtrl, _1: false, _1);
		SetShowOrCloseState(m_levelCtrl.m_rollScrollViewStateCtrl, _1: false, _1);
		SetShowOrCloseState(m_missionCtrl.m_rollScrollViewStateCtrl, _1: false, _1);
		SetShowOrCloseState(m_gainCtrl.m_rollScrollViewStateCtrl, _1: false, _1);
	}

	public void SetShowOrCloseState(CommonUIStateController _1, bool _1, bool _1 = false, bool _1 = false)
	{
		if (!(_1 == null))
		{
			_1.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1);
		}
	}

	private void OnFaBaoClick(int _1)
	{
		if (EventOnFaBaoClick != null)
		{
			EventOnFaBaoClick(_1);
		}
	}

	private void OnFaBaoLevelRewardButtonClick(int _1, GameObject _1)
	{
		if (EventOnLevelRewardButtonClick != null)
		{
			EventOnLevelRewardButtonClick(_1, _1);
		}
	}

	private void OnFaBaoListItemClick(RollScrollItem _1)
	{
		m_rollScrollView.SetTargetItemIndex(_1);
		if (EventOnFaBaoListItemClick != null)
		{
			FlopGameTalentTree2FaBaoListItemUIController flopGameTalentTree2FaBaoListItemUIController = _1 as FlopGameTalentTree2FaBaoListItemUIController;
			if (flopGameTalentTree2FaBaoListItemUIController != null)
			{
				EventOnFaBaoListItemClick(flopGameTalentTree2FaBaoListItemUIController.FaBaoId);
			}
		}
	}
}
