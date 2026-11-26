using UnityEngine;

public class LCutInAnimation : MonoBehaviour
{
	[Header("进场延迟设置")]
	[Tooltip("Open 动画开始后，延迟多少秒再执行后续逻辑")]
	[SerializeField]
	private float openDelayTime;

	[Header("关闭延迟设置")]
	[Tooltip("Open 动画开始后，延迟多少秒触发 Close 动画")]
	[SerializeField]
	private float closeDelayTime;

	[Header("关闭动画插值设置")]
	[Tooltip("Close 动画过渡/插值时间")]
	[SerializeField]
	private float closeCrossFadeDuration = 0.3f;

	[Header("动画片段名称")]
	[SerializeField]
	private string openAnimationName = "Open";

	[SerializeField]
	private string loopAnimationName = "Loop";

	[SerializeField]
	private string closeAnimationName = "Close";

	public float OpenDelayTime => Mathf.Max(0f, openDelayTime);

	public float CloseDelayTime => Mathf.Max(0f, closeDelayTime);

	public float CloseCrossFadeDuration => Mathf.Max(0f, closeCrossFadeDuration);

	public string OpenAnimationName => openAnimationName;

	public string LoopAnimationName => loopAnimationName;

	public string CloseAnimationName => closeAnimationName;
}
