using UnityEngine;

public class KBIMNEICMLE
{
	public Vector3 NLNIOFKGBOH;

	public Vector2 OCIPEFDNGOB;

	public Vector3 BMPKMJAHGJB;

	public Vector3 CLJFBGGECEJ;

	public int JGHOMMNALCB;

	public float LNGNJEGJOAA;

	public int PLEIIOBPELL;

	private Vector2 KJCOCIBIKEN;

	private float GIJMNECLJFM;

	private float KJNJAJFCAAF;

	public bool KOGPBNFAJAA(float MKLGCENPBKL)
	{
		KJNJAJFCAAF += Time.deltaTime;
		LNGNJEGJOAA = Mathf.MoveTowards(LNGNJEGJOAA, 0f, KJNJAJFCAAF / MKLGCENPBKL);
		return true;
	}

	public void EBNDJMBIOIJ(float BIMLBBMNGDF, float CLJAGNNBCDP, out bool FNDJIABMFLB)
	{
		Vector3 vector = NLNIOFKGBOH * (BIMLBBMNGDF * Time.deltaTime);
		GIJMNECLJFM += vector.magnitude;
		if (GIJMNECLJFM >= CLJAGNNBCDP)
		{
			GIJMNECLJFM = 0f;
			FNDJIABMFLB = true;
		}
		else
		{
			FNDJIABMFLB = false;
		}
		BMPKMJAHGJB += vector;
	}

	public KBIMNEICMLE(int JFDBEBMJNEE, float BHCGKACPHII, Vector3 ACCPPFCJFKG, Vector3 OPADFCOKLIM, Vector2 MICLJJNHJEA, Vector2 PDBBCKHONID)
	{
		OCIPEFDNGOB = MICLJJNHJEA;
		LNGNJEGJOAA = BHCGKACPHII;
		NLNIOFKGBOH = ACCPPFCJFKG;
		JGHOMMNALCB = JFDBEBMJNEE;
		KJCOCIBIKEN = PDBBCKHONID;
		BMPKMJAHGJB = OPADFCOKLIM;
		GIJMNECLJFM = 0f;
		CLJFBGGECEJ = OPADFCOKLIM + ACCPPFCJFKG * PDBBCKHONID.y;
	}

	public bool LIJIEFJIKDE(float BIMLBBMNGDF)
	{
		LNGNJEGJOAA = Mathf.MoveTowards(LNGNJEGJOAA, 1f, BIMLBBMNGDF * Time.deltaTime);
		if (OCIPEFDNGOB.Equals(KJCOCIBIKEN))
		{
			return false;
		}
		OCIPEFDNGOB = Vector2.MoveTowards(OCIPEFDNGOB, KJCOCIBIKEN, BIMLBBMNGDF * Time.deltaTime);
		return true;
	}
}
