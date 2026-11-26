using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class Galaxy_Input
{
	[WeatherHelpBox("不透明度", "银河的可见程度", 0f, 0f, 1f, 1f)]
	public AnimationCurve strength = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(0.49f, 0.5f), new Keyframe(0.51f, 0f), new Keyframe(1f, 0f));
}
