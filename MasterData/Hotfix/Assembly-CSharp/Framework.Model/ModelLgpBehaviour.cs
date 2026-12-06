using System;
using UnityEngine;

namespace Framework.Model;

public class ModelLgpBehaviour : MonoBehaviour
{
	public Lgp[] Lgps;

	private Lgp[] CECOHMKLOHE;

	private void Awake()
	{
		if (Application.isPlaying)
		{
			CECOHMKLOHE = new Lgp[Lgps.Length];
			for (int i = 0; i < Lgps.Length; i++)
			{
				CECOHMKLOHE[i] = Lgps[i].MIAONEDPMMA();
			}
		}
	}

	public void DBBPCKNDFMC(PIMILFHPNJI LNCJGPEEMGD, Transform OFMMBJAKPIN)
	{
		GameObject gameObject = ((OFMMBJAKPIN == null) ? null : OFMMBJAKPIN.gameObject);
		Lgp[] lgps = Lgps;
		foreach (Lgp lgp in lgps)
		{
			if (lgp.LgpType == LNCJGPEEMGD)
			{
				lgp.LgpObject = gameObject;
				return;
			}
		}
		if (gameObject != null)
		{
			Lgp[] array = new Lgp[Lgps.Length + 1];
			Array.Copy(Lgps, array, Lgps.Length);
			array[Lgps.Length] = new Lgp
			{
				LgpType = LNCJGPEEMGD,
				LgpObject = gameObject
			};
			Lgps = array;
		}
	}

	public ModelLgpBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void KCCFLHAEGFG()
	{
		if (CECOHMKLOHE != null)
		{
			Lgps = new Lgp[CECOHMKLOHE.Length];
			for (int i = 0; i < CECOHMKLOHE.Length; i++)
			{
				Lgps[i] = CECOHMKLOHE[i].MIAONEDPMMA();
			}
		}
	}

	private void OnDestroy()
	{
		if (Application.isPlaying)
		{
			Array.Clear(Lgps, 0, Lgps.Length);
			Array.Clear(CECOHMKLOHE, 0, CECOHMKLOHE.Length);
			CECOHMKLOHE = null;
			Lgps = null;
		}
	}

	public Transform EDMBEPIGOKE(PIMILFHPNJI LNCJGPEEMGD)
	{
		Lgp[] lgps = Lgps;
		foreach (Lgp lgp in lgps)
		{
			if (lgp.LgpType == LNCJGPEEMGD)
			{
				return lgp.LgpTransform;
			}
		}
		return null;
	}
}
