#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[Singleton]
[ResetSingleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class PayloadInitDataComponent : BaseComponent
{
	public int TargetIndex_1 = -1;

	public int TargetIndex_2 = -1;

	public int BornIndex_1 = -1;

	public int BornIndex_2 = -1;

	public VersionList<float3> SplinePointList = new VersionList<float3>();

	public VersionList<float> SplineDisList = new VersionList<float>();

	public int SplinePointCount;

	public void InitSpline(World _world, Entity _entity)
	{
		AIDispatchComponent component = _entity.GetComponent<AIDispatchComponent>();
		IDispatchSpline spline = AIDispatchUtility.GetSpline(_world, component.PatrolSplineIndex);
		if (null == spline)
		{
			return;
		}
		List<float3> list = CollectionPool<List<float3>, float3>.Get();
		spline.GetPointList(list);
		SplinePointCount = list.Count;
		for (int i = 0; i < SplinePointCount; i++)
		{
			float3 float5 = list[i];
			if (i > 0)
			{
				float item = math.distance(float5, SplinePointList.get_Item(i - 1));
				SplineDisList.Add(item);
			}
			SplinePointList.Add(float5);
		}
		CollectionPool<List<float3>, float3>.Release(list);
		SplinePointList.Version++;
	}

	public float CalcSplinePointDis(int _fromIndex, int _toIndex, bool _debug = false)
	{
		int x = ((_fromIndex < _toIndex) ? _fromIndex : _toIndex);
		int x2 = ((_fromIndex < _toIndex) ? _toIndex : _fromIndex);
		x = math.max(x, 0);
		x2 = math.min(x2, SplinePointCount - 1);
		float num = 0f;
		if (_debug)
		{
			Log.Error($"[Payload]PayloadGameModeComponent CalcSplinePointDis _fromIndex : {_fromIndex} _toIndex : {_toIndex} _start : {x} _end : {x2}");
		}
		for (int i = x; i < x2; i++)
		{
			num += SplineDisList.get_Item(i);
			if (_debug)
			{
				Log.Error($"[Payload]PayloadGameModeComponent CalcSplinePointDis ====> curIndex : {i} SplineDisList[i] : {SplineDisList.get_Item(i)} _dis : {num}");
			}
		}
		SplineDisList.Version++;
		return num;
	}

	public float CalcPosDisInSpline(float3 _position, int _fromIndex, int _toIndex, bool _debug = false)
	{
		float num = CalcSplinePointDis(_fromIndex, _toIndex);
		if (_debug)
		{
			Log.Error($"[Payload]PayloadGameModeComponent CalcPosDisInSpline _fromIndex : {_fromIndex} _toIndex : {_toIndex} _position : {_position} _disOfTwoPoint : {num}");
		}
		if (num > 0f)
		{
			int x = ((_fromIndex < _toIndex) ? _fromIndex : _toIndex);
			int x2 = ((_fromIndex < _toIndex) ? _toIndex : _fromIndex);
			x = math.max(x, 0);
			x2 = math.min(x2, SplinePointCount - 1);
			float3 y = SplinePointList.get_Item(x2) - SplinePointList.get_Item(x);
			float3 x3 = _position - SplinePointList.get_Item(x);
			float num2 = math.dot(x3, y) / num;
			float num3 = ((_fromIndex < _toIndex) ? num2 : (num - num2));
			if (_debug)
			{
				Log.Error($"[Payload]PayloadGameModeComponent CalcPosDisInSpline _fromIndex : {_fromIndex} _toIndex : {_toIndex} _ret : {num3} _projDis : {num2} dot : {math.dot(x3, y)} _disOfTwoPoint : {num}");
			}
			return num3;
		}
		return 0f;
	}

	public override void OnReset()
	{
		SplinePointList.Clear();
		SplineDisList.Clear();
		SplinePointCount = 0;
		TargetIndex_1 = -1;
		TargetIndex_2 = -1;
		BornIndex_1 = -1;
		BornIndex_2 = -1;
	}
}
