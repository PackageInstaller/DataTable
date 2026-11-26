using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using UnityEngine;

namespace Azur.Gameplay.STP;

public class STPAsset : ScriptableObject
{
	public float minPlayTime = 30f;

	public bool isRandomAction = true;

	[SerializeReference]
	public List<CommonActionDataBase> stpActionList;

	[HideInInspector]
	[Tooltip("如果开启,在开始特殊Idle动画时,会过渡到特殊精准点位, 并在结束特殊Idle动画时过渡回STP原始点位")]
	public bool useSpecialPrecisePosition;

	public Vector3 specialPrecisePosition;

	public float specialPreciseTransitionTime = 0.5f;
}
