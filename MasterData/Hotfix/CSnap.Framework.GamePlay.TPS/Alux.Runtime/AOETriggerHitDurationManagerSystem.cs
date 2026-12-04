using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace Alux.Runtime;

public class AOETriggerHitDurationManagerSystem : SystemBase, IExecuteSystem, ISystem
{
	private bool isDebugMode;

	public void Execute()
	{
		GameFaceDataComponent singletonComponent = GetSingletonComponent<GameFaceDataComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		for (int num = singletonComponent.IAOETriggerHitDurationParams.Count - 1; num >= 0; num--)
		{
			AOEFromParams aOEFromParams = singletonComponent.IAOETriggerHitDurationParams.get_Item(num);
			singletonComponent.IAOETriggerHitDurationParams.RemoveAt(num);
			IAOETriggerHitDuration oneObject = CommonObjectPool.Instance().GetOneObject<AOETriggerHitDuration>();
			oneObject.OnInit(aOEFromParams, GetWorld());
			if (isDebugMode)
			{
				Debug.Log("[AreaDamage][Add] param: " + aOEFromParams.ToString());
			}
			singletonComponent.IAOETriggerHitDurations.Add(oneObject);
		}
		foreach (IAOETriggerHitDuration iAOETriggerHitDuration2 in singletonComponent.IAOETriggerHitDurations)
		{
			if (isDebugMode && iAOETriggerHitDuration2 is AOETriggerHitDuration aOETriggerHitDuration)
			{
				Debug.Log("[AreaDamage][update] param: " + aOETriggerHitDuration.GetParams().ToString());
			}
			iAOETriggerHitDuration2.OnPlay();
		}
		for (int num2 = singletonComponent.IAOETriggerHitDurations.Count - 1; num2 >= 0; num2--)
		{
			IAOETriggerHitDuration iAOETriggerHitDuration = singletonComponent.IAOETriggerHitDurations.get_Item(num2);
			if (iAOETriggerHitDuration.isWillRemove)
			{
				singletonComponent.IAOETriggerHitDurations.RemoveAt(num2);
				AOETriggerHitDuration obj = iAOETriggerHitDuration as AOETriggerHitDuration;
				if (obj != null)
				{
					if (isDebugMode)
					{
						Debug.Log("[AreaDamage][Remove] param: " + obj.GetParams().ToString());
					}
					CommonObjectPool.Instance().RecycleToPool(ref obj);
				}
			}
		}
	}
}
