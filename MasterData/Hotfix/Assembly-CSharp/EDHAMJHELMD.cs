using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class EDHAMJHELMD : PJCELPHPCIL
{
	public uint PFINJNBFBFG;

	public FEFJHHDPOFB EDCBMGDOMME;

	public uint PFCJGBCDGFD;

	public JEAMCPMBLKL ANJHCFNJLEO = new JEAMCPMBLKL();

	public uint AFGLKMAIGNB;

	public List<uint> AFNMNLPOIOI = new List<uint>();

	public Dictionary<NDEFOAFPFPE, JEAMCPMBLKL> PLJAKHHNJGO = new Dictionary<NDEFOAFPFPE, JEAMCPMBLKL>(4)
	{
		{
			NDEFOAFPFPE.Blue,
			new JEAMCPMBLKL()
		},
		{
			NDEFOAFPFPE.Purple,
			new JEAMCPMBLKL()
		},
		{
			NDEFOAFPFPE.Gold,
			new JEAMCPMBLKL()
		},
		{
			NDEFOAFPFPE.Egg,
			new JEAMCPMBLKL()
		}
	};

	public Dictionary<uint, Dictionary<NDEFOAFPFPE, JEAMCPMBLKL>> JCFLIHHNAPM = new Dictionary<uint, Dictionary<NDEFOAFPFPE, JEAMCPMBLKL>>(3);

	public Dictionary<uint, uint> FEOOIACBLOJ = new Dictionary<uint, uint>();

	public HashSet<uint> LBKHCNFCODG = new HashSet<uint>();

	public List<JAILAIGBMAJ> BGDLBAIONEN = new List<JAILAIGBMAJ>(12);

	private Dictionary<NDEFOAFPFPE, int> JJLNIIOMPLC = new Dictionary<NDEFOAFPFPE, int>();

	[CompilerGenerated]
	private uint PAFDAALHKKB__BackingField;

	[CompilerGenerated]
	private uint MKJHPMJGPEC__BackingField;

	public static EDHAMJHELMD IMEHFOJFKKB => DMAIBPDOCDD.IDLJLMKJJJA.DGNOIAMIIEE<EDHAMJHELMD>();

	public uint PELADMIAKCO
	{
		[CompilerGenerated]
		get
		{
			return PAFDAALHKKB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PAFDAALHKKB__BackingField = value;
		}
	}

	public uint BBHDFMLKNDD
	{
		[CompilerGenerated]
		get
		{
			return MKJHPMJGPEC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKJHPMJGPEC__BackingField = value;
		}
	}

	public override bool CCMOBHOJGFE => true;

	public void LKFFFGDMNFA(uint PLBJLNMMDCI)
	{
		PELADMIAKCO = PLBJLNMMDCI;
	}

	public bool CJMBDNHFPDL()
	{
		LKPKEOCIFAI.GKAMLPIDIHB.ForcePreLoadAll();
		foreach (MLHMJKAIMIH item in LKPKEOCIFAI.GKAMLPIDIHB.GetList())
		{
			bool flag = true;
			foreach (uint item2 in item.CGBHNCDFFND)
			{
				if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item2, MDNIILLFDAD: false, 0L) == 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public uint KHFHFEAMABC()
	{
		uint num = 0u;
		if (PFINJNBFBFG == 0)
		{
			return num;
		}
		if (EDCBMGDOMME == null)
		{
			return num;
		}
		foreach (uint item in LKPKEOCIFAI.PEHOFJDLPFJ.GetDataById(EDCBMGDOMME.GOGODOHBMEK).CAGJEAGFFID)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item, 0L) > 0)
			{
				num++;
			}
		}
		return num;
	}

	public override void LPGHBBNLIFA()
	{
	}

	public List<KILFIHGDDBN> FJANGCBBBMH()
	{
		List<KILFIHGDDBN> list = new List<KILFIHGDDBN>(3);
		if (PFINJNBFBFG == 0)
		{
			return list;
		}
		if (EDCBMGDOMME == null)
		{
			return list;
		}
		foreach (uint item in EDCBMGDOMME.DHEBALHNDKJ)
		{
			KILFIHGDDBN dataById = LKPKEOCIFAI.BIPOFGCFIAK.GetDataById(item);
			if (dataById != null)
			{
				list.Add(dataById);
			}
		}
		return list;
	}

	public void KCBEOPNLMND(ref List<uint> PLDNADKNAIA)
	{
		LKPKEOCIFAI.GKAMLPIDIHB.ForcePreLoadAll();
		List<MLHMJKAIMIH> list = LKPKEOCIFAI.GKAMLPIDIHB.GetList();
		if (PLDNADKNAIA == null)
		{
			PLDNADKNAIA = new List<uint>();
		}
		PLDNADKNAIA.Clear();
		foreach (MLHMJKAIMIH item in list)
		{
			bool flag = true;
			foreach (uint item2 in item.CGBHNCDFFND)
			{
				if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item2, MDNIILLFDAD: false, 0L) == 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				PLDNADKNAIA.Add(item.IHCHOJFOAAJ);
			}
		}
		if (PLDNADKNAIA.Count > 0)
		{
			PLDNADKNAIA.Sort();
		}
	}

	public bool JEFLHLCFNAG()
	{
		JNPMBMOANCH dataById = LKPKEOCIFAI.FOBIDBHMBFK.GetDataById(61L);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				CEIALKKAAJD dataById2 = LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(item);
				if (dataById2 != null && num >= dataById2.ACFFDNHHDGH)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public Dictionary<NDEFOAFPFPE, JEAMCPMBLKL> OHMGCPKKOOL(uint DHIALHLNLFH)
	{
		if (!FEOOIACBLOJ.TryGetValue(DHIALHLNLFH, out var value))
		{
			return null;
		}
		if (JCFLIHHNAPM.TryGetValue(value, out var value2))
		{
			return value2;
		}
		return null;
	}

	public override void NIJCKENBIHJ()
	{
	}

	public bool PDEKOPLHGAO()
	{
		if (PFINJNBFBFG == 0)
		{
			return false;
		}
		return KHFHFEAMABC() >= PFCJGBCDGFD;
	}

	public Dictionary<NDEFOAFPFPE, int> KAEAMHLIOCE()
	{
		return JJLNIIOMPLC;
	}

	public bool HMBKKDDLGNK()
	{
		if (!PDEKOPLHGAO())
		{
			return false;
		}
		return PLJAKHHNJGO.get_Item(NDEFOAFPFPE.Egg).KIHBECLLEMO() != 100;
	}

	public void HOJEIHPLLCE(uint LMPKNNDBFFF)
	{
		BBHDFMLKNDD = LMPKNNDBFFF;
	}
}
