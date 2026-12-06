using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class OMCFOKBGCEP : global::NPKGDBFGJDL<MKIONJPEHJB>
{
	[CompilerGenerated]
	private sealed class ABMIJHMDHBH
	{
		public NCNLJOAEJGK finalGrid;

		public OMCFOKBGCEP _003C_003E4__this;

		public ABMIJHMDHBH()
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
			if (_003C_003E4__this.KKNCJOINMJC.FGHIOHCPJCF is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.DIFFLAMCCHH(finalGrid);
			}
			_003C_003E4__this.KKNCJOINMJC.FGHIOHCPJCF.BEPDNMEENHG(finalGrid);
		}
	}

	protected override void CINCEPAENNM()
	{
		IReadOnlyList<uint> readOnlyList = KKNCJOINMJC.KMJFHKHIHJC.LPKNPCOLKDJ;
		if (KKNCJOINMJC.FGHIOHCPJCF.BHHDFGNPJGE.GPNEDNDNELJ == readOnlyList.get_Item(readOnlyList.Count - 1))
		{
			return;
		}
		if (KKNCJOINMJC.FGHIOHCPJCF.GLIINMBDFHA != null)
		{
			KKNCJOINMJC.FGHIOHCPJCF.NHPOFICHDFB(null);
			KKNCJOINMJC.FGHIOHCPJCF.JILALONNJLE.PPLFOJFOEFD.CIAEDPEJOJI("Reset");
		}
		if (KKNCJOINMJC.FGHIOHCPJCF is HCMEGELGGDA hCMEGELGGDA && hCMEGELGGDA.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(221060u, hCMEGELGGDA, readOnlyList);
		}
		NCNLJOAEJGK nCNLJOAEJGK = KKNCJOINMJC.FGHIOHCPJCF.BHHDFGNPJGE;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK2 = KKNCJOINMJC.NLFNBAOCONH.EFNOKNLJFLE(readOnlyList.get_Item(i));
			if (i == readOnlyList.Count - 1 && (KKNCJOINMJC.KMJFHKHIHJC.LJENIPPOOHC || !nCNLJOAEJGK2.HIIPEIBDAAI(nCNLJOAEJGK)))
			{
				KKNCJOINMJC.BAKFHMJIJCA(new LCFHLOGPAGA(KKNCJOINMJC.FGHIOHCPJCF, nCNLJOAEJGK2, nCNLJOAEJGK2.DNDDFBCEICN, KKNCJOINMJC.KMJFHKHIHJC.LJENIPPOOHC, KKNCJOINMJC.KMJFHKHIHJC.LJENIPPOOHC, null));
				continue;
			}
			Vector3 aCCPPFCJFKG = nCNLJOAEJGK2.FIKBKOKEOIB - nCNLJOAEJGK.FIKBKOKEOIB;
			KKNCJOINMJC.BAKFHMJIJCA(new MNPBGGBPCKO(KKNCJOINMJC.FGHIOHCPJCF, aCCPPFCJFKG, nCNLJOAEJGK2, KKNCJOINMJC.JENMMJFKBCO));
			nCNLJOAEJGK = nCNLJOAEJGK2;
		}
		if (KKNCJOINMJC.KMJFHKHIHJC.LJENIPPOOHC)
		{
			return;
		}
		ABMIJHMDHBH CS_0024_003C_003E8__locals6 = new ABMIJHMDHBH();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.finalGrid = KKNCJOINMJC.NLFNBAOCONH.EFNOKNLJFLE(readOnlyList.get_Item(readOnlyList.Count - 1));
		KKNCJOINMJC.BAKFHMJIJCA(new AOFABMIFBMC(KKNCJOINMJC.FGHIOHCPJCF, () =>
		{
			if (CS_0024_003C_003E8__locals6._003C_003E4__this.KKNCJOINMJC.FGHIOHCPJCF is HCMEGELGGDA hCMEGELGGDA3)
			{
				hCMEGELGGDA3.DIFFLAMCCHH(CS_0024_003C_003E8__locals6.finalGrid);
			}
			CS_0024_003C_003E8__locals6._003C_003E4__this.KKNCJOINMJC.FGHIOHCPJCF.BEPDNMEENHG(CS_0024_003C_003E8__locals6.finalGrid);
		}));
		if (KKNCJOINMJC.FGHIOHCPJCF is HCMEGELGGDA hCMEGELGGDA2)
		{
			hCMEGELGGDA2.IILFOCDAFBK();
		}
	}
}
