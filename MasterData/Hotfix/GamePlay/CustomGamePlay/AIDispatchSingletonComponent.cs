using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class AIDispatchSingletonComponent : BaseComponent
{
	public GlobalCombatParam GlobalCombatParam;

	public float LastDispatchTime;

	public IDispatchMarshal DispatchMarshal;

	public List<IDispatchRole> DispatchRoles;

	public List<IDispatchRole> FilteredDispatchRoles;

	public List<FWaypoint> WaypointList;

	public Dictionary<int, IDispatchSpline> DispatchSplines = new Dictionary<int, IDispatchSpline>();

	public Dictionary<string, IDispatchSpline> DispatchSplineNames = new Dictionary<string, IDispatchSpline>();

	public Dictionary<uint, int> EntityHoldLineDic = new Dictionary<uint, int>();

	public Dictionary<int, List<uint>> LineHolderDic = new Dictionary<int, List<uint>>();

	public float DispatchInterval => GlobalCombatParam.DispatchInterval;

	public int CurrentFireNum { get; set; }

	public int MaxFireNum => GlobalCombatParam.MaxFireNum;

	public override void OnReset()
	{
		DispatchRoles?.Clear();
		FilteredDispatchRoles?.Clear();
		WaypointList?.Clear();
		DispatchSplines?.Clear();
		DispatchSplineNames?.Clear();
		CurrentFireNum = 0;
		EntityHoldLineDic?.Clear();
		LineHolderDic?.Clear();
	}

	public void TearDown()
	{
		CommonObjectPool.Instance().RecycleToPool(ref DispatchMarshal);
		if (DispatchRoles != null)
		{
			CollectionPool<List<IDispatchRole>, IDispatchRole>.Release(DispatchRoles);
		}
		if (WaypointList != null)
		{
			CollectionPool<List<FWaypoint>, FWaypoint>.Release(WaypointList);
		}
		if (FilteredDispatchRoles != null)
		{
			CollectionPool<List<IDispatchRole>, IDispatchRole>.Release(FilteredDispatchRoles);
		}
		DispatchSplines?.Clear();
		DispatchSplineNames?.Clear();
		CurrentFireNum = 0;
	}
}
