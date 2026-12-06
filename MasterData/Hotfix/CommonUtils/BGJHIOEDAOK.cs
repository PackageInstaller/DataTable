using System.Collections.Generic;
using System.Linq;

public class BGJHIOEDAOK<T> : MHENBDMLMAE
{
	private List<T> ONNIHCONMJO;

	private List<T> PPHDHMKIAHI;

	public List<T> FHOCCMMBGML => PPHDHMKIAHI;

	public int IKAKKFONOGG => ONNIHCONMJO.Count;

	public int AJDFKJPHGDK => PPHDHMKIAHI.Count;

	public BGJHIOEDAOK(List<T> MBCBLLHBBOO, List<T> CHLMILMKJJG)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ <= checked(/*Error near IL_0014: Stack underflow*/ * /*Error near IL_0014: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001b: Stack underflow*/ < /*Error near IL_001b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001b: Invalid branch target*/;
	}

	public BGJHIOEDAOK(List<T> MBCBLLHBBOO)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ <= checked(/*Error near IL_0014: Stack underflow*/ * /*Error near IL_0014: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001b: Stack underflow*/ < /*Error near IL_001b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001b: Invalid branch target*/;
	}

	public void Clear()
	{
		global::CBJBMMNFNCJ<List<T>>.ReleaseGlobal(PPHDHMKIAHI);
		global::CBJBMMNFNCJ<List<T>>.ReleaseGlobal(ONNIHCONMJO);
	}

	public T HABMOJJNJJD(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= IKAKKFONOGG)
		{
			return default;
		}
		return ONNIHCONMJO.get_Item(JFDBEBMJNEE);
	}

	public BGJHIOEDAOK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public void FOGOPJIEIOD(T OIAPNLFMIFI, IEqualityComparer<T> LDGMPMNJILM = null)
	{
		if (LDGMPMNJILM != null)
		{
			if (!PPHDHMKIAHI.Contains(OIAPNLFMIFI, LDGMPMNJILM))
			{
				PPHDHMKIAHI.Add(OIAPNLFMIFI);
			}
		}
		else if (!PPHDHMKIAHI.Contains(OIAPNLFMIFI))
		{
			PPHDHMKIAHI.Add(OIAPNLFMIFI);
		}
	}

	public void ANEHJKIPBIB(List<T> MBCBLLHBBOO)
	{
		ONNIHCONMJO = global::CBJBMMNFNCJ<List<T>>.BPNNBLKPKGL();
		PPHDHMKIAHI = global::CBJBMMNFNCJ<List<T>>.BPNNBLKPKGL();
		ONNIHCONMJO.Clear();
		ONNIHCONMJO.AddRange(MBCBLLHBBOO);
		PPHDHMKIAHI.Clear();
	}

	public void DCHKNKLFPOG(T OIAPNLFMIFI)
	{
		PPHDHMKIAHI.Add(OIAPNLFMIFI);
	}

	public T PJPOEDFBFHL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= AJDFKJPHGDK)
		{
			return default;
		}
		return PPHDHMKIAHI.get_Item(JFDBEBMJNEE);
	}

	public T KFIGJJGJPPH()
	{
		if (PPHDHMKIAHI != null && PPHDHMKIAHI.Count > 0)
		{
			return PPHDHMKIAHI.Last();
		}
		return default;
	}
}
