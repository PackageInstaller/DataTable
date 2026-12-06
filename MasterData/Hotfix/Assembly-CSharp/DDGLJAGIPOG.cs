using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class DDGLJAGIPOG
{
	public GIGHHLGHCEA JKBFIAPPDKF;

	public List<JOPIFKDFMPK> EPNOAJKPMFH;

	private int BIJIMPGFKJL;

	public uint BJHIGAPDGBP => JKBFIAPPDKF.BJHIGAPDGBP;

	public string DBMCDGBPOOL => JPKBLHJDOAI.MEKONCAOKFG(JKBFIAPPDKF.DBMCDGBPOOL);

	public string JJDHDCMAPJF => JPKBLHJDOAI.MEKONCAOKFG(JKBFIAPPDKF.JJDHDCMAPJF);

	public RepeatedField<uint> PGBJFHGOOLP => JKBFIAPPDKF.PGBJFHGOOLP;

	public int LJDBGKGKDKE
	{
		get
		{
			return BIJIMPGFKJL;
		}
		set
		{
			BIJIMPGFKJL = value;
		}
	}

	public bool FNLGCMJABCJ
	{
		get
		{
			RepeatedField<uint> repeatedField = new RepeatedField<uint>();
			repeatedField = JKBFIAPPDKF.IJGICHFFAEH;
			if (repeatedField.Count == 0)
			{
				return true;
			}
			foreach (uint item in repeatedField)
			{
				if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(item))
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool IBJPEKGNOMD
	{
		get
		{
			if (JKBFIAPPDKF.CEMDOIADFDA.Count == 0)
			{
				return true;
			}
			foreach (uint item in JKBFIAPPDKF.CEMDOIADFDA)
			{
				GIGHHLGHCEA dataById = LKPKEOCIFAI.PLDIPLFPECF.GetDataById(item, ignoreEmpty: true);
				if (dataById != null && !new DDGLJAGIPOG(dataById).ANCLLGMIGPE)
				{
					return false;
				}
			}
			return true;
		}
	}

	public int NAEJIDJEDKH
	{
		get
		{
			int num = 0;
			foreach (JOPIFKDFMPK item in EPNOAJKPMFH)
			{
				if (item.ANCLLGMIGPE)
				{
					num++;
				}
			}
			return GFMath.RoundToInt((float)num * 100f / (float)EPNOAJKPMFH.Count);
		}
	}

	public bool ANCLLGMIGPE => NAEJIDJEDKH >= 100;

	public bool EDLALKJILIH => Singleton<KILGDGPEMBF>.Instance.HLPAGGGLMJJ(JKBFIAPPDKF.IHCHOJFOAAJ);

	public MapField<uint, uint> NLDIEBOKMDP => JKBFIAPPDKF.AFMEPJCNMBN;

	public bool IAMEIIJMJIN
	{
		get
		{
			if (JKBFIAPPDKF.CDDHKLFMIPN != 0 && HADNAMMMMMK().Count >= JKBFIAPPDKF.CDDHKLFMIPN)
			{
				return true;
			}
			return false;
		}
	}

	public bool FGKFLEPAMKK()
	{
		if (!FNLGCMJABCJ)
		{
			return false;
		}
		uint num = JKBFIAPPDKF.CDDHKLFMIPN;
		List<uint> list = HADNAMMMMMK();
		if (num != 0 && num <= list.Count && !EDLALKJILIH)
		{
			return true;
		}
		if (FNLGCMJABCJ && IBJPEKGNOMD)
		{
			if (NAEJIDJEDKH > 0)
			{
				return false;
			}
			if (GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_sim_tutorial_chapter_{JKBFIAPPDKF.IHCHOJFOAAJ}") == 0)
			{
				return true;
			}
		}
		return false;
	}

	public void JIDOGNFACMI()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_sim_tutorial_chapter_{JKBFIAPPDKF.IHCHOJFOAAJ}", 1);
	}

	public DDGLJAGIPOG(GIGHHLGHCEA DMLAAAJAFLL)
	{
		JKBFIAPPDKF = DMLAAAJAFLL;
		EPNOAJKPMFH = Singleton<KILGDGPEMBF>.Instance.MLNEMAIHFAK(DMLAAAJAFLL.IHCHOJFOAAJ);
	}

	public List<JOPIFKDFMPK> AEALDJOMLFG()
	{
		return EPNOAJKPMFH.Where((JOPIFKDFMPK l) => l.JKBFIAPPDKF.FPGCDAAIPMG != 0).ToList();
	}

	public List<NGAJBFHJENP> OLNDNAKMBLP()
	{
		HashSet<NGAJBFHJENP> hashSet = new HashSet<NGAJBFHJENP>();
		foreach (JOPIFKDFMPK item in EPNOAJKPMFH)
		{
			foreach (NGAJBFHJENP item2 in item.KECIBIDDLLG)
			{
				hashSet.Add(item2);
			}
		}
		return hashSet.ToList();
	}

	public List<NGAJBFHJENP> JCJGPKGAFFP()
	{
		HashSet<NGAJBFHJENP> hashSet = new HashSet<NGAJBFHJENP>();
		foreach (JOPIFKDFMPK item in EPNOAJKPMFH)
		{
			if (!item.ANCLLGMIGPE)
			{
				continue;
			}
			foreach (NGAJBFHJENP item2 in item.KECIBIDDLLG)
			{
				hashSet.Add(item2);
			}
		}
		return hashSet.ToList();
	}

	public List<uint> HADNAMMMMMK()
	{
		List<uint> list = new List<uint>();
		foreach (JOPIFKDFMPK item in EPNOAJKPMFH)
		{
			if (item.ANCLLGMIGPE)
			{
				list.Add(item.JKBFIAPPDKF.IHCHOJFOAAJ);
			}
		}
		return list;
	}
}
