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

	public virtual bool _0024vKC()
	{
		BattleActorChar battleActorChar = _0024VKC();
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar._0024MFC() || battleActorChar._0024di() || battleActorChar._0024ojC())
		{
			return false;
		}
		if (!battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_MoveDisable) && !battleActorChar._0024BGC(false, true))
		{
			return _0024sMC();
		}
		return false;
	}

	protected virtual BattleActorChar _0024VKC()
	{
		return m_owner;
	}

	protected virtual int _0024wKC()
	{
		return _0024VH;
	}

	protected virtual bool _0024WKC(int _1)
	{
		return true;
	}

	public bool _0024Xm(BattleGrid _1)
	{
		int num = _0024wKC();
		if (!_0024WKC(num))
		{
			return false;
		}
		BattleGrid battleGrid = _1;
		if (_1._0024kH())
		{
			battleGrid = _1._0024KH();
		}
		BattleGrid battleGrid2 = m_owner._0024SFC();
		int num2 = Grid2D._0024afb(battleGrid2._0024DH(), battleGrid._0024DH());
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
		int num = _0024wKC();
		if (_0024UH.HasValue && Grid2D._0024bfb(_0024UH.Value, m_owner._0024lFC()) && _0024vH == num)
		{
			return _0024uH;
		}
		_0024UH = m_owner._0024lFC();
		_0024vH = num;
		if (_0024uH == null)
		{
			_0024uH = new List<BattleGrid>();
		}
		else
		{
			_0024uH.Clear();
		}
		if (!_0024WKC(num))
		{
			return _0024uH;
		}
		int x = m_owner._0024SFC()._0024DH().m_x;
		int y = m_owner._0024SFC()._0024DH().m_y;
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				if (Math.Abs(i) + Math.Abs(j) <= num && (i != 0 || j != 0))
				{
					BattleGrid battleGrid = _0024El()._0024jzc(x + i, y + j);
					if (battleGrid != null)
					{
						_0024uH.Add(battleGrid);
					}
				}
			}
		}
		return _0024uH;
	}

	protected override void _0024HkC()
	{
		base._0024HkC();
		_0024El()._0024uEd(this);
	}

	public override void _0024LkC()
	{
		base._0024LkC();
		_0024El()._0024UEd(this);
	}

	public void _0024dEC(int _1)
	{
		if (m_owner._0024MFC())
		{
			_0024El()._0024UEd(this);
		}
		else
		{
			_0024UH = null;
		}
	}
}
