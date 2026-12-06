using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class MHKKEJFMAOI : Singleton<MHKKEJFMAOI>
{
	[CompilerGenerated]
	private sealed class HFNCEGEAJOD
	{
		public int pos;

		internal bool FKJJLOPBEII(GBCMAJFDKEH.DOMPOBKPHAB r)
		{
			if (pos <= 0)
			{
				return r.AJEOHJEAIAB;
			}
			if (r.AJEOHJEAIAB)
			{
				return r.AMNEKENGEIN.NFFKJPBFJEF == pos;
			}
			return false;
		}

		public HFNCEGEAJOD()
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
	private sealed class LMJFOENLODH
	{
		public LGKMAACCKOO itemType;

		public LMJFOENLODH()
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

		internal bool MJIKDOPJNCM(GBCMAJFDKEH.DOMPOBKPHAB r)
		{
			if (r.PJMGEALAMOG)
			{
				return r.HLBEMDFFEFE.PAPJDGEPNMB == (int)itemType;
			}
			return false;
		}
	}

	public uint PHEMLMMBLGG;

	public MapField<uint, DGPADCCEAIN> FOJLJJOJIEB = new MapField<uint, DGPADCCEAIN>();

	public MapField<uint, uint> PHLMOMKOHOP = new MapField<uint, uint>();

	public RepeatedField<ulong> EHIMOLLOEJN = new RepeatedField<ulong>();

	public RepeatedField<CKNBAEMJBAB> CBPLIEPFIFL = new RepeatedField<CKNBAEMJBAB>();

	private List<GBCMAJFDKEH.DOMPOBKPHAB> GNNPIKNMENH;

	private Dictionary<uint, uint> HLGFHCMKCGP = new Dictionary<uint, uint>();

	private Dictionary<uint, uint> BMBEJDFIECD = new Dictionary<uint, uint>();

	public APFCNDMIIBI HOMHAIGKDNA;

	public List<KLKAEDIJJHO> NPKFDJFFHDC = new List<KLKAEDIJJHO>();

	private PKOEILPGBFO EACJNIAFCNF;

	public uint JECFMKMMOIE;

	private PICDFLDFDMD KMDOKCCBJJD;

	public uint CKMFCNBFPLB;

	public uint[] PPHMMELJJGF = new uint[4];

	private uint NJJEMCMAGFN;

	public int LDGEPHGMHPJ;

	private Dictionary<uint, Dictionary<uint, RepeatedField<AOGHKBBKKJA.NFJBICJFHHL.EEAKBMMINMB>>> OPACLNMEBHG = new Dictionary<uint, Dictionary<uint, RepeatedField<AOGHKBBKKJA.NFJBICJFHHL.EEAKBMMINMB>>>();

	private Dictionary<uint, Dictionary<uint, RepeatedField<AOGHKBBKKJA.NFJBICJFHHL.EEAKBMMINMB>>> BDMIGLMAONM = new Dictionary<uint, Dictionary<uint, RepeatedField<AOGHKBBKKJA.NFJBICJFHHL.EEAKBMMINMB>>>();

	private Dictionary<uint, EKMDAFPJNFC> ECDEHKHLHBA = new Dictionary<uint, EKMDAFPJNFC>();

	[CompilerGenerated]
	private uint OAEGMFJJOLJ__BackingField;

	[CompilerGenerated]
	private uint BNADKONLAOJ__BackingField;

	public uint OCFHIJNPJPC => DMAIBPDOCDD.BNNAOFANOEO.JIIPEPEMJPO;

	public uint OFLLGDEPLDD
	{
		[CompilerGenerated]
		get
		{
			return OAEGMFJJOLJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OAEGMFJJOLJ__BackingField = value;
		}
	}

	public uint BCDCKBCAAEM
	{
		[CompilerGenerated]
		get
		{
			return BNADKONLAOJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BNADKONLAOJ__BackingField = value;
		}
	}

	public HKMLENGALDP NBNOLKHAMMA(uint AILLJFKNAEJ, uint FPFGDLHHJLN)
	{
		uint key = PHEMLMMBLGG;
		if (AILLJFKNAEJ != 0)
		{
			key = AILLJFKNAEJ;
		}
		HKMLENGALDP result = null;
		if (FOJLJJOJIEB.ContainsKey(key))
		{
			int index = (int)(LKPKEOCIFAI.PEPCCOEBBDG.GetDataById(FPFGDLHHJLN).GKKGIDAEMFK - 1);
			MapField<uint, HKMLENGALDP> mapField = FOJLJJOJIEB[key].GNGFOOLAGLF[index].JBPDIDKHCFN;
			if (mapField.ContainsKey(FPFGDLHHJLN))
			{
				result = mapField[FPFGDLHHJLN];
			}
		}
		return result;
	}

	public void BKFEDGNKCAO(uint FFEBOIDNBHD, uint MMKGADMBFAA, uint[] NMADCNHILHG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PJIPOBCHHNM pJIPOBCHHNM = new PJIPOBCHHNM();
		pJIPOBCHHNM.BJJDGJBHGNC = FFEBOIDNBHD;
		pJIPOBCHHNM.IFGDPOMAJAG = MMKGADMBFAA;
		foreach (uint item in NMADCNHILHG)
		{
			pJIPOBCHHNM.DMLJAMJDABL.Add(item);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pJIPOBCHHNM, JJKNCOLEFOO);
	}

	private void OAIBLMAIMJK(CBODFOLEIPG FJIJPJEHALB)
	{
		GNNPIKNMENH = new List<GBCMAJFDKEH.DOMPOBKPHAB>();
		GNNPIKNMENH = ((IEnumerable<CCPFEBAFIBB>)FJIJPJEHALB.HJPKPEDKABM.ILPHFBAEMLG.Values).Select((Func<CCPFEBAFIBB, GBCMAJFDKEH.DOMPOBKPHAB>)((CCPFEBAFIBB v) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		})).ToList();
		foreach (KeyValuePair<uint, uint> item in FJIJPJEHALB.HJPKPEDKABM.AINLKIFCIBG)
		{
			GBCMAJFDKEH.DOMPOBKPHAB aNDADMGLADH = new GBCMAJFDKEH.DOMPOBKPHAB(item.Key, item.Value);
			JIDJMOPIPHH(LKPKEOCIFAI.FNDKCHDODEH.KCJABDODGHM, aNDADMGLADH, GNNPIKNMENH);
		}
		for (int num = 0; num < GNNPIKNMENH.Count; num++)
		{
			GNNPIKNMENH.get_Item(num).COACHGFPJNP = num;
		}
	}

	private void ELEFPIEJFCH(GHNDONOIBPC FJIJPJEHALB)
	{
		HKMLENGALDP hKMLENGALDP = Singleton<MHKKEJFMAOI>.Instance.NBNOLKHAMMA(0u, FJIJPJEHALB.NIGNAOPNOIE);
		if (hKMLENGALDP != null)
		{
			hKMLENGALDP.OFCHBADIANN = HKMLENGALDP.OINPHNMNGOH.IKOGIEFPMCI.None;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1100020u, 2, FJIJPJEHALB.NIGNAOPNOIE);
	}

	public long ALGCCODPNHA(uint BJHIGAPDGBP)
	{
		return Singleton<OILGONAIODM>.Instance.JELBLAHCHAI(BJHIGAPDGBP);
	}

	public bool LBNJLGONDME(uint JIIPEPEMJPO, uint OPKGGMEDAML)
	{
		return KILMLKCBDLL(JIIPEPEMJPO)?.Contains(OPKGGMEDAML) ?? false;
	}

	public void MJCPHNHHFOA(List<GBCMAJFDKEH.DOMPOBKPHAB> JPFCMHEDDEJ, int JDEEMBCEAJJ, bool OFLGPAKGKCC = false)
	{
		if (OFLGPAKGKCC)
		{
			switch (JDEEMBCEAJJ)
			{
			case 1:
				JPFCMHEDDEJ.Sort((GBCMAJFDKEH.DOMPOBKPHAB a, GBCMAJFDKEH.DOMPOBKPHAB b) =>
				{
					if (a.NPDJFIGJMEE > b.NPDJFIGJMEE)
					{
						return 1;
					}
					return (a.NPDJFIGJMEE != b.NPDJFIGJMEE) ? (-1) : 0;
				});
				break;
			case 2:
				JPFCMHEDDEJ.Sort((GBCMAJFDKEH.DOMPOBKPHAB a, GBCMAJFDKEH.DOMPOBKPHAB b) =>
				{
					if (a.OAFEHLHNOHJ > b.OAFEHLHNOHJ)
					{
						return 1;
					}
					return (a.OAFEHLHNOHJ != b.OAFEHLHNOHJ) ? (-1) : 0;
				});
				break;
			}
			return;
		}
		switch (JDEEMBCEAJJ)
		{
		case 1:
			JPFCMHEDDEJ.Sort((GBCMAJFDKEH.DOMPOBKPHAB a, GBCMAJFDKEH.DOMPOBKPHAB b) =>
			{
				if (a.NPDJFIGJMEE < b.NPDJFIGJMEE)
				{
					return 1;
				}
				return (a.NPDJFIGJMEE != b.NPDJFIGJMEE) ? (-1) : 0;
			});
			break;
		case 2:
			JPFCMHEDDEJ.Sort((GBCMAJFDKEH.DOMPOBKPHAB a, GBCMAJFDKEH.DOMPOBKPHAB b) =>
			{
				if (a.OAFEHLHNOHJ < b.OAFEHLHNOHJ)
				{
					return 1;
				}
				return (a.OAFEHLHNOHJ != b.OAFEHLHNOHJ) ? (-1) : 0;
			});
			break;
		}
	}

	private void GGLGNCFNNEP(MAOBEPCCOKN IHIJNGMLPPK)
	{
		OFLLGDEPLDD = IHIJNGMLPPK.OFLLGDEPLDD;
		BCDCKBCAAEM = IHIJNGMLPPK.BCDCKBCAAEM;
		Singleton<PLNBFFABBEE>.Instance.OGNLIGBOJNM();
		Singleton<MessageSystemEx>.Instance.SendMessage(110070u, null);
	}

	public RepeatedField<uint> KILMLKCBDLL(uint JIIPEPEMJPO)
	{
		if (ECDEHKHLHBA.TryGetValue(JIIPEPEMJPO, out var value))
		{
			return value.DJGHNDKLBGN;
		}
		return null;
	}

	public AJKNCHEJGEA BHILNPFACFH(Action<object> LBMGENDDBAI)
	{
		KOBPNDINKPM dataById = LKPKEOCIFAI.GCDAELJBFOJ.GetDataById(1001L);
		if (dataById == null)
		{
			return null;
		}
		long num = dataById.OLHCEDOOEKK;
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		return Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num - num2 + 1, LBMGENDDBAI);
	}

	private void IAFMDMDABGC(ACGDOCIKEGC FJIJPJEHALB)
	{
		int index = (int)(FJIJPJEHALB.NLCEOGLCJCH - 1);
		DGPADCCEAIN dGPADCCEAIN = Singleton<MHKKEJFMAOI>.Instance.AEGJNOHJDNK(FJIJPJEHALB.OIOGIAAKIGN);
		if (dGPADCCEAIN != null)
		{
			dGPADCCEAIN.GNGFOOLAGLF[index] = FJIJPJEHALB.JBPDIDKHCFN;
		}
	}

	public RepeatedField<uint> PEPPEPMEKCP(uint JIIPEPEMJPO)
	{
		if (ECDEHKHLHBA.TryGetValue(JIIPEPEMJPO, out var value))
		{
			return value.ECFHAPCIIDG;
		}
		return null;
	}

	public void CKIICLHDOPB(List<uint> ILKJMAPKMNH = null, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NKNMKAMJGPF nKNMKAMJGPF = new NKNMKAMJGPF();
		if (ILKJMAPKMNH != null)
		{
			for (int i = 0; i < ILKJMAPKMNH.Count; i++)
			{
				nKNMKAMJGPF.OBABGIKACIM.Add(ILKJMAPKMNH.get_Item(i));
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nKNMKAMJGPF, JJKNCOLEFOO);
	}

	private void LKBOIDGNIDF(MIHDIAOMCHB FJIJPJEHALB)
	{
		int index = (int)(LKPKEOCIFAI.PEPCCOEBBDG.GetDataById(FJIJPJEHALB.ACKBJCHJADL.BJHIGAPDGBP).GKKGIDAEMFK - 1);
		DGPADCCEAIN dGPADCCEAIN = Singleton<MHKKEJFMAOI>.Instance.AEGJNOHJDNK(1001u);
		if (dGPADCCEAIN != null)
		{
			dGPADCCEAIN.GNGFOOLAGLF[index].JBPDIDKHCFN[FJIJPJEHALB.ACKBJCHJADL.BJHIGAPDGBP] = FJIJPJEHALB.ACKBJCHJADL;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1100020u, 5, FJIJPJEHALB);
	}

	public bool AOMGEDDLBAC(uint LOCHDIPNMPA)
	{
		long num = long.MaxValue;
		long num2 = Singleton<OILGONAIODM>.Instance.JELBLAHCHAI(LOCHDIPNMPA);
		if (num2 != 0L)
		{
			num = num2;
		}
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= num;
	}

	public int IKMDHLJFNCA(uint JIIPEPEMJPO, uint IOIIHKILKEP = 0u)
	{
		int result = 0;
		if (ECDEHKHLHBA.TryGetValue(JIIPEPEMJPO, out var value))
		{
			switch (IOIIHKILKEP)
			{
			case 0u:
				result = value.ICMPFBFOLNH.Count + value.ODFNLHLADIC.Count + value.MJIKNOAJBJG.Count;
				break;
			case 1u:
				result = value.ICMPFBFOLNH.Count;
				break;
			case 2u:
				result = value.ODFNLHLADIC.Count;
				break;
			case 3u:
				result = value.MJIKNOAJBJG.Count;
				break;
			}
		}
		return result;
	}

	public void BCFPBHNMAOC()
	{
	}

	public List<HKMLENGALDP> KPLJKHKLPNJ()
	{
		_ = PHEMLMMBLGG;
		List<HKMLENGALDP> list = new List<HKMLENGALDP>();
		foreach (KeyValuePair<uint, DGPADCCEAIN> item in FOJLJJOJIEB)
		{
			for (int i = 0; i < item.Value.GNGFOOLAGLF.Count; i++)
			{
				foreach (KeyValuePair<uint, HKMLENGALDP> item2 in item.Value.GNGFOOLAGLF[i].JBPDIDKHCFN)
				{
					if (item2.Value.OFCHBADIANN == HKMLENGALDP.OINPHNMNGOH.IKOGIEFPMCI.Doing)
					{
						list.Add(item2.Value);
					}
				}
			}
		}
		return list;
	}

	public bool AONLLADBCJL(uint FFEBOIDNBHD)
	{
		return true;
	}

	public void HDPNBBAJCMG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KJIMEJGPLGG dKMPBDOFJNA = new KJIMEJGPLGG();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private List<GBCMAJFDKEH.DOMPOBKPHAB> MLAAGEANNOM(LGKMAACCKOO CDIPFANGEPI, int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		LMJFOENLODH CS_0024_003C_003E8__locals2 = new LMJFOENLODH();
		CS_0024_003C_003E8__locals2.itemType = CDIPFANGEPI;
		return JPCBKJNKKCL(GNNPIKNMENH.Where((GBCMAJFDKEH.DOMPOBKPHAB r) => r.PJMGEALAMOG && r.HLBEMDFFEFE.PAPJDGEPNMB == (int)CS_0024_003C_003E8__locals2.itemType), HOIDOONBHGG, FDBFDGGMCBG);
	}

	public void HADNGEPCBGI(uint JFDBEBMJNEE, uint DOIGOCDGIPI)
	{
		if (JFDBEBMJNEE < PPHMMELJJGF.Length)
		{
			PPHMMELJJGF[JFDBEBMJNEE] = DOIGOCDGIPI;
		}
	}

	public List<GBCMAJFDKEH.DOMPOBKPHAB> IFBJAODHJNH(int PAPJDGEPNMB, int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		return ((GBCMAJFDKEH.HFDGGICDOLE)PAPJDGEPNMB) switch
		{
			GBCMAJFDKEH.HFDGGICDOLE.Equip => BPJPIPFCNDB(HOIDOONBHGG, FDBFDGGMCBG), 
			GBCMAJFDKEH.HFDGGICDOLE.Cure => MLAAGEANNOM(LGKMAACCKOO.DarkzoneCure, HOIDOONBHGG, FDBFDGGMCBG), 
			GBCMAJFDKEH.HFDGGICDOLE.Resource => MLAAGEANNOM(LGKMAACCKOO.DarkzoneResource, HOIDOONBHGG, FDBFDGGMCBG), 
			_ => null, 
		};
	}

	public List<KHLHEMECDPM> IHODLPDNBFM(int LCHEENAAGGA)
	{
		List<KHLHEMECDPM> list = new List<KHLHEMECDPM>();
		foreach (uint item in LKPKEOCIFAI.KLIAADNFOLL.GetDataById(LCHEENAAGGA).BJHIGAPDGBP)
		{
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(item);
			list.Add(dataById);
		}
		return list;
	}

	public Vector2[] AJDLEFPACLF(Vector2 IELCECJECBE, Vector2 LLMIPOFIFOC)
	{
		Vector2 vector = IELCECJECBE + LLMIPOFIFOC;
		vector = new Vector3(vector.x * 0.1f + 10f, vector.y * 0.5f + 100f);
		float num = 30f;
		Vector2[] array = new Vector2[(int)num];
		for (int i = 1; (float)i <= num; i++)
		{
			float gIANBBJADPH = (float)i / num;
			array[i - 1] = AIONBMIFEPG(IELCECJECBE, vector, LLMIPOFIFOC, gIANBBJADPH);
		}
		return array;
	}

	private List<GBCMAJFDKEH.DOMPOBKPHAB> BPJPIPFCNDB(int HOIDOONBHGG, bool FDBFDGGMCBG, int HIBJHKBGELE = -1, int GONKOPFNBMB = 4, bool ONCLJEDEJPE = true)
	{
		HFNCEGEAJOD CS_0024_003C_003E8__locals3 = new HFNCEGEAJOD();
		CS_0024_003C_003E8__locals3.pos = HIBJHKBGELE;
		return JPCBKJNKKCL(GNNPIKNMENH.Where((GBCMAJFDKEH.DOMPOBKPHAB r) =>
		{
			if (CS_0024_003C_003E8__locals3.pos <= 0)
			{
				return r.AJEOHJEAIAB;
			}
			return r.AJEOHJEAIAB && r.AMNEKENGEIN.NFFKJPBFJEF == CS_0024_003C_003E8__locals3.pos;
		}), HOIDOONBHGG, FDBFDGGMCBG);
	}

	private void CCGHJPGOBGA(OEEGHMANAOB FJIJPJEHALB)
	{
	}

	private void JIDJMOPIPHH(uint HIOLAOAHEHF, GBCMAJFDKEH.DOMPOBKPHAB ANDADMGLADH, List<GBCMAJFDKEH.DOMPOBKPHAB> BHPNAHLMIHE)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_0007: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ == /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (byte)/*Error near IL_0015: Stack underflow*/;
		/*Error near IL_0015: Invalid metadata token for ldtoken instruction.*/;
	}

	public void KDNNPJAHDHL(uint CLJKOPMDEHI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PLAKKCAIDHL pLAKKCAIDHL = new PLAKKCAIDHL();
		for (int i = 0; i < EHIMOLLOEJN.Count; i++)
		{
			pLAKKCAIDHL.ILPHFBAEMLG.Add(EHIMOLLOEJN[i]);
		}
		pLAKKCAIDHL.OIOGIAAKIGN = CLJKOPMDEHI;
		for (int j = 0; j < CBPLIEPFIFL.Count; j++)
		{
			pLAKKCAIDHL.AINLKIFCIBG.Add(CBPLIEPFIFL[j]);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pLAKKCAIDHL, JJKNCOLEFOO);
	}

	public int OEOLABJEDBJ(uint JIIPEPEMJPO, uint IOIIHKILKEP = 0u)
	{
		MKEDHCHFELN mKEDHCHFELN = null;
		if (IOIIHKILKEP != 0)
		{
			mKEDHCHFELN = LKPKEOCIFAI.EDPLOJPMEMJ.GetDataById(JIIPEPEMJPO);
		}
		int result = 0;
		switch (IOIIHKILKEP)
		{
		case 0u:
			result = JCHMADCPDEN(JIIPEPEMJPO);
			break;
		case 1u:
			result = mKEDHCHFELN?.CANAPEBJCLG.Count ?? 0;
			break;
		case 2u:
			result = mKEDHCHFELN?.DLDOEMBLAMD.Count ?? 0;
			break;
		case 3u:
			result = mKEDHCHFELN?.ECGHCMKBNAP.Count ?? 0;
			break;
		}
		return result;
	}

	private void PGJJHFPENAJ(DKLNNFGGLFD IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(110071u, IHIJNGMLPPK.BGOBEEDFHOL.ToList());
	}

	public void MCGJNHELIFP(int JFDBEBMJNEE)
	{
		GNNPIKNMENH.RemoveAt(JFDBEBMJNEE);
		for (int i = 0; i < GNNPIKNMENH.Count; i++)
		{
			GNNPIKNMENH.get_Item(i).COACHGFPJNP = i;
		}
	}

	private void DGPPLIEEENA(GNHJIKIOPIA FJIJPJEHALB)
	{
		HOMHAIGKDNA = FJIJPJEHALB.ACKBJCHJADL;
	}

	public void NAIDCCHDHMC()
	{
		CKMFCNBFPLB = 0u;
		JECFMKMMOIE = 0u;
		KMDOKCCBJJD = null;
		EACJNIAFCNF = null;
		OPACLNMEBHG.Clear();
		BDMIGLMAONM.Clear();
		PPHMMELJJGF = new uint[4];
	}

	public bool PEACJCCNJHB(uint PFBJKALFJCM, uint MBKFGKEGDKO, uint NNABKFKCLGO)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void HGIFMBFCHJB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MJPMJEDHOAO dKMPBDOFJNA = new MJPMJEDHOAO();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void AHJOBHBNENK(JNFILGPBKKO FJIJPJEHALB)
	{
		DGPADCCEAIN dGPADCCEAIN = Singleton<MHKKEJFMAOI>.Instance.AEGJNOHJDNK(FJIJPJEHALB.OIOGIAAKIGN);
		if (dGPADCCEAIN != null)
		{
			dGPADCCEAIN.OJOKKLLBDIH = FJIJPJEHALB.OJOKKLLBDIH;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1100020u, 3, FJIJPJEHALB);
	}

	private void NKIBDFPCONP(OEFKMBBOKGD FJIJPJEHALB)
	{
		NPKFDJFFHDC = FJIJPJEHALB.DBGNBONIJGO.ToList();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NKLHFINLLMM>(AFKDMDMGOAJ.MsgScDarkZoneSystem, HLPAAKAECOE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OEFKMBBOKGD>(AFKDMDMGOAJ.MsgScDarkZoneDropGoodsRefresh, NKIBDFPCONP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OLONBHBJMIH>(AFKDMDMGOAJ.MsgScDarkZoneNpcFavorUpdate, MOGEAIHCIGB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CBODFOLEIPG>(AFKDMDMGOAJ.MsgScDarkZoneStorage, OAIBLMAIMJK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GNHJIKIOPIA>(AFKDMDMGOAJ.MsgScDarkZoneSeriesQuestRefresh, DGPPLIEEENA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OEEGHMANAOB>(AFKDMDMGOAJ.MsgScDarkZoneNewEquip, CCGHJPGOBGA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MAOBEPCCOKN>(AFKDMDMGOAJ.MsgScDarkZoneExploreInfo, GGLGNCFNNEP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DKLNNFGGLFD>(AFKDMDMGOAJ.MsgScDarkZoneExploreRaid, PGJJHFPENAJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JMKEGCDJBFD>(AFKDMDMGOAJ.MsgScDarkZoneEndlessRaid, OCFDFKNAGOC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GAMMBCDICFF>(AFKDMDMGOAJ.MsgScDarkZoneEndlessWish, NAKOAOHEJIG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ENEKMHODBFD>(AFKDMDMGOAJ.MsgScDarkZoneQuestModeInfo, OIKMKJDOALC);
	}

	public int LKEHGBEMCPB(uint JIIPEPEMJPO, uint IOIIHKILKEP = 0u, NODFEJPDEFA HOEMBIBGEPF = NODFEJPDEFA.DzQuest)
	{
		int result = 0;
		switch (HOEMBIBGEPF)
		{
		case NODFEJPDEFA.DzQuest:
			result = EPOCJFJOHIB(JIIPEPEMJPO, IOIIHKILKEP);
			break;
		case NODFEJPDEFA.DzCar:
			result = OEOLABJEDBJ(JIIPEPEMJPO, IOIIHKILKEP);
			break;
		}
		return result;
	}

	public RepeatedField<AOGHKBBKKJA.NFJBICJFHHL.EEAKBMMINMB> GGNKFCMOLFM(uint PFBJKALFJCM, uint MBKFGKEGDKO, uint NNABKFKCLGO)
	{
		RepeatedField<AOGHKBBKKJA.NFJBICJFHHL.EEAKBMMINMB> value = null;
		switch (PFBJKALFJCM)
		{
		case 1u:
		{
			OPACLNMEBHG.TryGetValue(MBKFGKEGDKO, out var value3);
			value3?.TryGetValue(NNABKFKCLGO, out value);
			break;
		}
		case 2u:
		{
			BDMIGLMAONM.TryGetValue(MBKFGKEGDKO, out var value2);
			value2?.TryGetValue(NNABKFKCLGO, out value);
			break;
		}
		}
		return value;
	}

	public int PNOIIICCLCJ(uint JIIPEPEMJPO)
	{
		IIEJHNLNOJF dataById = LKPKEOCIFAI.KGCJNDBODOE.GetDataById(JIIPEPEMJPO, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0;
		}
		int num = 0;
		if (dataById.CANAPEBJCLG.Count != 0)
		{
			num += dataById.CANAPEBJCLG.Count;
		}
		if (dataById.DLDOEMBLAMD.Count != 0)
		{
			num += dataById.DLDOEMBLAMD.Count;
		}
		if (dataById.ECGHCMKBNAP.Count != 0)
		{
			num += dataById.ECGHCMKBNAP.Count;
		}
		return num;
	}

	public DGPADCCEAIN AEGJNOHJDNK(uint BJHIGAPDGBP, bool BAPFLALJAHJ = false)
	{
		if (FOJLJJOJIEB.ContainsKey(BJHIGAPDGBP))
		{
			PHEMLMMBLGG = BJHIGAPDGBP;
			_ = FOJLJJOJIEB[BJHIGAPDGBP];
			return FOJLJJOJIEB[BJHIGAPDGBP];
		}
		if (!BAPFLALJAHJ)
		{
			return null;
		}
		DGPADCCEAIN dGPADCCEAIN = new DGPADCCEAIN
		{
			BJHIGAPDGBP = BJHIGAPDGBP,
			KPHIFCKLLDD = 0u
		};
		MAMGJCKKPIB item = new MAMGJCKKPIB();
		dGPADCCEAIN.GNGFOOLAGLF.Add(item);
		dGPADCCEAIN.GNGFOOLAGLF.Add(item);
		return dGPADCCEAIN;
	}

	public void OIKMKJDOALC(ENEKMHODBFD IHIJNGMLPPK)
	{
		for (int i = 0; i < IHIJNGMLPPK.FFBMNJKKICC.Count; i++)
		{
			EKMDAFPJNFC eKMDAFPJNFC = IHIJNGMLPPK.FFBMNJKKICC[i];
			uint key = eKMDAFPJNFC.OBABGIKACIM;
			if (ECDEHKHLHBA.TryGetValue(key, out var _))
			{
				ECDEHKHLHBA.set_Item(key, eKMDAFPJNFC);
			}
			else
			{
				ECDEHKHLHBA.Add(key, eKMDAFPJNFC);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1651u, null);
	}

	public List<GBCMAJFDKEH.DOMPOBKPHAB> PJIPOIPJOJD()
	{
		return new List<GBCMAJFDKEH.DOMPOBKPHAB>();
	}

	public void JIFFCGOJDIG()
	{
		if (ECDEHKHLHBA != null)
		{
			ECDEHKHLHBA.Clear();
		}
	}

	public bool NAMMGMGIDAC(uint JIIPEPEMJPO, uint OPKGGMEDAML)
	{
		RepeatedField<uint> repeatedField = KILMLKCBDLL(JIIPEPEMJPO);
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return OPKGGMEDAML == 0;
		}
		return repeatedField[repeatedField.Count - 1] == OPKGGMEDAML;
	}

	private void HLPAAKAECOE(NKLHFINLLMM FJIJPJEHALB)
	{
		FOJLJJOJIEB = FJIJPJEHALB.IIPLJJGIPHD;
		PHLMOMKOHOP = FJIJPJEHALB.PHLMOMKOHOP;
		HOMHAIGKDNA = FJIJPJEHALB.ACDACCOFKCK;
		NPKFDJFFHDC = FJIJPJEHALB.DBGNBONIJGO.ToList();
	}

	private List<GBCMAJFDKEH.DOMPOBKPHAB> JPCBKJNKKCL(IEnumerable<GBCMAJFDKEH.DOMPOBKPHAB> MFHLOPJGBIM, int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		if (FDBFDGGMCBG)
		{
			return HOIDOONBHGG switch
			{
				1 => MFHLOPJGBIM.OrderBy((Func<GBCMAJFDKEH.DOMPOBKPHAB, int>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE2*/;
				})).ThenBy((Func<GBCMAJFDKEH.DOMPOBKPHAB, ulong>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE8*/;
				})).ToList(), 
				2 => MFHLOPJGBIM.OrderBy((Func<GBCMAJFDKEH.DOMPOBKPHAB, int>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE2*/;
				})).ThenBy((Func<GBCMAJFDKEH.DOMPOBKPHAB, ulong>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE8*/;
				})).ToList(), 
				_ => MFHLOPJGBIM.OrderBy((Func<GBCMAJFDKEH.DOMPOBKPHAB, ulong>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE8*/;
				})).ThenByDescending((Func<GBCMAJFDKEH.DOMPOBKPHAB, int>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE2*/;
				})).ToList(), 
			};
		}
		return HOIDOONBHGG switch
		{
			1 => MFHLOPJGBIM.OrderByDescending((Func<GBCMAJFDKEH.DOMPOBKPHAB, int>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
			})).ThenByDescending((Func<GBCMAJFDKEH.DOMPOBKPHAB, ulong>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE8*/;
			})).ToList(), 
			2 => MFHLOPJGBIM.OrderByDescending((Func<GBCMAJFDKEH.DOMPOBKPHAB, int>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
			})).ThenByDescending((Func<GBCMAJFDKEH.DOMPOBKPHAB, ulong>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE8*/;
			})).ToList(), 
			_ => MFHLOPJGBIM.OrderByDescending((Func<GBCMAJFDKEH.DOMPOBKPHAB, ulong>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE8*/;
			})).ThenByDescending((Func<GBCMAJFDKEH.DOMPOBKPHAB, int>)((GBCMAJFDKEH.DOMPOBKPHAB d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
			})).ToList(), 
		};
	}

	public void OCFDFKNAGOC(JMKEGCDJBFD IHIJNGMLPPK)
	{
	}

	public int JCHMADCPDEN(uint JIIPEPEMJPO)
	{
		MKEDHCHFELN dataById = LKPKEOCIFAI.EDPLOJPMEMJ.GetDataById(JIIPEPEMJPO);
		if (dataById == null)
		{
			return 0;
		}
		return 0 + dataById.CANAPEBJCLG.Count + dataById.DLDOEMBLAMD.Count + dataById.ECGHCMKBNAP.Count;
	}

	public bool POBOMDJDPEO(NODFEJPDEFA HOEMBIBGEPF)
	{
		if (HOEMBIBGEPF == NODFEJPDEFA.DzQuest || HOEMBIBGEPF == NODFEJPDEFA.DzCar)
		{
			return true;
		}
		return false;
	}

	private void GFELEHJOKGI(NCDEPLAKGBJ FJIJPJEHALB)
	{
		int index = (int)(LKPKEOCIFAI.PEPCCOEBBDG.GetDataById(FJIJPJEHALB.ACKBJCHJADL.BJHIGAPDGBP).GKKGIDAEMFK - 1);
		DGPADCCEAIN dGPADCCEAIN = Singleton<MHKKEJFMAOI>.Instance.AEGJNOHJDNK(1001u);
		if (dGPADCCEAIN != null)
		{
			dGPADCCEAIN.GNGFOOLAGLF[index].JBPDIDKHCFN[FJIJPJEHALB.ACKBJCHJADL.BJHIGAPDGBP] = FJIJPJEHALB.ACKBJCHJADL;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1100020u, 4, FJIJPJEHALB.ACKBJCHJADL.BJHIGAPDGBP);
	}

	protected override void PPDFDNHBAIB()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MAOBEPCCOKN>(AFKDMDMGOAJ.MsgScDarkZoneExploreInfo, GGLGNCFNNEP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DKLNNFGGLFD>(AFKDMDMGOAJ.MsgScDarkZoneExploreRaid, PGJJHFPENAJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JMKEGCDJBFD>(AFKDMDMGOAJ.MsgScDarkZoneEndlessRaid, OCFDFKNAGOC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GAMMBCDICFF>(AFKDMDMGOAJ.MsgScDarkZoneEndlessWish, NAKOAOHEJIG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ENEKMHODBFD>(AFKDMDMGOAJ.MsgScDarkZoneQuestModeInfo, OIKMKJDOALC);
	}

	public void HBBIPCBONKD(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JNIGLKFDDHL dKMPBDOFJNA = new JNIGLKFDDHL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public static Vector2 AIONBMIFEPG(Vector2 IELCECJECBE, Vector2 LEEJEDDCPCK, Vector2 LLMIPOFIFOC, float GIANBBJADPH)
	{
		return (1f - GIANBBJADPH) * (1f - GIANBBJADPH) * IELCECJECBE + 2f * GIANBBJADPH * (1f - GIANBBJADPH) * LEEJEDDCPCK + GIANBBJADPH * GIANBBJADPH * LLMIPOFIFOC;
	}

	public void HIEEPMPIBJD()
	{
		HLGFHCMKCGP.Clear();
		BMBEJDFIECD.Clear();
		JIFFCGOJDIG();
	}

	public int EPOCJFJOHIB(uint JIIPEPEMJPO, uint IOIIHKILKEP = 0u)
	{
		int result = 0;
		if (IOIIHKILKEP == 0)
		{
			result = PNOIIICCLCJ(JIIPEPEMJPO);
		}
		else
		{
			IIEJHNLNOJF dataById = LKPKEOCIFAI.KGCJNDBODOE.GetDataById(JIIPEPEMJPO, ignoreEmpty: true);
			if (dataById != null)
			{
				switch (IOIIHKILKEP)
				{
				case 1u:
					if (dataById.CANAPEBJCLG.Count != 0)
					{
						result = dataById.CANAPEBJCLG.Count;
					}
					break;
				case 2u:
					if (dataById.DLDOEMBLAMD.Count != 0)
					{
						result = dataById.DLDOEMBLAMD.Count;
					}
					break;
				case 3u:
					if (dataById.ECGHCMKBNAP.Count != 0)
					{
						result = dataById.ECGHCMKBNAP.Count;
					}
					break;
				}
			}
		}
		return result;
	}

	private void AFOHLCFNJLI(EBDPGFHHPFF FJIJPJEHALB)
	{
		int index = (int)(LKPKEOCIFAI.PEPCCOEBBDG.GetDataById(FJIJPJEHALB.ACKBJCHJADL.BJHIGAPDGBP).GKKGIDAEMFK - 1);
		DGPADCCEAIN dGPADCCEAIN = Singleton<MHKKEJFMAOI>.Instance.AEGJNOHJDNK(1001u);
		if (dGPADCCEAIN != null)
		{
			dGPADCCEAIN.GNGFOOLAGLF[index].JBPDIDKHCFN[FJIJPJEHALB.ACKBJCHJADL.BJHIGAPDGBP] = FJIJPJEHALB.ACKBJCHJADL;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1100020u, 1, FJIJPJEHALB.ACKBJCHJADL.BJHIGAPDGBP);
	}

	public void LGDELMDGIEJ(string EFBNCCHMFCE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HGLGKEONNKK hGLGKEONNKK = new HGLGKEONNKK();
		hGLGKEONNKK.BJCJGFONDCH = EFBNCCHMFCE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hGLGKEONNKK, JJKNCOLEFOO);
	}

	private void MOGEAIHCIGB(OLONBHBJMIH FJIJPJEHALB)
	{
		if (!FOJLJJOJIEB.ContainsKey(FJIJPJEHALB.OIOGIAAKIGN))
		{
			DGPADCCEAIN dGPADCCEAIN = new DGPADCCEAIN();
			dGPADCCEAIN.KPHIFCKLLDD = FJIJPJEHALB.KPHIFCKLLDD;
			dGPADCCEAIN.BJHIGAPDGBP = FJIJPJEHALB.OIOGIAAKIGN;
			FOJLJJOJIEB.Add(FJIJPJEHALB.OIOGIAAKIGN, dGPADCCEAIN);
		}
		else
		{
			FOJLJJOJIEB[FJIJPJEHALB.OIOGIAAKIGN].KPHIFCKLLDD = FJIJPJEHALB.KPHIFCKLLDD;
		}
	}

	public string BGCAHOKIMLP(uint LOCHDIPNMPA)
	{
		long num = long.MaxValue;
		long num2 = Singleton<OILGONAIODM>.Instance.JELBLAHCHAI(LOCHDIPNMPA);
		if (num2 > 0)
		{
			num = num2 - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			int num3 = timeSpan.Days / 30;
			int num4 = timeSpan.Days;
			if (num3 > 0)
			{
				num4 = timeSpan.Days % (num3 * 30);
			}
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			_ = timeSpan.Seconds;
			if (num3 >= 1)
			{
				return $"{num3:D2}月{num4:D2}天{hours:D2}时后刷新";
			}
			if (num4 >= 1)
			{
				return $"{num4:D2}天{hours:D2}时{minutes:D2}分后刷新";
			}
			if (hours < 0 || minutes < 0)
			{
				return HOMJKCMHFCE.OEFJKLGKDEC(60012);
			}
			return $"{hours:D2}时{minutes:D2}分后刷新";
		}
		return null;
	}

	public void HKPABCBGBMG(uint HHKGPIFHNFE = 0u, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DKLBFEDIMGN dKLBFEDIMGN = new DKLBFEDIMGN();
		dKLBFEDIMGN.DCJEEPFNCAC = HHKGPIFHNFE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKLBFEDIMGN, JJKNCOLEFOO);
	}

	public void NAKOAOHEJIG(GAMMBCDICFF IHIJNGMLPPK)
	{
	}
}
