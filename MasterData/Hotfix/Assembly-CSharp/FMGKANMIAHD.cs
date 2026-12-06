using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class FMGKANMIAHD : global::IDMLPJNFGGC<FMGKANMIAHD>
{
	private IPJEBGDPLAL PAPJDGEPNMB;

	public override void FCJANODCMOJ()
	{
	}

	public List<uint> FHKOCLCPOJL()
	{
		List<uint> list = new List<uint>();
		List<ABODIJCIPCF> list2 = Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG();
		for (int i = 0; i < list2.Count; i++)
		{
			ABODIJCIPCF aBODIJCIPCF = list2.get_Item(i);
			if ((ulong)LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(aBODIJCIPCF.BJHIGAPDGBP).NLCEOGLCJCH == (ulong)BBEDDENLMAH())
			{
				list.Add(aBODIJCIPCF.BJHIGAPDGBP);
			}
		}
		return list;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public double HFMFNBAELDE()
	{
		return LFJKLNOCFCN(24u);
	}

	public long DMOHGDOLALP(uint BBADBPKMNDA)
	{
		return LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA)?.ONICPOLHFEP ?? 0;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public long ILDJNFAHIEI(uint FHHHHHIMABG, uint BBADBPKMNDA)
	{
		BLHDLDCLKNG dataById = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0L;
		}
		foreach (uint item in dataById.JOFKANPGNHN)
		{
			if (FHHHHHIMABG == item)
			{
				uint iHCHOJFOAAJ = dataById.JMGNAHEIBLN;
				return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L);
			}
		}
		return 0L;
	}

	public bool HOGBMKKKCGG(uint BBADBPKMNDA)
	{
		BLHDLDCLKNG dataById = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		return dataById.LIEJAKDPGMJ == 0;
	}

	public override void NNMHNLKPCHP()
	{
	}

	public bool IKMHELCCEOL(uint FHHHHHIMABG, uint BBADBPKMNDA, out long HIDMHKCBMGC)
	{
		HIDMHKCBMGC = 0L;
		BLHDLDCLKNG dataById = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.JOFKANPGNHN)
		{
			if (FHHHHHIMABG == item)
			{
				HIDMHKCBMGC = dataById.MFBIJCHNECN;
				return true;
			}
		}
		return false;
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/DropUp";
	}

	public bool JGDEDKIMMOI(uint FHHHHHIMABG, out long HIDMHKCBMGC)
	{
		bool flag = false;
		HIDMHKCBMGC = 0L;
		foreach (uint item in FHKOCLCPOJL())
		{
			flag |= IKMHELCCEOL(FHHHHHIMABG, item, out var HIDMHKCBMGC2);
			HIDMHKCBMGC += HIDMHKCBMGC2;
		}
		return flag;
	}

	public long IOHOOJBNLDO(uint FHHHHHIMABG)
	{
		long num = 0L;
		foreach (uint item in FHKOCLCPOJL())
		{
			num += ILDJNFAHIEI(FHHHHHIMABG, item);
		}
		return num;
	}

	private List<uint> MANBGJKCEDO(uint FHHHHHIMABG)
	{
		List<uint> list = new List<uint>();
		List<uint> list2 = FHKOCLCPOJL();
		for (int i = 0; i < list2.Count; i++)
		{
			uint num = list2.get_Item(i);
			foreach (uint item in LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(num).JOFKANPGNHN)
			{
				if (FHHHHHIMABG == item)
				{
					list.Add(num);
					break;
				}
			}
		}
		if (Singleton<MKEEOCNKMMM>.Instance.JGDEDKIMMOI((int)FHHHHHIMABG) != 0)
		{
			list.Add(69999u);
		}
		list.Sort((uint a, uint b) => -a.CompareTo(b));
		return list;
	}

	public override void AFKBACPDFDO()
	{
	}

	public override void PDMONGPIPCG()
	{
	}

	public double BIPOBBBCJGD()
	{
		return LFJKLNOCFCN(30u);
	}

	private double LFJKLNOCFCN(uint FHHHHHIMABG)
	{
		double result = 0.0;
		List<uint> list = FHKOCLCPOJL();
		for (int i = 0; i < list.Count; i++)
		{
			BLHDLDCLKNG dataById = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(list.get_Item(i));
			if (dataById == null)
			{
				return result;
			}
			foreach (uint item in dataById.JOFKANPGNHN)
			{
				if (FHHHHHIMABG == item)
				{
					result = ((dataById.KKECBFCCMDL != 0.0) ? (1.0 + (double)dataById.JPMFLLACCNO * dataById.KKECBFCCMDL) : ((double)(1 + dataById.JPMFLLACCNO)));
					break;
				}
			}
		}
		return result;
	}

	public bool CCCLMOHJMAK(uint FHHHHHIMABG)
	{
		foreach (uint item in FHKOCLCPOJL())
		{
			BLHDLDCLKNG dataById = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(item);
			if (dataById == null)
			{
				return false;
			}
			foreach (uint item2 in dataById.JOFKANPGNHN)
			{
				if (FHHHHHIMABG == item2 && dataById.LIEJAKDPGMJ == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool PPHLOBDACBC()
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "TodayDropUpHint";
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (PlayerPrefs.HasKey(key))
		{
			int num2 = PlayerPrefs.GetInt(key);
			if (DKPKAKAEJLO.IMEHFOJFKKB.BOCAGANMBAI(num2, num, 0) > 0)
			{
				PlayerPrefs.SetInt(key, (int)num);
				return true;
			}
			return false;
		}
		PlayerPrefs.SetInt(key, (int)num);
		return true;
	}

	public List<double> NCGIPKFDEIC(uint FHHHHHIMABG)
	{
		List<double> list = new List<double>();
		long num = IOHOOJBNLDO(FHHHHHIMABG);
		uint num2 = Singleton<MKEEOCNKMMM>.Instance.JGDEDKIMMOI((int)FHHHHHIMABG);
		if (num > 0 || num2 != 0)
		{
			List<uint> list2 = MANBGJKCEDO(FHHHHHIMABG);
			for (int i = 0; i < list2.Count; i++)
			{
				uint num3 = list2.get_Item(i);
				BLHDLDCLKNG dataById = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(num3);
				uint iHCHOJFOAAJ = dataById.JMGNAHEIBLN;
				int num4 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L);
				double num5 = dataById.JPMFLLACCNO;
				if (dataById.KKECBFCCMDL != 0.0)
				{
					num5 *= dataById.KKECBFCCMDL;
				}
				for (int j = 0; j < num4; j++)
				{
					list.Add(num5);
				}
			}
		}
		return list;
	}

	public override void HIEEPMPIBJD()
	{
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
