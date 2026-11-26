using System.Collections.Generic;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageRepairJadeGame")]
public class PageJadeRestore : Page, IEscSystem, IUISystem, ITopBarRefreshable, IJadeRestoreScreenPosCheck
{
	private const string ON_CLICK_LEFT = "onClick_left";

	private const string ON_CLICK_RIGHT = "onClick_right";

	private const string TXT_DRAG_NUM = "txt_restoreNum";

	private const string ON_CLICK_PIECE_1 = "on_click_piece_1";

	private const string ON_CLICK_PIECE_2 = "on_click_piece_2";

	private const string ON_CLICK_PIECE_3 = "on_click_piece_3";

	private const string IS_ACTIVE_SHORTCUT_ROTATE_LEFT = "isActive_shortcut_rotateLeft";

	private const string IS_ACTIVE_SHORTCUT_ROTATE_RIGHT = "isActive_shortcut_rotateRight";

	private LButtonBinderWrap<UnityAction> m_onClickLeft;

	private LButtonBinderWrap<UnityAction> m_onClickRight;

	private LTextMeshProUGUIBinderWrap<string> m_txtDragNum;

	private GameObjectBinderWrapBool m_isActiveShortcutRotateLeft;

	private GameObjectBinderWrapBool m_isActiveShortcutRotateRight;

	private PageJadeRestoreOptions m_pageArgs;

	private readonly List<RectTransform> m_pieceRectPos = new List<RectTransform>();

	public List<RectTransform> pieceRects => m_pieceRectPos;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickLeft = new LButtonBinderWrap<UnityAction>("onClick_left", bind);
		m_onClickRight = new LButtonBinderWrap<UnityAction>("onClick_right", bind);
		m_txtDragNum = new LTextMeshProUGUIBinderWrap<string>("txt_restoreNum", bind);
		m_isActiveShortcutRotateLeft = new GameObjectBinderWrapBool("isActive_shortcut_rotateLeft", bind);
		m_isActiveShortcutRotateRight = new GameObjectBinderWrapBool("isActive_shortcut_rotateRight", bind);
	}

	public override void OnPreOpen()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_isActiveShortcutRotateLeft.Value = true;
			m_isActiveShortcutRotateRight.Value = true;
			AddInputListeners();
		}
		else
		{
			m_isActiveShortcutRotateLeft.Value = false;
			m_isActiveShortcutRotateRight.Value = false;
		}
		UIManager.GetPage(name).overrideInputMap = EInputMapType.PageRepairJadeGame;
	}

	public override void Created()
	{
		PageJadeRestoreOptions pageArgs = (PageJadeRestoreOptions)options;
		m_pageArgs = pageArgs;
		BindBtnActions();
	}

	public override void OnShow()
	{
		RectTransform component = bind.GetComponent<RectTransform>("on_click_piece_1");
		if ((bool)component)
		{
			m_pieceRectPos.Add(component);
		}
		RectTransform component2 = bind.GetComponent<RectTransform>("on_click_piece_2");
		if ((bool)component2)
		{
			m_pieceRectPos.Add(component2);
		}
		RectTransform component3 = bind.GetComponent<RectTransform>("on_click_piece_3");
		if ((bool)component3)
		{
			m_pieceRectPos.Add(component3);
		}
		m_pageArgs.onLoaded?.Invoke(this);
		m_txtDragNum.Value = $"0/{m_pieceRectPos.Count}";
		base.OnShow();
	}

	public bool Check(Vector2 curPos, out int index)
	{
		index = -1;
		for (int i = 0; i < m_pieceRectPos.Count; i++)
		{
			RectTransform rectTransform = m_pieceRectPos.get_Item(i);
			Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(rectTransform.position);
			Rect rect = rectTransform.rect;
			Vector2 vector2 = new Vector2(vector.x - curPos.x, vector.y - curPos.y);
			if (Mathf.Abs(vector2.x) < rect.width && Mathf.Abs(vector2.y) < rect.height)
			{
				index = i;
				return true;
			}
		}
		return false;
	}

	public void SetNum(int count)
	{
		m_txtDragNum.Value = $"{count}/{m_pieceRectPos.Count}";
	}

	public override void OnClose()
	{
		RemoveInputListeners();
		base.OnClose();
	}

	public void OnEsc()
	{
		QuitGameAndCloseSelf();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(QuitGameAndCloseSelf);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnFunc(QuitGameAndCloseSelf);
	}

	private void BindBtnActions()
	{
		m_onClickLeft.Add = CallRotateLeft;
		m_onClickLeft.Remove = CallRotateIdle;
		m_onClickRight.Add = CallRotateRight;
		m_onClickRight.Remove = CallRotateIdle;
	}

	private void QuitGameAndCloseSelf()
	{
		m_pageArgs.onQuit?.Invoke();
		UIManager.Close(name);
	}

	private void CallRotateLeft()
	{
		CallRotateAction(EJadeRestorePageState.RotateLeft);
	}

	private void CallRotateRight()
	{
		CallRotateAction(EJadeRestorePageState.RotateRight);
	}

	private void CallRotateIdle()
	{
		CallRotateAction(EJadeRestorePageState.Idle);
	}

	private void AddInputListeners()
	{
		InputManager.AddKeyListener(EInputKeyType.ERotateJadeRestoreRotateLeft, CallRotateLeftInputKey);
		InputManager.AddKeyListener(EInputKeyType.ERotateJadeRestoreRotateRight, CallRotateRightInputKey);
	}

	private void RemoveInputListeners()
	{
		InputManager.RemoveKeyListener(EInputKeyType.ERotateJadeRestoreRotateLeft, CallRotateLeftInputKey);
		InputManager.RemoveKeyListener(EInputKeyType.ERotateJadeRestoreRotateRight, CallRotateRightInputKey);
	}

	private void CallRotateLeftInputKey(bool isPress)
	{
		CallRotateAction(isPress ? EJadeRestorePageState.RotateLeft : EJadeRestorePageState.Idle);
	}

	private void CallRotateRightInputKey(bool isPress)
	{
		CallRotateAction(isPress ? EJadeRestorePageState.RotateRight : EJadeRestorePageState.Idle);
	}

	private void CallRotateAction(EJadeRestorePageState state)
	{
		m_pageArgs.onRotateState?.Invoke(state);
	}
}
