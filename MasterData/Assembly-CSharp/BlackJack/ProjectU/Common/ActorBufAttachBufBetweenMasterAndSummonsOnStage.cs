using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAttachBufBetweenMasterAndSummonsOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufAttachBuf2Targets(p1, p2, p3, p4)
{
	private sealed class ActorBufEffectTargetsCollectorBetweenMasterAndSummons : ActorBufEffectTargetsCollector
	{
		private readonly ActorBufAttachBufBetweenMasterAndSummonsOnStage _0024eH;

		public ActorBufEffectTargetsCollectorBetweenMasterAndSummons(ActorBufAttachBufBetweenMasterAndSummonsOnStage p1)
			: base(p1, p1._0024jk(), p1._0024Jk())
		{
			_0024eH = p1;
		}

		public override void _0024plC()
		{
			_0024eH._0024Gk();
			List<BattleActorBase> list = new List<BattleActorBase>();
			HashSet<BattleActorBase> hashSet = new HashSet<BattleActorBase>();
			foreach (Grid2D item in _0024eH._0024dH)
			{
				BattleGrid battleGrid = _0024eH._0024El()._0024vFd(item);
				if (battleGrid != null)
				{
					BattleActorChar battleActorChar = battleGrid._0024JH();
					if (battleActorChar != null && hashSet.Add(battleActorChar))
					{
						list.Add(battleActorChar);
					}
				}
			}
			_0024zo(list);
		}
	}

	private readonly List<Grid2D> _0024cH = new List<Grid2D>();

	private readonly HashSet<Grid2D> _0024CH = new HashSet<Grid2D>();

	private readonly List<Grid2D> _0024dH = new List<Grid2D>();

	private readonly HashSet<Grid2D> _0024DH = new HashSet<Grid2D>();

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBetweenMasterAndSummons(this);
	}

	protected override bool _0024GlC()
	{
		return _0024cH.Count > 0;
	}

	protected override void _0024FlC()
	{
		this._0024Op(_0024kk(), _0024cH, p4: false, p5: false);
		base._0024FlC();
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024LlC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private void _0024Gk()
	{
		_0024cH.Clear();
		_0024CH.Clear();
		_0024dH.Clear();
		_0024DH.Clear();
		BattleActorChar battleActorChar = m_owner.Master;
		if (battleActorChar == null && m_owner.MasterID > 0)
		{
			battleActorChar = _0024El()._0024Ved(m_owner.MasterID) as BattleActorChar;
		}
		_0024hk(battleActorChar);
		foreach (BattleActorChar item in _0024El()._0024QVC())
		{
			if (item != null && item.MasterID == m_owner._0024wgC())
			{
				_0024hk(item);
			}
		}
	}

	private void _0024hk(BattleActorChar p1)
	{
		if (p1 == null || p1._0024iGC() || p1._0024kkC() || !_0024Hk(p1))
		{
			return;
		}
		Grid2D grid2D = m_owner._0024GGC();
		Grid2D grid2D2 = p1._0024GGC();
		int num = ((grid2D.X < grid2D2.X) ? grid2D.X : grid2D2.X);
		int num2 = ((grid2D.X >= grid2D2.X) ? grid2D.X : grid2D2.X);
		int num3 = ((grid2D.Y < grid2D2.Y) ? grid2D.Y : grid2D2.Y);
		int num4 = ((grid2D.Y >= grid2D2.Y) ? grid2D.Y : grid2D2.Y);
		for (int i = num; i <= num2; i++)
		{
			_0024ik(new Grid2D(i, num3));
			_0024ik(new Grid2D(i, num4));
		}
		for (int j = num3; j <= num4; j++)
		{
			_0024ik(new Grid2D(num, j));
			_0024ik(new Grid2D(num2, j));
		}
		for (int k = num + 1; k < num2; k++)
		{
			for (int l = num3 + 1; l < num4; l++)
			{
				_0024Ik(new Grid2D(k, l));
			}
		}
	}

	private bool _0024Hk(BattleActorChar p1)
	{
		return p1._0024ihC(_0024wK())?._0024WlC() ?? false;
	}

	private void _0024ik(Grid2D p1)
	{
		if (_0024CH.Add(p1))
		{
			_0024cH.Add(p1);
		}
		_0024Ik(p1);
	}

	private void _0024Ik(Grid2D p1)
	{
		if (_0024DH.Add(p1))
		{
			_0024dH.Add(p1);
		}
	}

	private int _0024jk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Jk()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024kk()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
