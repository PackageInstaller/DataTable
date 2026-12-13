using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufCooperateBase : ActorBufTriggerable, IBattleMapChangeObserver
{
	private IList<BattleGrid> _0024uH;

	private Grid2D? _0024UH;

	private int? _0024vH;

	private readonly int _0024VH;

	protected ActorBufCooperateBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024VH = m_confInfo.FuncParams.get_Item(0);
	}

	public virtual bool _0024YgC()
	{
		BattleActorChar battleActorChar = _0024zgC();
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar._0024QbC() || battleActorChar._0024Ci() || battleActorChar._0024sEC())
		{
			return false;
		}
		if (!battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_MoveDisable) && !battleActorChar._0024gcC(false, true))
		{
			return _0024ViC();
		}
		return false;
	}

	protected virtual BattleActorChar _0024zgC()
	{
		return m_owner;
	}

	protected virtual int _0024ZgC()
	{
		return _0024VH;
	}

	protected virtual bool _0024aGC(int _1)
	{
		return true;
	}

	public bool _0024Xm(BattleGrid _1)
	{
		int num = _0024ZgC();
		if (!_0024aGC(num))
		{
			return false;
		}
		BattleGrid battleGrid = _1;
		if (_1._0024JH())
		{
			battleGrid = _1._0024kH();
		}
		BattleGrid battleGrid2 = m_owner._0024WbC();
		int num2 = Grid2D._0024YEb(battleGrid2._0024dH(), battleGrid._0024dH());
		if (battleGrid._0024nH())
		{
			if (battleGrid._0024dH().m_x == battleGrid2._0024dH().m_x || battleGrid._0024dH().m_y == battleGrid2._0024dH().m_y)
			{
				return num2 <= num + 1;
			}
			return num2 <= num + 2;
		}
		return num2 <= num;
	}

	public IEnumerable<BattleGrid> _0024ym()
	{
		int num = _0024ZgC();
		if (_0024UH.HasValue && Grid2D._0024ZEb(_0024UH.Value, m_owner._0024pbC()) && _0024vH == num)
		{
			return _0024uH;
		}
		_0024UH = m_owner._0024pbC();
		_0024vH = num;
		if (_0024uH == null)
		{
			_0024uH = new List<BattleGrid>();
		}
		else
		{
			_0024uH.Clear();
		}
		if (!_0024aGC(num))
		{
			return _0024uH;
		}
		int x = m_owner._0024WbC()._0024dH().m_x;
		int y = m_owner._0024WbC()._0024dH().m_y;
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				if (Math.Abs(i) + Math.Abs(j) <= num && (i != 0 || j != 0))
				{
					BattleGrid battleGrid = _0024El()._0024nUc(x + i, y + j);
					if (battleGrid != null)
					{
						_0024uH.Add(battleGrid);
					}
				}
			}
		}
		return _0024uH;
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
		_0024El()._0024sad(this);
	}

	public override void _0024pFC()
	{
		base._0024pFC();
		_0024El()._0024Sad(this);
	}

	public void _0024HaC(int _1)
	{
		if (m_owner._0024QbC())
		{
			_0024El()._0024Sad(this);
		}
		else
		{
			_0024UH = null;
		}
	}
}
