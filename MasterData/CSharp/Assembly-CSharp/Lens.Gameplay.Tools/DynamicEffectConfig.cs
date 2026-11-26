using System;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DynamicEffectConfig
{
	public int id;

	public GameObject effectPrefab;

	[HideInInspector]
	public string effectPrefabPath;
}
