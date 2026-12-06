using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[JDLGJJPAOKN(typeof(ModifyTimeScaleTrack))]
public class ModifyTimeScaleMarker : Marker, INotification
{
	[FormerlySerializedAs("Scale")]
	[FormerlySerializedAs("Speed")]
	public float TimeScale = 1f;

	public unsafe PropertyName id
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x24*/;
		}
	}
}
