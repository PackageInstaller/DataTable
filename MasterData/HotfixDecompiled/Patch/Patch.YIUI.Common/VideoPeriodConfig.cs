namespace Patch.YIUI.Common
{
	[Serializable]
	public class VideoPeriodConfig
	{
		[Tooltip("时段名（Day/Dusk/Night），仅用于日志")]
		public string name;

		[Tooltip("起始时刻 HH:mm:ss（含）")]
		public string startTime;

		[Tooltip("结束时刻 HH:mm:ss（不含）；小于 startTime 表示跨零点")]
		public string endTime;

		[Tooltip("该时段候选视频相对路径列表（相对 StreamingAssets，如 Video/xxx.usm），随机选 1 条播放。实际查找时会先在 Video/BackGroudHotfixVideo/ 热更视频目录下找同名文件，找不到再回落到这里配置的原始路径")]
		public List<string> videos = new List<string>();

		[Tooltip("该时段共用环境音轨")]
		public VideoAudioConfig audio;
	}
}
