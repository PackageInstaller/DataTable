using System;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[Serializable]
public class UTCAHitFeedBackConfigData : MonoBehaviour
{
	[Header("扩散到最大值所需时间")]
	public float OffsetTime = 0.2f;

	[Header("持续多久开始消失")]
	public float KeepTime = 0.2f;

	[Header("渐隐所需时间")]
	public float HideTime = 0.2f;

	[Header("用于关闭三种击中反馈显示的总CanvasGroup")]
	public CanvasGroup AllHitCanvasGroup;

	[Header("常规击中反馈")]
	public FeedBackInfo NormalHit;

	[Header("弱点击中反馈")]
	public FeedBackInfo HeavyHit;

	[Header("其他非武器非弱点击中反馈")]
	public FeedBackInfo OtherHit;

	[Header("装弹进度条")]
	public Image reloadImgSlider;

	[Header("每次适用时的随机旋转角度,可为负数")]
	public Vector2 RotateAngle = new Vector2(0f, 10f);

	[Header("击杀动画")]
	public Animation KillAnim;

	[Header("弱点击杀动画")]
	public Animation WeaknessKillAnim;

	[Header("碎甲动画")]
	public Animation ArmorBreakAnim;

	[Header("换弹动画")]
	public Animation ReloadAnim;

	[Header("击杀动画CanvasGroup")]
	public CanvasGroup KillAnim_cg;

	[Header("弱点击杀动画CanvasGroup")]
	public CanvasGroup WeaknessKillAnim_cg;

	[Header("碎甲动画CanvasGroup")]
	public CanvasGroup ArmorBreakAnim_cg;

	[Header("换弹动画CanvasGroup")]
	public CanvasGroup ReloadAnim_cg;
}
