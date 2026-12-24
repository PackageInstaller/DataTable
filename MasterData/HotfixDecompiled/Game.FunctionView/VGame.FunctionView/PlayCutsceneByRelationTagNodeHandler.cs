namespace VGame.FunctionView
{
	public class PlayCutsceneByRelationTagNodeHandler : CutsceneNodeBaseHandler<PlayCutsceneByRelationTagNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayCutsceneByRelationTagNodeHandler <>4__this;

			public Flow flow;

			public PlayCutsceneByRelationTagNode flowNode;

			private unsafe void MoveNext()
			{
				try
				{
					switch (0)
					{
					default:
					{
						PlayCutsceneByRelationTagNodeHandler playCutsceneByRelationTagNodeHandler = <>4__this;
						Flow flow = this.flow;
						NodeHandlerTools.OnNodeExecute_Skip((TriggerNode)(flowNode), (string)("ISkipableNode"));
						((CutsceneNodeBase)(flowNode)).cutscene.KeepLastFrame = (byte)(1) != 0;
						((CutsceneNodeBase)(flowNode)).hasEnter = (((byte)(1))) != 0;
						((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).Play((Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
						{
							Log.Info((string)("PlayCutsceneByRelationTagNodeHandler finish, disactive the camera"));
							((PlayCutsceneByRelationTagNodeHandler)(playCutsceneByRelationTagNodeHandler)).OnCutsceneEnd((flow));
						})));
						((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<StoryComponent>();
						((ETTask)(PlayCutsceneByRelationTagNodeHandler.RestoreCameraBlendAfterStart((PlayCutsceneByRelationTagNode)(flowNode)))).Coroutine();
						break;
					}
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <Prepare>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PlayCutsceneByRelationTagNode node;

			public Flow flow;

			public PlayCutsceneByRelationTagNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayCutsceneByRelationTagNodeHandler playCutsceneByRelationTagNodeHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0227;
						case 10:
							flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == 0;
							break;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							PlayCutsceneByRelationTagNodeHandler.OverrideCameraBlendToCut((PlayCutsceneByRelationTagNode)(node));
							NodeHandlerTools.InstantiateCutscene((CutsceneNodeBase)(node), (Action<CutsceneNodeBase>)(null), (string)(null), (((byte)(0))) != 0);
							num2 = ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null) ? 12 : 0);
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = ((ETTask)(((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Prepare((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_008a;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 8);
							continue;
						case 12:
						{
							PlayCutsceneByRelationTagNodeHandler.RestoreCameraBlend((PlayCutsceneByRelationTagNode)(node));
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((278082984));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						case 8:
							node.cachedFlow = this.flow;
							((PlayCutsceneByRelationTagNodeHandler)(playCutsceneByRelationTagNodeHandler)).RegisterEvent((PlayCutsceneByRelationTagNode)(node));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0227;
						case 11:
							((ETTask)(eTTask)).GetResult();
							((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
							goto IL_01b7;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008a;
						case 2:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!((FlowNode)(node)).prepared) ? 9 : 10);
							continue;
						case 0:
							((PlayCutsceneByRelationTagNodeHandler)(playCutsceneByRelationTagNodeHandler)).ApplyRuntimeTagMappings((PlayCutsceneByRelationTagNode)(node));
							if (((FlowNode)(node)).isPreparing)
							{
								num2 = 1;
								continue;
							}
							goto IL_01b7;
						case 7:
							{
								PlayCutsceneByRelationTagNode playCutsceneByRelationTagNode = node;
								int num3 = 1;
								TraceRt.ViewEnter((355276561));
								((FlowNode)(playCutsceneByRelationTagNode)).prepared = (((byte)num3)) != 0;
								TraceRt.ViewExit();
								flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == 0;
								break;
							}
							IL_008a:
							num2 = 11;
							continue;
							IL_01b7:
							num2 = 7;
							continue;
							IL_0227:
							num2 = 2;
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestoreCameraBlendAfterStart>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayCutsceneByRelationTagNode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 8 : 3);
					ETTask eTTask = default;
					CinemachineBrain overriddenCameraBrain = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							if (overriddenCameraBrain.m_UpdateMethod == (CinemachineBrain.UpdateMethod)3)
							{
								num2 = 9;
								continue;
							}
							goto IL_0132;
						case 5:
							if (ET.Singleton<TimerComponent>.Instance != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_017f;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_017f;
						case 1:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0086;
						default:
							if (node.cameraBlendOverridden)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							overriddenCameraBrain = node.overriddenCameraBrain;
							if ((UnityEngine.Object)(overriddenCameraBrain) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							goto IL_0132;
						case 9:
							((CinemachineBrain)(overriddenCameraBrain)).ManualUpdate();
							goto IL_017f;
						case 6:
							{
								PlayCutsceneByRelationTagNodeHandler.RestoreCameraBlend((PlayCutsceneByRelationTagNode)(node));
								break;
							}
							IL_0086:
							num2 = 0;
							continue;
							IL_0132:
							num2 = 5;
							continue;
							IL_017f:
							num2 = 6;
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

		protected override void RegisterCustomPorts(PlayCutsceneByRelationTagNode flowNode)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flowNode.canSkip)
					{
						num = 3;
						break;
					}
					return;
				case 0:
				{
					List<ValueInput<int>> characterInputs = flowNode.characterInputs;
					string text = ZString.Format((string)("角色{0}"), (num2 + (1)));
					string text2 = ZString.Format((string)("{0}"), (num2));
					TraceRt.ViewEnter((ExprUtility.Multiply((-1330351545), (-561180421))));
					ValueInput<int> item = ((FlowNode)(flowNode)).AddValueInput<int>((string)(text), (string)(text2));
					TraceRt.ViewExit();
					characterInputs.Add(item);
					num2 += 1;
					goto IL_0103;
				}
				case 3:
				{
					TraceRt.ViewEnter((478398282));
					FlowOutput skipOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("SkipOut"), (string)(""));
					TraceRt.ViewExit();
					flowNode.skipOutput = skipOutput;
					return;
				}
				default:
					((PlayCutsceneByRelationTagNode)(flowNode)).EnsureSlotData();
					flowNode.characterInputs.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0103;
				case 2:
					{
						num = ((num2 < flowNode.AbstractTags.Count) ? 0 : 1);
						break;
					}
					IL_0103:
					num = 2;
					break;
				}
			}
		}

		private void RegisterEvent(PlayCutsceneByRelationTagNode flowNode)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(flowNode.OnDialogueSkip)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(flowNode.OnPauseCutscene)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(flowNode.OnResumeCutscene)), (((byte)(0))) != 0);
		}

		private void UnRegisterEvent(PlayCutsceneByRelationTagNode flowNode)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(flowNode.OnDialogueSkip)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(flowNode.OnPauseCutscene)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(flowNode.OnResumeCutscene)));
		}

		public override CutsceneResourceManifest GetCutsceneDependencies(PlayCutsceneByRelationTagNode flowNode, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			int num = 2;
			CutsceneResourceManifest cutsceneResourceManifest = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = ((GameObject)(((CutsceneNodeBase)(flowNode)).cutscenePrefab)).GetComponent<Cutscene>();
					goto IL_0080;
				case 0:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscenePrefab) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					obj2 = null;
					goto IL_0080;
				default:
					cutsceneResourceManifest = ((CutsceneNodeBaseHandler<PlayCutsceneByRelationTagNode>)(this)).GetCutsceneDependencies((PlayCutsceneByRelationTagNode)(flowNode), (List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
					if (cutsceneResourceManifest == null)
					{
						return cutsceneResourceManifest;
					}
					num = 0;
					break;
				case 1:
					{
						Cutscene cutscene = (Cutscene)obj;
						((PlayCutsceneByRelationTagNodeHandler)(this)).CollectTagGroupDependencies((PlayCutsceneByRelationTagNode)(flowNode), (Cutscene)(cutscene), (List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra), (CutsceneResourceManifest)(cutsceneResourceManifest));
						return cutsceneResourceManifest;
					}
					IL_0080:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private void CollectTagGroupDependencies(PlayCutsceneByRelationTagNode flowNode, Cutscene cutscene, List<string> lstRes, List<Func<ETTask>> lstExtra, CutsceneResourceManifest manifest)
		{
			switch (0)
			{
			}
			HashSet<string> hashSet = ((PlayCutsceneByRelationTagNodeHandler)(this)).CollectPreloadTagCandidates((PlayCutsceneByRelationTagNode)(flowNode), (Cutscene)(cutscene));
			List<Slate.ActorGroup> list = PlayCutsceneByRelationTagNodeHandler.CollectInactiveTagGroups((Cutscene)(cutscene), (HashSet<string>)(hashSet));
			if (list.Count == 0)
			{
				return;
			}
			try
			{
				int num = 2;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 < list.Count) ? 1 : 0);
						break;
					default:
						num2 = 0;
						goto IL_00c4;
					case 1:
						((CutsceneGroup)(list[num2])).isActive = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						num2 += 1;
						goto IL_00c4;
					case 0:
						{
							CutsceneResourceManifest cutsceneResourceManifest = ((Cutscene)(cutscene)).GetResourceManifest((List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
							((CutsceneResourceManifest)(manifest)).MergeFrom((CutsceneResourceManifest)(cutsceneResourceManifest));
							return;
						}
						IL_00c4:
						num = 3;
						break;
					}
				}
			}
			finally
			{
				int num = 1;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num3 = 0;
						goto IL_0119;
					case 2:
						((CutsceneGroup)(list[num3])).isActive = (((byte)(0))) != 0;
						num3 += 1;
						goto IL_0119;
					case 0:
						{
							if (num3 < list.Count)
							{
								num = 2;
								continue;
							}
							break;
						}
						IL_0119:
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		private HashSet<string> CollectPreloadTagCandidates(PlayCutsceneByRelationTagNode flowNode, Cutscene cutscene)
		{
			switch (0)
			{
			default:
			{
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				TagTrack tagTrack = PlayCutsceneByRelationTagNodeHandler.FindTagTrack((Cutscene)(cutscene));
				if ((UnityEngine.Object)(tagTrack) == (UnityEngine.Object)(null))
				{
					return hashSet;
				}
				int num;
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<string, string>.Enumerator enumerator = ((PlayCutsceneByRelationTagNodeHandler)(this)).CollectRuntimeTagMappings((PlayCutsceneByRelationTagNode)(flowNode)).GetEnumerator();
						try
						{
							KeyValuePair<string, string> current = default;
							while (true)
							{
								IL_0096:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										((HashSet<string>)(hashSet)).Add((string)(current.Value));
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_007f;
									default:
										current = enumerator.Current;
										if (!string.IsNullOrWhiteSpace(current.Value))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_0096;
									continue;
									end_IL_007f:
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
						break;
					}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						Log.Warning((string)(ZString.Format((string)("PlayCutsceneByRelationTagNode: 预载解析角色槽位失败，按全部Tag档位收依赖。{0}"), (string)(ex2.Message))));
						break;
					}
					}
				}
				num = 5;
				string text = default;
				List<string> list = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((HashSet<string>)(hashSet)).Add((string)(text));
						goto IL_01e6;
					case 4:
						text = ((TagTrack)(tagTrack)).ResolveTag((string)(list[num2]));
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = 1;
							continue;
						}
						goto IL_01e6;
					case 6:
						if (PlayCutsceneByRelationTagNodeHandler.CollectLiteralTagCandidates((HashSet<string>)(hashSet), (Cutscene)(cutscene), (HashSet<Cutscene>)(new HashSet<Cutscene>())))
						{
							num = 3;
							continue;
						}
						break;
					case 3:
						((HashSet<string>)(hashSet)).Clear();
						break;
					case 0:
						num2 += 1;
						goto IL_024d;
					default:
						list = ((TagTrack)(tagTrack)).GetConfiguredAbstractTags();
						num2 = 0;
						goto IL_024d;
					case 2:
						{
							num = ((num2 >= list.Count) ? 6 : 4);
							continue;
						}
						IL_01e6:
						num = 0;
						continue;
						IL_024d:
						num = 2;
						continue;
					}
					break;
				}
				return hashSet;
			}
			}
		}

		private static bool CollectLiteralTagCandidates(HashSet<string> result, TagTrack tagTrack)
		{
			int num = 13;
			int num2 = default;
			TagClip tagClip = default;
			IReadOnlyList<string> readOnlyList = default;
			List<Slate.ActionClip> list = default;
			int num3 = default;
			bool result2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_017f;
				case 1:
					if (!((TagClip)(tagClip)).EnableSelectedTags)
					{
						num = 14;
						break;
					}
					goto IL_01c9;
				case 9:
					if (num2 >= readOnlyList.Count)
					{
						goto IL_0173;
					}
					num = 5;
					break;
				default:
					list = ((CutsceneTrack)(tagTrack)).clips;
					num = ((list != null) ? 4 : 12);
					break;
				case 8:
					tagClip = list[num3] as TagClip;
					if ((object)tagClip != null)
					{
						num = 1;
						break;
					}
					goto IL_0173;
				case 4:
					result2 = (byte)(0) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0130;
				case 10:
					if (!((TagClip)(tagClip)).EnableAbstractTag)
					{
						num = 11;
						break;
					}
					goto IL_0173;
				case 3:
					((HashSet<string>)(result)).Add((string)(text.Trim()));
					goto IL_01d5;
				case 6:
					num3 += 1;
					goto IL_0130;
				case 11:
					readOnlyList = ((TagClip)(tagClip)).TargetTags;
					if (readOnlyList != null)
					{
						num = 7;
						break;
					}
					goto IL_0173;
				case 12:
					return (byte)(0) != 0;
				case 14:
					result2 = (byte)(1) != 0;
					goto IL_01c9;
				case 5:
					text = readOnlyList[num2];
					if (!string.IsNullOrWhiteSpace(text))
					{
						num = 3;
						break;
					}
					goto IL_01d5;
				case 0:
					if (num3 < list.Count)
					{
						num = 8;
						break;
					}
					return result2;
				case 7:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_017f;
					}
					IL_017f:
					num = 9;
					break;
					IL_01c9:
					num = 10;
					break;
					IL_0173:
					num = 6;
					break;
					IL_01d5:
					num = 2;
					break;
					IL_0130:
					num = 0;
					break;
				}
			}
		}

		private static bool CollectLiteralTagCandidates(HashSet<string> result, Cutscene cutscene, HashSet<Cutscene> visited)
		{
			int num2 = default;
			int num3 = default;
			bool result2 = default;
			int num4 = default;
			TagTrack tagTrack = default;
			CutsceneGroup cutsceneGroup = default;
			SubCutscene subCutscene = default;
			CutsceneTrack cutsceneTrack = default;
						goto __obf_state_244_default;
			__obf_state_244_9:
				num2 += 1;
				goto IL_02be;
			__obf_state_244_19:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_244_0:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00a7;
			__obf_state_244_16:
				if (num2 < cutscene.groups.Count)
				{
					goto __obf_state_244_1;
				}
				return result2;
			__obf_state_244_8:
				num4 = 0;
				goto IL_01a1;
			__obf_state_244_13:
				if (cutscene.groups != null)
				{
					goto __obf_state_244_5;
				}
				goto IL_0257;
			__obf_state_244_2:
				result2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_0086;
			__obf_state_244_17:
				result2 = (byte)(0) != 0;
				tagTrack = PlayCutsceneByRelationTagNodeHandler.FindTagTrack((Cutscene)(cutscene));
				if ((UnityEngine.Object)(tagTrack) != (UnityEngine.Object)(null))
				{
					goto __obf_state_244_7;
				}
				goto IL_02b2;
			__obf_state_244_10:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_02be;
			__obf_state_244_default:
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_244_13;
				}
				goto IL_0257;
			__obf_state_244_7:
				if (PlayCutsceneByRelationTagNodeHandler.CollectLiteralTagCandidates((HashSet<string>)(result), (TagTrack)(tagTrack)))
				{
					goto __obf_state_244_22;
				}
				goto IL_02b2;
			__obf_state_244_23:
				if (((CutsceneGroup)(cutsceneGroup)).tracks != null)
				{
					goto __obf_state_244_8;
				}
				goto IL_02ca;
			__obf_state_244_11:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00a7;
			__obf_state_244_20:
				if (PlayCutsceneByRelationTagNodeHandler.CollectLiteralTagCandidates((HashSet<string>)(result), (Cutscene)(subCutscene.subCutscene), (HashSet<Cutscene>)(visited)))
				{
					goto __obf_state_244_2;
				}
				goto IL_0086;
			__obf_state_244_21:
				subCutscene = ((CutsceneTrack)(cutsceneTrack)).clips[num3] as SubCutscene;
				if ((object)subCutscene != null)
				{
					goto __obf_state_244_6;
				}
				goto IL_0086;
			__obf_state_244_22:
				result2 = (byte)(1) != 0;
				goto IL_02b2;
			__obf_state_244_5:
				if (((HashSet<Cutscene>)(visited)).Add((Cutscene)(cutscene)))
				{
					goto __obf_state_244_17;
				}
				goto IL_0257;
			__obf_state_244_18:
				if (((CutsceneTrack)(cutsceneTrack)).clips != null)
				{
					goto __obf_state_244_11;
				}
				goto IL_0103;
			__obf_state_244_12:
				if (num4 < ((CutsceneGroup)(cutsceneGroup)).tracks.Count)
				{
					goto __obf_state_244_14;
				}
				goto IL_02ca;
			__obf_state_244_14:
				cutsceneTrack = ((CutsceneGroup)(cutsceneGroup)).tracks[num4];
				if (!(UnityEngine.Object)(cutsceneTrack) == (UnityEngine.Object)(null))
				{
					goto __obf_state_244_18;
				}
				goto IL_0103;
			__obf_state_244_3:
				num4 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_01a1;
			__obf_state_244_15:
				if (num3 < ((CutsceneTrack)(cutsceneTrack)).clips.Count)
				{
					goto __obf_state_244_21;
				}
				goto IL_0103;
			__obf_state_244_6:
				if ((UnityEngine.Object)(subCutscene.subCutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_244_20;
				}
				goto IL_0086;
			__obf_state_244_1:
				{
					cutsceneGroup = cutscene.groups[num2];
					if (!(UnityEngine.Object)(cutsceneGroup) == (UnityEngine.Object)(null))
					{
						goto __obf_state_244_23;
					}
					goto IL_02ca;
				}
			IL_02b2:
				goto __obf_state_244_10;
			IL_0086:
				goto __obf_state_244_0;
			IL_0257:
				goto __obf_state_244_19;
			IL_0103:
				goto __obf_state_244_3;
			IL_01a1:
				goto __obf_state_244_12;
			IL_02ca:
				goto __obf_state_244_9;
			IL_02be:
				goto __obf_state_244_16;
			IL_00a7:
				goto __obf_state_244_15;


		}

		private static List<Slate.ActorGroup> CollectInactiveTagGroups(Cutscene cutscene, HashSet<string> targetTags)
		{
			List<Slate.ActorGroup> list = new List<Slate.ActorGroup>();
			PlayCutsceneByRelationTagNodeHandler.CollectInactiveTagGroups((Cutscene)(cutscene), (HashSet<string>)(targetTags), (List<Slate.ActorGroup>)(list), (HashSet<Cutscene>)(new HashSet<Cutscene>()));
			return list;
		}

		private static void CollectInactiveTagGroups(Cutscene cutscene, HashSet<string> targetTags, List<Slate.ActorGroup> result, HashSet<Cutscene> visited)
		{
			int num = 23;
			int num5 = default;
			Slate.ActorGroup actorGroup = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			CutsceneGroup cutsceneGroup = default;
			SubCutscene subCutscene = default;
			CutsceneTrack cutsceneTrack = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					num5 += 1;
					goto IL_0335;
				case 13:
					if (!((HashSet<Cutscene>)(visited)).Add((Cutscene)(cutscene)))
					{
						return;
					}
					num = 27;
					break;
				case 25:
					if (!((HashSet<string>)(targetTags)).Contains((string)(((CutsceneGroup)(actorGroup)).Tag)))
					{
						goto IL_0295;
					}
					goto IL_0329;
				case 6:
					actorGroup = cutscene.groups[num2] as Slate.ActorGroup;
					if ((object)actorGroup != null)
					{
						num = 17;
						break;
					}
					goto IL_0295;
				case 22:
					num3 = 0;
					goto IL_0196;
				case 16:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0138;
				case 11:
					if (((HashSet<string>)(targetTags)).Count != 0)
					{
						num = 25;
						break;
					}
					goto IL_0329;
				case 9:
					if (cutscene.groups != null)
					{
						num = 13;
						break;
					}
					return;
				case 21:
					if (((CutsceneGroup)(cutsceneGroup)).tracks != null)
					{
						num = 2;
						break;
					}
					goto IL_0300;
				case 2:
					num5 = 0;
					goto IL_0335;
				case 4:
					PlayCutsceneByRelationTagNodeHandler.CollectInactiveTagGroups((Cutscene)(subCutscene.subCutscene), (HashSet<string>)(targetTags), (List<Slate.ActorGroup>)(result), (HashSet<Cutscene>)(visited));
					goto IL_03c2;
				case 0:
					if (num4 >= cutscene.groups.Count)
					{
						return;
					}
					num = 20;
					break;
				case 8:
					subCutscene = ((CutsceneTrack)(cutsceneTrack)).clips[num3] as SubCutscene;
					if ((object)subCutscene != null)
					{
						num = 24;
						break;
					}
					goto IL_03c2;
				case 15:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0138;
				case 24:
					if ((UnityEngine.Object)(subCutscene.subCutscene) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_03c2;
				case 17:
					if (!((CutsceneGroup)(actorGroup)).isActive)
					{
						num = 18;
						break;
					}
					goto IL_0295;
				case 10:
					cutsceneTrack = ((CutsceneGroup)(cutsceneGroup)).tracks[num5];
					if (!(UnityEngine.Object)(cutsceneTrack) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_031c;
				case 19:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0196;
				case 14:
					if (num5 < ((CutsceneGroup)(cutsceneGroup)).tracks.Count)
					{
						num = 10;
						break;
					}
					goto IL_0300;
				case 5:
					num2 += 1;
					goto IL_034d;
				case 12:
					result.Add(actorGroup);
					goto IL_0295;
				case 20:
					cutsceneGroup = cutscene.groups[num4];
					if (!(UnityEngine.Object)(cutsceneGroup) == (UnityEngine.Object)(null))
					{
						num = 21;
						break;
					}
					goto IL_0300;
				case 27:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_034d;
				case 1:
					if (num3 < ((CutsceneTrack)(cutsceneTrack)).clips.Count)
					{
						num = 8;
						break;
					}
					goto IL_031c;
				default:
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					break;
				case 3:
					num = ((num2 < cutscene.groups.Count) ? 6 : 16);
					break;
				case 7:
					if (((CutsceneTrack)(cutsceneTrack)).clips != null)
					{
						num = 22;
						break;
					}
					goto IL_031c;
				case 18:
					{
						if (!string.IsNullOrWhiteSpace(((CutsceneGroup)(actorGroup)).Tag))
						{
							num = 11;
							break;
						}
						goto IL_0295;
					}
					IL_0300:
					num = 15;
					break;
					IL_0335:
					num = 14;
					break;
					IL_0138:
					num = 0;
					break;
					IL_034d:
					num = 3;
					break;
					IL_0196:
					num = 1;
					break;
					IL_031c:
					num = 26;
					break;
					IL_0329:
					num = 12;
					break;
					IL_03c2:
					num = 19;
					break;
					IL_0295:
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__10))]
		public unsafe override ETTask<bool> Prepare(Flow flow, PlayCutsceneByRelationTagNode node)
		{
			<Prepare>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayCutsceneByRelationTagNodeHandler.<Prepare>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__11))]
		protected unsafe override ETTask ExecAsync(Flow flow, PlayCutsceneByRelationTagNode flowNode)
		{
			<ExecAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayCutsceneByRelationTagNodeHandler.<ExecAsync>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void OverrideCameraBlendToCut(PlayCutsceneByRelationTagNode node)
		{
			CinemachineBrain cinemachineBrain = default;
						goto __obf_state_245_default;
			__obf_state_245_default:
				if (!node.cameraBlendOverridden)
				{
					goto __obf_state_245_2;
				}
				return;
			__obf_state_245_2:
				cinemachineBrain = PlayCutsceneByRelationTagNodeHandler.ResolveBrain();
				if ((UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_245_1;
			__obf_state_245_1:
				node.originalCameraBlendStyle = cinemachineBrain.m_DefaultBlend.m_Style;
				node.originalCameraBlendTime = cinemachineBrain.m_DefaultBlend.m_Time;
				node.overriddenCameraBrain = cinemachineBrain;
				node.cameraBlendOverridden = (byte)(1) != 0;
				cinemachineBrain.m_DefaultBlend.m_Style = (CinemachineBlendDefinition.Style)(0);
				cinemachineBrain.m_DefaultBlend.m_Time = 1913848805;
				return;


		}

		[AsyncStateMachine(typeof(<RestoreCameraBlendAfterStart>d__13))]
		private unsafe static ETTask RestoreCameraBlendAfterStart(PlayCutsceneByRelationTagNode node)
		{
			<RestoreCameraBlendAfterStart>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayCutsceneByRelationTagNodeHandler.<RestoreCameraBlendAfterStart>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void RestoreCameraBlend(PlayCutsceneByRelationTagNode node)
		{
			CinemachineBrain overriddenCameraBrain = default;
						goto __obf_state_246_default;
			__obf_state_246_5:
				if (Mathf.Approximately((overriddenCameraBrain.m_DefaultBlend.m_Time), (1913848805)))
				{
					goto __obf_state_246_1;
				}
				goto IL_0066;
			__obf_state_246_default:
				if (node.cameraBlendOverridden)
				{
					goto __obf_state_246_0;
				}
				return;
			__obf_state_246_3:
				if (overriddenCameraBrain.m_DefaultBlend.m_Style == CinemachineBlendDefinition.Style.Cut)
				{
					goto __obf_state_246_5;
				}
				goto IL_0066;
			__obf_state_246_1:
				overriddenCameraBrain.m_DefaultBlend.m_Style = node.originalCameraBlendStyle;
				overriddenCameraBrain.m_DefaultBlend.m_Time = node.originalCameraBlendTime;
				goto IL_0066;
			__obf_state_246_0:
				overriddenCameraBrain = node.overriddenCameraBrain;
				if ((UnityEngine.Object)(overriddenCameraBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_246_3;
				}
				goto IL_0066;
			__obf_state_246_2:
				{
					node.overriddenCameraBrain = null;
					node.originalCameraBlendTime = 1913848805;
					node.cameraBlendOverridden = (byte)(0) != 0;
					return;
				}
			IL_0066:
				goto __obf_state_246_2;


		}

		private unsafe static CinemachineBrain ResolveBrain()
		{
			int num = 2;
			UICameraMgr uICameraMgr = default;
			Camera camera2 = default;
			CinemachineBrain result2 = default;
			Camera camera = default;
			object obj2 = default;
			CinemachineBrain result = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((UICameraMgr)(uICameraMgr)).GetMainCamera();
					goto IL_00e9;
				default:
					camera2 = Camera.main;
					if ((UnityEngine.Object)(camera2) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0061;
				case 6:
				{
					UICameraMgr uICameraMgr2 = UICameraMgr.Instance;
					if (uICameraMgr2 == null)
					{
						uICameraMgr = uICameraMgr2;
						num = 0;
					}
					else
					{
						uICameraMgr = uICameraMgr2;
						num = 1;
					}
					continue;
				}
				case 4:
					if (((UnityEngine.Component)(camera2)).TryGetComponent(out *(CinemachineBrain*)((UIntPtr)(&result2))))
					{
						return result2;
					}
					goto IL_0061;
				case 0:
					obj = null;
					goto IL_00e9;
				case 3:
					camera = (Camera)obj2;
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					{
						if (((UnityEngine.Component)(camera)).TryGetComponent(out *(CinemachineBrain*)((UIntPtr)(&result))))
						{
							return result;
						}
						break;
					}
					IL_00e9:
					obj2 = obj;
					num = 3;
					continue;
					IL_0061:
					num = 6;
					continue;
				}
				break;
			}
			return null;
		}

		private void ApplyRuntimeTagMappings(PlayCutsceneByRelationTagNode flowNode)
		{
			Dictionary<string, string> dictionary = default;
			List<Cutscene> list = default;
			int num2 = default;
						goto __obf_state_247_default;
			__obf_state_247_default:
				dictionary = ((PlayCutsceneByRelationTagNodeHandler)(this)).CollectRuntimeTagMappings((PlayCutsceneByRelationTagNode)(flowNode));
				list = ((PlayCutsceneByRelationTagNodeHandler)(this)).CollectTargetCutscenes((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_247_0:
				if (num2 >= list.Count)
				{
					return;
				}
				goto __obf_state_247_1;
			__obf_state_247_1:
				{
					((PlayCutsceneByRelationTagNodeHandler)(this)).ApplyRuntimeTagMappingsToCutscene((Cutscene)(list[num2]), (IDictionary<string, string>)(dictionary));
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_247_0;


		}

		private List<Cutscene> CollectTargetCutscenes(Cutscene rootCutscene)
		{
			int num = 5;
			List<Cutscene> list = default;
			SubCutscene subCutscene = default;
			CutsceneTrack cutsceneTrack = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((PlayCutsceneByRelationTagNodeHandler)(this)).AddTargetCutscene((List<Cutscene>)(list), (Cutscene)(((SubCutscene)(subCutscene)).SubCutsceneInst));
					goto IL_00fa;
				case 6:
					subCutscene = ((CutsceneTrack)(cutsceneTrack)).clips[num2] as SubCutscene;
					if ((object)subCutscene != null)
					{
						num = 8;
						break;
					}
					goto IL_00fa;
				case 3:
					num = ((num2 >= ((CutsceneTrack)(cutsceneTrack)).clips.Count) ? 4 : 6);
					break;
				default:
					list = new List<Cutscene>();
					((PlayCutsceneByRelationTagNodeHandler)(this)).AddTargetCutscene((List<Cutscene>)(list), (Cutscene)(rootCutscene));
					if (!(UnityEngine.Object)(rootCutscene) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_009a;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009c;
				case 1:
					if (!(UnityEngine.Object)(((Cutscene)(rootCutscene)).directorGroup) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_009a;
				case 2:
					cutsceneTrack = ((CutsceneGroup)(((Cutscene)(rootCutscene)).directorGroup)).tracks[num3];
					num2 = 0;
					goto IL_012a;
				case 9:
					if (num3 < ((CutsceneGroup)(((Cutscene)(rootCutscene)).directorGroup)).tracks.Count)
					{
						num = 2;
						break;
					}
					return list;
				case 4:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009c;
				case 7:
					{
						num2 += 1;
						goto IL_012a;
					}
					IL_00fa:
					num = 7;
					break;
					IL_012a:
					num = 3;
					break;
					IL_009c:
					num = 9;
					break;
					IL_009a:
					return list;
				}
			}
		}

		private void AddTargetCutscene(List<Cutscene> targetCutscenes, Cutscene targetCutscene)
		{
						goto __obf_state_248_default;
			__obf_state_248_0:
				if (targetCutscenes.Contains(targetCutscene))
				{
					return;
				}
				goto __obf_state_248_2;
			__obf_state_248_default:
				if (!(UnityEngine.Object)(targetCutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_248_0;
				}
				return;
			__obf_state_248_2:
				targetCutscenes.Add(targetCutscene);
				return;


		}

		private void ApplyRuntimeTagMappingsToCutscene(Cutscene cutscene, IDictionary<string, string> mappings)
		{
			int num = 3;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			TagTrack tagTrack = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 4:
					obj3 = obj4;
					text = ((UnityEngine.Object)(cutscene)).name;
					goto IL_00b5;
				case 1:
					obj3 = obj4;
					text = string.Empty;
					goto IL_00b5;
				case 5:
					Log.Warning((string)(ZString.Format((string)(obj), (string)(obj2))));
					return;
				case 2:
					if (!(UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						obj4 = "PlayCutsceneByRelationTagNode: Cutscene {0} 未找到TagTrack，跳过运行时Tag映射";
						num = 1;
					}
					else
					{
						obj4 = "PlayCutsceneByRelationTagNode: Cutscene {0} 未找到TagTrack，跳过运行时Tag映射";
						num = 4;
					}
					break;
				default:
					tagTrack = PlayCutsceneByRelationTagNodeHandler.FindTagTrack((Cutscene)(cutscene));
					num = ((UnityEngine.Object)(tagTrack) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 0:
					{
						((TagTrack)(tagTrack)).ClearRuntimeTagMappings();
						((TagTrack)(tagTrack)).SetRuntimeTagMappings((IDictionary<string, string>)(mappings));
						return;
					}
					IL_00b5:
					obj2 = text;
					obj = obj3;
					num = 5;
					break;
				}
			}
		}

		private Dictionary<string, string> CollectRuntimeTagMappings(PlayCutsceneByRelationTagNode flowNode)
		{
			int num = 5;
			Dictionary<string, string> dictionary = default;
			int num4 = default;
			int num3 = default;
			CCharacter cCharacter = default;
			int num2 = default;
			string text = default;
			ValueInput<int> valueInput = default;
			while (true)
			{
				switch (num)
				{
				default:
					dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					num4 = Math.Min(flowNode.AbstractTags.Count, flowNode.characterInputs.Count);
					num3 = 0;
					goto IL_0152;
				case 6:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2));
					num = ((cCharacter == null) ? 7 : 1);
					break;
				case 2:
					text = flowNode.AbstractTags[num3].Trim();
					if (!string.IsNullOrWhiteSpace(text))
					{
						num = 8;
						break;
					}
					goto IL_00c2;
				case 0:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0152;
				case 8:
					valueInput = flowNode.characterInputs[num3];
					if (valueInput != null)
					{
						num = 3;
						break;
					}
					goto IL_00c2;
				case 1:
					dictionary[text] = ((CCharacter)(cCharacter)).BodyType.ToString();
					goto IL_00c2;
				case 4:
					if (num3 < num4)
					{
						num = 2;
						break;
					}
					return dictionary;
				case 7:
					Log.Warning((string)(ZString.Format((string)("PlayCutsceneByRelationTagNode: 未找到角色配置, CharacterId={0}"), (num2))));
					goto IL_00c2;
				case 3:
					{
						num2 = ((ValueInput<int>)(valueInput)).GetValue();
						if (num2 > 0)
						{
							num = 6;
							break;
						}
						goto IL_00c2;
					}
					IL_0152:
					num = 4;
					break;
					IL_00c2:
					num = 0;
					break;
				}
			}
		}

		private static TagTrack FindTagTrack(Cutscene cutscene)
		{
			int num2 = default;
						goto __obf_state_249_default;
			__obf_state_249_5:
				if (((CutsceneGroup)(((Cutscene)(cutscene)).directorGroup)).tracks[num2] is TagTrack result)
				{
					return result;
				}
				goto __obf_state_249_3;
			__obf_state_249_default:
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_249_4;
				}
				goto IL_00f7;
			__obf_state_249_2:
				num2 = 0;
				goto IL_00b7;
			__obf_state_249_0:
				if (num2 < ((CutsceneGroup)(((Cutscene)(cutscene)).directorGroup)).tracks.Count)
				{
					goto __obf_state_249_5;
				}
				return null;
			__obf_state_249_4:
				if (!(UnityEngine.Object)(((Cutscene)(cutscene)).directorGroup) == (UnityEngine.Object)(null))
				{
					goto __obf_state_249_2;
				}
				goto IL_00f7;
			__obf_state_249_3:
				{
					num2 += 1;
					goto IL_00b7;
				}
			IL_00f7:
				return null;
			IL_00b7:
				goto __obf_state_249_0;


		}

		private unsafe void OnCutsceneEnd(Flow flow)
		{
			int num = 1;
			PlayCutsceneByRelationTagNode playCutsceneByRelationTagNode = default;
			BinderConnection binderConnection = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_00a8;
				case 4:
				{
					FlowOutput output2 = playCutsceneByRelationTagNode.output;
					TraceRt.ViewEnter((389673018));
					BinderConnection binderConnection2 = ((Port)(output2)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection2 == null)
					{
						binderConnection = binderConnection2;
						num = 3;
					}
					else
					{
						binderConnection = binderConnection2;
						num = 2;
					}
					break;
				}
				case 2:
					obj2 = ((Connection)(binderConnection)).targetNode;
					goto IL_00a8;
				default:
					playCutsceneByRelationTagNode = ((Flow*)((nint)(&flow)))->node as PlayCutsceneByRelationTagNode;
					if (playCutsceneByRelationTagNode != null)
					{
						num = 4;
						break;
					}
					return;
				case 0:
					{
						FlowNode flowNode = (FlowNode)obj;
						((PlayCutsceneByRelationTagNodeHandler)(this)).OnNodeFinish((PlayCutsceneByRelationTagNode)(playCutsceneByRelationTagNode), (FlowNode)(flowNode));
						FlowOutput output = playCutsceneByRelationTagNode.output;
						Flow flow2 = flow;
						TraceRt.ViewEnter((14266373));
						((FlowOutput)(output)).Call((flow2));
						TraceRt.ViewExit();
						return;
					}
					IL_00a8:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}

		public override void OnGraphStoped(PlayCutsceneByRelationTagNode flowNode)
		{
						goto __obf_state_250_default;
			__obf_state_250_0:
				((PlayCutsceneByRelationTagNodeHandler)(this)).OnNodeFinish((PlayCutsceneByRelationTagNode)(flowNode), (FlowNode)(null));
				if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_250_2;
				}
				return;
			__obf_state_250_2:
				if (!((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).isPaused)
				{
					goto __obf_state_250_3;
				}
				return;
			__obf_state_250_default:
				if (!((CutsceneNodeBase)(flowNode)).hasEnter)
				{
					return;
				}
				goto __obf_state_250_0;
			__obf_state_250_3:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).Pause();
				return;


		}

		private void OnNodeFinish(PlayCutsceneByRelationTagNode flowNode, FlowNode nextNode = null)
		{
						goto __obf_state_251_default;
			__obf_state_251_default:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Xor((-1524440051), (-1414344361))));
					((FlowNode)(flowNode)).prepared = (((byte)num2)) != 0;
					TraceRt.ViewExit();
					((PlayCutsceneByRelationTagNodeHandler)(this)).UnRegisterEvent((PlayCutsceneByRelationTagNode)(flowNode));
					PlayCutsceneByRelationTagNodeHandler.RestoreCameraBlend((PlayCutsceneByRelationTagNode)(flowNode));
					if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
					{
						goto __obf_state_251_2;
					}
					goto IL_00d1;
				}
			__obf_state_251_2:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).ClearOnStopEvent();
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).OnPreDisabled();
				goto IL_00d1;
			__obf_state_251_0:
				{
					DialogueUtil.SetCutscenePreExecutionCallback((Action<Scene, ICutsceneNode, bool, ICutsceneNode>)(new Action<Scene, ICutsceneNode, bool, ICutsceneNode>(RecycleCutsceneObjs)), (Scene)(((Node)(flowNode)).ClientScene()), (ICutsceneNode)(flowNode), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			IL_00d1:
				goto __obf_state_251_0;


		}

		private void RecycleCutsceneObjs(Scene sceneCache, ICutsceneNode unloadNode, bool bUnloadScene, ICutsceneNode curNode = null)
		{
			int num = 5;
			int num2 = default;
			ILoadSceneNode loadSceneNode = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 1:
					num4 = (((DialogueUtil.JudgeNodeSceneReasonIsSame((ICutsceneNode)(unloadNode), (ICutsceneNode)(curNode)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00b5;
				case 2:
					num4 = 0;
					goto IL_00b5;
				case 4:
					num2 = ((ILoadSceneNode)(loadSceneNode)).LoadSceneID;
					goto IL_0026;
				default:
					if (!((ICutsceneNode)(unloadNode)).hasEnter)
					{
						return;
					}
					num = (bUnloadScene ? 1 : 2);
					break;
				case 3:
					bUnloadScene = (byte)num3 != 0;
					num2 = -1;
					loadSceneNode = unloadNode as ILoadSceneNode;
					if (loadSceneNode != null)
					{
						num = 4;
						break;
					}
					goto IL_0026;
				case 0:
					{
						DialogueUtil.UnloadCutsceneNode((Scene)(sceneCache), (ICutsceneNode)(unloadNode), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (num2));
						((ICutsceneNode)(unloadNode)).hasEnter = (((byte)(0))) != 0;
						return;
					}
					IL_0026:
					num = 0;
					break;
					IL_00b5:
					num3 = num4;
					num = 3;
					break;
				}
			}
		}

		public override void OnNodeSkiped(PlayCutsceneByRelationTagNode flowNode, TriggerNode nextNode = null)
		{
			if (flowNode == null)
			{
				return;
			}
						goto __obf_state_252_default;
			__obf_state_252_0:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).Pause();
				goto IL_001c;
			__obf_state_252_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_252_0;
				}
				goto IL_001c;
			__obf_state_252_1:
				{
					((PlayCutsceneByRelationTagNodeHandler)(this)).OnNodeFinish((PlayCutsceneByRelationTagNode)(flowNode), (FlowNode)(nextNode));
					((StoryFlowAnimCore)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).Speed = (1908845755);
					((CutsceneNodeBase)(flowNode)).callOutput = (((byte)(1))) != 0;
					return;
				}
			IL_001c:
				goto __obf_state_252_1;


		}
	}
}
