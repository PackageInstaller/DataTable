using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessReturnParam
{
	public List<DormProcessReturnCharacterInfo> CharacterInfos;

	[HideInInspector]
	public int EndTag;

	[HideInInspector]
	public int CameraBlendTag;

	[HideInInspector]
	public int CameraBlendTimeMs;

	[HideInInspector]
	public AnimationCurve CameraBlendCurve;

	[HideInInspector]
	public int CameraResetTag;

	[HideInInspector]
	public int SkipTag;
}
