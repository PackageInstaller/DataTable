using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class TranslationTriggerAction : IWannaTriggerActionBase
{
	public IWannaActorBase targetActor;

	[JDIMOFDFJIA]
	public int actorId;

	[Range(0f, 360f)]
	public float moveAngle;

	public float speed = 1f;

	public float distance = 1f;

	private float curDistance;

	public override FOHNHKDCDHO Type => FOHNHKDCDHO.TranslationAction;

	private Vector3 MoveForward
	{
		get
		{
			float f = moveAngle * ((float)Math.PI / 180f);
			return new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f).normalized;
		}
	}

	private void PAFECFKDPBH()
	{
		if (!Application.isPlaying && targetActor != null)
		{
			actorId = targetActor.EEIHHPDOLBF;
		}
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		PAFECFKDPBH();
		if (actorId == -1)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"actorId:{actorId},");
		stringBuilder.Append($"moveAngle:{moveAngle},");
		stringBuilder.Append($"speed:{speed},");
		stringBuilder.Append($"distance:{distance},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override void IHBEMBHOCNM()
	{
		base.IHBEMBHOCNM();
		targetActor = FNOAEGPOJKD.GLFODBHFPEB(actorId);
	}

	public override void GGMBBFPLMHH()
	{
		curDistance = 0f;
	}

	protected override void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("actorId", out value))
		{
			actorId = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("moveAngle", out value))
		{
			moveAngle = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("speed", out value))
		{
			speed = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("distance", out value))
		{
			distance = Convert.ToSingle(value);
		}
	}

	public override bool DGFCIHCNDKP()
	{
		IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.IHLMGPCNGDN<IWannaActorBase>(actorId);
		if (wannaActorBase == null)
		{
			return false;
		}
		if (curDistance < distance)
		{
			float deltaTime = Time.deltaTime;
			Vector3 hCIMEMEBJCO = MoveForward * speed * deltaTime;
			IAFACANIDKF iAFACANIDKF = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<IAFACANIDKF>();
			iAFACANIDKF.GLOMABFJPLO = LCLILMAKECI.Direct;
			iAFACANIDKF.HCIMEMEBJCO = hCIMEMEBJCO;
			wannaActorBase.MLPLHOKHBLE(iAFACANIDKF);
			curDistance += hCIMEMEBJCO.magnitude;
		}
		return curDistance >= distance;
	}
}
