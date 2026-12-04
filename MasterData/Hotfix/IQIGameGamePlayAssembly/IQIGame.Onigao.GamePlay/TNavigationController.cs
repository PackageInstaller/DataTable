using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using RecastUnity;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class TNavigationController : TModuleController
{
	private const int MaxObstacleRequestNum = 64;

	protected IntPtr _navMeshScene;

	protected float[] _halfExtents = new float[3] { 2f, 4f, 2f };

	protected float[] _startPos = new float[3];

	protected float[] _endPos = new float[3];

	protected float[] _realEndPos = new float[3];

	protected float[] _smoothPath = new float[768];

	protected float[] _sharedCenter = new float[3];

	protected float[] sharedHalfExtents = new float[3];

	private int _addOrRemoveObstacleReqNum;

	public Bounds bounds { get; protected set; }

	public Rect boundsRect { get; protected set; }

	protected abstract bool isActiveRecastObstacle { get; }

	public bool FindNearestPoint(Vector3 startPos, out Vector3 realEndPos)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			realEndPos = Vector3.zero;
			return false;
		}
		RecastUtility.UnityPos2RecastPos(startPos, _startPos);
		int num = RecastDll.RecastFindNearestPoint(_navMeshScene, _halfExtents, _startPos, _realEndPos);
		realEndPos = RecastUtility.RecastPos2UnityPos(_realEndPos);
		return num >= 0;
	}

	public bool TryMove(Vector3 startPos, Vector3 endPos, out Vector3 realEndPos)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			realEndPos = Vector3.zero;
			return false;
		}
		RecastUtility.UnityPos2RecastPos(startPos, _startPos);
		RecastUtility.UnityPos2RecastPos(endPos, _endPos);
		int num = RecastDll.RecastTryMove(_navMeshScene, _halfExtents, _startPos, _endPos, _realEndPos);
		realEndPos = RecastUtility.RecastPos2UnityPos(_realEndPos);
		return num >= 0;
	}

	public bool CanReach(Vector3 startPos, Vector3 targetPos)
	{
		Vector3 realEndPos;
		return TryMove(startPos, targetPos, out realEndPos);
	}

	public int FindPath(Vector3 startPos, Vector3 targetPos, List<float> result)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			return -1;
		}
		if (result == null || result.Count > 0)
		{
			LogGame.LogError("参数result非法。必须传入一个 != null 的，Count == 0 的List。");
			return -1;
		}
		RecastUtility.UnityPos2RecastPos(startPos, _startPos);
		RecastUtility.UnityPos2RecastPos(targetPos, _endPos);
		int num = RecastDll.RecastFindFollow(_navMeshScene, _halfExtents, _startPos, _endPos, _smoothPath);
		for (int i = 0; i < num * 3; i++)
		{
			result.Add(_smoothPath[i]);
		}
		return num;
	}

	public uint AddObstacle(Vector3 position, Vector3 euler, ObstacleInfo info, float agentSpeed)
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
			uint result = ((!info.isCapsule) ? AddRectObstacle(position, euler, info) : AddCapsuleObstacle(position, info));
			_addOrRemoveObstacleReqNum++;
			return result;
		}
		return (uint)AddAgent(position, info, agentSpeed);
	}

	private uint AddRectObstacle(Vector3 position, Vector3 euler, ObstacleInfo info)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			return 0u;
		}
		uint obstacleId = 0u;
		GameMathUtil.ObstacleInfo2RecastBox(position, info, _sharedCenter, sharedHalfExtents, euler.y);
		int num = RecastDll.RecastAddBoxCenterObstacle(_navMeshScene, ref obstacleId, _sharedCenter, sharedHalfExtents, euler.y, out var errCode);
		if (num < 0)
		{
			LogGame.LogError($"添加矩形阻挡失败。result: {num}, errCode: {errCode}, position: {position}, ObstacleInfo: {info}, yRotation: {euler.y}。");
			return 0u;
		}
		return obstacleId;
	}

	private uint AddCapsuleObstacle(Vector3 position, ObstacleInfo info)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			return 0u;
		}
		uint obstacleId = 0u;
		RecastUtility.UnityPos2RecastPos(position, _startPos);
		float radius = GameMathUtil.LogicValue2Float(info.radius);
		float height = GameMathUtil.LogicValue2Float(info.height);
		int num = RecastDll.RecastAddObstacle(_navMeshScene, ref obstacleId, _startPos, radius, height, out var errCode);
		if (num < 0)
		{
			LogGame.LogError($"添加胶囊阻挡失败。result: {num}, errCode: {errCode}, position: {position}, ObstacleInfo: {info}。");
			return 0u;
		}
		return obstacleId;
	}

	public int AddAgent(Vector3 position, ObstacleInfo info, float speed)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			return 0;
		}
		RecastUtility.UnityPos2RecastPos(position, _startPos);
		float radius = GameMathUtil.LogicValue2Float(info.radius);
		float height = GameMathUtil.LogicValue2Float(info.height);
		int num = RecastDll.RecastAddAgent(_navMeshScene, _startPos, radius, height, speed, 8f);
		if (num < 0)
		{
			LogGame.LogError($"添加避障代理失败。agentId: {num}, position: {position}, ObstacleInfo: {info}, speed: {speed}。");
			return 0;
		}
		return num + 1;
	}

	public void RemoveObstacle(bool isStatic, uint obstacleId)
	{
		if (_navMeshScene == IntPtr.Zero || obstacleId == 0)
		{
			return;
		}
		if (isStatic)
		{
			int num = RecastDll.RecastRemoveObstacle(_navMeshScene, obstacleId, out var errCode);
			if (num < 0)
			{
				LogGame.LogError($"移除阻挡失败。result: {num}, errCode: {errCode}, obstacleId: {obstacleId}。");
			}
		}
		else
		{
			int agentId = ObstacleIdToAgentId(obstacleId);
			RecastDll.RecastRemoveAgent(_navMeshScene, agentId);
		}
	}

	public bool AgentHeadTo(uint obstacleId, Vector3 targetPos)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			return false;
		}
		int agentId = ObstacleIdToAgentId(obstacleId);
		RecastUtility.UnityPos2RecastPos(targetPos, _startPos);
		int num = RecastDll.RecastSetAgentMoveTarget(_navMeshScene, agentId, _startPos);
		if (num < 0)
		{
			LogGame.LogError("Recast AgentHeadTo failed, result:" + num);
			return false;
		}
		return true;
	}

	public bool SetAgentPos(uint obstacleId, Vector3 targetPos)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			return false;
		}
		ForceUpdateObstacles();
		int agentId = ObstacleIdToAgentId(obstacleId);
		RecastUtility.UnityPos2RecastPos(targetPos, _startPos);
		int num = RecastDll.RecastSetAgentPos(_navMeshScene, agentId, _startPos);
		if (num < 0)
		{
			LogGame.LogError("Recast SetAgentPos failed, result:" + num);
			return false;
		}
		return true;
	}

	public bool TeleportAgentTo(uint obstacleId, Vector3 targetPos)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			return false;
		}
		int agentId = ObstacleIdToAgentId(obstacleId);
		RecastUtility.UnityPos2RecastPos(targetPos, _startPos);
		int num = RecastDll.RecastSetAgentMoveTarget(_navMeshScene, agentId, _startPos);
		if (num < 0)
		{
			LogGame.LogError("TeleportAgentTo error. RecastSetAgentMoveTarget failed, result:" + num);
			return false;
		}
		ForceUpdateObstacles();
		num = RecastDll.RecastSetAgentPos(_navMeshScene, agentId, _startPos);
		if (num < 0)
		{
			LogGame.LogError("TeleportAgentTo error. RecastSetAgentPos failed, result:" + num);
			return false;
		}
		return true;
	}

	public Vector3 GetAgentPos(uint obstacleId)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			return Vector3.zero;
		}
		int agentId = ObstacleIdToAgentId(obstacleId);
		RecastDll.RecastGetAgentPos(_navMeshScene, agentId, _startPos);
		return RecastUtility.RecastPos2UnityPos(_startPos);
	}

	public bool ChangeAgentSpeed(uint obstacleId, float speed)
	{
		if (_navMeshScene == IntPtr.Zero)
		{
			return false;
		}
		int agentId = ObstacleIdToAgentId(obstacleId);
		int num = RecastDll.RecastSetAgentSpeed(_navMeshScene, agentId, speed, 8f);
		if (num < 0)
		{
			LogGame.LogError("Recast ChangeAgentSpeed failed, result:" + num);
			return false;
		}
		return true;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (isActiveRecastObstacle)
		{
			RecastDll.RecastUpdate(_navMeshScene, deltaTime);
			RecastDll.RecastUpdateObstacles(_navMeshScene, isEveryFrame: true);
			if (_addOrRemoveObstacleReqNum > 0)
			{
				_addOrRemoveObstacleReqNum--;
			}
		}
	}

	public void ForceUpdateObstacles()
	{
		if (!(_navMeshScene == IntPtr.Zero))
		{
			RecastDll.RecastUpdateObstacles(_navMeshScene);
		}
	}

	private int ObstacleIdToAgentId(uint obstacleId)
	{
		return (int)(obstacleId - 1);
	}

	protected override void OnDispose()
	{
		if (_navMeshScene != IntPtr.Zero)
		{
			RecastDll.RecastClear(_navMeshScene);
			_navMeshScene = IntPtr.Zero;
		}
	}
}
