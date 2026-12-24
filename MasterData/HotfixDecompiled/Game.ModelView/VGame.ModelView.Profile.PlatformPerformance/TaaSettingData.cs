namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct TaaSettingData
	{
		[Tooltip("TAA 质量档位，对应 URP TemporalAAQuality。")]
		public OverridableTaaQuality quality;

		[Tooltip("当前帧对历史帧的融合权重，值越大历史越少（拖影越少，闪烁越多）。范围 [0,1]。")]
		public OverridableFloat frameInfluence;

		[Tooltip("Jitter 抖动强度缩放。1 为默认全强度。范围 [0,1]。")]
		public OverridableFloat jitterScale;

		[Tooltip("Mip 偏移，负值可让纹理更清晰但可能加重摩尔纹。范围 [-1,0]。")]
		public OverridableFloat mipBias;

		[Tooltip("方差 clamp 缩放，越大画面越稳定但拖影越明显。范围 [0,1]。")]
		public OverridableFloat varianceClampScale;

		[Tooltip("对比度自适应锐化强度，0 表示关闭。范围 [0,1]。")]
		public OverridableFloat contrastAdaptiveSharpening;

		public static TaaSettingData Create()
		{
			return new TaaSettingData
			{
				quality = new OverridableTaaQuality((TaaQualityLevel)3),
				frameInfluence = new OverridableFloat(1657413863),
				jitterScale = new OverridableFloat(1908845755),
				mipBias = new OverridableFloat(1913848805),
				varianceClampScale = new OverridableFloat(1674237483),
				contrastAdaptiveSharpening = new OverridableFloat(1913848805)
			};
		}
	}
}
