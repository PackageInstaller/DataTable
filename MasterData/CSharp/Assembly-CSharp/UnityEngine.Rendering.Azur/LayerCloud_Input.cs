using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class LayerCloud_Input
{
	[WeatherHelpBox("云层顶部透明度", "云层顶部透明度\n额外叠加的透明度, 只针对插片云, 絮状云不受影响", 0f, 0f, 1f, 1f)]
	public AnimationCurve alpha_Top = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("云层中部透明度", "云层中部透明度\n额外叠加的透明度, 只针对插片云, 絮状云不受影响", 0f, 0f, 1f, 1f)]
	public AnimationCurve alpha_Middle = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("云层底部透明度", "云层底部透明度\n额外叠加的透明度, 只针对插片云, 絮状云不受影响", 0f, 0f, 1f, 1f)]
	public AnimationCurve alpha_Bottom = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("颜色设置")]
	[WeatherHelpBox("云层亮部颜色", "云层亮部颜色\n亮部颜色 (受贴图 R 通道控制)")]
	public Gradient bright = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[WeatherHelpBox("云层暗部颜色", "云层暗部颜色\n暗部颜色 (受贴图 R 通道控制)")]
	public Gradient dark = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.blue, 0f),
			new GradientColorKey(Color.blue, 1f)
		}
	};

	[WeatherHelpBox("云层边缘颜色", "云层高亮边缘颜色\n高亮边缘 (受贴图 G 通道控制)")]
	public Gradient edge = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.gray, 0f),
			new GradientColorKey(Color.gray, 1f)
		}
	};

	[Header("云层受光设置")]
	[WeatherHelpBox("云层受光范围(半径)", "云层受太阳影响的范围\n靠近太阳的区域会被影响, 此为影响的半径", 0f, 0f, 1f, 5f)]
	public AnimationCurve sunRadius = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("云层受光亮部颜色", "云层受太阳影响，在亮部表现的颜色\n靠近太阳的区域会被影响，这个参数控制亮部区域的颜色\n太阳范围内的亮部区域 (受贴图 B 通道控制)")]
	public Gradient sunBright = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[WeatherHelpBox("云层受光暗部颜色", "云层受太阳影响，在暗部表现的颜色\n靠近太阳的区域会被影响，这个参数控制暗部区域的颜色\n太阳范围内的暗部区域 (受贴图 B 通道控制)")]
	public Gradient sunDark = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.blue, 0f),
			new GradientColorKey(Color.blue, 1f)
		}
	};

	[WeatherHelpBox("云层受光边缘颜色", "云层受太阳影响，在边缘表现的颜色\n靠近太阳的区域会被影响，这个参数控制边缘区域的颜色\n太阳范围内的高亮边缘 (受贴图 G 通道控制)")]
	public Gradient sunEdge = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.gray, 0f),
			new GradientColorKey(Color.gray, 1f)
		}
	};

	[Header("絮状云设置")]
	[WeatherHelpBox("絮状云颜色(透明度)", "絮状云的颜色和透明度设置")]
	public Gradient wisp = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		},
		alphaKeys = new GradientAlphaKey[2]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(0f, 1f)
		}
	};

	[Header("云层雾效设置")]
	[WeatherHelpBox("高处雾效强度", "云层高处受受雾效影响的强度\n强度越大，云层的可见度越低", 0f, 0f, 1f, 1f)]
	public AnimationCurve fog_Top = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("中间雾效强度", "云层中间部分受雾效影响的强度\n强度越大，云层的可见度越低", 0f, 0f, 1f, 1f)]
	public AnimationCurve fog_Middle = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("低处雾效强度", "云层低处部分受雾效影响的强度\n强度越大，云层的可见度越低", 0f, 0f, 1f, 1f)]
	public AnimationCurve fog_Bottom = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public void Evaluate(LayerCloud_Output output, float animTime)
	{
		output.alpha_Top = alpha_Top.Evaluate(animTime);
		output.alpha_Middle = alpha_Middle.Evaluate(animTime);
		output.alpha_Bottom = alpha_Bottom.Evaluate(animTime);
		output.bright = bright.Evaluate(animTime);
		output.dark = dark.Evaluate(animTime);
		output.edge = edge.Evaluate(animTime);
		output.sunRadius = sunRadius.Evaluate(animTime);
		output.sunBright = sunBright.Evaluate(animTime);
		output.sunDark = sunDark.Evaluate(animTime);
		output.sunEdge = sunEdge.Evaluate(animTime);
		output.wisp = wisp.Evaluate(animTime);
		output.fog_Top = fog_Top.Evaluate(animTime);
		output.fog_Middle = fog_Middle.Evaluate(animTime);
		output.fog_Bottom = fog_Bottom.Evaluate(animTime);
	}
}
