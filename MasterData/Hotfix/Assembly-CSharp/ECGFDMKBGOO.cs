using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using SuperScrollView;
using UnityEngine;

public class ECGFDMKBGOO : OGCELHEDEOL
{
	[CompilerGenerated]
	private sealed class NPLBMEFMDMK
	{
		public ECGFDMKBGOO _003C_003E4__this;

		public CCLIEPEBJPB data;

		public NPLBMEFMDMK()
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

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.GIHMMLNNCLB(data);
		}
	}

	private ComScreenItemV2 DEHEFBAMMLN;

	private List<CCLIEPEBJPB> MOLLBAIAKEA = new List<CCLIEPEBJPB>();

	public override void FJCKNDEFDKB()
	{
		base.FJCKNDEFDKB();
		CIKOMNEDFOD.IJLCPDBIFMK(KFPHNKPNIPP, IBKHNIKNMJB);
		List<CCLIEPEBJPB> jPFCMHEDDEJ = Singleton<KOBBPNOHLFJ>.Instance.NFHIBJJKPID();
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.GIPMDINICKO(CIKOMNEDFOD.ADOAMOFNPGJ(), jPFCMHEDDEJ, HLJGLJDHNLF);
		CIKOMNEDFOD.HALBLDBLPBA(KGLHBNLBMMA: true);
		CIKOMNEDFOD.NFFCHAAKGHF(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CIKOMNEDFOD.LEAFIDEGJOA(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: true);
	}

	private void HLJGLJDHNLF()
	{
		CEBJLCPCADL();
		CIKOMNEDFOD.EJOBBEIIKCP(MOLLBAIAKEA.Count, BNGMAKOMKFF.NCDAGBLGMGA);
		CIKOMNEDFOD.GNKHACPHJAH(MOLLBAIAKEA.Count);
		CIKOMNEDFOD.LEIOLHOIMBN();
	}

	private void GIHMMLNNCLB(CCLIEPEBJPB DMLAAAJAFLL)
	{
		KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
		{
			EICKOKPLAJM = DMLAAAJAFLL.IHCHOJFOAAJ,
			EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.Repository
		});
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MOLLBAIAKEA.Clear();
		MOLLBAIAKEA = null;
		DEHEFBAMMLN = null;
	}

	public ECGFDMKBGOO(MHOBOHLHCGA NMMILDIJDLE, uint ONMOPBIIKHF, CanvasGroup IIHMKDNGOAA)
		: base(NMMILDIJDLE, ONMOPBIIKHF, IIHMKDNGOAA)
	{
	}

	private void CEBJLCPCADL()
	{
		MOLLBAIAKEA.Clear();
		foreach (CCLIEPEBJPB item in DEHEFBAMMLN.FNOOFEDENDP() as List<CCLIEPEBJPB>)
		{
			MOLLBAIAKEA.Add(item);
		}
	}

	public override void OOBMAFNFHCM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		CIKOMNEDFOD.HALBLDBLPBA(KGLHBNLBMMA: false);
		CIKOMNEDFOD.IJLCPDBIFMK(null, null);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: false);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
		}
		DEHEFBAMMLN = null;
	}

	private void KFPHNKPNIPP(LoopGridViewItem FDMMKGKDJHI)
	{
		FDMMKGKDJHI.DMLAAAJAFLL = new MJHJCPICCOD(FDMMKGKDJHI.HEBBAPGFALO);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		NPLBMEFMDMK CS_0024_003C_003E8__locals5 = new NPLBMEFMDMK();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.data = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		if (FDMMKGKDJHI.DMLAAAJAFLL is MJHJCPICCOD)
		{
			MJHJCPICCOD mJHJCPICCOD = FDMMKGKDJHI.DMLAAAJAFLL as MJHJCPICCOD;
			mJHJCPICCOD.KAEKFEPMOGF(JMIBAFKJDJF: false);
			mJHJCPICCOD.HGPHAOJIIHC(CS_0024_003C_003E8__locals5.data, () =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.GIHMMLNNCLB(CS_0024_003C_003E8__locals5.data);
			}, NCJKIJFDPJD: false, mJHJCPICCOD.HOODHEPCCMM);
		}
	}

	public override void LCLBPPALKCI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}
}
