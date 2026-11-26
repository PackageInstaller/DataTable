using System.Collections.Generic;

namespace Lens.Gameplay.Managers.Avatar;

public class BlendShapeSettings
{
	public bool ignoreBlendShapes;

	public bool loadAllBlendShapes = true;

	public Dictionary<string, BlendShapeData> blendShapes = new Dictionary<string, BlendShapeData>();
}
