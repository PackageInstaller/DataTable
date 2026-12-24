namespace VGame.YIUI
{
	public class JumpTextData
	{
		public JumpTextDurationType jumpTextDurationType;

		public int GroupSessionId;

		public long GroupOwnerId;

		public int AccumulateCount = ExprUtility.Xor((-2097817526), (-2097817525));

		public int Value;

		public FP ModificationIndicator = (FP)(ExprUtility.Multiply((-1691519837), (0)));

		public int ModSourceCount;

		public string Icon;

		public BuffSource BuffSource;

		public float DurationModifier = 1908845755;

		public float ScaleModifier = 1908845755;

		public float CalcDistanceScale = 1908845755;

		public int BuffCount;

		public int BuffId;

		public int BuffLevel;

		public int TokenCount;

		public int TokenValue;

		public int TokenState;

		public Vector2 SpawnReferencePosition;

		public bool BindHeadMount;

		public RectTransform SpawnParent;

		public float FollowTargetDuration;

		public int FollowLogicId;

		public bool IsOnStage = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public int BuffSourceSkillId;

		public bool IsMyTeam;

		public float FlyAnimationDuration;

		public float FlyAnimationDelay;

		public Vector2 FlyToPosition;

		public JumpTextType Type { get; set; } = (JumpTextType)2;
	}
}
