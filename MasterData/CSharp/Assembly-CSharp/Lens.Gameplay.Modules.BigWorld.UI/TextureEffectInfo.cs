using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class TextureEffectInfo
{
	public List<int> fontSize = new List<int> { 16, 8 };

	public float delay = 0.15f;

	public float outlineAlpha = 1f;

	public float per = 1f;
}
