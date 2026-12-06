using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using Google.Protobuf.Collections;

public class GPMHFKHJACI
{
	[CompilerGenerated]
	private uint DMBABENAJLC__BackingField;

	[CompilerGenerated]
	private int LCNAPJDOHDC__BackingField;

	[CompilerGenerated]
	private int NEGHFHGMJJD__BackingField;

	[CompilerGenerated]
	private int DGOFCOBBPNM__BackingField;

	[CompilerGenerated]
	private HIJLJALPMEM PONGCECFPAI__BackingField = new HIJLJALPMEM();

	[CompilerGenerated]
	private int MDGGIHKICNB__BackingField;

	[CompilerGenerated]
	private int OLLIGGIKFGI__BackingField;

	public readonly global::GJPEOAKFIBL<uint, uint, uint> GGOCPEJEPNA = new global::GJPEOAKFIBL<uint, uint, uint>();

	[CompilerGenerated]
	private LAIDCGHDHBO MCBDEGHMJAG__BackingField;

	public readonly Dictionary<uint, List<POJIACKEABB>> EAJENAMFOOP = new Dictionary<uint, List<POJIACKEABB>>();

	public readonly List<POJIACKEABB> COLMCEIJJJH = new List<POJIACKEABB>();

	[CompilerGenerated]
	private uint OMBJFPELLFA__BackingField;

	public readonly List<uint> ELOEFPBIGNP = new List<uint>();

	public readonly Dictionary<uint, JFDMGCFOLLO> BGHMKINCFNF = new Dictionary<uint, JFDMGCFOLLO>(4);

	public readonly global::OCKAAAOJGID<uint> DIALLPLKAPJ = new global::OCKAAAOJGID<uint>();

	public uint BDKBFOPJBLO
	{
		[CompilerGenerated]
		get
		{
			return DMBABENAJLC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMBABENAJLC__BackingField = value;
		}
	}

	public int FEPFGAEOFAE
	{
		[CompilerGenerated]
		get
		{
			return LCNAPJDOHDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LCNAPJDOHDC__BackingField = value;
		}
	}

	public int PCDKIACELCN
	{
		[CompilerGenerated]
		get
		{
			return NEGHFHGMJJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEGHFHGMJJD__BackingField = value;
		}
	}

	public int BCIDMHNHCCI
	{
		[CompilerGenerated]
		get
		{
			return DGOFCOBBPNM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DGOFCOBBPNM__BackingField = value;
		}
	}

	public HIJLJALPMEM DBGOLOGCEBL
	{
		[CompilerGenerated]
		get
		{
			return PONGCECFPAI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PONGCECFPAI__BackingField = value;
		}
	}

	public int JDFDIFOJBFH
	{
		[CompilerGenerated]
		get
		{
			return MDGGIHKICNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDGGIHKICNB__BackingField = value;
		}
	}

	public int LNCIBKPCABF
	{
		[CompilerGenerated]
		get
		{
			return OLLIGGIKFGI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLLIGGIKFGI__BackingField = value;
		}
	}

	public LAIDCGHDHBO EDOBMDCJEDJ
	{
		[CompilerGenerated]
		get
		{
			return MCBDEGHMJAG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCBDEGHMJAG__BackingField = value;
		}
	}

	public fix64 AMNPHCPLPPJ => fix64.MEKONCAOKFG(DBGOLOGCEBL.JOKJKBCBJAG(NIHDAEAFJCK.DarkzoneChequer));

	public uint NJPHIOHJBJJ
	{
		[CompilerGenerated]
		get
		{
			return OMBJFPELLFA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OMBJFPELLFA__BackingField = value;
		}
	}

	public fix64 BBBOABGFFOG => fix64.MEKONCAOKFG((float)CPBCCELOMJJ.JMJGDAGECHD(1003u) * 0.01f);

	public fix64 IKMHLEIEDLF => fix64.MEKONCAOKFG(CPBCCELOMJJ.JMJGDAGECHD(1005u));

	public JFDMGCFOLLO CPBCCELOMJJ => BGHMKINCFNF.get_Item(NJPHIOHJBJJ);

	public void KEJJJOOAOIF()
	{
		PCDKIACELCN++;
		BCIDMHNHCCI++;
		Singleton<MessageSystemEx>.Instance.SendMessage(1000044u, PCDKIACELCN);
	}

	public uint JMJGDAGECHD(NIHDAEAFJCK PAPJDGEPNMB)
	{
		return DBGOLOGCEBL.JOKJKBCBJAG(PAPJDGEPNMB);
	}

	public void CCDHPLPGNNC(POJIACKEABB OCHPJOOGPJG)
	{
		if (OCHPJOOGPJG.HBLLANIANHO == 0)
		{
			foreach (JFDMGCFOLLO value2 in BGHMKINCFNF.Values)
			{
				value2.CCDHPLPGNNC(OCHPJOOGPJG);
			}
			return;
		}
		if (BGHMKINCFNF.TryGetValue(OCHPJOOGPJG.HBLLANIANHO, out var value))
		{
			value.CCDHPLPGNNC(OCHPJOOGPJG);
		}
	}

	public void LLKMDLBHLIO(POJIACKEABB OCHPJOOGPJG)
	{
		if (OCHPJOOGPJG.HBLLANIANHO == 0)
		{
			COLMCEIJJJH.Remove(OCHPJOOGPJG);
			{
				foreach (JFDMGCFOLLO value2 in BGHMKINCFNF.Values)
				{
					value2.LLKMDLBHLIO(OCHPJOOGPJG);
				}
				return;
			}
		}
		if (BGHMKINCFNF.TryGetValue(OCHPJOOGPJG.HBLLANIANHO, out var value))
		{
			value.LLKMDLBHLIO(OCHPJOOGPJG);
		}
	}

	public void BIJDKDHPMGO(int INBEPFFJIJG)
	{
		int iMBDBDFDNLH = (PCDKIACELCN = INBEPFFJIJG);
		FEPFGAEOFAE = iMBDBDFDNLH;
	}

	public void GKELJHHJBNI(uint DKAMKHHDOLB)
	{
		NJPHIOHJBJJ = DKAMKHHDOLB;
	}

	public void DNKJMALBFCO(RepeatedField<uint> EGEPAPIPAOE)
	{
		ELOEFPBIGNP.Clear();
		foreach (uint item in EGEPAPIPAOE)
		{
			ELOEFPBIGNP.Add(item);
		}
	}

	public void FJECDIBKDIG(HCPJIOHJOOK.EHDJAOHOJHG.GFILOIEFEFH LJONBNCKNME)
	{
		foreach (HCPJIOHJOOK.EHDJAOHOJHG.HHKJNPCAKAK item in LJONBNCKNME.NAIBLNPMDLM)
		{
			int num = item.NLCEOGLCJCH;
			if (num >= 1001)
			{
				DBGOLOGCEBL.HPBNKJPDKIC((NIHDAEAFJCK)num, (uint)item.DNKINNAGKKE);
			}
		}
	}

	public void GBIBDDJNDBO(uint PCBGAALPLEI)
	{
		BDKBFOPJBLO = PCBGAALPLEI;
	}

	private void AEMLOKLFFDC(GBDDENNDLIH FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC.GMGEDDECHJL != 0)
		{
			GKELJHHJBNI(FOKCCMBPPMC.GMGEDDECHJL);
			return;
		}
		foreach (uint item in ELOEFPBIGNP)
		{
			if (LKPKEOCIFAI.NFIFMGAHMGD.GetDataById(item) != null)
			{
				GKELJHHJBNI(item);
				break;
			}
		}
	}

	private void JJENALGEDLA(int AHPEMGFGJBK, int DINLDDFDMKP)
	{
		FEPFGAEOFAE = AHPEMGFGJBK;
		PCDKIACELCN = FEPFGAEOFAE + DINLDDFDMKP;
		Singleton<MessageSystemEx>.Instance.SendMessage(1000030u, PCDKIACELCN);
	}

	public void JJENALGEDLA(NCOGIGFMLJG DHKOMHHIFMI, NCOGIGFMLJG GPEOPJFMEOD)
	{
		int aHPEMGFGJBK = 0;
		int dINLDDFDMKP = 0;
		uint num = BDKBFOPJBLO;
		if (DHKOMHHIFMI != null)
		{
			foreach (KeyValuePair<uint, NCOGIGFMLJG.BGBGAHNLOEM.JIDMIJEOFON> item in DHKOMHHIFMI.BBINLGDEJPL)
			{
				BCIDMHNHCCI += item.Value.AILLJFKNAEJ.Count;
				if (num == item.Key)
				{
					aHPEMGFGJBK = item.Value.AILLJFKNAEJ.Count;
				}
			}
		}
		if (GPEOPJFMEOD != null)
		{
			foreach (KeyValuePair<uint, NCOGIGFMLJG.BGBGAHNLOEM.JIDMIJEOFON> item2 in GPEOPJFMEOD.BBINLGDEJPL)
			{
				BCIDMHNHCCI += item2.Value.AILLJFKNAEJ.Count;
				if (num == item2.Key)
				{
					dINLDDFDMKP = item2.Value.AILLJFKNAEJ.Count;
				}
			}
		}
		JJENALGEDLA(aHPEMGFGJBK, dINLDDFDMKP);
	}

	public void AMCMEOJFLBO(uint GLMHFKJLMDP, uint PAPJDGEPNMB, uint IMBDBDFDNLH)
	{
		if (BGHMKINCFNF.TryGetValue(GLMHFKJLMDP, out var value))
		{
			value.CFICCADAICH(PAPJDGEPNMB, IMBDBDFDNLH);
			DIALLPLKAPJ.KPOBJBNKLJP(GLMHFKJLMDP);
		}
	}

	public void PIBIAACFHIN()
	{
		COLMCEIJJJH.Clear();
		foreach (JFDMGCFOLLO value in BGHMKINCFNF.Values)
		{
			value.DIKIAIPKKEG.NIJCKENBIHJ();
		}
	}

	public void MGENFCLAJHM(POJIACKEABB OCHPJOOGPJG)
	{
		if (OCHPJOOGPJG.HBLLANIANHO == 0)
		{
			COLMCEIJJJH.Add(OCHPJOOGPJG);
			{
				foreach (JFDMGCFOLLO value2 in BGHMKINCFNF.Values)
				{
					value2.MGENFCLAJHM(OCHPJOOGPJG);
				}
				return;
			}
		}
		if (BGHMKINCFNF.TryGetValue(OCHPJOOGPJG.HBLLANIANHO, out var value))
		{
			value.MGENFCLAJHM(OCHPJOOGPJG);
		}
	}

	private void JFGONPNIAGH()
	{
		BGHMKINCFNF.Clear();
		ELOEFPBIGNP.Clear();
		foreach (CEAEFDODDFO item in DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.PJDLMKNBJGL)
		{
			JFDMGCFOLLO jFDMGCFOLLO = new JFDMGCFOLLO(item);
			if (BGHMKINCFNF.ContainsKey(jFDMGCFOLLO.OMPKIALFHKL))
			{
				BGHMKINCFNF.set_Item(jFDMGCFOLLO.OMPKIALFHKL, jFDMGCFOLLO);
				continue;
			}
			BGHMKINCFNF.Add(jFDMGCFOLLO.OMPKIALFHKL, jFDMGCFOLLO);
			ELOEFPBIGNP.Add(jFDMGCFOLLO.OMPKIALFHKL);
		}
	}

	public void IPIPCMINMCD(GBDDENNDLIH FOKCCMBPPMC)
	{
		GBIBDDJNDBO(FOKCCMBPPMC.IFAGJBMDIEC);
		if (FOKCCMBPPMC.MNIBEJBOGDE == null)
		{
			BIJDKDHPMGO(0);
		}
		else
		{
			BIJDKDHPMGO(FOKCCMBPPMC.MNIBEJBOGDE.BBINLGDEJPL.Count);
		}
		JFGONPNIAGH();
		AEMLOKLFFDC(FOKCCMBPPMC);
		EDOBMDCJEDJ = new LAIDCGHDHBO(BMLCEHJNMJD: true);
		if (FOKCCMBPPMC.HOHEIBLEKPC != null)
		{
			EDOBMDCJEDJ.OBNPAAIMBNH(FOKCCMBPPMC.HOHEIBLEKPC);
		}
	}

	public void AMCMEOJFLBO(HCPJIOHJOOK.EHDJAOHOJHG.GFILOIEFEFH LJONBNCKNME)
	{
		uint num = LJONBNCKNME.AHAEDOHAKAD;
		if (!BGHMKINCFNF.TryGetValue(num, out var value))
		{
			return;
		}
		foreach (HCPJIOHJOOK.EHDJAOHOJHG.HHKJNPCAKAK item in LJONBNCKNME.NAIBLNPMDLM)
		{
			value.CFICCADAICH((uint)item.NLCEOGLCJCH, (uint)item.DNKINNAGKKE);
			GGOCPEJEPNA.KPOBJBNKLJP(num, (uint)item.NLCEOGLCJCH, (uint)item.DNKINNAGKKE);
		}
		DIALLPLKAPJ.KPOBJBNKLJP(num);
	}
}
