using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class ActorMorphMouthInfo
{
	public string clipName = string.Empty;

	public List<ActorMorphMouthShapeInfo> shapeList = new List<ActorMorphMouthShapeInfo>();
}
