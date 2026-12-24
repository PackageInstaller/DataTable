namespace Slate.ActionClips
{
	public class SayAction : BaseDialogueActorActionClip<DataSayAction>, IDialogueChoiceStep, IDialogueStep, ICutscenePreload, IKeepLastFrameHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetLipsyncBakedData>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BakedData> <>t__builder;

			public string wwiseID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BakedData bakedData2;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					string text = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							bakedData2 = null;
							goto end_IL_0030;
						case 7:
							text = LipsyncAssetPath.GetAddress((string)(wwiseID));
							num2 = (string.IsNullOrEmpty(text) ? 5 : 1);
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016c;
						case 5:
							Log.Warning((string)(ZString.Format((string)("LipsyncAssetPath.GetAddress 返回 null, wwiseID={0}"), (string)(wwiseID))));
							bakedData2 = null;
							goto end_IL_0030;
						case 2:
							Log.Error((string)("wwiseID is not set"));
							bakedData2 = null;
							goto end_IL_0030;
						case 6:
							((ETTask)(eTTask)).GetResult();
							num2 = ((wwiseID == null) ? 2 : 7);
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<BakedData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_016c;
						case 1:
							{
								if (!LipsyncAssetPath.HasBakedAsset((string)(wwiseID)))
								{
									num2 = 8;
									break;
								}
								BakedData bakedData = null;
								try
								{
									bakedData = 0 switch
									{
										_ => DialogueUtil.GetPreloadedAsset<BakedData>((string)(text)), 
									};
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
									{
										Exception ex2 = ex;
										Log.Warning((string)(ZString.Format((string)("Lipsync baked data load failed: {0}, Error: {1}"), (string)(text), (string)(ex2.Message))));
										bakedData2 = null;
										break;
									}
									}
									goto end_IL_0030;
								}
								bakedData2 = 0 switch
								{
									_ => bakedData, 
								};
								goto end_IL_0030;
							}
							IL_016c:
							num2 = 6;
							break;
						}
						continue;
						end_IL_0030:
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<BakedData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<BakedData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((BakedData)(bakedData2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<BakedData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SayAction <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SayAction sayAction = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 21 : 12);
					DialogueText dialogueText = default;
					Cutscene cutscene = default;
					ETTask eTTask = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 14:
							if (!((SayAction)(sayAction)).IsTopSubtitle && dialogueText != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_04bb;
						case 5:
							if ((UnityEngine.Object)(sayAction._reactiveStoryAnimMaster) == (UnityEngine.Object)(null))
							{
								num2 = 23;
								continue;
							}
							goto IL_0358;
						case 6:
							num3 = (((sayAction._pausePointRegistered ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_04eb;
						case 17:
							if (!((SayAction)(sayAction)).CheckDialogueLegality())
							{
								break;
							}
							num2 = 2;
							continue;
						case 9:
							sayAction._registeredPausePointTime = ((Slate.ActionClip)(sayAction)).endTime;
							((Cutscene)(cutscene)).AddPausePoint((sayAction._registeredPausePointTime), (Func<bool>)(new Func<bool>(sayAction.OnReachPausePoint)));
							sayAction._pausePointRegistered = (byte)(1) != 0;
							goto IL_042b;
						case 18:
							sayAction._reactiveStoryAnimMaster = ((GameObject)(sayAction.performer)).GetComponent<CharacterPerformMaster>();
							goto IL_0358;
						case 23:
							if ((UnityEngine.Object)(sayAction.performer) != (UnityEngine.Object)(null))
							{
								num2 = 18;
								continue;
							}
							goto IL_0358;
						case 11:
							Log.LogInfo((string)("SayAction: OnEnter ID:{0}"), (((BaseDialogueActorActionClip<DataSayAction>)(sayAction)).GetCfg().ID));
							if (((BaseDialogueActorActionClip<DataSayAction>)(sayAction)).GetCfg().ID == 0)
							{
								break;
							}
							num2 = 4;
							continue;
						case 4:
							dialogueText = ((SayAction)(sayAction)).GetDialogueCfg();
							if (((SayAction)(sayAction)).IsTopSubtitle && dialogueText != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d2;
						case 7:
							cutscene = ((Slate.ActionClip)(sayAction)).root as Cutscene;
							if ((object)cutscene != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_042b;
						case 2:
							if ((UnityEngine.Object)(sayAction.performer) == (UnityEngine.Object)(null))
							{
								num2 = 15;
								continue;
							}
							goto IL_00a3;
						case 15:
							sayAction.performer = ((Slate.ActionClip)(sayAction)).GetActor();
							goto IL_00a3;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01eb;
						default:
							if (!((Slate.ActionClip)(sayAction)).HasPredisabled)
							{
								num2 = 17;
								continue;
							}
							break;
						case 22:
							if (cutscene.StoryCutsceneType != (EStoryCutsceneType)2)
							{
								num2 = 9;
								continue;
							}
							goto IL_042b;
						case 10:
							if (((DialogueText)(dialogueText)).UI != (UIType)7)
							{
								num2 = 19;
								continue;
							}
							goto IL_04bb;
						case 13:
							DialogueUtil.AddConversationRecord((((BaseDialogueActorActionClip<DataSayAction>)(sayAction)).GetCfg().ID), (ConversationType)(0), (-1));
							((ETTask)(((SayAction)(sayAction)).OpenDialoguePanelAsync())).Coroutine();
							eTTask = ((ETTask)(((SayAction)(sayAction)).PlayVoiceAndLipSyncAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01eb;
						case 19:
							if (((DialogueText)(dialogueText)).UI != (UIType)(12))
							{
								num2 = 6;
								continue;
							}
							goto IL_04bb;
						case 8:
							if (num4 != 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_042b;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 20:
							Log.Error((string)(ZString.Format((string)("[字幕分层] 上方字幕仅支持 UI_AUTO，当前配置为 {0}，ID:{1}"), (UIType)((int)((DialogueText)(dialogueText)).UI), (((BaseDialogueActorActionClip<DataSayAction>)(sayAction)).GetCfg().ID))));
							goto IL_00d2;
						case 3:
							num3 = 0;
							goto IL_04eb;
						case 0:
							if (((DialogueText)(dialogueText)).UI != (UIType)7)
							{
								num2 = 20;
								continue;
							}
							goto IL_00d2;
						case 16:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_04bb:
							num2 = 3;
							continue;
							IL_0358:
							num2 = 11;
							continue;
							IL_042b:
							num2 = 13;
							continue;
							IL_01eb:
							num2 = 16;
							continue;
							IL_00a3:
							num2 = 5;
							continue;
							IL_04eb:
							num4 = num3;
							num2 = 8;
							continue;
							IL_00d2:
							num2 = 14;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenDialoguePanelAsync>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SayAction <>4__this;

			private DialogueText <cfg>5__2;

			private string <panelName>5__3;

			private Evt_CloseDialoguePanel <closePanelEvent>5__4;

			private int <speakerSlotId>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SayAction sayAction = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 60, 
						1 => 38, 
						3 => 20, 
						4 => 18, 
						2 => 26, 
						_ => 69, 
					};
					EventDispatcherComponent eventDispatcherComponent = default;
					ETTask eTTask2 = default;
					string openPanelName = default;
					ETTask<bool> eTTask4 = default;
					ref <OpenDialoguePanelAsync>d__50 reference6 = default;
					ref Evt_CloseDialoguePanel reference5 = default;
					int value = default;
					Evt_CloseDialoguePanel evt_CloseDialoguePanel = default;
					IDirectable directable = default;
					int num5 = default;
					int num9 = default;
					List<DynamicChoiceOptionData> list = default;
					int num3 = default;
					ref Evt_CloseDialoguePanel reference4 = default;
					ref <OpenDialoguePanelAsync>d__50 reference2 = default;
					DialogueActorGroup dialogueActorGroup = default;
					object obj2 = default;
					while (true)
					{
						ref <OpenDialoguePanelAsync>d__50 reference;
						ref Evt_CloseDialoguePanel reference3;
						int num6;
						int num7;
						int num4;
						object obj;
						switch (num2)
						{
						case 23:
							if (((Slate.ActionClip)(sayAction)).HasPredisabled)
							{
								goto end_IL_0037;
							}
							num2 = 17;
							continue;
						case 36:
						{
							EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
							if (eventDispatcherComponent2 == null)
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 48;
							}
							else
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 30;
							}
							continue;
						}
						case 25:
							num = (<>1__state = 4);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 30:
							((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((<closePanelEvent>5__4));
							goto end_IL_0037;
						case 57:
							if (((SayAction)(sayAction)).SelectedIDs.Count <= 0)
							{
								goto IL_022e;
							}
							goto IL_0baa;
						case 61:
							((ETTask)(eTTask2)).GetResult();
							goto IL_063d;
						case 48:
							goto end_IL_0037;
						case 14:
							if (!sayAction._panelClosed)
							{
								num2 = 58;
								continue;
							}
							goto IL_0890;
						case 46:
							openPanelName = "InBattleDialoguePanel";
							goto IL_0388;
						case 53:
							num = (<>1__state = 2);
							<>u__1 = eTTask4;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask4)), ref this);
							return;
						case 39:
							<cfg>5__2 = ((SayAction)(sayAction)).GetDialogueCfg();
							if (<cfg>5__2 == null)
							{
								goto end_IL_0037;
							}
							num2 = 19;
							continue;
						case 11:
						{
							ref <OpenDialoguePanelAsync>d__50 reference7 = ref reference6;
							reference5.SubtitleLayer = (EDialogueSubtitleLayer)value;
							reference7.<closePanelEvent>5__4 = evt_CloseDialoguePanel;
							IDirectable directable2 = ((Slate.ActionClip)(sayAction)).parent;
							if (directable2 == null)
							{
								directable = directable2;
								num2 = 22;
							}
							else
							{
								directable = directable2;
								num2 = 3;
							}
							continue;
						}
						case 18:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0829;
						case 20:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e9;
						case 21:
							num2 = ((num5 != 0) ? 34 : 52);
							continue;
						case 19:
							sayAction._panelClosed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (<cfg>5__2 != null)
							{
								num2 = 62;
								continue;
							}
							goto IL_0d38;
						case 40:
							openPanelName = "PreBattleExplainDialogueSmallPanel";
							goto IL_0388;
						case 12:
							openPanelName = "DialogueExplainPanel";
							goto IL_0388;
						case 13:
						{
							int num8 = num9;
							list = ((SayAction)(sayAction)).BuildDynamicChoiceOptions((DialogueText)(<cfg>5__2));
							num2 = ((num8 == 0 && list == null) ? 68 : 50);
							continue;
						}
						case 26:
							eTTask4 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_06c1;
						case 42:
							if (!(<panelName>5__3 == "DialoguePanel"))
							{
								num2 = 41;
								continue;
							}
							goto IL_0a61;
						case 35:
						{
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<DialogueText, int, bool, EDialogueSubtitleLayer> evt_ShowUIPanel3 = new Evt_ShowUIPanel<DialogueText, int, bool, EDialogueSubtitleLayer>
							{
								PanelName = sayAction._openPanelName,
								p1 = <cfg>5__2,
								p2 = <speakerSlotId>5__5,
								p3 = ((SayAction)(sayAction)).GetIsPlayAnim(),
								p4 = (EDialogueSubtitleLayer)(1)
							};
							TraceRt.ViewEnter((305158514));
							ETTask eTTask5 = ((ET.EventSystem)(eventSystem3)).PublishAsync((ET.Scene)(clientScene3), (evt_ShowUIPanel3));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask5)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 56;
								continue;
							}
							goto IL_05d0;
						}
						case 54:
							if (((SayAction)(sayAction)).ReviewBlockReasons != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0203;
						case 55:
							if (sayAction._panelClosed)
							{
								goto end_IL_0037;
							}
							num2 = 23;
							continue;
						case 0:
							openPanelName = "DialogueExplainPanel";
							goto IL_0388;
						case 59:
							openPanelName = "InBattleDialoguePanel";
							goto IL_0388;
						case 66:
							openPanelName = "InBattleDialoguePanel";
							goto IL_0388;
						case 51:
							num3 = 0;
							goto IL_0ccf;
						case 28:
							((ETTask)(eTTask2)).GetResult();
							goto IL_063d;
						case 67:
							openPanelName = "GalgameDialoguePanel";
							goto IL_0388;
						case 7:
							if (((SayAction)(sayAction)).ReviewBlockReasons.Count <= 0)
							{
								goto IL_0203;
							}
							goto IL_0baa;
						case 17:
							if (((SayAction)(sayAction)).SelectedIDs != null)
							{
								num2 = 57;
								continue;
							}
							goto IL_022e;
						case 52:
							num2 = ((!((SayAction)(sayAction)).IsTopSubtitle) ? 27 : 35);
							continue;
						case 31:
							if (((Slate.ActionClip)(sayAction)).HasPredisabled)
							{
								goto end_IL_0037;
							}
							num2 = 15;
							continue;
						case 16:
							openPanelName = "GalgameDialoguePanel";
							goto IL_0388;
						case 24:
							<panelName>5__3 = sayAction._openPanelName;
							evt_CloseDialoguePanel = new Evt_CloseDialoguePanel
							{
								DialogueID = ((BaseDialogueActorActionClip<DataSayAction>)(sayAction)).GetCfg().ID,
								UIType = ((DialogueText)(<cfg>5__2)).UI
							};
							if (!((SayAction)(sayAction)).IsTopSubtitle)
							{
								reference4 = ref evt_CloseDialoguePanel;
								reference2 = ref this;
								num2 = 8;
							}
							else
							{
								reference4 = ref evt_CloseDialoguePanel;
								reference2 = ref this;
								num2 = 4;
							}
							continue;
						case 44:
							openPanelName = "PreBattleSystemDialoguePanel";
							goto IL_0388;
						case 64:
							dialogueActorGroup = obj2 as DialogueActorGroup;
							num2 = (((object)dialogueActorGroup != null) ? 1 : 51);
							continue;
						case 27:
							eTTask4 = ((ETTask<bool>)(DialoguePanelTransition.BeginShow((string)(<panelName>5__3)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask4)).IsCompleted)
							{
								num2 = 53;
								continue;
							}
							goto IL_06c1;
						case 8:
							reference = ref reference2;
							reference3 = ref reference4;
							num6 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0e10;
						case 49:
							if (!((ETTask<bool>)(eTTask4)).GetResult())
							{
								goto end_IL_0037;
							}
							num2 = 55;
							continue;
						case 60:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0394;
						case 15:
							num2 = ((sayAction._openPanelName == "InBattleDialoguePanel") ? 63 : 32);
							continue;
						case 2:
							openPanelName = "PreBattleCharacterDialoguePanel";
							goto IL_0388;
						case 6:
							sayAction._openPanelName = "DialoguePanel";
							goto IL_0d38;
						case 70:
							num7 = 1;
							break;
						case 34:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_InBattleDialogRefresh
							{
								p1 = <cfg>5__2,
								p2 = <speakerSlotId>5__5
							}));
							goto IL_063d;
						case 33:
							num7 = (((SayAction)(sayAction)).ReviewTimeoutBlocked ? 1 : 0);
							break;
						case 5:
							((ETTask)(eTTask2)).GetResult();
							goto IL_063d;
						case 37:
							<speakerSlotId>5__5 = num3;
							eTTask2 = ((ETTask)(DialogueUtil.CloseOtherDialogue((string)(<panelName>5__3)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 65;
								continue;
							}
							goto IL_0394;
						case 29:
							openPanelName = "VoiceDialoguePanel";
							goto IL_0388;
						case 41:
							if (<panelName>5__3 == "GalgameDialoguePanel")
							{
								goto IL_0a61;
							}
							goto end_IL_0037;
						case 4:
							reference = ref reference2;
							reference3 = ref reference4;
							num6 = 1;
							goto IL_0e10;
						case 63:
							num4 = ((((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel((string)(sayAction._openPanelName)) != null) ? 1 : 0);
							goto IL_0e4c;
						case 32:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0e4c;
						case 45:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 56:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 50:
						{
							DialogueChoiceOpenArgs p = new DialogueChoiceOpenArgs
							{
								SelectIds = ((SayAction)(sayAction)).SelectedIDs,
								ReviewBlockReasons = ((SayAction)(sayAction)).ReviewBlockReasons,
								ReviewTimeoutBlocked = ((SayAction)(sayAction)).ReviewTimeoutBlocked,
								DynamicOptions = list
							};
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<DialogueText, int, bool, DialogueChoiceOpenArgs, bool> evt_ShowUIPanel2 = new Evt_ShowUIPanel<DialogueText, int, bool, DialogueChoiceOpenArgs, bool>
							{
								PanelName = sayAction._openPanelName,
								p1 = <cfg>5__2,
								p2 = <speakerSlotId>5__5,
								p3 = ((SayAction)(sayAction)).GetIsPlayAnim(),
								p4 = p,
								p5 = ((SayAction)(sayAction)).HideSelectedBtn
							};
							TraceRt.ViewEnter((533031948));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((ET.Scene)(clientScene2), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 45;
								continue;
							}
							goto IL_02e9;
						}
						case 62:
							if (((BaseDialogueActorActionClip<DataSayAction>)(sayAction)).GetCfg().ID != 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_0d38;
						case 3:
							obj = ((Slate.IDirectable)(directable)).parent;
							goto IL_0e3e;
						case 47:
							sayAction._openPanelName = openPanelName;
							goto IL_0d38;
						case 65:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 1:
							num3 = dialogueActorGroup.SlotID;
							goto IL_0ccf;
						case 38:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05d0;
						case 22:
							obj = null;
							goto IL_0e3e;
						case 9:
						{
							UIType uIType = ((DialogueText)(<cfg>5__2)).UI;
							switch (uIType - 3)
							{
							case UIType.UI_CHOICE:
								num2 = 59;
								continue;
							case UIType.UI_AUTO:
								num2 = 44;
								continue;
							case UIType.UI_EXPLAN_BEFORE_BATTLE_L:
								num2 = 2;
								continue;
							case UIType.UI_VOIVE:
								num2 = 67;
								continue;
							case UIType.UI_BATTLE_EXPLAIN:
								num2 = 40;
								continue;
							case UIType.UI_EXPLAN_BEFORE_BATTLE_S:
								num2 = 29;
								continue;
							case UIType.UI_BATTLE_WAITING:
								num2 = 12;
								continue;
							case UIType.UI_SC:
								num2 = 16;
								continue;
							case UIType.UI_DEFAULT:
								num2 = 46;
								continue;
							case UIType.UI_BLACK:
								num2 = 66;
								continue;
							case UIType.UI_BATTLE_DEFAULT:
								num2 = 0;
								continue;
							}
							openPanelName = "DialoguePanel";
							goto IL_0388;
						}
						default:
							if (ET.Singleton<ET.EventSystem>.Instance == null)
							{
								goto end_IL_0037;
							}
							num2 = 39;
							continue;
						case 10:
							num2 = (((SayAction)(sayAction)).IsTopSubtitle ? 6 : 9);
							continue;
						case 43:
							((ETTask)(eTTask2)).GetResult();
							if (!sayAction._panelClosed)
							{
								num2 = 31;
								continue;
							}
							goto end_IL_0037;
						case 58:
							if (((Slate.ActionClip)(sayAction)).HasPredisabled)
							{
								goto IL_0890;
							}
							goto end_IL_0037;
						case 68:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								ET.Scene clientScene = YIUIComponent.ClientScene;
								Evt_ShowUIPanel<DialogueText, int, bool> evt_ShowUIPanel = new Evt_ShowUIPanel<DialogueText, int, bool>
								{
									PanelName = sayAction._openPanelName,
									p1 = <cfg>5__2,
									p2 = <speakerSlotId>5__5,
									p3 = ((SayAction)(sayAction)).GetIsPlayAnim()
								};
								TraceRt.ViewEnter((529849584));
								ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_ShowUIPanel));
								TraceRt.ViewExit();
								eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 25;
									continue;
								}
								goto IL_0829;
							}
							IL_063d:
							num2 = 14;
							continue;
							IL_0890:
							num2 = 42;
							continue;
							IL_0e3e:
							obj2 = obj;
							num2 = 64;
							continue;
							IL_0d38:
							num2 = 24;
							continue;
							IL_0e4c:
							num5 = num4;
							num2 = 21;
							continue;
							IL_022e:
							num2 = 54;
							continue;
							IL_0baa:
							num2 = 70;
							continue;
							IL_0394:
							num2 = 43;
							continue;
							IL_0e10:
							value = num6;
							reference5 = ref reference3;
							reference6 = ref reference;
							num2 = 11;
							continue;
							IL_02e9:
							num2 = 61;
							continue;
							IL_0829:
							num2 = 28;
							continue;
							IL_0ccf:
							num2 = 37;
							continue;
							IL_0388:
							num2 = 47;
							continue;
							IL_0203:
							num2 = 33;
							continue;
							IL_05d0:
							num2 = 5;
							continue;
							IL_0a61:
							num2 = 36;
							continue;
							IL_06c1:
							num2 = 49;
							continue;
						}
						num9 = num7;
						num2 = 13;
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<cfg>5__2 = null;
					<panelName>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<cfg>5__2 = null;
				<panelName>5__3 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayLipsyncAnim>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<bool> <>t__builder;

			public uLipSyncBakedDataPlayer bakedDataPlayer;

			public SayAction <>4__this;

			public string wwiseID;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SayAction sayAction = <>4__this;
				bool result;
				try
				{
					int num2 = ((num == 0) ? 7 : 1);
					ETTask<BakedData> awaiter = default;
					BakedData bakedData = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							awaiter = (ETTask<BakedData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e4;
						case 8:
							num2 = (sayAction._lipsyncAbandoned ? 4 : 0);
							continue;
						case 5:
							Log.Warning((string)("PlayLipsyncAnim: bakedDataPlayer is null"));
							result = (byte)(0) != 0;
							break;
						case 4:
							result = (byte)(0) != 0;
							break;
						default:
							num2 = ((!(UnityEngine.Object)(bakedDataPlayer) == (UnityEngine.Object)(null)) ? 6 : 5);
							continue;
						case 3:
							bakedData = ((ETTask<BakedData>)(awaiter)).GetResult();
							num2 = ((UnityEngine.Object)(bakedData) == (UnityEngine.Object)(null) ? 9 : 8);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 6:
							awaiter = ((ETTask<BakedData>)(((SayAction)(sayAction)).GetLipsyncBakedData((string)(wwiseID)))).GetAwaiter();
							if (!((ETTask<BakedData>)(awaiter)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01e4;
						case 9:
							result = (byte)(0) != 0;
							break;
						case 0:
							{
								((uLipSyncBakedDataPlayer)(bakedDataPlayer)).Play((BakedData)(bakedData));
								result = (byte)(1) != 0;
								break;
							}
							IL_01e4:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayVoiceAndLipSyncAsync>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SayAction <>4__this;

			private DialogueText <dialogueText>5__2;

			private object <>u__1;

			private TaskAwaiter<bool> <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SayAction sayAction = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 17 : 20);
					CVoice cVoice = default;
					SayAction sayAction3 = default;
					ETTask eTTask = default;
					TaskAwaiter<bool> taskAwaiter = default;
					SayAction sayAction4 = default;
					object sndInstanceEvtName = default;
					int index = default;
					bool flag = default;
					while (true)
					{
						SayAction sayAction2;
						object obj;
						switch (num2)
						{
						case 25:
							if ((UnityEngine.Object)(sayAction._lipSyncManager) == (UnityEngine.Object)(null))
							{
								num2 = 19;
								continue;
							}
							goto IL_0269;
						case 23:
							if (((SayAction)(sayAction)).GetIsPlayAnim())
							{
								num2 = 18;
								continue;
							}
							goto IL_05fc;
						case 27:
							if (((SayAction)(sayAction)).SelectedIDs != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_02cd;
						case 18:
							if (ET.Singleton<TimerComponent>.Instance != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_05fc;
						case 7:
							((SayAction)(sayAction)).DisposeSndInstance();
							cVoice = ((TbVoiceCh)(((Tables)(CfgManager.tables)).TbVoiceCh)).GetOrDefault((string)(((DialogueText)(<dialogueText>5__2)).WwiseID));
							if (cVoice == null)
							{
								sayAction3 = sayAction;
								num2 = 26;
							}
							else
							{
								sayAction3 = sayAction;
								num2 = 15;
							}
							continue;
						case 13:
							if (((SayAction)(sayAction)).SelectedIDs.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								goto end_IL_0037;
							}
							goto IL_02cd;
						case 10:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((((DataSayAction)(((BaseDialogueActorActionClip<DataSayAction>)(sayAction)).GetCfg())).GetDelayTime()), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0500;
						case 21:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<bool>*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 9:
							num2 = ((!(UnityEngine.Object)(sayAction._lipSyncManager) == (UnityEngine.Object)(null)) ? 2 : 1);
							continue;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 22 : 8);
							continue;
						case 8:
							sayAction._lipsyncAbandoned = (byte)(0) != 0;
							<dialogueText>5__2 = ((SayAction)(sayAction)).GetDialogueCfg();
							if (<dialogueText>5__2 == null)
							{
								goto end_IL_0037;
							}
							num2 = 11;
							continue;
						case 3:
							sayAction4._sndInstanceEvtName = (string)sndInstanceEvtName;
							sayAction._sndInstanceId = ((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoice((string)(((DialogueText)(<dialogueText>5__2)).WwiseID), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null));
							((SayAction)(sayAction)).UpdateVolume();
							if (((BaseDialogueActorActionClip<DataSayAction>)(sayAction)).GetCfg().SkipLipSync)
							{
								goto end_IL_0037;
							}
							num2 = 25;
							continue;
						case 1:
							Log.Warning((string)(ZString.Format((string)("LipSyncManager missing in '{0}' "), (string)(((Slate.ActionClip)(sayAction)).actor.ToString()))));
							goto end_IL_0037;
						case 4:
							((SayAction)(sayAction)).CloseBsUpdate((index));
							goto end_IL_0037;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0500;
						case 0:
							((uLipSyncBlendShape)(sayAction._lipSyncManager.sULipSyncBlendShape)).ClearCloseActionListener();
							((uLipSyncBlendShape)(sayAction._lipSyncManager.sULipSyncBlendShape)).OnCloseBsUpdate += (Action<int>)(new Action<int>(sayAction.CloseBsUpdate));
							Log.Info((string)("[ulipsync] OnCloseBsUpdate Event Registered, waiting for trigger..."));
							((uLipSyncBakedDataPlayer)(sayAction._lipSyncManager.sULipSyncBakedDataPlayer)).OnLipSyncFinished += (Action)(new Action(sayAction._lipSyncManager.sULipSyncBlendShape.ClearCloseActionListener));
							goto end_IL_0037;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_05fc;
						case 19:
							sayAction._lipSyncManager = ((GameObject)(((Slate.ActionClip)(sayAction)).actor)).GetComponent<LipSyncManager>();
							goto IL_0269;
						case 16:
							if ((UnityEngine.Object)(sayAction._lipSyncManager.sULipSyncBlendShape) == (UnityEngine.Object)(null) || !flag)
							{
								goto end_IL_0037;
							}
							num2 = 6;
							continue;
						case 22:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_00e6;
						case 24:
							taskAwaiter = ((SayAction)(sayAction)).PlayLipsyncAnim((uLipSyncBakedDataPlayer)(sayAction._lipSyncManager.sULipSyncBakedDataPlayer), (string)(((DialogueText)(<dialogueText>5__2)).WwiseID)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_00e6;
						case 6:
							index = sayAction._lipSyncManager.sULipSyncBlendShape.mouthCloseblendShape.index;
							Log.Info((string)(ZString.Format((string)("ulipsync: closeBlendShape is {0}"), (index))));
							num2 = ((index < 0) ? 4 : 0);
							continue;
						case 26:
							sayAction2 = sayAction3;
							obj = null;
							break;
						case 15:
							sayAction2 = sayAction3;
							obj = ((CVoice)(cVoice)).Event;
							break;
						case 2:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if ((UnityEngine.Object)(sayAction._lipSyncManager.sULipSyncBakedDataPlayer) != (UnityEngine.Object)(null))
							{
								num2 = 24;
								continue;
							}
							goto IL_00da;
						case 11:
							if (string.IsNullOrEmpty(((DialogueText)(<dialogueText>5__2)).WwiseID))
							{
								goto end_IL_0037;
							}
							num2 = 27;
							continue;
						case 12:
							flag = taskAwaiter.GetResult();
							goto IL_00da;
						case 14:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_00da:
							num2 = 16;
							continue;
							IL_02cd:
							num2 = 23;
							continue;
							IL_0500:
							num2 = 5;
							continue;
							IL_00e6:
							num2 = 12;
							continue;
							IL_0269:
							num2 = 9;
							continue;
							IL_05fc:
							num2 = 7;
							continue;
						}
						sndInstanceEvtName = obj;
						sayAction4 = sayAction2;
						num2 = 3;
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<dialogueText>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dialogueText>5__2 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private GameObject performer;

		private CharacterPerformMaster _reactiveStoryAnimMaster;

		private LipSyncManager _lipSyncManager;

		[SerializeField]
		[HideInInspector]
		private float _length = -649406715;

		private bool hasClosed;

		private string _openPanelName;

		private bool _panelClosed;

		private List<int> _selectIds;

		[Tooltip("上方字幕仅作背景音，只允许 UI_AUTO 类型；可点击提示只显示在下方字幕右侧。")]
		public EDialogueSubtitleLayer SubtitleLayer;

		public bool UseCustomAutoTime;

		public float CustomAutoTime;

		[ThreadStatic]
		public static Action<string> OnPreloadCharacterMissing;

		private ulong _sndInstanceId;

		private string _sndInstanceEvtName;

		private bool _pausePointRegistered;

		private float _registeredPausePointTime;

		private bool _lipsyncAbandoned;

		private static readonly HashSet<int> FakeServerAvailableOptionIds;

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

		public List<int> SelectedIDs
		{
			get
			{
				return _selectIds;
			}
			set
			{
				_selectIds = value;
			}
		}

		public bool HideSelectedBtn { get; set; }

		public bool IsTopSubtitle => SubtitleLayer == (EDialogueSubtitleLayer)(1);

		public Dictionary<int, EReviewChoiceBlockReason> ReviewBlockReasons { get; set; }

		public bool ReviewTimeoutBlocked { get; set; }

		public override bool isValid
		{
			get
			{
				((DataSayAction)(((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg())).OnDataInit();
				return (byte)(1) != 0;
			}
		}

		public bool HasChoice => (byte)(1) != 0;

		private void ResetCustomAutoTime()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (UseCustomAutoTime)
					{
						break;
					}
					return;
				case 1:
					CustomAutoTime = _length;
					return;
				}
				num = 1;
			}
		}

		public IPCharacterEnum GetCurCharacterEnum()
		{
			int num = 8;
			Action<string> action6 = default;
			object obj6 = default;
			object obj5 = default;
			StoryComponent storyComponent = default;
			DialogueActorGroup dialogueActorGroup = default;
			object obj18 = default;
			CCharacter cCharacter = default;
			int num3 = default;
			CharacterTeamSlot characterTeamSlot = default;
			Action<string> action5 = default;
			object obj3 = default;
			int num2 = default;
			Cutscene cutscene = default;
			Action<string> action3 = default;
			object obj = default;
			Cutscene cutscene2 = default;
			Transform transform = default;
			object format2 = default;
			object arg3 = default;
			int num6 = default;
			object obj9 = default;
			object obj8 = default;
			Action<string> action2 = default;
			Action<string> action7 = default;
			object format = default;
			object arg2 = default;
			object arg = default;
			while (true)
			{
				Action<string> action8;
				object obj12;
				object obj11;
				object obj10;
				object obj17;
				Action<string> action9;
				object obj16;
				int num5;
				object obj15;
				object obj13;
				object obj14;
				int num4;
				switch (num)
				{
				case 7:
					action8 = action6;
					obj12 = obj6;
					obj11 = obj5;
					obj10 = null;
					goto IL_04e8;
				case 20:
					num = 9;
					break;
				case 1:
					obj17 = ((UnityEngine.Component)(this)).GetComponentInParent<Cutscene>((((byte)(1))) != 0);
					goto IL_0468;
				case 18:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_0424;
				case 10:
					if (Application.isPlaying)
					{
						num = 18;
						break;
					}
					goto IL_0424;
				case 25:
					dialogueActorGroup = (DialogueActorGroup)obj18;
					if ((UnityEngine.Object)(dialogueActorGroup) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0424;
				case 22:
					return ((CCharacter)(cCharacter)).IpId;
				case 4:
					if (dialogueActorGroup.SlotID <= ((StoryComponent)(storyComponent)).PreloadCharacterSlots.Count)
					{
						num = 11;
						break;
					}
					goto IL_0424;
				case 27:
					num3 = ((CharacterTeamSlot)(characterTeamSlot)).GetCurrentCharacterID();
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num3));
					num = ((cCharacter == null) ? 2 : 22);
					break;
				case 26:
				{
					Action<string> action4 = action5;
					object obj2 = obj3;
					object obj4 = num2;
					if ((object)cutscene == null)
					{
						obj5 = obj4;
						obj6 = obj2;
						action6 = action4;
						num = 7;
					}
					else
					{
						obj5 = obj4;
						obj6 = obj2;
						action6 = action4;
						num = 14;
					}
					break;
				}
				case 0:
					action9 = action3;
					obj16 = obj;
					num5 = cutscene.OwnerStoryId;
					goto IL_04b2;
				case 2:
					obj17 = ((Slate.ActionClip)(this)).root as Cutscene;
					if (obj17 == null)
					{
						cutscene2 = (Cutscene)obj17;
						num = 1;
						break;
					}
					goto IL_0468;
				default:
				{
					Transform transform2 = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
					if ((object)transform2 == null)
					{
						transform = transform2;
						num = 24;
					}
					else
					{
						transform = transform2;
						num = 6;
					}
					break;
				}
				case 14:
					action8 = action6;
					obj12 = obj6;
					obj11 = obj5;
					obj10 = ((UnityEngine.Object)(cutscene)).name;
					goto IL_04e8;
				case 6:
					obj15 = ((UnityEngine.Component)(transform)).GetComponent<DialogueActorGroup>();
					goto IL_044c;
				case 16:
					Log.Error((string)(string.Format((string)format2, arg3, num6)));
					return (IPCharacterEnum)(0);
				case 11:
					if (dialogueActorGroup.SlotID > 0)
					{
						num = 3;
						break;
					}
					goto IL_0424;
				case 15:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((dialogueActorGroup.CharacterID));
					num = ((cCharacter != null) ? 5 : 10);
					break;
				case 21:
					obj13 = obj9;
					obj14 = obj8;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_051c;
				case 5:
					return ((CCharacter)(cCharacter)).IpId;
				case 13:
				{
					cutscene = cutscene2;
					Action<string> onPreloadCharacterMissing = OnPreloadCharacterMissing;
					if (onPreloadCharacterMissing == null)
					{
						action2 = onPreloadCharacterMissing;
						num = 20;
					}
					else
					{
						action2 = onPreloadCharacterMissing;
						num = 19;
					}
					break;
				}
				case 3:
					characterTeamSlot = ((StoryComponent)(storyComponent)).PreloadCharacterSlots[ExprUtility.Subtract((dialogueActorGroup.SlotID), (1))];
					if (characterTeamSlot != null)
					{
						num = 27;
						break;
					}
					goto IL_0424;
				case 23:
					action7(string.Format((string)format, arg2, arg, ((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID) + $"ActorGroup={((CutsceneGroup)(dialogueActorGroup)).name}, ActorSlotID={dialogueActorGroup.SlotID}, " + $"GroupCharacterID={dialogueActorGroup.CharacterID}, SlotCharacterID={num3}");
					goto case 20;
				case 12:
					action9 = action3;
					obj16 = obj;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04b2;
				case 24:
					obj15 = null;
					goto IL_044c;
				case 28:
					obj13 = obj9;
					obj14 = obj8;
					num4 = cutscene.OwnerStoryId;
					goto IL_051c;
				case 9:
				{
					object obj7 = num3;
					if ((object)cutscene == null)
					{
						obj8 = obj7;
						obj9 = "Character is null, id: {0}, StoryID: {1}";
						num = 21;
					}
					else
					{
						obj8 = obj7;
						obj9 = "Character is null, id: {0}, StoryID: {1}";
						num = 28;
					}
					break;
				}
				case 19:
				{
					Action<string> action = action2;
					if ((object)cutscene == null)
					{
						obj = "OwnerStoryId={0}, Cutscene={1}, DialogueID={2}, ";
						action3 = action;
						num = 12;
					}
					else
					{
						obj = "OwnerStoryId={0}, Cutscene={1}, DialogueID={2}, ";
						action3 = action;
						num = 0;
					}
					break;
				}
				case 17:
					{
						return (IPCharacterEnum)(0);
					}
					IL_04e8:
					arg = obj10;
					arg2 = obj11;
					format = obj12;
					action7 = action8;
					num = 23;
					break;
					IL_0424:
					num = 17;
					break;
					IL_051c:
					num6 = num4;
					arg3 = obj14;
					format2 = obj13;
					num = 16;
					break;
					IL_0468:
					cutscene2 = (Cutscene)obj17;
					num = 13;
					break;
					IL_044c:
					obj18 = obj15;
					num = 25;
					break;
					IL_04b2:
					num2 = num5;
					obj3 = obj16;
					action5 = action9;
					num = 26;
					break;
				}
			}
		}

		public DialogueText GetDialogueCfg()
		{
			int num = 1;
			DialogueText dialogueText;
			while (true)
			{
				switch (num)
				{
				default:
					dialogueText = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID), (IPCharacterEnum)((int)((SayAction)(this)).GetCurCharacterEnum()));
					if (dialogueText == null)
					{
						goto IL_0055;
					}
					break;
				case 0:
					dialogueText = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID), (IPCharacterEnum)(0));
					break;
				}
				break;
				IL_0055:
				num = 0;
			}
			return dialogueText;
		}

		public bool GetIsPlayAnim()
		{
			return ((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().PlayAnim;
		}

		protected override void OnUpdate(float time)
		{
			int num = 11;
			Cutscene cutscene = default;
			bool flag = default;
			DialogueText dialogueText = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					if (((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID == 0)
					{
						return;
					}
					num = 1;
					continue;
				case 7:
					if ((((!(((Cutscene)(cutscene)).currentTime - ((Slate.ActionClip)(this)).startTime >= CustomAutoTime)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) & flag)
					{
						num = 5;
						continue;
					}
					return;
				case 9:
					if (((SayAction)(this)).IsTopSubtitle)
					{
						return;
					}
					num = 4;
					continue;
				case 6:
					num3 = ((((((DialogueText)(dialogueText)).UI == (UIType)16) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01fb;
				case 5:
					((SayAction)(this)).AutoTriggerClick();
					return;
				case 3:
					if (((DialogueText)(dialogueText)).UI != (UIType)(1))
					{
						num = 6;
						continue;
					}
					goto IL_00ff;
				case 4:
					dialogueText = ((SayAction)(this)).GetDialogueCfg();
					if (dialogueText != null)
					{
						num = 3;
						continue;
					}
					goto IL_00ff;
				case 10:
					num3 = 0;
					goto IL_01fb;
				case 8:
					if (UseCustomAutoTime)
					{
						num = 7;
						continue;
					}
					return;
				case 2:
					flag = (byte)num2 != 0;
					if (DialogueUtil.IsAutoPlay)
					{
						num = 8;
						continue;
					}
					return;
				case 1:
					{
						if (((Slate.IDirector)(((Slate.ActionClip)(this)).root)).isPaused)
						{
							return;
						}
						num = 9;
						continue;
					}
					IL_01fb:
					num2 = num3;
					num = 2;
					continue;
					IL_00ff:
					num = 10;
					continue;
				}
				((Slate.ActionClip)(this)).OnUpdate((time));
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
			}
		}

		public override void OnPause()
		{
			((SayAction)(this)).TryTimeoutMovieCutscene();
		}

		[AsyncStateMachine(typeof(<GetLipsyncBakedData>d__45))]
		private unsafe ETTask<BakedData> GetLipsyncBakedData(string wwiseID)
		{
			<GetLipsyncBakedData>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<BakedData>.Create();
			obj.wwiseID = wwiseID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<BakedData>*)((nint)(&obj.<>t__builder)))->Start(ref *(SayAction.<GetLipsyncBakedData>d__45*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<BakedData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayLipsyncAnim>d__46))]
		private Task<bool> PlayLipsyncAnim(uLipSyncBakedDataPlayer bakedDataPlayer, string wwiseID)
		{
			<PlayLipsyncAnim>d__46 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.bakedDataPlayer = bakedDataPlayer;
			stateMachine.wwiseID = wwiseID;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void CloseBsUpdate(int index)
		{
						goto __obf_state_463_default;
			__obf_state_463_default:
				if (index < 0)
				{
					goto __obf_state_463_1;
				}
				return;
			__obf_state_463_0:
				((CharacterPerformMaster)(_reactiveStoryAnimMaster)).TransMouthToBlank();
				((uLipSyncBakedDataPlayer)(_lipSyncManager.sULipSyncBakedDataPlayer)).OnLipSyncFinished += (Action)(new Action(OnRestoreMouthAnim));
				Log.Info((string)("[ulipsync] null CloseBsUpdate, _reactiveStoryAnimMaster.TransMouthToBlank called"));
				return;
			__obf_state_463_1:
				if ((UnityEngine.Object)(_reactiveStoryAnimMaster) != (UnityEngine.Object)(null))
				{
					goto __obf_state_463_0;
				}
				return;


		}

		public void OnRestoreMouthAnim()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_reactiveStoryAnimMaster) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((CharacterPerformMaster)(_reactiveStoryAnimMaster)).RestoreMouthAnimState();
					Log.Info((string)("[ulipsync] _reactiveStoryAnimMaster.RestoreMouthAnimState called"));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__49))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SayAction.<OnEnterAsync>d__49*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenDialoguePanelAsync>d__50))]
		private unsafe ETTask OpenDialoguePanelAsync()
		{
			<OpenDialoguePanelAsync>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SayAction.<OpenDialoguePanelAsync>d__50*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private List<DynamicChoiceOptionData> BuildDynamicChoiceOptions(DialogueText cfg)
		{
			if (cfg == null)
			{
				return null;
			}
			int num = 2;
			List<int> list2 = default;
			Cutscene cutscene = default;
			CDialogueChoice current = default;
			RandomOptionData randomOptionData = default;
			DynamicChoiceOptionData dynamicChoiceOptionData = default;
			SingleOptionData current2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					list2 = ((Cutscene)(cutscene)).StoryAllowDynamicOptionIds;
					if (list2 != null)
					{
						num = 0;
						break;
					}
					goto IL_0073;
				default:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 1;
					break;
				case 0:
					if (list2.Count != 0)
					{
						num = 3;
						break;
					}
					goto IL_0073;
				case 3:
					{
						CDialogueChoice cDialogueChoice = null;
						List<CDialogueChoice>.Enumerator enumerator = ((DialogueText)(cfg)).Choices.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00cc:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										cDialogueChoice = current;
										goto end_IL_00ad;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00ad;
									}
									current = enumerator.Current;
									if (((CDialogueChoice)(current)).ChoiceType == 3)
									{
										num = 2;
										continue;
									}
									goto IL_00cc;
									continue;
									end_IL_00ad:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						if (cDialogueChoice == null)
						{
							return null;
						}
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (((RandomOptionData)(randomOptionData)).OptionList == null)
								{
									goto IL_015b;
								}
								num = 0;
								break;
							default:
							{
								int.TryParse(((CDialogueChoice)(cDialogueChoice)).ChoiceParam, out var result);
								randomOptionData = ((TbOptionRandomPool)(((Tables)(CfgManager.tables)).TbOptionRandomPool)).GetOrDefault((result));
								if (randomOptionData != null)
								{
									num = 1;
									break;
								}
								goto IL_015b;
							}
							case 0:
								{
									List<DynamicChoiceOptionData> list = new List<DynamicChoiceOptionData>();
									List<SingleOptionData>.Enumerator enumerator2 = ((RandomOptionData)(randomOptionData)).OptionList.GetEnumerator();
									try
									{
										while (true)
										{
											num = 4;
											while (true)
											{
												switch (num)
												{
												case 3:
													list.Add(dynamicChoiceOptionData);
													break;
												case 4:
													if (enumerator2.MoveNext())
													{
														num = 0;
														continue;
													}
													return list;
												case 2:
													list.Insert(0, dynamicChoiceOptionData);
													break;
												case 1:
													dynamicChoiceOptionData = new DynamicChoiceOptionData
													{
														OptionID = ((SingleOptionData)(current2)).OptionID,
														Content = ((SingleOptionData)(current2)).Content,
														Icon = ((SingleOptionData)(current2)).Icon,
														SpecialStyle = ((SingleOptionData)(current2)).IsAlwaysTrigger
													};
													num = ((!dynamicChoiceOptionData.SpecialStyle) ? 3 : 2);
													continue;
												default:
													current2 = enumerator2.Current;
													if (list2.Contains(((SingleOptionData)(current2)).OptionID))
													{
														num = 1;
														continue;
													}
													break;
												}
												break;
											}
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								IL_015b:
								return null;
							}
						}
					}
					IL_0073:
					return null;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayVoiceAndLipSyncAsync>d__53))]
		private unsafe ETTask PlayVoiceAndLipSyncAsync()
		{
			<PlayVoiceAndLipSyncAsync>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SayAction.<PlayVoiceAndLipSyncAsync>d__53*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnExit()
		{
						goto __obf_state_464_default;
			__obf_state_464_default:
				if (((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID != 0)
				{
					goto __obf_state_464_1;
				}
				return;
			__obf_state_464_1:
				if (((SayAction)(this)).GetDialogueCfg() != null)
				{
					goto __obf_state_464_2;
				}
				return;
			__obf_state_464_2:
				Log.LogInfo((string)("SayAction: OnExit ID:{0}"), (((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID));
				((SayAction)(this)).TryTimeoutMovieCutscene();
				((SayAction)(this)).UnInit();
				hasClosed = (byte)(1) != 0;
				((Slate.ActionClip)(this)).OnExit();
				return;


		}

		private void TryTimeoutMovieCutscene()
		{
			int num = 3;
			DialogueText dialogueText = default;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((DialogueText)(dialogueText)).UI != (UIType)(1))
					{
						num = 8;
						break;
					}
					goto IL_012b;
				case 1:
					((SayAction)(this)).ClosePanel();
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((Evt_DialogueTimeout)(new Evt_DialogueTimeout()));
					return;
				case 9:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)cutscene != null)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((Evt_DialogueTimeoutBlocked)(new Evt_DialogueTimeoutBlocked()));
					return;
				case 8:
					if (((DialogueText)(dialogueText)).UI == (UIType)16)
					{
						goto IL_012b;
					}
					return;
				case 7:
					num = ((!((SayAction)(this)).ReviewTimeoutBlocked) ? 1 : 6);
					break;
				case 2:
					if (cutscene.StoryCutsceneType == (EStoryCutsceneType)2)
					{
						num = 4;
						break;
					}
					return;
				case 5:
					if (((SayAction)(this)).IsTopSubtitle)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					dialogueText = ((SayAction)(this)).GetDialogueCfg();
					if (dialogueText != null)
					{
						num = 9;
						break;
					}
					return;
				default:
					{
						if (!((Slate.ActionClip)(this)).HasPredisabled)
						{
							num = 5;
							break;
						}
						return;
					}
					IL_012b:
					num = 7;
					break;
				}
			}
		}

		void IKeepLastFrameHandler.OnKeepLastFrame()
		{
			((SayAction)(this)).StopVoiceAndLipSync();
		}

		private void StopVoiceAndLipSync()
		{
			((SayAction)(this)).DisposeSndInstance();
			_lipsyncAbandoned = (byte)(1) != 0;
		}

		protected override void OnRootPreDisabled()
		{
			((SayAction)(this)).StopVoiceAndLipSync();
			DialoguePanelTransition.Reset();
			((SayAction)(this)).ClosePanel();
		}

		protected override void OnRootEnabled()
		{
			((SayAction)(this)).RegisterEvents();
		}

		protected override void OnRootDestroyed()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (hasClosed)
					{
						return;
					}
					break;
				case 1:
					((SayAction)(this)).UnInit();
					return;
				}
				num = 1;
			}
		}

		private void RegisterEvents()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent4 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 4;
					}
					break;
				}
				case 2:
					return;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent3 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 0;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 5;
					}
					break;
				}
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_OpenLogPanel>)(new Action<Evt_OpenLogPanel>(OnOpenLogPanel)), (((byte)(0))) != 0);
					goto case 0;
				case 0:
					num = 3;
					break;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_StoryAutoStateChange>)(new Action<Evt_StoryAutoStateChange>(OnStoryAutoStateChange)), (((byte)(0))) != 0);
					return;
				}
			}
		}

		private void UnregisterEvents()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent4 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 3;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 1;
					}
					break;
				}
				case 5:
					num = 2;
					break;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent3 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 5;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 4;
					}
					break;
				}
				case 3:
					return;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_OpenLogPanel>)(new Action<Evt_OpenLogPanel>(OnOpenLogPanel)));
					goto case 5;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_StoryAutoStateChange>)(new Action<Evt_StoryAutoStateChange>(OnStoryAutoStateChange)));
					return;
				}
			}
		}

		private void UnInit()
		{
			int num = 2;
			CharacterPerformMaster characterPerformMaster = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CharacterPerformMaster)(characterPerformMaster)).RestoreMouthAnimState();
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 1:
					_lipsyncAbandoned = (byte)(1) != 0;
					((SayAction)(this)).UnregisterEvents();
					return;
				}
				((SayAction)(this)).UnregisterPausePoint();
				((SayAction)(this)).ClosePanel();
				((SayAction)(this)).DisposeSndInstance();
				CharacterPerformMaster reactiveStoryAnimMaster = _reactiveStoryAnimMaster;
				if ((object)reactiveStoryAnimMaster == null)
				{
					characterPerformMaster = reactiveStoryAnimMaster;
					num = 3;
				}
				else
				{
					characterPerformMaster = reactiveStoryAnimMaster;
					num = 0;
				}
			}
		}

		private void UnregisterPausePoint()
		{
			Cutscene cutscene = default;
						goto __obf_state_465_default;
			__obf_state_465_default:
				if (!_pausePointRegistered)
				{
					return;
				}
				goto __obf_state_465_0;
			__obf_state_465_0:
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if ((object)cutscene != null)
				{
					goto __obf_state_465_2;
				}
				goto IL_0030;
			__obf_state_465_2:
				((Cutscene)(cutscene)).RemovePausePoint((_registeredPausePointTime));
				goto IL_0030;
			__obf_state_465_1:
				{
					_pausePointRegistered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_0030:
				goto __obf_state_465_1;


		}

		private bool OnReachPausePoint()
		{
			int num = 6;
			DialogueText dialogueText = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					num3 = ((((((DialogueText)(dialogueText)).UI == (UIType)16) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00fb;
				default:
					dialogueText = ((SayAction)(this)).GetDialogueCfg();
					if (dialogueText != null)
					{
						num = 2;
						break;
					}
					goto IL_00b0;
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fb;
				case 3:
					((SayAction)(this)).AutoTriggerClick();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
				{
					bool flag = (byte)num2 != 0;
					num = ((DialogueUtil.IsAutoPlay & flag) ? 3 : 5);
					break;
				}
				case 2:
					if (((DialogueText)(dialogueText)).UI != (UIType)(1))
					{
						num = 0;
						break;
					}
					goto IL_00b0;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_00fb:
					num2 = num3;
					num = 1;
					break;
					IL_00b0:
					num = 4;
					break;
				}
			}
		}

		private void OnOpenLogPanel(Evt_OpenLogPanel obj)
		{
			((SayAction)(this)).DisposeSndInstance();
		}

		private void OnStoryAutoStateChange(Evt_StoryAutoStateChange obj)
		{
			int num = 13;
			bool flag = default;
			int num2 = default;
			DialogueText dialogueText = default;
			Cutscene cutscene = default;
			float? num4 = default;
			float num6 = default;
			float? num10 = default;
			float? num5 = default;
			while (true)
			{
				float? num7;
				int num3;
				float? num8;
				switch (num)
				{
				case 10:
					flag = (byte)num2 != 0;
					if (UseCustomAutoTime)
					{
						num = 7;
						break;
					}
					goto IL_01c3;
				case 16:
					num7 = null;
					goto IL_02b8;
				default:
					if (((Slate.ActionClip)(this)).HasEnter && DialogueUtil.IsAutoPlay)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					((SayAction)(this)).AutoTriggerClick();
					return;
				case 5:
					if (!((SayAction)(this)).IsTopSubtitle)
					{
						num = 14;
						break;
					}
					return;
				case 8:
					num3 = 0;
					goto IL_028e;
				case 14:
					dialogueText = ((SayAction)(this)).GetDialogueCfg();
					if (dialogueText != null)
					{
						num = 6;
						break;
					}
					goto IL_0088;
				case 0:
					if (((Slate.IDirector)(((Slate.ActionClip)(this)).root)).isPaused & flag)
					{
						num = 2;
						break;
					}
					return;
				case 7:
				{
					Cutscene obj2 = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)obj2 == null)
					{
						cutscene = obj2;
						num = 16;
					}
					else
					{
						cutscene = obj2;
						num = 3;
					}
					break;
				}
				case 15:
					num8 = num4.GetValueOrDefault() - num6;
					goto IL_02c6;
				case 11:
				{
					float? num9 = num10;
					float customAutoTime = CustomAutoTime;
					if (ExprUtility.And((ExprUtility.And(((((!(num9.GetValueOrDefault() >= customAutoTime)) ? 1 : 0) == 0) ? 1 : 0), (num9.HasValue ? 1 : 0))), (flag ? 1 : 0)) != 0)
					{
						num = 1;
						break;
					}
					goto IL_01c3;
				}
				case 1:
					((SayAction)(this)).AutoTriggerClick();
					return;
				case 12:
					num3 = ((((((DialogueText)(dialogueText)).UI == (UIType)16) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_028e;
				case 9:
					num8 = null;
					goto IL_02c6;
				case 3:
					num7 = ((Cutscene)(cutscene)).currentTime;
					goto IL_02b8;
				case 4:
					num4 = num5;
					num6 = ((Slate.ActionClip)(this)).startTime;
					num = ((!num4.HasValue) ? 9 : 15);
					break;
				case 6:
					{
						if (((DialogueText)(dialogueText)).UI != (UIType)(1))
						{
							num = 12;
							break;
						}
						goto IL_0088;
					}
					IL_028e:
					num2 = num3;
					num = 10;
					break;
					IL_02b8:
					num5 = num7;
					num = 4;
					break;
					IL_02c6:
					num10 = num8;
					num = 11;
					break;
					IL_01c3:
					num = 0;
					break;
					IL_0088:
					num = 8;
					break;
				}
			}
		}

		private void AutoTriggerClick()
		{
						goto __obf_state_466_default;
			__obf_state_466_default:
				if (!((SayAction)(this)).IsTopSubtitle)
				{
					goto __obf_state_466_1;
				}
				return;
			__obf_state_466_1:
				if (!((Slate.ActionClip)(this)).HasPredisabled)
				{
					goto __obf_state_466_2;
				}
				return;
			__obf_state_466_2:
				((SayAction)(this)).ClosePanel();
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_DialogueSelectComplete
				{
					Cfg = ((SayAction)(this)).GetDialogueCfg(),
					SelectIdx = -1
				}));
				return;


		}

		private void ClosePanel()
		{
			int num = 11;
			DialogueText dialogueText = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_CloseDialoguePanel reference3 = default;
			Evt_CloseDialoguePanel evt_CloseDialoguePanel = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_CloseDialoguePanel reference = default;
			int value = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_CloseDialoguePanel reference2;
				int num2;
				switch (num)
				{
				case 0:
					if (!(_openPanelName == "DialoguePanel"))
					{
						num = 7;
						break;
					}
					goto IL_004d;
				case 9:
					_openPanelName = null;
					return;
				case 6:
					if (_openPanelName == null)
					{
						return;
					}
					num = 0;
					break;
				case 10:
					dialogueText = ((SayAction)(this)).GetDialogueCfg();
					if (dialogueText == null)
					{
						return;
					}
					num = 4;
					break;
				case 7:
					if (_openPanelName == "GalgameDialoguePanel")
					{
						goto IL_004d;
					}
					num = 8;
					break;
				default:
					if (_panelClosed)
					{
						return;
					}
					num = 12;
					break;
				case 3:
					if (!((SayAction)(this)).CheckDialogueLegality())
					{
						return;
					}
					num = 6;
					break;
				case 2:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_02ae;
				case 8:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = _openPanelName
					};
					TraceRt.ViewEnter((177680888));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					goto IL_0252;
				}
				case 4:
				{
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					evt_CloseDialoguePanel = new Evt_CloseDialoguePanel
					{
						DialogueID = ((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID,
						UIType = ((DialogueText)(dialogueText)).UI
					};
					if (!((SayAction)(this)).IsTopSubtitle)
					{
						reference3 = ref evt_CloseDialoguePanel;
						eventDispatcherComponent4 = eventDispatcherComponent5;
						num = 2;
					}
					else
					{
						reference3 = ref evt_CloseDialoguePanel;
						eventDispatcherComponent4 = eventDispatcherComponent5;
						num = 14;
					}
					break;
				}
				case 1:
					if (ET.Singleton<ET.EventSystem>.Instance != null)
					{
						num = 13;
						break;
					}
					return;
				case 14:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num2 = 1;
					goto IL_02ae;
				case 13:
					if (_openPanelName != "InBattleDialoguePanel")
					{
						num = 3;
						break;
					}
					return;
				case 12:
					_panelClosed = (byte)(1) != 0;
					if (((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID > 0)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						reference.SubtitleLayer = (EDialogueSubtitleLayer)value;
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_CloseDialoguePanel));
						goto IL_0252;
					}
					IL_004d:
					num = 10;
					break;
					IL_0252:
					num = 9;
					break;
					IL_02ae:
					value = num2;
					reference = ref reference2;
					eventDispatcherComponent2 = eventDispatcherComponent3;
					num = 5;
					break;
				}
			}
		}

		private bool CheckDialogueLegality()
		{
			int num = 0;
			object obj4 = default;
			int num5 = default;
			int num6 = default;
			object obj2 = default;
			int num3 = default;
			Cutscene cutscene = default;
			while (true)
			{
				object obj;
				int num2;
				int num4;
				switch (num)
				{
				case 6:
					Log.Warning((string)(ZString.Format((string)(obj4), (num5), (num6))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID), (IPCharacterEnum)((int)((SayAction)(this)).GetCurCharacterEnum())) == null)
					{
						num = 5;
						break;
					}
					goto IL_011a;
				case 5:
					if (((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID), (IPCharacterEnum)(0)) == null)
					{
						num = 1;
						break;
					}
					goto IL_011a;
				case 2:
					obj = obj2;
					num2 = num3;
					num4 = cutscene.OwnerStoryId;
					goto IL_015d;
				case 1:
				{
					int iD = ((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID;
					Cutscene obj3 = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)obj3 == null)
					{
						cutscene = obj3;
						num3 = iD;
						obj2 = "Dialogue config err, can not match config data, ID :{0}, StoryID: {1}";
						num = 4;
					}
					else
					{
						cutscene = obj3;
						num3 = iD;
						obj2 = "Dialogue config err, can not match config data, ID :{0}, StoryID: {1}";
						num = 2;
					}
					break;
				}
				case 4:
					obj = obj2;
					num2 = num3;
					num4 = 0;
					goto IL_015d;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_015d:
					num6 = num4;
					num5 = num2;
					obj4 = obj;
					num = 6;
					break;
					IL_011a:
					num = 3;
					break;
				}
			}
		}

		public float GetStepStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public int GetStepCfgID()
		{
			return ((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().ID;
		}

		public bool Skippable()
		{
			int num = 0;
			UIType uIType = default;
			DialogueText dialogueText = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 2:
					num3 = 0;
					goto IL_00f0;
				case 4:
					num3 = ((((uIType == (UIType)(12)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00f0;
				case 6:
					uIType = ((DialogueText)(dialogueText)).UI;
					num = ((uIType == (UIType)7) ? 2 : 4);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					dialogueText = ((SayAction)(this)).GetDialogueCfg();
					num = ((dialogueText == null) ? 7 : 6);
					break;
				default:
					num = ((((SayAction)(this)).GetStepCfgID() != 0) ? 3 : 5);
					break;
				case 1:
					{
						return num2 == ExprUtility.Multiply((-1691519837), (0));
					}
					IL_00f0:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public DialogueText GetChoiceDialogueCfg()
		{
			return ((SayAction)(this)).GetDialogueCfg();
		}

		public float GetChoiceStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public void DisposeSndInstance()
		{
			string sndInstanceEvtName = default;
						goto __obf_state_467_default;
			__obf_state_467_6:
				((uLipSyncBakedDataPlayer)(_lipSyncManager.sULipSyncBakedDataPlayer)).StopWithFinishEvent();
				goto IL_0175;
			__obf_state_467_3:
				if (sndInstanceEvtName.Contains(((UnityEngine.Object)(_lipSyncManager.sULipSyncBakedDataPlayer.bakedData)).name))
				{
					goto __obf_state_467_6;
				}
				goto IL_0175;
			__obf_state_467_5:
				if ((UnityEngine.Object)(_lipSyncManager.sULipSyncBakedDataPlayer.bakedData) != (UnityEngine.Object)(null))
				{
					goto __obf_state_467_3;
				}
				goto IL_0175;
			__obf_state_467_default:
				if (_sndInstanceId != 0L)
				{
					goto __obf_state_467_7;
				}
				return;
			__obf_state_467_2:
				if ((UnityEngine.Object)(_lipSyncManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_467_1;
				}
				goto IL_0175;
			__obf_state_467_4:
				_sndInstanceId = (ulong)ExprUtility.Multiply((-1691519837), (0));
				_sndInstanceEvtName = null;
				return;
			__obf_state_467_7:
				sndInstanceEvtName = _sndInstanceEvtName;
				((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((_sndInstanceId), (((byte)(1))) != 0);
				if (!string.IsNullOrEmpty(sndInstanceEvtName))
				{
					goto __obf_state_467_2;
				}
				goto IL_0175;
			__obf_state_467_1:
				{
					if ((UnityEngine.Object)(_lipSyncManager.sULipSyncBakedDataPlayer) != (UnityEngine.Object)(null))
					{
						goto __obf_state_467_5;
					}
					goto IL_0175;
				}
			IL_0175:
				goto __obf_state_467_4;


		}

		public void SetMute(bool mute)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().Mute == mute)
					{
						return;
					}
					break;
				case 0:
					((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().Mute = mute;
					((SayAction)(this)).UpdateVolume();
					return;
				}
				num = 0;
			}
		}

		public void SetVolume(float volume)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (Mathf.Abs((ExprUtility.Subtract((((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().Volume), (volume)))) < 269102542)
					{
						return;
					}
					break;
				case 0:
					((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().Volume = volume;
					((SayAction)(this)).UpdateVolume();
					return;
				}
				num = 0;
			}
		}

		private void UpdateVolume()
		{
			int num = 0;
			float num3 = default;
			while (true)
			{
				float num2;
				switch (num)
				{
				case 2:
				{
					float num4 = num3;
					((VGameAudioManager)(VGameAudioManager.Instance)).SetVolume((_sndInstanceId), (num4), ((ulong)-1));
					return;
				}
				case 1:
					num2 = ((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().Volume;
					goto IL_0098;
				case 3:
					if (!((BaseDialogueActorActionClip<DataSayAction>)(this)).GetCfg().Mute)
					{
						num = 1;
						break;
					}
					num2 = 1913848805;
					goto IL_0098;
				default:
					{
						if (_sndInstanceId != 0L)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_0098:
					num3 = num2;
					num = 2;
					break;
				}
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			DialogueText dialogueText = default;
			string text = default;
			string text2 = default;
						goto __obf_state_468_default;
			__obf_state_468_default:
				dialogueText = ((SayAction)(this)).GetDialogueCfg();
				if (dialogueText == null)
				{
					return;
				}
				goto __obf_state_468_4;
			__obf_state_468_3:
				if (lstRes.Contains(text))
				{
					return;
				}
				goto __obf_state_468_5;
			__obf_state_468_0:
				text = LipsyncAssetPath.GetAddress((string)(text2));
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_468_3;
				}
				return;
			__obf_state_468_4:
				if (!string.IsNullOrEmpty(((DialogueText)(dialogueText)).WwiseID))
				{
					goto __obf_state_468_2;
				}
				return;
			__obf_state_468_2:
				text2 = ((DialogueText)(dialogueText)).WwiseID;
				if (!LipsyncAssetPath.HasBakedAsset((string)(text2)))
				{
					return;
				}
				goto __obf_state_468_0;
			__obf_state_468_5:
				lstRes.Add(text);
				return;


		}

		static SayAction()
		{
			HashSet<int> hashSet = new HashSet<int>();
			((HashSet<int>)(hashSet)).Add((1000100));
			((HashSet<int>)(hashSet)).Add((ExprUtility.Multiply((-1747219111), (2033542422))));
			((HashSet<int>)(hashSet)).Add((1000103));
			((HashSet<int>)(hashSet)).Add((1000200));
			FakeServerAvailableOptionIds = hashSet;
		}
	}
}
