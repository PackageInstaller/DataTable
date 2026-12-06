using System;
using System.Collections.Generic;
using UnityEngine;

internal static class AHMHPBHMAMM
{
	public static BNCGODHBJKK HLLMGJAFHKB(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA == 0)
		{
			return null;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML == null)
		{
			return null;
		}
		return ((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB) switch
		{
			LGKMAACCKOO.EsEquipment => LKPKEOCIFAI.OHNOJKDECAP.GetDataById(KOKKEMABOMA, ignoreEmpty: true)?.GMODJEHJIFC, 
			LGKMAACCKOO.EsAttachment => LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(KOKKEMABOMA, ignoreEmpty: true)?.AEAIPJMGEFN, 
			_ => null, 
		};
	}

	public static BNCGODHBJKK ONKHNADAAMP(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA == 0)
		{
			return null;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML == null)
		{
			return null;
		}
		switch ((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB)
		{
		case LGKMAACCKOO.EsEquipment:
		{
			KNAOGKHFFAI dataById4 = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
			if (dataById4 != null && dataById4.ABPPMKJLBDD != 0)
			{
				return LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById4.ABPPMKJLBDD, ignoreEmpty: true)?.NOMENHIKNNL;
			}
			return null;
		}
		case LGKMAACCKOO.EsWeaponMod:
		{
			IJJCGHOAMOD dataById2 = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
			if (dataById2 != null && dataById2.ABPPMKJLBDD != 0)
			{
				return LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById2.ABPPMKJLBDD, ignoreEmpty: true)?.NOMENHIKNNL;
			}
			return null;
		}
		case LGKMAACCKOO.EsAttachment:
		{
			PIFPDLFAIHL dataById3 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
			if (dataById3 != null && dataById3.NCOHJEOJKMJ != 0)
			{
				return LKPKEOCIFAI.BKLMFAHACEH.GetDataById(dataById3.NCOHJEOJKMJ, ignoreEmpty: true)?.NOMENHIKNNL;
			}
			return null;
		}
		case LGKMAACCKOO.EsBullet:
		{
			PAJJGBBFOKH dataById = LKPKEOCIFAI.DDDOJDMMGOJ.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
			if (dataById != null && dataById.BAPHFBHMPFA != 0)
			{
				return LKPKEOCIFAI.GNMJOEHAKCA.GetDataById(dataById.BAPHFBHMPFA, ignoreEmpty: true)?.NOMENHIKNNL;
			}
			return null;
		}
		default:
			return null;
		}
	}

	public static Dictionary<uint, uint> JNFBBIDJHHI(HIHIFAFGBPG OEDJAIAEONJ)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(OEDJAIAEONJ.KOKKEMABOMA);
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OEDJAIAEONJ.KOKKEMABOMA, ignoreEmpty: true);
		if (oIJFLKHENML == null || dataById == null || dataById.GFEEDLACBNG == 0)
		{
			return dictionary;
		}
		int b = MCMMKMDODLM(OEDJAIAEONJ.GOGJIKLCEGG, OEDJAIAEONJ.BKBLEEBPCHI);
		int pNHEMMHBIFO = Mathf.CeilToInt((float)Mathf.Max(0, b) / (float)dataById.GFEEDLACBNG * 100f);
		JHCFGJPMEPJ jHCFGJPMEPJ = null;
		switch ((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB)
		{
		case LGKMAACCKOO.EsEquipment:
		{
			KNAOGKHFFAI dataById3 = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OEDJAIAEONJ.KOKKEMABOMA, ignoreEmpty: true);
			if (dataById3 != null)
			{
				jHCFGJPMEPJ = MHJIIPMGNOD.HHCOHDAFJNO(dataById3.DCECEBIHNBH, pNHEMMHBIFO)?.KNDCNDBDGCM;
			}
			break;
		}
		case LGKMAACCKOO.EsWeaponMod:
		{
			IJJCGHOAMOD dataById4 = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OEDJAIAEONJ.KOKKEMABOMA, ignoreEmpty: true);
			if (dataById4 == null)
			{
				break;
			}
			AOHIOLJFJNL aOHIOLJFJNL = MHJIIPMGNOD.OLJNDIAADPP(dataById4.DCECEBIHNBH, pNHEMMHBIFO);
			BNCGODHBJKK bNCGODHBJKK = ONKHNADAAMP(OEDJAIAEONJ.KOKKEMABOMA);
			if (aOHIOLJFJNL == null || bNCGODHBJKK?.OMLJOLDNBOE == null)
			{
				break;
			}
			foreach (int item in bNCGODHBJKK.OMLJOLDNBOE)
			{
				dictionary.set_Item((uint)item, aOHIOLJFJNL.AAEODOHDBLA.TryGetValue((uint)item, out var value) ? value : aOHIOLJFJNL.KNDCNDBDGCM);
			}
			break;
		}
		case LGKMAACCKOO.GunWeapon:
		case LGKMAACCKOO.EsExclusiveWeapon:
		case LGKMAACCKOO.EsWeapon:
		{
			AFNLIALJFKH dataById2 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(OEDJAIAEONJ.KOKKEMABOMA, ignoreEmpty: true);
			if (dataById2 != null)
			{
				jHCFGJPMEPJ = MHJIIPMGNOD.MKBILNNBFLD(dataById2.DCECEBIHNBH, pNHEMMHBIFO)?.KNDCNDBDGCM;
			}
			break;
		}
		}
		if (jHCFGJPMEPJ?.OMLJOLDNBOE != null && jHCFGJPMEPJ.DNKINNAGKKE != null)
		{
			int num = Math.Min(jHCFGJPMEPJ.OMLJOLDNBOE.Count, jHCFGJPMEPJ.DNKINNAGKKE.Count);
			for (int i = 0; i < num; i++)
			{
				dictionary.set_Item(jHCFGJPMEPJ.OMLJOLDNBOE[i], jHCFGJPMEPJ.DNKINNAGKKE[i]);
			}
		}
		return dictionary;
	}

	public static int JGKMGDHCKBG(int IMBDBDFDNLH, uint LALKNDJHFJA, IReadOnlyDictionary<uint, uint> NLONLLFJOEJ)
	{
		if (NLONLLFJOEJ == null || !NLONLLFJOEJ.TryGetValue(LALKNDJHFJA, out var value))
		{
			return IMBDBDFDNLH;
		}
		return (int)(IMBDBDFDNLH * value / 10000);
	}

	public static void AADBFEHBECM(uint KOKKEMABOMA, uint OLENAFMCKDP, List<MHJIIPMGNOD.KHCACHCHBKD> FELBPGOGHHH, List<MHJIIPMGNOD.ELKIKLMPENG> HHPDBPKNDNC, IReadOnlyDictionary<uint, uint> NLONLLFJOEJ = null)
	{
		if (KOKKEMABOMA == 0)
		{
			return;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML == null)
		{
			return;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 305)
		{
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
			if (dataById == null)
			{
				return;
			}
			MMADDGJMDOH mMADDGJMDOH = ((dataById.ABPPMKJLBDD == 0) ? null : LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.ABPPMKJLBDD, ignoreEmpty: true));
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (mMADDGJMDOH?.CLFEOJOAPDG != null)
			{
				foreach (KeyValuePair<int, int> item in mMADDGJMDOH.CLFEOJOAPDG)
				{
					dictionary.set_Item(item.Key, item.Value);
				}
			}
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			MHJIIPMGNOD.ACPJDBGBKKN(dictionary2, dataById.GMODJEHJIFC?.OMLJOLDNBOE, dataById.GMODJEHJIFC?.DNKINNAGKKE);
			if (OLENAFMCKDP != 0)
			{
				NJEDNGHNLKB nJEDNGHNLKB = new NJEDNGHNLKB();
				nJEDNGHNLKB.LPPNHNIELOA = KOKKEMABOMA;
				nJEDNGHNLKB.NMKNFHAPBBA = new MBOFAAMLEDF();
				nJEDNGHNLKB.NMKNFHAPBBA.PNJDHEGNJDL.Add(OLENAFMCKDP);
				MHJIIPMGNOD.AOGMNDJBIKK(nJEDNGHNLKB, dictionary, dictionary2);
			}
			if (FELBPGOGHHH != null)
			{
				foreach (KeyValuePair<int, int> item2 in dictionary)
				{
					MHJIIPMGNOD.BEIODNBKGJK(FELBPGOGHHH, item2.Key, JGKMGDHCKBG(item2.Value, (uint)item2.Key, NLONLLFJOEJ));
				}
			}
			MHJIIPMGNOD.CMKJPOAHDPB(dictionary2, HHPDBPKNDNC);
		}
		else
		{
			BNCGODHBJKK bNCGODHBJKK = ONKHNADAAMP(KOKKEMABOMA);
			if (bNCGODHBJKK?.OMLJOLDNBOE != null && bNCGODHBJKK.DNKINNAGKKE != null)
			{
				int num = Math.Min(bNCGODHBJKK.OMLJOLDNBOE.Count, bNCGODHBJKK.DNKINNAGKKE.Count);
				for (int i = 0; i < num; i++)
				{
					MHJIIPMGNOD.BEIODNBKGJK(FELBPGOGHHH, bNCGODHBJKK.OMLJOLDNBOE[i], JGKMGDHCKBG(bNCGODHBJKK.DNKINNAGKKE[i], (uint)bNCGODHBJKK.OMLJOLDNBOE[i], NLONLLFJOEJ));
				}
			}
			BNCGODHBJKK bNCGODHBJKK2 = HLLMGJAFHKB(KOKKEMABOMA);
			MHJIIPMGNOD.CMKJPOAHDPB(bNCGODHBJKK2?.OMLJOLDNBOE, bNCGODHBJKK2?.DNKINNAGKKE, HHPDBPKNDNC);
		}
		MHJIIPMGNOD.LMALPLIFEDJ(FELBPGOGHHH);
	}

	public static void EENILIIHNFG(HIHIFAFGBPG BFOCBPJKLFC, Dictionary<int, int> IHGGDAAAJIO)
	{
		if (IHGGDAAAJIO == null || BFOCBPJKLFC.KOKKEMABOMA == 0)
		{
			return;
		}
		BNCGODHBJKK bNCGODHBJKK = ONKHNADAAMP(BFOCBPJKLFC.KOKKEMABOMA);
		if (bNCGODHBJKK?.OMLJOLDNBOE != null && bNCGODHBJKK.DNKINNAGKKE != null)
		{
			Dictionary<uint, uint> nLONLLFJOEJ = JNFBBIDJHHI(BFOCBPJKLFC);
			int num = Math.Min(bNCGODHBJKK.OMLJOLDNBOE.Count, bNCGODHBJKK.DNKINNAGKKE.Count);
			for (int i = 0; i < num; i++)
			{
				int num2 = bNCGODHBJKK.OMLJOLDNBOE[i];
				IHGGDAAAJIO.TryGetValue(num2, out var value);
				IHGGDAAAJIO.set_Item(num2, value + JGKMGDHCKBG(bNCGODHBJKK.DNKINNAGKKE[i], (uint)num2, nLONLLFJOEJ));
			}
		}
	}

	public static int MCMMKMDODLM(float GOGJIKLCEGG, int? BKBLEEBPCHI)
	{
		if (BKBLEEBPCHI.HasValue)
		{
			return BKBLEEBPCHI.Value;
		}
		float num = FMKAKHAGAKA.KJAJPNBIDKD;
		if (!(GOGJIKLCEGG > 0f) || !(num > 0f))
		{
			return 0;
		}
		return Mathf.Max(0, Mathf.CeilToInt(GOGJIKLCEGG / num));
	}
}
