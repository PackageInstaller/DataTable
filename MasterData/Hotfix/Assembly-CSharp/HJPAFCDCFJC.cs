using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJPAFCDCFJC
{
	[CompilerGenerated]
	private sealed class BNCDGOIFKCG
	{
		public HJPAFCDCFJC _003C_003E4__this;

		public int index;

		public BNCDGOIFKCG()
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

		internal void JMKPPIHPEAF()
		{
			_003C_003E4__this.KMDACELDEBE = index;
			_003C_003E4__this.JCMJAGCJNMC.OOBMAFNFHCM();
			_003C_003E4__this.MNKPKLOHMFI(index);
		}
	}

	private List<uint> ECCDLEIKKFG = new List<uint>();

	private KBJKINDANBJ NKBCKFJKFLG;

	private List<DEPHOBFOHLE> JHJNOMGIKLC;

	private int KMDACELDEBE;

	private uint JBMEBNKDADL;

	private OLDEEANKNNL KAPPPNFJGGM;

	private FBBDEMHCPFF DJAEDDPNEKE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HOCBFALEKIO;

	private Text LDIMAGLOLCN;

	private RectTransform GFNOPGIGFND;

	private RectTransform NHPBFAHGIFI;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform ABDALNLHEPI;

	private RectTransform OOMFNDCEKIO;

	private SuperGridScrollerController JCMJAGCJNMC;

	private RectTransform JJCGIKMOGBP;

	private void MNKPKLOHMFI(int JFDBEBMJNEE)
	{
		JBMEBNKDADL = ECCDLEIKKFG.get_Item(JFDBEBMJNEE);
		if (JBMEBNKDADL == 1 && Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			OOMFNDCEKIO.KJKHOEOBEPE(JLDANEKNAAH: false);
			CMKMNMPAKDE.NDHGHLJMJKB = 0;
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(530019);
		}
		else
		{
			OOMFNDCEKIO.KJKHOEOBEPE(JLDANEKNAAH: true);
			Singleton<GAIMAAJAEGN>.Instance.EGKBCMLAAKK(LOJAADGAMAF.KDABBICNPDJ, JBMEBNKDADL);
		}
	}

	private void JBOBHGHLGLE(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new FBBDEMHCPFF(OIAPNLFMIFI.HEBBAPGFALO);
	}

	public HJPAFCDCFJC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		Singleton<MessageSystemEx>.Instance.AddListener(DCEIPOEGDNK.OnRefreshRank, BKGDELHBDNH);
		SuperGridScrollerController jCMJAGCJNMC = JCMJAGCJNMC;
		jCMJAGCJNMC.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(jCMJAGCJNMC.FNDPOPNPFMI, new Action<LoopGridViewItem>(CALCNGGCEOI));
		SuperGridScrollerController jCMJAGCJNMC2 = JCMJAGCJNMC;
		jCMJAGCJNMC2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(jCMJAGCJNMC2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PMJMJNMEGPI));
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(JBOBHGHLGLE));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(EJKCAFNNNMK));
	}

	private void IEAKLHOONGL()
	{
		JHJNOMGIKLC = Singleton<GAIMAAJAEGN>.Instance.HKFMGHEMMND(JBMEBNKDADL);
		if (JHJNOMGIKLC == null || JHJNOMGIKLC.Count == 0)
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			CMKMNMPAKDE.NDHGHLJMJKB = 0;
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(530018);
		}
		else
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			CMKMNMPAKDE.NDHGHLJMJKB = JHJNOMGIKLC.Count;
			CMKMNMPAKDE.OOBMAFNFHCM();
		}
	}

	private void BKGDELHBDNH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NKBDCNOMNKC();
		IEAKLHOONGL();
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(DCEIPOEGDNK.OnRefreshRank, BKGDELHBDNH);
	}

	private void EJKCAFNNNMK(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < JHJNOMGIKLC.Count && OIAPNLFMIFI.DMLAAAJAFLL is FBBDEMHCPFF fBBDEMHCPFF)
		{
			DEPHOBFOHLE mFOIFFNKLPH = JHJNOMGIKLC.get_Item(JFDBEBMJNEE);
			fBBDEMHCPFF.PKBKGFGNFBL(JBMEBNKDADL, mFOIFFNKLPH, JFDBEBMJNEE + 1);
		}
	}

	private void NKBDCNOMNKC()
	{
		JJCGIKMOGBP.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (DJAEDDPNEKE == null)
		{
			DJAEDDPNEKE = new FBBDEMHCPFF(NHPBFAHGIFI);
		}
		int num = Singleton<GAIMAAJAEGN>.Instance.FLMKGJKCFIM(JBMEBNKDADL);
		DEPHOBFOHLE dEPHOBFOHLE = Singleton<GAIMAAJAEGN>.Instance.JJDPKHDIBEP(JBMEBNKDADL);
		if (dEPHOBFOHLE == null)
		{
			dEPHOBFOHLE = new DEPHOBFOHLE();
			dEPHOBFOHLE.EEKPIJAHOFK = Singleton<AccountNetCmdHandler>.Instance.GetUID();
			dEPHOBFOHLE.OOPCDMFNNIE = 0u;
		}
		DJAEDDPNEKE.PKBKGFGNFBL(JBMEBNKDADL, dEPHOBFOHLE, num + 1);
	}

	private void PMJMJNMEGPI(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		BNCDGOIFKCG CS_0024_003C_003E8__locals11 = new BNCDGOIFKCG();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals11.index >= 0 && CS_0024_003C_003E8__locals11.index < ECCDLEIKKFG.Count && OIAPNLFMIFI.DMLAAAJAFLL is KBJKINDANBJ kBJKINDANBJ)
		{
			uint oIALAHJEHLH = ECCDLEIKKFG.get_Item(CS_0024_003C_003E8__locals11.index);
			kBJKINDANBJ.GGLDDBIDDID(oIALAHJEHLH, CS_0024_003C_003E8__locals11.index == KMDACELDEBE, () =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.KMDACELDEBE = CS_0024_003C_003E8__locals11.index;
				CS_0024_003C_003E8__locals11._003C_003E4__this.JCMJAGCJNMC.OOBMAFNFHCM();
				CS_0024_003C_003E8__locals11._003C_003E4__this.MNKPKLOHMFI(CS_0024_003C_003E8__locals11.index);
			});
		}
	}

	public void PKBKGFGNFBL()
	{
		HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(530015);
		ECCDLEIKKFG.Clear();
		for (uint num = 0u; num < 2; num++)
		{
			ECCDLEIKKFG.Add(num);
		}
		JJCGIKMOGBP.KJKHOEOBEPE(JLDANEKNAAH: false);
		KMDACELDEBE = 0;
		JCMJAGCJNMC.NDHGHLJMJKB = ECCDLEIKKFG.Count;
		JCMJAGCJNMC.OOBMAFNFHCM();
		MNKPKLOHMFI(KMDACELDEBE);
	}

	private unsafe void CALCNGGCEOI(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((/*Error near IL_0004: Stack underflow*/ ^ /*Error near IL_0004: Stack underflow*/) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (uint)/*Error near IL_000a: Stack underflow*/;
		/*Error near IL_000a: Invalid branch target*/;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GFNOPGIGFND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpDeco");
		NHPBFAHGIFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_Content");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		JCMJAGCJNMC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTabList");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
	}
}
