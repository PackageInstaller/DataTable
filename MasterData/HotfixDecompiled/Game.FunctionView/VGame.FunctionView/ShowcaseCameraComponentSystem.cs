namespace VGame.FunctionView
{
	[FriendOf(typeof(ShowcaseCameraComponent))]
	[FriendOf(typeof(CameraComponent))]
	public static class ShowcaseCameraComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_ShowcaseCameraComponent_AwakeSystem : AwakeSystem<ShowcaseCameraComponent>
		{
			protected override void Awake(ShowcaseCameraComponent self)
			{
				ShowcaseCameraComponentSystem.Awake((ShowcaseCameraComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CompleteShowcaseBattleCameraHandoffAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CameraComponent self;

			private Scene <scene>5__2;

			private Scene <clientScene>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 9);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (!((Entity)(self)).IsDisposed)
							{
								num2 = 8;
								continue;
							}
							break;
						case 4:
							if (!((CameraComponent)(self)).IsShowcaseSingleCamera())
							{
								break;
							}
							num2 = 2;
							continue;
						default:
							<scene>5__2 = ((Entity)(self)).CurrentScene();
							<clientScene>5__3 = ((Entity)(self)).ClientScene();
							goto IL_00de;
						case 8:
							if (!((Entity)(<scene>5__2)).IsDisposed)
							{
								num2 = 5;
								continue;
							}
							break;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0184;
						case 0:
							if (((Scene)(<clientScene>5__3)).CurrentScene() == <scene>5__2)
							{
								num2 = 4;
								continue;
							}
							break;
						case 5:
							if (!((Entity)(<clientScene>5__3)).IsDisposed)
							{
								num2 = 0;
								continue;
							}
							break;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_00de;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0184;
						case 3:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_00de:
							num2 = 1;
							continue;
							IL_0184:
							num2 = 7;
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
					<scene>5__2 = null;
					<clientScene>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
				<clientScene>5__3 = null;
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

		public const float CamBack = 6f;

		public const float CamHeight = 2.5f;

		public const float LookHeight = 1.2f;

		public const float CamSideSign = -1f;

		public const string MainCamStage1Key = "XingTong_10000000_GameReadyL_01_Loop_Cam01_CAC.Asset";

		public const string MainCamStage2EnterKey = "XingTong_10000000_GameReadyL_02_Cam01_CAC.Asset";

		public const string MainCamStage2LoopKey = "XingTong_10000000_GameReadyL_02_Loop_Cam01_CAC.Asset";

		public const string MainCamStage3EnterKey = "XingTong_10000000_GameReadyL_03_Cam01_CAC.Asset";

		public const string MainCamStage3LoopKey = "XingTong_10000000_GameReadyL_03_Loop_Cam01_CAC.Asset";

		public const int SegmentTimeoutMs = 5000;

		private const float BattleHandoffWaitSeconds = 0.35f;

		private const string SingleCameraLockOwner = "ShowcaseSingleCamera";

		private const string OpeningRunLeftCurveName = "XingTong_10000000_GameReady4L_01_Cam01_CAC";

		private const string OpeningRunRightCurveName = "DongAiLi_10500000_GameReady4R_01_Cam01_CAC";

		public static bool IsShowcaseSingleCamera(this CameraComponent self)
		{
			int num = 2;
			ShowcaseCameraComponent showcaseCameraComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return showcaseCameraComponent.IsSingleCamera;
				}
				ShowcaseCameraComponent showcaseCameraComponent2 = ((Entity)(self)).GetComponent<ShowcaseCameraComponent>();
				if (showcaseCameraComponent2 == null)
				{
					showcaseCameraComponent = showcaseCameraComponent2;
					num = 0;
				}
				else
				{
					showcaseCameraComponent = showcaseCameraComponent2;
					num = 1;
				}
			}
		}

		public unsafe static void EnterShowcaseSingleCamera(this CameraComponent self)
		{
			int num = 1;
			Camera camera3 = default;
			ShowcaseCameraComponent showcaseCameraComponent = default;
			ShowcaseCameraComponent showcaseCameraComponent4 = default;
			CinemachineBrain cinemachineBrain = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			int num4 = default;
			Vector3 vector5 = default;
			Vector3 vector2 = default;
			Camera camera = default;
			ShowcaseCameraComponent showcaseCameraComponent2 = default;
			int originMainBrainEnabled = default;
			Vector3 vector = default;
			while (true)
			{
				ShowcaseCameraComponent showcaseCameraComponent3;
				int num5;
				switch (num)
				{
				case 4:
					((GameObject)(((UnityEngine.Component)(camera3)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0311;
				default:
				{
					TraceRt.ViewEnter((13538472));
					ShowcaseCameraComponent showcaseCameraComponent6 = ((Entity)(self)).GetOrAddComponent<ShowcaseCameraComponent>();
					TraceRt.ViewExit();
					showcaseCameraComponent = showcaseCameraComponent6;
					if (showcaseCameraComponent.IsSingleCamera)
					{
						return;
					}
					num = 7;
					break;
				}
				case 5:
					showcaseCameraComponent3 = showcaseCameraComponent4;
					num5 = 0;
					goto IL_040c;
				case 3:
					((Behaviour)(cinemachineBrain)).enabled = (((byte)(0))) != 0;
					goto IL_031d;
				case 11:
					if (!ShowcaseCameraComponentSystem.TryShowcaseTeams((BattleWorldSnapshot)(battleWorldSnapshot), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num4))))
					{
						goto IL_0305;
					}
					num = 13;
					break;
				case 12:
					((CameraComponent)(self)).LockAnimationCamera((string)("ShowcaseSingleCamera"));
					showcaseCameraComponent.SingleAnimationLocked = (byte)(1) != 0;
					camera3 = ((CameraComponent)(self)).GetSubCamera();
					if ((UnityEngine.Object)(camera3) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0311;
				case 10:
					vector5 = Vector3.right;
					goto IL_016f;
				case 0:
					throw new InvalidOperationException("Showcase camera teams are not ready");
				case 6:
					showcaseCameraComponent3 = showcaseCameraComponent4;
					num5 = (((Behaviour)(cinemachineBrain)).enabled ? 1 : 0);
					goto IL_040c;
				case 2:
				{
					Vector3 vector6 = Vector3.Cross((((Vector3*)((nint)(&vector5)))->normalized), (Vector3.up));
					vector2 = (((Vector3*)((nint)(&vector6)))->normalized) * (943836882);
					((CameraComponent)(self)).ClosePrebattleCamera();
					((CameraComponent)(self)).StopAnimeCamera();
					((CameraComponent)(self)).UpdateCamera();
					((CameraComponent)(self)).SetCameraTarget();
					((CameraComponent)(self)).InitCamState();
					((CameraComponent)(self)).UpdateCameraBrain();
					((CameraComponent)(self)).ForceCompleteCameraBlend();
					((CameraComponent)(self)).UpdateCameraBrain();
					cinemachineBrain = ((UnityEngine.Component)(camera)).GetComponent<CinemachineBrain>();
					showcaseCameraComponent.MainCamera = camera;
					ShowcaseCameraComponent showcaseCameraComponent5 = showcaseCameraComponent;
					if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
					{
						showcaseCameraComponent4 = showcaseCameraComponent5;
						num = 6;
					}
					else
					{
						showcaseCameraComponent4 = showcaseCameraComponent5;
						num = 5;
					}
					break;
				}
				case 9:
					showcaseCameraComponent2.OriginMainBrainEnabled = (byte)originMainBrainEnabled != 0;
					showcaseCameraComponent.OriginMainMask = ((Camera)(camera)).cullingMask;
					showcaseCameraComponent.OriginMainFov = ((Camera)(camera)).fieldOfView;
					showcaseCameraComponent.OriginMainRect = ((Camera)(camera)).rect;
					showcaseCameraComponent.OriginMainOrthographic = ((Camera)(camera)).orthographic;
					showcaseCameraComponent.OriginMainOrthoSize = ((Camera)(camera)).orthographicSize;
					showcaseCameraComponent.IsSingleCamera = (byte)(1) != 0;
					if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_031d;
				case 7:
				{
					camera = ((CameraComponent)(self)).GetMainCamera();
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((314484304));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0305;
				}
				case 13:
				{
					Vector3 vector3 = ShowcaseCameraComponentSystem.GetShowcaseTeamAnchor((BattleWorldSnapshot)(battleWorldSnapshot), (num3));
					Vector3 vector4 = ShowcaseCameraComponentSystem.GetShowcaseTeamAnchor((BattleWorldSnapshot)(battleWorldSnapshot), (num4));
					vector = ((vector3) + (vector4)) * (1671585825);
					vector5 = (vector4) - (vector3);
					vector5.y = 1913848805;
					if (((Vector3*)((nint)(&vector5)))->sqrMagnitude < 240918158)
					{
						num = 10;
						break;
					}
					goto IL_016f;
				}
				case 8:
					{
						((Camera)(camera)).rect = (new Rect(1913848805, 1913848805, 1908845755, 1908845755));
						((Camera)(camera)).orthographic = (((byte)(0))) != 0;
						Camera camera2 = camera;
						int num2 = ((Camera)(camera2)).cullingMask;
						string[] array = new string[2];
						array[0] = "Player";
						array[1] = "Npc";
						((Camera)(camera2)).cullingMask = (num2 | LayerMask.GetMask((array)));
						ShowcaseCameraComponentSystem.PlaceCamera((Camera)(camera), (vector), (vector2), (ShowcaseCamAnimState)(showcaseCameraComponent.MainAnim));
						return;
					}
					IL_031d:
					num = 12;
					break;
					IL_040c:
					originMainBrainEnabled = num5;
					showcaseCameraComponent2 = showcaseCameraComponent3;
					num = 9;
					break;
					IL_016f:
					num = 2;
					break;
					IL_0311:
					num = 8;
					break;
					IL_0305:
					num = 0;
					break;
				}
			}
		}

		public static void UpdateShowcaseSingleCamera(this CameraComponent self)
		{
			int num = 16;
			ShowcaseCameraComponent showcaseCameraComponent = default;
			float num8 = default;
			bool flag = default;
			int num6 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				int num5;
				int num4;
				int num2;
				switch (num)
				{
				case 11:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_030f;
				case 15:
					((CameraComponent)(self)).UpdateCamera();
					showcaseCameraComponent = ((Entity)(self)).GetComponent<ShowcaseCameraComponent>();
					if (!((CameraComponent)(self)).bEditeMode)
					{
						num = 14;
						break;
					}
					goto IL_018a;
				case 10:
					ShowcaseCameraComponentSystem.OnShowcaseRealBattleStart((CameraComponent)(self));
					num8 = Time.realtimeSinceStartup;
					if (showcaseCameraComponent.BattleHandoffDeadline == 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_01a0;
				case 2:
					((CameraComponent)(self)).DoCMDList();
					num = ((!ShowcaseCameraComponentSystem.IsShowcaseBattleAnimationReady((CameraComponent)(self), (ShowcaseCameraComponent)(showcaseCameraComponent))) ? 11 : 0);
					break;
				case 17:
					flag = (byte)num6 != 0;
					if (showcaseCameraComponent.BattleHandoffPending & flag)
					{
						num = 13;
						break;
					}
					goto IL_0082;
				case 18:
					if (!(num8 >= showcaseCameraComponent.BattleHandoffDeadline))
					{
						goto IL_0082;
					}
					goto IL_01ab;
				case 4:
					ShowcaseCameraComponentSystem.CompleteShowcaseBattleCameraHandoff((CameraComponent)(self), (ShowcaseCameraComponent)(showcaseCameraComponent));
					return;
				case 13:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((30852932));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.CurrentFrame((Scene)(scene));
					TraceRt.ViewExit();
					if (battleWorldSnapshot2 == null)
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 1;
					}
					else
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 8;
					}
					break;
				}
				case 5:
					if (num7 == 0)
					{
						num = 18;
						break;
					}
					goto IL_01ab;
				default:
					if (((CameraComponent)(self)).IsShowcaseSingleCamera())
					{
						num = 15;
						break;
					}
					return;
				case 7:
					showcaseCameraComponent.BattleHandoffDeadline = num8 + -1446002369;
					ShowcaseCameraComponentSystem.PrepareShowcaseBattleCameraHandoff((CameraComponent)(self));
					goto IL_01a0;
				case 14:
					if ((UnityEngine.Object)(showcaseCameraComponent.MainCamera) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_018a;
				case 9:
					num4 = (((Behaviour)(showcaseCameraComponent.MainCamera)).isActiveAndEnabled ? 1 : 0);
					goto IL_02db;
				case 0:
					num5 = (ShowcaseCameraComponentSystem.IsOpeningRunCurve((CameraAnimationCruve)(self.CamAnimeCruve)) ? 1 : 0);
					goto IL_030f;
				case 3:
					if (((showcaseCameraComponent.BattleHandoffReady ? 1 : 0) == 0) | flag)
					{
						num = 12;
						break;
					}
					return;
				case 12:
					((CameraComponent)(self)).ShowcaseCamLateUpdate();
					return;
				case 19:
					num4 = 0;
					goto IL_02db;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0302;
				case 6:
					if (num3 != 0)
					{
						num = 10;
						break;
					}
					goto IL_0082;
				case 8:
					{
						num2 = (((BattleWorldSnapshot)(battleWorldSnapshot)).RealStartBattle ? 1 : 0);
						goto IL_0302;
					}
					IL_0082:
					num = 3;
					break;
					IL_0302:
					num3 = num2;
					num = 6;
					break;
					IL_02db:
					num6 = num4;
					num = 17;
					break;
					IL_030f:
					num7 = num5;
					num = 5;
					break;
					IL_018a:
					num = 19;
					break;
					IL_01a0:
					num = 2;
					break;
					IL_01ab:
					num = 4;
					break;
				}
			}
		}

		private static bool IsOpeningRunCurve(CameraAnimationCruve curve)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((UnityEngine.Object)(curve)).name == "XingTong_10000000_GameReady4L_01_Cam01_CAC") ? 1 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = ((UnityEngine.Object)(curve) != (UnityEngine.Object)(null) ? 2 : 3);
					break;
				case 4:
					return ((UnityEngine.Object)(curve)).name == "DongAiLi_10500000_GameReady4R_01_Cam01_CAC";
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool IsShowcaseBattleAnimationReady(this CameraComponent self, ShowcaseCameraComponent showcase)
		{
			CameraAnimationCruve camAnimeCruve = default;
						goto __obf_state_136_default;
			__obf_state_136_5:
				if ((UnityEngine.Object)(self.animeCamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_136_13;
				}
				goto IL_0297;
			__obf_state_136_10:
				if (((AnimationCurve)(camAnimeCruve.rotationCurveX)).length > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_136_12;
				}
				goto IL_0297;
			__obf_state_136_7:
				if (((AnimationCurve)(camAnimeCruve.rotationCurveZ)).length > 0)
				{
					goto __obf_state_136_9;
				}
				goto IL_0297;
			__obf_state_136_9:
				return ((AnimationCurve)(camAnimeCruve.rotationCurveW)).length > 0;
			__obf_state_136_2:
				if (((AnimationCurve)(camAnimeCruve.positionCurveX)).length > 0)
				{
					goto __obf_state_136_0;
				}
				goto IL_0297;
			__obf_state_136_3:
				if (((CinemachineVirtualCameraBase)(self.animeCamera)).Priority > 0)
				{
					goto __obf_state_136_8;
				}
				goto IL_0297;
			__obf_state_136_4:
				if (((AnimationCurve)(camAnimeCruve.positionCurveZ)).length > 0)
				{
					goto __obf_state_136_10;
				}
				goto IL_0297;
			__obf_state_136_8:
				if ((UnityEngine.Object)(self.animeCameraTarget) != (UnityEngine.Object)(null))
				{
					goto __obf_state_136_6;
				}
				goto IL_0297;
			__obf_state_136_default:
				camAnimeCruve = self.CamAnimeCruve;
				if (self.curAnimeRegID >= showcase.BattleHandoffFirstRegID)
				{
					goto __obf_state_136_5;
				}
				goto IL_0297;
			__obf_state_136_14:
				if (((CameraAnimationCruve)(camAnimeCruve)).bVaild)
				{
					goto __obf_state_136_1;
				}
				goto IL_0297;
			__obf_state_136_1:
				if (camAnimeCruve.FovCurve != null)
				{
					goto __obf_state_136_2;
				}
				goto IL_0297;
			__obf_state_136_0:
				if (((AnimationCurve)(camAnimeCruve.positionCurveY)).length > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_136_4;
				}
				goto IL_0297;
			__obf_state_136_12:
				if (((AnimationCurve)(camAnimeCruve.rotationCurveY)).length > 0)
				{
					goto __obf_state_136_7;
				}
				goto IL_0297;
			__obf_state_136_6:
				if ((UnityEngine.Object)(camAnimeCruve) != (UnityEngine.Object)(null))
				{
					goto __obf_state_136_14;
				}
				goto IL_0297;
			__obf_state_136_13:
				if (((Behaviour)(self.animeCamera)).isActiveAndEnabled)
				{
					goto __obf_state_136_3;
				}
				goto IL_0297;
			__obf_state_136_15:
				{
					return (byte)(0) != 0;
				}
			IL_0297:
				goto __obf_state_136_15;


		}

		public static void AllowShowcaseOpeningCamera(this CameraComponent self)
		{
			int num = 1;
			ShowcaseCameraComponent showcaseCameraComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CameraComponent)(self)).UnlockAnimationCamera((string)("ShowcaseSingleCamera"));
					showcaseCameraComponent.SingleAnimationLocked = (byte)(0) != 0;
					return;
				case 0:
					if (showcaseCameraComponent.SingleAnimationLocked)
					{
						num = 2;
						continue;
					}
					return;
				}
				showcaseCameraComponent = ((Entity)(self)).GetComponent<ShowcaseCameraComponent>();
				if (showcaseCameraComponent != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void ExitShowcaseSingleCamera(this CameraComponent self)
		{
			ShowcaseCameraComponent showcaseCameraComponent = default;
			Camera mainCamera = default;
			CinemachineBrain cinemachineBrain = default;
						goto __obf_state_137_default;
			__obf_state_137_2:
				showcaseCameraComponent.BattleHandoffReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				showcaseCameraComponent.BattleHandoffFirstRegID = 0;
				showcaseCameraComponent.BattleHandoffDeadline = 1913848805;
				((CameraComponent)(self)).AllowShowcaseOpeningCamera();
				showcaseCameraComponent.IsSingleCamera = (byte)(0) != 0;
				ShowcaseCameraComponentSystem.ResetAnim((ShowcaseCamAnimState)(showcaseCameraComponent.MainAnim));
				mainCamera = showcaseCameraComponent.MainCamera;
				if ((UnityEngine.Object)(mainCamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_137_7;
				}
				goto IL_0160;
			__obf_state_137_default:
				showcaseCameraComponent = ((Entity)(self)).GetComponent<ShowcaseCameraComponent>();
				if (showcaseCameraComponent == null)
				{
					return;
				}
				goto __obf_state_137_6;
			__obf_state_137_4:
				((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent<Evt_RealBattleStart>((System.Action)(new System.Action(self.OnShowcaseRealBattleStart)));
				showcaseCameraComponent.BattleHandoffPending = (byte)(0) != 0;
				goto IL_0032;
			__obf_state_137_1:
				if (showcaseCameraComponent.BattleHandoffPending)
				{
					goto __obf_state_137_4;
				}
				goto IL_0032;
			__obf_state_137_6:
				if (!showcaseCameraComponent.IsSingleCamera)
				{
					return;
				}
				goto __obf_state_137_1;
			__obf_state_137_7:
				((Camera)(mainCamera)).cullingMask = (showcaseCameraComponent.OriginMainMask);
				((Camera)(mainCamera)).fieldOfView = (showcaseCameraComponent.OriginMainFov);
				((Camera)(mainCamera)).orthographic = ((showcaseCameraComponent.OriginMainOrthographic ? ((byte)1) : ((byte)0))) != 0;
				((Camera)(mainCamera)).orthographicSize = (showcaseCameraComponent.OriginMainOrthoSize);
				((Camera)(mainCamera)).rect = (showcaseCameraComponent.OriginMainRect);
				((Camera)(mainCamera)).ResetProjectionMatrix();
				cinemachineBrain = ((UnityEngine.Component)(mainCamera)).GetComponent<CinemachineBrain>();
				if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_137_3;
				}
				goto IL_0160;
			__obf_state_137_3:
				((Behaviour)(cinemachineBrain)).enabled = ((showcaseCameraComponent.OriginMainBrainEnabled ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0160;
			__obf_state_137_0:
				{
					showcaseCameraComponent.MainCamera = null;
					return;
				}
			IL_0160:
				goto __obf_state_137_0;
			IL_0032:
				goto __obf_state_137_2;


		}

		public static void BeginShowcaseBattleCameraHandoff(this CameraComponent self)
		{
			int num = 1;
			ShowcaseCameraComponent showcaseCameraComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (showcaseCameraComponent.IsSingleCamera)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (!showcaseCameraComponent.BattleHandoffPending)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					showcaseCameraComponent.BattleHandoffPending = (byte)(1) != 0;
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent<Evt_RealBattleStart>((System.Action)(new System.Action(self.OnShowcaseRealBattleStart)), (((byte)(0))) != 0);
					return;
				}
				showcaseCameraComponent = ((Entity)(self)).GetComponent<ShowcaseCameraComponent>();
				if (showcaseCameraComponent != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private static void OnShowcaseRealBattleStart(this CameraComponent self)
		{
			int num = 0;
			ShowcaseCameraComponent showcaseCameraComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!showcaseCameraComponent.IsSingleCamera)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					if (showcaseCameraComponent.BattleHandoffPending)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (!showcaseCameraComponent.BattleHandoffReady)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					showcaseCameraComponent.BattleHandoffReady = (byte)(1) != 0;
					showcaseCameraComponent.BattleHandoffFirstRegID = self.animeRegIDMax;
					((CameraComponent)(self)).AllowShowcaseOpeningCamera();
					return;
				}
				showcaseCameraComponent = ((Entity)(self)).GetComponent<ShowcaseCameraComponent>();
				if (showcaseCameraComponent == null)
				{
					return;
				}
				num = 4;
			}
		}

		private static void PrepareShowcaseBattleCameraHandoff(this CameraComponent self)
		{
			int value = default;
						goto __obf_state_138_default;
			__obf_state_138_default:
				FakeViewComponentSystem.SetFakeViewState((Scene)(((Entity)(self)).CurrentScene()), (((byte)(0))) != 0);
				((CameraComponent)(self)).SetCameraTarget();
				if (self._modeID >= 0)
				{
					goto __obf_state_138_2;
				}
				goto IL_0022;
			__obf_state_138_3:
				if ((UnityEngine.Object)(self.vCams[self._modeID]) == (UnityEngine.Object)(null))
				{
					goto IL_0022;
				}
				return;
			__obf_state_138_0:
				if (self.vCamsNameDic.TryGetValue((ECameraTemplateType)ExprUtility.Multiply((-1691519837), (0)), out value))
				{
					goto __obf_state_138_4;
				}
				return;
			__obf_state_138_4:
				((CameraComponent)(self)).modeId = (value);
				((CameraComponent)(self)).ActivateVCam((value));
				return;
			__obf_state_138_2:
				{
					if (self._modeID < self.vCams.Count)
					{
						goto __obf_state_138_3;
					}
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_138_0;


		}

		private static void CompleteShowcaseBattleCameraHandoff(this CameraComponent self, ShowcaseCameraComponent showcase)
		{
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
						goto __obf_state_139_default;
			__obf_state_139_3:
				if ((UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(self.PrebattleCamera))
				{
					goto IL_0078;
				}
				goto IL_00e9;
			__obf_state_139_default:
				cinemachineVirtualCamera = ((CameraComponent)(self)).GetCurVCam();
				if (!ShowcaseCameraComponentSystem.IsShowcaseBattleAnimationReady((CameraComponent)(self), (ShowcaseCameraComponent)(showcase)))
				{
					goto __obf_state_139_1;
				}
				goto IL_00e9;
			__obf_state_139_5:
				if (((Behaviour)(cinemachineVirtualCamera)).isActiveAndEnabled)
				{
					goto __obf_state_139_0;
				}
				goto IL_0078;
			__obf_state_139_6:
				((CameraComponent)(self)).InitCamState();
				((CameraComponent)(self)).DoCMDList();
				goto IL_00e9;
			__obf_state_139_0:
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(self.animeCamera))
				{
					goto __obf_state_139_3;
				}
				goto IL_0078;
			__obf_state_139_1:
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_139_5;
				}
				goto IL_0078;
			__obf_state_139_2:
				{
					((CameraComponent)(self)).ForceCompleteCameraBlend();
					((CameraComponent)(self)).ClearAllTemporaryVCams();
					((CameraComponent)(self)).ExitShowcaseSingleCamera();
					((CameraComponent)(self)).UpdateBattleCameraState();
					((CameraComponent)(self)).UpdateCameraBrain();
					return;
				}
			IL_00e9:
				goto __obf_state_139_2;
			IL_0078:
				goto __obf_state_139_6;


		}

		[AsyncStateMachine(typeof(<CompleteShowcaseBattleCameraHandoffAsync>d__25))]
		public unsafe static ETTask CompleteShowcaseBattleCameraHandoffAsync(this CameraComponent self)
		{
			<CompleteShowcaseBattleCameraHandoffAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowcaseCameraComponentSystem.<CompleteShowcaseBattleCameraHandoffAsync>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[EntitySystem]
		private static void Awake(this ShowcaseCameraComponent self)
		{
			self.MainAnim = new ShowcaseCamAnimState();
			self.IsSingleCamera = (byte)(0) != 0;
			self.SingleAnimationLocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			self.BattleHandoffPending = (byte)(0) != 0;
			self.BattleHandoffReady = (byte)(0) != 0;
			self.BattleHandoffFirstRegID = 0;
			self.BattleHandoffDeadline = 1913848805;
			self.MainCamera = null;
		}

		public static void PlayShowcaseCamSegment(this CameraComponent self, EShowcaseCamSegment segment, Func<bool> canStart = null)
		{
			int num = 2;
			int num2 = default;
			ShowcaseCamAnimState mainAnim = default;
			ShowcaseCameraComponent showcaseCameraComponent = default;
			object obj = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
				{
					bool flag = (byte)num2 != 0;
					mainAnim = showcaseCameraComponent.MainAnim;
					ShowcaseCameraComponentSystem.LoadSegment((ShowcaseCamAnimState)(mainAnim), (string)(ShowcaseCameraComponentSystem.GetSegmentKey((EShowcaseCamSegment)((int)segment))), ((flag ? ((byte)1) : ((byte)0))) != 0);
					obj = mainAnim?.Cruve;
					num = 1;
					break;
				}
				default:
					showcaseCameraComponent = ((Entity)(self)).GetComponent<ShowcaseCameraComponent>();
					if (showcaseCameraComponent == null)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0043;
				case 3:
					if (segment != (EShowcaseCamSegment)2)
					{
						num = 8;
						break;
					}
					goto IL_00f2;
				case 0:
					num3 = 1;
					goto IL_011e;
				case 8:
					num3 = ((segment == (EShowcaseCamSegment)ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 0);
					goto IL_011e;
				case 7:
					mainAnim.CanStart = canStart;
					goto IL_0043;
				case 4:
					if (!showcaseCameraComponent.IsSingleCamera)
					{
						return;
					}
					if (segment != EShowcaseCamSegment.Stage1)
					{
						num = 3;
						break;
					}
					goto IL_00f2;
				case 5:
					{
						ShowcaseCameraComponentSystem.EvaluateAnim((ShowcaseCamAnimState)(mainAnim), (Camera)(showcaseCameraComponent.MainCamera), (1913848805));
						return;
					}
					IL_0043:
					num = 5;
					break;
					IL_011e:
					num2 = num3;
					num = 6;
					break;
					IL_00f2:
					num = 0;
					break;
				}
			}
		}

		public static bool IsShowcaseCamSegmentFinished(this CameraComponent self)
		{
			ShowcaseCameraComponent showcaseCameraComponent = default;
						goto __obf_state_140_default;
			__obf_state_140_default:
				showcaseCameraComponent = ((Entity)(self)).GetComponent<ShowcaseCameraComponent>();
				if (showcaseCameraComponent != null)
				{
					goto __obf_state_140_2;
				}
				goto IL_004b;
			__obf_state_140_3:
				return (byte)(1) != 0;
			__obf_state_140_2:
				if (showcaseCameraComponent.IsSingleCamera)
				{
					goto __obf_state_140_1;
				}
				goto IL_004b;
			__obf_state_140_1:
				{
					return ShowcaseCameraComponentSystem.IsAnimFinished((ShowcaseCamAnimState)(showcaseCameraComponent.MainAnim));
				}
			IL_004b:
				goto __obf_state_140_3;


		}

		public static void ShowcaseCamLateUpdate(this CameraComponent self)
		{
			ShowcaseCamAnimState mainAnim = default;
			ShowcaseCameraComponent showcaseCameraComponent = default;
						goto __obf_state_141_default;
			__obf_state_141_4:
				mainAnim = showcaseCameraComponent.MainAnim;
				if (mainAnim != null)
				{
					goto __obf_state_141_3;
				}
				goto IL_00a6;
			__obf_state_141_default:
				showcaseCameraComponent = ((Entity)(self)).GetComponent<ShowcaseCameraComponent>();
				if (showcaseCameraComponent == null)
				{
					return;
				}
				goto __obf_state_141_0;
			__obf_state_141_1:
				mainAnim.CanStart = null;
				goto IL_00a6;
			__obf_state_141_2:
				if (!mainAnim.CanStart())
				{
					return;
				}
				goto __obf_state_141_1;
			__obf_state_141_0:
				if (!showcaseCameraComponent.IsSingleCamera)
				{
					return;
				}
				goto __obf_state_141_4;
			__obf_state_141_3:
				if (mainAnim.CanStart != null)
				{
					goto __obf_state_141_2;
				}
				goto IL_00a6;
			__obf_state_141_5:
				{
					ShowcaseCameraComponentSystem.EvaluateAnim((ShowcaseCamAnimState)(mainAnim), (Camera)(showcaseCameraComponent.MainCamera), (Time.deltaTime));
					return;
				}
			IL_00a6:
				goto __obf_state_141_5;


		}

		private static bool IsAnimFinished(ShowcaseCamAnimState anim)
		{
			int num;
			if (anim != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0067;
			IL_0067:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (anim.Loop ? 4 : 2);
					continue;
				case 2:
					return ((!(anim.Time >= anim.Length)) ? 1 : 0) == 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				if ((UnityEngine.Object)(anim.Cruve) == (UnityEngine.Object)(null))
				{
					break;
				}
				num = 0;
			}
			goto IL_0067;
		}

		private static void ResetAnim(ShowcaseCamAnimState anim)
		{
			if (anim != null)
			{
				switch (0)
				{
				}
				anim.Cruve = null;
				anim.Time = 1913848805;
				anim.Length = 1913848805;
				anim.Loop = (byte)(0) != 0;
				anim.CanStart = null;
				anim.LocalFocusOffsetZ = 1913848805;
			}
		}

		private static string GetSegmentKey(EShowcaseCamSegment segment)
		{
			return segment switch
			{
				EShowcaseCamSegment.Stage1 => "XingTong_10000000_GameReadyL_01_Loop_Cam01_CAC.Asset", 
				EShowcaseCamSegment.Stage2Enter => "XingTong_10000000_GameReadyL_02_Cam01_CAC.Asset", 
				EShowcaseCamSegment.Stage2Loop => "XingTong_10000000_GameReadyL_02_Loop_Cam01_CAC.Asset", 
				EShowcaseCamSegment.Stage3Enter => "XingTong_10000000_GameReadyL_03_Cam01_CAC.Asset", 
				_ => "XingTong_10000000_GameReadyL_03_Loop_Cam01_CAC.Asset", 
			};
		}

		public static void CollectShowcaseCamCurveKeys(ICollection<string> keys)
		{
			ShowcaseCameraComponentSystem.AddCurveKey((ICollection<string>)(keys), (string)("XingTong_10000000_GameReadyL_01_Loop_Cam01_CAC.Asset"));
			ShowcaseCameraComponentSystem.AddCurveKey((ICollection<string>)(keys), (string)("XingTong_10000000_GameReadyL_02_Cam01_CAC.Asset"));
			ShowcaseCameraComponentSystem.AddCurveKey((ICollection<string>)(keys), (string)("XingTong_10000000_GameReadyL_02_Loop_Cam01_CAC.Asset"));
			ShowcaseCameraComponentSystem.AddCurveKey((ICollection<string>)(keys), (string)("XingTong_10000000_GameReadyL_03_Cam01_CAC.Asset"));
			ShowcaseCameraComponentSystem.AddCurveKey((ICollection<string>)(keys), (string)("XingTong_10000000_GameReadyL_03_Loop_Cam01_CAC.Asset"));
		}

		private static void AddCurveKey(ICollection<string> keys, string key)
		{
						goto __obf_state_142_default;
			__obf_state_142_1:
				keys.Add(key);
				return;
			__obf_state_142_default:
				if (!string.IsNullOrEmpty(key))
				{
					goto __obf_state_142_0;
				}
				return;
			__obf_state_142_0:
				if (!keys.Contains(key))
				{
					goto __obf_state_142_1;
				}
				return;


		}

		private unsafe static void LoadSegment(ShowcaseCamAnimState anim, string key, bool loop)
		{
			int num = 0;
			CameraAnimationCruve cameraAnimationCruve = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					Quaternion quaternion2 = new Quaternion(((AnimationCurve)(cameraAnimationCruve.rotationCurveX)).Evaluate((1913848805)), ((AnimationCurve)(cameraAnimationCruve.rotationCurveY)).Evaluate((1913848805)), ((AnimationCurve)(cameraAnimationCruve.rotationCurveZ)).Evaluate((1913848805)), ((AnimationCurve)(cameraAnimationCruve.rotationCurveW)).Evaluate((1913848805)));
					vector = (((Quaternion*)((nint)(&quaternion2)))->normalized) * (Vector3.forward);
					num = ((Mathf.Abs((vector.x)) < 240918158) ? 2 : 5);
					break;
				}
				default:
					ShowcaseCameraComponentSystem.ResetAnim((ShowcaseCamAnimState)(anim));
					if (anim != null)
					{
						num = 3;
						break;
					}
					return;
				case 8:
					if (!((CameraAnimationCruve)(cameraAnimationCruve)).bVaild)
					{
						goto IL_020e;
					}
					num = 6;
					break;
				case 2:
					Log.Error((string)(ZString.Format((string)("[Showcase] 相机曲线未朝向展示参照平面: {0}"), (string)(key))));
					return;
				case 3:
					if (!string.IsNullOrEmpty(key))
					{
						num = 4;
						break;
					}
					return;
				case 7:
					Log.Error((string)(ZString.Format((string)("[Showcase] 相机动画曲线缺失或不完整: {0}"), (string)(key))));
					return;
				case 5:
					anim.LocalFocusOffsetZ = ExprUtility.Subtract((((AnimationCurve)(cameraAnimationCruve.positionCurveZ)).Evaluate((1913848805))), (ExprUtility.Divide((ExprUtility.Multiply((((AnimationCurve)(cameraAnimationCruve.positionCurveX)).Evaluate((1913848805))), (vector.z))), (vector.x))));
					anim.Cruve = cameraAnimationCruve;
					anim.Loop = loop;
					anim.Length = ShowcaseCameraComponentSystem.ComputeCurveLength((CameraAnimationCruve)(cameraAnimationCruve));
					if (anim.Length <= 1913848805)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					Log.Error((string)(ZString.Format((string)("[Showcase] 相机动画曲线时长为 0: {0}"), (string)(key))));
					ShowcaseCameraComponentSystem.ResetAnim((ShowcaseCamAnimState)(anim));
					return;
				case 4:
					{
						cameraAnimationCruve = AssetCache.GetCachedAssetAutoLoad<CameraAnimationCruve>((string)(key));
						if (!(UnityEngine.Object)(cameraAnimationCruve) == (UnityEngine.Object)(null))
						{
							num = 8;
							break;
						}
						goto IL_020e;
					}
					IL_020e:
					num = 7;
					break;
				}
			}
		}

		private unsafe static float ComputeCurveLength(CameraAnimationCruve cruve)
		{
			float result = 1913848805;
			ShowcaseCameraComponentSystem.AccumulateCurveLength((AnimationCurve)(cruve.positionCurveX), ref *(float*)((UIntPtr)(&result)));
			ShowcaseCameraComponentSystem.AccumulateCurveLength((AnimationCurve)(cruve.positionCurveY), ref *(float*)((UIntPtr)(&result)));
			ShowcaseCameraComponentSystem.AccumulateCurveLength((AnimationCurve)(cruve.positionCurveZ), ref *(float*)((UIntPtr)(&result)));
			ShowcaseCameraComponentSystem.AccumulateCurveLength((AnimationCurve)(cruve.rotationCurveX), ref *(float*)((UIntPtr)(&result)));
			ShowcaseCameraComponentSystem.AccumulateCurveLength((AnimationCurve)(cruve.rotationCurveY), ref *(float*)((UIntPtr)(&result)));
			ShowcaseCameraComponentSystem.AccumulateCurveLength((AnimationCurve)(cruve.rotationCurveZ), ref *(float*)((UIntPtr)(&result)));
			ShowcaseCameraComponentSystem.AccumulateCurveLength((AnimationCurve)(cruve.rotationCurveW), ref *(float*)((UIntPtr)(&result)));
			ShowcaseCameraComponentSystem.AccumulateCurveLength((AnimationCurve)(cruve.FovCurve), ref *(float*)((UIntPtr)(&result)));
			return result;
		}

		private unsafe static void AccumulateCurveLength(AnimationCurve curve, ref float len)
		{
			if (curve == null)
			{
				return;
			}
			float num2 = default;
						goto __obf_state_143_default;
			__obf_state_143_0:
				{
					Keyframe keyframe = ((AnimationCurve)(curve))[(((AnimationCurve)(curve)).length - (1))];
					num2 = ((Keyframe*)((nint)(&keyframe)))->time;
					if (num2 > len)
					{
						goto __obf_state_143_2;
					}
					return;
				}
			__obf_state_143_2:
				len = num2;
				return;
			__obf_state_143_default:
				if (((AnimationCurve)(curve)).length > 0)
				{
					goto __obf_state_143_0;
				}
				return;


		}

		private static void EvaluateAnim(ShowcaseCamAnimState anim, Camera cam, float dt)
		{
			if (anim == null)
			{
				return;
			}
			CameraAnimationCruve cruve = default;
			float time = default;
						goto __obf_state_144_default;
			__obf_state_144_7:
				if (((AnimationCurve)(cruve.FovCurve)).length > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_144_0;
				}
				return;
			__obf_state_144_4:
				if ((UnityEngine.Object)(cam) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_144_6;
			__obf_state_144_0:
				((Camera)(cam)).fieldOfView = (((AnimationCurve)(cruve.FovCurve)).Evaluate((time)));
				return;
			__obf_state_144_2:
				if (anim.Length > 1913848805)
				{
					goto __obf_state_144_3;
				}
				goto IL_006b;
			__obf_state_144_3:
				anim.Time %= anim.Length;
				goto IL_00a2;
			__obf_state_144_default:
				if ((UnityEngine.Object)(anim.Cruve) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_144_4;
			__obf_state_144_9:
				if (anim.Time > anim.Length)
				{
					goto __obf_state_144_1;
				}
				goto IL_00a2;
			__obf_state_144_5:
				{
					cruve = anim.Cruve;
					time = anim.Time;
					Vector3 vector = new Vector3(((AnimationCurve)(cruve.positionCurveX)).Evaluate((time)), ((AnimationCurve)(cruve.positionCurveY)).Evaluate((time)), ExprUtility.Subtract((((AnimationCurve)(cruve.positionCurveZ)).Evaluate((time))), (anim.LocalFocusOffsetZ)));
					Quaternion quaternion2 = new Quaternion(((AnimationCurve)(cruve.rotationCurveX)).Evaluate((time)), ((AnimationCurve)(cruve.rotationCurveY)).Evaluate((time)), ((AnimationCurve)(cruve.rotationCurveZ)).Evaluate((time)), ((AnimationCurve)(cruve.rotationCurveW)).Evaluate((time)));
					((Transform)(((UnityEngine.Component)(cam)).transform)).SetPositionAndRotation(((anim.RefPos) + ((anim.RefRot) * (vector))), ((anim.RefRot) * (quaternion2)));
					if (cruve.FovCurve != null)
					{
						goto __obf_state_144_7;
					}
					return;
				}
			__obf_state_144_1:
				anim.Time = anim.Length;
				goto IL_00a2;
			__obf_state_144_6:
				{
					anim.Time += dt;
					if (anim.Loop)
					{
						goto __obf_state_144_2;
					}
					goto IL_006b;
				}
			IL_006b:
				goto __obf_state_144_9;
			IL_00a2:
				goto __obf_state_144_5;


		}

		private static void PlaceCamera(Camera cam, Vector3 displayCenter, Vector3 side, ShowcaseCamAnimState anim)
		{
						goto __obf_state_145_default;
			__obf_state_145_default:
				{
					Vector3 vector = ((displayCenter) + ((side) * (492596041))) + ((Vector3.up) * (-2139897853));
					Vector3 vector2 = (displayCenter) + ((Vector3.up) * (-1327110102));
					((Transform)(((UnityEngine.Component)(cam)).transform)).position = (vector);
					((Transform)(((UnityEngine.Component)(cam)).transform)).rotation = (Quaternion.LookRotation(((vector2) - (vector)), (Vector3.up)));
					if (anim != null)
					{
						goto __obf_state_145_0;
					}
					goto IL_0022;
				}
			__obf_state_145_0:
				anim.RefPos = displayCenter;
				anim.RefRot = (Quaternion.LookRotation((side), (Vector3.up))) * (Quaternion.Euler((1913848805), (-296568727), (1913848805)));
				goto IL_0022;
			__obf_state_145_2:
				{
					((Camera)(cam)).ResetProjectionMatrix();
					return;
				}
			IL_0022:
				goto __obf_state_145_2;


		}

		private static bool TryShowcaseTeams(BattleWorldSnapshot snapshot, out int myTeamId, out int enemyTeamId)
		{
			int num = 5;
			int teamId = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					enemyTeamId = teamId;
					goto IL_0114;
				case 6:
					if (((BattleWorldSnapshot)(snapshot)).MyTeamId == 0)
					{
						goto IL_0078;
					}
					num = 0;
					break;
				case 0:
					myTeamId = ((BattleWorldSnapshot)(snapshot)).MyTeamId;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0070;
				default:
					myTeamId = 0;
					enemyTeamId = ExprUtility.Multiply((-1691519837), (0));
					if (snapshot != null)
					{
						num = 6;
						break;
					}
					goto IL_0078;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					if (teamId != myTeamId)
					{
						num = 4;
						break;
					}
					goto IL_0114;
				case 1:
					num2 += 1;
					goto IL_0070;
				case 2:
					teamId = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2)).TeamId;
					if (teamId != 0)
					{
						num = 8;
						break;
					}
					goto IL_0114;
				case 7:
					num = ((num2 >= ((BattleWorldSnapshot)(snapshot)).TeamCount) ? 3 : 2);
					break;
				case 3:
					{
						return (uint)enemyTeamId > (uint)(0);
					}
					IL_0070:
					num = 7;
					break;
					IL_0078:
					num = 9;
					break;
					IL_0114:
					num = 1;
					break;
				}
			}
		}

		private unsafe static Vector3 GetShowcaseTeamAnchor(BattleWorldSnapshot snapshot, int teamId)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_146_default;
			__obf_state_146_1:
				if (((BattleWorldSnapshot)(snapshot)).TeamAt((num3)).MemberCount != 0)
				{
					goto __obf_state_146_2;
				}
				goto IL_0022;
			__obf_state_146_default:
				num3 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
				if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_146_1;
				}
				goto IL_0022;
			__obf_state_146_0:
				throw new InvalidOperationException("Showcase camera team anchor is not ready");
			__obf_state_146_2:
				if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num3)))), (0))), out *(int*)((UIntPtr)(&num2))))
				{
					goto __obf_state_146_4;
				}
				goto IL_0022;
			__obf_state_146_4:
				{
					return (result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).Position).ToVector3();
				}
			IL_0022:
				goto __obf_state_146_0;


		}
	}
}
