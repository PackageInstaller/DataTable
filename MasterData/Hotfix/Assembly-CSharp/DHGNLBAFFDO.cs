using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class DHGNLBAFFDO
{
	private HashSet<HCMEGELGGDA> GBAIKHOJDPC;

	private HashSet<HCMEGELGGDA> FNMLKONPDBE;

	private MLGCBFDMNPA PEIMNEINELE;

	private Dictionary<long, HCMEGELGGDA> LKMOHCBOJNI;

	private OIALCHEEDKB DMABKBEFNCB;

	private OILMPPCEINN EFFCDELKGKN;

	private void FKALBGLNCCB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HCMEGELGGDA hCMEGELGGDA = DKMPBDOFJNA.PGLIFEADPLM as HCMEGELGGDA;
		if (!(hCMEGELGGDA is AKFJNFHECHA))
		{
			DKPGFAOECEN(hCMEGELGGDA);
		}
	}

	private void CKHPKPOBDPI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GEDOJPFMCMG gEDOJPFMCMG = DKMPBDOFJNA.PGLIFEADPLM as GEDOJPFMCMG;
		CBECIGCMOBD cBECIGCMOBD = DKMPBDOFJNA.NGKDJOAJPGD as CBECIGCMOBD;
		if (gEDOJPFMCMG is HCMEGELGGDA hCMEGELGGDA && cBECIGCMOBD.JJPDIFGCGDP.AJFMCPGENHO)
		{
			if (gEDOJPFMCMG.AFBLHFACDAM())
			{
				DKPGFAOECEN(hCMEGELGGDA);
			}
			HPBGOLAEPFE(hCMEGELGGDA);
		}
	}

	public DHGNLBAFFDO()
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

	private bool GEFLGLKPKHE(NCNLJOAEJGK JCMPGFFGENB, GAAJGCNDHEC OALCJMAAKDM, GAAJGCNDHEC KLLHKCEKLMM, HCMEGELGGDA MJCGECFOFLP)
	{
		if (OALCJMAAKDM.COOBGELKIEI)
		{
			return false;
		}
		if (!OALCJMAAKDM.EMECCNCGINA)
		{
			Vector3 zero = Vector3.zero;
			Vector3 lhs = new Vector3(OALCJMAAKDM.BHHDFGNPJGE.HMAFMFPMMAA - JCMPGFFGENB.HMAFMFPMMAA, 0f, OALCJMAAKDM.BHHDFGNPJGE.PDJKLHDPGMC - JCMPGFFGENB.PDJKLHDPGMC);
			if (KLLHKCEKLMM.EMECCNCGINA)
			{
				zero = ((KLLHKCEKLMM.BHHDFGNPJGE.GPNEDNDNELJ != JCMPGFFGENB.GPNEDNDNELJ) ? KPBFGOJAEKD(KLLHKCEKLMM.HJGCCNLPFKH(KLLHKCEKLMM.BHHDFGNPJGE.GPNEDNDNELJ)) : IDGBEHEGMGD(KLLHKCEKLMM.HJGCCNLPFKH(KLLHKCEKLMM.BHHDFGNPJGE.GPNEDNDNELJ)));
			}
			else
			{
				zero = new Vector3(KLLHKCEKLMM.BHHDFGNPJGE.HMAFMFPMMAA - JCMPGFFGENB.HMAFMFPMMAA, 0f, KLLHKCEKLMM.BHHDFGNPJGE.PDJKLHDPGMC - JCMPGFFGENB.PDJKLHDPGMC);
			}
			if (Vector3.Cross(lhs, zero).y > 0f && Vector3.Dot(lhs, zero) < 0.0001f && !MJCGECFOFLP.GLIINMBDFHA.AIEFNGJIHOA)
			{
				return true;
			}
			if (Vector3.Cross(lhs, zero).y < 0f && Vector3.Dot(lhs, zero) < 0.0001f && MJCGECFOFLP.GLIINMBDFHA.AIEFNGJIHOA)
			{
				return true;
			}
		}
		else
		{
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			zero2 = ((OALCJMAAKDM.BHHDFGNPJGE.GPNEDNDNELJ != JCMPGFFGENB.GPNEDNDNELJ) ? KPBFGOJAEKD(OALCJMAAKDM.HJGCCNLPFKH(KLLHKCEKLMM.BHHDFGNPJGE.GPNEDNDNELJ)) : IDGBEHEGMGD(OALCJMAAKDM.HJGCCNLPFKH(KLLHKCEKLMM.BHHDFGNPJGE.GPNEDNDNELJ)));
			if (KLLHKCEKLMM.EMECCNCGINA)
			{
				zero3 = ((KLLHKCEKLMM.BHHDFGNPJGE.GPNEDNDNELJ != JCMPGFFGENB.GPNEDNDNELJ) ? KPBFGOJAEKD(KLLHKCEKLMM.HJGCCNLPFKH(KLLHKCEKLMM.BHHDFGNPJGE.GPNEDNDNELJ)) : IDGBEHEGMGD(KLLHKCEKLMM.HJGCCNLPFKH(KLLHKCEKLMM.BHHDFGNPJGE.GPNEDNDNELJ)));
			}
			else
			{
				zero3 = new Vector3(KLLHKCEKLMM.BHHDFGNPJGE.HMAFMFPMMAA - JCMPGFFGENB.HMAFMFPMMAA, 0f, KLLHKCEKLMM.BHHDFGNPJGE.PDJKLHDPGMC - JCMPGFFGENB.PDJKLHDPGMC);
			}
			if (Vector3.Cross(zero2, zero3).y > 0f && Vector3.Dot(zero2, zero3) < 0.0001f && !MJCGECFOFLP.GLIINMBDFHA.AIEFNGJIHOA)
			{
				return true;
			}
			if (Vector3.Cross(zero2, zero3).y < 0f && Vector3.Dot(zero2, zero3) < 0.0001f && MJCGECFOFLP.GLIINMBDFHA.AIEFNGJIHOA)
			{
				return true;
			}
		}
		return false;
	}

	private void OJMOIACFIPH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is HCMEGELGGDA hCMEGELGGDA && !(hCMEGELGGDA is AKFJNFHECHA))
		{
			if (hCMEGELGGDA.AFBLHFACDAM())
			{
				DKPGFAOECEN(hCMEGELGGDA);
			}
			HPBGOLAEPFE(hCMEGELGGDA);
		}
		FHJBAPHIEOA(DKMPBDOFJNA);
		if (DKMPBDOFJNA.NGKDJOAJPGD is HCMEGELGGDA hCMEGELGGDA2 && !(hCMEGELGGDA2 is AKFJNFHECHA) && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.BDAKCEJPGGK != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.FMHDOCKNKHF)
		{
			ILMGPPBJBAA iPGDKGJKDNO = new ILMGPPBJBAA(hCMEGELGGDA2.LJBPBDCPGBG(), 0L);
			PEIMNEINELE.JBGLABAJHFF.PMGDPILBKOB(iPGDKGJKDNO);
		}
	}

	private void LMIDCCNCEGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GEDOJPFMCMG gEDOJPFMCMG = DKMPBDOFJNA.PGLIFEADPLM as GEDOJPFMCMG;
		if (gEDOJPFMCMG is HCMEGELGGDA iOJPEFJHEJM && !(gEDOJPFMCMG is AKFJNFHECHA) && gEDOJPFMCMG.AFBLHFACDAM())
		{
			DKPGFAOECEN(iOJPEFJHEJM);
		}
	}

	public void NIJCKENBIHJ()
	{
		GBAIKHOJDPC.Clear();
		FNMLKONPDBE.Clear();
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(643u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(47u, OJMOIACFIPH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101135u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101156u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(618u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41u, CKHPKPOBDPI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(83u, LMIDCCNCEGO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(682u, FKALBGLNCCB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(693u, FKALBGLNCCB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(694u, FKALBGLNCCB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(697u, FKALBGLNCCB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(703u, ABFGHHNLMCH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(650u, EMKDBGFCANO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(615u, EMKDBGFCANO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(651u, EMKDBGFCANO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(652u, KNKPBCMBIFE);
		GBAIKHOJDPC.Clear();
		FNMLKONPDBE.Clear();
		LKMOHCBOJNI.Clear();
	}

	public void LPGHBBNLIFA()
	{
		PEIMNEINELE = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		GBAIKHOJDPC = new HashSet<HCMEGELGGDA>();
		FNMLKONPDBE = new HashSet<HCMEGELGGDA>();
		LKMOHCBOJNI = new Dictionary<long, HCMEGELGGDA>();
		EFFCDELKGKN = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<OILMPPCEINN>();
		Singleton<MessageSystemEx>.Instance.AddListener(643u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.AddListener(47u, OJMOIACFIPH);
		Singleton<MessageSystemEx>.Instance.AddListener(101135u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.AddListener(101156u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.AddListener(41u, CKHPKPOBDPI);
		Singleton<MessageSystemEx>.Instance.AddListener(83u, LMIDCCNCEGO);
		Singleton<MessageSystemEx>.Instance.AddListener(682u, FKALBGLNCCB);
		Singleton<MessageSystemEx>.Instance.AddListener(693u, FKALBGLNCCB);
		Singleton<MessageSystemEx>.Instance.AddListener(694u, FKALBGLNCCB);
		Singleton<MessageSystemEx>.Instance.AddListener(697u, FKALBGLNCCB);
		Singleton<MessageSystemEx>.Instance.AddListener(703u, ABFGHHNLMCH);
		Singleton<MessageSystemEx>.Instance.AddListener(618u, FHJBAPHIEOA);
		Singleton<MessageSystemEx>.Instance.AddListener(615u, EMKDBGFCANO);
		Singleton<MessageSystemEx>.Instance.AddListener(650u, EMKDBGFCANO);
		Singleton<MessageSystemEx>.Instance.AddListener(651u, EMKDBGFCANO);
		Singleton<MessageSystemEx>.Instance.AddListener(652u, KNKPBCMBIFE);
	}

	private void EAFMCNKBPHI(HCMEGELGGDA IOJPEFJHEJM)
	{
		if (!FNMLKONPDBE.Contains(IOJPEFJHEJM))
		{
			FNMLKONPDBE.Add(IOJPEFJHEJM);
		}
	}

	private void KNKPBCMBIFE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint guid = ((CoverObjectCtrl)IHIJNGMLPPK.PGLIFEADPLM).guid;
		if (PEIMNEINELE.NAGCHEHLIDE.JDMLLGALGAL.TryGetValue(guid, out var value))
		{
			LICBNHLHIHO(value);
		}
	}

	private void DKPGFAOECEN(HCMEGELGGDA IOJPEFJHEJM)
	{
		if (!GBAIKHOJDPC.Contains(IOJPEFJHEJM) && !IOJPEFJHEJM.IIKLIGKJFEH)
		{
			GBAIKHOJDPC.Add(IOJPEFJHEJM);
		}
	}

	private Vector3 KPBFGOJAEKD(PHIKKEPADGA JHFANBOIACB)
	{
		return JHFANBOIACB switch
		{
			PHIKKEPADGA.eUp => Vector3.back, 
			PHIKKEPADGA.eRight => Vector3.left, 
			PHIKKEPADGA.eDown => Vector3.forward, 
			PHIKKEPADGA.eLeft => Vector3.right, 
			_ => Vector3.zero, 
		};
	}

	private void LICBNHLHIHO(GAAJGCNDHEC KLLHKCEKLMM)
	{
		List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>();
		list.Add(KLLHKCEKLMM.BHHDFGNPJGE);
		PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(KLLHKCEKLMM.BNFMIPDHKBK);
		if (KLLHKCEKLMM.EMECCNCGINA)
		{
			list.Add(pJMCJFAEDFP.BOGCIJHBKPK(list.get_Item(0), KLLHKCEKLMM.HJGCCNLPFKH(KLLHKCEKLMM.BHHDFGNPJGE.GPNEDNDNELJ)));
		}
		else
		{
			list.Add(pJMCJFAEDFP.BOGCIJHBKPK(list.get_Item(0), PHIKKEPADGA.eDown));
			list.Add(pJMCJFAEDFP.BOGCIJHBKPK(list.get_Item(0), PHIKKEPADGA.eLeft));
			list.Add(pJMCJFAEDFP.BOGCIJHBKPK(list.get_Item(0), PHIKKEPADGA.eRight));
			list.Add(pJMCJFAEDFP.BOGCIJHBKPK(list.get_Item(0), PHIKKEPADGA.eUp));
		}
		foreach (NCNLJOAEJGK item in list)
		{
			if (!(PEIMNEINELE.DKOAFMOOAJI.OPBKGIGJJMN(item) is HCMEGELGGDA hCMEGELGGDA))
			{
				continue;
			}
			bool flag = false;
			long key = -1L;
			if (hCMEGELGGDA.GLIINMBDFHA != null && hCMEGELGGDA.GLIINMBDFHA.MOBOMJOGPIK != null && PEIMNEINELE.NAGCHEHLIDE.JDMLLGALGAL.ContainsKey(hCMEGELGGDA.GLIINMBDFHA.MOBOMJOGPIK.EGFEGPBOOPE) && !hCMEGELGGDA.HHBLFBBBDOB)
			{
				key = PEIMNEINELE.NAGCHEHLIDE.JDMLLGALGAL.get_Item(hCMEGELGGDA.GLIINMBDFHA.MOBOMJOGPIK.EGFEGPBOOPE).GPNEDNDNELJ;
				flag = true;
			}
			if (hCMEGELGGDA.GLIINMBDFHA == null || hCMEGELGGDA.GLIINMBDFHA.MOBOMJOGPIK.EGFEGPBOOPE == KLLHKCEKLMM.EGFEGPBOOPE || (flag && PEIMNEINELE.NAGCHEHLIDE.IINLELPBAPI.ContainsKey(key) && GEFLGLKPKHE(item, PEIMNEINELE.NAGCHEHLIDE.IINLELPBAPI.get_Item(key), KLLHKCEKLMM, hCMEGELGGDA)) || hCMEGELGGDA.HHBLFBBBDOB)
			{
				if ((hCMEGELGGDA.GLIINMBDFHA != null && hCMEGELGGDA.GLIINMBDFHA.MOBOMJOGPIK.EGFEGPBOOPE == KLLHKCEKLMM.EGFEGPBOOPE) || hCMEGELGGDA.HHBLFBBBDOB)
				{
					EAFMCNKBPHI(hCMEGELGGDA);
				}
				else
				{
					DKPGFAOECEN(hCMEGELGGDA);
				}
			}
		}
	}

	private void HPBGOLAEPFE(HCMEGELGGDA IIPBFMBCHIO)
	{
		List<BALGKLDJEIK> list = global::CBJBMMNFNCJ<List<BALGKLDJEIK>>.BPNNBLKPKGL();
		list.Clear();
		PEIMNEINELE.DKOAFMOOAJI.APFGDAHGAMK(IIPBFMBCHIO.GPNEDNDNELJ, list);
		foreach (BALGKLDJEIK item in list)
		{
			if (item != null && item.HNOBDDMAMNP.GIGPODEIDDK == LOBPGNPGCBJ.VolleySummon && item.AFBLHFACDAM())
			{
				DKPGFAOECEN(item);
			}
		}
		list.Clear();
		global::CBJBMMNFNCJ<List<BALGKLDJEIK>>.ReleaseGlobal(list);
	}

	private void ABFGHHNLMCH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HCMEGELGGDA hCMEGELGGDA = DKMPBDOFJNA.PGLIFEADPLM as HCMEGELGGDA;
		if (!(hCMEGELGGDA is AKFJNFHECHA))
		{
			KHDHKADCDKE(hCMEGELGGDA);
		}
	}

	private Vector3 IDGBEHEGMGD(PHIKKEPADGA JHFANBOIACB)
	{
		return JHFANBOIACB switch
		{
			PHIKKEPADGA.eUp => Vector3.forward, 
			PHIKKEPADGA.eRight => Vector3.right, 
			PHIKKEPADGA.eDown => Vector3.back, 
			PHIKKEPADGA.eLeft => Vector3.left, 
			_ => Vector3.zero, 
		};
	}

	private void FHJBAPHIEOA(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		if (GBAIKHOJDPC.Count > 0)
		{
			foreach (HCMEGELGGDA item in GBAIKHOJDPC)
			{
				if (item != null && !item.CIPDHFAMGLP)
				{
					item.IILFOCDAFBK();
				}
			}
		}
		GBAIKHOJDPC.Clear();
		if (FNMLKONPDBE.Count > 0)
		{
			foreach (HCMEGELGGDA item2 in FNMLKONPDBE)
			{
				if (!item2.CIPDHFAMGLP)
				{
					item2.IILFOCDAFBK(GJBNDINKJFL: true);
				}
			}
		}
		FNMLKONPDBE.Clear();
		foreach (BOOLOCPEPFN item3 in Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.FGCKOIFMBFB.JLACLGKNGDE())
		{
			if (item3.BFNMHCFDELN == IFCEHBFCGPK.Create)
			{
				NKNHEHFKCNL dataById = LKPKEOCIFAI.JAMACLKOLKN.GetDataById(item3.BOEJKPDMCBH, ignoreEmpty: true);
				if (dataById != null && !string.IsNullOrEmpty(dataById.MBMCALCMIOO) && LKMOHCBOJNI.TryGetValue(item3.OLGAMPAGFCE, out var value))
				{
					value.JIBEFBLHGEI(DCNCKLOKFJM: true);
					DCDGFNLILCJ iPGDKGJKDNO = BEBKIADNBIB.CNHKHAPHGND(value.LJBPBDCPGBG(), CJCAPLFODIM.FaceTarget, item3, value.LNEOJBMMHAL());
					EFFCDELKGKN.PMGDPILBKOB(iPGDKGJKDNO);
				}
			}
		}
		LKMOHCBOJNI.Clear();
	}

	private void KHDHKADCDKE(HCMEGELGGDA IOJPEFJHEJM)
	{
		if (!LKMOHCBOJNI.ContainsKey(IOJPEFJHEJM.GPNEDNDNELJ))
		{
			LKMOHCBOJNI.Add(IOJPEFJHEJM.GPNEDNDNELJ, IOJPEFJHEJM);
		}
	}

	private void EMKDBGFCANO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD is GAAJGCNDHEC kLLHKCEKLMM)
		{
			LICBNHLHIHO(kLLHKCEKLMM);
		}
	}
}
