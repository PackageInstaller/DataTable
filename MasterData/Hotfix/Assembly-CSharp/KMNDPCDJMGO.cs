using System;
using UnityEngine;

public class KMNDPCDJMGO
{
	private float GHPNFLGBKDD;

	private float CBJMBGJMGIC;

	private float MFCKKAOJNPK;

	private float FIKGBNBAOAI;

	private bool PGGHCJILFJH;

	private bool MCLBKLBJFLL;

	private bool LNKOONMHMLB;

	private Action<float> ABFGFMNBKDO;

	private Action<bool> HAPIHHEIADM;

	private Action<float> OAFMEBBCDCJ;

	private float FCGDIMNBGPL()
	{
		return Mathf.Clamp((FIKGBNBAOAI - GHPNFLGBKDD) / (MFCKKAOJNPK - GHPNFLGBKDD), 0f, 1f);
	}

	public void Update(float PHLIBECGKMO)
	{
		if (!PGGHCJILFJH)
		{
			return;
		}
		FIKGBNBAOAI += PHLIBECGKMO;
		if (FIKGBNBAOAI >= MFCKKAOJNPK)
		{
			if (MCLBKLBJFLL)
			{
				IPAGHEDLKOH(HLJOCLGBCMH: false);
			}
			else if (!LNKOONMHMLB)
			{
				LNKOONMHMLB = true;
			}
		}
		float obj = FCGDIMNBGPL();
		OAFMEBBCDCJ?.Invoke(obj);
		if (LNKOONMHMLB && FIKGBNBAOAI - MFCKKAOJNPK >= CBJMBGJMGIC)
		{
			IPAGHEDLKOH(HLJOCLGBCMH: false);
		}
	}

	public void FJCKNDEFDKB(float MFCKKAOJNPK)
	{
		PGGHCJILFJH = true;
		FIKGBNBAOAI = 0f;
		this.MFCKKAOJNPK = MFCKKAOJNPK;
		float obj = FCGDIMNBGPL();
		ABFGFMNBKDO?.Invoke(obj);
	}

	private void IPAGHEDLKOH(bool HLJOCLGBCMH)
	{
		PGGHCJILFJH = false;
		HAPIHHEIADM?.Invoke(HLJOCLGBCMH);
	}

	public KMNDPCDJMGO(Action<float> ABFGFMNBKDO, Action<bool> HAPIHHEIADM, Action<float> OAFMEBBCDCJ, float GHPNFLGBKDD = 0f, float CBJMBGJMGIC = 4f)
	{
		this.ABFGFMNBKDO = ABFGFMNBKDO;
		this.HAPIHHEIADM = HAPIHHEIADM;
		this.OAFMEBBCDCJ = OAFMEBBCDCJ;
		this.GHPNFLGBKDD = GHPNFLGBKDD;
		this.CBJMBGJMGIC = CBJMBGJMGIC;
	}

	public void BNMIMODLHDJ(bool HLJOCLGBCMH)
	{
		if (FIKGBNBAOAI >= MFCKKAOJNPK)
		{
			IPAGHEDLKOH(HLJOCLGBCMH);
		}
		else if (HLJOCLGBCMH)
		{
			IPAGHEDLKOH(HLJOCLGBCMH);
		}
		else
		{
			MCLBKLBJFLL = true;
		}
	}
}
