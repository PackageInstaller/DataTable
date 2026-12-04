using UnityEngine;

namespace CSnap.Client;

public enum ECompShowPos
{
	[InspectorName("默认")]
	None,
	[InspectorName("上方布局")]
	Up,
	[InspectorName("下方布局")]
	Down,
	[InspectorName("左侧布局")]
	Left,
	[InspectorName("右侧布局")]
	Right
}
