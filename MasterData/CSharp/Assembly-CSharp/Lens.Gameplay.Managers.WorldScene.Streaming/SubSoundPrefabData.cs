using System;
using AK.Wwise;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[Serializable]
public class SubSoundPrefabData
{
	public string name;

	public Vector3 position;

	public Quaternion rotation;

	public Vector3 localScale;

	public string eventName;

	public AkMultiPositionType multiPositionType;

	public WwiseTriggerType wwiseTriggerType;
}
