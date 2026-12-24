namespace VGame.FunctionView
{
	public class DisplayCameraNodeHandler : CutsceneNodeBaseHandler<DisplayCameraNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public DisplayCameraNode node;

			public Flow flow;

			internal void <ExecAsync>b__0(Cutscene.StopMode stopMode)
			{
				int num = 1;
				DisplayCameraNode displayCameraNode3 = default;
				DisplayContext displayContext = default;
				DisplayCameraNode displayCameraNode = default;
				object obj = default;
				while (true)
				{
					DisplayCameraNode displayCameraNode4;
					object obj2;
					switch (num)
					{
					case 3:
						displayCameraNode4 = displayCameraNode3;
						obj2 = null;
						goto IL_009e;
					default:
						if (stopMode == (Cutscene.StopMode)(1))
						{
							return;
						}
						num = 2;
						break;
					case 4:
						displayCameraNode4 = displayCameraNode3;
						obj2 = ((DisplayContext)(displayContext)).GetCameraContext((node.cameraSlotIndex));
						goto IL_009e;
					case 2:
					{
						displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
						DisplayCameraNode displayCameraNode2 = node;
						if (displayContext == null)
						{
							displayCameraNode3 = displayCameraNode2;
							num = 3;
						}
						else
						{
							displayCameraNode3 = displayCameraNode2;
							num = 4;
						}
						break;
					}
					case 0:
						{
							DisplayCameraNodeHandler.DestroyCutscene((DisplayCameraNode)(displayCameraNode), (DisplayCameraContext)(obj));
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((132421961));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							return;
						}
						IL_009e:
						obj = obj2;
						displayCameraNode = displayCameraNode4;
						num = 0;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DisplayCameraNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 1);
					ETTask eTTask = default;
					<>c__DisplayClass3_0 obj = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
						{
							FlowOutput output = obj.node.output;
							Flow flow = obj.flow;
							TraceRt.ViewEnter((327802425));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							break;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0178;
						case 6:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0178;
						case 4:
							if (!((FlowNode)(obj.node)).isPreparing)
							{
								num2 = 7;
								continue;
							}
							goto IL_0148;
						default:
							obj = new <>c__DisplayClass3_0();
							obj.node = node;
							obj.flow = this.flow;
							num2 = ((!(UnityEngine.Object)(((CutsceneNodeBase)(obj.node)).cutscene) == (UnityEngine.Object)(null)) ? 4 : 2);
							continue;
						case 7:
							((Cutscene)(((CutsceneNodeBase)(obj.node)).cutscene)).Play((-406687305), (Action<Cutscene.StopMode>)(new Action<Cutscene.StopMode>(obj.<ExecAsync>b__0)));
							goto IL_0148;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0178:
							num2 = 3;
							continue;
							IL_0148:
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
					<>1__state = -2;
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
		private struct <Prepare>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DisplayCameraNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 10 : 28);
					DisplayContext displayContext2 = default;
					CCameraTransTrack cCameraTransTrack = default;
					DisplayCameraContext displayCameraContext = default;
					CSingleCameraTransClip cSingleCameraTransClip = default;
					ETTask eTTask = default;
					CSingleCameraTransClip cSingleCameraTransClip3 = default;
					object obj2 = default;
					CSingleCameraTransClip cSingleCameraTransClip4 = default;
					int camID = default;
					while (true)
					{
						object obj;
						CSingleCameraTransClip cSingleCameraTransClip2;
						int num4;
						switch (num2)
						{
						case 7:
							obj = ((DisplayContext)(displayContext2)).GetCameraContext((node.cameraSlotIndex));
							goto IL_0630;
						case 26:
							cCameraTransTrack.CamTemplateID = ((DisplayCameraContext)(displayCameraContext)).StationTemplateID;
							if ((UnityEngine.Object)(cSingleCameraTransClip) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							goto IL_015d;
						case 28:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0520;
						case 0:
						{
							CSingleCameraTransClip cSingleCameraTransClip5 = cSingleCameraTransClip;
							if (((DisplayCameraContext)(displayCameraContext)).CamID <= 0)
							{
								cSingleCameraTransClip3 = cSingleCameraTransClip5;
								num2 = 12;
							}
							else
							{
								cSingleCameraTransClip3 = cSingleCameraTransClip5;
								num2 = 8;
							}
							continue;
						}
						case 12:
							cSingleCameraTransClip2 = cSingleCameraTransClip3;
							num4 = ExprUtility.Add((((DisplayCameraContext)(displayCameraContext)).StationTemplateID), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_065a;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_0117;
						case 13:
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 19;
								continue;
							}
							goto IL_01b2;
						case 16:
							obj = null;
							goto IL_0630;
						case 17:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_0520;
						case 23:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							cSingleCameraTransClip2 = cSingleCameraTransClip3;
							num4 = ((DisplayCameraContext)(displayCameraContext)).CamID;
							goto IL_065a;
						case 20:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 21:
						{
							FlowOutput output2 = node.output;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((172361607));
							((FlowOutput)(output2)).Call((flow2));
							TraceRt.ViewExit();
							goto IL_0340;
						}
						case 27:
							flag = (byte)(0) != 0;
							break;
						case 25:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05b0;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 25 : 17);
							continue;
						case 18:
							displayCameraContext = (DisplayCameraContext)obj2;
							num2 = ((displayCameraContext == null) ? 13 : 14);
							continue;
						case 24:
							((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).defaultWrapMode = (Cutscene.WrapMode)((int)node.wrapMode);
							if (((FlowNode)(node)).isPreparing)
							{
								num2 = 1;
								continue;
							}
							goto IL_0117;
						case 6:
							flag = (byte)(1) != 0;
							break;
						case 9:
							((CutsceneNodeBase)(node)).cutscene = (Cutscene)(DialogueUtil.InstantiateManagedCutscene((CutsceneNodeBase)(node), (string)("Display/DisplayCamera.prefab")));
							((DisplayCameraContext)(displayCameraContext)).Cutscene = (Cutscene)(((CutsceneNodeBase)(node)).cutscene);
							if (DisplayCameraNodeHandler.TryGetCameraTrack((Cutscene)(((CutsceneNodeBase)(node)).cutscene), out *(CCameraTransTrack*)((UIntPtr)(&cCameraTransTrack)), out *(CSingleCameraTransClip*)((UIntPtr)(&cSingleCameraTransClip))))
							{
								num2 = 26;
								continue;
							}
							goto IL_015d;
						case 15:
							cSingleCameraTransClip4.CamID = camID;
							cSingleCameraTransClip.RebindWithFirstActor = (byte)(0) != 0;
							cSingleCameraTransClip.TargetTag = DisplayCameraNodeHandler.BuildTargetTag((List<int>)(node.slotIndices));
							goto IL_015d;
						case 19:
						{
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((498703311));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							goto IL_01b2;
						}
						case 1:
							eTTask = ((ETTask)(((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Prepare((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_05b0;
						case 11:
						{
							((ETTask)(eTTask)).GetResult();
							DisplayContext displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
							if (displayContext == null)
							{
								displayContext2 = displayContext;
								num2 = 16;
							}
							else
							{
								displayContext2 = displayContext;
								num2 = 7;
							}
							continue;
						}
						case 14:
							num2 = ((UnityEngine.Object)(DialogueUtil.GetPreloadedAsset<GameObject>((string)("Display/DisplayCamera.prefab"))) == (UnityEngine.Object)(null) ? 5 : 4);
							continue;
						case 4:
							num2 = ((!((FlowNode)(node)).prepared) ? 9 : 6);
							continue;
						case 5:
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 21;
								continue;
							}
							goto IL_0340;
						case 22:
							{
								DisplayCameraNode displayCameraNode = node;
								int num3 = 1;
								TraceRt.ViewEnter((ExprUtility.Multiply((1743679395), (237316864))));
								((FlowNode)(displayCameraNode)).prepared = (((byte)num3)) != 0;
								TraceRt.ViewExit();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0630:
							obj2 = obj;
							num2 = 18;
							continue;
							IL_01b2:
							num2 = 20;
							continue;
							IL_0117:
							num2 = 22;
							continue;
							IL_065a:
							camID = num4;
							cSingleCameraTransClip4 = cSingleCameraTransClip2;
							num2 = 15;
							continue;
							IL_015d:
							num2 = 24;
							continue;
							IL_0520:
							num2 = 11;
							continue;
							IL_05b0:
							num2 = 2;
							continue;
							IL_0340:
							num2 = 27;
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

		public override void OnNodePreload(DisplayCameraNode node, List<string> lstRes)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					lstRes.Add("Display/DisplayCamera.prefab");
					return;
				}
				((CutsceneNodeBaseHandler<DisplayCameraNode>)(this)).OnNodePreload((DisplayCameraNode)(node), (List<string>)(lstRes));
				if (!lstRes.Contains("Display/DisplayCamera.prefab"))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public override CutsceneResourceManifest GetCutsceneDependencies(DisplayCameraNode node, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			int num = 1;
			CutsceneResourceManifest result;
			Cutscene cutscene = default;
			object obj2 = default;
			GameObject gameObject = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					result = CutsceneNodeBaseHandler<DisplayCameraNode>.CollectCutsceneManifest((CutsceneNodeBase)(node), (Cutscene)(cutscene), (List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
					break;
				case 3:
					cutscene = (Cutscene)obj2;
					result = null;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					obj = ((GameObject)(gameObject)).GetComponent<Cutscene>();
					goto IL_0096;
				default:
					{
						gameObject = AssetCache.GetCacheObject((string)("Display/DisplayCamera.prefab")).obj as GameObject;
						if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
						{
							obj = null;
							goto IL_0096;
						}
						num = 2;
						continue;
					}
					IL_0096:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			return result;
		}

		[AsyncStateMachine(typeof(<Prepare>d__2))]
		public unsafe override ETTask<bool> Prepare(Flow flow, DisplayCameraNode node)
		{
			<Prepare>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayCameraNodeHandler.<Prepare>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, DisplayCameraNode node)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayCameraNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnGraphStoped(DisplayCameraNode node)
		{
			int num = 2;
			DisplayCameraNode displayCameraNode3 = default;
			DisplayContext displayContext = default;
			DisplayCameraNode displayCameraNode = default;
			object obj = default;
			while (true)
			{
				DisplayCameraNode displayCameraNode2;
				object obj2;
				switch (num)
				{
				case 1:
					displayCameraNode2 = displayCameraNode3;
					obj2 = ((DisplayContext)(displayContext)).GetCameraContext((node.cameraSlotIndex));
					goto IL_006c;
				case 3:
					displayCameraNode2 = displayCameraNode3;
					obj2 = null;
					goto IL_006c;
				case 0:
					{
						DisplayCameraNodeHandler.DestroyCutscene((DisplayCameraNode)(displayCameraNode), (DisplayCameraContext)(obj));
						return;
					}
					IL_006c:
					obj = obj2;
					displayCameraNode = displayCameraNode2;
					num = 0;
					continue;
				}
				displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
				if (displayContext == null)
				{
					displayCameraNode3 = node;
					num = 3;
				}
				else
				{
					displayCameraNode3 = node;
					num = 1;
				}
			}
		}

		private unsafe static string BuildTargetTag(List<int> slotIndices)
		{
			if (slotIndices != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							switch (0)
							{
							default:
							{
								List<int>.Enumerator enumerator = slotIndices.GetEnumerator();
								try
								{
									while (true)
									{
										IL_008c:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_0079;
											}
											int current = enumerator.Current;
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Add((65), (current)))));
											goto IL_008c;
											continue;
											end_IL_0079:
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
									_ => utf16ValueStringBuilder.ToString(), 
								};
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
					if (slotIndices.Count == 0)
					{
						break;
					}
					num = 0;
				}
			}
			return string.Empty;
		}

		private static bool TryGetCameraTrack(Cutscene cutscene, out CCameraTransTrack track, out CSingleCameraTransClip clip)
		{
			switch (0)
			{
			default:
			{
				track = null;
				clip = null;
				List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
				try
				{
					Slate.DirectorGroup directorGroup = default;
					CCameraTransTrack cCameraTransTrack = default;
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							int num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									directorGroup = enumerator.Current as Slate.DirectorGroup;
									if ((object)directorGroup != null)
									{
										goto IL_006c;
									}
									break;
								case 1:
								{
									List<CutsceneTrack>.Enumerator enumerator2 = ((CutsceneGroup)(directorGroup)).tracks.GetEnumerator();
									try
									{
										while (true)
										{
											IL_00e3:
											num = 2;
											while (true)
											{
												switch (num)
												{
												case 2:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_008f;
													}
													num = 0;
													continue;
												case 1:
													track = cCameraTransTrack;
													clip = ((CCameraTransTrack)(cCameraTransTrack)).FindFirstCameraTransClip();
													return (byte)(1) != 0;
												}
												cCameraTransTrack = enumerator2.Current as CCameraTransTrack;
												if ((object)cCameraTransTrack != null)
												{
													num = 1;
													continue;
												}
												goto IL_00e3;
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									break;
								}
								}
								break;
								IL_006c:
								num = 1;
							}
							continue;
						}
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
			}
		}

		private static void DestroyCutscene(DisplayCameraNode node, DisplayCameraContext camCtx)
		{
						goto __obf_state_188_default;
			__obf_state_188_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
				{
					return;
				}
				if (camCtx != null)
				{
					goto __obf_state_188_2;
				}
				goto IL_0058;
			__obf_state_188_2:
				((DisplayCameraContext)(camCtx)).Cutscene = (Cutscene)(null);
				goto IL_0058;
			__obf_state_188_0:
				{
					((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).ClearOnStopEvent();
					((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Stop();
					DialogueManager.DestroyCutscene((Cutscene)(((CutsceneNodeBase)(node)).cutscene));
					((CutsceneNodeBase)(node)).cutscene = (Cutscene)(null);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((535212839));
					((FlowNode)(node)).prepared = (((byte)num2)) != 0;
					TraceRt.ViewExit();
					return;
				}
			IL_0058:
				goto __obf_state_188_0;


		}
	}
}
