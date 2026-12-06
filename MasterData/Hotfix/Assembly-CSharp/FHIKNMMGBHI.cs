using System;
using System.Collections.Generic;
using GF.DarKov.ECS;
using UnityEngine;

public class FHIKNMMGBHI
{
	public enum PHJGLJNHDLC
	{
		F = 1,
		R,
		B,
		L,
		FourLimit,
		F_R,
		R_B,
		B_L,
		L_F
	}

	private static Dictionary<PHJGLJNHDLC, QuadrantConfig> CDJAMLCFLAC = new Dictionary<PHJGLJNHDLC, QuadrantConfig>
	{
		{
			PHJGLJNHDLC.F,
			new QuadrantConfig
			{
				dir = PHJGLJNHDLC.F,
				angle = 45f,
				vec = new Vector2(0f, 1f),
				description = "前"
			}
		},
		{
			PHJGLJNHDLC.F_R,
			new QuadrantConfig
			{
				dir = PHJGLJNHDLC.F_R,
				angle = 45f,
				vec = new Vector2(0.707f, 0.707f),
				description = "右前"
			}
		},
		{
			PHJGLJNHDLC.R,
			new QuadrantConfig
			{
				dir = PHJGLJNHDLC.R,
				angle = 45f,
				vec = new Vector2(1f, 0f),
				description = "右"
			}
		},
		{
			PHJGLJNHDLC.R_B,
			new QuadrantConfig
			{
				dir = PHJGLJNHDLC.R_B,
				angle = 45f,
				vec = new Vector2(0.707f, -0.707f),
				description = "右后"
			}
		},
		{
			PHJGLJNHDLC.B,
			new QuadrantConfig
			{
				dir = PHJGLJNHDLC.B,
				angle = 45f,
				vec = new Vector2(0f, -1f),
				description = "后"
			}
		},
		{
			PHJGLJNHDLC.B_L,
			new QuadrantConfig
			{
				dir = PHJGLJNHDLC.B_L,
				angle = 45f,
				vec = new Vector2(-0.707f, -0.707f),
				description = "左后"
			}
		},
		{
			PHJGLJNHDLC.L,
			new QuadrantConfig
			{
				dir = PHJGLJNHDLC.L,
				angle = 45f,
				vec = new Vector2(-1f, 0f),
				description = "左"
			}
		},
		{
			PHJGLJNHDLC.L_F,
			new QuadrantConfig
			{
				dir = PHJGLJNHDLC.L_F,
				angle = 45f,
				vec = new Vector2(-0.707f, 0.707f),
				description = "左前"
			}
		}
	};

	private Vector2 OFPBGFAKFOJ = Vector2.zero;

	private float LDKGOELLKAM = 0.1f;

	private float IDHMHINNELH = 10f;

	private PHJGLJNHDLC BEGFBOMNIFB = PHJGLJNHDLC.F;

	private bool ONNLPFEBALH;

	private PHJGLJNHDLC JIECHNGCCDB(PHJGLJNHDLC AHDNMPCLDBC, Vector2 LHCLPIPEJOM, Vector2 PDOJHIHOJKC, Vector2 KOKKONFAHHP)
	{
		if (!ONNLPFEBALH)
		{
			ONNLPFEBALH = true;
			BEGFBOMNIFB = AHDNMPCLDBC;
			return AHDNMPCLDBC;
		}
		Vector2 to = ((LHCLPIPEJOM.magnitude > 0.01f) ? LHCLPIPEJOM.normalized : LHCLPIPEJOM);
		if (Vector2.Angle(AOCDGHBACDP(BEGFBOMNIFB, PDOJHIHOJKC, KOKKONFAHHP), to) <= IDHMHINNELH)
		{
			return BEGFBOMNIFB;
		}
		BEGFBOMNIFB = AHDNMPCLDBC;
		return AHDNMPCLDBC;
	}

	private Vector2 AOCDGHBACDP(PHJGLJNHDLC ACCPPFCJFKG, Vector2 PDOJHIHOJKC, Vector2 KOKKONFAHHP)
	{
		return ACCPPFCJFKG switch
		{
			PHJGLJNHDLC.F => PDOJHIHOJKC, 
			PHJGLJNHDLC.B => -PDOJHIHOJKC, 
			PHJGLJNHDLC.L => -KOKKONFAHHP, 
			PHJGLJNHDLC.R => KOKKONFAHHP, 
			PHJGLJNHDLC.F_R => (PDOJHIHOJKC + KOKKONFAHHP).normalized, 
			PHJGLJNHDLC.R_B => (-PDOJHIHOJKC + KOKKONFAHHP).normalized, 
			PHJGLJNHDLC.B_L => (-PDOJHIHOJKC - KOKKONFAHHP).normalized, 
			PHJGLJNHDLC.L_F => (PDOJHIHOJKC - KOKKONFAHHP).normalized, 
			_ => PDOJHIHOJKC, 
		};
	}

	private static float GCDPHJPCDCC(Vector2 FEJNILNCPEL, Vector2 BHPNAHLMIHE)
	{
		if (FEJNILNCPEL.sqrMagnitude < 0.0001f || BHPNAHLMIHE.sqrMagnitude < 0.0001f)
		{
			return 0f;
		}
		Vector2 normalized = FEJNILNCPEL.normalized;
		Vector2 normalized2 = BHPNAHLMIHE.normalized;
		float y = normalized.x * normalized2.y - normalized.y * normalized2.x;
		float x = Mathf.Clamp(normalized.x * normalized2.x + normalized.y * normalized2.y, -1f, 1f);
		return Mathf.Atan2(y, x) * 57.29578f;
	}

	public Vector2 EPMMNEGFINE(Vector2 LHCLPIPEJOM, bool NONBBNGOJLK)
	{
		if (LHCLPIPEJOM.magnitude < 0.01f)
		{
			if (!(OFPBGFAKFOJ.magnitude > 0.01f))
			{
				return CDJAMLCFLAC.get_Item(PHJGLJNHDLC.F).vec;
			}
			return OFPBGFAKFOJ;
		}
		Vector2 normalized = FPNPJFPIGLH(LHCLPIPEJOM, NONBBNGOJLK).normalized;
		if (OFPBGFAKFOJ.magnitude > 0.01f && Vector2.Angle(normalized, OFPBGFAKFOJ) < LDKGOELLKAM)
		{
			return OFPBGFAKFOJ;
		}
		OFPBGFAKFOJ = normalized;
		return normalized;
	}

	private static Vector2 FBFKEPBFDGE(Vector2 NECKPKCEBJM, float KDFNOABNCMA)
	{
		float f = KDFNOABNCMA * ((float)Math.PI / 180f);
		float num = Mathf.Cos(f);
		float num2 = Mathf.Sin(f);
		return new Vector2(NECKPKCEBJM.x * num - NECKPKCEBJM.y * num2, NECKPKCEBJM.x * num2 + NECKPKCEBJM.y * num);
	}

	public Vector2 HBFLPALPDOF(Vector2 NFCIPBMPPDE, Vector2 OLKGAMDKNJO)
	{
		if (NFCIPBMPPDE.magnitude < 0.01f || OLKGAMDKNJO.magnitude < 0.01f)
		{
			if (!(NFCIPBMPPDE.magnitude > 0.01f))
			{
				return Vector2.up;
			}
			return NFCIPBMPPDE.normalized;
		}
		float num = GCDPHJPCDCC(Vector2.up, OLKGAMDKNJO);
		return FBFKEPBFDGE(NFCIPBMPPDE.normalized, 0f - num);
	}

	public void CNKOCCBDPPI(float FFJNBOFAEKN)
	{
		LDKGOELLKAM = Mathf.Clamp(FFJNBOFAEKN, 0f, 45f);
	}

	public Vector2 JFCEILLLLDE(Vector2 NFCIPBMPPDE, Vector2 LHCLPIPEJOM, bool NONBBNGOJLK)
	{
		if (NFCIPBMPPDE.magnitude < 0.01f)
		{
			return CDJAMLCFLAC.get_Item(PHJGLJNHDLC.F).vec;
		}
		Vector2 normalized = NFCIPBMPPDE.normalized;
		Vector2 vector = new Vector2(normalized.y, 0f - normalized.x);
		float num = Vector2.Dot(normalized, LHCLPIPEJOM);
		float num2 = Vector2.Dot(vector, LHCLPIPEJOM);
		float num3 = Mathf.Abs(num);
		float num4 = Mathf.Abs(num2);
		PHJGLJNHDLC pHJGLJNHDLC = PHJGLJNHDLC.F;
		if (NONBBNGOJLK)
		{
			if (num3 > num4 * 2.414f)
			{
				pHJGLJNHDLC = ((num > 0f) ? PHJGLJNHDLC.F : PHJGLJNHDLC.B);
			}
			else if (num4 > num3 * 2.414f)
			{
				pHJGLJNHDLC = ((num2 > 0f) ? PHJGLJNHDLC.R : PHJGLJNHDLC.L);
			}
			else if (num > 0f && num2 > 0f)
			{
				pHJGLJNHDLC = PHJGLJNHDLC.F_R;
			}
			else if (num < 0f && num2 > 0f)
			{
				pHJGLJNHDLC = PHJGLJNHDLC.R_B;
			}
			else
			{
				pHJGLJNHDLC = ((!(num < 0f) || !(num2 < 0f)) ? PHJGLJNHDLC.L_F : PHJGLJNHDLC.B_L);
			}
			pHJGLJNHDLC = JIECHNGCCDB(pHJGLJNHDLC, LHCLPIPEJOM, normalized, vector);
			return CDJAMLCFLAC.get_Item(pHJGLJNHDLC).vec;
		}
		if (num3 > num4)
		{
			pHJGLJNHDLC = ((num > 0f) ? PHJGLJNHDLC.F : PHJGLJNHDLC.B);
		}
		else
		{
			pHJGLJNHDLC = ((num2 > 0f) ? PHJGLJNHDLC.R : PHJGLJNHDLC.L);
		}
		pHJGLJNHDLC = JIECHNGCCDB(pHJGLJNHDLC, LHCLPIPEJOM, normalized, vector);
		return CDJAMLCFLAC.get_Item(pHJGLJNHDLC).vec;
	}

	private Vector2 FPNPJFPIGLH(Vector2 ACCPPFCJFKG, bool NONBBNGOJLK)
	{
		if (ACCPPFCJFKG.magnitude < 0.01f)
		{
			return CDJAMLCFLAC.get_Item(PHJGLJNHDLC.F).vec;
		}
		Vector2 normalized = ACCPPFCJFKG.normalized;
		Vector2 vec = CDJAMLCFLAC.get_Item(PHJGLJNHDLC.F).vec;
		float num = float.MinValue;
		foreach (KeyValuePair<PHJGLJNHDLC, QuadrantConfig> item in CDJAMLCFLAC)
		{
			QuadrantConfig value = item.Value;
			if (NONBBNGOJLK || value.dir < PHJGLJNHDLC.FourLimit)
			{
				float num2 = Vector2.Dot(normalized, value.vec.normalized);
				if (num2 > num)
				{
					num = num2;
					vec = value.vec;
				}
			}
		}
		return vec;
	}

	public Vector2 PKOFFGLNDNP(Vector2 LHCLPIPEJOM, Vector2 OLKGAMDKNJO)
	{
		if (LHCLPIPEJOM.magnitude < 0.01f)
		{
			if (!(OLKGAMDKNJO.magnitude > 0.01f))
			{
				return Vector2.zero;
			}
			return OLKGAMDKNJO.normalized;
		}
		Vector2 normalized = LHCLPIPEJOM.normalized;
		Vector2 vector = new Vector2(normalized.y, 0f - normalized.x);
		Vector2 result = normalized * OLKGAMDKNJO.y + vector * OLKGAMDKNJO.x;
		if (result.sqrMagnitude > 1f)
		{
			result = result.normalized;
		}
		return result;
	}

	public Vector2 PICIPOKNHGL(Vector2 OLKGAMDKNJO, bool NONBBNGOJLK, Vector2 NFCIPBMPPDE, Vector2 LHCLPIPEJOM)
	{
		if (NFCIPBMPPDE.magnitude < 0.01f)
		{
			OFPBGFAKFOJ = LHCLPIPEJOM;
			return LHCLPIPEJOM;
		}
		Vector2 vector = FPNPJFPIGLH(OLKGAMDKNJO, NONBBNGOJLK);
		Vector2 normalized = NFCIPBMPPDE.normalized;
		Vector2 vector2 = new Vector2(normalized.y, 0f - normalized.x);
		Vector2 vector3;
		if (NONBBNGOJLK)
		{
			Vector2 normalized2 = vector.normalized;
			vector3 = (normalized * normalized2.y + vector2 * normalized2.x).normalized;
		}
		else
		{
			Vector2 normalized3 = vector.normalized;
			float num = Mathf.Abs(normalized3.x);
			if (Mathf.Abs(normalized3.y) > num + 0.1f)
			{
				vector3 = ((normalized3.y > 0f) ? normalized : (-normalized));
			}
			else
			{
				vector3 = ((normalized3.x > 0f) ? vector2 : (-vector2));
			}
		}
		if (OFPBGFAKFOJ.magnitude > 0.01f && Vector2.Angle(vector3, OFPBGFAKFOJ) < LDKGOELLKAM)
		{
			return OFPBGFAKFOJ;
		}
		OFPBGFAKFOJ = vector3;
		return vector3;
	}

	public Vector2 HCPIBDCJELN(Vector2 LHCLPIPEJOM, Vector2 OLKGAMDKNJO, float OKAFBKNJFBD)
	{
		if (LHCLPIPEJOM.magnitude < 0.01f)
		{
			if (!(OFPBGFAKFOJ.magnitude > 0.01f))
			{
				return CDJAMLCFLAC.get_Item(PHJGLJNHDLC.F).vec;
			}
			return OFPBGFAKFOJ;
		}
		Vector2 normalized = LHCLPIPEJOM.normalized;
		float num = Mathf.Clamp01(OKAFBKNJFBD);
		Vector2 vector = ((OLKGAMDKNJO.magnitude > 0.01f) ? OLKGAMDKNJO.normalized : Vector2.up);
		Vector2 vector2 = new Vector2(normalized.y, 0f - normalized.x);
		Vector2 normalized2 = (normalized * vector.y + vector2 * vector.x).normalized;
		float kDFNOABNCMA = GCDPHJPCDCC(normalized, normalized2) * num;
		Vector2 vector3 = FBFKEPBFDGE(normalized, kDFNOABNCMA);
		if (OFPBGFAKFOJ.magnitude > 0.01f && Vector2.Angle(vector3, OFPBGFAKFOJ) < LDKGOELLKAM)
		{
			return OFPBGFAKFOJ;
		}
		OFPBGFAKFOJ = vector3;
		return vector3;
	}

	public Vector2 PNCDEADOHDM(Vector2 CKFANJEMOPD, Vector2 AEBBPCIEGDJ)
	{
		if (CKFANJEMOPD.magnitude < 0.01f)
		{
			return Vector2.zero;
		}
		Vector2 normalized = CKFANJEMOPD.normalized;
		Vector2 rhs = new Vector2(normalized.y, 0f - normalized.x);
		float x = Vector2.Dot(AEBBPCIEGDJ, rhs);
		float y = Vector2.Dot(AEBBPCIEGDJ, normalized);
		Vector2 vector = new Vector2(x, y);
		if (vector.sqrMagnitude > 1f)
		{
			vector = vector.normalized;
		}
		return vector.normalized;
	}
}
