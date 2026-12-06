using System;
using System.Collections.Generic;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovInterestPointManagerInstanceConfig
{
	[HideInInspector]
	public string syncOriginId;

	public uint managerId;

	public uint templateId;

	public uint defaultSpawn = 1u;

	public string managerName;

	public uint entryIobjUid;

	public string customParam;

	public string note;

	public List<uint> relatedMonsterBatchIds = new List<uint>();

	public List<DarkovInterestPointWaveConfig> waves = new List<DarkovInterestPointWaveConfig>();
}
