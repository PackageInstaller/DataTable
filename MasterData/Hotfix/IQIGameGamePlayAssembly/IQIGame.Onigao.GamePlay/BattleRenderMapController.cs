using System.Collections.Generic;
using System.Threading;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderMapController : BattleRenderBaseController
{
	private int width;

	private int height;

	private BattleMapNode[,] nodes;

	private readonly List<LVector2Int> _unitHold = new List<LVector2Int>();

	private static LFloat CellWidth => BattleMapHelper.CellWidth;

	private static LFloat Sqrt3 => BattleMapHelper.Sqrt3;

	public LVector2 startPos { get; private set; }

	public LFloat radius { get; private set; }

	public BattleMapNode[,] Map => nodes;

	protected override UniTask OnInitialize(CancellationToken loadingCancel)
	{
		InitializeMap();
		return base.OnInitialize(loadingCancel);
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		ClearMap();
		base.OnBeforeRestart(result);
	}

	protected override UniTask OnAfterRestart(BattleEnterPOD result, CancellationToken cancel)
	{
		InitializeMap();
		return base.OnAfterRestart(result, cancel);
	}

	private void InitializeMap()
	{
		CfgBattleScene cfgBattleScene = TableCenter.battleScene.Get(ctrl.data.sceneId);
		BattleSceneConfig sceneConfig = BattleSceneGlobal.GetSceneConfig(cfgBattleScene.BattleSceneFile);
		if (sceneConfig == null)
		{
			LogicLog.LogError("BattleMapViewController::Initialize 场景配置不存在," + cfgBattleScene.BattleSceneFile);
		}
		radius = new LFloat(isUseRawVal: true, sceneConfig.radius);
		LFloat lFloat = radius * radius;
		int num = (radius.ToInt() + 1) * 2;
		startPos = new LVector2(-((float)num / 2f).ToLFloat(), -((float)num / 2f).ToLFloat());
		bool flag = sceneConfig.map.Count > 0 && sceneConfig.map.get_Item(0).nodes.Count > 0;
		width = (flag ? sceneConfig.map.Count : (num / (3 * CellWidth) + 1).Ceil().ToLFloat().ToInt());
		height = (flag ? sceneConfig.map.get_Item(0).nodes.Count : (num / (Sqrt3 * CellWidth / 2) + 1).Ceil().ToLFloat().ToInt());
		nodes = new BattleMapNode[width, height];
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				BattleMapNode battleMapNode = new BattleMapNode(i, j, MapToWorldPos(new LVector2Int(i, j)));
				nodes[i, j] = battleMapNode;
				if (flag ? (!sceneConfig.map.get_Item(i).nodes.get_Item(j)) : (battleMapNode.worldPos.sqrMagnitude > lFloat))
				{
					BattleMapHelper.SetMapNodeObstruct(battleMapNode, EBattleMapObstructType.OutSide, obstruct: true, 0);
				}
			}
		}
	}

	public void RefreshUnitObstacles()
	{
		BattleMapNode[,] array = nodes;
		int upperBound = array.GetUpperBound(0);
		int upperBound2 = array.GetUpperBound(1);
		for (int i = array.GetLowerBound(0); i <= upperBound; i++)
		{
			for (int j = array.GetLowerBound(1); j <= upperBound2; j++)
			{
				BattleMapHelper.SetMapNodeObstruct(array[i, j], EBattleMapObstructType.Role, obstruct: false, 0);
			}
		}
		foreach (UnitView unit in ctrl.data.units)
		{
			if (!unit.disposed && !unit.IsDead() && unit.unitType != EUnitType.Totem && (unit.GetComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent)?.GetProperty<int>(ECustomProperty.ForbidSelect) ?? 0) <= 0)
			{
				_unitHold.Clear();
				SetObstruct(unit.GetPos(), unit.radius.ToLFloat(), _unitHold, unit.guid);
			}
		}
		_unitHold.Clear();
	}

	private void SetObstruct(LVector2 worldPos, LFloat worldRadius, List<LVector2Int> list, int obstructUnitID)
	{
		LVector2Int lVector2Int = WorldToMapPos(worldPos);
		int range = WorldToMapLength(worldRadius);
		LFloat lFloat = worldRadius * worldRadius;
		List<LVector2Int> list2 = ListPool<LVector2Int>.Get();
		BattleMapHelper.GetNeighborCoor(lVector2Int, list2, range);
		if (!list2.Contains(lVector2Int))
		{
			list2.Add(lVector2Int);
		}
		for (int i = 0; i < list2.Count; i++)
		{
			LVector2Int lVector2Int2 = list2.get_Item(i);
			if (!list.Contains(lVector2Int2) && BattleMapHelper.GetMapUsable(nodes, obstructUnitID, lVector2Int2.x, lVector2Int2.y, out var _) && (MapToWorldPos(lVector2Int2) - worldPos).sqrMagnitude <= lFloat)
			{
				list.Add(lVector2Int2);
				SetMapNodeObstruct(lVector2Int2, EBattleMapObstructType.Role, obstruct: true, obstructUnitID);
			}
		}
		ListPool<LVector2Int>.Put(list2);
	}

	private void SetMapNodeObstruct(LVector2Int pos, EBattleMapObstructType type, bool obstruct, int unitID)
	{
		if (pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height)
		{
			BattleMapHelper.SetMapNodeObstruct(nodes[pos.x, pos.y], type, obstruct, unitID);
		}
	}

	public bool FindPath(LVector2 worldStart, LVector2 worldEnd, LFloat worldRadius, int obstructID, List<LVector2Int> path, LFloat maxStartDistance, LFloat maxEndDistance)
	{
		return BattleMapHelper.FindPath(nodes, startPos, worldStart, worldEnd, worldRadius, obstructID, path, maxStartDistance, maxEndDistance);
	}

	public LVector2Int WorldToMapPos(LVector2 worldPos)
	{
		return BattleMapHelper.WorldToMapPos(worldPos, startPos);
	}

	public LVector2 MapToWorldPos(LVector2Int mapPos)
	{
		return BattleMapHelper.MapToWorldPos(mapPos, startPos);
	}

	private int WorldToMapLength(LFloat worldLength)
	{
		return BattleMapHelper.WorldToMapLength(worldLength);
	}

	private void ClearMap()
	{
		nodes = null;
		width = (height = 0);
		_unitHold.Clear();
	}

	protected override void OnDispose()
	{
		ClearMap();
		base.OnDispose();
	}
}
