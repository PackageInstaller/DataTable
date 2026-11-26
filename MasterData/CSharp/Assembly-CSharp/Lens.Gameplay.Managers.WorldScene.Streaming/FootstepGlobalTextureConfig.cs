using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class FootstepGlobalTextureConfig : ScriptableObject
{
	[Serializable]
	public class TextureStateEntry
	{
		public string textureName;

		public string texturePath;

		public string selector;

		public bool isManual;
	}

	public List<TextureStateEntry> entries = new List<TextureStateEntry>();

	public const string ConfigPath = "Assets/Program/WorldFootstep/FootstepGlobalTextureConfig.asset";

	public static FootstepGlobalTextureConfig GetOrCreate()
	{
		return null;
	}
}
