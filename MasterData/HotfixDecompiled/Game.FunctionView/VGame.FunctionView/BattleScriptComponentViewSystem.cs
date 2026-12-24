namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleScriptViewComponent))]
	public static class BattleScriptComponentViewSystem
	{
		[EntitySystem]
		public class VGame_ModelView_BattleScriptViewComponent_StartSystem : StartSystem<BattleScriptViewComponent>
		{
			protected override void Start(BattleScriptViewComponent self)
			{
				BattleScriptComponentViewSystem.Start((BattleScriptViewComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleScriptViewComponent_UpdateSystem : UpdateSystem<BattleScriptViewComponent>
		{
			protected override void Update(BattleScriptViewComponent self)
			{
				BattleScriptComponentViewSystem.Update((BattleScriptViewComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleScriptViewComponent_DestroySystem : DestroySystem<BattleScriptViewComponent>
		{
			protected override void Destroy(BattleScriptViewComponent self)
			{
				BattleScriptComponentViewSystem.Destroy((BattleScriptViewComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPreBattle_View>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene battleScene;

			public int handler;

			private PreBattleViewComponent <view>5__2;

			private SceneComponent <sceneComp>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0045;
							}
							break;
						case 1:
							<view>5__2 = ((Entity)(battleScene)).GetComponent<PreBattleViewComponent>();
							<sceneComp>5__3 = ((Entity)(((Entity)(battleScene)).ClientScene())).GetComponent<SceneComponent>();
							break;
						}
						break;
						IL_0045:
						num2 = 1;
					}
					try
					{
						num2 = ((num != 0) ? 6 : 9);
						ETTask<bool> eTTask2 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 9:
								eTTask2 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0149;
							case 5:
								if ((UnityEngine.Object)(((PreBattleViewComponent)(<view>5__2)).GetPreBattleGo()) == (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								goto IL_0182;
							case 4:
								eTTask2 = ((ETTask<bool>)(((PreBattleViewComponent)(<view>5__2)).LoadStageAssetsAsync())).GetAwaiter();
								if (!((ETTask<bool>)(eTTask2)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0149;
							case 3:
								((PreBattleViewComponent)(<view>5__2)).CreateStage();
								goto IL_0182;
							default:
								num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 5);
								continue;
							case 2:
							{
								Scene scene2 = battleScene;
								TraceRt.ViewEnter((521806680));
								BattleAPI.EnterPreBattleView((Scene)(scene2));
								TraceRt.ViewExit();
								ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene3 = ((Entity)(battleScene)).ClientScene();
								Evt_ShowUIPanel<System.Action> evt_ShowUIPanel = new Evt_ShowUIPanel<System.Action>
								{
									PanelName = "TeamAdjustmentPanel"
								};
								TraceRt.ViewEnter((ExprUtility.Xor((1645860488), (1938424455))));
								ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene3), (evt_ShowUIPanel));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask3)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 8;
									continue;
								}
								goto IL_0341;
							}
							case 8:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 10:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0341;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 0:
								if (!((ETTask<bool>)(eTTask2)).GetResult())
								{
									break;
								}
								num2 = 3;
								continue;
							case 7:
								{
									((ETTask)(eTTask)).GetResult();
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene scene = battleScene;
									Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
									{
										state = ((PreBattleViewComponent)(<view>5__2)).PreBattleState
									};
									TraceRt.ViewEnter((0x20177AA4 ^ 755342959));
									((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PreBattleUIStateChange));
									TraceRt.ViewExit();
									break;
								}
								IL_0341:
								num2 = 7;
								continue;
								IL_0149:
								num2 = 0;
								continue;
								IL_0182:
								num2 = 2;
								continue;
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
							case 2:
								if (handler >= 0)
								{
									num2 = 0;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 2;
									continue;
								}
								break;
							case 0:
								((SceneComponent)(<sceneComp>5__3)).UnRegisterBeforeLoadingEndHandler((handler));
								break;
							}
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
					<>1__state = -2;
					<view>5__2 = null;
					<sceneComp>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<view>5__2 = null;
				<sceneComp>5__3 = null;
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
		private struct <ShowBattleUIPanel>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						case 3:
						{
							((ETTask)(eTTask2)).GetResult();
							ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene5 = clientScene;
							Evt_ShowUIPanel evt_ShowUIPanel5 = new Evt_ShowUIPanel
							{
								PanelName = "BattleTopHudPanel"
							};
							TraceRt.ViewEnter((86617715));
							((ET.EventSystem)(eventSystem5)).Publish((Scene)(scene5), (evt_ShowUIPanel5));
							TraceRt.ViewExit();
							ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene6 = clientScene;
							Evt_ShowUIPanel evt_ShowUIPanel6 = new Evt_ShowUIPanel
							{
								PanelName = "SkillActivatePanel"
							};
							TraceRt.ViewEnter((249405721));
							((ET.EventSystem)(eventSystem6)).Publish((Scene)(scene6), (evt_ShowUIPanel6));
							TraceRt.ViewExit();
							ET.EventSystem eventSystem7 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene7 = clientScene;
							Evt_ShowUIPanel evt_ShowUIPanel7 = new Evt_ShowUIPanel
							{
								PanelName = "SideHudPanel"
							};
							TraceRt.ViewEnter((339713308));
							((ET.EventSystem)(eventSystem7)).Publish((Scene)(scene7), (evt_ShowUIPanel7));
							TraceRt.ViewExit();
							if (!((Entity)(((Scene)(clientScene)).CurrentScene())).IsRecordReplay())
							{
								num2 = 2;
								break;
							}
							goto IL_007e;
						}
						case 5:
						{
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene4 = clientScene;
							Evt_ShowUIPanel evt_ShowUIPanel4 = new Evt_ShowUIPanel
							{
								PanelName = "GMEntryPanel"
							};
							TraceRt.ViewEnter((145786839));
							((ET.EventSystem)(eventSystem4)).Publish((Scene)(scene4), (evt_ShowUIPanel4));
							TraceRt.ViewExit();
							goto end_IL_002d;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						default:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = clientScene;
							Evt_ShowUIPanel evt_ShowUIPanel2 = new Evt_ShowUIPanel
							{
								PanelName = "BattleActionAtmospherePanel"
							};
							TraceRt.ViewEnter((476595930));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = clientScene;
							Evt_ShowUIPanel evt_ShowUIPanel3 = new Evt_ShowUIPanel
							{
								PanelName = "BattleJumpTextPanel"
							};
							TraceRt.ViewEnter((264616996));
							ETTask eTTask = ((ET.EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (evt_ShowUIPanel3));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_008d;
						}
						case 2:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = clientScene;
								Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
								{
									PanelName = "TacticHudPanel"
								};
								TraceRt.ViewEnter((ExprUtility.Xor((663364286), (927886731))));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
								TraceRt.ViewExit();
								goto IL_007e;
							}
							IL_008d:
							num2 = 3;
							break;
							IL_007e:
							if (Index.Define.GMEnable)
							{
								num2 = 5;
								break;
							}
							goto end_IL_002d;
						}
						continue;
						end_IL_002d:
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

		public static void PlayRoundBgm(Scene scene, int round)
		{
			int num = 4;
			CommonState stageType = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				default:
					stageType = (CommonState)17;
					switch (ExprUtility.Subtract((round), (1)))
					{
					case 0:
						return;
					case 1:
						num = 2;
						goto end_IL_0007;
					case 2:
						num = 3;
						goto end_IL_0007;
					}
					goto IL_00a3;
				case 3:
					stageType = (CommonState)(0x23965891 ^ 597055631);
					goto IL_00a3;
				case 2:
					stageType = (CommonState)ExprUtility.Xor((886044102), (886044123));
					goto IL_00a3;
				case 0:
				{
					TraceRt.ViewEnter((0x3B6BC7AE ^ 1005792363));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 1;
					break;
				}
				case 1:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene2 = ((Entity)(scene)).ClientScene();
						Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
						{
							dungeonID = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId,
							stageType = stageType,
							signalState = (SignalStateType)(0)
						};
						TraceRt.ViewEnter((110075421));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_BattleAudio));
						TraceRt.ViewExit();
						return;
					}
					IL_00a3:
					num = 0;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		public static void EnsurePreBattleSceneHidden(Scene scene)
		{
			EPreBattleState ePreBattleState = default;
			PreBattleViewComponent preBattleViewComponent = default;
						goto __obf_state_77_default;
			__obf_state_77_0:
				if (ePreBattleState == (EPreBattleState)5)
				{
					return;
				}
				goto __obf_state_77_2;
			__obf_state_77_3:
				ePreBattleState = ((PreBattleViewComponent)(preBattleViewComponent)).PreBattleState;
				if (ePreBattleState == (EPreBattleState)6)
				{
					return;
				}
				goto __obf_state_77_0;
			__obf_state_77_default:
				preBattleViewComponent = ((Entity)(scene)).GetComponent<PreBattleViewComponent>();
				if (preBattleViewComponent == null)
				{
					return;
				}
				goto __obf_state_77_3;
			__obf_state_77_2:
				{
					Log.Info((string)(ZString.Format((string)("战斗已开始但战前状态为{0}, 补发End"), ((int)ePreBattleState))));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
					{
						state = (EPreBattleState)6
					};
					TraceRt.ViewEnter((418141862));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PreBattleUIStateChange));
					TraceRt.ViewExit();
					return;
				}


		}

		[EntitySystem]
		private static void Start(this BattleScriptViewComponent self)
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj = default;
			Scene scene = default;
			BattleScriptViewComponent battleScriptViewComponent = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					eventDispatcherComponent = (EventDispatcherComponent)obj;
					if (eventDispatcherComponent != null)
					{
						num = 6;
						continue;
					}
					return;
				case 1:
				{
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_PVPStartCountDown>)(new Action<Evt_PVPStartCountDown>(self.OnPVPCountDownStart)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_EnterDecisionPhase>)(new Action<Evt_EnterDecisionPhase>(self.OnEnterDecisionPhase)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_BattleNewbieGuideWait>)(new Action<Evt_BattleNewbieGuideWait>(self.OnBattleNewbieGuideWait)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_ForceExitBattle>)(new Action<Evt_ForceExitBattle>(self.OnForceExitBattle)), (((byte)(0))) != 0);
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 2;
					}
					else
					{
						scene = scene2;
						num = 4;
					}
					continue;
				}
				case 2:
					obj2 = null;
					break;
				case 4:
					obj2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					break;
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(self.OnBattleEnd)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PlayBattleSettleCutscene>)(new Action<Evt_PlayBattleSettleCutscene>(self.OnPlayBattleSettleCutscene)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(self.OnHudRoundEnd)), (((byte)(0))) != 0);
					return;
				case 0:
					battleScriptViewComponent.onHideLoading = self.OnLoadinEnd;
					goto IL_010a;
				default:
					{
						battleScriptViewComponent = self;
						if (battleScriptViewComponent.onHideLoading == null)
						{
							num = 0;
							continue;
						}
						goto IL_010a;
					}
					IL_010a:
					num = 1;
					continue;
				}
				obj = obj2;
				num = 5;
			}
		}

		public static void SwitchBattleHud(Scene clientScene, bool open, bool noPlaySpecial = false, bool bypassLock = false)
		{
			object obj;
			if (clientScene == null)
			{
				obj = null;
				goto IL_0168;
			}
			int num = 8;
			goto IL_0008;
			IL_0008:
			BattleScriptViewComponent battleScriptViewComponent = default;
			object obj2 = default;
			EHudShowState eHudShowState = default;
			Scene scene5 = default;
			int num7 = default;
			int num10 = default;
			Scene scene4 = default;
			int num6 = default;
			Scene scene2 = default;
			Scene scene = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				Scene scene6;
				int num8;
				int num9;
				switch (num)
				{
				case 6:
					obj = null;
					break;
				case 5:
					battleScriptViewComponent = (BattleScriptViewComponent)obj2;
					if (open)
					{
						if (!noPlaySpecial)
						{
							num4 = 2;
							goto IL_0175;
						}
						num = 9;
						continue;
					}
					num = 7;
					continue;
				case 0:
					battleScriptViewComponent.hudDesiredState = eHudShowState;
					goto IL_0081;
				case 2:
					scene6 = scene5;
					num8 = num7;
					num9 = (battleScriptViewComponent.hudLocked ? 1 : 0);
					goto IL_01be;
				case 10:
					eHudShowState = (EHudShowState)num10;
					if (battleScriptViewComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_0081;
				case 4:
					scene6 = scene4;
					num8 = num6;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01be;
				case 1:
					scene6 = scene5;
					num8 = num7;
					num9 = 0;
					goto IL_01be;
				case 11:
				{
					EHudShowState eHudShowState2 = eHudShowState;
					if (!bypassLock)
					{
						num6 = (int)eHudShowState2;
						scene4 = clientScene;
						num = 13;
					}
					else
					{
						num6 = (int)eHudShowState2;
						scene4 = clientScene;
						num = 4;
					}
					continue;
				}
				default:
				{
					Scene scene7 = ((Scene)(clientScene)).CurrentScene();
					if (scene7 == null)
					{
						scene2 = scene7;
						num = 6;
					}
					else
					{
						scene2 = scene7;
						num = 3;
					}
					continue;
				}
				case 13:
				{
					Scene scene3 = scene4;
					int num5 = num6;
					if (battleScriptViewComponent == null)
					{
						num7 = num5;
						scene5 = scene3;
						num = 1;
					}
					else
					{
						num7 = num5;
						scene5 = scene3;
						num = 2;
					}
					continue;
				}
				case 7:
					num4 = 0;
					goto IL_0175;
				case 9:
					num4 = 1;
					goto IL_0175;
				case 3:
					obj = ((Entity)(scene2)).GetComponent<BattleScriptViewComponent>();
					break;
				case 12:
					{
						BattleScriptComponentViewSystem.PublishBattleHudState((Scene)(scene), (EHudShowState)((int)BattleScriptComponentViewSystem.ResolveBattleHudState((EHudShowState)(num2), (((byte)num3)) != 0)));
						return;
					}
					IL_01be:
					num3 = num9;
					num2 = num8;
					scene = scene6;
					num = 12;
					continue;
					IL_0081:
					num = 11;
					continue;
					IL_0175:
					num10 = num4;
					num = 10;
					continue;
				}
				break;
			}
			goto IL_0168;
			IL_0168:
			obj2 = obj;
			num = 5;
			goto IL_0008;
		}

		public static void SetBattleHudDesiredState(this BattleScriptViewComponent self, EHudShowState state)
		{
			self.hudDesiredState = state;
		}

		public static void SetBattleHudLocked(Scene battleScene, bool locked, bool refresh = false)
		{
			int num;
			if (battleScene != null)
			{
				num = 5;
				goto IL_000b;
			}
			object obj = null;
			goto IL_0104;
			IL_000b:
			BattleScriptViewComponent battleScriptViewComponent = default;
			object obj8 = default;
			object obj4 = default;
			object obj6 = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj7;
				object obj3;
				int num3;
				switch (num)
				{
				case 2:
					obj7 = ((Entity)(battleScene)).ClientScene();
					goto IL_0110;
				case 6:
					battleScriptViewComponent = (BattleScriptViewComponent)obj8;
					if (!refresh)
					{
						if (battleScriptViewComponent == null)
						{
							return;
						}
						if (!locked)
						{
							num = 7;
							continue;
						}
					}
					goto IL_00bf;
				case 4:
					battleScriptViewComponent.hudDesiredState = (EHudShowState)ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b0;
				case 9:
					battleScriptViewComponent.hudLocked = locked;
					if (locked)
					{
						num = 4;
						continue;
					}
					goto IL_00b0;
				case 3:
					obj3 = obj4;
					num3 = (int)battleScriptViewComponent.hudDesiredState;
					goto IL_0136;
				case 1:
				{
					object obj5 = obj6;
					if (battleScriptViewComponent == null)
					{
						obj4 = obj5;
						num = 0;
					}
					else
					{
						obj4 = obj5;
						num = 3;
					}
					continue;
				}
				case 7:
					if (!battleScriptViewComponent.hudLocked)
					{
						return;
					}
					goto IL_00bf;
				case 0:
					obj3 = obj4;
					num3 = 0;
					goto IL_0136;
				case 8:
					{
						BattleScriptComponentViewSystem.PublishBattleHudState((Scene)(obj2), (EHudShowState)(num2));
						return;
					}
					IL_00b0:
					if (battleScene == null)
					{
						obj7 = null;
						goto IL_0110;
					}
					num = 2;
					continue;
					IL_0136:
					num2 = num3;
					obj2 = obj3;
					num = 8;
					continue;
					IL_00bf:
					if (battleScriptViewComponent != null)
					{
						num = 9;
						continue;
					}
					goto IL_00b0;
					IL_0110:
					obj6 = obj7;
					num = 1;
					continue;
				}
				break;
			}
			obj = ((Entity)(battleScene)).GetComponent<BattleScriptViewComponent>();
			goto IL_0104;
			IL_0104:
			obj8 = obj;
			num = 6;
			goto IL_000b;
		}

		public static void ResetBattleHud(Scene battleScene)
		{
			BattleScriptComponentViewSystem.SetBattleHudLocked((Scene)(battleScene), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
		}

		private static void OnHudRoundEnd(this BattleScriptViewComponent self, Evt_OnRoundEnd evt)
		{
			BattleScriptComponentViewSystem.SetBattleHudLocked((Scene)(((Entity)(self)).GetParent<Scene>()), (((byte)(1))) != 0, (((byte)(0))) != 0);
		}

		public static EHudShowState GetBattleHudShowState(Scene clientScene)
		{
			int num;
			if (clientScene != null)
			{
				num = 7;
				goto IL_0008;
			}
			object obj = null;
			goto IL_00b9;
			IL_0008:
			int num5 = default;
			BattleScriptViewComponent battleScriptViewComponent = default;
			Scene scene2 = default;
			int num8 = default;
			object obj2 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				int num6;
				switch (num)
				{
				case 2:
					num4 = num5;
					num6 = (battleScriptViewComponent.hudLocked ? 1 : 0);
					goto IL_00ec;
				case 4:
					obj = ((Entity)(scene2)).GetComponent<BattleScriptViewComponent>();
					break;
				case 6:
				{
					int num7 = num8;
					if (battleScriptViewComponent == null)
					{
						num5 = num7;
						num = 3;
					}
					else
					{
						num5 = num7;
						num = 2;
					}
					continue;
				}
				case 5:
					battleScriptViewComponent = (BattleScriptViewComponent)obj2;
					num8 = ((int?)battleScriptViewComponent?.hudDesiredState) ?? 2;
					num = 6;
					continue;
				default:
				{
					Scene scene = ((Scene)(clientScene)).CurrentScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 0;
					}
					else
					{
						scene2 = scene;
						num = 4;
					}
					continue;
				}
				case 3:
					num4 = num5;
					num6 = 0;
					goto IL_00ec;
				case 0:
					obj = null;
					break;
				case 1:
					{
						return BattleScriptComponentViewSystem.ResolveBattleHudState((EHudShowState)(num2), (((byte)num3)) != 0);
					}
					IL_00ec:
					num3 = num6;
					num2 = num4;
					num = 1;
					continue;
				}
				break;
			}
			goto IL_00b9;
			IL_00b9:
			obj2 = obj;
			num = 5;
			goto IL_0008;
		}

		public static EHudShowState GetBattleHudDesiredState(Scene clientScene)
		{
			int num = ((clientScene == null) ? 3 : 2);
			Scene scene = default;
			BattleScriptViewComponent battleScriptViewComponent2 = default;
			EHudShowState? eHudShowState = default;
			EHudShowState? eHudShowState2 = default;
			while (true)
			{
				EHudShowState? eHudShowState3;
				switch (num)
				{
				case 7:
				{
					BattleScriptViewComponent battleScriptViewComponent = ((Entity)(scene)).GetComponent<BattleScriptViewComponent>();
					if (battleScriptViewComponent == null)
					{
						battleScriptViewComponent2 = battleScriptViewComponent;
						num = 0;
					}
					else
					{
						battleScriptViewComponent2 = battleScriptViewComponent;
						num = 1;
					}
					break;
				}
				case 5:
					eHudShowState3 = null;
					goto IL_0105;
				case 2:
				{
					Scene scene2 = ((Scene)(clientScene)).CurrentScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 5;
					}
					else
					{
						scene = scene2;
						num = 7;
					}
					break;
				}
				case 1:
					eHudShowState3 = battleScriptViewComponent2.hudDesiredState;
					goto IL_0105;
				case 0:
					eHudShowState3 = null;
					goto IL_0105;
				default:
					eHudShowState3 = null;
					goto IL_0105;
				case 6:
					eHudShowState = eHudShowState2;
					if (!eHudShowState.HasValue)
					{
						return (EHudShowState)2;
					}
					num = 4;
					break;
				case 4:
					{
						return eHudShowState.GetValueOrDefault();
					}
					IL_0105:
					eHudShowState2 = eHudShowState3;
					num = 6;
					break;
				}
			}
		}

		private static EHudShowState ResolveBattleHudState(EHudShowState desired, bool locked)
		{
			if (locked)
			{
				return 0 switch
				{
					_ => (EHudShowState)(0), 
				};
			}
			return desired;
		}

		private static void PublishBattleHudState(Scene clientScene, EHudShowState state)
		{
			if (clientScene == null)
			{
				return;
			}
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_SwitchUI
					{
						bOpen = ((uint)state > (uint)ExprUtility.Multiply((-1691519837), (0))),
						noPlaySpecial = (state == (EHudShowState)(1))
					}));
					return;
				case 2:
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(clientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		[EntitySystem]
		private unsafe static void Update(this BattleScriptViewComponent self)
		{
			int num = 9;
			BattleSettleComponent battleSettleComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			EDecisionSubState eDecisionSubState = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					self.bCallBattleSettle = (byte)(1) != 0;
					battleSettleComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleSettleComponent>();
					if (battleSettleComponent != null)
					{
						num = 16;
						break;
					}
					goto IL_0431;
				case 1:
					if (!self.bBattleFinish)
					{
						num = 17;
						break;
					}
					return;
				case 17:
					if (((Entity)(self)).IsRecordReplay())
					{
						return;
					}
					num = 10;
					break;
				default:
					if (BattleAPI.IsLocalSimulating((Scene)(((Entity)(self)).GetParent<Scene>())))
					{
						return;
					}
					num = 4;
					break;
				case 5:
					if (self.bBattleFinish)
					{
						num = 14;
						break;
					}
					goto IL_0431;
				case 7:
				{
					float teamEditMaxTime = ((BattleScriptViewComponent)(self)).DecisionViewContext.teamEditMaxTime;
					bool forceOpen = ((BattleScriptViewComponent)(self)).DecisionViewContext.forceOpen;
					FP fP = ((BattleWorldSnapshot)(battleWorldSnapshot)).DecisionCountDownTime;
					Log.Info((string)(ZString.Format((string)("[Tactic][View] 进入中场倒计时 time={0} forceOpen={1} snapTime={2}"), (teamEditMaxTime), ((forceOpen ? ((byte)1) : ((byte)0))) != 0, (((FP*)((nint)(&fP)))->AsFloat()))));
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_ShowTeamEditorBtn
					{
						time = ((BattleScriptViewComponent)(self)).DecisionViewContext.teamEditMaxTime,
						bForceOpen = ((BattleScriptViewComponent)(self)).DecisionViewContext.forceOpen
					}));
					self.lastDecisionSubState = eDecisionSubState;
					return;
				}
				case 8:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					TraceRt.ViewEnter((311954960));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
					TraceRt.ViewExit();
					self.battleTeamEditorOpened = (byte)(0) != 0;
					goto IL_03c7;
				}
				case 11:
					num = ((eDecisionSubState != (EDecisionSubState)(1)) ? 15 : 7);
					break;
				case 16:
					((BattleSettleComponent)(battleSettleComponent)).BattleSettlementStart();
					goto IL_0431;
				case 10:
				{
					Scene scene3 = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((518031638));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene3));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 2;
						break;
					}
					return;
				}
				case 14:
					if (self.bFinishCutSceneEnd)
					{
						num = 3;
						break;
					}
					goto IL_0431;
				case 12:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = ((Entity)(self)).ClientScene();
					Evt_OpenBattleTeamEditor evt_OpenBattleTeamEditor = new Evt_OpenBattleTeamEditor
					{
						bInStory = ((byte)(0) != 0)
					};
					TraceRt.ViewEnter((85326442));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_OpenBattleTeamEditor));
					TraceRt.ViewExit();
					self.battleTeamEditorOpened = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					self.lastDecisionSubState = eDecisionSubState;
					return;
				}
				case 6:
					num = ((((BattleWorldSnapshot)(battleWorldSnapshot)).DecisionState != (EBattleState)(1)) ? 13 : 0);
					break;
				case 4:
					if (!self.bCallBattleSettle)
					{
						num = 5;
						break;
					}
					goto IL_0431;
				case 15:
					if (eDecisionSubState == (EDecisionSubState)2 && flag)
					{
						num = 12;
						break;
					}
					return;
				case 13:
					self.lastDecisionSubState = (EDecisionSubState)(0);
					return;
				case 2:
					flag = ((BattleWorldSnapshot)(battleWorldSnapshot)).LocalEditing;
					if (self.battleTeamEditorOpened && !flag)
					{
						num = 8;
						break;
					}
					goto IL_03c7;
				case 0:
					{
						eDecisionSubState = ((BattleWorldSnapshot)(battleWorldSnapshot)).DecisionSubState;
						if (self.lastDecisionSubState != eDecisionSubState)
						{
							num = 11;
							break;
						}
						return;
					}
					IL_03c7:
					num = 6;
					break;
					IL_0431:
					num = 1;
					break;
				}
			}
		}

		[EntitySystem]
		private static void Destroy(this BattleScriptViewComponent self)
		{
			int num = 4;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			object obj2 = default;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					eventDispatcherComponent2 = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent2 != null)
					{
						num = 6;
						break;
					}
					goto IL_01ab;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent3;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent3;
						num = 8;
					}
					break;
				}
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(self.OnBattleEnd)));
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_PlayBattleSettleCutscene>)(new Action<Evt_PlayBattleSettleCutscene>(self.OnPlayBattleSettleCutscene)));
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(self.OnHudRoundEnd)));
					goto IL_01ab;
				default:
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_PVPStartCountDown>)(new Action<Evt_PVPStartCountDown>(self.OnPVPCountDownStart)));
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_EnterDecisionPhase>)(new Action<Evt_EnterDecisionPhase>(self.OnEnterDecisionPhase)));
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_BattleNewbieGuideWait>)(new Action<Evt_BattleNewbieGuideWait>(self.OnBattleNewbieGuideWait)));
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_ForceExitBattle>)(new Action<Evt_ForceExitBattle>(self.OnForceExitBattle)));
					scene = ((Entity)(self)).ClientScene();
					if (scene != null)
					{
						num = 5;
						break;
					}
					goto case 2;
				case 1:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_01ce;
				case 5:
					if (self.onHideLoading != null)
					{
						num = 3;
						break;
					}
					goto case 2;
				case 8:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<EVT_HideLoading>)(self.onHideLoading));
					goto case 2;
				case 2:
					if (scene == null)
					{
						obj = null;
						goto IL_01ce;
					}
					num = 1;
					break;
				case 7:
					{
						BattleScriptComponentViewSystem.CloseAllUIPanel((Scene)(scene));
						return;
					}
					IL_01ce:
					obj2 = obj;
					num = 0;
					break;
					IL_01ab:
					num = 7;
					break;
				}
			}
		}

		public static void Clear(this BattleScriptViewComponent self)
		{
			self.lastBattleState = (EBattleState)(0);
			self.lastDecisionSubState = (EDecisionSubState)ExprUtility.Multiply((-1691519837), (0));
			self.battleTeamEditorOpened = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			self.bBattleFinish = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			self.bFinishCutSceneEnd = (byte)(0) != 0;
			self.bCallBattleSettle = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			self.bSettleCutsceneRequested = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private static void OnBattleEnd(this BattleScriptViewComponent self, Evt_OnBattleEnd evt)
		{
			Scene scene = default;
						goto __obf_state_78_default;
			__obf_state_78_1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = ((Entity)(self)).ClientScene();
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = "ScreenMaskPanel"
					};
					TraceRt.ViewEnter((366693715));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					if (evt.endBP != BPDef.BattleEnd)
					{
						return;
					}
					goto __obf_state_78_3;
				}
			__obf_state_78_3:
				if (evt.bSkipFinishPerform)
				{
					return;
				}
				goto __obf_state_78_0;
			__obf_state_78_default:
				scene = ((Entity)(self)).CurrentScene();
				if (BattleAPI.IsInSimulate((Scene)(scene)))
				{
					return;
				}
				goto __obf_state_78_4;
			__obf_state_78_4:
				if (BattleAPI.IsLocalSimulating((Scene)(scene)))
				{
					return;
				}
				goto __obf_state_78_1;
			__obf_state_78_0:
				self.bSettleCutsceneRequested = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("BattleSettleLoadingPanel"), (EWindowOpenOption)(0)))).Coroutine();
				return;


		}

		private static void OnPlayBattleSettleCutscene(this BattleScriptViewComponent self, Evt_PlayBattleSettleCutscene evt)
		{
			self.bSettleCutsceneRequested = (byte)(1) != 0;
		}

		public static bool IsSettleCutsceneRequested(Scene battleScene)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_005b;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			BattleScriptViewComponent battleScriptViewComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return battleScriptViewComponent.bSettleCutsceneRequested;
				case 0:
					battleScriptViewComponent = (BattleScriptViewComponent)obj2;
					num = ((battleScriptViewComponent == null) ? 2 : 1);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			obj = ((Entity)(battleScene)).GetComponent<BattleScriptViewComponent>();
			goto IL_005b;
			IL_005b:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public static void SetBaseFaceLod(Scene battleScene, int lod)
		{
			int num;
			if (battleScene != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_005d;
			IL_0008:
			BattleScriptViewComponent battleScriptViewComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					battleScriptViewComponent = (BattleScriptViewComponent)obj2;
					if (battleScriptViewComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_0020;
				case 2:
					battleScriptViewComponent.baseFaceLod = lod;
					goto IL_0020;
				case 1:
					{
						BattleViewUtil.SwitchFaceLod((Scene)(battleScene), (lod));
						return;
					}
					IL_0020:
					num = 1;
					continue;
				}
				break;
			}
			obj = ((Entity)(battleScene)).GetComponent<BattleScriptViewComponent>();
			goto IL_005d;
			IL_005d:
			obj2 = obj;
			num = 3;
			goto IL_0008;
		}

		public static int GetBaseFaceLod(Scene battleScene)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_0069;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			BattleScriptViewComponent battleScriptViewComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					battleScriptViewComponent = (BattleScriptViewComponent)obj2;
					num = ((battleScriptViewComponent != null) ? 1 : 2);
					continue;
				case 1:
					return battleScriptViewComponent.baseFaceLod;
				}
				break;
			}
			obj = ((Entity)(battleScene)).GetComponent<BattleScriptViewComponent>();
			goto IL_0069;
			IL_0069:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		private static void OnForceExitBattle(this BattleScriptViewComponent self, Evt_ForceExitBattle evt)
		{
			Scene scene = ((Entity)(self)).ClientScene();
			Scene scene2 = ((Entity)(self)).CurrentScene();
			((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			TraceRt.ViewEnter((501571302));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (default));
			TraceRt.ViewExit();
			ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
			TraceRt.ViewEnter((110274887));
			((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (default));
			TraceRt.ViewExit();
		}

		private static void OnBattleNewbieGuideWait(this BattleScriptViewComponent self, Evt_BattleNewbieGuideWait evt)
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(evt.Key))
					{
						num = 3;
						break;
					}
					return;
				case 0:
					return;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					break;
				}
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = evt.Key
					}));
					return;
				}
			}
		}

		public static void SetBattleFinish(this BattleScriptViewComponent self)
		{
			self.bBattleFinish = (byte)(1) != 0;
		}

		public static void SetFinishCutsceneEnd(this BattleScriptViewComponent self)
		{
			self.bFinishCutSceneEnd = (byte)(1) != 0;
		}

		private unsafe static void OnPVPCountDownStart(this BattleScriptViewComponent self, Evt_PVPStartCountDown evt)
		{
			((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref self._pvpCountDownId, (evt.seconds), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(self.PVPCountDownCallback)), (((byte)(0))) != 0);
		}

		private static void PVPCountDownCallback(this BattleScriptViewComponent self, double residueTime, double elapseTime, double totalTime)
		{
			int num2 = default;
						goto __obf_state_79_default;
			__obf_state_79_1:
				{
					string text = ZString.Format((string)("{0}秒"), (num2));
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((53337960));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					goto IL_00c4;
				}
			__obf_state_79_default:
				num2 = Mathf.CeilToInt(((float)residueTime));
				if (num2 <= ExprUtility.Add((-201418147), (201418157)))
				{
					goto __obf_state_79_0;
				}
				goto IL_00c4;
			__obf_state_79_0:
				if (num2 > ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_79_1;
				}
				goto IL_00c4;
			__obf_state_79_3:
				{
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_PVPCountDownUpdate
					{
						residueTime = (FP)(residueTime),
						elapseTime = (FP)(elapseTime),
						totalTime = (FP)(totalTime)
					}));
					return;
				}
			IL_00c4:
				goto __obf_state_79_3;


		}

		private unsafe static void OnEnterDecisionPhase(this BattleScriptViewComponent self, Evt_EnterDecisionPhase evt)
		{
			((BattleScriptViewComponent)(self)).DecisionViewContext.teamEditMaxTime = ((FP*)((nint)(&evt.duration)))->AsFloat();
			((BattleScriptViewComponent)(self)).DecisionViewContext.forceOpen = evt.forceOpen;
		}

		public unsafe static void RestoreDecisionView(Scene battleScene, BattleWorldSnapshot snapshot)
		{
			int num = 1;
			BattleScriptViewComponent battleScriptViewComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleScriptViewComponent = ((Entity)(battleScene)).GetComponent<BattleScriptViewComponent>();
					if (battleScriptViewComponent == null)
					{
						return;
					}
					break;
				case 0:
				{
					DecisionViewContext decisionViewContext = ((BattleScriptViewComponent)(battleScriptViewComponent)).DecisionViewContext;
					FP fP = ((BattleWorldSnapshot)(snapshot)).DecisionCountDownTime;
					decisionViewContext.teamEditMaxTime = ((FP*)((nint)(&fP)))->AsFloat();
					((BattleScriptViewComponent)(battleScriptViewComponent)).DecisionViewContext.forceOpen = ((BattleWorldSnapshot)(snapshot)).DecisionForceOpen;
					battleScriptViewComponent.lastDecisionSubState = (EDecisionSubState)ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				}
				num = 0;
			}
		}

		public static void CloseAllUIPanel(Scene clientScene)
		{
			if (clientScene != null)
			{
				switch (0)
				{
				}
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
				{
					PanelName = "BattleActionAtmospherePanel"
				};
				TraceRt.ViewEnter((152849309));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel2 = new Evt_CloseUIPanel
				{
					PanelName = "BattleJumpTextPanel"
				};
				TraceRt.ViewEnter((209037069));
				((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene), (evt_CloseUIPanel2));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel3 = new Evt_CloseUIPanel
				{
					PanelName = "BattleTopHudPanel"
				};
				TraceRt.ViewEnter((332445442));
				((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene), (evt_CloseUIPanel3));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel4 = new Evt_CloseUIPanel
				{
					PanelName = "SkillActivatePanel"
				};
				TraceRt.ViewEnter((529019399));
				((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene), (evt_CloseUIPanel4));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel5 = new Evt_CloseUIPanel
				{
					PanelName = "SideHudPanel"
				};
				TraceRt.ViewEnter((ExprUtility.Add((1866057399), (-1432616931))));
				((ET.EventSystem)(eventSystem5)).Publish((Scene)(clientScene), (evt_CloseUIPanel5));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel6 = new Evt_CloseUIPanel
				{
					PanelName = "TacticHudPanel"
				};
				TraceRt.ViewEnter((352582417));
				((ET.EventSystem)(eventSystem6)).Publish((Scene)(clientScene), (evt_CloseUIPanel6));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem7 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel7 = new Evt_CloseUIPanel
				{
					PanelName = "TeamInfoDetailEntrancePanel"
				};
				TraceRt.ViewEnter((12030886));
				((ET.EventSystem)(eventSystem7)).Publish((Scene)(clientScene), (evt_CloseUIPanel7));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem8 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel8 = new Evt_CloseUIPanel
				{
					PanelName = "BattleTeamEditorPanel"
				};
				TraceRt.ViewEnter((261592363));
				((ET.EventSystem)(eventSystem8)).Publish((Scene)(clientScene), (evt_CloseUIPanel8));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem9 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel9 = new Evt_CloseUIPanel
				{
					PanelName = "ScreenMaskPanel"
				};
				TraceRt.ViewEnter((160968853));
				((ET.EventSystem)(eventSystem9)).Publish((Scene)(clientScene), (evt_CloseUIPanel9));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem10 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel10 = new Evt_CloseUIPanel
				{
					PanelName = "BattleAgainstOpeningPanel"
				};
				TraceRt.ViewEnter((2521834));
				((ET.EventSystem)(eventSystem10)).Publish((Scene)(clientScene), (evt_CloseUIPanel10));
				TraceRt.ViewExit();
				ET.EventSystem eventSystem11 = ET.Singleton<ET.EventSystem>.Instance;
				Evt_CloseUIPanel evt_CloseUIPanel11 = new Evt_CloseUIPanel
				{
					PanelName = "BattleAgainstEndingPanel"
				};
				TraceRt.ViewEnter((318973472));
				((ET.EventSystem)(eventSystem11)).Publish((Scene)(clientScene), (evt_CloseUIPanel11));
				TraceRt.ViewExit();
			}
		}

		public static void ToggleAI(Scene battleScene)
		{
			BattleScriptComponentViewSystem.ResetForBattleRestart((Scene)(battleScene));
			TraceRt.ViewEnter((256130194));
			BattleAPI.ToggleAI((Scene)(battleScene));
			TraceRt.ViewExit();
		}

		public static void ResetForBattleRestart(Scene battleScene)
		{
			BattleScriptComponentViewSystem.StopPlayingPresentation((Scene)(battleScene), (((byte)(1))) != 0);
			BattleTurnResComponentSystem.PrepareForBattleRestart((Scene)(battleScene));
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			TraceRt.ViewEnter((300133337));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(battleScene), (default));
			TraceRt.ViewExit();
			ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
			TraceRt.ViewEnter((ExprUtility.Xor((-1820150975), (-2031690193))));
			((ET.EventSystem)(eventSystem2)).Publish((Scene)(battleScene), (default));
			TraceRt.ViewExit();
		}

		public unsafe static void StopPlayingPresentation(Scene battleScene, bool stopAudio)
		{
			int num = 2;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref BattleWorldTeam reference = default;
			int num2 = default;
			UnitView unitView = default;
			VGameAudioManager vGameAudioManager2 = default;
			EffectSystem effectSystem2 = default;
			Scene scene = default;
			LightGOCollectorComponent lightGOCollectorComponent2 = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 16:
				{
					UnitView unitView2 = UnitViewRegistry.ViewOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num2))));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 10;
					}
					else
					{
						unitView = unitView2;
						num = 14;
					}
					break;
				}
				case 15:
					((VGameAudioManager)(vGameAudioManager2)).StopAll();
					goto case 7;
				case 20:
				{
					TraceRt.ViewEnter((147118606));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(battleScene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 1;
						break;
					}
					goto IL_0067;
				}
				default:
				{
					EffectSystem effectSystem = ET.Singleton<EffectSystem>.Instance;
					if (effectSystem == null)
					{
						effectSystem2 = effectSystem;
						num = 12;
					}
					else
					{
						effectSystem2 = effectSystem;
						num = 19;
					}
					break;
				}
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = scene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = "BattleAgainstOpeningPanel"
					};
					TraceRt.ViewEnter((223501005));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = scene;
					Evt_CloseUIPanel evt_CloseUIPanel2 = new Evt_CloseUIPanel
					{
						PanelName = "BattleAgainstEndingPanel"
					};
					TraceRt.ViewEnter((229739924));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene3), (evt_CloseUIPanel2));
					TraceRt.ViewExit();
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene4 = scene;
					Evt_CloseUIPanel evt_CloseUIPanel3 = new Evt_CloseUIPanel
					{
						PanelName = "ScreenMaskPanel"
					};
					TraceRt.ViewEnter((262609351));
					((ET.EventSystem)(eventSystem3)).Publish((Scene)(scene4), (evt_CloseUIPanel3));
					TraceRt.ViewExit();
					return;
				}
				case 8:
					num = ((num2 >= reference.MemberCount) ? 4 : 16);
					break;
				case 13:
					obj2 = ((Entity)(battleScene)).ClientScene();
					goto IL_03d9;
				case 9:
				{
					VGameAudioManager vGameAudioManager = VGameAudioManager.Instance;
					if (vGameAudioManager == null)
					{
						vGameAudioManager2 = vGameAudioManager;
						num = 7;
					}
					else
					{
						vGameAudioManager2 = vGameAudioManager;
						num = 15;
					}
					break;
				}
				case 6:
					((LightGOCollectorComponent)(lightGOCollectorComponent2)).ClearLightGo();
					goto case 3;
				case 19:
					((EffectSystem)(effectSystem2)).ClearAll();
					goto case 12;
				case 1:
					num3 = 0;
					goto IL_00a4;
				case 4:
					num3 += 1;
					goto IL_00a4;
				case 5:
					if (num3 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
					{
						goto IL_0067;
					}
					num = 17;
					break;
				case 17:
					reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3));
					num2 = 0;
					goto IL_0105;
				case 7:
					num = 20;
					break;
				case 14:
				{
					LightGOCollectorComponent lightGOCollectorComponent = ((Entity)(unitView)).GetComponent<LightGOCollectorComponent>();
					if (lightGOCollectorComponent == null)
					{
						lightGOCollectorComponent2 = lightGOCollectorComponent;
						num = 3;
					}
					else
					{
						lightGOCollectorComponent2 = lightGOCollectorComponent;
						num = 6;
					}
					break;
				}
				case 3:
				case 10:
					num = 18;
					break;
				case 18:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0105;
				case 11:
					scene = (Scene)obj;
					if (scene != null)
					{
						num = 0;
						break;
					}
					return;
				case 12:
					{
						if (stopAudio)
						{
							num = 9;
							break;
						}
						goto case 7;
					}
					IL_0105:
					num = 8;
					break;
					IL_03d9:
					obj = obj2;
					num = 11;
					break;
					IL_00a4:
					num = 5;
					break;
					IL_0067:
					if (battleScene != null)
					{
						num = 13;
						break;
					}
					obj2 = null;
					goto IL_03d9;
				}
			}
		}

		[AsyncStateMachine(typeof(<ShowBattleUIPanel>d__32))]
		public unsafe static ETTask ShowBattleUIPanel(Scene clientScene)
		{
			<ShowBattleUIPanel>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleScriptComponentViewSystem.<ShowBattleUIPanel>d__32*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterPreBattle_View>d__33))]
		public unsafe static ETTask EnterPreBattle_View(Scene battleScene, int handler = -1)
		{
			<EnterPreBattle_View>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.battleScene = battleScene;
			obj.handler = handler;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleScriptComponentViewSystem.<EnterPreBattle_View>d__33*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void StartBattleOpRunStart_View(Scene battleScene)
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_80_default;
			__obf_state_80_default:
				{
					TraceRt.ViewEnter((ExprUtility.Add((615829516), (-126934809))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(battleScene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_80_2;
					}
					return;
				}
			__obf_state_80_2:
				if (!((BattleWorldSnapshot)(battleWorldSnapshot)).SkipOpening)
				{
					goto __obf_state_80_1;
				}
				return;
			__obf_state_80_1:
				{
					int num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					int num3 = 338;
					int num4 = 1;
					int num5 = 1;
					int num6 = 0;
					int num7 = 1;
					TraceRt.ViewEnter((121575851));
					BattleAPI.PostInput((Scene)(battleScene), (num2), (EInputKey)(num3), (((byte)num4)) != 0, (((byte)num5)) != 0, (num6), (((byte)num7)) != 0);
					TraceRt.ViewExit();
					int num8 = ((BattleWorldSnapshot)(battleWorldSnapshot)).OpponentTeamId;
					int num9 = ExprUtility.Multiply((83852859), (1658391011));
					int num10 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num11 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num12 = 0;
					int num13 = ExprUtility.Xor((-2097817526), (-2097817525));
					TraceRt.ViewEnter((468624448));
					BattleAPI.PostInput((Scene)(battleScene), (num8), (EInputKey)(num9), (((byte)num10)) != 0, (((byte)num11)) != 0, (num12), (((byte)num13)) != 0);
					TraceRt.ViewExit();
					return;
				}


		}

		public static void OnLoadinEnd(this BattleScriptViewComponent self, EVT_HideLoading argv)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<EVT_HideLoading>)(self.onHideLoading));
			int num = ((SceneComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<SceneComponent>())).RegisterBeforeLoadingEndHandler();
			((ETTask)(BattleScriptComponentViewSystem.EnterPreBattle_View((Scene)(((Entity)(self)).GetParent<Scene>()), (num)))).Coroutine();
		}
	}
}
