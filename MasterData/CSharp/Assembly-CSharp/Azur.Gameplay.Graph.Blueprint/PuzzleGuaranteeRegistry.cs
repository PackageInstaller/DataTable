using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Graph.Blueprint;

public static class PuzzleGuaranteeRegistry
{
	public sealed class StateEntry
	{
		public bool Fired;

		public bool Passed;

		public bool PendingFire;

		public float ElapsedTime;

		public int FallTransportCount;

		public int DeathCount;

		public int DungeonStartTime;

		public void ResetAll()
		{
			Fired = false;
			Passed = false;
			ClearCounters();
		}

		public void ClearCounters()
		{
			PendingFire = false;
			ElapsedTime = 0f;
			FallTransportCount = 0;
			DeathCount = 0;
		}
	}

	private static readonly Dictionary<string, StateEntry> s_StateDict = new Dictionary<string, StateEntry>();

	private static readonly Dictionary<string, PuzzleGuaranteeNode> s_NodeDict = new Dictionary<string, PuzzleGuaranteeNode>();

	public static void RegisterNode(string tag, PuzzleGuaranteeNode node)
	{
		if (!string.IsNullOrEmpty(tag) && node != null)
		{
			if (s_NodeDict.TryGetValue(tag, out var value) && value != null && value != node)
			{
				MJLog.LogError("[PuzzleGuaranteeRegistry] tag={0} 被重复注册！旧节点将被覆盖失效（请检查是否复制保底节点后忘改Tag）", tag, ELogModule.Playable);
			}
			s_NodeDict.set_Item(tag, node);
			GetOrCreateState(tag);
		}
	}

	public static void UnregisterNode(string tag, PuzzleGuaranteeNode node)
	{
		if (!string.IsNullOrEmpty(tag) && node != null && s_NodeDict.TryGetValue(tag, out var value) && value == node)
		{
			s_NodeDict.Remove(tag);
		}
	}

	public static StateEntry GetOrCreateState(string tag)
	{
		if (!s_StateDict.TryGetValue(tag, out var value))
		{
			value = new StateEntry();
			s_StateDict.set_Item(tag, value);
		}
		return value;
	}

	public static void ClearAllStates()
	{
		s_StateDict.Clear();
	}

	public static void Activate(string tag)
	{
		if (TryGetNode(tag, out var node))
		{
			node.OnGuaranteeActivate();
		}
	}

	public static void Deactivate(string tag)
	{
		if (TryGetNode(tag, out var node))
		{
			node.OnGuaranteeDeactivate();
		}
	}

	public static void Suspend(string tag)
	{
		if (TryGetNode(tag, out var node))
		{
			node.OnGuaranteeSuspend();
		}
	}

	private static bool TryGetNode(string tag, out PuzzleGuaranteeNode node)
	{
		if (!s_NodeDict.TryGetValue(tag, out node) || node == null)
		{
			node = null;
			return false;
		}
		return true;
	}
}
