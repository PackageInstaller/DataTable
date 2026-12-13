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

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compBasicCtx = (BattleCompBasicCtx)m_owner._0024nyC();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024hzc();
		m_mapConfInfo = _0024xh(configDataBattleSceneInfo.BattleMapId);
		m_maxX = m_mapConfInfo.Width;
		m_maxY = m_mapConfInfo.Height;
		m_grids = new BattleGrid[m_maxY, m_maxX];
		m_gridList = new List<BattleGrid>(m_maxX * m_maxY);
		foreach (BattleGridInfo grid in m_mapConfInfo.Grids)
		{
			BattleGrid battleGrid = new BattleGrid(grid, _0024yh(grid.Y, grid.X));
			m_grids[grid.Y, grid.X] = battleGrid;
			m_gridList.Add(battleGrid);
		}
		m_flagPveWarFog = configDataBattleSceneInfo.HasPveWarFog;
		_0024oZc((configDataBattleSceneInfo.PveWarFogConfig.Count <= 0) ? 1 : configDataBattleSceneInfo.PveWarFogConfig.get_Item(0));
		BattleGridInfo battleGridInfo = new BattleGridInfo
		{
			X = _0024pF.X,
			Y = _0024pF.Y,
			GridType = GridType.GridType_Invalid
		};
		m_specialGrid = new BattleGrid(battleGridInfo, _0024yh(battleGridInfo.Y, battleGridInfo.X));
		return true;
	}

	public void _0024DZc()
	{
		m_fightStated = true;
	}

	public int _0024eZc()
	{
		return m_mapDataVersion;
	}

	public BattleGrid _0024EZc(int _1, int _1)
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

	public BattleGrid _0024fZc(Grid2D _1)
	{
		return _0024EZc(_1.m_x, _1.m_y);
	}

	public IEnumerable<BattleGrid> _0024FZc(Grid2D _1, int _1)
	{
		if (_0024fZc(_1) == null || _1 < 1)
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
		List<BattleGrid> list = new List<BattleGrid> { _0024fZc(_1) };
		int num = 0;
		int count = list.Count;
		for (int i = 0; i < _1; i++)
		{
			for (int j = num; j < count; j++)
			{
				Grid2D[] array2 = array;
				foreach (Grid2D grid2D in array2)
				{
					BattleGrid battleGrid = _0024fZc(Grid2D._0024Cfb(list.get_Item(j)._0024dH(), grid2D));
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

	public IEnumerable<BattleGrid> _0024gZc(Grid2D _1, Grid2D _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		if (!Grid2D._0024Afb(_1, _1) || Grid2D._0024ZEb(_1, _1))
		{
			return list;
		}
		if (_1.m_x == _1.m_x)
		{
			if (_1.m_y < _1.m_y)
			{
				foreach (BattleGrid grid in m_gridList)
				{
					if (grid._0024dH().m_x == _1.m_x && grid._0024dH().m_y > _1.m_y)
					{
						list.Add(grid);
					}
				}
			}
			else if (_1.m_y > _1.m_y)
			{
				foreach (BattleGrid grid2 in m_gridList)
				{
					if (grid2._0024dH().m_x == _1.m_x && grid2._0024dH().m_y < _1.m_y)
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
					if (grid3._0024dH().m_y == _1.m_y && grid3._0024dH().m_x > _1.m_x)
					{
						list.Add(grid3);
					}
				}
			}
			else if (_1.m_x > _1.m_x)
			{
				foreach (BattleGrid grid4 in m_gridList)
				{
					if (grid4._0024dH().m_y == _1.m_y && grid4._0024dH().m_x < _1.m_x)
					{
						list.Add(grid4);
					}
				}
			}
		}
		return list;
	}

	public BattleGrid[,] _0024GZc()
	{
		return m_grids;
	}

	public IEnumerable<BattleGrid> _0024hZc()
	{
		return m_gridList;
	}

	public IEnumerable<BattleGrid> _0024HZc(int _1)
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
				BattleGrid battleGrid = _0024EZc(location.X, location.Y);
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

	public Dijkstra _0024iZc()
	{
		if (m_dijkstra == null)
		{
			_0024Yh();
			m_dijkstra = new Dijkstra();
			List<DJNode> list = new List<DJNode>();
			list.AddRange(m_grids.Cast<DJNode>().ToList().FindAll((DJNode dJNode) => dJNode != null));
			m_dijkstra.Initialize(list);
		}
		return m_dijkstra;
	}

	public void _0024IZc(Action<BattleGrid> _1)
	{
		BattleGrid[,] grids = m_grids;
		foreach (BattleGrid obj in grids)
		{
			_1(obj);
		}
	}

	public bool _0024jZc(BattleActorBase _1, Grid2D _1, BattleDir _1)
	{
		BattleGrid battleGrid = _0024EZc(_1.m_x, _1.m_y);
		if (battleGrid == null)
		{
			DebugUtility._0024Pdb("Grid is null X:{0}, Y:{1}", _1.m_x, _1.m_y);
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)_1;
		switch (_1._0024ebC())
		{
		case BattleActorType.Player:
		case BattleActorType.Npc:
		case BattleActorType.HuanShou:
			if (!battleGrid._0024fH(battleActorChar))
			{
				DebugUtility._0024Pdb("Actor actorId {0} cant stay on grid X:{1}, Y:{2}", _1._0024EbC(), _1.m_x, _1.m_y);
				return false;
			}
			_0024uh(battleGrid, battleActorChar, _1);
			break;
		case BattleActorType.Facilitie:
		case BattleActorType.FaBao:
			_0024uh(battleGrid, battleActorChar, _1);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		_0024wh();
		return true;
	}

	private void _0024uh(BattleGrid _1, BattleActorChar _1, BattleDir _1)
	{
		_1._0024gH(_1, _1);
		if (_1._0024LI() && _1._0024PeC())
		{
			_0024vh(_1);
		}
	}

	private void _0024Uh(BattleGrid _1, BattleActorChar _1)
	{
		_1._0024GH(_1);
		if (_1._0024LI() && _1._0024PeC())
		{
			_0024Vh(_1);
		}
	}

	private void _0024vh(BattleGrid _1)
	{
		_1._0024KH();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (i != 0 || j != 0)
				{
					_0024EZc(_1._0024dH().m_x + i, _1._0024dH().m_y + j)?._0024mH(_1);
				}
			}
		}
	}

	private void _0024Vh(BattleGrid _1)
	{
		foreach (BattleGrid item in _1._0024lH())
		{
			item._0024MH();
		}
		_1._0024MH();
	}

	public void _0024JZc(BattleActorBase _1)
	{
		BattleGrid battleGrid = _0024fZc(_1._0024pbC());
		if (battleGrid != null)
		{
			BattleActorChar battleActorChar = (BattleActorChar)_1;
			_0024Uh(battleGrid, battleActorChar);
			if (battleActorChar._0024LI())
			{
				_0024Vh(battleGrid);
			}
			_1._0024qaC(battleGrid);
			_0024wh();
		}
	}

	public void _0024kZc(BattleActorBase _1)
	{
		_1._0024obC(_0024pF);
		_1._0024ZbC(m_specialGrid);
	}

	public void _0024KZc(BattleActorBase _1, IEnumerable<BattleGrid> _1)
	{
		if (_1.Count() > 1)
		{
			_1.First()._0024GH(_1);
			_1.Last()._0024gH(_1, BattleDir.BattleDir_Right);
		}
	}

	public void _0024lZc(BattleActorChar _1, Grid2D _1)
	{
		BattleGrid battleGrid = _0024fZc(_1._0024pbC());
		battleGrid._0024GH(_1);
		BattleGrid battleGrid2 = _0024fZc(_1);
		battleGrid2._0024gH(_1);
		if (battleGrid != battleGrid2)
		{
			battleGrid2._0024iH(_1, _1: false);
		}
		_1._0024ybC();
		_1._0024zbC();
		_1._0024YbC();
	}

	public void _0024LZc(BattleActorChar _1, Grid2D _1, BattleDir? _1, bool _1, bool _1 = false)
	{
		if (Grid2D._0024ZEb(_1._0024pbC(), _1))
		{
			return;
		}
		if (!_1.HasValue)
		{
			_1 = _1._0024PbC();
		}
		BattleGrid battleGrid = _0024fZc(_1._0024pbC());
		if (battleGrid != null)
		{
			_0024Uh(battleGrid, _1);
		}
		if (Grid2D._0024afb(_1, Grid2D.Null))
		{
			BattleGrid battleGrid2 = _0024fZc(_1);
			_0024uh(battleGrid2, _1, _1.Value);
			if (_1)
			{
				battleGrid2._0024iH(_1, _1: false);
			}
		}
		_1._0024ybC();
		if (!_1)
		{
			_1._0024zbC();
			_1._0024YbC();
		}
	}

	public void _0024mZc(BattleActorChar _1, BattleGrid _1)
	{
		_1._0024iH(_1, _1: true);
		_0024wh();
	}

	protected void _0024wh()
	{
		m_mapDataVersion++;
	}

	protected ConfigDataBattleMapInfo _0024Wh()
	{
		if (m_mapConfInfo == null)
		{
			m_mapConfInfo = _0024xh(m_compBasicCtx._0024hzc().BattleMapId);
		}
		return m_mapConfInfo;
	}

	protected ConfigDataBattleMapInfo _0024xh(int _1)
	{
		if (m_mapConfInfo == null || m_mapConfInfo.ID != _1)
		{
			m_mapConfInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(_1);
		}
		return m_mapConfInfo;
	}

	protected BattleDir _0024Xh(BattleGrid _1, BattleGrid _1)
	{
		BattleDir result = BattleDir.BattleDir_Up;
		int num = _1._0024dH().m_x - _1._0024dH().m_x;
		int num2 = _1._0024dH().m_y - _1._0024dH().m_y;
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

	protected int _0024yh(int _1, int _1)
	{
		return _1 * m_maxX + _1 + 1;
	}

	protected void _0024Yh()
	{
		for (int i = 0; i < m_maxY; i++)
		{
			for (int j = 0; j < m_maxX; j++)
			{
				BattleGrid battleGrid = _0024EZc(j, i);
				if (battleGrid != null)
				{
					BattleGrid battleGrid2 = _0024EZc(j, i - 1);
					BattleGrid battleGrid3 = _0024EZc(j, i + 1);
					BattleGrid battleGrid4 = _0024EZc(j - 1, i);
					BattleGrid battleGrid5 = _0024EZc(j + 1, i);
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

	public bool _0024zh(Grid2D _1)
	{
		return _0024fZc(_1)._0024jH() == null;
	}

	public bool _0024MZc()
	{
		return m_flagPveWarFog;
	}

	public void _0024nZc(bool _1)
	{
		m_flagPveWarFog = _1;
		if (!_1)
		{
			m_visualFieldGridList.AddRange(_0024hZc());
		}
	}

	public BattleFogVisualFieldRuleType _0024NZc()
	{
		return m_visualFieldRule;
	}

	public void _0024oZc(int _1)
	{
		m_visualFieldRule = (BattleFogVisualFieldRuleType)_1;
	}

	public List<BattleGrid> _0024OZc()
	{
		return m_visualFieldGridList;
	}

	public bool _0024pZc(BattleActorChar _1)
	{
		if (!_0024MZc())
		{
			return true;
		}
		if (!_1._0024vI())
		{
			return true;
		}
		if (_1._0024LfC(m_visualFieldGridList))
		{
			return true;
		}
		return false;
	}

	public void _0024PZc(BattleGrid _1, int _1, bool _1)
	{
		if (!_0024MZc() || m_visualFieldRule != BattleFogVisualFieldRuleType.ModifyByBuf)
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

	public void _0024qZc(BattleGrid _1, int _1)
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

	private void _0024Zh(int _1)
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
			m_owner._0024RyC()._0024XUC(null, null);
		}
	}

	public void _0024QZc(IEnumerable<BattleActorChar> _1, int _1)
	{
		if (!_0024MZc())
		{
			return;
		}
		m_visualFieldGridList.Clear();
		foreach (BattleActorChar item in _1)
		{
			if (!item._0024KfC())
			{
				continue;
			}
			foreach (BattleGrid item2 in item._0024lfC())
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

	public void _0024rZc(int _1, BattleGrid _1)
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

	public int _0024RZc()
	{
		return m_extraActionTimesOfEachTurnForEachActor;
	}

	public void _0024sZc(int _1)
	{
		m_extraActionTimesOfEachTurnForEachActor = _1;
	}

	public void _0024SZc(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1)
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
			DebugUtility._0024Odb("AddGridBuf srcActorId:{0} srcSkillId:{1} bufId:{2}", _1?._0024EbC() ?? 0, _1?._0024AoC() ?? 0, _1);
			_0024PF.Add(gridListInfo);
		}
	}

	public void _0024tZc(int _1)
	{
		_0024aH();
		_0024Zh(_1);
	}

	private void _0024aH()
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
				BattleActorChar battleActorChar = grid._0024jH();
				if (battleActorChar != null && !battleActorChar._0024QbC() && (item.SrcActor == null || item.SrcActor._0024kbC() == battleActorChar._0024kbC()))
				{
					battleActorChar._0024jcC(bufId, 0, -1, BufSrcType.BuffApply, item.SrcActor, item.SrcSkill, null, null);
					if (item.BufDir.HasValue && battleActorChar._0024rBC(bufId, item.SrcActor) is IActorBufWithDir actorBufWithDir)
					{
						actorBufWithDir._0024AgC(item.BufDir.Value);
					}
					battleActorChar._0024TEC();
					if (item.IsUnique)
					{
						break;
					}
				}
			}
		}
		m_owner._0024oyC()._0024AZc();
		_0024PF.Clear();
	}

	private void _0024TZc(int _1)
	{
		m_mapConfInfo = _0024xh(_1);
		m_maxX = m_mapConfInfo.Width;
		m_maxY = m_mapConfInfo.Height;
		m_grids = new BattleGrid[m_maxY, m_maxX];
		m_gridList.Clear();
		foreach (BattleGridInfo grid in m_mapConfInfo.Grids)
		{
			BattleGrid battleGrid = new BattleGrid(grid, _0024yh(grid.Y, grid.X));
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

	void IBattleCompMap._0024CaC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TZc
		this._0024TZc(_1);
	}

	private void _0024uZc(BattleActorBase _1, BattleGrid _1)
	{
		foreach (IActorBufOnCharacterMove item in _0024qF)
		{
			item._0024TGC(_1, _1);
		}
	}

	void IBattleCompMap._0024daC(BattleActorBase _1, BattleGrid _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uZc
		this._0024uZc(_1, _1);
	}

	private void _0024UZc(BattleActorBase _1)
	{
		foreach (IActorBufOnCharacterMove item in _0024qF)
		{
			item._0024UGC(_1);
		}
	}

	void IBattleCompMap._0024eaC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UZc
		this._0024UZc(_1);
	}

	private void _0024vZc()
	{
		m_preActionActorGrids.Clear();
		foreach (BattleActorChar item in m_owner._0024pyC()._0024NqC())
		{
			m_preActionActorGrids.Add(item, item._0024WbC());
		}
		foreach (IActorBufOnCharacterMove item2 in _0024qF)
		{
			item2._0024vGC();
		}
	}

	void IBattleCompMap._0024EaC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vZc
		this._0024vZc();
	}

	private BattleGrid _0024VZc(BattleActorBase _1)
	{
		if (m_preActionActorGrids.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	BattleGrid IBattleCompMap._0024faC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VZc
		return this._0024VZc(_1);
	}

	private void _0024wZc(BattleActorBase _1)
	{
		m_preActionActorGrids.set_Item(_1, _1._0024WbC());
	}

	void IBattleCompMap._0024FaC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wZc
		this._0024wZc(_1);
	}

	private void _0024WZc(BattleActorBase _1, bool _1)
	{
		foreach (IActorBufOnCharacterMove item in _0024qF)
		{
			item._0024uGC(_1, _1);
		}
	}

	void IBattleCompMap._0024DaC(BattleActorBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WZc
		this._0024WZc(_1, _1);
	}

	private void _0024xZc(IActorBufOnCharacterMove _1)
	{
		if (!_0024qF.Contains(_1))
		{
			_0024qF.Add(_1);
		}
	}

	void IBattleCompMap._0024gaC(IActorBufOnCharacterMove _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xZc
		this._0024xZc(_1);
	}

	private void _0024XZc(IActorBufOnCharacterMove _1)
	{
		_0024qF.Remove(_1);
	}

	void IBattleCompMap._0024GaC(IActorBufOnCharacterMove _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XZc
		this._0024XZc(_1);
	}

	private void _0024yZc()
	{
		foreach (BattleActorChar item in m_owner._0024pyC()._0024NqC())
		{
			if (item._0024LI() && item._0024PeC())
			{
				BattleGrid battleGrid = item._0024WbC();
				_0024vh(battleGrid);
			}
		}
	}

	void IBattleCompMap._0024haC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yZc
		this._0024yZc();
	}
}
