using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class COHNAOEOCKE : global::NPKGDBFGJDL<OFHGLIEGCED>
{
	[CompilerGenerated]
	private sealed class CDGNKCEIHCN
	{
		public COHNAOEOCKE _003C_003E4__this;

		public OFHGLIEGCED cmd;

		public CDGNKCEIHCN()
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

		internal void PONBONNEMNM()
		{
			_003C_003E4__this.CFJLMCGFMIL(cmd);
		}
	}

	private void CFJLMCGFMIL(OFHGLIEGCED FJIJPJEHALB)
	{
		if (FJIJPJEHALB.DOPNDNCHIAB)
		{
			FJIJPJEHALB.CHOJAILHNIJ.JILALONNJLE.PPLFOJFOEFD.CIAEDPEJOJI("StunStart");
			FJIJPJEHALB.CHOJAILHNIJ.JILALONNJLE.PPLFOJFOEFD.HOFNHGOGACB("IsStun", IMBDBDFDNLH: true);
			return;
		}
		FJIJPJEHALB.CHOJAILHNIJ.JILALONNJLE.PPLFOJFOEFD.HOFNHGOGACB("IsStun", IMBDBDFDNLH: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(693u, FJIJPJEHALB.FGHIOHCPJCF);
		if (FJIJPJEHALB.CEKCFEEBNHC)
		{
			FJIJPJEHALB.CHOJAILHNIJ.JILALONNJLE.PPLFOJFOEFD.CIAEDPEJOJI("StunEnd");
		}
	}

	protected override void CINCEPAENNM()
	{
		CDGNKCEIHCN CS_0024_003C_003E8__locals8 = new CDGNKCEIHCN();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.cmd = KKNCJOINMJC;
		if (CS_0024_003C_003E8__locals8.cmd.CHOJAILHNIJ is HCMEGELGGDA hCMEGELGGDA)
		{
			AKPKMLFLGDP aKPKMLFLGDP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.BDAKCEJPGGK;
			if (aKPKMLFLGDP != null && aKPKMLFLGDP.FMHDOCKNKHF)
			{
				Animator animator = hCMEGELGGDA.JEMOHMDKCNI?.HFDJAMHIMAA<Animator>();
				if (animator != null && !aKPKMLFLGDP.GNGFEBDBAMJ(animator, BCCDPFLHLLJ.Stun))
				{
					EMHAJIENILF eKKHGACDHMG = new EMHAJIENILF(CS_0024_003C_003E8__locals8.cmd.CHOJAILHNIJ, animator, BCCDPFLHLLJ.Stun, () =>
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.CFJLMCGFMIL(CS_0024_003C_003E8__locals8.cmd);
					});
					CS_0024_003C_003E8__locals8.cmd.BAKFHMJIJCA(eKKHGACDHMG);
					return;
				}
			}
		}
		CFJLMCGFMIL(CS_0024_003C_003E8__locals8.cmd);
	}
}
