namespace VGame.ModelView
{
	public sealed class StageActorConfig
	{
		public EStageActorType ActorType;

		public int CharacterID;

		public string ControllerPath;

		public string PrefabPath;

		public string ParentActorKey;

		public string ParentPath;

		public int Layer = -1;

		public int FaceLod = -1;

		public string[] FaceBlendShapesToReset;

		public List<string> ShowNodes;

		public List<string> HideNodes;

		public string SyncActorKey;
	}
}
