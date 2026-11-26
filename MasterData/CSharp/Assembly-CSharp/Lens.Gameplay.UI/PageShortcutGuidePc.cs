using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageShortcutGuidePc")]
public class PageShortcutGuidePc : Page
{
	protected const string BOARD = "board";

	protected const string SHORTCUT_R = "shortcutR";

	protected const string SHORTCUT_D = "shortcutD";

	protected const string TRANS_SHORTCUT_R = "trans_shortcutR";

	protected RectTransform m_board;

	protected LList m_shortcutR;

	protected LList m_shortcutD;

	protected RectTransform m_transShortcutR;

	public const string Name = "pageShortcutGuidePc";

	private List<ShortcutGuidePcParams> cacheShortcutGuidePcRParams;

	private List<ShortcutGuidePcParams> cacheShortcutGuidePcDParams;

	private TableComponent<CellShortcutGuideR> m_shortcutListR;

	private TableComponent<CellShortcutGuideD> m_shortcutListD;

	private const float SHORTCUT_R_KEYBOARD_MOUSE_POSITION_Y = 300f;

	private const float SHORTCUT_R_GAMEPAD_POSITION_Y = 440f;

	private ShortcutGuidePcStatus m_ShortcutGuidePcStatus = ShortcutGuidePcStatus.All;

	private GameObject m_goShortcutRight;

	private GameObject m_goShortcutDown;

	public static bool IsGamepadShortcutRHidden { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_board = bind.GetComponent<RectTransform>("board");
		m_shortcutR = bind.GetComponent<LList>("shortcutR");
		m_shortcutD = bind.GetComponent<LList>("shortcutD");
		m_transShortcutR = bind.GetComponent<RectTransform>("trans_shortcutR");
	}

	public override void Created()
	{
		m_shortcutR.onAddHandler = OnAddShortcutR;
		m_shortcutD.onAddHandler = OnAddShortcutD;
		m_shortcutListR = AddComponent<TableComponent<CellShortcutGuideR>>();
		m_shortcutListD = AddComponent<TableComponent<CellShortcutGuideD>>();
		m_goShortcutRight = m_shortcutR.gameObject;
		m_goShortcutDown = m_shortcutD.gameObject;
		ExternalManager.AddEvent(EExternalEventType.TriggerInputAction, InputActionArgs);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnOperationBtnShow, OnOperationBtnShow);
	}

	public override void OnClose()
	{
		base.OnClose();
		cacheShortcutGuidePcRParams?.Clear();
		cacheShortcutGuidePcDParams?.Clear();
		m_shortcutListR?.Clear();
		m_shortcutListD?.Clear();
		ExternalManager.RemoveEvent(EExternalEventType.TriggerInputAction, InputActionArgs);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOperationBtnShow, OnOperationBtnShow);
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshAll();
	}

	public void RefreshAll()
	{
		RefreshShortcutRPosition();
		RefreshR();
		RefreshD();
	}

	private void OnOperationBtnShow(EWorldEvent id, VarList args)
	{
		bool show = args.GetBool(0);
		ShowBoard(show);
	}

	private void RefreshR()
	{
		cacheShortcutGuidePcRParams = AzurWorld.ShortcutGuidePcMgr.GetShortcutGuidePcParams(EShortcutGuidePcType.Right);
		int totalCount = ((!IsGamepadShortcutRHidden || !InputManager.IsEnableGamePad) ? ((cacheShortcutGuidePcRParams.Count > 6) ? 6 : cacheShortcutGuidePcRParams.Count) : 0);
		m_shortcutR.totalCount = totalCount;
		m_shortcutR.ReloadData();
		for (int i = 0; i < m_shortcutR.totalCount; i++)
		{
			if (m_shortcutListR.TryGetCell(i, out var cell))
			{
				cell.Refresh(cacheShortcutGuidePcRParams.get_Item(i));
				cell.RefreshLine(i == m_shortcutR.totalCount - 1);
			}
		}
	}

	private void RefreshShortcutRPosition()
	{
		Vector2 anchoredPosition = m_transShortcutR.anchoredPosition;
		anchoredPosition.y = (InputManager.IsEnableGamePad ? 440f : 300f);
		m_transShortcutR.anchoredPosition = anchoredPosition;
	}

	private void RefreshD()
	{
		cacheShortcutGuidePcDParams = AzurWorld.ShortcutGuidePcMgr.GetShortcutGuidePcParams(EShortcutGuidePcType.Down);
		m_shortcutD.totalCount = cacheShortcutGuidePcDParams.Count;
		m_shortcutD.ReloadData();
	}

	private void OnAddShortcutR(GameObject go, int index, bool _)
	{
		CellShortcutGuideR cellShortcutGuideR = m_shortcutListR.Spawn(go, index);
		cellShortcutGuideR.Refresh(cacheShortcutGuidePcRParams.get_Item(index));
		cellShortcutGuideR.RefreshLine(index == m_shortcutR.totalCount - 1);
	}

	private void OnAddShortcutD(GameObject go, int index, bool _)
	{
		m_shortcutListD.Spawn(go, index).Refresh(cacheShortcutGuidePcDParams.get_Item(index));
	}

	private void InputActionArgs(BaseEventArgs param)
	{
		if (param == null)
		{
			return;
		}
		GuideInputActionArgs guideInputActionArgs = param as GuideInputActionArgs;
		if (cacheShortcutGuidePcRParams != null && cacheShortcutGuidePcRParams.Count > 0)
		{
			foreach (KeyValuePair<GameObject, CellShortcutGuideR> cell in m_shortcutListR.GetCells())
			{
				cell.Value.OnInputAction(guideInputActionArgs.inputEventType, guideInputActionArgs.isPress);
			}
		}
		if (cacheShortcutGuidePcDParams == null || cacheShortcutGuidePcDParams.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellShortcutGuideD> cell2 in m_shortcutListD.GetCells())
		{
			cell2.Value.OnInputAction(guideInputActionArgs.inputEventType, guideInputActionArgs.isPress);
		}
	}

	public void ShowShortcutGuidePc(ShortcutGuidePcStatus status)
	{
		bool flag = (m_ShortcutGuidePcStatus & ShortcutGuidePcStatus.Right) != 0;
		bool flag2 = (m_ShortcutGuidePcStatus & ShortcutGuidePcStatus.Down) != 0;
		m_ShortcutGuidePcStatus = status;
		switch (m_ShortcutGuidePcStatus)
		{
		case ShortcutGuidePcStatus.None:
			m_goShortcutRight.SetActive(value: false);
			m_goShortcutDown.SetActive(value: false);
			break;
		case ShortcutGuidePcStatus.All:
			m_goShortcutRight.SetActive(value: true);
			m_goShortcutDown.SetActive(value: true);
			if (!flag)
			{
				RefreshR();
			}
			if (!flag2)
			{
				RefreshD();
			}
			break;
		case ShortcutGuidePcStatus.Down:
			m_goShortcutRight.SetActive(value: false);
			m_goShortcutDown.SetActive(value: true);
			if (!flag2)
			{
				RefreshD();
			}
			break;
		case ShortcutGuidePcStatus.Right:
			m_goShortcutRight.SetActive(value: true);
			m_goShortcutDown.SetActive(value: false);
			if (!flag)
			{
				RefreshR();
			}
			break;
		case ShortcutGuidePcStatus.Down | ShortcutGuidePcStatus.Right:
			m_goShortcutRight.SetActive(value: true);
			m_goShortcutDown.SetActive(value: true);
			if (!flag)
			{
				RefreshR();
			}
			if (!flag2)
			{
				RefreshD();
			}
			break;
		}
	}

	private void ShowBoard(bool show)
	{
		m_board.SetActive(show);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshAll();
	}
}
