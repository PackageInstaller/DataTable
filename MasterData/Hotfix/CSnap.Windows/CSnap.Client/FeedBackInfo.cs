using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class FeedBackInfo
{
	[Header("随机旋转时操作的对象")]
	public RectTransform RotateRect;

	[Header("用于渐隐的CanvasGroup")]
	public CanvasGroup CanvasGroup;

	[Header("扩散部位-左下")]
	public RectTransform MoveRect_leftdown;

	[Header("扩散部位-左上")]
	public RectTransform MoveRect_leftup;

	[Header("扩散部位-右下")]
	public RectTransform MoveRect_rightdown;

	[Header("扩散部位-右上")]
	public RectTransform MoveRect_rightup;

	[Header("四个角扩散的最大值（x,y都是取原值）")]
	public float OffsetMax = 24f;
}
