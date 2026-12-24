namespace VGame.UniScript.Impl
{
	public class CLIP_PlayCutsceneHandler : AActionClipHandler<CLIP_PlayCutscene>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public CLIP_PlayCutscene clip;

			public EventDispatcherComponent dispatcher;

			public Action<Evt_PlayBattleSettleCutscene> listener;

			public CLIP_PlayCutsceneHandler <>4__this;

			internal void <StartPeaceSettleFlow>b__0(Evt_PlayBattleSettleCutscene _)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (clip.bCutsceneTriggered)
						{
							return;
						}
						break;
					case 1:
						((EventDispatcherComponent)(dispatcher)).UnRegisterEvent((Action<Evt_PlayBattleSettleCutscene>)(listener));
						clip._peacePlayCutsceneListener = null;
						((ETTask)(((CLIP_PlayCutsceneHandler)(<>4__this)).PlayCutsceneAsync((CLIP_PlayCutscene)(clip)))).Coroutine();
						return;
					}
					num = 1;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public CLIP_PlayCutscene clip;

			public Cutscene cutscene;

			public Scene scene;

			internal void <PlayCutsceneAsync>b__0(Cutscene.StopMode stopMode)
			{
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (scene == BattleViewActor.Scene)
						{
							num = 0;
							break;
						}
						return;
					case 0:
						CLIP_PlayCutsceneHandler.TryBattleFinish((CLIP_PlayCutscene)(clip));
						return;
					case 5:
						if (clip.bFinishCutscene)
						{
							num = 3;
							break;
						}
						return;
					case 6:
						if (!clip.bEnd)
						{
							num = 2;
							break;
						}
						return;
					default:
						if ((UnityEngine.Object)(clip.curCutscene) == (UnityEngine.Object)(cutscene))
						{
							num = 6;
							break;
						}
						return;
					case 8:
						clip.bEnd = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						goto IL_008d;
					case 3:
						if (scene != null)
						{
							num = 1;
							break;
						}
						return;
					case 9:
						CLIP_PlayCutsceneHandler.CloseCutscene((CLIP_PlayCutscene)(clip));
						goto IL_008d;
					case 2:
						num = ((stopMode == (Cutscene.StopMode)2) ? 8 : 9);
						break;
					case 1:
						{
							if (!((Entity)(scene)).IsDisposed)
							{
								num = 4;
								break;
							}
							return;
						}
						IL_008d:
						num = 5;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			public CLIP_PlayCutscene clip;

			internal void <RegisterCloseCutsceneEvent>b__0(Evt_CloseCutscene evt)
			{
				Log.Info((string)(ZString.Format((string)("[BattleCutscene] 提前销毁 Cutscene（{0}），资源：{1}"), (string)(evt.Reason), (string)(clip.res))));
				CLIP_PlayCutsceneHandler.CloseCutscene((CLIP_PlayCutscene)(clip));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayCutsceneAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CLIP_PlayCutscene clip;

			private <>c__DisplayClass2_0 <>8__1;

			private string <assetPath>5__2;

			private bool <is2P>5__3;

			private BattleWorldSnapshot <snapshot>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					ETTask eTTask = default;
					ETTask<Cutscene> eTTask2 = default;
					int num11 = default;
					GameObjectComponent gameObjectComponent = default;
					object obj2 = default;
					GameObject gameObject2 = default;
					UnitView unitView = default;
					int num10 = default;
					int num2;
					CharacterActorGroup characterActorGroup = default;
					int num5 = default;
					int num6 = default;
					CharMaterialController charMaterialController = default;
					int num4 = default;
					int num9 = default;
					int num8 = default;
					GameObject gameObject = default;
					switch (num)
					{
					default:
						num2 = 4;
						goto IL_0030;
					case 1:
						num2 = 15;
						goto IL_0030;
					case 0:
						num2 = 1;
						goto IL_0030;
					case 2:
						{
							num2 = 5;
							break;
						}
						IL_0030:
						while (true)
						{
							object obj;
							switch (num2)
							{
							case 15:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_023b;
							case 9:
							{
								Scene scene = BattleViewActor.Scene;
								TraceRt.ViewEnter((ExprUtility.Xor((454798839), (129292259))));
								BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
								TraceRt.ViewExit();
								<snapshot>5__4 = battleWorldSnapshot;
								if (<snapshot>5__4 != null)
								{
									num2 = 12;
									continue;
								}
								goto IL_02dc;
							}
							case 3:
							{
								Cutscene cutscene = ((ETTask<Cutscene>)(eTTask2)).GetResult();
								<>8__1.cutscene = cutscene;
								if ((UnityEngine.Object)(<>8__1.cutscene) == (UnityEngine.Object)(null))
								{
									goto end_IL_0030;
								}
								num2 = 0;
								continue;
							}
							case 6:
								<is2P>5__3 = ((((BattleWorldSnapshot)(<snapshot>5__4)).MyTeamId == result = ref ((BattleWorldSnapshot)(<snapshot>5__4)).UnitAt((num11)).Group) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								goto IL_02dc;
							case 5:
								gameObjectComponent = (GameObjectComponent)obj2;
								if (gameObjectComponent != null)
								{
									num2 = 14;
									continue;
								}
								goto IL_0300;
							case 2:
								((Transform)(((GameObject)(gameObject2)).transform)).eulerAngles = (Vector3.zero);
								((Transform)(((GameObject)(gameObject2)).transform)).position = (Vector3.zero);
								goto IL_0300;
							case 0:
								num2 = ((!<>8__1.clip.bEnd) ? 8 : 18);
								continue;
							case 13:
								obj = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
								goto IL_061b;
							case 11:
								<is2P>5__3 = (byte)(0) != 0;
								<snapshot>5__4 = null;
								if (num10 != 0)
								{
									num2 = 9;
									continue;
								}
								goto IL_02dc;
							case 7:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 12:
								num11 = ((BattleWorldSnapshot)(<snapshot>5__4)).UnitIndexOf((num10));
								if (num11 >= 0)
								{
									num2 = 6;
									continue;
								}
								goto IL_02dc;
							case 1:
								eTTask2 = (ETTask<Cutscene>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_036e;
							default:
								<>8__1 = new <>c__DisplayClass2_0();
								<>8__1.clip = clip;
								<>8__1.clip.bCutsceneTriggered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								<>8__1.scene = BattleViewActor.Scene;
								<assetPath>5__2 = <>8__1.clip.res;
								eTTask2 = ((ETTask<Cutscene>)(BattleCutscenePlayback.AcquireAsync((Scene)(<>8__1.scene), (string)(<assetPath>5__2), ((<>8__1.clip.bFinishCutscene ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
								if (!((ETTask<Cutscene>)(eTTask2)).IsCompleted)
								{
									num2 = 16;
									continue;
								}
								goto IL_036e;
							case 10:
								eTTask = ((ETTask)(MaterialUtil.CutsceneChangeMaterial((Cutscene)(<>8__1.cutscene), (num10), ((<is2P>5__3 ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_023b;
							case 8:
								gameObject2 = ((UnityEngine.Component)(<>8__1.cutscene)).gameObject;
								((GameObject)(gameObject2)).SetActive((((byte)(1))) != 0);
								num10 = BattleViewActor.IdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(<>8__1.clip)).actor));
								unitView = UnitViewRegistry.ViewOf((num10));
								if (!<>8__1.clip.bLockToCharacter)
								{
									num2 = 2;
									continue;
								}
								if (unitView == null)
								{
									obj = null;
									goto IL_061b;
								}
								num2 = 13;
								continue;
							case 18:
								((GameObject)(((UnityEngine.Component)(<>8__1.cutscene)).gameObject)).SetActive((((byte)(0))) != 0);
								goto end_IL_0030;
							case 16:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Cutscene>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 14:
							{
								Vector3 vector = (((GameObjectComponent)(gameObjectComponent)).GetRotation()) * ((<>8__1.clip.cutsceneOffset).ToVector3());
								((Transform)(((GameObject)(gameObject2)).transform)).rotation = ((((GameObjectComponent)(gameObjectComponent)).GetRotation()) * (Quaternion.Euler(((<>8__1.clip.cutsceneRotate).ToVector3()))));
								((Transform)(((GameObject)(gameObject2)).transform)).position = ((((GameObjectComponent)(gameObjectComponent)).GetPosition()) + (vector));
								goto IL_0300;
							}
							case 17:
								{
									((ETTask)(eTTask)).GetResult();
									IEnumerator<CutsceneGroup> enumerator = ((Cutscene)(<>8__1.cutscene)).EnumerateGroupsIncludingSubCutscenes().GetEnumerator();
									try
									{
										while (true)
										{
											IL_0790:
											num2 = 7;
											while (true)
											{
												int num3;
												int num7;
												switch (num2)
												{
												default:
													characterActorGroup = enumerator.Current as CharacterActorGroup;
													if ((object)characterActorGroup != null)
													{
														num2 = 13;
														continue;
													}
													break;
												case 14:
													num5 = ((BattleWorldSnapshot)(<snapshot>5__4)).UnitIndexOf((num6));
													if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
													{
														num2 = 8;
														continue;
													}
													goto end_IL_065a;
												case 7:
													if (enumerator.MoveNext())
													{
														num2 = 4;
														continue;
													}
													goto end_IL_065a;
												case 10:
													((CharMaterialController)(charMaterialController)).SwitchFaceLod((0));
													goto IL_06cb;
												case 6:
													if (<snapshot>5__4 != null)
													{
														num2 = 15;
														continue;
													}
													goto end_IL_065a;
												case 2:
													num3 = 0;
													goto IL_08ed;
												case 5:
													num6 = num4;
													if (num6 != 0)
													{
														num2 = 14;
														continue;
													}
													goto end_IL_065a;
												case 3:
													num9 = num8;
													num2 = ((num9 != 0) ? 11 : 2);
													continue;
												case 0:
													charMaterialController = ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>((((byte)(1))) != 0);
													if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
													{
														num2 = 10;
														continue;
													}
													goto IL_06cb;
												case 11:
													num3 = ((BattleWorldSnapshot)(<snapshot>5__4)).MainMemberOf((num9));
													goto IL_08ed;
												case 8:
													characterActorGroup.CharacterID = result = ref ((BattleWorldSnapshot)(<snapshot>5__4)).UnitAt((num5)).ConfigId;
													goto end_IL_065a;
												case 1:
													num7 = ((BattleWorldSnapshot)(<snapshot>5__4)).OpponentTeamId;
													goto IL_08df;
												case 9:
													num7 = ((BattleWorldSnapshot)(<snapshot>5__4)).MyTeamId;
													goto IL_08df;
												case 13:
													gameObject = ((CutsceneGroup)(characterActorGroup)).actor;
													if ((UnityEngine.Object)(gameObject))
													{
														num2 = 0;
														continue;
													}
													goto IL_06cb;
												case 15:
													num2 = ((!<is2P>5__3) ? 1 : 9);
													continue;
												case 12:
													{
														if (!(((CutsceneGroup)(characterActorGroup)).Tag != "Enemy"))
														{
															num2 = 6;
															continue;
														}
														break;
													}
													IL_08ed:
													num4 = num3;
													num2 = 5;
													continue;
													IL_08df:
													num8 = num7;
													num2 = 3;
													continue;
													IL_06cb:
													num2 = 12;
													continue;
												}
												goto IL_0790;
												continue;
												end_IL_065a:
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
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												enumerator?.Dispose();
											}
											break;
										}
									}
									num2 = 1;
									break;
								}
								IL_023b:
								num2 = 17;
								continue;
								IL_02dc:
								num2 = 10;
								continue;
								IL_0300:
								num2 = 11;
								continue;
								IL_036e:
								num2 = 3;
								continue;
								IL_061b:
								obj2 = obj;
								num2 = 5;
								continue;
							}
							goto end_IL_00af;
							continue;
							end_IL_0030:
							break;
						}
						goto end_IL_0024;
						end_IL_00af:
						break;
					}
					float num12 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							TerrainViewComponentSystem.MoveWorldToBattleCenter((Scene)(BattleViewActor.Scene), (null));
							goto IL_0a2e;
						default:
							num2 = ((!<>8__1.clip.bEnd) ? 7 : 0);
							continue;
						case 7:
							<>8__1.clip.curCutscene = <>8__1.cutscene;
							num12 = (float)<>8__1.clip.startTime / (float)((Cutscene)(<>8__1.cutscene)).frameRate;
							if (<>8__1.clip.bFinishCutscene)
							{
								num2 = 2;
								continue;
							}
							goto IL_0a2e;
						case 2:
							if (<>8__1.clip.bMoveWorldToBattleCenter)
							{
								num2 = 3;
								continue;
							}
							goto IL_0a2e;
						case 4:
							CLIP_PlayCutsceneHandler.SetKeepLastFrameIfClipOutlastsCutscene((CLIP_PlayCutscene)(<>8__1.clip), (Cutscene)(<>8__1.cutscene), (num12));
							BattleCutscenePlayback.Play((Cutscene)(<>8__1.cutscene), (string)(<assetPath>5__2), (num12), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
							{
								int num13 = 7;
								while (true)
								{
									switch (num13)
									{
									case 4:
										if (<>8__1.scene != BattleViewActor.Scene)
										{
											return;
										}
										num13 = 0;
										break;
									case 0:
										CLIP_PlayCutsceneHandler.TryBattleFinish((CLIP_PlayCutscene)(<>8__1.clip));
										return;
									case 5:
										if (!<>8__1.clip.bFinishCutscene)
										{
											return;
										}
										num13 = 3;
										break;
									case 6:
										if (<>8__1.clip.bEnd)
										{
											return;
										}
										num13 = 2;
										break;
									default:
										if (!(UnityEngine.Object)(<>8__1.clip.curCutscene) == (UnityEngine.Object)(<>8__1.cutscene))
										{
											return;
										}
										num13 = 6;
										break;
									case 8:
										<>8__1.clip.bEnd = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										goto IL_008d;
									case 3:
										if (<>8__1.scene == null)
										{
											return;
										}
										num13 = 1;
										break;
									case 9:
										CLIP_PlayCutsceneHandler.CloseCutscene((CLIP_PlayCutscene)(<>8__1.clip));
										goto IL_008d;
									case 2:
										num13 = ((stopMode == (Cutscene.StopMode)2) ? 8 : 9);
										break;
									case 1:
										{
											if (((Entity)(<>8__1.scene)).IsDisposed)
											{
												return;
											}
											num13 = 4;
											break;
										}
										IL_008d:
										num13 = 5;
										break;
									}
								}
							})));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_09af;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_09af;
						case 0:
							((GameObject)(((UnityEngine.Component)(<>8__1.cutscene)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							break;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_09af:
							num2 = 6;
							continue;
							IL_0a2e:
							num2 = 4;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					<assetPath>5__2 = null;
					<snapshot>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<assetPath>5__2 = null;
				<snapshot>5__4 = null;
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

		public override void OnEnter(CLIP_PlayCutscene clip)
		{
			Scene scene = default;
			CameraComponent cameraComponent = default;
						goto __obf_state_42_default;
			__obf_state_42_default:
				{
					int num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 != 0 && scene != null)
					{
						goto __obf_state_42_4;
					}
					goto IL_0146;
				}
			__obf_state_42_7:
				((ETTask)(((CLIP_PlayCutsceneHandler)(this)).PlayCutsceneAsync((CLIP_PlayCutscene)(clip)))).Coroutine();
				goto IL_0080;
			__obf_state_42_4:
				cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
				if (cameraComponent != null)
				{
					goto __obf_state_42_3;
				}
				goto IL_0146;
			__obf_state_42_5:
				CLIP_PlayCutsceneHandler.CloseCutscene((CLIP_PlayCutscene)(clip));
				clip.bBattleFinish = (byte)(0) != 0;
				clip.bCutsceneTriggered = (byte)(0) != 0;
				clip.bEnd = (byte)(0) != 0;
				clip.curCutscene = null;
				CLIP_PlayCutsceneHandler.RegisterCloseCutsceneEvent((CLIP_PlayCutscene)(clip));
				if (clip.bFinishCutscene)
				{
					goto __obf_state_42_0;
				}
				goto IL_0070;
			__obf_state_42_6:
				((CLIP_PlayCutsceneHandler)(this)).StartPeaceSettleFlow((CLIP_PlayCutscene)(clip));
				goto IL_0080;
			__obf_state_42_0:
				if (clip.bPeaceSettle)
				{
					goto __obf_state_42_6;
				}
				goto IL_0070;
			__obf_state_42_3:
				((CameraComponent)(cameraComponent)).SetCutsceneBlend((CinemachineBlendDefinition.Style)((int)clip.blendStyle), (clip.blendTime));
				goto IL_0146;
			__obf_state_42_1:
				{
					CLIP_PlayCutsceneHandler.TryBattleFinish((CLIP_PlayCutscene)(clip));
					return;
				}
			IL_0080:
				goto __obf_state_42_1;
			IL_0070:
				goto __obf_state_42_7;
			IL_0146:
				goto __obf_state_42_5;


		}

		private void StartPeaceSettleFlow(CLIP_PlayCutscene clip)
		{
			int num = 4;
			<>c__DisplayClass1_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass1_0();
					obj.clip = clip;
					obj.<>4__this = this;
					num = (BattleScriptComponentViewSystem.IsSettleCutsceneRequested((Scene)(BattleViewActor.Scene)) ? 2 : 1);
					break;
				case 0:
					((ETTask)(((CLIP_PlayCutsceneHandler)(this)).PlayCutsceneAsync((CLIP_PlayCutscene)(obj.clip)))).Coroutine();
					return;
				case 1:
					obj.dispatcher = YIUIComponent.EventDispatcher;
					num = ((obj.dispatcher == null) ? 0 : 3);
					break;
				case 2:
					((ETTask)(((CLIP_PlayCutsceneHandler)(this)).PlayCutsceneAsync((CLIP_PlayCutscene)(obj.clip)))).Coroutine();
					return;
				case 3:
					obj.listener = null;
					obj.listener = obj.<StartPeaceSettleFlow>b__0;
					obj.clip._peacePlayCutsceneListener = obj.listener;
					((EventDispatcherComponent)(obj.dispatcher)).RegisterEvent((Action<Evt_PlayBattleSettleCutscene>)(obj.listener), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayCutsceneAsync>d__2))]
		private unsafe ETTask PlayCutsceneAsync(CLIP_PlayCutscene clip)
		{
			<PlayCutsceneAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clip = clip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CLIP_PlayCutsceneHandler.<PlayCutsceneAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SetKeepLastFrameIfClipOutlastsCutscene(CLIP_PlayCutscene clip, Cutscene cutscene, float startTime)
		{
			int num = 0;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((Cutscene)(cutscene)).length - startTime;
					if (num3 < 1913848805)
					{
						num3 = 1913848805;
					}
					break;
				case 1:
				{
					float num2 = (float)(EngineTime.fixedDeltaTime_Orignal);
					TraceRt.ViewEnter((ExprUtility.Xor((94254405), (290472087))));
					FP fP = ((Game.Base.UniScript.TL.ActionClip)(clip)).length;
					TraceRt.ViewExit();
					cutscene.KeepLastFrame = (float)(fP) - num3 > num2;
					return;
				}
				}
				num = 1;
			}
		}

		public static void TryBattleFinish(CLIP_PlayCutscene clip)
		{
			int num = 2;
			Scene scene2 = default;
			Cutscene curCutscene = default;
			bool flag = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 11:
					clip.bBattleFinish = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (scene2 != null)
					{
						num = 12;
						break;
					}
					return;
				case 8:
					if (((Cutscene)(curCutscene)).isActive)
					{
						num = 0;
						break;
					}
					goto IL_01f1;
				case 7:
					if (!clip.bBattleFinish)
					{
						num = 13;
						break;
					}
					return;
				case 1:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0309;
				case 13:
					if (clip.bFinishCutscene)
					{
						num = 15;
						break;
					}
					goto IL_02fd;
				case 15:
					if (clip.bPeaceSettle)
					{
						num = 6;
						break;
					}
					goto IL_02fd;
				case 9:
					flag = (byte)(1) != 0;
					goto IL_01da;
				case 16:
				{
					Scene scene3 = scene2;
					TraceRt.ViewEnter((ExprUtility.Xor((-723618068), (-598074049))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene3));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 18;
						break;
					}
					goto IL_01da;
				}
				case 17:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).BattleEnd)
					{
						num = 9;
						break;
					}
					goto IL_01da;
				case 10:
					if ((UnityEngine.Object)(curCutscene) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_01f1;
				case 4:
					flag = (byte)num3 != 0;
					goto IL_01da;
				case 3:
					scene2 = BattleViewActor.Scene;
					flag = (byte)(0) != 0;
					num = (clip.bFinishCutscene ? 5 : 16);
					break;
				case 18:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
					{
						num = 17;
						break;
					}
					goto IL_01da;
				case 12:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = scene2;
					TraceRt.ViewEnter((364181026));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					num2 = (((((Cutscene)(curCutscene)).currentTime)) >= (clip.battleFinishTime) ? 1 : 0);
					goto IL_0309;
				default:
					if (ET.Singleton<ET.EventSystem>.Instance != null)
					{
						num = 7;
						break;
					}
					return;
				case 5:
					curCutscene = clip.curCutscene;
					num = ((!clip.bEnd) ? 10 : 1);
					break;
				case 14:
					num2 = 0;
					goto IL_0309;
				case 6:
					{
						if (!clip.bCutsceneTriggered)
						{
							return;
						}
						goto IL_02fd;
					}
					IL_01f1:
					num = 14;
					break;
					IL_02fd:
					num = 3;
					break;
					IL_0309:
					num3 = num2;
					num = 4;
					break;
					IL_01da:
					if (flag)
					{
						num = 11;
						break;
					}
					return;
				}
			}
		}

		public override void OnUpdate(CLIP_PlayCutscene clip, FP time)
		{
			CLIP_PlayCutsceneHandler.TryBattleFinish((CLIP_PlayCutscene)(clip));
		}

		public override void OnViewUpdate(CLIP_PlayCutscene clip, FP time)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					CLIP_PlayCutsceneHandler.TryBattleFinish((CLIP_PlayCutscene)(clip));
					return;
				}
				if (clip.bFinishCutscene)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public override void OnExit(CLIP_PlayCutscene clip)
		{
			((CLIP_PlayCutsceneHandler)(this)).CleanupPeaceSettleIfNeeded((CLIP_PlayCutscene)(clip));
			CLIP_PlayCutsceneHandler.CloseCutscene((CLIP_PlayCutscene)(clip));
			CLIP_PlayCutsceneHandler.TryBattleFinish((CLIP_PlayCutscene)(clip));
			TraceRt.ViewEnter((488904095));
			((AActionClipHandler<CLIP_PlayCutscene>)(this)).OnExit((CLIP_PlayCutscene)(clip));
			TraceRt.ViewExit();
		}

		public override void OnRootDestroyed(CLIP_PlayCutscene clip)
		{
			((CLIP_PlayCutsceneHandler)(this)).CleanupPeaceSettleIfNeeded((CLIP_PlayCutscene)(clip));
			CLIP_PlayCutsceneHandler.CloseCutscene((CLIP_PlayCutscene)(clip));
			CLIP_PlayCutsceneHandler.TryBattleFinish((CLIP_PlayCutscene)(clip));
			TraceRt.ViewEnter((257170595));
			((AActionClipHandler<CLIP_PlayCutscene>)(this)).OnRootDestroyed((CLIP_PlayCutscene)(clip));
			TraceRt.ViewExit();
		}

		private static void RegisterCloseCutsceneEvent(CLIP_PlayCutscene clip)
		{
			int num = 0;
			<>c__DisplayClass9_0 obj = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass9_0();
					obj.clip = clip;
					CLIP_PlayCutsceneHandler.UnRegisterCloseCutsceneEvent((CLIP_PlayCutscene)(obj.clip));
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					break;
				case 1:
				{
					Action<Evt_CloseCutscene> action = null;
					action = obj.<RegisterCloseCutsceneEvent>b__0;
					obj.clip._closeCutsceneListener = action;
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CloseCutscene>)(action), (((byte)(0))) != 0);
					return;
				}
				}
				num = 1;
			}
		}

		private static void UnRegisterCloseCutsceneEvent(CLIP_PlayCutscene clip)
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 4;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 0;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_CloseCutscene>)(clip._closeCutsceneListener));
					goto case 4;
				case 4:
					num = 2;
					break;
				default:
					if (clip._closeCutsceneListener != null)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					clip._closeCutsceneListener = null;
					return;
				}
			}
		}

		private static void CloseCutscene(CLIP_PlayCutscene clip)
		{
			if (clip == null)
			{
				return;
			}
			int num = 1;
			Cutscene curCutscene = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Cutscene)(curCutscene)).Stop();
					goto IL_0085;
				case 2:
					if (((Cutscene)(curCutscene)).isActive)
					{
						num = 0;
						continue;
					}
					goto IL_0085;
				case 3:
					{
						((GameObject)(((UnityEngine.Component)(curCutscene)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0085:
					num = 3;
					continue;
				}
				CLIP_PlayCutsceneHandler.UnRegisterCloseCutsceneEvent((CLIP_PlayCutscene)(clip));
				clip.bEnd = (byte)(1) != 0;
				curCutscene = clip.curCutscene;
				if ((UnityEngine.Object)(curCutscene) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}

		private void CleanupPeaceSettleIfNeeded(CLIP_PlayCutscene clip)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_PlayBattleSettleCutscene>)(clip._peacePlayCutsceneListener));
					goto case 3;
				case 2:
					if (clip.bPeaceSettle)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (!clip.bCutsceneTriggered)
					{
						num = 7;
						break;
					}
					return;
				case 7:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("BattleSettleLoadingPanel"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				default:
					if (clip._peacePlayCutsceneListener != null)
					{
						num = 5;
						break;
					}
					goto IL_00f3;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 3;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 6;
					}
					break;
				}
				case 3:
					num = 8;
					break;
				case 1:
					if (clip.bFinishCutscene)
					{
						num = 2;
						break;
					}
					return;
				case 8:
					{
						clip._peacePlayCutsceneListener = null;
						goto IL_00f3;
					}
					IL_00f3:
					num = 1;
					break;
				}
			}
		}
	}
}
