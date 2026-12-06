using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Barrack.TimelineTool.BarrackTimelineCamera;

[MenuCategory("军营/标记")]
[DisplayName("自定义标记")]
public class BarrackFrameMessageMaker : Marker, INotification, INotificationOptionProvider
{
	[CompilerGenerated]
	private readonly PropertyName ENKOHPAHDIL__BackingField;

	public virtual NotificationFlags flags
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public virtual PropertyName id
	{
		[CompilerGenerated]
		get
		{
			return ENKOHPAHDIL__BackingField;
		}
	}
}
