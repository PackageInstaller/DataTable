using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Manager.GamepadLight;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageHeroClothing")]
public class PageHeroClothing : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected const string ON_TOGGLE_VALUE_CHANGED_SHOW_UI = "onToggleValueChanged_ShowUI";

	protected const string ON_CLICK_BACKGROUD = "onClick_backgroud";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_DETAIL = "txt_detail";

	protected const string BTN_EQUIP = "btn_equip";

	protected const string ON_CLICK_EQUIP = "onClick_equip";

	protected const string IS_EQUIPED = "isEquiped";

	protected const string BTN_GOTO = "btn_goto";

	protected const string ON_CLICK_GOTO = "onClick_goto";

	protected const string ON_CLICK_PREVIEW = "onClick_preview";

	protected const string GO_UI_ROOT = "go_uiRoot";

	protected const string BTN_PREVIEW = "btn_preview";

	protected const string ON_CLICK_EMPTY = "onClick_empty";

	protected const string GO_EMPTY = "go_empty";

	protected const string TXT_GOTO = "txt_goto";

	protected const string BLACK_IMG = "black_img";

	protected const string GO_BG_BLUE = "go_bg_blue";

	protected const string GO_BG_YELLOW = "go_bg_yellow";

	protected const string GO_BG = "go_bg";

	protected const string L1_ICON_ROOT = "L1_IconRoot";

	protected const string R1_ICON_ROOT = "R1_IconRoot";

	protected const string TOG_SHOW_UI = "tog_showUI";

	protected LToggleBinderWrap<UnityAction<bool>> m_onToggleValueChangedShowUi;

	protected LButtonBinderWrap<UnityAction> m_onClickBackgroud;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDetail;

	protected GameObjectBinderWrapBool m_btnEquip;

	protected LButtonBinderWrap<UnityAction> m_onClickEquip;

	protected GameObjectBinderWrapBool m_isEquiped;

	protected GameObjectBinderWrapBool m_btnGoto;

	protected LButtonBinderWrap<UnityAction> m_onClickGoto;

	protected LButtonBinderWrap<UnityAction> m_onClickPreview;

	protected GameObjectBinderWrapBool m_goUiRoot;

	protected GameObjectBinderWrapBool m_btnPreview;

	protected LButtonBinderWrap<UnityAction> m_onClickEmpty;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGoto;

	protected GameObjectBinderWrapBool m_blackImg;

	protected GameObjectBinderWrapBool m_goBgBlue;

	protected GameObjectBinderWrapBool m_goBgYellow;

	protected GameObjectBinderWrapBool m_goBg;

	protected GameObjectBinderWrapBool m_l1IconRoot;

	protected GameObjectBinderWrapBool m_r1IconRoot;

	protected LToggleBinderWrapBool m_togShowUi;

	protected const string ASSET_INFO = "asset_info";

	protected const string STATE_PREVIEW = "state_preview";

	protected const string TABLE_VIEW_CLOTHING = "tableView_clothing";

	protected const string MODULE_CHANGE_BG_TRANS = "moduleChangeBgTrans";

	protected const string PAGE_HERO_CLOTHING = "pageHeroClothing";

	protected const string ANIM_ROOT = "animRoot";

	protected const string TXT_INFO_ANIM = "txtInfo_anim";

	protected const string GOTO_ANIM = "goto_anim";

	protected const string EQUIP_ANIM = "equip_anim";

	protected const string CURVE_HOLDER = "curveHolder";

	protected const string SAVE_ANIM = "save_anim";

	protected AssetsContainer m_assetInfo;

	protected LUIStateController m_statePreview;

	protected LTableView m_tableViewClothing;

	protected RectTransform m_moduleChangeBgTrans;

	protected LAnimationChainPlayer m_pageHeroClothing;

	protected Animation m_animRoot;

	protected Animation m_txtInfoAnim;

	protected Animation m_gotoAnim;

	protected Animation m_equipAnim;

	protected LAnimationCurveHolder m_curveHolder;

	protected Animation m_saveAnim;

	private List<CellClothingItemParams> m_clothingList = new List<CellClothingItemParams>();

	private TableComponent<CellClothingItem> m_cellComp;

	private int m_currentClothingId = -1;

	private int m_currentSelectIndex = -1;

	private int m_heroId;

	private HeroClothingUIScene uiScene;

	private ModuleChangeBg moduleChangeBg;

	private WaitComponent waitComponent;

	private bool m_isHide;

	private bool m_isPreOpen;

	private const string HIDE_UI_AREA = "HideUIArea";

	private bool m_IsShowUI;

	private bool isShowSwitchBg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_assetInfo = bind.GetComponent<AssetsContainer>("asset_info");
		m_statePreview = bind.GetComponent<LUIStateController>("state_preview");
		m_tableViewClothing = bind.GetComponent<LTableView>("tableView_clothing");
		m_moduleChangeBgTrans = bind.GetComponent<RectTransform>("moduleChangeBgTrans");
		m_pageHeroClothing = bind.GetComponent<LAnimationChainPlayer>("pageHeroClothing");
		m_animRoot = bind.GetComponent<Animation>("animRoot");
		m_txtInfoAnim = bind.GetComponent<Animation>("txtInfo_anim");
		m_gotoAnim = bind.GetComponent<Animation>("goto_anim");
		m_equipAnim = bind.GetComponent<Animation>("equip_anim");
		m_curveHolder = bind.GetComponent<LAnimationCurveHolder>("curveHolder");
		m_saveAnim = bind.GetComponent<Animation>("save_anim");
		m_onToggleValueChangedShowUi = new LToggleBinderWrap<UnityAction<bool>>("onToggleValueChanged_ShowUI", bind);
		m_onClickBackgroud = new LButtonBinderWrap<UnityAction>("onClick_backgroud", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtDetail = new LTextMeshProUGUIBinderWrap<string>("txt_detail", bind);
		m_btnEquip = new GameObjectBinderWrapBool("btn_equip", bind);
		m_onClickEquip = new LButtonBinderWrap<UnityAction>("onClick_equip", bind);
		m_isEquiped = new GameObjectBinderWrapBool("isEquiped", bind);
		m_btnGoto = new GameObjectBinderWrapBool("btn_goto", bind);
		m_onClickGoto = new LButtonBinderWrap<UnityAction>("onClick_goto", bind);
		m_onClickPreview = new LButtonBinderWrap<UnityAction>("onClick_preview", bind);
		m_goUiRoot = new GameObjectBinderWrapBool("go_uiRoot", bind);
		m_btnPreview = new GameObjectBinderWrapBool("btn_preview", bind);
		m_onClickEmpty = new LButtonBinderWrap<UnityAction>("onClick_empty", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_txtGoto = new LTextMeshProUGUIBinderWrap<string>("txt_goto", bind);
		m_blackImg = new GameObjectBinderWrapBool("black_img", bind);
		m_goBgBlue = new GameObjectBinderWrapBool("go_bg_blue", bind);
		m_goBgYellow = new GameObjectBinderWrapBool("go_bg_yellow", bind);
		m_goBg = new GameObjectBinderWrapBool("go_bg", bind);
		m_l1IconRoot = new GameObjectBinderWrapBool("L1_IconRoot", bind);
		m_r1IconRoot = new GameObjectBinderWrapBool("R1_IconRoot", bind);
		m_togShowUi = new LToggleBinderWrapBool("tog_showUI", bind);
	}

	public override void Created()
	{
		uiScene = AddModule<HeroClothingUIScene>(this);
		moduleChangeBg = AddModule<ModuleChangeBg, GameObject>(this, m_moduleChangeBgTrans.gameObject);
		moduleChangeBg.SetSystemOnShelveKey(ESystemOnshelveKey.Skin);
		m_cellComp = AddComponent<TableComponent<CellClothingItem>>();
		waitComponent = AddComponent<WaitComponent>();
		m_onClickPreview.Add = OnClickPreview;
		m_onClickEquip.Add = OnClickEquip;
		m_onClickGoto.Add = OnClickGoto;
		m_onClickBackgroud.Add = OnClickBackgroud;
		m_onToggleValueChangedShowUi.Add = ToggleShowUI;
		m_onClickEmpty.Add = OnClickEmpty;
		Init();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnL1Pressed);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnR1Pressed);
		RefreshShoulderIcon(m_currentSelectIndex);
	}

	private void ToggleShowUI(bool value)
	{
		if (m_pageHeroClothing.IsPlaying())
		{
			m_togShowUi.Value = !m_IsShowUI;
			return;
		}
		CanvasUpdateRegistry.instance.MarkScrollActive(20);
		m_IsShowUI = !value;
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarVisible(m_IsShowUI);
		uiScene.ChangeCameraLeft(m_IsShowUI, m_curveHolder.curves.get_Item(0), m_curveHolder.curves.get_Item(1));
		if (m_IsShowUI)
		{
			AnimPlay root = new AnimPlay(m_animRoot, "anim_pageheroclothing_rightboard_in", 0f, null);
			m_pageHeroClothing.PlayAnimChain(root);
			m_goUiRoot.Value = true;
			GameAudioManager.PlaySound("Play_SFX_System_UI_Skin_Show");
			m_goBg.Value = true;
			PageAreaState pageAreaState = UIPageAreaStateMachine.instance.GetPageAreaState(name, "HideUIArea");
			if (pageAreaState != null && UIPageAreaStateMachine.instance.Contains(pageAreaState))
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, "HideUIArea", isReplace: false, -1, -1, isPop: true);
			}
		}
		else
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Skin_Hide");
			AnimPlay root2 = new AnimPlay(m_animRoot, "anim_pageheroclothing_rightboard_out", 0f, () =>
			{
				m_goUiRoot.Value = false;
				m_goBg.Value = false;
			});
			m_pageHeroClothing.PlayAnimChain(root2);
		}
	}

	private void InitScene(int clothingId)
	{
		List<int> list = new List<int>();
		foreach (TDClothingWardrobeScene item in TDClothingWardrobeSceneTable.GetFilteredListByOnShelveKey(3))
		{
			list.Add(item.id);
		}
		list.Sort((int a, int b) => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(a).clothingOrder - TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(b).clothingOrder);
		int id = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(list.get_Item(0)).id;
		uiScene.InitScene(id, clothingId, (HeroClothingInfos)m_assetInfo.Get(0), () =>
		{
			if (isShowed && isOnTop)
			{
				UISceneManager.SetUISceneEntryType(EUISceneType.HeroClothing);
			}
			waitComponent.WaitOver();
			AnimPlay root = new AnimPlay(m_animRoot, "anim_pageheroclothing_rightboard_in", 0f, null);
			m_pageHeroClothing.PlayAnimChain(root);
		}, useLeftStick: true);
	}

	private void Init()
	{
		int num = 0;
		if (options is LuaUIOptions luaUIOptions)
		{
			m_heroId = luaUIOptions.Get<int>("heroId");
			num = luaUIOptions.Get<int>("clothingId");
		}
		else if (options is PageHeroClothingOptions pageHeroClothingOptions)
		{
			m_heroId = pageHeroClothingOptions.heroId;
			num = pageHeroClothingOptions.clothingId;
		}
		if (num == 0)
		{
			num = AzurWorld.heroMgr.GetUsingClothingId(0uL, m_heroId);
		}
		if (num == 0)
		{
			num = m_heroId;
		}
		InitScene(num);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		UISceneManager.SetUISceneEntryType(EUISceneType.HeroClothing);
		m_isPreOpen = true;
		InitClothingList();
		if (m_tableViewClothing != null)
		{
			LTableView tableViewClothing = m_tableViewClothing;
			tableViewClothing.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableViewClothing.cellOnUseDelegate, new CellOnUseDelegate(OnClothingCellUse));
			LTableView tableViewClothing2 = m_tableViewClothing;
			tableViewClothing2.snapAction = (Action<int>)Delegate.Combine(tableViewClothing2.snapAction, new Action<int>(OnSnapFinished));
			RefreshClothingList(isInit: true);
		}
		m_isPreOpen = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (GameUtil.CheckClothingBlocked())
		{
			UIManager.Close("pageHeroClothing");
			return;
		}
		UISceneManager.SetUISceneEntryType(EUISceneType.HeroClothing);
		if (m_isHide)
		{
			m_clothingList = GetHeroClothingData(m_heroId);
			RefreshClothingList();
			UpdateClothingDetail(m_currentSelectIndex);
			m_isHide = false;
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_Skin_Intro");
	}

	public override void OnHide()
	{
		base.OnHide();
		m_isHide = true;
	}

	public override void OnClose()
	{
		if (m_tableViewClothing != null)
		{
			LTableView tableViewClothing = m_tableViewClothing;
			tableViewClothing.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(tableViewClothing.cellOnUseDelegate, new CellOnUseDelegate(OnClothingCellUse));
			LTableView tableViewClothing2 = m_tableViewClothing;
			tableViewClothing2.snapAction = (Action<int>)Delegate.Remove(tableViewClothing2.snapAction, new Action<int>(OnSnapFinished));
		}
		m_clothingList.Clear();
		m_currentClothingId = -1;
		m_currentSelectIndex = -1;
		if (options is PageHeroClothingOptions pageHeroClothingOptions)
		{
			pageHeroClothingOptions?.onClose?.Invoke();
		}
		UISceneManager.SetSceneVisible();
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnL1Pressed);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnR1Pressed);
		base.OnClose();
	}

	private void SendEquipRequest(int clothingId)
	{
		Azur.Gameplay.PlayerModule.HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(m_heroId);
		if (heroByConfigId == null)
		{
			return;
		}
		ulong guid = heroByConfigId.guid;
		AzurWorld.heroMgr.ReqEquipClothing(guid, clothingId, (bool success) =>
		{
			if (success)
			{
				EquipClothing(clothingId);
				AzurWorld.playerMgr.myPlayerUnitAdapter.RecreateFormationEntity(guid, 0uL);
			}
		});
	}

	private void InitClothingList()
	{
		m_clothingList = GetHeroClothingData(m_heroId);
		InitCurrentClothingId();
	}

	private void InitCurrentClothingId()
	{
		if (options is LuaUIOptions luaUIOptions)
		{
			int num = luaUIOptions.Get<int>("clothingId");
			if (num != 0)
			{
				m_currentClothingId = num;
				return;
			}
		}
		if (options is PageHeroClothingOptions { clothingId: var clothingId } && clothingId != 0)
		{
			m_currentClothingId = clothingId;
			return;
		}
		foreach (CellClothingItemParams clothing in m_clothingList)
		{
			if (clothing.isEquipped)
			{
				m_currentClothingId = clothing.clothingId;
			}
		}
		if (m_currentClothingId == -1 && m_clothingList.Count > 0)
		{
			m_currentClothingId = m_clothingList.get_Item(0).clothingId;
		}
	}

	private void RefreshClothingList(bool isInit = false)
	{
		if (m_tableViewClothing == null)
		{
			return;
		}
		m_tableViewClothing.totalCount = m_clothingList.Count;
		if (isInit && m_currentClothingId >= 0 && m_clothingList.Count > 0)
		{
			int num = GetClothingIndex(m_currentClothingId);
			if (num < 0)
			{
				num = 0;
			}
			m_tableViewClothing.ReloadData(num, fillViewRect: true, refreshImmediately: true);
			UpdateSelectIndex(num);
			m_tableViewClothing.ScrollToCellImmediate(num);
			RefreshScaleEffect();
		}
		else
		{
			m_tableViewClothing.ReloadData();
		}
	}

	private void UpdateClothingDetail(int index)
	{
		if (index < 0 || index >= m_clothingList.Count)
		{
			return;
		}
		CellClothingItemParams cellClothingItemParams = m_clothingList.get_Item(index);
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(cellClothingItemParams.clothingId);
		if (data != null)
		{
			List<int> gamepad_light_id = data.gamepad_light_id;
			if (gamepad_light_id != null && gamepad_light_id.Count > 0 && gamepad_light_id.get_Item(0) > 0)
			{
				GamepadLightController.Play(gamepad_light_id.get_Item(0));
			}
		}
		m_txtName.Value = cellClothingItemParams.clothingName;
		m_txtDesc.Value = cellClothingItemParams.description;
		m_txtDetail.Value = cellClothingItemParams.detail;
		UpdatePreviewBtn(cellClothingItemParams);
		UpdateButtonGroup(cellClothingItemParams);
		if (!m_isPreOpen)
		{
			UpdateHeroModel(cellClothingItemParams.clothingId);
		}
	}

	private void UpdatePreviewBtn(CellClothingItemParams data)
	{
		TDHeroClothing data2 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(data.clothingId);
		string value = data2.illustrationSpine.SafeGetDataSlient(0);
		string value2 = data2.illustration.SafeGetDataSlient(0);
		bool value3 = !string.IsNullOrEmpty(value) || !string.IsNullOrEmpty(value2);
		m_btnPreview.Value = value3;
	}

	private void UpdateButtonGroup(CellClothingItemParams data)
	{
		m_btnEquip.Value = !data.isEquipped && data.isUnlocked;
		m_isEquiped.Value = data.isEquipped;
		if (data.isUnlocked)
		{
			m_btnGoto.Value = false;
		}
		else if (data.way == 0 || string.IsNullOrEmpty(data.wayDesc))
		{
			m_btnGoto.Value = false;
		}
		else
		{
			m_btnGoto.Value = true;
		}
		if (!data.isUnlocked)
		{
			m_txtGoto.Value = data.wayDesc;
		}
		PlaySelectAnim();
	}

	private void PlaySelectAnim()
	{
		if (m_isEquiped.Value)
		{
			PlayAnimForce(m_equipAnim, "anim_pageheroclothing_btn_in");
		}
		if (m_btnGoto.Value)
		{
			PlayAnimForce(m_gotoAnim, "anim_pageheroclothing_goto_in");
		}
		if (m_btnEquip.Value)
		{
			PlayAnimForce(m_saveAnim, "anim_pageheroclothing_btn_in");
		}
		PlayAnimForce(m_txtInfoAnim, "anim_pageheroclothing_txtinfo_in");
	}

	private void PlayAnimForce(Animation animation, string clipName)
	{
		animation.gameObject.SetActive(value: true);
		animation.Stop();
		if ((bool)animation.get_Item(clipName))
		{
			animation.get_Item(clipName).normalizedTime = 0f;
		}
		animation.Play(clipName, PlayMode.StopAll);
	}

	private void UpdateHeroModel(int clothingId)
	{
		uiScene.ChangeModel(clothingId);
	}

	private void OnClickPreview()
	{
		if (m_currentSelectIndex >= 0 && m_currentSelectIndex < m_clothingList.Count)
		{
			CellClothingItemParams cellClothingItemParams = m_clothingList.get_Item(m_currentSelectIndex);
			GameAudioManager.PlaySound("Play_SFX_System_UI_Skin_2D");
			m_statePreview.SetToUIState("on");
			uiScene.ShowModel(bShow: false);
			UIManager.Open<PageCommonClothPainting>(new PageCommonClothPaintingParams
			{
				clothingId = cellClothingItemParams.clothingId,
				closeCallback = ClosePainting
			});
		}
	}

	public void ClosePainting()
	{
		uiScene.ShowModel(bShow: true);
		m_statePreview.SetToUIState("off");
	}

	public void ChangeBg(int bgId)
	{
		switch (bgId)
		{
		case 1:
			m_goBgBlue.Value = true;
			m_goBgYellow.Value = false;
			break;
		case 2:
			m_goBgBlue.Value = false;
			m_goBgYellow.Value = true;
			break;
		case 3:
			m_goBgBlue.Value = false;
			m_goBgYellow.Value = false;
			break;
		}
		uiScene.ChangeBg(bgId);
	}

	private void OnClickEquip()
	{
		if (!GameUtil.CheckClothingBlocked() && m_currentSelectIndex >= 0 && m_currentSelectIndex < m_clothingList.Count)
		{
			CellClothingItemParams cellClothingItemParams = m_clothingList.get_Item(m_currentSelectIndex);
			if (cellClothingItemParams.isUnlocked && !cellClothingItemParams.isEquipped)
			{
				SendEquipRequest(cellClothingItemParams.clothingId);
			}
		}
	}

	private void OnL1Pressed(bool isPress)
	{
		if (m_clothingList.Count != 0 && m_currentSelectIndex >= 1)
		{
			int num = m_currentSelectIndex - 1;
			UpdateSelectIndex(num);
			m_tableViewClothing.ScrollToCell(num, 1250f);
			RefreshShoulderIcon(num);
		}
	}

	private void OnR1Pressed(bool isPress)
	{
		if (m_clothingList.Count != 0 && m_currentSelectIndex < m_clothingList.Count - 1)
		{
			int num = m_currentSelectIndex + 1;
			UpdateSelectIndex(num);
			m_tableViewClothing.ScrollToCell(num, 1250f);
			RefreshShoulderIcon(num);
		}
	}

	private void RefreshShoulderIcon(int index)
	{
		m_l1IconRoot.Value = index > 0;
		m_r1IconRoot.Value = index < m_clothingList.Count - 1;
	}

	private void OnClickBackgroud()
	{
		isShowSwitchBg = !isShowSwitchBg;
		moduleChangeBg.SetVisible(isShowSwitchBg);
		m_goEmpty.Value = isShowSwitchBg;
		if (m_moduleChangeBgTrans != null)
		{
			UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_moduleChangeBgTrans.gameObject, isShowSwitchBg);
		}
	}

	private void OnClickEmpty()
	{
		if (isShowSwitchBg)
		{
			OnClickBackgroud();
		}
	}

	private void OnClickGoto()
	{
		if (m_currentSelectIndex >= 0 && m_currentSelectIndex < m_clothingList.Count)
		{
			CellClothingItemParams cellClothingItemParams = m_clothingList.get_Item(m_currentSelectIndex);
			if (!cellClothingItemParams.isUnlocked)
			{
				GoToGetClothing(cellClothingItemParams.clothingId);
			}
		}
	}

	private void GoToGetClothing(int clothingId)
	{
		int num = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId).GetWayList().SafeGetDataSlient(0, 0);
		if (num > 0)
		{
			AzurWorld.JumpMgr.JumpToCs(num);
		}
		else
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_clothing_cannot_get"));
		}
	}

	private void EquipClothing(int clothingId)
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_Skin_Equip");
		int index = -1;
		int num = -1;
		for (int i = 0; i < m_clothingList.Count; i++)
		{
			CellClothingItemParams cellClothingItemParams = m_clothingList.get_Item(i);
			bool isEquipped = cellClothingItemParams.isEquipped;
			cellClothingItemParams.isEquipped = cellClothingItemParams.clothingId == clothingId;
			m_clothingList.set_Item(i, cellClothingItemParams);
			if (isEquipped && !cellClothingItemParams.isEquipped)
			{
				index = i;
			}
			else if (!isEquipped && cellClothingItemParams.isEquipped)
			{
				num = i;
			}
		}
		UpdateClothingCellEquipState(index, isEquipped: false);
		UpdateClothingCellEquipState(num, isEquipped: true);
		if (num >= 0)
		{
			UpdateClothingDetail(num);
		}
		m_currentClothingId = clothingId;
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_clothing_equip_success"));
	}

	private void UpdateClothingCellEquipState(int index, bool isEquipped)
	{
		if (index >= 0 && index < m_clothingList.Count)
		{
			m_cellComp.GetCellByIndex(index)?.UpdateEquippedState(isEquipped);
		}
	}

	private void RefreshScaleEffect()
	{
	}

	private void OnClothingCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellClothingItem cellClothingItem = m_cellComp.Spawn(cell.gameObject, id);
		if (id >= 0 && id < m_clothingList.Count)
		{
			CellClothingItemParams data = m_clothingList.get_Item(id);
			cellClothingItem.SetData(id, data);
			cellClothingItem.SetClickCallback(OnClothingItemClicked);
			cellClothingItem.Select(id == m_currentSelectIndex);
			m_tableViewClothing.SetTableComponent(bAdd: true, id, cellClothingItem);
		}
	}

	private void OnClothingItemClicked(int clothingId)
	{
		int clothingIndex = GetClothingIndex(clothingId);
		if (clothingIndex >= 0 && clothingIndex < m_clothingList.Count)
		{
			UpdateSelectIndex(clothingIndex);
			m_tableViewClothing.ScrollToCell(clothingIndex, 1250f);
		}
	}

	private int GetClothingIndex(int clothingId)
	{
		for (int i = 0; i < m_clothingList.Count; i++)
		{
			if (m_clothingList.get_Item(i).clothingId == clothingId)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnSnapFinished(int snapIndex)
	{
		if (snapIndex >= 0 && snapIndex < m_clothingList.Count && snapIndex != m_currentSelectIndex)
		{
			UpdateSelectIndex(snapIndex);
			RefreshShoulderIcon(snapIndex);
		}
	}

	private void UpdateSelectIndex(int newIndex)
	{
		if (newIndex != m_currentSelectIndex)
		{
			if (!m_isPreOpen)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Skin_Style_Switch");
			}
			if (m_currentSelectIndex >= 0 && m_cellComp.TryGetCell(m_currentSelectIndex, out var cell))
			{
				cell.Select(isSelected: false);
			}
			m_currentSelectIndex = newIndex;
			m_currentClothingId = m_clothingList.get_Item(m_currentSelectIndex).clothingId;
			if (m_cellComp.TryGetCell(newIndex, out var cell2))
			{
				cell2.Select(isSelected: true);
			}
			UpdateClothingDetail(newIndex);
		}
	}

	private List<CellClothingItemParams> GetHeroClothingData(int heroId)
	{
		List<CellClothingItemParams> list = new List<CellClothingItemParams>();
		foreach (int item2 in TDHeroClothingTable.GetClothingIdsByHeroId(heroId))
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(item2);
			bool isUnlocked = CheckClothingUnlocked(item2);
			bool isEquipped = CheckClothingEquipped(item2);
			bool hasRedDot = AzurWorld.RedDotMgr.HaveNew($"HeroClothing_{item2}");
			bool isNew = AzurWorld.heroMgr.IsHeroClothingNew(item2);
			CellClothingItemParams item = new CellClothingItemParams
			{
				clothingId = item2,
				clothingName = data.name.value,
				iconPath = data.preview.SafeGetDataSlient(0),
				isUnlocked = isUnlocked,
				isEquipped = isEquipped,
				description = data.funcDesc.value,
				detail = data.desc.value,
				way = data.GetWayList().SafeGetDataSlient(0, 0),
				wayDesc = data.GetWayDescList().SafeGetDataSlient(0).ToString(),
				hasRedDot = hasRedDot,
				isNew = isNew
			};
			list.Add(item);
		}
		return list;
	}

	private bool CheckClothingUnlocked(int clothingId)
	{
		return AzurWorld.heroMgr.HasHeroClothing(clothingId);
	}

	private bool CheckClothingEquipped(int clothingId)
	{
		return AzurWorld.heroMgr.GetUsingClothingId(0uL, m_heroId) == clothingId;
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	public void OnEsc()
	{
		ClosePage();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
	}
}
