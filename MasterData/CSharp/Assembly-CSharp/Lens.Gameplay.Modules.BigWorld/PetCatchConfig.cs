using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[CreateAssetMenu(fileName = "pet_catch_config", menuName = "Gameplay/PetCatchConfig")]
public class PetCatchConfig : ScriptableObject
{
	[Header("表演时长-缩放比例 曲线")]
	public AnimationCurve ScaleDownCurve;

	public AnimationCurve ScaleUpCurve;

	[Header("偏移")]
	public float ShrinkOffsetY;

	public float HudOffsetY;

	public float HitEffectOffsetY;

	public float DurationEffectOffsetY;

	public float CardEffectOffsetY;

	public float SuccessEffectOffsetY;

	public float SuccessFadeEffectOffsetY;

	public float FailEffectOffsetY;

	[Header("时间轴")]
	public float hitToEffectDelay;

	public float hitToBurstDelay;

	public float hitToCardDelay;

	public float successFadeDelay;

	public float successNotifyDelay;

	public float hitDuration;

	public float successDuration;

	public float failDuration;

	public float clientDefaultFailDelay;

	[Header("四叶草动画配置")]
	public float initDelay;

	public float rotationDelay;

	public float leavesAnimDelay;

	public float parDelay;

	public float hudSuccessDuration;

	public float hudFailedDuration;

	public float feedbackSuccessDuration;

	public float feedbackFailedDuration;

	public float animEndDelaySuccess;

	public float animEndDelayFail;

	public float firstCatchDelay;

	private void OnValidate()
	{
		successFadeDelay = Mathf.Min(successFadeDelay, successDuration);
		successNotifyDelay = Mathf.Min(successNotifyDelay, successDuration);
	}
}
