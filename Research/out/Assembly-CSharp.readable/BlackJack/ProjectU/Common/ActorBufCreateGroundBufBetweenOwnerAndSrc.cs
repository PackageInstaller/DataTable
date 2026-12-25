using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufCreateGroundBufBetweenOwnerAndSrc : ActorBufTriggerable, IActorBufWithCountLimit
{
	protected ActorBufCreateGroundBufBetweenOwnerAndSrc(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		if (m_srcActorChar != null && !m_srcActorChar._0024iGC() && !m_srcActorChar._0024kkC())
		{
			this._0024Op(_0024eM(), _0024DM(), p4: false, p5: false);
		}
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024hHC(this);
		}
	}

	protected override void _0024flC()
	{
		base._0024flC();
		if (m_srcActorChar == null)
		{
			return;
		}
		m_srcActorChar.EventOnActorRetreat += (BattleActorBase p1) =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (m_srcActorChar == p1)
			{
				m_srcActorChar.EventOnActorRetreat -= _0024dM;
				m_owner._0024bHC(this);
			}
		};
	}

	private void _0024dM(BattleActorBase p1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (m_srcActorChar == p1)
		{
			m_srcActorChar.EventOnActorRetreat -= _0024dM;
			m_owner._0024bHC(this);
		}
	}

	public override void _0024jlC()
	{
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024HHC(this);
		}
		base._0024jlC();
	}

	protected IEnumerable<Grid2D> _0024DM()
	{
		HashSet<Grid2D> hashSet = new HashSet<Grid2D>();
		Grid2D grid2D = m_owner._0024GGC();
		Grid2D grid2D2 = m_srcActorChar._0024GGC();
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

	public int _0024ULC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
