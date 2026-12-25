using System;
using System.Collections.Generic;

namespace behaviac;

public class Context
{
	public struct HeapItem_t : IComparable<HeapItem_t>
	{
		public int priority;

		public Dictionary<int, Agent> agents;

		public int CompareTo(HeapItem_t p1)
		{
			if (priority < p1.priority)
			{
				return -1;
			}
			if (priority > p1.priority)
			{
				return 1;
			}
			return 0;
		}
	}

	private static Dictionary<int, Context> _0024ZA = new Dictionary<int, Context>();

	private Dictionary<string, Agent> _0024ab = new Dictionary<string, Agent>();

	private List<HeapItem_t> _0024Ab;

	private int _0024bb = -1;

	private bool _0024Bb;

	private List<Agent> _0024cb = new List<Agent>();

	private List<Agent> _0024Cb = new List<Agent>();

	public List<HeapItem_t> Agents
	{
		get
		{
			if (_0024Ab == null)
			{
				_0024Ab = new List<HeapItem_t>();
			}
			return _0024Ab;
		}
		set
		{
			_0024Ab = value;
		}
	}

	private Context(int p1)
	{
		_0024bb = p1;
		_0024Bb = false;
	}

	private int _0024hb()
	{
		return _0024bb;
	}

	public static Context _0024Hb(int p1)
	{
		if (_0024ZA.ContainsKey(p1))
		{
			return _0024ZA.get_Item(p1);
		}
		Context context = new Context(p1);
		_0024ZA.set_Item(p1, context);
		return context;
	}

	public static void _0024ib(int p1)
	{
		if (_0024ZA != null)
		{
			if (p1 == -1)
			{
				_0024ZA.Clear();
			}
			else if (_0024ZA.ContainsKey(p1))
			{
				_0024ZA.Remove(p1);
			}
		}
	}

	public static void _0024Ib(Agent p1)
	{
		if (p1 == null)
		{
			return;
		}
		Context context = _0024Hb(p1.GetContextId());
		if (context != null)
		{
			if (context._0024Bb)
			{
				context._0024cb.Add(p1);
			}
			else
			{
				context._0024kb(p1);
			}
		}
	}

	public static void _0024jb(Agent p1)
	{
		if (p1 == null)
		{
			return;
		}
		Context context = _0024Hb(p1.GetContextId());
		if (context != null)
		{
			if (context._0024Bb)
			{
				context._0024Cb.Add(p1);
			}
			else
			{
				context._0024Kb(p1);
			}
		}
	}

	private void _0024Jb()
	{
		if (_0024cb.Count > 0)
		{
			for (int i = 0; i < _0024cb.Count; i++)
			{
				_0024kb(_0024cb.get_Item(i));
			}
			_0024cb.Clear();
		}
		if (_0024Cb.Count > 0)
		{
			for (int j = 0; j < _0024Cb.Count; j++)
			{
				_0024Kb(_0024Cb.get_Item(j));
			}
			_0024Cb.Clear();
		}
	}

	private void _0024kb(Agent p1)
	{
		int id = p1.GetId();
		int priority = p1.GetPriority();
		int num = Agents.FindIndex((HeapItem_t heapItem_t) => heapItem_t.priority == priority);
		if (num == -1)
		{
			HeapItem_t item = default;
			item.agents = new Dictionary<int, Agent>();
			item.priority = priority;
			item.agents.set_Item(id, p1);
			Agents.Add(item);
		}
		else
		{
			Agents.get_Item(num).agents.set_Item(id, p1);
		}
	}

	private void _0024Kb(Agent p1)
	{
		int id = p1.GetId();
		int priority = p1.GetPriority();
		int num = Agents.FindIndex((HeapItem_t heapItem_t) => heapItem_t.priority == priority);
		if (num != -1 && Agents.get_Item(num).agents.ContainsKey(id))
		{
			Agents.get_Item(num).agents.Remove(id);
		}
	}

	public static void _0024lb(int p1)
	{
		if (p1 >= 0)
		{
			_0024Hb(p1)?._0024Lb();
			return;
		}
		Dictionary<int, Context>.Enumerator enumerator = _0024ZA.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Value?._0024Lb();
		}
	}

	private void _0024Lb()
	{
		if (!Workspace.Instance.IsExecAgents)
		{
			return;
		}
		_0024Bb = true;
		Agents.Sort();
		for (int i = 0; i < Agents.Count; i++)
		{
			Dictionary<int, Agent>.Enumerator enumerator = Agents.get_Item(i).agents.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Agent value = enumerator.Current.Value;
				if (value.IsActive())
				{
					value.btexec();
					if (!Workspace.Instance.IsExecAgents)
					{
						break;
					}
				}
			}
		}
		_0024Bb = false;
		_0024Jb();
	}

	private void _0024mb()
	{
		_ = $"LogCurrentStates {_0024bb} {Agents.Count}";
		for (int i = 0; i < Agents.Count; i++)
		{
			Dictionary<int, Agent>.ValueCollection.Enumerator enumerator = Agents.get_Item(i).agents.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsMasked())
				{
					enumerator.Current.LogVariables(p1: true);
					enumerator.Current.LogRunningNodes();
				}
			}
		}
	}

	public static void _0024Mb(int p1)
	{
		if (p1 >= 0)
		{
			_0024Hb(p1)?._0024mb();
			return;
		}
		Dictionary<int, Context>.ValueCollection.Enumerator enumerator = _0024ZA.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current._0024mb();
		}
	}

	private void _0024nb()
	{
		_0024ab.Clear();
	}

	private static bool _0024Nb(string p1, ref string p2)
	{
		int num = p1.LastIndexOf(':');
		if (num > 0)
		{
			p2 = p1.Substring(0, num - 1);
			return true;
		}
		p2 = p1;
		return true;
	}

	public bool _0024ob(Agent p1, string p2)
	{
		if (string.IsNullOrEmpty(p2))
		{
			p2 = p1.GetType().FullName;
		}
		if (Agent.IsNameRegistered(p2))
		{
			string registeredClassName = Agent.GetRegisteredClassName(p2);
			if (Agent.IsDerived(p1, registeredClassName))
			{
				_0024ab.set_Item(p2, p1);
				return true;
			}
		}
		return false;
	}

	public bool _0024Ob(Agent p1)
	{
		return _0024ob(p1, null);
	}

	public bool _0024pb(string p1)
	{
		if (Agent.IsNameRegistered(p1) && _0024ab.ContainsKey(p1))
		{
			_0024ab.Remove(p1);
			return true;
		}
		return false;
	}

	public bool _0024Pb<T>()
	{
		string fullName = typeof(T).FullName;
		return _0024pb(fullName);
	}

	public Agent _0024qb(string p1)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			string p2 = null;
			_0024Nb(p1, ref p2);
			if (_0024ab.ContainsKey(p2))
			{
				return _0024ab.get_Item(p2);
			}
			return null;
		}
		return null;
	}
}
