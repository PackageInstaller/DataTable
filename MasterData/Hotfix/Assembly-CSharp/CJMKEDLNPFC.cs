using System;
using System.Collections.Generic;
using System.Text;
using IWanna;
using UnityEngine;

public class CJMKEDLNPFC : IWannaTriggerActionBase
{
	public IWannaActorBase GIKCCEJJIDK;

	[JDIMOFDFJIA]
	public int MGHIEECMJPG;

	public float AKCLENMNPLF = 2f;

	public override FOHNHKDCDHO NLCEOGLCJCH => FOHNHKDCDHO.BeltSpeedAction;

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		PAFECFKDPBH();
		if (MGHIEECMJPG == -1)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"actorId:{MGHIEECMJPG},");
		stringBuilder.Append($"moveSpeed:{AKCLENMNPLF},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override bool DGFCIHCNDKP()
	{
		IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.IHLMGPCNGDN<IWannaActorBase>(MGHIEECMJPG);
		if (wannaActorBase == null)
		{
			return false;
		}
		CBBFMNPDMID cBBFMNPDMID = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<CBBFMNPDMID>();
		cBBFMNPDMID.AKCLENMNPLF = AKCLENMNPLF;
		wannaActorBase.MLPLHOKHBLE(cBBFMNPDMID);
		return true;
	}

	protected override void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("actorId", out value))
		{
			MGHIEECMJPG = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("moveSpeed", out value))
		{
			AKCLENMNPLF = Convert.ToSingle(value);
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

	private void PAFECFKDPBH()
	{
		if (!Application.isPlaying && GIKCCEJJIDK != null)
		{
			MGHIEECMJPG = GIKCCEJJIDK.EEIHHPDOLBF;
		}
	}
}
