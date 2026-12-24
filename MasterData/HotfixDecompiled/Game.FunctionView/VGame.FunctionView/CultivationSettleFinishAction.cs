namespace VGame.FunctionView
{
	public class CultivationSettleFinishAction : DirectorActionClip, IDialogueStep
	{
		public override string info => "疗愈结算";

		protected override void OnEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnEnter();
					if (((CultivationSettleFinishAction)(this)).IsReviewing())
					{
						return;
					}
					break;
				case 0:
				{
					Log.LogInfo((string)("CultivationSettleFinishAction OnEnter storyID={0}"), (((CultivationSettleFinishAction)(this)).GetStepCfgID()));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_ShowUIPanel<int, int> evt_ShowUIPanel = new Evt_ShowUIPanel<int, int>
					{
						PanelName = "CultivationNightHealingPanel",
						p1 = 2,
						p2 = ((CultivationSettleFinishAction)(this)).GetStepCfgID()
					};
					TraceRt.ViewEnter((204202806));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Pause();
					return;
				}
				}
				num = 0;
			}
		}

		private bool IsReviewing()
		{
			int num = 3;
			Cutscene cutscene = default;
			Story story = default;
			while (true)
			{
				switch (num)
				{
				default:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0077;
				case 0:
					return ((Story)(story)).IsReviewing;
				case 5:
					return (byte)(0) != 0;
				case 4:
					if (cutscene.sourceGraph == null)
					{
						goto IL_0077;
					}
					num = 1;
					break;
				case 1:
					story = ((Graph)(cutscene.sourceGraph)).Agent<Story>();
					num = ((story != null) ? 0 : 2);
					break;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_0077:
					num = 5;
					break;
				}
			}
		}

		protected override void OnExit()
		{
			Log.LogInfo((string)("CultivationSettleFinishAction OnExit storyID={0}"), (((CultivationSettleFinishAction)(this)).GetStepCfgID()));
			((Slate.ActionClip)(this)).OnExit();
		}

		protected override void OnUpdate(float time)
		{
			((Slate.ActionClip)(this)).OnUpdate((time));
		}

		public float GetStepStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public int GetStepCfgID()
		{
			int num = 0;
			Story story = default;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return -2;
				case 2:
					story = ((Graph)(cutscene.sourceGraph)).Agent<Story>();
					num = ((story != null) ? 1 : 4);
					break;
				case 3:
					if (cutscene.sourceGraph != null)
					{
						num = 2;
						break;
					}
					goto IL_003e;
				default:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_003e;
				case 1:
					{
						return ((Story)(story)).StoryId;
					}
					IL_003e:
					return -1;
				}
			}
		}

		public bool Skippable()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
