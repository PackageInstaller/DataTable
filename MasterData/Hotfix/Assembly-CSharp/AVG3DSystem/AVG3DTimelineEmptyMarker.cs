using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace AVG3DSystem;

[DisplayName("AVG3D/空标记")]
public class AVG3DTimelineEmptyMarker : Marker, INotification
{
	[CompilerGenerated]
	private readonly PropertyName ENKOHPAHDIL__BackingField;

	public PropertyName id
	{
		[CompilerGenerated]
		get
		{
			return ENKOHPAHDIL__BackingField;
		}
	}
}
