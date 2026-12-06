using System.Runtime.CompilerServices;

public sealed class AIHDDAHOKDH
{
	private readonly MIJDIDLBAPH CPFMCLAGOKB;

	private readonly OOBFHINDKJK EPMKIKHOFED = new OOBFHINDKJK();

	private readonly MAFKDOMHKJA BHLAJBPNHPJ = new MAFKDOMHKJA();

	private uint CAEMIJGPCMH;

	private bool LLMIHDGFIMD;

	private bool KAGDBMOPNPP;

	private bool EMJNAEAAOHP;

	private double IGFOLFFHJBM;

	private bool FCMDNMIGKEF;

	private uint IJJLJFFCNMM;

	private uint LBFCNBIIIMK;

	private uint FFKLCCJOCLJ;

	[CompilerGenerated]
	private float IKHMJDIHLHE__BackingField;

	public uint IAHMBKEDGPN
	{
		get
		{
			if (CPFMCLAGOKB == null)
			{
				return 0u;
			}
			return CPFMCLAGOKB.IAHMBKEDGPN;
		}
	}

	public float NOINMHMPKMJ
	{
		[CompilerGenerated]
		get
		{
			return IKHMJDIHLHE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKHMJDIHLHE__BackingField = value;
		}
	}

	public float JPAMMJKHJGE => EPMKIKHOFED.HNOBJCCMLLC;

	public bool BAEDDLNIHMB
	{
		get
		{
			return EPMKIKHOFED.JEKKLONAJKK;
		}
		set
		{
			EPMKIKHOFED.JEKKLONAJKK = value;
		}
	}

	public uint MPECJJEOJEI => LBFCNBIIIMK;

	public bool KAKLBLPMMNN(uint MAGNOBPIFHH, uint JONLMFICEPD, bool DNFIMKOGBLP)
	{
		if (!EEMLLCENCJH(MAGNOBPIFHH, DNFIMKOGBLP))
		{
			return false;
		}
		LBFCNBIIIMK = JONLMFICEPD;
		return true;
	}

	private bool EEMLLCENCJH(uint MAGNOBPIFHH, bool DNFIMKOGBLP)
	{
		if (MAGNOBPIFHH == 0)
		{
			return false;
		}
		if (!DNFIMKOGBLP && FCMDNMIGKEF && ACICDLHOIDK.MGKENBOMABJ(MAGNOBPIFHH, IJJLJFFCNMM))
		{
			return false;
		}
		FCMDNMIGKEF = true;
		IJJLJFFCNMM = MAGNOBPIFHH;
		return true;
	}

	public bool EENBCLNCBGL(out double OHIEAEDCIGB)
	{
		if (CAEMIJGPCMH != 0)
		{
			OHIEAEDCIGB = CAEMIJGPCMH;
			return true;
		}
		OHIEAEDCIGB = 0.0;
		if (CPFMCLAGOKB != null)
		{
			return CPFMCLAGOKB.EENBCLNCBGL(out OHIEAEDCIGB);
		}
		return false;
	}

	public uint LDPHIOALKNJ(uint OHIEAEDCIGB)
	{
		return OHIEAEDCIGB - HNCEFAMOJHP(OHIEAEDCIGB);
	}

	public void ENMHCAFNDJA()
	{
		CAEMIJGPCMH = 0u;
	}

	public AIHDDAHOKDH(MIJDIDLBAPH IMJEPJKHLDA)
	{
		CPFMCLAGOKB = IMJEPJKHLDA;
	}

	public void GPJCEFMIMFH()
	{
		EMJNAEAAOHP = true;
	}

	public bool PJDEKOAFLFD(uint MAGNOBPIFHH, uint FNKFCANHCLA, bool DNFIMKOGBLP)
	{
		if (!EEMLLCENCJH(MAGNOBPIFHH, DNFIMKOGBLP))
		{
			return false;
		}
		FFKLCCJOCLJ = FNKFCANHCLA;
		return true;
	}

	private bool BNNDBCLPLFO(float KIHGDOMKJGJ, double FIKGBNBAOAI, double IDHCHFKNJON, out double GPOBGIEPJFC)
	{
		bool flag = EENBCLNCBGL(out var OHIEAEDCIGB);
		bool flag2 = !LLMIHDGFIMD || EMJNAEAAOHP || flag != KAGDBMOPNPP;
		LLMIHDGFIMD = true;
		KAGDBMOPNPP = flag;
		EMJNAEAAOHP = false;
		if (!flag)
		{
			GPOBGIEPJFC = KIHGDOMKJGJ;
			return !flag2;
		}
		double num = OHIEAEDCIGB - IGFOLFFHJBM;
		IGFOLFFHJBM = OHIEAEDCIGB;
		GPOBGIEPJFC = num * FIKGBNBAOAI;
		if (!flag2 && num >= 0.0)
		{
			return GPOBGIEPJFC <= IDHCHFKNJON;
		}
		return false;
	}

	public bool EOIDOHOJADJ(out uint OKCEHEAJJHK)
	{
		if (!JPIOLBMADLL(out var OHIEAEDCIGB))
		{
			OKCEHEAJJHK = 0u;
			return false;
		}
		OKCEHEAJJHK = LDPHIOALKNJ(OHIEAEDCIGB);
		return true;
	}

	public bool JPIOLBMADLL(out uint OHIEAEDCIGB)
	{
		if (CAEMIJGPCMH != 0)
		{
			OHIEAEDCIGB = CAEMIJGPCMH;
			return true;
		}
		OHIEAEDCIGB = 0u;
		if (CPFMCLAGOKB != null)
		{
			return CPFMCLAGOKB.EFCNGNCIDBK(out OHIEAEDCIGB);
		}
		return false;
	}

	public void HLEKAOCMGDP()
	{
		FCMDNMIGKEF = false;
		IJJLJFFCNMM = 0u;
		LBFCNBIIIMK = 0u;
		FFKLCCJOCLJ = 0u;
	}

	public bool EGABMEKMOIM(uint MAGNOBPIFHH, uint JONLMFICEPD, uint FNKFCANHCLA, bool DNFIMKOGBLP)
	{
		if (!EEMLLCENCJH(MAGNOBPIFHH, DNFIMKOGBLP))
		{
			return false;
		}
		LBFCNBIIIMK = JONLMFICEPD;
		FFKLCCJOCLJ = FNKFCANHCLA;
		return true;
	}

	public void FIFLFDBBAJA(uint MAGNOBPIFHH)
	{
		CAEMIJGPCMH = MAGNOBPIFHH;
	}

	private uint HNCEFAMOJHP(uint OHIEAEDCIGB)
	{
		if (LBFCNBIIIMK == 0 || !FCMDNMIGKEF || ACICDLHOIDK.MGKENBOMABJ(OHIEAEDCIGB, IJJLJFFCNMM))
		{
			return FFKLCCJOCLJ;
		}
		return FFKLCCJOCLJ + ACICDLHOIDK.CBMMNJHIOLH(IJJLJFFCNMM, OHIEAEDCIGB);
	}

	public float JLDEADOIBLM(float KIHGDOMKJGJ)
	{
		float num = EPMKIKHOFED.DKFGGMGIDHM(KIHGDOMKJGJ);
		double num2 = (double)IAHMBKEDGPN / 1000.0;
		double iDHCHFKNJON = 4.0 * num2;
		if (!BNNDBCLPLFO(KIHGDOMKJGJ, num2, iDHCHFKNJON, out var GPOBGIEPJFC))
		{
			BHLAJBPNHPJ.GGMBBFPLMHH();
			NOINMHMPKMJ = num;
			return NOINMHMPKMJ;
		}
		NOINMHMPKMJ = ((KIHGDOMKJGJ <= 0f) ? 0f : BHLAJBPNHPJ.KHHAIAPMDAF(num, GPOBGIEPJFC, iDHCHFKNJON, EPMKIKHOFED.FKEFFIAJCPJ));
		return NOINMHMPKMJ;
	}
}
