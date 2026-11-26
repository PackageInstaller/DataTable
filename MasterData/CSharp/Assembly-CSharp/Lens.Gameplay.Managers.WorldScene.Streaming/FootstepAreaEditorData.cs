using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class FootstepAreaEditorData : ScriptableObject
{
	[Serializable]
	public class FootstepTexture
	{
		public string textureName;

		public string selector;

		public bool isSameName;
	}

	public List<FootstepTexture> footstepTextures = new List<FootstepTexture>();
}
