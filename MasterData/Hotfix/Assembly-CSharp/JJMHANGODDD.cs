using System;
using System.Collections.Generic;
using System.Text;
using IWanna;
using UnityEngine;

public class JJMHANGODDD : IWannaTriggerActionBase
{
	public IWannaActorBase GIKCCEJJIDK;

	[JDIMOFDFJIA]
	public int MGHIEECMJPG;

	[Range(0f, 360f)]
	public float OPIMPIENAIF;

	public float GMLNMKJCLGK = 1f;

	public GIJIJFJHFEM ELFIPGCHNAJ;

	public override FOHNHKDCDHO NLCEOGLCJCH
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void GGMBBFPLMHH()
	{
	}

	protected override void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("actorId", out value))
		{
			MGHIEECMJPG = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("moveAngle", out value))
		{
			OPIMPIENAIF = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("speed", out value))
		{
			GMLNMKJCLGK = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("moveFunc", out value))
		{
			ELFIPGCHNAJ = (GIJIJFJHFEM)Convert.ToInt32(value);
		}
	}

	public override void IHBEMBHOCNM()
	{
		base.IHBEMBHOCNM();
		GIKCCEJJIDK = FNOAEGPOJKD.GLFODBHFPEB(MGHIEECMJPG);
	}

	public override bool DGFCIHCNDKP()
	{
		IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.IHLMGPCNGDN<IWannaActorBase>(MGHIEECMJPG);
		if (wannaActorBase == null)
		{
			return false;
		}
		IAFACANIDKF iAFACANIDKF = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<IAFACANIDKF>();
		iAFACANIDKF.GLOMABFJPLO = LCLILMAKECI.StartMove;
		iAFACANIDKF.OPIMPIENAIF = OPIMPIENAIF;
		iAFACANIDKF.GMLNMKJCLGK = GMLNMKJCLGK;
		iAFACANIDKF.ELFIPGCHNAJ = ELFIPGCHNAJ;
		wannaActorBase.MLPLHOKHBLE(iAFACANIDKF);
		return true;
	}

	private void PAFECFKDPBH()
	{
		if (!Application.isPlaying && GIKCCEJJIDK != null)
		{
			MGHIEECMJPG = GIKCCEJJIDK.EEIHHPDOLBF;
		}
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		PAFECFKDPBH();
		if (MGHIEECMJPG == -1)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"actorId:{MGHIEECMJPG},");
		stringBuilder.Append($"moveAngle:{OPIMPIENAIF},");
		stringBuilder.Append($"speed:{GMLNMKJCLGK},");
		stringBuilder.Append($"moveFunc:{(int)ELFIPGCHNAJ},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}
}
