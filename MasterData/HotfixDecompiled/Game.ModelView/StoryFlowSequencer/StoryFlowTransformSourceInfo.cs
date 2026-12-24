namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransformSourceInfo
	{
		public readonly StoryFlowTransformSourceCategory category;

		public readonly string displayName;

		public readonly object ownerKey;

		public readonly StoryFlowTransformSourceKey sourceKey;

		public readonly StoryFlowTransformRunIdentity runIdentity;

		public static StoryFlowTransformSourceInfo Unknown => default;

		public StoryFlowTransformSourceInfo(StoryFlowTransformSourceCategory category, string displayName, object ownerKey)
			: this(category, displayName, ownerKey, default, default)
		{
		}

		public StoryFlowTransformSourceInfo(StoryFlowTransformSourceCategory category, string displayName, object ownerKey, StoryFlowTransformSourceKey sourceKey)
			: this(category, displayName, ownerKey, sourceKey, default)
		{
		}

		public StoryFlowTransformSourceInfo(StoryFlowTransformSourceCategory category, string displayName, object ownerKey, StoryFlowTransformSourceKey sourceKey, StoryFlowTransformRunIdentity runIdentity)
		{
			this.category = category;
			this.displayName = displayName;
			this.ownerKey = ownerKey;
			this.sourceKey = sourceKey;
			this.runIdentity = runIdentity;
		}
	}
}
