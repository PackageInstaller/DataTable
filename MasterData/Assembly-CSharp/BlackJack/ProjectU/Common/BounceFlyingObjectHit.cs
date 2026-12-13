using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BounceFlyingObjectHit : IActorSkillProxy
{
	[CompilerGenerated]
	private int _0024zp;

	[CompilerGenerated]
	private int _0024Zp;

	[CompilerGenerated]
	private int _0024aP;

	[CompilerGenerated]
	private int _0024AP;

	[CompilerGenerated]
	private int _0024bP;

	[CompilerGenerated]
	private int _0024BP;

	[CompilerGenerated]
	private int _0024cP;

	[CompilerGenerated]
	private int _0024CP;

	[CompilerGenerated]
	private int _0024dP;

	[CompilerGenerated]
	private int _0024DP;

	private readonly bool _0024eP;

	private readonly bool _0024EP;

	private readonly bool _0024fP;

	private readonly bool _0024FP;

	private BattleActorBase _0024gP;

	private BattleActorChar _0024GP;

	private ActorSkillNonNormalAttackBase _0024hP;

	private List<BattleActorBase> _0024HP = new List<BattleActorBase>();

	private bool _0024iP;

	private ISkillEnv _0024IP;

	private readonly SkillCastTargetFilterType _0024jP;

	private int _0024JP;

	private bool _0024kP;

	private bool _0024KP;

	private int _0024lP;

	private int _0024a
	{
		[CompilerGenerated]
		get
		{
			return _0024zp;
		}
		[CompilerGenerated]
		set
		{
			_0024zp = value;
		}
	}

	private int _0024A
	{
		[CompilerGenerated]
		get
		{
			return _0024Zp;
		}
		[CompilerGenerated]
		set
		{
			_0024Zp = value;
		}
	}

	private int _0024b
	{
		[CompilerGenerated]
		get
		{
			return _0024aP;
		}
		[CompilerGenerated]
		set
		{
			_0024aP = value;
		}
	}

	private int _0024B
	{
		[CompilerGenerated]
		get
		{
			return _0024AP;
		}
		[CompilerGenerated]
		set
		{
			_0024AP = value;
		}
	}

	private int _0024c
	{
		[CompilerGenerated]
		get
		{
			return _0024bP;
		}
		[CompilerGenerated]
		set
		{
			_0024bP = value;
		}
	}

	private int _0024C
	{
		[CompilerGenerated]
		get
		{
			return _0024BP;
		}
		[CompilerGenerated]
		set
		{
			_0024BP = value;
		}
	}

	private int _0024d
	{
		[CompilerGenerated]
		get
		{
			return _0024cP;
		}
		[CompilerGenerated]
		set
		{
			_0024cP = value;
		}
	}

	private int _0024D
	{
		[CompilerGenerated]
		get
		{
			return _0024CP;
		}
		[CompilerGenerated]
		set
		{
			_0024CP = value;
		}
	}

	private int _0024e
	{
		[CompilerGenerated]
		get
		{
			return _0024dP;
		}
		[CompilerGenerated]
		set
		{
			_0024dP = value;
		}
	}

	private int _0024E
	{
		[CompilerGenerated]
		get
		{
			return _0024DP;
		}
		[CompilerGenerated]
		set
		{
			_0024DP = value;
		}
	}

	public BounceFlyingObjectHit(List<int> _1, BattleActorBase _1, SkillCastTargetFilterType _1, BattleActorChar _1, bool _1 = false, bool _1 = true, bool _1 = true, bool _1 = false)
	{
		_0024a = _1.get_Item(0);
		_0024A = _1.get_Item(1);
		_0024b = _1.get_Item(2);
		_0024c = _1.get_Item(3);
		_0024d = _1.get_Item(4);
		_0024e = _1.get_Item(5);
		_0024D = _1.get_Item(6);
		_0024B = _1.get_Item(8);
		_0024C = _1.get_Item(9);
		_0024E = ((_1.Count > 10) ? _1.get_Item(10) : 0);
		_0024gP = _1;
		_0024GP = _1;
		IBattleActorCompOwner battleActorCompOwner = _0024gP;
		if (battleActorCompOwner != null)
		{
			_0024IP = battleActorCompOwner._0024xNC();
		}
		_0024jP = _1;
		_0024eP = _1;
		_0024EP = _1;
		_0024fP = _1;
		_0024FP = _1;
	}

	private void _0024XpC(AttackInfo _1)
	{
		if (_0024e == 0)
		{
			if (_0024iP)
			{
				_0024MGA(_1);
			}
			else
			{
				_0024lGA(_1);
			}
		}
		else if (_0024e == 1)
		{
			_0024nGA(_1);
		}
	}

	void IActorSkillProxy._0024HPC(AttackInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XpC
		this._0024XpC(_1);
	}

	private bool _0024ypC()
	{
		return true;
	}

	bool IActorSkillProxy._0024iPC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ypC
		return this._0024ypC();
	}

	private void _0024YpC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, DamageInfo _1, HealInfo _1)
	{
		if (_1 != null && _0024D == 0 && _1._0024EbC() == _0024gP._0024EbC())
		{
			_1.m_damage = 0;
			_1.m_damageFlag &= -33;
		}
	}

	void IActorSkillProxy._0024IPC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, DamageInfo _1, HealInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YpC
		this._0024YpC(_1, _1, _1, _1, _1, _1, _1);
	}

	public int _0024VpC()
	{
		if (_0024JP == 0)
		{
			return _0024hP._0024AoC();
		}
		return _0024JP;
	}

	public void _0024wpC(int _1)
	{
		_0024JP = _1;
	}

	public void _0024WpC(bool _1)
	{
		_0024kP = _1;
	}

	public void _0024FGA(BattleActorBase _1)
	{
		_0024gP = _1;
		_0024GP = _1 as BattleActorChar;
		IBattleActorCompOwner battleActorCompOwner = _0024gP;
		if (battleActorCompOwner != null)
		{
			_0024IP = battleActorCompOwner._0024xNC();
		}
	}

	public bool _0024xpC()
	{
		return _0024kP;
	}

	public void _0024gGA(ActorSkillNonNormalAttackBase _1, List<BattleActorBase> _1, bool _1, bool _1, int _1 = 0)
	{
		_0024hP = _1;
		_0024HP = _1;
		_0024iP = _1;
		_0024KP = _1;
		_0024lP = _1;
		_0024GGA();
	}

	private void _0024GGA()
	{
		if (_0024e == 1)
		{
			_0024hGA();
		}
	}

	private void _0024hGA()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		int num = _0024A + 1;
		BattleActorBase battleActorBase = _0024gP;
		while (true)
		{
			BattleActorBase battleActorBase2 = _0024HGA(battleActorBase, list);
			if (num <= 0 || battleActorBase2 == null)
			{
				break;
			}
			num--;
			list.Add(battleActorBase2);
			battleActorBase = battleActorBase2;
		}
		_0024HP.Clear();
		_0024HP.AddRange(list);
	}

	private BattleActorBase _0024HGA(BattleActorBase _1, List<BattleActorBase> _1)
	{
		if (_0024KP && _1.Count == 0 && _0024HP.Count > 0)
		{
			return _0024HP.get_Item(0);
		}
		int num = 2;
		if (_0024lP > 0 && _1.Count == 0)
		{
			num = _0024lP;
		}
		for (int i = 1; i <= num; i++)
		{
			List<BattleActorBase> list = new List<BattleActorBase>();
			foreach (BattleActorChar item in _0024IP._0024JmC()._0024NqC())
			{
				if (!item._0024OeC() && !item._0024QbC() && ActorSkillHelper._0024dFA(item._0024WbC(), _0024jP, _0024gP, _0024IP, 0, out var _, _0024hP) && !_1.Contains(item) && _1._0024WbC()._0024cf(item._0024WbC()) == i)
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				ShuffleTools._0024wf(((IBattleActorCompOwner)_0024gP)._0024tNC(), list, out var _3);
				return _3.get_Item(0);
			}
		}
		return null;
	}

	private int _0024iGA(List<BattleActorBase> _1)
	{
		int num = 0;
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024QbC())
			{
				num++;
			}
		}
		return num;
	}

	private int _0024IGA(List<BattleGrid> _1)
	{
		int num = 0;
		foreach (BattleGrid item in _1)
		{
			if (item != null)
			{
				BattleActorChar battleActorChar = item._0024jH();
				if (battleActorChar != null && !battleActorChar._0024QbC())
				{
					num++;
				}
			}
		}
		return num;
	}

	private BattleActorBase _0024jGA(List<BattleActorBase> _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024QbC())
			{
				return item;
			}
		}
		return null;
	}

	private BattleActorBase _0024JGA(List<BattleGrid> _1)
	{
		foreach (BattleGrid item in _1)
		{
			if (item != null)
			{
				BattleActorChar battleActorChar = item._0024jH();
				if (battleActorChar != null && !battleActorChar._0024QbC())
				{
					return battleActorChar;
				}
			}
		}
		return null;
	}

	private void _0024kGA(BattleActorBase _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024pZA<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
		actionProcessCastSkill.m_owner = _1;
		actionProcessCastSkill.m_skillId = _0024VpC();
		if (_1 != null)
		{
			actionProcessCastSkill.m_centerGridForSeveralAoeSkill = _1._0024dH();
		}
		actionProcessCastSkill._0024KZA(_1._0024EbC());
		_0024IP._0024FPC(actionProcessCastSkill);
	}

	private void _0024KGA(AttackInfo _1, BattleActorBase _1)
	{
		if (!_0024FP)
		{
			_0024hP._0024EpC(_0024gP, _1, out var _2, out var _3);
			_1._0024uyA(_1, _2, _3);
			_0024gP._0024OBC()._0024qyA(_2);
		}
	}

	private void _0024lGA(AttackInfo _1)
	{
		List<BattleActorBase> list = _0024HP.ToList();
		list.Remove(_0024gP);
		if (list.Count <= 0)
		{
			return;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		bool flag = false;
		if (_0024eP)
		{
			foreach (BattleActorBase item in list)
			{
				BattleGrid battleGrid = item._0024WbC();
				list2.Add(battleGrid);
				if (item is BattleActorChar battleActorChar && battleActorChar._0024LI())
				{
					flag = true;
					list2.AddRange(battleGrid._0024lH());
				}
			}
		}
		if (flag)
		{
			_0024mGA(_1, list2);
		}
		else
		{
			_0024LGA(_1, list);
		}
	}

	private void _0024LGA(AttackInfo _1, List<BattleActorBase> _1)
	{
		BattleActorBase item = _1.get_Item(0);
		_1.RemoveAt(0);
		ShuffleTools._0024Vf(((IBattleActorCompOwner)_0024gP)._0024tNC(), _1, out var _2);
		List<BattleActorBase> list = new List<BattleActorBase>();
		list.Add(item);
		list.AddRange(_2);
		int num = _0024A + 1;
		bool flag = _0024HP.Contains(_0024gP);
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		int num2 = 0;
		int num3 = _0024A + 1;
		BattleActorBase battleActorBase = _0024gP;
		int num4 = ((!_0024EP) ? 1 : 2);
		while (num2 <= num3)
		{
			num2++;
			if (num <= 0 || _0024iGA(list) <= 0)
			{
				break;
			}
			foreach (BattleActorBase item2 in list)
			{
				if (num > 0 && _0024iGA(list) >= num4 && !item2._0024QbC())
				{
					num--;
					_0024gP._0024bab();
					_0024kGA(battleActorBase, item2);
					battleActorBase = item2;
					_0024KGA(_1, item2);
					_0024NGA(item2);
					_0024gP._0024bab();
				}
			}
			if (!_0024EP || num <= 0 || _0024iGA(list) != 1)
			{
				continue;
			}
			BattleActorBase battleActorBase2 = _0024jGA(list);
			if (battleActorBase2 != null)
			{
				if (flag)
				{
					list2.Add(battleActorBase2);
					list2.Add(_0024gP);
					break;
				}
				_0024gP._0024bab();
				_0024kGA(battleActorBase, battleActorBase2);
				battleActorBase = battleActorBase2;
				_0024KGA(_1, battleActorBase2);
				_0024NGA(battleActorBase2);
				_0024gP._0024bab();
			}
			break;
		}
		num2 = 0;
		while (num2 <= num3)
		{
			num2++;
			if (!list2.Any() || num <= 0 || _0024iGA(list) <= 0)
			{
				break;
			}
			foreach (BattleActorBase item3 in list2)
			{
				if (num > 0 && _0024iGA(list) >= 0 && !item3._0024QbC())
				{
					num--;
					_0024gP._0024bab();
					_0024kGA(battleActorBase, item3);
					battleActorBase = item3;
					_0024KGA(_1, item3);
					_0024NGA(item3);
					_0024gP._0024bab();
				}
			}
		}
		num2 = 0;
	}

	private void _0024mGA(AttackInfo _1, List<BattleGrid> _1)
	{
		BattleGrid item = _1.get_Item(0);
		_1.RemoveAt(0);
		ShuffleTools._0024Vf(((IBattleActorCompOwner)_0024gP)._0024tNC(), _1, out var _2);
		List<BattleGrid> list = new List<BattleGrid>();
		list.Add(item);
		list.AddRange(_2);
		int num = _0024A + 1;
		bool flag = _0024HP.Contains(_0024gP);
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		int num2 = 0;
		int num3 = _0024A + 1;
		BattleActorBase battleActorBase = _0024gP;
		while (num2 <= num3)
		{
			num2++;
			if (num <= 0 || _0024IGA(list) <= 0)
			{
				break;
			}
			foreach (BattleGrid item2 in list)
			{
				BattleActorChar battleActorChar = item2._0024jH();
				if (battleActorChar != null && num > 0 && _0024IGA(list) >= 2 && !battleActorChar._0024QbC())
				{
					num--;
					_0024gP._0024bab();
					_0024kGA(battleActorBase, battleActorChar, item2);
					battleActorBase = battleActorChar;
					_0024KGA(_1, battleActorChar);
					_0024NGA(battleActorChar);
					_0024gP._0024bab();
				}
			}
			if (!_0024EP || num <= 0 || _0024IGA(list) != 1)
			{
				continue;
			}
			BattleActorBase battleActorBase2 = _0024JGA(list);
			if (battleActorBase2 != null)
			{
				if (flag)
				{
					list2.Add(battleActorBase2);
					list2.Add(_0024gP);
					break;
				}
				_0024gP._0024bab();
				_0024kGA(battleActorBase, battleActorBase2);
				battleActorBase = battleActorBase2;
				_0024KGA(_1, battleActorBase2);
				_0024NGA(battleActorBase2);
				_0024gP._0024bab();
			}
			break;
		}
		num2 = 0;
		while (num2 <= num3)
		{
			num2++;
			if (!list2.Any() || num <= 0 || _0024IGA(list) <= 0)
			{
				break;
			}
			foreach (BattleActorBase item3 in list2)
			{
				if (num > 0 && _0024IGA(list) >= 0 && !item3._0024QbC())
				{
					num--;
					_0024gP._0024bab();
					_0024kGA(battleActorBase, item3);
					battleActorBase = item3;
					_0024KGA(_1, item3);
					_0024NGA(item3);
					_0024gP._0024bab();
				}
			}
		}
		num2 = 0;
	}

	private void _0024MGA(AttackInfo _1)
	{
		List<BattleActorBase> list = _0024HP.ToList();
		if (list.Count <= 0)
		{
			return;
		}
		BattleActorBase battleActorBase = _0024gP;
		BattleActorBase battleActorBase2 = list.get_Item(0);
		_0024kGA(battleActorBase, battleActorBase2);
		battleActorBase = battleActorBase2;
		_0024KGA(_1, battleActorBase2);
		_0024NGA(battleActorBase2);
		_0024gP._0024bab();
		int num = _0024A;
		int num2 = 0;
		int num3 = _0024A;
		IBattleActorEnv battleActorEnv = _0024IP._0024JmC();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		List<BattleActorBase> list3 = new List<BattleActorBase>();
		list3.Add(battleActorBase);
		while (!_0024gP._0024QbC() && num2 <= num3)
		{
			num2++;
			int num4 = _0024iGA(list);
			if (num <= 0 || num4 <= 0)
			{
				break;
			}
			list.Sort((BattleActorBase battleActorBase5, BattleActorBase battleActorBase6) =>
			{
				int num7 = battleActorBase5.GetHpPercent() - battleActorBase6.GetHpPercent();
				if (num7 != 0)
				{
					return num7;
				}
				int num8 = battleActorBase5.GetCurrHp() - battleActorBase6.GetCurrHp();
				return (num8 != 0) ? num8 : (battleActorBase5._0024EbC() - battleActorBase6._0024EbC());
			});
			battleActorBase2 = null;
			if (list.get_Item(0).GetHpPercent() == 10000)
			{
				if (num4 == 1)
				{
					battleActorBase2 = list.get_Item(0);
				}
				else
				{
					if (list3.Count == list.Count)
					{
						list3.Clear();
						list3.Add(battleActorBase);
					}
					list2.Clear();
					foreach (BattleActorBase item in list)
					{
						if (!list3.Contains(item))
						{
							list2.Add(item);
						}
					}
					int index = battleActorEnv._0024NAd(list2.Count);
					battleActorBase2 = list2.get_Item(index);
					list3.Add(battleActorBase2);
				}
			}
			else
			{
				for (int num5 = 0; num5 < list.Count; num5++)
				{
					BattleActorBase battleActorBase3 = list.get_Item(num5);
					if (battleActorBase3 == battleActorBase || battleActorBase3._0024QbC())
					{
						continue;
					}
					battleActorBase2 = battleActorBase3;
					if (battleActorBase2.GetHpPercent() != 10000)
					{
						break;
					}
					list2.Clear();
					for (int num6 = num5; num6 < list.Count; num6++)
					{
						BattleActorBase battleActorBase4 = list.get_Item(num6);
						if (battleActorBase4 != battleActorBase && !battleActorBase4._0024QbC())
						{
							list2.Add(battleActorBase4);
						}
					}
					int index2 = battleActorEnv._0024NAd(list2.Count);
					battleActorBase2 = list2.get_Item(index2);
					break;
				}
			}
			if (battleActorBase2 != null)
			{
				if (!battleActorBase2._0024QbC())
				{
					num--;
					_0024gP._0024bab();
					_0024kGA(battleActorBase, battleActorBase2);
					battleActorBase = battleActorBase2;
					_0024KGA(_1, battleActorBase2);
					_0024NGA(battleActorBase2);
					_0024gP._0024bab();
				}
				continue;
			}
			break;
		}
	}

	private void _0024nGA(AttackInfo _1)
	{
		BattleActorBase battleActorBase = _0024gP;
		foreach (BattleActorBase item in _0024HP)
		{
			if (!item._0024QbC())
			{
				_0024gP._0024bab();
				_0024kGA(battleActorBase, item);
				battleActorBase = item;
				_0024KGA(_1, item);
				_0024NGA(item);
				_0024gP._0024bab();
			}
		}
	}

	private void _0024NGA(BattleActorBase _1)
	{
		if (_0024d != 0)
		{
			_0024GP._0024jcC(_0024d, 1, -1, BufSrcType.SkillAttach, _0024GP, _0024hP, null, null);
		}
		if (_1 == _0024GP && !_0024iP)
		{
			return;
		}
		int num = ((IBattleActorCompOwner)_0024gP)._0024tNC()._0024NAd(10000);
		if (_1._0024HcC(_0024a, 1, false, false))
		{
			if (_0024b != 0 && num < _0024B)
			{
				_1._0024jcC(_0024b, 1, -1, BufSrcType.SkillAttach, _0024GP, _0024hP, null, null, _1: false, null, _1: true, _0024fP);
			}
		}
		else if (_0024c != 0 && num < _0024C)
		{
			_1._0024jcC(_0024c, 1, -1, BufSrcType.SkillAttach, _0024GP, _0024hP, null, null, _1: false, null, _1: true, _0024fP);
		}
		if (_0024E != 0)
		{
			_1._0024jcC(_0024E, 1, -1, BufSrcType.SkillAttach, _0024GP, _0024hP, null, null, _1: false, null, _1: true, _0024fP);
		}
	}
}
