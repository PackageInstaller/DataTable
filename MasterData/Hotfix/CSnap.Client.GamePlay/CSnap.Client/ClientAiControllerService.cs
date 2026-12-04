#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public sealed class ClientAiControllerService : IAiControllerService, IService
{
	private Dictionary<uint, AiControllerData> mAllControllerDataDic = new Dictionary<uint, AiControllerData>();

	private Dictionary<EAiLodLevel, List<AiControllerData>> mLevelControllerDataDic = new Dictionary<EAiLodLevel, List<AiControllerData>>();

	private Dictionary<EAiLodLevel, int> mTickPointerDic = new Dictionary<EAiLodLevel, int>();

	private HashSet<uint> mWaitRemoveSet = new HashSet<uint>();

	public EServiceType ServiceType => World.GetServiceType("AiControllerService");

	public void Initialize()
	{
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
		mLevelControllerDataDic.Clear();
		mTickPointerDic.Clear();
		mWaitRemoveSet.Clear();
		foreach (KeyValuePair<uint, AiControllerData> item in mAllControllerDataDic)
		{
			AiControllerData obj = item.Value;
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		mAllControllerDataDic.Clear();
	}

	public void Shutdown()
	{
	}

	public void Reset()
	{
	}

	public void AddAiController(World _world, in AiControllerRegisterParam _registerParam)
	{
		uint entityId = _registerParam.EntityId;
		if (mAllControllerDataDic.ContainsKey(entityId))
		{
			return;
		}
		IBrain aiBrain = _registerParam.AiBrain;
		if (aiBrain == null)
		{
			Log.Error($"[Ai][AiControllerService] AddAiController Error!!! IBrain is Null!!! EntityId : [{_registerParam.EntityId}]");
			return;
		}
		AiControllerData oneObject = CommonObjectPool.Instance().GetOneObject<AiControllerData>();
		oneObject.EntityId = entityId;
		oneObject.AiBrain = aiBrain;
		oneObject.ControllerType = _registerParam.ControllerType;
		oneObject.AiLodLevel = EAiLodLevel.Level_1;
		oneObject.LastTickFrame = _world.CommandFrame;
		oneObject.Alive = true;
		mAllControllerDataDic.Add(entityId, oneObject);
		if (!mLevelControllerDataDic.TryGetValue(oneObject.AiLodLevel, out var value))
		{
			value = CollectionPool<List<AiControllerData>, AiControllerData>.Get();
			mLevelControllerDataDic.Add(oneObject.AiLodLevel, value);
		}
		value.Add(oneObject);
	}

	public void RemoveController(World _world, uint _entityId)
	{
		AiControllerData aiControllerData = GetAiControllerData(_entityId);
		if (aiControllerData != null)
		{
			mWaitRemoveSet.Add(_entityId);
			aiControllerData.Alive = false;
		}
	}

	public void ChangeAILODLevel(World _world, uint _entityId, EAiLodLevel lodLevel)
	{
	}

	public void StartController(World _world, uint _entityId)
	{
		AiControllerData aiControllerData = GetAiControllerData(_entityId);
		if (aiControllerData != null)
		{
			aiControllerData.Running = true;
			aiControllerData.LastTickFrame = _world.CommandFrame;
		}
	}

	public void StopController(World _world, uint _entityId)
	{
		AiControllerData aiControllerData = GetAiControllerData(_entityId);
		if (aiControllerData != null)
		{
			aiControllerData.Running = false;
		}
	}

	public void PauseController(World _world, uint _entityId)
	{
		AiControllerData aiControllerData = GetAiControllerData(_entityId);
		if (aiControllerData != null)
		{
			aiControllerData.Running = false;
		}
	}

	public void ResumeController(World _world, uint _entityId)
	{
		AiControllerData aiControllerData = GetAiControllerData(_entityId);
		if (aiControllerData != null)
		{
			aiControllerData.Running = true;
			aiControllerData.LastTickFrame = _world.CommandFrame;
		}
	}

	public void RealRemoveControllers()
	{
		foreach (uint item in mWaitRemoveSet)
		{
			AiControllerData obj = GetAiControllerData(item);
			if (obj != null)
			{
				mAllControllerDataDic.Remove(item);
				GetAiControllerDataListByAiLodLevel(obj.AiLodLevel)?.Remove(obj);
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
		mWaitRemoveSet.Clear();
	}

	public AiControllerData GetAiControllerData(uint _entityId)
	{
		if (!mAllControllerDataDic.TryGetValue(_entityId, out var value))
		{
			return null;
		}
		return value;
	}

	public List<AiControllerData> GetAiControllerDataListByAiLodLevel(EAiLodLevel _level)
	{
		if (!mLevelControllerDataDic.TryGetValue(_level, out var value))
		{
			return null;
		}
		return value;
	}

	public int GetAiControllerTickPointer(EAiLodLevel _level)
	{
		if (!mTickPointerDic.TryGetValue(_level, out var value))
		{
			value = 0;
			mTickPointerDic.Add(_level, value);
		}
		return value;
	}

	public void SetAiControllerTickPointer(EAiLodLevel _level, int _pointer)
	{
		if (!mTickPointerDic.ContainsKey(_level))
		{
			mTickPointerDic.Add(_level, _pointer);
		}
		else
		{
			mTickPointerDic.set_Item(_level, _pointer);
		}
	}

	public int GetMaxTickNumByAiLodLevel(EAiLodLevel _level)
	{
		return _level switch
		{
			EAiLodLevel.Level_0 => -1, 
			EAiLodLevel.Level_1 => 8, 
			EAiLodLevel.Level_2 => 3, 
			_ => 0, 
		};
	}

	void IAiControllerService.AddAiController(World _world, in AiControllerRegisterParam _registerParam)
	{
		AddAiController(_world, in _registerParam);
	}
}
