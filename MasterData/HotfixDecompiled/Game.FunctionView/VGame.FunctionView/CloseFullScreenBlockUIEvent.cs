namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class CloseFullScreenBlockUIEvent : AAsyncEvent<Evt_CloseFullScreenBlockUI>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_CloseFullScreenBlockUI evt;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 0;
					YIUIComponent yIUIComponent = default;
					UILoadingComponent uILoadingComponent = default;
					object obj2 = default;
					string text = default;
					List<string> value = default;
					string current2 = default;
					string current = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 2:
							obj = ((YIUIComponent)(yIUIComponent)).GetUIComponent<UILoadingComponent>();
							goto IL_00f5;
						case 3:
							uILoadingComponent = (UILoadingComponent)obj2;
							if (uILoadingComponent != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_00bf;
						case 4:
							obj = null;
							goto IL_00f5;
						default:
						{
							Log.LogInfo((string)("CloseFullScreenBlockUIEvent"));
							text = null;
							YIUIComponent instance = YIUIComponent.Instance;
							if (instance == null)
							{
								yIUIComponent = instance;
								num2 = 4;
							}
							else
							{
								yIUIComponent = instance;
								num2 = 2;
							}
							continue;
						}
						case 5:
							if (evt.CloseLayer == (EUILayer)8)
							{
								num2 = 1;
								continue;
							}
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (FullScreenUI.TryGetValue(evt.CloseLayer, out value))
									{
										goto IL_0302;
									}
									break;
								case 1:
								{
									List<string>.Enumerator enumerator2 = value.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0382:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												default:
													current2 = enumerator2.Current;
													if (!(current2 == text))
													{
														num2 = 1;
														continue;
													}
													break;
												case 0:
													if (enumerator2.MoveNext())
													{
														num2 = 2;
														continue;
													}
													goto end_IL_0344;
												case 1:
												{
													Log.Info((string)(ZString.Format((string)("CloseFullScreenBlockUIEvent CloseUI: {0}"), (string)(current2))));
													ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
													Scene clientScene2 = YIUIComponent.ClientScene;
													Evt_CloseUIPanel evt_CloseUIPanel2 = new Evt_CloseUIPanel
													{
														PanelName = current2
													};
													TraceRt.ViewEnter((531025155));
													((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CloseUIPanel2));
													TraceRt.ViewExit();
													break;
												}
												}
												goto IL_0382;
												continue;
												end_IL_0344:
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
													goto IL_043a;
												}
												break;
											case 1:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_043a:
											num2 = 1;
										}
									}
									break;
								}
								}
								break;
								IL_0302:
								num2 = 1;
							}
							break;
						case 6:
							text = ((UILoadingComponent)(uILoadingComponent)).GetCurLoadingPanelName();
							goto IL_00bf;
						case 1:
							{
								Dictionary<EUILayer, List<string>>.Enumerator enumerator = FullScreenUI.GetEnumerator();
								try
								{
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
											switch (0)
											{
											}
											List<string>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator();
											try
											{
												while (true)
												{
													IL_01de:
													num2 = 1;
													while (true)
													{
														switch (num2)
														{
														case 0:
														{
															Log.Info((string)(ZString.Format((string)("CloseFullScreenBlockUIEvent CloseUI: {0}"), (string)(current))));
															ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
															Scene clientScene = YIUIComponent.ClientScene;
															Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
															{
																PanelName = current
															};
															TraceRt.ViewEnter((ExprUtility.Multiply((-1750304327), (1475725079))));
															((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
															TraceRt.ViewExit();
															break;
														}
														case 1:
															if (enumerator2.MoveNext())
															{
																num2 = 2;
																continue;
															}
															goto end_IL_0155;
														default:
															current = enumerator2.Current;
															if (!(current == text))
															{
																num2 = 0;
																continue;
															}
															break;
														}
														goto IL_01de;
														continue;
														end_IL_0155:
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
													case 1:
														((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
														break;
													default:
														if (num < 0)
														{
															num2 = 1;
															continue;
														}
														break;
													}
													break;
												}
											}
											continue;
										}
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
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < 0)
											{
												num2 = 0;
												continue;
											}
											break;
										}
										break;
									}
								}
								break;
							}
							IL_00f5:
							obj2 = obj;
							num2 = 3;
							continue;
							IL_00bf:
							num2 = 5;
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

		public static Dictionary<EUILayer, List<string>> FullScreenUI = new Dictionary<EUILayer, List<string>>
		{
			{
				(EUILayer)5,
				new List<string> { "BottomBackgroundPanel" }
			},
			{
				(EUILayer)ExprUtility.Multiply((-1691519837), (0)),
				new List<string> { "ScreenTransitionPanel", "PureWhitePanel" }
			}
		};

		[AsyncStateMachine(typeof(<Run>d__1))]
		protected unsafe override ETTask Run(Scene scene, Evt_CloseFullScreenBlockUI evt)
		{
			<Run>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CloseFullScreenBlockUIEvent.<Run>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
