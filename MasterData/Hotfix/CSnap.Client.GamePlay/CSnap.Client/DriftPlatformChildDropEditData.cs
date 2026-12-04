using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class DriftPlatformChildDropEditData
{
	[Header("跟随移动平台一起销毁")]
	public bool DestroyWithOrgan = true;

	public Transform ChildRoot;
}
