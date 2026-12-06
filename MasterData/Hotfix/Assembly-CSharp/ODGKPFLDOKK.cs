using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultMember("Item")]
public class ODGKPFLDOKK<T>
{
	public delegate int LFBIKMIFAKK(T MDANKFBCFDK, T KOKKONFAHHP);

	public T[] EJAPKFKLGAL;

	[CompilerGenerated]
	private int HMJKKPIBBJP__BackingField;

	public int OCIPEFDNGOB
	{
		[CompilerGenerated]
		get
		{
			return HMJKKPIBBJP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HMJKKPIBBJP__BackingField = value;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: DebuggerHidden]
	public T JOKJKBCBJAG(int LMOJOLOLOCJ)
	{
		return EJAPKFKLGAL[LMOJOLOLOCJ];
	}

	public void HPBNKJPDKIC(int LMOJOLOLOCJ, T IMBDBDFDNLH)
	{
		EJAPKFKLGAL[LMOJOLOLOCJ] = value;
	}

	public int NGHAKMHBNEA(T OIAPNLFMIFI)
	{
		if (EJAPKFKLGAL == null)
		{
			return -1;
		}
		for (int i = 0; i < OCIPEFDNGOB; i++)
		{
			if (EJAPKFKLGAL[i].Equals(OIAPNLFMIFI))
			{
				return i;
			}
		}
		return -1;
	}

	private void GLNDJMEGDLO()
	{
		T[] array = ((EJAPKFKLGAL != null) ? new T[Mathf.Max(EJAPKFKLGAL.Length << 1, 32)] : new T[32]);
		if (EJAPKFKLGAL != null && OCIPEFDNGOB > 0)
		{
			EJAPKFKLGAL.CopyTo(array, 0);
		}
		EJAPKFKLGAL = array;
	}

	public void NIJCKENBIHJ()
	{
		OCIPEFDNGOB = 0;
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public IEnumerator<T> GGGLCIHLBOA()
	{
		if (EJAPKFKLGAL != null)
		{
			int i = 0;
			while (i < OCIPEFDNGOB)
			{
				yield return EJAPKFKLGAL[i];
				int num = i + 1;
				i = num;
			}
		}
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public void IEHIOEDNFAH(LFBIKMIFAKK JJEBDHHFPMK)
	{
		int num = 0;
		int num2 = OCIPEFDNGOB - 1;
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = num; i < num2; i++)
			{
				if (JJEBDHHFPMK(EJAPKFKLGAL[i], EJAPKFKLGAL[i + 1]) > 0)
				{
					T val = EJAPKFKLGAL[i];
					EJAPKFKLGAL[i] = EJAPKFKLGAL[i + 1];
					EJAPKFKLGAL[i + 1] = val;
					flag = true;
				}
				else if (!flag)
				{
					num = ((i != 0) ? (i - 1) : 0);
				}
			}
		}
	}

	public T[] KKCFPCJKOFF()
	{
		JDEOKGAFPHG();
		return EJAPKFKLGAL;
	}

	public bool IFJABGMAMOB(T OIAPNLFMIFI, EqualityComparer<T> AHKALHOKMGB = null)
	{
		if (EJAPKFKLGAL == null)
		{
			return false;
		}
		if (AHKALHOKMGB == null)
		{
			AHKALHOKMGB = EqualityComparer<T>.Default;
		}
		for (int i = 0; i < OCIPEFDNGOB; i++)
		{
			if (AHKALHOKMGB.Equals(EJAPKFKLGAL[i], OIAPNLFMIFI))
			{
				return true;
			}
		}
		return false;
	}

	public void LANOHJBHLHJ(int JFDBEBMJNEE, T OIAPNLFMIFI)
	{
		if (EJAPKFKLGAL == null || OCIPEFDNGOB == EJAPKFKLGAL.Length)
		{
			GLNDJMEGDLO();
		}
		if (JFDBEBMJNEE > -1 && JFDBEBMJNEE < OCIPEFDNGOB)
		{
			for (int num = OCIPEFDNGOB; num > JFDBEBMJNEE; num--)
			{
				EJAPKFKLGAL[num] = EJAPKFKLGAL[num - 1];
			}
			EJAPKFKLGAL[JFDBEBMJNEE] = OIAPNLFMIFI;
			int iMBDBDFDNLH = OCIPEFDNGOB + 1;
			OCIPEFDNGOB = iMBDBDFDNLH;
		}
		else
		{
			LDLOOKIHCMO(OIAPNLFMIFI);
		}
	}

	public bool BPHECINOEEH(T OIAPNLFMIFI)
	{
		if (EJAPKFKLGAL != null)
		{
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			for (int i = 0; i < OCIPEFDNGOB; i++)
			{
				if (equalityComparer.Equals(EJAPKFKLGAL[i], OIAPNLFMIFI))
				{
					int iMBDBDFDNLH = OCIPEFDNGOB - 1;
					OCIPEFDNGOB = iMBDBDFDNLH;
					EJAPKFKLGAL[i] = default;
					for (int j = i; j < OCIPEFDNGOB; j++)
					{
						EJAPKFKLGAL[j] = EJAPKFKLGAL[j + 1];
					}
					EJAPKFKLGAL[OCIPEFDNGOB] = default;
					return true;
				}
			}
		}
		return false;
	}

	private void JDEOKGAFPHG()
	{
		if (OCIPEFDNGOB > 0)
		{
			if (OCIPEFDNGOB < EJAPKFKLGAL.Length)
			{
				T[] array = new T[OCIPEFDNGOB];
				for (int i = 0; i < OCIPEFDNGOB; i++)
				{
					array[i] = EJAPKFKLGAL[i];
				}
				EJAPKFKLGAL = array;
			}
		}
		else
		{
			EJAPKFKLGAL = null;
		}
	}

	public ODGKPFLDOKK()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LNCCPPNBIDH(int JFDBEBMJNEE)
	{
		if (EJAPKFKLGAL != null && JFDBEBMJNEE > -1 && JFDBEBMJNEE < OCIPEFDNGOB)
		{
			int iMBDBDFDNLH = OCIPEFDNGOB - 1;
			OCIPEFDNGOB = iMBDBDFDNLH;
			EJAPKFKLGAL[JFDBEBMJNEE] = default;
			for (int i = JFDBEBMJNEE; i < OCIPEFDNGOB; i++)
			{
				EJAPKFKLGAL[i] = EJAPKFKLGAL[i + 1];
			}
			EJAPKFKLGAL[OCIPEFDNGOB] = default;
		}
	}

	public T OEAKDHDOBMI()
	{
		if (EJAPKFKLGAL != null && OCIPEFDNGOB != 0)
		{
			T result = EJAPKFKLGAL[--OCIPEFDNGOB];
			EJAPKFKLGAL[OCIPEFDNGOB] = default;
			return result;
		}
		return default;
	}

	public void LDLOOKIHCMO(T OIAPNLFMIFI)
	{
		if (EJAPKFKLGAL == null || OCIPEFDNGOB == EJAPKFKLGAL.Length)
		{
			GLNDJMEGDLO();
		}
		EJAPKFKLGAL[OCIPEFDNGOB++] = OIAPNLFMIFI;
	}

	public void GCOIBHGFMOC()
	{
		OCIPEFDNGOB = 0;
		EJAPKFKLGAL = null;
	}
}
