using UnityEngine;

namespace CSnap.Client;

public class UTCAEnergyAnimConfig : UTCABaseConfig
{
	[Header("动画暂停间隔")]
	public float StopTime = 2f;

	[Header("动画速率")]
	public float Speed = 1f;

	[Header("动画帧数")]
	public int TotalFrame = 23;
}
