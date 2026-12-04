using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct PlatformSVCItem
{
	public RuntimePlatform platform;

	public ShaderVariantCollection[] collections;
}
