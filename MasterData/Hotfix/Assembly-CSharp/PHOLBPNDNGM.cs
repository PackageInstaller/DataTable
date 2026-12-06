using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class PHOLBPNDNGM : MCKPPIFHLGM, BGNNJEKBEJL, OCLKAEDMMAH, CCNHLBBPHCM, GBGKODMIKAO, OHJHLHKNINP, ODNDGNACLCE
{
	private Dictionary<uint, long> BPADEMEDOFE = new Dictionary<uint, long>();

	private Dictionary<uint, List<long>> JPGJPJFOJED = new Dictionary<uint, List<long>>();

	private Dictionary<uint, long> BBJDFABINJC = new Dictionary<uint, long>();

	private Dictionary<uint, List<long>> PNGIBICODKI = new Dictionary<uint, List<long>>();

	private HashSet<uint> AECJBFAHCFG = new HashSet<uint>();

	private MLGCBFDMNPA PEIMNEINELE;

	private PLBELPDAKNJ LACANOIENGA;

	[CompilerGenerated]
	private readonly LLAFNKILHLA NGBAJLGEKLN__BackingField;

	public int IAFJDOGNNLM => LACANOIENGA.IAFJDOGNNLM;

	public LLAFNKILHLA LMIAJLCNPBB
	{
		[CompilerGenerated]
		get
		{
			return NGBAJLGEKLN__BackingField;
		}
	}

	public bool FFMEKDMOGKK(uint HOHKFNFOLMA)
	{
		return AECJBFAHCFG.Contains(HOHKFNFOLMA);
	}

	private void NIJCKENBIHJ()
	{
		LACANOIENGA?.NIJCKENBIHJ();
		HHNEMFJBNIO();
	}

	public bool MFLECJCIEJM(uint ADGAEJOCILH, bool FJHCEGBHBJM = false)
	{
		if (!LACANOIENGA.BEPLNHDONMN(ADGAEJOCILH, FJHCEGBHBJM))
		{
			return FFMEKDMOGKK(ADGAEJOCILH);
		}
		return true;
	}

	private void HHNEMFJBNIO()
	{
		BPADEMEDOFE.Clear();
		JPGJPJFOJED.Clear();
		BBJDFABINJC.Clear();
		foreach (KeyValuePair<uint, List<long>> item in PNGIBICODKI)
		{
			global::CBJBMMNFNCJ<List<long>>.ReleaseGlobal(item.Value);
		}
		PNGIBICODKI.Clear();
		AECJBFAHCFG.Clear();
	}

	public void BJNNKKBFGAD(uint HBHJPAJAFIH, IPCDJEOIKLI KENJFFOBAGF)
	{
		if (KENJFFOBAGF.AGHNAALGNHN == 1)
		{
			AECJBFAHCFG.Add(HBHJPAJAFIH);
		}
		if (BBJDFABINJC.ContainsKey(HBHJPAJAFIH))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"机械出生指定格子{HBHJPAJAFIH}上存在机械！！！");
			return;
		}
		BBJDFABINJC.Add(HBHJPAJAFIH, KENJFFOBAGF.GPNEDNDNELJ);
		if (!KENJFFOBAGF.JOHBJOCILIJ())
		{
			return;
		}
		IReadOnlyList<uint> readOnlyList = KENJFFOBAGF.FCOPDLPJDHK();
		if (readOnlyList != null && readOnlyList.Count > 0)
		{
			foreach (uint item in readOnlyList)
			{
				if (!PNGIBICODKI.TryGetValue(item, out var value))
				{
					value = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
					PNGIBICODKI.Add(item, value);
				}
				value.Add(KENJFFOBAGF.GPNEDNDNELJ);
			}
			return;
		}
		if (!PNGIBICODKI.TryGetValue(HBHJPAJAFIH, out var value2))
		{
			value2 = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
			PNGIBICODKI.Add(HBHJPAJAFIH, value2);
		}
		value2.Add(KENJFFOBAGF.GPNEDNDNELJ);
	}

	public void BLMGDFIHHFA(BIGJNAILOBD LEBJDINICPA)
	{
		BPADEMEDOFE.TryGetValue(LEBJDINICPA.BHHDFGNPJGE.GPNEDNDNELJ, out var value);
		if (value == LEBJDINICPA.GPNEDNDNELJ)
		{
			BPADEMEDOFE.Remove(LEBJDINICPA.BHHDFGNPJGE.GPNEDNDNELJ);
			if (LEBJDINICPA.AGHNAALGNHN == 1)
			{
				AECJBFAHCFG.Remove(LEBJDINICPA.BHHDFGNPJGE.GPNEDNDNELJ);
			}
		}
		if (!LEBJDINICPA.EFNHPKGFDGL)
		{
			return;
		}
		if (LEBJDINICPA.BNPALDOJPCO != null && LEBJDINICPA.BNPALDOJPCO.Count > 0)
		{
			foreach (uint item in LEBJDINICPA.BNPALDOJPCO)
			{
				if (JPGJPJFOJED.TryGetValue(item, out var value2))
				{
					value2.Remove(LEBJDINICPA.GPNEDNDNELJ);
				}
			}
			return;
		}
		if (JPGJPJFOJED.TryGetValue(LEBJDINICPA.BHHDFGNPJGE.GPNEDNDNELJ, out var value3))
		{
			value3.Remove(LEBJDINICPA.BHHDFGNPJGE.GPNEDNDNELJ);
		}
	}

	public void KNHAPIOHBHM(uint HBHJPAJAFIH, BIGJNAILOBD BJIKAOBMKOP)
	{
		BPADEMEDOFE.Add(HBHJPAJAFIH, BJIKAOBMKOP.GPNEDNDNELJ);
		if (BJIKAOBMKOP.AGHNAALGNHN == 1)
		{
			AECJBFAHCFG.Add(HBHJPAJAFIH);
		}
		if (BJIKAOBMKOP.BNPALDOJPCO != null && BJIKAOBMKOP.BNPALDOJPCO.Count > 0)
		{
			foreach (uint item in BJIKAOBMKOP.BNPALDOJPCO)
			{
				if (!JPGJPJFOJED.TryGetValue(item, out var value))
				{
					value = new List<long>();
					JPGJPJFOJED.Add(item, value);
				}
				value.Add(BJIKAOBMKOP.GPNEDNDNELJ);
			}
			return;
		}
		if (!JPGJPJFOJED.TryGetValue(HBHJPAJAFIH, out var value2))
		{
			value2 = new List<long>();
			JPGJPJFOJED.Add(HBHJPAJAFIH, value2);
		}
		value2.Add(BJIKAOBMKOP.GPNEDNDNELJ);
	}

	public void JFPLOCGFHMP(NPPFGNCNFMM IOJPEFJHEJM)
	{
		LACANOIENGA.JFPLOCGFHMP(IOJPEFJHEJM);
	}

	public bool FNDOPDJKPLK(uint ADGAEJOCILH, StageSide NDCNMAOGCAG, bool FJHCEGBHBJM = false)
	{
		return LACANOIENGA.FNDOPDJKPLK(ADGAEJOCILH, NDCNMAOGCAG, FJHCEGBHBJM);
	}

	public void NJJPKLDFENA(uint ADGAEJOCILH, List<long> PLDNADKNAIA)
	{
		if (PLDNADKNAIA != null)
		{
			PLDNADKNAIA.Clear();
			if (JPGJPJFOJED.TryGetValue(ADGAEJOCILH, out var value))
			{
				PLDNADKNAIA.AddRange(value);
			}
		}
	}

	public void IADINBOLMFG(IPCDJEOIKLI JANEEDCGPGJ)
	{
		BBJDFABINJC.TryGetValue(JANEEDCGPGJ.BHHDFGNPJGE.GPNEDNDNELJ, out var value);
		if (value == JANEEDCGPGJ.GPNEDNDNELJ)
		{
			BPADEMEDOFE.Remove(JANEEDCGPGJ.BHHDFGNPJGE.GPNEDNDNELJ);
			if (JANEEDCGPGJ.AGHNAALGNHN == 1)
			{
				AECJBFAHCFG.Add(JANEEDCGPGJ.BHHDFGNPJGE.GPNEDNDNELJ);
			}
		}
		IReadOnlyList<uint> readOnlyList = JANEEDCGPGJ.FCOPDLPJDHK();
		if (readOnlyList != null && readOnlyList.Count > 0)
		{
			foreach (uint item in readOnlyList)
			{
				if (PNGIBICODKI.TryGetValue(item, out var value2))
				{
					value2.Remove(JANEEDCGPGJ.GPNEDNDNELJ);
				}
			}
			return;
		}
		if (PNGIBICODKI.TryGetValue(JANEEDCGPGJ.BHHDFGNPJGE.GPNEDNDNELJ, out var value3))
		{
			value3.Remove(JANEEDCGPGJ.GPNEDNDNELJ);
		}
	}

	public void KFJIBPKCDIP(NPPFGNCNFMM IOJPEFJHEJM, ICollection<uint> PLDNADKNAIA)
	{
		LACANOIENGA.KFJIBPKCDIP(IOJPEFJHEJM, PLDNADKNAIA);
	}

	public PLBELPDAKNJ FIHOLANNLPP()
	{
		return LACANOIENGA.FIHOLANNLPP();
	}

	public bool EKJDFKIAJEG(uint ADGAEJOCILH, uint DAEOFHFNLCE, long MGCHOMNCHKJ)
	{
		return LACANOIENGA.EKJDFKIAJEG(ADGAEJOCILH, DAEOFHFNLCE, MGCHOMNCHKJ);
	}

	public void OPGANCALMDJ(uint HOHKFNFOLMA, List<long> PLDNADKNAIA)
	{
		if (PLDNADKNAIA != null)
		{
			PLDNADKNAIA.Clear();
			if (PNGIBICODKI.TryGetValue(HOHKFNFOLMA, out var value))
			{
				PLDNADKNAIA.AddRange(value);
			}
		}
	}

	public long LAHGFEMEGBL(uint ADGAEJOCILH)
	{
		BPADEMEDOFE.TryGetValue(ADGAEJOCILH, out var value);
		return value;
	}

	public FEEBKCEFLHH PLFGNBPGBHP(uint HBHJPAJAFIH)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void Release()
	{
		if (PEIMNEINELE != null)
		{
			HHNEMFJBNIO();
			LACANOIENGA?.GCOIBHGFMOC();
			LACANOIENGA = null;
			PEIMNEINELE = null;
		}
	}

	public NBNCGDIPEPO BBHDGMKAKCG(uint ADGAEJOCILH)
	{
		return LACANOIENGA.BBHDGMKAKCG(ADGAEJOCILH);
	}

	public long LFKIFOKMGKK(uint HOHKFNFOLMA)
	{
		BBJDFABINJC.TryGetValue(HOHKFNFOLMA, out var value);
		return value;
	}

	public long HIHGMJKGBID(uint ADGAEJOCILH, bool FJHCEGBHBJM = false)
	{
		return LACANOIENGA.HIHGMJKGBID(ADGAEJOCILH, FJHCEGBHBJM);
	}

	public void GFFCNJHFDIE(NPPFGNCNFMM IOJPEFJHEJM, NCNLJOAEJGK FEJNILNCPEL, NCNLJOAEJGK BHPNAHLMIHE, uint MICLJJNHJEA)
	{
		LACANOIENGA?.GFFCNJHFDIE(IOJPEFJHEJM, FEJNILNCPEL, BHPNAHLMIHE, MICLJJNHJEA);
	}

	public void AGOCBNJKFCJ()
	{
		NIJCKENBIHJ();
	}

	public bool FNDOPDJKPLK(uint ADGAEJOCILH, StageSide NDCNMAOGCAG)
	{
		return FNDOPDJKPLK(ADGAEJOCILH, NDCNMAOGCAG, false);
	}

	public bool LMGDJNALIML(uint ADGAEJOCILH, StageSide ECPLMNIMDGH, bool FJHCEGBHBJM = false)
	{
		return LACANOIENGA.LMGDJNALIML(ADGAEJOCILH, ECPLMNIMDGH, FJHCEGBHBJM);
	}

	public bool BEPLNHDONMN(uint ADGAEJOCILH, bool FJHCEGBHBJM = false)
	{
		return LACANOIENGA.BEPLNHDONMN(ADGAEJOCILH, FJHCEGBHBJM);
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC as MLGCBFDMNPA;
		LACANOIENGA = new PLBELPDAKNJ(LBAGFFMFJLC);
	}
}
