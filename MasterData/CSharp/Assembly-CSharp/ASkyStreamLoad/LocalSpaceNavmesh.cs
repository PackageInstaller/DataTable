using Pathfinding;
using UnityEngine;

namespace ASkyStreamLoad;

public class LocalSpaceNavmesh : MonoBehaviour
{
	public const string GraphNamePrefix = "localspace_";

	private Matrix4x4 _originalMatrix;

	public GameObject boneAnchor;

	public string graphName;

	public Bounds bounds;

	public float cellSize = 0.25f;

	public int cellPerTile = 16;

	public float agentRadius = 0.5f;

	public float agentHeight = 1.6f;

	public float agentMaxSlope = 45f;

	public float agentMaxClimb = 0.5f;

	public string FullGraphName => "localspace_" + graphName;

	public RecastGraph graph { get; private set; }

	private void Start()
	{
		_originalMatrix = transform.worldToLocalMatrix;
		transform.hasChanged = true;
		LoadBakedData();
	}

	private void Update()
	{
		Refresh();
	}

	private void OnDestroy()
	{
		ClearBakedData();
	}

	public void Refresh()
	{
		if (!AstarPath.BackgroundGraphWriteInProgress && graph != null && transform.hasChanged)
		{
			Matrix4x4 originalMatrix = _originalMatrix;
			originalMatrix = ((!(boneAnchor != null)) ? (transform.localToWorldMatrix * _originalMatrix) : (boneAnchor.transform.localToWorldMatrix * originalMatrix));
			graph.localGraphTransform.SetMatrix(originalMatrix);
			transform.hasChanged = false;
		}
	}

	public void ClearBakedData()
	{
		if (!((Object)(object)AstarPath.active == null) && graph != null)
		{
			PathFinder.RemoveLocalSpaceGraph(graph);
		}
	}

	public void AddGraph()
	{
		if ((Object)(object)AstarPath.active == null || AstarPath.DeferGraphAction(() =>
		{
			if (this != null)
			{
				AddGraph();
			}
		}))
		{
			return;
		}
		if (graph == null)
		{
			NavGraph[] graphs = AstarPath.active.data.graphs;
			foreach (NavGraph navGraph in graphs)
			{
				if (navGraph is RecastGraph recastGraph && !(navGraph.name != FullGraphName))
				{
					graph = recastGraph;
					break;
				}
			}
			if (graph == null)
			{
				RecastGraph recastGraph2 = (graph = AstarPath.active.data.AddGraph<RecastGraph>());
			}
		}
		graph.forcedBoundsCenter = bounds.center;
		graph.forcedBoundsSize = bounds.size;
		graph.name = FullGraphName;
		graph.cellSize = cellSize;
		graph.editorTileSize = cellPerTile;
		graph.walkableHeight = agentHeight;
		graph.walkableClimb = agentMaxClimb;
		graph.maxSlope = agentMaxSlope;
		graph.characterRadius = agentRadius;
		graph.enableNavmeshCutting = false;
		graph.collectionSettings.rasterizeMeshes = true;
		graph.collectionSettings.rasterizeTerrain = false;
		graph.collectionSettings.rasterizeTrees = false;
		graph.collectionSettings.rasterizeColliders = false;
		graph.useLocalSpace = true;
	}

	public void LoadBakedData()
	{
		if (!AstarPath.DeferGraphAction(() =>
		{
			if (this != null)
			{
				LoadBakedData();
			}
		}))
		{
			AddGraph();
			if (graph != null)
			{
				Refresh();
				Vector3 size = bounds.size;
				int num = (int)(size.x / cellSize + 0.5f);
				int num2 = (int)(size.z / cellSize + 0.5f);
				Vector2Int vector2Int = new Vector2Int(Mathf.Max(0, (num + cellPerTile - 1) / cellPerTile), Mathf.Max(0, (num2 + cellPerTile - 1) / cellPerTile));
				BlockMeta meta = new BlockMeta
				{
					TileCountX = vector2Int.x,
					TileCountZ = vector2Int.y,
					TileSizeX = (float)graph.editorTileSize * graph.cellSize,
					TileSizeZ = (float)graph.editorTileSize * graph.cellSize,
					Version = 2
				};
				PathFinder.AddLocalSpaceGraph(graph.graphIndex, meta, graphName);
			}
		}
	}
}
