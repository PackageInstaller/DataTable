using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct FCreateMinionParam
{
	[Header("召唤怪物id")]
	public int MonsterInstanceId;

	[Header("持续时间(秒), 0无限")]
	public float Lifetime;
}
