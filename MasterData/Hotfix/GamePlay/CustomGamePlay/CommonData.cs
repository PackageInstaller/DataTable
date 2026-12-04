using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class CommonData : LevelActionData
{
	[Header("延迟多长时间执行")]
	public float delayTime;
}
