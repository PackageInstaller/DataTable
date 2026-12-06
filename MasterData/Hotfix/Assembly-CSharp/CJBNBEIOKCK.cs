using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class CJBNBEIOKCK : global::AHAAAPDFHHJ<KAGEHHBNEFC>
{
	[CompilerGenerated]
	private sealed class DEFMNOLBOHO
	{
		public CJBNBEIOKCK _003C_003E4__this;

		public BIGJNAILOBD interactionObject;

		public DEFMNOLBOHO()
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
	}

	[CompilerGenerated]
	private sealed class JOHHNMCCEBN
	{
		public HCMEGELGGDA role;

		public DEFMNOLBOHO CS_0024_003C_003E8__locals1;

		public JOHHNMCCEBN()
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

		internal void FHNEBGJLKHM(bool success)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.BOACILINIFD = false;
			CS_0024_003C_003E8__locals1._003C_003E4__this.PJBMHCGHANE(role, CS_0024_003C_003E8__locals1.interactionObject);
		}
	}

	private BDGCNDBPDEO EDHHLFKPLIK;

	private bool BOACILINIFD;

	private void PJBMHCGHANE(HCMEGELGGDA IOJPEFJHEJM, BIGJNAILOBD BJIKAOBMKOP)
	{
		EDHHLFKPLIK = BEBKIADNBIB.GDNFGOACKCG(IOJPEFJHEJM, BJIKAOBMKOP);
		PEIMNEINELE.NKGFNBPBCGI<OILMPPCEINN>().PMGDPILBKOB(EDHHLFKPLIK);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!BOACILINIFD && EDHHLFKPLIK != null && (EDHHLFKPLIK.EJDNGDNKGOK() || EDHHLFKPLIK.MPAPIEJGDNJ))
		{
			KIKIGOOBEJP();
		}
	}

	protected override void HPEMFOAJBLD()
	{
		DEFMNOLBOHO dEFMNOLBOHO = new DEFMNOLBOHO();
		dEFMNOLBOHO._003C_003E4__this = this;
		dEFMNOLBOHO.interactionObject = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(IAMNDCLKDIB.EBNONNBFFJN);
		if (dEFMNOLBOHO.interactionObject != null && dEFMNOLBOHO.interactionObject.FOHGDAFDCAA.HNBJHJDPKNJ == 1)
		{
			JOHHNMCCEBN CS_0024_003C_003E8__locals9 = new JOHHNMCCEBN();
			CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = dEFMNOLBOHO;
			CS_0024_003C_003E8__locals9.role = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(IAMNDCLKDIB.GGCNAAFDMME);
			AKPKMLFLGDP aKPKMLFLGDP = PEIMNEINELE.BDAKCEJPGGK;
			if (aKPKMLFLGDP != null && aKPKMLFLGDP.FMHDOCKNKHF)
			{
				Animator animator = CS_0024_003C_003E8__locals9.role.JEMOHMDKCNI?.HFDJAMHIMAA<Animator>();
				if (animator != null && !aKPKMLFLGDP.GNGFEBDBAMJ(animator, BCCDPFLHLLJ.Interaction))
				{
					BOACILINIFD = true;
					aKPKMLFLGDP.CCFKEFFCPOA(animator, BCCDPFLHLLJ.Interaction, (bool success) =>
					{
						CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.BOACILINIFD = false;
						CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.PJBMHCGHANE(CS_0024_003C_003E8__locals9.role, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.interactionObject);
					});
					return;
				}
			}
			PJBMHCGHANE(CS_0024_003C_003E8__locals9.role, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.interactionObject);
		}
		else
		{
			KIKIGOOBEJP();
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		EDHHLFKPLIK = null;
	}

	public CJBNBEIOKCK(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}
}
