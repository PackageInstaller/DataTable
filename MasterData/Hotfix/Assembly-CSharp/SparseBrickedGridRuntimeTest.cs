using System;
using UnityEngine;

[Obsolete("请使用材质音效工作台或 DebugDarKovFootstepAudio。")]
[AddComponentMenu("")]
public sealed class SparseBrickedGridRuntimeTest : MonoBehaviour
{
	[HideInInspector]
	public TextAsset gridBytes;

	[HideInInspector]
	public Transform reference;

	[HideInInspector]
	public bool showWireCubes;

	[HideInInspector]
	public int halfExtent = 8;

	[HideInInspector]
	public float cubeAlpha = 0.3f;
}
