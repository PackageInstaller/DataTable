using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(ActorTrack))]
[CustomStyle("ActorDoTurnAroundTask")]
[HideInMenu]
public class ActorDoTurnAroundTask : ActorTaskBase
{
	public enum EHOKOMNHPMO
	{
		WorldDir,
		TargetActor
	}

	[SerializeField]
	private EHOKOMNHPMO _directionSelectionType;

	[SerializeField]
	private int targetActorId;

	[SerializeField]
	private Vector3 mDirection;

	[SerializeField]
	private bool mUseCustomDuration;

	[SerializeField]
	[Range(0.1f, 10f)]
	private float mSpeed = 1f;

	[SerializeField]
	private float mDuration;

	private LIHKKCJNFNI actor;

	private DCDGFNLILCJ mCommand;

	private bool LEEFLBEHHJD()
	{
		return _directionSelectionType == EHOKOMNHPMO.TargetActor;
	}

	public override void GHADIKFOCJJ(IPMMENMINMA BJNGHCLFJAL)
	{
		mCommand.CMDIPCEEPHO();
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (!IsCompleted && actor != null)
		{
			Vector3 aCCPPFCJFKG = FALOGGGHMHL(BJNGHCLFJAL);
			JLEAKGOFMEN.EFDGBJBDEAE eGDBNFCGDDA = new JLEAKGOFMEN.EFDGBJBDEAE
			{
				JENMMJFKBCO = (mUseCustomDuration ? 1f : mSpeed),
				FHGFCABIMMN = (mUseCustomDuration ? mDuration : 0f)
			};
			mCommand = actor.PNPONKKIJIH(aCCPPFCJFKG, eGDBNFCGDDA);
		}
	}

	public override void LKAJBCHBCKB()
	{
	}

	private Vector3 FALOGGGHMHL(IPMMENMINMA BJNGHCLFJAL)
	{
		return _directionSelectionType switch
		{
			EHOKOMNHPMO.WorldDir => mDirection, 
			EHOKOMNHPMO.TargetActor => BJNGHCLFJAL.FHFEHEKBHML(targetActorId).NKMOINJJAOP() - actor.NKMOINJJAOP(), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public override void MIOJLKOMEMC(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP)
	{
		actor = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID);
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (mCommand.EJDNGDNKGOK())
		{
			IsCompleted = true;
		}
	}

	public override void KODCLKONLGO(Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
	}

	public override void GHMPEKMPECH(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP, int NFAONOBGBNA)
	{
	}
}
