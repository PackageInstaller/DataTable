using System.Collections.Generic;

public abstract class JIEEAGHKNAG
{
	private HashSet<int> FGJFGAAMIIE;

	private HashSet<int> BCKNLDNKCLM;

	private HashSet<int> LDHOCPKBMKB;

	private Dictionary<int, int> GELHLOOOONM;

	public abstract void FMLOJIJGJJI();

	protected void LPPAJJGAGKC(int EPNADLJEHFK, int BFNMHCFDELN)
	{
		if (GELHLOOOONM.ContainsKey(EPNADLJEHFK))
		{
			GELHLOOOONM.set_Item(EPNADLJEHFK, BFNMHCFDELN);
		}
		else
		{
			GELHLOOOONM.Add(EPNADLJEHFK, BFNMHCFDELN);
		}
	}

	public bool EHDONGCDJLJ(int BCBKNDJHGPA)
	{
		return LDHOCPKBMKB.Contains(BCBKNDJHGPA);
	}

	public bool ICIFDJHPNMF(int BHOPBHFMHPI)
	{
		return FGJFGAAMIIE.Contains(BHOPBHFMHPI);
	}

	protected abstract int[] LONBKAIMIII();

	public virtual void BKLNOBHICGJ()
	{
	}

	protected abstract HALJAIKBOBG[] LPFHHOHHKLM();

	public void LPGHBBNLIFA()
	{
		GELHLOOOONM = new Dictionary<int, int>();
		FGJFGAAMIIE = new HashSet<int>();
		int[] array = LONBKAIMIII();
		if (array != null)
		{
			int[] array2 = array;
			foreach (int item in array2)
			{
				FGJFGAAMIIE.Add(item);
			}
		}
		BCKNLDNKCLM = new HashSet<int>();
		CKKFCMOLEHN[] array3 = OGOGCEHHALG();
		if (array3 != null)
		{
			CKKFCMOLEHN[] array4 = array3;
			foreach (CKKFCMOLEHN item2 in array4)
			{
				BCKNLDNKCLM.Add((int)item2);
			}
		}
		HALJAIKBOBG[] array5 = LPFHHOHHKLM();
		LDHOCPKBMKB = new HashSet<int>();
		if (array5 != null)
		{
			HALJAIKBOBG[] array6 = array5;
			foreach (HALJAIKBOBG item3 in array6)
			{
				LDHOCPKBMKB.Add((int)item3);
			}
		}
	}

	public void EFNKABBDJLN()
	{
		BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.JJOGKFNAFNM(this);
	}

	public virtual void MODICEEOPPK()
	{
	}

	public Dictionary<int, int> MDAHDHKODKB()
	{
		return GELHLOOOONM;
	}

	protected abstract CKKFCMOLEHN[] OGOGCEHHALG();

	public bool GEMKHIJBEIM(int BCBKNDJHGPA)
	{
		return BCKNLDNKCLM.Contains(BCBKNDJHGPA);
	}

	protected JIEEAGHKNAG()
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
}
