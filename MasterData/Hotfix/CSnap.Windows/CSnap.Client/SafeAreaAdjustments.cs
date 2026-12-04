using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct SafeAreaAdjustments
{
	[Range(0f, 1f)]
	[Tooltip("左侧安全区域缩放比例")]
	public float left;

	[Range(0f, 1f)]
	[Tooltip("右侧安全区域缩放比例")]
	public float right;

	[Range(0f, 1f)]
	[Tooltip("顶部安全区域缩放比例")]
	public float top;

	[Range(0f, 1f)]
	[Tooltip("底部安全区域缩放比例")]
	public float bottom;
}
