using System.Collections.Generic;

public class IOINBDDJEEL<T, T1> where T : class where T1 : IComparer<T>, new()
{
	public List<T> FJCKKPPFOEF;

	public T LFNHKDKPGGD;

	public T1 NGPEIPDJFHH;

	public int PLOJGEPEHHL => FJCKKPPFOEF.Count;

	public bool LDLOOKIHCMO(T OIAPNLFMIFI)
	{
		if (LFNHKDKPGGD == null)
		{
			LFNHKDKPGGD = OIAPNLFMIFI;
			return true;
		}
		ref T1 nGPEIPDJFHH = ref NGPEIPDJFHH;
		T lFNHKDKPGGD = LFNHKDKPGGD;
		if (nGPEIPDJFHH.Compare(OIAPNLFMIFI, lFNHKDKPGGD) > 0)
		{
			FJCKKPPFOEF.Add(LFNHKDKPGGD);
			LFNHKDKPGGD = OIAPNLFMIFI;
			return true;
		}
		FJCKKPPFOEF.Add(OIAPNLFMIFI);
		return false;
	}

	public bool BPHECINOEEH(T OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == LFNHKDKPGGD)
		{
			if (FJCKKPPFOEF.Count == 0)
			{
				LFNHKDKPGGD = null;
			}
			else
			{
				FJCKKPPFOEF.Sort(NGPEIPDJFHH);
				int index = FJCKKPPFOEF.Count - 1;
				LFNHKDKPGGD = FJCKKPPFOEF.get_Item(index);
				FJCKKPPFOEF.RemoveAt(index);
			}
			return true;
		}
		FJCKKPPFOEF.Remove(OIAPNLFMIFI);
		return false;
	}

	public IOINBDDJEEL(int HGBFLAPDKOG)
	{
		FJCKKPPFOEF = new List<T>(HGBFLAPDKOG);
		NGPEIPDJFHH = new T1();
	}

	public void NIJCKENBIHJ()
	{
		FJCKKPPFOEF?.Clear();
		FJCKKPPFOEF = null;
		LFNHKDKPGGD = null;
		NGPEIPDJFHH = default;
	}

	public void GGMBBFPLMHH()
	{
		FJCKKPPFOEF?.Clear();
	}
}
