using System;
using UnityEngine;

namespace FloatingTextSystem;

[Serializable]
public class FloatingTextEmitter
{
	public string name = "New Emitter";

	public EmitRange emitRange = new EmitRange();

	[SerializeReference]
	public EmitMode emitMode = new LinearEmitMode();

	public Vector2 lifeTimeRandomRange = new Vector2(0.8f, 1.2f);

	public Vector2 scaleRandomRange = new Vector2(0.9f, 1.1f);

	public AnimationCurve scaleCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve alphaCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public FloatingTextEmitterSample NJBNENLKOPO()
	{
		FloatingTextEmitterSample result = new FloatingTextEmitterSample
		{
			startOffset = BDKCIJNJNKF(),
			lifeTime = ICFMNLOIPAA(lifeTimeRandomRange, 1f),
			scaleRandom = ICFMNLOIPAA(scaleRandomRange, 1f)
		};
		if (emitMode == null)
		{
			result.initialVelocity = Vector2.zero;
			result.acceleration = Vector2.zero;
			return result;
		}
		if (emitMode.type == OKJJJMHJPED.Parabola)
		{
			ParabolaEmitMode parabolaEmitMode = emitMode as ParabolaEmitMode;
			if (parabolaEmitMode == null)
			{
				parabolaEmitMode = new ParabolaEmitMode();
			}
			float num = ICFMNLOIPAA(parabolaEmitMode.SpeedRange, 100f);
			float f = parabolaEmitMode.Angle * ((float)Math.PI / 180f);
			result.initialVelocity = new Vector2(Mathf.Cos(f) * num, Mathf.Sin(f) * num);
			result.acceleration = new Vector2(0f, 0f - parabolaEmitMode.Gravity);
		}
		else
		{
			LinearEmitMode linearEmitMode = emitMode as LinearEmitMode;
			if (linearEmitMode == null)
			{
				linearEmitMode = new LinearEmitMode();
			}
			result.initialVelocity = new Vector2(ICFMNLOIPAA(linearEmitMode.XRange, 0f), ICFMNLOIPAA(linearEmitMode.YRange, 80f));
			result.acceleration = new Vector2(linearEmitMode.XAcceleration, linearEmitMode.YAcceleration);
		}
		return result;
	}

	private Vector2 BDKCIJNJNKF()
	{
		if (emitRange == null)
		{
			return Vector2.zero;
		}
		Vector2 offset = emitRange.offset;
		switch (emitRange.type)
		{
		case IGDGPOBHPPE.Circle:
		{
			float x2 = emitRange.size.x;
			Vector2 vector = UnityEngine.Random.insideUnitCircle * x2;
			return offset + vector;
		}
		case IGDGPOBHPPE.Rectangle:
		{
			float num3 = emitRange.size.x * 0.5f;
			float num4 = emitRange.size.y * 0.5f;
			return offset + new Vector2(UnityEngine.Random.Range(0f - num3, num3), UnityEngine.Random.Range(0f - num4, num4));
		}
		case IGDGPOBHPPE.Sector:
		{
			float x = emitRange.size.x;
			float num = emitRange.size.y * 0.5f;
			float f = UnityEngine.Random.Range(0f - num, num) * ((float)Math.PI / 180f);
			float num2 = UnityEngine.Random.Range(0f, x);
			return offset + new Vector2(Mathf.Cos(f) * num2, Mathf.Sin(f) * num2);
		}
		default:
			return offset;
		}
	}

	public float MCMMBOGGIIF(FloatingTextEmitterSample DCMKMAKLBDF, float ADMNLHCIEIB)
	{
		float num = 1f;
		if (scaleCurve != null && scaleCurve.length > 0)
		{
			num = scaleCurve.Evaluate(ADMNLHCIEIB);
		}
		return DCMKMAKLBDF.scaleRandom * num;
	}

	private static AnimationCurve DEDDFCBIHBJ(AnimationCurve IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return new AnimationCurve(IMJEPJKHLDA.keys)
		{
			preWrapMode = IMJEPJKHLDA.preWrapMode,
			postWrapMode = IMJEPJKHLDA.postWrapMode
		};
	}

	public float DOBCNHFCLLN(float ADMNLHCIEIB)
	{
		if (alphaCurve != null && alphaCurve.length > 0)
		{
			return alphaCurve.Evaluate(ADMNLHCIEIB);
		}
		return 1f;
	}

	public Vector2 CDMAKEPGHCO(FloatingTextEmitterSample DCMKMAKLBDF, float LMPKNNDBFFF)
	{
		return DCMKMAKLBDF.startOffset + DCMKMAKLBDF.initialVelocity * LMPKNNDBFFF + 0.5f * DCMKMAKLBDF.acceleration * LMPKNNDBFFF * LMPKNNDBFFF;
	}

	public FloatingTextEmitter MIAONEDPMMA()
	{
		return new FloatingTextEmitter
		{
			name = name + "_Copy",
			emitRange = GDJPACCLEJM(emitRange),
			emitMode = OKFMINONLIB(emitMode),
			lifeTimeRandomRange = lifeTimeRandomRange,
			scaleRandomRange = scaleRandomRange,
			scaleCurve = DEDDFCBIHBJ(scaleCurve),
			alphaCurve = DEDDFCBIHBJ(alphaCurve)
		};
	}

	private static EmitRange GDJPACCLEJM(EmitRange IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return new EmitRange();
		}
		return new EmitRange
		{
			type = IMJEPJKHLDA.type,
			size = IMJEPJKHLDA.size,
			offset = IMJEPJKHLDA.offset
		};
	}

	private float ICFMNLOIPAA(Vector2 FMDDONDECMJ, float ILCDJPJKMIA)
	{
		if (Mathf.Approximately(FMDDONDECMJ.x, 0f) && Mathf.Approximately(FMDDONDECMJ.y, 0f))
		{
			return ILCDJPJKMIA;
		}
		if (FMDDONDECMJ.x > FMDDONDECMJ.y)
		{
			return UnityEngine.Random.Range(FMDDONDECMJ.y, FMDDONDECMJ.x);
		}
		return UnityEngine.Random.Range(FMDDONDECMJ.x, FMDDONDECMJ.y);
	}

	private static EmitMode OKFMINONLIB(EmitMode IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA is ParabolaEmitMode parabolaEmitMode)
		{
			return new ParabolaEmitMode
			{
				Angle = parabolaEmitMode.Angle,
				SpeedRange = parabolaEmitMode.SpeedRange,
				Gravity = parabolaEmitMode.Gravity
			};
		}
		if (IMJEPJKHLDA is LinearEmitMode linearEmitMode)
		{
			return new LinearEmitMode
			{
				XRange = linearEmitMode.XRange,
				XAcceleration = linearEmitMode.XAcceleration,
				YRange = linearEmitMode.YRange,
				YAcceleration = linearEmitMode.YAcceleration
			};
		}
		return new LinearEmitMode();
	}
}
