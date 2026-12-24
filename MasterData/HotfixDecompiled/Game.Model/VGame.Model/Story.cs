namespace VGame.Model
{
	public class Story : Entity, IAwake, IPreDispose, IDestroy, IUniAgent, IFlowReviewAgent
	{
		public bool IsInit;

		public bool IsDisposing { get; set; }

		public StoryInfo StoryInfo { get; set; }

		public List<TriggerGroup> TriggerGroups { get; } = new List<TriggerGroup>();

		public int StoryId
		{
			get
			{
				int num = 0;
				StoryInfo storyInfo = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 2:
						return storyInfo.id;
					}
					StoryInfo storyInfo2 = ((Story)(this)).StoryInfo;
					if (storyInfo2 == null)
					{
						storyInfo = storyInfo2;
						num = 1;
					}
					else
					{
						storyInfo = storyInfo2;
						num = 2;
					}
				}
			}
		}

		public bool IsGMPlayback { get; set; }

		public bool isPhoneStory { get; set; }

		public Action<StoryFinishInfo> OnStoryFinish { get; set; }

		public Func<StoryFinishInfo, ETTask> OnStoryFinishReport { get; set; }

		public System.Action OnStoryDisposed { get; set; }

		public bool Pause { get; }

		public bool EditorPause { get; set; }

		public StoryFinishInfo StoryFinishInfo { get; set; }

		public ESystemType SystemType { get; set; }

		public int LogicID { get; set; }

		public int InstanceID { get; set; }

		public Action<StoryFinishInfo> OnAllCmdNodeFinish { get; set; }

		public StoryOssReportData OssReportData { get; set; } = new StoryOssReportData();

		public float StartTime { get; set; }

		public bool IsCanSkip { get; set; } = (byte)(1) != 0;

		public StoryReviewSession ReviewSession { get; set; }

		public bool IsReviewing => ((Story)(this)).ReviewSession != null;

		public List<int> AllowDynamicOptionIds { get; set; } = new List<int>();

		public bool ShouldReviewSelectReachableBranch
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (((StoryReviewSession)(((Story)(this)).ReviewSession)).IsAdditionStory ? 1 : 0) == 0;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((((Story)(this)).ReviewSession == null) ? 2 : 0);
				}
			}
		}

		public bool IsReviewPinReachable(FlowOutput pin)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((StoryReviewSession)(((Story)(this)).ReviewSession)).IsPinReachable((FlowOutput)(pin));
				case 1:
					return (byte)(0) != 0;
				}
				num = ((((Story)(this)).ReviewSession != null) ? 2 : 1);
			}
		}
	}
}
