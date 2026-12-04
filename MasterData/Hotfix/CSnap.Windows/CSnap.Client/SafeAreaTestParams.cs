using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct SafeAreaTestParams
{
	[Tooltip("编辑器模拟X轴安全区域偏移")]
	public float safeTestX;

	[Tooltip("编辑器模拟Y轴安全区域偏移")]
	public float safeTestY;
}
