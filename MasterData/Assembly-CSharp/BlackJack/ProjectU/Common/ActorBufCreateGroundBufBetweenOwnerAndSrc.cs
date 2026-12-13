using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufCreateGroundBufBetweenOwnerAndSrc : ActorBufTriggerable, IActorBufWithCountLimit
{
	protected ActorBufCreateGroundBufBetweenOwnerAndSrc(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		if (m_srcActorChar != null && !m_srcActorChar._0024MFC() && !m_srcActorChar._0024ojC())
		{
			this._0024Op(_0024eM(), _0024DM(), false, false);
		}
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024lGC(this);
		}
	}

	protected override void _0024HkC()
	{
		base._0024HkC();
		if (m_srcActorChar == null)
		{
			return;
		}
		m_srcActorChar.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (m_srcActorChar == battleActorBase)
			{
				m_srcActorChar.EventOnActorRetreat -= _0024dM;
				m_owner._0024fGC(this);
			}
		};
	}

	private void _0024dM(BattleActorBase _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (m_srcActorChar == _1)
		{
			m_srcActorChar.EventOnActorRetreat -= _0024dM;
			m_owner._0024fGC(this);
		}
	}

	public override void _0024LkC()
	{
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024LGC(this);
		}
		base._0024LkC();
	}

	protected IEnumerable<Grid2D> _0024DM()
	{
		HashSet<Grid2D> hashSet = new HashSet<Grid2D>();
		Grid2D grid2D = m_owner._0024lFC();
		Grid2D grid2D2 = m_srcActorChar._0024lFC();
		int num = ((grid2D.X < grid2D2.X) ? grid2D.X : grid2D2.X);
		int num2 = ((grid2D.X >= grid2D2.X) ? grid2D.X : grid2D2.X);
		int num3 = ((grid2D.Y < grid2D2.Y) ? grid2D.Y : grid2D2.Y);
		int num4 = ((grid2D.Y >= grid2D2.Y) ? grid2D.Y : grid2D2.Y);
		for (int i = num; i <= num2; i++)
		{
			hashSet.Add(new Grid2D(i, num3));
			hashSet.Add(new Grid2D(i, num4));
		}
		for (int j = num3; j <= num4; j++)
		{
			hashSet.Add(new Grid2D(num, j));
			hashSet.Add(new Grid2D(num2, j));
		}
		return hashSet;
	}

	protected int _0024eM()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024xKC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
