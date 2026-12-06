using System.Collections.Generic;

public sealed class GGJOBGPAADJ : DDJFMGGEOIM
{
	private readonly List<CKCHGMELCHC> CCCFAIOPKJL = new List<CKCHGMELCHC>();

	public int PLOJGEPEHHL => CCCFAIOPKJL.Count;

	public GGJOBGPAADJ(uint ACOMAGONNML)
	{
		EKCCPGLPNLH dataById = LKPKEOCIFAI.AGCOKLBKHAL.GetDataById(ACOMAGONNML);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			CCCFAIOPKJL.Add(new CKCHGMELCHC(item));
		}
		JDFJOKBIIHK();
	}

	public T EPBOJBGFODO<T>(int JFDBEBMJNEE) where T : class, BFOEJOFNAPB
	{
		return CCCFAIOPKJL.PIDHLKAKPIE(JFDBEBMJNEE) as T;
	}

	public void JDFJOKBIIHK()
	{
		CCCFAIOPKJL.Sort((CKCHGMELCHC a, CKCHGMELCHC b) =>
		{
			int num = 0;
			int value = 0;
			if (a.BADCBGPKNCM.CEBFNMDHFAA)
			{
				num = 1;
			}
			else if (a.BADCBGPKNCM.PNPKGJGDIMB)
			{
				num = -1;
			}
			if (b.BADCBGPKNCM.CEBFNMDHFAA)
			{
				value = 1;
			}
			else if (b.BADCBGPKNCM.PNPKGJGDIMB)
			{
				value = -1;
			}
			int num2 = num.CompareTo(value);
			return (num2 == 0) ? a.BADCBGPKNCM.BJHIGAPDGBP.CompareTo(b.BADCBGPKNCM.BJHIGAPDGBP) : num2;
		});
	}
}
