using CSnap.Client;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class ClientProcessS2CPayloadInitDataReliableSystem : ClientProcessReliableMsgBaseSystem<S2CPayloadInitDataReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2CPayloadInitDataReliableMsg _msg)
	{
		PayloadInitDataComponent singletonComponent = GetWorld().GetSingletonComponent<PayloadInitDataComponent>(createNew: false);
		if (singletonComponent != null)
		{
			singletonComponent.TargetIndex_1 = _msg.TargetIndex_1;
			singletonComponent.TargetIndex_2 = _msg.TargetIndex_2;
			singletonComponent.BornIndex_1 = _msg.BornIndex_1;
			singletonComponent.BornIndex_2 = _msg.BornIndex_2;
			singletonComponent.SplinePointList.Clear();
			foreach (float3 splinePoint in _msg.SplinePointList)
			{
				singletonComponent.SplinePointList.Add(splinePoint);
			}
			singletonComponent.SplineDisList.Clear();
			foreach (float splineDis in _msg.SplineDisList)
			{
				singletonComponent.SplineDisList.Add(splineDis);
			}
			singletonComponent.SplinePointCount = _msg.SplinePointCount;
			PayloadGameModeComponent singletonComponent2 = GetWorld().GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
			if (singletonComponent2 != null)
			{
				singletonComponent2.CheckPointDis = _msg.CheckPointDis;
				singletonComponent2.InitMoveDis = _msg.InitMoveDis;
			}
			Signals.Get<PayloadModeInitDataSignal>().Dispatch();
		}
		return true;
	}
}
