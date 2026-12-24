namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct AdditionalLightSettingData
	{
		[Tooltip("额外光在 Forward+ tile 上的覆盖率之和上限，按覆盖率从大到小保留，小于 0 不限制")]
		public float overdrawBudget;

		[Tooltip("通过预算的额外光中，按覆盖率从大到小允许投射阴影的数量，小于 0 不限制")]
		public int maxShadowLights;
	}
}
