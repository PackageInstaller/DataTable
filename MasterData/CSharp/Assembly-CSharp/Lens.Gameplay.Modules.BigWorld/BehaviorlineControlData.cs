using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BehaviorlineControlData
{
	public string trackName;

	public string name;

	public bool independentUse;

	public int independentSkillGroup;

	public int startFrame;

	public int endFrame;

	public Color color;

	public string lineIndex;

	public bool isMainControlBehavior;

	public bool isFormationControlBehavior;

	public EBehaviorSaveType behaviorSaveType;

	public int trackGroupIndex;

	public int trackIndex;

	public List<int> eventFrame = new List<int>();

	public List<SkillBehaviorData> behaviorList = new List<SkillBehaviorData>();

	public BehaviorlineControlData Clone()
	{
		BehaviorlineControlData behaviorlineControlData = MemberwiseClone() as BehaviorlineControlData;
		behaviorlineControlData.eventFrame = new List<int>(eventFrame.Count);
		foreach (int item in eventFrame)
		{
			behaviorlineControlData.eventFrame.Add(item);
		}
		behaviorlineControlData.behaviorList = new List<SkillBehaviorData>(behaviorList.Count);
		foreach (SkillBehaviorData behavior in behaviorList)
		{
			SkillBehaviorData skillBehaviorData = UnityEngine.Object.Instantiate(behavior);
			skillBehaviorData.behaviorIndexStr = Guid.NewGuid().ToString();
			skillBehaviorData.behaviorIndex = skillBehaviorData.behaviorIndexStr.GetHashCode();
			behaviorlineControlData.behaviorList.Add(skillBehaviorData);
		}
		return behaviorlineControlData;
	}
}
