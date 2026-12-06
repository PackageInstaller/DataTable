using System;
using UnityEngine;

namespace RootMotion.Dynamics;

[Serializable]
public class Weight
{
	[Serializable]
	public enum Mode
	{
		Float,
		Curve
	}

	public Mode mode;

	public float floatValue;

	public AnimationCurve curve;

	public string tooltip = "";

	public float BDCJABPHONE(float BLBAOLKJKLI)
	{
		Mode mode = this.mode;
		if (mode == Mode.Curve)
		{
			return curve.Evaluate(BLBAOLKJKLI);
		}
		return floatValue;
	}

	public Weight(float PNCCNNBDCBN, string EADOPFCHLHD)
	{
		floatValue = PNCCNNBDCBN;
		tooltip = EADOPFCHLHD;
	}

	public Weight(float PNCCNNBDCBN)
	{
		floatValue = PNCCNNBDCBN;
	}
}
