using System;

public class GBGBHFHOEKN<T>
{
	private T[] NFOPOHMMPGD;

	private int OCIPEFDNGOB;

	private Comparison<T> OLEBHCLNFGB;

	public int PLOJGEPEHHL => OCIPEFDNGOB;

	public void EMJEAFPFMAO()
	{
		if (OCIPEFDNGOB > 1)
		{
			for (int num = OCIPEFDNGOB / 2 - 1; num >= 0; num--)
			{
				T oIAPNLFMIFI = NFOPOHMMPGD[num];
				FGBNDBJDECH(num, oIAPNLFMIFI);
			}
		}
	}

	public void KGCAKNEOCGF(T OIAPNLFMIFI)
	{
		if (OCIPEFDNGOB == NFOPOHMMPGD.Length)
		{
			LJGPEAEOAEF(OCIPEFDNGOB + 1);
		}
		int num = OCIPEFDNGOB;
		OCIPEFDNGOB++;
		int num2 = (num - 1) / 2;
		while (num > 0 && OLEBHCLNFGB(OIAPNLFMIFI, NFOPOHMMPGD[num2]) > 0)
		{
			NFOPOHMMPGD[num] = NFOPOHMMPGD[num2];
			num = num2;
			num2 = (num - 1) / 2;
		}
		NFOPOHMMPGD[num] = OIAPNLFMIFI;
	}

	public void NJCGHJAFHEF()
	{
		LJGPEAEOAEF(OCIPEFDNGOB);
	}

	private void FGBNDBJDECH(int INLLLLLKLDA, T OIAPNLFMIFI)
	{
		int num = INLLLLLKLDA;
		while (num < OCIPEFDNGOB)
		{
			int num2 = num * 2 + 1;
			if (num2 >= OCIPEFDNGOB)
			{
				break;
			}
			int num3 = num2 + 1;
			if (num3 < OCIPEFDNGOB && OLEBHCLNFGB(NFOPOHMMPGD[num3], NFOPOHMMPGD[num2]) > 0)
			{
				num2 = num3;
			}
			if (OLEBHCLNFGB(OIAPNLFMIFI, NFOPOHMMPGD[num2]) >= 0)
			{
				break;
			}
			NFOPOHMMPGD[num] = NFOPOHMMPGD[num2];
			num = num2;
		}
		NFOPOHMMPGD[num] = OIAPNLFMIFI;
	}

	public void NIJCKENBIHJ()
	{
		Array.Clear(NFOPOHMMPGD, 0, OCIPEFDNGOB);
		OCIPEFDNGOB = 0;
	}

	public T KMDEGGEEDPL()
	{
		if (OCIPEFDNGOB == 0)
		{
			throw new InvalidOperationException("Priority queue is empty.");
		}
		T result = NFOPOHMMPGD[0];
		OCIPEFDNGOB--;
		T oIAPNLFMIFI = NFOPOHMMPGD[OCIPEFDNGOB];
		NFOPOHMMPGD[OCIPEFDNGOB] = default;
		if (OCIPEFDNGOB > 0)
		{
			FGBNDBJDECH(0, oIAPNLFMIFI);
		}
		return result;
	}

	public GBGBHFHOEKN(int OIONPMGFGGK, Comparison<T> LLBGNGJDNEP)
	{
		if (OIONPMGFGGK < 16)
		{
			OIONPMGFGGK = 16;
		}
		NFOPOHMMPGD = new T[OIONPMGFGGK];
		OCIPEFDNGOB = 0;
		OLEBHCLNFGB = LLBGNGJDNEP ?? throw new ArgumentNullException("comparison can not be null");
	}

	public GBGBHFHOEKN(T[] DMLAAAJAFLL, Comparison<T> LLBGNGJDNEP)
	{
		if (DMLAAAJAFLL == null)
		{
			throw new ArgumentNullException("data");
		}
		OLEBHCLNFGB = LLBGNGJDNEP ?? throw new ArgumentNullException("comparison can not be null");
		OCIPEFDNGOB = DMLAAAJAFLL.Length;
		int num = Math.Max(16, OCIPEFDNGOB * 2);
		NFOPOHMMPGD = new T[num];
		if (DMLAAAJAFLL.Length != 0)
		{
			Array.Copy(DMLAAAJAFLL, NFOPOHMMPGD, DMLAAAJAFLL.Length);
		}
		EMJEAFPFMAO();
	}

	private void LJGPEAEOAEF(int MGIOHKEDDLC)
	{
		int num;
		for (num = 16; num < MGIOHKEDDLC; num *= 2)
		{
		}
		if (num != NFOPOHMMPGD.Length)
		{
			T[] array = new T[num];
			int num2 = Math.Min(OCIPEFDNGOB, num);
			if (num2 > 0)
			{
				Array.Copy(NFOPOHMMPGD, array, num2);
			}
			NFOPOHMMPGD = array;
		}
	}

	public T ABAGPCLKKKO()
	{
		if (OCIPEFDNGOB == 0)
		{
			throw new InvalidOperationException("Priority queue is empty.");
		}
		return NFOPOHMMPGD[0];
	}
}
