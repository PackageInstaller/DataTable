using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TrackGroupSelectBehaviorData : SkillBehaviorData
{
	public enum ETrackGroup
	{
		Group_0 = 1,
		Group_1 = 2,
		Group_2 = 4,
		Group_3 = 8,
		Group_4 = 0x10,
		Group_5 = 0x20,
		Group_6 = 0x40,
		Group_7 = 0x80,
		Group_8 = 0x100,
		Group_9 = 0x200,
		Group_10_HeartWeave = 0x400,
		Group_11_HeartWeave = 0x800,
		Group_12_HeartWeave = 0x1000,
		Group_13_HeartWeave = 0x2000,
		Group_14_HeartWeave = 0x4000,
		Group_15_HeartWeave = 0x8000,
		Group_16_HeartWeave = 0x10000,
		Group_17 = 0x20000,
		Group_18 = 0x40000,
		Group_19 = 0x80000,
		Group_20 = 0x100000
	}

	public List<int> functionParam = new List<int>();

	public List<string> functionKeys = new List<string>();

	public int defaultSelectGroup;

	public List<Vector3Int> conditions = new List<Vector3Int>();

	public override Type runtimeType => typeof(TrackGroupSelectBehavior);

	public override bool runOnRemote => true;
}
