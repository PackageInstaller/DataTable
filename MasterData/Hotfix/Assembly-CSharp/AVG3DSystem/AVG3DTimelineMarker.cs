using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace AVG3DSystem;

[DisplayName("AVG3D/TimelineMarker")]
public class AVG3DTimelineMarker : Marker, INotification, INotificationOptionProvider
{
	[SerializeField]
	private uint avgContentId;

	[SerializeField]
	private string speakerName = "";

	[SerializeField]
	private string voiceId = "";

	[SerializeField]
	private string femaleVoiceId = "";

	[SerializeField]
	[Space(20f)]
	private bool retroactive;

	[SerializeField]
	private bool emitOnce;

	public PropertyName id
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public uint AvgContentId => avgContentId;

	public string SpeakerName => speakerName;

	public string VoiceId => voiceId;

	public string FemaleVoiceId => femaleVoiceId;

	public NotificationFlags flags => (NotificationFlags)((retroactive ? 2 : 0) | (emitOnce ? 4 : 0));
}
