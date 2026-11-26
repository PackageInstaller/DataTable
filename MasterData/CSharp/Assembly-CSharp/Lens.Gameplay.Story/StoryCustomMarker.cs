using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[DisplayName("剧情标记/剧情标记")]
public class StoryCustomMarker : Marker
{
	public enum MarkerType
	{
		[InspectorName("跳过断点")]
		SkipBreak
	}

	public MarkerType markerType;
}
