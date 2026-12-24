namespace VGame.Model.NewbieGuide
{
	public sealed class NewbieGuideStyleData
	{
		public int GuideID;

		public int StepID;

		public List<GuideHole> Holes;

		public List<GuideCompositePresent> Items;

		public EGuideCompleteMode CompleteMode;

		public EGuideClickDescPosition ClickDescPosition;

		public float MaskSoftness;

		public int DelayMs;

		public string CompleteEventKey;

		public string CompleteEventPanelPath;

		public string CompleteEventPath;

		public string CompleteEventBindName;

		public bool CompleteEventPreInvoke;

		public bool SeamlessNextOnSuccess;

		public bool SeamlessNextOnFailure;

		public bool FailurePinConnected;

		public bool EnterSeamlessly;

		public bool HasHole
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return Holes.Count > 0;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((Holes != null) ? 2 : 0);
				}
			}
		}

		public bool HasItem
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return Items.Count > 0;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((Items == null) ? 1 : 2);
				}
			}
		}
	}
}
