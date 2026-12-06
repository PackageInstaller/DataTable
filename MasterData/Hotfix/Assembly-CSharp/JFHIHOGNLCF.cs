using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public sealed class JFHIHOGNLCF : IDisposable
{
	private readonly FCGINMMMJKK BPIFJBIGECJ;

	private bool LOALNFOHCMF;

	private bool HIIKPFLCGLO;

	private List<EAJFMBPJHOC> NAIPGBIFMOH;

	private bool CMFJOJEGCBB;

	private bool FMHMKLPPPJC;

	private int BCBBDFINIBP;

	private LMPDNCOICKN GMGEJGNJAJK;

	private Func<COGIONIMADL, LMPDNCOICKN> KLLBIJLEKGD;

	private Action<LMPDNCOICKN> KAAHALFDCMP;

	[CompilerGenerated]
	private int HDFFIJGIOOP__BackingField;

	[CompilerGenerated]
	private IFFKOMPCMJO JJCEANBOCKN__BackingField;

	private int ELOMBDDELNA => BPIFJBIGECJ.ELOMBDDELNA;

	private int LPIGGPLJDMB
	{
		[CompilerGenerated]
		get
		{
			return HDFFIJGIOOP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HDFFIJGIOOP__BackingField = value;
		}
	}

	private bool MCEDIPDMMJO => LPIGGPLJDMB == ELOMBDDELNA;

	private IFFKOMPCMJO MPICDAIGNGE
	{
		[CompilerGenerated]
		get
		{
			return JJCEANBOCKN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JJCEANBOCKN__BackingField = value;
		}
	}

	public bool CHBHOPHEGHL
	{
		get
		{
			if (!LOALNFOHCMF)
			{
				if (NAIPGBIFMOH == null)
				{
					if (HIIKPFLCGLO && GMGEJGNJAJK == null)
					{
						return BCBBDFINIBP == ELOMBDDELNA;
					}
					return false;
				}
				if (FMHMKLPPPJC && (MPICDAIGNGE == null || (!MPICDAIGNGE.GMKCODKAEKE && MPICDAIGNGE.CMCPNLKJALB)))
				{
					return NAIPGBIFMOH.TrueForAll((EAJFMBPJHOC handler) => handler.PNPKGJGDIMB);
				}
				return false;
			}
			return false;
		}
	}

	private void MJINNJNLOGK(Func<bool> BFHPNFMMFLN)
	{
		do
		{
			if (!BFHPNFMMFLN() && GMGEJGNJAJK == null && BCBBDFINIBP < ELOMBDDELNA)
			{
				GMGEJGNJAJK = KLLBIJLEKGD(BPIFJBIGECJ.GAPFIKNMGJN(BCBBDFINIBP));
				if (GMGEJGNJAJK == null)
				{
					throw new InvalidOperationException("齐射成员没有对应的消息 Handler。");
				}
				BCBBDFINIBP++;
				GMGEJGNJAJK.DGFCIHCNDKP();
			}
			if (GMGEJGNJAJK != null)
			{
				GMGEJGNJAJK.Update();
				if (GMGEJGNJAJK.PNPKGJGDIMB)
				{
					LEPJOOPBKEN();
				}
			}
		}
		while (!BFHPNFMMFLN() && GMGEJGNJAJK == null && BCBBDFINIBP < ELOMBDDELNA);
	}

	public void Dispose()
	{
		if (LOALNFOHCMF)
		{
			return;
		}
		LOALNFOHCMF = true;
		try
		{
			MPICDAIGNGE?.Dispose();
			LEPJOOPBKEN();
			if (NAIPGBIFMOH == null)
			{
				return;
			}
			foreach (EAJFMBPJHOC item in NAIPGBIFMOH)
			{
				try
				{
					KAAHALFDCMP(item);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		finally
		{
			if (NAIPGBIFMOH != null && Singleton<OGNDAJIEOHA>.Instance.PJCMFIJOAJA == BPIFJBIGECJ.GAPFIKNMGJN(0).CMGGLHPABHK.GGCNAAFDMME)
			{
				Singleton<OGNDAJIEOHA>.Instance.EJOPDDLKKON(0L);
			}
			NAIPGBIFMOH?.Clear();
			KLLBIJLEKGD = null;
			KAAHALFDCMP = null;
		}
	}

	private void HMAKCFIHDGP()
	{
		if (LOALNFOHCMF || (MPICDAIGNGE != null && MPICDAIGNGE.GMKCODKAEKE))
		{
			return;
		}
		EAJFMBPJHOC eAJFMBPJHOC = NAIPGBIFMOH.get_Item(ELOMBDDELNA - 1);
		if (!eAJFMBPJHOC.MDCMADAOEJL)
		{
			return;
		}
		for (int i = 0; i < ELOMBDDELNA - 1; i++)
		{
			if (!NAIPGBIFMOH.get_Item(i).LIPCEIMLGIE)
			{
				return;
			}
		}
		eAJFMBPJHOC.FDLFEBNJLNE();
	}

	public void ONEFPBBAOPP(Func<bool> BFHPNFMMFLN)
	{
		if (LOALNFOHCMF || !HIIKPFLCGLO)
		{
			return;
		}
		if (NAIPGBIFMOH == null)
		{
			MJINNJNLOGK(BFHPNFMMFLN);
			return;
		}
		try
		{
			if (!CMFJOJEGCBB)
			{
				if (BFHPNFMMFLN())
				{
					return;
				}
				CMFJOJEGCBB = true;
				foreach (EAJFMBPJHOC item in NAIPGBIFMOH)
				{
					item.DGFCIHCNDKP();
				}
			}
			if (MPICDAIGNGE != null && MPICDAIGNGE.GMKCODKAEKE)
			{
				throw new InvalidOperationException("齐射必要成员执行失败：" + MPICDAIGNGE.GMBEBGHGCAN);
			}
			foreach (EAJFMBPJHOC item2 in NAIPGBIFMOH)
			{
				if (!item2.PNPKGJGDIMB)
				{
					item2.Update();
				}
			}
			if (!FMHMKLPPPJC)
			{
				FAFKOPPEBFA();
			}
			if (FMHMKLPPPJC && !BFHPNFMMFLN())
			{
				HMAKCFIHDGP();
			}
		}
		catch
		{
			Dispose();
			throw;
		}
	}

	private void BBCNBFGIEPI()
	{
		List<EAJFMBPJHOC> list = new List<EAJFMBPJHOC>(ELOMBDDELNA);
		HashSet<long> hashSet = new HashSet<long>();
		try
		{
			for (int i = 0; i < ELOMBDDELNA; i++)
			{
				COGIONIMADL cOGIONIMADL = BPIFJBIGECJ.GAPFIKNMGJN(i);
				EAJFMBPJHOC eAJFMBPJHOC = (EAJFMBPJHOC)KLLBIJLEKGD(cOGIONIMADL);
				list.Add(eAJFMBPJHOC);
				if (!eAJFMBPJHOC.AGBNMJMHNED(out var MGHIEECMJPG, out var MOCNOCHBIGD) || !hashSet.Add(MGHIEECMJPG))
				{
					NKPCJIMOOLG.NHADPLDNKPF(string.Format("[SalvoFire] 技能 {0} 回退串行：{1}", cOGIONIMADL.CMGGLHPABHK.IMEHFOJFKKB.GPNEDNDNELJ, MOCNOCHBIGD ?? "重复行动角色"));
					return;
				}
			}
			bool flag = list.get_Item(ELOMBDDELNA - 1).BOIBIHCKHAM;
			for (int j = 0; j < list.Count; j++)
			{
				list.get_Item(j).OBINOCLOFPG = true;
				list.get_Item(j).DFHPGKCDFMP = flag && j < ELOMBDDELNA - 1;
				list.get_Item(j).DOGFGLFFNJF = flag && j == ELOMBDDELNA - 1;
			}
			NAIPGBIFMOH = list;
			Singleton<OGNDAJIEOHA>.Instance.EJOPDDLKKON(BPIFJBIGECJ.GAPFIKNMGJN(0).CMGGLHPABHK.GGCNAAFDMME);
		}
		finally
		{
			if (NAIPGBIFMOH == null)
			{
				foreach (EAJFMBPJHOC item in list)
				{
					KAAHALFDCMP(item);
				}
			}
		}
	}

	public JFHIHOGNLCF(FCGINMMMJKK DGGEGKHBNIL)
	{
		BPIFJBIGECJ = DGGEGKHBNIL ?? throw new ArgumentNullException("execution");
	}

	private void FAFKOPPEBFA()
	{
		if (LOALNFOHCMF || FMHMKLPPPJC || !MCEDIPDMMJO)
		{
			throw new InvalidOperationException("消息组必须收集齐全，且只能选择一种执行方式。");
		}
		for (int i = 0; i < ELOMBDDELNA; i++)
		{
			if (NAIPGBIFMOH.get_Item(i).FDCEMBCODLC == null && !NAIPGBIFMOH.get_Item(i).PNPKGJGDIMB && !NAIPGBIFMOH.get_Item(i).MDCMADAOEJL)
			{
				return;
			}
		}
		List<ELAPDEDAMPL> list = new List<ELAPDEDAMPL>(ELOMBDDELNA);
		for (int j = 0; j < ELOMBDDELNA; j++)
		{
			ELAPDEDAMPL eLAPDEDAMPL = NAIPGBIFMOH.get_Item(j).FDCEMBCODLC;
			if (eLAPDEDAMPL != null)
			{
				NKHLABCOKNA nKHLABCOKNA = eLAPDEDAMPL.ICPENDHLJIM?.LLECENAFMBE;
				COGIONIMADL cOGIONIMADL = BPIFJBIGECJ.GAPFIKNMGJN(j);
				OEHOEIKKKMH oEHOEIKKKMH = cOGIONIMADL.CMGGLHPABHK;
				if (nKHLABCOKNA == null || oEHOEIKKKMH.IMEHFOJFKKB == null || nKHLABCOKNA.HCJPPENCLFB != oEHOEIKKKMH.IMEHFOJFKKB.GPNEDNDNELJ || nKHLABCOKNA.OLGAMPAGFCE != oEHOEIKKKMH.GGCNAAFDMME || nKHLABCOKNA.BNFMIPDHKBK != cOGIONIMADL.BNFMIPDHKBK)
				{
					throw new ArgumentException("技能命令与对应消息的身份或战场不一致。", "commands");
				}
				list.Add(eLAPDEDAMPL);
			}
		}
		if (list.Count > 0)
		{
			MPICDAIGNGE = OAIEPLDEFNH.CPHAJOBJLKL(list);
		}
		FMHMKLPPPJC = true;
		for (int k = 0; k < ELOMBDDELNA; k++)
		{
			if (NAIPGBIFMOH.get_Item(k).FDCEMBCODLC != null)
			{
				NAIPGBIFMOH.get_Item(k).MNHGLMPPMCK();
			}
		}
	}

	private void LEPJOOPBKEN()
	{
		LMPDNCOICKN gMGEJGNJAJK = GMGEJGNJAJK;
		GMGEJGNJAJK = null;
		if (gMGEJGNJAJK != null)
		{
			KAAHALFDCMP(gMGEJGNJAJK);
		}
	}

	public void JHPGGGGPOBF(Func<COGIONIMADL, LMPDNCOICKN> KFDPCGOCLGK, Action<LMPDNCOICKN> DOMJDOMIACJ)
	{
		if (LOALNFOHCMF || HIIKPFLCGLO || !MCEDIPDMMJO)
		{
			throw new InvalidOperationException("必须收集齐全后才能启动齐射消息组，且只能启动一次。");
		}
		KLLBIJLEKGD = KFDPCGOCLGK ?? throw new ArgumentNullException("createHandler");
		KAAHALFDCMP = DOMJDOMIACJ ?? throw new ArgumentNullException("releaseHandler");
		HIIKPFLCGLO = true;
		BBCNBFGIEPI();
	}

	public void FDJBNFOCFGA(COGIONIMADL PMPFKPHJBBP)
	{
		if (LOALNFOHCMF || HIIKPFLCGLO || MCEDIPDMMJO || PMPFKPHJBBP != BPIFJBIGECJ.GAPFIKNMGJN(LPIGGPLJDMB))
		{
			throw new InvalidOperationException("齐射成员必须按原消息顺序且仅登记一次。");
		}
		LPIGGPLJDMB++;
	}
}
