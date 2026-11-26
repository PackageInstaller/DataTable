using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BehaviorlineTrackControlData : ScriptableObject
{
	public long subSkillUniqueId;

	public int trackIndex;

	public bool mute;

	public TrackTargetExecutionEnvironment targetExecutionEnvironment = TrackTargetExecutionEnvironment.AllClient;

	public bool multiplayerDisabled;

	public int trackGroupIndex;

	public List<BehaviorlineControlData> behaviorlineControl = new List<BehaviorlineControlData>();

	public BehaviorlineTrackControlData Clone()
	{
		BehaviorlineTrackControlData behaviorlineTrackControlData = ScriptableObject.CreateInstance<BehaviorlineTrackControlData>();
		behaviorlineTrackControlData.subSkillUniqueId = subSkillUniqueId;
		behaviorlineTrackControlData.trackIndex = trackIndex;
		behaviorlineTrackControlData.mute = mute;
		behaviorlineTrackControlData.trackGroupIndex = trackGroupIndex;
		behaviorlineTrackControlData.behaviorlineControl = new List<BehaviorlineControlData>(behaviorlineControl.Count);
		foreach (BehaviorlineControlData item in behaviorlineControl)
		{
			behaviorlineTrackControlData.behaviorlineControl.Add(item.Clone());
		}
		return behaviorlineTrackControlData;
	}
}
