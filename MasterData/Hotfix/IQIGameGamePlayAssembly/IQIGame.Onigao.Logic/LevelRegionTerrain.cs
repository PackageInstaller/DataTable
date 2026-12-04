using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using RecastUnity;

namespace IQIGame.Onigao.Logic;

public class LevelRegionTerrain : IDisposable
{
	private const int DefaultHeroHalfWidth = 50;

	private const int DefaultHalfHeight = 150;

	private const int MaxObstacleRequestNum = 64;

	protected float[] sharedStartPos = new float[3];

	protected float[] sharedEndPos = new float[3];

	protected float[] sharedRealEndPos = new float[3];

	protected float[] smoothPath = new float[768];

	protected float[] sharedCenter = new float[3];

	protected float[] sharedHalfExtents = new float[3];

	private RectLogic _bounds2D;

	private float _heightRange;

	private FixedQuadTree<LevelEntity> _lgEntityQuadTree;

	private FixedBVHTree2D<LevelEntity> _lgEntityBVHTree;

	private int _regionCid;

	private int _addOrRemoveObstacleReqNum;

	public float[] halfExtents { get; } = new float[3] { 0.5f, 1.5f, 0.5f };

	public RectLogic bounds2D => _bounds2D;

	public float heightRange => _heightRange;

	public IntPtr NavMeshScene { get; private set; }

	public LevelRegionTerrain(int regionCid)
	{
		_regionCid = regionCid;
	}

	public void Init()
	{
		float[] array = new float[3];
		float[] array2 = new float[3];
		_bounds2D = default;
		_heightRange = 0f;
		NavMeshScene = LogicHelper.InitNavMesh(_regionCid);
		if (!(NavMeshScene == IntPtr.Zero) && RecastDll.RecastGetBounds(NavMeshScene, array, array2) == 0)
		{
			Vector2Logic vector2Logic = new Vector2Logic(0f - array2[0], array[2]) * 100f;
			Vector2Logic size = new Vector2Logic(0f - array[0], array2[2]) * 100f - vector2Logic;
			_heightRange = (array2[1] - array[1]) * 100f;
			_bounds2D = new RectLogic(vector2Logic, size);
			_lgEntityQuadTree = new FixedQuadTree<LevelEntity>(_bounds2D);
			_lgEntityBVHTree = new FixedBVHTree2D<LevelEntity>(FixedBVHBounds2D.FromRect(_bounds2D));
		}
	}

	public bool FindNearestPoint(Vector3Logic startPos, out Vector3Logic realEndPos, int searchHalfHeight = 150, int searchHalfWidth = 50)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			realEndPos = Vector3Logic.zero;
			return false;
		}
		ForceUpdateObstacles();
		LgRecastUtility.PosInCM2RecastPos(startPos, sharedStartPos);
		sharedHalfExtents[0] = (float)searchHalfWidth / 100f;
		sharedHalfExtents[1] = (float)searchHalfHeight / 100f;
		sharedHalfExtents[2] = sharedHalfExtents[0];
		int num = RecastDll.RecastFindNearestPoint(NavMeshScene, sharedHalfExtents, sharedStartPos, sharedRealEndPos);
		if (num < 0)
		{
			realEndPos = Vector3Logic.zero;
			LogicLog.LogWarning($"<color=#FF8040>Recast FindNearestPoint failed, result: {num}, targetPos: {startPos}</color>");
			return false;
		}
		realEndPos = LgRecastUtility.RecastPos2PosInCM(sharedRealEndPos);
		return true;
	}

	public bool FindRandomPointAroundCircle(Vector3Logic centerPos, int radius, out Vector3Logic realEndPos)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			realEndPos = Vector3Logic.zero;
			return false;
		}
		ForceUpdateObstacles();
		float num = LgLevelConvertUtil.LevelDistanceToMeter(radius);
		LgRecastUtility.PosInCM2RecastPos(centerPos, sharedStartPos);
		int num2 = RecastDll.RecastFindRandomPointAroundCircle(NavMeshScene, halfExtents, sharedStartPos, num, sharedRealEndPos);
		if (num2 < 0)
		{
			realEndPos = Vector3Logic.zero;
			LogicLog.LogWarning($"<color=#FF8040>Recast FindRandomPointAroundCircle failed, result: {num2}, centerPos: {centerPos}, radius: {radius}</color>");
			return false;
		}
		realEndPos = LgRecastUtility.RecastPos2PosInCM(sharedRealEndPos);
		return true;
	}

	public bool TryMove(Vector3Logic startPos, Vector3Logic endPos, out Vector3Logic realEndPos)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			realEndPos = Vector3Logic.zero;
			return false;
		}
		ForceUpdateObstacles();
		LgRecastUtility.PosInCM2RecastPos(startPos, sharedStartPos);
		LgRecastUtility.PosInCM2RecastPos(endPos, sharedEndPos);
		int num = RecastDll.RecastTryMove(NavMeshScene, halfExtents, sharedStartPos, sharedEndPos, sharedRealEndPos);
		realEndPos = LgRecastUtility.RecastPos2PosInCM(sharedRealEndPos);
		return num >= 0;
	}

	public bool CanReach(Vector3Logic startPos, Vector3Logic targetPos)
	{
		Vector3Logic realEndPos;
		return TryMove(startPos, targetPos, out realEndPos);
	}

	public int FindPath(Vector3Logic startPos, Vector3Logic targetPos, List<float> result)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			return -1;
		}
		if (result == null || result.Count > 0)
		{
			LogicLog.LogFatal("参数result非法。必须传入一个 != null 的，Count == 0 的List。");
			return -1;
		}
		ForceUpdateObstacles();
		LgRecastUtility.PosInCM2RecastPos(startPos, sharedStartPos);
		LgRecastUtility.PosInCM2RecastPos(targetPos, sharedEndPos);
		int num = RecastDll.RecastFindFollow(NavMeshScene, halfExtents, sharedStartPos, sharedEndPos, smoothPath);
		for (int i = 0; i < num * 3; i++)
		{
			result.Add(smoothPath[i]);
		}
		return num;
	}

	public uint AddObstacle(Vector3Logic position, Vector3Logic dir, ObstacleInfo info, int agentSpeed)
	{
		if (info == null || info.invalid || info.isClient)
		{
			return 0u;
		}
		if (info.isStatic)
		{
			if (_addOrRemoveObstacleReqNum >= 64)
			{
				ForceUpdateObstacles();
				_addOrRemoveObstacleReqNum = 0;
			}
			uint result = ((!info.isCapsule) ? AddRectObstacle(position, dir, info) : AddCapsuleObstacle(position, info));
			_addOrRemoveObstacleReqNum++;
			return result;
		}
		return (uint)AddAgent(position, info, agentSpeed);
	}

	private uint AddRectObstacle(Vector3Logic position, Vector3Logic dir, ObstacleInfo info)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			return 0u;
		}
		uint obstacleId = 0u;
		Vector3Logic vector3Logic = Vector3Logic.DirectionToEulerXy(dir);
		LgRecastUtility.ObstacleInfo2RecastBox(position, info, sharedCenter, sharedHalfExtents, vector3Logic.y);
		int num = RecastDll.RecastAddBoxCenterObstacle(NavMeshScene, ref obstacleId, sharedCenter, sharedHalfExtents, vector3Logic.y, out var errCode);
		if (num < 0)
		{
			LogicLog.LogWarning($"<color=#FF8040>添加矩形阻挡失败。result: {num}, errCode: {errCode}, position: {position}, ObstacleInfo: {info}, yRotation: {vector3Logic.y}。</color>");
			return 0u;
		}
		return obstacleId;
	}

	private uint AddCapsuleObstacle(Vector3Logic position, ObstacleInfo info)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			return 0u;
		}
		uint obstacleId = 0u;
		LgRecastUtility.PosInCM2RecastPos(position, sharedStartPos);
		int num = RecastDll.RecastAddObstacle(NavMeshScene, ref obstacleId, sharedStartPos, (float)info.radius / 100f, (float)info.height / 100f, out var errCode);
		if (num < 0)
		{
			LogicLog.LogWarning($"<color=#FF8040>添加胶囊阻挡失败。result: {num}, errCode: {errCode}, position: {position}, ObstacleInfo: {info}。</color>");
			return 0u;
		}
		return obstacleId;
	}

	public int AddAgent(Vector3Logic position, ObstacleInfo info, int speed)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			return 0;
		}
		LgRecastUtility.PosInCM2RecastPos(position, sharedStartPos);
		int num = RecastDll.RecastAddAgent(NavMeshScene, sharedStartPos, (float)info.radius / 100f, (float)info.height / 100f, (float)speed / 100f, 8f);
		if (num < 0)
		{
			LogicLog.LogWarning($"<color=#FF8040>添加避障代理失败。agentId: {num}, position: {position}, ObstacleInfo: {info}, speed: {speed}。</color>");
			return 0;
		}
		return num + 1;
	}

	public void RemoveObstacle(bool isStatic, uint obstacleId)
	{
		if (NavMeshScene == IntPtr.Zero || obstacleId == 0)
		{
			return;
		}
		if (isStatic)
		{
			int num = RecastDll.RecastRemoveObstacle(NavMeshScene, obstacleId, out var errCode);
			if (num < 0)
			{
				LogicLog.LogWarning($"<color=#FF8040>移除阻挡失败。result: {num}, errCode: {errCode}, obstacleId: {obstacleId}。</color>");
			}
		}
		else
		{
			int agentId = ObstacleIdToAgentId(obstacleId);
			RecastDll.RecastRemoveAgent(NavMeshScene, agentId);
		}
	}

	public bool AgentHeadTo(uint obstacleId, Vector3Logic targetPos)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			return false;
		}
		int agentId = ObstacleIdToAgentId(obstacleId);
		LgRecastUtility.PosInCM2RecastPos(targetPos, sharedEndPos);
		int num = RecastDll.RecastSetAgentMoveTarget(NavMeshScene, agentId, sharedEndPos);
		if (num < 0)
		{
			LogicLog.LogWarning($"<color=#FF8040>Recast AgentHeadTo failed, result: {num} </color>");
			return false;
		}
		return true;
	}

	public bool SetAgentPos(uint obstacleId, Vector3Logic targetPos)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			return false;
		}
		ForceUpdateObstacles();
		int agentId = ObstacleIdToAgentId(obstacleId);
		LgRecastUtility.PosInCM2RecastPos(targetPos, sharedEndPos);
		int num = RecastDll.RecastSetAgentPos(NavMeshScene, agentId, sharedEndPos);
		if (num < 0)
		{
			LogicLog.LogWarning($"<color=#FF8040>Recast SetAgentPos failed, result: {num}</color>");
			return false;
		}
		return true;
	}

	public bool TeleportAgentTo(uint obstacleId, Vector3Logic targetPos)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			return false;
		}
		int agentId = ObstacleIdToAgentId(obstacleId);
		LgRecastUtility.PosInCM2RecastPos(targetPos, sharedEndPos);
		int num = RecastDll.RecastSetAgentMoveTarget(NavMeshScene, agentId, sharedEndPos);
		if (num < 0)
		{
			LogicLog.LogWarning($"<color=#FF8040>TeleportAgentTo error. RecastSetAgentMoveTarget failed, result: {num} </color>");
			return false;
		}
		ForceUpdateObstacles();
		num = RecastDll.RecastSetAgentPos(NavMeshScene, agentId, sharedEndPos);
		if (num < 0)
		{
			LogicLog.LogWarning($"<color=#FF8040>TeleportAgentTo error. RecastSetAgentPos failed, result: {num} </color>");
			return false;
		}
		return true;
	}

	public Vector3Logic GetAgentPos(uint obstacleId)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			return Vector3Logic.zero;
		}
		int agentId = ObstacleIdToAgentId(obstacleId);
		RecastDll.RecastGetAgentPos(NavMeshScene, agentId, sharedEndPos);
		return LgRecastUtility.RecastPos2PosInCM(sharedEndPos);
	}

	public bool ChangeAgentSpeed(uint obstacleId, int speed, int acceleration)
	{
		if (NavMeshScene == IntPtr.Zero)
		{
			return false;
		}
		int agentId = ObstacleIdToAgentId(obstacleId);
		int num = RecastDll.RecastSetAgentSpeed(NavMeshScene, agentId, (float)speed / 100f, (float)acceleration / 100f);
		if (num < 0)
		{
			LogicLog.LogWarning($"<color=#FF8040>Recast ChangeAgentSpeed failed, result: {num} </color>");
			return false;
		}
		return true;
	}

	public void LogicOnUpdate()
	{
		if (!(NavMeshScene == IntPtr.Zero))
		{
			RecastDll.RecastUpdate(NavMeshScene, LgLevelConst.deltaTime);
			RecastDll.RecastUpdateObstacles(NavMeshScene, isEveryFrame: true);
			if (_addOrRemoveObstacleReqNum > 0)
			{
				_addOrRemoveObstacleReqNum--;
			}
		}
	}

	public void ForceUpdateObstacles()
	{
		if (!(NavMeshScene == IntPtr.Zero))
		{
			RecastDll.RecastUpdateObstacles(NavMeshScene);
		}
	}

	private int ObstacleIdToAgentId(uint obstacleId)
	{
		return (int)(obstacleId - 1);
	}

	public void AddIntoQuadTree(LevelEntity entity)
	{
		entity.quadTreePos = entity.GetPosition2D();
		_lgEntityQuadTree.Insert(entity);
	}

	public void RemoveFromQuadTree(LevelEntity entity)
	{
		_lgEntityQuadTree.Remove(entity);
	}

	public void MoveInQuadTree(LevelEntity entity)
	{
		_lgEntityQuadTree.Update(entity, entity.GetPosition2D());
	}

	public void QuadSearchEntity(List<LevelEntity> queryList, Vector3Logic heroPos)
	{
		float num = 600f;
		float x = heroPos.x - num;
		float y = heroPos.z - num;
		float num2 = num * 2f;
		RectLogic area = new RectLogic(x, y, num2, num2);
		_lgEntityQuadTree.RetrieveObjects(queryList, area);
	}

	public void QuadSearchEntity(List<LevelEntity> queryList, RectLogic searchArea)
	{
		_lgEntityQuadTree.RetrieveObjects(queryList, searchArea);
	}

	public void AddIntoBvhTree(LevelEntity entity)
	{
		entity.bvhBounds = entity.GetBvhBounds();
		_lgEntityBVHTree.Insert(entity);
	}

	public void RemoveFromBvhTree(LevelEntity entity)
	{
		_lgEntityBVHTree.Remove(entity);
	}

	public void MoveInBvhTree(LevelEntity entity)
	{
		_lgEntityBVHTree.Update(entity, entity.GetBvhBounds());
	}

	public void BvhSearchEntity(List<LevelEntity> queryList, Vector3Logic position, Vector3Logic size, int rotationY)
	{
		FixedBVHBounds2D queryBounds = ((rotationY == 0) ? FixedBVHBounds2D.FromPosSize(position, size) : FixedBVHBounds2D.FromPosSizeRotationY(position, size, rotationY));
		_lgEntityBVHTree.RetrieveObjects(queryList, queryBounds);
	}

	public bool CheckInTerrainBounds(Vector3Logic position)
	{
		return _bounds2D.Contains(new Vector2Logic(position.x, position.z));
	}

	public void Dispose()
	{
		LogicHelper.CleanNavMeshScenePtr(NavMeshScene);
		NavMeshScene = IntPtr.Zero;
		_lgEntityQuadTree?.Clear();
		_lgEntityQuadTree = null;
		_lgEntityBVHTree?.Clear();
		_lgEntityBVHTree = null;
	}
}
