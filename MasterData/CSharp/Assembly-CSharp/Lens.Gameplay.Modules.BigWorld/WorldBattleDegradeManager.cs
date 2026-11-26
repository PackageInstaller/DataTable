using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldBattleDegradeManager : Singleton<WorldBattleDegradeManager>
{
	public static class WorldDegradeSwitches
	{
		private static readonly HashSet<Macro.EWorldDegradeSlot> s_disabled = new HashSet<Macro.EWorldDegradeSlot>();

		private static readonly HashSet<Macro.EWorldDegradeSlot> s_declared = BuildDeclared();

		public const int BasePlaySlotMin = 1000;

		public const int BasePlaySlotMax = 1999;

		public const int WorldUnitSlotMin = 2000;

		public const int WorldUnitSlotMax = 2999;

		public const int WorldUnitBucketSlotMin = 2010;

		public const int WorldUnitBucketSlotMax = 2300;

		public const int ComponentBucketSlotMin = 2301;

		public const int ComponentBucketSlotMax = 2999;

		public const int EntitySlotMin = 3000;

		public const int EntitySlotMax = 3999;

		public const int EntitySystemSlotMin = 4000;

		public const int EntitySystemSlotMax = 4999;

		private static HashSet<Macro.EWorldDegradeSlot> BuildDeclared()
		{
			Macro.EWorldDegradeSlot[] array = (Macro.EWorldDegradeSlot[])Enum.GetValues(typeof(Macro.EWorldDegradeSlot));
			HashSet<Macro.EWorldDegradeSlot> hashSet = new HashSet<Macro.EWorldDegradeSlot>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != Macro.EWorldDegradeSlot.Count)
				{
					hashSet.Add(array[i]);
				}
			}
			return hashSet;
		}

		public static bool IsEnabled(Macro.EWorldDegradeSlot slot)
		{
			if (s_declared.Contains(slot))
			{
				return !s_disabled.Contains(slot);
			}
			return false;
		}

		public static bool IsDeclared(Macro.EWorldDegradeSlot slot)
		{
			return s_declared.Contains(slot);
		}

		public static void Set(Macro.EWorldDegradeSlot slot, bool on)
		{
			if (!s_declared.Contains(slot))
			{
				MJLog.LogError("[WorldDegrade]非法 slot:{0}", (int)slot, ELogModule.World);
			}
			else if (on)
			{
				s_disabled.Remove(slot);
			}
			else
			{
				s_disabled.Add(slot);
			}
		}

		public static void SetAll(bool on)
		{
			s_disabled.Clear();
			if (!on)
			{
				s_disabled.UnionWith(s_declared);
			}
		}

		public static bool IsAllEnabled()
		{
			return s_disabled.Count == 0;
		}

		public static bool IsRangeEnabled(int minSlotId, int maxSlotId)
		{
			foreach (Macro.EWorldDegradeSlot item in s_declared)
			{
				int num = (int)item;
				if (num >= minSlotId && num <= maxSlotId && s_disabled.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		public static void SetRangeEnabled(int minSlotId, int maxSlotId, bool on)
		{
			foreach (Macro.EWorldDegradeSlot item in s_declared)
			{
				int num = (int)item;
				if (num >= minSlotId && num <= maxSlotId)
				{
					if (on)
					{
						s_disabled.Remove(item);
					}
					else
					{
						s_disabled.Add(item);
					}
				}
			}
		}

		public static string GetDebugString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			foreach (Macro.EWorldDegradeSlot value in Enum.GetValues(typeof(Macro.EWorldDegradeSlot)))
			{
				if (value != Macro.EWorldDegradeSlot.Count)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(' ');
					}
					stringBuilder.Append(value.ToString());
					stringBuilder.Append(':');
					stringBuilder.Append(IsEnabled(value) ? '1' : '0');
				}
			}
			return stringBuilder.ToString();
		}
	}

	private readonly List<IWorldDegradeItem> m_items = new List<IWorldDegradeItem>();

	private readonly HashSet<int> m_activeFields = new HashSet<int>();

	private readonly HashSet<int> m_startedFields = new HashSet<int>();

	private readonly Dictionary<IWorldDegradeItem, int> m_appliedParams = new Dictionary<IWorldDegradeItem, int>();

	private const float StreamingRestoreDistance = 40f;

	private const float StreamingDistanceCheckInterval = 0.25f;

	private bool m_streamingRestoreLatched;

	private Vector3 m_streamingAnchorPos;

	private bool m_hasStreamingAnchor;

	private double m_nextStreamingDistanceCheckTime;

	private IWorldDegradeItem m_worldStreamingItem;

	public static int s_debugForceParam = -1;

	private static readonly Dictionary<int, int> s_debugSlotParamOverrides = new Dictionary<int, int>();

	private const int DefaultDegradeParam = 50;

	public static bool isDegrading
	{
		get
		{
			if (Singleton<WorldBattleDegradeManager>.isInstanced)
			{
				return Singleton<WorldBattleDegradeManager>.p_instance.CountDegradingItems() > 0;
			}
			return false;
		}
	}

	public static bool SetDebugSlotParamOverride(int slotId, int param)
	{
		if (!WorldDegradeSwitches.IsDeclared((Macro.EWorldDegradeSlot)slotId))
		{
			return false;
		}
		if (param < 0)
		{
			s_debugSlotParamOverrides.Remove(slotId);
		}
		else
		{
			s_debugSlotParamOverrides.set_Item(slotId, WorldDegradeParam.Clamp(param));
		}
		OnSwitchChanged();
		return true;
	}

	public static int SetDebugSlotParamOverrideAll(int param)
	{
		s_debugSlotParamOverrides.Clear();
		int num = 0;
		if (param >= 0)
		{
			int value = WorldDegradeParam.Clamp(param);
			foreach (Macro.EWorldDegradeSlot value2 in Enum.GetValues(typeof(Macro.EWorldDegradeSlot)))
			{
				if (WorldDegradeSwitches.IsDeclared(value2))
				{
					s_debugSlotParamOverrides.set_Item((int)value2, value);
					num++;
				}
			}
		}
		OnSwitchChanged();
		return num;
	}

	public static void LogDebugSlotParams()
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("[WorldDegrade]全部槽位降级参数 强制参数:").Append(s_debugForceParam).Append(" 覆写数:")
			.Append(s_debugSlotParamOverrides.Count);
		foreach (Macro.EWorldDegradeSlot value in Enum.GetValues(typeof(Macro.EWorldDegradeSlot)))
		{
			if (WorldDegradeSwitches.IsDeclared(value))
			{
				int num = (int)value;
				stringBuilder.Append('\n').Append(num).Append(' ')
					.Append(value)
					.Append(": ")
					.Append(CalcDegradeParam(value));
				if (s_debugForceParam >= 0)
				{
					stringBuilder.Append("(强制)");
				}
				else if (s_debugSlotParamOverrides.ContainsKey(num))
				{
					stringBuilder.Append("(覆写)");
				}
			}
		}
	}

	public override void Ctor()
	{
		base.Ctor();
		m_items.Clear();
		m_worldStreamingItem = null;
		ResetStreamingDistanceState();
		RegisterItem(new SmartGCDegradeItem());
		RegisterItem(new LoadThrottleDegradeItem());
		RegisterItem(new MiniMapRefreshDegradeItem());
		RegisterItem(new WorldStreamingDegradeItem());
	}

	public void RegisterItem(IWorldDegradeItem item)
	{
		if (item != null && !m_items.Contains(item))
		{
			m_items.Add(item);
			if (item.slot == Macro.EWorldDegradeSlot.WorldStreaming)
			{
				m_worldStreamingItem = item;
			}
			int num = (IsDegradeActive() ? CalcDegradeParam(item.slot) : 100);
			if (ShouldDegrade(item, num, m_startedFields.Count > 0))
			{
				TryEnterDegrade(item, num);
			}
			m_appliedParams.set_Item(item, item.isDegrading ? num : 100);
		}
	}

	public void UnregisterItem(IWorldDegradeItem item)
	{
		if (item != null)
		{
			m_items.Remove(item);
			m_appliedParams.Remove(item);
			if (item.isDegrading)
			{
				item.ExitDegrade();
				OnItemExitedDegrade(item);
			}
			if (item == m_worldStreamingItem)
			{
				ClearStreamingAnchor();
				m_worldStreamingItem = null;
			}
		}
	}

	public void LogicUpdate()
	{
		if (m_streamingRestoreLatched || m_worldStreamingItem == null || !m_worldStreamingItem.isDegrading)
		{
			return;
		}
		double unscaledTimeAsDouble = Time.unscaledTimeAsDouble;
		if (unscaledTimeAsDouble < m_nextStreamingDistanceCheckTime)
		{
			return;
		}
		m_nextStreamingDistanceCheckTime = unscaledTimeAsDouble + 0.25;
		if (!m_hasStreamingAnchor || !TryGetStreamingPosition(out var position))
		{
			LatchStreamingRestore();
			Reconcile("StreamingPositionUnavailable");
			return;
		}
		float num = position.x - m_streamingAnchorPos.x;
		float num2 = position.z - m_streamingAnchorPos.z;
		if (!(num * num + num2 * num2 < 1600f))
		{
			LatchStreamingRestore();
			Reconcile("BattleAnchorFar");
		}
	}

	public override void EnterGame()
	{
		base.EnterGame();
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChange);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChange);
		ForceRestoreAll("ExitGame");
	}

	public override void Dispose()
	{
		ForceRestoreAll("Dispose");
		m_items.Clear();
		m_appliedParams.Clear();
		m_activeFields.Clear();
		m_startedFields.Clear();
		m_worldStreamingItem = null;
		base.Dispose();
	}

	public void ForceRestoreAll(string reason)
	{
		m_activeFields.Clear();
		m_startedFields.Clear();
		ResetStreamingDistanceState();
		Reconcile(reason);
	}

	public static void OnSwitchChanged()
	{
		if (Singleton<WorldBattleDegradeManager>.isInstanced)
		{
			Singleton<WorldBattleDegradeManager>.p_instance.Reconcile("SwitchChanged");
		}
	}

	public static void ForceRestore(string reason)
	{
		if (Singleton<WorldBattleDegradeManager>.isInstanced)
		{
			Singleton<WorldBattleDegradeManager>.p_instance.ForceRestoreAll(reason);
		}
	}

	private void OnBattleStateChange(EBattleEvents id, VarList args)
	{
		if (id != EBattleEvents.BattleStateChange)
		{
			return;
		}
		EBattleFieldState eBattleFieldState = (EBattleFieldState)args.GetInt(1);
		int item = args.GetInt(2);
		if (IsBattleActiveState(eBattleFieldState))
		{
			m_activeFields.Add(item);
			if (eBattleFieldState != EBattleFieldState.EnterState)
			{
				m_startedFields.Add(item);
			}
		}
		else
		{
			m_activeFields.Remove(item);
			m_startedFields.Remove(item);
			if (m_activeFields.Count == 0)
			{
				ResetStreamingDistanceState();
			}
		}
		Reconcile(eBattleFieldState.ToString());
	}

	private static bool IsBattleActiveState(EBattleFieldState state)
	{
		if (state != EBattleFieldState.EnterState && state != EBattleFieldState.StartState)
		{
			return state == EBattleFieldState.FinishState;
		}
		return true;
	}

	private static int CalcDegradeParam(Macro.EWorldDegradeSlot slot)
	{
		if (s_debugForceParam >= 0)
		{
			return WorldDegradeParam.Clamp(s_debugForceParam);
		}
		if (s_debugSlotParamOverrides.TryGetValue((int)slot, out var value))
		{
			return WorldDegradeParam.Clamp(value);
		}
		return WorldDegradeParam.Clamp(TDWorldBattleDegradeTable.GetDegradeParam((int)slot, 50));
	}

	private void Reconcile(string reason)
	{
		bool flag = IsDegradeActive();
		bool anyStarted = m_startedFields.Count > 0;
		int num = 0;
		int num2 = 0;
		int num3 = 100;
		for (int i = 0; i < m_items.Count; i++)
		{
			IWorldDegradeItem worldDegradeItem = m_items.get_Item(i);
			if (worldDegradeItem == null)
			{
				continue;
			}
			int num4 = (flag ? CalcDegradeParam(worldDegradeItem.slot) : 100);
			bool flag2 = ShouldDegrade(worldDegradeItem, num4, anyStarted);
			m_appliedParams.TryGetValue(worldDegradeItem, out var value);
			if (flag2 && worldDegradeItem.isDegrading)
			{
				if (value != num4 && worldDegradeItem.slot != Macro.EWorldDegradeSlot.WorldStreaming)
				{
					worldDegradeItem.ExitDegrade();
					OnItemExitedDegrade(worldDegradeItem);
					if (!TryEnterDegrade(worldDegradeItem, num4))
					{
						num2++;
					}
				}
			}
			else if (flag2)
			{
				if (TryEnterDegrade(worldDegradeItem, num4))
				{
					num++;
				}
			}
			else if (worldDegradeItem.isDegrading)
			{
				worldDegradeItem.ExitDegrade();
				OnItemExitedDegrade(worldDegradeItem);
				num2++;
			}
			int num5 = (worldDegradeItem.isDegrading ? num4 : 100);
			m_appliedParams.set_Item(worldDegradeItem, num5);
			if (worldDegradeItem.isDegrading && num5 < num3)
			{
				num3 = num5;
			}
		}
		if (num <= 0)
		{
			_ = 0;
		}
	}

	private bool ShouldDegrade(IWorldDegradeItem item, int itemParam, bool anyStarted)
	{
		if (!IsDegradeActive() || itemParam >= 100)
		{
			return false;
		}
		if (!IsItemEnabled(item))
		{
			return false;
		}
		if (item.timing != EWorldDegradeTiming.EnterBattle && !anyStarted)
		{
			return false;
		}
		if (item.slot == Macro.EWorldDegradeSlot.WorldStreaming && m_streamingRestoreLatched)
		{
			return false;
		}
		return true;
	}

	private static bool TryGetStreamingPosition(out Vector3 position)
	{
		position = default;
		BaseData baseData = EntityManager.ControllingEntity?.entity?.data;
		if (baseData?.transform == null)
		{
			return false;
		}
		position = baseData.GetPosition();
		if (!float.IsNaN(position.x) && !float.IsInfinity(position.x) && !float.IsNaN(position.z))
		{
			return !float.IsInfinity(position.z);
		}
		return false;
	}

	private bool TryEnterDegrade(IWorldDegradeItem item, int param)
	{
		bool flag = item.slot == Macro.EWorldDegradeSlot.WorldStreaming;
		Vector3 position = default;
		if (flag)
		{
			if (m_streamingRestoreLatched)
			{
				return false;
			}
			if (!TryGetStreamingPosition(out position))
			{
				LatchStreamingRestore();
				return false;
			}
		}
		item.EnterDegrade(param);
		if (!item.isDegrading)
		{
			return false;
		}
		if (flag)
		{
			m_streamingAnchorPos = position;
			m_hasStreamingAnchor = true;
			m_nextStreamingDistanceCheckTime = Time.unscaledTimeAsDouble + 0.25;
		}
		return true;
	}

	private void ClearStreamingAnchor()
	{
		m_hasStreamingAnchor = false;
		m_streamingAnchorPos = default;
		m_nextStreamingDistanceCheckTime = 0.0;
	}

	private void LatchStreamingRestore()
	{
		m_streamingRestoreLatched = true;
		ClearStreamingAnchor();
	}

	private void OnItemExitedDegrade(IWorldDegradeItem item)
	{
		if (item.slot == Macro.EWorldDegradeSlot.WorldStreaming)
		{
			ClearStreamingAnchor();
		}
	}

	private void ResetStreamingDistanceState()
	{
		m_streamingRestoreLatched = false;
		ClearStreamingAnchor();
	}

	private bool IsDegradeActive()
	{
		if (Macro.OPEN_WORLD_BATTLE_DEGRADE && !Macro.IsBattleSimulator)
		{
			return m_activeFields.Count > 0;
		}
		return false;
	}

	private int CountDegradingItems()
	{
		int num = 0;
		for (int i = 0; i < m_items.Count; i++)
		{
			if (m_items.get_Item(i) != null && m_items.get_Item(i).isDegrading)
			{
				num++;
			}
		}
		return num;
	}

	private static bool IsItemEnabled(IWorldDegradeItem item)
	{
		return WorldDegradeSwitches.IsEnabled(item.slot);
	}
}
