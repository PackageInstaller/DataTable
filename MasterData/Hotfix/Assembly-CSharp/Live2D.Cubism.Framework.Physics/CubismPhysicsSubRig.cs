using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics;

[Serializable]
public class CubismPhysicsSubRig
{
	[SerializeField]
	public CubismPhysicsInput[] Input;

	[SerializeField]
	public CubismPhysicsOutput[] Output;

	[SerializeField]
	public CubismPhysicsParticle[] Particles;

	[SerializeField]
	public CubismPhysicsNormalization Normalization;

	[NonSerialized]
	private CubismPhysicsRig _rig;

	public CubismPhysicsRig Rig
	{
		get
		{
			return _rig;
		}
		set
		{
			_rig = value;
		}
	}

	public void NPDMGKJOMDO()
	{
		CubismPhysicsParticle[] particles = Particles;
		particles[0].InitialPosition = Vector2.zero;
		particles[0].LastPosition = particles[0].InitialPosition;
		particles[0].LastGravity = Rig.Gravity;
		particles[0].LastGravity.y *= -1f;
		for (int i = 1; i < particles.Length; i++)
		{
			Vector2 zero = Vector2.zero;
			zero.y = particles[i].Radius;
			particles[i].InitialPosition = particles[i - 1].InitialPosition + zero;
			particles[i].Position = particles[i].InitialPosition;
			particles[i].LastPosition = particles[i].InitialPosition;
			particles[i].LastGravity = Rig.Gravity;
			particles[i].LastGravity.y *= -1f;
		}
		for (int j = 0; j < Input.Length; j++)
		{
			Input[j].DEKFODDGEBL();
		}
		for (int k = 0; k < Output.Length; k++)
		{
			Output[k].DEKFODDGEBL();
		}
	}

	private void KONNPNOBIDF(CubismParameter OHONBAIHFMB, float EKLMGDOHCIM, CubismPhysicsOutput PIDKCNDGKEF)
	{
		float num = 1f;
		num = PIDKCNDGKEF.GetScale();
		float num2 = EKLMGDOHCIM * num;
		if (num2 < OHONBAIHFMB.BHBCNBOLELE)
		{
			if (num2 < PIDKCNDGKEF.ValueBelowMinimum)
			{
				PIDKCNDGKEF.ValueBelowMinimum = num2;
			}
			num2 = OHONBAIHFMB.BHBCNBOLELE;
		}
		else if (num2 > OHONBAIHFMB.NNHADHECPMA)
		{
			if (num2 > PIDKCNDGKEF.ValueExceededMaximum)
			{
				PIDKCNDGKEF.ValueExceededMaximum = num2;
			}
			num2 = OHONBAIHFMB.NNHADHECPMA;
		}
		float num3 = PIDKCNDGKEF.Weight / NJNAFFIGIMA.HNMDPJEJKFK;
		if (num3 >= 1f)
		{
			OHONBAIHFMB.Value = num2;
			return;
		}
		num2 = OHONBAIHFMB.Value * (1f - num3) + num2 * num3;
		OHONBAIHFMB.Value = num2;
	}

	private void BBBBGJMIEEL(CubismPhysicsParticle[] MMLBCNNJDDO, Vector2 HKJFAEMEEFN, float NCIJEMCKEHO, Vector2 PJLLHGKMKEI, float KOIIIOLMHAL, float PHLIBECGKMO)
	{
		MMLBCNNJDDO[0].Position = HKJFAEMEEFN;
		Vector2 vector = LCGDDKBOHAP.HHAJDPFIFJA(LCGDDKBOHAP.FKJGMPJHCFE(NCIJEMCKEHO));
		vector.Normalize();
		for (int i = 1; i < MMLBCNNJDDO.Length; i++)
		{
			MMLBCNNJDDO[i].Force = vector * MMLBCNNJDDO[i].Acceleration + PJLLHGKMKEI;
			MMLBCNNJDDO[i].LastPosition = MMLBCNNJDDO[i].Position;
			float num = MMLBCNNJDDO[i].Delay * PHLIBECGKMO * 30f;
			Vector2 vector2 = MMLBCNNJDDO[i].Position - MMLBCNNJDDO[i - 1].Position;
			float f = LCGDDKBOHAP.GGMENDPLFAF(MMLBCNNJDDO[i].LastGravity, vector) / NJNAFFIGIMA.CKGNKMIIAIC;
			vector2.x = Mathf.Cos(f) * vector2.x - vector2.y * Mathf.Sin(f);
			vector2.y = Mathf.Sin(f) * vector2.x + vector2.y * Mathf.Cos(f);
			MMLBCNNJDDO[i].Position = MMLBCNNJDDO[i - 1].Position + vector2;
			Vector2 vector3 = MMLBCNNJDDO[i].Velocity * num;
			Vector2 vector4 = MMLBCNNJDDO[i].Force * num * num;
			MMLBCNNJDDO[i].Position = MMLBCNNJDDO[i].Position + vector3 + vector4;
			Vector2 vector5 = MMLBCNNJDDO[i].Position - MMLBCNNJDDO[i - 1].Position;
			vector5.Normalize();
			MMLBCNNJDDO[i].Position = MMLBCNNJDDO[i - 1].Position + vector5 * MMLBCNNJDDO[i].Radius;
			if (Mathf.Abs(MMLBCNNJDDO[i].Position.x) < KOIIIOLMHAL)
			{
				MMLBCNNJDDO[i].Position.x = 0f;
			}
			if (num != 0f)
			{
				MMLBCNNJDDO[i].Velocity = (MMLBCNNJDDO[i].Position - MMLBCNNJDDO[i].LastPosition) / num * MMLBCNNJDDO[i].Mobility;
			}
			MMLBCNNJDDO[i].Force = Vector2.zero;
			MMLBCNNJDDO[i].LastGravity = vector;
		}
	}

	public CubismPhysicsSubRig()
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

	public void NNANHFAGKBI(float PHLIBECGKMO)
	{
		float FNGFBFHOLFA = 0f;
		Vector2 DLJKBPBMHHE = Vector2.zero;
		for (int i = 0; i < Input.Length; i++)
		{
			float hKBKMKOIBMD = Input[i].Weight / NJNAFFIGIMA.HNMDPJEJKFK;
			if (Input[i].Source == null)
			{
				Input[i].Source = Rig.Controller.BJMDHBMDEPI.OGHGDCFEJJF(Input[i].SourceId);
			}
			CubismParameter source = Input[i].Source;
			Input[i].GetNormalizedParameterValue(ref DLJKBPBMHHE, ref FNGFBFHOLFA, source, Normalization, hKBKMKOIBMD);
		}
		float f = LCGDDKBOHAP.FKJGMPJHCFE(0f - FNGFBFHOLFA);
		DLJKBPBMHHE.x = DLJKBPBMHHE.x * Mathf.Cos(f) - DLJKBPBMHHE.y * Mathf.Sin(f);
		DLJKBPBMHHE.y = DLJKBPBMHHE.x * Mathf.Sin(f) + DLJKBPBMHHE.y * Mathf.Cos(f);
		BBBBGJMIEEL(Particles, DLJKBPBMHHE, FNGFBFHOLFA, Rig.Wind, 0.001f * Normalization.Position.Maximum, PHLIBECGKMO);
		for (int j = 0; j < Output.Length; j++)
		{
			int particleIndex = Output[j].ParticleIndex;
			if (particleIndex >= 1 && particleIndex < Particles.Length)
			{
				if (Output[j].Destination == null)
				{
					Output[j].Destination = Rig.Controller.BJMDHBMDEPI.OGHGDCFEJJF(Output[j].DestinationId);
				}
				CubismParameter destination = Output[j].Destination;
				Vector2 eKLMGDOHCIM = Particles[particleIndex].Position - Particles[particleIndex - 1].Position;
				float eKLMGDOHCIM2 = Output[j].GetValue(eKLMGDOHCIM, destination, Particles, particleIndex, Rig.Gravity);
				KONNPNOBIDF(destination, eKLMGDOHCIM2, Output[j]);
				continue;
			}
			break;
		}
	}
}
