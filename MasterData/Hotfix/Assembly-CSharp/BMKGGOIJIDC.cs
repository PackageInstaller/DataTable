using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class BMKGGOIJIDC : OGCELHEDEOL
{
	[CompilerGenerated]
	private sealed class JMFPLDEGLPH
	{
		public BMKGGOIJIDC _003C_003E4__this;

		public HBEFHNKHAGG tabItem;

		public JMFPLDEGLPH()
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

	public Button HBGJGFFBIHF;

	private int MOHLNCNMAKL;

	private RepeatedField<uint> FGDIOHEHHFF;

	private List<uint> HBOMEHAIDOC = new List<uint>();

	private List<uint> KJFGLEDAEID = new List<uint>();

	private List<OIJFLKHENML> MOLLBAIAKEA = new List<OIJFLKHENML>();

	private Dictionary<int, HBEFHNKHAGG> PDAFBDDIEPM = new Dictionary<int, HBEFHNKHAGG>();

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		OIJFLKHENML oIJFLKHENML = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		if (!(FDMMKGKDJHI.DMLAAAJAFLL is MJHJCPICCOD))
		{
			return;
		}
		MJHJCPICCOD mJHJCPICCOD = FDMMKGKDJHI.DMLAAAJAFLL as MJHJCPICCOD;
		mJHJCPICCOD.KAEKFEPMOGF(JMIBAFKJDJF: false);
		int iNBEPFFJIJG = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(oIJFLKHENML.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L);
		if (MOHLNCNMAKL == 0)
		{
			mJHJCPICCOD.AGBIEHDPONB(oIJFLKHENML, iNBEPFFJIJG, 0L, NNDHIEINDCA: false, LKPKEOCIFAI.HJEOEEHIBHG.HAPBLGOFMPL == 1, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.PPCLPDHBEPJ((MJHJCPICCOD GIANBBJADPH) =>
			{
				CIKOMNEDFOD.NNOHFBDHPGI(GIANBBJADPH.JPCDKDEOKMG.IHCHOJFOAAJ);
			});
		}
		else
		{
			if (MOHLNCNMAKL != 1)
			{
				return;
			}
			int kKNJLNOCKJM = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(oIJFLKHENML.IHCHOJFOAAJ, 0L);
			uint cLAJAFLEIKJ = 0u;
			foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.DGINJBPBGEM.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]).NJOJPMADGME)
			{
				cLAJAFLEIKJ = item.Value;
			}
			mJHJCPICCOD.IEJNFLJAEGF(oIJFLKHENML, kKNJLNOCKJM, cLAJAFLEIKJ, () =>
			{
				LoggerHelper.Error("mylog:武器合成？？");
			});
		}
	}

	private void HLJGLJDHNLF()
	{
		JEJGDJGDPJE();
		CIKOMNEDFOD.LEAFIDEGJOA(MOLLBAIAKEA.Count == 0);
		if (MOHLNCNMAKL == 0)
		{
			CIKOMNEDFOD.JMHDNEKCGIL(HOMJKCMHFCE.OEFJKLGKDEC(1103));
		}
		else
		{
			HBOMEHAIDOC.Clear();
			KJFGLEDAEID.Clear();
			for (int i = 0; i < MOLLBAIAKEA.Count; i++)
			{
				decimal num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(MOLLBAIAKEA.get_Item(i).IHCHOJFOAAJ, 0L);
				uint num2 = 0u;
				int num3 = MOLLBAIAKEA.get_Item(i).FJOHFBDLKDH[0];
				foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num3).NJOJPMADGME)
				{
					num2 = item.Value;
				}
				if (num >= (decimal)num2)
				{
					HBGJGFFBIHF.interactable = true;
					HBOMEHAIDOC.Add((uint)num3);
					KJFGLEDAEID.Add((uint)Math.Floor(num / (decimal)num2));
				}
			}
			CIKOMNEDFOD.JMHDNEKCGIL(HOMJKCMHFCE.OEFJKLGKDEC(1102));
		}
		if (PDAFBDDIEPM.TryGetValue(1, out var value))
		{
			value.LIECKMJFODD(Singleton<EEDEOLNDCFF>.Instance.EMPEKMKALPI() != 0);
		}
		CIKOMNEDFOD.GNKHACPHJAH(MOLLBAIAKEA.Count);
	}

	public override void OOBMAFNFHCM()
	{
		HLJGLJDHNLF();
	}

	private void LLHAEMJEDBJ()
	{
		if (HBOMEHAIDOC.Count > 0)
		{
			Singleton<KOBBPNOHLFJ>.Instance.EHOGMKMHAKA(HBOMEHAIDOC, KJFGLEDAEID, (int CLPIBAHMDDP) =>
			{
				EFPKGDLKPNK(CLPIBAHMDDP);
			});
		}
	}

	public override void PMPBHIOBFJA(params object[] IIMDABNHAKL)
	{
		HBGJGFFBIHF = IIMDABNHAKL[0] as Button;
	}

	[CompilerGenerated]
	private void DDBEPECNOMF(MJHJCPICCOD GIANBBJADPH)
	{
		CIKOMNEDFOD.NNOHFBDHPGI(GIANBBJADPH.JPCDKDEOKMG.IHCHOJFOAAJ);
	}

	[CompilerGenerated]
	private void GMHAALGGKOH(int CLPIBAHMDDP)
	{
		EFPKGDLKPNK(CLPIBAHMDDP);
	}

	private void JEJGDJGDPJE()
	{
		MOLLBAIAKEA.Clear();
		foreach (BBIPLPPPFFN item2 in Singleton<EEDEOLNDCFF>.Instance.FMENAMAHCJI(FGDIOHEHHFF))
		{
			OIJFLKHENML item = HOMJKCMHFCE.OMFPOKKFHHO(item2.CICBJAGANKJ);
			MOLLBAIAKEA.Add(item);
		}
		MOLLBAIAKEA.Sort((OIJFLKHENML a, OIJFLKHENML b) => (a.LLHOLOLDGHL != b.LLHOLOLDGHL) ? b.LLHOLOLDGHL.CompareTo(a.LLHOLOLDGHL) : a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: false);
		CIKOMNEDFOD.NFFCHAAKGHF(KGLHBNLBMMA: false);
		HNPDKPBBNJF.BOCNBCKMHOI(HBGJGFFBIHF.transform.parent, ECACABAAFDJ: false);
		if (MOHLNCNMAKL >= 0)
		{
			PDAFBDDIEPM.get_Item(MOHLNCNMAKL).KBHKCIHMBBK(GFDABLKFBKG: false);
		}
		MOHLNCNMAKL = -1;
		FGDIOHEHHFF = null;
		foreach (KeyValuePair<int, HBEFHNKHAGG> item in PDAFBDDIEPM)
		{
			item.Value.MHEEICBDOEE();
		}
		PDAFBDDIEPM.Clear();
		HBOMEHAIDOC.Clear();
		KJFGLEDAEID.Clear();
	}

	private void FFBIDEGHGGI(int JFDBEBMJNEE, bool PNMOHFNFIJN = false)
	{
		HBGJGFFBIHF.interactable = false;
		if (MOHLNCNMAKL >= 0 && PDAFBDDIEPM.TryGetValue(MOHLNCNMAKL, out var value))
		{
			value.KBHKCIHMBBK(GFDABLKFBKG: false);
		}
		MOHLNCNMAKL = JFDBEBMJNEE;
		if (PDAFBDDIEPM.TryGetValue(JFDBEBMJNEE, out var value2))
		{
			value2.KBHKCIHMBBK(GFDABLKFBKG: true);
			FGDIOHEHHFF = value2.GGMKJGDPEJG;
		}
		if (!PNMOHFNFIJN)
		{
			HLJGLJDHNLF();
		}
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		HNPDKPBBNJF.BOCNBCKMHOI(HBGJGFFBIHF.transform.parent, ECACABAAFDJ: false);
		CIKOMNEDFOD.NFFCHAAKGHF(PDAFBDDIEPM.Count > 1);
	}

	[CompilerGenerated]
	private void BAFMKBIGHNI()
	{
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		FFBIDEGHGGI(1);
	}

	public override void LCLBPPALKCI()
	{
		FFBIDEGHGGI(MOHLNCNMAKL);
	}

	private void APEANJJHIHB(string FGEANDDHBBM, string HJANMMINPGN, RepeatedField<uint> PAPJDGEPNMB, int JFDBEBMJNEE)
	{
		JMFPLDEGLPH CS_0024_003C_003E8__locals9 = new JMFPLDEGLPH();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (!PDAFBDDIEPM.TryGetValue(JFDBEBMJNEE, out CS_0024_003C_003E8__locals9.tabItem))
		{
			HBEFHNKHAGG hBEFHNKHAGG = new HBEFHNKHAGG(UnityEngine.Object.Instantiate(CIKOMNEDFOD.EILPIMBDOMK(out var NMMILDIJDLE), NMMILDIJDLE));
			hBEFHNKHAGG.LIECKMJFODD(JFDBEBMJNEE == 1 && Singleton<EEDEOLNDCFF>.Instance.EMPEKMKALPI() != 0);
			PDAFBDDIEPM.Add(JFDBEBMJNEE, hBEFHNKHAGG);
		}
		CS_0024_003C_003E8__locals9.tabItem = PDAFBDDIEPM.get_Item(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals9.tabItem.MHCBHMHCEJC(FGEANDDHBBM);
		CS_0024_003C_003E8__locals9.tabItem.COACHGFPJNP = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals9.tabItem.GGMKJGDPEJG = PAPJDGEPNMB;
		CS_0024_003C_003E8__locals9.tabItem.BAIMCHGAJMC(() =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.FFBIDEGHGGI(CS_0024_003C_003E8__locals9.tabItem.COACHGFPJNP);
		});
	}

	private void EFPKGDLKPNK(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			return;
		}
		PGCEMCDNEJI[] array = Singleton<EEDEOLNDCFF>.Instance.DLFJKCNKGMB();
		RepeatedField<PGCEMCDNEJI> repeatedField = new RepeatedField<PGCEMCDNEJI>();
		for (int i = 0; i < array.Length; i++)
		{
			PGCEMCDNEJI pGCEMCDNEJI = new PGCEMCDNEJI();
			pGCEMCDNEJI.HFECNFHCGGM = array[i].HFECNFHCGGM;
			repeatedField.Add(pGCEMCDNEJI);
		}
		if (array != null && array.Length != 0)
		{
			Action eHOPGDOEALH = () =>
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				FFBIDEGHGGI(1);
			};
			AFLGNMIKNBO.DOMLIONKEHL lCHDHKPOFMB = new AFLGNMIKNBO.DOMLIONKEHL(repeatedField, 1, ILHKILMMMBA: true, eHOPGDOEALH);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonGetGunPanel, lCHDHKPOFMB);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			FFBIDEGHGGI(1);
		}
	}

	private void LOMLFIDHNPM()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NKKBHFIHHPH.GetDataById(BPKJNBJDJPP).PFGLOFAEPCB;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			HFEBFOGKNID dataById = LKPKEOCIFAI.ELNINFJKMEG.GetDataById(repeatedField[i]);
			if (dataById != null)
			{
				APEANJJHIHB(dataById.FGEANDDHBBM.EFBNCCHMFCE, dataById.HJANMMINPGN, dataById.GFJBMGCOCDC, i);
			}
		}
	}

	private void KFPHNKPNIPP(LoopGridViewItem FDMMKGKDJHI)
	{
		FDMMKGKDJHI.DMLAAAJAFLL = new MJHJCPICCOD(FDMMKGKDJHI.HEBBAPGFALO);
	}

	public BMKGGOIJIDC(MHOBOHLHCGA NMMILDIJDLE, uint ONMOPBIIKHF, CanvasGroup IIHMKDNGOAA)
		: base(NMMILDIJDLE, ONMOPBIIKHF, IIHMKDNGOAA)
	{
	}

	public override void FJCKNDEFDKB()
	{
		base.FJCKNDEFDKB();
		LOMLFIDHNPM();
		MOHLNCNMAKL = 0;
		FGDIOHEHHFF = null;
		CIKOMNEDFOD.IJLCPDBIFMK(KFPHNKPNIPP, IBKHNIKNMJB);
		CIKOMNEDFOD.NFFCHAAKGHF(KGLHBNLBMMA: true);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: true);
		FFBIDEGHGGI(0, PNMOHFNFIJN: true);
		HBGJGFFBIHF.GetComponent<UITemplate>().Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(220040);
		HBGJGFFBIHF.interactable = true;
		EventTriggerListener.GMBACJEEACH(HBGJGFFBIHF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LLHAEMJEDBJ();
		};
	}

	[CompilerGenerated]
	private void MOBIHCPPKND(GameObject PJIBLJBPEAO)
	{
		LLHAEMJEDBJ();
	}
}
