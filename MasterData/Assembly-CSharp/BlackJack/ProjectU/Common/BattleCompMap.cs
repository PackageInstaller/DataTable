using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public class BattleCompMap(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompMap, IBattleCompBase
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

	protected BattleGrid m_specialGrid;

	private static Grid2D _0024pF = new Grid2D(999, 999);

	private readonly List<GridListInfo> _0024PF = new List<GridListInfo>();

	private readonly List<IActorBufOnCharacterMove> _0024qF = new List<IActorBufOnCharacterMove>();

	protected readonly Dictionary<BattleActorBase, BattleGrid> m_preActionActorGrids = new Dictionary<BattleActorBase, BattleGrid>();

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compBasicCtx = (BattleCompBasicCtx)m_owner._0024pCd();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024dDC();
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
		_0024JeC((configDataBattleSceneInfo.PveWarFogConfig.Count <= 0) ? 1 : configDataBattleSceneInfo.PveWarFogConfig.get_Item(0));
		BattleGridInfo battleGridInfo = new BattleGridInfo
		{
			X = _0024pF.X,
			Y = _0024pF.Y,
			GridType = GridType.GridType_Invalid
		};
		m_specialGrid = new BattleGrid(battleGridInfo, _0024Yh(battleGridInfo.Y, battleGridInfo.X));
		return true;
	}

	public void _0024zDC()
	{
		m_fightStated = true;
	}

	public int _0024ZDC()
	{
		return m_mapDataVersion;
	}

	public BattleGrid _0024aeC(int _1, int _1)
	{
		if (_1 == _0024pF.X && _1 == _0024pF.Y)
		{
			return m_specialGrid;
		}
		if (_1 < 0 || _1 > m_maxX - 1 || _1 < 0 || _1 > m_maxY - 1)
		{
			return null;
		}
		return m_grids[_1, _1];
	}

	public BattleGrid _0024AeC(Grid2D _1)
	{
		return _0024aeC(_1.m_x, _1.m_y);
	}

	public IEnumerable<BattleGrid> _0024beC(Grid2D _1, int _1)
	{
		if (_0024AeC(_1) == null || _1 < 1)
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
		List<BattleGrid> list = new List<BattleGrid> { _0024AeC(_1) };
		int num = 0;
		int count = list.Count;
		for (int i = 0; i < _1; i++)
		{
			for (int j = num; j < count; j++)
			{
				Grid2D[] array2 = array;
				foreach (Grid2D grid2D in array2)
				{
					BattleGrid battleGrid = _0024AeC(Grid2D._0024efb(list.get_Item(j)._0024DH(), grid2D));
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

	public IEnumerable<BattleGrid> _0024BeC(Grid2D _1, Grid2D _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		if (!Grid2D._0024cfb(_1, _1) || Grid2D._0024bfb(_1, _1))
		{
			return list;
		}
		if (_1.m_x == _1.m_x)
		{
			if (_1.m_y < _1.m_y)
			{
				foreach (BattleGrid grid in m_gridList)
				{
					if (grid._0024DH().m_x == _1.m_x && grid._0024DH().m_y > _1.m_y)
					{
						list.Add(grid);
					}
				}
			}
			else if (_1.m_y > _1.m_y)
			{
				foreach (BattleGrid grid2 in m_gridList)
				{
					if (grid2._0024DH().m_x == _1.m_x && grid2._0024DH().m_y < _1.m_y)
					{
						list.Add(grid2);
					}
				}
			}
		}
		else if (_1.m_y == _1.m_y)
		{
			if (_1.m_x < _1.m_x)
			{
				foreach (BattleGrid grid3 in m_gridList)
				{
					if (grid3._0024DH().m_y == _1.m_y && grid3._0024DH().m_x > _1.m_x)
					{
						list.Add(grid3);
					}
				}
			}
			else if (_1.m_x > _1.m_x)
			{
				foreach (BattleGrid grid4 in m_gridList)
				{
					if (grid4._0024DH().m_y == _1.m_y && grid4._0024DH().m_x < _1.m_x)
					{
						list.Add(grid4);
					}
				}
			}
		}
		return list;
	}

	public BattleGrid[,] _0024ceC()
	{
		return m_grids;
	}

	public IEnumerable<BattleGrid> _0024CeC()
	{
		return m_gridList;
	}

	public IEnumerable<BattleGrid> _0024deC(int _1)
	{
		if (m_zoenId2Grids.ContainsKey(_1))
		{
			return m_zoenId2Grids.get_Item(_1);
		}
		ConfigDataBattleMapZoneInfo configDataBattleMapZoneInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapZoneInfo(_1);
		if (configDataBattleMapZoneInfo != null)
		{
			List<BattleGrid> list = new List<BattleGrid>();
			foreach (GridPosition location in configDataBattleMapZoneInfo.Locations)
			{
				BattleGrid battleGrid = _0024aeC(location.X, location.Y);
				if (battleGrid != null)
				{
					list.Add(battleGrid);
				}
			}
			m_zoenId2Grids.Add(_1, list);
			return list;
		}
		return new BattleGrid[0];
	}

	public Dijkstra _0024DeC()
	{
		if (m_dijkstra == null)
		{
			_0024zh();
			m_dijkstra = new Dijkstra();
			List<DJNode> list = new List<DJNode>();
			list.AddRange(m_grids.Cast<DJNode>().ToList().FindAll((DJNode dJNode) => dJNode != null));
			m_dijkstra.Initialize(list);
		}
		return m_dijkstra;
	}

	public void _0024eeC(Action<BattleGrid> _1)
	{
		BattleGrid[,] grids = m_grids;
		foreach (BattleGrid obj in grids)
		{
			_1(obj);
		}
	}

	public bool _0024EeC(BattleActorBase _1, Grid2D _1, BattleDir _1)
	{
		BattleGrid battleGrid = _0024aeC(_1.m_x, _1.m_y);
		if (battleGrid == null)
		{
			DebugUtility._0024rdb("Grid is null X:{0}, Y:{1}", _1.m_x, _1.m_y);
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)_1;
		switch (_1._0024aFC())
		{
		case BattleActorType.Player:
		case BattleActorType.Npc:
		case BattleActorType.HuanShou:
			if (!battleGrid._0024FH(battleActorChar))
			{
				DebugUtility._0024rdb("Actor actorId {0} cant stay on grid X:{1}, Y:{2}", _1._0024AFC(), _1.m_x, _1.m_y);
				return false;
			}
			_0024Uh(battleGrid, battleActorChar, _1);
			break;
		case BattleActorType.Facilitie:
		case BattleActorType.FaBao:
			_0024Uh(battleGrid, battleActorChar, _1);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		_0024Wh();
		return true;
	}

	private void _0024Uh(BattleGrid _1, BattleActorChar _1, BattleDir _1)
	{
		_1._0024GH(_1, _1);
		if (_1._0024LI() && _1._0024lIC())
		{
			_0024Vh(_1);
		}
	}

	private void _0024vh(BattleGrid _1, BattleActorChar _1)
	{
		_1._0024hH(_1);
		if (_1._0024LI() && _1._0024lIC())
		{
			_0024wh(_1);
		}
	}

	private void _0024Vh(BattleGrid _1)
	{
		_1._0024lH();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (i != 0 || j != 0)
				{
					_0024aeC(_1._0024DH().m_x + i, _1._0024DH().m_y + j)?._0024MH(_1);
				}
			}
		}
	}

	private void _0024wh(BattleGrid _1)
	{
		foreach (BattleGrid item in _1._0024LH())
		{
			item._0024nH();
		}
		_1._0024nH();
	}

	public void _0024feC(BattleActorBase _1)
	{
		BattleGrid battleGrid = _0024AeC(_1._0024lFC());
		if (battleGrid != null)
		{
			BattleActorChar battleActorChar = (BattleActorChar)_1;
			_0024vh(battleGrid, battleActorChar);
			if (battleActorChar._0024LI())
			{
				_0024wh(battleGrid);
			}
			_1._0024LEC(battleGrid);
			_0024Wh();
		}
	}

	public void _0024FeC(BattleActorBase _1)
	{
		_1._0024kFC(_0024pF);
		_1._0024VFC(m_specialGrid);
	}

	public void _0024geC(BattleActorBase _1, IEnumerable<BattleGrid> _1)
	{
		if (_1.Count() > 1)
		{
			_1.First()._0024hH(_1);
			_1.Last()._0024GH(_1, BattleDir.BattleDir_Right);
		}
	}

	public void _0024GeC(BattleActorChar _1, Grid2D _1)
	{
		BattleGrid battleGrid = _0024AeC(_1._0024lFC());
		battleGrid._0024hH(_1);
		BattleGrid battleGrid2 = _0024AeC(_1);
		battleGrid2._0024GH(_1);
		if (battleGrid != battleGrid2)
		{
			battleGrid2._0024IH(_1, _1: false);
		}
		_1._0024uFC();
		_1._0024vFC();
		_1._0024UFC();
	}

	public void _0024heC(BattleActorChar _1, Grid2D _1, BattleDir? _1, bool _1, bool _1 = false)
	{
		if (Grid2D._0024bfb(_1._0024lFC(), _1))
		{
			return;
		}
		if (!_1.HasValue)
		{
			_1 = _1._0024LFC();
		}
		BattleGrid battleGrid = _0024AeC(_1._0024lFC());
		if (battleGrid != null)
		{
			_0024vh(battleGrid, _1);
		}
		if (Grid2D._0024Bfb(_1, Grid2D.Null))
		{
			BattleGrid battleGrid2 = _0024AeC(_1);
			_0024Uh(battleGrid2, _1, _1.Value);
			if (_1)
			{
				battleGrid2._0024IH(_1, _1: false);
			}
		}
		_1._0024uFC();
		if (!_1)
		{
			_1._0024vFC();
			_1._0024UFC();
		}
	}

	public void _0024HeC(BattleActorChar _1, BattleGrid _1)
	{
		_1._0024IH(_1, _1: true);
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
			m_mapConfInfo = _0024Xh(m_compBasicCtx._0024dDC().BattleMapId);
		}
		return m_mapConfInfo;
	}

	protected ConfigDataBattleMapInfo _0024Xh(int _1)
	{
		if (m_mapConfInfo == null || m_mapConfInfo.ID != _1)
		{
			m_mapConfInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(_1);
		}
		return m_mapConfInfo;
	}

	protected BattleDir _0024yh(BattleGrid _1, BattleGrid _1)
	{
		BattleDir result = BattleDir.BattleDir_Up;
		int num = _1._0024DH().m_x - _1._0024DH().m_x;
		int num2 = _1._0024DH().m_y - _1._0024DH().m_y;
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

	protected int _0024Yh(int _1, int _1)
	{
		return _1 * m_maxX + _1 + 1;
	}

	protected void _0024zh()
	{
		for (int i = 0; i < m_maxY; i++)
		{
			for (int j = 0; j < m_maxX; j++)
			{
				BattleGrid battleGrid = _0024aeC(j, i);
				if (battleGrid != null)
				{
					BattleGrid battleGrid2 = _0024aeC(j, i - 1);
					BattleGrid battleGrid3 = _0024aeC(j, i + 1);
					BattleGrid battleGrid4 = _0024aeC(j - 1, i);
					BattleGrid battleGrid5 = _0024aeC(j + 1, i);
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

	public bool _0024Zh(Grid2D _1)
	{
		return _0024AeC(_1)._0024JH() == null;
	}

	public bool _0024ieC()
	{
		return m_flagPveWarFog;
	}

	public void _0024IeC(bool _1)
	{
		m_flagPveWarFog = _1;
		if (!_1)
		{
			m_visualFieldGridList.AddRange(_0024CeC());
		}
	}

	public BattleFogVisualFieldRuleType _0024jeC()
	{
		return m_visualFieldRule;
	}

	public void _0024JeC(int _1)
	{
		m_visualFieldRule = (BattleFogVisualFieldRuleType)_1;
	}

	public List<BattleGrid> _0024keC()
	{
		return m_visualFieldGridList;
	}

	public bool _0024KeC(BattleActorChar _1)
	{
		if (!_0024ieC())
		{
			return true;
		}
		if (!_1._0024vI())
		{
			return true;
		}
		if (_1._0024iJC(m_visualFieldGridList))
		{
			return true;
		}
		return false;
	}

	public void _0024leC(BattleGrid _1, int _1, bool _1)
	{
		if (!_0024ieC() || m_visualFieldRule != BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			return;
		}
		if (_1)
		{
			foreach (KeyValuePair<BattleGrid, int> item in m_pveFogRemoveBySceneAction)
			{
				if (item.Key == _1)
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
			if (keyValuePair.Key == _1)
			{
				if (keyValuePair.Value < _1)
				{
					m_pveFogRemoveBySceneAction.set_Item(i, new KeyValuePair<BattleGrid, int>(_1, _1));
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_pveFogRemoveBySceneAction.Add(new KeyValuePair<BattleGrid, int>(_1, _1));
		}
	}

	public void _0024LeC(BattleGrid _1, int _1)
	{
		bool flag = false;
		for (int i = 0; i < m_notPveWarFogGridListForTurn.Count; i++)
		{
			KeyValuePair<BattleGrid, int> keyValuePair = m_notPveWarFogGridListForTurn.get_Item(i);
			if (keyValuePair.Key == _1)
			{
				if (keyValuePair.Value < _1)
				{
					m_notPveWarFogGridListForTurn.set_Item(i, new KeyValuePair<BattleGrid, int>(_1, _1));
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_notPveWarFogGridListForTurn.Add(new KeyValuePair<BattleGrid, int>(_1, _1));
		}
	}

	private void _0024aH(int _1)
	{
		bool flag = false;
		for (int num = m_notPveWarFogGridListForTurn.Count - 1; num >= 0; num--)
		{
			if (_1 >= m_notPveWarFogGridListForTurn.get_Item(num).Value)
			{
				m_notPveWarFogGridListForTurn.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			m_owner._0024TCd()._0024ZzC(null, null);
		}
	}

	public void _0024meC(IEnumerable<BattleActorChar> _1, int _1)
	{
		if (!_0024ieC())
		{
			return;
		}
		m_visualFieldGridList.Clear();
		foreach (BattleActorChar item in _1)
		{
			if (!item._0024hJC())
			{
				continue;
			}
			foreach (BattleGrid item2 in item._0024HJC())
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
			if (!m_visualFieldGridList.Contains(item4.Key) && (item4.Value > _1 || item4.Value == 0))
			{
				m_visualFieldGridList.Add(item4.Key);
			}
		}
	}

	public void _0024MeC(int _1, BattleGrid _1)
	{
		switch (_1)
		{
		case 1:
			if (!m_notPveWarFogGridList.Contains(_1))
			{
				m_notPveWarFogGridList.Add(_1);
			}
			break;
		case 0:
			m_notPveWarFogGridList.Remove(_1);
			break;
		}
	}

	public int _0024neC()
	{
		return m_extraActionTimesOfEachTurnForEachActor;
	}

	public void _0024NeC(int _1)
	{
		m_extraActionTimesOfEachTurnForEachActor = _1;
	}

	public void _0024oeC(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1)
	{
		if (_1 != null && _1.Count() != 0)
		{
			GridListInfo gridListInfo = new GridListInfo
			{
				BufId = _1,
				SrcActor = _1,
				SrcSkill = _1,
				BufDir = _1,
				IsUnique = _1
			};
			gridListInfo.Grids.AddRange(_1);
			DebugUtility._0024qdb("AddGridBuf srcActorId:{0} srcSkillId:{1} bufId:{2}", _1?._0024AFC() ?? 0, _1?._0024XsC() ?? 0, _1);
			_0024PF.Add(gridListInfo);
		}
	}

	public void _0024OeC(int _1)
	{
		_0024AH();
		_0024aH(_1);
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
				if (battleActorChar != null && !battleActorChar._0024MFC() && (item.SrcActor == null || item.SrcActor._0024gFC() == battleActorChar._0024gFC()))
				{
					battleActorChar._0024EGC(bufId, 0, -1, BufSrcType.BuffApply, item.SrcActor, item.SrcSkill, null, null);
					if (item.BufDir.HasValue && battleActorChar._0024MgC(bufId, item.SrcActor) is IActorBufWithDir actorBufWithDir)
					{
						actorBufWithDir._0024xkC(item.BufDir.Value);
					}
					battleActorChar._0024PjC();
					if (item.IsUnique)
					{
						break;
					}
				}
			}
		}
		m_owner._0024qCd()._0024WDC();
		_0024PF.Clear();
	}

	private void _0024peC(int _1)
	{
		m_mapConfInfo = _0024Xh(_1);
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

	void IBattleCompMap._0024yeC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $peC
		this._0024peC(_1);
	}

	private void _0024PeC(BattleActorBase _1, BattleGrid _1)
	{
		foreach (IActorBufOnCharacterMove item in _0024qF)
		{
			item._0024qlC(_1, _1);
		}
	}

	void IBattleCompMap._0024YeC(BattleActorBase _1, BattleGrid _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PeC
		this._0024PeC(_1, _1);
	}

	private void _0024qeC(BattleActorBase _1)
	{
		foreach (IActorBufOnCharacterMove item in _0024qF)
		{
			item._0024rlC(_1);
		}
	}

	void IBattleCompMap._0024ZeC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qeC
		this._0024qeC(_1);
	}

	private void _0024QeC()
	{
		m_preActionActorGrids.Clear();
		foreach (BattleActorChar item in m_owner._0024rCd()._0024qUC())
		{
			m_preActionActorGrids.Add(item, item._0024SFC());
		}
		foreach (IActorBufOnCharacterMove item2 in _0024qF)
		{
			item2._0024RlC();
		}
	}

	void IBattleCompMap._0024aEC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QeC
		this._0024QeC();
	}

	private BattleGrid _0024reC(BattleActorBase _1)
	{
		if (m_preActionActorGrids.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	BattleGrid IBattleCompMap._0024AEC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $reC
		return this._0024reC(_1);
	}

	private void _0024ReC(BattleActorBase _1)
	{
		m_preActionActorGrids.set_Item(_1, _1._0024SFC());
	}

	void IBattleCompMap._0024bEC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ReC
		this._0024ReC(_1);
	}

	private void _0024seC(BattleActorBase _1, bool _1)
	{
		foreach (IActorBufOnCharacterMove item in _0024qF)
		{
			item._0024QlC(_1, _1);
		}
	}

	void IBattleCompMap._0024zeC(BattleActorBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $seC
		this._0024seC(_1, _1);
	}

	private void _0024SeC(IActorBufOnCharacterMove _1)
	{
		if (!_0024qF.Contains(_1))
		{
			_0024qF.Add(_1);
		}
	}

	void IBattleCompMap._0024BEC(IActorBufOnCharacterMove _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SeC
		this._0024SeC(_1);
	}

	private void _0024teC(IActorBufOnCharacterMove _1)
	{
		_0024qF.Remove(_1);
	}

	void IBattleCompMap._0024cEC(IActorBufOnCharacterMove _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $teC
		this._0024teC(_1);
	}

	private void _0024TeC()
	{
		foreach (BattleActorChar item in m_owner._0024rCd()._0024qUC())
		{
			if (item._0024LI() && item._0024lIC())
			{
				BattleGrid battleGrid = item._0024SFC();
				_0024Vh(battleGrid);
			}
		}
	}

	void IBattleCompMap._0024CEC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TeC
		this._0024TeC();
	}
}
