using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLDOFCEJCDF
{
	[CompilerGenerated]
	private sealed class COOMDKGJIML
	{
		public Action<FLDOFCEJCDF> onClick;

		public FLDOFCEJCDF _003C_003E4__this;

		internal void IONALCKIEOG()
		{
			if (onClick == null)
			{
				PDOCNHDPILG.LMNJKPJOPIG(800118);
			}
			else
			{
				onClick(_003C_003E4__this);
			}
		}

		public COOMDKGJIML()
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
	private NOIEPNFADMM DOAKMDMIKAH__BackingField;

	private bool HIGLOFCOACK;

	private bool KCKDOJEEHCE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JLAOPHIJGLJ;

	private GFButton BHMBNPHKLKN;

	private RectTransform JLGDKALFCCE;

	private RectTransform OKDDFIBONLK;

	private RectTransform DLKGNKNFGEA;

	private RectTransform ABDALNLHEPI;

	private RectTransform NAAPMHGNHLN;

	public NOIEPNFADMM COCHMNAMING
	{
		[CompilerGenerated]
		get
		{
			return DOAKMDMIKAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DOAKMDMIKAH__BackingField = value;
		}
	}

	public bool DDFOJMHHHLA => HIGLOFCOACK;

	public bool ODFALBKOALN => KCKDOJEEHCE;

	private void EHCHFGJNPJH()
	{
		bool flag = COCHMNAMING.PKKACPLBJDE != 0;
		bool flag2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(COCHMNAMING.PFGFLECNPJF) != null;
		bool flag3 = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(COCHMNAMING.OPCDNGHFMDE) || !flag;
		bool flag4 = Singleton<ELCLECKEIGP>.Instance.OHFGAHAMAPN(COCHMNAMING.NONLFBHJEGI);
		HIGLOFCOACK = flag2 & flag3 & flag4;
		KCKDOJEEHCE = !flag2;
		JLGDKALFCCE.KJKHOEOBEPE(HIGLOFCOACK);
		DLKGNKNFGEA.KJKHOEOBEPE(KCKDOJEEHCE);
	}

	public void CBIPHMHCHHI(bool AEGBDPPNNHC)
	{
		BHMBNPHKLKN.interactable = !AEGBDPPNNHC;
		OKDDFIBONLK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void NBOILJEKBNC()
	{
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
		OKDDFIBONLK.KJKHOEOBEPE(JLDANEKNAAH: false);
		DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
		JLGDKALFCCE.KJKHOEOBEPE(JLDANEKNAAH: false);
		NAAPMHGNHLN.KJKHOEOBEPE(JLDANEKNAAH: false);
		BHMBNPHKLKN.enabled = false;
	}

	public void KPGDDECJGOJ(uint GLMHFKJLMDP)
	{
		NBOILJEKBNC();
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		NAAPMHGNHLN.KJKHOEOBEPE(JLDANEKNAAH: true);
		uint item = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(GLMHFKJLMDP).Item1;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item);
		JLAOPHIJGLJ.DMDCAAIMKDO(APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP));
	}

	public void APEDNNMBEED(uint CLJKOPMDEHI)
	{
		NBOILJEKBNC();
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		NAAPMHGNHLN.KJKHOEOBEPE(JLDANEKNAAH: true);
		FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(CLJKOPMDEHI);
		if (dataById != null)
		{
			JLAOPHIJGLJ.DMDCAAIMKDO(APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.KDOFGHLOOCC));
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Acatar");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		JLGDKALFCCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Check");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		NAAPMHGNHLN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPlayerAvatar");
	}

	public FLDOFCEJCDF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(NOIEPNFADMM MJJDLJOKAIP, bool OAONPMIMEJA, Action<FLDOFCEJCDF> FAPMMFAGJFE)
	{
		COOMDKGJIML CS_0024_003C_003E8__locals5 = new COOMDKGJIML();
		CS_0024_003C_003E8__locals5.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		COCHMNAMING = MJJDLJOKAIP;
		BHMBNPHKLKN.enabled = true;
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		NAAPMHGNHLN.KJKHOEOBEPE(JLDANEKNAAH: true);
		BHMBNPHKLKN.ABKMCKCGHPF(() =>
		{
			if (CS_0024_003C_003E8__locals5.onClick == null)
			{
				PDOCNHDPILG.LMNJKPJOPIG(800118);
			}
			else
			{
				CS_0024_003C_003E8__locals5.onClick(CS_0024_003C_003E8__locals5._003C_003E4__this);
			}
		});
		EHCHFGJNPJH();
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(MJJDLJOKAIP.OPCDNGHFMDE);
		JLAOPHIJGLJ.DMDCAAIMKDO(APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP));
		OKDDFIBONLK.KJKHOEOBEPE(OAONPMIMEJA);
	}

	public void HKPDHOBPLKL(uint GLMHFKJLMDP)
	{
		bool jLDANEKNAAH = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) == null;
		DLKGNKNFGEA.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void MHEEICBDOEE()
	{
	}
}
