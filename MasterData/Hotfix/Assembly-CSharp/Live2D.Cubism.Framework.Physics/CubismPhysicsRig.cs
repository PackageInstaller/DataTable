using System;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics;

[Serializable]
public class CubismPhysicsRig
{
	[SerializeField]
	public CubismPhysicsSubRig[] SubRigs;

	[SerializeField]
	public Vector2 Gravity = NJNAFFIGIMA.NDFHFDIBGHK;

	[SerializeField]
	public Vector2 Wind = NJNAFFIGIMA.OINOCDKCNAK;

	public CubismPhysicsController Controller { get; set; }

	public void NNANHFAGKBI(float PHLIBECGKMO)
	{
		for (int i = 0; i < SubRigs.Length; i++)
		{
			SubRigs[i].NNANHFAGKBI(PHLIBECGKMO);
		}
	}

	public void NPDMGKJOMDO()
	{
		for (int i = 0; i < SubRigs.Length; i++)
		{
			SubRigs[i].NPDMGKJOMDO();
		}
	}
}
