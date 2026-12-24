namespace VGame.FunctionView
{
	public class PlayPadAction : DirectorActionClip, IDialogueStep
	{
		public int StoryID;

		[SerializeField]
		[HideInInspector]
		private float _length = -875652431;

		private bool alreadyPause;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		protected override void OnUpdate(float time)
		{
			int num = 4;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Pause();
					Log.LogInfo((string)("PlayPadAction: Pause ID:{0}"), (StoryID));
					alreadyPause = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 5:
					if (alreadyPause)
					{
						return;
					}
					num = 6;
					continue;
				case 0:
					if (((Cutscene)(cutscene)).currentTime <= ((Slate.ActionClip)(this)).endTime)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					if (StoryID == 0)
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					if (((Cutscene)(cutscene)).currentTime >= ((Slate.ActionClip)(this)).endTime - 1657413863)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					if (((Slate.IDirector)(((Slate.ActionClip)(this)).root)).isPaused)
					{
						return;
					}
					num = 5;
					continue;
				}
				((Slate.ActionClip)(this)).OnUpdate((time));
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		protected override void OnEnter()
		{
			int num = 1;
			StoryComponent storyComponent4 = default;
			ref LogicStartArgs reference4 = default;
			StoryComponent storyComponent6 = default;
			ref LogicStartArgs reference6 = default;
			StoryComponent storyComponent7 = default;
			ref LogicStartArgs reference7 = default;
			Cutscene cutscene = default;
			Graph graph = default;
			StoryComponent storyComponent9 = default;
			LogicStartArgs logicStartArgs = default;
			Story story = default;
			StoryComponent storyComponent2 = default;
			ref LogicStartArgs reference2 = default;
			bool? flag2 = default;
			while (true)
			{
				StoryComponent storyComponent3;
				ref LogicStartArgs reference3;
				bool? flag3;
				switch (num)
				{
				case 2:
					storyComponent3 = storyComponent4;
					reference3 = ref reference4;
					flag3 = null;
					goto IL_01e9;
				case 8:
					storyComponent3 = storyComponent6;
					reference3 = ref reference6;
					flag3 = null;
					goto IL_01e9;
				case 9:
				{
					StoryComponent storyComponent10 = storyComponent7;
					ref LogicStartArgs reference8 = ref reference7;
					Graph sourceGraph = cutscene.sourceGraph;
					if (sourceGraph == null)
					{
						graph = sourceGraph;
						reference6 = ref reference8;
						storyComponent6 = storyComponent10;
						num = 8;
					}
					else
					{
						graph = sourceGraph;
						reference6 = ref reference8;
						storyComponent6 = storyComponent10;
						num = 7;
					}
					break;
				}
				case 6:
					storyComponent3 = storyComponent7;
					reference3 = ref reference7;
					flag3 = null;
					goto IL_01e9;
				case 5:
					storyComponent9 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent9 == null)
					{
						return;
					}
					num = 3;
					break;
				default:
					((Slate.ActionClip)(this)).OnEnter();
					Log.LogInfo((string)("PlayPadAction: Enter StoryID={0}"), (StoryID));
					if (YIUIComponent.ClientScene != null)
					{
						num = 5;
						break;
					}
					return;
				case 3:
				{
					StoryComponent storyComponent8 = storyComponent9;
					logicStartArgs = new LogicStartArgs(StoryID, (ESystemType)ExprUtility.Multiply((-1691519837), (0)), 0, 0, null, OnStoryLogicFinish, null, null, null, (byte)(1) != 0);
					Cutscene obj = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)obj == null)
					{
						cutscene = obj;
						reference7 = ref logicStartArgs;
						storyComponent7 = storyComponent8;
						num = 6;
					}
					else
					{
						cutscene = obj;
						reference7 = ref logicStartArgs;
						storyComponent7 = storyComponent8;
						num = 9;
					}
					break;
				}
				case 7:
				{
					StoryComponent storyComponent5 = storyComponent6;
					ref LogicStartArgs reference5 = ref reference6;
					Story story2 = ((Graph)(graph)).Agent<Story>();
					if (story2 == null)
					{
						story = story2;
						reference4 = ref reference5;
						storyComponent4 = storyComponent5;
						num = 2;
					}
					else
					{
						story = story2;
						reference4 = ref reference5;
						storyComponent4 = storyComponent5;
						num = 0;
					}
					break;
				}
				case 0:
					storyComponent3 = storyComponent4;
					reference3 = ref reference4;
					flag3 = ((Story)(story)).IsGMPlayback;
					goto IL_01e9;
				case 4:
					{
						StoryComponent storyComponent = storyComponent2;
						ref LogicStartArgs reference = ref reference2;
						bool? flag = flag2;
						reference.IsGMPlayback = flag == true;
						((StoryComponent)(storyComponent)).LoadAndStartStoryLogic((logicStartArgs), (List<CStoryLogicParam>)(null));
						return;
					}
					IL_01e9:
					flag2 = flag3;
					reference2 = ref reference3;
					storyComponent2 = storyComponent3;
					num = 4;
					break;
				}
			}
		}

		private void OnStoryLogicFinish(LogicFinishInfo finishInfo)
		{
			alreadyPause = (byte)(0) != 0;
		}

		private void OnStoryLogicFinish(int storyID, Dictionary<int, List<int>> storyChoices)
		{
			alreadyPause = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnExit()
		{
			((Slate.ActionClip)(this)).OnExit();
			Log.LogInfo((string)("PlayPadAction: OnExit StoryID={0}"), (StoryID));
		}

		public float GetStepStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public int GetStepCfgID()
		{
			return StoryID;
		}

		public bool Skippable()
		{
			return (byte)(0) != 0;
		}
	}
}
