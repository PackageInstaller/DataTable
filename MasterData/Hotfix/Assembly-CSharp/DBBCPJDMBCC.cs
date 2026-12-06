using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;

public class DBBCPJDMBCC : OGCELHEDEOL
{
	[CompilerGenerated]
	private sealed class JNGMKJGAEDA
	{
		public DBBCPJDMBCC _003C_003E4__this;

		public HBEFHNKHAGG tabItem;

		public JNGMKJGAEDA()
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

		internal void OAGHLOCBPKM()
		{
			_003C_003E4__this.FFBIDEGHGGI(tabItem.COACHGFPJNP);
		}
	}

	private int MOHLNCNMAKL;

	private RepeatedField<uint> FGDIOHEHHFF;

	private ComScreenItemV2 DEHEFBAMMLN;

	private List<PBABGDFGAPJ> MOLLBAIAKEA = new List<PBABGDFGAPJ>();

	private Dictionary<int, HBEFHNKHAGG> PDAFBDDIEPM = new Dictionary<int, HBEFHNKHAGG>();

	private void LPMMJJIGAKD()
	{
		MOLLBAIAKEA.Clear();
		foreach (PBABGDFGAPJ item in DEHEFBAMMLN.FNOOFEDENDP() as List<PBABGDFGAPJ>)
		{
			if (FGDIOHEHHFF != null)
			{
				if (item.GBPEAPADEMG.KFOBIHMEGCI == FGDIOHEHHFF[0])
				{
					MOLLBAIAKEA.Add(item);
				}
			}
			else
			{
				MOLLBAIAKEA.Add(item);
			}
		}
	}

	private void KFPHNKPNIPP(LoopGridViewItem FDMMKGKDJHI)
	{
		FDMMKGKDJHI.DMLAAAJAFLL = new MJHJCPICCOD(FDMMKGKDJHI.HEBBAPGFALO);
	}

	private void HLJGLJDHNLF()
	{
		LPMMJJIGAKD();
		CIKOMNEDFOD.EJOBBEIIKCP(MOLLBAIAKEA.Count, BNGMAKOMKFF.AEKNNCKDMDN);
		CIKOMNEDFOD.LEAFIDEGJOA(MOLLBAIAKEA.Count == 0);
		CIKOMNEDFOD.GNKHACPHJAH(MOLLBAIAKEA.Count);
		CIKOMNEDFOD.LEIOLHOIMBN();
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		CIKOMNEDFOD.HALBLDBLPBA(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: false);
		CIKOMNEDFOD.LEAFIDEGJOA(KGLHBNLBMMA: false);
		CIKOMNEDFOD.NFFCHAAKGHF(KGLHBNLBMMA: false);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
		}
		DEHEFBAMMLN = null;
		foreach (KeyValuePair<int, HBEFHNKHAGG> item in PDAFBDDIEPM)
		{
			item.Value.MHEEICBDOEE();
		}
		PDAFBDDIEPM.Clear();
	}

	public DBBCPJDMBCC(MHOBOHLHCGA NMMILDIJDLE, uint ONMOPBIIKHF, CanvasGroup IIHMKDNGOAA)
		: base(NMMILDIJDLE, ONMOPBIIKHF, IIHMKDNGOAA)
	{
	}

	private void APEANJJHIHB(string JCDBFBNDKIP, string FMEGPAFPPMG, RepeatedField<uint> OHIMDGMPGPH, int JFDBEBMJNEE)
	{
		JNGMKJGAEDA CS_0024_003C_003E8__locals9 = new JNGMKJGAEDA();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (!PDAFBDDIEPM.TryGetValue(JFDBEBMJNEE, out CS_0024_003C_003E8__locals9.tabItem))
		{
			HBEFHNKHAGG hBEFHNKHAGG = new HBEFHNKHAGG(UnityEngine.Object.Instantiate(CIKOMNEDFOD.EILPIMBDOMK(out var NMMILDIJDLE), NMMILDIJDLE));
			hBEFHNKHAGG.LIECKMJFODD(NMBFAHLNFFF: false);
			PDAFBDDIEPM.Add(JFDBEBMJNEE, hBEFHNKHAGG);
		}
		CS_0024_003C_003E8__locals9.tabItem = PDAFBDDIEPM.get_Item(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals9.tabItem.MHCBHMHCEJC(JCDBFBNDKIP);
		CS_0024_003C_003E8__locals9.tabItem.COACHGFPJNP = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals9.tabItem.GGMKJGDPEJG = OHIMDGMPGPH;
		CS_0024_003C_003E8__locals9.tabItem.BAIMCHGAJMC(() =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.FFBIDEGHGGI(CS_0024_003C_003E8__locals9.tabItem.COACHGFPJNP);
		});
	}

	public override void LCLBPPALKCI()
	{
		//IL_000a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] != (IntPtr)3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (sbyte)/*Error near IL_0009: Stack underflow*/;
		if ((int)/*Error near IL_000c: Stack underflow*/ >= 8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void FFBIDEGHGGI(int JFDBEBMJNEE)
	{
		if (MOHLNCNMAKL >= 0)
		{
			PDAFBDDIEPM.get_Item(MOHLNCNMAKL).KBHKCIHMBBK(GFDABLKFBKG: false);
		}
		MOHLNCNMAKL = JFDBEBMJNEE;
		PDAFBDDIEPM.get_Item(JFDBEBMJNEE).KBHKCIHMBBK(GFDABLKFBKG: true);
		FGDIOHEHHFF = PDAFBDDIEPM.get_Item(JFDBEBMJNEE).GGMKJGDPEJG;
		HLJGLJDHNLF();
	}

	public override void FJCKNDEFDKB()
	{
		base.FJCKNDEFDKB();
		LOMLFIDHNPM();
		CIKOMNEDFOD.IJLCPDBIFMK(KFPHNKPNIPP, IBKHNIKNMJB);
		List<PBABGDFGAPJ> jPFCMHEDDEJ = Singleton<IPOOJMGOLIE>.Instance.BGMHHKNBEPM();
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.OGOECDNKFLP(CIKOMNEDFOD.ADOAMOFNPGJ(), jPFCMHEDDEJ, HLJGLJDHNLF);
		FFBIDEGHGGI(0);
		CIKOMNEDFOD.JMHDNEKCGIL(HOMJKCMHFCE.OEFJKLGKDEC(180022));
		CIKOMNEDFOD.HALBLDBLPBA(KGLHBNLBMMA: true);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: true);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		PBABGDFGAPJ dMLAAAJAFLL = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		if (FDMMKGKDJHI.DMLAAAJAFLL is MJHJCPICCOD)
		{
			MJHJCPICCOD obj = FDMMKGKDJHI.DMLAAAJAFLL as MJHJCPICCOD;
			obj.OCDANNKKACN(dMLAAAJAFLL, null);
			obj.KAEKFEPMOGF(JMIBAFKJDJF: false);
		}
	}

	private void LOMLFIDHNPM()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NKKBHFIHHPH.GetDataById(BPKJNBJDJPP).PFGLOFAEPCB;
		if (repeatedField.Count == 0)
		{
			HFEBFOGKNID dataById = LKPKEOCIFAI.ELNINFJKMEG.GetDataById(11L);
			if (dataById != null)
			{
				APEANJJHIHB(dataById.FGEANDDHBBM.EFBNCCHMFCE, dataById.HJANMMINPGN, null, 0);
			}
			CIKOMNEDFOD.NFFCHAAKGHF(KGLHBNLBMMA: false);
			return;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			HFEBFOGKNID dataById2 = LKPKEOCIFAI.ELNINFJKMEG.GetDataById(repeatedField[i]);
			if (dataById2 != null)
			{
				APEANJJHIHB(dataById2.FGEANDDHBBM.EFBNCCHMFCE, dataById2.HJANMMINPGN, dataById2.GFJBMGCOCDC, i);
			}
		}
		CIKOMNEDFOD.NFFCHAAKGHF(repeatedField.Count > 1);
	}

	public override void OOBMAFNFHCM()
	{
		HLJGLJDHNLF();
	}
}
