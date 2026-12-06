using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class ANEALKHNPPN
{
	private Vector2 FPEOFBEGMOO;

	private Vector2 EEDNNKGNKFF;

	private bool CINNLAOAFKD = true;

	private float HIONPFNMLOC;

	private float DJICMLHDLHA;

	[CompilerGenerated]
	private Vector2 POFOGJNECDF__BackingField;

	public Vector2 DNGNPJEANNK
	{
		[CompilerGenerated]
		get
		{
			return POFOGJNECDF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			POFOGJNECDF__BackingField = value;
		}
	}

	private static float OMKKJMPFMLH()
	{
		float num = OBBEBPICOBA.MBKAJMOFJBL;
		float num2 = Mathf.Max(0.001f, OBBEBPICOBA.NBAGJIPGPGH);
		return 2f * num / (num2 * num2);
	}

	public void OJDNFCKCJAG(Vector2 NIIALDEHBMD)
	{
		FPEOFBEGMOO = NIIALDEHBMD;
	}

	public void HEPPKGJEBMI(Vector2 CBBKDEGGHFP)
	{
		if (CINNLAOAFKD)
		{
			EEDNNKGNKFF = CBBKDEGGHFP;
			CINNLAOAFKD = false;
		}
	}

	public void CNMIIGPMJFL()
	{
		CAOBCPPNBNB();
		FPEOFBEGMOO = Vector2.zero;
	}

	public Vector2 JLDEADOIBLM(Vector2 CBBKDEGGHFP, float PBJNMIALFIJ, float IHPEHNAAJDM, float CKOPHAAKPGB)
	{
		DNGNPJEANNK = Vector2.zero;
		if (PBJNMIALFIJ <= 1E-06f)
		{
			return FPEOFBEGMOO;
		}
		if (CINNLAOAFKD)
		{
			EEDNNKGNKFF = CBBKDEGGHFP;
			return FPEOFBEGMOO;
		}
		Vector2 vector = CBBKDEGGHFP - EEDNNKGNKFF;
		EEDNNKGNKFF = CBBKDEGGHFP;
		float magnitude = vector.magnitude;
		float num = ((magnitude < OBBEBPICOBA.KGAHLJPIEPO) ? 0f : (magnitude / PBJNMIALFIJ));
		float hIONPFNMLOC = HIONPFNMLOC;
		float num2 = Mathf.Max(0.0001f, OBBEBPICOBA.DBLFLGAAJAP);
		float num3 = 1f - Mathf.Exp((0f - PBJNMIALFIJ) / num2);
		HIONPFNMLOC += (num - HIONPFNMLOC) * num3;
		float num4 = (HIONPFNMLOC - hIONPFNMLOC) / PBJNMIALFIJ;
		float num5 = OBBEBPICOBA.PGGKEAKCMCH;
		bool flag;
		if (num5 <= 0f)
		{
			flag = num4 >= OMKKJMPFMLH();
			if (flag)
			{
				DJICMLHDLHA = 1f;
			}
		}
		else
		{
			flag = HIONPFNMLOC >= MDFDJBMOBAD();
			if (flag)
			{
				DJICMLHDLHA = Mathf.MoveTowards(DJICMLHDLHA, 1f, PBJNMIALFIJ / num5);
			}
		}
		if (!flag)
		{
			float num6 = Mathf.Max(0.0001f, OBBEBPICOBA.KCJCJNKMDNN);
			DJICMLHDLHA = Mathf.MoveTowards(DJICMLHDLHA, 0f, PBJNMIALFIJ / num6);
		}
		if (num <= 0f)
		{
			return FPEOFBEGMOO;
		}
		float num7 = OBBEBPICOBA.CABEBMCFGAD * (1f + OBBEBPICOBA.LOBAEBEAMHP * DJICMLHDLHA);
		DNGNPJEANNK = vector * (IHPEHNAAJDM * num7);
		FPEOFBEGMOO += DNGNPJEANNK;
		FPEOFBEGMOO = Vector2.ClampMagnitude(FPEOFBEGMOO, CKOPHAAKPGB);
		return FPEOFBEGMOO;
	}

	private static float MDFDJBMOBAD()
	{
		float num = OBBEBPICOBA.MBKAJMOFJBL;
		float num2 = Mathf.Max(0.001f, OBBEBPICOBA.NBAGJIPGPGH);
		return num / num2;
	}

	public void CAOBCPPNBNB()
	{
		DNGNPJEANNK = Vector2.zero;
		CINNLAOAFKD = true;
		HIONPFNMLOC = 0f;
		DJICMLHDLHA = 0f;
	}
}
