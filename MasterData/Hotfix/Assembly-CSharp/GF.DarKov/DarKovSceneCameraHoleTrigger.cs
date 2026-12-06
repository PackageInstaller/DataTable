using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

public class DarKovSceneCameraHoleTrigger : MonoBehaviour
{
	private const string IADBLEFGPNP = "Group";

	private static readonly JJHIGFGHGMP[] ILBGBDCBCDM = new JJHIGFGHGMP[2]
	{
		JJHIGFGHGMP.Sphere,
		JJHIGFGHGMP.Cylinder
	};

	[NonSerialized]
	private List<IMMHIBFHAOP.DAIBJHFICKI> EJBGAKHBBED = new List<IMMHIBFHAOP.DAIBJHFICKI>();

	[NonSerialized]
	private bool GGPCNLGBNII;

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	private void GCOIBHGFMOC()
	{
		if (!GGPCNLGBNII)
		{
			return;
		}
		if (DMAIBPDOCDD.GOCAFCKIFMO == null)
		{
			GGPCNLGBNII = false;
			return;
		}
		foreach (IMMHIBFHAOP.DAIBJHFICKI item in EJBGAKHBBED)
		{
			DMAIBPDOCDD.GOCAFCKIFMO.JKJCBLFLEDI(item);
		}
		GGPCNLGBNII = false;
	}

	private void Awake()
	{
		MDACDANADEL();
	}

	public void MDACDANADEL()
	{
		if (EJBGAKHBBED == null)
		{
			EJBGAKHBBED = new List<IMMHIBFHAOP.DAIBJHFICKI>();
		}
		EJBGAKHBBED.Clear();
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			EJBGAKHBBED.Add(CIPAPILDGJK(transform.GetChild(i)));
		}
	}

	private void LPGHBBNLIFA()
	{
		if (DMAIBPDOCDD.GOCAFCKIFMO == null)
		{
			return;
		}
		GGPCNLGBNII = true;
		if (EJBGAKHBBED == null || EJBGAKHBBED.Count == 0)
		{
			MDACDANADEL();
		}
		if (EJBGAKHBBED == null)
		{
			return;
		}
		foreach (IMMHIBFHAOP.DAIBJHFICKI item in EJBGAKHBBED)
		{
			DMAIBPDOCDD.GOCAFCKIFMO.FECHHFBMDCO(item);
		}
	}

	private void Update()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
	}

	private JJHIGFGHGMP GBNECDDCHHI(string IDCDGIOHPGO)
	{
		if (!IDCDGIOHPGO.Contains("_"))
		{
			return JJHIGFGHGMP.Cube;
		}
		string[] array = IDCDGIOHPGO.Split('_');
		for (int i = 0; i < ILBGBDCBCDM.Length; i++)
		{
			if (array.Length > 1)
			{
				string obj = array[1];
				int num = (int)ILBGBDCBCDM[i];
				if (obj == num.ToString())
				{
					return ILBGBDCBCDM[i];
				}
			}
		}
		return JJHIGFGHGMP.Cube;
	}

	private IMMHIBFHAOP.DAIBJHFICKI CIPAPILDGJK(Transform IMJEPJKHLDA)
	{
		IMMHIBFHAOP.DAIBJHFICKI dAIBJHFICKI = new IMMHIBFHAOP.DAIBJHFICKI
		{
			DECAHODEMEC = IMJEPJKHLDA.gameObject.GetInstanceID()
		};
		if (IMJEPJKHLDA.name.Contains("Group"))
		{
			MHFDJDLANIO(dAIBJHFICKI, IMJEPJKHLDA);
			return dAIBJHFICKI;
		}
		dAIBJHFICKI.HCGOICAFHMJ = new GBKHGKCNLLH.ICBOBKCDFBF[1] { GIOCHPNHOIL(IMJEPJKHLDA) };
		dAIBJHFICKI.BMPKMJAHGJB = IMJEPJKHLDA.position;
		dAIBJHFICKI.MBBACMGANGM = IMJEPJKHLDA.rotation;
		return dAIBJHFICKI;
	}

	private static Vector3 LPGKNKJBBAB(Transform[] MAFKMMICIDH)
	{
		if (MAFKMMICIDH == null || MAFKMMICIDH.Length == 0)
		{
			return Vector3.zero;
		}
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < MAFKMMICIDH.Length; i++)
		{
			zero += MAFKMMICIDH[i].position;
		}
		return zero / MAFKMMICIDH.Length;
	}

	private GBKHGKCNLLH.ICBOBKCDFBF GIOCHPNHOIL(Transform IMJEPJKHLDA)
	{
		GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = new GBKHGKCNLLH.ICBOBKCDFBF
		{
			NLCEOGLCJCH = GBNECDDCHHI(IMJEPJKHLDA.name),
			OCIPEFDNGOB = IMJEPJKHLDA.localScale,
			LLNFIDOBHCG = Vector3.zero
		};
		JJHIGFGHGMP nLCEOGLCJCH = iCBOBKCDFBF.NLCEOGLCJCH;
		if ((uint)(nLCEOGLCJCH - 1) <= 1u)
		{
			iCBOBKCDFBF.OCIPEFDNGOB.x /= 2f;
		}
		return iCBOBKCDFBF;
	}

	private void MHFDJDLANIO(IMMHIBFHAOP.DAIBJHFICKI MGECHKNIMJO, Transform BEPCIFMCCGM)
	{
		int childCount = BEPCIFMCCGM.childCount;
		Transform[] array = new Transform[childCount];
		GBKHGKCNLLH.ICBOBKCDFBF[] array2 = new GBKHGKCNLLH.ICBOBKCDFBF[childCount];
		for (int i = 0; i < childCount; i++)
		{
			array[i] = BEPCIFMCCGM.GetChild(i);
			array2[i] = GIOCHPNHOIL(array[i]);
		}
		Vector3 vector = LPGKNKJBBAB(array);
		Matrix4x4 inverse = Matrix4x4.TRS(vector, BEPCIFMCCGM.rotation, Vector3.one).inverse;
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].LLNFIDOBHCG = inverse.MultiplyPoint(array[j].position);
		}
		MGECHKNIMJO.HCGOICAFHMJ = array2;
		MGECHKNIMJO.BMPKMJAHGJB = vector;
		MGECHKNIMJO.MBBACMGANGM = BEPCIFMCCGM.rotation;
	}
}
