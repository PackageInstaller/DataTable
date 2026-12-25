using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageByTargetLocationWithSwitchAfterOtherCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufDamageByTargetLocationAfterOtherCastSkill(p1, p2, p3, p4), IActorBufWithDir, IActorBufTriggerBySkill, IActorBufWithSpecialTarget
{
	private class SpecialTriggerInfo
	{
		public readonly BattleActorBase Target;

		public readonly BattleDir Dir;

		public SpecialTriggerInfo(BattleActorBase p1, BattleDir p2)
		{
			Target = p1;
			Dir = p2;
		}
	}

	private BattleDir? _0024Bi;

	private List<SpecialTriggerInfo> _0024ci;

	private bool _0024Ci;

	private readonly List<int> _0024di = new List<int>();

	private readonly List<int> _0024Di = new List<int>();

	protected int _0024DN()
	{
		return m_confInfo.FuncParams.get_Item(22);
	}

	protected override void _0024FlC()
	{
		_0024Di.Clear();
		if (_0024ci != null)
		{
			_0024HN();
			return;
		}
		m_lookAtTargetGrid = _0024yn();
		switch (_0024DN())
		{
		case 1:
			_0024eN(BattleDir.BattleDir_Left, p2: false);
			_0024eN(BattleDir.BattleDir_Right, p2: true);
			break;
		case 2:
			_0024eN(BattleDir.BattleDir_Up, p2: false);
			_0024eN(BattleDir.BattleDir_Down, p2: true);
			break;
		default:
			_0024Bi = null;
			base._0024FlC();
			break;
		}
		_0024Bi = null;
	}

	private void _0024eN(BattleDir p1, bool p2)
	{
		if (p2 && !_0024IN())
		{
			_0024Bi = null;
			_0024Di.Add(0);
		}
		else
		{
			_0024Bi = p1;
			base._0024FlC();
			_0024Di.Add(_0024hlC().Count);
		}
	}

	public void _0024UlC(BattleDir p1)
	{
		_0024Bi = p1;
	}

	public BattleDir? _0024gmC()
	{
		return _0024Bi;
	}

	public bool _0024fmC(ActorSkillBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		List<BattleGrid> list = p1._0024EEA();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		return _0024DN() switch
		{
			1 => _0024fN(list, p1._0024WtC(), p1), 
			2 => _0024EN(p1, list), 
			_ => false, 
		};
	}

	private bool _0024EN(ActorSkillBase p1, List<BattleGrid> p2, bool p3 = false)
	{
		BattleActorChar battleActorChar = _0024JN(p2, p1, p3);
		if (battleActorChar == null)
		{
			return false;
		}
		return _0024CN(battleActorChar, battleActorChar, p1._0024WtC());
	}

	private bool _0024fN(List<BattleGrid> p1, BattleActorBase p2, ActorSkillBase p3)
	{
		if (SkillFuncTypeHelper._0024rEb(p3._0024lCA()))
		{
			List<BattleActorBase> list = _0024FN(p3);
			List<SpecialTriggerInfo> p4 = _0024gN(p2, list, p3);
			bool p5 = list.Count > 1;
			return _0024hN(p4, p2, p5);
		}
		List<List<BattleGrid>> list2 = ActorBufHelper._0024Rp(p1);
		if (list2.Count != 2)
		{
			BattleGrid battleGrid = p3._0024CEA();
			BattleGrid battleGrid2 = p3._0024dEA();
			if (battleGrid == null || battleGrid2 == null)
			{
				return _0024EN(p3, p1, p3: true);
			}
			list2 = new List<List<BattleGrid>>
			{
				new List<BattleGrid> { battleGrid },
				new List<BattleGrid> { battleGrid2 }
			};
		}
		List<SpecialTriggerInfo> p6 = _0024GN(p2, list2, p3);
		return _0024hN(p6, p2);
	}

	private List<BattleActorBase> _0024FN(ActorSkillBase p1)
	{
		List<BattleActorBase> list = p1._0024cEA();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		BattleActorChar battleActorChar = p1._0024DEA();
		if (battleActorChar != null && list.Contains(battleActorChar))
		{
			list2.Add(battleActorChar);
		}
		BattleActorChar battleActorChar2 = p1._0024eEA();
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

	private List<SpecialTriggerInfo> _0024gN(BattleActorBase p1, List<BattleActorBase> p2, ActorSkillBase p3)
	{
		List<SpecialTriggerInfo> list = new List<SpecialTriggerInfo>();
		if (p2 == null || p2.Count <= 0)
		{
			return list;
		}
		BattleActorBase battleActorBase = p2.get_Item(0);
		if (battleActorBase == null)
		{
			return list;
		}
		bool p4 = p3._0024vCA(SkillGroup.SkillGroup_Show);
		if (p2.Count == 1)
		{
			if (_0024cN(battleActorBase, p4))
			{
				list.Add(new SpecialTriggerInfo(battleActorBase, BattleDir.BattleDir_Left));
			}
			return list;
		}
		BattleActorBase battleActorBase2 = p2.get_Item(1);
		if (battleActorBase2 == null)
		{
			return list;
		}
		BattleActorBase battleActorBase3 = p1;
		if (battleActorBase3 == null)
		{
			battleActorBase3 = m_owner;
		}
		Grid2D p5 = _0024mN(battleActorBase3);
		BattleDir battleDir = _0024lN(p5, _0024mN(battleActorBase), _0024mN(battleActorBase2));
		BattleDir p6 = ((battleDir == BattleDir.BattleDir_Left) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
		if (battleActorBase == battleActorBase2)
		{
			list.Add(new SpecialTriggerInfo(battleActorBase, battleDir));
			list.Add(new SpecialTriggerInfo(battleActorBase2, p6));
		}
		else
		{
			if (_0024cN(battleActorBase, p4))
			{
				list.Add(new SpecialTriggerInfo(battleActorBase, battleDir));
			}
			if (_0024cN(battleActorBase2, p4))
			{
				list.Add(new SpecialTriggerInfo(battleActorBase2, p6));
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

	private List<SpecialTriggerInfo> _0024GN(BattleActorBase p1, List<List<BattleGrid>> p2, ActorSkillBase p3)
	{
		List<SpecialTriggerInfo> list = new List<SpecialTriggerInfo>();
		if (p2 == null || p2.Count <= 0)
		{
			return list;
		}
		BattleActorBase battleActorBase = p1;
		if (battleActorBase == null)
		{
			battleActorBase = m_owner;
		}
		Grid2D grid2D = _0024mN(battleActorBase);
		if (p2.Count == 1)
		{
			BattleActorChar battleActorChar = _0024kN(p2.get_Item(0), p3);
			if (battleActorChar != null)
			{
				list.Add(new SpecialTriggerInfo(battleActorChar, BattleDir.BattleDir_Left));
			}
			return list;
		}
		BattleGrid battleGrid = _0024LN(p2.get_Item(0), grid2D);
		BattleGrid battleGrid2 = _0024LN(p2.get_Item(1), grid2D);
		if (battleGrid == null || battleGrid2 == null)
		{
			return list;
		}
		BattleDir battleDir = _0024lN(grid2D, battleGrid._0024DH(), battleGrid2._0024DH());
		BattleActorChar battleActorChar2 = _0024kN(p2.get_Item(0), p3);
		if (battleActorChar2 != null)
		{
			list.Add(new SpecialTriggerInfo(battleActorChar2, battleDir));
		}
		BattleActorChar battleActorChar3 = _0024kN(p2.get_Item(1), p3);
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

	private bool _0024hN(List<SpecialTriggerInfo> p1, BattleActorBase p2, bool p3 = false)
	{
		if (p1 == null || p1.Count == 0)
		{
			return false;
		}
		_0024ci = p1;
		_0024Ci = p3;
		_0024di.Clear();
		_0024emC(p1.get_Item(0).Target, p1.get_Item(0).Target);
		try
		{
			if (!_0024QlC())
			{
				return false;
			}
			_0024jN(p2);
			return true;
		}
		finally
		{
			_0024ci = null;
			_0024Ci = false;
			_0024di.Clear();
			_0024Bi = null;
		}
	}

	private void _0024HN()
	{
		_0024di.Clear();
		for (int i = 0; i < _0024ci.Count; i++)
		{
			SpecialTriggerInfo specialTriggerInfo = _0024ci.get_Item(i);
			_0024emC(specialTriggerInfo.Target, specialTriggerInfo.Target);
			if (_0024iN(i) && !_0024IN())
			{
				_0024Bi = null;
				_0024di.Add(0);
				continue;
			}
			m_lookAtTargetGrid = _0024yn();
			m_bufEffectTargetsCollector._0024plC();
			m_bufEffectTargetsCollector._0024smC();
			if (_0024hlC().Count <= 0)
			{
				_0024di.Add(0);
				continue;
			}
			_0024Bi = specialTriggerInfo.Dir;
			base._0024FlC();
			_0024di.Add(_0024hlC().Count);
		}
		_0024Bi = null;
	}

	private bool _0024iN(int p1)
	{
		if (p1 <= 0)
		{
			return _0024Ci;
		}
		return true;
	}

	private bool _0024IN()
	{
		if (m_triggerTarget != null && !m_triggerTarget._0024iGC())
		{
			return !m_triggerTarget._0024kkC();
		}
		return false;
	}

	private void _0024jN(BattleActorBase p1)
	{
		for (int i = 0; i < _0024ci.Count; i++)
		{
			int num = ((i < _0024di.Count) ? _0024di.get_Item(i) : 0);
			if (num > 0)
			{
				_0024FmC(_0024ci.get_Item(i).Target, p1, num);
			}
		}
	}

	protected override void _0024FmC(BattleActorBase p1, BattleActorBase p2, int p3)
	{
		if (_0024Di.Count <= 0)
		{
			base._0024FmC(p1, p2, p3);
			return;
		}
		foreach (int item in _0024Di)
		{
			if (item > 0)
			{
				base._0024FmC(p1, p2, item);
			}
		}
	}

	private BattleActorChar _0024JN(List<BattleGrid> p1, ActorSkillBase p2, bool p3 = false)
	{
		if (p3)
		{
			BattleActorChar battleActorChar = p2._0024qeA();
			if (battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC())
			{
				return battleActorChar;
			}
		}
		BattleActorChar battleActorChar2 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		HashSet<BattleActorChar> hashSet = new HashSet<BattleActorChar>();
		Grid2D p4 = _0024mN(m_owner);
		List<BattleActorBase> list = p2._0024cEA();
		foreach (BattleGrid item in p1)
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
			if (_0024cN(battleActorChar3, p2._0024vCA(SkillGroup.SkillGroup_Show)))
			{
				int num3 = Grid2D._0024gFb(battleActorChar3._0024GGC(), p4);
				int num4 = battleActorChar3._0024wgC();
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

	private BattleActorChar _0024kN(List<BattleGrid> p1, ActorSkillBase p2)
	{
		BattleActorChar battleActorChar = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		Grid2D p3 = _0024mN(m_owner);
		List<BattleActorBase> list = p2._0024cEA();
		bool p4 = p2._0024vCA(SkillGroup.SkillGroup_Show);
		foreach (BattleActorBase item in list)
		{
			if (!(item is BattleActorChar battleActorChar2) || !_0024cN(battleActorChar2, p4))
			{
				continue;
			}
			Grid2D grid2D = _0024mN(battleActorChar2);
			if (_0024KN(p1, grid2D))
			{
				int num3 = Grid2D._0024gFb(grid2D, p3);
				int num4 = battleActorChar2._0024wgC();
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

	private bool _0024KN(List<BattleGrid> p1, Grid2D p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (BattleGrid item in p1)
		{
			if (item != null && Grid2D._0024hFb(item._0024DH(), p2))
			{
				return true;
			}
		}
		return false;
	}

	private BattleDir _0024lN(Grid2D p1, Grid2D p2, Grid2D p3)
	{
		int num = p2.X + p3.X - 2 * p1.X;
		int num2 = p2.Y + p3.Y - 2 * p1.Y;
		int num3 = p2.X - p1.X;
		int num4 = p2.Y - p1.Y;
		int num5 = num * num4 - num2 * num3;
		if (num5 > 0)
		{
			return BattleDir.BattleDir_Left;
		}
		if (num5 < 0)
		{
			return BattleDir.BattleDir_Right;
		}
		if (p2._0024eFb() > p3._0024eFb())
		{
			return BattleDir.BattleDir_Right;
		}
		return BattleDir.BattleDir_Left;
	}

	private BattleGrid _0024LN(List<BattleGrid> p1, Grid2D p2)
	{
		BattleGrid battleGrid = null;
		int num = int.MaxValue;
		foreach (BattleGrid item in p1)
		{
			if (item != null)
			{
				int num2 = Grid2D._0024gFb(item._0024DH(), p2);
				if (battleGrid == null || num2 < num)
				{
					battleGrid = item;
					num = num2;
				}
			}
		}
		return battleGrid;
	}

	private Grid2D _0024mN(BattleActorBase p1)
	{
		if (p1 == null)
		{
			return m_owner._0024GGC();
		}
		return _0024El()._0024Bgd(p1)?._0024DH() ?? p1._0024GGC();
	}

	public BattleActorChar _0024GmC()
	{
		return m_triggerTarget;
	}
}
