using System;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TJump
{
	[Label("描述")]
	public string desc;

	public float duration;

	[Label("高度曲线")]
	public AnimationCurve highCurve = new AnimationCurve();

	[Label("距离曲线")]
	public AnimationCurve distanceCurve = new AnimationCurve();
}
