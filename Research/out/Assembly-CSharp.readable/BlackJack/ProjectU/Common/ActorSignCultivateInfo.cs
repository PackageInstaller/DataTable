using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class ActorSignCultivateInfo
{
	public class Builder
	{
		private readonly ActorSignCultivateInfo _0024GtA;

		public ActorSignCultivateInfo ActorSignCultivateInfo => _0024GtA;

		public Builder(int p1)
		{
			_0024GtA = new ActorSignCultivateInfo(p1);
		}

		public Builder _0024TMb(int p1)
		{
			_0024GtA._0024CtA = p1;
			return this;
		}

		public Builder _0024uMb(int p1)
		{
			_0024GtA._0024dtA = p1;
			return this;
		}

		public Builder _0024UMb(int p1)
		{
			_0024GtA._0024DtA = p1;
			return this;
		}

		public Builder _0024vMb(IDictionary<int, int> p1)
		{
			if (p1 != null)
			{
				foreach (KeyValuePair<int, int> item in p1)
				{
					_0024GtA._0024etA.Add(item.Key, item.Value);
				}
			}
			return this;
		}

		public Builder _0024VMb(IDictionary<int, int> p1)
		{
			if (p1 != null)
			{
				foreach (KeyValuePair<int, int> item in p1)
				{
					_0024GtA._0024EtA.Add(item.Key, item.Value);
				}
			}
			return this;
		}

		public Builder _0024wMb(IList<int> p1)
		{
			if (p1 != null)
			{
				_0024GtA._0024ftA.AddRange(p1);
			}
			return this;
		}

		public Builder _0024WMb(IList<int> p1)
		{
			if (p1 != null)
			{
				_0024GtA._0024FtA.AddRange(p1);
			}
			return this;
		}
	}

	private readonly int _0024ctA;

	private int _0024CtA = 1;

	private int _0024dtA = 1;

	private int _0024DtA;

	private Dictionary<int, int> _0024etA = new Dictionary<int, int>();

	private Dictionary<int, int> _0024EtA = new Dictionary<int, int>();

	private List<int> _0024ftA = new List<int>();

	private List<int> _0024FtA = new List<int>();

	[CompilerGenerated]
	private Action _0024gtA;

	public int ActorSign => _0024ctA;

	public int Level => _0024CtA;

	public int WeaponLevel => _0024dtA;

	public int WeaponGrade => _0024DtA;

	public Dictionary<int, int> InnerPowerInfos => _0024etA;

	public Dictionary<int, int> EquipInfos => _0024EtA;

	public List<int> StargazingInfos => _0024ftA;

	public List<int> BigStarStepInfos => _0024FtA;

	public event Action EventOnUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024gtA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024gtA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024gtA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024gtA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private ActorSignCultivateInfo(int p1)
	{
		_0024ctA = p1;
	}

	public static ActorSignCultivateInfo _0024pMb(int p1)
	{
		return new Builder(p1).ActorSignCultivateInfo;
	}

	public bool _0024PMb(int p1)
	{
		if (_0024CtA >= p1)
		{
			return false;
		}
		_0024CtA = p1;
		_0024tMb();
		return true;
	}

	public bool _0024qMb(int p1)
	{
		if (_0024dtA >= p1)
		{
			return false;
		}
		_0024dtA = p1;
		_0024tMb();
		return true;
	}

	public bool _0024QMb(int p1)
	{
		if (_0024DtA >= p1)
		{
			return false;
		}
		_0024DtA = p1;
		_0024tMb();
		return true;
	}

	public bool _0024rMb(int p1, int p2)
	{
		bool flag = false;
		if (!_0024etA.ContainsKey(p1))
		{
			_0024etA.Add(p1, p2);
			flag = true;
		}
		else if (_0024etA.get_Item(p1) < p2)
		{
			_0024etA.set_Item(p1, p2);
			flag = true;
		}
		if (flag)
		{
			_0024tMb();
		}
		return flag;
	}

	public bool _0024RMb(int p1, int p2)
	{
		bool flag = false;
		if (!_0024EtA.ContainsKey(p1))
		{
			_0024EtA.Add(p1, p2);
			flag = true;
		}
		else if (_0024EtA.get_Item(p1) < p2)
		{
			_0024EtA.set_Item(p1, p2);
			flag = true;
		}
		if (flag)
		{
			_0024tMb();
		}
		return flag;
	}

	public bool _0024sMb(int p1, int p2)
	{
		_0024ftA.FitToSize(p1 + 1, 0);
		if (_0024ftA.get_Item(p1) >= p2)
		{
			return false;
		}
		_0024ftA.set_Item(p1, p2);
		_0024tMb();
		return true;
	}

	public bool _0024SMb(int p1, int p2)
	{
		_0024FtA.FitToSize(p1 + 1, 0);
		if (_0024FtA.get_Item(p1) >= p2)
		{
			return false;
		}
		_0024FtA.set_Item(p1, p2);
		_0024tMb();
		return true;
	}

	private void _0024tMb()
	{
		if (_0024gtA != null)
		{
			_0024gtA();
		}
	}
}
