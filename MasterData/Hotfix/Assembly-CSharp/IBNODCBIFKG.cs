using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class IBNODCBIFKG : Singleton<IBNODCBIFKG>
{
	public uint FLCDAGPFKKM = 601u;

	public uint NIGNAOPNOIE = 101u;

	public Dictionary<uint, EIIJGLMENCA> OPHPAFMEAEH = new Dictionary<uint, EIIJGLMENCA>();

	public List<EIIJGLMENCA> EAKOHCABGIC = new List<EIIJGLMENCA>();

	private void DBPIGBOIDGN(KAAODEKIBDL DCAPJGFNDFA)
	{
		if (FLCDAGPFKKM == DCAPJGFNDFA.FHIJJKLFAHG)
		{
			MLCDIBLOCHE(DCAPJGFNDFA.FHIJJKLFAHG, DCAPJGFNDFA.CKIININLDNC);
		}
	}

	private void MLCDIBLOCHE(uint BBADBPKMNDA, MapField<uint, bool> MNNBHMEABKD)
	{
		OPHPAFMEAEH.Clear();
		EAKOHCABGIC.Clear();
		foreach (uint item in LKPKEOCIFAI.LFMMJJAGENP.GetDataById(NIGNAOPNOIE).BJHIGAPDGBP)
		{
			EIIJGLMENCA eIIJGLMENCA = new EIIJGLMENCA(item);
			EAKOHCABGIC.Add(eIIJGLMENCA);
			if (!OPHPAFMEAEH.ContainsKey(item))
			{
				OPHPAFMEAEH.Add(item, eIIJGLMENCA);
			}
		}
		EAKOHCABGIC = EAKOHCABGIC.OrderBy((EIIJGLMENCA o) => o.BMKCEJMMKBL.NHPBMHOLNIJ).ToList();
		foreach (KeyValuePair<uint, bool> item2 in MNNBHMEABKD)
		{
			uint key = item2.Key;
			OPHPAFMEAEH.TryGetValue(key, out var value);
			if (value != null)
			{
				value.LCMCBIKCPKO(PIOLGGEOKDC: true);
				value.HPINJNGECJE(item2.Value);
			}
			else
			{
				LoggerHelper.Error($"前后端数据不匹配{key}");
			}
		}
	}

	public void CFLNEOFMDMC()
	{
		MapField<uint, bool> mapField = new MapField<uint, bool>();
		mapField.Add(1u, value: false);
		MLCDIBLOCHE(101u, mapField);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KAAODEKIBDL>(AFKDMDMGOAJ.MsgScJigsawInfo, DBPIGBOIDGN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JOOCAJEOBMG>(AFKDMDMGOAJ.MsgScJigsawCompleteOnePic, CGAEJANJKKG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NFDCFCMGIEO>(AFKDMDMGOAJ.MsgScJigsawClaimReward, GOFJJMHPFJH);
	}

	private void CGAEJANJKKG(JOOCAJEOBMG DCAPJGFNDFA)
	{
		if (FLCDAGPFKKM == DCAPJGFNDFA.FHIJJKLFAHG)
		{
			KBOCGKEKJLM(DCAPJGFNDFA.OCLLANFAOGG)?.LCMCBIKCPKO(PIOLGGEOKDC: true);
		}
	}

	public void MBPBJJKLIPP(uint LCHBIFICKIB, uint ILBGHLHDPAO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HEKPMFAJKCL hEKPMFAJKCL = new HEKPMFAJKCL();
		hEKPMFAJKCL.FHIJJKLFAHG = LCHBIFICKIB;
		hEKPMFAJKCL.OCLLANFAOGG = ILBGHLHDPAO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hEKPMFAJKCL, JJKNCOLEFOO);
	}

	private void GOFJJMHPFJH(NFDCFCMGIEO DCAPJGFNDFA)
	{
		if (FLCDAGPFKKM == DCAPJGFNDFA.FHIJJKLFAHG)
		{
			EIIJGLMENCA eIIJGLMENCA = KBOCGKEKJLM(DCAPJGFNDFA.OCLLANFAOGG);
			eIIJGLMENCA?.HPINJNGECJE(CEBFNMDHFAA: true);
			if (eIIJGLMENCA != null && !eIIJGLMENCA.ANCLLGMIGPE)
			{
				eIIJGLMENCA.LCMCBIKCPKO(PIOLGGEOKDC: true);
			}
		}
	}

	public bool HIIEBPJCGFN(FIIHKPPPKLA KNPGPGKIGOM)
	{
		foreach (KeyValuePair<uint, EIIJGLMENCA> item in OPHPAFMEAEH)
		{
			ulong num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			long num2 = KNPGPGKIGOM.INGKKACELNO + 60 * item.Value.BMKCEJMMKBL.INGKKACELNO;
			if ((long)num >= num2 && ((item.Value.ANCLLGMIGPE && !item.Value.EDLALKJILIH) || !PlayerPrefs.HasKey($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_EnterJigsaw_{item.Value.BJHIGAPDGBP}")))
			{
				return true;
			}
		}
		return false;
	}

	public void LKLAAAHEINC(uint LCHBIFICKIB, uint ILBGHLHDPAO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JFHICKKFDHP jFHICKKFDHP = new JFHICKKFDHP();
		jFHICKKFDHP.FHIJJKLFAHG = LCHBIFICKIB;
		jFHICKKFDHP.OCLLANFAOGG = ILBGHLHDPAO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jFHICKKFDHP, JJKNCOLEFOO);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KAAODEKIBDL>(AFKDMDMGOAJ.MsgScJigsawInfo, DBPIGBOIDGN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JOOCAJEOBMG>(AFKDMDMGOAJ.MsgScJigsawCompleteOnePic, CGAEJANJKKG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NFDCFCMGIEO>(AFKDMDMGOAJ.MsgScJigsawClaimReward, GOFJJMHPFJH);
	}

	public void IEODHJEKPHM(uint LCHBIFICKIB, uint DONIJOKCEHD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FLCDAGPFKKM = LCHBIFICKIB;
		NIGNAOPNOIE = DONIJOKCEHD;
		JNGOPNHHCDA jNGOPNHHCDA = new JNGOPNHHCDA();
		jNGOPNHHCDA.FHIJJKLFAHG = LCHBIFICKIB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jNGOPNHHCDA, JJKNCOLEFOO);
	}

	public void HIEEPMPIBJD()
	{
		OPHPAFMEAEH.Clear();
		EAKOHCABGIC.Clear();
	}

	public EIIJGLMENCA KBOCGKEKJLM(uint IHCHOJFOAAJ)
	{
		if (OPHPAFMEAEH.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}
}
