using System.Runtime.CompilerServices;
using UnityEngine;

public class JJHNMCGOHAJ
{
	[CompilerGenerated]
	private static float NPPIPOGDAJK__BackingField = 0.5f;

	[CompilerGenerated]
	private static float GABGLCPEEEL__BackingField = 0.8f;

	private bool CKOGAGPKOMN;

	private Vector2 HNHJJDHNGDK = Vector2.up;

	public static float PPNKEDODMOO
	{
		[CompilerGenerated]
		get
		{
			return NPPIPOGDAJK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NPPIPOGDAJK__BackingField = value;
		}
	}

	public static float AGCPHIOBLJK
	{
		[CompilerGenerated]
		get
		{
			return GABGLCPEEEL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GABGLCPEEEL__BackingField = value;
		}
	}

	public bool AEKKIFDNCHB => CKOGAGPKOMN;

	public Vector2 IAMFKBBHKPA(Vector3 AEBBPCIEGDJ, Vector3 CDDENBGIPKG, Vector3 NKBNLKLPLCG, Vector3 FEAHPJOAHJI)
	{
		CDDENBGIPKG.y = NKBNLKLPLCG.y;
		float num = Vector3.Distance(CDDENBGIPKG, NKBNLKLPLCG);
		if (!CKOGAGPKOMN)
		{
			if (num <= PPNKEDODMOO)
			{
				CKOGAGPKOMN = true;
			}
		}
		else if (num >= AGCPHIOBLJK)
		{
			CKOGAGPKOMN = false;
		}
		if (CKOGAGPKOMN)
		{
			Vector2 vector = new Vector2(FEAHPJOAHJI.x, FEAHPJOAHJI.z);
			if (!(vector.sqrMagnitude > 0.0001f))
			{
				return HNHJJDHNGDK;
			}
			return vector.normalized;
		}
		Vector2 vector2 = new Vector2(AEBBPCIEGDJ.x, AEBBPCIEGDJ.z);
		if (vector2.sqrMagnitude < 0.0001f)
		{
			vector2 = HNHJJDHNGDK;
		}
		else
		{
			HNHJJDHNGDK = vector2.normalized;
			vector2 = HNHJJDHNGDK;
		}
		if (vector2.sqrMagnitude < 0.0001f)
		{
			Vector2 vector3 = new Vector2(FEAHPJOAHJI.x, FEAHPJOAHJI.z);
			vector2 = ((vector3.sqrMagnitude > 0.0001f) ? vector3.normalized : Vector2.up);
		}
		return vector2;
	}

	public void GGMBBFPLMHH()
	{
		CKOGAGPKOMN = false;
		HNHJJDHNGDK = Vector2.up;
	}
}
