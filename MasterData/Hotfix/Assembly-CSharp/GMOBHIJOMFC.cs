using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class GMOBHIJOMFC : INHMPGLAMAO
{
	[CompilerGenerated]
	private sealed class ABNNOCMNBAI
	{
		public HIKBIPGBMCJ actor;

		public GMOBHIJOMFC _003C_003E4__this;

		public ABNNOCMNBAI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void FHNEBGJLKHM()
		{
			actor.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: false);
			_003C_003E4__this.HOBJOPKIAIN();
		}
	}

	public override void NALMLFBHNBK()
	{
	}

	public GMOBHIJOMFC()
	{
		//IL_0005: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3 < (int)/*Error near IL_0003: ldarg 52 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		ABNNOCMNBAI CS_0024_003C_003E8__locals6 = new ABNNOCMNBAI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		Singleton<HNODGCDADKL>.Instance.PFOKCIMDLLH(CBHLMCCJJEE.HEOOJPLCFJB.HCCEKGHIDPL, GAIBAAGPEPN: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorOut, CBHLMCCJJEE.HEOOJPLCFJB.HCCEKGHIDPL, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionChat, CBHLMCCJJEE.HEOOJPLCFJB.HCCEKGHIDPL, KNEIEALBCIK.LECPLDOLIBO.Out);
		if (CBHLMCCJJEE.HEOOJPLCFJB.HCCEKGHIDPL == 0)
		{
			Singleton<JPEAOPCAEDK>.Instance.HNAFAKEHJHJ();
			return;
		}
		CS_0024_003C_003E8__locals6.actor = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(CBHLMCCJJEE.HEOOJPLCFJB.HCCEKGHIDPL);
		if (CS_0024_003C_003E8__locals6.actor != null)
		{
			CS_0024_003C_003E8__locals6.actor.JFDGPGHLCKL(1f, () =>
			{
				CS_0024_003C_003E8__locals6.actor.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: false);
				CS_0024_003C_003E8__locals6._003C_003E4__this.HOBJOPKIAIN();
			});
		}
		else
		{
			HOBJOPKIAIN();
		}
	}

	public override void GCOIBHGFMOC()
	{
	}
}
