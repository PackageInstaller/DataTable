using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LPNPEIINLJM
{
	private const string HPIBGADOGEN = "FSMDefaultName";

	public const string MPLJJPBBJLC = "FSMRootName";

	public const string GBFLPDADKMP = "";

	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	[CompilerGenerated]
	private string LIKLKJOBOLL__BackingField;

	[CompilerGenerated]
	private string EKBPLOMJIDE__BackingField;

	public Action<string, string> DNDBKIGAABC;

	private bool PPLAHPHGFCH;

	private Dictionary<string, EGNFDAJEBDI> LKOJFGNPDIN = new Dictionary<string, EGNFDAJEBDI>();

	private List<EGNFDAJEBDI> ELNCDAFFIFA = new List<EGNFDAJEBDI>(6);

	private Stack<EGNFDAJEBDI> HEIBCBFDKMM = new Stack<EGNFDAJEBDI>();

	private bool GNHDJBDMCHE;

	private bool BJOCDONIKOC;

	public JGEFLPEOMLG FAAHPBHDGBB;

	private EGNFDAJEBDI[] JHPBKOPJAKI;

	public string MOLMKCBPIAH
	{
		[CompilerGenerated]
		get
		{
			return OOKBHNHKFFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOKBHNHKFFN__BackingField = value;
		}
	}

	public string IGECLPDNNLG
	{
		get
		{
			EGNFDAJEBDI eGNFDAJEBDI = GGKOMPOJCBD();
			if (eGNFDAJEBDI == null)
			{
				return string.Empty;
			}
			return eGNFDAJEBDI.MOLMKCBPIAH;
		}
	}

	public string ENMBNJMCECL
	{
		[CompilerGenerated]
		get
		{
			return LIKLKJOBOLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LIKLKJOBOLL__BackingField = value;
		}
	}

	public string KKDLGDHKMHN
	{
		[CompilerGenerated]
		get
		{
			return EKBPLOMJIDE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EKBPLOMJIDE__BackingField = value;
		}
	}

	public void LPFJMIANNDB(EGNFDAJEBDI DCNCKLOKFJM)
	{
		DCNCKLOKFJM.BBFFHGJPPLB(this);
		LKOJFGNPDIN.set_Item(DCNCKLOKFJM.MOLMKCBPIAH, DCNCKLOKFJM);
	}

	public void Start(string BMMOEHEJECG)
	{
		OBOONDNMPED(BMMOEHEJECG);
	}

	private void MMKHADGPNNF(string MHOINMBFMMN, string JPINGCCJALN)
	{
		ENMBNJMCECL = MHOINMBFMMN ?? string.Empty;
		KKDLGDHKMHN = JPINGCCJALN ?? string.Empty;
		DNDBKIGAABC?.Invoke(ENMBNJMCECL, KKDLGDHKMHN);
	}

	public EGNFDAJEBDI NJAJFJNPEDD()
	{
		return GGKOMPOJCBD();
	}

	public void BEDOCNBIJAE(string IHIJNGMLPPK)
	{
		if (BJOCDONIKOC || ELNCDAFFIFA == null || ELNCDAFFIFA.Count == 0)
		{
			return;
		}
		int num = ELNCDAFFIFA.Count - 1;
		while (num > 0)
		{
			string text = ELNCDAFFIFA.get_Item(num).BEDOCNBIJAE(IHIJNGMLPPK);
			if (string.IsNullOrEmpty(text) || !OBOONDNMPED(text))
			{
				num--;
				continue;
			}
			break;
		}
	}

	public EGNFDAJEBDI DMKHCGCPAEM(string LOFOELMBDBM)
	{
		if (ELNCDAFFIFA == null)
		{
			return null;
		}
		for (int i = 0; i < ELNCDAFFIFA.Count; i++)
		{
			EGNFDAJEBDI eGNFDAJEBDI = ELNCDAFFIFA.get_Item(i);
			if (eGNFDAJEBDI.GGNDKAONGPH(LOFOELMBDBM))
			{
				return eGNFDAJEBDI;
			}
		}
		return null;
	}

	public void Update(float PHLIBECGKMO)
	{
		if (BJOCDONIKOC || ELNCDAFFIFA == null || ELNCDAFFIFA.Count == 0)
		{
			return;
		}
		GNHDJBDMCHE = false;
		if (JHPBKOPJAKI == null || JHPBKOPJAKI.Length != ELNCDAFFIFA.Count)
		{
			JHPBKOPJAKI = new EGNFDAJEBDI[ELNCDAFFIFA.Count];
		}
		ELNCDAFFIFA.CopyTo(JHPBKOPJAKI);
		int num = JHPBKOPJAKI.Length - 1;
		while (num >= 0)
		{
			JHPBKOPJAKI[num].Update(PHLIBECGKMO);
			if (!GNHDJBDMCHE)
			{
				num--;
				continue;
			}
			break;
		}
	}

	public bool AONFCODHGAC(string BJJOMCGHLOM, string DKCCNFHJBNO)
	{
		if (ELNCDAFFIFA == null)
		{
			return false;
		}
		for (int num = ELNCDAFFIFA.Count - 1; num >= 0; num--)
		{
			if (ELNCDAFFIFA.get_Item(num) is EGNPCLBGOLB eGNPCLBGOLB && eGNPCLBGOLB.BGGCJEBKGLB(BJJOMCGHLOM, DKCCNFHJBNO))
			{
				return true;
			}
		}
		return false;
	}

	public LPNPEIINLJM(string LOFOELMBDBM, bool PPLAHPHGFCH = false)
	{
		MOLMKCBPIAH = LOFOELMBDBM;
		this.PPLAHPHGFCH = PPLAHPHGFCH;
		EGNFDAJEBDI eGNFDAJEBDI = new EGNFDAJEBDI("FSMRootName", null);
		LKOJFGNPDIN.set_Item("FSMRootName", eGNFDAJEBDI);
		ELNCDAFFIFA.Add(eGNFDAJEBDI);
		ENMBNJMCECL = string.Empty;
		KKDLGDHKMHN = string.Empty;
	}

	public void FANBMNGPLKC()
	{
		BJOCDONIKOC = true;
	}

	public void OFCHJEBIIKP()
	{
		if (ELNCDAFFIFA != null)
		{
			for (int num = ELNCDAFFIFA.Count - 1; num >= 0; num--)
			{
				EGNFDAJEBDI eGNFDAJEBDI = ELNCDAFFIFA.get_Item(num);
				FAAHPBHDGBB?.MJKIKNPGPOG(eGNFDAJEBDI.MOLMKCBPIAH);
				eGNFDAJEBDI.EBOAIFHGNCL();
			}
		}
		ENMBNJMCECL = string.Empty;
		KKDLGDHKMHN = string.Empty;
		ELNCDAFFIFA = null;
	}

	public void CMHFCBLMKEL(string IHIJNGMLPPK)
	{
		if (PPLAHPHGFCH)
		{
			Debug.LogError("FSM(" + MOLMKCBPIAH + ") " + IHIJNGMLPPK);
		}
	}

	public List<string> KFLJOFCALFH()
	{
		List<string> list = new List<string>();
		if (ELNCDAFFIFA == null)
		{
			return list;
		}
		for (int i = 0; i < ELNCDAFFIFA.Count; i++)
		{
			EGNFDAJEBDI eGNFDAJEBDI = ELNCDAFFIFA.get_Item(i);
			if (eGNFDAJEBDI != null)
			{
				list.Add(eGNFDAJEBDI.MOLMKCBPIAH);
			}
		}
		return list;
	}

	private EGNFDAJEBDI GGKOMPOJCBD()
	{
		if (ELNCDAFFIFA == null || ELNCDAFFIFA.Count == 0)
		{
			return null;
		}
		return ELNCDAFFIFA.get_Item(ELNCDAFFIFA.Count - 1);
	}

	private bool NGIIEBCEDNJ(string LOFOELMBDBM)
	{
		if (BJOCDONIKOC)
		{
			return false;
		}
		if (!LKOJFGNPDIN.TryGetValue(LOFOELMBDBM, out var value))
		{
			CMHFCBLMKEL("状态不存在, Name:" + LOFOELMBDBM);
			return false;
		}
		EGNFDAJEBDI eGNFDAJEBDI = GGKOMPOJCBD();
		string mHOINMBFMMN = ((eGNFDAJEBDI != null) ? eGNFDAJEBDI.MOLMKCBPIAH : string.Empty);
		GNHDJBDMCHE = true;
		EGNFDAJEBDI value2;
		while (!string.IsNullOrEmpty(value.EHMHIBOEOHB) && LKOJFGNPDIN.TryGetValue(value.EHMHIBOEOHB, out value2))
		{
			value = value2;
		}
		if (value == GGKOMPOJCBD())
		{
			FAAHPBHDGBB.MJKIKNPGPOG(value.MOLMKCBPIAH);
			value.EBOAIFHGNCL();
			value.OALDFGABMCP();
			FAAHPBHDGBB.LMGCDCNJKDJ(value.MOLMKCBPIAH);
			MMKHADGPNNF(mHOINMBFMMN, value.MOLMKCBPIAH);
			return true;
		}
		EGNFDAJEBDI eGNFDAJEBDI2 = null;
		EGNFDAJEBDI eGNFDAJEBDI3 = value;
		HEIBCBFDKMM.Clear();
		while (eGNFDAJEBDI3 != null)
		{
			for (int num = ELNCDAFFIFA.Count - 1; num >= 0; num--)
			{
				EGNFDAJEBDI eGNFDAJEBDI4 = ELNCDAFFIFA.get_Item(num);
				if (eGNFDAJEBDI4 == eGNFDAJEBDI3)
				{
					eGNFDAJEBDI2 = eGNFDAJEBDI4;
					break;
				}
			}
			if (eGNFDAJEBDI2 != null)
			{
				break;
			}
			HEIBCBFDKMM.Push(eGNFDAJEBDI3);
			if (eGNFDAJEBDI3.NICNIDHKKPN("FSMRootName"))
			{
				eGNFDAJEBDI2 = LKOJFGNPDIN.get_Item("FSMRootName");
				break;
			}
			string key = eGNFDAJEBDI3.IKHDEPNJBBI;
			eGNFDAJEBDI3 = LKOJFGNPDIN.get_Item(key);
		}
		if (eGNFDAJEBDI2 == null)
		{
			CMHFCBLMKEL("没有查找到公共父状态, Find Name:" + LOFOELMBDBM);
			return false;
		}
		for (int num2 = ELNCDAFFIFA.Count - 1; num2 >= 0; num2--)
		{
			EGNFDAJEBDI eGNFDAJEBDI5 = ELNCDAFFIFA.get_Item(num2);
			if (eGNFDAJEBDI5 == eGNFDAJEBDI2)
			{
				break;
			}
			FAAHPBHDGBB?.MJKIKNPGPOG(eGNFDAJEBDI5.MOLMKCBPIAH);
			eGNFDAJEBDI5.EBOAIFHGNCL();
			ELNCDAFFIFA.RemoveAt(num2);
		}
		while (HEIBCBFDKMM.Count > 0)
		{
			EGNFDAJEBDI eGNFDAJEBDI6 = HEIBCBFDKMM.Pop();
			ELNCDAFFIFA.Add(eGNFDAJEBDI6);
			eGNFDAJEBDI6.OALDFGABMCP();
			FAAHPBHDGBB?.LMGCDCNJKDJ(eGNFDAJEBDI6.MOLMKCBPIAH);
		}
		EGNFDAJEBDI eGNFDAJEBDI7 = GGKOMPOJCBD();
		string jPINGCCJALN = ((eGNFDAJEBDI7 != null) ? eGNFDAJEBDI7.MOLMKCBPIAH : string.Empty);
		MMKHADGPNNF(mHOINMBFMMN, jPINGCCJALN);
		return true;
	}

	public static LPNPEIINLJM CPHAJOBJLKL(string LOFOELMBDBM = "FSMDefaultName", bool PPLAHPHGFCH = false)
	{
		return new LPNPEIINLJM(LOFOELMBDBM, PPLAHPHGFCH);
	}

	public bool OBOONDNMPED(string LOFOELMBDBM)
	{
		bool flag = NGIIEBCEDNJ(LOFOELMBDBM);
		if (flag)
		{
			FAAHPBHDGBB.MCDGJKBJGGO();
		}
		return flag;
	}

	public void EKELMLFAEFL()
	{
		BJOCDONIKOC = false;
	}
}
