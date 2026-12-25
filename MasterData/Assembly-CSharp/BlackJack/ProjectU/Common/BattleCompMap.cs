using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public class BattleCompMap(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompMap, IBattleCompBase
{
	private class GridListInfo
	{
		[CompilerGenerated]
		private int _0024QF;

		public readonly List<BattleGrid> Grids = new List<BattleGrid>();

		[CompilerGenerated]
		private BattleActorChar _0024rF;

		[CompilerGenerated]
		private ActorSkillBase _0024RF;

		[CompilerGenerated]
		private BattleDir? _0024sF;

		[CompilerGenerated]
		private bool _0024SF;

		public int BufId
		{
			[CompilerGenerated]
			get
			{
				return _0024QF;
			}
			[CompilerGenerated]
			set
			{
				_0024QF = value;
			}
		}

		public BattleActorChar SrcActor
		{
			[CompilerGenerated]
			get
			{
				return _0024rF;
			}
			[CompilerGenerated]
			set
			{
				_0024rF = value;
			}
		}

		public ActorSkillBase SrcSkill
		{
			[CompilerGenerated]
			get
			{
				return _0024RF;
			}
			[CompilerGenerated]
			set
			{
				_0024RF = value;
			}
		}

		public BattleDir? BufDir
		{
			[CompilerGenerated]
			get
			{
				return _0024sF;
			}
			[CompilerGenerated]
			set
			{
				_0024sF = value;
			}
		}

		public bool IsUnique
		{
			[CompilerGenerated]
			get
			{
				return _0024SF;
			}
			[CompilerGenerated]
			set
			{
				_0024SF = value;
			}
		}
	}

	protected ConfigDataBattleMapInfo m_mapConfInfo;

	protected BattleGrid[,] m_grids;

	protected List<BattleGrid> m_gridList;

	protected bool m_flagPveWarFog;

	protected BattleFogVisualFieldRuleType m_visualFieldRule;

	protected List<BattleGrid> m_visualFieldGridList = new List<BattleGrid>();

	protected List<BattleGrid> m_notPveWarFogGridList = new List<BattleGrid>();

	protected List<KeyValuePair<BattleGrid, int>> m_pveFogRemoveBySceneAction = new List<KeyValuePair<BattleGrid, int>>();

	protected List<KeyValuePair<BattleGrid, int>> m_notPveWarFogGridListForTurn = new List<KeyValuePair<BattleGrid, int>>();

	protected Dictionary<int, List<BattleGrid>> m_zoenId2Grids = new Dictionary<int, List<BattleGrid>>();

	public int m_maxY;

	public int m_maxX;

	protected bool m_fightStated;

	protected int m_mapDataVersion;

	protected Dijkstra m_dijkstra;

	protected int m_extraActionTimesOfEachTurnForEachActor = 100;

	private const int _0024SO = 10;

	protected int m_actionCommandCountLimit = 10;

	protected BattleGrid m_specialGrid;

	private static Grid2D _0024pF = new Grid2D(999, 999);

	private readonly List<GridListInfo> _0024PF = new List<GridListInfo>();

	private readonly List<IActorBufOnCharacterMove> _0024qF = new List<IActorBufOnCharacterMove>();

	protected readonly Dictionary<BattleActorBase, BattleGrid> m_preActionActorGrids = new Dictionary<BattleActorBase, BattleGrid>();

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compBasicCtx = (BattleCompBasicCtx)m_owner._0024rDd();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024yeC();
		m_mapConfInfo = _0024Xh(configDataBattleSceneInfo.BattleMapId);
		m_maxX = m_mapConfInfo.Width;
		m_maxY = m_mapConfInfo.Height;
		m_grids = new BattleGrid[m_maxY, m_maxX];
		m_gridList = new List<BattleGrid>(m_maxX * m_maxY);
		foreach (BattleGridInfo grid in m_mapConfInfo.Grids)
		{
			BattleGrid battleGrid = new BattleGrid(grid, _0024Yh(grid.Y, grid.X));
			m_grids[grid.Y, grid.X] = battleGrid;
			m_gridList.Add(battleGrid);
		}
		m_flagPveWarFog = configDataBattleSceneInfo.HasPveWarFog;
		_0024ffC((configDataBattleSceneInfo.PveWarFogConfig.Count <= 0) ? 1 : configDataBattleSceneInfo.PveWarFogConfig.get_Item(0));
		BattleGridInfo battleGridInfo = new BattleGridInfo
		{
			X = _0024pF.X,
			Y = _0024pF.Y,
			GridType = GridType.GridType_Invalid
		};
		m_specialGrid = new BattleGrid(battleGridInfo, _0024Yh(battleGridInfo.Y, battleGridInfo.X));
		return true;
	}

	public void _0024UEC()
	{
		m_fightStated = true;
	}

	public int _0024vEC()
	{
		return m_mapDataVersion;
	}

	public BattleGrid _0024VEC(int p1, int p2)
	{
		if (p1 == _0024pF.X && p2 == _0024pF.Y)
		{
			return m_specialGrid;
		}
		if (p1 < 0 || p1 > m_maxX - 1 || p2 < 0 || p2 > m_maxY - 1)
		{
			return null;
		}
		return m_grids[p2, p1];
	}

	public BattleGrid _0024wEC(Grid2D p1)
	{
		return _0024VEC(p1.m_x, p1.m_y);
	}

	public IEnumerable<BattleGrid> _0024WEC(Grid2D p1, int p2)
	{
		if (_0024wEC(p1) == null || p2 < 1)
		{
			return new List<BattleGrid>();
		}
		Grid2D[] array = new Grid2D[4]
		{
			new Grid2D(0, 1),
			new Grid2D(0, -1),
			new Grid2D(1, 0),
			new Grid2D(-1, 0)
		};
		List<BattleGrid> list = new List<BattleGrid> { _0024wEC(p1) };
		int num = 0;
		int count = list.Count;
		for (int i = 0; i < p2; i++)
		{
			for (int j = num; j < count; j++)
			{
				Grid2D[] array2 = array;
				foreach (Grid2D p3 in array2)
				{
					BattleGrid battleGrid = _0024wEC(Grid2D._0024kFb(list.get_Item(j)._0024DH(), p3));
					if (battleGrid != null && !list.Contains(battleGrid))
					{
						list.Add(battleGrid);
					}
				}
			}
			num = count;
			count = list.Count;
		}
		list.RemoveAt(0);
		return list;
	}

	public IEnumerable<BattleGrid> _0024xEC(Grid2D p1, Grid2D p2)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		if (!Grid2D._0024iFb(p1, p2) || Grid2D._0024hFb(p1, p2))
		{
			return list;
		}
		if (p1.m_x == p2.m_x)
		{
			if (p1.m_y < p2.m_y)
			{
				foreach (BattleGrid grid in m_gridList)
				{
					if (grid._0024DH().m_x == p1.m_x && grid._0024DH().m_y > p2.m_y)
					{
						list.Add(grid);
					}
				}
			}
			else if (p1.m_y > p2.m_y)
			{
				foreach (BattleGrid grid2 in m_gridList)
				{
					if (grid2._0024DH().m_x == p1.m_x && grid2._0024DH().m_y < p2.m_y)
					{
						list.Add(grid2);
					}
				}
			}
		}
		else if (p1.m_y == p2.m_y)
		{
			if (p1.m_x < p2.m_x)
			{
				foreach (BattleGrid grid3 in m_gridList)
				{
					if (grid3._0024DH().m_y == p1.m_y && grid3._0024DH().m_x > p2.m_x)
					{
						list.Add(grid3);
					}
				}
			}
			else if (p1.m_x > p2.m_x)
			{
				foreach (BattleGrid grid4 in m_gridList)
				{
					if (grid4._0024DH().m_y == p1.m_y && grid4._0024DH().m_x < p2.m_x)
					{
						list.Add(grid4);
					}
				}
			}
		}
		return list;
	}

	public BattleGrid[,] _0024XEC()
	{
		return m_grids;
	}

	public IEnumerable<BattleGrid> _0024yEC()
	{
		return m_gridList;
	}

	public IEnumerable<BattleGrid> _0024YEC(int p1)
	{
		if (m_zoenId2Grids.ContainsKey(p1))
		{
			return m_zoenId2Grids.get_Item(p1);
		}
		ConfigDataBattleMapZoneInfo configDataBattleMapZoneInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapZoneInfo(p1);
		if (configDataBattleMapZoneInfo != null)
		{
			List<BattleGrid> list = new List<BattleGrid>();
			foreach (GridPosition location in configDataBattleMapZoneInfo.Locations)
			{
				BattleGrid battleGrid = _0024VEC(location.X, location.Y);
				if (battleGrid != null)
				{
					list.Add(battleGrid);
				}
			}
			m_zoenId2Grids.Add(p1, list);
			return list;
		}
		return new BattleGrid[0];
	}

	public Dijkstra _0024zEC()
	{
		if (m_dijkstra == null)
		{
			_0024zh();
			m_dijkstra = new Dijkstra();
			List<DJNode> list = new List<DJNode>();
			list.AddRange(m_grids.Cast<DJNode>().ToList().FindAll((DJNode p1) => p1 != null));
			m_dijkstra.Initialize(list);
		}
		return m_dijkstra;
	}

	public void _0024ZEC(Action<BattleGrid> p1)
	{
		BattleGrid[,] grids = m_grids;
		foreach (BattleGrid obj in grids)
		{
			p1(obj);
		}
	}

	public bool _0024afC(BattleActorBase p1, Grid2D p2, BattleDir p3)
	{
		BattleGrid battleGrid = _0024VEC(p2.m_x, p2.m_y);
		if (battleGrid == null)
		{
			DebugUtility._0024WDb("Grid is null X:{0}, Y:{1}", p2.m_x, p2.m_y);
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)p1;
		switch (p1._0024VgC())
		{
		case BattleActorType.Player:
		case BattleActorType.Npc:
		case BattleActorType.HuanShou:
			if (!battleGrid._0024FH(battleActorChar))
			{
				DebugUtility._0024WDb("Actor actorId {0} cant stay on grid X:{1}, Y:{2}", p1._0024wgC(), p2.m_x, p2.m_y);
				return false;
			}
			_0024Uh(battleGrid, battleActorChar, p3);
			break;
		case BattleActorType.Facilitie:
		case BattleActorType.FaBao:
			_0024Uh(battleGrid, battleActorChar, p3);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		_0024Wh();
		return true;
	}

	private void _0024Uh(BattleGrid p1, BattleActorChar p2, BattleDir p3)
	{
		p1._0024GH(p2, p3);
		if (p2._0024LI() && p2._0024hJC())
		{
			_0024Vh(p1);
		}
	}

	private void _0024vh(BattleGrid p1, BattleActorChar p2)
	{
		p1._0024hH(p2);
		if (p2._0024LI() && p2._0024hJC())
		{
			_0024wh(p1);
		}
	}

	private void _0024Vh(BattleGrid p1)
	{
		p1._0024lH();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (i != 0 || j != 0)
				{
					_0024VEC(p1._0024DH().m_x + i, p1._0024DH().m_y + j)?._0024MH(p1);
				}
			}
		}
	}

	private void _0024wh(BattleGrid p1)
	{
		foreach (BattleGrid item in p1._0024LH())
		{
			item._0024nH();
		}
		p1._0024nH();
	}

	public void _0024AfC(BattleActorBase p1)
	{
		BattleGrid battleGrid = _0024wEC(p1._0024GGC());
		if (battleGrid != null)
		{
			BattleActorChar battleActorChar = (BattleActorChar)p1;
			_0024vh(battleGrid, battleActorChar);
			if (battleActorChar._0024LI())
			{
				_0024wh(battleGrid);
			}
			p1._0024hFC(battleGrid);
			_0024Wh();
		}
	}

	public void _0024bfC(BattleActorBase p1)
	{
		p1._0024FGC(_0024pF);
		p1._0024rGC(m_specialGrid);
	}

	public void _0024BfC(BattleActorBase p1, IEnumerable<BattleGrid> p2)
	{
		if (p2.Count() > 1)
		{
			p2.First()._0024hH(p1);
			p2.Last()._0024GH(p1, BattleDir.BattleDir_Right);
		}
	}

	public void _0024cfC(BattleActorChar p1, Grid2D p2)
	{
		BattleGrid battleGrid = _0024wEC(p1._0024GGC());
		battleGrid._0024hH(p1);
		BattleGrid battleGrid2 = _0024wEC(p2);
		battleGrid2._0024GH(p1);
		if (battleGrid != battleGrid2)
		{
			battleGrid2._0024IH(p1, p2: false);
		}
		p1._0024PGC();
		p1._0024QGC();
		p1._0024qGC();
	}

	public void _0024CfC(BattleActorChar p1, Grid2D p2, BattleDir? p3, bool p4, bool p5 = false)
	{
		if (Grid2D._0024hFb(p1._0024GGC(), p2))
		{
			return;
		}
		if (!p3.HasValue)
		{
			p3 = p1._0024hGC();
		}
		BattleGrid battleGrid = _0024wEC(p1._0024GGC());
		if (battleGrid != null)
		{
			_0024vh(battleGrid, p1);
		}
		if (Grid2D._0024HFb(p2, Grid2D.Null))
		{
			BattleGrid battleGrid2 = _0024wEC(p2);
			_0024Uh(battleGrid2, p1, p3.Value);
			if (p4)
			{
				battleGrid2._0024IH(p1, p2: false);
			}
		}
		p1._0024PGC();
		if (!p5)
		{
			p1._0024QGC();
			p1._0024qGC();
		}
	}

	public void _0024dfC(BattleActorChar p1, BattleGrid p2)
	{
		p2._0024IH(p1, p2: true);
		_0024Wh();
	}

	protected void _0024Wh()
	{
		m_mapDataVersion++;
	}

	protected ConfigDataBattleMapInfo _0024xh()
	{
		if (m_mapConfInfo == null)
		{
			m_mapConfInfo = _0024Xh(m_compBasicCtx._0024yeC().BattleMapId);
		}
		return m_mapConfInfo;
	}

	protected ConfigDataBattleMapInfo _0024Xh(int p1)
	{
		if (m_mapConfInfo == null || m_mapConfInfo.ID != p1)
		{
			m_mapConfInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(p1);
		}
		return m_mapConfInfo;
	}

	protected BattleDir _0024yh(BattleGrid p1, BattleGrid p2)
	{
		BattleDir result = BattleDir.BattleDir_Up;
		int num = p1._0024DH().m_x - p2._0024DH().m_x;
		int num2 = p1._0024DH().m_y - p2._0024DH().m_y;
		switch (num)
		{
		case 1:
			result = BattleDir.BattleDir_Left;
			break;
		case -1:
			result = BattleDir.BattleDir_Right;
			break;
		}
		switch (num2)
		{
		case -1:
			result = BattleDir.BattleDir_Up;
			break;
		case 1:
			result = BattleDir.BattleDir_Down;
			break;
		}
		return result;
	}

	protected int _0024Yh(int p1, int p2)
	{
		return p1 * m_maxX + p2 + 1;
	}

	protected void _0024zh()
	{
		for (int i = 0; i < m_maxY; i++)
		{
			for (int j = 0; j < m_maxX; j++)
			{
				BattleGrid battleGrid = _0024VEC(j, i);
				if (battleGrid != null)
				{
					BattleGrid battleGrid2 = _0024VEC(j, i - 1);
					BattleGrid battleGrid3 = _0024VEC(j, i + 1);
					BattleGrid battleGrid4 = _0024VEC(j - 1, i);
					BattleGrid battleGrid5 = _0024VEC(j + 1, i);
					if (battleGrid2 != null)
					{
						battleGrid.AddLink(new BattleGrid.GridLink(battleGrid.m_id, battleGrid2.m_id, BattleDir.BattleDir_Up, battleGrid2));
					}
					if (battleGrid3 != null)
					{
						battleGrid.AddLink(new BattleGrid.GridLink(battleGrid.m_id, battleGrid3.m_id, BattleDir.BattleDir_Down, battleGrid3));
					}
					if (battleGrid4 != null)
					{
						battleGrid.AddLink(new BattleGrid.GridLink(battleGrid.m_id, battleGrid4.m_id, BattleDir.BattleDir_Left, battleGrid4));
					}
					if (battleGrid5 != null)
					{
						battleGrid.AddLink(new BattleGrid.GridLink(battleGrid.m_id, battleGrid5.m_id, BattleDir.BattleDir_Right, battleGrid5));
					}
				}
			}
		}
	}

	public bool _0024Zh(Grid2D p1)
	{
		return _0024wEC(p1)._0024JH() == null;
	}

	public bool _0024DfC()
	{
		return m_flagPveWarFog;
	}

	public void _0024efC(bool p1)
	{
		m_flagPveWarFog = p1;
		if (!p1)
		{
			m_visualFieldGridList.AddRange(_0024yEC());
		}
	}

	public BattleFogVisualFieldRuleType _0024EfC()
	{
		return m_visualFieldRule;
	}

	public void _0024ffC(int p1)
	{
		m_visualFieldRule = (BattleFogVisualFieldRuleType)p1;
	}

	public List<BattleGrid> _0024FfC()
	{
		return m_visualFieldGridList;
	}

	public bool _0024gfC(BattleActorChar p1)
	{
		if (!_0024DfC())
		{
			return true;
		}
		if (!p1._0024vI())
		{
			return true;
		}
		if (p1._0024FKC(m_visualFieldGridList))
		{
			return true;
		}
		return false;
	}

	public void _0024GfC(BattleGrid p1, int p2, bool p3)
	{
		if (!_0024DfC() || m_visualFieldRule != BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			return;
		}
		if (p3)
		{
			foreach (KeyValuePair<BattleGrid, int> item in m_pveFogRemoveBySceneAction)
			{
				if (item.Key == p1)
				{
					m_pveFogRemoveBySceneAction.Remove(item);
					break;
				}
			}
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_pveFogRemoveBySceneAction.Count; i++)
		{
			KeyValuePair<BattleGrid, int> keyValuePair = m_pveFogRemoveBySceneAction.get_Item(i);
			if (keyValuePair.Key == p1)
			{
				if (keyValuePair.Value < p2)
				{
					m_pveFogRemoveBySceneAction.set_Item(i, new KeyValuePair<BattleGrid, int>(p1, p2));
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_pveFogRemoveBySceneAction.Add(new KeyValuePair<BattleGrid, int>(p1, p2));
		}
	}

	public void _0024hfC(BattleGrid p1, int p2)
	{
		bool flag = false;
		for (int i = 0; i < m_notPveWarFogGridListForTurn.Count; i++)
		{
			KeyValuePair<BattleGrid, int> keyValuePair = m_notPveWarFogGridListForTurn.get_Item(i);
			if (keyValuePair.Key == p1)
			{
				if (keyValuePair.Value < p2)
				{
					m_notPveWarFogGridListForTurn.set_Item(i, new KeyValuePair<BattleGrid, int>(p1, p2));
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_notPveWarFogGridListForTurn.Add(new KeyValuePair<BattleGrid, int>(p1, p2));
		}
	}

	private void _0024aH(int p1)
	{
		bool flag = false;
		for (int num = m_notPveWarFogGridListForTurn.Count - 1; num >= 0; num--)
		{
			if (p1 >= m_notPveWarFogGridListForTurn.get_Item(num).Value)
			{
				m_notPveWarFogGridListForTurn.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			m_owner._0024VDd()._0024AAd(null, null);
		}
	}

	public void _0024HfC(IEnumerable<BattleActorChar> p1, int p2)
	{
		if (!_0024DfC())
		{
			return;
		}
		m_visualFieldGridList.Clear();
		foreach (BattleActorChar item in p1)
		{
			if (!item._0024EKC())
			{
				continue;
			}
			foreach (BattleGrid item2 in item._0024fKC())
			{
				if (!m_visualFieldGridList.Contains(item2))
				{
					m_visualFieldGridList.Add(item2);
				}
			}
		}
		foreach (BattleGrid notPveWarFogGrid in m_notPveWarFogGridList)
		{
			if (!m_visualFieldGridList.Contains(notPveWarFogGrid))
			{
				m_visualFieldGridList.Add(notPveWarFogGrid);
			}
		}
		foreach (KeyValuePair<BattleGrid, int> item3 in m_notPveWarFogGridListForTurn)
		{
			if (!m_visualFieldGridList.Contains(item3.Key))
			{
				m_visualFieldGridList.Add(item3.Key);
			}
		}
		foreach (KeyValuePair<BattleGrid, int> item4 in m_pveFogRemoveBySceneAction)
		{
			if (!m_visualFieldGridList.Contains(item4.Key) && (item4.Value > p2 || item4.Value == 0))
			{
				m_visualFieldGridList.Add(item4.Key);
			}
		}
	}

	public void _0024ifC(int p1, BattleGrid p2)
	{
		switch (p1)
		{
		case 1:
			if (!m_notPveWarFogGridList.Contains(p2))
			{
				m_notPveWarFogGridList.Add(p2);
			}
			break;
		case 0:
			m_notPveWarFogGridList.Remove(p2);
			break;
		}
	}

	public int _0024IfC()
	{
		return m_extraActionTimesOfEachTurnForEachActor;
	}

	public void _0024jfC(int p1)
	{
		m_extraActionTimesOfEachTurnForEachActor = p1;
	}

	public int _0024Hbd()
	{
		return m_actionCommandCountLimit;
	}

	public void _0024ibd(int p1)
	{
		m_actionCommandCountLimit = p1;
	}

	public void _0024JfC(int p1, IEnumerable<BattleGrid> p2, BattleActorChar p3, ActorSkillBase p4, BattleDir? p5, bool p6)
	{
		if (p2 != null && p2.Count() != 0)
		{
			GridListInfo gridListInfo = new GridListInfo
			{
				BufId = p1,
				SrcActor = p3,
				SrcSkill = p4,
				BufDir = p5,
				IsUnique = p6
			};
			gridListInfo.Grids.AddRange(p2);
			DebugUtility._0024VDb("AddGridBuf srcActorId:{0} srcSkillId:{1} bufId:{2}", p3?._0024wgC() ?? 0, p4?._0024wtC() ?? 0, p1);
			_0024PF.Add(gridListInfo);
		}
	}

	public void _0024kfC(int p1)
	{
		_0024AH();
		_0024aH(p1);
	}

	private void _0024AH()
	{
		if (_0024PF.Count == 0)
		{
			return;
		}
		foreach (GridListInfo item in _0024PF)
		{
			int bufId = item.BufId;
			foreach (BattleGrid grid in item.Grids)
			{
				BattleActorChar battleActorChar = grid._0024JH();
				if (battleActorChar != null && !battleActorChar._0024iGC() && (item.SrcActor == null || item.SrcActor._0024BGC() == battleActorChar._0024BGC()))
				{
					battleActorChar._0024AHC(bufId, 0, -1, BufSrcType.BuffApply, item.SrcActor, item.SrcSkill, null, null);
					if (item.BufDir.HasValue && battleActorChar._0024IhC(bufId, item.SrcActor) is IActorBufWithDir actorBufWithDir)
					{
						actorBufWithDir._0024UlC(item.BufDir.Value);
					}
					battleActorChar._0024LkC();
					if (item.IsUnique)
					{
						break;
					}
				}
			}
		}
		m_owner._0024sDd()._0024REC();
		_0024PF.Clear();
	}

	private void _0024KfC(int p1)
	{
		m_mapConfInfo = _0024Xh(p1);
		m_maxX = m_mapConfInfo.Width;
		m_maxY = m_mapConfInfo.Height;
		m_grids = new BattleGrid[m_maxY, m_maxX];
		m_gridList.Clear();
		foreach (BattleGridInfo grid in m_mapConfInfo.Grids)
		{
			BattleGrid battleGrid = new BattleGrid(grid, _0024Yh(grid.Y, grid.X));
			m_grids[grid.Y, grid.X] = battleGrid;
			m_gridList.Add(battleGrid);
		}
		m_visualFieldGridList.Clear();
		m_notPveWarFogGridList.Clear();
		m_zoenId2Grids.Clear();
		m_dijkstra = null;
		_0024PF.Clear();
		m_notPveWarFogGridListForTurn.Clear();
	}

	void IBattleCompMap._0024TfC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KfC
		this._0024KfC(p1);
	}

	private void _0024lfC(BattleActorBase p1, BattleGrid p2)
	{
		foreach (IActorBufOnCharacterMove item in _0024qF)
		{
			item._0024NmC(p1, p2);
		}
	}

	void IBattleCompMap._0024ufC(BattleActorBase p1, BattleGrid p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lfC
		this._0024lfC(p1, p2);
	}

	private void _0024LfC(BattleActorBase p1)
	{
		foreach (IActorBufOnCharacterMove item in _0024qF)
		{
			item._0024OmC(p1);
		}
	}

	void IBattleCompMap._0024vfC(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LfC
		this._0024LfC(p1);
	}

	private void _0024mfC()
	{
		m_preActionActorGrids.Clear();
		foreach (BattleActorChar item in m_owner._0024tDd()._0024QVC())
		{
			m_preActionActorGrids.Add(item, item._0024oGC());
		}
		foreach (IActorBufOnCharacterMove item2 in _0024qF)
		{
			item2._0024pmC();
		}
	}

	void IBattleCompMap._0024VfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mfC
		this._0024mfC();
	}

	private BattleGrid _0024MfC(BattleActorBase p1)
	{
		if (m_preActionActorGrids.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	BattleGrid IBattleCompMap._0024wfC(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MfC
		return this._0024MfC(p1);
	}

	private void _0024nfC(BattleActorBase p1)
	{
		m_preActionActorGrids.set_Item(p1, p1._0024oGC());
	}

	void IBattleCompMap._0024WfC(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nfC
		this._0024nfC(p1);
	}

	private void _0024NfC(BattleActorBase p1, bool p2)
	{
		foreach (IActorBufOnCharacterMove item in _0024qF)
		{
			item._0024omC(p1, p2);
		}
	}

	void IBattleCompMap._0024UfC(BattleActorBase p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NfC
		this._0024NfC(p1, p2);
	}

	private void _0024ofC(IActorBufOnCharacterMove p1)
	{
		if (!_0024qF.Contains(p1))
		{
			_0024qF.Add(p1);
		}
	}

	void IBattleCompMap._0024xfC(IActorBufOnCharacterMove p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ofC
		this._0024ofC(p1);
	}

	private void _0024OfC(IActorBufOnCharacterMove p1)
	{
		_0024qF.Remove(p1);
	}

	void IBattleCompMap._0024XfC(IActorBufOnCharacterMove p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OfC
		this._0024OfC(p1);
	}

	private void _0024pfC()
	{
		foreach (BattleActorChar item in m_owner._0024tDd()._0024QVC())
		{
			if (item._0024LI() && item._0024hJC())
			{
				BattleGrid p = item._0024oGC();
				_0024Vh(p);
			}
		}
	}

	void IBattleCompMap._0024yfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pfC
		this._0024pfC();
	}
}
