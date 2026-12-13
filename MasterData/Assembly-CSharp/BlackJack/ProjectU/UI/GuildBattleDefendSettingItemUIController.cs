using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendSettingItemUIController : UIControllerBase
{
	private bool m_isInit;

	private bool m_selfFormation;

	private bool m_isManagerMode;

	private bool m_canEditFormation;

	private bool m_isSelect;

	private bool m_isSet;

	private GuildBattleDefFormationSimpleInfo m_formationInfo;

	public GuildBattleDefendSettingExpansionItemUIController m_expansionItemCtrl;

	public GuildBattleDefendSettingFoldItemUIController m_foldItemCtrl;

	public GuildBattleFetterPreviewUIController m_fetterPreviewCtrl;

	private const string m_expansionState = "Select";

	private const string m_foldState = "Unselect";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_expansionStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./SelectedelectedPlayerInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_expansionItemObj;

	[AutoBind("./UnselectedPlayerInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_foldItemObj;

	[AutoBind("./SelectedelectedPlayerInfoGroup/FetterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fetterObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GuildBattleDefendSettingItemHeightUIController m_heightCtrl;

	public static bool CanDeployFormation { get; set; }

	public int Index => m_scrollItemCtrl.ItemIndex;

	public event Action<int> EventOnSelectButtonClick;

	public event Action<int> EventOnReplayButtonClick;

	public event Action<int> EventOnEditButtonClick;

	public event Action<int> EventOnCancelButtonClick;

	public event Action<int> EventOnDeployButtonClick;

	public event Action<int> EventOnSimulationButtonClick;

	public event Action<bool, int> EventOnSwapButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_expansionItemCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleDefendSettingExpansionItemUIController>(m_expansionItemObj);
		m_foldItemCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleDefendSettingFoldItemUIController>(m_foldItemObj);
		m_fetterPreviewCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleFetterPreviewUIController>(m_fetterObj);
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, _1: false);
		EventOnSelectButtonClick = null;
		EventOnEditButtonClick = null;
		EventOnCancelButtonClick = null;
		EventOnDeployButtonClick = null;
		EventOnSimulationButtonClick = null;
		EventOnReplayButtonClick = null;
		m_button.OnClick.AddListener(OnSelectButtonClick);
		m_expansionItemCtrl.Init();
		m_expansionItemCtrl.EventOnCancelButtonClick += OnCancelButtonClick;
		m_expansionItemCtrl.EventOnEditButtonClick += OnEditButtonClick;
		m_expansionItemCtrl.EventOnSimulationButtonClick += OnSimulationButtonClick;
		m_expansionItemCtrl.EventOnSwapButtonClick += OnSwapButtonClick;
		m_expansionItemCtrl.EventOnReplayButtonClick += OnReplayButtonClick;
		m_foldItemCtrl.Init();
		m_foldItemCtrl.EventOnDeployButtonClick += OnDeployButtonClick;
		m_foldItemCtrl.EventOnSwapButtonClick += OnSwapButtonClick;
		m_fetterPreviewCtrl.Init();
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public void RefreshItem(int _1, bool _1 = true)
	{
		if (m_isInit)
		{
			bool flag = _1 == Index;
			if (m_isSelect != flag)
			{
				UpdateItem(m_formationInfo, m_canEditFormation, flag, m_isManagerMode, _1);
			}
		}
	}

	public void HideItem()
	{
		m_expansionStateCtrl.SetToUIStateExtra("Empty");
	}

	public void UpdateItem(GuildBattleDefFormationSimpleInfo _1, bool _1, bool _1, bool _1, bool _1 = true)
	{
		m_isInit = true;
		m_formationInfo = _1;
		m_selfFormation = _1 != null && _1.DeployerSummary.UserId == GameStaticVar.gamePlayer._0024PeD();
		m_canEditFormation = _1;
		m_isSelect = _1 && !_1;
		m_isManagerMode = _1;
		m_isSet = _1 != null;
		bool flag = (m_isManagerMode ? m_isSet : (m_isSet && m_isSelect));
		if (flag)
		{
			m_expansionStateCtrl.SetToUIStateExtra("Select");
			m_expansionItemCtrl.UpdateItem(Index, m_formationInfo, m_selfFormation, m_canEditFormation, m_isManagerMode);
			m_fetterPreviewCtrl.UpdateItem(m_formationInfo.CharacterIds);
		}
		else
		{
			m_expansionStateCtrl.SetToUIStateExtra("Unselect");
			m_foldItemCtrl.UpdateItem(Index, m_formationInfo, m_canEditFormation, m_isSelect, m_isManagerMode);
		}
		m_heightCtrl.ExpendItem(flag, _1, m_expansionItemObj, m_foldItemObj);
	}

	private void OnEditButtonClick()
	{
		if (EventOnEditButtonClick != null)
		{
			EventOnEditButtonClick((m_formationInfo != null) ? m_formationInfo.Index : Index);
		}
	}

	private void OnCancelButtonClick()
	{
		if (EventOnCancelButtonClick != null)
		{
			EventOnCancelButtonClick((m_formationInfo != null) ? m_formationInfo.Index : Index);
		}
	}

	private void OnDeployButtonClick()
	{
		if (EventOnDeployButtonClick != null)
		{
			EventOnDeployButtonClick((m_formationInfo != null) ? m_formationInfo.Index : Index);
		}
	}

	private void OnSimulationButtonClick()
	{
		if (EventOnSimulationButtonClick != null)
		{
			EventOnSimulationButtonClick((m_formationInfo != null) ? m_formationInfo.Index : Index);
		}
	}

	private void OnSwapButtonClick(bool _1)
	{
		if (EventOnSwapButtonClick != null)
		{
			EventOnSwapButtonClick(_1, (m_formationInfo != null) ? m_formationInfo.Index : Index);
		}
	}

	private void OnSelectButtonClick()
	{
		if (EventOnSelectButtonClick != null)
		{
			EventOnSelectButtonClick(Index);
		}
	}

	private void OnReplayButtonClick()
	{
		if (EventOnReplayButtonClick != null)
		{
			EventOnReplayButtonClick(Index);
		}
	}
}
