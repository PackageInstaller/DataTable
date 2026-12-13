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

	public TravelPathMoveableData(UILineRenderer _1, float _1, float _1, bool _1)
	{
		Path = _1;
		Duration = Mathf.Max(0f, _1);
		DurationStartAt = Mathf.Clamp(_1, 0f, _1);
		IsForward = _1;
	}
}
