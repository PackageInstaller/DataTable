using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Data;
using GF2.FixedMath;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class HJIGLKJHKBG : PFBMJGNNMAN
{
	public enum ICLOCKPAGAP
	{
		None,
		Monster,
		Interact
	}

	private Dictionary<uint, BDMBBEEBBJP> GLGIACFCBHE = new Dictionary<uint, BDMBBEEBBJP>(5);

	private Queue<BDMBBEEBBJP> EIEEKBGINMM = new Queue<BDMBBEEBBJP>(5);

	private List<BDMBBEEBBJP> HMCFMNGLFKN = new List<BDMBBEEBBJP>(5);

	private HashSet<BDMBBEEBBJP> PBFEDGEEOOC = new HashSet<BDMBBEEBBJP>();

	private HashSet<uint> ABDHBDICDHG = new HashSet<uint>();

	private BDMBBEEBBJP BDCDDLKOJBD;

	public void BBEHKIKALFP()
	{
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			if (!item.NOKINELJHBP())
			{
				item.COAJIAIFHLN.AEKBLNFOIAE();
			}
		}
	}

	public BDMBBEEBBJP NHAIINAAIFJ(PGIDJFMDDPH.IBFLKBGCOKM.PGNDIBICFMI NEEBPPIPBBP)
	{
		BDMBBEEBBJP value = null;
		if (!GLGIACFCBHE.TryGetValue(NEEBPPIPBBP.BJHIGAPDGBP, out value))
		{
			BNKCODFJMHJ jKLAMMCFAPA = new BNKCODFJMHJ(NEEBPPIPBBP);
			BDCDDLKOJBD = KECMJIJHEPD.NHDKLMCPAKF(jKLAMMCFAPA, GDMIFPMBKHP.Car);
			value = BDCDDLKOJBD;
		}
		value.IPKPAKLGPGH.OBCKABFMBDE(NEEBPPIPBBP);
		return value;
	}

	private void IAHDNOGGFDK(BDMBBEEBBJP LHNLBNABPBD)
	{
		try
		{
			if (GJGPDDAFGEK.JKLDDACAEPH())
			{
				DebugDzGridTools.NJBLGIODJNA(LHNLBNABPBD);
			}
			HMCFMNGLFKN.Remove(LHNLBNABPBD);
			bool flag = false;
			if (!(LHNLBNABPBD.FCMOKOEIKIO ? GLGIACFCBHE.Remove(LHNLBNABPBD.EJNJEKKMDMC) : PBFEDGEEOOC.Remove(LHNLBNABPBD)))
			{
				LoggerHelper.Error($"释放元素时发现不存在 darkUnit = {LHNLBNABPBD}");
			}
			MEIGKFFGNAO.FOGGPEIOMPL.KPOBJBNKLJP(LHNLBNABPBD);
			LHNLBNABPBD.Destroy();
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	private void MHJDDCAGFNJ<TCom, TArg0>(Action<TCom, TArg0> EKKHGACDHMG, TArg0 HEPDHHMJGFK)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.DPNKNGCHECH() || DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			return;
		}
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			try
			{
				BDMBBEEBBJP bDMBBEEBBJP = item;
				if (bDMBBEEBBJP.IOGKIIDMBLJ && bDMBBEEBBJP is TCom arg)
				{
					EKKHGACDHMG(arg, HEPDHHMJGFK);
				}
			}
			catch (Exception ex)
			{
				NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
				throw;
			}
		}
	}

	private void OFOBGLBNKAD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OIAAFLKKHGH(GDMIFPMBKHP.InteractiveObject);
	}

	public bool HJCJMIMBNKL(out BDMBBEEBBJP BDCDDLKOJBD)
	{
		BDCDDLKOJBD = this.BDCDDLKOJBD;
		if (BDCDDLKOJBD == null)
		{
			return false;
		}
		return true;
	}

	private BDMBBEEBBJP AHKBOKFCHOD(uint OPKGGMEDAML)
	{
		foreach (KeyValuePair<uint, BDMBBEEBBJP> item in GLGIACFCBHE)
		{
			BDMBBEEBBJP value = item.Value;
			if (value != null && value.EOOGFICNNAN == CCPAMCMKACC.Monster && value.DHBLNIGEOCI.CAPFJNDIMAF == OPKGGMEDAML)
			{
				return item.Value;
			}
		}
		return null;
	}

	public bool HBDBLNDHGOA(uint IHCHOJFOAAJ, out BDMBBEEBBJP PLJIMODMACH)
	{
		return GLGIACFCBHE.TryGetValue(IHCHOJFOAAJ, out PLJIMODMACH);
	}

	private void EBDJDMDGCLP()
	{
	}

	public override void GHPCAEGMIMN()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000072u, GDIFNFLOJBC);
		Singleton<MessageSystemEx>.Instance.AddListener(1000073u, OFOBGLBNKAD);
	}

	private void MHJDDCAGFNJ<TCom>(Action<TCom> EKKHGACDHMG)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.DPNKNGCHECH() || DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			return;
		}
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			try
			{
				BDMBBEEBBJP bDMBBEEBBJP = item;
				if (bDMBBEEBBJP.IOGKIIDMBLJ && bDMBBEEBBJP is TCom obj)
				{
					EKKHGACDHMG(obj);
				}
			}
			catch (Exception ex)
			{
				NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
				throw;
			}
		}
	}

	public BDMBBEEBBJP OIGEHAEDAND(fixV3 BIBJCPDLKMK, CCPAMCMKACC PAPJDGEPNMB = CCPAMCMKACC.None)
	{
		foreach (BDMBBEEBBJP value in GLGIACFCBHE.Values)
		{
			if (value.DOFMJJNEHJK != ICKNDEEKFDO.Destroy && (PAPJDGEPNMB == CCPAMCMKACC.None || value.EOOGFICNNAN == PAPJDGEPNMB) && DKJAJHIHMBN.JECAEOBFMFA(value.COAJIAIFHLN.DGABPKALEIJ, BIBJCPDLKMK))
			{
				return value;
			}
		}
		return null;
	}

	public void MBKMLPEAIHL(BDMBBEEBBJP JENCAPAELCK)
	{
		try
		{
			if (JENCAPAELCK.FCMOKOEIKIO)
			{
				JENCAPAELCK.CLFCLJPEOHB(NOKDELEGNHK: true);
			}
			else
			{
				IAHDNOGGFDK(JENCAPAELCK);
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	public bool OKCDMNFPBKC(int PCBGAALPLEI, out BDMBBEEBBJP OEAJKDKINKN)
	{
		foreach (BDMBBEEBBJP value in GLGIACFCBHE.Values)
		{
			if (value.COAJIAIFHLN.FHLDLJFHCML.PPPFEEDEDIK() == PCBGAALPLEI)
			{
				CCPAMCMKACC cCPAMCMKACC = value.EOOGFICNNAN;
				if (cCPAMCMKACC == CCPAMCMKACC.Monster && value.BEFNDFPBKPC.EHOCJDMHENJ.KAACBCNIFFE == 3)
				{
					OEAJKDKINKN = value;
					return true;
				}
			}
		}
		OEAJKDKINKN = null;
		return false;
	}

	public BDMBBEEBBJP LJLOBGKBOFK(PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC IGHOKCLHMJE)
	{
		BDMBBEEBBJP value = null;
		if (!GLGIACFCBHE.TryGetValue(IGHOKCLHMJE.BJHIGAPDGBP, out value))
		{
			GLMCEDHAEOO jKLAMMCFAPA = new GLMCEDHAEOO(IGHOKCLHMJE);
			if (IGHOKCLHMJE.OFCHBADIANN == PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.AOHCEGJIIKL.Die)
			{
				return null;
			}
			value = KECMJIJHEPD.NHDKLMCPAKF(jKLAMMCFAPA, GDMIFPMBKHP.Monster);
		}
		value.IPKPAKLGPGH.OBCKABFMBDE(IGHOKCLHMJE);
		if (ABDHBDICDHG.Count > 0 && ABDHBDICDHG.Contains(value.EJNJEKKMDMC))
		{
			value.DIMLPEDMIBI?.DABMFHCKJLB<NNLGHKEADFJ>(GMBCPLHBDMI.DzDecoPerformLocker)?.NBJJHOBMGMO();
			ABDHBDICDHG.Remove(value.EJNJEKKMDMC);
		}
		return value;
	}

	public bool MBJLAALIGCL(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD == null)
		{
			return false;
		}
		if (LHNLBNABPBD.EJNJEKKMDMC == 0)
		{
			PBFEDGEEOOC.Add(LHNLBNABPBD);
		}
		else
		{
			GLGIACFCBHE.Add(LHNLBNABPBD.EJNJEKKMDMC, LHNLBNABPBD);
		}
		HMCFMNGLFKN.Add(LHNLBNABPBD);
		MEIGKFFGNAO.FNMEPCGCPDE.KPOBJBNKLJP(LHNLBNABPBD);
		return true;
	}

	internal void BEAHGLBAPKB(DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD NBENGKNLDPJ)
	{
		if (GLGIACFCBHE.TryGetValue(NBENGKNLDPJ.BJHIGAPDGBP, out var value))
		{
			value.IPKPAKLGPGH.HCLOOCDIAPE(NBENGKNLDPJ.OCBKOKIHDOB, NBENGKNLDPJ);
			if (NBENGKNLDPJ.KFICICHOBKH > 0)
			{
				value.MFIOGNJJLCB.ONNBBEHONEN(DevelopProperty.Hp, NBENGKNLDPJ.KFICICHOBKH);
			}
		}
	}

	public void MBKMLPEAIHL(uint FJLPDJOIEAI)
	{
		if (GLGIACFCBHE.TryGetValue(FJLPDJOIEAI, out var value))
		{
			MBKMLPEAIHL(value);
		}
		else
		{
			LoggerHelper.Error($"删除元素时发现不存在 uid = {FJLPDJOIEAI}");
		}
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			item.LHPOIMFHADD(DAEJCEHFLKJ.EnterBattle, JLDANEKNAAH: true);
		}
	}

	public void HMNPBDOGDLF()
	{
	}

	public void KGCHEJIENOC()
	{
		foreach (KeyValuePair<uint, BDMBBEEBBJP> item in GLGIACFCBHE)
		{
			item.Value.CLFCLJPEOHB();
		}
	}

	public BDMBBEEBBJP PNGAIIIJGDL(ICLOCKPAGAP GEJCDPOMDOL, uint OKHHLBJNNDJ)
	{
		return GEJCDPOMDOL switch
		{
			ICLOCKPAGAP.Monster => AHKBOKFCHOD(OKHHLBJNNDJ), 
			ICLOCKPAGAP.Interact => NFBBKMEFOKE(OKHHLBJNNDJ), 
			_ => null, 
		};
	}

	private void MHJDDCAGFNJ<TCom, TArg0, TArg1>(Action<TCom, TArg0, TArg1> EKKHGACDHMG, TArg0 HEPDHHMJGFK, TArg1 JAEAJPOPOIN)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.DPNKNGCHECH() || DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			return;
		}
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			try
			{
				BDMBBEEBBJP bDMBBEEBBJP = item;
				if (bDMBBEEBBJP.IOGKIIDMBLJ && bDMBBEEBBJP is TCom arg)
				{
					EKKHGACDHMG(arg, HEPDHHMJGFK, JAEAJPOPOIN);
				}
			}
			catch (Exception ex)
			{
				NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
				throw;
			}
		}
	}

	public bool JLKDFENOPAK(uint IHCHOJFOAAJ)
	{
		return GLGIACFCBHE.ContainsKey(IHCHOJFOAAJ);
	}

	private int MGPOEGLLLGP(DGDGLHGLCLC EJAHGCMNFLO, DGDGLHGLCLC PNDJCIDDMAO)
	{
		if (EJAHGCMNFLO == null || PNDJCIDDMAO == null)
		{
			return 99;
		}
		NCNLJOAEJGK nCNLJOAEJGK = EJAHGCMNFLO.FHLDLJFHCML;
		NCNLJOAEJGK nCNLJOAEJGK2 = PNDJCIDDMAO.FHLDLJFHCML;
		return Mathf.Abs(nCNLJOAEJGK.HMAFMFPMMAA - nCNLJOAEJGK2.HMAFMFPMMAA) + Mathf.Abs(nCNLJOAEJGK.PDJKLHDPGMC - nCNLJOAEJGK2.PDJKLHDPGMC);
	}

	public override void FLEEKHBILKG()
	{
	}

	public override void PAEMALJELEO(float HEPDHHMJGFK)
	{
		MHJDDCAGFNJ((BDMBBEEBBJP unit, float time) =>
		{
			unit.HIMIMOIDEEG(time);
		}, HEPDHHMJGFK);
	}

	private void GDIFNFLOJBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OLENJGDDCHA(GDMIFPMBKHP.InteractiveObject);
	}

	internal BDMBBEEBBJP NNFADBALEHG(DGJLFHADLFC NOIDFEFDALM, KECMJIJHEPD.PKAHHCEKBPK BLBAOLKJKLI)
	{
		BDMBBEEBBJP value = null;
		if (!GLGIACFCBHE.TryGetValue(NOIDFEFDALM.BJHIGAPDGBP, out value))
		{
			value = KECMJIJHEPD.CMJFHEKOJPB(new MLEDOEHDOAM(NOIDFEFDALM), GDMIFPMBKHP.InteractiveObject, BLBAOLKJKLI);
		}
		value.IPKPAKLGPGH.OBCKABFMBDE(NOIDFEFDALM);
		if (ABDHBDICDHG.Count > 0 && ABDHBDICDHG.Contains(value.EJNJEKKMDMC))
		{
			value.DIMLPEDMIBI?.DABMFHCKJLB<NNLGHKEADFJ>(GMBCPLHBDMI.DzDecoPerformLocker)?.NBJJHOBMGMO();
			ABDHBDICDHG.Remove(value.EJNJEKKMDMC);
		}
		return value;
	}

	private BDMBBEEBBJP NFBBKMEFOKE(uint OPKGGMEDAML)
	{
		foreach (KeyValuePair<uint, BDMBBEEBBJP> item in GLGIACFCBHE)
		{
			if (item.Value.HKIKDMDEPNM() && item.Value.EECLMFDFDOC.EJKEKIMBJLB == OPKGGMEDAML)
			{
				return item.Value;
			}
		}
		return null;
	}

	public bool ELLHBFLLHDD(uint IHCHOJFOAAJ, out BDMBBEEBBJP PLJIMODMACH)
	{
		foreach (BDMBBEEBBJP item in PBFEDGEEOOC)
		{
			if (item.JIKEGFMPGMP == IHCHOJFOAAJ)
			{
				PLJIMODMACH = item;
				return true;
			}
		}
		PLJIMODMACH = null;
		return false;
	}

	public override void NICOKPIEMHN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000072u, GDIFNFLOJBC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000073u, OFOBGLBNKAD);
		foreach (BDMBBEEBBJP value in GLGIACFCBHE.Values)
		{
			value.Destroy();
		}
		foreach (BDMBBEEBBJP item in PBFEDGEEOOC)
		{
			item.Destroy();
		}
		while (EIEEKBGINMM.Count > 0)
		{
			EIEEKBGINMM.Dequeue().Destroy();
		}
		HMCFMNGLFKN.Clear();
		GLGIACFCBHE.Clear();
		PBFEDGEEOOC.Clear();
	}

	public void OIAAFLKKHGH(GDMIFPMBKHP PAPJDGEPNMB, uint IHCHOJFOAAJ = 0u)
	{
		if (IHCHOJFOAAJ == 0)
		{
			foreach (BDMBBEEBBJP value2 in GLGIACFCBHE.Values)
			{
				value2.DIMLPEDMIBI?.DABMFHCKJLB<NNLGHKEADFJ>(GMBCPLHBDMI.DzDecoPerformLocker)?.FFELNPNDJNC();
			}
			return;
		}
		if (GLGIACFCBHE.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value.DIMLPEDMIBI?.DABMFHCKJLB<NNLGHKEADFJ>(GMBCPLHBDMI.DzDecoPerformLocker)?.FFELNPNDJNC();
		}
		else if (ABDHBDICDHG.Contains(IHCHOJFOAAJ))
		{
			ABDHBDICDHG.Remove(IHCHOJFOAAJ);
		}
	}

	private void MHJDDCAGFNJ<TCom, TArg0, TArg1, TArg2>(Action<TCom, TArg0, TArg1, TArg2> EKKHGACDHMG, TArg0 HEPDHHMJGFK, TArg1 JAEAJPOPOIN, TArg2 MIPEEHACPHH)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.DPNKNGCHECH() || DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			return;
		}
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			try
			{
				BDMBBEEBBJP bDMBBEEBBJP = item;
				if (bDMBBEEBBJP.IOGKIIDMBLJ && bDMBBEEBBJP is TCom arg)
				{
					EKKHGACDHMG(arg, HEPDHHMJGFK, JAEAJPOPOIN, MIPEEHACPHH);
				}
			}
			catch (Exception ex)
			{
				NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
				throw;
			}
		}
	}

	private bool AOEFOOOCABH(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD == null)
		{
			return false;
		}
		if (!DMAIBPDOCDD.DBHMFICPLEC.DPNKNGCHECH())
		{
			return false;
		}
		if (!LHNLBNABPBD.IOGKIIDMBLJ)
		{
			return false;
		}
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			return false;
		}
		return true;
	}

	public void FIIFLOOJDKD(ref List<BDMBBEEBBJP> JPFCMHEDDEJ, Predicate<BDMBBEEBBJP> LDGMPMNJILM)
	{
		JPFCMHEDDEJ.Clear();
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			if (LDGMPMNJILM(item))
			{
				JPFCMHEDDEJ.Add(item);
			}
		}
	}

	public List<BDMBBEEBBJP> OMPFPPMJLMA()
	{
		List<BDMBBEEBBJP> list = new List<BDMBBEEBBJP>();
		BDMBBEEBBJP fMDHHEJLPML = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
		float a = DMAIBPDOCDD.OAENGIFIFHA.JBEAHFDLHAI() * 100f;
		float b = LKPKEOCIFAI.FNDKCHDODEH.AILKDHPOEGG;
		float num = Mathf.Min(a, b);
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			if (DMAIBPDOCDD.CNEGNMJOJDI.APILLHCGNJF(item) && !fix64.FNCJFNAMCBH(DMAIBPDOCDD.CNEGNMJOJDI.FMAOECIGFBO(item, fMDHHEJLPML, JHHDGEAOBGG: true), fix64.MEKONCAOKFG(num * num)))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void OLENJGDDCHA(GDMIFPMBKHP PAPJDGEPNMB, uint IHCHOJFOAAJ = 0u)
	{
		if (IHCHOJFOAAJ == 0)
		{
			foreach (BDMBBEEBBJP value2 in GLGIACFCBHE.Values)
			{
				value2.DIMLPEDMIBI?.DABMFHCKJLB<NNLGHKEADFJ>(GMBCPLHBDMI.DzDecoPerformLocker)?.NBJJHOBMGMO();
			}
			return;
		}
		if (GLGIACFCBHE.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value.DIMLPEDMIBI?.DABMFHCKJLB<NNLGHKEADFJ>(GMBCPLHBDMI.DzDecoPerformLocker)?.NBJJHOBMGMO();
		}
		else
		{
			ABDHBDICDHG.Add(IHCHOJFOAAJ);
		}
	}

	private void CKDCPLKLPFB()
	{
	}

	private void EFJNLBGKHOE()
	{
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		MHJDDCAGFNJ((BDMBBEEBBJP unit, float _deltaTime, float timeScale, DGDGLHGLCLC place) =>
		{
			int cPCCFOAIKPF = unit.COAJIAIFHLN.HMGOIGKOGDO(place);
			unit.OGOCJGMCCCI(fix64.MEKONCAOKFG(_deltaTime), fix64.MEKONCAOKFG(timeScale), cPCCFOAIKPF);
			unit.BFAONBCJNCE(_deltaTime);
		}, PHLIBECGKMO, DMAIBPDOCDD.CNEGNMJOJDI.GJIOAGGGBPM.AEGDKGKFIEC(), DMAIBPDOCDD.JOFCDBFLMNO.OMNGJOGKHCF);
	}

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			item.LHPOIMFHADD(DAEJCEHFLKJ.EnterBattle, JLDANEKNAAH: false);
		}
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.DPNKNGCHECH() || DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			return;
		}
		foreach (BDMBBEEBBJP item in HMCFMNGLFKN)
		{
			try
			{
				BDMBBEEBBJP bDMBBEEBBJP = item;
				if (bDMBBEEBBJP.NOKINELJHBP())
				{
					if (!bDMBBEEBBJP.BINOPALHLCI)
					{
						EIEEKBGINMM.Enqueue(bDMBBEEBBJP);
					}
				}
				else if (bDMBBEEBBJP.IOGKIIDMBLJ)
				{
					bDMBBEEBBJP.AMMKJEMOPGE(PHLIBECGKMO);
				}
			}
			catch (Exception ex)
			{
				NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
				throw;
			}
		}
		while (EIEEKBGINMM.Count > 0)
		{
			BDMBBEEBBJP bDMBBEEBBJP2 = EIEEKBGINMM.Dequeue();
			DMAIBPDOCDD.DBHMFICPLEC.HHLBIMBMJAP($"uid = {bDMBBEEBBJP2.EJNJEKKMDMC} 单位删除 ");
			IAHDNOGGFDK(bDMBBEEBBJP2);
		}
	}
}
