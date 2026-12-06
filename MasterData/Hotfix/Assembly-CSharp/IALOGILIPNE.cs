using CommonFrameWork;
using GF2.Message;

public class IALOGILIPNE : JCHOHHNPDKG
{
	public override void FAHBAIGEDHJ(PMHLCLKODFC FFFGAJGEOLP, JCHOHHNPDKG PPDCFMMNJGJ)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000014u, null);
		if (!FFFGAJGEOLP.GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming))
		{
			BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO?.HHCHALBBAAK((BDMBBEEBBJP dzPlayer) =>
			{
				if (!dzPlayer.MIJNGOJPJON.ACLMJIBMBNA())
				{
					dzPlayer.MIJNGOJPJON.CMDJEBEJEFH(GDNJEEPOOGJ: true);
				}
			});
		}
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
	}

	public IALOGILIPNE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xCC*/;
	}

	public override void DNGDPHAKNPH(PMHLCLKODFC FFFGAJGEOLP)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unsupported input type for neg.
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)(-(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/)) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override void GDFIIIIBNKO(PMHLCLKODFC FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000014u, this);
		if (FFFGAJGEOLP.LHGGJCBBHBA.DCNCKLOKFJM != 16)
		{
			BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO?.HHCHALBBAAK((BDMBBEEBBJP dzPlayer) =>
			{
				dzPlayer?.KGEIICEKNJL.LGMOLDJKBNA();
			});
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}
}
