using UnityEngine;

namespace Lens.Gameplay.Story;

public enum EStoryTimelineActionEnd
{
	[InspectorName("Clip结束")]
	ClipEnd,
	[InspectorName("Timeline结束")]
	TimelineEnd,
	[InspectorName("片段结束")]
	FragmentEnd,
	[InspectorName("不结束")]
	StoryEnd
}
