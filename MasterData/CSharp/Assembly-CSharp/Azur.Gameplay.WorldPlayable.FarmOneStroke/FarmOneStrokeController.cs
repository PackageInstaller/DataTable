using System;
using System.Collections.Generic;
using Unity.Mathematics;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public class FarmOneStrokeController
{
	private readonly Dictionary<int2, FarmOneStrokeCellRuntime> m_Cells = new Dictionary<int2, FarmOneStrokeCellRuntime>();

	private readonly List<int2> m_SowOrder = new List<int2>();

	private readonly HashSet<int2> m_SowOrderSet = new HashSet<int2>();

	private readonly List<int2> m_LegalCache = new List<int2>();

	private int2 m_StartGrid;

	private int2 m_EndGrid;

	private int2 m_AGrid;

	private int2 m_LastLegalGrid;

	private bool m_HasLastLegalGrid;

	private bool m_HasAGrid;

	private bool m_TriggeredA;

	private EFarmPlayerActionState m_PlayerState;

	private bool m_HasActiveShovelGrid;

	private int2 m_ActiveShovelGrid;

	private bool m_ShovelInteractionLocked;

	private readonly int2[] m_NeighborOffsets = new int2[4]
	{
		new int2(0, 1),
		new int2(1, 0),
		new int2(0, -1),
		new int2(-1, 0)
	};

	public Action<int2, EFarmNormalFieldState, EFarmNormalFieldState> onNormalFieldStateChanged;

	public Action<int2, EFarmFieldMarkState, EFarmFieldMarkState> onFieldMarkStateChanged;

	public Action<int2, bool> onCellLegalChanged;

	public Action<EFarmPlayerActionState, EFarmPlayerActionState> onPlayerActionStateChanged;

	public Action onReachedA;

	public Action<List<int2>> onPlayFinalSequence;

	public Action onSuccess;

	public Action onFail;

	public Action<int2, bool> onWrongReturnFlagChanged;

	public Action<int2, bool> onShovelInteractStateChanged;

	public Action<int2> onFieldShovelTriggered;

	public Action<int2, bool> TempDecorateInit;

	public Action<int2> onFieldSowStarted;

	public bool Initialized { get; private set; }

	public int2 StartGrid => m_StartGrid;

	public int2 EndGrid => m_EndGrid;

	public EFarmPlayerActionState PlayerState => m_PlayerState;

	public bool TriggeredA => m_TriggeredA;

	public int2 LatestProcessLegalGrid => GetLatestProcessLegalGrid();

	public void Init(List<FarmOneStrokeCellRuntime> cells, int2 startGrid, int2 endGrid, int2 aGrid)
	{
		ResetInternal();
		if (cells != null && cells.Count != 0)
		{
			for (int i = 0; i < cells.Count; i++)
			{
				FarmOneStrokeCellRuntime farmOneStrokeCellRuntime = cells.get_Item(i);
				farmOneStrokeCellRuntime.normalState = EFarmNormalFieldState.EmptyState;
				farmOneStrokeCellRuntime.markState_cur = EFarmFieldMarkState.None;
				farmOneStrokeCellRuntime.markState_pre = EFarmFieldMarkState.None;
				farmOneStrokeCellRuntime.isLegal = false;
				m_Cells.set_Item(farmOneStrokeCellRuntime.grid, farmOneStrokeCellRuntime);
			}
			m_StartGrid = startGrid;
			m_EndGrid = endGrid;
			m_AGrid = aGrid;
			m_HasAGrid = aGrid.x >= 0 && aGrid.y >= 0 && m_Cells.ContainsKey(aGrid);
			if (m_Cells.TryGetValue(m_StartGrid, out var value))
			{
				value.isStart = true;
				m_Cells.set_Item(m_StartGrid, value);
			}
			if (m_Cells.TryGetValue(m_EndGrid, out var value2))
			{
				value2.isEnd = true;
				m_Cells.set_Item(m_EndGrid, value2);
			}
			Initialized = true;
			ResetRound();
		}
	}

	public void ResetRound()
	{
		if (!Initialized)
		{
			return;
		}
		m_ShovelInteractionLocked = false;
		List<int2> list = new List<int2>(m_Cells.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			int2 key = list.get_Item(i);
			FarmOneStrokeCellRuntime farmOneStrokeCellRuntime = m_Cells.get_Item(key);
			farmOneStrokeCellRuntime.isLegal = false;
			if (IsSowableField(farmOneStrokeCellRuntime))
			{
				farmOneStrokeCellRuntime.normalState = EFarmNormalFieldState.EmptyState;
				farmOneStrokeCellRuntime.markState_cur = EFarmFieldMarkState.None;
				farmOneStrokeCellRuntime.markState_pre = EFarmFieldMarkState.None;
				TempDecorateInit?.Invoke(farmOneStrokeCellRuntime.grid, arg2: false);
			}
			m_Cells.set_Item(key, farmOneStrokeCellRuntime);
			TempDecorateInit?.Invoke(farmOneStrokeCellRuntime.grid, farmOneStrokeCellRuntime.fieldType == EFarmFieldType.DecorateField);
		}
		m_SowOrder.Clear();
		m_SowOrderSet.Clear();
		m_TriggeredA = false;
		if (m_HasLastLegalGrid)
		{
			onWrongReturnFlagChanged?.Invoke(m_LastLegalGrid, arg2: false);
		}
		m_HasLastLegalGrid = false;
		if (m_HasActiveShovelGrid)
		{
			onShovelInteractStateChanged?.Invoke(m_ActiveShovelGrid, arg2: false);
			m_HasActiveShovelGrid = false;
		}
		SetPlayerState(EFarmPlayerActionState.ProcessState);
		RefreshAllLegalMarks(m_StartGrid, wrongMode: false);
		m_HasActiveShovelGrid = false;
		m_ActiveShovelGrid = new int2(-1, -1);
	}

	public void OnEnterField(int2 grid, int2 fromGrid, bool hasFromGrid)
	{
		if (!Initialized || !m_Cells.TryGetValue(grid, out var value))
		{
			return;
		}
		if (m_HasAGrid && !m_TriggeredA && grid.Equals(m_AGrid))
		{
			m_TriggeredA = true;
			onReachedA?.Invoke();
		}
		if (m_PlayerState == EFarmPlayerActionState.WrongState)
		{
			HandleWrongStateEnter(grid);
		}
		else
		{
			if (value.fieldType == EFarmFieldType.DecorateField)
			{
				return;
			}
			if (value.fieldType == EFarmFieldType.KeyPoint && !value.isStart && !value.isEnd)
			{
				RefreshAllLegalMarks(grid, wrongMode: false);
			}
			else if (value.isStart)
			{
				TrySowField(grid);
				RefreshAllLegalMarks(grid, wrongMode: false);
			}
			else if (value.isEnd)
			{
				TrySowField(grid);
				TrySettleAtEnd(grid, fromGrid, hasFromGrid);
			}
			else if (!value.isLegal)
			{
				m_LastLegalGrid = GetLatestProcessLegalGrid();
				m_HasLastLegalGrid = true;
				onWrongReturnFlagChanged?.Invoke(m_LastLegalGrid, arg2: true);
				SetPlayerState(EFarmPlayerActionState.WrongState);
				ChangeFieldMarkState(grid, EFarmFieldMarkState.RedMark);
				SetFieldShovelInteract(grid, active: false);
				RefreshAllLegalMarks(grid, wrongMode: true);
			}
			else
			{
				if (value.normalState == EFarmNormalFieldState.EmptyState)
				{
					TrySowField(grid);
				}
				RefreshAllLegalMarks(grid, wrongMode: false);
			}
		}
	}

	public void OnExitField(int2 grid)
	{
		if (Initialized && m_Cells.TryGetValue(grid, out var value))
		{
			if (m_PlayerState == EFarmPlayerActionState.WrongState)
			{
				RecoverFieldLastMarkState(grid);
			}
			if (value.fieldType == EFarmFieldType.NormalField && !value.isStart)
			{
				_ = value.isEnd;
			}
		}
	}

	public void RefreshShovelForGrid(int2 grid)
	{
		if (CheckCanShovel(grid))
		{
			SetFieldShovelInteract(grid, active: true);
		}
	}

	public void OnStayField(int2 grid)
	{
		if (Initialized && m_PlayerState == EFarmPlayerActionState.WrongState)
		{
			if (m_HasLastLegalGrid && grid.Equals(m_LastLegalGrid))
			{
				onWrongReturnFlagChanged?.Invoke(m_LastLegalGrid, arg2: false);
				ChangeFieldMarkState(grid, EFarmFieldMarkState.GreenMark);
				SetPlayerState(EFarmPlayerActionState.ProcessState);
				RefreshAllLegalMarks(grid, wrongMode: false);
			}
			else
			{
				ChangeFieldMarkState(grid, EFarmFieldMarkState.RedMark);
			}
		}
	}

	private void ResetInternal()
	{
		m_Cells.Clear();
		m_SowOrder.Clear();
		m_SowOrderSet.Clear();
		m_LegalCache.Clear();
		m_HasAGrid = false;
		m_TriggeredA = false;
		m_HasLastLegalGrid = false;
		m_HasActiveShovelGrid = false;
		m_ShovelInteractionLocked = false;
		m_PlayerState = EFarmPlayerActionState.ProcessState;
		Initialized = false;
	}

	private void HandleWrongStateEnter(int2 grid)
	{
		if (m_HasLastLegalGrid && grid.Equals(m_LastLegalGrid))
		{
			onWrongReturnFlagChanged?.Invoke(m_LastLegalGrid, arg2: false);
			ChangeFieldMarkState(grid, EFarmFieldMarkState.GreenMark);
			SetPlayerState(EFarmPlayerActionState.ProcessState);
			RefreshAllLegalMarks(grid, wrongMode: false);
			SetFieldShovelInteract(grid, CheckCanShovel(grid));
		}
		else
		{
			ChangeFieldMarkState(grid, EFarmFieldMarkState.RedMark);
			RefreshAllLegalMarks(grid, wrongMode: true);
			SetFieldShovelInteract(grid, active: false);
		}
	}

	private void TrySettleAtEnd(int2 currentGrid, int2 fromGrid, bool hasFromGrid)
	{
		if (AreAllNormalFieldsGrowState())
		{
			for (int i = 0; i < m_SowOrder.Count; i++)
			{
				int2 int5 = m_SowOrder.get_Item(i);
				if (m_Cells.TryGetValue(int5, out var value) && value.normalState == EFarmNormalFieldState.GrowState)
				{
					ChangeNormalFieldState(int5, EFarmNormalFieldState.FinalState);
				}
			}
			onPlayFinalSequence?.Invoke(new List<int2>(m_SowOrder));
			onSuccess?.Invoke();
		}
		else
		{
			m_LastLegalGrid = GetLatestProcessLegalGridBefore(currentGrid);
			m_HasLastLegalGrid = true;
			onWrongReturnFlagChanged?.Invoke(m_LastLegalGrid, arg2: true);
			SetPlayerState(EFarmPlayerActionState.WrongState);
			ChangeFieldMarkState(currentGrid, EFarmFieldMarkState.RedMark);
			SetFieldShovelInteract(currentGrid, active: false);
			RefreshAllLegalMarks(currentGrid, wrongMode: true);
			onFail?.Invoke();
		}
	}

	private bool AreAllNormalFieldsGrowState()
	{
		foreach (KeyValuePair<int2, FarmOneStrokeCellRuntime> cell in m_Cells)
		{
			FarmOneStrokeCellRuntime value = cell.Value;
			if (IsSowableField(value) && value.normalState != EFarmNormalFieldState.GrowState)
			{
				return false;
			}
		}
		return true;
	}

	private void SetPlayerState(EFarmPlayerActionState next)
	{
		if (m_PlayerState != next)
		{
			EFarmPlayerActionState playerState = m_PlayerState;
			m_PlayerState = next;
			onPlayerActionStateChanged?.Invoke(playerState, next);
		}
	}

	private void ChangeNormalFieldState(int2 grid, EFarmNormalFieldState next)
	{
		if (m_Cells.TryGetValue(grid, out var value))
		{
			EFarmNormalFieldState normalState = value.normalState;
			if (normalState != next)
			{
				value.normalState = next;
				m_Cells.set_Item(grid, value);
				onNormalFieldStateChanged?.Invoke(grid, normalState, next);
			}
		}
	}

	private void ChangeFieldMarkState(int2 grid, EFarmFieldMarkState nextState)
	{
		if (m_Cells.TryGetValue(grid, out var value))
		{
			EFarmFieldMarkState markState_cur = value.markState_cur;
			if (nextState != markState_cur)
			{
				value.markState_pre = markState_cur;
				value.markState_cur = nextState;
				m_Cells.set_Item(grid, value);
				onFieldMarkStateChanged?.Invoke(grid, markState_cur, nextState);
			}
		}
	}

	private void RecoverFieldLastMarkState(int2 grid)
	{
		if (m_Cells.TryGetValue(grid, out var value))
		{
			ChangeFieldMarkState(grid, value.markState_pre);
		}
	}

	public void SetShovelInteractionLocked(bool locked)
	{
		if (m_ShovelInteractionLocked != locked)
		{
			m_ShovelInteractionLocked = locked;
			if (locked && m_HasActiveShovelGrid)
			{
				SetFieldShovelInteract(m_ActiveShovelGrid, active: false);
			}
		}
	}

	private bool CheckCanShovel(int2 grid)
	{
		if (m_ShovelInteractionLocked)
		{
			return false;
		}
		if (!Initialized || m_PlayerState != EFarmPlayerActionState.ProcessState)
		{
			return false;
		}
		if (m_SowOrder.Count <= 0)
		{
			return false;
		}
		if (!m_SowOrder.get_Item(m_SowOrder.Count - 1).Equals(grid))
		{
			return false;
		}
		if (!m_Cells.TryGetValue(grid, out var value))
		{
			return false;
		}
		if (value.fieldType != EFarmFieldType.NormalField || value.isStart || value.isEnd)
		{
			return false;
		}
		return value.normalState == EFarmNormalFieldState.GrowState;
	}

	private bool TrySowField(int2 grid)
	{
		if (!m_Cells.TryGetValue(grid, out var value))
		{
			return false;
		}
		if (!IsSowableField(value))
		{
			return false;
		}
		if (value.normalState != EFarmNormalFieldState.EmptyState)
		{
			return false;
		}
		ChangeFieldMarkState(grid, EFarmFieldMarkState.GreenMark);
		if (m_SowOrderSet.Add(grid))
		{
			m_SowOrder.Add(grid);
		}
		onFieldSowStarted?.Invoke(grid);
		ChangeNormalFieldState(grid, EFarmNormalFieldState.GrowState);
		return true;
	}

	private static bool IsSowableField(FarmOneStrokeCellRuntime cell)
	{
		if (cell.blocked)
		{
			return false;
		}
		if (cell.isStart || cell.isEnd)
		{
			return true;
		}
		if (cell.fieldType == EFarmFieldType.NormalField)
		{
			return cell.sowable;
		}
		return false;
	}

	private void SetFieldShovelInteract(int2 grid, bool active)
	{
		if (active && m_ShovelInteractionLocked)
		{
			return;
		}
		if (active)
		{
			if (m_HasActiveShovelGrid && !m_ActiveShovelGrid.Equals(grid))
			{
				onShovelInteractStateChanged?.Invoke(m_ActiveShovelGrid, arg2: false);
			}
			m_ActiveShovelGrid = grid;
			m_HasActiveShovelGrid = true;
			onShovelInteractStateChanged?.Invoke(grid, arg2: true);
		}
		else if (m_HasActiveShovelGrid && m_ActiveShovelGrid.Equals(grid))
		{
			onShovelInteractStateChanged?.Invoke(grid, arg2: false);
			m_HasActiveShovelGrid = false;
			m_ActiveShovelGrid = new int2(-1, -1);
		}
	}

	private bool TriggerFieldShovelFunc(int2 grid)
	{
		if (!CheckCanShovel(grid))
		{
			return false;
		}
		onFieldShovelTriggered?.Invoke(grid);
		SetFieldShovelInteract(grid, active: false);
		ChangeNormalFieldState(grid, EFarmNormalFieldState.EmptyState);
		ChangeFieldMarkState(grid, EFarmFieldMarkState.None);
		m_SowOrderSet.Remove(grid);
		if (m_SowOrder.Count > 0 && m_SowOrder.get_Item(m_SowOrder.Count - 1).Equals(grid))
		{
			m_SowOrder.RemoveAt(m_SowOrder.Count - 1);
		}
		else
		{
			m_SowOrder.Remove(grid);
		}
		int2 lastLegalGrid = ((m_SowOrder.Count > 0) ? m_SowOrder.get_Item(m_SowOrder.Count - 1) : m_StartGrid);
		m_LastLegalGrid = lastLegalGrid;
		m_HasLastLegalGrid = true;
		onWrongReturnFlagChanged?.Invoke(m_LastLegalGrid, arg2: true);
		ChangeFieldMarkState(grid, EFarmFieldMarkState.RedMark);
		SetPlayerState(EFarmPlayerActionState.WrongState);
		RefreshAllLegalMarks(grid, wrongMode: true);
		return true;
	}

	public bool OnShovelInteractTriggered(int2 grid)
	{
		return TriggerFieldShovelFunc(grid);
	}

	private int2 GetLatestProcessLegalGrid()
	{
		if (m_SowOrder.Count > 0)
		{
			return m_SowOrder.get_Item(m_SowOrder.Count - 1);
		}
		return m_StartGrid;
	}

	private int2 GetLatestProcessLegalGridBefore(int2 grid)
	{
		for (int num = m_SowOrder.Count - 1; num >= 0; num--)
		{
			if (!m_SowOrder.get_Item(num).Equals(grid))
			{
				return m_SowOrder.get_Item(num);
			}
		}
		return m_StartGrid;
	}

	private void RefreshAllLegalMarks(int2 currentGrid, bool wrongMode)
	{
		m_LegalCache.Clear();
		if (!wrongMode)
		{
			for (int i = 0; i < m_NeighborOffsets.Length; i++)
			{
				int2 int5 = currentGrid + m_NeighborOffsets[i];
				if (m_Cells.TryGetValue(int5, out var value) && !value.blocked && !value.isStart)
				{
					if (value.isEnd)
					{
						m_LegalCache.Add(int5);
					}
					else if (IsSowableField(value) && value.normalState == EFarmNormalFieldState.EmptyState)
					{
						m_LegalCache.Add(int5);
					}
				}
			}
		}
		else if (m_HasLastLegalGrid)
		{
			m_LegalCache.Add(m_LastLegalGrid);
		}
		HashSet<int2> hashSet = new HashSet<int2>(m_LegalCache);
		List<int2> list = new List<int2>(m_Cells.Keys);
		for (int j = 0; j < list.Count; j++)
		{
			int2 int6 = list.get_Item(j);
			FarmOneStrokeCellRuntime farmOneStrokeCellRuntime = m_Cells.get_Item(int6);
			bool flag = hashSet.Contains(int6);
			if (farmOneStrokeCellRuntime.isLegal != flag)
			{
				farmOneStrokeCellRuntime.isLegal = flag;
				m_Cells.set_Item(int6, farmOneStrokeCellRuntime);
				onCellLegalChanged?.Invoke(int6, flag);
			}
		}
	}
}
