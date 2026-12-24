namespace VGame.ModelView
{
	public class RangeData
	{
		[HideInInspector]
		public int storyID;

		[HideInInspector]
		public int dialogueID;

		[fsSerializeAs("rangeID")]
		[HideInInspector]
		public int rangeID;

		public Vector2Int range;

		[fsSerializeAs("StoryMetaDatas")]
		[HideInInspector]
		public List<StoryMetaData> storyMetaDatas = new List<StoryMetaData>();

		[fsSerializeAs("sceneID")]
		[HideInInspector]
		public int sceneID;

		[fsSerializeAs("characterSceneID")]
		[HideInInspector]
		public List<CharacterOpenScene> characterSceneID = new List<CharacterOpenScene>();

		public unsafe void AddData()
		{
			StoryMetaData item = new StoryMetaData
			{
				storyID = storyID,
				dialogueID = dialogueID,
				rangeID = rangeID,
				startFrame = ((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref range)))->x,
				endFrame = ((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref range)))->y,
				actorType = (ActorType)ExprUtility.Multiply((-1691519837), (0)),
				isLoop = ((byte)(0) != 0),
				avatarID = "",
				animation = "",
				attachTargetID = 0,
				attach = (AttachType)ExprUtility.Multiply((-1691519837), (0)),
				fov = -954085569,
				sceneName = "",
				textContent = "",
				position = Vector3.zero,
				rotation = Quaternion.identity
			};
			storyMetaDatas.Add(item);
		}
	}
}
