using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class LFCOCHEGOEO
{
	[CompilerGenerated]
	private sealed class DCBCNKPFBNN
	{
		public HIDInputBindMainPage dropDownMainPage;

		public LFCOCHEGOEO _003C_003E4__this;

		internal void HCEABHGDJLN()
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (dropDownMainPage != null && _003C_003E4__this.HDDFAIABHGA != null && _003C_003E4__this.HDDFAIABHGA.IIOABMACGMK != null)
			{
				dropDownMainPage.PDBJPKHGLPH();
				dropDownMainPage.NPNHEOBJNNI(HCEABHGDJLN);
			}
		}

		public DCBCNKPFBNN()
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

		internal void CCGMIGPAMPM()
		{
			if (!(dropDownMainPage != null) || _003C_003E4__this.HDDFAIABHGA == null || !(_003C_003E4__this.HDDFAIABHGA.IIOABMACGMK != null))
			{
				return;
			}
			dropDownMainPage.PDBJPKHGLPH();
			dropDownMainPage.NPNHEOBJNNI(() =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (dropDownMainPage != null && _003C_003E4__this.HDDFAIABHGA != null && _003C_003E4__this.HDDFAIABHGA.IIOABMACGMK != null)
				{
					dropDownMainPage.PDBJPKHGLPH();
					dropDownMainPage.NPNHEOBJNNI(HCEABHGDJLN);
				}
			});
			_003C_003E4__this.DKPAHKKIDDF(0);
			_003C_003E4__this.AKKFHGCDFIO();
		}
	}

	private ScrollListChild OAEMAPDNGME;

	private PMGPHPHCPEH HDDFAIABHGA;

	private UIBlockHepler LCFNOMCOPOA;

	public void ONGJLKNNCJL(RectTransform PHMMGEOOHGE = null, bool PHHEFGADGBK = true)
	{
		HDDFAIABHGA.AGHHMENBCAK(IDJOLHPECMD: true);
		OAEMAPDNGME.KJKHOEOBEPE(JLDANEKNAAH: true);
		EJJBEJOMLMP();
		if (PHMMGEOOHGE != null)
		{
			Singleton<NNHAJKKJGGJ>.Instance.HBCFHNNOPBK(PHMMGEOOHGE, OAEMAPDNGME.transform as RectTransform, PHHEFGADGBK);
		}
	}

	public void MHEEICBDOEE()
	{
		HDDFAIABHGA.MHEEICBDOEE();
		OAEMAPDNGME.HPHCNHJIOMP(HDDFAIABHGA.IIOABMACGMK);
		HDDFAIABHGA = null;
	}

	public void JHMMIDOEIAM(int IHCHOJFOAAJ, string EBNEHGNBDAF, Sprite IFECOKPIPNB = null, Color NEAKPCLMCAM = default(Color), Color CLGDKMMCMEB = default(Color))
	{
		HDDFAIABHGA.JHMMIDOEIAM(IHCHOJFOAAJ, EBNEHGNBDAF, IFECOKPIPNB, NEAKPCLMCAM, CLGDKMMCMEB);
	}

	private void EJJBEJOMLMP()
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || OAEMAPDNGME == null)
		{
			return;
		}
		HIDInputBindMainPage componentInParent = OAEMAPDNGME.GetComponentInParent<HIDInputBindMainPage>();
		if (!(componentInParent != null) || HDDFAIABHGA == null || !(HDDFAIABHGA.IIOABMACGMK != null))
		{
			return;
		}
		DCBCNKPFBNN CS_0024_003C_003E8__locals27 = new DCBCNKPFBNN();
		CS_0024_003C_003E8__locals27._003C_003E4__this = this;
		CS_0024_003C_003E8__locals27.dropDownMainPage = HDDFAIABHGA.IIOABMACGMK.GetComponent<HIDInputBindMainPage>();
		CS_0024_003C_003E8__locals27.dropDownMainPage.IBNJIPPNIJI(componentInParent.UIGroup);
		CS_0024_003C_003E8__locals27.dropDownMainPage.gameObject.GGIKAPJFCNL<HIDInputBindPage>();
		CS_0024_003C_003E8__locals27.dropDownMainPage.CommonEscSupport = true;
		CS_0024_003C_003E8__locals27.dropDownMainPage.GMNOJACAHDO(() =>
		{
			if (CS_0024_003C_003E8__locals27.dropDownMainPage != null && CS_0024_003C_003E8__locals27._003C_003E4__this.HDDFAIABHGA != null && CS_0024_003C_003E8__locals27._003C_003E4__this.HDDFAIABHGA.IIOABMACGMK != null)
			{
				CS_0024_003C_003E8__locals27.dropDownMainPage.PDBJPKHGLPH();
				CS_0024_003C_003E8__locals27.dropDownMainPage.NPNHEOBJNNI(() =>
				{
					// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
					if (CS_0024_003C_003E8__locals27.dropDownMainPage != null && CS_0024_003C_003E8__locals27._003C_003E4__this.HDDFAIABHGA != null && CS_0024_003C_003E8__locals27._003C_003E4__this.HDDFAIABHGA.IIOABMACGMK != null)
					{
						CS_0024_003C_003E8__locals27.dropDownMainPage.PDBJPKHGLPH();
						CS_0024_003C_003E8__locals27.dropDownMainPage.NPNHEOBJNNI(CS_0024_003C_003E8__locals27.HCEABHGDJLN);
					}
				});
				CS_0024_003C_003E8__locals27._003C_003E4__this.DKPAHKKIDDF(0);
				CS_0024_003C_003E8__locals27._003C_003E4__this.AKKFHGCDFIO();
			}
		}, PPMBNIEFEDN.Common_Filter_Back_1);
		CS_0024_003C_003E8__locals27.dropDownMainPage.FOIOAHNMJNP(() =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (CS_0024_003C_003E8__locals27.dropDownMainPage != null && CS_0024_003C_003E8__locals27._003C_003E4__this.HDDFAIABHGA != null && CS_0024_003C_003E8__locals27._003C_003E4__this.HDDFAIABHGA.IIOABMACGMK != null)
			{
				CS_0024_003C_003E8__locals27.dropDownMainPage.PDBJPKHGLPH();
				CS_0024_003C_003E8__locals27.dropDownMainPage.NPNHEOBJNNI(CS_0024_003C_003E8__locals27.HCEABHGDJLN);
			}
		});
		CS_0024_003C_003E8__locals27.dropDownMainPage.LOBPLAJMABN();
	}

	public void AKKFHGCDFIO()
	{
		HDDFAIABHGA.AGHHMENBCAK(IDJOLHPECMD: false);
		LCFNOMCOPOA.ANIEKKJCACJ();
		OAEMAPDNGME.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void DKPAHKKIDDF(int OGDJMLEPNMA)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || OAEMAPDNGME == null)
		{
			return;
		}
		HIDInputBindMainPage componentInParent = OAEMAPDNGME.GetComponentInParent<HIDInputBindMainPage>();
		if (componentInParent != null && HDDFAIABHGA != null && HDDFAIABHGA.IIOABMACGMK != null)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(componentInParent.UIGroup);
			if (mCCHHLJGDBF != null && mCCHHLJGDBF.KFGDDBKEIMF == componentInParent)
			{
				componentInParent.LOBPLAJMABN();
			}
		}
	}

	public void OACFIDFCHHH(RectTransform AJCPPGBMDJO)
	{
		LCFNOMCOPOA.MGPCJJANMAI(OAEMAPDNGME.transform as RectTransform, AJCPPGBMDJO, AKKFHGCDFIO);
	}

	public void LBLDLGMGLDM()
	{
		HDDFAIABHGA.LBLDLGMGLDM();
	}

	public void EJMLENENKKI(int IHCHOJFOAAJ)
	{
		HDDFAIABHGA.EJMLENENKKI(IHCHOJFOAAJ);
	}

	public LFCOCHEGOEO(ScrollListChild MFFIEMNDCDO, UIBlockHepler FCFMIALNAJC)
	{
		OAEMAPDNGME = MFFIEMNDCDO;
		HDDFAIABHGA = new PMGPHPHCPEH(OAEMAPDNGME.JBJILGPFMHJ());
		LCFNOMCOPOA = FCFMIALNAJC;
	}

	public void IFAJMPHCJPN(Action<int> LFPKAMKDNLC)
	{
		HDDFAIABHGA.IFAJMPHCJPN(LFPKAMKDNLC);
	}
}
