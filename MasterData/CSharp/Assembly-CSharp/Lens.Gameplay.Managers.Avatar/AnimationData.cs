using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AnimationData
{
	public string path;

	public List<int> propertyNames;

	public List<AnimationCurve> curves;
}
