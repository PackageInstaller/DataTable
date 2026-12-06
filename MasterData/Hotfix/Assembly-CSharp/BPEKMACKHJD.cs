using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class BPEKMACKHJD(MHOBOHLHCGA NMMILDIJDLE, uint ONMOPBIIKHF, CanvasGroup IIHMKDNGOAA) : OGCELHEDEOL(NMMILDIJDLE, ONMOPBIIKHF, IIHMKDNGOAA)
{
	[CompilerGenerated]
	private sealed class BGJAIMOGAAL
	{
		public BPEKMACKHJD _003C_003E4__this;

		public HBEFHNKHAGG tabItem;

		internal void OAGHLOCBPKM()
		{
			_003C_003E4__this.FFBIDEGHGGI(tabItem.COACHGFPJNP, PNMOHFNFIJN: false);
		}

		public BGJAIMOGAAL()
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

	public Button HBGJGFFBIHF;

	private int MOHLNCNMAKL = -1;

	private RepeatedField<uint> GKADNNDKGNN;

	private RepeatedField<uint> ODNODHAFINC;

	private Dictionary<int, HBEFHNKHAGG> PDAFBDDIEPM = new Dictionary<int, HBEFHNKHAGG>();

	private List<OIJFLKHENML> MOLLBAIAKEA = new List<OIJFLKHENML>();

	private void LOMLFIDHNPM()
	{
		KJGJNJCAAPF dataById = LKPKEOCIFAI.NKKBHFIHHPH.GetDataById(BPKJNBJDJPP);
		ODNODHAFINC = dataById.PFGLOFAEPCB;
		for (int i = 0; i < ODNODHAFINC.Count; i++)
		{
			HFEBFOGKNID dataById2 = LKPKEOCIFAI.ELNINFJKMEG.GetDataById(ODNODHAFINC[i]);
			if (dataById2 != null)
			{
				APEANJJHIHB(dataById2.FGEANDDHBBM.EFBNCCHMFCE, dataById2.HJANMMINPGN, dataById2.GFJBMGCOCDC, i);
			}
		}
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		if (MOHLNCNMAKL >= 0)
		{
			PDAFBDDIEPM.get_Item(MOHLNCNMAKL).KBHKCIHMBBK(GFDABLKFBKG: false);
		}
		MOHLNCNMAKL = -1;
		GKADNNDKGNN = null;
		foreach (KeyValuePair<int, HBEFHNKHAGG> item in PDAFBDDIEPM)
		{
			item.Value.MHEEICBDOEE();
		}
		PDAFBDDIEPM.Clear();
	}

	private void KFPHNKPNIPP(LoopGridViewItem FDMMKGKDJHI)
	{
		FDMMKGKDJHI.DMLAAAJAFLL = new MJHJCPICCOD(FDMMKGKDJHI.HEBBAPGFALO);
	}

	public override void FJCKNDEFDKB()
	{
		base.FJCKNDEFDKB();
		Singleton<EEDEOLNDCFF>.Instance.HCFODKAHKFF();
		CIKOMNEDFOD.IJLCPDBIFMK(KFPHNKPNIPP, IBKHNIKNMJB);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: true);
		LOMLFIDHNPM();
		FFBIDEGHGGI(0, PNMOHFNFIJN: true);
		CIKOMNEDFOD.NFFCHAAKGHF(ODNODHAFINC.Count > 1);
	}

	private void APEANJJHIHB(string CDJKJBGIPGF, string FMEGPAFPPMG, RepeatedField<uint> OHIMDGMPGPH, int JFDBEBMJNEE)
	{
		BGJAIMOGAAL CS_0024_003C_003E8__locals9 = new BGJAIMOGAAL();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (!PDAFBDDIEPM.TryGetValue(JFDBEBMJNEE, out CS_0024_003C_003E8__locals9.tabItem))
		{
			HBEFHNKHAGG hBEFHNKHAGG = new HBEFHNKHAGG(Object.Instantiate(CIKOMNEDFOD.EILPIMBDOMK(out var NMMILDIJDLE), NMMILDIJDLE));
			PDAFBDDIEPM.Add(JFDBEBMJNEE, hBEFHNKHAGG);
			hBEFHNKHAGG.LIECKMJFODD(JFDBEBMJNEE == 1 && Singleton<EEDEOLNDCFF>.Instance.EMPEKMKALPI() != 0);
		}
		CS_0024_003C_003E8__locals9.tabItem = PDAFBDDIEPM.get_Item(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals9.tabItem.GGMKJGDPEJG = OHIMDGMPGPH;
		CS_0024_003C_003E8__locals9.tabItem.COACHGFPJNP = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals9.tabItem.MHCBHMHCEJC(CDJKJBGIPGF);
		CS_0024_003C_003E8__locals9.tabItem.BAIMCHGAJMC(() =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.FFBIDEGHGGI(CS_0024_003C_003E8__locals9.tabItem.COACHGFPJNP, PNMOHFNFIJN: false);
		});
	}

	public override void LCLBPPALKCI()
	{
		FFBIDEGHGGI(MOHLNCNMAKL, PNMOHFNFIJN: false);
		base.LCLBPPALKCI();
	}

	private void FFBIDEGHGGI(int JFDBEBMJNEE, bool PNMOHFNFIJN)
	{
		HBGJGFFBIHF.interactable = false;
		if (MOHLNCNMAKL >= 0)
		{
			PDAFBDDIEPM.get_Item(MOHLNCNMAKL)?.KBHKCIHMBBK(GFDABLKFBKG: false);
		}
		MOHLNCNMAKL = JFDBEBMJNEE;
		PDAFBDDIEPM.get_Item(MOHLNCNMAKL)?.KBHKCIHMBBK(GFDABLKFBKG: true);
		GKADNNDKGNN = PDAFBDDIEPM.get_Item(MOHLNCNMAKL).GGMKJGDPEJG;
		if (!PNMOHFNFIJN)
		{
			HLJGLJDHNLF();
		}
	}

	public override void OOBMAFNFHCM()
	{
		HLJGLJDHNLF();
	}

	public override void PMPBHIOBFJA(params object[] IIMDABNHAKL)
	{
		HBGJGFFBIHF = IIMDABNHAKL[0] as Button;
	}

	private void HLJGLJDHNLF()
	{
		MOLLBAIAKEA.Clear();
		HFEBFOGKNID dataById = LKPKEOCIFAI.ELNINFJKMEG.GetDataById(ODNODHAFINC[MOHLNCNMAKL]);
		if (dataById != null)
		{
			APEANJJHIHB(dataById.FGEANDDHBBM.EFBNCCHMFCE, dataById.HJANMMINPGN, dataById.GFJBMGCOCDC, MOHLNCNMAKL);
			List<BBIPLPPPFFN> list = Singleton<EEDEOLNDCFF>.Instance.FMENAMAHCJI(dataById.GFJBMGCOCDC);
			for (int i = 0; i < list.Count; i++)
			{
				OIJFLKHENML item = HOMJKCMHFCE.OMFPOKKFHHO(list.get_Item(i).CICBJAGANKJ);
				MOLLBAIAKEA.Add(item);
			}
		}
		CIKOMNEDFOD.JMHDNEKCGIL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(1109), dataById.FGEANDDHBBM.EFBNCCHMFCE));
		CIKOMNEDFOD.LEAFIDEGJOA(MOLLBAIAKEA.Count == 0);
		CIKOMNEDFOD.GNKHACPHJAH(MOLLBAIAKEA.Count);
		CIKOMNEDFOD.JMIMJLGFKGJ();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		OIJFLKHENML oIJFLKHENML = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		int kPLBBCMGMKJ = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(oIJFLKHENML.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L);
		if (FDMMKGKDJHI.DMLAAAJAFLL is MJHJCPICCOD && FDMMKGKDJHI.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
		{
			mJHJCPICCOD.KAEKFEPMOGF(JMIBAFKJDJF: false);
			AEPAJHMCKDM.LHEMILENJBC(mJHJCPICCOD, new BBIPLPPPFFN
			{
				CICBJAGANKJ = oIJFLKHENML.IHCHOJFOAAJ,
				KPLBBCMGMKJ = kPLBBCMGMKJ
			});
			mJHJCPICCOD.LIECKMJFODD(JMIBAFKJDJF: true);
		}
	}
}
