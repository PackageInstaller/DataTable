using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufCreateGroundBufBetweenOwnerAndSrc : ActorBufTriggerable, IActorBufWithCountLimit
{
	protected ActorBufCreateGroundBufBetweenOwnerAndSrc(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		if (m_srcActorChar != null && !m_srcActorChar._0024QbC() && !m_srcActorChar._0024sEC())
		{
			this._0024Op(_0024eM(), _0024DM(), false, false);
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024PcC(this);
		}
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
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
				m_owner._0024JcC(this);
			}
		};
	}

	private void _0024dM(BattleActorBase _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (m_srcActorChar == _1)
		{
			m_srcActorChar.EventOnActorRetreat -= _0024dM;
			m_owner._0024JcC(this);
		}
	}

	public override void _0024pFC()
	{
		if (m_srcActorChar != null)
		{
			m_srcActorChar._0024qcC(this);
		}
		base._0024pFC();
	}

	protected IEnumerable<Grid2D> _0024DM()
	{
		HashSet<Grid2D> hashSet = new HashSet<Grid2D>();
		Grid2D grid2D = m_owner._0024pbC();
		Grid2D grid2D2 = m_srcActorChar._0024pbC();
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

	public int _0024AGC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
