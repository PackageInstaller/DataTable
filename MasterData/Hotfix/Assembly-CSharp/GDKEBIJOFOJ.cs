using System;
using System.Collections.Generic;
using System.Text;
using IWanna;
using UnityEngine;

public class GDKEBIJOFOJ : IWannaTriggerActionBase
{
	public IWannaActorBase GIKCCEJJIDK;

	[JDIMOFDFJIA]
	public int MGHIEECMJPG;

	[Range(0f, 360f)]
	public float DHGMFPJDFNG;

	public override FOHNHKDCDHO NLCEOGLCJCH => FOHNHKDCDHO.ActorRotateAction;

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		PAFECFKDPBH();
		if (MGHIEECMJPG == -1)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"actorId:{MGHIEECMJPG},");
		stringBuilder.Append($"angle:{DHGMFPJDFNG},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	protected override void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("actorId", out value))
		{
			MGHIEECMJPG = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("angle", out value))
		{
			DHGMFPJDFNG = Convert.ToSingle(value);
		}
	}

	private void PAFECFKDPBH()
	{
		if (!Application.isPlaying && GIKCCEJJIDK != null)
		{
			MGHIEECMJPG = GIKCCEJJIDK.EEIHHPDOLBF;
		}
	}

	public override void GGMBBFPLMHH()
	{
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
		NJIOPAGMGMA nJIOPAGMGMA = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<NJIOPAGMGMA>();
		nJIOPAGMGMA.DHGMFPJDFNG = DHGMFPJDFNG;
		wannaActorBase.MLPLHOKHBLE(nJIOPAGMGMA);
		return true;
	}
}
