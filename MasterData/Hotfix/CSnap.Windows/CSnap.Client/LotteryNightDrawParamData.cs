using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class LotteryNightDrawParamData : IParameterData
{
	public Transform transform;

	public LotteryNightDrawParamData(Transform transform)
	{
		this.transform = transform;
	}
}
