using UnityEngine;

namespace CSnap.Client;

public class UTCALowAmmoConfig : UTCABaseConfig
{
	[Header("低弹药百分比区间")]
	[Range(0f, 1f)]
	public float LowAmmoPercentRange = 0.1f;

	[Header("低弹药颜色")]
	public Color LowAmmoPercentColor = Color.red;

	[Header("低弹药闪烁触发百分比")]
	[Range(0f, 1f)]
	public float LowAmmoPercent = 0.1f;

	[Header("低弹药闪烁触发延迟秒数")]
	public float LowAmmoDelayTime = 1f;

	[Header("低弹药单次熄/亮所需秒数")]
	public float LowAmmoAlphaTime = 1f;
}
