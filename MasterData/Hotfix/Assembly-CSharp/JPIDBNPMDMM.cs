using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class JPIDBNPMDMM : CNIGJLLFHJL
{
	[CompilerGenerated]
	private sealed class CDOKPLGDJLH
	{
		public JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.BEPFMHLBBOM result;

		public JPIDBNPMDMM _003C_003E4__this;

		internal void FHNEBGJLKHM(object o)
		{
			MLOBFBNHHHG lCHDHKPOFMB = new MLOBFBNHHHG(1, result.EKBDOEHHIKL, result.KPKKJEPOBKD, result.KMJFHKHIHJC, result.KNJOBLKPBAO, 0u, 0u, _003C_003E4__this.PDCPNCHGPCL.HJMAHGFAMDE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourDispatchDialog, lCHDHKPOFMB);
		}

		public CDOKPLGDJLH()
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

		internal void EABIEPKGMJJ(object o)
		{
			int eBKOMKJLDGG = Mathf.CeilToInt((float)(((Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA >= 0) ? Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA : 0) * _003C_003E4__this.PDCPNCHGPCL.HJMAHGFAMDE) / 100f) + result.EKBDOEHHIKL;
			MLOBFBNHHHG lCHDHKPOFMB = new MLOBFBNHHHG(1, eBKOMKJLDGG, result.KPKKJEPOBKD, result.KMJFHKHIHJC, result.KNJOBLKPBAO)
			{
				HEDCPPCEKLP = _003C_003E4__this.CCPBMMPLHCM,
				CJFIHOFKGBI = 0u
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourCompareDialog, lCHDHKPOFMB);
		}
	}

	private void LCJPHCHEHGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP)DKMPBDOFJNA.PGLIFEADPLM == JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.Loot)
		{
			HOBJOPKIAIN();
		}
	}

	protected override void EANFJGHKCNK()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected override void HPEMFOAJBLD(JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.BEPFMHLBBOM PLDNADKNAIA)
	{
		CDOKPLGDJLH CS_0024_003C_003E8__locals13 = new CDOKPLGDJLH();
		CS_0024_003C_003E8__locals13.result = PLDNADKNAIA;
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnConfirmEvent, LCJPHCHEHGO);
		if (CCPBMMPLHCM == 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideCommandPanel, null, null);
			IGEEDENCGJL(0.1f, (object o) =>
			{
				MLOBFBNHHHG lCHDHKPOFMB = new MLOBFBNHHHG(1, CS_0024_003C_003E8__locals13.result.EKBDOEHHIKL, CS_0024_003C_003E8__locals13.result.KPKKJEPOBKD, CS_0024_003C_003E8__locals13.result.KMJFHKHIHJC, CS_0024_003C_003E8__locals13.result.KNJOBLKPBAO, 0u, 0u, CS_0024_003C_003E8__locals13._003C_003E4__this.PDCPNCHGPCL.HJMAHGFAMDE);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourDispatchDialog, lCHDHKPOFMB);
			});
		}
		else if (CCPBMMPLHCM != 0 && PDCPNCHGPCL.PGNNCENKBHL == 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideCommandPanel, null, null);
			IGEEDENCGJL(0.1f, (object o) =>
			{
				int eBKOMKJLDGG = Mathf.CeilToInt((float)(((Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA >= 0) ? Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA : 0) * CS_0024_003C_003E8__locals13._003C_003E4__this.PDCPNCHGPCL.HJMAHGFAMDE) / 100f) + CS_0024_003C_003E8__locals13.result.EKBDOEHHIKL;
				MLOBFBNHHHG lCHDHKPOFMB = new MLOBFBNHHHG(1, eBKOMKJLDGG, CS_0024_003C_003E8__locals13.result.KPKKJEPOBKD, CS_0024_003C_003E8__locals13.result.KMJFHKHIHJC, CS_0024_003C_003E8__locals13.result.KNJOBLKPBAO)
				{
					HEDCPPCEKLP = CS_0024_003C_003E8__locals13._003C_003E4__this.CCPBMMPLHCM,
					CJFIHOFKGBI = 0u
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourCompareDialog, lCHDHKPOFMB);
			});
		}
		else
		{
			HOBJOPKIAIN();
		}
	}

	protected override void MHEEICBDOEE()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}
}
