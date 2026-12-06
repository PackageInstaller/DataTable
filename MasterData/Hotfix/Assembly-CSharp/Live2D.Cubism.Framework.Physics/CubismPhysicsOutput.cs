using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics;

[Serializable]
public struct CubismPhysicsOutput
{
	public delegate float BPDKKBAKHEJ(Vector2 EKLMGDOHCIM, CubismParameter OHONBAIHFMB, CubismPhysicsParticle[] JHCBBHFNIHJ, int NFMMNNNAGDL, Vector2 GKLIAEHJENM);

	public delegate float FAJBBNMCAOM();

	[SerializeField]
	public string DestinationId;

	[SerializeField]
	public int ParticleIndex;

	[SerializeField]
	public Vector2 TranslationScale;

	[SerializeField]
	public float AngleScale;

	[SerializeField]
	public float Weight;

	[SerializeField]
	public KDDGLLOLLKL SourceComponent;

	[SerializeField]
	public bool IsInverted;

	[NonSerialized]
	public float ValueBelowMinimum;

	[NonSerialized]
	public float ValueExceededMaximum;

	[NonSerialized]
	public CubismParameter Destination;

	[NonSerialized]
	public BPDKKBAKHEJ GetValue;

	[NonSerialized]
	public FAJBBNMCAOM GetScale;

	private float AEKPDLJOHAJ()
	{
		return TranslationScale.x;
	}

	public void DEKFODDGEBL()
	{
		switch (SourceComponent)
		{
		case KDDGLLOLLKL.X:
			GetScale = AEKPDLJOHAJ;
			GetValue = EKEACFNKGHE;
			break;
		case KDDGLLOLLKL.Y:
			GetScale = OFFHLLCOHAJ;
			GetValue = HPKAEOPKMMN;
			break;
		case KDDGLLOLLKL.Angle:
			GetScale = CJOPBPDHNAE;
			GetValue = AMFFJPBDNEH;
			break;
		}
	}

	private float HPKAEOPKMMN(Vector2 EKLMGDOHCIM, CubismParameter OHONBAIHFMB, CubismPhysicsParticle[] JHCBBHFNIHJ, int NFMMNNNAGDL, Vector2 GKLIAEHJENM)
	{
		float num = EKLMGDOHCIM.y;
		if (IsInverted)
		{
			num *= -1f;
		}
		return num;
	}

	private float EKEACFNKGHE(Vector2 EKLMGDOHCIM, CubismParameter OHONBAIHFMB, CubismPhysicsParticle[] JHCBBHFNIHJ, int NFMMNNNAGDL, Vector2 GKLIAEHJENM)
	{
		float num = EKLMGDOHCIM.x;
		if (IsInverted)
		{
			num *= -1f;
		}
		return num;
	}

	private float OFFHLLCOHAJ()
	{
		return TranslationScale.y;
	}

	private float CJOPBPDHNAE()
	{
		return AngleScale;
	}

	private float AMFFJPBDNEH(Vector2 EKLMGDOHCIM, CubismParameter OHONBAIHFMB, CubismPhysicsParticle[] JHCBBHFNIHJ, int NFMMNNNAGDL, Vector2 GKLIAEHJENM)
	{
		Vector2 zero = Vector2.zero;
		if (NJNAFFIGIMA.IDOJLPGMCFJ)
		{
			if (NFMMNNNAGDL < 2)
			{
				zero = GKLIAEHJENM;
				zero.y *= -1f;
			}
			else
			{
				zero = JHCBBHFNIHJ[NFMMNNNAGDL - 1].Position - JHCBBHFNIHJ[NFMMNNNAGDL - 2].Position;
			}
		}
		else
		{
			zero = GKLIAEHJENM;
			zero.y *= -1f;
		}
		float num = LCGDDKBOHAP.GGMENDPLFAF(zero, EKLMGDOHCIM);
		if (IsInverted)
		{
			num *= -1f;
		}
		return num;
	}
}
