using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskOpenStoryData : TaskActionBaseData
{
	[ProtoMember(2201)]
	public long storyId { get; set; }

	[ProtoMember(2204)]
	public bool isContinuous { get; set; }

	[ProtoMember(2205)]
	public bool isPlayEndCb { get; set; }

	[ProtoMember(2206)]
	public List<long> taskNpcList { get; set; }

	[ProtoMember(2207)]
	public List<int> worldNpcList { get; set; }

	[ProtoMember(2208)]
	public float storyRange { get; set; }

	[ProtoMember(2209)]
	public int storyBirthId { get; set; }

	[ProtoMember(2210)]
	public int storySceneId { get; set; }

	[ProtoMember(2211)]
	public Vector3Data storyPosition { get; set; }

	[ProtoMember(2212)]
	public bool isSkipFadeIn { get; set; }
}
