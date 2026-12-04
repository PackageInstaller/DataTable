using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class LevelUnitBindEditDropData
{
	[Tooltip("LevelUnitBindInstance表ID")]
	[Header("LevelUnitBindInstance表ID")]
	public int InstanceId;

	[Tooltip("指定分组ID")]
	[Header("指定分组ID")]
	public int Group;

	[Tooltip("在该分组内的序号")]
	[Header("在该分组内的序号")]
	public int Index;
}
