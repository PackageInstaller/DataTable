using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayPushEntityCtrl : LevelPlaySubBaseCtrl
{
	private struct PushMotion
	{
		public LevelNormalEntity entity;

		public Vector3 endPos;

		public int logicEndPosX;

		public int logicEndPosY;

		public int logicEndPosZ;
	}

	private LevelNormalEntity _entity;

	private readonly List<PushMotion> _pushMotions = new List<PushMotion>(4);

	private Vector3 _moveDir;

	private float _speed;

	private float _acceleration;

	private string _meshName;

	private Vector2 _offset;

	private Dictionary<int, MeshPoint> _pushMeshDict = new Dictionary<int, MeshPoint>(16);

	private Dictionary<int, byte> _pushMeshCheckDict = new Dictionary<int, byte>(16);

	private HashSet<int> _entityObstacleIndex = new HashSet<int>();

	private Rect _pushMeshRect;

	private const float StepLength = 0.5f;

	private const int XGridUnit = 10000;

	private const float CheckMeshDeltaTime = 0.5f;

	private float _checkMeshTime;

	private int _lastPushEntityId;

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
		MsgDispatcher.AddListener<int, int>(MsgEventType.Level_PushEntity, OnPushEntity);
		MsgDispatcher.AddListener(MsgEventType.Level_RefreshPushEntityGrid, OnRefreshGrid);
	}

	protected override void OnDispose()
	{
		_pushMotions.Clear();
		_entity = null;
		ClearPushMesh();
		_lastPushEntityId = 0;
		MsgDispatcher.RemoveListener<int, int>(MsgEventType.Level_PushEntity, OnPushEntity);
		MsgDispatcher.RemoveListener(MsgEventType.Level_RefreshPushEntityGrid, OnRefreshGrid);
	}

	private void OnPushEntity(int entityId, int stepNum)
	{
		StartPush(entityId, stepNum);
	}

	private void StartPush(int entityId, int stepNum)
	{
		if (regionCtrl.entityCtrl.entitys.GetValueOrDefault(entityId) is LevelNormalEntity levelNormalEntity && levelNormalEntity.dynEntity.levelEntityConfig.paramMap.TryGetValue(EntityDynamicParamType.PushEntity, out var value))
		{
			_entity = null;
			if (_lastPushEntityId != 0 && _lastPushEntityId != entityId)
			{
				DealPushEntityObstacle(regionCtrl.entityCtrl.entitys.GetValueOrDefault(_lastPushEntityId), isOpen: false);
				DealPushEntityObstacle(levelNormalEntity, isOpen: true);
			}
			_entity = levelNormalEntity;
			_lastPushEntityId = entityId;
			LevelCharacterEntity mainCharacter = regionCtrl.entityCtrl.GetMainCharacter();
			Vector2 vector = GetPushDir(heroToEntity: new Vector2(levelNormalEntity.x - mainCharacter.x, levelNormalEntity.z - mainCharacter.z), dirPosX: new Vector2(1f, 0f));
			_moveDir = new Vector3(vector.x, 0f, vector.y).normalized;
			int cid = regionCtrl.levelRegion.cid;
			EntityParamPushEntity entityParamPushEntity = value as EntityParamPushEntity;
			LoadPushMeshConfig(cid.ToString(), entityParamPushEntity.pushMeshConfig);
			int num = CheckStepNum(stepNum);
			if (num <= 0)
			{
				EndPush(levelNormalEntity, (int)levelNormalEntity.x, (int)levelNormalEntity.y, (int)levelNormalEntity.z);
				return;
			}
			float num2 = (float)num * 0.5f;
			Vector3 vector2 = levelNormalEntity.transform.position + _moveDir * num2;
			int num3 = Mathf.RoundToInt(GameMathUtil.Float2LogicValue(vector2.x));
			int num4 = Mathf.RoundToInt(GameMathUtil.Float2LogicValue(vector2.z));
			int num5 = (int)levelNormalEntity.y;
			_pushMotions.Add(new PushMotion
			{
				entity = levelNormalEntity,
				endPos = LevelPlayUtil.GetAdjustedPosByGround(num3, num5, num4),
				logicEndPosX = num3,
				logicEndPosY = num5,
				logicEndPosZ = num4
			});
		}
	}

	private void EndPush(LevelNormalEntity entity, int x, int y, int z)
	{
		if (_entity == entity)
		{
			_entity = null;
		}
		CLevelLogicModule.NetCore.CS_PushEntityArrive(entity.id, x, y, z);
	}

	protected override void OnUpdate(float dt)
	{
		if (_pushMotions.Count == 0)
		{
			_checkMeshTime += dt;
			if (_checkMeshTime >= 0.5f)
			{
				_checkMeshTime = 0f;
				CheckPushMesh();
			}
			return;
		}
		int num = 0;
		while (num < _pushMotions.Count)
		{
			PushMotion pushMotion = _pushMotions.get_Item(num);
			LevelNormalEntity entity = pushMotion.entity;
			entity.transform.position = Vector3.Lerp(entity.transform.position, pushMotion.endPos, 0.08f);
			if (Vector3.Distance(entity.transform.position, pushMotion.endPos) <= 0.01f)
			{
				_pushMotions.RemoveAt(num);
				EndPush(entity, pushMotion.logicEndPosX, pushMotion.logicEndPosY, pushMotion.logicEndPosZ);
			}
			else
			{
				num++;
			}
		}
	}

	private int CheckStepNum(int stepNum)
	{
		int num = GetIndexByPos(_entity.unityPosOfData);
		int num2 = 0;
		int num3 = 0;
		if (_moveDir.x > 0f)
		{
			num3 = 10000;
		}
		else if (_moveDir.x < 0f)
		{
			num3 = -10000;
		}
		else if (_moveDir.z > 0f)
		{
			num3 = 1;
		}
		else if (_moveDir.z < 0f)
		{
			num3 = -1;
		}
		for (int i = 0; i < stepNum; i++)
		{
			num += num3;
			if (_pushMeshDict.TryGetValue(num, out var value))
			{
				if (!value.CheckOpen(_moveDir))
				{
					break;
				}
				num2++;
			}
		}
		return num2;
	}

	private Vector2 GetPushDir(Vector2 dirPosX, Vector2 heroToEntity)
	{
		Vector2 vector = new Vector2(dirPosX.y, 0f - dirPosX.x);
		Vector2 vector2 = new Vector2(0f - dirPosX.x, 0f - dirPosX.y);
		Vector2 vector3 = new Vector2(0f - dirPosX.y, dirPosX.x);
		float num = Vector2.Dot(heroToEntity, dirPosX);
		Vector2 result = dirPosX;
		float num2 = Vector2.Dot(heroToEntity, vector);
		if (num2 > num)
		{
			num = num2;
			result = vector;
		}
		num2 = Vector2.Dot(heroToEntity, vector2);
		if (num2 > num)
		{
			num = num2;
			result = vector2;
		}
		num2 = Vector2.Dot(heroToEntity, vector3);
		if (num2 > num)
		{
			result = vector3;
		}
		return result;
	}

	private void LoadPushMeshConfig(string levelMapId, string configFileName)
	{
		if (configFileName.Equals(_meshName))
		{
			return;
		}
		ResLoader resLoader = ResLoader.Create();
		string pushMeshPath = PathConstant.GetPushMeshPath(levelMapId, configFileName);
		try
		{
			TextAsset textAsset = resLoader.LoadABAsset<TextAsset>(pushMeshPath);
			if (textAsset == null)
			{
				LogGame.LogError("没有找到配置文件, " + levelMapId + "/" + configFileName);
			}
			ByteBuf buf = new ByteBuf(textAsset.bytes);
			PushMeshConfig pushMeshConfig = null;
			pushMeshConfig = buf.DeSerializeObject<PushMeshConfig>();
			ClearPushMesh();
			_offset = pushMeshConfig.Offset;
			_meshName = configFileName;
			GeneratePushMesh(pushMeshConfig);
		}
		catch (Exception ex)
		{
			LogGame.LogError("解析配置文件失败, " + configFileName);
			throw ex;
		}
		finally
		{
			resLoader.Put2Pool();
		}
	}

	private void GeneratePushMesh(PushMeshConfig pushMeshConfig)
	{
		Vector3 vector = new Vector3(float.MaxValue, 0f, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, 0f, float.MinValue);
		foreach (PushMeshPointConfig point in pushMeshConfig.Points)
		{
			MeshPoint meshPoint = MeshPoint.Create(point, pushMeshConfig.Height, pushMeshConfig.Offset);
			_pushMeshDict.Add(meshPoint.key, meshPoint);
			_pushMeshCheckDict.Add(meshPoint.key, meshPoint.openOrClose);
			vector.x = Mathf.Min(vector.x, meshPoint.position.x);
			vector.z = Mathf.Min(vector.z, meshPoint.position.z);
			vector2.x = Mathf.Max(vector2.x, meshPoint.position.x);
			vector2.z = Mathf.Max(vector2.z, meshPoint.position.z);
		}
		_pushMeshRect = new Rect(vector.x, vector.z, vector2.x - vector.x, vector2.z - vector.z);
		RefreshPushMesh();
	}

	private void CheckPushMesh()
	{
		if (!string.IsNullOrEmpty(_meshName))
		{
			LevelCharacterEntity mainCharacter = regionCtrl.entityCtrl.GetMainCharacter();
			if (!_pushMeshRect.Contains(new Vector2(mainCharacter.unityPosOfData.x, mainCharacter.unityPosOfData.z)))
			{
				ClearPushMesh();
			}
		}
	}

	private void ClearPushMesh()
	{
		_meshName = string.Empty;
		foreach (MeshPoint value in _pushMeshDict.Values)
		{
			ClassPool<MeshPoint>.Put(value);
		}
		_pushMeshDict.Clear();
		_pushMeshCheckDict.Clear();
		_pushMeshRect = Rect.zero;
		_entityObstacleIndex.Clear();
	}

	private void RefreshPushMesh()
	{
		ResetAllObstacle();
		List<LevelPlayBaseEntity> list = ListPool<LevelPlayBaseEntity>.Get();
		levelPlayCtrl.regionCtrl.entityCtrl.QTRetrieveObjects(list, _pushMeshRect);
		_entityObstacleIndex.Clear();
		foreach (LevelPlayBaseEntity item in list)
		{
			List<int> list2 = ListPool<int>.Get();
			CheckObstacle(item, list2);
			if (list2.Count > 0)
			{
				_entityObstacleIndex.AddRange(list2);
			}
			ListPool<int>.Put(list2);
		}
		ListPool<LevelPlayBaseEntity>.Put(list);
		DealAllObstacleEntity();
	}

	private void DealPushEntityObstacle(LevelPlayBaseEntity entity, bool isOpen)
	{
		if (entity == null)
		{
			return;
		}
		List<int> list = ListPool<int>.Get();
		CheckObstacle(entity, list);
		if (isOpen)
		{
			foreach (int item in list)
			{
				ResetObstacleIndex(item);
			}
		}
		else
		{
			foreach (int item2 in list)
			{
				DealObstacleIndex(item2);
			}
		}
		ListPool<int>.Put(list);
	}

	private void DealAllObstacleEntity()
	{
		foreach (int item in _entityObstacleIndex)
		{
			DealObstacleIndex(item);
		}
	}

	private void DealObstacleIndex(int index)
	{
		if (_pushMeshDict.TryGetValue(index, out var value))
		{
			value.SetAllReach(isOpen: false);
		}
	}

	private void ResetObstacleIndex(int index)
	{
		if (!_pushMeshDict.TryGetValue(index, out var value))
		{
			return;
		}
		value.openOrClose = _pushMeshCheckDict.get_Item(index);
		int[] array = new int[4]
		{
			index + 1,
			index - 10000,
			index - 1,
			index + 10000
		};
		for (int i = 0; i < 4; i++)
		{
			if (!_entityObstacleIndex.Contains(array[i]) && _pushMeshDict.TryGetValue(array[i], out value))
			{
				value.SetReach(i, isReach: true);
			}
		}
	}

	private void ResetAllObstacle()
	{
		foreach (int item in _entityObstacleIndex)
		{
			ResetObstacleIndex(item);
		}
	}

	private void CheckObstacle(LevelPlayBaseEntity entity, List<int> obstacleIndexList)
	{
		if (_entity != null && entity.id == _entity.id)
		{
			return;
		}
		DynLevelEntity dynLevelEntity = entity.GetDynLevelEntity();
		if (dynLevelEntity.active && dynLevelEntity.isObstacleActive)
		{
			ObstacleInfo obstacle = dynLevelEntity.levelEntityConfig.obstacle;
			if (obstacle != null)
			{
				GetEntityObstaclePoints(entity.unityPosOfData, obstacle, obstacleIndexList);
			}
		}
	}

	private void GetEntityObstaclePoints(Vector3 entityPos, ObstacleInfo info, List<int> obstacleIndexList)
	{
		var (meshPoint, num) = GetClosePoint(entityPos);
		if (meshPoint == null)
		{
			return;
		}
		MeshPoint value;
		if (info.isCapsule)
		{
			float num2 = GameMathUtil.LogicValue2Float(info.radius);
			if (!(num <= num2))
			{
				return;
			}
			obstacleIndexList.Add(meshPoint.key);
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = int.MinValue;
			for (int num8 = num3; num8 > num7; num8--)
			{
				int key = meshPoint.key + num8 * 10000;
				if (_pushMeshDict.TryGetValue(key, out value) && Vector3.Distance(entityPos, value.position) > num2)
				{
					num3 = num8;
					break;
				}
			}
			num7 = int.MaxValue;
			for (int i = num4; i < num7; i++)
			{
				int key2 = meshPoint.key + i * 10000;
				if (_pushMeshDict.TryGetValue(key2, out value) && Vector3.Distance(entityPos, value.position) > num2)
				{
					num4 = i;
					break;
				}
			}
			num7 = int.MinValue;
			for (int num9 = num5; num9 > num7; num9--)
			{
				int key3 = meshPoint.key + num9;
				if (_pushMeshDict.TryGetValue(key3, out value) && Vector3.Distance(entityPos, value.position) > num2)
				{
					num5 = num9;
					break;
				}
			}
			num7 = int.MaxValue;
			for (int j = num6; j < num7; j++)
			{
				int key4 = meshPoint.key + j;
				if (_pushMeshDict.TryGetValue(key4, out value) && Vector3.Distance(entityPos, value.position) > num2)
				{
					num6 = j;
					break;
				}
			}
			for (int k = num3; k <= num4; k++)
			{
				for (int l = num6; l <= num5; l++)
				{
					int key5 = meshPoint.key + k * 10000 + l;
					if (_pushMeshDict.TryGetValue(key5, out value) && Vector3.Distance(entityPos, value.position) <= num2)
					{
						obstacleIndexList.Add(value.key);
					}
				}
			}
			return;
		}
		float num10 = GameMathUtil.LogicValue2Float(info.rectW);
		float num11 = GameMathUtil.LogicValue2Float(info.rectH);
		float x = entityPos.x - num10 / 2f;
		float y = entityPos.z - num11 / 2f;
		Rect rect = new Rect(x, y, num10, num11);
		if (!rect.Contains(new Vector2(meshPoint.position.x, meshPoint.position.z)))
		{
			return;
		}
		obstacleIndexList.Add(meshPoint.key);
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = int.MinValue;
		for (int num17 = num12; num17 > num16; num17--)
		{
			int key6 = meshPoint.key + num17 * 10000;
			if (_pushMeshDict.TryGetValue(key6, out value) && !rect.Contains(new Vector2(value.position.x, value.position.z)))
			{
				num12 = num17;
				break;
			}
		}
		num16 = int.MaxValue;
		for (int m = num13; m < num16; m++)
		{
			int key7 = meshPoint.key + m * 10000;
			if (_pushMeshDict.TryGetValue(key7, out value) && !rect.Contains(new Vector2(value.position.x, value.position.z)))
			{
				num13 = m;
				break;
			}
		}
		num16 = int.MinValue;
		for (int num18 = num15; num18 > num16; num18--)
		{
			int key8 = meshPoint.key + num18;
			if (_pushMeshDict.TryGetValue(key8, out value) && !rect.Contains(new Vector2(value.position.x, value.position.z)))
			{
				num15 = num18;
				break;
			}
		}
		num16 = int.MaxValue;
		for (int n = num14; n < num16; n++)
		{
			int key9 = meshPoint.key + n;
			if (_pushMeshDict.TryGetValue(key9, out value) && !rect.Contains(new Vector2(value.position.x, value.position.z)))
			{
				num14 = n;
				break;
			}
		}
		for (int num19 = num12; num19 <= num13; num19++)
		{
			for (int num20 = num15; num20 <= num14; num20++)
			{
				int key10 = meshPoint.key + num19 * 10000 + num20;
				if (_pushMeshDict.TryGetValue(key10, out value) && rect.Contains(new Vector2(value.position.x, value.position.z)))
				{
					obstacleIndexList.Add(value.key);
				}
			}
		}
	}

	private (MeshPoint, float) GetClosePoint(Vector3 entityPos)
	{
		float num = (float)Math.Floor(entityPos.x / 0.5f) * 0.5f;
		float num2 = (float)Math.Floor(entityPos.z / 0.5f) * 0.5f;
		int[] array = new int[4]
		{
			(int)(num * 2f * 10000f + num2 * 2f),
			(int)((num + 0.5f) * 2f * 10000f + num2 * 2f),
			(int)(num * 2f * 10000f + (num2 + 0.5f) * 2f),
			(int)((num + 0.5f) * 2f * 10000f + (num2 + 0.5f) * 2f)
		};
		float num3 = float.MaxValue;
		MeshPoint item = null;
		int[] array2 = array;
		foreach (int key in array2)
		{
			if (_pushMeshDict.TryGetValue(key, out var value))
			{
				float num4 = Vector2.Distance(new Vector2(entityPos.x, entityPos.z), new Vector2(value.position.x, value.position.z));
				if (num4 < num3)
				{
					item = value;
					num3 = num4;
				}
			}
		}
		return (item, num3);
	}

	private int GetIndexByPos(Vector3 position)
	{
		int num = (int)Math.Round((position.x - _offset.x) / 0.5f);
		int num2 = (int)Math.Round((position.z - _offset.y) / 0.5f);
		return num * 10000 + num2;
	}

	private void OnRefreshGrid()
	{
		if (!string.IsNullOrEmpty(_meshName))
		{
			RefreshPushMesh();
		}
	}
}
