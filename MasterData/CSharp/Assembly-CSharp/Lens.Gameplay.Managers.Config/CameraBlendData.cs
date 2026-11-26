using System;
using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Managers.Config;

[Serializable]
public class CameraBlendData
{
	public bool useDefault;

	public bool inheritPosition;

	public CinemachineBlendDefinition.Style style;

	public float blendTime;

	public AnimationCurve blendCurve;
}
