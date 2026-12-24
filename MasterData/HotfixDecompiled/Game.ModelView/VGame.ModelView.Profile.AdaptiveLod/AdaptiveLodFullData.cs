namespace VGame.ModelView.Profile.AdaptiveLod
{
	[Serializable]
	[CreateAssetMenu(fileName = "AdaptiveLodFullData", menuName = "性能分级配置文件/动态LOD 配置", order = 1)]
	public class AdaptiveLodFullData : ScriptableObject
	{
		[Tooltip("玩家切换画质档位后，先撤销已生效的降配，这段时间内不再触发新的降配")]
		public float qualityChangeCooldown = -649406715;

		public AdaptiveLodData[] AdaptiveLodList;

		[AdaptiveLodUnused]
		public VisImpactLvScoreData[] VisImpactLvScoreList;

		[AdaptiveLodUnused]
		public PerformanceScoreData[] PerformanceScoreList;
	}
}
