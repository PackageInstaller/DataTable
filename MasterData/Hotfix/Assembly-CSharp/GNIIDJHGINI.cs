using UnityEngine;

public class GNIIDJHGINI : OEKIFGPLMFM
{
	public readonly float IOGPPMLPBDE;

	public Vector3 FMGBEOFMIDM;

	public Vector2 NLNIOFKGBOH;

	public bool BGHNPKBINEE;

	private readonly GBKHGKCNLLH.ICBOBKCDFBF KMAAAJHONBM = new GBKHGKCNLLH.ICBOBKCDFBF
	{
		NLCEOGLCJCH = JJHIGFGHGMP.Plane
	};

	private GBKHGKCNLLH PJJNOGMNMOP;

	private bool ADBIGEMNGOL;

	public bool IFFPPDILBLP(NOIBENINIII DKCCIKDMMLJ)
	{
		if (!ADBIGEMNGOL || !DKCCIKDMMLJ.IGIGMFBACPM)
		{
			return false;
		}
		if (DKCCIKDMMLJ.MNBPAODDDJG == null || DKCCIKDMMLJ.MNBPAODDDJG.AEDJMLFFOEH == null)
		{
			return false;
		}
		GBKHGKCNLLH.ICBOBKCDFBF[] array = DKCCIKDMMLJ.NIDNEAJCGIG?.HCGOICAFHMJ;
		if (array == null || array.Length == 0)
		{
			return false;
		}
		Vector3 vector = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI - FMGBEOFMIDM;
		if (vector.x * vector.x + vector.z * vector.z > IOGPPMLPBDE * IOGPPMLPBDE)
		{
			return false;
		}
		return PJJNOGMNMOP.INIIKEAGAGI(KMAAAJHONBM, Matrix4x4.identity, Matrix4x4.identity, array, DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI, DKCCIKDMMLJ.COAJIAIFHLN.GKNDENADGJN);
	}

	private Vector3 EPCJAIHKPJD(Vector3 PLBJLNMMDCI)
	{
		if (!BGHNPKBINEE)
		{
			return DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC.WorldToScreenPoint(PLBJLNMMDCI);
		}
		return DMAIBPDOCDD.GOCAFCKIFMO.DFAPCLIGAFP(PLBJLNMMDCI);
	}

	public GNIIDJHGINI(float FMDDONDECMJ)
	{
		IOGPPMLPBDE = FMDDONDECMJ;
	}

	public void EFOFNHDAKPN()
	{
		ADBIGEMNGOL = false;
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
		if (camera == null || !LAAJGIMJFAC.KHJMECKLPGG(FMGBEOFMIDM) || !LAAJGIMJFAC.KHJMECKLPGG(NLNIOFKGBOH) || NLNIOFKGBOH.sqrMagnitude <= 0f)
		{
			return;
		}
		Vector3 vector = EPCJAIHKPJD(FMGBEOFMIDM);
		if (!LAAJGIMJFAC.KHJMECKLPGG(vector) || vector.z <= 0f)
		{
			return;
		}
		Vector2 vector2 = (Vector2)vector + NLNIOFKGBOH * camera.pixelHeight;
		if (!LAAJGIMJFAC.KHJMECKLPGG(vector2))
		{
			return;
		}
		Ray PFBDLDGDKLI;
		if (BGHNPKBINEE)
		{
			if (!DMAIBPDOCDD.GOCAFCKIFMO.ECJDPOIENHE(vector2, out PFBDLDGDKLI))
			{
				return;
			}
		}
		else
		{
			PFBDLDGDKLI = camera.ScreenPointToRay(vector2);
		}
		Vector3 vector3 = PFBDLDGDKLI.origin - FMGBEOFMIDM;
		Vector3 vector4 = vector3 * PFBDLDGDKLI.direction.y - PFBDLDGDKLI.direction * vector3.y;
		KMAAAJHONBM.LLNFIDOBHCG = FMGBEOFMIDM;
		KMAAAJHONBM.OCIPEFDNGOB = new Vector3(0f - vector4.z, 0f, vector4.x);
		float sqrMagnitude = KMAAAJHONBM.OCIPEFDNGOB.sqrMagnitude;
		if (LAAJGIMJFAC.KHJMECKLPGG(KMAAAJHONBM.OCIPEFDNGOB) && !(sqrMagnitude <= 0f) && !float.IsInfinity(sqrMagnitude))
		{
			PJJNOGMNMOP = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
			ADBIGEMNGOL = PJJNOGMNMOP != null;
		}
	}
}
