using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Struct;

public class PriorityCachedStateController<TState, TToken> where TState : IComparable<TState>
{
	private class StateHeap
	{
		private List<TState> _heap = new List<TState>();

		public bool isHighPriorityFirst { get; private set; }

		public int count => _heap.Count;

		public StateHeap(bool highPriorityFirst = true)
		{
			isHighPriorityFirst = highPriorityFirst;
		}

		public bool Compare(TState a, TState b)
		{
			if (b == null)
			{
				return true;
			}
			int num = a.CompareTo(b);
			if (isHighPriorityFirst)
			{
				return num >= 0;
			}
			return num <= 0;
		}

		public void Enqueue(TState state)
		{
			if (state == null || Contains(state))
			{
				return;
			}
			_heap.Add(state);
			int num = _heap.Count - 1;
			while (num > 0)
			{
				int num2 = (num - 1) / 2;
				if (Compare(_heap.get_Item(num), _heap.get_Item(num2)))
				{
					Swap(num, num2);
					num = num2;
					continue;
				}
				break;
			}
		}

		public TState Peek()
		{
			if (_heap.Count == 0)
			{
				return default;
			}
			return _heap.get_Item(0);
		}

		public TState Dequeue()
		{
			if (_heap.Count == 0)
			{
				return default;
			}
			TState result = _heap.get_Item(0);
			int num = _heap.Count - 1;
			if (num > 0)
			{
				_heap.set_Item(0, _heap.get_Item(num));
			}
			_heap.RemoveAt(num);
			if (_heap.Count > 0)
			{
				HeapifyDown(0);
			}
			return result;
		}

		private void HeapifyDown(int index)
		{
			int num = index;
			while (true)
			{
				int num2 = 2 * num + 1;
				int num3 = 2 * num + 2;
				int num4 = num;
				if (num2 < count && !Compare(_heap.get_Item(num4), _heap.get_Item(num2)))
				{
					num4 = num2;
				}
				if (num3 < count && !Compare(_heap.get_Item(num4), _heap.get_Item(num3)))
				{
					num4 = num3;
				}
				if (num4 != num)
				{
					Swap(num, num4);
					num = num4;
					continue;
				}
				break;
			}
		}

		public bool Remove(TState state)
		{
			int num = _heap.FindIndex((TState x) => x.Equals(state));
			if (num < 0)
			{
				return false;
			}
			int num2 = _heap.Count - 1;
			if (num == num2)
			{
				_heap.RemoveAt(num2);
				return true;
			}
			_heap.set_Item(num, _heap.get_Item(num2));
			_heap.RemoveAt(num2);
			HeapifyDown(num);
			return true;
		}

		public bool Contains(TState state)
		{
			return _heap.Contains(state);
		}

		private void Swap(int i, int j)
		{
			TState value = _heap.get_Item(i);
			_heap.set_Item(i, _heap.get_Item(j));
			_heap.set_Item(j, value);
		}

		public void Clear()
		{
			_heap.Clear();
		}
	}

	private HashSet<TState> _stateDict = new HashSet<TState>();

	private Dictionary<TState, HashSet<TToken>> _tokenLocks = new Dictionary<TState, HashSet<TToken>>();

	private StateHeap _priorityQueue;

	public Action<TState, TState, TToken> onSetState;

	public int cachedCount => _priorityQueue.count;

	public TState currentState { get; private set; }

	public PriorityCachedStateController(bool highPriorityOverrideLow = true)
	{
		_priorityQueue = new StateHeap(highPriorityOverrideLow);
	}

	public void RegistState(TState state)
	{
		_stateDict.Add(state);
		_tokenLocks.set_Item(state, new HashSet<TToken>());
	}

	private bool ShouldOverride(TState newState)
	{
		return _priorityQueue.Compare(newState, currentState);
	}

	public bool SetState(TState newState, TToken token, bool force = false)
	{
		if (!_tokenLocks.ContainsKey(newState))
		{
			return false;
		}
		_tokenLocks.get_Item(newState).Add(token);
		if (newState.Equals(currentState))
		{
			return true;
		}
		if (!force && !ShouldOverride(newState))
		{
			_priorityQueue.Enqueue(newState);
			return false;
		}
		_priorityQueue.Enqueue(currentState);
		SetCurrentState(newState, token);
		return true;
	}

	public bool RemoveState(TState state, TToken token)
	{
		if (!_tokenLocks.ContainsKey(state))
		{
			return false;
		}
		if (!_tokenLocks.get_Item(state).Remove(token))
		{
			return false;
		}
		bool flag = state.Equals(currentState);
		if (_tokenLocks.get_Item(state).Count == 0)
		{
			if (flag)
			{
				TState state2 = _priorityQueue.Dequeue();
				SetCurrentState(state2, default);
			}
			else
			{
				_priorityQueue.Remove(state);
			}
		}
		else if (flag)
		{
			TState val = _priorityQueue.Peek();
			if (val != null && ShouldOverride(val))
			{
				TState state3 = _priorityQueue.Dequeue();
				SetCurrentState(state3, default);
			}
		}
		return true;
	}

	private void SetCurrentState(TState state, TToken token)
	{
		TState arg = currentState;
		currentState = state;
		onSetState?.Invoke(state, arg, token);
	}

	public void Clear()
	{
		currentState = default;
		_priorityQueue.Clear();
		foreach (HashSet<TToken> value in _tokenLocks.Values)
		{
			value.Clear();
		}
	}

	public int GetStateTokenCount(TState state)
	{
		if (_tokenLocks.TryGetValue(state, out var value))
		{
			return value.Count;
		}
		return 0;
	}
}
