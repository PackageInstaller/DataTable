using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[CustomStyle("ActorDoMoveWorldPosTask")]
[JDLGJJPAOKN(typeof(ActorTrack))]
[HideInMenu]
public class ActorDoMoveWorldPosTask : ActorTaskBase
{
	[SerializeField]
	private Vector3 worldPos;

	[SerializeField]
	[Range(0f, 10f)]
	private float duration;

	private LIHKKCJNFNI mActor;

	private DCDGFNLILCJ mCommand;

	public override void GHMPEKMPECH(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP, int NFAONOBGBNA)
	{
	}

	public ActorDoMoveWorldPosTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public override void KODCLKONLGO(Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
	}

	public override void MIOJLKOMEMC(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (!IsCompleted)
		{
			mActor = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID);
			mCommand = mActor.HIJNLAHMBNG(worldPos, duration);
		}
	}

	public override void GHADIKFOCJJ(IPMMENMINMA BJNGHCLFJAL)
	{
		mCommand.CMDIPCEEPHO();
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (mCommand.EJDNGDNKGOK())
		{
			IsCompleted = true;
		}
	}

	public override void LKAJBCHBCKB()
	{
	}
}
