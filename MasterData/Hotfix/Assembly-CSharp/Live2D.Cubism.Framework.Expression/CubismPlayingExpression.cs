using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Expression;

[Serializable]
public class CubismPlayingExpression
{
	[SerializeField]
	public string Type;

	[SerializeField]
	public float FadeInTime;

	[SerializeField]
	public float FadeOutTime;

	[Range(0f, 1f)]
	[SerializeField]
	public float Weight;

	[SerializeField]
	public float ExpressionUserTime;

	[SerializeField]
	public float ExpressionEndTime;

	[SerializeField]
	public CubismParameter[] Destinations;

	[SerializeField]
	public float[] Value;

	[SerializeField]
	public BCECNHDJHND[] Blend;

	public CubismPlayingExpression()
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

	public static CubismPlayingExpression CPHAJOBJLKL(CubismModel FPGEFLMBLHH, CubismExpressionData OHABOPDPJKK)
	{
		if (FPGEFLMBLHH == null || OHABOPDPJKK == null)
		{
			return null;
		}
		CubismPlayingExpression cubismPlayingExpression = new CubismPlayingExpression();
		cubismPlayingExpression.Type = OHABOPDPJKK.Type;
		cubismPlayingExpression.FadeInTime = ((OHABOPDPJKK.FadeInTime < 0f) ? 1f : OHABOPDPJKK.FadeInTime);
		cubismPlayingExpression.FadeOutTime = ((OHABOPDPJKK.FadeOutTime < 0f) ? 1f : OHABOPDPJKK.FadeOutTime);
		cubismPlayingExpression.Weight = 0f;
		cubismPlayingExpression.ExpressionUserTime = 0f;
		cubismPlayingExpression.ExpressionEndTime = 0f;
		int num = OHABOPDPJKK.Parameters.Length;
		cubismPlayingExpression.Destinations = new CubismParameter[num];
		cubismPlayingExpression.Value = new float[num];
		cubismPlayingExpression.Blend = new BCECNHDJHND[num];
		for (int i = 0; i < num; i++)
		{
			cubismPlayingExpression.Destinations[i] = FPGEFLMBLHH.BJMDHBMDEPI.OGHGDCFEJJF(OHABOPDPJKK.Parameters[i].Id);
			cubismPlayingExpression.Value[i] = OHABOPDPJKK.Parameters[i].Value;
			cubismPlayingExpression.Blend[i] = OHABOPDPJKK.Parameters[i].Blend;
		}
		return cubismPlayingExpression;
	}
}
