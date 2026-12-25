using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using _0024b;
using BlackJack.ConfigData;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common.Components.Base;

public sealed class MajorBattleFieldMap
{
	[CompilerGenerated]
	private int _0024qnb;

	[CompilerGenerated]
	private int _0024Qnb;

	[CompilerGenerated]
	private int _0024rnb;

	[CompilerGenerated]
	private int _0024Rnb;

	private readonly MajorBattleFieldRunInfo _0024snb;

	private Func<MajorBattleFieldRunInfo> _0024Snb;

	private readonly MajorBattleFieldMapGrid[,] _0024tnb;

	private readonly Dictionary<int, MajorBattleFieldMapGrid> _0024Tnb;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024qnb;
		}
		[CompilerGenerated]
		private set
		{
			_0024qnb = value;
		}
	}

	public int MapId
	{
		[CompilerGenerated]
		get
		{
			return _0024Qnb;
		}
		[CompilerGenerated]
		private set
		{
			_0024Qnb = value;
		}
	}

	public int Width
	{
		[CompilerGenerated]
		get
		{
			return _0024rnb;
		}
		[CompilerGenerated]
		private set
		{
			_0024rnb = value;
		}
	}

	public int Height
	{
		[CompilerGenerated]
		get
		{
			return _0024Rnb;
		}
		[CompilerGenerated]
		private set
		{
			_0024Rnb = value;
		}
	}

	public bool IsCurrent
	{
		get
		{
			if (_0024Snb != null)
			{
				return _0024snb == _0024Snb();
			}
			return false;
		}
	}

	private MajorBattleFieldMap(MajorBattleFieldRunInfo p1, Func<MajorBattleFieldRunInfo> p2, int p3, int p4, int p5)
	{
		EntryId = p1.EntryId;
		MapId = p3;
		Width = p4;
		Height = p5;
		_0024snb = p1;
		_0024Snb = p2;
		_0024tnb = new MajorBattleFieldMapGrid[p5, p4];
		_0024Tnb = new Dictionary<int, MajorBattleFieldMapGrid>();
	}

	public MajorBattleFieldMapGrid _0024yAc(int p1)
	{
		if (!IsCurrent || !_0024Tnb.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public MajorBattleFieldMapGrid _0024YAc(int p1, int p2)
	{
		if (!IsCurrent || p1 < 0 || p1 >= Width || p2 < 0 || p2 >= Height)
		{
			return null;
		}
		return _0024tnb[p2, p1];
	}

	public bool _0024zAc(int p1, List<int> p2, out MajorBattleFieldPathInfo p3, out int p4)
	{
		p3 = null;
		if (!_0024ZAc(out p4))
		{
			return false;
		}
		if (!_0024snb.Teams.TryGetValue(p1, out var value))
		{
			p4 = 16207;
			return false;
		}
		if (!value.IsDeployed || !_0024snb.Grids.ContainsKey(value.GridId))
		{
			p4 = 16209;
			return false;
		}
		return _0024Fbc(_0024snb, p1, p2, out p3, out p4);
	}

	private bool _0024ZAc(out int p1)
	{
		p1 = 0;
		if (!IsCurrent)
		{
			p1 = 16204;
			return false;
		}
		return true;
	}

	internal void _0024abc()
	{
		_0024Snb = null;
	}

	internal static bool _0024Abc(MajorBattleFieldRunInfo p1, Func<MajorBattleFieldRunInfo> p2, out MajorBattleFieldMap p3, out int p4)
	{
		p3 = null;
		p4 = 0;
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ((p1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId));
		if (configDataMajorBattleFieldEntryInfo == null || p1 == null || p2 == null || configDataMajorBattleFieldEntryInfo.ID <= 0 || configDataMajorBattleFieldEntryInfo.MapId <= 0 || configDataMajorBattleFieldEntryInfo.MapGridCountX <= 0 || configDataMajorBattleFieldEntryInfo.MapGridCountY <= 0 || (long)configDataMajorBattleFieldEntryInfo.MapGridCountX * (long)configDataMajorBattleFieldEntryInfo.MapGridCountY > 65534)
		{
			p4 = 16201;
			return false;
		}
		MajorBattleFieldMap majorBattleFieldMap = new MajorBattleFieldMap(p1, p2, configDataMajorBattleFieldEntryInfo.MapId, configDataMajorBattleFieldEntryInfo.MapGridCountX, configDataMajorBattleFieldEntryInfo.MapGridCountY);
		foreach (MajorBattleFieldGridInfo item in p1.Grids.Values.OrderBy((MajorBattleFieldGridInfo majorBattleFieldGridInfo) => majorBattleFieldGridInfo.GridId))
		{
			ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(item.GridId);
			if (configDataMajorBattleFieldMapGridInfo == null || configDataMajorBattleFieldMapGridInfo.MapId != configDataMajorBattleFieldEntryInfo.MapId || configDataMajorBattleFieldMapGridInfo.X < 0 || configDataMajorBattleFieldMapGridInfo.X >= majorBattleFieldMap.Width || configDataMajorBattleFieldMapGridInfo.Y < 0 || configDataMajorBattleFieldMapGridInfo.Y >= majorBattleFieldMap.Height || majorBattleFieldMap._0024tnb[configDataMajorBattleFieldMapGridInfo.Y, configDataMajorBattleFieldMapGridInfo.X] != null)
			{
				p4 = 16201;
				return false;
			}
			MajorBattleFieldMapGrid majorBattleFieldMapGrid = new MajorBattleFieldMapGrid
			{
				GridId = item.GridId,
				Location = new Grid2D(configDataMajorBattleFieldMapGridInfo.X, configDataMajorBattleFieldMapGridInfo.Y),
				State = item
			};
			majorBattleFieldMap._0024tnb[configDataMajorBattleFieldMapGridInfo.Y, configDataMajorBattleFieldMapGridInfo.X] = majorBattleFieldMapGrid;
			majorBattleFieldMap._0024Tnb.Add(item.GridId, majorBattleFieldMapGrid);
		}
		p3 = majorBattleFieldMap;
		return true;
	}

	internal static bool _0024bbc(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldRouteInfo(p1);
		if (configDataMajorBattleFieldRouteInfo == null)
		{
			p3 = 16201;
			return false;
		}
		ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(configDataMajorBattleFieldRouteInfo.FromGridId);
		ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo2 = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(configDataMajorBattleFieldRouteInfo.ToGridId);
		if (configDataMajorBattleFieldMapGridInfo == null || configDataMajorBattleFieldMapGridInfo2 == null || configDataMajorBattleFieldMapGridInfo.MapId != configDataMajorBattleFieldRouteInfo.MapId || configDataMajorBattleFieldMapGridInfo2.MapId != configDataMajorBattleFieldRouteInfo.MapId || configDataMajorBattleFieldMapGridInfo.ID == configDataMajorBattleFieldMapGridInfo2.ID || (configDataMajorBattleFieldMapGridInfo.X != configDataMajorBattleFieldMapGridInfo2.X && configDataMajorBattleFieldMapGridInfo.Y != configDataMajorBattleFieldMapGridInfo2.Y))
		{
			p3 = 16201;
			return false;
		}
		long num = Math.Abs((long)configDataMajorBattleFieldMapGridInfo.X - (long)configDataMajorBattleFieldMapGridInfo2.X) + Math.Abs((long)configDataMajorBattleFieldMapGridInfo.Y - (long)configDataMajorBattleFieldMapGridInfo2.Y);
		if (num <= 0 || num > int.MaxValue)
		{
			p3 = 16201;
			return false;
		}
		p2 = (int)num;
		return true;
	}

	internal static bool _0024Bbc(MajorBattleFieldRunInfo p1, out int p2, int p3 = 0)
	{
		p2 = 0;
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId);
		HashSet<string> hashSet = new HashSet<string>();
		Dictionary<int, MajorBattleFieldRouteConnectivityConfig>.KeyCollection keys = p1.Routes.Keys;
		IEnumerable<int> second;
		if (p3 != 0)
		{
			IEnumerable<int> enumerable = new int[1] { p3 };
			second = enumerable;
		}
		else
		{
			second = Enumerable.Empty<int>();
		}
		foreach (int item in from result in keys.Concat(second)
			orderby result
			select result)
		{
			ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldRouteInfo(item);
			if (!_0024bbc(item, out var _, out p2))
			{
				return false;
			}
			if (configDataMajorBattleFieldRouteInfo.MapId != configDataMajorBattleFieldEntryInfo.MapId || !p1.Grids.ContainsKey(configDataMajorBattleFieldRouteInfo.FromGridId) || !p1.Grids.ContainsKey(configDataMajorBattleFieldRouteInfo.ToGridId) || configDataMajorBattleFieldRouteInfo.Direction < MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Both || configDataMajorBattleFieldRouteInfo.Direction > MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_ToFrom)
			{
				p2 = 16201;
				return false;
			}
			ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(configDataMajorBattleFieldRouteInfo.FromGridId);
			ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo2 = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(configDataMajorBattleFieldRouteInfo.ToGridId);
			int num = Math.Sign(configDataMajorBattleFieldMapGridInfo2.X - configDataMajorBattleFieldMapGridInfo.X);
			int num2 = Math.Sign(configDataMajorBattleFieldMapGridInfo2.Y - configDataMajorBattleFieldMapGridInfo.Y);
			if (!hashSet.Add(configDataMajorBattleFieldMapGridInfo.ID + ":" + num + ":" + num2) || !hashSet.Add(configDataMajorBattleFieldMapGridInfo2.ID + ":" + -num + ":" + -num2))
			{
				p2 = 16221;
				return false;
			}
		}
		return true;
	}

	internal static bool _0024cbc(MajorBattleFieldRunInfo p1, int p2, out int p3, out int p4)
	{
		p3 = 0;
		p4 = 0;
		if (!p1.Teams.TryGetValue(p2, out var value))
		{
			p4 = 16207;
			return false;
		}
		long num = (long)ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId).BaseMoveCost + (long)value.ExtraMoveCost;
		if (num < 0 || num > int.MaxValue)
		{
			p4 = 16220;
			return false;
		}
		p3 = (int)num;
		return true;
	}

	public bool _0024Cbc(int p1, int p2, out MajorBattleFieldPathInfo p3, out int p4)
	{
		p3 = null;
		if (!_0024ZAc(out p4))
		{
			return false;
		}
		if (!_0024fbc(_0024snb, p1, out var p5, out p4))
		{
			return false;
		}
		return _0024gbc(_0024snb, p1, p2, p5, out p3, out p4);
	}

	public bool _0024dbc(int p1, out List<MajorBattleFieldReachableGridInfo> p2, out int p3)
	{
		p2 = null;
		if (!_0024ZAc(out p3) || !_0024fbc(_0024snb, p1, out var p4, out p3))
		{
			return false;
		}
		p2 = new List<MajorBattleFieldReachableGridInfo>();
		foreach (int item in _0024snb.Grids.Keys.OrderBy((int result) => result))
		{
			if (!_0024gbc(_0024snb, p1, item, p4, out var p5, out var p6))
			{
				if (p6 != 16211 && p6 != 16212)
				{
					p2 = null;
					p3 = p6;
					return false;
				}
			}
			else
			{
				p2.Add(new MajorBattleFieldReachableGridInfo
				{
					GridId = item,
					Location = p5.PathLocations.Last(),
					PathGridCount = p5.PathGridCount,
					PathCost = p5.PathCost,
					RequiresBattle = p5.RequiresBattle
				});
			}
		}
		return true;
	}

	private IEnumerable<Tuple<int, int, int>> _0024Dbc(MajorBattleFieldRunInfo p1)
	{
		foreach (KeyValuePair<int, MajorBattleFieldRouteConnectivityConfig> item in p1.Routes.OrderBy((KeyValuePair<int, MajorBattleFieldRouteConnectivityConfig> keyValuePair) => keyValuePair.Key))
		{
			ConfigDataMajorBattleFieldRouteInfo configDataMajorBattleFieldRouteInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldRouteInfo(item.Key);
			if (_0024bbc(item.Key, out var p2, out var _))
			{
				if ((item.Value == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Both || item.Value == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_FromTo) && p1.Grids.get_Item(configDataMajorBattleFieldRouteInfo.FromGridId).Owner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player)
				{
					yield return Tuple.Create(configDataMajorBattleFieldRouteInfo.FromGridId, configDataMajorBattleFieldRouteInfo.ToGridId, p2);
				}
				if ((item.Value == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Both || item.Value == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_ToFrom) && p1.Grids.get_Item(configDataMajorBattleFieldRouteInfo.ToGridId).Owner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player)
				{
					yield return Tuple.Create(configDataMajorBattleFieldRouteInfo.ToGridId, configDataMajorBattleFieldRouteInfo.FromGridId, p2);
				}
			}
		}
	}

	private static bool _0024ebc(List<DJNode> p1, int p2, int p3, int p4)
	{
		if (p4 <= 0 || (long)p1.Count + (long)p4 - 1 > 65534)
		{
			return false;
		}
		int num = p2;
		for (int i = 1; i < p4; i++)
		{
			DJNode dJNode = new DJNode(p1.Count + 1, new List<DJLink>());
			p1.Add(dJNode);
			p1.get_Item(num - 1).AddLink(new DJLink(num, dJNode.m_id, 1));
			num = dJNode.m_id;
		}
		p1.get_Item(num - 1).AddLink(new DJLink(num, p3, 1));
		return true;
	}

	private static int _0024Ebc(int p1, int p2)
	{
		while (p2 != 0)
		{
			int num = p1 % p2;
			p1 = p2;
			p2 = num;
		}
		return p1;
	}

	private bool _0024fbc(MajorBattleFieldRunInfo p1, int p2, out _0024f p3, out int p4)
	{
		p3 = null;
		if (!_0024cbc(p1, p2, out var p5, out p4) || !_0024Bbc(p1, out p4))
		{
			return false;
		}
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = p1.Teams.get_Item(p2);
		if (!majorBattleFieldTeamInfo.IsDeployed || !p1.Grids.ContainsKey(majorBattleFieldTeamInfo.GridId))
		{
			p4 = 16209;
			return false;
		}
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId);
		if (configDataMajorBattleFieldEntryInfo.FriendlyGridMoveCost <= 0 || configDataMajorBattleFieldEntryInfo.EnemyGridMoveCost <= 0)
		{
			p4 = 16201;
			return false;
		}
		_0024f obj = new _0024f
		{
			StartGridId = majorBattleFieldTeamInfo.GridId
		};
		int num = _0024Ebc(configDataMajorBattleFieldEntryInfo.FriendlyGridMoveCost, configDataMajorBattleFieldEntryInfo.EnemyGridMoveCost);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in p1.Grids.Keys.OrderBy((int result) => result))
		{
			obj.GridIdToNodeId.Add(item, obj.GridIdToNodeId.Count + 1);
		}
		List<DJNode> p6 = obj.GridIdToNodeId.Values.Select((int p7) => new DJNode(p7, new List<DJLink>())).ToList();
		List<Tuple<int, int, int>> list = _0024Dbc(p1).ToList();
		foreach (Tuple<int, int, int> item2 in list)
		{
			if (!_0024ebc(p6, obj.GridIdToNodeId.get_Item(item2.Item1), obj.GridIdToNodeId.get_Item(item2.Item2), item2.Item3))
			{
				p4 = 16201;
				return false;
			}
		}
		Dijkstra dijkstra = new Dijkstra();
		dijkstra.Initialize(p6);
		foreach (KeyValuePair<int, int> item3 in obj.GridIdToNodeId)
		{
			if (item3.Key == majorBattleFieldTeamInfo.GridId)
			{
				dictionary.Add(item3.Key, 0);
				continue;
			}
			List<DJNode> list2 = dijkstra.FindPath(obj.GridIdToNodeId.get_Item(majorBattleFieldTeamInfo.GridId), item3.Value);
			if (list2 != null && list2.Count > 0)
			{
				dictionary.Add(item3.Key, list2.Count - 1);
			}
		}
		List<DJNode> list3 = obj.GridIdToNodeId.Values.Select((int p7) => new DJNode(p7, new List<DJLink>())).ToList();
		foreach (Tuple<int, int, int> item4 in list)
		{
			if (dictionary.TryGetValue(item4.Item1, out var value) && (long)value + (long)item4.Item3 <= p5)
			{
				int num2 = ((p1.Grids.get_Item(item4.Item2).Owner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player) ? configDataMajorBattleFieldEntryInfo.FriendlyGridMoveCost : configDataMajorBattleFieldEntryInfo.EnemyGridMoveCost);
				long num3 = (long)item4.Item3 * (long)num2 / num;
				if (num3 > int.MaxValue || !_0024ebc(list3, obj.GridIdToNodeId.get_Item(item4.Item1), obj.GridIdToNodeId.get_Item(item4.Item2), (int)num3))
				{
					p4 = 16201;
					return false;
				}
			}
		}
		obj.NodeIdToGridId = new int[list3.Count + 1];
		foreach (KeyValuePair<int, int> item5 in obj.GridIdToNodeId)
		{
			obj.NodeIdToGridId[item5.Value] = item5.Key;
		}
		obj.Pathfinder = new Dijkstra();
		obj.Pathfinder.Initialize(list3);
		p3 = obj;
		return true;
	}

	private bool _0024Fbc(MajorBattleFieldRunInfo p1, int p2, List<int> p3, out MajorBattleFieldPathInfo p4, out int p5)
	{
		p4 = null;
		if (!_0024cbc(p1, p2, out var p6, out p5))
		{
			return false;
		}
		if (p3 == null || p3.Count < 2 || p3.get_Item(0) != p1.Teams.get_Item(p2).GridId || p3.Distinct().Count() != p3.Count || p3.Any((int key) => !p1.Grids.ContainsKey(key)))
		{
			p5 = 16211;
			return false;
		}
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1.EntryId);
		if (!_0024Bbc(p1, out p5))
		{
			return false;
		}
		if (configDataMajorBattleFieldEntryInfo.FriendlyGridMoveCost <= 0 || configDataMajorBattleFieldEntryInfo.EnemyGridMoveCost <= 0)
		{
			p5 = 16201;
			return false;
		}
		Dictionary<Tuple<int, int>, int> dictionary = _0024Dbc(p1).ToDictionary((Tuple<int, int, int> tuple) => Tuple.Create(tuple.Item1, tuple.Item2), (Tuple<int, int, int> tuple) => tuple.Item3);
		long num = 0L;
		long num2 = 0L;
		for (int num3 = 1; num3 < p3.Count; num3++)
		{
			if (!dictionary.TryGetValue(Tuple.Create(p3.get_Item(num3 - 1), p3.get_Item(num3)), out var value))
			{
				p5 = 16211;
				return false;
			}
			num += value;
			num2 += (long)value * (long)((p1.Grids.get_Item(p3.get_Item(num3)).Owner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player) ? configDataMajorBattleFieldEntryInfo.FriendlyGridMoveCost : configDataMajorBattleFieldEntryInfo.EnemyGridMoveCost);
		}
		if (num > p6)
		{
			p5 = 16212;
			return false;
		}
		if (num2 >= 9999999)
		{
			p5 = 16220;
			return false;
		}
		int target = p3.Last();
		p4 = new MajorBattleFieldPathInfo
		{
			PathGridIds = new List<int>(p3),
			PathGridCount = (int)num,
			PathCost = (int)num2,
			RequiresBattle = (p1.Grids.get_Item(target).Owner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy || p1.Enemies.Values.Any((MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo) => !majorBattleFieldEnemyInfo.IsDefeated && majorBattleFieldEnemyInfo.GridId == target)),
			PathLocations = (from p7 in p3
				select ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(p7) into configDataMajorBattleFieldMapGridInfo
				select new Grid2D(configDataMajorBattleFieldMapGridInfo.X, configDataMajorBattleFieldMapGridInfo.Y)).ToList()
		};
		return true;
	}

	private bool _0024gbc(MajorBattleFieldRunInfo p1, int p2, int p3, _0024f p4, out MajorBattleFieldPathInfo p5, out int p6)
	{
		p5 = null;
		p6 = 0;
		if (!p4.GridIdToNodeId.ContainsKey(p3))
		{
			p6 = 16211;
			return false;
		}
		if (p3 == p4.StartGridId)
		{
			p5 = new MajorBattleFieldPathInfo
			{
				PathGridIds = new List<int> { p3 },
				PathLocations = new List<Grid2D> { _0024Tnb.get_Item(p3).Location }
			};
			return true;
		}
		List<DJNode> list = p4.Pathfinder.FindPath(p4.GridIdToNodeId.get_Item(p4.StartGridId), p4.GridIdToNodeId.get_Item(p3));
		if (list == null || list.Count == 0)
		{
			p6 = 16211;
			return false;
		}
		return _0024Fbc(p1, p2, (from dJNode in list
			select p4.NodeIdToGridId[dJNode.m_id] into num
			where num != 0
			select num).ToList(), out p5, out p6);
	}
}
