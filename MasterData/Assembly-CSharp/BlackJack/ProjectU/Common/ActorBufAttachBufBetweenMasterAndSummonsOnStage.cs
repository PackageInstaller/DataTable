using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAttachBufBetweenMasterAndSummonsOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufAttachBuf2Targets(_1, _1, _1, _1)
{
	private sealed class ActorBufEffectTargetsCollectorBetweenMasterAndSummons : ActorBufEffectTargetsCollector
	{
		private readonly ActorBufAttachBufBetweenMasterAndSummonsOnStage _0024DH;

		public ActorBufEffectTargetsCollectorBetweenMasterAndSummons(ActorBufAttachBufBetweenMasterAndSummonsOnStage _1)
			: base(_1, _1._0024jk(), _1._0024Jk())
		{
			_0024DH = _1;
		}

		public override void _0024RkC()
		{
			_0024DH._0024Gk();
			List<BattleActorBase> list = new List<BattleActorBase>();
			HashSet<BattleActorBase> hashSet = new HashSet<BattleActorBase>();
			foreach (Grid2D item in _0024DH._0024CH)
			{
				BattleGrid battleGrid = _0024DH._0024El()._0024tEd(item);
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

	private readonly List<Grid2D> _0024BH = new List<Grid2D>();

	private readonly HashSet<Grid2D> _0024cH = new HashSet<Grid2D>();

	private readonly List<Grid2D> _0024CH = new List<Grid2D>();

	private readonly HashSet<Grid2D> _0024dH = new HashSet<Grid2D>();

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBetweenMasterAndSummons(this);
	}

	protected override bool _0024jkC()
	{
		return _0024BH.Count > 0;
	}

	protected override void _0024ikC()
	{
		this._0024Op(_0024kk(), _0024BH, false, false);
		base._0024ikC();
	}

	protected override int _0024NkC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024okC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private void _0024Gk()
	{
		_0024BH.Clear();
		_0024cH.Clear();
		_0024CH.Clear();
		_0024dH.Clear();
		BattleActorChar battleActorChar = m_owner.Master;
		if (battleActorChar == null && m_owner.MasterID > 0)
		{
			battleActorChar = _0024El()._0024Tdd(m_owner.MasterID) as BattleActorChar;
		}
		_0024hk(battleActorChar);
		foreach (BattleActorChar item in _0024El()._0024qUC())
		{
			if (item != null && item.MasterID == m_owner._0024AFC())
			{
				_0024hk(item);
			}
		}
	}

	private void _0024hk(BattleActorChar _1)
	{
		if (_1 == null || _1._0024MFC() || _1._0024ojC() || !_0024Hk(_1))
		{
			return;
		}
		Grid2D grid2D = m_owner._0024lFC();
		Grid2D grid2D2 = _1._0024lFC();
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

	private bool _0024Hk(BattleActorChar _1)
	{
		return _1._0024mgC(_0024wK())?._0024zkC() ?? false;
	}

	private void _0024ik(Grid2D _1)
	{
		if (_0024cH.Add(_1))
		{
			_0024BH.Add(_1);
		}
		_0024Ik(_1);
	}

	private void _0024Ik(Grid2D _1)
	{
		if (_0024dH.Add(_1))
		{
			_0024CH.Add(_1);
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
