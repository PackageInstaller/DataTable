namespace UnityEngine.UI.YIUILoopScrollRect
{
	[Serializable]
	public class SnapScrollSettings
	{
		[Header("基础")]
		[Tooltip("勾选：无限循环，Item 首尾相接、对象池复用。\n不勾选：有限列表，首/尾 Item 滑过中线会吸附居中。")]
		public bool Loop;

		[Tooltip("关闭后列表仍可滑动，但停止时不会自动吸附到正中。")]
		public bool Enable = true;

		[Tooltip("勾选：一次性生成全部 Item 并常驻(不做视口外回收/复用)。\n适合数据量小且固定的列表(如≤20个)，可避免快速拖动时对象生成/销毁造成的突兀动效，并让任意 Item 始终可精确定位。\n仅在非循环(Loop=false)时生效。")]
		public bool KeepAllResident;

		[Header("吸附动画")]
		[Tooltip("松手后 Item 吸附到列表正中所需的动画时长。值越大越慢。")]
		[Min(0.01f)]
		public float SnapDuration = 0.3f;

		[Tooltip("Item 中心距列表中心达到该距离(像素)时，centerRatio 降为 0。设为 0 时自动取半个视口宽/高。")]
		[Min(0f)]
		[Header("Item 展开折叠")]
		public float CenterFalloff;

		[Header("展开防抖(防止慢速拖动时卡片频闪/涟漪)")]
		[Tooltip("焦点 Item 中心距列表中心小于该值(像素)时，才允许被确认为展开焦点。\n比 DeadZone 大，用于制造\"展开触发死区\"：慢速拖动经过临界点时不会反复展开/收起。值越大越迟钝、越防抖。")]
		[Min(0f)]
		public float ExpandTriggerDeadZone = 40f;

		[Tooltip("候选焦点需要连续保持该时长(秒)才会被确认展开；确认前维持上一个已确认的展开项。\n用于过滤慢速拖动时焦点在相邻卡片间的抖动，避免\"来不及展开就被关闭\"的涟漪效果。值越大越稳但越迟钝。")]
		[Min(0f)]
		public float FocusConfirmDelay = 0.06f;

		[Tooltip("焦点切换迟滞带(像素)：拖动中，只有\"新的最近卡片\"比\"当前焦点卡片\"更靠近中心且领先超过该值时才切换焦点。\n用于抵消\"卡片展开/收起改变自身宽度→布局重排→卡片中心跳动\"造成的自激横跳(像素级极慢拖动时下一张卡反复弹)。\n建议取一张卡展开引起的中心位移量级(如 60~120)。值越大越稳，过大会导致要拖过卡片大半才切换。")]
		[Min(0f)]
		public float FocusSwitchHysteresis = 80f;

		[Header("滑动灵敏度")]
		[Tooltip("焦点 Item 与列表中心偏移小于该值(像素)时视为已居中，不再微调。")]
		[Min(0f)]
		public float DeadZone = 2f;

		[Tooltip("惯性速度(像素/秒)低于该值时认为滑动已停止，开始触发吸附。")]
		[Min(0f)]
		public float SnapVelocityThreshold = 80f;
	}
}
