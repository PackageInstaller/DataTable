using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class MonsterDeSpawnData : CommonData
{
	[Header("是否指定表ID")]
	public bool SpecificInstanceId;

	[Header("Instance表Id")]
	public int InstanceId = -1;

	[Tooltip("静默移除，不参与统计")]
	public bool SilentRemove = true;
}
