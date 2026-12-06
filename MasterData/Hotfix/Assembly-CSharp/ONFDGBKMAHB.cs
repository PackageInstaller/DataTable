using UnityEngine;

public static class ONFDGBKMAHB
{
	public static void OEBMANJKJOO(this Animator JODIKCJCEIP, int IHCHOJFOAAJ, int IMBDBDFDNLH, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.SetInteger(IHCHOJFOAAJ, IMBDBDFDNLH);
		}
	}

	public static void PGNPJIDFOIF(this Animator JODIKCJCEIP, string LOFOELMBDBM, float IMBDBDFDNLH, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.SetFloat(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	public static bool GOAJKKDBDLI(this Animator JODIKCJCEIP, string LOFOELMBDBM)
	{
		if (JODIKCJCEIP == null)
		{
			return false;
		}
		int lEPFEOJODJI = Animator.StringToHash(LOFOELMBDBM);
		return JODIKCJCEIP.GOAJKKDBDLI(lEPFEOJODJI);
	}

	public static void HHPJPPAPFEG(this Animator JODIKCJCEIP, int IHCHOJFOAAJ, bool IMBDBDFDNLH, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.SetBool(IHCHOJFOAAJ, IMBDBDFDNLH);
		}
	}

	public static void HHPJPPAPFEG(this Animator JODIKCJCEIP, string LOFOELMBDBM, bool IMBDBDFDNLH, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.SetBool(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	public static void NKHPKKDCCLA(this Animator JODIKCJCEIP, int IHCHOJFOAAJ, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.ResetTrigger(IHCHOJFOAAJ);
		}
	}

	public static void PGNPJIDFOIF(this Animator JODIKCJCEIP, int IHCHOJFOAAJ, float IMBDBDFDNLH, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.SetFloat(IHCHOJFOAAJ, IMBDBDFDNLH);
		}
	}

	public static bool GOAJKKDBDLI(this Animator JODIKCJCEIP, int LEPFEOJODJI)
	{
		if (JODIKCJCEIP == null)
		{
			return false;
		}
		AnimatorControllerParameter[] parameters = JODIKCJCEIP.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].nameHash.Equals(LEPFEOJODJI))
			{
				return true;
			}
		}
		return false;
	}

	public static void NPLHKJDDACM(this Animator JODIKCJCEIP, string LOFOELMBDBM, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.SetTrigger(LOFOELMBDBM);
		}
	}

	public static void NPLHKJDDACM(this Animator JODIKCJCEIP, int IHCHOJFOAAJ, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.SetTrigger(IHCHOJFOAAJ);
		}
	}

	public static void NKHPKKDCCLA(this Animator JODIKCJCEIP, string LOFOELMBDBM, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.ResetTrigger(LOFOELMBDBM);
		}
	}

	public static void OEBMANJKJOO(this Animator JODIKCJCEIP, string LOFOELMBDBM, int IMBDBDFDNLH, bool BOAGOHBBDAA = true)
	{
		if (JODIKCJCEIP.AFFJPPPMDLD(BOAGOHBBDAA))
		{
			JODIKCJCEIP.SetInteger(LOFOELMBDBM, IMBDBDFDNLH);
		}
	}

	public static bool AFFJPPPMDLD(this Animator JODIKCJCEIP, bool BOAGOHBBDAA = true)
	{
		bool result = JODIKCJCEIP != null && JODIKCJCEIP.gameObject.activeInHierarchy;
		if (BOAGOHBBDAA && !(JODIKCJCEIP == null))
		{
			_ = JODIKCJCEIP.gameObject.activeInHierarchy;
		}
		return result;
	}
}
