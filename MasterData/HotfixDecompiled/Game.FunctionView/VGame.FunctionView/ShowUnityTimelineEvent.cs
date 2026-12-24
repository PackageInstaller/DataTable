namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ShowUnityTimelineEvent : EventWithRes<Evt_PlayUnityTimeline>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_PlayUnityTimeline a;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 3;
						goto IL_0847;
					}
					num2 = 2;
					GlobalVolumeController globalVolumeController = default;
					List<int> list = default;
					int num4 = default;
					BattleWorldTeam battleWorldTeam = default;
					int num8 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					UnitView unitView4 = default;
					BattleWorldTeam battleWorldTeam2 = default;
					int num9 = default;
					int num7 = default;
					GameObjectComponent gameObjectComponent2 = default;
					int num10 = default;
					int num5 = default;
					int num3 = default;
					object obj6 = default;
					int num6 = default;
					GameObjectComponent gameObjectComponent = default;
					object obj4 = default;
					object obj2 = default;
					CharMaterialController charMaterialController = default;
					FxInfo fxInfo = default;
					UnitView unitView2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							globalVolumeController = GlobalVolumeController.Instance;
							num2 = ((!(UnityEngine.Object)(globalVolumeController) == (UnityEngine.Object)(null)) ? 3 : 0);
							continue;
						case 3:
						{
							TimelineAsset timelineAsset = AssetCache.GetCachedAssetAutoLoad<TimelineAsset>((string)(a.AssetPath));
							((VolumeControllerBase)(globalVolumeController)).PlayTimeline((TimelineAsset)(timelineAsset));
							goto IL_08b9;
						}
						default:
							num2 = (a.IsCharacter ? 4 : 1);
							continue;
						case 0:
							Log.Error((string)("GlobalVolumeController 未找到"));
							goto end_IL_002d;
						case 4:
							{
								VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
								try
								{
									num2 = 21;
									while (true)
									{
										object obj5;
										switch (num2)
										{
										case 26:
											num2 = ((num4 < battleWorldTeam.MemberCount) ? 4 : 19);
											continue;
										case 4:
										{
											num8 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num4));
											UnitView unitView3 = UnitViewRegistry.ViewOf((num8));
											if (unitView3 == null)
											{
												unitView4 = unitView3;
												num2 = 11;
											}
											else
											{
												unitView4 = unitView3;
												num2 = 20;
											}
											continue;
										}
										case 12:
											battleWorldTeam2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num9));
											num7 = 0;
											goto IL_017b;
										case 1:
											if (((GameObjectComponent)(gameObjectComponent2)).IsLogicActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
											{
												num2 = 16;
												continue;
											}
											goto IL_020e;
										case 22:
											num7 = ExprUtility.Add((num7), (1));
											goto IL_017b;
										case 15:
											num10 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num5)).TeamId));
											if (num10 != 0)
											{
												num2 = 27;
												continue;
											}
											goto IL_04e2;
										case 8:
											if (num5 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
											{
												goto IL_051e;
											}
											num2 = 15;
											continue;
										case 27:
											list.Add(num10);
											goto IL_04e2;
										case 18:
											if (num9 < ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
											{
												num2 = 12;
												continue;
											}
											goto IL_051e;
										case 2:
											num2 = ((num7 < battleWorldTeam2.MemberCount) ? 23 : 5);
											continue;
										case 10:
											if (num3 < ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
											{
												num2 = 14;
												continue;
											}
											goto IL_051e;
										case 3:
											gameObjectComponent2 = (GameObjectComponent)obj6;
											if (gameObjectComponent2 != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_020e;
										case 13:
											list.Add(a.UnitId);
											goto IL_051e;
										case 25:
											num3 = 0;
											goto IL_0533;
										case 7:
											num9 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_03b3;
										case 11:
											obj5 = null;
											goto IL_05cf;
										case 17:
											list.Add(num6);
											goto IL_0348;
										case 0:
											num5 += 1;
											goto IL_0557;
										case 16:
											list.Add(num8);
											goto IL_020e;
										case 24:
											num4 += 1;
											goto IL_045c;
										case 9:
											if (a.UnitId != 0)
											{
												num2 = 13;
												continue;
											}
											goto IL_051e;
										default:
										{
											Scene scene = this.scene;
											TraceRt.ViewEnter((330696049));
											BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
											TraceRt.ViewExit();
											battleWorldSnapshot = battleWorldSnapshot2;
											switch (a.AttachType)
											{
											case eTimelineAttachType.AllActive:
												if (battleWorldSnapshot != null)
												{
													num2 = 25;
													continue;
												}
												break;
											case eTimelineAttachType.AllUnit:
												if (battleWorldSnapshot != null)
												{
													num2 = 7;
													continue;
												}
												break;
											case eTimelineAttachType.OwnerUnit:
												num2 = 9;
												continue;
											case eTimelineAttachType.AllCurMain:
												if (battleWorldSnapshot != null)
												{
													num2 = 28;
													continue;
												}
												break;
											}
											goto IL_051e;
										}
										case 20:
											obj5 = ((Entity)(unitView4)).GetComponent<GameObjectComponent>();
											goto IL_05cf;
										case 5:
											num9 += 1;
											goto IL_03b3;
										case 23:
											num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam2)), (num7));
											if (num6 != 0)
											{
												num2 = 17;
												continue;
											}
											goto IL_0348;
										case 19:
											num3 += 1;
											goto IL_0533;
										case 28:
											num5 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_0557;
										case 14:
											battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3));
											num4 = 0;
											goto IL_045c;
										case 6:
											{
												List<int>.Enumerator enumerator = list.GetEnumerator();
												try
												{
													while (true)
													{
														IL_061f:
														num2 = 8;
														while (true)
														{
															object obj3;
															object obj;
															switch (num2)
															{
															case 8:
																if (!enumerator.MoveNext())
																{
																	goto end_IL_05ef;
																}
																num2 = 1;
																continue;
															case 4:
																obj3 = ((GameObjectComponent)(gameObjectComponent)).GameObject;
																goto IL_0797;
															case 2:
																obj = null;
																goto IL_0789;
															case 5:
																if (!(UnityEngine.Object)(obj4) == (UnityEngine.Object)(null))
																{
																	num2 = 0;
																	continue;
																}
																break;
															case 6:
																gameObjectComponent = (GameObjectComponent)obj2;
																if (gameObjectComponent != null)
																{
																	num2 = 4;
																	continue;
																}
																obj3 = null;
																goto IL_0797;
															case 7:
																((CharMaterialController)(charMaterialController)).PlayEffectWithTimeline((GameObject)(fxInfo.go), (string)(fxInfo.path), (System.Action)(null), (DirectorUpdateMode)(1));
																break;
															case 3:
																obj = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
																goto IL_0789;
															case 0:
																fxInfo = new FxInfo
																{
																	path = a.AssetPath,
																	target = ((GameObject)(((GameObjectComponent)(gameObjectComponent)).GameObject)).transform
																};
																((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StartEffect((FxInfo)(fxInfo));
																charMaterialController = ((GameObject)(((GameObjectComponent)(gameObjectComponent)).GameObject)).GetComponentInChildren<CharMaterialController>();
																if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
																{
																	num2 = 7;
																	continue;
																}
																break;
															default:
																{
																	UnitView unitView = UnitViewRegistry.ViewOf((enumerator.Current));
																	if (unitView == null)
																	{
																		unitView2 = unitView;
																		num2 = 2;
																	}
																	else
																	{
																		unitView2 = unitView;
																		num2 = 3;
																	}
																	continue;
																}
																IL_0789:
																obj2 = obj;
																num2 = 6;
																continue;
																IL_0797:
																obj4 = obj3;
																num2 = 5;
																continue;
															}
															goto IL_061f;
															continue;
															end_IL_05ef:
															break;
														}
														break;
													}
												}
												finally
												{
													num2 = 1;
													while (true)
													{
														switch (num2)
														{
														default:
															if (num < 0)
															{
																goto IL_07c8;
															}
															break;
														case 0:
															((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
															break;
														}
														break;
														IL_07c8:
														num2 = 0;
													}
												}
												break;
											}
											IL_04e2:
											num2 = 0;
											continue;
											IL_045c:
											num2 = 26;
											continue;
											IL_0557:
											num2 = 8;
											continue;
											IL_0348:
											num2 = 22;
											continue;
											IL_05cf:
											obj6 = obj5;
											num2 = 3;
											continue;
											IL_03b3:
											num2 = 18;
											continue;
											IL_0533:
											num2 = 10;
											continue;
											IL_020e:
											num2 = 24;
											continue;
											IL_051e:
											num2 = 6;
											continue;
											IL_017b:
											num2 = 2;
											continue;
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
												goto IL_0836;
											}
											break;
										case 1:
											((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0836:
										num2 = 1;
									}
								}
								goto IL_08b9;
							}
							IL_08b9:
							num2 = 2;
							break;
						}
						goto IL_0847;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0847:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_08c2;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_08c2;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_08c2:
							num2 = 1;
							continue;
						}
						break;
					}
					end_IL_0024:;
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

		protected override bool IsEventLoaderPinned => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected override void GetDependentRes(Scene scene, Evt_PlayUnityTimeline evt, List<string> lstRes)
		{
			Evt_PlayUnityTimeline evt_PlayUnityTimeline = evt;
			TraceRt.ViewEnter((327518499));
			((EventWithRes<Evt_PlayUnityTimeline>)(this)).GetDependentRes((Scene)(scene), (evt_PlayUnityTimeline), (List<string>)(lstRes));
			TraceRt.ViewExit();
			lstRes.Add(evt.AssetPath);
		}

		[AsyncStateMachine(typeof(<Run>d__3))]
		protected unsafe override ETTask Run(Scene scene, Evt_PlayUnityTimeline a)
		{
			<Run>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowUnityTimelineEvent.<Run>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
