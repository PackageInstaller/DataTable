using UnityEngine;

namespace Lens.Gameplay.Manager.GamepadLight;

[CreateAssetMenu(fileName = "GamepadLightBrightnessCurve", menuName = "Config/GamepadConfig/手柄灯光曲线")]
public sealed class GamepadLightBrightnessCurve : ScriptableObject
{
	[Tooltip("横轴为 0~1 的时间进度，纵轴为 0~1 的亮度系数。可被多个灯效资源复用。")]
	public AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

	public float Evaluate(float phase)
	{
		if (curve != null)
		{
			return Mathf.Clamp01(curve.Evaluate(Mathf.Clamp01(phase)));
		}
		return 0f;
	}

	private void OnValidate()
	{
		if (curve == null || curve.length == 0)
		{
			curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		}
	}
}
