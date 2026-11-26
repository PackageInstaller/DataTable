using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class AudioBehaviorData : SkillBehaviorData
{
	public string audioName = "";

	public string audioEventName = "";

	public bool reflectToID;

	public bool loop;

	public bool fadeOut;

	public bool withTimeline;

	public bool stopOnStoryStart = true;

	public string audioPackage = "";

	public int fadeOutDuration = 300;

	public bool cdOpen;

	public int cdTime;

	public int cdDevOffsetTime;

	public int cdAddOffsetTime;

	public List<OffsetData> offsetData = new List<OffsetData>();

	public List<AudioGroupData> AudioNameData = new List<AudioGroupData>();

	public bool IsRandomSelect = true;

	public uint AudioGroupID;

	public uint FollowGroupID;

	public override Type runtimeType => typeof(AudioBehavior);

	public override bool runOnRemote => true;
}
