using System;
using System.Collections.Generic;
using System.Text;
using IWanna;
using UnityEngine;

public class CEHNIPKMOJN : IWannaTriggerActionBase
{
	public IWannaActorBase GIKCCEJJIDK;

	[JDIMOFDFJIA]
	public int MGHIEECMJPG;

	public Vector2 NLEPJEHDPIN;

	public override FOHNHKDCDHO NLCEOGLCJCH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void IHBEMBHOCNM()
	{
		base.IHBEMBHOCNM();
		GIKCCEJJIDK = FNOAEGPOJKD.GLFODBHFPEB(MGHIEECMJPG);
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
		stringBuilder.Append($"scale:{NLEPJEHDPIN.x}?{NLEPJEHDPIN.y},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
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
		if (DMLAAAJAFLL.TryGetValue("scale", out value))
		{
			string[] array = value.Split('?');
			NLEPJEHDPIN = new Vector2(Convert.ToSingle(array[0]), Convert.ToSingle(array[1]));
		}
	}

	public override bool DGFCIHCNDKP()
	{
		IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.IHLMGPCNGDN<IWannaActorBase>(MGHIEECMJPG);
		if (wannaActorBase == null)
		{
			return false;
		}
		JBPNAKOOIDC jBPNAKOOIDC = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<JBPNAKOOIDC>();
		jBPNAKOOIDC.NLEPJEHDPIN = NLEPJEHDPIN;
		wannaActorBase.MLPLHOKHBLE(jBPNAKOOIDC);
		return true;
	}
}
