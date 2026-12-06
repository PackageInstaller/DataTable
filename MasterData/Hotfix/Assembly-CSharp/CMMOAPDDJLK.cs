using System;
using UnityEngine;

public class CMMOAPDDJLK
{
	public enum JLNMPDOCBGM
	{
		Linear,
		EaseIn,
		EaseOut,
		EaseInOut,
		BounceIn,
		BounceOut
	}

	public enum KBEHCFEKCGO
	{
		Once,
		Loop,
		PingPong
	}

	public JLNMPDOCBGM FGEAAFIPBCE;

	public KBEHCFEKCGO CANCDAMJPBC;

	public float MKLGCENPBKL = 1f;

	private float DEFLMMOGHLJ;

	private float MNONBMJLDJE = 1000f;

	private float PDHEIDICFMN;

	public Action<float, bool> LKOLLIOIEBI;

	public float IPIBCBBFPHP
	{
		get
		{
			if (MKLGCENPBKL == 0f)
			{
				return 1000f;
			}
			if (DEFLMMOGHLJ != MKLGCENPBKL)
			{
				DEFLMMOGHLJ = MKLGCENPBKL;
				MNONBMJLDJE = Mathf.Abs(1f / MKLGCENPBKL) * Mathf.Sign(MNONBMJLDJE);
			}
			return MNONBMJLDJE;
		}
	}

	public float HNPFLMBBAOM
	{
		get
		{
			return PDHEIDICFMN;
		}
		set
		{
			PDHEIDICFMN = Mathf.Clamp01(value);
		}
	}

	public void JGKBJNMGBKI(float JOBJBBLOBDP, bool OGLKPEKPCIA)
	{
		float num = Mathf.Clamp01(JOBJBBLOBDP);
		if (FGEAAFIPBCE == JLNMPDOCBGM.EaseIn)
		{
			num = 1f - Mathf.Sin((float)Math.PI / 2f * (1f - num));
		}
		else if (FGEAAFIPBCE == JLNMPDOCBGM.EaseOut)
		{
			num = Mathf.Sin((float)Math.PI / 2f * num);
		}
		else if (FGEAAFIPBCE == JLNMPDOCBGM.EaseInOut)
		{
			num -= Mathf.Sin(num * ((float)Math.PI * 2f)) / ((float)Math.PI * 2f);
		}
		else if (FGEAAFIPBCE == JLNMPDOCBGM.BounceIn)
		{
			num = CGNFMALKJLG(num);
		}
		else if (FGEAAFIPBCE == JLNMPDOCBGM.BounceOut)
		{
			num = 1f - CGNFMALKJLG(1f - num);
		}
		if (LKOLLIOIEBI != null)
		{
			LKOLLIOIEBI(num, OGLKPEKPCIA);
		}
	}

	public void IBPDCPJCJML()
	{
		if (PDHEIDICFMN > 0f)
		{
			MNONBMJLDJE = 0f - IPIBCBBFPHP;
		}
		else
		{
			MNONBMJLDJE = Mathf.Abs(IPIBCBBFPHP);
		}
	}

	public void JGOJNNBNGOH()
	{
		PDHEIDICFMN = ((IPIBCBBFPHP < 0f) ? 1f : 0f);
		JGKBJNMGBKI(PDHEIDICFMN, OGLKPEKPCIA: false);
	}

	private float CGNFMALKJLG(float AANCOLACKNB)
	{
		AANCOLACKNB = ((AANCOLACKNB < 0.363636f) ? (7.5685f * AANCOLACKNB * AANCOLACKNB) : ((AANCOLACKNB < 0.727272f) ? (7.5625f * (AANCOLACKNB -= 0.545454f) * AANCOLACKNB + 0.75f) : ((!(AANCOLACKNB < 0.90909f)) ? (7.5625f * (AANCOLACKNB -= 0.9545454f) * AANCOLACKNB + 63f / 64f) : (7.5625f * (AANCOLACKNB -= 0.818181f) * AANCOLACKNB + 0.9375f))));
		return AANCOLACKNB;
	}

	public void PADJHECFOCO(bool KJHBGFCCFCE)
	{
		MNONBMJLDJE = Mathf.Abs(IPIBCBBFPHP);
		if (!KJHBGFCCFCE)
		{
			MNONBMJLDJE = 0f - MNONBMJLDJE;
		}
	}

	public void Update(float LNMBPJHDCHD)
	{
		PDHEIDICFMN += ((MKLGCENPBKL == 0f) ? 1f : (IPIBCBBFPHP * LNMBPJHDCHD));
		if (CANCDAMJPBC == KBEHCFEKCGO.Loop)
		{
			if (PDHEIDICFMN > 1f)
			{
				PDHEIDICFMN -= Mathf.Floor(PDHEIDICFMN);
			}
		}
		else if (CANCDAMJPBC == KBEHCFEKCGO.PingPong)
		{
			if (PDHEIDICFMN > 1f)
			{
				PDHEIDICFMN = 1f - (PDHEIDICFMN - Mathf.Floor(PDHEIDICFMN));
				MNONBMJLDJE = 0f - MNONBMJLDJE;
			}
			else if (PDHEIDICFMN < 0f)
			{
				PDHEIDICFMN = 0f - PDHEIDICFMN;
				PDHEIDICFMN -= Mathf.Floor(PDHEIDICFMN);
				MNONBMJLDJE = 0f - MNONBMJLDJE;
			}
		}
		if (CANCDAMJPBC == KBEHCFEKCGO.Once && (MKLGCENPBKL == 0f || PDHEIDICFMN > 1f || PDHEIDICFMN < 0f))
		{
			PDHEIDICFMN = Mathf.Clamp01(PDHEIDICFMN);
			JGKBJNMGBKI(PDHEIDICFMN, OGLKPEKPCIA: true);
		}
		else
		{
			JGKBJNMGBKI(PDHEIDICFMN, OGLKPEKPCIA: false);
		}
	}
}
