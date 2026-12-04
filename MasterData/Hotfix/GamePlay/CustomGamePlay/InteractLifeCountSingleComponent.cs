using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[ResetSingleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class InteractLifeCountSingleComponent : BaseComponent
{
	[DontSerialize]
	private InteractLifeCountSingleComponent_LifeCountChangeList_OnRepNotify _OnRep_LifeCountChangeList;

	[ValueChangeNotify]
	public VersionList<InteractLifeCountData> LifeCountChangeList = new VersionList<InteractLifeCountData>();

	[DontSerialize]
	private Dictionary<uint, InteractLifeCountData> mAllLifeCountDataDic = new Dictionary<uint, InteractLifeCountData>();

	public InteractLifeCountSingleComponent_LifeCountChangeList_OnRepNotify OnRep_LifeCountChangeList
	{
		get
		{
			if (_OnRep_LifeCountChangeList == null)
			{
				_OnRep_LifeCountChangeList = new InteractLifeCountSingleComponent_LifeCountChangeList_OnRepNotify();
			}
			return _OnRep_LifeCountChangeList;
		}
	}

	public bool Has_OnRep_LifeCountChangeList => _OnRep_LifeCountChangeList != null;

	public void SetAndSimulateOnRepLifeCountChangeList(World world, VersionList<InteractLifeCountData> newValue)
	{
		OnRep_LifeCountChangeList.SaveOldValueParam(LifeCountChangeList);
		OnRep_LifeCountChangeList.SaveNewValueParam(newValue);
		LifeCountChangeList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_LifeCountChangeList);
	}

	protected override void OnPartialReset()
	{
		_OnRep_LifeCountChangeList?.Reset();
	}

	public Dictionary<uint, InteractLifeCountData> GetAllLifeCountDataDic()
	{
		return mAllLifeCountDataDic;
	}

	public bool TryGetLifeCountData(uint _interactId, out InteractLifeCountData _lifeCountData)
	{
		if (mAllLifeCountDataDic.TryGetValue(_interactId, out _lifeCountData))
		{
			return true;
		}
		return false;
	}

	public int GetLifeCountMinValue(uint _interactId)
	{
		if (TryGetLifeCountData(_interactId, out var _lifeCountData))
		{
			return _lifeCountData.MinCount;
		}
		return 0;
	}

	public bool CheckLifeCountMinValue(uint _interactId, int _checkValue)
	{
		foreach (InteractLifeCountData lifeCountChange in LifeCountChangeList)
		{
			if (_interactId == lifeCountChange.EntityId && _checkValue == lifeCountChange.MinCount)
			{
				return true;
			}
		}
		return false;
	}

	public int GetLifeCountMaxValue(uint _interactId)
	{
		if (TryGetLifeCountData(_interactId, out var _lifeCountData))
		{
			return _lifeCountData.MaxCount;
		}
		return 0;
	}

	public bool CheckLifeCountMaxValue(uint _interactId, int _checkValue)
	{
		foreach (InteractLifeCountData lifeCountChange in LifeCountChangeList)
		{
			if (_interactId == lifeCountChange.EntityId && _checkValue == lifeCountChange.MaxCount)
			{
				return true;
			}
		}
		return false;
	}

	public int GetLifeCountCurValue(uint _interactId)
	{
		if (TryGetLifeCountData(_interactId, out var _lifeCountData))
		{
			return _lifeCountData.CurCount;
		}
		return 0;
	}

	public bool CheckLifeCountCurValue(uint _interactId, int _checkValue)
	{
		foreach (InteractLifeCountData lifeCountChange in LifeCountChangeList)
		{
			if (_interactId == lifeCountChange.EntityId && _checkValue == lifeCountChange.CurCount)
			{
				return true;
			}
		}
		return false;
	}

	public int GetLifeCountChangePerSec(uint _interactId)
	{
		if (TryGetLifeCountData(_interactId, out var _lifeCountData))
		{
			return _lifeCountData.ChangePerSec;
		}
		return 0;
	}

	public void ChangeLifeCountData(uint _interactId, int _min, int _max, int _cur, int _changePerSec, float _lastChangeTime)
	{
		InteractLifeCountData interactLifeCountData = new InteractLifeCountData
		{
			EntityId = _interactId,
			MinCount = _min,
			MaxCount = _max,
			CurCount = _cur,
			ChangePerSec = _changePerSec,
			LastChangeTime = _lastChangeTime
		};
		RemoveLifeCountData(_interactId);
		mAllLifeCountDataDic.Add(_interactId, interactLifeCountData);
		LifeCountChangeList.Add(interactLifeCountData);
	}

	public void RemoveLifeCountData(uint _interactId)
	{
		if (!mAllLifeCountDataDic.ContainsKey(_interactId))
		{
			return;
		}
		mAllLifeCountDataDic.Remove(_interactId);
		int num = -1;
		foreach (InteractLifeCountData lifeCountChange in LifeCountChangeList)
		{
			num++;
			if (_interactId == lifeCountChange.EntityId)
			{
				break;
			}
		}
		if (-1 != num)
		{
			LifeCountChangeList.RemoveAt(num);
		}
	}

	public override void OnReset()
	{
		LifeCountChangeList.Clear();
		mAllLifeCountDataDic.Clear();
	}
}
