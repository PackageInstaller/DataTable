using System;
using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable;

[Serializable]
public class ObjectTriggerAreaConfig
{
	[Serializable]
	public enum EAutoActivationControlPoint
	{
		None,
		PlayableObjectCreate,
		ObjectInstanceCreate,
		ObjectInstanceDestroy,
		PlayableStart
	}

	public List<EAutoActivationControlPoint> autoActivatePoints;

	public List<EAutoActivationControlPoint> autoInactivatePoints;

	public int worldAreaConfigId;

	public int areaTriggerConfigId;

	public bool isDynamic;
}
