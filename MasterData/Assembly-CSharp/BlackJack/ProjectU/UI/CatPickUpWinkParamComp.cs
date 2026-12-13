using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CatPickUpWinkParamComp : MonoBehaviour
{
	[Header("最大闪烁次数")]
	public int MaxWinkFrequency = 6;

	[Header("最小闪烁次数")]
	public int MinWinkFrequency = 4;

	[Header("单次闪烁的最大时间（秒）")]
	public float MaxSingleWinkTime = 1f;

	[Header("单词闪烁速率变化曲线")]
	public AnimationCurve Curve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	[Header("设置最大时间，防止卡死")]
	public float MaxTotalTime = 10f;

	[Header("走马灯完成后显示道具亮起的时间")]
	public float LightTime = 1f;
}
