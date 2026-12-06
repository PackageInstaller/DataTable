using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class BAFBNDDPCAO : PFBMJGNNMAN
{
	private bool AKBMCENHNAM;

	private object[] PDHNEFKIAMJ = new object[3]
	{
		FBNCONGEAON.KMBGOFAPDND.DarkBattle,
		false,
		false
	};

	private readonly Dictionary<int, bool> JANFNFBFMEE = new Dictionary<int, bool>
	{
		{ 1, true },
		{ 11239, true },
		{ 863, true },
		{ 648, true },
		{ 10060, true },
		{ 882, true },
		{ 844, true },
		{ 17, true },
		{ 889, true },
		{ 886, true },
		{ 887, true },
		{ 30032, true },
		{ 30031, true },
		{ 206, true },
		{ 10077, true },
		{ 46, true }
	};

	private readonly Dictionary<int, bool> CKBGAHAEAFO = new Dictionary<int, bool>
	{
		{ 1, true },
		{ 11239, true },
		{ 863, true },
		{ 648, true },
		{ 10060, true },
		{ 882, true },
		{ 844, true },
		{ 17, true },
		{ 889, true },
		{ 886, true },
		{ 887, true },
		{ 30032, true },
		{ 30031, true },
		{ 206, true },
		{ 10077, true },
		{ 46, true }
	};

	private readonly HashSet<int> NKDMPHLFIIK = new HashSet<int> { 877, 868 };

	private readonly HashSet<int> INBCDPPOAPH = new HashSet<int> { 877, 868 };

	private HashSet<int> FAPNHCFKEBL = new HashSet<int>();

	private HashSet<int> NKLBAJGJODE = new HashSet<int>();

	private HashSet<int> DLGCBPONJME = new HashSet<int>();

	[CompilerGenerated]
	private int INOMFBBOINE__BackingField;

	[CompilerGenerated]
	private int MJJBIHOPGFF__BackingField;

	public int DEGKNCKJDHI
	{
		[CompilerGenerated]
		get
		{
			return INOMFBBOINE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			INOMFBBOINE__BackingField = value;
		}
	}

	public int CBPMOMJHPMN
	{
		[CompilerGenerated]
		get
		{
			return MJJBIHOPGFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MJJBIHOPGFF__BackingField = value;
		}
	}

	public bool GCNNOLGLCPD()
	{
		return Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH().LLODOHKONNJ.NHKPCEKHMKG == BIGMKLLGLOE();
	}

	public override void FLEEKHBILKG()
	{
	}

	private void ADPGECBFCEN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000088u, null);
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH iIOGOAAHIJH)
		{
			iIOGOAAHIJH.FHEEGHOOAEH(iIOGOAAHIJH);
		}
	}

	public void PGJGHJELPOE()
	{
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(BIGMKLLGLOE())?.MLLNNPOCEDM.SetActive(value: false);
	}

	public override void NICOKPIEMHN()
	{
		JBCCFOFEOCO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000008u, CNDEPJIDGGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000009u, ADPGECBFCEN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000044u, LEEBLHJFLGO);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000057u, null);
	}

	public void PADPKEOFMFG()
	{
		if (AKBMCENHNAM)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(271077));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903018));
		}
	}

	private void CNDEPJIDGGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JBCCFOFEOCO();
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	public int BIGMKLLGLOE()
	{
		return JNOIJGJBJJA.BIGMKLLGLOE();
	}

	public void EGKKOMFFJDB(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BBMNEBPFMPL)
	{
		if (BBMNEBPFMPL.HFAKLOGEFPC != KOOODOBOGBA.OFPKOLFGBEM.Default)
		{
			return;
		}
		int nHKPCEKHMKG = BBMNEBPFMPL.LLODOHKONNJ.NHKPCEKHMKG;
		if (nHKPCEKHMKG == BIGMKLLGLOE())
		{
			DMAIBPDOCDD.PBKBLLLCGDI.ABDJHMBFMBN(NMBFAHLNFFF: true);
		}
		if (JANFNFBFMEE.TryGetValue(nHKPCEKHMKG, out var value) & value)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
		}
		if (CKBGAHAEAFO.TryGetValue(nHKPCEKHMKG, out var value2))
		{
			NKLBAJGJODE.Add(nHKPCEKHMKG);
			if (value2)
			{
				if (DLGCBPONJME.Count == 0)
				{
					DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: true, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenTask);
				}
				DLGCBPONJME.Add(nHKPCEKHMKG);
			}
		}
		if (INBCDPPOAPH.Contains(nHKPCEKHMKG))
		{
			BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.EENAJAEDNCO(nHKPCEKHMKG, FGKOBABLIJG: true);
		}
		if (NKDMPHLFIIK.Contains(nHKPCEKHMKG))
		{
			if (!GCNNOLGLCPD() || NKLBAJGJODE.Count > 0)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(nHKPCEKHMKG, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
				return;
			}
			FAPNHCFKEBL.Add(nHKPCEKHMKG);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1000088u, null);
	}

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (NKLBAJGJODE.Count > 0)
		{
			List<int> list = new List<int>(2);
			list.AddRange(NKLBAJGJODE);
			foreach (int item in list)
			{
				Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(item);
			}
			NKLBAJGJODE.Clear();
		}
		if (!BLBAOLKJKLI.DIELMGHDLAP && DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzCar)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(BIGMKLLGLOE());
		}
	}

	public void PKNJPKJIFDL()
	{
		bool flag = DMAIBPDOCDD.CNEGNMJOJDI.KBJEEOMGKAI;
		PDHNEFKIAMJ[2] = flag;
		if (flag)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.BattleSettingPanel, PDHNEFKIAMJ, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.BattleSettingPanel, PDHNEFKIAMJ);
		}
	}

	public void BBFCNOCJFFF(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BBMNEBPFMPL)
	{
		if (BBMNEBPFMPL.HFAKLOGEFPC != KOOODOBOGBA.OFPKOLFGBEM.Default)
		{
			return;
		}
		int nHKPCEKHMKG = BBMNEBPFMPL.LLODOHKONNJ.NHKPCEKHMKG;
		if (nHKPCEKHMKG == BIGMKLLGLOE())
		{
			DMAIBPDOCDD.PBKBLLLCGDI.ABDJHMBFMBN(NMBFAHLNFFF: false);
		}
		if (CKBGAHAEAFO.TryGetValue(nHKPCEKHMKG, out var value))
		{
			NKLBAJGJODE.Remove(nHKPCEKHMKG);
			if (value)
			{
				DLGCBPONJME.Remove(nHKPCEKHMKG);
				if (DLGCBPONJME.Count == 0)
				{
					DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: false, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenTask);
				}
			}
		}
		if (INBCDPPOAPH.Contains(nHKPCEKHMKG))
		{
			BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.EENAJAEDNCO(nHKPCEKHMKG, FGKOBABLIJG: false);
		}
		if (NKDMPHLFIIK.Contains(nHKPCEKHMKG))
		{
			FAPNHCFKEBL.Remove(nHKPCEKHMKG);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1000088u, null);
	}

	public void HKKGOEJDKCB()
	{
		Singleton<MHKKEJFMAOI>.Instance.NAIDCCHDHMC();
		DMAIBPDOCDD.BNNAOFANOEO.BKILEADIBEB();
		Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ(KLPOLAPCBLG: false);
	}

	private void JBCCFOFEOCO()
	{
		Singleton<KOOODOBOGBA>.Instance.PALIDJMBLNP(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	public bool BIFKJPBFDOP()
	{
		return FAPNHCFKEBL.Count > 0;
	}

	private void LEEBLHJFLGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	public override void GHPCAEGMIMN()
	{
		IIOGOAAHIJH iIOGOAAHIJH = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as IIOGOAAHIJH;
		if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzExplore)
		{
			GKOGOPKKGDD dataById = LKPKEOCIFAI.DJGMLLJFHMD.GetDataById(DMAIBPDOCDD.BNNAOFANOEO.JIIPEPEMJPO);
			int num = DMAIBPDOCDD.BNNAOFANOEO.GMDNMDHMKPM;
			if (num == dataById.KMCDNGDMNHO)
			{
				DEGKNCKJDHI = dataById.AKIIMOGABEI.Count;
			}
			else if (num == dataById.PDAFKFDDGMI)
			{
				DEGKNCKJDHI = dataById.AJPEAEKBKPN.Count;
			}
			else if (num == dataById.LEIOGCNAAGJ)
			{
				DEGKNCKJDHI = dataById.PAEGOHCIHAK.Count;
			}
			CBPMOMJHPMN = dataById.AKIIMOGABEI.Count + dataById.AJPEAEKBKPN.Count + dataById.PAEGOHCIHAK.Count;
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1000044u, LEEBLHJFLGO);
		Singleton<MessageSystemEx>.Instance.AddListener(1000009u, ADPGECBFCEN);
		Singleton<MessageSystemEx>.Instance.AddListener(1000008u, CNDEPJIDGGM);
		AKBMCENHNAM = iIOGOAAHIJH.JAJMEIBNDNP.MBFMKFLMONM;
	}

	public void FGHIJIJOKNN()
	{
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(BIGMKLLGLOE())?.MLLNNPOCEDM.SetActive(value: true);
	}

	public void LODLLBHFDMK()
	{
		Singleton<MHKKEJFMAOI>.Instance.NAIDCCHDHMC();
		DMAIBPDOCDD.BNNAOFANOEO.BKILEADIBEB();
		Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
	}

	public bool INFMDEGDLMJ(int INBEPFFJIJG)
	{
		return INBEPFFJIJG == DEGKNCKJDHI;
	}

	public void BICCGOMPFBL()
	{
		foreach (int item in FAPNHCFKEBL)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(item, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
		}
	}
}
