using System;
using Live2D.Cubism.Framework.Physics;
using UnityEngine;

namespace Live2D.Cubism.Framework.Json;

[Serializable]
public sealed class CubismPhysics3Json
{
	[Serializable]
	public struct SerializableVector2
	{
		[SerializeField]
		public float X;

		[SerializeField]
		public float Y;
	}

	[Serializable]
	public struct SerializableNormalizationValue
	{
		[SerializeField]
		public float Minimum;

		[SerializeField]
		public float Default;

		[SerializeField]
		public float Maximum;
	}

	[Serializable]
	public struct SerializableParameter
	{
		[SerializeField]
		public string Target;

		[SerializeField]
		public string Id;
	}

	[Serializable]
	public struct SerializableInput
	{
		[SerializeField]
		public SerializableParameter Source;

		[SerializeField]
		public float Weight;

		[SerializeField]
		public string Type;

		[SerializeField]
		public bool Reflect;
	}

	[Serializable]
	public struct SerializableOutput
	{
		[SerializeField]
		public SerializableParameter Destination;

		[SerializeField]
		public int VertexIndex;

		[SerializeField]
		public float Scale;

		[SerializeField]
		public float Weight;

		[SerializeField]
		public string Type;

		[SerializeField]
		public bool Reflect;
	}

	[Serializable]
	public struct SerializableVertex
	{
		[SerializeField]
		public SerializableVector2 Position;

		[SerializeField]
		public float Mobility;

		[SerializeField]
		public float Delay;

		[SerializeField]
		public float Acceleration;

		[SerializeField]
		public float Radius;
	}

	[Serializable]
	public struct SerializableNormalization
	{
		[SerializeField]
		public SerializableNormalizationValue Position;

		[SerializeField]
		public SerializableNormalizationValue Angle;
	}

	[Serializable]
	public struct SerializablePhysicsSettings
	{
		[SerializeField]
		public string Id;

		[SerializeField]
		public SerializableInput[] Input;

		[SerializeField]
		public SerializableOutput[] Output;

		[SerializeField]
		public SerializableVertex[] Vertices;

		[SerializeField]
		public SerializableNormalization Normalization;
	}

	[Serializable]
	public struct SerializableMeta
	{
		[SerializeField]
		public int PhysicsSettingCount;

		[SerializeField]
		public int TotalInputCount;

		[SerializeField]
		public int TotalOutputCount;

		[SerializeField]
		public int TotalVertexCount;

		[SerializeField]
		public SerializableEffectiveForces EffectiveForces;
	}

	[Serializable]
	public struct SerializableEffectiveForces
	{
		[SerializeField]
		public SerializableVector2 Gravity;

		[SerializeField]
		public SerializableVector2 Wind;
	}

	[SerializeField]
	public int Version;

	[SerializeField]
	public SerializableMeta Meta;

	[SerializeField]
	public SerializablePhysicsSettings[] PhysicsSettings;

	private CubismPhysicsNormalization CGIEODBFAPG(SerializableNormalization IMJEPJKHLDA)
	{
		return new CubismPhysicsNormalization
		{
			Position = 
			{
				Maximum = IMJEPJKHLDA.Position.Maximum,
				Minimum = IMJEPJKHLDA.Position.Minimum,
				Default = IMJEPJKHLDA.Position.Default
			},
			Angle = 
			{
				Maximum = IMJEPJKHLDA.Angle.Maximum,
				Minimum = IMJEPJKHLDA.Angle.Minimum,
				Default = IMJEPJKHLDA.Angle.Default
			}
		};
	}

	public static CubismPhysics3Json BCBIAEHOEBD(TextAsset CBILOMBDPMM)
	{
		if (!(CBILOMBDPMM == null))
		{
			return BCBIAEHOEBD(CBILOMBDPMM.text);
		}
		return null;
	}

	public CubismPhysics3Json()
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

	public CubismPhysicsRig CDOJCNODCDD()
	{
		CubismPhysicsRig cubismPhysicsRig = new CubismPhysicsRig();
		cubismPhysicsRig.Gravity.x = Meta.EffectiveForces.Gravity.X;
		cubismPhysicsRig.Gravity.y = Meta.EffectiveForces.Gravity.Y;
		cubismPhysicsRig.Wind.x = Meta.EffectiveForces.Wind.X;
		cubismPhysicsRig.Wind.y = Meta.EffectiveForces.Wind.Y;
		cubismPhysicsRig.SubRigs = new CubismPhysicsSubRig[Meta.PhysicsSettingCount];
		for (int i = 0; i < cubismPhysicsRig.SubRigs.Length; i++)
		{
			cubismPhysicsRig.SubRigs[i] = new CubismPhysicsSubRig
			{
				Input = KNJDCIIBCIO(PhysicsSettings[i].Input),
				Output = AIEBFEHGELH(PhysicsSettings[i].Output),
				Particles = ADABLOKABPI(PhysicsSettings[i].Vertices),
				Normalization = CGIEODBFAPG(PhysicsSettings[i].Normalization)
			};
		}
		return cubismPhysicsRig;
	}

	private CubismPhysicsInput[] KNJDCIIBCIO(SerializableInput[] IMJEPJKHLDA)
	{
		CubismPhysicsInput[] array = new CubismPhysicsInput[IMJEPJKHLDA.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new CubismPhysicsInput
			{
				SourceId = IMJEPJKHLDA[i].Source.Id,
				AngleScale = 0f,
				ScaleOfTranslation = Vector2.zero,
				Weight = IMJEPJKHLDA[i].Weight,
				SourceComponent = (KDDGLLOLLKL)Enum.Parse(typeof(KDDGLLOLLKL), IMJEPJKHLDA[i].Type),
				IsInverted = IMJEPJKHLDA[i].Reflect
			};
		}
		return array;
	}

	private CubismPhysicsOutput[] AIEBFEHGELH(SerializableOutput[] IMJEPJKHLDA)
	{
		CubismPhysicsOutput[] array = new CubismPhysicsOutput[IMJEPJKHLDA.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new CubismPhysicsOutput
			{
				DestinationId = IMJEPJKHLDA[i].Destination.Id,
				ParticleIndex = IMJEPJKHLDA[i].VertexIndex,
				TranslationScale = Vector2.zero,
				AngleScale = IMJEPJKHLDA[i].Scale,
				Weight = IMJEPJKHLDA[i].Weight,
				SourceComponent = (KDDGLLOLLKL)Enum.Parse(typeof(KDDGLLOLLKL), IMJEPJKHLDA[i].Type),
				IsInverted = IMJEPJKHLDA[i].Reflect,
				ValueBelowMinimum = 0f,
				ValueExceededMaximum = 0f
			};
		}
		return array;
	}

	public static CubismPhysics3Json BCBIAEHOEBD(string DNKPKKNHCEN)
	{
		if (!string.IsNullOrEmpty(DNKPKKNHCEN))
		{
			return JsonUtility.FromJson<CubismPhysics3Json>(DNKPKKNHCEN);
		}
		return null;
	}

	private CubismPhysicsParticle[] ADABLOKABPI(SerializableVertex[] IMJEPJKHLDA)
	{
		CubismPhysicsParticle[] array = new CubismPhysicsParticle[IMJEPJKHLDA.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new CubismPhysicsParticle
			{
				InitialPosition = 
				{
					x = IMJEPJKHLDA[i].Position.X,
					y = IMJEPJKHLDA[i].Position.Y
				},
				Mobility = IMJEPJKHLDA[i].Mobility,
				Delay = IMJEPJKHLDA[i].Delay,
				Acceleration = IMJEPJKHLDA[i].Acceleration,
				Radius = IMJEPJKHLDA[i].Radius,
				Position = Vector2.zero,
				LastPosition = Vector2.zero,
				LastGravity = Vector2.down,
				Force = Vector2.zero,
				Velocity = Vector2.zero
			};
		}
		return array;
	}
}
