using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufCooperateBase : ActorBufTriggerable, IBattleMapChangeObserver
{
	private IList<BattleGrid> _0024UH;

	private Grid2D? _0024vH;

	private int? _0024VH;

	private readonly int _0024wH;

	protected ActorBufCooperateBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024wH = m_confInfo.FuncParams.get_Item(0);
	}

	public virtual bool _0024SLC()
	{
		BattleActorChar battleActorChar = _0024tLC();
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar._0024iGC() || battleActorChar._0024di() || battleActorChar._0024kkC())
		{
			return false;
		}
		if (!battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_MoveDisable) && !battleActorChar._0024XhC(p1: false))
		{
			return _0024QNC();
		}
		return false;
	}

	protected virtual BattleActorChar _0024tLC()
	{
		return m_owner;
	}

	protected virtual int _0024TLC()
	{
		return _0024wH;
	}

	protected virtual bool _0024uLC(int p1)
	{
		return true;
	}

	public bool _0024Xm(BattleGrid p1)
	{
		int num = _0024TLC();
		if (!_0024uLC(num))
		{
			return false;
		}
		BattleGrid battleGrid = p1;
		if (p1._0024kH())
		{
			battleGrid = p1._0024KH();
		}
		BattleGrid battleGrid2 = m_owner._0024oGC();
		int num2 = Grid2D._0024gFb(battleGrid2._0024DH(), battleGrid._0024DH());
		if (battleGrid._0024NH())
		{
			if (battleGrid._0024DH().m_x == battleGrid2._0024DH().m_x || battleGrid._0024DH().m_y == battleGrid2._0024DH().m_y)
			{
				return num2 <= num + 1;
			}
			return num2 <= num + 2;
		}
		return num2 <= num;
	}

	public IEnumerable<BattleGrid> _0024ym()
	{
		int num = _0024TLC();
		if (_0024vH.HasValue && Grid2D._0024hFb(_0024vH.Value, m_owner._0024GGC()) && _0024VH == num)
		{
			return _0024UH;
		}
		_0024vH = m_owner._0024GGC();
		_0024VH = num;
		if (_0024UH == null)
		{
			_0024UH = new List<BattleGrid>();
		}
		else
		{
			_0024UH.Clear();
		}
		if (!_0024uLC(num))
		{
			return _0024UH;
		}
		int x = m_owner._0024oGC()._0024DH().m_x;
		int y = m_owner._0024oGC()._0024DH().m_y;
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				if (Math.Abs(i) + Math.Abs(j) <= num && (i != 0 || j != 0))
				{
					BattleGrid battleGrid = _0024El()._0024eaC(x + i, y + j);
					if (battleGrid != null)
					{
						_0024UH.Add(battleGrid);
					}
				}
			}
		}
		return _0024UH;
	}

	protected override void _0024flC()
	{
		base._0024flC();
		_0024El()._0024wFd(this);
	}

	public override void _0024jlC()
	{
		base._0024jlC();
		_0024El()._0024WFd(this);
	}

	public void _0024YfC(int p1)
	{
		if (m_owner._0024iGC())
		{
			_0024El()._0024WFd(this);
		}
		else
		{
			_0024vH = null;
		}
	}
}
