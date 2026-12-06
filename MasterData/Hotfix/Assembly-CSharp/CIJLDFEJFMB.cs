using System.Collections.Generic;
using UnityEngine;

public class CIJLDFEJFMB
{
	private Vector3 FAJNFPNANOP;

	private Vector3 MFJLJMEEJOE;

	private Vector3 EMFDOPIBLLM;

	private Vector3 KBPILFJOHFP;

	private static List<Vector4> NMIPEGDKAFG = new List<Vector4>(1024);

	private Vector3[] DOLAENHIDMG;

	private int GCPLHFECJOI;

	public readonly float JKGKBGCPPDN;

	public void PMNEJGBEGJI(float MKLGCENPBKL, Color DEMILDDLMBN)
	{
		Vector3 start = NNANHFAGKBI(0f);
		for (int i = 0; i < 100; i++)
		{
			Vector3 vector = NNANHFAGKBI((float)(i + 1) * 0.01f);
			Debug.DrawLine(start, vector, DEMILDDLMBN, MKLGCENPBKL);
			start = vector;
		}
	}

	public Vector3 NNANHFAGKBI(float LMPKNNDBFFF, bool OBMEGJGMBAD = true)
	{
		if (OBMEGJGMBAD)
		{
			float num = LMPKNNDBFFF * (float)GCPLHFECJOI;
			int num2 = Mathf.FloorToInt(num);
			if (num2 < 0)
			{
				num2 = 0;
			}
			else if (num2 >= GCPLHFECJOI - 1)
			{
				return DOLAENHIDMG[GCPLHFECJOI - 1];
			}
			return Vector3.Lerp(DOLAENHIDMG[num2], DOLAENHIDMG[num2 + 1], num - (float)num2);
		}
		return AJOOKCLJMAP.ELFIDKHKMAJ(LMPKNNDBFFF, FAJNFPNANOP, MFJLJMEEJOE, EMFDOPIBLLM, KBPILFJOHFP);
	}

	public CIJLDFEJFMB(Vector3 BPNGJFLNKEA, Vector3 IOBJJHNEPDJ, Vector3 ANGHINOEGPA, Vector3 DHHGECAMLOL, uint DCMKMAKLBDF)
	{
		FAJNFPNANOP = BPNGJFLNKEA;
		MFJLJMEEJOE = IOBJJHNEPDJ;
		EMFDOPIBLLM = ANGHINOEGPA;
		KBPILFJOHFP = DHHGECAMLOL;
		NMIPEGDKAFG.Clear();
		GCPLHFECJOI = (int)DCMKMAKLBDF;
		int num = GCPLHFECJOI * 4;
		float num2 = 1f / (float)num;
		JKGKBGCPPDN = 0f;
		NMIPEGDKAFG.Add(FAJNFPNANOP);
		for (int i = 1; i < num; i++)
		{
			Vector4 vector = GFPPLAKIIJK(num2 * (float)i);
			float num3 = Vector3.Distance(vector, NMIPEGDKAFG.get_Item(i - 1));
			JKGKBGCPPDN += num3;
			vector.w = JKGKBGCPPDN;
			NMIPEGDKAFG.Add(vector);
		}
		num2 = JKGKBGCPPDN / (float)GCPLHFECJOI;
		DOLAENHIDMG = new Vector3[GCPLHFECJOI];
		int num4 = 0;
		DOLAENHIDMG[num4++] = BPNGJFLNKEA;
		for (int j = 1; j < num; j++)
		{
			if (num4 >= GCPLHFECJOI - 1)
			{
				break;
			}
			if (NMIPEGDKAFG.get_Item(j).w >= (float)num4 * num2)
			{
				DOLAENHIDMG[num4++] = NMIPEGDKAFG.get_Item(j);
			}
		}
		DOLAENHIDMG[num4] = NMIPEGDKAFG.get_Item(NMIPEGDKAFG.Count - 1);
	}

	public Vector3 OLCBLEHIDJI(float LMPKNNDBFFF)
	{
		return AJOOKCLJMAP.BPIPOIOOIPK(Mathf.Clamp01(LMPKNNDBFFF), FAJNFPNANOP, MFJLJMEEJOE, EMFDOPIBLLM, KBPILFJOHFP);
	}

	private Vector3 GFPPLAKIIJK(float LMPKNNDBFFF)
	{
		return AJOOKCLJMAP.ELFIDKHKMAJ(LMPKNNDBFFF, FAJNFPNANOP, MFJLJMEEJOE, EMFDOPIBLLM, KBPILFJOHFP);
	}
}
