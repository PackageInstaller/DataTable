#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using cfg.common;

namespace CSnap.Client;

public sealed class DirectionGuideService : IDirectionGuideService, IService
{
	private int mInitCapacity = 8;

	private Dictionary<uint, DirectionGuideDataBase> mAllDataDic;

	private Dictionary<EDirectionGuideLevelType, List<DirectionGuideDataBase>> mLevelTypeDataListDic;

	private Dictionary<EDirectionGuideTargetType, List<DirectionGuideDataBase>> mPoolDic;

	private Dictionary<int, Dictionary<int, string>> mDistanceDescStrDic = new Dictionary<int, Dictionary<int, string>>();

	private uint mIndexCnt;

	private uint mSourceIdCnt;

	public EServiceType ServiceType => World.GetServiceType("DirectionGuideService");

	public DirectionGuideDataBase AddDirectionGuide(World _world, ref DirectionGuideSpawnData _spawnData)
	{
		if (_world == null)
		{
			return null;
		}
		LevelMissionNavigation levelMissionNavigation = PbConfigManager.GetTables().TbLevelMissionNavigation.Get(_spawnData.NavigationId);
		if (levelMissionNavigation == null)
		{
			Log.Error($"[DirectionGuide][DirectionGuideService] Create DirectionGuide Error!!! Cannot Find Id [{_spawnData.NavigationId}] in LevelMissionNavigation Xls!!! SourceId:[{_spawnData.SourceId}] SubSourceId:[{_spawnData.SubSourceId}] LevelType : [{_spawnData.LevelType}]");
			return null;
		}
		EDirectionGuideTargetType directionTargetType = (EDirectionGuideTargetType)levelMissionNavigation.DirectionTargetType;
		DirectionGuideDataBase directionGuideDataBase = PopData(directionTargetType);
		if (directionGuideDataBase == null)
		{
			return null;
		}
		_spawnData.Index = GenerateIndex();
		if (!directionGuideDataBase.Init(_world, in _spawnData, levelMissionNavigation))
		{
			return null;
		}
		mAllDataDic.Add(directionGuideDataBase.Index, directionGuideDataBase);
		mLevelTypeDataListDic.get_Item(directionGuideDataBase.LevelType).Add(directionGuideDataBase);
		return directionGuideDataBase;
	}

	public void RemoveDirectionGuide(World _world, EDirectionGuideLevelType _levelType, uint _sourceId)
	{
		List<DirectionGuideDataBase> levelTypeGuideDataList = GetLevelTypeGuideDataList(_levelType);
		if (levelTypeGuideDataList.Count == 0)
		{
			return;
		}
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		foreach (DirectionGuideDataBase item in levelTypeGuideDataList)
		{
			if (_sourceId == item.SourceId)
			{
				list.Add(item.Index);
			}
		}
		foreach (uint item2 in list)
		{
			if (mAllDataDic.TryGetValue(item2, out var value))
			{
				mAllDataDic.Remove(item2);
				levelTypeGuideDataList.Remove(value);
				PushData(value);
			}
		}
		CollectionPool<List<uint>, uint>.Release(list);
	}

	public void RemoveDirectionGuideByIndex(World _world, uint _index)
	{
		if (mAllDataDic.TryGetValue(_index, out var value))
		{
			List<DirectionGuideDataBase> levelTypeGuideDataList = GetLevelTypeGuideDataList(value.LevelType);
			if (levelTypeGuideDataList.Count != 0)
			{
				mAllDataDic.Remove(_index);
				levelTypeGuideDataList.Remove(value);
				PushData(value);
			}
		}
	}

	public DirectionGuideDataBase GetDirectionGuideData(uint _index)
	{
		if (!mAllDataDic.TryGetValue(_index, out var value))
		{
			return null;
		}
		return value;
	}

	public List<DirectionGuideDataBase> GetLevelTypeGuideDataList(EDirectionGuideLevelType levelLevelType)
	{
		return mLevelTypeDataListDic.get_Item(levelLevelType);
	}

	public void Initialize()
	{
		mAllDataDic = new Dictionary<uint, DirectionGuideDataBase>(mInitCapacity);
		mLevelTypeDataListDic = new Dictionary<EDirectionGuideLevelType, List<DirectionGuideDataBase>>();
		foreach (EDirectionGuideLevelType value in Enum.GetValues(typeof(EDirectionGuideLevelType)))
		{
			mLevelTypeDataListDic.Add(value, new List<DirectionGuideDataBase>());
		}
		InitPool();
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
		Reset();
		ClearPool();
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DirectionGuideMultiPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("DirectionGuideMultiPanelController");
		}
	}

	public void Shutdown()
	{
		mLevelTypeDataListDic = null;
		mAllDataDic = null;
		DestroyPool();
	}

	public void Reset()
	{
		foreach (DirectionGuideDataBase value in mAllDataDic.Values)
		{
			PushData(value);
		}
		mAllDataDic.Clear();
		mLevelTypeDataListDic.Clear();
		mDistanceDescStrDic.Clear();
		mIndexCnt = 0u;
		mSourceIdCnt = 0u;
	}

	private void InitPool()
	{
		mPoolDic = new Dictionary<EDirectionGuideTargetType, List<DirectionGuideDataBase>>();
		foreach (EDirectionGuideTargetType value in Enum.GetValues(typeof(EDirectionGuideTargetType)))
		{
			if (value != EDirectionGuideTargetType.None)
			{
				mPoolDic.Add(value, new List<DirectionGuideDataBase>());
			}
		}
	}

	private void ClearPool()
	{
		foreach (List<DirectionGuideDataBase> value in mPoolDic.Values)
		{
			value.Clear();
		}
		mPoolDic.Clear();
	}

	private void DestroyPool()
	{
		mPoolDic = null;
	}

	private DirectionGuideDataBase PopData(EDirectionGuideTargetType _navigationType)
	{
		if (!mPoolDic.TryGetValue(_navigationType, out var value))
		{
			return null;
		}
		int count = value.Count;
		if (count == 0)
		{
			return GenerateDirectionGuideDataByNavigationType(_navigationType);
		}
		DirectionGuideDataBase result = value.get_Item(--count);
		value.RemoveAt(count);
		return result;
	}

	private void PushData(DirectionGuideDataBase _data)
	{
		if (_data != null)
		{
			if (!mPoolDic.TryGetValue(_data.NavigationType, out var value))
			{
				_data.Clear();
				return;
			}
			value.Add(_data);
			_data.Clear();
		}
	}

	private DirectionGuideDataBase GenerateDirectionGuideDataByNavigationType(EDirectionGuideTargetType _navigationType)
	{
		return _navigationType switch
		{
			EDirectionGuideTargetType.TargetEntity => (DirectionGuideDataBase)new DirectionGuideData_TargetEntity(), 
			EDirectionGuideTargetType.InteractBoundary => new DirectionGuideData_InteractBoundary(), 
			EDirectionGuideTargetType.ForcePosition => new DirectionGuideData_ForcePos(), 
			EDirectionGuideTargetType.MonsterDirection => new DirectionGuideData_Monster(), 
			EDirectionGuideTargetType.TurretDirection => new DirectionGuideData_Turret(), 
			_ => null, 
		};
	}

	public string GetDistanceDescStr(int _navigationXlsId, uint _guideIndex, string _originalDescStr)
	{
		if (string.IsNullOrEmpty(_originalDescStr))
		{
			return _originalDescStr;
		}
		DirectionGuideDataBase directionGuideData = GetDirectionGuideData(_guideIndex);
		if (directionGuideData == null)
		{
			return string.Empty;
		}
		if (!mDistanceDescStrDic.TryGetValue(_navigationXlsId, out var value))
		{
			value = new Dictionary<int, string>();
			mDistanceDescStrDic.Add(_navigationXlsId, value);
		}
		int distance = directionGuideData.Distance;
		if (value.TryGetValue(distance, out var value2))
		{
			return value2;
		}
		value2 = string.Format(_originalDescStr, distance);
		value.Add(distance, value2);
		return value2;
	}

	private uint GenerateIndex()
	{
		return ++mIndexCnt;
	}

	public uint GenerateSourceId()
	{
		return ++mSourceIdCnt;
	}
}
