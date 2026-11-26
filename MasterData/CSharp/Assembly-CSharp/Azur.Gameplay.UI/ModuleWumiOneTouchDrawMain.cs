using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleWumiOneTouchDrawMain : UIModule
{
	private const string BG_RECT_SIZE_DELTA = "bg_rect_sizeDelta";

	private const string BOARD_LIST = "board_list";

	private const string WUMI_BODY_LIST = "wumi_body_list";

	private RectTransformBinderWrapVector2 m_bgRectSizeDelta;

	private LListBinderModuleWrap<CellWumiOneTouchDrawBoardPart> m_boardList;

	private LListBinderModuleWrap<CellWumiOneTouchDrawBodyPart> m_wumiBodyList;

	private const string CHESSBOARD = "chessboard";

	private MiniGameUiChessboard m_chessboard;

	private WumiOneTouchDrawController m_WumiOneTouchDrawController;

	private Dictionary<int2, CellWumiOneTouchDrawBoardPart> m_BoardPartDic = new Dictionary<int2, CellWumiOneTouchDrawBoardPart>();

	private int2 m_LastHoverBoardPos = new int2(-1, -1);

	public Action onOneTouchSuccess;

	private static readonly int2 InvalidBoardPos = new int2(-1, -1);

	private ModuleWumiOneTouchDrawMainOptions m_Options => options as ModuleWumiOneTouchDrawMainOptions;

	public bool isPressing { get; private set; }

	public bool isSuccess { get; private set; }

	public bool paused { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_chessboard = bind.GetComponent<MiniGameUiChessboard>("chessboard");
		m_bgRectSizeDelta = new RectTransformBinderWrapVector2("bg_rect_sizeDelta", bind);
		m_boardList = new LListBinderModuleWrap<CellWumiOneTouchDrawBoardPart>("board_list", bind, this);
		m_wumiBodyList = new LListBinderModuleWrap<CellWumiOneTouchDrawBodyPart>("wumi_body_list", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_boardList.Dispose();
		m_wumiBodyList.Dispose();
	}

	public override void Created()
	{
		if (!(m_chessboard == null))
		{
			isSuccess = false;
			paused = false;
			if (m_WumiOneTouchDrawController == null)
			{
				m_WumiOneTouchDrawController = ClassManager.Get<WumiOneTouchDrawController>();
			}
			m_WumiOneTouchDrawController.Initialize(m_Options.controllerInitData);
			m_boardList.SetOnAddAction(OnBoardPartAdd);
			m_wumiBodyList.SetOnAddAction(OnWumiBodyPartAdd);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		isPressing = false;
		m_LastHoverBoardPos = new int2(-1, -1);
		m_WumiOneTouchDrawController.onWumiDataChanged -= OnWumiDataChanged;
		m_WumiOneTouchDrawController.onWumiDataChanged += OnWumiDataChanged;
		RefreshBoard();
		FullRefreshWumiBody();
		paused = false;
		if (!isSuccess)
		{
			StartBoardCheck();
		}
	}

	public override void OnHide()
	{
		StopBoardCheck();
		m_WumiOneTouchDrawController.onWumiDataChanged -= OnWumiDataChanged;
	}

	public override void OnClose()
	{
		onOneTouchSuccess = null;
		isSuccess = false;
		paused = false;
		ClassManager.Free(m_WumiOneTouchDrawController);
		m_WumiOneTouchDrawController = null;
		m_boardList.SetOnAddAction(null);
		m_wumiBodyList.SetOnAddAction(null);
	}

	public void Pause()
	{
		if (!isSuccess && m_WumiOneTouchDrawController != null && m_WumiOneTouchDrawController.initialized)
		{
			StopBoardCheck();
			paused = true;
		}
	}

	public void Resume()
	{
		if (!isSuccess && m_WumiOneTouchDrawController != null && m_WumiOneTouchDrawController.initialized && paused)
		{
			StartBoardCheck();
			paused = false;
		}
	}

	public void ResetWumiOneTouchShow()
	{
		if (!isSuccess)
		{
			FullRefreshWumiBody();
		}
	}

	private void FullRefreshWumiBody()
	{
		if (m_WumiOneTouchDrawController == null || !m_WumiOneTouchDrawController.initialized)
		{
			m_wumiBodyList.Count = 0;
		}
		else
		{
			m_WumiOneTouchDrawController.ResetWumiBody();
		}
	}

	private void OnWumiDataChanged(WumiOneTouchDrawController.EWumiDataChangeType type, WumiOneTouchDrawBodyData headData, WumiOneTouchDrawBodyData neckData)
	{
		if (m_WumiOneTouchDrawController == null || !m_WumiOneTouchDrawController.initialized)
		{
			return;
		}
		switch (type)
		{
		case WumiOneTouchDrawController.EWumiDataChangeType.Captured:
		case WumiOneTouchDrawController.EWumiDataChangeType.Removed:
			m_wumiBodyList.Count = m_WumiOneTouchDrawController.capturedCount;
			if (neckData != null)
			{
				RefreshWumiBodyPartDisplay(neckData.index);
			}
			RefreshBoardCaptureDisplay();
			break;
		case WumiOneTouchDrawController.EWumiDataChangeType.Moved:
			RefreshWumiBodyPartDisplay(headData, neckData, null);
			if (neckData != null)
			{
				RefreshWumiBodyPartDisplay(neckData.index);
			}
			RefreshBoardCaptureDisplay();
			break;
		case WumiOneTouchDrawController.EWumiDataChangeType.Reset:
			foreach (CellWumiOneTouchDrawBoardPart item in m_boardList.ModuleTable)
			{
				item?.SetCapture(isCaptured: false);
			}
			m_wumiBodyList.Count = 0;
			m_wumiBodyList.Count = m_WumiOneTouchDrawController.capturedCount;
			break;
		}
	}

	private void RefreshBoardCaptureDisplay()
	{
		foreach (CellWumiOneTouchDrawBoardPart item in m_boardList.ModuleTable)
		{
			item?.SetCapture(isCaptured: false);
		}
		foreach (WumiOneTouchDrawBodyData item2 in m_WumiOneTouchDrawController.dataEnumerator)
		{
			if (item2 != null && m_BoardPartDic.TryGetValue(item2.boardPos, out var value))
			{
				value.SetCapture(isCaptured: true);
			}
		}
	}

	private void OnSuccess()
	{
		StopBoardCheck();
		isSuccess = true;
		onOneTouchSuccess?.Invoke();
	}

	private void RefreshBoard()
	{
		m_BoardPartDic.Clear();
		m_boardList.Count = 0;
		if (m_WumiOneTouchDrawController != null && m_WumiOneTouchDrawController.initialized)
		{
			m_boardList.Count = m_WumiOneTouchDrawController.totalBoardCount;
		}
	}

	private void OnBoardPartAdd(GameObject go, int index, bool isAnim, CellWumiOneTouchDrawBoardPart boardPart)
	{
		if (m_WumiOneTouchDrawController != null && m_WumiOneTouchDrawController.initialized && m_WumiOneTouchDrawController.TryGetBoardPosWithIndex(index, out var boardPos))
		{
			m_BoardPartDic.set_Item(boardPos, boardPart);
			boardPart.SetActive(isActive: true);
			boardPart.SetCapture(isCaptured: false);
			boardPart.SetPosition(GetRectPositionFromBoardPart(boardPos));
		}
	}

	private void StartBoardCheck()
	{
		if (!(m_chessboard == null))
		{
			m_chessboard.SetRaycastEnabled(enabled: true);
			MiniGameUiChessboard chessboard = m_chessboard;
			chessboard.OnPress = (Action<Vector2>)Delegate.Remove(chessboard.OnPress, new Action<Vector2>(OnBoardPress));
			MiniGameUiChessboard chessboard2 = m_chessboard;
			chessboard2.OnPress = (Action<Vector2>)Delegate.Combine(chessboard2.OnPress, new Action<Vector2>(OnBoardPress));
			MiniGameUiChessboard chessboard3 = m_chessboard;
			chessboard3.OnRelease = (Action<Vector2>)Delegate.Remove(chessboard3.OnRelease, new Action<Vector2>(OnBoardRelease));
			MiniGameUiChessboard chessboard4 = m_chessboard;
			chessboard4.OnRelease = (Action<Vector2>)Delegate.Combine(chessboard4.OnRelease, new Action<Vector2>(OnBoardRelease));
			MiniGameUiChessboard chessboard5 = m_chessboard;
			chessboard5.OnPosition = (Action<Vector2>)Delegate.Remove(chessboard5.OnPosition, new Action<Vector2>(OnBoardPositionUpdate));
			MiniGameUiChessboard chessboard6 = m_chessboard;
			chessboard6.OnPosition = (Action<Vector2>)Delegate.Combine(chessboard6.OnPosition, new Action<Vector2>(OnBoardPositionUpdate));
		}
	}

	private void StopBoardCheck()
	{
		if (!(m_chessboard == null))
		{
			m_chessboard.SetRaycastEnabled(enabled: false);
			MiniGameUiChessboard chessboard = m_chessboard;
			chessboard.OnPress = (Action<Vector2>)Delegate.Remove(chessboard.OnPress, new Action<Vector2>(OnBoardPress));
			MiniGameUiChessboard chessboard2 = m_chessboard;
			chessboard2.OnRelease = (Action<Vector2>)Delegate.Remove(chessboard2.OnRelease, new Action<Vector2>(OnBoardRelease));
			MiniGameUiChessboard chessboard3 = m_chessboard;
			chessboard3.OnPosition = (Action<Vector2>)Delegate.Remove(chessboard3.OnPosition, new Action<Vector2>(OnBoardPositionUpdate));
		}
	}

	private void OnBoardPress(Vector2 position)
	{
		isPressing = true;
		m_LastHoverBoardPos = new int2(-1, -1);
		TryMoveWithBoardPosition(position);
	}

	private void OnBoardRelease(Vector2 position)
	{
		isPressing = false;
		m_LastHoverBoardPos = new int2(-1, -1);
		WumiOneTouchDrawController wumiOneTouchDrawController = m_WumiOneTouchDrawController;
		if (wumiOneTouchDrawController != null && wumiOneTouchDrawController.isFinish)
		{
			OnSuccess();
		}
	}

	private void OnBoardPositionUpdate(Vector2 position)
	{
		if (isPressing)
		{
			TryMoveWithBoardPosition(position);
		}
	}

	private void TryMoveWithBoardPosition(Vector2 boardPosition)
	{
		if (!(m_chessboard == null) && m_WumiOneTouchDrawController != null && m_WumiOneTouchDrawController.initialized && !(m_chessboard.transform as RectTransform == null))
		{
			int2 boardPartFromRectPos = GetBoardPartFromRectPos(boardPosition);
			if (!boardPartFromRectPos.Equals(m_LastHoverBoardPos))
			{
				m_LastHoverBoardPos = boardPartFromRectPos;
				m_WumiOneTouchDrawController.TrySetWumiHeadPosition(boardPartFromRectPos);
			}
		}
	}

	private void OnWumiBodyPartAdd(GameObject go, int index, bool isAnim, CellWumiOneTouchDrawBodyPart bodyPart)
	{
		if (m_WumiOneTouchDrawController != null && m_WumiOneTouchDrawController.initialized)
		{
			RefreshWumiBodyPartDisplay(index);
		}
	}

	private void RefreshWumiBodyPartDisplay(int index)
	{
		if (m_WumiOneTouchDrawController.TryGetWumiBodyDataWithIndex(index, out var targetData, out var previousData, out var nextData))
		{
			RefreshWumiBodyPartDisplay(targetData, previousData, nextData);
		}
	}

	private void RefreshWumiBodyPartDisplay(WumiOneTouchDrawBodyData data, WumiOneTouchDrawBodyData previousData, WumiOneTouchDrawBodyData nextData, CellWumiOneTouchDrawBodyPart bodyPart = null)
	{
		CellWumiOneTouchBodyPartOptions cellWumiOneTouchBodyPartOptions = m_Options?.bodyPartOptions;
		if (cellWumiOneTouchBodyPartOptions != null && data != null && m_BoardPartDic.TryGetValue(data.boardPos, out var value) && (bodyPart != null || m_wumiBodyList.ModuleTable.TryGetCell(data.index, out bodyPart)))
		{
			value.SetCapture(isCaptured: true);
			bodyPart.SetOptions(cellWumiOneTouchBodyPartOptions);
			CellWumiOneTouchDrawBodyPart.EBodyPartType bodyPartType = CellWumiOneTouchDrawBodyPart.EBodyPartType.Body;
			if (nextData == null)
			{
				bodyPartType = CellWumiOneTouchDrawBodyPart.EBodyPartType.Head;
			}
			else if (previousData == null)
			{
				bodyPartType = CellWumiOneTouchDrawBodyPart.EBodyPartType.Tail;
			}
			int2 boardPos = data.boardPos;
			bodyPart.SetPosition(GetRectPositionFromBoardPart(boardPos));
			int2 previousPartPos = previousData?.boardPos ?? InvalidBoardPos;
			int2 nextPartPos = nextData?.boardPos ?? InvalidBoardPos;
			if (TryGetWumiBodyPort(boardPos, previousPartPos, nextPartPos, out var startPort, out var endPort))
			{
				bodyPart.TrySetBodyPart(bodyPartType, startPort, endPort);
			}
		}
	}

	private Vector2 GetRectPositionFromBoardPart(int2 partPos)
	{
		if (m_WumiOneTouchDrawController == null || !m_WumiOneTouchDrawController.initialized)
		{
			return Vector2.zero;
		}
		ModuleWumiOneTouchDrawMainOptions moduleWumiOneTouchDrawMainOptions = m_Options;
		if (moduleWumiOneTouchDrawMainOptions == null || moduleWumiOneTouchDrawMainOptions.boardUiCellWidth <= 0f || moduleWumiOneTouchDrawMainOptions.boardUiCellHeight <= 0f)
		{
			return Vector2.zero;
		}
		float num = (float)m_WumiOneTouchDrawController.boardWidth * moduleWumiOneTouchDrawMainOptions.boardUiCellWidth;
		float num2 = (float)m_WumiOneTouchDrawController.boardHeight * moduleWumiOneTouchDrawMainOptions.boardUiCellHeight;
		float num3 = (0f - num) * 0.5f + moduleWumiOneTouchDrawMainOptions.boardUiCellWidth * 0.5f;
		return new Vector2(y: (0f - num2) * 0.5f + moduleWumiOneTouchDrawMainOptions.boardUiCellHeight * 0.5f + (float)partPos.y * moduleWumiOneTouchDrawMainOptions.boardUiCellHeight, x: num3 + (float)partPos.x * moduleWumiOneTouchDrawMainOptions.boardUiCellWidth);
	}

	private int2 GetBoardPartFromRectPos(Vector2 position)
	{
		if (m_WumiOneTouchDrawController == null || !m_WumiOneTouchDrawController.initialized)
		{
			return new int2(-1, -1);
		}
		ModuleWumiOneTouchDrawMainOptions moduleWumiOneTouchDrawMainOptions = m_Options;
		if (moduleWumiOneTouchDrawMainOptions == null || moduleWumiOneTouchDrawMainOptions.boardUiCellWidth <= 0f || moduleWumiOneTouchDrawMainOptions.boardUiCellHeight <= 0f)
		{
			return new int2(-1, -1);
		}
		float num = (float)m_WumiOneTouchDrawController.boardWidth * moduleWumiOneTouchDrawMainOptions.boardUiCellWidth;
		float num2 = (float)m_WumiOneTouchDrawController.boardHeight * moduleWumiOneTouchDrawMainOptions.boardUiCellHeight;
		float num3 = (0f - num) * 0.5f;
		float num4 = (0f - num2) * 0.5f;
		int x = (int)math.floor((position.x - num3) / moduleWumiOneTouchDrawMainOptions.boardUiCellWidth);
		int y = (int)math.floor((position.y - num4) / moduleWumiOneTouchDrawMainOptions.boardUiCellHeight);
		return new int2(x, y);
	}

	private static bool TryGetWumiBodyPort(int2 curPartPos, int2 previousPartPos, int2 nextPartPos, out CellWumiOneTouchDrawBodyPart.EBodyPartPort startPort, out CellWumiOneTouchDrawBodyPart.EBodyPartPort endPort)
	{
		startPort = CellWumiOneTouchDrawBodyPart.EBodyPartPort.Down;
		endPort = CellWumiOneTouchDrawBodyPart.EBodyPartPort.Down;
		if (curPartPos.x < 0 || curPartPos.y < 0)
		{
			return false;
		}
		bool flag = WumiOneTouchDrawController.IsInNearBoardPos(curPartPos, previousPartPos);
		bool flag2 = WumiOneTouchDrawController.IsInNearBoardPos(curPartPos, nextPartPos);
		if (!flag && !flag2)
		{
			return true;
		}
		if (flag)
		{
			startPort = PortFromCurToNeighbor(curPartPos, previousPartPos);
		}
		if (flag2)
		{
			endPort = PortFromCurToNeighbor(curPartPos, nextPartPos);
		}
		if (!flag2)
		{
			endPort = startPort;
			return true;
		}
		if (!flag)
		{
			startPort = endPort;
			return true;
		}
		if (startPort == endPort)
		{
			return false;
		}
		return true;
	}

	private static CellWumiOneTouchDrawBodyPart.EBodyPartPort PortFromCurToNeighbor(int2 cur, int2 neighbor)
	{
		int2 int5 = neighbor - cur;
		if (int5.x > 0)
		{
			return CellWumiOneTouchDrawBodyPart.EBodyPartPort.Right;
		}
		if (int5.x < 0)
		{
			return CellWumiOneTouchDrawBodyPart.EBodyPartPort.Left;
		}
		if (int5.y > 0)
		{
			return CellWumiOneTouchDrawBodyPart.EBodyPartPort.Up;
		}
		return CellWumiOneTouchDrawBodyPart.EBodyPartPort.Down;
	}
}
