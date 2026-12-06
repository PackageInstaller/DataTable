using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class JJCGKDIIFDG : NNADPDJJFJG, KHAEOHBLLBD
{
	public readonly GFHJDHCCEEP EPAEMFLAKDN = new GFHJDHCCEEP();

	public readonly GFHJDHCCEEP AEJIPLKEGFK = new GFHJDHCCEEP();

	public readonly GFHJDHCCEEP EACFCLCINCM = new GFHJDHCCEEP();

	public readonly GFHJDHCCEEP EOLFOEAEOGI = new GFHJDHCCEEP();

	private bool PKMOINEKCNC;

	public static string DLMLDAHBJIP = "AVGWindowDzTest";

	private Dictionary<string, IBNILFHKEHK> EDJGKCGNAHD = new Dictionary<string, IBNILFHKEHK>();

	private List<string> JGNGMFKBIJI = new List<string>();

	private Dictionary<string, IBNILFHKEHK> BNECIACLCFA = new Dictionary<string, IBNILFHKEHK>();

	[CompilerGenerated]
	private IBNILFHKEHK EJAIMFBADEH__BackingField;

	[CompilerGenerated]
	private IBNILFHKEHK ENHONFAEPBI__BackingField;

	public Dictionary<string, IBNILFHKEHK> PJOHOJLIPML => EDJGKCGNAHD;

	private List<string> EINOHAMJHPI => JGNGMFKBIJI;

	public Dictionary<string, IBNILFHKEHK> JDFFLIGOJCH => BNECIACLCFA;

	public IBNILFHKEHK EBHJKJACFCB
	{
		[CompilerGenerated]
		get
		{
			return EJAIMFBADEH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EJAIMFBADEH__BackingField = value;
		}
	}

	public IBNILFHKEHK AADIHPEJIPN
	{
		[CompilerGenerated]
		get
		{
			return ENHONFAEPBI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENHONFAEPBI__BackingField = value;
		}
	}

	public string BLFEEBACAFL
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	internal void ACNNEIDEMEK(List<string> KBDNCBAAOBL)
	{
		JDFFLIGOJCH.Clear();
		foreach (string item in KBDNCBAAOBL)
		{
			if (!PJOHOJLIPML.TryGetValue(item, out var value))
			{
				Debug.LogError(item + " is not found in message windows");
			}
			else if (!JDFFLIGOJCH.ContainsKey(item))
			{
				JDFFLIGOJCH.Add(item, value);
			}
		}
		DPIAAPMPMKB();
	}

	public bool DOGHIDEMFJP(string LOFOELMBDBM)
	{
		return EBHJKJACFCB.MOLMKCBPIAH == LOFOELMBDBM;
	}

	private new void OONPKLNIDAK()
	{
		foreach (KeyValuePair<string, IBNILFHKEHK> item in EDJGKCGNAHD)
		{
			item.Value.BGEOHDGJPOC();
		}
		EDJGKCGNAHD.Clear();
	}

	internal void GLOCFAOFDDN(FLKEOMPOMCN LHKIBIICEFP, float FBCEBIKDDKE)
	{
		EBHJKJACFCB.BHHKHIABGMI(LHKIBIICEFP, FBCEBIKDDKE);
		EOLFOEAEOGI.KPOBJBNKLJP(this);
	}

	internal void FCJGOKEBLGJ(BBFBHIADINL CMGLDOCGDEA)
	{
		string name = CMGLDOCGDEA.LLJMDMEOLKJ.name;
		if (!PJOHOJLIPML.ContainsKey(name))
		{
			GFLPLGJIAPG(CMGLDOCGDEA);
		}
		PJOHOJLIPML.get_Item(name).DMDCACPDDHA = CMGLDOCGDEA;
	}

	public void GFLPLGJIAPG(BBFBHIADINL CMGLDOCGDEA)
	{
		DAPGAGKHOLL(CMGLDOCGDEA);
		if (Application.isPlaying)
		{
			CMGLDOCGDEA.FAGHHFMMNLH(this);
		}
	}

	public bool GMEMLMNAEIC(string LOFOELMBDBM)
	{
		return JDFFLIGOJCH.ContainsKey(LOFOELMBDBM);
	}

	private void DAPGAGKHOLL(BBFBHIADINL CMGLDOCGDEA)
	{
		string name = CMGLDOCGDEA.LLJMDMEOLKJ.name;
		if (EDJGKCGNAHD.ContainsKey(name))
		{
			Debug.LogError(name + ". The same name already exists. Please change to a different name.");
		}
		else
		{
			EDJGKCGNAHD.Add(name, new IBNILFHKEHK(CMGLDOCGDEA));
		}
	}

	public void IEOHHPCDBCJ(BBFBHIADINL CMGLDOCGDEA)
	{
		string name = CMGLDOCGDEA.LLJMDMEOLKJ.name;
		if (PJOHOJLIPML.ContainsKey(name))
		{
			PJOHOJLIPML.Remove(CMGLDOCGDEA.LLJMDMEOLKJ.name);
		}
	}

	internal void MODMDEEDHKF(string LOFOELMBDBM)
	{
		LOFOELMBDBM = "AVGWindowDzTest";
		if (string.IsNullOrEmpty(LOFOELMBDBM) || (EBHJKJACFCB != null && EBHJKJACFCB.MOLMKCBPIAH == LOFOELMBDBM))
		{
			return;
		}
		if (!JDFFLIGOJCH.TryGetValue(LOFOELMBDBM, out var value))
		{
			if (!PJOHOJLIPML.TryGetValue(LOFOELMBDBM, out value))
			{
				LOFOELMBDBM = EINOHAMJHPI.get_Item(0);
				value = PJOHOJLIPML.get_Item(LOFOELMBDBM);
			}
			if (EBHJKJACFCB != null)
			{
				JDFFLIGOJCH.Remove(EBHJKJACFCB.MOLMKCBPIAH);
			}
			JDFFLIGOJCH.Add(LOFOELMBDBM, value);
			DPIAAPMPMKB();
		}
		AADIHPEJIPN = EBHJKJACFCB;
		EBHJKJACFCB = value;
		if (AADIHPEJIPN != null)
		{
			AADIHPEJIPN.OCDHFDPLJFN(FJMLGHGOJAE: false);
		}
		EBHJKJACFCB.OCDHFDPLJFN(FJMLGHGOJAE: true);
		EACFCLCINCM.KPOBJBNKLJP(this);
	}

	public void AIJKHJDLJNA()
	{
		foreach (KeyValuePair<string, IBNILFHKEHK> item in EDJGKCGNAHD)
		{
			BBFBHIADINL bBFBHIADINL = item.Value.DMDCACPDDHA;
			if (bBFBHIADINL.LLJMDMEOLKJ.activeSelf)
			{
				JGNGMFKBIJI.Add(bBFBHIADINL.LLJMDMEOLKJ.name);
			}
		}
		PKMOINEKCNC = true;
		foreach (KeyValuePair<string, IBNILFHKEHK> item2 in EDJGKCGNAHD)
		{
			if (Application.isPlaying)
			{
				item2.Value.DMDCACPDDHA.FAGHHFMMNLH(this);
			}
		}
	}

	public void KONNMGPFOCE(BBFBHIADINL BGHPEACGFFB)
	{
		DAPGAGKHOLL(BGHPEACGFFB);
	}

	private void DPIAAPMPMKB()
	{
		foreach (IBNILFHKEHK value in PJOHOJLIPML.Values)
		{
			value.BKNEIBPLGMK(GMEMLMNAEIC(value.MOLMKCBPIAH));
		}
		AEJIPLKEGFK.KPOBJBNKLJP(this);
	}

	internal IBNILFHKEHK GGHCFLCCIMN(string LOFOELMBDBM)
	{
		IBNILFHKEHK value = EBHJKJACFCB;
		if (!string.IsNullOrEmpty(LOFOELMBDBM) && !PJOHOJLIPML.TryGetValue(LOFOELMBDBM, out value))
		{
			Debug.LogError(LOFOELMBDBM + "is not found in all message windows");
		}
		return value;
	}

	protected override void PLLKFFFOLML(bool BKKFILIGFIP)
	{
		if (EINOHAMJHPI.Count <= 0)
		{
			return;
		}
		ACNNEIDEMEK(EINOHAMJHPI);
		MODMDEEDHKF(EINOHAMJHPI.get_Item(0));
		foreach (IBNILFHKEHK value in PJOHOJLIPML.Values)
		{
			value.GGMBBFPLMHH();
		}
		EPAEMFLAKDN.KPOBJBNKLJP(this);
	}
}
