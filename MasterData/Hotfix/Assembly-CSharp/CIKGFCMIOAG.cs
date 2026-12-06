using System.Collections.Generic;
using UnityEngine;

public class CIKGFCMIOAG : global::PHBNNMGBMCA<FJNOHKJCHKK>
{
	private Dictionary<string, string> PPBOKONAFHJ = new Dictionary<string, string>();

	public override void FJMOMJDDCHG()
	{
		foreach (FJNOHKJCHKK item in JGADINCEKHB)
		{
			item.FJMOMJDDCHG();
		}
	}

	public MEEIPLDNLGD PEFGKIPAMAB(string JJHIEGJDPCP)
	{
		FJNOHKJCHKK fJNOHKJCHKK = HINLPHDEGLC(JJHIEGJDPCP);
		if (fJNOHKJCHKK == null)
		{
			Debug.LogError("Not contains " + JJHIEGJDPCP + " in Character sheet");
			return null;
		}
		return fJNOHKJCHKK.JIBIECDPJEN;
	}

	public bool IFJABGMAMOB(string LOFOELMBDBM)
	{
		return PPBOKONAFHJ.ContainsKey(LOFOELMBDBM);
	}

	private FJNOHKJCHKK HINLPHDEGLC(string JJHIEGJDPCP)
	{
		if (!BAGFFEHJAJL.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return null;
		}
		return value;
	}

	protected override bool EJEMJOMHLLP(FJNOHKJCHKK NHLLDNKMFMG, GPHNGNDLJBD MBGNAOPMGKG)
	{
		if (NHLLDNKMFMG == null)
		{
			return false;
		}
		string value = KAODDDFDFKN.FOCEDAMJHHB(MBGNAOPMGKG, MINCEENPJJJ.CharacterName, "");
		string value2 = KAODDDFDFKN.FOCEDAMJHHB(MBGNAOPMGKG, MINCEENPJJJ.Pattern, "");
		if (string.IsNullOrEmpty(value) && string.IsNullOrEmpty(value2))
		{
			NHLLDNKMFMG.GCJGKMILIBK(MBGNAOPMGKG);
			return true;
		}
		return false;
	}

	internal FJNOHKJCHKK JBMPKKPDEFD(string DCILFHENEEI, string IAEDGJBABGH)
	{
		if (string.IsNullOrEmpty(IAEDGJBABGH))
		{
			FJNOHKJCHKK result = null;
			if (PPBOKONAFHJ.TryGetValue(DCILFHENEEI, out var value))
			{
				result = HINLPHDEGLC(value);
			}
			return result;
		}
		FJNOHKJCHKK fJNOHKJCHKK = HINLPHDEGLC(NBLKGMBENAA(DCILFHENEEI, IAEDGJBABGH));
		if (fJNOHKJCHKK == null)
		{
			if (PPBOKONAFHJ.TryGetValue(DCILFHENEEI, out var value2))
			{
				fJNOHKJCHKK = HINLPHDEGLC(value2);
			}
			if (fJNOHKJCHKK != null)
			{
				return null;
			}
		}
		return fJNOHKJCHKK;
	}

	internal static string NBLKGMBENAA(string LOFOELMBDBM, string NKBLLIDEIHL)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	protected override FJNOHKJCHKK EKMOAEMNFHH(FJNOHKJCHKK NHLLDNKMFMG, GPHNGNDLJBD MBGNAOPMGKG)
	{
		string text = KAODDDFDFKN.FOCEDAMJHHB(MBGNAOPMGKG, MINCEENPJJJ.CharacterName, "");
		string dMIMCAFFDKF = KAODDDFDFKN.FOCEDAMJHHB(MBGNAOPMGKG, MINCEENPJJJ.Pattern, "");
		string text2 = KAODDDFDFKN.FOCEDAMJHHB(MBGNAOPMGKG, MINCEENPJJJ.NameText, "");
		if (string.IsNullOrEmpty(text))
		{
			if (NHLLDNKMFMG == null)
			{
				Debug.LogError(MBGNAOPMGKG.FADEOMNNLEI("Not Found Chacter Name"));
				return null;
			}
			text = NHLLDNKMFMG.MOLMKCBPIAH;
		}
		if (string.IsNullOrEmpty(text2))
		{
			text2 = ((NHLLDNKMFMG == null || !(text == NHLLDNKMFMG.MOLMKCBPIAH)) ? text : NHLLDNKMFMG.IDBHMFEEAAF);
		}
		FJNOHKJCHKK fJNOHKJCHKK = new FJNOHKJCHKK();
		fJNOHKJCHKK.LPGHBBNLIFA(text, dMIMCAFFDKF, text2, MBGNAOPMGKG);
		if (!BAGFFEHJAJL.ContainsKey(fJNOHKJCHKK.OMLJOLDNBOE))
		{
			AKHINCPIMIJ(fJNOHKJCHKK);
			if (!PPBOKONAFHJ.ContainsKey(text))
			{
				PPBOKONAFHJ.Add(text, fJNOHKJCHKK.OMLJOLDNBOE);
			}
			return fJNOHKJCHKK;
		}
		Debug.LogError("" + MBGNAOPMGKG.FADEOMNNLEI(LHFHFBNGCDF.HIPLCEEJLOJ(fJNOHKJCHKK.OMLJOLDNBOE, Color.red) + "  is already contains"));
		return null;
	}
}
