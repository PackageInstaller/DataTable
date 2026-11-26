using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

[Serializable]
public class ShatteredPlatformCfgData
{
	public string fissureTag;

	public string spTag;

	public int interactId;

	public int midiHeroId;

	public int aimSkill;

	public int shootSkill;

	public Vector3 shootCameraOffset;

	public int maxTargetCount;

	public List<int> targetSequence;

	public string spAnimRise;

	public string spAnimIdle;

	public string spAnimMerge;

	public string spAnimShatter;

	public string spAnimTriggerInactiveFromShatter;

	public string spAnimTriggerInactiveFromMerge;

	public string fissureAnimLowEnergy;

	public string fissureAnimHighEnergy;

	public string fissureAnimConvergeEnergy;

	public string fissureAnimExtinct;

	public Action onStop;

	public Action onFinish;

	public Action<bool> onTriggerStateChange;
}
