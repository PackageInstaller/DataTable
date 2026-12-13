using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageByTargetLocationWithSwitchAfterOtherCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufDamageByTargetLocationAfterOtherCastSkill(_1, _1, _1, _1), IActorBufWithDir, IActorBufTriggerBySkill, IActorBufWithSpecialTarget
{
	private class SpecialTriggerInfo
	{
		public readonly BattleActorBase Target;

		public readonly BattleDir Dir;

		public SpecialTriggerInfo(BattleActorBase _1, BattleDir _1)
		{
			Target = _1;
			Dir = _1;
		}
	}

	private BattleDir? _0024bi;

	private List<SpecialTriggerInfo> _0024Bi;

	private bool _0024ci;

	private readonly List<int> _0024Ci = new List<int>();

	private readonly List<int> _0024di = new List<int>();

	protected int _0024DN()
	{
		return m_confInfo.FuncParams.get_Item(22);
	}

	protected override void _0024ikC()
	{
		_0024di.Clear();
		if (_0024Bi != null)
		{
			_0024HN();
			return;
		}
		m_lookAtTargetGrid = _0024yn();
		switch (_0024DN())
		{
		case 1:
			_0024eN(BattleDir.BattleDir_Left, _1: false);
			_0024eN(BattleDir.BattleDir_Right, _1: true);
			break;
		case 2:
			_0024eN(BattleDir.BattleDir_Up, _1: false);
			_0024eN(BattleDir.BattleDir_Down, _1: true);
			break;
		default:
			_0024bi = null;
			base._0024ikC();
			break;
		}
		_0024bi = null;
	}

	private void _0024eN(BattleDir _1, bool _1)
	{
		if (_1 && !_0024IN())
		{
			_0024bi = null;
			_0024di.Add(0);
		}
		else
		{
			_0024bi = _1;
			base._0024ikC();
			_0024di.Add(_0024JkC().Count);
		}
	}

	public void _0024xkC(BattleDir _1)
	{
		_0024bi = _1;
	}

	public BattleDir? _0024IlC()
	{
		return _0024bi;
	}

	public bool _0024HlC(ActorSkillBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		List<BattleGrid> list = _1._0024aEA();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		return _0024DN() switch
		{
			1 => _0024fN(list, _1._0024ysC(), _1), 
			2 => _0024EN(_1, list), 
			_ => false, 
		};
	}

	private bool _0024EN(ActorSkillBase _1, List<BattleGrid> _1, bool _1 = false)
	{
		BattleActorChar battleActorChar = _0024JN(_1, _1, _1);
		if (battleActorChar == null)
		{
			return false;
		}
		return _0024CN(battleActorChar, battleActorChar, _1._0024ysC());
	}

	private bool _0024fN(List<BattleGrid> _1, BattleActorBase _1, ActorSkillBase _1)
	{
		if (SkillFuncTypeHelper._0024Leb(_1._0024gCA()))
		{
			List<BattleActorBase> list = _0024FN(_1);
			List<SpecialTriggerInfo> list2 = _0024gN(_1, list, _1);
			bool flag = list.Count > 1;
			return _0024hN(list2, _1, flag);
		}
		List<List<BattleGrid>> list3 = ActorBufHelper._0024Rp(_1);
		if (list3.Count != 2)
		{
			BattleGrid battleGrid = _1._0024yeA();
			BattleGrid battleGrid2 = _1._0024YeA();
			if (battleGrid == null || battleGrid2 == null)
			{
				return _0024EN(_1, _1, _1: true);
			}
			list3 = new List<List<BattleGrid>>
			{
				new List<BattleGrid> { battleGrid },
				new List<BattleGrid> { battleGrid2 }
			};
		}
		List<SpecialTriggerInfo> list4 = _0024GN(_1, list3, _1);
		return _0024hN(list4, _1);
	}

	private List<BattleActorBase> _0024FN(ActorSkillBase _1)
	{
		List<BattleActorBase> list = _1._0024XeA();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		BattleActorChar battleActorChar = _1._0024zeA();
		if (battleActorChar != null && list.Contains(battleActorChar))
		{
			list2.Add(battleActorChar);
		}
		BattleActorChar battleActorChar2 = _1._0024ZeA();
		if (battleActorChar2 != null && list.Contains(battleActorChar2) && !list2.Contains(battleActorChar2))
		{
			list2.Add(battleActorChar2);
		}
		if (list2.Count == 0 && list.Count <= 2)
		{
			foreach (BattleActorBase item in list)
			{
				if (item != null && !list2.Contains(item))
				{
					list2.Add(item);
				}
			}
		}
		return list2;
	}

	private List<SpecialTriggerInfo> _0024gN(BattleActorBase _1, List<BattleActorBase> _1, ActorSkillBase _1)
	{
		List<SpecialTriggerInfo> list = new List<SpecialTriggerInfo>();
		if (_1 == null || _1.Count <= 0)
		{
			return list;
		}
		BattleActorBase battleActorBase = _1.get_Item(0);
		if (battleActorBase == null)
		{
			return list;
		}
		bool flag = _1._0024qCA(SkillGroup.SkillGroup_Show);
		if (_1.Count == 1)
		{
			if (_0024cN(battleActorBase, flag))
			{
				list.Add(new SpecialTriggerInfo(battleActorBase, BattleDir.BattleDir_Left));
			}
			return list;
		}
		BattleActorBase battleActorBase2 = _1.get_Item(1);
		if (battleActorBase2 == null)
		{
			return list;
		}
		BattleActorBase battleActorBase3 = _1;
		if (battleActorBase3 == null)
		{
			battleActorBase3 = m_owner;
		}
		Grid2D grid2D = _0024mN(battleActorBase3);
		BattleDir battleDir = _0024lN(grid2D, _0024mN(battleActorBase), _0024mN(battleActorBase2));
		BattleDir battleDir2 = ((battleDir == BattleDir.BattleDir_Left) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
		if (battleActorBase == battleActorBase2)
		{
			list.Add(new SpecialTriggerInfo(battleActorBase, battleDir));
			list.Add(new SpecialTriggerInfo(battleActorBase2, battleDir2));
		}
		else
		{
			if (_0024cN(battleActorBase, flag))
			{
				list.Add(new SpecialTriggerInfo(battleActorBase, battleDir));
			}
			if (_0024cN(battleActorBase2, flag))
			{
				list.Add(new SpecialTriggerInfo(battleActorBase2, battleDir2));
			}
		}
		if (list.Count == 2 && list.get_Item(0).Dir == BattleDir.BattleDir_Right)
		{
			SpecialTriggerInfo value = list.get_Item(0);
			list.set_Item(0, list.get_Item(1));
			list.set_Item(1, value);
		}
		return list;
	}

	private List<SpecialTriggerInfo> _0024GN(BattleActorBase _1, List<List<BattleGrid>> _1, ActorSkillBase _1)
	{
		List<SpecialTriggerInfo> list = new List<SpecialTriggerInfo>();
		if (_1 == null || _1.Count <= 0)
		{
			return list;
		}
		BattleActorBase battleActorBase = _1;
		if (battleActorBase == null)
		{
			battleActorBase = m_owner;
		}
		Grid2D grid2D = _0024mN(battleActorBase);
		if (_1.Count == 1)
		{
			BattleActorChar battleActorChar = _0024kN(_1.get_Item(0), _1);
			if (battleActorChar != null)
			{
				list.Add(new SpecialTriggerInfo(battleActorChar, BattleDir.BattleDir_Left));
			}
			return list;
		}
		BattleGrid battleGrid = _0024LN(_1.get_Item(0), grid2D);
		BattleGrid battleGrid2 = _0024LN(_1.get_Item(1), grid2D);
		if (battleGrid == null || battleGrid2 == null)
		{
			return list;
		}
		BattleDir battleDir = _0024lN(grid2D, battleGrid._0024DH(), battleGrid2._0024DH());
		BattleActorChar battleActorChar2 = _0024kN(_1.get_Item(0), _1);
		if (battleActorChar2 != null)
		{
			list.Add(new SpecialTriggerInfo(battleActorChar2, battleDir));
		}
		BattleActorChar battleActorChar3 = _0024kN(_1.get_Item(1), _1);
		if (battleActorChar3 != null)
		{
			list.Add(new SpecialTriggerInfo(battleActorChar3, (battleDir == BattleDir.BattleDir_Left) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left));
		}
		if (list.Count == 2 && list.get_Item(0).Dir == BattleDir.BattleDir_Right)
		{
			SpecialTriggerInfo value = list.get_Item(0);
			list.set_Item(0, list.get_Item(1));
			list.set_Item(1, value);
		}
		return list;
	}

	private bool _0024hN(List<SpecialTriggerInfo> _1, BattleActorBase _1, bool _1 = false)
	{
		if (_1 == null || _1.Count == 0)
		{
			return false;
		}
		_0024Bi = _1;
		_0024ci = _1;
		_0024Ci.Clear();
		_0024GlC(_1.get_Item(0).Target, _1.get_Item(0).Target);
		try
		{
			if (!_0024tkC())
			{
				return false;
			}
			_0024jN(_1);
			return true;
		}
		finally
		{
			_0024Bi = null;
			_0024ci = false;
			_0024Ci.Clear();
			_0024bi = null;
		}
	}

	private void _0024HN()
	{
		_0024Ci.Clear();
		for (int i = 0; i < _0024Bi.Count; i++)
		{
			SpecialTriggerInfo specialTriggerInfo = _0024Bi.get_Item(i);
			_0024GlC(specialTriggerInfo.Target, specialTriggerInfo.Target);
			if (_0024iN(i) && !_0024IN())
			{
				_0024bi = null;
				_0024Ci.Add(0);
				continue;
			}
			m_lookAtTargetGrid = _0024yn();
			m_bufEffectTargetsCollector._0024RkC();
			m_bufEffectTargetsCollector._0024UlC();
			if (_0024JkC().Count <= 0)
			{
				_0024Ci.Add(0);
				continue;
			}
			_0024bi = specialTriggerInfo.Dir;
			base._0024ikC();
			_0024Ci.Add(_0024JkC().Count);
		}
		_0024bi = null;
	}

	private bool _0024iN(int _1)
	{
		if (_1 <= 0)
		{
			return _0024ci;
		}
		return true;
	}

	private bool _0024IN()
	{
		if (m_triggerTarget != null && !m_triggerTarget._0024MFC())
		{
			return !m_triggerTarget._0024ojC();
		}
		return false;
	}

	private void _0024jN(BattleActorBase _1)
	{
		for (int i = 0; i < _0024Bi.Count; i++)
		{
			int num = ((i < _0024Ci.Count) ? _0024Ci.get_Item(i) : 0);
			if (num > 0)
			{
				_0024ilC(_0024Bi.get_Item(i).Target, _1, num);
			}
		}
	}

	protected override void _0024ilC(BattleActorBase _1, BattleActorBase _1, int _1)
	{
		if (_0024di.Count <= 0)
		{
			base._0024ilC(_1, _1, _1);
			return;
		}
		foreach (int item in _0024di)
		{
			if (item > 0)
			{
				base._0024ilC(_1, _1, item);
			}
		}
	}

	private BattleActorChar _0024JN(List<BattleGrid> _1, ActorSkillBase _1, bool _1 = false)
	{
		if (_1)
		{
			BattleActorChar battleActorChar = _1._0024LeA();
			if (battleActorChar != null && !battleActorChar._0024MFC() && !battleActorChar._0024ojC())
			{
				return battleActorChar;
			}
		}
		BattleActorChar battleActorChar2 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		HashSet<BattleActorChar> hashSet = new HashSet<BattleActorChar>();
		Grid2D grid2D = _0024mN(m_owner);
		List<BattleActorBase> list = _1._0024XeA();
		foreach (BattleGrid item in _1)
		{
			if (item == null)
			{
				continue;
			}
			BattleActorChar battleActorChar3 = item._0024JH();
			if (battleActorChar3 == null || hashSet.Contains(battleActorChar3) || !list.Contains(battleActorChar3))
			{
				continue;
			}
			hashSet.Add(battleActorChar3);
			if (_0024cN(battleActorChar3, _1._0024qCA(SkillGroup.SkillGroup_Show)))
			{
				int num3 = Grid2D._0024afb(battleActorChar3._0024lFC(), grid2D);
				int num4 = battleActorChar3._0024AFC();
				if (battleActorChar2 == null || num3 < num || (num3 == num && num4 < num2))
				{
					battleActorChar2 = battleActorChar3;
					num = num3;
					num2 = num4;
				}
			}
		}
		return battleActorChar2;
	}

	private BattleActorChar _0024kN(List<BattleGrid> _1, ActorSkillBase _1)
	{
		BattleActorChar battleActorChar = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		Grid2D grid2D = _0024mN(m_owner);
		List<BattleActorBase> list = _1._0024XeA();
		bool flag = _1._0024qCA(SkillGroup.SkillGroup_Show);
		foreach (BattleActorBase item in list)
		{
			if (!(item is BattleActorChar battleActorChar2) || !_0024cN(battleActorChar2, flag))
			{
				continue;
			}
			Grid2D grid2D2 = _0024mN(battleActorChar2);
			if (_0024KN(_1, grid2D2))
			{
				int num3 = Grid2D._0024afb(grid2D2, grid2D);
				int num4 = battleActorChar2._0024AFC();
				if (battleActorChar == null || num3 < num || (num3 == num && num4 < num2))
				{
					battleActorChar = battleActorChar2;
					num = num3;
					num2 = num4;
				}
			}
		}
		return battleActorChar;
	}

	private bool _0024KN(List<BattleGrid> _1, Grid2D _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (BattleGrid item in _1)
		{
			if (item != null && Grid2D._0024bfb(item._0024DH(), _1))
			{
				return true;
			}
		}
		return false;
	}

	private BattleDir _0024lN(Grid2D _1, Grid2D _1, Grid2D _1)
	{
		int num = _1.X + _1.X - 2 * _1.X;
		int num2 = _1.Y + _1.Y - 2 * _1.Y;
		int num3 = _1.X - _1.X;
		int num4 = _1.Y - _1.Y;
		int num5 = num * num4 - num2 * num3;
		if (num5 > 0)
		{
			return BattleDir.BattleDir_Left;
		}
		if (num5 < 0)
		{
			return BattleDir.BattleDir_Right;
		}
		if (_1._0024yEb() > _1._0024yEb())
		{
			return BattleDir.BattleDir_Right;
		}
		return BattleDir.BattleDir_Left;
	}

	private BattleGrid _0024LN(List<BattleGrid> _1, Grid2D _1)
	{
		BattleGrid battleGrid = null;
		int num = int.MaxValue;
		foreach (BattleGrid item in _1)
		{
			if (item != null)
			{
				int num2 = Grid2D._0024afb(item._0024DH(), _1);
				if (battleGrid == null || num2 < num)
				{
					battleGrid = item;
					num = num2;
				}
			}
		}
		return battleGrid;
	}

	private Grid2D _0024mN(BattleActorBase _1)
	{
		if (_1 == null)
		{
			return m_owner._0024lFC();
		}
		return _0024El()._0024ZEd(_1)?._0024DH() ?? _1._0024lFC();
	}

	public BattleActorChar _0024jlC()
	{
		return m_triggerTarget;
	}
}
