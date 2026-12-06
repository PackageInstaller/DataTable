using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class BDAMCOJEMAF
{
	private int KIBOJCNCDMJ;

	private uint DGIIEJEMNOC = uint.MaxValue;

	private uint OINKBECAKNK;

	[CompilerGenerated]
	private uint BEEABECNFNP__BackingField;

	[CompilerGenerated]
	private uint KKMBGHLFCMF__BackingField;

	[CompilerGenerated]
	private uint JMCOHDBIEEC__BackingField;

	[CompilerGenerated]
	private List<HJAKEIBFOIP> PCDPMGAAGAE__BackingField;

	public uint MMDABBJGEAC
	{
		[CompilerGenerated]
		get
		{
			return BEEABECNFNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BEEABECNFNP__BackingField = value;
		}
	}

	public uint NJJGAFPBLFH
	{
		[CompilerGenerated]
		get
		{
			return KKMBGHLFCMF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKMBGHLFCMF__BackingField = value;
		}
	}

	public uint BKMHLKKGAPG
	{
		[CompilerGenerated]
		get
		{
			return JMCOHDBIEEC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMCOHDBIEEC__BackingField = value;
		}
	}

	public List<HJAKEIBFOIP> NNLNCDFHMCM
	{
		[CompilerGenerated]
		get
		{
			return PCDPMGAAGAE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PCDPMGAAGAE__BackingField = value;
		}
	}

	public BDAMCOJEMAF(uint OHODGIDBGPI)
	{
		LKPKEOCIFAI.KNNBCIPKDOP.ForcePreLoadAll();
		foreach (JGOOBIJNDNJ item in LKPKEOCIFAI.KNNBCIPKDOP.GetList())
		{
			if (item.DJGPNFNMKKD == OHODGIDBGPI)
			{
				if (item.PLDOCPIKIBF < DGIIEJEMNOC)
				{
					DGIIEJEMNOC = item.PLDOCPIKIBF;
				}
				if (item.PLDOCPIKIBF > OINKBECAKNK)
				{
					OINKBECAKNK = item.PLDOCPIKIBF;
				}
			}
		}
		MMDABBJGEAC = DGIIEJEMNOC;
		NJJGAFPBLFH = 0u;
		BKMHLKKGAPG = 0u;
		DJLINFAFMOE dataById = LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(OHODGIDBGPI);
		if (dataById != null)
		{
			KIBOJCNCDMJ = dataById.KHJJKAPDNHA.Count;
		}
		NNLNCDFHMCM = new List<HJAKEIBFOIP>(KIBOJCNCDMJ);
	}

	public void OLLLKLKFMBF(uint GNJBJFIDANB)
	{
		NJJGAFPBLFH = GNJBJFIDANB;
	}

	public void OLIMCCDAJAH(EEPOMNDIFLL CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN == null)
		{
			return;
		}
		MMDABBJGEAC = (uint)Mathf.Clamp(CBJNHMPKKCN.MMDABBJGEAC, DGIIEJEMNOC, OINKBECAKNK);
		NJJGAFPBLFH = CBJNHMPKKCN.HHPLEHHLHJN;
		BKMHLKKGAPG = CBJNHMPKKCN.GOLIPCFPFGL;
		if (CBJNHMPKKCN.AIHNOHMJAKL.Count > KIBOJCNCDMJ)
		{
			LoggerHelper.ErrorFormat("超出最大编队长度");
		}
		NNLNCDFHMCM.Clear();
		if (CBJNHMPKKCN.AIHNOHMJAKL == null)
		{
			return;
		}
		for (int i = 0; i < KIBOJCNCDMJ; i++)
		{
			if (i < CBJNHMPKKCN.AIHNOHMJAKL.Count)
			{
				FBGCLIOMHED fBGCLIOMHED = CBJNHMPKKCN.AIHNOHMJAKL[i];
				uint num = fBGCLIOMHED.OMPKIALFHKL;
				uint num2 = fBGCLIOMHED.FFILLFGDAOE;
				if (!IAGMCJFLOIF.GDFMBHJDOPB(num, num2, out var HIHOPLBLHGM))
				{
					LoggerHelper.ErrorFormat("Get GunPreset Error!!!!, gunId:{0}, grade:{1}", num, num2);
				}
				else
				{
					NNLNCDFHMCM.Add(new HJAKEIBFOIP(num, num2, HIHOPLBLHGM));
				}
			}
		}
	}

	public void KGMHJINBNED()
	{
		EJAAOLAPDPM();
	}

	public void JIMLILJIIGK(ref NAPJPAELJFL FJIJPJEHALB)
	{
		FJIJPJEHALB.MMDABBJGEAC = MMDABBJGEAC;
		foreach (HJAKEIBFOIP item in NNLNCDFHMCM)
		{
			FJIJPJEHALB.AIHNOHMJAKL.Add(item.OMPKIALFHKL);
		}
		FJIJPJEHALB.HHPLEHHLHJN = NJJGAFPBLFH;
		FJIJPJEHALB.GOLIPCFPFGL = BKMHLKKGAPG;
	}

	public bool GOHFMCKPLMI()
	{
		if (NNLNCDFHMCM.Count < KIBOJCNCDMJ)
		{
			return false;
		}
		for (int i = 0; i < NNLNCDFHMCM.Count; i++)
		{
			if (NNLNCDFHMCM.get_Item(i).OMPKIALFHKL == 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool KLCMCNNLOIC()
	{
		return NJJGAFPBLFH != 0;
	}

	public void EJAAOLAPDPM()
	{
		NJJGAFPBLFH = 0u;
		BKMHLKKGAPG = 0u;
		NNLNCDFHMCM?.Clear();
	}

	public void BFPOPOEBMKL(uint CNIAKPFKFJF)
	{
		MMDABBJGEAC = (uint)Mathf.Clamp(CNIAKPFKFJF, DGIIEJEMNOC, OINKBECAKNK);
	}

	public bool EBMCCFOMKJK()
	{
		return BKMHLKKGAPG != 0;
	}

	public void CFEOHMHDEDF(uint CIPKCJDAKIG)
	{
		BKMHLKKGAPG = CIPKCJDAKIG;
	}

	public void APNIGCLAPAH(List<HJAKEIBFOIP> MJBCLIGOCKL)
	{
		if (MJBCLIGOCKL.Count > KIBOJCNCDMJ)
		{
			LoggerHelper.ErrorFormat("超出最大编队长度");
		}
		NNLNCDFHMCM.Clear();
		NNLNCDFHMCM.AddRange(MJBCLIGOCKL);
	}
}
