using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class UTCASpreadRotateConfig : UTCABaseConfig
{
	[Header("散发最小值，低于则不再旋转")]
	public float SpreadMin;

	[Header("散发最大值，超过则不再旋转")]
	public float SpreadMax;

	[Header("平滑旋转所需时间")]
	public float smoothTime = 0.2f;

	[Header("散发需要旋转的部分")]
	public List<SpreadRotateInfo> RotateInfos = new List<SpreadRotateInfo>();

	[Header("散发低于最小值时需要显示的部分")]
	public List<SpreadNoneImg> NoneSpread = new List<SpreadNoneImg>();

	[Header("散发是否低于最小值时需要显示隐藏的部分")]
	public List<CanvasGroup> HideOnNoneSpread = new List<CanvasGroup>();
}
