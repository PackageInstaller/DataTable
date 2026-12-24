namespace StoryFlowSequencer
{
	[Serializable]
	public sealed class StoryFlowMirrorEntry
	{
		[InspectorName("源骨骼路径")]
		[Tooltip("姿态来源骨骼的角色根相对路径")]
		[FormerlySerializedAs("sourceBoneName")]
		public string sourceBonePath;

		[InspectorName("目标骨骼路径")]
		[Tooltip("镜像结果写入的骨骼路径；与源路径相同表示中轴骨自镜像")]
		[FormerlySerializedAs("targetBoneName")]
		public string targetBonePath;
	}
}
