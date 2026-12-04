using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public abstract class DisplacementCurveMoveConfig : CommonMovementConfigBase
{
	[SerializeField]
	public DisplacementCurveConfig config;
}
