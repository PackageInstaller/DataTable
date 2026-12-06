using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace AVG3DSystem;

[DisplayName("AVG3D/【页面停留时长】标记")]
public class AVG3DPageHoldTimelineMarker : Marker
{
	[SerializeField]
	private string dialogTextId = "";

	public string DialogTextId => dialogTextId;
}
