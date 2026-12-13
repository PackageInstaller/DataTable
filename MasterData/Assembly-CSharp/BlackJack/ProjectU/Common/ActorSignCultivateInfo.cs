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
		private readonly ActorSignCultivateInfo _0024NSA;

		public ActorSignCultivateInfo ActorSignCultivateInfo => _0024NSA;

		public Builder(int _1)
		{
			_0024NSA = new ActorSignCultivateInfo(_1);
		}

		public Builder _0024Nmb(int _1)
		{
			_0024NSA._0024JSA = _1;
			return this;
		}

		public Builder _0024omb(int _1)
		{
			_0024NSA._0024kSA = _1;
			return this;
		}

		public Builder _0024Omb(int _1)
		{
			_0024NSA._0024KSA = _1;
			return this;
		}

		public Builder _0024pmb(IDictionary<int, int> _1)
		{
			if (_1 != null)
			{
				foreach (KeyValuePair<int, int> item in _1)
				{
					_0024NSA._0024lSA.Add(item.Key, item.Value);
				}
			}
			return this;
		}

		public Builder _0024Pmb(IDictionary<int, int> _1)
		{
			if (_1 != null)
			{
				foreach (KeyValuePair<int, int> item in _1)
				{
					_0024NSA._0024LSA.Add(item.Key, item.Value);
				}
			}
			return this;
		}

		public Builder _0024qmb(IList<int> _1)
		{
			if (_1 != null)
			{
				_0024NSA._0024mSA.AddRange(_1);
			}
			return this;
		}

		public Builder _0024Qmb(IList<int> _1)
		{
			if (_1 != null)
			{
				_0024NSA._0024MSA.AddRange(_1);
			}
			return this;
		}
	}

	private readonly int _0024jSA;

	private int _0024JSA = 1;

	private int _0024kSA = 1;

	private int _0024KSA;

	private Dictionary<int, int> _0024lSA = new Dictionary<int, int>();

	private Dictionary<int, int> _0024LSA = new Dictionary<int, int>();

	private List<int> _0024mSA = new List<int>();

	private List<int> _0024MSA = new List<int>();

	[CompilerGenerated]
	private Action _0024nSA;

	public int ActorSign => _0024jSA;

	public int Level => _0024JSA;

	public int WeaponLevel => _0024kSA;

	public int WeaponGrade => _0024KSA;

	public Dictionary<int, int> InnerPowerInfos => _0024lSA;

	public Dictionary<int, int> EquipInfos => _0024LSA;

	public List<int> StargazingInfos => _0024mSA;

	public List<int> BigStarStepInfos => _0024MSA;

	public event Action EventOnUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024nSA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024nSA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024nSA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024nSA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private ActorSignCultivateInfo(int _1)
	{
		_0024jSA = _1;
	}

	public static ActorSignCultivateInfo _0024jmb(int _1)
	{
		return new Builder(_1).ActorSignCultivateInfo;
	}

	public bool _0024Jmb(int _1)
	{
		if (_0024JSA >= _1)
		{
			return false;
		}
		_0024JSA = _1;
		_0024nmb();
		return true;
	}

	public bool _0024kmb(int _1)
	{
		if (_0024kSA >= _1)
		{
			return false;
		}
		_0024kSA = _1;
		_0024nmb();
		return true;
	}

	public bool _0024Kmb(int _1)
	{
		if (_0024KSA >= _1)
		{
			return false;
		}
		_0024KSA = _1;
		_0024nmb();
		return true;
	}

	public bool _0024lmb(int _1, int _1)
	{
		bool flag = false;
		if (!_0024lSA.ContainsKey(_1))
		{
			_0024lSA.Add(_1, _1);
			flag = true;
		}
		else if (_0024lSA.get_Item(_1) < _1)
		{
			_0024lSA.set_Item(_1, _1);
			flag = true;
		}
		if (flag)
		{
			_0024nmb();
		}
		return flag;
	}

	public bool _0024Lmb(int _1, int _1)
	{
		bool flag = false;
		if (!_0024LSA.ContainsKey(_1))
		{
			_0024LSA.Add(_1, _1);
			flag = true;
		}
		else if (_0024LSA.get_Item(_1) < _1)
		{
			_0024LSA.set_Item(_1, _1);
			flag = true;
		}
		if (flag)
		{
			_0024nmb();
		}
		return flag;
	}

	public bool _0024mmb(int _1, int _1)
	{
		_0024mSA.FitToSize(_1 + 1, 0);
		if (_0024mSA.get_Item(_1) >= _1)
		{
			return false;
		}
		_0024mSA.set_Item(_1, _1);
		_0024nmb();
		return true;
	}

	public bool _0024Mmb(int _1, int _1)
	{
		_0024MSA.FitToSize(_1 + 1, 0);
		if (_0024MSA.get_Item(_1) >= _1)
		{
			return false;
		}
		_0024MSA.set_Item(_1, _1);
		_0024nmb();
		return true;
	}

	private void _0024nmb()
	{
		if (_0024nSA != null)
		{
			_0024nSA();
		}
	}
}
