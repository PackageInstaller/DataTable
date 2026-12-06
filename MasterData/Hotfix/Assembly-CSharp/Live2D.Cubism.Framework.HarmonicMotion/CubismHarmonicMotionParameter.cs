using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.HarmonicMotion;

public sealed class CubismHarmonicMotionParameter : MonoBehaviour
{
	[SerializeField]
	public int Channel;

	[SerializeField]
	public CMFDOJIDPBA Direction;

	[SerializeField]
	[Range(0f, 1f)]
	public float NormalizedOrigin = 0.5f;

	[Range(0f, 1f)]
	[SerializeField]
	public float NormalizedRange = 0.5f;

	[Range(0.01f, 10f)]
	[SerializeField]
	public float Duration = 3f;

	[CompilerGenerated]
	private float PPDLKLNBMOD__BackingField;

	[CompilerGenerated]
	private float IIBLJNFBMGA__BackingField;

	[CompilerGenerated]
	private float JKIAAEMFLED__BackingField;

	[CompilerGenerated]
	private float HCKPJGHAHHO__BackingField;

	private bool IIIIEDEGGIB => Mathf.Abs(JLAJIBNKILK) >= Mathf.Epsilon;

	private float NNHADHECPMA
	{
		[CompilerGenerated]
		get
		{
			return PPDLKLNBMOD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PPDLKLNBMOD__BackingField = value;
		}
	}

	private float BHBCNBOLELE
	{
		[CompilerGenerated]
		get
		{
			return IIBLJNFBMGA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IIBLJNFBMGA__BackingField = value;
		}
	}

	private float JLAJIBNKILK
	{
		[CompilerGenerated]
		get
		{
			return JKIAAEMFLED__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JKIAAEMFLED__BackingField = value;
		}
	}

	private float FGHOGOPGPKH
	{
		[CompilerGenerated]
		get
		{
			return HCKPJGHAHHO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HCKPJGHAHHO__BackingField = value;
		}
	}

	private void NPDMGKJOMDO()
	{
		CubismParameter component = GetComponent<CubismParameter>();
		NNHADHECPMA = component.NNHADHECPMA;
		BHBCNBOLELE = component.BHBCNBOLELE;
		JLAJIBNKILK = NNHADHECPMA - BHBCNBOLELE;
	}

	private void LACLIAFNBKE(ref float FPCBBCBABEO, ref float FMDDONDECMJ)
	{
		switch (Direction)
		{
		case CMFDOJIDPBA.Left:
			if (FPCBBCBABEO - FMDDONDECMJ >= BHBCNBOLELE)
			{
				FMDDONDECMJ /= 2f;
				FPCBBCBABEO -= FMDDONDECMJ;
			}
			else
			{
				FMDDONDECMJ = (FPCBBCBABEO - BHBCNBOLELE) / 2f;
				FPCBBCBABEO = BHBCNBOLELE + FMDDONDECMJ;
				NormalizedRange = FMDDONDECMJ * 2f / JLAJIBNKILK;
			}
			break;
		case CMFDOJIDPBA.Right:
			if (FPCBBCBABEO + FMDDONDECMJ <= NNHADHECPMA)
			{
				FMDDONDECMJ /= 2f;
				FPCBBCBABEO += FMDDONDECMJ;
			}
			else
			{
				FMDDONDECMJ = (NNHADHECPMA - FPCBBCBABEO) / 2f;
				FPCBBCBABEO = NNHADHECPMA - FMDDONDECMJ;
				NormalizedRange = FMDDONDECMJ * 2f / JLAJIBNKILK;
			}
			break;
		}
		if (FPCBBCBABEO - FMDDONDECMJ < BHBCNBOLELE)
		{
			FMDDONDECMJ = FPCBBCBABEO - BHBCNBOLELE;
			NormalizedRange = FMDDONDECMJ / JLAJIBNKILK;
		}
		else if (FPCBBCBABEO + FMDDONDECMJ > NNHADHECPMA)
		{
			FMDDONDECMJ = NNHADHECPMA - FPCBBCBABEO;
			NormalizedRange = FMDDONDECMJ / JLAJIBNKILK;
		}
	}

	internal void PADJHECFOCO(float[] NDIEEANMLIA)
	{
		FGHOGOPGPKH += Time.deltaTime * NDIEEANMLIA[Channel];
		while (FGHOGOPGPKH > Duration)
		{
			FGHOGOPGPKH -= Duration;
		}
	}

	internal float NNANHFAGKBI()
	{
		if (!IIIIEDEGGIB)
		{
			NPDMGKJOMDO();
		}
		float FPCBBCBABEO = BHBCNBOLELE + NormalizedOrigin * JLAJIBNKILK;
		float FMDDONDECMJ = NormalizedRange * JLAJIBNKILK;
		LACLIAFNBKE(ref FPCBBCBABEO, ref FMDDONDECMJ);
		return FPCBBCBABEO + FMDDONDECMJ * Mathf.Sin(FGHOGOPGPKH * ((float)Math.PI * 2f) / Duration);
	}
}
