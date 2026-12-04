using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class QuadTreeLODSystem(IMatcher matcher) : ExecuteSystemBase<Game>(matcher), IInitializeSystem, ISystem, IResetable
{
	public class QuadTreeNode
	{
		public float2 Center;

		public float Size;

		public int Depth;

		public QuadTreeNode[] Children;

		public List<LODEntity> Entities = new List<LODEntity>();

		public bool IsLeaf => Children == null;

		public QuadTreeNode(float2 center, float size, int depth)
		{
			Center = center;
			Size = size;
			Depth = depth;
		}

		public void Subdivide(int maxDepth)
		{
			if (Depth < maxDepth)
			{
				Children = new QuadTreeNode[4];
				float size = Size * 0.5f;
				float num = Size * 0.25f;
				Children[0] = new QuadTreeNode(new float2(Center.x - num, Center.y + num), size, Depth + 1);
				Children[1] = new QuadTreeNode(new float2(Center.x + num, Center.y + num), size, Depth + 1);
				Children[2] = new QuadTreeNode(new float2(Center.x - num, Center.y - num), size, Depth + 1);
				Children[3] = new QuadTreeNode(new float2(Center.x + num, Center.y - num), size, Depth + 1);
			}
		}
	}

	[Header("四叉树配置")]
	[SerializeField]
	private float _worldSize = 500f;

	[SerializeField]
	private int _maxDepth = 5;

	[SerializeField]
	private float _minNodeSize = 20f;

	[Header("LOD距离配置")]
	[SerializeField]
	private float _highLODDistance = 30f;

	[SerializeField]
	private float _mediumLODDistance = 60f;

	[SerializeField]
	private float _lowLODDistance = 100f;

	[Header("性能配置")]
	[SerializeField]
	private int _maxUpdatesPerFrame = 50;

	[SerializeField]
	private float _updateInterval = 0.2f;

	private QuadTreeNode _root;

	private Dictionary<uint, LODEntity> _allEntities = new Dictionary<uint, LODEntity>();

	private Queue<uint> _updateQueue = new Queue<uint>();

	private float _lastUpdateTime;

	private float2 _referencePosition;

	public override void Execute()
	{
		base.Execute();
		ProcessLODUpdates();
	}

	public void Initialize()
	{
		InitializeQuadTree();
	}

	public void Reset()
	{
	}

	private void InitializeQuadTree()
	{
		_root = new QuadTreeNode(float2.zero, _worldSize, 0);
		BuildQuadTree(_root);
	}

	private void BuildQuadTree(QuadTreeNode node)
	{
		if (node.Depth < _maxDepth && !(node.Size <= _minNodeSize))
		{
			node.Subdivide(_maxDepth);
			QuadTreeNode[] children = node.Children;
			foreach (QuadTreeNode node2 in children)
			{
				BuildQuadTree(node2);
			}
		}
	}

	public void AddEntity(uint id, float2 position, EntityLODType type)
	{
		LODEntity value = new LODEntity
		{
			ID = id,
			Position = position,
			Type = type,
			CurrentLOD = EntityLODLevel.Inactive,
			IsActive = false
		};
		_allEntities[id] = value;
		_updateQueue.Enqueue(id);
		InsertEntityIntoQuadTree(id);
	}

	public void RemoveEntity(uint id)
	{
		if (_allEntities.TryGetValue(id, out var _))
		{
			_allEntities.Remove(id);
		}
	}

	public void UpdateEntityPosition(uint id, float2 newPosition)
	{
		if (_allEntities.TryGetValue(id, out var value))
		{
			value.Position = newPosition;
			_allEntities[id] = value;
			InsertEntityIntoQuadTree(id);
			_updateQueue.Enqueue(id);
		}
	}

	private void InsertEntityIntoQuadTree(uint id)
	{
		if (_allEntities.TryGetValue(id, out var value))
		{
			QuadTreeNode quadTreeNode = _root;
			while (!quadTreeNode.IsLeaf)
			{
				int quadrant = GetQuadrant(quadTreeNode, value.Position);
				quadTreeNode = quadTreeNode.Children[quadrant];
			}
			quadTreeNode.Entities.Add(value);
		}
	}

	private int GetQuadrant(QuadTreeNode node, float2 position)
	{
		int num = 0;
		if (position.x > node.Center.x)
		{
			num |= 1;
		}
		if (position.y < node.Center.y)
		{
			num |= 2;
		}
		return num;
	}

	public void SetReferencePosition(float2 position)
	{
		_referencePosition = position;
	}

	private void ProcessLODUpdates()
	{
		int num = 0;
		while (_updateQueue.Count > 0 && num < _maxUpdatesPerFrame)
		{
			uint key = _updateQueue.Dequeue();
			if (_allEntities.TryGetValue(key, out var value))
			{
				UpdateEntityLOD(ref value);
				_allEntities[key] = value;
			}
			num++;
		}
	}

	private void UpdateEntityLOD(ref LODEntity entity)
	{
		float distance = math.distance(entity.Position, _referencePosition);
		EntityLODLevel entityLODLevel = CalculateEntityLODLevel(entity.Type, distance);
		if (entityLODLevel != entity.CurrentLOD)
		{
			entity.CurrentLOD = entityLODLevel;
			entity.IsActive = entityLODLevel != EntityLODLevel.Inactive;
			OnEntityLODLevelChanged(entity.ID, entity.CurrentLOD, entity.IsActive);
		}
	}

	private EntityLODLevel CalculateEntityLODLevel(EntityLODType type, float distance)
	{
		float num = distance * GetTypeDistanceFactor(type);
		if (num <= _highLODDistance)
		{
			return EntityLODLevel.High;
		}
		if (num <= _mediumLODDistance)
		{
			return EntityLODLevel.Medium;
		}
		if (num <= _lowLODDistance)
		{
			return EntityLODLevel.Low;
		}
		return EntityLODLevel.Inactive;
	}

	private float GetTypeDistanceFactor(EntityLODType type)
	{
		return 1f;
	}

	private void OnEntityLODLevelChanged(uint id, EntityLODLevel newLevel, bool isActive)
	{
		Debug.Log($"Entity {id} LOD changed to {newLevel}, Active: {isActive}");
	}

	private void OnDrawGizmos()
	{
		if (_root != null)
		{
			DrawQuadTreeGizmo(_root);
		}
	}

	private void DrawQuadTreeGizmo(QuadTreeNode node)
	{
		Gizmos.color = GetNodeColor(node);
		Gizmos.DrawWireCube(new Vector3(node.Center.x, 0f, node.Center.y), new Vector3(node.Size, 0f, node.Size));
		if (!node.IsLeaf)
		{
			QuadTreeNode[] children = node.Children;
			foreach (QuadTreeNode node2 in children)
			{
				DrawQuadTreeGizmo(node2);
			}
		}
	}

	private Color GetNodeColor(QuadTreeNode node)
	{
		if (node.IsLeaf)
		{
			if (node.Entities.Count > 0)
			{
				return Color.red;
			}
			return Color.green;
		}
		return Color.blue;
	}
}
