using UnityEngine;

namespace Lens.Gameplay.UI.Util;

public static class FXUtil
{
	public static void SetItemFxNodeByQuality(ItemFXNodeParams param)
	{
		if (param.Particle == null)
		{
			return;
		}
		if (param.Quality < 4)
		{
			param.BindGoNormal.Value = true;
			param.BindGoGlod.Value = false;
			if (ColorUtility.TryParseHtmlString(DataConst.QualityFXColor.get_Item((DataConst.Quality)param.Quality), out var color))
			{
				ParticleSystem.MainModule main = param.Particle.main;
				ParticleSystem.MinMaxGradient startColor = new ParticleSystem.MinMaxGradient(color);
				main.startColor = startColor;
			}
		}
		else
		{
			param.BindGoNormal.Value = false;
			param.BindGoGlod.Value = true;
		}
	}
}
