using System;
using System.Collections.Generic;

public abstract class HMMPNNDHHED<T>
{
	private List<T> CHKDPBCKLNO;

	private int LLEOICKEPPF;

	public int PLOJGEPEHHL => LLEOICKEPPF;

	public void OEAKDHDOBMI()
	{
		if (LLEOICKEPPF > 1)
		{
			LLEOICKEPPF--;
			CHKDPBCKLNO.set_Item(0, CHKDPBCKLNO.get_Item(LLEOICKEPPF));
			CHKDPBCKLNO.RemoveAt(LLEOICKEPPF);
			HGFHEIMLEMJ(0);
		}
		else if (LLEOICKEPPF > 0)
		{
			CHKDPBCKLNO.RemoveAt(0);
			LLEOICKEPPF--;
		}
	}

	protected void HGFHEIMLEMJ(int JFDBEBMJNEE)
	{
		T value = CHKDPBCKLNO.get_Item(JFDBEBMJNEE);
		while (JFDBEBMJNEE < LLEOICKEPPF)
		{
			int num = 2 * JFDBEBMJNEE + 1;
			int num2 = num + 1;
			int num3 = JFDBEBMJNEE;
			if (num < LLEOICKEPPF && KFFFOLPGEBE(CHKDPBCKLNO.get_Item(JFDBEBMJNEE), CHKDPBCKLNO.get_Item(num)) > 0)
			{
				CHKDPBCKLNO.set_Item(JFDBEBMJNEE, CHKDPBCKLNO.get_Item(num));
				num3 = num;
			}
			if (num2 < LLEOICKEPPF && KFFFOLPGEBE(CHKDPBCKLNO.get_Item(JFDBEBMJNEE), CHKDPBCKLNO.get_Item(num2)) > 0)
			{
				CHKDPBCKLNO.set_Item(JFDBEBMJNEE, CHKDPBCKLNO.get_Item(num2));
				num3 = num2;
			}
			if (num3 == JFDBEBMJNEE)
			{
				break;
			}
			JFDBEBMJNEE = num3;
		}
		CHKDPBCKLNO.set_Item(JFDBEBMJNEE, value);
	}

	protected abstract int KFFFOLPGEBE(T EPKAPFGDHLC, T BOHOHMJLCFC);

	public void NIJCKENBIHJ()
	{
		CHKDPBCKLNO.Clear();
		LLEOICKEPPF = 0;
	}

	public HMMPNNDHHED()
	{
		CHKDPBCKLNO = new List<T>();
	}

	protected void MGPOFMFPBOF(int JFDBEBMJNEE)
	{
		T val = CHKDPBCKLNO.get_Item(JFDBEBMJNEE);
		while (JFDBEBMJNEE > 0)
		{
			int num = (JFDBEBMJNEE - 1) / 2;
			if (KFFFOLPGEBE(val, CHKDPBCKLNO.get_Item(num)) >= 0)
			{
				break;
			}
			CHKDPBCKLNO.set_Item(JFDBEBMJNEE, CHKDPBCKLNO.get_Item(num));
			JFDBEBMJNEE = num;
		}
		CHKDPBCKLNO.set_Item(JFDBEBMJNEE, val);
	}

	public T CFKOBCFICMC()
	{
		if (LLEOICKEPPF <= 0)
		{
			throw new Exception("It is empty in the heap");
		}
		return CHKDPBCKLNO.get_Item(0);
	}

	public void DKFGGMGIDHM(T DMLAAAJAFLL)
	{
		CHKDPBCKLNO.Add(DMLAAAJAFLL);
		CHKDPBCKLNO.set_Item(LLEOICKEPPF, DMLAAAJAFLL);
		MGPOFMFPBOF(LLEOICKEPPF);
		LLEOICKEPPF++;
	}
}
