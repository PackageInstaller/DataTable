namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class RestorePresentationEvent : AEvent<Evt_RestorePresentation>
	{
		protected override void Run(Scene scene, Evt_RestorePresentation argv)
		{
			int num = 2;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleViewWorldComponent battleViewWorldComponent = default;
			UnitView current = default;
			Scene scene3 = default;
			CameraComponent cameraComponent = default;
			int num3 = default;
			UnitView unitView = default;
			ref BattleWorldUnit reference = default;
			Scene scene5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					TraceRt.ViewEnter((247913695));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					battleViewWorldComponent = UnitViewRegistry.Current;
					if (battleWorldSnapshot != null && battleViewWorldComponent != null)
					{
						num = 0;
						break;
					}
					return;
				}
				case 0:
					if (!((Entity)(battleViewWorldComponent)).IsDisposed)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					BattleScriptComponentViewSystem.StopPlayingPresentation((Scene)(scene), (((byte)(0))) != 0);
					Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = UnitViewRegistry.All.GetEnumerator();
					try
					{
						while (true)
						{
							IL_013f:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (!((Entity)(current)).IsDisposed)
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_00b0;
								case 3:
									RestorePresentationEvent.StopTimeline((Timeline)(((UnitView)(current)).ActiveTimeline));
									((UnitView)(current)).ActiveTimeline = (Timeline)(null);
									break;
								case 1:
									if (((UnitView)(current)).ActiveTimeline != null)
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_013f;
								continue;
								end_IL_00b0:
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
					num = 15;
					while (true)
					{
						Scene scene4;
						Scene scene2;
						int num2;
						switch (num)
						{
						case 2:
							if (!((BattleWorldSnapshot)(battleWorldSnapshot)).Paused)
							{
								num = 5;
								break;
							}
							goto IL_0272;
						case 3:
							scene4 = scene3;
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).RoundStarted)
							{
								scene3 = scene4;
								num = 4;
								break;
							}
							goto IL_0499;
						case 0:
							scene2 = scene3;
							num2 = 1;
							goto IL_04a7;
						case 9:
							((CameraComponent)(cameraComponent)).SetCameraTarget();
							((CameraComponent)(cameraComponent)).InitCamState();
							goto IL_028d;
						case 5:
							if (BattleAPI.IsBattleViewPaused((Scene)(scene)))
							{
								goto IL_0272;
							}
							goto IL_044a;
						case 6:
							num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_02d1;
						case 10:
							num3 = 0;
							goto IL_02d1;
						case 12:
							((ETTask)(BattleScriptComponentViewSystem.ShowBattleUIPanel((Scene)(((Entity)(scene)).ClientScene())))).Coroutine();
							return;
						case 11:
							num = ((num3 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitCount) ? 2 : 13);
							break;
						case 14:
						{
							((UnitView)(unitView)).ActiveTimeline = (Timeline)(reference.Timeline);
							Timeline timeline = reference.Timeline;
							FP timelineTime = reference.TimelineTime;
							bool timelinePaused = reference.TimelinePaused;
							TraceRt.ViewEnter((0x487CD9E4 ^ 1550498287));
							((Timeline)(timeline)).ViewSeek((timelineTime), ((timelinePaused ? ((byte)1) : ((byte)0))) != 0);
							TraceRt.ViewExit();
							goto IL_02e9;
						}
						case 1:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							TraceRt.ViewEnter((182255941));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
							TraceRt.ViewExit();
							goto IL_044a;
						}
						case 8:
							BattleScriptComponentViewSystem.SetBattleHudLocked((Scene)(scene5), (((byte)num4)) != 0, (((byte)(0))) != 0);
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
							{
								num = 12;
								break;
							}
							return;
						default:
							((BattleViewWorldComponent)(battleViewWorldComponent)).Restore((Scene)(scene), (BattleWorldSnapshot)(battleWorldSnapshot));
							cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
							if (cameraComponent != null)
							{
								num = 9;
								break;
							}
							goto IL_028d;
						case 7:
							BattleScriptComponentViewSystem.RestoreDecisionView((Scene)(scene), (BattleWorldSnapshot)(battleWorldSnapshot));
							scene4 = scene;
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).RealStartBattle)
							{
								scene3 = scene4;
								num = 3;
								break;
							}
							goto IL_0499;
						case 13:
							reference = ref result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3));
							unitView = UnitViewRegistry.ViewOf((reference.LogicId));
							if (reference.Timeline != null && unitView != null)
							{
								num = 14;
								break;
							}
							goto IL_02e9;
						case 4:
							{
								scene2 = scene3;
								num2 = (((BattleWorldSnapshot)(battleWorldSnapshot)).BattleEnd ? 1 : 0);
								goto IL_04a7;
							}
							IL_028d:
							num = 10;
							break;
							IL_04a7:
							num4 = num2;
							scene5 = scene2;
							num = 8;
							break;
							IL_0272:
							num = 1;
							break;
							IL_02e9:
							num = 6;
							break;
							IL_0499:
							scene3 = scene4;
							num = 0;
							break;
							IL_02d1:
							num = 11;
							break;
							IL_044a:
							num = 7;
							break;
						}
					}
				}
				}
			}
		}

		private static void StopTimeline(Timeline timeline)
		{
			int num = 22;
			CLIP_PlayAnimationView cLIP_PlayAnimationView = default;
			int num2 = default;
			List<IActionClip> list = default;
			IClipPlayAnimationPresentation clipPlayAnimationPresentation = default;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			int num4 = default;
			List<TimelineTrack> list2 = default;
			int num3 = default;
			List<TimelineGroup> groups = default;
			TimelineTrack timelineTrack2 = default;
			TimelineGroup timelineGroup = default;
			object obj3 = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				object obj;
				switch (num)
				{
				case 5:
					if (cLIP_PlayAnimationView.entered)
					{
						num = 1;
						break;
					}
					goto case 4;
				case 9:
					if (num2 >= list.Count)
					{
						goto IL_01af;
					}
					num = 10;
					break;
				case 16:
					obj4 = null;
					goto IL_0371;
				case 21:
					((IClipPlayAnimationPresentation)(clipPlayAnimationPresentation)).OnExit((CLIP_PlayAnimation)(cLIP_PlayAnimation), (cLIP_PlayAnimation.lastTime));
					goto case 4;
				case 2:
					if (num4 >= list2.Count)
					{
						goto IL_00ba;
					}
					num = 11;
					break;
				case 6:
					if (num3 >= groups.Count)
					{
						return;
					}
					num = 17;
					break;
				case 15:
					obj4 = ((TimelineTrack)(timelineTrack2)).clips;
					goto IL_0371;
				case 11:
				{
					TimelineTrack timelineTrack = list2[num4];
					if (timelineTrack == null)
					{
						timelineTrack2 = timelineTrack;
						num = 16;
					}
					else
					{
						timelineTrack2 = timelineTrack;
						num = 15;
					}
					break;
				}
				case 3:
					cLIP_PlayAnimationView = ((CLIP_PlayAnimation)(cLIP_PlayAnimation)).GetAnimationView();
					if (cLIP_PlayAnimationView != null)
					{
						num = 5;
						break;
					}
					goto case 4;
				case 17:
				{
					TimelineGroup timelineGroup2 = groups[num3];
					if (timelineGroup2 == null)
					{
						timelineGroup = timelineGroup2;
						num = 8;
					}
					else
					{
						timelineGroup = timelineGroup2;
						num = 7;
					}
					break;
				}
				case 0:
					num4 = 0;
					goto IL_00c6;
				case 20:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0078;
				case 14:
					list2 = (List<TimelineTrack>)obj3;
					if (list2 != null)
					{
						num = 0;
						break;
					}
					goto IL_00ba;
				default:
				{
					IPresentationCommandInvoker presentationCommandInvoker = Timeline.StopCommandInvoker;
					long num5 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((147414079));
					((IPresentationCommandInvoker)(presentationCommandInvoker)).Execute((timeline), (null), (num5));
					TraceRt.ViewExit();
					groups = timeline.groups;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a5;
				}
				case 19:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00c6;
				case 12:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a5;
				case 8:
					obj = null;
					goto IL_0347;
				case 13:
					list = (List<IActionClip>)obj2;
					if (list != null)
					{
						num = 20;
						break;
					}
					goto IL_01af;
				case 1:
				{
					IClipPlayAnimationPresentation presentation = CLIP_PlayAnimation.Presentation;
					if (presentation == null)
					{
						clipPlayAnimationPresentation = presentation;
						num = 4;
					}
					else
					{
						clipPlayAnimationPresentation = presentation;
						num = 21;
					}
					break;
				}
				case 18:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0078;
				case 7:
					obj = ((TimelineGroup)(timelineGroup)).tracks;
					goto IL_0347;
				case 10:
					cLIP_PlayAnimation = list[num2] as CLIP_PlayAnimation;
					if (cLIP_PlayAnimation != null)
					{
						num = 3;
						break;
					}
					goto case 4;
				case 4:
					{
						num = 18;
						break;
					}
					IL_00ba:
					num = 12;
					break;
					IL_0347:
					obj3 = obj;
					num = 14;
					break;
					IL_00a5:
					num = 6;
					break;
					IL_0078:
					num = 9;
					break;
					IL_00c6:
					num = 2;
					break;
					IL_0371:
					obj2 = obj4;
					num = 13;
					break;
					IL_01af:
					num = 19;
					break;
				}
			}
		}
	}
}
