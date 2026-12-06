using System;
using System.Collections.Generic;
using System.Text;
using IWanna;
using UnityEngine;

public class GFLHDMJCPHM : IWannaTriggerActionBase
{
	public IWannaActorBase GIKCCEJJIDK;

	[JDIMOFDFJIA]
	public int MGHIEECMJPG;

	public Transform IEELGIJIDAL;

	public float CCJMJAKLEIF = 0.5f;

	public override FOHNHKDCDHO NLCEOGLCJCH => FOHNHKDCDHO.ActorTranslationAction;

	public override void IHBEMBHOCNM()
	{
		base.IHBEMBHOCNM();
		GIKCCEJJIDK = FNOAEGPOJKD.GLFODBHFPEB(MGHIEECMJPG);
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
		stringBuilder.Append($"moveTime:{CCJMJAKLEIF},");
		stringBuilder.Append($"target:{IEELGIJIDAL.position.x}?{IEELGIJIDAL.position.y}?{IEELGIJIDAL.position.z},");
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
		if (DMLAAAJAFLL.TryGetValue("moveTime", out value))
		{
			CCJMJAKLEIF = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("target", out value))
		{
			string[] array = value.Split('?');
			IEELGIJIDAL = FNOAEGPOJKD.KBHGDMJNMBN(JDNMKPCKAOB.HFNHLPHPGOP.LFCNCMBIFOC);
			IEELGIJIDAL.name = $"ActionPoint_{Id}";
			IEELGIJIDAL.transform.position = new Vector3(Convert.ToSingle(array[0]), Convert.ToSingle(array[1]), Convert.ToSingle(array[2]));
		}
	}

	public override bool DGFCIHCNDKP()
	{
		IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.IHLMGPCNGDN<IWannaActorBase>(MGHIEECMJPG);
		if (wannaActorBase == null)
		{
			return false;
		}
		IAFACANIDKF iAFACANIDKF = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<IAFACANIDKF>();
		iAFACANIDKF.GLOMABFJPLO = LCLILMAKECI.TransformTarget;
		iAFACANIDKF.IEELGIJIDAL = IEELGIJIDAL;
		iAFACANIDKF.LMPKNNDBFFF = CCJMJAKLEIF;
		wannaActorBase.MLPLHOKHBLE(iAFACANIDKF);
		return true;
	}

	public override void GGMBBFPLMHH()
	{
	}

	private void PAFECFKDPBH()
	{
		if (!Application.isPlaying && GIKCCEJJIDK != null)
		{
			MGHIEECMJPG = GIKCCEJJIDK.EEIHHPDOLBF;
		}
	}
}
