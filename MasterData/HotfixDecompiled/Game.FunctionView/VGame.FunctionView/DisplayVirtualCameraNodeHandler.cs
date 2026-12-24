namespace VGame.FunctionView
{
	public class DisplayVirtualCameraNodeHandler : CutsceneNodeBaseHandler<DisplayVirtualCameraNode>
	{
		private class CameraAnimCallbackHandler
		{
			public DisplayContext context;

			public void OnIdleExit(Slate.ActionClip clip)
			{
				((DisplayContext)(context)).FocusSlotIndices.Clear();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public DisplayVirtualCameraNodeHandler <>4__this;

			public Flow flow;

			internal void <ExecAsync>b__0(Cutscene.StopMode stopMode)
			{
				((DisplayVirtualCameraNodeHandler)(<>4__this)).OnCutsceneEnd((flow), (Cutscene.StopMode)((int)stopMode));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DisplayVirtualCameraNodeHandler <>4__this;

			public Flow flow;

			public DisplayVirtualCameraNode node;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 5;
					CinemachineBrain cinemachineBrain = default;
					DisplayContext displayContext = default;
					<>c__DisplayClass6_0 obj = default;
					EventDispatcherComponent eventDispatcherComponent = default;
					while (true)
					{
						switch (num)
						{
						case 12:
							if (cinemachineBrain.m_UpdateMethod == (CinemachineBrain.UpdateMethod)3)
							{
								num = 8;
								continue;
							}
							goto IL_023a;
						case 0:
							if (!((FlowNode)(node)).isPreparing)
							{
								num = 3;
								continue;
							}
							goto IL_012f;
						case 10:
							displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
							if (displayContext != null)
							{
								num = 9;
								continue;
							}
							break;
						case 2:
							break;
						case 1:
							if (!((FlowNode)(node)).isPreparing)
							{
								num = 10;
								continue;
							}
							break;
						case 3:
							if (DisplayVirtualCameraNodeHandler.IsStoryAvatarFocus((DisplayVirtualCameraNode)(node)))
							{
								num = 7;
								continue;
							}
							goto IL_012f;
						default:
							obj = new <>c__DisplayClass6_0();
							obj.<>4__this = <>4__this;
							obj.flow = flow;
							if (!((FlowNode)(node)).isPreparing)
							{
								num = 4;
								continue;
							}
							goto IL_0123;
						case 9:
						{
							((DisplayContext)(displayContext)).SetPlayingCamera((node.cameraSlotIndex), (List<int>)(node.slotIndices));
							LobbyPostprocessVolumeGate.OnCameraPlaying((Graph)(((Node)(node)).graph), (DisplayContext)(displayContext));
							EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
							if (eventDispatcherComponent2 == null)
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num = 2;
							}
							else
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num = 13;
							}
							continue;
						}
						case 11:
							if ((UnityEngine.Object)(Camera.main) != (UnityEngine.Object)(null))
							{
								num = 6;
								continue;
							}
							goto IL_023a;
						case 4:
							DisplayVirtualCameraNodeHandler.ApplyInheritedIdlePhase((DisplayVirtualCameraNode)(node));
							((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Play((-406687305), (Action<Cutscene.StopMode>)(new Action<Cutscene.StopMode>(obj.<ExecAsync>b__0)));
							goto IL_0123;
						case 8:
							((CinemachineBrain)(cinemachineBrain)).ManualUpdate();
							goto IL_023a;
						case 13:
							((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
							break;
						case 6:
							cinemachineBrain = ((UnityEngine.Component)(Camera.main)).GetComponent<CinemachineBrain>();
							if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
							{
								num = 12;
								continue;
							}
							goto IL_023a;
						case 7:
							{
								LobbyAvatarCameraGuideHold.Register((DisplayVirtualCameraNode)(node));
								goto IL_012f;
							}
							IL_012f:
							num = 1;
							continue;
							IL_0123:
							num = 11;
							continue;
							IL_023a:
							num = 0;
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
		private struct <Prepare>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DisplayVirtualCameraNode node;

			public Flow flow;

			public DisplayVirtualCameraNodeHandler <>4__this;

			private DisplayContext <context>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DisplayVirtualCameraNodeHandler displayVirtualCameraNodeHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 21 : 4);
					LobbySlotPlan lobbySlotPlan = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 18:
							if (lobbySlotPlan.AvatarTransitionRunning)
							{
								num2 = 12;
								continue;
							}
							goto IL_022c;
						case 10:
							((ETTask)(eTTask)).GetResult();
							num2 = (((FlowNode)(node)).prepared ? 19 : 2);
							continue;
						case 3:
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 14;
								continue;
							}
							goto IL_0369;
						case 8:
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 16;
								continue;
							}
							goto IL_0220;
						case 9:
							flag = (byte)(0) != 0;
							goto end_IL_0037;
						case 20:
						{
							FlowOutput output2 = node.output;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((0x3C1017B2 ^ 1028083899));
							((FlowOutput)(output2)).Call((flow2));
							TraceRt.ViewExit();
							goto IL_00de;
						}
						case 16:
						{
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((253313496));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							goto IL_0220;
						}
						case 7:
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 1;
								continue;
							}
							goto IL_022c;
						case 17:
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 20;
								continue;
							}
							goto IL_00de;
						case 12:
							flag = (byte)(0) != 0;
							goto end_IL_0037;
						case 15:
							((DisplayVirtualCameraNodeHandler)(displayVirtualCameraNodeHandler)).RegisterEvents((DisplayVirtualCameraNode)(node));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00d2;
						case 23:
							num2 = ((((DisplayContext)(<context>5__2)).GetCameraContext((node.cameraSlotIndex)) != null) ? 3 : 17);
							continue;
						case 0:
							node.cachedFlow = this.flow;
							<context>5__2 = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
							num2 = ((<context>5__2 == null) ? 8 : 7);
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 19:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto end_IL_0037;
						case 13:
						{
							FlowOutput output3 = node.output;
							Flow flow3 = this.flow;
							TraceRt.ViewEnter((220777881));
							((FlowOutput)(output3)).Call((flow3));
							TraceRt.ViewExit();
							flag = (byte)(0) != 0;
							goto end_IL_0037;
						}
						case 5:
							((DisplayVirtualCameraNodeHandler)(displayVirtualCameraNodeHandler)).SetCameraAnim((DisplayVirtualCameraNode)(node), (DisplayContext)(<context>5__2));
							goto IL_00ac;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d2;
						case 14:
							if (!DisplayVirtualCameraNodeHandler.IsSyncSegmentPlayable((DisplayContext)(<context>5__2), (DisplayVirtualCameraNode)(node)))
							{
								num2 = 13;
								continue;
							}
							goto IL_0369;
						case 2:
							((DisplayContext)(<context>5__2)).FocusSlotIndices.Clear();
							((DisplayVirtualCameraNodeHandler)(displayVirtualCameraNodeHandler)).InstantiatePrefab((DisplayVirtualCameraNode)(node));
							((DisplayVirtualCameraNodeHandler)(displayVirtualCameraNodeHandler)).SetVirtualCamera((DisplayVirtualCameraNode)(node));
							if (node.enableCamAnim)
							{
								num2 = 5;
								continue;
							}
							goto IL_00ac;
						default:
							if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 0;
								continue;
							}
							num2 = 5;
							break;
						case 22:
							flag = (byte)(0) != 0;
							goto end_IL_0037;
						case 1:
							lobbySlotPlan = ((DisplayContext)(<context>5__2)).GetExtra<LobbySlotPlan>();
							if (lobbySlotPlan != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_022c;
						case 11:
							{
								((DisplayContext)(<context>5__2)).SetFocusSlots((IEnumerable<int>)(node.slotIndices));
								((EventDispatcherSystem)(EventDispatcherSystem.Instance)).FireEventGlobal((new DisplayEvent((DisplayEventType)(4), node.slotIndices.ToArray())));
								EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
								List<int>.Enumerator enumerator = node.slotIndices.GetEnumerator();
								try
								{
									while (true)
									{
										IL_060b:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_05ac;
												}
												num2 = 0;
												continue;
											}
											int current = enumerator.Current;
											DisplaySlotContext displaySlotContext = ((DisplayContext)(<context>5__2)).GetSlotContext((current));
											((DisplayVirtualCameraNodeHandler)(displayVirtualCameraNodeHandler)).MuteSayAction((DisplaySlotContext)(displaySlotContext), (EventDispatcherComponent)(eventDispatcherComponent), (((byte)(0))) != 0);
											goto IL_060b;
											continue;
											end_IL_05ac:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_0659;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0659:
										num2 = 1;
									}
								}
								num2 = 4;
								break;
							}
							IL_00de:
							num2 = 22;
							continue;
							IL_00ac:
							num2 = 11;
							continue;
							IL_0220:
							num2 = 9;
							continue;
							IL_022c:
							num2 = 23;
							continue;
							IL_00d2:
							num2 = 10;
							continue;
							IL_0369:
							num2 = 15;
							continue;
						}
						while (true)
						{
							switch (num2)
							{
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_074e;
							default:
								if (((FlowNode)(node)).isPreparing)
								{
									num2 = 3;
									continue;
								}
								goto IL_0772;
							case 2:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								eTTask = ((ETTask)(((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Prepare((((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_074e;
							case 1:
								((ETTask)(eTTask)).GetResult();
								goto IL_0772;
							case 0:
								{
									DisplayVirtualCameraNode displayVirtualCameraNode = node;
									int num3 = 1;
									TraceRt.ViewEnter((325055624));
									((FlowNode)(displayVirtualCameraNode)).prepared = (((byte)num3)) != 0;
									TraceRt.ViewExit();
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								}
								IL_074e:
								num2 = 1;
								continue;
								IL_0772:
								num2 = 0;
								continue;
							}
							break;
						}
						break;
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
					<context>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<context>5__2 = null;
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
		private struct <SettleAsync>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DisplayVirtualCameraNode node;

			public float duration;

			private CinemachineVirtualCamera <vCam>5__2;

			private Transform <vCamTransform>5__3;

			private Vector3 <startPos>5__4;

			private Quaternion <startRot>5__5;

			private Quaternion <targetRot>5__6;

			private float <elapsed>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 14 : 1);
					Animator animator = default;
					ETTask eTTask = default;
					Transform transform = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((Behaviour)(animator)).enabled = (((byte)(0))) != 0;
							goto IL_03c1;
						case 3:
							if ((UnityEngine.Object)(node.virtualCamera) == (UnityEngine.Object)(<vCam>5__2))
							{
								num2 = 8;
								continue;
							}
							goto end_IL_0030;
						case 0:
							<elapsed>5__7 = 1913848805;
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<vCam>5__2 = node.virtualCamera;
							<vCamTransform>5__3 = ((UnityEngine.Component)(<vCam>5__2)).transform;
							((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Pause();
							animator = ((UnityEngine.Component)(<vCamTransform>5__3)).GetComponent<Animator>();
							if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							goto IL_03c1;
						case 11:
						{
							<elapsed>5__7 = ExprUtility.Add((<elapsed>5__7), (Time.deltaTime));
							float num3 = Mathf.SmoothStep((1913848805), (1908845755), (Mathf.Clamp01((<elapsed>5__7 / duration))));
							((Transform)(<vCamTransform>5__3)).localPosition = (Vector3.Lerp((<startPos>5__4), (Vector3.zero), (num3)));
							((Transform)(<vCamTransform>5__3)).localRotation = (Quaternion.Slerp((<startRot>5__5), (<targetRot>5__6), (num3)));
							break;
						}
						case 6:
							num2 = ((!(<elapsed>5__7 < duration)) ? 3 : 12);
							continue;
						case 2:
						{
							Quaternion quaternion2 = Quaternion.LookRotation(((((Transform)(transform)).rotation) * (Vector3.forward)), (Vector3.up));
							<targetRot>5__6 = (Quaternion.Inverse((((Transform)(transform)).rotation))) * (quaternion2);
							goto IL_0330;
						}
						case 12:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_009c;
						case 7:
							if ((UnityEngine.Object)(<vCamTransform>5__3) == (UnityEngine.Object)(null))
							{
								goto end_IL_0030;
							}
							num2 = 11;
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 13:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(node.virtualCamera) != (UnityEngine.Object)(<vCam>5__2))
							{
								goto end_IL_0030;
							}
							num2 = 7;
							continue;
						case 8:
							if ((UnityEngine.Object)(<vCamTransform>5__3) != (UnityEngine.Object)(null))
							{
								num2 = 9;
								continue;
							}
							goto end_IL_0030;
						case 9:
							((Transform)(<vCamTransform>5__3)).localPosition = (Vector3.zero);
							((Transform)(<vCamTransform>5__3)).localRotation = (<targetRot>5__6);
							goto end_IL_0030;
						case 10:
							{
								<startPos>5__4 = ((Transform)(<vCamTransform>5__3)).localPosition;
								<startRot>5__5 = ((Transform)(<vCamTransform>5__3)).localRotation;
								<targetRot>5__6 = Quaternion.identity;
								transform = ((Transform)(<vCamTransform>5__3)).parent;
								if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
								{
									num2 = 2;
									continue;
								}
								goto IL_0330;
							}
							IL_009c:
							num2 = 13;
							continue;
							IL_0330:
							num2 = 0;
							continue;
							IL_03c1:
							num2 = 10;
							continue;
						}
						num2 = 6;
						continue;
						end_IL_0030:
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
					<vCam>5__2 = null;
					<vCamTransform>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<vCam>5__2 = null;
				<vCamTransform>5__3 = null;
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

		public override void OnNodePreload(DisplayVirtualCameraNode flowNode, List<string> lstRes)
		{
			int num = 10;
			string text = default;
			object obj6 = default;
			TbMainInterfaceCONST tbMainInterfaceCONST = default;
			Scene scene = default;
			DisplayComponent displayComponent = default;
			object obj5 = default;
			DisplayCameraContext displayCameraContext = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 13:
					text = (string)obj6;
					if (!string.IsNullOrEmpty(text))
					{
						num = 8;
						break;
					}
					goto IL_0197;
				case 11:
					if (!lstRes.Contains(((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayOutAnim))
					{
						num = 0;
						break;
					}
					return;
				case 23:
					obj = null;
					goto IL_03a4;
				case 24:
					tbMainInterfaceCONST = ((Tables)(CfgManager.tables)).TbMainInterfaceCONST;
					if (!flowNode.skipInAnim)
					{
						num = 3;
						break;
					}
					goto IL_0135;
				case 26:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 21;
					}
					else
					{
						scene = clientScene;
						num = 6;
					}
					break;
				}
				case 5:
					lstRes.Add(((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayInAnim);
					goto IL_0135;
				case 22:
					obj2 = null;
					goto IL_0363;
				case 15:
					if (!string.IsNullOrEmpty(((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayIdleAnim))
					{
						num = 9;
						break;
					}
					goto IL_027f;
				case 9:
					if (!lstRes.Contains(((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayIdleAnim))
					{
						num = 7;
						break;
					}
					goto IL_027f;
				case 0:
					lstRes.Add(((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayOutAnim);
					return;
				case 17:
					obj = null;
					goto IL_03a4;
				case 8:
					if (!lstRes.Contains(text))
					{
						num = 19;
						break;
					}
					goto IL_0197;
				case 3:
					if (!string.IsNullOrEmpty(((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayInAnim))
					{
						num = 12;
						break;
					}
					goto IL_0135;
				case 6:
				{
					DisplayComponent displayComponent2 = ((Entity)(scene)).GetComponent<DisplayComponent>();
					if (displayComponent2 == null)
					{
						displayComponent = displayComponent2;
						num = 22;
					}
					else
					{
						displayComponent = displayComponent2;
						num = 1;
					}
					break;
				}
				case 19:
					lstRes.Add(text);
					goto IL_0197;
				case 18:
					lstRes.Add("Display/DisplayCinemachineVirtualCamera.prefab");
					goto IL_0252;
				case 16:
				{
					DisplayCameraContext displayCameraContext2 = ((DisplayContext)(obj5)).GetCameraContext((flowNode.cameraSlotIndex));
					if (displayCameraContext2 == null)
					{
						displayCameraContext = displayCameraContext2;
						num = 17;
					}
					else
					{
						displayCameraContext = displayCameraContext2;
						num = 14;
					}
					break;
				}
				case 4:
					if (!string.IsNullOrEmpty(((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayOutAnim))
					{
						num = 11;
						break;
					}
					return;
				case 1:
					obj2 = ((DisplayComponent)(displayComponent)).GetPreloadContext();
					goto IL_0363;
				case 2:
					if (flowNode.enableCamAnim)
					{
						num = 24;
						break;
					}
					return;
				case 14:
					obj = ((DisplayCameraContext)(displayCameraContext)).StationTemplatePath;
					goto IL_03a4;
				default:
					((CutsceneNodeBaseHandler<DisplayVirtualCameraNode>)(this)).OnNodePreload((DisplayVirtualCameraNode)(flowNode), (List<string>)(lstRes));
					if (!lstRes.Contains("Display/DisplayCinemachineVirtualCamera.prefab"))
					{
						num = 18;
						break;
					}
					goto IL_0252;
				case 25:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj5 = obj3;
						num = 23;
					}
					else
					{
						obj5 = obj3;
						num = 16;
					}
					break;
				}
				case 20:
					if (!flowNode.skipOutAnim)
					{
						num = 4;
						break;
					}
					return;
				case 7:
					lstRes.Add(((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayIdleAnim);
					goto IL_027f;
				case 21:
					obj2 = null;
					goto IL_0363;
				case 12:
					{
						if (!lstRes.Contains(((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayInAnim))
						{
							num = 5;
							break;
						}
						goto IL_0135;
					}
					IL_03a4:
					obj6 = obj;
					num = 13;
					break;
					IL_027f:
					num = 20;
					break;
					IL_0363:
					obj4 = obj2;
					num = 25;
					break;
					IL_0252:
					num = 26;
					break;
					IL_0197:
					num = 2;
					break;
					IL_0135:
					num = 15;
					break;
				}
			}
		}

		public override CutsceneResourceManifest GetCutsceneDependencies(DisplayVirtualCameraNode flowNode, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			int num = 1;
			CutsceneResourceManifest result = default;
			Cutscene cutscene = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					result = CutsceneNodeBaseHandler<DisplayVirtualCameraNode>.CollectCutsceneManifest((CutsceneNodeBase)(flowNode), (Cutscene)(cutscene), (List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
					break;
				default:
					gameObject = AssetCache.GetCacheObject((string)("Display/DisplayCinemachineVirtualCamera.prefab")).obj as GameObject;
					result = null;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					cutscene = ((GameObject)(gameObject)).GetComponent<Cutscene>();
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			return result;
		}

		public override void OnGraphStarted(DisplayVirtualCameraNode flowNode)
		{
			int num = 3;
			int? num2 = default;
			Story story = default;
			while (true)
			{
				int? num3;
				switch (num)
				{
				case 2:
					num3 = null;
					goto IL_00d2;
				case 1:
					if (num2 == ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					num3 = ((Story)(story)).StoryId;
					goto IL_00d2;
				case 4:
					{
						LobbyPostprocessVolumeGate.Start((Graph)(((Node)(flowNode)).graph));
						return;
					}
					IL_00d2:
					num2 = num3;
					num = 1;
					continue;
				}
				Story story2 = ((Node)(flowNode)).GraphAgent<Story>();
				if (story2 == null)
				{
					story = story2;
					num = 2;
				}
				else
				{
					story = story2;
					num = 0;
				}
			}
		}

		protected override void RegisterCustomPorts(DisplayVirtualCameraNode flowNode)
		{
						goto __obf_state_202_default;
			__obf_state_202_0:
				{
					FlowHandler flowHandler = TriggerExec;
					TraceRt.ViewEnter((308173569));
					FlowInput triggerInput = ((FlowNode)(flowNode)).AddFlowInput((string)("TriggerIn"), (FlowHandler)(flowHandler), (string)(""));
					TraceRt.ViewExit();
					flowNode.triggerInput = triggerInput;
					TraceRt.ViewEnter((103910566));
					FlowOutput triggerOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("TriggerOut"), (string)(""));
					TraceRt.ViewExit();
					flowNode.triggerOutput = triggerOutput;
					goto IL_0021;
				}
			__obf_state_202_2:
				{
					TraceRt.ViewEnter((413243508));
					FlowOutput jumpOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("JumpOut"), (string)(""));
					TraceRt.ViewExit();
					flowNode.jumpOutput = jumpOutput;
					return;
				}
			__obf_state_202_default:
				if (flowNode.trigger)
				{
					goto __obf_state_202_0;
				}
				goto IL_0021;
			__obf_state_202_3:
				{
					if (flowNode.allowJump)
					{
						goto __obf_state_202_2;
					}
					return;
				}
			IL_0021:
				goto __obf_state_202_3;


		}

		private unsafe void TriggerExec(Flow flow)
		{
			DisplayVirtualCameraNode displayVirtualCameraNode = default;
						goto __obf_state_203_default;
			__obf_state_203_default:
				displayVirtualCameraNode = ((Flow*)((nint)(&flow)))->node as DisplayVirtualCameraNode;
				if (displayVirtualCameraNode == null)
				{
					return;
				}
				goto __obf_state_203_0;
			__obf_state_203_0:
				if (!(UnityEngine.Object)(((CutsceneNodeBase)(displayVirtualCameraNode)).cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_203_2;
				}
				return;
			__obf_state_203_2:
				if (!((Cutscene)(((CutsceneNodeBase)(displayVirtualCameraNode)).cutscene)).isActive)
				{
					return;
				}
				goto __obf_state_203_3;
			__obf_state_203_3:
				{
					((DisplayVirtualCameraNodeHandler)(this)).OnNodeFinish((DisplayVirtualCameraNode)(displayVirtualCameraNode));
					FlowOutput triggerOutput = displayVirtualCameraNode.triggerOutput;
					Flow flow2 = flow;
					TraceRt.ViewEnter((0x3564B793 ^ 557669315));
					((FlowOutput)(triggerOutput)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}


		}

		[AsyncStateMachine(typeof(<Prepare>d__5))]
		public unsafe override ETTask<bool> Prepare(Flow flow, DisplayVirtualCameraNode node)
		{
			<Prepare>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayVirtualCameraNodeHandler.<Prepare>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__6))]
		protected unsafe override ETTask ExecAsync(Flow flow, DisplayVirtualCameraNode node)
		{
			<ExecAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayVirtualCameraNodeHandler.<ExecAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static void ApplyInheritedIdlePhase(DisplayVirtualCameraNode node)
		{
			int num = 5;
			DisplayContext displayContext = default;
			float? show0CameraIdlePhase = default;
			LobbySlotPlan lobbySlotPlan = default;
			BasePlayAnimationClip basePlayAnimationClip = default;
			BasePlayAnimationClip basePlayAnimationClip2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>();
					goto IL_0151;
				case 3:
					if (node.cameraSlotIndex != -1)
					{
						return;
					}
					goto IL_0100;
				case 2:
					show0CameraIdlePhase = lobbySlotPlan.Show0CameraIdlePhase;
					lobbySlotPlan.Show0CameraIdlePhase = null;
					if (!show0CameraIdlePhase.HasValue)
					{
						return;
					}
					num = 7;
					break;
				case 7:
					if (!node.enableCamAnim)
					{
						return;
					}
					num = 8;
					break;
				case 1:
					obj2 = null;
					goto IL_0151;
				case 4:
					if (DisplayVirtualCameraAnimHelper.TryGetIdleOutClips((Cutscene)(((CutsceneNodeBase)(node)).cutscene), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip)), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip2))))
					{
						num = 6;
						break;
					}
					return;
				default:
				{
					DisplayContext displayContext2 = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
					if (displayContext2 == null)
					{
						displayContext = displayContext2;
						num = 1;
					}
					else
					{
						displayContext = displayContext2;
						num = 0;
					}
					break;
				}
				case 8:
					if (node.cameraSlotIndex != -3)
					{
						num = 3;
						break;
					}
					goto IL_0100;
				case 9:
					lobbySlotPlan = (LobbySlotPlan)obj;
					if (lobbySlotPlan == null)
					{
						return;
					}
					num = 2;
					break;
				case 6:
					{
						((BasePlayAnimationClip)(basePlayAnimationClip)).SetPhaseOffset((show0CameraIdlePhase.Value));
						return;
					}
					IL_0151:
					obj = obj2;
					num = 9;
					break;
					IL_0100:
					num = 4;
					break;
				}
			}
		}

		private unsafe static void RecordIdlePhase(DisplayVirtualCameraNode node, DisplayContext context)
		{
			LobbySlotPlan lobbySlotPlan = default;
			BasePlayAnimationClip basePlayAnimationClip = default;
			BasePlayAnimationClip basePlayAnimationClip2 = default;
						goto __obf_state_204_default;
			__obf_state_204_1:
				lobbySlotPlan = ((DisplayContext)(context)).GetExtra<LobbySlotPlan>();
				if (lobbySlotPlan == null)
				{
					return;
				}
				goto __obf_state_204_4;
			__obf_state_204_5:
				if (!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_204_0;
				}
				return;
			__obf_state_204_2:
				if (((DisplayContext)(context)).PlayingCameraIndex != node.cameraSlotIndex)
				{
					return;
				}
				goto __obf_state_204_5;
			__obf_state_204_0:
				if (!DisplayVirtualCameraAnimHelper.TryGetIdleOutClips((Cutscene)(((CutsceneNodeBase)(node)).cutscene), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip)), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip2))))
				{
					return;
				}
				goto __obf_state_204_1;
			__obf_state_204_default:
				if (DisplayCameraIndex.IsShow0((node.cameraSlotIndex)))
				{
					goto __obf_state_204_2;
				}
				return;
			__obf_state_204_4:
				{
					float num2 = Mathf.Clamp((((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).currentTime - ((Slate.ActionClip)(basePlayAnimationClip)).startTime), (1913848805), (((Slate.ActionClip)(basePlayAnimationClip)).length));
					lobbySlotPlan.Show0CameraIdlePhase = ((BasePlayAnimationClip)(basePlayAnimationClip)).PhaseOffset + num2;
					return;
				}


		}

		private static bool IsStoryAvatarFocus(DisplayVirtualCameraNode node)
		{
			int num = 3;
			LobbySlotPlan lobbySlotPlan = default;
			object obj = default;
			DisplayContext displayContext = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					lobbySlotPlan = (LobbySlotPlan)obj;
					num = ((lobbySlotPlan != null) ? 5 : 2);
					continue;
				case 1:
					obj2 = null;
					goto IL_009b;
				case 5:
					return ((LobbySlotPlan)(lobbySlotPlan)).ContainsStoryAvatar((List<int>)(node.slotIndices));
				case 4:
					obj2 = ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>();
					goto IL_009b;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_009b:
					obj = obj2;
					num = 0;
					continue;
				}
				DisplayContext displayContext2 = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
				if (displayContext2 == null)
				{
					displayContext = displayContext2;
					num = 1;
				}
				else
				{
					displayContext = displayContext2;
					num = 4;
				}
			}
		}

		private void InstantiatePrefab(DisplayVirtualCameraNode flowNode)
		{
			int num = 3;
			GameObject gameObject = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					flowNode.stationTemplate = DialogueManager.InstantiateGameObject((GameObject)(gameObject), (Transform)(((UnityEngine.Component)(((CutsceneNodeBase)(flowNode)).cutscene)).transform));
					Transform transform = ((Transform)(((GameObject)(flowNode.stationTemplate)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(1)]));
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).Active((((byte)(1))) != 0);
					flowNode.virtualCamera = ((GameObject)(((UnityEngine.Component)(transform)).gameObject)).GetComponentInChildren<CinemachineVirtualCamera>();
					DisplayVirtualCameraNodeHandler.RemoveStationCameraRoll((CinemachineVirtualCamera)(flowNode.virtualCamera));
					return;
				}
				case 1:
				{
					((CutsceneNodeBase)(flowNode)).cutscene = (Cutscene)(DialogueUtil.InstantiateManagedCutscene((CutsceneNodeBase)(flowNode), (string)("Display/DisplayCinemachineVirtualCamera.prefab")));
					DisplayCameraContext displayCameraContext = ((DisplayContext)(DisplayUtility.GetActiveContext((Scene)(((Node)(flowNode)).ClientScene())))).GetCameraContext((flowNode.cameraSlotIndex));
					((DisplayCameraContext)(displayCameraContext)).Cutscene = (Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene);
					text = ((DisplayCameraContext)(displayCameraContext)).StationTemplatePath;
					gameObject = DialogueUtil.GetPreloadedAsset<GameObject>((string)(text));
					num = ((!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null)) ? 0 : 4);
					break;
				}
				default:
					num = ((!(UnityEngine.Object)(DialogueUtil.GetPreloadedAsset<GameObject>((string)("Display/DisplayCinemachineVirtualCamera.prefab"))) == (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				case 2:
					Log.Error((string)(ZString.Format((string)("[Display] cutscenePrefab not found: {0}"), (string)("Display/DisplayCinemachineVirtualCamera.prefab"))));
					return;
				case 0:
					Log.Error((string)(ZString.Format((string)("[Display] stationTemplatePrefab not found: {0}"), (string)(text))));
					return;
				}
			}
		}

		private static void RemoveStationCameraRoll(CinemachineVirtualCamera vCam)
		{
			Transform transform = default;
			Vector3 vector = default;
			Quaternion quaternion2 = default;
						goto __obf_state_205_default;
			__obf_state_205_1:
				transform = ((UnityEngine.Component)(vCam)).transform;
				vector = (((Transform)(transform)).rotation) * (Vector3.forward);
				if (Mathf.Abs((Vector3.Dot((vector), (Vector3.up)))) > 1221030169)
				{
					return;
				}
				goto __obf_state_205_3;
			__obf_state_205_default:
				if ((UnityEngine.Object)(vCam) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_205_1;
			__obf_state_205_3:
				quaternion2 = Quaternion.LookRotation((vector), (Vector3.up));
				if (!(Quaternion.Angle((((Transform)(transform)).rotation), (quaternion2)) < 755033775))
				{
					goto __obf_state_205_0;
				}
				return;
			__obf_state_205_0:
				((Transform)(transform)).rotation = (quaternion2);
				return;


		}

		private unsafe void SetVirtualCamera(DisplayVirtualCameraNode flowNode)
		{
			int num = 4;
			DisplayContext displayContext = default;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (DisplayVirtualCameraNodeHandler.TryGetSyncSegmentLength((DisplayContext)(displayContext), (DisplayVirtualCameraNode)(flowNode), out *(float*)((UIntPtr)(&num3))))
					{
						num = 1;
						break;
					}
					goto IL_0198;
				case 0:
					((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).length = (flowNode.waitTime);
					goto IL_0198;
				case 1:
					((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).length = (num3);
					goto IL_0198;
				case 6:
					displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(flowNode)).ClientScene()));
					num2 = DisplayVirtualCameraNodeHandler.GetSlotCameraIdleLength((DisplayContext)(displayContext), (DisplayVirtualCameraNode)(flowNode));
					num = ((num2 > 1913848805) ? 3 : 2);
					break;
				default:
					if (!(UnityEngine.Object)(flowNode.virtualCamera) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 2:
					num = (flowNode.syncSlotCutsceneLength ? 5 : 0);
					break;
				case 8:
					((CinemachineVirtualCameraBase)(flowNode.virtualCamera)).Priority = (ExprUtility.Multiply((-1393431985), (-46309109)));
					((GameObject)(((UnityEngine.Component)(flowNode.virtualCamera)).gameObject)).Active((((byte)(1))) != 0);
					if (!flowNode.enableCamAnim)
					{
						num = 6;
						break;
					}
					goto IL_0198;
				case 3:
					((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).length = (num2);
					goto IL_0198;
				case 7:
					{
						((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).defaultWrapMode = (Cutscene.WrapMode)((int)flowNode.wrapMode);
						return;
					}
					IL_0198:
					num = 7;
					break;
				}
			}
		}

		private unsafe static bool TryGetPlayingSyncCutscene(DisplayContext context, DisplayVirtualCameraNode node, out Cutscene cutscene)
		{
			int num = 0;
			DisplaySlotContext displaySlotContext = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 4:
					if (!((Cutscene)(((DisplaySlotContext)(displaySlotContext)).Cutscene)).isActive)
					{
						goto IL_00cf;
					}
					num = 1;
					break;
				case 7:
					if (!(UnityEngine.Object)(((DisplaySlotContext)(displaySlotContext)).Cutscene) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00cf;
				default:
					cutscene = null;
					num = ((!DisplayUtility.GetFirstValidSlot((DisplayContext)(context), (EDisplayAnimState)((int)node.syncState), (List<int>)(node.slotIndices), out *(int*)((UIntPtr)(&num2)), out *(string*)((UIntPtr)(&text)))) ? 8 : 3);
					break;
				case 3:
					if (((DisplayContext)(context)).GetSlotContext((num2), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
					{
						num = 2;
						break;
					}
					goto IL_0067;
				case 8:
					return (byte)(0) != 0;
				case 2:
					if (((DisplaySlotContext)(displaySlotContext)).AnimState == node.syncState)
					{
						num = 7;
						break;
					}
					goto IL_0067;
				case 6:
					return (byte)(0) != 0;
				case 1:
					{
						cutscene = ((DisplaySlotContext)(displaySlotContext)).Cutscene;
						return (byte)(1) != 0;
					}
					IL_0067:
					num = 5;
					break;
					IL_00cf:
					num = 6;
					break;
				}
			}
		}

		private unsafe static bool TryGetSyncSegmentLength(DisplayContext context, DisplayVirtualCameraNode node, out float length)
		{
			int num = 3;
			GameObject gameObject = default;
			float valueOrDefault = default;
			string text = default;
			float num5 = default;
			float? num7 = default;
			ref float reference3 = default;
			float num11 = default;
			int num9 = default;
			Cutscene cutscene = default;
			object obj = default;
			float num4 = default;
			float num14 = default;
			float? num13 = default;
			Cutscene cutscene2 = default;
			float num6 = default;
			ref float reference = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				object obj2;
				ref float reference2;
				float num10;
				float num12;
				float num8;
				switch (num)
				{
				case 14:
					obj2 = ((GameObject)(gameObject)).GetComponent<Cutscene>();
					goto IL_0246;
				case 0:
					Log.Error((string)(ZString.Format((string)("[Display] 镜头 {0} 分段结束时间 {1:F3}s 超出表演 {2} 总长 {3:F3}s，按表演全长处理"), (node.cameraSlotIndex), (valueOrDefault), (string)(text), (num5))));
					num7 = null;
					goto IL_0071;
				case 7:
					reference2 = ref reference3;
					num10 = num11;
					num12 = num5;
					goto IL_0282;
				default:
					length = 1913848805;
					num = ((!DisplayUtility.GetFirstValidSlot((DisplayContext)(context), (EDisplayAnimState)((int)node.syncState), (List<int>)(node.slotIndices), out *(int*)((UIntPtr)(&num9)), out *(string*)((UIntPtr)(&text)))) ? 4 : 13);
					break;
				case 12:
					cutscene = (Cutscene)obj;
					num = ((!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null)) ? 1 : 8);
					break;
				case 2:
				{
					num4 = num14;
					float num15 = DisplayUtility.FrameToTime((ExprUtility.Xor((-2097817526), (-2097817525))));
					num13 = num7;
					if (!num13.HasValue)
					{
						num11 = num15;
						reference3 = ref length;
						num = 7;
					}
					else
					{
						num11 = num15;
						reference3 = ref length;
						num = 6;
					}
					break;
				}
				case 9:
					if (!DisplayVirtualCameraNodeHandler.TryGetPlayingSyncCutscene((DisplayContext)(context), (DisplayVirtualCameraNode)(node), out *(Cutscene*)((UIntPtr)(&cutscene2))))
					{
						num8 = num6;
						goto IL_0254;
					}
					num = 5;
					break;
				case 6:
					reference2 = ref reference3;
					num10 = num11;
					num12 = num13.GetValueOrDefault();
					goto IL_0282;
				case 4:
					return (byte)(0) != 0;
				case 13:
					gameObject = DialogueUtil.GetPreloadedAsset<GameObject>((string)(text));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					obj2 = null;
					goto IL_0246;
				case 10:
					valueOrDefault = num7.GetValueOrDefault();
					if (valueOrDefault >= num5)
					{
						num = 0;
						break;
					}
					goto IL_0071;
				case 8:
					length = node.waitTime;
					return (byte)(1) != 0;
				case 5:
					num8 = ((Cutscene)(cutscene2)).currentTime;
					goto IL_0254;
				case 1:
					num5 = ((Cutscene)(cutscene)).length;
					DisplayVirtualCameraNodeHandler.GetShow0CameraSegment((DisplayContext)(context), (node.cameraSlotIndex), out *(float*)((UIntPtr)(&num6)), out *(float?*)((UIntPtr)(&num7)));
					if (num7.HasValue)
					{
						num = 10;
						break;
					}
					goto IL_0071;
				case 11:
					{
						reference = Mathf.Max((num2), (ExprUtility.Subtract((num3), (num4))));
						return (byte)(1) != 0;
					}
					IL_0071:
					num = 9;
					break;
					IL_0254:
					num14 = num8;
					num = 2;
					break;
					IL_0246:
					obj = obj2;
					num = 12;
					break;
					IL_0282:
					num3 = num12;
					num2 = num10;
					reference = ref reference2;
					num = 11;
					break;
				}
			}
		}

		private static void GetShow0CameraSegment(DisplayContext context, int cameraSlotIndex, out float start, out float? end)
		{
			int num = 4;
			float? num3 = default;
			float valueOrDefault = default;
			LobbySlotPlan lobbySlotPlan2 = default;
			while (true)
			{
				float? num4;
				switch (num)
				{
				case 9:
					if (cameraSlotIndex == -3)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					num = ((cameraSlotIndex == -2) ? 5 : 9);
					continue;
				case 0:
				{
					float? num2 = num3;
					valueOrDefault = num2.GetValueOrDefault();
					if (!(valueOrDefault <= 1913848805))
					{
						num = 2;
						continue;
					}
					return;
				}
				case 5:
					end = valueOrDefault;
					return;
				case 6:
					num4 = null;
					break;
				case 7:
					num4 = null;
					break;
				case 1:
					num4 = lobbySlotPlan2.Show0CameraSwitchTime;
					break;
				case 8:
				{
					LobbySlotPlan lobbySlotPlan = ((DisplayContext)(context)).GetExtra<LobbySlotPlan>();
					if (lobbySlotPlan == null)
					{
						lobbySlotPlan2 = lobbySlotPlan;
						num = 7;
					}
					else
					{
						lobbySlotPlan2 = lobbySlotPlan;
						num = 1;
					}
					continue;
				}
				default:
					start = 1913848805;
					end = null;
					num = ((context == null) ? 6 : 8);
					continue;
				case 3:
					start = valueOrDefault;
					return;
				}
				num3 = num4;
				num = 0;
			}
		}

		private unsafe static bool IsSyncSegmentPlayable(DisplayContext context, DisplayVirtualCameraNode node)
		{
			int num = 7;
			float? num5 = default;
			Cutscene cutscene = default;
			float num4 = default;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 6:
				{
					float? num6 = num5;
					if (!num6.HasValue)
					{
						num = 4;
						break;
					}
					num3 = num6.GetValueOrDefault();
					goto IL_011c;
				}
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num3 = ((Cutscene)(cutscene)).length;
					goto IL_011c;
				case 2:
					num = ((!DisplayVirtualCameraNodeHandler.TryGetPlayingSyncCutscene((DisplayContext)(context), (DisplayVirtualCameraNode)(node), out *(Cutscene*)((UIntPtr)(&cutscene)))) ? 8 : 6);
					break;
				case 5:
					return (byte)(1) != 0;
				case 1:
					DisplayVirtualCameraNodeHandler.GetShow0CameraSegment((DisplayContext)(context), (node.cameraSlotIndex), out *(float*)((UIntPtr)(&num4)), out *(float?*)((UIntPtr)(&num5)));
					num = ((num4 <= 1913848805) ? 3 : 2);
					break;
				default:
					num = ((!node.syncSlotCutsceneLength) ? 5 : 1);
					break;
				case 0:
					{
						return num2 - ((Cutscene)(cutscene)).currentTime > DisplayUtility.FrameToTime((ExprUtility.Xor((-2097817526), (-2097817525))));
					}
					IL_011c:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		private unsafe void SetCameraAnim(DisplayVirtualCameraNode flowNode, DisplayContext context)
		{
			int num = 17;
			BasePlayAnimationClip basePlayAnimationClip2 = default;
			BasePlayAnimationClip basePlayAnimationClip3 = default;
			Slate.ActorActionTrack actorActionTrack = default;
			BasePlayAnimationClip basePlayAnimationClip = default;
			TbMainInterfaceCONST tbMainInterfaceCONST = default;
			float num5 = default;
			float num6 = default;
			float num9 = default;
			float num2 = default;
			float num4 = default;
			float num7 = default;
			while (true)
			{
				float num3;
				float num8;
				switch (num)
				{
				case 18:
					((BasePlayAnimationClip)(basePlayAnimationClip2)).InitAnimationClip();
					if ((object)basePlayAnimationClip3 != null)
					{
						num = 14;
						break;
					}
					goto IL_04a6;
				case 14:
					((BasePlayAnimationClip)(basePlayAnimationClip3)).InitAnimationClip();
					goto IL_04a6;
				case 6:
				{
					flowNode.needResetVCam = (byte)(1) != 0;
					Cutscene cutscene = ((CutsceneNodeBase)(flowNode)).cutscene;
					Transform transform = ((UnityEngine.Component)(flowNode.virtualCamera)).transform;
					Slate.ActorGroup actorGroup = DisplayVirtualCameraAnimHelper.GetTargetGroup((Cutscene)(cutscene));
					((CutsceneGroup)(actorGroup)).actor = (GameObject)(((UnityEngine.Component)(transform)).gameObject);
					actorActionTrack = DisplayVirtualCameraAnimHelper.GetTargetTrack((Slate.ActorGroup)(actorGroup));
					DisplayVirtualCameraAnimParams displayVirtualCameraAnimParams = (flowNode.CameraAnimParams = new DisplayVirtualCameraAnimParams());
					Vector3 vector = ((Transform)(transform)).localPosition;
					Quaternion quaternion2 = ((Transform)(transform)).localRotation;
					displayVirtualCameraAnimParams.originalVCamPosition = vector;
					displayVirtualCameraAnimParams.originalVCamRotation = quaternion2;
					((Transform)(transform)).localPosition = (Vector3.zero);
					((Transform)(transform)).localRotation = (Quaternion.identity);
					Transform transform2 = ((Transform)(transform)).parent;
					((Transform)(transform2)).localPosition = (vector);
					((Transform)(transform2)).localRotation = (quaternion2);
					basePlayAnimationClip = null;
					basePlayAnimationClip3 = null;
					tbMainInterfaceCONST = ((Tables)(CfgManager.tables)).TbMainInterfaceCONST;
					if (!DisplayVirtualCameraNodeHandler.ShouldSkipInAnim((DisplayVirtualCameraNode)(flowNode), (DisplayContext)(context)))
					{
						num = 8;
						break;
					}
					goto IL_02a9;
				}
				case 2:
					basePlayAnimationClip3 = ((CutsceneTrack)(actorActionTrack)).AddAction<BasePlayAnimationClip>((1913848805));
					basePlayAnimationClip3.animationKey = ((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayOutAnim;
					basePlayAnimationClip3.autoInactive = (byte)(0) != 0;
					goto IL_04b2;
				case 7:
					((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).length = (flowNode.waitTime);
					goto IL_0087;
				case 22:
					if ((UnityEngine.Object)(basePlayAnimationClip) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					num3 = 1913848805;
					goto IL_0588;
				case 12:
					((Slate.ActionClip)(basePlayAnimationClip2)).startTime = (num5);
					if ((UnityEngine.Object)(basePlayAnimationClip3) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 21:
					num = ((num5 + ((Slate.ActionClip)(basePlayAnimationClip2)).length + num6 == 1913848805) ? 7 : 4);
					break;
				case 0:
					((Slate.ActionClip)(basePlayAnimationClip3)).startTime = (ExprUtility.Add((num5), (((Slate.ActionClip)(basePlayAnimationClip2)).length)));
					return;
				case 15:
					num6 = num9;
					if (flowNode.syncSlotCutsceneLength)
					{
						num = 11;
						break;
					}
					goto IL_0514;
				case 1:
					((Slate.ActionClip)(basePlayAnimationClip2)).length = (num2);
					goto IL_02de;
				case 3:
					basePlayAnimationClip2 = ((CutsceneTrack)(actorActionTrack)).AddAction<BasePlayAnimationClip>((1913848805));
					basePlayAnimationClip2.animationKey = ((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayIdleAnim;
					basePlayAnimationClip2.autoInactive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					basePlayAnimationClip2.changeableLength = (byte)(1) != 0;
					if (!DisplayVirtualCameraNodeHandler.ShouldSkipOutAnim((DisplayVirtualCameraNode)(flowNode), (DisplayContext)(context)))
					{
						num = 2;
						break;
					}
					goto IL_04b2;
				case 11:
					if (DisplayVirtualCameraNodeHandler.TryGetSyncSegmentLength((DisplayContext)(context), (DisplayVirtualCameraNode)(flowNode), out *(float*)((UIntPtr)(&num4))))
					{
						num = 10;
						break;
					}
					goto IL_0514;
				case 20:
					num8 = ((Slate.ActionClip)(basePlayAnimationClip3)).length;
					goto IL_0596;
				case 5:
					num5 = num7;
					if (!(UnityEngine.Object)(basePlayAnimationClip3) != (UnityEngine.Object)(null))
					{
						num8 = 1913848805;
						goto IL_0596;
					}
					num = 20;
					break;
				case 4:
					((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).length = (ExprUtility.Add((num5 + ((Slate.ActionClip)(basePlayAnimationClip2)).length), (num6)));
					goto IL_0087;
				default:
					if ((UnityEngine.Object)(flowNode.virtualCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 19:
				{
					CameraAnimCallbackHandler cameraAnimCallbackHandler = new CameraAnimCallbackHandler();
					cameraAnimCallbackHandler.context = context;
					basePlayAnimationClip2.OnExitCallback = cameraAnimCallbackHandler.OnIdleExit;
					if ((object)basePlayAnimationClip != null)
					{
						num = 13;
						break;
					}
					goto IL_022d;
				}
				case 10:
					((Slate.ActionClip)(basePlayAnimationClip2)).length = (Mathf.Max((1913848805), (num4 - num5 - num6)));
					goto IL_0514;
				case 9:
					num3 = ((Slate.ActionClip)(basePlayAnimationClip)).length;
					goto IL_0588;
				case 8:
					basePlayAnimationClip = ((CutsceneTrack)(actorActionTrack)).AddAction<BasePlayAnimationClip>((1913848805));
					basePlayAnimationClip.animationKey = ((TbMainInterfaceCONST)(tbMainInterfaceCONST)).DisplayInAnim;
					basePlayAnimationClip.autoInactive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_02a9;
				case 16:
					num2 = DisplayVirtualCameraNodeHandler.GetSlotCameraIdleLength((DisplayContext)(context), (DisplayVirtualCameraNode)(flowNode));
					if (num2 > 1913848805)
					{
						num = 1;
						break;
					}
					goto IL_02de;
				case 13:
					{
						((BasePlayAnimationClip)(basePlayAnimationClip)).InitAnimationClip();
						goto IL_022d;
					}
					IL_022d:
					num = 18;
					break;
					IL_0588:
					num7 = num3;
					num = 5;
					break;
					IL_0596:
					num9 = num8;
					num = 15;
					break;
					IL_0087:
					num = 12;
					break;
					IL_02de:
					num = 21;
					break;
					IL_04b2:
					num = 19;
					break;
					IL_0514:
					num = 16;
					break;
					IL_04a6:
					num = 22;
					break;
					IL_02a9:
					num = 3;
					break;
				}
			}
		}

		private unsafe static float GetSlotCameraIdleLength(DisplayContext context, DisplayVirtualCameraNode flowNode)
		{
			if (context != null)
			{
				int num = 3;
				LobbySlotPlan lobbySlotPlan = default;
				LobbySlotPlan.SlotData slotData = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (flowNode.slotIndices.Count == 0)
						{
							break;
						}
						num = 2;
						continue;
					case 1:
						if (!((LobbySlotPlan)(lobbySlotPlan)).TryGetSlot((flowNode.slotIndices[0]), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))))
						{
							return 1913848805;
						}
						num = 4;
						continue;
					default:
						if (flowNode.slotIndices != null)
						{
							num = 0;
							continue;
						}
						break;
					case 2:
						lobbySlotPlan = ((DisplayContext)(context)).GetExtra<LobbySlotPlan>();
						if (lobbySlotPlan != null)
						{
							num = 1;
							continue;
						}
						return 1913848805;
					case 4:
						return slotData.CameraIdleLength;
					}
					break;
				}
			}
			return 1913848805;
		}

		private static bool IsSingleCamera(DisplayContext context)
		{
			object obj;
			if (context == null)
			{
				obj = null;
				goto IL_0068;
			}
			int num = 0;
			goto IL_0008;
			IL_0008:
			LobbySlotPlan lobbySlotPlan = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return lobbySlotPlan.CharacterCount == (1);
				case 3:
					lobbySlotPlan = (LobbySlotPlan)obj2;
					num = ((lobbySlotPlan == null) ? 2 : 1);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			obj = ((DisplayContext)(context)).GetExtra<LobbySlotPlan>();
			goto IL_0068;
			IL_0068:
			obj2 = obj;
			num = 3;
			goto IL_0008;
		}

		private static bool ShouldSkipInAnim(DisplayVirtualCameraNode node, DisplayContext context)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return DisplayVirtualCameraNodeHandler.IsSingleCamera((DisplayContext)(context));
				case 2:
					return (byte)(1) != 0;
				}
				num = (node.skipInAnim ? 2 : 0);
			}
		}

		private static bool ShouldSkipOutAnim(DisplayVirtualCameraNode node, DisplayContext context)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return DisplayVirtualCameraNodeHandler.IsSingleCamera((DisplayContext)(context));
				case 1:
					return (byte)(1) != 0;
				}
				num = ((!node.skipOutAnim) ? 2 : 1);
			}
		}

		private void MuteSayAction(DisplaySlotContext slot, EventDispatcherComponent dispatcher, bool mute)
		{
			if (slot != null)
			{
				switch (0)
				{
				}
				((EventDispatcherComponent)(dispatcher)).Dispatch((new Evt_MuteSayAction
				{
					CharacterID = ((DisplaySlotContext)(slot)).CharacterID,
					Mute = mute
				}));
			}
		}

		private void ResetCameraAnim(DisplayVirtualCameraNode flowNode)
		{
						goto __obf_state_206_default;
			__obf_state_206_2:
				if ((UnityEngine.Object)(flowNode.virtualCamera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_206_1;
			__obf_state_206_3:
				if (!flowNode.needResetVCam)
				{
					return;
				}
				goto __obf_state_206_2;
			__obf_state_206_default:
				if (flowNode.enableCamAnim)
				{
					goto __obf_state_206_3;
				}
				return;
			__obf_state_206_1:
				((Transform)(((UnityEngine.Component)(flowNode.virtualCamera)).transform)).localPosition = (flowNode.CameraAnimParams.originalVCamPosition);
				((Transform)(((UnityEngine.Component)(flowNode.virtualCamera)).transform)).localRotation = (flowNode.CameraAnimParams.originalVCamRotation);
				((Transform)(((Transform)(((UnityEngine.Component)(flowNode.virtualCamera)).transform)).parent)).localPosition = (Vector3.zero);
				((Transform)(((Transform)(((UnityEngine.Component)(flowNode.virtualCamera)).transform)).parent)).localRotation = (Quaternion.identity);
				flowNode.needResetVCam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				flowNode.virtualCamera = null;
				flowNode.CameraAnimParams = null;
				return;


		}

		public override void OnGraphStoped(DisplayVirtualCameraNode flowNode)
		{
			LobbyPostprocessVolumeGate.Stop((Graph)(((Node)(flowNode)).graph));
			((DisplayVirtualCameraNodeHandler)(this)).OnNodeFinish((DisplayVirtualCameraNode)(flowNode));
		}

		private unsafe void OnCutsceneEnd(Flow flow, Cutscene.StopMode stopMode)
		{
			DisplayVirtualCameraNode displayVirtualCameraNode = default;
						goto __obf_state_207_default;
			__obf_state_207_1:
				{
					((DisplayVirtualCameraNodeHandler)(this)).OnNodeFinish((DisplayVirtualCameraNode)(displayVirtualCameraNode));
					FlowOutput output = displayVirtualCameraNode.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((ExprUtility.Xor((410532957), (80950871))));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_207_0:
				if (stopMode == (Cutscene.StopMode)(1))
				{
					return;
				}
				goto __obf_state_207_1;
			__obf_state_207_default:
				displayVirtualCameraNode = ((Flow*)((nint)(&flow)))->node as DisplayVirtualCameraNode;
				if (displayVirtualCameraNode != null)
				{
					goto __obf_state_207_0;
				}
				return;


		}

		private void OnNodeFinish(DisplayVirtualCameraNode flowNode)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			DisplayContext displayContext = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					DisplayCameraIdleHold.Clear((DisplayVirtualCameraNode)(flowNode));
					LobbyAvatarCameraGuideHold.Unregister((DisplayVirtualCameraNode)(flowNode));
					eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(flowNode)).ClientScene()));
					if (displayContext != null)
					{
						num = 1;
						break;
					}
					goto IL_0183;
				case 1:
					{
						DisplayVirtualCameraNodeHandler.RecordIdlePhase((DisplayVirtualCameraNode)(flowNode), (DisplayContext)(displayContext));
						List<int>.Enumerator enumerator = flowNode.slotIndices.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ab:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_008f;
										}
										num = 1;
										continue;
									}
									int current = enumerator.Current;
									DisplaySlotContext displaySlotContext = ((DisplayContext)(displayContext)).GetSlotContext((current));
									((DisplayVirtualCameraNodeHandler)(this)).MuteSayAction((DisplaySlotContext)(displaySlotContext), (EventDispatcherComponent)(eventDispatcherComponent), (((byte)(1))) != 0);
									goto IL_00ab;
									continue;
									end_IL_008f:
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
						num = 5;
						goto IL_0127;
					}
					IL_0183:
					num = 1;
					goto IL_0127;
					IL_0127:
					while (true)
					{
						switch (num)
						{
						case 2:
						{
							((DisplayContext)(displayContext)).ClearPlayingCamera();
							EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
							if (eventDispatcherComponent2 == null)
							{
								eventDispatcherComponent3 = eventDispatcherComponent2;
								num = 3;
							}
							else
							{
								eventDispatcherComponent3 = eventDispatcherComponent2;
								num = 0;
							}
							continue;
						}
						case 4:
							if (((DisplayContext)(displayContext)).PlayingCameraIndex == flowNode.cameraSlotIndex)
							{
								num = 2;
								continue;
							}
							break;
						case 3:
							break;
						case 0:
							((EventDispatcherComponent)(eventDispatcherComponent3)).FireEvent((default));
							break;
						default:
							if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
							{
								num = 4;
								continue;
							}
							break;
						case 1:
						{
							((DisplayVirtualCameraNodeHandler)(this)).UnRegisterEvents((DisplayVirtualCameraNode)(flowNode));
							((DisplayVirtualCameraNodeHandler)(this)).RecycleCutsceneObjs((DisplayVirtualCameraNode)(flowNode));
							int num2 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((ExprUtility.Multiply((-582602053), (-804184093))));
							((FlowNode)(flowNode)).prepared = (((byte)num2)) != 0;
							TraceRt.ViewExit();
							return;
						}
						}
						break;
					}
					goto IL_0183;
				}
			}
		}

		private void RecycleCutsceneObjs(DisplayVirtualCameraNode flowNode)
		{
			DisplayContext displayContext = default;
			DisplayCameraContext displayCameraContext = default;
						goto __obf_state_208_default;
			__obf_state_208_1:
				displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(flowNode)).ClientScene()));
				if (displayContext != null)
				{
					goto __obf_state_208_0;
				}
				goto IL_00fd;
			__obf_state_208_0:
				displayCameraContext = ((DisplayContext)(displayContext)).GetCameraContext((flowNode.cameraSlotIndex));
				if (displayCameraContext != null)
				{
					goto __obf_state_208_4;
				}
				goto IL_00fd;
			__obf_state_208_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_208_1;
				}
				goto IL_0026;
			__obf_state_208_3:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).ClearOnStopEvent();
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).Stop();
				DialogueManager.DestroyCutscene((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene));
				((CutsceneNodeBase)(flowNode)).cutscene = (Cutscene)(null);
				flowNode.stationTemplate = null;
				goto IL_0026;
			__obf_state_208_4:
				((DisplayCameraContext)(displayCameraContext)).Cutscene = (Cutscene)(null);
				goto IL_00fd;
			__obf_state_208_5:
				{
					((DisplayVirtualCameraNodeHandler)(this)).ResetCameraAnim((DisplayVirtualCameraNode)(flowNode));
					return;
				}
			IL_0026:
				goto __obf_state_208_5;
			IL_00fd:
				goto __obf_state_208_3;


		}

		private void RegisterEvents(DisplayVirtualCameraNode node)
		{
						goto __obf_state_209_default;
			__obf_state_209_default:
				if (YIUIComponent.EventDispatcher != null)
				{
					goto __obf_state_209_2;
				}
				return;
			__obf_state_209_0:
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<DisplayCameraJumpEvent>)(new Action<DisplayCameraJumpEvent>(node.OnJump)), (((byte)(0))) != 0);
				return;
			__obf_state_209_2:
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(node.OnEvent)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<DisplayCameraStopEvent>)(new Action<DisplayCameraStopEvent>(node.OnStop)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<DisplayCameraSettleEvent>)(new Action<DisplayCameraSettleEvent>(node.OnSettle)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (node.allowJump)
				{
					goto __obf_state_209_0;
				}
				return;


		}

		private void UnRegisterEvents(DisplayVirtualCameraNode node)
		{
			if (node == null)
			{
				return;
			}
						goto __obf_state_210_default;
			__obf_state_210_default:
				if (YIUIComponent.EventDispatcher != null)
				{
					goto __obf_state_210_2;
				}
				return;
			__obf_state_210_2:
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(node.OnEvent)));
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<DisplayCameraStopEvent>)(new Action<DisplayCameraStopEvent>(node.OnStop)));
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<DisplayCameraSettleEvent>)(new Action<DisplayCameraSettleEvent>(node.OnSettle)));
				if (node.allowJump)
				{
					goto __obf_state_210_1;
				}
				return;
			__obf_state_210_1:
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<DisplayCameraJumpEvent>)(new Action<DisplayCameraJumpEvent>(node.OnJump)));
				return;


		}

		public void OnStop(DisplayVirtualCameraNode node, DisplayCameraStopEvent evt)
		{
			if (node == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((DisplayVirtualCameraNodeHandler)(this)).OnNodeFinish((DisplayVirtualCameraNode)(node));
					return;
				}
				num = 1;
			}
		}

		public void OnSettle(DisplayVirtualCameraNode node, DisplayCameraSettleEvent evt)
		{
			if (node == null)
			{
				return;
			}
						goto __obf_state_211_default;
			__obf_state_211_default:
				if (!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_211_4;
				}
				return;
			__obf_state_211_3:
				if (!node.enableCamAnim)
				{
					return;
				}
				goto __obf_state_211_2;
			__obf_state_211_4:
				if (!(UnityEngine.Object)(node.virtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_211_3;
				}
				return;
			__obf_state_211_2:
				if (!node.needResetVCam)
				{
					return;
				}
				goto __obf_state_211_0;
			__obf_state_211_0:
				((ETTask)(DisplayVirtualCameraNodeHandler.SettleAsync((DisplayVirtualCameraNode)(node), (evt.Duration)))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<SettleAsync>d__32))]
		private unsafe static ETTask SettleAsync(DisplayVirtualCameraNode node, float duration)
		{
			<SettleAsync>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.node = node;
			obj.duration = duration;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayVirtualCameraNodeHandler.<SettleAsync>d__32*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnJump(DisplayVirtualCameraNode node, DisplayCameraJumpEvent evt)
		{
			if (node == null)
			{
				return;
			}
			int num = 8;
			Flow cachedFlow = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).isActive)
					{
						num = 9;
						break;
					}
					return;
				case 2:
					num = ((!DisplayCameraJumpRouter.HasJumpTarget((DisplayVirtualCameraNode)(node), (evt.TargetSlotIndex))) ? 1 : 6);
					break;
				case 6:
					DisplayCameraJumpRouter.PendingTargetSlotIndex = evt.TargetSlotIndex;
					cachedFlow = node.cachedFlow;
					((DisplayVirtualCameraNodeHandler)(this)).OnNodeFinish((DisplayVirtualCameraNode)(node));
					if (node.jumpOutput != null)
					{
						num = 4;
						break;
					}
					return;
				case 9:
					if (node.slotIndices != null)
					{
						num = 0;
						break;
					}
					goto IL_0176;
				case 3:
					Log.Info((string)(ZString.Format((string)("[AvatarCamHold] 扣住中，拦截镜头跳转 目标槽位:{0}"), (evt.TargetSlotIndex))));
					return;
				case 0:
					if (node.slotIndices.Contains(evt.TargetSlotIndex))
					{
						return;
					}
					goto IL_0176;
				default:
					if (!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 4:
				{
					FlowOutput jumpOutput = node.jumpOutput;
					Flow flow = cachedFlow;
					TraceRt.ViewEnter((ExprUtility.Add((-564922784), (951281351))));
					((FlowOutput)(jumpOutput)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				case 7:
					num = ((!node.guideHolding) ? 2 : 3);
					break;
				case 1:
					{
						Log.Warning((string)(ZString.Format((string)("[DisplayCameraJump]目标槽位 {0} 没有可跳转的镜头节点，忽略本次跳转"), (evt.TargetSlotIndex))));
						return;
					}
					IL_0176:
					num = 7;
					break;
				}
			}
		}

		public void OnEvent(DisplayVirtualCameraNode flowNode, DisplayEvent displayEvent)
		{
			int num = 2;
			DisplayEventType eventType = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((FlowNode)(flowNode)).isPreparing)
					{
						return;
					}
					num = 1;
					break;
				default:
					eventType = displayEvent.EventType;
					if (eventType != (DisplayEventType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_0048;
				case 7:
					if (!DisplayVirtualCameraNodeHandler.IsFocusSlotEvent((DisplayVirtualCameraNode)(flowNode), (displayEvent)))
					{
						return;
					}
					num = 5;
					break;
				case 5:
					num = ((eventType == (DisplayEventType)(1)) ? 0 : 6);
					break;
				case 4:
					if (eventType != (DisplayEventType)2)
					{
						return;
					}
					goto IL_0048;
				case 0:
					DisplayCameraIdleHold.Hold((DisplayVirtualCameraNode)(flowNode), (EDisplayCameraHoldSource)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)("PlayShowStart"));
					return;
				case 1:
					if (!flowNode.enableCamAnim)
					{
						return;
					}
					num = 7;
					break;
				case 6:
					{
						bool flag = DisplayVirtualCameraNodeHandler.IsSingleCamera((DisplayContext)(DisplayUtility.GetActiveContext((Scene)(((Node)(flowNode)).ClientScene()))));
						DisplayCameraIdleHold.Release((DisplayVirtualCameraNode)(flowNode), (EDisplayCameraHoldSource)(1), ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (string)("PlayShowEnd"));
						return;
					}
					IL_0048:
					if (flowNode != null)
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}

		private static bool IsFocusSlotEvent(DisplayVirtualCameraNode node, DisplayEvent displayEvent)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (displayEvent.SlotIndices != null)
					{
						num = 2;
						break;
					}
					goto IL_001e;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (node.slotIndices != null)
					{
						num = 1;
						break;
					}
					goto IL_001e;
				case 2:
					{
						List<int>.Enumerator enumerator = displayEvent.SlotIndices.GetEnumerator();
						try
						{
							while (true)
							{
								IL_008f:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_007b;
										}
										num = 1;
										continue;
									case 0:
										return (byte)(1) != 0;
									}
									int current = enumerator.Current;
									if (node.slotIndices.Contains(current))
									{
										num = 0;
										continue;
									}
									goto IL_008f;
									continue;
									end_IL_007b:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_001e:
					num = 0;
					break;
				}
			}
		}
	}
}
