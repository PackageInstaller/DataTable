using System;
using System.Collections.Generic;
using System.Text;
using IWanna;
using UnityEngine;

public class HJGEFGGLKON : IWannaTriggerActionBase
{
	public IWannaActorBase GIKCCEJJIDK;

	[JDIMOFDFJIA]
	public int MGHIEECMJPG;

	public bool EPLGPPIICMC = true;

	public float ABJOGHMAAGF = 0.5f;

	public override FOHNHKDCDHO NLCEOGLCJCH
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

	public override bool DGFCIHCNDKP()
	{
		IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.IHLMGPCNGDN<IWannaActorBase>(MGHIEECMJPG);
		if (wannaActorBase == null)
		{
			return false;
		}
		GGCJKBNEGDI gGCJKBNEGDI = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<GGCJKBNEGDI>();
		gGCJKBNEGDI.EPLGPPIICMC = EPLGPPIICMC;
		gGCJKBNEGDI.EMKAHBGLMBE = ABJOGHMAAGF;
		wannaActorBase.MLPLHOKHBLE(gGCJKBNEGDI);
		return true;
	}

	private void PAFECFKDPBH()
	{
		if (!Application.isPlaying && GIKCCEJJIDK != null)
		{
			MGHIEECMJPG = GIKCCEJJIDK.EEIHHPDOLBF;
		}
	}

	public override void IHBEMBHOCNM()
	{
		base.IHBEMBHOCNM();
		GIKCCEJJIDK = FNOAEGPOJKD.GLFODBHFPEB(MGHIEECMJPG);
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
		if (DMLAAAJAFLL.TryGetValue("IsFadeOut", out value))
		{
			EPLGPPIICMC = Convert.ToInt32(value) == 1;
		}
		if (DMLAAAJAFLL.TryGetValue("FadeOutTime", out value))
		{
			ABJOGHMAAGF = Convert.ToSingle(value);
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
		stringBuilder.Append("IsFadeOut:" + (EPLGPPIICMC ? "1" : "0") + ",");
		stringBuilder.Append($"FadeOutTime:{ABJOGHMAAGF},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}
}
