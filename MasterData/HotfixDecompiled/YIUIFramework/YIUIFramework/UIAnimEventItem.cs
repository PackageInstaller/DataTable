namespace YIUIFramework
{
	[Serializable]
	public class UIAnimEventItem
	{
		public string ClipName;

		public int delayFrame;

		public int layer;

		[Tooltip("真正播放前先定格到动画第 0 帧，避免暴露播放前的原始状态；与延迟帧无关（delayFrame 只决定定格后等多久开播）。打开动画默认与 OnOpen 并行、变可见同帧起播，所以通常不会露出原始状态")]
		public bool InitHide;

		[Tooltip("本事件起播时叠化进入的时长，同层上正在播（或定格在末帧）的旧 clip 按权重淡出；0 = 硬切。与「初始播放时是否隐藏」互斥：后者为 true 时强制硬切。")]
		public float CrossFadeTime;
	}
}
