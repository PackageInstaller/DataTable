using UnityEngine;

public class HubNestCoopParamsComp : MonoBehaviour
{
	[Tooltip("拖拽速度")]
	public float dragSpeed = 1f;

	[Tooltip("列表入场动画播放进度多少后可以拖拽")]
	public float inAnimDragPercent = 0.6f;

	[Tooltip("点击跳转到目标 动画缓动时间")]
	public float jumpToIndexTime = 0.5f;

	[Tooltip("点击跳转到目标 回弹效果")]
	public float jumpToIndexEndElastic = 0.1f;

	[Tooltip("移除目标 动画时间")]
	public float removeAnimTime = 0.66f;
}
