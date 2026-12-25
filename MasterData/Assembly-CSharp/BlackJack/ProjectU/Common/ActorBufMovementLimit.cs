using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufMovementLimit : ActorBufBase, IActorBufMovementLimit
{
	public ActorBufMovementLimit(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024wMC(BattleGrid p1)
	{
		if (!_0024WlC())
		{
			return true;
		}
		if (_0024hP() == 1)
		{
			Grid2D grid2D = m_owner._0024OGC()._0024DH();
			Grid2D grid2D2 = p1._0024DH();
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
