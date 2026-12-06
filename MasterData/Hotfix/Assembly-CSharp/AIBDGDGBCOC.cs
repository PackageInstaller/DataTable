using System;
using System.Collections.Generic;
using System.Reflection;

[DefaultMember("Item")]
public class AIBDGDGBCOC
{
	private struct OHAAMEAOJMG(int GCJPMPHCKAN, object BPNAMLNEDMJ)
	{
		public int GCJPMPHCKAN = GCJPMPHCKAN;

		public object BPNAMLNEDMJ = BPNAMLNEDMJ;
	}

	private const int BIJHBJMIBIE = -1;

	private const int IOMGFDAACJK = -2;

	private OHAAMEAOJMG[] JPFCMHEDDEJ = new OHAAMEAOJMG[512];

	private int EFKAPPDPPJB = -1;

	private int CCFNJIAIHMB;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public object JOKJKBCBJAG(int LMOJOLOLOCJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
		/*Error near IL_0008: Exported type implementation chain contains a cycle.*/;
	}

	public bool PJLPKNLMIEL(int JFDBEBMJNEE, out object BPNAMLNEDMJ)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < CCFNJIAIHMB && JPFCMHEDDEJ[JFDBEBMJNEE].GCJPMPHCKAN == -2)
		{
			BPNAMLNEDMJ = JPFCMHEDDEJ[JFDBEBMJNEE].BPNAMLNEDMJ;
			return true;
		}
		BPNAMLNEDMJ = null;
		return false;
	}

	public int LDLOOKIHCMO(object BPNAMLNEDMJ)
	{
		int num = -1;
		if (EFKAPPDPPJB != -1)
		{
			num = EFKAPPDPPJB;
			JPFCMHEDDEJ[num].BPNAMLNEDMJ = BPNAMLNEDMJ;
			EFKAPPDPPJB = JPFCMHEDDEJ[num].GCJPMPHCKAN;
			JPFCMHEDDEJ[num].GCJPMPHCKAN = -2;
		}
		else
		{
			if (CCFNJIAIHMB == JPFCMHEDDEJ.Length)
			{
				AECCHIPMFJD();
			}
			num = CCFNJIAIHMB;
			JPFCMHEDDEJ[num] = new OHAAMEAOJMG(-2, BPNAMLNEDMJ);
			CCFNJIAIHMB = num + 1;
		}
		return num;
	}

	public object GMBACJEEACH(int JFDBEBMJNEE)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
		/*Error near IL_0008: Exported type implementation chain contains a cycle.*/;
	}

	public object BPHECINOEEH(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < CCFNJIAIHMB && JPFCMHEDDEJ[JFDBEBMJNEE].GCJPMPHCKAN == -2)
		{
			object bPNAMLNEDMJ = JPFCMHEDDEJ[JFDBEBMJNEE].BPNAMLNEDMJ;
			JPFCMHEDDEJ[JFDBEBMJNEE].BPNAMLNEDMJ = null;
			JPFCMHEDDEJ[JFDBEBMJNEE].GCJPMPHCKAN = EFKAPPDPPJB;
			EFKAPPDPPJB = JFDBEBMJNEE;
			return bPNAMLNEDMJ;
		}
		return null;
	}

	public int BKOOEELFODE(int EJALMICJLDB, int MNMFHHOKMJN, Func<object, bool> BGAGAHMNMIP, Dictionary<object, int> EMODLOFHNPB)
	{
		if (CCFNJIAIHMB == 0)
		{
			return 0;
		}
		for (int i = 0; i < Math.Min(MNMFHHOKMJN, CCFNJIAIHMB); i++)
		{
			EJALMICJLDB %= CCFNJIAIHMB;
			if (JPFCMHEDDEJ[EJALMICJLDB].GCJPMPHCKAN == -2 && JPFCMHEDDEJ[EJALMICJLDB].BPNAMLNEDMJ != null && !BGAGAHMNMIP(JPFCMHEDDEJ[EJALMICJLDB].BPNAMLNEDMJ))
			{
				object key = CACECLIBKJB(EJALMICJLDB, null);
				if (EMODLOFHNPB.TryGetValue(key, out var value) && value == EJALMICJLDB)
				{
					EMODLOFHNPB.Remove(key);
				}
			}
			EJALMICJLDB++;
		}
		return EJALMICJLDB %= CCFNJIAIHMB;
	}

	private void AECCHIPMFJD()
	{
		OHAAMEAOJMG[] array = new OHAAMEAOJMG[JPFCMHEDDEJ.Length * 2];
		for (int i = 0; i < JPFCMHEDDEJ.Length; i++)
		{
			array[i] = JPFCMHEDDEJ[i];
		}
		JPFCMHEDDEJ = array;
	}

	public void NIJCKENBIHJ()
	{
		EFKAPPDPPJB = -1;
		CCFNJIAIHMB = 0;
		JPFCMHEDDEJ = new OHAAMEAOJMG[512];
	}

	public object CACECLIBKJB(int JFDBEBMJNEE, object BPHHALPPCME)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < CCFNJIAIHMB)
		{
			object bPNAMLNEDMJ = JPFCMHEDDEJ[JFDBEBMJNEE].BPNAMLNEDMJ;
			JPFCMHEDDEJ[JFDBEBMJNEE].BPNAMLNEDMJ = BPHHALPPCME;
			return bPNAMLNEDMJ;
		}
		return null;
	}
}
