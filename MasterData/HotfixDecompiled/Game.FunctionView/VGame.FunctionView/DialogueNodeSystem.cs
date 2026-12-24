namespace VGame.FunctionView
{
	public static class DialogueNodeSystem
	{
		public static void OnDialogueSelectComplete(this DialogueNode self, Evt_DialogueSelectComplete param)
		{
			TraceRt.ViewEnter((ExprUtility.Xor((-312716511), (-195835537))));
			DialogueNodeHandler dialogueNodeHandler = ((Node)(self)).GetHandler<DialogueNodeHandler>();
			TraceRt.ViewExit();
			((DialogueNodeHandler)(dialogueNodeHandler)).NextAction((DialogueNode)(self), (System.Type)(typeof(SayAction)), (((DialogueText)(param.Cfg)).GroupID), (param.SelectIdx));
		}

		public static void OnDialogueVideoSelectComplete(this DialogueNode self, Evt_DialogueVideoSelectComplete param)
		{
			TraceRt.ViewEnter((ExprUtility.Add((-731589980), (1079720487))));
			DialogueNodeHandler dialogueNodeHandler = ((Node)(self)).GetHandler<DialogueNodeHandler>();
			TraceRt.ViewExit();
			((DialogueNodeHandler)(dialogueNodeHandler)).NextAction((DialogueNode)(self), (System.Type)(typeof(FullScreenVideoClip)), (((DialogueText)(param.Cfg)).GroupID), (param.SelectIdx));
		}

		public static void OnPlayPhoneActionFinish(this DialogueNode self, Evt_PlayPhoneActionFinish param)
		{
			TraceRt.ViewEnter((399290944));
			DialogueNodeHandler dialogueNodeHandler = ((Node)(self)).GetHandler<DialogueNodeHandler>();
			TraceRt.ViewExit();
			((DialogueNodeHandler)(dialogueNodeHandler)).NextAction((DialogueNode)(self), (System.Type)(typeof(PlayPhoneAction)), (param.StoryID), (-1));
		}

		public static void OnDialogueTimeout(this DialogueNode self, Evt_DialogueTimeout param)
		{
			TraceRt.ViewEnter((ExprUtility.Add((112699426), (13375479))));
			DialogueNodeHandler dialogueNodeHandler = ((Node)(self)).GetHandler<DialogueNodeHandler>();
			TraceRt.ViewExit();
			((DialogueNodeHandler)(dialogueNodeHandler)).Timeout((DialogueNode)(self), (Evt_DialogueTimeout)(param));
		}

		public static void OnCultivateSettleFinishClick(this DialogueNode self, Evt_CultivationSettleFinishClick param)
		{
			TraceRt.ViewEnter((77325385));
			DialogueNodeHandler dialogueNodeHandler = ((Node)(self)).GetHandler<DialogueNodeHandler>();
			TraceRt.ViewExit();
			((DialogueNodeHandler)(dialogueNodeHandler)).NextAction((DialogueNode)(self), (System.Type)(typeof(CultivationSettleFinishAction)), (param.StoryID), (-1));
		}

		public static void OnGuidedInteractionOnTrigger(this DialogueNode self, Evt_GuidedInteractionOnTrigger param)
		{
			TraceRt.ViewEnter((507192617));
			DialogueNodeHandler dialogueNodeHandler = ((Node)(self)).GetHandler<DialogueNodeHandler>();
			TraceRt.ViewExit();
			((DialogueNodeHandler)(dialogueNodeHandler)).OnGuidedInteractionOnTrigger((DialogueNode)(self), (param.TriggerCompId));
		}

		public static void OnPauseCutscene(this CutsceneNodeBase self, Evt_PauseCutscene param)
		{
						goto __obf_state_182_default;
			__obf_state_182_1:
				((Cutscene)(((CutsceneNodeBase)(self)).cutscene)).Pause();
				goto IL_005b;
			__obf_state_182_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(self)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_182_1;
				}
				goto IL_005b;
			__obf_state_182_0:
				{
					((StoryFlowAnimCore)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).Speed = (1913848805);
					return;
				}
			IL_005b:
				goto __obf_state_182_0;


		}

		public static void OnResumeCutscene(this CutsceneNodeBase self, Evt_ResumeCutscene param)
		{
						goto __obf_state_183_default;
			__obf_state_183_1:
				((Cutscene)(((CutsceneNodeBase)(self)).cutscene)).Resume();
				goto IL_001a;
			__obf_state_183_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(self)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_183_1;
				}
				goto IL_001a;
			__obf_state_183_0:
				{
					((StoryFlowAnimCore)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).Speed = (1908845755);
					return;
				}
			IL_001a:
				goto __obf_state_183_0;


		}

		public static int GetNodeIndex(this CutsceneNodeBase self)
		{
			int num = 0;
			Match match = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(self.res))
					{
						num = 1;
						continue;
					}
					return -1;
				case 1:
					match = Regex.Match((string)(System.IO.Path.GetFileNameWithoutExtension(self.res)), (string)("DialogueNode-(\\d+)$"));
					if (((Group)(match)).Success)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
				{
					if (int.TryParse(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value, out var result))
					{
						return result;
					}
					break;
				}
				}
				break;
			}
			return -1;
		}
	}
}
