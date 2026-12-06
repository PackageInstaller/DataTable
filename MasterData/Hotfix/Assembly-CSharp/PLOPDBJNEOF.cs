using System;
using System.Collections.Generic;

public class PLOPDBJNEOF : PENCEDNKCJF, NCHPLJBFKFF, FOJPBCHNAHH
{
	private Dictionary<uint, ulong> BGBGFDGOLHP;

	private Dictionary<uint, ulong> HEFFAEKINIA;

	private Dictionary<uint, byte> NICFCMCJFBI = new Dictionary<uint, byte>(500);

	private Dictionary<uint, byte> LMJBEEFHPMH = new Dictionary<uint, byte>(50);

	private HashSet<KIFBGHNCLDL> KBPHPECOPCE = new HashSet<KIFBGHNCLDL>();

	public override AAMLGCPGCCG DEEJLMOGKGK
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void FPBLINBGBJN(KIFBGHNCLDL BOJGDDBFBII)
	{
	}

	public int ADHALFPPOPA(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		uint key = this.JCCBHEGMGMO((int)MDLJCPCEJCM, (int)JNMGEKPDOCF);
		if (BGBGFDGOLHP.TryGetValue(key, out var value))
		{
			return (int)this.LHMLJGCBMMK(value, BCHEKAFGDPE.HighLand);
		}
		return 0;
	}

	public bool ILGCLGJKIEJ(uint CLPIBAHMDDP, out ulong IMBDBDFDNLH)
	{
		if (HEFFAEKINIA == null)
		{
			IMBDBDFDNLH = 0uL;
			return false;
		}
		return HEFFAEKINIA.TryGetValue(CLPIBAHMDDP, out IMBDBDFDNLH);
	}

	public void ACLHBKFBMLL(uint JFDBEBMJNEE, MECEKLKGAAF MPPLOEEBFJH, uint NNCCABNHDEN)
	{
		if (MPPLOEEBFJH.MDOEPDEILIN != 0L)
		{
			if (HEFFAEKINIA == null)
			{
				HEFFAEKINIA = new Dictionary<uint, ulong>((int)NNCCABNHDEN);
			}
			HEFFAEKINIA.Add(JFDBEBMJNEE, MPPLOEEBFJH.MDOEPDEILIN);
		}
	}

	public override void NNMFJHDJDNC()
	{
		BGBGFDGOLHP?.Clear();
		NICFCMCJFBI.Clear();
		KBPHPECOPCE?.Clear();
		LMJBEEFHPMH?.Clear();
		HEFFAEKINIA?.Clear();
	}

	public bool ALAHEBEHJOD(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		uint key = this.ENMFGFLFNMM((int)MDLJCPCEJCM, (int)JNMGEKPDOCF);
		if (LMJBEEFHPMH.TryGetValue(key, out var value))
		{
			return value > 0;
		}
		return false;
	}

	public bool FIKJLMFHNGB(uint MDLJCPCEJCM, uint JNMGEKPDOCF, int AOJBNODNNOG)
	{
		uint key = this.JCCBHEGMGMO((int)MDLJCPCEJCM, (int)JNMGEKPDOCF);
		bool flag = false;
		if (BGBGFDGOLHP.TryGetValue(key, out var value))
		{
			bool flag2 = this.LHMLJGCBMMK(value, BCHEKAFGDPE.HighLand) == AOJBNODNNOG;
			flag = this.LHMLJGCBMMK(value, BCHEKAFGDPE.WalkBlock) == 0;
			if (!(flag2 & flag))
			{
				return false;
			}
		}
		else if (AOJBNODNNOG != 0)
		{
			return false;
		}
		if (NICFCMCJFBI.TryGetValue(key, out var value2) && value2 > 0)
		{
			return false;
		}
		return true;
	}

	public void BNKNFMMGPKK(KIFBGHNCLDL BOJGDDBFBII)
	{
		if (KBPHPECOPCE.Contains(BOJGDDBFBII))
		{
			return;
		}
		KBPHPECOPCE.Add(BOJGDDBFBII);
		EPPHEMNPBBA(BOJGDDBFBII);
		ulong[] array = BOJGDDBFBII.OJDLLPPNELP;
		if (array == null)
		{
			return;
		}
		for (uint num = 0u; num < array.Length; num++)
		{
			uint key = BOJGDDBFBII.AIDFDIJELGP(num);
			if (this.LHMLJGCBMMK(array[num], BCHEKAFGDPE.WalkBlock) != 0)
			{
				if (NICFCMCJFBI.TryGetValue(key, out var value))
				{
					NICFCMCJFBI.set_Item(key, (byte)Math.Max(0, value + 1));
				}
				else
				{
					NICFCMCJFBI.Add(key, 1);
				}
			}
		}
	}

	private void EPPHEMNPBBA(KIFBGHNCLDL BOJGDDBFBII)
	{
	}

	private void OIJEEHFDADP(KIFBGHNCLDL BOJGDDBFBII)
	{
	}

	private void DPBBEOLJAKL(KIFBGHNCLDL BOJGDDBFBII)
	{
	}

	public void FOBINIKAPCH(uint JFDBEBMJNEE, MECEKLKGAAF MPPLOEEBFJH, uint NNCCABNHDEN)
	{
		if (MPPLOEEBFJH.MDOEPDEILIN != 0L)
		{
			if (BGBGFDGOLHP == null)
			{
				BGBGFDGOLHP = new Dictionary<uint, ulong>((int)NNCCABNHDEN);
			}
			BGBGFDGOLHP.Add(JFDBEBMJNEE, MPPLOEEBFJH.MDOEPDEILIN);
		}
	}

	public bool KAJEPDDIKGD(NCNLJOAEJGK PLBJLNMMDCI, ref MLCFBHCIGGH FJOHFBDLKDH)
	{
		if (DKJAJHIHMBN.NPNANFOCKBI(PLBJLNMMDCI, out var DLJDFEKGJJH) && DLJDFEKGJJH.JJMJPJLAOHN(FJOHFBDLKDH.MKCJOCBBDMM))
		{
			return true;
		}
		uint cLPIBAHMDDP = this.ENMFGFLFNMM(PLBJLNMMDCI.HMAFMFPMMAA, PLBJLNMMDCI.PDJKLHDPGMC);
		ILGCLGJKIEJ(cLPIBAHMDDP, out var IMBDBDFDNLH);
		return this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.BigGridCenterOccupied) == 1;
	}

	public bool LDCMFHBLAFC(uint MDLJCPCEJCM, uint JNMGEKPDOCF, MAJHKFJDPAL PAPJDGEPNMB)
	{
		uint cLPIBAHMDDP = this.ENMFGFLFNMM((int)MDLJCPCEJCM, (int)JNMGEKPDOCF);
		ILGCLGJKIEJ(cLPIBAHMDDP, out var IMBDBDFDNLH);
		bool flag = false;
		switch (PAPJDGEPNMB)
		{
		case MAJHKFJDPAL.UP:
			flag = this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.BigGridTopBlock) == 1;
			break;
		case MAJHKFJDPAL.Right:
			flag = this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.BigGridRightBlock) == 1;
			break;
		case MAJHKFJDPAL.Down:
			flag = this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.BigGridBottomBlock) == 1;
			break;
		case MAJHKFJDPAL.Left:
			flag = this.LHMLJGCBMMK(IMBDBDFDNLH, BCHEKAFGDPE.BigGridLeftBlock) == 1;
			break;
		}
		return !flag;
	}

	public bool AAGNKKPCGJB(uint MDLJCPCEJCM, uint JNMGEKPDOCF, int AOJBNODNNOG)
	{
		uint key = this.JCCBHEGMGMO((int)MDLJCPCEJCM, (int)JNMGEKPDOCF);
		if (BGBGFDGOLHP.TryGetValue(key, out var value) && this.LHMLJGCBMMK(value, BCHEKAFGDPE.HighLand) != AOJBNODNNOG)
		{
			return false;
		}
		if (NICFCMCJFBI.TryGetValue(key, out var value2) && value2 > 0)
		{
			return false;
		}
		return true;
	}

	public void JNOKAIPICNO(KIFBGHNCLDL BOJGDDBFBII)
	{
		ulong[] array = BOJGDDBFBII.OJDLLPPNELP;
		if (!KBPHPECOPCE.Contains(BOJGDDBFBII))
		{
			return;
		}
		KBPHPECOPCE.Remove(BOJGDDBFBII);
		OIJEEHFDADP(BOJGDDBFBII);
		if (array == null)
		{
			return;
		}
		for (uint num = 0u; num < array.Length; num++)
		{
			uint key = BOJGDDBFBII.AIDFDIJELGP(num);
			if (this.LHMLJGCBMMK(array[num], BCHEKAFGDPE.WalkBlock) != 0 && NICFCMCJFBI.TryGetValue(key, out var value))
			{
				NICFCMCJFBI.set_Item(key, (byte)Math.Max(0, value - 1));
			}
		}
	}

	public bool DHELAPBFPMN(uint CLPIBAHMDDP, out ulong IMBDBDFDNLH)
	{
		if (BGBGFDGOLHP == null)
		{
			IMBDBDFDNLH = 0uL;
			return false;
		}
		return BGBGFDGOLHP.TryGetValue(CLPIBAHMDDP, out IMBDBDFDNLH);
	}
}
