using System;
using System.Collections.Generic;
using System.Text;
using IWanna;
using UnityEngine;

public class IGJALIBEJFB : IWannaTriggerActionBase
{
	public IWannaActorBase GIKCCEJJIDK;

	[JDIMOFDFJIA]
	public int MGHIEECMJPG;

	public bool LJLBNGMHLPI = true;

	public override FOHNHKDCDHO NLCEOGLCJCH
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("actorId", out value))
		{
			MGHIEECMJPG = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("isForward", out value))
		{
			LJLBNGMHLPI = Convert.ToInt32(value) == 1;
		}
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
		stringBuilder.Append($"isForward:{(LJLBNGMHLPI ? 1 : 0)},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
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
		EKLFDNBICIB eKLFDNBICIB = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<EKLFDNBICIB>();
		eKLFDNBICIB.LJLBNGMHLPI = LJLBNGMHLPI;
		wannaActorBase.MLPLHOKHBLE(eKLFDNBICIB);
		return true;
	}
}
