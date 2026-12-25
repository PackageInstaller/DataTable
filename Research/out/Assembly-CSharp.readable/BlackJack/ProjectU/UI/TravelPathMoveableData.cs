using System;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class TravelPathMoveableData
{
	[Header("路径")]
	public UILineRenderer Path;

	[Header("移动时间")]
	public float Duration;

	[Header("从何时开始")]
	public float DurationStartAt;

	[Header("移动方向（True正向，False反向）")]
	public bool IsForward = true;

	public TravelPathMoveableData(UILineRenderer p1, float p2, float p3, bool p4)
	{
		Path = p1;
		Duration = Mathf.Max(0f, p2);
		DurationStartAt = Mathf.Clamp(p3, 0f, p2);
		IsForward = p4;
	}
}
