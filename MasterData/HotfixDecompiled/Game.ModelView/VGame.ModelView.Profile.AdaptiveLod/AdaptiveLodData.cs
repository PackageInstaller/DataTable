namespace VGame.ModelView.Profile.AdaptiveLod
{
	[Serializable]
	public class AdaptiveLodData
	{
		[HideInInspector]
		public bool mute;

		public AdaptiveLodType lodType;

		public LodPlatform platforms = (LodPlatform)7;

		public LodFormFactor formFactors = (LodFormFactor)3;

		public ImpactSceneType impactSceneType;

		public TargetFPS adaptiveDownFPS = (TargetFPS)ExprUtility.Xor((597055633), (597055631));

		[Tooltip("战斗帧率配置为 60 FPS 时使用此目标。「跟随常规值」括号内显示上方的常规目标，修改常规目标时会同步更新。设备会按支持的刷新率折算。")]
		public TargetFPS battle60DownFPS;

		public PerformanceType[] settingTargets;

		public int settingDownSteps = ExprUtility.Xor((-2097817526), (-2097817525));

		[AdaptiveLodUnused]
		public VisImpactLv visImpactLv;

		public TriggerData[] triggerDatas;

		[AdaptiveLodUnused]
		public float upNeedTime;
	}
}
