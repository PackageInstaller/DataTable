using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCAAimColorOperator : IUTCAMonoOperator<UTCAAimCenterColorParam>, IUTCAMonoOperatorBase, IResetable
{
	public Image[] img;

	public Color Color_HitNormalEtc;

	public Color Color_HitEnemyEtc;

	public void Init()
	{
	}

	public void OperateMono(UTCAAimCenterColorParam param)
	{
		SetColor(param.crosshairHitEnemyEtc ? Color_HitEnemyEtc : Color_HitNormalEtc);
	}

	private void SetColor(Color color)
	{
		if (img == null)
		{
			return;
		}
		Image[] array = img;
		foreach (Image image in array)
		{
			if (image != null)
			{
				image.color = color;
			}
		}
	}

	public void Dispose()
	{
		SetColor(Color_HitNormalEtc);
		img = null;
		Color_HitNormalEtc = Color.white;
		Color_HitEnemyEtc = Color.white;
	}

	public void Reset()
	{
	}
}
