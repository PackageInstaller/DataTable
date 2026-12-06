using System;
using UnityEngine;

public class PIMCIBJFFNI : DAOMBDEIFKC
{
	public class GNINFFOHNLK
	{
		public const int FPEIKPEGJCM = 0;

		public const int GEIPIMDHHKL = 1;

		public const int LMLBBBHHOEK = 2;

		public const int OACOJIFCBMK = 3;

		public const int PCKFMILDHDF = 4;

		public GNINFFOHNLK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private Vector3[] OOGOJKFBNBG = new Vector3[12];

	private Camera IFGFIBAEDBI;

	private float KBIBNCAEPHI;

	public void LIAKFMBLCDK()
	{
		Vector3 PIGOJIEBAAF = Vector3.zero;
		BPBPKGBCGHH(IFGFIBAEDBI, OOGOJKFBNBG, ref PIGOJIEBAAF);
		OAKIIALKAJN(ref OOGOJKFBNBG, in PIGOJIEBAAF, 1.5f, 1);
		OAKIIALKAJN(ref OOGOJKFBNBG, in PIGOJIEBAAF, 2f, 2);
		EPFEANBKBIM(OOGOJKFBNBG, 0);
		EPFEANBKBIM(OOGOJKFBNBG, 1);
		EPFEANBKBIM(OOGOJKFBNBG, 2);
	}

	public void EPFEANBKBIM(Vector3[] FAMKIOKDAFF, int JJDBINEHHEK)
	{
		int num = JJDBINEHHEK * 4;
		Vector3 vector = FAMKIOKDAFF[num];
		Vector3 vector2 = FAMKIOKDAFF[1 + num];
		Vector3 vector3 = FAMKIOKDAFF[2 + num];
		Vector3 vector4 = FAMKIOKDAFF[3 + num];
		Debug.DrawLine(vector, vector2, Color.blue);
		Debug.DrawLine(vector2, vector4, Color.blue);
		Debug.DrawLine(vector3, vector, Color.blue);
		Debug.DrawLine(vector4, vector3, Color.blue);
	}

	public Vector3 MKAPDBIOKGN(Vector3 JEAHNONCEFN, Vector3 CLONPABBCCG, float CLHHBFACKGF, float FMDDONDECMJ = 1f)
	{
		Vector3 vector = CLONPABBCCG - JEAHNONCEFN;
		float num = (CLHHBFACKGF - JEAHNONCEFN.y) / vector.y;
		float x = JEAHNONCEFN.x + num * vector.x * FMDDONDECMJ;
		float z = JEAHNONCEFN.z + num * vector.z * FMDDONDECMJ;
		return new Vector3(x, CLHHBFACKGF, z);
	}

	public PIMCIBJFFNI(Camera NBKOHMKKJII)
	{
		IFGFIBAEDBI = NBKOHMKKJII;
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	public void OAKIIALKAJN(ref Vector3[] FAMKIOKDAFF, in Vector3 PIGOJIEBAAF, float AEJBIKFBNIE, int CLJAGNNBCDP)
	{
		int num = CLJAGNNBCDP * 4;
		if (OOGOJKFBNBG.Length >= num + 4)
		{
			FAMKIOKDAFF[num] = (OOGOJKFBNBG[0] - PIGOJIEBAAF) * AEJBIKFBNIE + PIGOJIEBAAF;
			FAMKIOKDAFF[1 + num] = (FAMKIOKDAFF[1] - PIGOJIEBAAF) * AEJBIKFBNIE + PIGOJIEBAAF;
			FAMKIOKDAFF[2 + num] = (FAMKIOKDAFF[2] - PIGOJIEBAAF) * AEJBIKFBNIE + PIGOJIEBAAF;
			FAMKIOKDAFF[3 + num] = (FAMKIOKDAFF[3] - PIGOJIEBAAF) * AEJBIKFBNIE + PIGOJIEBAAF;
		}
	}

	public void BPBPKGBCGHH(Camera NBKOHMKKJII, Vector3[] DFADCJIPDON, ref Vector3 PIGOJIEBAAF)
	{
		if (DFADCJIPDON != null)
		{
			float num = NBKOHMKKJII.fieldOfView * 0.5f;
			float aspect = NBKOHMKKJII.aspect;
			Vector3 position = NBKOHMKKJII.transform.position;
			Vector3 forward = NBKOHMKKJII.transform.forward;
			Vector3 up = NBKOHMKKJII.transform.up;
			Vector3 right = NBKOHMKKJII.transform.right;
			float num2 = 0f;
			float num3 = (num2 - position.y) / forward.y;
			PIGOJIEBAAF = position + forward * num3;
			float num4 = Mathf.Tan(num * ((float)Math.PI / 180f)) * num3;
			float num5 = num4 * aspect;
			Vector3 cLONPABBCCG = PIGOJIEBAAF - right * num5 + up * num4;
			Vector3 cLONPABBCCG2 = PIGOJIEBAAF + right * num5 + up * num4;
			Vector3 cLONPABBCCG3 = PIGOJIEBAAF - right * num5 - up * num4;
			Vector3 cLONPABBCCG4 = PIGOJIEBAAF + right * num5 - up * num4;
			DFADCJIPDON[0] = MKAPDBIOKGN(position, cLONPABBCCG, num2);
			DFADCJIPDON[1] = MKAPDBIOKGN(position, cLONPABBCCG2, num2);
			DFADCJIPDON[2] = MKAPDBIOKGN(position, cLONPABBCCG3, num2);
			DFADCJIPDON[3] = MKAPDBIOKGN(position, cLONPABBCCG4, num2);
		}
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
	}
}
