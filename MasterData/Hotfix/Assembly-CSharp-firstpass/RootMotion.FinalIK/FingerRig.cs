using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

public class FingerRig : SolverManager
{
	[Tooltip("The master weight for all fingers.")]
	[Range(0f, 1f)]
	public float weight = 1f;

	public Finger[] fingers = new Finger[0];

	[CompilerGenerated]
	private bool NCDLAPELBFD__BackingField;

	public bool JOHCLJKEGLP
	{
		[CompilerGenerated]
		get
		{
			return NCDLAPELBFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NCDLAPELBFD__BackingField = value;
		}
	}

	public void BKHOFIHMLNM(int JFDBEBMJNEE)
	{
		if ((float)JFDBEBMJNEE < 0f || JFDBEBMJNEE >= fingers.Length)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("RemoveFinger index out of bounds.", transform);
			return;
		}
		if (fingers.Length == 1)
		{
			fingers = new Finger[0];
			return;
		}
		Finger[] array = new Finger[fingers.Length - 1];
		int num = 0;
		for (int i = 0; i < fingers.Length; i++)
		{
			if (i != JFDBEBMJNEE)
			{
				array[num] = fingers[i];
				num++;
			}
		}
		fingers = array;
	}

	public void MHLIGFHGFCH()
	{
		Finger[] array = fingers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Update(weight);
		}
	}

	protected override void MDOINGLALGO()
	{
		JOHCLJKEGLP = true;
		for (int i = 0; i < fingers.Length; i++)
		{
			fingers[i].DIJEBFFMCGA(transform, i);
			if (!fingers[i].initiated)
			{
				JOHCLJKEGLP = false;
			}
		}
	}

	public void JFNAPJILEAK()
	{
		Finger[] array = fingers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].JFNAPJILEAK();
		}
	}

	protected override void KGADBPEOJDC()
	{
		if (!(weight <= 0f))
		{
			GNNAHAMEPJA();
		}
	}

	protected override void PEDJIJHHONO()
	{
		MHLIGFHGFCH();
	}

	public void GNNAHAMEPJA()
	{
		if (!(weight <= 0f))
		{
			Finger[] array = fingers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].KGADBPEOJDC();
			}
		}
	}

	public void PNECOELGBDH(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL, Transform NOEFMOIEJAD, Transform IEELGIJIDAL = null)
	{
		Finger finger = new Finger();
		finger.bone1 = JCCCJEAEHCB;
		finger.bone2 = OJDHCJHCAAJ;
		finger.bone3 = FHDBLHCPBDL;
		finger.tip = NOEFMOIEJAD;
		finger.target = IEELGIJIDAL;
		Array.Resize(ref fingers, fingers.Length + 1);
		fingers[fingers.Length - 1] = finger;
		JOHCLJKEGLP = false;
		finger.DIJEBFFMCGA(transform, fingers.Length - 1);
		if (fingers[fingers.Length - 1].initiated)
		{
			JOHCLJKEGLP = true;
		}
	}

	private void GLILGKFHIAG(Transform NMMILDIJDLE, ref Transform[] GNCIPBELLEF)
	{
		Array.Resize(ref GNCIPBELLEF, GNCIPBELLEF.Length + 1);
		GNCIPBELLEF[GNCIPBELLEF.Length - 1] = NMMILDIJDLE;
		if (NMMILDIJDLE.childCount == 1)
		{
			GLILGKFHIAG(NMMILDIJDLE.GetChild(0), ref GNCIPBELLEF);
		}
	}

	public bool AFFJPPPMDLD(ref string MMIMCGDGAMJ)
	{
		Finger[] array = fingers;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].AFFJPPPMDLD(ref MMIMCGDGAMJ))
			{
				return false;
			}
		}
		return true;
	}

	public void GOGPKBFELLH()
	{
		fingers = new Finger[0];
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform[] GNCIPBELLEF = new Transform[0];
			GLILGKFHIAG(transform.GetChild(i), ref GNCIPBELLEF);
			if (GNCIPBELLEF.Length == 3 || GNCIPBELLEF.Length == 4)
			{
				Finger finger = new Finger();
				finger.bone1 = GNCIPBELLEF[0];
				finger.bone2 = GNCIPBELLEF[1];
				if (GNCIPBELLEF.Length == 3)
				{
					finger.tip = GNCIPBELLEF[2];
				}
				else
				{
					finger.bone3 = GNCIPBELLEF[2];
					finger.tip = GNCIPBELLEF[3];
				}
				finger.weight = 1f;
				Array.Resize(ref fingers, fingers.Length + 1);
				fingers[fingers.Length - 1] = finger;
			}
		}
	}
}
