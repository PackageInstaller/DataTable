using System;
using UnityEngine;

namespace FloatingTextSystem;

[Serializable]
public class ParabolaEmitMode : EmitMode
{
	public float Angle
	{
		get
		{
			EAJLBPIELMA();
			return parameters[0];
		}
		set
		{
			EAJLBPIELMA();
			parameters[0] = value;
		}
	}

	public Vector2 SpeedRange
	{
		get
		{
			EAJLBPIELMA();
			return new Vector2(parameters[1], parameters[2]);
		}
		set
		{
			EAJLBPIELMA();
			parameters[1] = value.x;
			parameters[2] = value.y;
		}
	}

	public float Gravity
	{
		get
		{
			EAJLBPIELMA();
			return parameters[3];
		}
		set
		{
			EAJLBPIELMA();
			parameters[3] = value;
		}
	}

	private void EAJLBPIELMA()
	{
		if (parameters == null || parameters.Length != 4)
		{
			Array.Resize(ref parameters, 4);
		}
	}

	public Vector2 KLEIFIEPMMN()
	{
		return new Vector2(0f, 0f - Gravity);
	}

	public ParabolaEmitMode()
	{
		type = OKJJJMHJPED.Parabola;
		EAJLBPIELMA();
		Angle = 75f;
		SpeedRange = new Vector2(120f, 160f);
		Gravity = 300f;
	}

	public Vector2 KPHLGPELAPL()
	{
		float f = (float)UnityEngine.Random.Range((int)Angle, 180 - (int)Angle) * ((float)Math.PI / 180f);
		float num = (float)UnityEngine.Random.Range((int)(SpeedRange.x * 1000f), (int)(SpeedRange.y * 1000f)) / 1000f;
		return new Vector2(Mathf.Cos(f) * num, Mathf.Sin(f) * num);
	}
}
