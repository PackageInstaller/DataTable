using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class GMHPHGGHCAL : NNMDFGDHBIO
{
	[CompilerGenerated]
	private sealed class KNLKOHOJMCK
	{
		public NOIBENINIII entity;

		public GMHPHGGHCAL _003C_003E4__this;

		public KNLKOHOJMCK()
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

		internal void NIADNAKICII(MECPMNFJJNA newState, MECPMNFJJNA oldState)
		{
			if ((newState == MECPMNFJJNA.Dying || newState == MECPMNFJJNA.Dead) && !entity.HCGBDHCOGDF)
			{
				_003C_003E4__this.GINEGDPJIHK(entity);
			}
			entity.LCJGEJKPIFD?.KIAFNNOHBHN?.EOGOLICEBPL();
		}
	}

	public readonly global::OCKAAAOJGID<NOIBENINIII> CICOBFOOJHC = new global::OCKAAAOJGID<NOIBENINIII>();

	public readonly global::OCKAAAOJGID<NOIBENINIII> EJKHJBDFKPL = new global::OCKAAAOJGID<NOIBENINIII>();

	public readonly global::OCKAAAOJGID<NOIBENINIII> ALBOEOKJPNL = new global::OCKAAAOJGID<NOIBENINIII>();

	private HNHLLNGIMFK HIFBEHCNCGM;

	private uint BJDFAPOMPIH;

	private Dictionary<uint, HashSet<uint>> LAGOKHCAFIA;

	private Dictionary<uint, global::EGKIFDODHGM<MECPMNFJJNA, MECPMNFJJNA>> FLKFFKAMHNF;

	private Dictionary<GAOIAFMJJNA, HashSet<NOIBENINIII>> LJJPOPDLLND;

	private Dictionary<uint, NOIBENINIII> NJJJBJLFCFM;

	private List<NOIBENINIII> OJFEIHMELLL;

	private Queue<NOIBENINIII> PHFOGNGNNOI;

	private ICFICEGEMDK CEPKGPMILDO;

	private readonly List<NOIBENINIII> KDCDJJPBLBG = new List<NOIBENINIII>(64);

	private static readonly Vector3 EHOBDOLLDKP = Vector3.zero;

	private static readonly Vector2 EFNMGLIIKEM = new Vector2(4000f, 4000f);

	private const int GEAHEBOPAJE = 8;

	private const int FGHHNIKPDOO = 8;

	private uint CCCPHHMLKJK;

	private Dictionary<uint, NOIBENINIII> ILAEFKKLLJC;

	private Dictionary<uint, KFECHLDADKN> GCDIBACCAGH;

	public int DFDPLGGNLKG(uint DONIJOKCEHD)
	{
		if (DONIJOKCEHD == 0 || LAGOKHCAFIA == null)
		{
			return 0;
		}
		int num = 0;
		if (LAGOKHCAFIA.TryGetValue(DONIJOKCEHD, out var value))
		{
			foreach (uint item in value)
			{
				if (NJJJBJLFCFM.TryGetValue(item, out var value2) && value2.EFNIKCHMADF != null && !value2.EFNIKCHMADF.KHPDGHODMFO)
				{
					num++;
				}
			}
		}
		return num;
	}

	private void MJMOHDBKCDM(NOIBENINIII DKCCIKDMMLJ)
	{
		KNLKOHOJMCK CS_0024_003C_003E8__locals15 = new KNLKOHOJMCK();
		CS_0024_003C_003E8__locals15.entity = DKCCIKDMMLJ;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		if (CS_0024_003C_003E8__locals15.entity == null || CS_0024_003C_003E8__locals15.entity.EOOGFICNNAN != GAOIAFMJJNA.EnemyEntity || CS_0024_003C_003E8__locals15.entity.LCJGEJKPIFD == null || CS_0024_003C_003E8__locals15.entity.LCJGEJKPIFD.NIGNAOPNOIE == 0 || LAGOKHCAFIA == null)
		{
			return;
		}
		uint key = CS_0024_003C_003E8__locals15.entity.LCJGEJKPIFD.NIGNAOPNOIE;
		if (!LAGOKHCAFIA.TryGetValue(key, out var value))
		{
			value = new HashSet<uint>();
			LAGOKHCAFIA.Add(key, value);
		}
		value.Add(CS_0024_003C_003E8__locals15.entity.DECAHODEMEC);
		if (CS_0024_003C_003E8__locals15.entity.LJLGPNJMHOH == null || FLKFFKAMHNF == null)
		{
			return;
		}
		global::EGKIFDODHGM<MECPMNFJJNA, MECPMNFJJNA> eGKIFDODHGM = (MECPMNFJJNA newState, MECPMNFJJNA oldState) =>
		{
			if ((newState == MECPMNFJJNA.Dying || newState == MECPMNFJJNA.Dead) && !CS_0024_003C_003E8__locals15.entity.HCGBDHCOGDF)
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.GINEGDPJIHK(CS_0024_003C_003E8__locals15.entity);
			}
			CS_0024_003C_003E8__locals15.entity.LCJGEJKPIFD?.KIAFNNOHBHN?.EOGOLICEBPL();
		};
		FLKFFKAMHNF.set_Item(CS_0024_003C_003E8__locals15.entity.DECAHODEMEC, eGKIFDODHGM);
		CS_0024_003C_003E8__locals15.entity.LJLGPNJMHOH.JHAKFNILBNO.BKLNOBHICGJ(eGKIFDODHGM);
	}

	public bool LKOGPJGLDIF(GAOIAFMJJNA PAPJDGEPNMB, ref List<NOIBENINIII> PLDNADKNAIA, params OEKIFGPLMFM[] EGDBNFCGDDA)
	{
		if (LJJPOPDLLND.get_Item(PAPJDGEPNMB).Count == 0)
		{
			return false;
		}
		if (PLDNADKNAIA == null)
		{
			PLDNADKNAIA = new List<NOIBENINIII>(LJJPOPDLLND.get_Item(PAPJDGEPNMB).Count);
		}
		if (CEPKGPMILDO != null && EGDBNFCGDDA != null && EGDBNFCGDDA.Length != 0 && ICCBJFOJGAO(EGDBNFCGDDA, out var OEKBDIEELED, out var KKLLNAOJDIL))
		{
			KDCDJJPBLBG.Clear();
			CEPKGPMILDO.EHMPPDHGAEJ(OEKBDIEELED, KKLLNAOJDIL, KDCDJJPBLBG);
			for (int i = 0; i < KDCDJJPBLBG.Count; i++)
			{
				NOIBENINIII nOIBENINIII = KDCDJJPBLBG.get_Item(i);
				if (nOIBENINIII != null && nOIBENINIII.EOOGFICNNAN == PAPJDGEPNMB && IILNGGIJKCG(nOIBENINIII, EGDBNFCGDDA))
				{
					PLDNADKNAIA.Add(nOIBENINIII);
				}
			}
			return PLDNADKNAIA.Count > 0;
		}
		foreach (NOIBENINIII item in LJJPOPDLLND.get_Item(PAPJDGEPNMB))
		{
			if (EGDBNFCGDDA == null || EGDBNFCGDDA.Length == 0)
			{
				PLDNADKNAIA.Add(item);
			}
			else if (IILNGGIJKCG(item, EGDBNFCGDDA))
			{
				PLDNADKNAIA.Add(item);
			}
		}
		return PLDNADKNAIA.Count > 0;
	}

	public override void BIAFEHHDHEF()
	{
		HIFBEHCNCGM = new HNHLLNGIMFK();
		BJDFAPOMPIH = 0u;
		int num = 11;
		LJJPOPDLLND = new Dictionary<GAOIAFMJJNA, HashSet<NOIBENINIII>>(num);
		for (int i = 0; i < num; i++)
		{
			LJJPOPDLLND.Add((GAOIAFMJJNA)i, new HashSet<NOIBENINIII>());
		}
		NJJJBJLFCFM = new Dictionary<uint, NOIBENINIII>(256);
		ILAEFKKLLJC = new Dictionary<uint, NOIBENINIII>(256);
		GCDIBACCAGH = new Dictionary<uint, KFECHLDADKN>(16);
		LAGOKHCAFIA = new Dictionary<uint, HashSet<uint>>(16);
		FLKFFKAMHNF = new Dictionary<uint, global::EGKIFDODHGM<MECPMNFJJNA, MECPMNFJJNA>>(64);
		OJFEIHMELLL = new List<NOIBENINIII>(256);
		PHFOGNGNNOI = new Queue<NOIBENINIII>(16);
		CEPKGPMILDO = new ICFICEGEMDK(EHOBDOLLDKP, EFNMGLIIKEM, 8, 8);
	}

	private static bool MEGBBABOMNI(NOIBENINIII DKCCIKDMMLJ, out Vector3 OPADFCOKLIM)
	{
		if (DKCCIKDMMLJ != null && DKCCIKDMMLJ.COAJIAIFHLN != null)
		{
			OPADFCOKLIM = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI;
			return true;
		}
		OPADFCOKLIM = default;
		return false;
	}

	public void CNLPBBCAOFO(GAOIAFMJJNA PAPJDGEPNMB, ref HashSet<NOIBENINIII> FCCLKAPJDNH, bool GBDIEGOIIHH = true)
	{
		if (GBDIEGOIIHH)
		{
			FCCLKAPJDNH.Clear();
		}
		if (!LJJPOPDLLND.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return;
		}
		foreach (NOIBENINIII item in value)
		{
			FCCLKAPJDNH.Add(item);
		}
	}

	private void OMBAFHABLJJ(uint DONIJOKCEHD)
	{
		if (GCDIBACCAGH != null && DONIJOKCEHD != 0 && GCDIBACCAGH.TryGetValue(DONIJOKCEHD, out var value))
		{
			value.EOGOLICEBPL();
		}
	}

	private static bool ICCBJFOJGAO(OEKIFGPLMFM[] EGDBNFCGDDA, out Vector3 OEKBDIEELED, out float KKLLNAOJDIL)
	{
		for (int i = 0; i < EGDBNFCGDDA.Length; i++)
		{
			if (EGDBNFCGDDA[i] != null && EGDBNFCGDDA[i] is FPHGDKJCODL fPHGDKJCODL)
			{
				OEKBDIEELED = fPHGDKJCODL.LLNFIDOBHCG;
				KKLLNAOJDIL = fPHGDKJCODL.IOGPPMLPBDE;
				return true;
			}
		}
		OEKBDIEELED = default;
		KKLLNAOJDIL = 0f;
		return false;
	}

	public void CONEACGLEKC(KLEJAKJNEKA APNOCJCNMKF)
	{
	}

	private void JHLKBNDOIKE(NOIBENINIII DKCCIKDMMLJ)
	{
		try
		{
			OJFEIHMELLL.Remove(DKCCIKDMMLJ);
			bool flag = false;
			if (LJJPOPDLLND.TryGetValue(DKCCIKDMMLJ.EOOGFICNNAN, out var value))
			{
				flag = value.Remove(DKCCIKDMMLJ);
			}
			NJJJBJLFCFM.Remove(DKCCIKDMMLJ.DECAHODEMEC);
			CEPKGPMILDO?.BPHECINOEEH(DKCCIKDMMLJ.DECAHODEMEC);
			if (DKCCIKDMMLJ.EJNJEKKMDMC != 0)
			{
				ILAEFKKLLJC.Remove(DKCCIKDMMLJ.EJNJEKKMDMC);
			}
			BJPBKBCAALL(DKCCIKDMMLJ);
			if (!flag)
			{
				LoggerHelper.Error($"释放元素时发现不存在 logicEntity = {DKCCIKDMMLJ.DECAHODEMEC}");
			}
			ILJHDKHNLJC iLJHDKHNLJC = DKCCIKDMMLJ.LCJGEJKPIFD?.JNMLMFHIDBM;
			if (iLJHDKHNLJC != null && iLJHDKHNLJC.FABFCJJJIHG)
			{
				OMBAFHABLJJ(iLJHDKHNLJC.KCIPJFKDOHH);
			}
			EJKHJBDFKPL.KPOBJBNKLJP(DKCCIKDMMLJ);
			DKCCIKDMMLJ.GCOIBHGFMOC();
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	public NOIBENINIII HPMADJIBNFD(GAOIAFMJJNA PAPJDGEPNMB, IPGGHNDFEAO JKLAMMCFAPA, params AEFLOOLGNPD[] NGDGGFHJOBH)
	{
		uint num = JKLAMMCFAPA?.DECAHODEMEC ?? 0;
		if (num == 0)
		{
			num = CFJFMBIIPMN(0u);
		}
		NOIBENINIII nOIBENINIII = FCADPJACLIC(num);
		if (nOIBENINIII != null)
		{
			return nOIBENINIII;
		}
		NOIBENINIII nOIBENINIII2 = HIFBEHCNCGM.BBFDDONONDH(num, PAPJDGEPNMB, JKLAMMCFAPA);
		LJJPOPDLLND.get_Item(PAPJDGEPNMB).Add(nOIBENINIII2);
		NJJJBJLFCFM.set_Item(nOIBENINIII2.DECAHODEMEC, nOIBENINIII2);
		if (nOIBENINIII2.EJNJEKKMDMC != 0)
		{
			ILAEFKKLLJC.set_Item(nOIBENINIII2.EJNJEKKMDMC, nOIBENINIII2);
		}
		OJFEIHMELLL.Add(nOIBENINIII2);
		if (MEGBBABOMNI(nOIBENINIII2, out var OPADFCOKLIM))
		{
			CEPKGPMILDO?.LANOHJBHLHJ(nOIBENINIII2.DECAHODEMEC, nOIBENINIII2, OPADFCOKLIM);
		}
		MJMOHDBKCDM(nOIBENINIII2);
		HIFBEHCNCGM.FOIOFDDJFAP(nOIBENINIII2, JKLAMMCFAPA, NGDGGFHJOBH);
		CICOBFOOJHC.KPOBJBNKLJP(nOIBENINIII2);
		return nOIBENINIII2;
	}

	public KFECHLDADKN CBAHICCCFFH(uint DONIJOKCEHD, ILJHDKHNLJC AMFKDBCCHIE)
	{
		if (GCDIBACCAGH == null || DONIJOKCEHD == 0)
		{
			return null;
		}
		if (!GCDIBACCAGH.TryGetValue(DONIJOKCEHD, out var value))
		{
			value = new KFECHLDADKN();
			value.LPGHBBNLIFA(DONIJOKCEHD, AMFKDBCCHIE);
			GCDIBACCAGH.Add(DONIJOKCEHD, value);
		}
		value.EOGOLICEBPL();
		return value;
	}

	public NOIBENINIII EGBCBDMBDLM(uint FJLPDJOIEAI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3753525100598075184L;
		/*Error near IL_000b: Read out of bounds.*/;
	}

	public void ICNDDAOJPIE(uint MKCJOCBBDMM, FJHMJGIKANJ EKAAHCCKKML = FJHMJGIKANJ.None)
	{
		if (ILAEFKKLLJC.TryGetValue(MKCJOCBBDMM, out var value))
		{
			value.KLMOIHHMJPF(EKAAHCCKKML);
			CKIHJOGKLMO(value);
			KDKGEIJDIAG(value);
		}
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		if (OJFEIHMELLL == null || PHFOGNGNNOI == null)
		{
			return;
		}
		int i = 0;
		for (int count = OJFEIHMELLL.Count; i < count; i++)
		{
			NOIBENINIII nOIBENINIII = OJFEIHMELLL.get_Item(i);
			if (nOIBENINIII == null)
			{
				continue;
			}
			try
			{
				if (nOIBENINIII.NOKINELJHBP() && !nOIBENINIII.BINOPALHLCI)
				{
					PHFOGNGNNOI.Enqueue(nOIBENINIII);
				}
			}
			catch (Exception ex)
			{
				NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
			}
		}
		if (CEPKGPMILDO != null)
		{
			int j = 0;
			for (int count2 = OJFEIHMELLL.Count; j < count2; j++)
			{
				NOIBENINIII nOIBENINIII2 = OJFEIHMELLL.get_Item(j);
				if (nOIBENINIII2 != null && MEGBBABOMNI(nOIBENINIII2, out var OPADFCOKLIM))
				{
					CEPKGPMILDO.Update(nOIBENINIII2.DECAHODEMEC, OPADFCOKLIM);
				}
			}
		}
		while (PHFOGNGNNOI.Count > 0)
		{
			NOIBENINIII dKCCIKDMMLJ = PHFOGNGNNOI.Dequeue();
			JHLKBNDOIKE(dKCCIKDMMLJ);
		}
	}

	public uint CFJFMBIIPMN(uint IICKODNGGFA)
	{
		if (IICKODNGGFA != 0)
		{
			if (IICKODNGGFA > BJDFAPOMPIH)
			{
				BJDFAPOMPIH = IICKODNGGFA;
			}
			return IICKODNGGFA;
		}
		BJDFAPOMPIH++;
		return BJDFAPOMPIH;
	}

	public override void DMACILDKJIL()
	{
	}

	private static bool IILNGGIJKCG(NOIBENINIII DKCCIKDMMLJ, OEKIFGPLMFM[] EGDBNFCGDDA)
	{
		for (int i = 0; i < EGDBNFCGDDA.Length; i++)
		{
			if (EGDBNFCGDDA[i] != null && !EGDBNFCGDDA[i].IFFPPDILBLP(DKCCIKDMMLJ))
			{
				return false;
			}
		}
		return true;
	}

	public KLEJAKJNEKA ILKKDEBIIBN(NOIBENINIII IAFKOFHBCBI)
	{
		KLEJAKJNEKA kLEJAKJNEKA = new KLEJAKJNEKA(IAFKOFHBCBI);
		CCCPHHMLKJK++;
		kLEJAKJNEKA.ENFDHFMONIK(CCCPHHMLKJK);
		return kLEJAKJNEKA;
	}

	private void CKIHJOGKLMO(NOIBENINIII DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ != null && !DKCCIKDMMLJ.BINOPALHLCI && (DKCCIKDMMLJ.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity || DKCCIKDMMLJ.EOOGFICNNAN == GAOIAFMJJNA.UnitCharacter) && DKCCIKDMMLJ.KHADJFMKDMC && DKCCIKDMMLJ.HPMHAMDGPII?.JMPFMEIHELG != null && DKCCIKDMMLJ.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB("Alive"))
		{
			DKCCIKDMMLJ.HPMHAMDGPII.MLNNMAKANOF();
		}
	}

	private void GINEGDPJIHK(NOIBENINIII DKCCIKDMMLJ)
	{
		uint num = DKCCIKDMMLJ?.LCJGEJKPIFD?.NIGNAOPNOIE ?? 0;
		if (num != 0 && LAGOKHCAFIA != null && LAGOKHCAFIA.TryGetValue(num, out var value))
		{
			value.Remove(DKCCIKDMMLJ.DECAHODEMEC);
			if (value.Count == 0)
			{
				LAGOKHCAFIA.Remove(num);
			}
		}
	}

	public NOIBENINIII FCADPJACLIC(uint BELEJMIPJMO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3753525100598075184L;
		/*Error near IL_000b: Read out of bounds.*/;
	}

	public void ONEDDNAALEG(NOIBENINIII DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ != null)
		{
			ALBOEOKJPNL.KPOBJBNKLJP(DKCCIKDMMLJ);
		}
	}

	public void KDKGEIJDIAG(uint BELEJMIPJMO)
	{
		if (DJMEEGOCCGL(BELEJMIPJMO, out var DKCCIKDMMLJ))
		{
			KDKGEIJDIAG(DKCCIKDMMLJ);
		}
		else
		{
			LoggerHelper.Error($"删除元素时发现不存在 instanceId = {BELEJMIPJMO}");
		}
	}

	public bool DJMEEGOCCGL(uint BELEJMIPJMO, out NOIBENINIII DKCCIKDMMLJ)
	{
		DKCCIKDMMLJ = null;
		if (NJJJBJLFCFM != null)
		{
			return NJJJBJLFCFM.TryGetValue(BELEJMIPJMO, out DKCCIKDMMLJ);
		}
		return false;
	}

	public override void HFDIIEGCJFF()
	{
		if (PHFOGNGNNOI != null)
		{
			while (PHFOGNGNNOI.Count > 0)
			{
				NOIBENINIII dKCCIKDMMLJ = PHFOGNGNNOI.Dequeue();
				JHLKBNDOIKE(dKCCIKDMMLJ);
			}
			PHFOGNGNNOI = null;
		}
		if (OJFEIHMELLL != null)
		{
			for (int num = OJFEIHMELLL.Count - 1; num >= 0; num--)
			{
				JHLKBNDOIKE(OJFEIHMELLL.get_Item(num));
			}
			OJFEIHMELLL.Clear();
			OJFEIHMELLL = null;
		}
		HIFBEHCNCGM?.GCOIBHGFMOC();
		HIFBEHCNCGM = null;
		if (LJJPOPDLLND != null)
		{
			foreach (HashSet<NOIBENINIII> value in LJJPOPDLLND.Values)
			{
				value.Clear();
			}
			LJJPOPDLLND.Clear();
			LJJPOPDLLND = null;
		}
		NJJJBJLFCFM?.Clear();
		NJJJBJLFCFM = null;
		ILAEFKKLLJC?.Clear();
		ILAEFKKLLJC = null;
		GCDIBACCAGH?.Clear();
		GCDIBACCAGH = null;
		LAGOKHCAFIA?.Clear();
		LAGOKHCAFIA = null;
		FLKFFKAMHNF?.Clear();
		FLKFFKAMHNF = null;
		CEPKGPMILDO?.NIJCKENBIHJ();
		CEPKGPMILDO = null;
		CICOBFOOJHC.CLKGDNFMIEO();
		EJKHJBDFKPL.CLKGDNFMIEO();
		ALBOEOKJPNL.CLKGDNFMIEO();
	}

	public bool LKOGPJGLDIF(HashSet<GAOIAFMJJNA> NMCHHCKKFKA, ref List<NOIBENINIII> PLDNADKNAIA, params OEKIFGPLMFM[] EGDBNFCGDDA)
	{
		foreach (GAOIAFMJJNA item in NMCHHCKKFKA)
		{
			LKOGPJGLDIF(item, ref PLDNADKNAIA, EGDBNFCGDDA);
		}
		if (PLDNADKNAIA != null)
		{
			return PLDNADKNAIA.Count > 0;
		}
		return false;
	}

	private void BJPBKBCAALL(NOIBENINIII DKCCIKDMMLJ)
	{
		GINEGDPJIHK(DKCCIKDMMLJ);
		if (DKCCIKDMMLJ?.LJLGPNJMHOH != null && FLKFFKAMHNF != null && FLKFFKAMHNF.TryGetValue(DKCCIKDMMLJ.DECAHODEMEC, out var value))
		{
			DKCCIKDMMLJ.LJLGPNJMHOH.JHAKFNILBNO.MODICEEOPPK(value);
			FLKFFKAMHNF.Remove(DKCCIKDMMLJ.DECAHODEMEC);
		}
	}

	public bool NJNAICOMIBM(uint MKCJOCBBDMM, out NOIBENINIII DKCCIKDMMLJ)
	{
		DKCCIKDMMLJ = null;
		if (ILAEFKKLLJC != null)
		{
			return ILAEFKKLLJC.TryGetValue(MKCJOCBBDMM, out DKCCIKDMMLJ);
		}
		return false;
	}

	public void KDKGEIJDIAG(NOIBENINIII DKCCIKDMMLJ, bool KOIOGLNOFPH = false)
	{
		try
		{
			if (DKCCIKDMMLJ != null)
			{
				DKCCIKDMMLJ.PIMPCMDDBCA();
				DKCCIKDMMLJ.PCEENLDJAOB = true;
				if (KOIOGLNOFPH)
				{
					DKCCIKDMMLJ.CLGIGBJFFBF = true;
				}
				if (DKCCIKDMMLJ.EOOGFICNNAN == GAOIAFMJJNA.NpcEntity)
				{
					DKCCIKDMMLJ.HFPBLLKMPLC?.JKHKOKJMJBK(IJGFEIPLPLK: false);
				}
				DMAIBPDOCDD.OHHLCBNLLHK.FGKAGCBOBBG(DKCCIKDMMLJ.EJNJEKKMDMC);
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}
}
