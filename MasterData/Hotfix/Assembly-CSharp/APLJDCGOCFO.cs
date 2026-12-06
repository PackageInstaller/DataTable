using UnityEngine;

public static class APLJDCGOCFO
{
	public static void GMMMGABAGOC(this Transform PPJGFEAOAKE, float MDLJCPCEJCM)
	{
		Vector3 localScale = PPJGFEAOAKE.localScale;
		localScale.x = MDLJCPCEJCM;
		PPJGFEAOAKE.localScale = localScale;
	}

	public static void OEAHHJAMKOD(this Transform PPJGFEAOAKE, Vector2 HIBJHKBGELE)
	{
		PPJGFEAOAKE.CMLBAKKEKPO(HIBJHKBGELE);
	}

	public static void EGDMAHHNNDE(this Transform PPJGFEAOAKE, float JNMGEKPDOCF)
	{
		Vector3 localScale = PPJGFEAOAKE.localScale;
		localScale.y = JNMGEKPDOCF;
		PPJGFEAOAKE.localScale = localScale;
	}

	public static void KMIILAJFKMM(this Transform PPJGFEAOAKE, bool EGJMJPGDGIL = false)
	{
		GameObject[] array = new GameObject[PPJGFEAOAKE.childCount];
		for (int i = 0; i < PPJGFEAOAKE.childCount; i++)
		{
			array[i] = PPJGFEAOAKE.GetChild(i).gameObject;
		}
		GameObject[] array2 = array;
		foreach (GameObject obj in array2)
		{
			if (EGJMJPGDGIL)
			{
				Object.DestroyImmediate(obj);
			}
			else
			{
				Object.Destroy(obj);
			}
		}
	}

	public static void JHILLNJDOLF(this Transform PPJGFEAOAKE, float IMBDBDFDNLH)
	{
		Vector3 localPosition = PPJGFEAOAKE.localPosition;
		localPosition.x = IMBDBDFDNLH;
		PPJGFEAOAKE.localPosition = localPosition;
	}

	public static void FIKIOPIKJNN(this Transform PPJGFEAOAKE, float JNMGEKPDOCF)
	{
		Vector3 position = PPJGFEAOAKE.position;
		position.y = JNMGEKPDOCF;
		PPJGFEAOAKE.position = position;
	}

	public static void GNEHMEPCEBL(this Transform PPJGFEAOAKE, float IMBDBDFDNLH)
	{
		Vector3 localPosition = PPJGFEAOAKE.localPosition;
		localPosition.y = IMBDBDFDNLH;
		PPJGFEAOAKE.localPosition = localPosition;
	}

	public static Vector2 AJMBOIDGAJP(this Transform PPJGFEAOAKE)
	{
		return PPJGFEAOAKE.position;
	}

	public static void HJIHGHLDKFH(this Transform PPJGFEAOAKE, float MDLJCPCEJCM)
	{
		Vector3 position = PPJGFEAOAKE.position;
		position.x = MDLJCPCEJCM;
		PPJGFEAOAKE.position = position;
	}

	public static void AHDGPIIOLOA(this Transform PPJGFEAOAKE, float DMDHHKAKIGL)
	{
		Vector3 position = PPJGFEAOAKE.position;
		position.z = DMDHHKAKIGL;
		PPJGFEAOAKE.position = position;
	}

	public static void CMLBAKKEKPO(this Transform PPJGFEAOAKE, Vector2 OPADFCOKLIM)
	{
		PPJGFEAOAKE.HJIHGHLDKFH(OPADFCOKLIM.x);
		PPJGFEAOAKE.FIKIOPIKJNN(OPADFCOKLIM.y);
	}

	public static void CABKLDLGEKD(this Transform PPJGFEAOAKE, float DMDHHKAKIGL)
	{
		Vector3 localScale = PPJGFEAOAKE.localScale;
		localScale.z = DMDHHKAKIGL;
		PPJGFEAOAKE.localScale = localScale;
	}

	public static void OCGIELIHEKA(this Transform PPJGFEAOAKE, Vector2 OPADFCOKLIM)
	{
		PPJGFEAOAKE.JHILLNJDOLF(OPADFCOKLIM.x);
		PPJGFEAOAKE.GNEHMEPCEBL(OPADFCOKLIM.y);
	}

	public static void JMNLBONFOIE(this Transform PPJGFEAOAKE, float DHGMFPJDFNG)
	{
		PPJGFEAOAKE.RotateAround(PPJGFEAOAKE.position, Vector3.forward, DHGMFPJDFNG);
	}
}
