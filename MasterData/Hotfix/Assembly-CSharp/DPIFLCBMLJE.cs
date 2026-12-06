using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;

public class DPIFLCBMLJE
{
	private IDLMNLGOAJC EJCGBLHAAOJ;

	private GKKGPDNIMGM EKCBMAKLDHB;

	private Dictionary<uint, FMFINNOHMEA> DILNMJHIMFI;

	public uint PJGABPILFEB => EKCBMAKLDHB.IHCHOJFOAAJ;

	public uint IBOPHNHGFFB
	{
		get
		{
			return EJCGBLHAAOJ.LMDNLBCMGBO;
		}
		set
		{
			EJCGBLHAAOJ.LMDNLBCMGBO = value;
		}
	}

	public uint HPNJGFMPBCO
	{
		get
		{
			if (IBOPHNHGFFB != 0)
			{
				return IBOPHNHGFFB;
			}
			return 0u;
		}
	}

	public int PAPJDGEPNMB => (int)EKCBMAKLDHB.NLCEOGLCJCH;

	public string HJANMMINPGN
	{
		get
		{
			if (EKCBMAKLDHB.NLCEOGLCJCH == GLICENCLDEM.Gun)
			{
				return LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(EKCBMAKLDHB.GILKJABBCCK).CLPIBAHMDDP;
			}
			Debug.LogError("NPC数据已废弃");
			return null;
		}
	}

	public string LOFOELMBDBM => EKCBMAKLDHB.MOLMKCBPIAH;

	public bool ANIGFJEMAFD => Singleton<BJMKLHLNMJL>.Instance.GHPEBCJGJOO(EKCBMAKLDHB.GILKJABBCCK);

	public List<FMFINNOHMEA> GIDCJMKKHAN => DILNMJHIMFI.Values.ToList();

	public bool FFCPKNEIDJI(uint LOOJIMMPAKK)
	{
		return true;
	}

	public void PKBKGFGNFBL(IDLMNLGOAJC EALECBJFPDD, uint IHCHOJFOAAJ)
	{
		EJCGBLHAAOJ = EALECBJFPDD;
		EKCBMAKLDHB = LKPKEOCIFAI.DLAABDDFDDB.GetDataById(IHCHOJFOAAJ);
	}

	public FMFINNOHMEA EICALGOACNL(uint LOOJIMMPAKK)
	{
		if (DILNMJHIMFI.ContainsKey(LOOJIMMPAKK))
		{
			return DILNMJHIMFI.get_Item(LOOJIMMPAKK);
		}
		return null;
	}

	public DPIFLCBMLJE(IDLMNLGOAJC EALECBJFPDD, uint IHCHOJFOAAJ)
	{
		PKBKGFGNFBL(EALECBJFPDD, IHCHOJFOAAJ);
	}
}
