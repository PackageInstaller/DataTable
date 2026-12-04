#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public sealed class LevelUnitBindBranchData : ILevelUnitBindRendBranchData, IResetable
{
	private World mWorld;

	private int mInstanceId;

	private int mGroupId;

	private List<LevelUnitBranchNodeData> mAllInsertDataList;

	private GameObject mLineRenderObj;

	private LineRenderer[] mLineRenderArr;

	public int GetInstanceId()
	{
		return mInstanceId;
	}

	public int GetGroupId()
	{
		return mGroupId;
	}

	public List<LevelUnitBranchNodeData> GetNodeList()
	{
		return mAllInsertDataList;
	}

	public LineRenderer[] GetLineRendererArr()
	{
		return mLineRenderArr;
	}

	public void OnInit(World _world, int _instanceId, int _groupId)
	{
		mWorld = _world;
		mInstanceId = _instanceId;
		mGroupId = _groupId;
		mAllInsertDataList = CollectionPool<List<LevelUnitBranchNodeData>, LevelUnitBranchNodeData>.Get();
	}

	public void Reset()
	{
		DeSpawnLineRenderer();
		if (mAllInsertDataList != null)
		{
			CollectionPool<List<LevelUnitBranchNodeData>, LevelUnitBranchNodeData>.Release(mAllInsertDataList);
			mAllInsertDataList = null;
		}
		mInstanceId = -1;
		mGroupId = -1;
		mWorld = null;
	}

	public void SpawnLineRenderer(string _path)
	{
		if (mWorld == null)
		{
			Log.Error("[LevelUnitBind]LevelUnitBindBranchData SpawnLineRenderer Error!!! mWorld Is Null!!!");
			return;
		}
		if (!(mWorld.GetService<IService>("NewPoolService") is PoolService poolService))
		{
			Log.Error("[LevelUnitBind]LevelUnitBindBranchData SpawnLineRenderer Error!!! IObjectPoolService Is Null!!!");
			return;
		}
		if (null != mLineRenderObj)
		{
			DeSpawnLineRenderer();
		}
		mLineRenderObj = poolService.GetDefault().Spawn(_path, null).GetGameObject();
		if (null == mLineRenderObj)
		{
			Log.Error("[LevelUnitBind]LevelUnitBindBranchData SpawnLineRenderer Error!!! Not Find Assets In Path : " + _path);
			return;
		}
		mLineRenderArr = mLineRenderObj.GetComponentsInChildren<LineRenderer>();
		if (mLineRenderArr == null || mLineRenderArr.Length == 0)
		{
			DeSpawnLineRenderer();
			Log.Error("[LevelUnitBind]LevelUnitBindBranchData SpawnLineRenderer Error!!! Assets Dont Has LineRender Component Of Path : " + _path);
		}
	}

	public void DeSpawnLineRenderer()
	{
		mLineRenderArr = null;
		if (mWorld == null)
		{
			Log.Error("[LevelUnitBind]LevelUnitBindBranchData DeSpawnLineRenderer Error!!! mWorld Is Null!!!");
		}
		else if (!(null == mLineRenderObj))
		{
			if (!(mWorld.GetService<IService>("NewPoolService") is PoolService poolService))
			{
				Object.DestroyImmediate(mLineRenderObj);
				mLineRenderObj = null;
				Log.Error("[LevelUnitBind]LevelUnitBindBranchData DeSpawnLineRenderer Error!!! IObjectPoolService Is Null!!!");
			}
			else
			{
				poolService.GetDefault().Release(mLineRenderObj);
				mLineRenderObj = null;
			}
		}
	}

	public bool Insert(World _world, int _index, uint _entityId)
	{
		if (_world == null)
		{
			return false;
		}
		LevelUnitBindComponent singletonComponent = _world.GetSingletonComponent<LevelUnitBindComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		for (int i = 0; i < mAllInsertDataList.Count; i++)
		{
			LevelUnitBranchNodeData levelUnitBranchNodeData = mAllInsertDataList.get_Item(i);
			if (_index < levelUnitBranchNodeData.Index)
			{
				mAllInsertDataList.Insert(i, new LevelUnitBranchNodeData
				{
					Index = _index,
					EntityId = _entityId
				});
				return true;
			}
			if (_index == levelUnitBranchNodeData.Index)
			{
				singletonComponent.SplitBranchData(_world, this, i, _index, _entityId);
				return true;
			}
		}
		mAllInsertDataList.Add(new LevelUnitBranchNodeData
		{
			Index = _index,
			EntityId = _entityId
		});
		return false;
	}

	public void OnSplit(List<LevelUnitBranchNodeData> _sourceList, int _pos, int _index, uint _entityId)
	{
		for (int i = 0; i < _sourceList.Count; i++)
		{
			int index = ((i == _pos) ? _index : _sourceList.get_Item(i).Index);
			uint entityId = ((i == _pos) ? _entityId : _sourceList.get_Item(i).EntityId);
			mAllInsertDataList.Add(new LevelUnitBranchNodeData
			{
				Index = index,
				EntityId = entityId
			});
		}
	}
}
