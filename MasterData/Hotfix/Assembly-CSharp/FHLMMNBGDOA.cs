using System.Collections.Generic;
using UnityEngine;

public sealed class FHLMMNBGDOA
{
	public struct LFHAAFINGLK
	{
		public Vector2 BPNGJFLNKEA;

		public Vector2 MDLANMCBJOJ;

		public Vector2 FKEOEKIOIKN;

		public float LFBGOBBCKDE;

		public float HHNFJCNFFPH;

		public bool IPJEFBAEGJJ;

		public float ONPFKGBAJEE;

		public float NEFGIKJACNO;

		public int AHAEDOHAKAD;
	}

	public struct LFOJHOPGEMJ
	{
		public Vector2[] IJKEAFKNBND;

		public Vector2 LLNFIDOBHCG;

		public float EAEOCKOMKAO;

		public float HHNFJCNFFPH;

		public bool IPJEFBAEGJJ;

		public float ONPFKGBAJEE;

		public float NEFGIKJACNO;

		public int AHAEDOHAKAD;
	}

	public static bool LNFDEFKOODF;

	private const float ILMMGJBALDD = 200f;

	private const float MOKFKONEHBA = 1f;

	private const int HBEMKPEAEJH = 2;

	private const float KHINIAGNECF = 1E-06f;

	private static readonly Vector3[] NDDLJOGLNBG = new Vector3[4]
	{
		new Vector3(0f, 0f, 0f),
		new Vector3(1f, 0f, 0f),
		new Vector3(1f, 1f, 0f),
		new Vector3(0f, 1f, 0f)
	};

	private readonly List<LFHAAFINGLK> PAHBGJGFLLF = new List<LFHAAFINGLK>(16);

	private readonly List<LFOJHOPGEMJ> PCGCBIFGDCF = new List<LFOJHOPGEMJ>(4);

	private readonly Vector2[] PBHPJDHCBAE = new Vector2[4];

	private readonly Vector2[] FCALHPLEJPK = new Vector2[4];

	private float NJKLGHKIBKH = 0.1f;

	private Vector2 IAOGLLPHLGP;

	private bool CBPABLHHGDA;

	private float MFINMLIOKPP;

	private Vector2 KKLMMKHOPLG;

	public int PLOJGEPEHHL => PAHBGJGFLLF.Count + PCGCBIFGDCF.Count;

	public Vector2 GIHFCMPDFKH => IAOGLLPHLGP;

	public void HBADCEFODGB(int EINHMLNLKGM, List<LFHAAFINGLK> MNJJABOCLPM, List<LFOJHOPGEMJ> LKOHAPIMMAG, float OEBGKCAFCMJ)
	{
		GNCHLMIOCBK(EINHMLNLKGM);
		if (MNJJABOCLPM != null)
		{
			for (int i = 0; i < MNJJABOCLPM.Count; i++)
			{
				LFHAAFINGLK item = MNJJABOCLPM.get_Item(i);
				item.AHAEDOHAKAD = EINHMLNLKGM;
				PAHBGJGFLLF.Add(item);
			}
		}
		if (LKOHAPIMMAG != null)
		{
			for (int j = 0; j < LKOHAPIMMAG.Count; j++)
			{
				LFOJHOPGEMJ item2 = LKOHAPIMMAG.get_Item(j);
				item2.AHAEDOHAKAD = EINHMLNLKGM;
				PCGCBIFGDCF.Add(item2);
			}
		}
		NJKLGHKIBKH = Mathf.Max(0f, OEBGKCAFCMJ);
	}

	private float EKNOEEINBPL(Vector2 AINAKKLMPEA, Vector2[] MGGAMAAKFEI)
	{
		float num = float.MaxValue;
		for (int i = 0; i < 4; i++)
		{
			float num2 = Vector2.Dot(FCALHPLEJPK[i], AINAKKLMPEA);
			if (num2 < num)
			{
				num = num2;
			}
		}
		float num3 = float.MinValue;
		for (int j = 0; j < MGGAMAAKFEI.Length; j++)
		{
			float num4 = Vector2.Dot(MGGAMAAKFEI[j], AINAKKLMPEA);
			if (num4 > num3)
			{
				num3 = num4;
			}
		}
		return num - num3;
	}

	public void KHHAIAPMDAF(Camera FIDKFDAAMKD, Vector3 ADALMMEEBHB, float PHLIBECGKMO)
	{
		CBPABLHHGDA = false;
		if (PLOJGEPEHHL == 0 || FIDKFDAAMKD == null)
		{
			return;
		}
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM != null && mADPHEKFNMM.GKONFHOIGOA)
		{
			IAOGLLPHLGP = Vector2.zero;
			return;
		}
		Vector2 vector = new Vector2(ADALMMEEBHB.x, ADALMMEEBHB.z);
		float kKLLNAOJDIL = JOLLGFCMENO(FIDKFDAAMKD, ADALMMEEBHB.y, vector);
		Vector2 vector2 = HCHCBKDGCIF(ADALMMEEBHB.y, vector, kKLLNAOJDIL);
		Vector2 vector3 = IAOGLLPHLGP - vector2;
		if (vector2.sqrMagnitude > 1E-06f)
		{
			Vector2 normalized = vector2.normalized;
			float num = Vector2.Dot(vector3, normalized);
			if (num < 0f)
			{
				vector3 -= normalized * num;
			}
		}
		if (vector3.sqrMagnitude < 1E-06f || NJKLGHKIBKH <= 0f)
		{
			vector3 = Vector2.zero;
		}
		else if (PHLIBECGKMO > 0f)
		{
			vector3 *= Mathf.Exp((0f - PHLIBECGKMO) / NJKLGHKIBKH);
		}
		IAOGLLPHLGP = FMFAGAJBOLD(vector2 + vector3, vector);
		CBPABLHHGDA = true;
		MFINMLIOKPP = ADALMMEEBHB.y;
		KKLMMKHOPLG = vector;
		if (IAOGLLPHLGP.sqrMagnitude > 1E-06f)
		{
			FIDKFDAAMKD.transform.position += new Vector3(IAOGLLPHLGP.x, 0f, IAOGLLPHLGP.y);
		}
	}

	public void GNCHLMIOCBK(int EINHMLNLKGM)
	{
		for (int num = PAHBGJGFLLF.Count - 1; num >= 0; num--)
		{
			if (PAHBGJGFLLF.get_Item(num).AHAEDOHAKAD == EINHMLNLKGM)
			{
				PAHBGJGFLLF.RemoveAt(num);
			}
		}
		for (int num2 = PCGCBIFGDCF.Count - 1; num2 >= 0; num2--)
		{
			if (PCGCBIFGDCF.get_Item(num2).AHAEDOHAKAD == EINHMLNLKGM)
			{
				PCGCBIFGDCF.RemoveAt(num2);
			}
		}
	}

	private float JOLLGFCMENO(Camera FIDKFDAAMKD, float AOMJJCKADHJ, Vector2 LHNLBNABPBD)
	{
		float num = 0f;
		for (int i = 0; i < 4; i++)
		{
			Ray ray = FIDKFDAAMKD.ViewportPointToRay(NDDLJOGLNBG[i]);
			float y = ray.direction.y;
			float num2 = ((y < -0.0001f) ? ((AOMJJCKADHJ - ray.origin.y) / y) : 200f);
			if (num2 < 0f || num2 > 200f)
			{
				num2 = 200f;
			}
			Vector3 vector = ray.origin + ray.direction * num2;
			Vector2 vector2 = new Vector2(vector.x, vector.z);
			PBHPJDHCBAE[i] = vector2;
			FCALHPLEJPK[i] = vector2;
			float sqrMagnitude = (vector2 - LHNLBNABPBD).sqrMagnitude;
			if (sqrMagnitude > num)
			{
				num = sqrMagnitude;
			}
		}
		return Mathf.Sqrt(num);
	}

	private bool IEHOGIELKJM(LFOJHOPGEMJ DFLIAOLCMKP, out Vector2 OIAODKAJCGJ)
	{
		OIAODKAJCGJ = Vector2.zero;
		Vector2[] iJKEAFKNBND = DFLIAOLCMKP.IJKEAFKNBND;
		int num = iJKEAFKNBND.Length;
		float num2 = float.MinValue;
		Vector2 vector = Vector2.zero;
		for (int i = 0; i < num; i++)
		{
			Vector2 vector2 = iJKEAFKNBND[(i + 1) % num] - iJKEAFKNBND[i];
			float magnitude = vector2.magnitude;
			if (!(magnitude < 0.0001f))
			{
				Vector2 vector3 = new Vector2(vector2.y, 0f - vector2.x) / magnitude;
				float num3 = EKNOEEINBPL(vector3, iJKEAFKNBND);
				if (num3 >= DFLIAOLCMKP.HHNFJCNFFPH)
				{
					return false;
				}
				if (num3 > num2)
				{
					num2 = num3;
					vector = vector3;
				}
			}
		}
		float num4 = 0f;
		for (int j = 0; j < 4; j++)
		{
			Vector2 vector4 = FCALHPLEJPK[j];
			Vector2 vector5 = FCALHPLEJPK[(j + 1) & 3];
			num4 += vector4.x * vector5.y - vector5.x * vector4.y;
		}
		float num5 = ((num4 >= 0f) ? 1f : (-1f));
		for (int k = 0; k < 4; k++)
		{
			Vector2 vector6 = FCALHPLEJPK[(k + 1) & 3] - FCALHPLEJPK[k];
			float magnitude2 = vector6.magnitude;
			if (!(magnitude2 < 0.0001f))
			{
				Vector2 vector7 = new Vector2(0f - vector6.y, vector6.x) * (num5 / magnitude2);
				float num6 = EKNOEEINBPL(vector7, iJKEAFKNBND);
				if (num6 >= DFLIAOLCMKP.HHNFJCNFFPH)
				{
					return false;
				}
				if (num6 > num2)
				{
					num2 = num6;
					vector = vector7;
				}
			}
		}
		if (num2 == float.MinValue)
		{
			return false;
		}
		OIAODKAJCGJ = vector * (DFLIAOLCMKP.HHNFJCNFFPH - num2);
		return true;
	}

	private Vector2 HCHCBKDGCIF(float AOMJJCKADHJ, Vector2 LHNLBNABPBD, float KKLLNAOJDIL)
	{
		Vector2 zero = Vector2.zero;
		for (int i = 0; i < 2; i++)
		{
			bool flag = false;
			float num = KKLLNAOJDIL + zero.magnitude;
			for (int j = 0; j < PAHBGJGFLLF.Count; j++)
			{
				LFHAAFINGLK lFHAAFINGLK = PAHBGJGFLLF.get_Item(j);
				if (lFHAAFINGLK.IPJEFBAEGJJ && (AOMJJCKADHJ < lFHAAFINGLK.ONPFKGBAJEE || AOMJJCKADHJ > lFHAAFINGLK.NEFGIKJACNO))
				{
					continue;
				}
				float num2 = lFHAAFINGLK.LFBGOBBCKDE * 0.5f;
				Vector2 vector = lFHAAFINGLK.BPNGJFLNKEA + lFHAAFINGLK.MDLANMCBJOJ * num2;
				float num3 = num2 + num + lFHAAFINGLK.HHNFJCNFFPH;
				if ((vector - LHNLBNABPBD).sqrMagnitude > num3 * num3)
				{
					continue;
				}
				float num4 = 0f;
				for (int k = 0; k < 4; k++)
				{
					Vector2 lhs = FCALHPLEJPK[k] - lFHAAFINGLK.BPNGJFLNKEA;
					float num5 = Vector2.Dot(lhs, lFHAAFINGLK.MDLANMCBJOJ);
					if (!(num5 < 0f - lFHAAFINGLK.HHNFJCNFFPH) && !(num5 > lFHAAFINGLK.LFBGOBBCKDE + lFHAAFINGLK.HHNFJCNFFPH))
					{
						float num6 = lFHAAFINGLK.HHNFJCNFFPH - Vector2.Dot(lhs, lFHAAFINGLK.FKEOEKIOIKN);
						if (num6 > num4)
						{
							num4 = num6;
						}
					}
				}
				if (!(num4 <= 0f))
				{
					Vector2 vector2 = lFHAAFINGLK.FKEOEKIOIKN * num4;
					for (int l = 0; l < 4; l++)
					{
						FCALHPLEJPK[l] += vector2;
					}
					zero += vector2;
					flag = true;
				}
			}
			for (int m = 0; m < PCGCBIFGDCF.Count; m++)
			{
				LFOJHOPGEMJ dFLIAOLCMKP = PCGCBIFGDCF.get_Item(m);
				if (dFLIAOLCMKP.IPJEFBAEGJJ && (AOMJJCKADHJ < dFLIAOLCMKP.ONPFKGBAJEE || AOMJJCKADHJ > dFLIAOLCMKP.NEFGIKJACNO))
				{
					continue;
				}
				float num7 = dFLIAOLCMKP.EAEOCKOMKAO + num + dFLIAOLCMKP.HHNFJCNFFPH;
				if (!((dFLIAOLCMKP.LLNFIDOBHCG - LHNLBNABPBD).sqrMagnitude > num7 * num7) && IEHOGIELKJM(dFLIAOLCMKP, out var OIAODKAJCGJ))
				{
					for (int n = 0; n < 4; n++)
					{
						FCALHPLEJPK[n] += OIAODKAJCGJ;
					}
					zero += OIAODKAJCGJ;
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		return zero;
	}

	public void GGMBBFPLMHH()
	{
		IAOGLLPHLGP = Vector2.zero;
	}

	private Vector2 FMFAGAJBOLD(Vector2 HPJGHIFBFJO, Vector2 LHNLBNABPBD)
	{
		float sqrMagnitude = HPJGHIFBFJO.sqrMagnitude;
		if (sqrMagnitude <= 1E-06f)
		{
			return HPJGHIFBFJO;
		}
		float num = Mathf.Sqrt(sqrMagnitude);
		Vector2 vector = HPJGHIFBFJO / num;
		float num2 = 0f;
		for (int i = 0; i < 4; i++)
		{
			Vector2 vector2 = PBHPJDHCBAE[i];
			Vector2 vector3 = PBHPJDHCBAE[(i + 1) & 3];
			num2 += vector2.x * vector3.y - vector3.x * vector2.y;
		}
		float num3 = ((num2 >= 0f) ? 1f : (-1f));
		float num4 = float.MaxValue;
		for (int j = 0; j < 4; j++)
		{
			Vector2 vector4 = PBHPJDHCBAE[j];
			Vector2 vector5 = PBHPJDHCBAE[(j + 1) & 3] - vector4;
			Vector2 rhs = new Vector2(vector5.y, 0f - vector5.x) * num3;
			float magnitude = rhs.magnitude;
			if (magnitude < 1E-06f)
			{
				continue;
			}
			rhs /= magnitude;
			float num5 = 0f - Vector2.Dot(vector, rhs);
			if (!(num5 <= 1E-06f))
			{
				float num6 = (0f - Vector2.Dot(LHNLBNABPBD - vector4, rhs)) / num5;
				if (num6 < num4)
				{
					num4 = num6;
				}
			}
		}
		float num7 = num4 - 1f;
		if (num7 <= 0f)
		{
			return Vector2.zero;
		}
		if (!(num > num7))
		{
			return HPJGHIFBFJO;
		}
		return vector * num7;
	}

	public void NIJCKENBIHJ()
	{
		PAHBGJGFLLF.Clear();
		PCGCBIFGDCF.Clear();
		IAOGLLPHLGP = Vector2.zero;
		CBPABLHHGDA = false;
	}
}
