using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class DriftPlatformDoorData
{
	[Header("门交互物")]
	public Transform ChildRoot;

	[Header("启动时状态ID")]
	public int StateIdOfStart;

	[Header("到达时状态ID")]
	public int StateIdOfStop;
}
