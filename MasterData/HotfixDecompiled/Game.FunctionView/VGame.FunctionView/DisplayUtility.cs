namespace VGame.FunctionView
{
	public static class DisplayUtility
	{
		private static int _mainCutsceneAreaActiveCount;

		private static bool _keepActiveOnNextUnregister;

		private static bool _earlyRestarted;

		private static int _guideHoldCount;

		public static bool IsTouchBlockedByCameraOut()
		{
			return DisplayVirtualCameraAnimHelper.IsPlayingCameraInOut((DisplayContext)(DisplayUtility.GetActiveContext((Scene)(null))));
		}

		public unsafe static bool IsLiveSlot(DisplayContext context, int slotIndex)
		{
			int num = ((context != null) ? 1 : 3);
			LobbySlotPlan.SlotData slotData = default;
			LobbySlotPlan lobbySlotPlan = default;
			DormEntryPlan dormEntryPlan = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					if (slotData.IsLobbyLive)
					{
						num = 4;
						break;
					}
					goto IL_0055;
				default:
					return (byte)(0) != 0;
				case 0:
					if (((LobbySlotPlan)(lobbySlotPlan)).TryGetSlot((slotIndex), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))))
					{
						num = 2;
						break;
					}
					goto IL_0055;
				case 7:
				{
					DormEntryPlan dormEntryPlan2 = ((DisplayContext)(context)).GetExtra<DormEntryPlan>();
					if (dormEntryPlan2 == null)
					{
						dormEntryPlan = dormEntryPlan2;
						num = 6;
					}
					else
					{
						dormEntryPlan = dormEntryPlan2;
						num = 5;
					}
					break;
				}
				case 1:
					lobbySlotPlan = ((DisplayContext)(context)).GetExtra<LobbySlotPlan>();
					if (lobbySlotPlan != null)
					{
						num = 0;
						break;
					}
					goto IL_0055;
				case 5:
					{
						return dormEntryPlan.Route == (EDormRoute)(1);
					}
					IL_0055:
					num = 7;
					break;
				}
			}
		}

		public static void ShowTouchLiveCharacterTips()
		{
			string text2 = default;
			int num2 = default;
						goto __obf_state_199_default;
			__obf_state_199_1:
				{
					string text = text2;
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((ExprUtility.Multiply((-720727553), (-1158720220))));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_199_2:
				text2 = Lang.GetText((num2), (((byte)(0))) != 0);
				if (!string.IsNullOrEmpty(text2))
				{
					goto __obf_state_199_1;
				}
				return;
			__obf_state_199_default:
				num2 = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).TouchLiveCharacterTips;
				if (num2 > 0)
				{
					goto __obf_state_199_2;
				}
				return;


		}

		private static bool IsAnyMainCutscenePaused()
		{
			int num = 1;
			DisplayContext displayContext = default;
			DisplayComponent displayComponent = default;
			DisplaySlotContext current = default;
			DisplayCameraContext current2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int num2 = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID;
					displayContext = ((DisplayComponent)(displayComponent)).GetContext((num2));
					num = ((displayContext == null) ? 4 : 2);
					break;
				}
				case 3:
					return (byte)(0) != 0;
				default:
					displayComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DisplayComponent>();
					num = ((displayComponent == null) ? 3 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
				{
					Dictionary<int, DisplaySlotContext>.ValueCollection.Enumerator enumerator = ((DisplayContext)(displayContext)).Slots.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_016e:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 0:
									return (byte)(1) != 0;
								case 2:
									if (((Cutscene)(((DisplaySlotContext)(current)).Cutscene)).isPaused)
									{
										num = 0;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(((DisplaySlotContext)(current)).Cutscene) != (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_00d7;
								}
								goto IL_016e;
								continue;
								end_IL_00d7:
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
					switch (0)
					{
					default:
					{
						Dictionary<int, DisplayCameraContext>.ValueCollection.Enumerator enumerator2 = ((DisplayContext)(displayContext)).Cameras.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_025c:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current2 = enumerator2.Current;
										if ((UnityEngine.Object)(((DisplayCameraContext)(current2)).Cutscene) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										return (byte)(1) != 0;
									case 2:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_01e7;
									case 1:
										if (((Cutscene)(((DisplayCameraContext)(current2)).Cutscene)).isPaused)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_025c;
									continue;
									end_IL_01e7:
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
						return 0 switch
						{
							_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						};
					}
					}
				}
				}
			}
		}

		public static void KeepMainInterfaceCutsceneActive()
		{
			_keepActiveOnNextUnregister = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static void RegisterMainCutsceneArea()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_guideHoldCount <= 0)
					{
						DisplayUtility.RestartMainInterfaceCutscene();
					}
					return;
				case 2:
					_earlyRestarted = (byte)(0) != 0;
					return;
				case 3:
					if (DisplayUtility.IsAnyMainCutscenePaused())
					{
						num = 1;
						break;
					}
					return;
				default:
					_keepActiveOnNextUnregister = (byte)(0) != 0;
					_mainCutsceneAreaActiveCount += ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((!_earlyRestarted) ? 3 : 2);
					break;
				}
			}
		}

		public static void EarlyRestartMainInterfaceCutscene()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!DisplayUtility.IsAnyMainCutscenePaused())
					{
						return;
					}
					break;
				case 1:
					DisplayUtility.RestartMainInterfaceCutscene();
					_earlyRestarted = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		public static void UnregisterMainCutsceneArea()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					_keepActiveOnNextUnregister = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				default:
					_mainCutsceneAreaActiveCount -= 1;
					num = (_keepActiveOnNextUnregister ? 2 : 0);
					break;
				case 0:
					if (_mainCutsceneAreaActiveCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					return;
				case 1:
					_mainCutsceneAreaActiveCount = ExprUtility.Multiply((-1691519837), (0));
					DisplayUtility.PauseMainInterfaceCutscene();
					return;
				}
			}
		}

		public static float FrameToTime(int frame)
		{
			return ExprUtility.Divide((frame), (-954085569));
		}

		public unsafe static bool GetFirstValidSlot(DisplayContext context, EDisplayAnimState animState, List<int> slotIndices, out int slotIndex, out string path)
		{
			switch (0)
			{
			default:
			{
				List<int>.Enumerator enumerator = slotIndices.GetEnumerator();
				try
				{
					DisplaySlotContext displaySlotContext = default;
					string value = default;
					int current = default;
					while (true)
					{
						IL_0069:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (((DisplaySlotContext)(displaySlotContext)).CutscenePaths.TryGetValue(animState, out value))
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (((DisplayContext)(context)).GetSlotContext((current), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								slotIndex = current;
								path = value;
								return (byte)(1) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0030;
							}
							goto IL_0069;
							continue;
							end_IL_0030:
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
				switch (0)
				{
				default:
					slotIndex = -2147483648;
					path = string.Empty;
					return (byte)(0) != 0;
				}
			}
			}
		}

		public static void HoldMainInterfaceCutsceneForGuide()
		{
			if (_guideHoldCount == 0)
			{
				DisplayUtility.PauseMainInterfaceCutscene();
			}
			switch (0)
			{
			}
			_guideHoldCount += ExprUtility.Xor((-2097817526), (-2097817525));
		}

		public static void ReleaseMainInterfaceCutsceneForGuide()
		{
						goto __obf_state_200_default;
			__obf_state_200_0:
				_guideHoldCount = ExprUtility.Subtract((_guideHoldCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
				if (_guideHoldCount == 0)
				{
					DisplayUtility.ResumeMainInterfaceCutsceneHold();
				}
				return;
			__obf_state_200_default:
				if (_guideHoldCount <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_200_0;


		}

		public static void ResumeMainInterfaceCutsceneHold()
		{
			int num = 1;
			DisplayContext displayContext = default;
			DisplayComponent displayComponent = default;
			DisplaySlotContext current = default;
			DisplayCameraContext current2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num2 = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID;
					displayContext = ((DisplayComponent)(displayComponent)).GetContext((num2));
					if (displayContext == null)
					{
						return;
					}
					num = 0;
					break;
				}
				default:
					displayComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DisplayComponent>();
					if (displayComponent != null)
					{
						num = 2;
						break;
					}
					return;
				case 0:
				{
					Dictionary<int, DisplaySlotContext>.ValueCollection.Enumerator enumerator = ((DisplayContext)(displayContext)).Slots.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00fe:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									((Cutscene)(((DisplaySlotContext)(current)).Cutscene)).Resume();
									break;
								case 2:
									if (((Cutscene)(((DisplaySlotContext)(current)).Cutscene)).isPaused)
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00a1;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(((DisplaySlotContext)(current)).Cutscene) != (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00fe;
								continue;
								end_IL_00a1:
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
					switch (0)
					{
					default:
					{
						Dictionary<int, DisplayCameraContext>.ValueCollection.Enumerator enumerator2 = ((DisplayContext)(displayContext)).Cameras.Values.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator2.MoveNext())
										{
											return;
										}
										num = 3;
										continue;
									case 0:
										((Cutscene)(((DisplayCameraContext)(current2)).Cutscene)).Resume();
										break;
									case 2:
										if (((Cutscene)(((DisplayCameraContext)(current2)).Cutscene)).isPaused)
										{
											num = 0;
											continue;
										}
										break;
									default:
										current2 = enumerator2.Current;
										if ((UnityEngine.Object)(((DisplayCameraContext)(current2)).Cutscene) != (UnityEngine.Object)(null))
										{
											num = 2;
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
					}
				}
				}
			}
		}

		public static void PauseMainInterfaceCutscene()
		{
			int num = 1;
			DisplayContext displayContext = default;
			DisplayComponent displayComponent = default;
			DisplaySlotContext current = default;
			DisplayCameraContext current2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int num2 = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID;
					displayContext = ((DisplayComponent)(displayComponent)).GetContext((num2));
					if (displayContext == null)
					{
						return;
					}
					num = 2;
					break;
				}
				default:
					displayComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DisplayComponent>();
					if (displayComponent == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					Dictionary<int, DisplaySlotContext>.ValueCollection.Enumerator enumerator = ((DisplayContext)(displayContext)).Slots.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00f0:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!((Cutscene)(((DisplaySlotContext)(current)).Cutscene)).isPaused)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									((Cutscene)(((DisplaySlotContext)(current)).Cutscene)).Pause();
									((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_DisposeSayActionSndInstance
									{
										CharacterID = ((DisplaySlotContext)(current)).CharacterID
									}));
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_00af;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(((DisplaySlotContext)(current)).Cutscene) != (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00f0;
								continue;
								end_IL_00af:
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
					switch (0)
					{
					default:
					{
						Dictionary<int, DisplayCameraContext>.ValueCollection.Enumerator enumerator2 = ((DisplayContext)(displayContext)).Cameras.Values.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!((Cutscene)(((DisplayCameraContext)(current2)).Cutscene)).isPaused)
										{
											num = 3;
											continue;
										}
										break;
									default:
										current2 = enumerator2.Current;
										if ((UnityEngine.Object)(((DisplayCameraContext)(current2)).Cutscene) != (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										if (!enumerator2.MoveNext())
										{
											return;
										}
										num = 2;
										continue;
									case 3:
										((Cutscene)(((DisplayCameraContext)(current2)).Cutscene)).Pause();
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
					}
				}
				}
			}
		}

		public static void RestartMainInterfaceCutscene()
		{
			int num = 0;
			DisplayComponent displayComponent = default;
			DisplayContext displayContext = default;
			DisplaySlotContext current = default;
			CharacterPerformMaster characterPerformMaster = default;
			CutsceneGroup current2 = default;
			DisplayCameraContext current3 = default;
			Slate.ActorActionTrack actorActionTrack = default;
			Slate.ActorGroup actorGroup = default;
			BasePlayAnimationClip basePlayAnimationClip2 = default;
			BasePlayAnimationClip basePlayAnimationClip = default;
			float num3 = default;
			Cutscene cutscene3 = default;
			BasePlayAnimationClip basePlayAnimationClip3 = default;
			Cutscene cutscene4 = default;
			float num4 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				default:
					displayComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DisplayComponent>();
					if (displayComponent != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					int num8 = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID;
					displayContext = ((DisplayComponent)(displayComponent)).GetContext((num8));
					if (displayContext == null)
					{
						return;
					}
					num = 1;
					break;
				}
				case 1:
				{
					Dictionary<int, DisplaySlotContext>.ValueCollection.Enumerator enumerator = ((DisplayContext)(displayContext)).Slots.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0282:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									if (((DisplaySlotContext)(current)).AnimState != (EDisplayAnimState)(101))
									{
										num = 1;
										continue;
									}
									goto IL_0312;
								case 1:
									if (!((EDisplayAnimState)((int)((DisplaySlotContext)(current)).AnimState)).IsShow())
									{
										num = 2;
										continue;
									}
									goto IL_0312;
								case 4:
									((Cutscene)(((DisplaySlotContext)(current)).Cutscene)).Stop();
									break;
								case 2:
								{
									Cutscene cutscene = ((DisplaySlotContext)(current)).Cutscene;
									((Cutscene)(cutscene)).Sample((((Cutscene)(cutscene)).playTimeMin));
									((Cutscene)(cutscene)).Resume();
									break;
								}
								case 0:
									{
										if (!enumerator.MoveNext())
										{
											goto end_IL_025c;
										}
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 1:
												goto IL_00f5;
											case 0:
												goto end_IL_009e;
											}
											current = enumerator.Current;
											if (!(UnityEngine.Object)(((DisplaySlotContext)(current)).Cutscene) != (UnityEngine.Object)(null))
											{
												goto end_IL_025e;
											}
											num = 1;
											continue;
											IL_00f5:
											if (!((Cutscene)(((DisplaySlotContext)(current)).Cutscene)).isPaused)
											{
												goto end_IL_025e;
											}
											num = 0;
											continue;
											end_IL_009e:
											break;
										}
										List<CutsceneGroup>.Enumerator enumerator2 = ((DisplaySlotContext)(current)).Cutscene.groups.GetEnumerator();
										try
										{
											while (true)
											{
												IL_01a5:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 4:
														characterPerformMaster = ((GameObject)(((CutsceneGroup)(current2)).actor)).GetComponent<CharacterPerformMaster>();
														if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
														{
															num = 3;
															continue;
														}
														break;
													case 3:
														if ((UnityEngine.Object)(characterPerformMaster.animSystem) != (UnityEngine.Object)(null))
														{
															num = 2;
															continue;
														}
														break;
													case 2:
														((CharacterPerformGraph)(characterPerformMaster.animSystem)).SetCinemaAnimStateToJustInit();
														((CharacterPerformGraph)(characterPerformMaster.animSystem)).SetReactiveAnimStateToJustInit();
														break;
													default:
														current2 = enumerator2.Current;
														if ((UnityEngine.Object)(((CutsceneGroup)(current2)).actor) != (UnityEngine.Object)(null))
														{
															num = 4;
															continue;
														}
														break;
													case 1:
														if (enumerator2.MoveNext())
														{
															num = 0;
															continue;
														}
														goto end_IL_0138;
													}
													goto IL_01a5;
													continue;
													end_IL_0138:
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
										num = 3;
										continue;
									}
									IL_0312:
									num = 4;
									continue;
									end_IL_025e:
									break;
								}
								goto IL_0282;
								continue;
								end_IL_025c:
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
					switch (0)
					{
					default:
					{
						Dictionary<int, DisplayCameraContext>.ValueCollection.Enumerator enumerator3 = ((DisplayContext)(displayContext)).Cameras.Values.GetEnumerator();
						try
						{
							while (true)
							{
								num = 10;
								while (true)
								{
									Cutscene cutscene5;
									float num6;
									float num7;
									switch (num)
									{
									case 18:
										((Cutscene)(((DisplayCameraContext)(current3)).Cutscene)).Stop();
										break;
									case 10:
										if (!enumerator3.MoveNext())
										{
											return;
										}
										num = 6;
										continue;
									case 5:
										actorActionTrack = DisplayVirtualCameraAnimHelper.GetTargetTrack((Slate.ActorGroup)(actorGroup));
										if ((UnityEngine.Object)(actorActionTrack) != (UnityEngine.Object)(null))
										{
											num = 4;
											continue;
										}
										goto IL_06bc;
									default:
										current3 = enumerator3.Current;
										if ((UnityEngine.Object)(((DisplayCameraContext)(current3)).Cutscene) != (UnityEngine.Object)(null))
										{
											num = 17;
											continue;
										}
										break;
									case 13:
										((Slate.ActionClip)(basePlayAnimationClip2)).startTime = (((Slate.ActionClip)(basePlayAnimationClip)).length);
										goto IL_053e;
									case 14:
										((Cutscene)(((DisplayCameraContext)(current3)).Cutscene)).Resume();
										break;
									case 3:
									{
										Cutscene cutscene2 = ((DisplayCameraContext)(current3)).Cutscene;
										float num2 = ((Slate.ActionClip)(basePlayAnimationClip)).length;
										if (!(UnityEngine.Object)(basePlayAnimationClip2) != (UnityEngine.Object)(null))
										{
											num3 = num2;
											cutscene3 = cutscene2;
											num = 1;
										}
										else
										{
											num3 = num2;
											cutscene3 = cutscene2;
											num = 16;
										}
										continue;
									}
									case 1:
										cutscene5 = cutscene3;
										num6 = num3;
										num7 = 1913848805;
										goto IL_07c0;
									case 2:
										num = ((!LobbyAvatarCameraGuideHold.IsHolding((Cutscene)(((DisplayCameraContext)(current3)).Cutscene))) ? 9 : 14);
										continue;
									case 12:
										basePlayAnimationClip3 = DisplayVirtualCameraAnimHelper.GetInClip((Slate.ActorActionTrack)(actorActionTrack));
										if ((UnityEngine.Object)(basePlayAnimationClip3) != (UnityEngine.Object)(null))
										{
											num = 8;
											continue;
										}
										goto IL_05dd;
									case 17:
										if (((Cutscene)(((DisplayCameraContext)(current3)).Cutscene)).isPaused)
										{
											num = 2;
											continue;
										}
										break;
									case 9:
										num = (DisplayCameraIndex.IsShow0((((DisplayCameraContext)(current3)).CameraIndex)) ? 18 : 7);
										continue;
									case 0:
										((Cutscene)(((DisplayCameraContext)(current3)).Cutscene)).currentTime = (1913848805);
										((Cutscene)(((DisplayCameraContext)(current3)).Cutscene)).previousTime = (1913848805);
										((Cutscene)(((DisplayCameraContext)(current3)).Cutscene)).playTimeMax = (((Cutscene)(((DisplayCameraContext)(current3)).Cutscene)).length);
										((Cutscene)(((DisplayCameraContext)(current3)).Cutscene)).PreInitialize();
										((Cutscene)(((DisplayCameraContext)(current3)).Cutscene)).Resume();
										break;
									case 16:
										cutscene5 = cutscene3;
										num6 = num3;
										num7 = ((Slate.ActionClip)(basePlayAnimationClip2)).length;
										goto IL_07c0;
									case 15:
										((Cutscene)(cutscene4)).length = (num4 + num5);
										goto IL_06bc;
									case 7:
										actorGroup = DisplayVirtualCameraAnimHelper.GetTargetGroup((Cutscene)(((DisplayCameraContext)(current3)).Cutscene));
										if ((UnityEngine.Object)(actorGroup) != (UnityEngine.Object)(null))
										{
											num = 5;
											continue;
										}
										goto IL_06bc;
									case 8:
										((CutsceneTrack)(actorActionTrack)).DeleteAction((Slate.ActionClip)(basePlayAnimationClip3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
										goto IL_05dd;
									case 11:
										((Slate.ActionClip)(basePlayAnimationClip)).length = (((BasePlayAnimationClip)(basePlayAnimationClip)).GetAnimationClipLength());
										((Slate.ActionClip)(basePlayAnimationClip)).startTime = (1913848805);
										basePlayAnimationClip2 = DisplayVirtualCameraAnimHelper.GetOutClip((Slate.ActorActionTrack)(actorActionTrack));
										if ((UnityEngine.Object)(basePlayAnimationClip2) != (UnityEngine.Object)(null))
										{
											num = 13;
											continue;
										}
										goto IL_053e;
									case 4:
										{
											basePlayAnimationClip = DisplayVirtualCameraAnimHelper.GetIdleClip((Slate.ActorActionTrack)(actorActionTrack));
											if ((UnityEngine.Object)(basePlayAnimationClip) != (UnityEngine.Object)(null))
											{
												num = 12;
												continue;
											}
											goto IL_06bc;
										}
										IL_06bc:
										num = 0;
										continue;
										IL_053e:
										num = 3;
										continue;
										IL_05dd:
										num = 11;
										continue;
										IL_07c0:
										num5 = num7;
										num4 = num6;
										cutscene4 = cutscene5;
										num = 15;
										continue;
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
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				}
			}
		}

		public static bool TryGetDisplayLocalMoment(DisplayContext context, out cfg.Cultivation.EScheduleMomentType moment)
		{
			object obj;
			if (context == null)
			{
				obj = null;
				goto IL_0060;
			}
			int num = 4;
			goto IL_0008;
			IL_0008:
			ref cfg.Cultivation.EScheduleMomentType reference2 = default;
			DisplayMomentPlan displayMomentPlan = default;
			object obj2 = default;
			ref cfg.Cultivation.EScheduleMomentType reference = default;
			int num2 = default;
			while (true)
			{
				ref cfg.Cultivation.EScheduleMomentType reference3;
				int num3;
				switch (num)
				{
				case 1:
					reference3 = ref reference2;
					num3 = 0;
					goto IL_007b;
				case 2:
					reference3 = ref reference2;
					num3 = (int)displayMomentPlan.Moment;
					goto IL_007b;
				case 3:
					displayMomentPlan = (DisplayMomentPlan)obj2;
					if (displayMomentPlan == null)
					{
						reference2 = ref moment;
						num = 1;
					}
					else
					{
						reference2 = ref moment;
						num = 2;
					}
					continue;
				case 0:
					{
						reference = (cfg.Cultivation.EScheduleMomentType)num2;
						return displayMomentPlan != null;
					}
					IL_007b:
					num2 = num3;
					reference = ref reference3;
					num = 0;
					continue;
				}
				break;
			}
			obj = ((DisplayContext)(context)).GetExtra<DisplayMomentPlan>();
			goto IL_0060;
			IL_0060:
			obj2 = obj;
			num = 3;
			goto IL_0008;
		}

		public unsafe static void ApplyDisplayLocalMoment(DisplayContext context, Cutscene cutscene)
		{
			cfg.Cultivation.EScheduleMomentType eScheduleMomentType = default;
						goto __obf_state_201_default;
			__obf_state_201_default:
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_201_1;
				}
				return;
			__obf_state_201_1:
				if (!DisplayUtility.TryGetDisplayLocalMoment((DisplayContext)(context), out *(cfg.Cultivation.EScheduleMomentType*)((UIntPtr)(&eScheduleMomentType))))
				{
					return;
				}
				goto __obf_state_201_0;
			__obf_state_201_0:
				DisplayUtility.ApplyLocalMomentRecursive((Cutscene)(cutscene), (cfg.Cultivation.EScheduleMomentType)((int)eScheduleMomentType), (HashSet<Cutscene>)(new HashSet<Cutscene>()));
				return;


		}

		private static void ApplyLocalMomentRecursive(Cutscene cutscene, cfg.Cultivation.EScheduleMomentType moment, HashSet<Cutscene> visited)
		{
			int num = 2;
			CutsceneGroup current = default;
			CutsceneTrack current2 = default;
			SubCutscene subCutscene = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (!((HashSet<Cutscene>)(visited)).Add((Cutscene)(cutscene)))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					((Cutscene)(cutscene)).SetLocalMomentOverride((cfg.Cultivation.EScheduleMomentType)((int)moment));
					if (cutscene.groups != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (((CutsceneGroup)(current)).tracks != null)
									{
										num = 0;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								case 0:
								{
									List<CutsceneTrack>.Enumerator enumerator2 = ((CutsceneGroup)(current)).tracks.GetEnumerator();
									try
									{
										while (true)
										{
											switch (0)
											{
											default:
												if (!enumerator2.MoveNext())
												{
													break;
												}
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 2:
														if (((CutsceneTrack)(current2)).clips != null)
														{
															num = 1;
															continue;
														}
														break;
													default:
														current2 = enumerator2.Current;
														if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
														{
															num = 2;
															continue;
														}
														break;
													case 1:
													{
														List<Slate.ActionClip>.Enumerator enumerator3 = ((CutsceneTrack)(current2)).clips.GetEnumerator();
														try
														{
															while (true)
															{
																IL_01e1:
																num = 2;
																while (true)
																{
																	switch (num)
																	{
																	case 1:
																		DisplayUtility.ApplyLocalMomentRecursive((Cutscene)(((SubCutscene)(subCutscene)).SubCutsceneInst), (cfg.Cultivation.EScheduleMomentType)((int)moment), (HashSet<Cutscene>)(visited));
																		break;
																	default:
																		subCutscene = enumerator3.Current as SubCutscene;
																		if ((object)subCutscene != null)
																		{
																			num = 1;
																			continue;
																		}
																		break;
																	case 2:
																		if (enumerator3.MoveNext())
																		{
																			num = 0;
																			continue;
																		}
																		goto end_IL_018a;
																	}
																	goto IL_01e1;
																	continue;
																	end_IL_018a:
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
																((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														break;
													}
													}
													break;
												}
												continue;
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
							}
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
				}
				}
			}
		}

		public unsafe static CutsceneLocalMomentScope? BeginDisplayMomentScope(DisplayContext context)
		{
			int num = 2;
			cfg.Cultivation.EScheduleMomentType moment = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return new CutsceneLocalMomentScope(moment);
				}
				num = ((!DisplayUtility.TryGetDisplayLocalMoment((DisplayContext)(context), out *(cfg.Cultivation.EScheduleMomentType*)((UIntPtr)(&moment)))) ? 1 : 0);
			}
		}

		public static DisplayContext GetActiveContext(Scene scene)
		{
			if (scene == null)
			{
				scene = YIUIComponent.ClientScene;
			}
			int num = 1;
			DisplayComponent displayComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 2:
					return ((DisplayComponent)(displayComponent)).GetActiveContext();
				}
				DisplayComponent displayComponent2 = ((Entity)(scene)).GetComponent<DisplayComponent>();
				if (displayComponent2 == null)
				{
					displayComponent = displayComponent2;
					num = 0;
				}
				else
				{
					displayComponent = displayComponent2;
					num = 2;
				}
			}
		}
	}
}
