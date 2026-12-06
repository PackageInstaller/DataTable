using System;
using UnityEngine;

namespace FloatingTextSystem;

[Serializable]
public class LinearEmitMode : EmitMode
{
	public Vector2 XRange
	{
		get
		{
			EAJLBPIELMA();
			return new Vector2(parameters[0], parameters[1]);
		}
		set
		{
			EAJLBPIELMA();
			parameters[0] = value.x;
			parameters[1] = value.y;
		}
	}

	public float XAcceleration
	{
		get
		{
			EAJLBPIELMA();
			return parameters[2];
		}
		set
		{
			EAJLBPIELMA();
			parameters[2] = value;
		}
	}

	public Vector2 YRange
	{
		get
		{
			EAJLBPIELMA();
			return new Vector2(parameters[3], parameters[4]);
		}
		set
		{
			EAJLBPIELMA();
			parameters[3] = value.x;
			parameters[4] = value.y;
		}
	}

	public float YAcceleration
	{
		get
		{
			EAJLBPIELMA();
			return parameters[5];
		}
		set
		{
			EAJLBPIELMA();
			parameters[5] = value;
		}
	}

	private void EAJLBPIELMA()
	{
		if (parameters == null || parameters.Length != 6)
		{
			Array.Resize(ref parameters, 6);
		}
	}

	public Vector2 KLEIFIEPMMN()
	{
		return new Vector2(XAcceleration, YAcceleration);
	}

	public LinearEmitMode()
	{
		type = OKJJJMHJPED.Linear;
		EAJLBPIELMA();
		XRange = new Vector2(-20f, 20f);
		XAcceleration = 0f;
		YRange = new Vector2(60f, 100f);
		YAcceleration = 0f;
	}

	public Vector2 KPHLGPELAPL()
	{
		float x = (float)UnityEngine.Random.Range((int)(XRange.x * 1000f), (int)(XRange.y * 1000f)) / 1000f;
		float y = (float)UnityEngine.Random.Range((int)(YRange.x * 1000f), (int)(YRange.y * 1000f)) / 1000f;
		return new Vector2(x, y);
	}
}
