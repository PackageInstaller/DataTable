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
		private readonly ActorSignCultivateInfo _0024dsA;

		public ActorSignCultivateInfo ActorSignCultivateInfo => _0024dsA;

		public Builder(int _1)
		{
			_0024dsA = new ActorSignCultivateInfo(_1);
		}

		public Builder _0024kmb(int _1)
		{
			_0024dsA._0024zRA = _1;
			return this;
		}

		public Builder _0024Kmb(int _1)
		{
			_0024dsA._0024ZRA = _1;
			return this;
		}

		public Builder _0024lmb(int _1)
		{
			_0024dsA._0024asA = _1;
			return this;
		}

		public Builder _0024Lmb(IDictionary<int, int> _1)
		{
			if (_1 != null)
			{
				foreach (KeyValuePair<int, int> item in _1)
				{
					_0024dsA._0024AsA.Add(item.Key, item.Value);
				}
			}
			return this;
		}

		public Builder _0024mmb(IDictionary<int, int> _1)
		{
			if (_1 != null)
			{
				foreach (KeyValuePair<int, int> item in _1)
				{
					_0024dsA._0024bsA.Add(item.Key, item.Value);
				}
			}
			return this;
		}

		public Builder _0024Mmb(IList<int> _1)
		{
			if (_1 != null)
			{
				_0024dsA._0024BsA.AddRange(_1);
			}
			return this;
		}

		public Builder _0024nmb(IList<int> _1)
		{
			if (_1 != null)
			{
				_0024dsA._0024csA.AddRange(_1);
			}
			return this;
		}
	}

	private readonly int _0024YRA;

	private int _0024zRA = 1;

	private int _0024ZRA = 1;

	private int _0024asA;

	private Dictionary<int, int> _0024AsA = new Dictionary<int, int>();

	private Dictionary<int, int> _0024bsA = new Dictionary<int, int>();

	private List<int> _0024BsA = new List<int>();

	private List<int> _0024csA = new List<int>();

	[CompilerGenerated]
	private Action _0024CsA;

	public int ActorSign => _0024YRA;

	public int Level => _0024zRA;

	public int WeaponLevel => _0024ZRA;

	public int WeaponGrade => _0024asA;

	public Dictionary<int, int> InnerPowerInfos => _0024AsA;

	public Dictionary<int, int> EquipInfos => _0024bsA;

	public List<int> StargazingInfos => _0024BsA;

	public List<int> BigStarStepInfos => _0024csA;

	public event Action EventOnUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024CsA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024CsA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024CsA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024CsA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private ActorSignCultivateInfo(int _1)
	{
		_0024YRA = _1;
	}

	public static ActorSignCultivateInfo _0024Fmb(int _1)
	{
		return new Builder(_1).ActorSignCultivateInfo;
	}

	public bool _0024gmb(int _1)
	{
		if (_0024zRA >= _1)
		{
			return false;
		}
		_0024zRA = _1;
		_0024Jmb();
		return true;
	}

	public bool _0024Gmb(int _1)
	{
		if (_0024ZRA >= _1)
		{
			return false;
		}
		_0024ZRA = _1;
		_0024Jmb();
		return true;
	}

	public bool _0024hmb(int _1)
	{
		if (_0024asA >= _1)
		{
			return false;
		}
		_0024asA = _1;
		_0024Jmb();
		return true;
	}

	public bool _0024Hmb(int _1, int _1)
	{
		bool flag = false;
		if (!_0024AsA.ContainsKey(_1))
		{
			_0024AsA.Add(_1, _1);
			flag = true;
		}
		else if (_0024AsA.get_Item(_1) < _1)
		{
			_0024AsA.set_Item(_1, _1);
			flag = true;
		}
		if (flag)
		{
			_0024Jmb();
		}
		return flag;
	}

	public bool _0024imb(int _1, int _1)
	{
		bool flag = false;
		if (!_0024bsA.ContainsKey(_1))
		{
			_0024bsA.Add(_1, _1);
			flag = true;
		}
		else if (_0024bsA.get_Item(_1) < _1)
		{
			_0024bsA.set_Item(_1, _1);
			flag = true;
		}
		if (flag)
		{
			_0024Jmb();
		}
		return flag;
	}

	public bool _0024Imb(int _1, int _1)
	{
		_0024BsA.FitToSize(_1 + 1, 0);
		if (_0024BsA.get_Item(_1) >= _1)
		{
			return false;
		}
		_0024BsA.set_Item(_1, _1);
		_0024Jmb();
		return true;
	}

	public bool _0024jmb(int _1, int _1)
	{
		_0024csA.FitToSize(_1 + 1, 0);
		if (_0024csA.get_Item(_1) >= _1)
		{
			return false;
		}
		_0024csA.set_Item(_1, _1);
		_0024Jmb();
		return true;
	}

	private void _0024Jmb()
	{
		if (_0024CsA != null)
		{
			_0024CsA();
		}
	}
}
