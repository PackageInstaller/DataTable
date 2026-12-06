using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class TimerIDEventTrigger : IWannaTriggerBase
{
	public uint timerID;

	public float duration;

	[NonSerialized]
	private bool mIsExcuting;

	private float runtimeTimer;

	public override HFHNMKGMMKO Type
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint TimerID => timerID;

	protected override IGLBBNGNMDB HPEMFOAJBLD()
	{
		if (mStatus == IGLBBNGNMDB.Suspend && !mIsExcuting)
		{
			return IGLBBNGNMDB.Suspend;
		}
		runtimeTimer += Time.deltaTime;
		if (runtimeTimer < duration)
		{
			return IGLBBNGNMDB.Running;
		}
		return CEIFFJFKOJH();
	}

	protected override void EPAEMFLAKDN()
	{
		base.EPAEMFLAKDN();
		mIsExcuting = false;
		runtimeTimer = 0f;
	}

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		mIsExcuting = false;
		runtimeTimer = 0f;
		CEGJEFDDHMG.IMEHFOJFKKB.NDCBCMJKPEF(TimerID, DPEDNHAANIK);
	}

	private void DPEDNHAANIK()
	{
		mIsExcuting = true;
		runtimeTimer = 0f;
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"duration:{duration},");
		stringBuilder.Append($"timerID:{timerID},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override void FKBEHNIDJED()
	{
		base.FKBEHNIDJED();
		CEGJEFDDHMG.IMEHFOJFKKB.FHLKNGOMDDH(TimerID, DPEDNHAANIK);
	}

	public override void IDFLDEACODM(JOFLICKAFED JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		IDictionary<string, string> dictionary = NEDKNALGBBO(JDNMKPCKAOB);
		string value = string.Empty;
		if (dictionary.TryGetValue("duration", out value))
		{
			duration = Convert.ToSingle(value);
		}
		if (dictionary.TryGetValue("timerID", out value))
		{
			timerID = Convert.ToUInt32(value);
		}
	}
}
