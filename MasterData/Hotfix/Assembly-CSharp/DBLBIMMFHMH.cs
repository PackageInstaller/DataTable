using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;

public class DBLBIMMFHMH
{
	private LMJGDLHMDPO HFGFEOFOJDP;

	private object[] ADIBODEOOGN;

	private uint IDECCCBGOHF;

	public uint BJHIGAPDGBP => HFGFEOFOJDP.BJHIGAPDGBP;

	public uint BJHCINKIEBB => HFGFEOFOJDP.BJHCINKIEBB;

	public uint OBMPCABEPHF => HFGFEOFOJDP.OBMPCABEPHF;

	public string MOLMKCBPIAH => JPKBLHJDOAI.MEKONCAOKFG(HFGFEOFOJDP.MOLMKCBPIAH);

	public string JHEKKJEKJGB => JPKBLHJDOAI.MEKONCAOKFG(HFGFEOFOJDP.LFGKLDPELDJ);

	public uint JANBCAGKDBA => HFGFEOFOJDP.HBKAGACFDJP;

	public string GPCAEFFCAME => HFGFEOFOJDP.GPCAEFFCAME;

	public List<MPCAEBJJGFD> BAAFFGEDLBK => HFGFEOFOJDP.KGGHFKLHGOH;

	public int NJIBNLIEJJH
	{
		get
		{
			if (HFGFEOFOJDP.LEEOJJADBJO == "")
			{
				return 0;
			}
			return int.Parse(HFGFEOFOJDP.LEEOJJADBJO);
		}
	}

	public float JHMIBOOBGDB => Singleton<MGBNOPPFPEK>.Instance.CFGCPCKAMNN(BJHIGAPDGBP);

	public float NAEJIDJEDKH => Singleton<MGBNOPPFPEK>.Instance.OIKKCBJGPPP(BJHIGAPDGBP, (int)JANBCAGKDBA);

	public string EFLBCALNAGA => Mathf.FloorToInt(NAEJIDJEDKH * 100f) + "%";

	public bool ANCLLGMIGPE => Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(this);

	public bool PEFBJNEGAKE => !HFGFEOFOJDP.KEAADGMADJC.Equals(string.Empty);

	public bool EDLALKJILIH => Singleton<MGBNOPPFPEK>.Instance.CKEMKFBCMPG(this);

	public bool MMHKPEPPICO => Singleton<MGBNOPPFPEK>.Instance.MMHKPEPPICO(this);

	public bool GMIACNLMPAB
	{
		get
		{
			if (Singleton<MGBNOPPFPEK>.Instance.LHFMFADLKKJ(this) != null)
			{
				return true;
			}
			return false;
		}
	}

	public uint IDHOGFBIDJM
	{
		get
		{
			if (IDECCCBGOHF == 0 && HFGFEOFOJDP.LEEOJJADBJO != "")
			{
				int num = 0;
				num = ((!HFGFEOFOJDP.LEEOJJADBJO.Contains(':')) ? int.Parse(HFGFEOFOJDP.LEEOJJADBJO.Split(FOLNGIKNDAM.DLOCGCPIOLD)[0]) : int.Parse(HFGFEOFOJDP.LEEOJJADBJO.Split(FOLNGIKNDAM.JCPGMGCIBNJ)[0]));
				IDECCCBGOHF = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(num).MEEEPLDGHBJ;
			}
			return IDECCCBGOHF;
		}
	}

	public object[] FCOOFBKCKOH
	{
		get
		{
			if (ADIBODEOOGN == null && HFGFEOFOJDP.LEEOJJADBJO != "")
			{
				int num = int.Parse(HFGFEOFOJDP.LEEOJJADBJO.Split(FOLNGIKNDAM.DLOCGCPIOLD)[0]);
				string text = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(num).FJOHFBDLKDH;
				string[] array = null;
				if (text != null && text.Length > 0)
				{
					array = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				}
				object[] aDIBODEOOGN = array;
				ADIBODEOOGN = aDIBODEOOGN;
			}
			else if (HFGFEOFOJDP.LEEOJJADBJO == "")
			{
				ADIBODEOOGN = null;
			}
			return ADIBODEOOGN;
		}
	}

	public DBLBIMMFHMH(LMJGDLHMDPO ECOFMJGEDOD)
	{
		HFGFEOFOJDP = ECOFMJGEDOD;
	}
}
