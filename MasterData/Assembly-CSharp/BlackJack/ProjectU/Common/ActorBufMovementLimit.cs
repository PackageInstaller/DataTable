using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufMovementLimit : ActorBufBase, IActorBufMovementLimit
{
	public ActorBufMovementLimit(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public bool _0024cHC(BattleGrid _1)
	{
		if (!_0024CgC())
		{
			return true;
		}
		if (_0024hP() == 1)
		{
			Grid2D grid2D = m_owner._0024xbC()._0024dH();
			Grid2D grid2D2 = _1._0024dH();
			if (grid2D.m_x != grid2D2.m_x)
			{
				return grid2D.m_y == grid2D2.m_y;
			}
			return true;
		}
		return true;
	}

	private int _0024hP()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
