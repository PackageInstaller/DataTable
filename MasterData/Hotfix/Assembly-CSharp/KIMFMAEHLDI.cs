using System;
using UnityEngine;

public class KIMFMAEHLDI
{
	private float GHPNFLGBKDD;

	private float CBJMBGJMGIC;

	private float MFCKKAOJNPK;

	private float FIKGBNBAOAI;

	private bool PGGHCJILFJH;

	private bool MCLBKLBJFLL;

	private bool LNKOONMHMLB;

	private Action<float, float> ABFGFMNBKDO;

	private Action<bool> HAPIHHEIADM;

	private Action<float, float> OAFMEBBCDCJ;

	public void FJCKNDEFDKB(float MFCKKAOJNPK)
	{
		PGGHCJILFJH = true;
		FIKGBNBAOAI = 0f;
		this.MFCKKAOJNPK = MFCKKAOJNPK;
		float arg = FCGDIMNBGPL();
		ABFGFMNBKDO?.Invoke(MFCKKAOJNPK, arg);
	}

	public KIMFMAEHLDI(Action<float, float> ABFGFMNBKDO, Action<bool> HAPIHHEIADM, Action<float, float> OAFMEBBCDCJ, float GHPNFLGBKDD = 0f, float CBJMBGJMGIC = 4f)
	{
		this.ABFGFMNBKDO = ABFGFMNBKDO;
		this.HAPIHHEIADM = HAPIHHEIADM;
		this.OAFMEBBCDCJ = OAFMEBBCDCJ;
		this.GHPNFLGBKDD = GHPNFLGBKDD;
		this.CBJMBGJMGIC = CBJMBGJMGIC;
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
		float arg = FCGDIMNBGPL();
		OAFMEBBCDCJ?.Invoke(MFCKKAOJNPK, arg);
		if (LNKOONMHMLB && FIKGBNBAOAI - MFCKKAOJNPK >= CBJMBGJMGIC)
		{
			IPAGHEDLKOH(HLJOCLGBCMH: false);
		}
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

	private void IPAGHEDLKOH(bool HLJOCLGBCMH)
	{
		PGGHCJILFJH = false;
		HAPIHHEIADM?.Invoke(HLJOCLGBCMH);
	}

	private float FCGDIMNBGPL()
	{
		return Mathf.Clamp((FIKGBNBAOAI - GHPNFLGBKDD) / (MFCKKAOJNPK - GHPNFLGBKDD), 0f, 1f);
	}
}
