using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeMainUIController : UIControllerBase
{
	private Transform m_campTipObj;

	public GameObjectPool<HomeBuildingItemUIController> m_itemPool = new GameObjectPool<HomeBuildingItemUIController>();

	[AutoBind("./SignGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_signGroupDummy;

	[AutoBind("./SignGroupDummy/CenterSignGroup", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_centerSignGroup;

	[AutoBind("./CampButton/CampTips", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_campTipsRoot;

	[AutoBind("./ChatSlip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chatSlip;

	[AutoBind("./CampButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_campButton;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./Buttongroup/SetupButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_setupButton;

	[AutoBind("./Buttongroup/WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_watchButton;

	[AutoBind("./Buttongroup/ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnButton;

	[AutoBind("./Buttongroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttongroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ReputationButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_reputationButton;

	[AutoBind("./ReputationButton/PatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_patternImage;

	[AutoBind("./ReputationButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_showEndButton;

	[AutoBind("./Buttongroup/XianLingEntryButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_xianLingEntryButton;

	[AutoBind("./Buttongroup/XianLingEntryButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_redMark;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateInOutProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_buttongroup, _1 ? "In" : "Out", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		UpdateCampTip();
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit) - GameStaticVar.gamePlayer._0024VVD();
		m_valueText.text = UIUtility.GetComplexChineseNumber(num);
		m_valueText.SetActiveSafely(num != 0);
		m_patternImage.enabled = num != 0;
		int num2 = Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_Home);
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeAuto, _1: false);
		m_xianLingEntryButton.SetActiveSafely(flag && GameStaticVar.gamePlayer._0024UVD());
		CommonUIStateController component = m_xianLingEntryButton.GetComponent<CommonUIStateController>();
		if (flag)
		{
			bool flag2 = GameStaticVar.gamePlayer._0024TVD().IsAutoDataFull();
			m_redMark.SetActiveSafely(num2 > 0 && !flag2);
			component.SetToUIStateExtra(flag2 ? "Full" : "Normal");
		}
		else
		{
			m_redMark.SetActiveSafely(_1: false);
			component.SetToUIStateExtra("Lock");
		}
	}

	private void UpdateCampTip()
	{
		m_campTipObj = null;
		if (m_campTipsRoot != null)
		{
			bool  = false;
			bool _2 = false;
			DialogueShowTypeEnum tipType = CampMapTask.GetTipType(ref , ref _2);
			for (int i = 0; i < m_campTipsRoot.transform.childCount; i++)
			{
				m_campTipsRoot.transform.GetChild(i).SetActiveSafely(_1: false);
			}
			Transform campTipObj = null;
			switch (tipType)
			{
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Master:
				campTipObj = m_campTipsRoot.transform.Find("Master");
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Branch:
				campTipObj = m_campTipsRoot.transform.Find("Branch");
				break;
			default:
				if ()
				{
					campTipObj = m_campTipsRoot.transform.Find("Food");
					break;
				}
				if (_2)
				{
					campTipObj = m_campTipsRoot.transform.Find("Shrine_1");
					break;
				}
				switch (tipType)
				{
				case DialogueShowTypeEnum.DialogueShowTypeEnum_Think:
					campTipObj = m_campTipsRoot.transform.Find("Think");
					break;
				case DialogueShowTypeEnum.DialogueShowTypeEnum_Ask:
					campTipObj = m_campTipsRoot.transform.Find("Ask");
					break;
				case DialogueShowTypeEnum.DialogueShowTypeEnum_Chat:
					campTipObj = m_campTipsRoot.transform.Find("Chat");
					break;
				}
				break;
			}
			m_campTipObj = campTipObj;
		}
		ShowCampTip();
	}

	private void ShowCampTip()
	{
		if (m_campButton != null)
		{
			m_campButton.GetComponent<RedPointComponent>()._0024cpb();
		}
		if (!(m_campTipObj != null))
		{
			return;
		}
		CommonUIStateController uiState = m_campTipObj.GetComponent<CommonUIStateController>();
		if (uiState != null)
		{
			uiState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
			{
				uiState.SetToUIStateExtra("Standby");
			});
		}
		else
		{
			m_campTipObj.SetActiveSafely(_1: true);
		}
	}

	public void Tick(float _1, Camera _1)
	{
		foreach (HomeBuildingItemUIController item in m_itemPool.GetList())
		{
			item.Tick(_1, _1);
		}
	}

	public void ShowBuildSign(List<BuildingSlotSetting> _1, Camera _1)
	{
		m_itemPool.Deactive();
		foreach (BuildingSlotSetting item in _1)
		{
			if (HomeUtility.CanShowBuildSign(item.BuildType))
			{
				bool _2 = false;
				HomeBuildingItemUIController homeBuildingItemUIController = m_itemPool.Allocate(out _2);
				homeBuildingItemUIController.name = $"{m_centerSignGroup.gameObject.name}({item.BuildType.ToString()})";
				homeBuildingItemUIController.ShowItem(item);
				homeBuildingItemUIController.Tick(0f, _1);
				if (_2)
				{
					homeBuildingItemUIController.EventOnItemClick += OnEventOnItemClick;
				}
			}
		}
	}

	private void OnEventOnItemClick(HomeBuildingType _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.HomeBuilding_Click, _1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_centerSignGroup.gameObject, m_signGroupDummy);
	}
}
