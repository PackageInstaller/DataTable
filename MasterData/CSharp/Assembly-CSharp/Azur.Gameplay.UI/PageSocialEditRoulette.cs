using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageSocialEditRoulette")]
public class PageSocialEditRoulette : Page, IEscSystem, IUISystem, IModuleEventSystem<ESocialRoulette>, IUpdateSystem
{
	private const string GO_EMPTY = "go_empty";

	private const string LIST_ACTION_AND_ANIM = "list_actionAndAnim";

	private const string ON_CLICK_CLOSE = "onClick_Close";

	private const string ON_BLANK_CLICK = "onBlank_Click";

	private const string ON_CLICK_UNLOAD = "onClick_unload";

	private const string TXT_UNLOAD = "txt_unload";

	private const string LIST_EMOTION_AND_ANIM = "list_emotionAndAnim";

	private const string ONCLICK_ACTIONFOLD = "onclick_actionfold";

	private const string ONCLICK_EMOTIONFOLD = "onclick_emotionfold";

	private const string TXT_TIP = "txt_tip";

	private const string GO_IMG_DRAG = "go_imgDrag";

	private const string POS_DRAG = "pos_drag";

	private const string IMG_DRAG = "img_drag";

	private GameObjectBinderWrapBool m_goEmpty;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LButtonBinderWrap<UnityAction> m_onClickBlank;

	private LButtonBinderWrap<UnityAction> m_onClickUnload;

	private LTextMeshProUGUIBinderWrap<string> m_txtUnload;

	private LButtonBinderWrap<UnityAction> m_onclickActionfold;

	private LButtonBinderWrap<UnityAction> m_onclickEmotionfold;

	private LTextMeshProUGUIBinderWrap<string> m_txtTip;

	private GameObjectBinderWrapBool m_goImgDrag;

	private RectTransformBinderWrapVector2 m_posDrag;

	private LImageBinderWrap<string> m_imgDrag;

	private const string ANIM_MOUNT_EDIT_ROULETTE = "anim_mountEditRoulette";

	private const string ANIM_COMMON_EDIT_ROULETTE = "anim_commonEditRoulette";

	private const string MODULE_SOCIAL_QUICK_ROULETTE = "moduleSocialQuickRoulette";

	private const string GRID_VIEW_ACTION_AND_ANIM = "gridViewActionAndAnim";

	private const string GRID_VIEW_EMOTION_AND_ANIM = "gridViewEmotionAndAnim";

	private const string ACTION_FLODUP = "action_flodup";

	private const string EMOTION_FLODUP = "emotion_flodup";

	private const string RECT_BOARD = "rect_board";

	private const string SCROLL_VIEW = "scrollView";

	private Animation m_animMountEditRoulette;

	private Animation m_animCommonEditRoulette;

	private LRoulette m_moduleSocialQuickRoulette;

	private LGridView m_gridViewActionAndAnim;

	private LGridView m_gridViewEmotionAndAnim;

	private RectTransform m_actionFlodup;

	private RectTransform m_emotionFlodup;

	private RectTransform m_rectBoard;

	private LScrollView m_scrollView;

	private const string INPUT_AREA_DEFAULT = "Default";

	private uint currentSelectedWheelIndex;

	private int currentBagType;

	private SocialQuickRouletteOptions m_socialQuick;

	private LGridView m_list_ActionAndAnim;

	private TableComponent<CellEditSocialRoulette> m_TableActionAndAnim;

	private LGridView m_list_EmotionAndAnim;

	private TableComponent<CellEditSocialRoulette> m_TableEmotionAndAnim;

	private LGridView actionGird;

	private LGridView emotionGird;

	private RectTransform m_actionFold;

	private RectTransform m_emotionFold;

	private bool isActionFold;

	private bool isEmotionFold;

	public LRoulette moduleSocialQuickRoulette;

	private TableComponent<CellSocialRoulette> m_TableRouletteActionAndAnim;

	private Dictionary<uint, CellSocialRoulette> m_CacheTableActionAndAnim;

	private bool isPlayRouletteAnim;

	private bool hasEdited;

	private bool m_isClosing;

	private TimerComponent m_timerComponent;

	private uint m_holdId;

	private bool m_isLongClick;

	private bool m_isDragChange;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animMountEditRoulette = bind.GetComponent<Animation>("anim_mountEditRoulette");
		m_animCommonEditRoulette = bind.GetComponent<Animation>("anim_commonEditRoulette");
		m_moduleSocialQuickRoulette = bind.GetComponent<LRoulette>("moduleSocialQuickRoulette");
		m_gridViewActionAndAnim = bind.GetComponent<LGridView>("gridViewActionAndAnim");
		m_gridViewEmotionAndAnim = bind.GetComponent<LGridView>("gridViewEmotionAndAnim");
		m_actionFlodup = bind.GetComponent<RectTransform>("action_flodup");
		m_emotionFlodup = bind.GetComponent<RectTransform>("emotion_flodup");
		m_rectBoard = bind.GetComponent<RectTransform>("rect_board");
		m_scrollView = bind.GetComponent<LScrollView>("scrollView");
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_Close", bind);
		m_onClickBlank = new LButtonBinderWrap<UnityAction>("onBlank_Click", bind);
		m_onClickUnload = new LButtonBinderWrap<UnityAction>("onClick_unload", bind);
		m_txtUnload = new LTextMeshProUGUIBinderWrap<string>("txt_unload", bind);
		m_onclickActionfold = new LButtonBinderWrap<UnityAction>("onclick_actionfold", bind);
		m_onclickEmotionfold = new LButtonBinderWrap<UnityAction>("onclick_emotionfold", bind);
		m_txtTip = new LTextMeshProUGUIBinderWrap<string>("txt_tip", bind);
		m_posDrag = new RectTransformBinderWrapVector2("pos_drag", bind);
		m_imgDrag = new LImageBinderWrap<string>("img_drag", bind);
		m_goImgDrag = new GameObjectBinderWrapBool("go_imgDrag", bind);
	}

	public override void Created()
	{
		m_list_ActionAndAnim = bind.Get<LGridView>("list_actionAndAnim");
		m_actionFold = bind.GetComponent<RectTransform>("action_flodup");
		isActionFold = false;
		m_TableActionAndAnim = AddComponent<TableComponent<CellEditSocialRoulette>>();
		LGridView list_ActionAndAnim = m_list_ActionAndAnim;
		list_ActionAndAnim.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(list_ActionAndAnim.cellOnUseDelegate, new CellOnUseDelegate(AddCellActionSocialRoulette));
		m_list_EmotionAndAnim = bind.Get<LGridView>("list_emotionAndAnim");
		m_emotionFold = bind.GetComponent<RectTransform>("emotion_flodup");
		isEmotionFold = false;
		m_TableEmotionAndAnim = AddComponent<TableComponent<CellEditSocialRoulette>>();
		LGridView list_EmotionAndAnim = m_list_EmotionAndAnim;
		list_EmotionAndAnim.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(list_EmotionAndAnim.cellOnUseDelegate, new CellOnUseDelegate(AddCellEmotionSocialRoulette));
		m_TableRouletteActionAndAnim = AddComponent<TableComponent<CellSocialRoulette>>();
		m_CacheTableActionAndAnim = new Dictionary<uint, CellSocialRoulette>();
		moduleSocialQuickRoulette = bind.GetComponent<LRoulette>("moduleSocialQuickRoulette");
		actionGird = bind.GetComponent<LGridView>("gridViewActionAndAnim");
		emotionGird = bind.GetComponent<LGridView>("gridViewEmotionAndAnim");
		m_timerComponent = AddComponent<TimerComponent>();
		m_onClickClose.Add = ClosePage;
		m_onClickBlank.Add = ClosePage;
		m_onClickUnload.Add = OnClickUnload;
		m_onclickActionfold.Add = ActionFold;
		m_onclickEmotionfold.Add = EmotionFold;
		EventAdapter<EQuickRouletteEvent>.instance.Listen(EQuickRouletteEvent.updateWheelData, OnEventRefreshSocialWheel);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
	}

	public override void ReCreated()
	{
	}

	public override void OnPreOpen()
	{
		m_txtTip.Value = TDWordsTable.GetData("ui_social_selected").words.value;
		hasEdited = false;
		configTouch("+");
		InitData();
		m_socialQuick = options as SocialQuickRouletteOptions;
		moduleSocialQuickRoulette.SetDataRouletteEdit((int)currentSelectedWheelIndex);
		moduleSocialQuickRoulette.AutoCenteringForPad = false;
		InputManager.SetGamepadUIInputMap(name, isEnable: true);
	}

	public override void OnShow()
	{
		base.OnShow();
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_Triangle, OnKeyUnloadSelected);
	}

	public override void OnHide()
	{
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_Triangle, OnKeyUnloadSelected);
		base.OnHide();
	}

	public override void OnClose()
	{
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_Triangle, OnKeyUnloadSelected);
		if (BattleManager.IsInBattle(EntityManager.MainPlayer) && !AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_social_battle_break"));
		}
		else if (hasEdited)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_social_wheel_change_saved"));
		}
		if (m_socialQuick != null && m_socialQuick.socialQuickEditCloseCallback != null && isPlayRouletteAnim)
		{
			m_socialQuick.socialQuickEditCloseCallback();
		}
		configTouch("-");
		moduleSocialQuickRoulette = null;
		m_onClickClose.Remove = ClosePage;
		m_onClickBlank.Remove = ClosePage;
		m_onClickUnload.Remove = OnClickUnload;
		m_onclickActionfold.Remove = ActionFold;
		m_onclickEmotionfold.Remove = EmotionFold;
		if (m_timerComponent != null)
		{
			m_timerComponent.ClearTimer();
		}
		LGridView list_ActionAndAnim = m_list_ActionAndAnim;
		list_ActionAndAnim.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(list_ActionAndAnim.cellOnUseDelegate, new CellOnUseDelegate(AddCellActionSocialRoulette));
		LGridView list_EmotionAndAnim = m_list_EmotionAndAnim;
		list_EmotionAndAnim.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(list_EmotionAndAnim.cellOnUseDelegate, new CellOnUseDelegate(AddCellEmotionSocialRoulette));
		EventAdapter<EQuickRouletteEvent>.instance.Cancel(EQuickRouletteEvent.updateWheelData, OnEventRefreshSocialWheel);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		InputManager.SetGamepadUIInputMap(name, isEnable: false);
		OnCloseCallback();
		UIManager.RecoverMainCityPage();
	}

	public void OnUpdate(float time)
	{
		if ((bool)moduleSocialQuickRoulette && InputManager.IsEnableGamePad)
		{
			moduleSocialQuickRoulette.CallUpdateRouletteEffect();
			int selectIndex = moduleSocialQuickRoulette.GetSelectIndex();
			if (selectIndex != (int)currentSelectedWheelIndex && selectIndex > 0)
			{
				currentSelectedWheelIndex = (uint)selectIndex;
			}
		}
	}

	public void InitData()
	{
		m_txtUnload.Value = TDWordsTable.GetValue("ui_social_wheel_button");
		currentSelectedWheelIndex = 1u;
		currentBagType = 0;
		moduleSocialQuickRoulette.InitMountList(ECommonRouletteType.EditRoulette, AddSocialActionAndAnim);
		RefreshSocialBag();
	}

	private void AddSocialActionAndAnim(GameObject go, int index, bool isAnim)
	{
		CellSocialRoulette cellSocialRoulette = m_TableRouletteActionAndAnim.Spawn(go, index);
		cellSocialRoulette.InitCell(isInit: true, index);
		index++;
		m_CacheTableActionAndAnim.Add((uint)index, cellSocialRoulette);
	}

	public void OnModuleEvent(UIEntity sender, ESocialRoulette eve, BaseModuleEventArgs args)
	{
		if (m_isLongClick)
		{
			m_isLongClick = false;
			return;
		}
		switch (eve)
		{
		case ESocialRoulette.ClickSelected:
		{
			SocialRouletteArgs socialRouletteArgs2 = args as SocialRouletteArgs;
			currentSelectedWheelIndex = socialRouletteArgs2.index;
			if (m_CacheTableActionAndAnim.get_Item(currentSelectedWheelIndex).GetId() != 0)
			{
				AudioManager.Play("Play_SFX_System_UI_SocialRoulette_Edit_TakeOff");
				StoreManager.GetStore<SocialRouletteStore>().SetSocialRouletteData(currentSelectedWheelIndex, 0u, UpdateAllEditCell);
			}
			else
			{
				AudioManager.Play("Play_SFX_System_UI_SocialRoulette_Edit_Tab_Slide");
			}
			moduleSocialQuickRoulette.SetDataRouletteEdit((int)currentSelectedWheelIndex);
			break;
		}
		case ESocialRoulette.ClickEquip:
		{
			SocialRouletteArgs socialRouletteArgs = args as SocialRouletteArgs;
			if (currentSelectedWheelIndex != 0)
			{
				StoreManager.GetStore<SocialRouletteStore>().SetSocialRouletteData(currentSelectedWheelIndex, socialRouletteArgs.id, UpdateCurrentIndex);
			}
			break;
		}
		}
	}

	private void UpdateCurrentIndex()
	{
		if (!m_isDragChange)
		{
			int num = 8;
			if ((int)currentSelectedWheelIndex >= num)
			{
				currentSelectedWheelIndex = 1u;
			}
			else
			{
				currentSelectedWheelIndex++;
			}
		}
		UpdateAllEditCell();
		moduleSocialQuickRoulette.SetDataRouletteEdit((int)currentSelectedWheelIndex);
		m_isDragChange = false;
	}

	private void OnEventRefreshSocialWheel(EQuickRouletteEvent id, VarList args)
	{
		for (int i = 0; i < moduleSocialQuickRoulette.maxCount; i++)
		{
			uint key = (uint)(i + 1);
			m_CacheTableActionAndAnim.get_Item(key).InitCell(isInit: false, i);
		}
		hasEdited = true;
	}

	public void RefreshSocialBag()
	{
		int num = (int)Mathf.Ceil((float)StoreManager.GetStore<SocialRouletteStore>().GetBagDatasByType(2).Count / (float)actionGird.contentConstraintCount);
		m_list_ActionAndAnim.totalCount = num * 6;
		m_list_ActionAndAnim.ReloadData();
		int num2 = (int)Mathf.Ceil((float)StoreManager.GetStore<SocialRouletteStore>().GetBagDatasByType(1).Count / (float)emotionGird.contentConstraintCount);
		m_list_EmotionAndAnim.totalCount = num2 * 6;
		m_list_EmotionAndAnim.ReloadData();
	}

	public void AddCellActionSocialRoulette(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellEditSocialRoulette cellEditSocialRoulette = m_TableActionAndAnim.Spawn(cell.gameObject);
		List<SocialRouletteBagData> bagDatasByType = StoreManager.GetStore<SocialRouletteStore>().GetBagDatasByType(2);
		if (bagDatasByType.Count > cell.id)
		{
			cellEditSocialRoulette.InitCell(isInit: true, bagDatasByType.get_Item(cell.id).id);
		}
		else
		{
			cellEditSocialRoulette.InitCell(isInit: true, 0u);
		}
	}

	public void AddCellEmotionSocialRoulette(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellEditSocialRoulette cellEditSocialRoulette = m_TableEmotionAndAnim.Spawn(cell.gameObject);
		List<SocialRouletteBagData> bagDatasByType = StoreManager.GetStore<SocialRouletteStore>().GetBagDatasByType(1);
		if (bagDatasByType.Count > cell.id)
		{
			cellEditSocialRoulette.InitCell(isInit: true, bagDatasByType.get_Item(cell.id).id);
		}
		else
		{
			cellEditSocialRoulette.InitCell(isInit: true, 0u);
		}
	}

	private void OnKeyUnloadSelected(bool isPress)
	{
		int num = (moduleSocialQuickRoulette ? moduleSocialQuickRoulette.GetSelectIndex() : 0);
		if (num > 0 && num <= 8 && m_CacheTableActionAndAnim.TryGetValue((uint)num, out var value) && value.GetId() != 0)
		{
			currentSelectedWheelIndex = (uint)num;
			AudioManager.Play("Play_SFX_System_UI_SocialRoulette_Edit_TakeOff");
			StoreManager.GetStore<SocialRouletteStore>().SetSocialRouletteData(currentSelectedWheelIndex, 0u, UpdateAllEditCell);
			moduleSocialQuickRoulette.SetDataRouletteEdit(num);
		}
	}

	public void UnloadAll()
	{
		StoreManager.GetStore<SocialRouletteStore>().SetSocialRouletteData(currentSelectedWheelIndex, 0u, UpdateAllEditCell, deleteAll: true);
	}

	private void UpdateAllEditCell()
	{
		Dictionary<GameObject, CellEditSocialRoulette> cells = m_TableActionAndAnim.GetCells();
		Dictionary<GameObject, CellEditSocialRoulette> cells2 = m_TableEmotionAndAnim.GetCells();
		foreach (KeyValuePair<GameObject, CellEditSocialRoulette> item in cells)
		{
			item.Value.UpdateEquip();
		}
		foreach (KeyValuePair<GameObject, CellEditSocialRoulette> item2 in cells2)
		{
			item2.Value.UpdateEquip();
		}
	}

	private void ActionFold()
	{
		isActionFold = !isActionFold;
		m_actionFold.localScale = (isActionFold ? new Vector3(1f, -1f, 1f) : new Vector3(1f, 1f, 1f));
		m_list_ActionAndAnim.gameObject.SetActive(!isActionFold);
	}

	private void EmotionFold()
	{
		isEmotionFold = !isEmotionFold;
		m_emotionFold.localScale = (isEmotionFold ? new Vector3(1f, -1f, 1f) : new Vector3(1f, 1f, 1f));
		m_list_EmotionAndAnim.gameObject.SetActive(!isEmotionFold);
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args)
	{
		isPlayRouletteAnim = false;
		UIManager.Close(name);
	}

	public void OnEsc()
	{
		ClosePage();
	}

	private void OnClickUnload()
	{
		UnloadAll();
	}

	public void ClosePage()
	{
		if (m_isClosing)
		{
			return;
		}
		m_isClosing = true;
		isPlayRouletteAnim = true;
		if (m_animCommonEditRoulette != null)
		{
			m_animCommonEditRoulette.Stop();
			m_animCommonEditRoulette.Play("anim_common_editroulette_out");
			float interval = 0.1f;
			if (m_timerComponent != null)
			{
				m_timerComponent.AddTimerOnce("social_editroulette_close", (float deltaTime) =>
				{
					UIManager.Close(name);
				}, interval);
			}
			else
			{
				UIManager.Close(name);
			}
		}
		else
		{
			UIManager.Close(name);
		}
	}

	public void configTouch(string operatorStr)
	{
		if (operatorStr == "+")
		{
			ScreenTouch.OnUI_LongTapStart += OnUI_TouchHandle;
			ScreenTouch.OnUI_Click += OnUI_ClickHandle;
			ScreenTouch.OnUI_LongTapEnd += OnUI_ClickHandle;
			ScreenTouch.OnUI_Drag += OnUI_DragHandle;
			ScreenTouch.OnUI_DragEnd += OnUI_DragEndHandle;
		}
		else
		{
			ScreenTouch.OnUI_LongTapStart -= OnUI_TouchHandle;
			ScreenTouch.OnUI_Click += OnUI_ClickHandle;
			ScreenTouch.OnUI_LongTapEnd -= OnUI_ClickHandle;
			ScreenTouch.OnUI_Drag -= OnUI_DragHandle;
			ScreenTouch.OnUI_DragEnd -= OnUI_DragEndHandle;
		}
	}

	private void OnUI_ClickHandle(Gesture gesture)
	{
		if (gesture != null && !(gesture.go == null))
		{
			showDragImg(isShow: false);
		}
	}

	private void OnUI_DragHandle(Gesture gesture)
	{
		if (gesture != null && m_holdId != 0 && ScreenToLocalPoint(gesture.position, out var localPos))
		{
			m_posDrag.Value = new Vector3(localPos.x, localPos.y, 0f);
		}
	}

	private void OnUI_TouchHandle(Gesture gesture)
	{
		if (gesture == null || gesture.go == null)
		{
			return;
		}
		CellEditSocialRoulette editorHoldInfo = getEditorHoldInfo(gesture.go);
		CellSocialRoulette cellSocialRoulette = null;
		uint num = 0u;
		if (editorHoldInfo == null || editorHoldInfo.ID == 0)
		{
			cellSocialRoulette = getHoldInfo(gesture.go);
			if (cellSocialRoulette == null || cellSocialRoulette.ID == 0)
			{
				return;
			}
			num = cellSocialRoulette.ID;
		}
		else
		{
			num = editorHoldInfo.ID;
		}
		OnLongPressTouchHandle(gesture, num);
	}

	private void OnLongPressTouchHandle(Gesture gesture, uint holdId)
	{
		Vector2 touchPos = Vector2.zero;
		ScreenToLocalPoint(gesture.position, out touchPos);
		Action callback = () =>
		{
			m_holdId = holdId;
			m_isLongClick = true;
			showDragImg(isShow: true, touchPos);
		};
		AzurWorld.FlymsgManager.StartLongPress(gesture, 0.25f, callback);
	}

	private void OnUI_DragEndHandle(Gesture gesture)
	{
		if (gesture == null || gesture.go == null || m_holdId == 0)
		{
			return;
		}
		AudioManager.Play("Play_SFX_System_UI_MountRoulette_Edit_MountOn");
		m_isLongClick = false;
		GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
		foreach (CellSocialRoulette value in m_TableRouletteActionAndAnim.GetCells().Values)
		{
			if (value.CompareRaycastGo(currentFirstPickedUIElement))
			{
				CellEditSocialRoulette editorHoldInfo = getEditorHoldInfo(gesture.go);
				if (editorHoldInfo == null || editorHoldInfo.ID == 0)
				{
					CellSocialRoulette holdInfo = getHoldInfo(gesture.go);
					StoreManager.GetStore<SocialRouletteStore>().SetSocialRouletteData((uint)value.Index, holdInfo.ID);
					StoreManager.GetStore<SocialRouletteStore>().SetSocialRouletteData((uint)holdInfo.Index, value.ID);
				}
				else
				{
					m_isDragChange = true;
					currentSelectedWheelIndex = (uint)value.Index;
					StoreManager.GetStore<SocialRouletteStore>().SetSocialRouletteData(currentSelectedWheelIndex, editorHoldInfo.ID, UpdateCurrentIndex);
				}
				break;
			}
		}
		showDragImg(isShow: false);
	}

	private void showDragImg(bool isShow, Vector2? pos = null)
	{
		if (isShow)
		{
			TDSocialWheel data = TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetData((int)m_holdId);
			if (data != null && data.icon != null && data.icon.Length != 0)
			{
				m_imgDrag.Value = data.icon[0];
			}
			m_posDrag.Value = new Vector3(pos.Value.x, pos.Value.y, 0f);
		}
		else
		{
			m_holdId = 0u;
		}
		m_goImgDrag.Value = isShow;
		if (m_list_ActionAndAnim != null)
		{
			m_list_ActionAndAnim.enabled = !isShow;
		}
		if (m_list_EmotionAndAnim != null)
		{
			m_list_EmotionAndAnim.enabled = !isShow;
		}
		if (m_scrollView != null)
		{
			m_scrollView.enabled = !isShow;
		}
	}

	private bool ScreenToLocalPoint(Vector2 screenPos, out Vector2 localPos)
	{
		localPos = Vector2.zero;
		if (m_rectBoard == null)
		{
			return false;
		}
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectBoard, screenPos, CameraManager.uiCamera, out localPos);
	}

	private CellEditSocialRoulette getEditorHoldInfo(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		if (m_TableActionAndAnim != null)
		{
			foreach (CellEditSocialRoulette value in m_TableActionAndAnim.GetCells().Values)
			{
				if (value != null && value.getRaycastGo() == go && value.ID != 0)
				{
					return value;
				}
			}
		}
		return null;
	}

	private CellSocialRoulette getHoldInfo(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		if (m_TableRouletteActionAndAnim != null)
		{
			foreach (CellSocialRoulette value in m_TableRouletteActionAndAnim.GetCells().Values)
			{
				if (value != null && value.CompareRaycastGo(go) && value.ID != 0)
				{
					return value;
				}
			}
		}
		return null;
	}

	private void OnKeyPrevTab(bool isPress)
	{
		if (isPress)
		{
			SwitchTab(-1);
		}
	}

	private void OnKeyNextTab(bool isPress)
	{
		if (isPress)
		{
			SwitchTab(1);
		}
	}

	private void SwitchTab(int delta)
	{
		int num = (int)currentSelectedWheelIndex + delta;
		if (num > 8)
		{
			num = 1;
		}
		else if (num <= 0)
		{
			num = 8;
		}
		currentSelectedWheelIndex = (uint)num;
		moduleSocialQuickRoulette.SetDataRouletteEdit((int)currentSelectedWheelIndex);
	}
}
