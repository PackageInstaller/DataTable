using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("Audio")]
[JDLGJJPAOKN(typeof(ActorTrack))]
public class ActorLipsVoiceTask : ActorTaskBase
{
	[SerializeField]
	private int lipsVoiceId;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (!IsCompleted)
		{
			BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).JPFJMLBHDKM(lipsVoiceId);
			IsCompleted = true;
		}
	}

	public ActorLipsVoiceTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}
}
