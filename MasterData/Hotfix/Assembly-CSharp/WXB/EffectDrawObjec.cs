using UnityEngine;

namespace WXB;

[ExecuteInEditMode]
public class EffectDrawObjec : DrawObject
{
	protected HMGFHOAMKGI[] OBFALAFHIHD = new HMGFHOAMKGI[2];

	protected void OLLKGLEHOLM<T>(int JFDBEBMJNEE, bool IMBDBDFDNLH) where T : HMGFHOAMKGI, new()
	{
		if (HFOENGHCOMO(JFDBEBMJNEE) != IMBDBDFDNLH)
		{
			if (IMBDBDFDNLH)
			{
				OBFALAFHIHD[JFDBEBMJNEE] = new T();
			}
			else
			{
				OBFALAFHIHD[JFDBEBMJNEE] = null;
			}
		}
	}

	public override void GKBDMBHOAFP(float PHLIBECGKMO)
	{
		for (int i = 0; i < OBFALAFHIHD.Length; i++)
		{
			if (OBFALAFHIHD[i] != null)
			{
				OBFALAFHIHD[i].HLBHLKBCGIJ(this, PHLIBECGKMO);
			}
		}
	}

	protected bool HFOENGHCOMO(int JFDBEBMJNEE)
	{
		return OBFALAFHIHD[JFDBEBMJNEE] != null;
	}
}
