namespace VGame.FunctionView
{
	[FriendOf(typeof(CameraComponent))]
	public static class CameraComponentSystem
	{
		[Event(SceneType.Current)]
		public class EffectUpdateEvent : AEvent<Evt_CameraBrainUpdate>
		{
			protected override void Run(Scene scene, Evt_CameraBrainUpdate argv)
			{
				int num = 1;
				CameraComponent cameraComponent = default;
				while (true)
				{
					switch (num)
					{
					default:
						cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
						if (cameraComponent != null)
						{
							break;
						}
						return;
					case 0:
						((CameraComponent)(cameraComponent)).UpdateCameraBrain();
						return;
					}
					num = 0;
				}
			}
		}

		[Invoke(0)]
		[FriendOf(typeof(InputComponent))]
		public class GI_DetermineIsOnRightSide : AInvokeHandler<Evt_DetermineIsOnRightSide, bool>
		{
			public override bool Handle(Evt_DetermineIsOnRightSide a)
			{
				return ((CameraComponent)(a.camSys)).IsOnRightSide((a.UnitId));
			}
		}

		[Event(SceneType.Current)]
		public class SetCameraTargetEvent : AEvent<Evt_SetCameraTarget>
		{
			protected override void Run(Scene scene, Evt_SetCameraTarget argv)
			{
				CameraComponent cameraComponent = default;
								goto __obf_state_110_default;
				__obf_state_110_0:
					((CameraComponent)(cameraComponent)).InitCamState();
					return;
				__obf_state_110_2:
					((CameraComponent)(cameraComponent)).SetCameraTarget();
					if (argv.bResetToNormal)
					{
						goto __obf_state_110_0;
					}
					return;
				__obf_state_110_default:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (cameraComponent != null)
					{
						goto __obf_state_110_2;
					}
					return;


			}
		}

		[Event(SceneType.Current)]
		public class SwitchPVPOpeningCameraEvent : AEvent<Evt_SwitchPVPOpeningCamera>
		{
			protected override void Run(Scene scene, Evt_SwitchPVPOpeningCamera evt)
			{
				int num = 1;
				CameraComponent cameraComponent = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((!evt.Enable) ? 0 : 3);
						continue;
					case 3:
						((CameraComponent)(cameraComponent)).SwitchToPvpOpeningMode();
						return;
					case 0:
						((CameraComponent)(cameraComponent)).SwitchToDefaultMode();
						return;
					}
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (cameraComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				}
			}
		}

		[Event(SceneType.Current)]
		public class InitTerrainViewEvent : AEvent<Evt_InitTerrainView>
		{
			protected override void Run(Scene scene, Evt_InitTerrainView argv)
			{
				int num = 1;
				TerrainViewComponent terrainViewComponent = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((TerrainViewComponent)(terrainViewComponent)).TryGetRoot();
						return;
					}
					terrainViewComponent = ((Entity)(scene)).GetComponent<TerrainViewComponent>();
					if ((UnityEngine.Object)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		[Event(SceneType.Current)]
		public class InitCameraEvent : AEvent<Evt_InitCameraState>
		{
			protected override void Run(Scene scene, Evt_InitCameraState argv)
			{
				int num = 8;
				StaticInstanceManager staticInstanceManager2 = default;
				CameraComponent cameraComponent = default;
				TerrainViewComponent terrainViewComponent = default;
				BattleSceneHelper battleSceneHelper = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						((StaticInstanceManager)(staticInstanceManager2)).ResetAllInstancePos();
						return;
					default:
						cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
						if (cameraComponent != null)
						{
							num = 5;
							break;
						}
						goto IL_0101;
					case 10:
						((TerrainViewComponent)(terrainViewComponent)).TryGetRoot();
						goto IL_00e5;
					case 2:
						terrainViewComponent = ((Entity)(scene)).GetComponent<TerrainViewComponent>();
						if ((UnityEngine.Object)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot) == (UnityEngine.Object)(null))
						{
							num = 10;
							break;
						}
						goto IL_00e5;
					case 4:
						if ((UnityEngine.Object)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						return;
					case 6:
						if (!battleSceneHelper.SceneActive)
						{
							num = 0;
							break;
						}
						goto IL_00c4;
					case 0:
						AT_ShowWorldHandler.ShowWorld((BattleSceneHelper)(battleSceneHelper));
						goto IL_00c4;
					case 1:
						return;
					case 7:
						battleSceneHelper = ((GameObject)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot)).GetComponent<BattleSceneHelper>();
						if ((UnityEngine.Object)(battleSceneHelper) != (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_00c4;
					case 5:
						((CameraComponent)(cameraComponent)).InitCamState();
						goto IL_0101;
					case 9:
						{
							((Transform)(((GameObject)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot)).transform)).position = (((TerrainViewComponent)(terrainViewComponent)).InitPos);
							StaticInstanceManager staticInstanceManager = StaticInstanceManager.instance;
							if ((object)staticInstanceManager == null)
							{
								staticInstanceManager2 = staticInstanceManager;
								num = 1;
							}
							else
							{
								staticInstanceManager2 = staticInstanceManager;
								num = 3;
							}
							break;
						}
						IL_0101:
						num = 2;
						break;
						IL_00e5:
						num = 4;
						break;
						IL_00c4:
						num = 9;
						break;
					}
				}
			}
		}

		[Event(SceneType.Current)]
		public class PreBattleMoveCamera : AEvent<Evt_PreBattleMoveCamera>
		{
			protected override void Run(Scene scene, Evt_PreBattleMoveCamera argv)
			{
				int num = 0;
				CameraComponent cameraComponent = default;
				while (true)
				{
					switch (num)
					{
					default:
						cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
						if (cameraComponent == null)
						{
							return;
						}
						break;
					case 1:
						((CameraComponent)(cameraComponent)).SwitchPrebattleCamera();
						return;
					}
					num = 1;
				}
			}
		}

		[EntitySystem]
		public class VGame_ModelView_CameraComponent_AwakeSystem : AwakeSystem<CameraComponent>
		{
			protected override void Awake(CameraComponent self)
			{
				CameraComponentSystem.Awake((CameraComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_CameraComponent_DestroySystem : DestroySystem<CameraComponent>
		{
			protected override void Destroy(CameraComponent self)
			{
				CameraComponentSystem.Destroy((CameraComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_CameraComponent_UpdateSystem : UpdateSystem<CameraComponent>
		{
			protected override void Update(CameraComponent self)
			{
				CameraComponentSystem.Update((CameraComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_CameraComponent_FixedUpdateSystem : FixedUpdateSystem<CameraComponent>
		{
			protected override void FixedUpdate(CameraComponent self)
			{
				CameraComponentSystem.FixedUpdate((CameraComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ForceChangeCharacterCam>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public CameraComponent self;

			public int newUnitId;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							awaiter = CameraComponentSystem.ForceChangeCharacterCam((CameraComponent)(self), (newUnitId)).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0083;
						case 1:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0083;
						case 3:
							{
								awaiter.GetResult();
								break;
							}
							IL_0083:
							num2 = 3;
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ForceChangeCharacterCam>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public CameraComponent self;

			public int newLogicId;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 2);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							self.lastChangeInfo.switchConf.CameraPosType = (ECameraTargetType)(4);
							self.lastChangeInfo.switchConf.bChangeBlend = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((CameraComponent)(self)).SwitchCamera((newLogicId), (self.lastChangeInfo.switchConf), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							break;
						case 2:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0178;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0178;
						case 4:
							{
								((ETTask)(awaiter)).GetResult();
								if (self.lastChangeInfo.switchConf.CameraPosType != ECameraTargetType.common)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							IL_0178:
							num2 = 4;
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[EntitySystem]
		private unsafe static void Awake(this CameraComponent self)
		{
			int num = 8;
			GameObject gameObject = default;
			string text = default;
			CameraComponent cameraComponent3 = default;
			object mainCamera = default;
			GameObject gameObject3 = default;
			CameraComponent cameraComponent2 = default;
			GameObject gameObject2 = default;
			while (true)
			{
				CameraComponent cameraComponent;
				object obj;
				switch (num)
				{
				case 2:
				{
					CinemachineBrain cinemachineBrain = ((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>();
					cinemachineBrain.m_UpdateMethod = (CinemachineBrain.UpdateMethod)3;
					cinemachineBrain.m_BlendUpdateMethod = (CinemachineBrain.BrainUpdateMethod)ExprUtility.Xor((-2097817526), (-2097817525));
					self.VCamsRoot = UnityEngine.Object.Instantiate((GameObject)(gameObject));
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(self.VCamsRoot));
					if ((UnityEngine.Object)(self.VCamsRoot) != (UnityEngine.Object)(null))
					{
						num = 16;
						continue;
					}
					goto IL_0452;
				}
				case 14:
					text = AssetCache.GetCachedAssetAutoLoad<string>((string)(CameraComponent.SettingPath));
					if (!string.IsNullOrEmpty(text))
					{
						num = 7;
						continue;
					}
					goto IL_028d;
				case 1:
					self.backupModeId = -1;
					self.cameraConf = default;
					((CameraConf*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.cameraConf)))->DefaultInit();
					if (UnityUtil.IsEditor)
					{
						num = 14;
						continue;
					}
					goto IL_028d;
				case 0:
					cameraComponent3.MainCamera = (Camera)mainCamera;
					self.backRange.RangeMin = 479382049;
					self.backRange.RangeMax = 942803408;
					self.backRange.InSpdMin = 1913848805;
					self.backRange.InSpdMax = -954085569;
					self.backRange.OutSpdMin = 1913848805;
					self.backRange.OutSpdMax = -649406715;
					self.backRange.MidAngle = -943444452;
					self.PreBattleVCamsRoot = UnityEngine.Object.Instantiate((GameObject)(gameObject3));
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(self.PreBattleVCamsRoot));
					if ((UnityEngine.Object)(self.PreBattleVCamsRoot) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					goto IL_0401;
				case 13:
					cameraComponent = cameraComponent2;
					obj = ((GameObject)(gameObject2)).GetComponent<Camera>();
					goto IL_0540;
				case 7:
				{
					string text2 = text;
					TraceRt.ViewEnter((208427707));
					CameraConf cameraConf = JSONSerializer.Deserialize<CameraConf>((string)(text2));
					TraceRt.ViewExit();
					self.cameraConf = cameraConf;
					goto IL_028d;
				}
				case 16:
					if ((UnityEngine.Object)(((Transform)(((GameObject)(self.VCamsRoot)).transform)).parent) != (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					goto IL_02cf;
				case 3:
					((CameraComponent)(self)).InitVCam((GameObject)(self.VCamsRoot));
					goto IL_0452;
				case 6:
					cameraComponent = cameraComponent2;
					obj = null;
					goto IL_0540;
				case 9:
					if ((UnityEngine.Object)(((Transform)(((GameObject)(self.PreBattleVCamsRoot)).transform)).parent) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0429;
				case 5:
					((Transform)(((GameObject)(self.PreBattleVCamsRoot)).transform)).parent = (Transform)(null);
					goto IL_0429;
				case 10:
					((CameraComponent)(self)).InitVCam((GameObject)(self.PreBattleVCamsRoot));
					goto IL_0401;
				case 11:
					((Camera)(((CameraComponent)(self)).GetMainCamera())).backgroundColor = (Color.white);
					((Camera)(((CameraComponent)(self)).GetMainCamera())).clearFlags = (CameraClearFlags)(2);
					goto IL_03eb;
				case 4:
					if (((GameScene)(((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(((Entity)(self)).CurrentScene())).Id)))).SceneType == (ESceneType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						continue;
					}
					goto IL_03eb;
				case 12:
					((Transform)(((GameObject)(self.VCamsRoot)).transform)).parent = (Transform)(null);
					goto IL_02cf;
				case 15:
					{
						self.dutchBack = self.cameraConf.dutchBack;
						self.dutchBackMax = self.cameraConf.dutchBackMax;
						self.dutchNormal = self.cameraConf.dutchNormal;
						self.dutchNormalMax = self.cameraConf.dutchNormalMax;
						self.commonLevel1Limit = self.cameraConf.commonAngelLimit;
						self.reachLevelMinusOneLimit = self.cameraConf.reachLevelMinusOneLimit;
						EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ChangeTeamMainMember>)(new Action<Evt_ChangeTeamMainMember>(self.OnTeamMemberChange)), (((byte)(0))) != 0);
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(self.OnRoundStart)), (((byte)(0))) != 0);
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnFixedUpdateTimeScaleFresh>)(new Action<Evt_OnFixedUpdateTimeScaleFresh>(self.ChangeFovInFixedUpdate)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ResumeUnitLogic>)(new Action<Evt_ResumeUnitLogic>(self.OnTeamMemberResume)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CalcCameraAngle>)(new Action<Evt_CalcCameraAngle>(self.OnGetCalcCameraAngle)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CamerCompLateUpdate>)(new Action<Evt_CamerCompLateUpdate>(self.ViewLateUpdate)), (((byte)(0))) != 0);
						self.SceneCameraAnimaGo = new GameObject();
						((UnityEngine.Object)(self.SceneCameraAnimaGo)).name = (string)("SceneCameraAnimaGo");
						UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(self.SceneCameraAnimaGo));
						CharMaterialController.GetObjInScreenInfoEvent += (CharMaterialController.GetObjInScreenInfoDelegate)(new CharMaterialController.GetObjInScreenInfoDelegate(self.GetObjInScreenInfo));
						return;
					}
					IL_0401:
					num = 4;
					continue;
					IL_03eb:
					num = 1;
					continue;
					IL_0429:
					num = 10;
					continue;
					IL_0452:
					num = 11;
					continue;
					IL_02cf:
					num = 3;
					continue;
					IL_0540:
					mainCamera = obj;
					cameraComponent3 = cameraComponent;
					num = 0;
					continue;
					IL_028d:
					num = 15;
					continue;
				}
				gameObject = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)("Cameras/VCams.prefab"));
				gameObject3 = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)("Cameras/VPrebattleCams.prefab"));
				self.defaultNoiseProfile = AssetCache.GetCachedAssetAutoLoad<NoiseSettings>((string)("StShake.asset"));
				self.vCams = new List<CinemachineVirtualCamera>();
				self.vCamsDamping = new Dictionary<int, Vector3>();
				self.vCamsOffset = new Dictionary<int, Vector3>();
				self.vCamsMinLength = new Dictionary<int, float>();
				self.vCamsSoftZoneWidth = new Dictionary<int, float>();
				self.vCamsFov = new Dictionary<int, Vector2>();
				self.vCamsTrackedOffset = new Dictionary<int, Vector3>();
				self.vCamsDutch = new Dictionary<int, float>();
				self.vCamsScreenX = new Dictionary<int, float>();
				self.vCamsSymmetryState = new Dictionary<int, bool>();
				self.vCamsNameDic = new Dictionary<ECameraTemplateType, int>();
				self.vCameraDefaultDis = new Dictionary<int, float>();
				self.vCharacterCamsNameDic = new Dictionary<long, Dictionary<ECameraTemplateType, int>>();
				self.vCharacterCamOwner = new Dictionary<int, long>();
				self.curCameraSeqIdx = new Dictionary<int, int>();
				self.animeCameraTarget = null;
				self.animeCamera = null;
				self.subAnimeCameraTarget = null;
				self.subAnimeCamera = null;
				GameObject gameObject4 = GameObject.Find((string)("Index/Global/MainCamera"));
				if ((object)gameObject4 == null)
				{
					gameObject2 = gameObject4;
					cameraComponent2 = self;
					num = 6;
				}
				else
				{
					gameObject2 = gameObject4;
					cameraComponent2 = self;
					num = 13;
				}
			}
		}

		[EntitySystem]
		private static void Destroy(this CameraComponent self)
		{
						goto __obf_state_111_default;
			__obf_state_111_0:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(self.VCamsRoot));
				self.VCamsRoot = null;
				goto IL_0043;
			__obf_state_111_default:
				{
					((CameraComponent)(self)).ExitShowcaseSingleCamera();
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ChangeTeamMainMember>)(new Action<Evt_ChangeTeamMainMember>(self.OnTeamMemberChange)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(self.OnRoundStart)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ResumeUnitLogic>)(new Action<Evt_ResumeUnitLogic>(self.OnTeamMemberResume)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnFixedUpdateTimeScaleFresh>)(new Action<Evt_OnFixedUpdateTimeScaleFresh>(self.ChangeFovInFixedUpdate)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CalcCameraAngle>)(new Action<Evt_CalcCameraAngle>(self.OnGetCalcCameraAngle)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CamerCompLateUpdate>)(new Action<Evt_CamerCompLateUpdate>(self.ViewLateUpdate)));
					self.defaultNoiseProfile = null;
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(self.SceneCameraAnimaGo));
					self.SceneCameraAnimaGo = null;
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(self.MidpointCameraAnchor));
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(self.SubMidpointCameraAnchor));
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(self.PreBattleVCamsRoot));
					self.PreBattleVCamsRoot = null;
					if ((UnityEngine.Object)(self.VCamsRoot) != (UnityEngine.Object)(null))
					{
						goto __obf_state_111_0;
					}
					goto IL_0043;
				}
			__obf_state_111_1:
				{
					self.vCams.Clear();
					self._modeID = -1;
					((HashSet<string>)(self.AnimeCameraLockOwners)).Clear();
					CharMaterialController.GetObjInScreenInfoEvent -= (CharMaterialController.GetObjInScreenInfoDelegate)(new CharMaterialController.GetObjInScreenInfoDelegate(self.GetObjInScreenInfo));
					self.bInit = (byte)(0) != 0;
					((Camera)(((CameraComponent)(self)).GetMainCamera())).clearFlags = (CameraClearFlags)(1);
					return;
				}
			IL_0043:
				goto __obf_state_111_1;


		}

		[EntitySystem]
		private unsafe static void Update(this CameraComponent self)
		{
			int num = 7;
			int num2 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			Camera camera = default;
			float uniformDeltaTimeOverride = default;
			Scene scene2 = default;
			CinemachineTargetGroup[] array = default;
			while (true)
			{
				FP fP;
				float num3;
				switch (num)
				{
				case 12:
					if ((UnityEngine.Object)(((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>()) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 21;
					continue;
				case 23:
					if (num2 >= self.vCams.Count)
					{
						return;
					}
					num = 24;
					continue;
				case 4:
					if (num2 == ((CameraComponent)(self)).modeId)
					{
						num = 2;
						continue;
					}
					goto IL_01cd;
				case 25:
					((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).gameObject)).TryGetComponent(out *(CinemachineTargetGroup*)((UIntPtr)(&cinemachineTargetGroup)));
					if ((UnityEngine.Object)(cinemachineTargetGroup) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_00af;
				case 3:
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 22;
					continue;
				case 14:
					CinemachineCore.UniformDeltaTimeOverride = uniformDeltaTimeOverride;
					goto IL_019b;
				case 24:
					cinemachineVirtualCamera = self.vCams[num2];
					if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(null))
					{
						num = 11;
						continue;
					}
					goto IL_00af;
				case 6:
					if (self.bSetTargetFail)
					{
						num = 9;
						continue;
					}
					goto IL_03e5;
				case 5:
					if (((CameraComponent)(self)).bEditeMode)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					((CameraComponent)(self)).AdjustCommonCameraLen((num2), (((byte)(1))) != 0);
					goto IL_00af;
				default:
					scene2 = ((Entity)(self)).CurrentScene();
					num = ((!self.bPause) ? 8 : 15);
					continue;
				case 17:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0186;
				case 18:
					if (!(UnityEngine.Object)(((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self))) == (UnityEngine.Object)(null))
					{
						num = 25;
						continue;
					}
					goto IL_00af;
				case 21:
					if (!self.bInit)
					{
						return;
					}
					num = 6;
					continue;
				case 9:
					((CameraComponent)(self)).SetCameraTarget();
					goto IL_03e5;
				case 19:
					fP = EngineTime.deltaTime;
					num3 = ((FP*)((nint)(&fP)))->AsFloat();
					break;
				case 2:
					((CameraComponent)(self)).AdjustCommonCameraTargetGroupWeight((num2));
					goto IL_01cd;
				case 15:
					CinemachineCore.UniformDeltaTimeOverride = 1913848805;
					goto IL_019b;
				case 10:
					camera = ((CameraComponent)(self)).GetMainCamera();
					if (((CameraComponent)(self)).IsShowcaseSingleCamera())
					{
						return;
					}
					num = 16;
					continue;
				case 13:
					fP = LogicUpdateEvent.PresentationDeltaTime((Scene)(scene2));
					num3 = ((FP*)((nint)(&fP)))->AsFloat();
					break;
				case 0:
					if (((IEnumerable<CinemachineTargetGroup>)(array)).Contains((CinemachineTargetGroup)(cinemachineTargetGroup)))
					{
						num = 4;
						continue;
					}
					goto IL_00af;
				case 20:
					array = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0186;
				case 16:
					if ((UnityEngine.Object)(self.VCamsRoot) == (UnityEngine.Object)(null) || EngineRuntime.Pause)
					{
						return;
					}
					num = 5;
					continue;
				case 11:
					if (!(UnityEngine.Object)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow) == (UnityEngine.Object)(null))
					{
						num = 18;
						continue;
					}
					goto IL_00af;
				case 8:
				{
					Scene scene = scene2;
					TraceRt.ViewEnter((418014629));
					bool flag = BattleAPI.InTimeScale((Scene)(scene));
					TraceRt.ViewExit();
					if (flag)
					{
						num = ((scene2 != null) ? 13 : 19);
						continue;
					}
					CinemachineCore.UniformDeltaTimeOverride = 943836882;
					goto IL_019b;
				}
				case 22:
					{
						if (!((GameObject)(((UnityEngine.Component)(camera)).gameObject)).activeSelf)
						{
							return;
						}
						num = 12;
						continue;
					}
					IL_00af:
					num = 17;
					continue;
					IL_03e5:
					num = 20;
					continue;
					IL_019b:
					num = 10;
					continue;
					IL_01cd:
					num = 1;
					continue;
					IL_0186:
					num = 23;
					continue;
				}
				uniformDeltaTimeOverride = num3;
				num = 14;
			}
		}

		[EntitySystem]
		private static void FixedUpdate(this CameraComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.lastSwitchNormalFrame = (self.lastSwitchNormalFrame) - (LogicUpdateEvent.PresentationFixedDeltaTime((Scene)(((Entity)(self)).CurrentScene())));
					return;
				}
				if ((self.lastSwitchNormalFrame) > ((FP)(0)))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void SetCameraPauseState(this CameraComponent self, bool bPasue)
		{
			self.bPause = bPasue;
		}

		public static void DoCMDList(this CameraComponent self)
		{
			switch (0)
			{
			default:
			{
				Dictionary<long, Dictionary<ECameraTemplateType, int>>.KeyCollection.Enumerator enumerator = self.vCharacterCamsNameDic.Keys.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0048:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0037;
							}
							long current = enumerator.Current;
							CameraComponentSystem.RefreshMemberCamera((CameraComponent)(self), ((int)current));
							goto IL_0048;
							continue;
							end_IL_0037:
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
					int num2 = 0;
					try
					{
						SwitchCameraCMD switchCameraCMD = default;
						ECamCMDType cMDType = default;
						while (true)
						{
							int num = 4;
							while (true)
							{
								switch (num)
								{
								case 3:
									CameraComponentSystem.ApplyAnimationCamera((CameraComponent)(self), (switchCameraCMD.amimeCmd));
									goto IL_017e;
								case 2:
									if (cMDType != (ECamCMDType)(1))
									{
										goto IL_017e;
									}
									num = 3;
									continue;
								default:
									switchCameraCMD = self.SwitchCamList[num2];
									cMDType = switchCameraCMD.CMDType;
									num = ((cMDType == ECamCMDType.normal) ? 0 : 2);
									continue;
								case 1:
									break;
								case 0:
									((CameraComponent)(self)).DoSwitchCamera((switchCameraCMD.normalCmd));
									goto IL_017e;
								case 4:
									{
										if (num2 < self.SwitchCamList.Count)
										{
											num = 5;
											continue;
										}
										return;
									}
									IL_017e:
									num = 1;
									continue;
								}
								break;
							}
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						}
					}
					finally
					{
						switch (0)
						{
						default:
							self.SwitchCamList.RemoveRange(0, Math.Min(num2 + (1), self.SwitchCamList.Count));
							break;
						}
					}
				}
				}
			}
			}
		}

		public static void CamSysLateUpdate(this CameraComponent self)
		{
			((CameraComponent)(self)).DoCMDList();
			((CameraComponent)(self)).UpdateBattleCameraState();
		}

		internal unsafe static void UpdateBattleCameraState(this CameraComponent self)
		{
			int num = 42;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin2 = default;
			float num8 = default;
			Vector3 vector5 = default;
			Quaternion quaternion6 = default;
			Camera camera = default;
			CameraComponent cameraComponent2 = default;
			Vector3 vector2 = default;
			Quaternion quaternion3 = default;
			float num4 = default;
			int num2 = default;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = default;
			float num10 = default;
			bool flag = default;
			CinemachineBrain cinemachineBrain = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CameraComponent cameraComponent3 = default;
			Vector3 vector3 = default;
			Quaternion quaternion4 = default;
			float num7 = default;
			CinemachineTargetGroup[] array = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			float num5 = default;
			float num6 = default;
			while (true)
			{
				float num9;
				CameraComponent cameraComponent;
				Vector3 vector;
				Quaternion quaternion2;
				float num3;
				switch (num)
				{
				case 40:
					if ((UnityEngine.Object)(self.subCamAnimeCruve) != (UnityEngine.Object)(null))
					{
						num = 28;
						break;
					}
					goto IL_0b7b;
				case 49:
					cinemachineBasicMultiChannelPerlin2.m_AmplitudeGain = 1913848805;
					cinemachineBasicMultiChannelPerlin2.m_FrequencyGain = 1913848805;
					goto IL_0216;
				case 28:
					num8 = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.subAnimeCameraTime)))->AsFloat();
					vector5 = new Vector3(((AnimationCurve)(self.subCamAnimeCruve.positionCurveX)).Evaluate((num8)), ((AnimationCurve)(self.subCamAnimeCruve.positionCurveY)).Evaluate((num8)), ((AnimationCurve)(self.subCamAnimeCruve.positionCurveZ)).Evaluate((num8)));
					quaternion6 = new Quaternion(((AnimationCurve)(self.subCamAnimeCruve.rotationCurveX)).Evaluate((num8)), ((AnimationCurve)(self.subCamAnimeCruve.rotationCurveY)).Evaluate((num8)), ((AnimationCurve)(self.subCamAnimeCruve.rotationCurveZ)).Evaluate((num8)), ((AnimationCurve)(self.subCamAnimeCruve.rotationCurveW)).Evaluate((num8)));
					if (((AnimationCurve)(self.subCamAnimeCruve.FovCurve)).length <= 0)
					{
						num9 = 943836882;
						goto IL_0c4b;
					}
					num = 29;
					break;
				case 13:
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 20;
					break;
				case 11:
					cameraComponent = cameraComponent2;
					vector = vector2;
					quaternion2 = quaternion3;
					num3 = ((AnimationCurve)(self.CamAnimeCruve.FovCurve)).Evaluate((num4));
					goto IL_0c37;
				case 45:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_04af;
				case 31:
					cinemachineBasicMultiChannelPerlin.m_NoiseProfile = self.CurrentShakeTask.NoiseProfile;
					goto IL_0ba6;
				case 38:
				{
					float num11 = num10;
					CameraComponentSystem.SetSubAnimationCameraState((CameraComponent)(self), (vector5), (quaternion6), (num11), (Transform)(self.subAnimeCameraTarget));
					self.subAnimeCameraLogicTimeLimit = (self.subAnimeCameraLogicTimeLimit) + (LogicUpdateEvent.PresentationFixedDeltaTime((Scene)(((Entity)(self)).CurrentScene())));
					self.subAnimeCameraLogicTimeLimit = TSMath.Clamp((self.subAnimeCameraLogicTimeLimit), (self.subAnimeCameraLogicTime), ((EngineTime.fixedDeltaTime_Orignal) + (self.subAnimeCameraLogicTime)));
					self.subAnimeCameraTime = (self.subAnimeCameraTime) + ((Time.deltaTime));
					self.subAnimeCameraTime = TSMath.Clamp((self.subAnimeCameraTime), (self.subAnimeCameraLogicTime), (self.subAnimeCameraLogicTimeLimit));
					goto IL_0b7b;
				}
				case 51:
				{
					ref float timer = ref self.CurrentShakeTask.Timer;
					timer = ExprUtility.Add((timer), (Time.unscaledDeltaTime));
					goto IL_05e7;
				}
				case 17:
					num = (self.CurrentShakeTask.Enable ? 18 : 33);
					break;
				case 27:
					if (!self.bInit)
					{
						return;
					}
					num = 37;
					break;
				case 1:
					if ((UnityEngine.Object)(self.CurrentShakeTask.NoiseProfile) != (UnityEngine.Object)(null))
					{
						num = 50;
						break;
					}
					goto IL_025c;
				case 36:
					((CameraComponent)(self)).ClearBlendNoise();
					goto IL_0538;
				case 12:
					if (((GameObject)(((UnityEngine.Component)(self.subAnimeCamera)).gameObject)).activeSelf)
					{
						num = 24;
						break;
					}
					goto IL_0b7b;
				case 30:
					if (num2 >= self.vCams.Count)
					{
						if (!flag)
						{
							num = 32;
							break;
						}
						goto IL_0b6f;
					}
					num = 7;
					break;
				case 3:
					cinemachineBrain = ((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>();
					if ((UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 35;
					break;
				case 41:
					cinemachineBasicMultiChannelPerlin = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineBasicMultiChannelPerlin>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(self.lastNoiscVCam))
					{
						num = 1;
						break;
					}
					goto IL_025c;
				case 37:
					if (!(UnityEngine.Object)(self.VCamsRoot) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 20:
					if (!((GameObject)(((UnityEngine.Component)(camera)).gameObject)).activeSelf)
					{
						return;
					}
					num = 3;
					break;
				case 29:
					num9 = ((AnimationCurve)(self.subCamAnimeCruve.FovCurve)).Evaluate((num8));
					goto IL_0c4b;
				case 39:
					((CameraComponent)(cameraComponent3)).SetAnimationCameraState((vector3), (quaternion4), (num7), (Transform)(self.animeCameraTarget));
					goto IL_0af4;
				case 9:
					if (((IEnumerable<CinemachineTargetGroup>)(array)).Contains((CinemachineTargetGroup)(cinemachineTargetGroup)))
					{
						num = 52;
						break;
					}
					goto IL_07dc;
				case 47:
					if (!(UnityEngine.Object)(((CinemachineVirtualCameraBase)(self.vCams[num2])).Follow) == (UnityEngine.Object)(null))
					{
						num = 23;
						break;
					}
					goto IL_07dc;
				case 2:
					flag = (byte)(1) != 0;
					((CinemachineTargetGroup)(cinemachineTargetGroup)).DoUpdate();
					((CameraComponent)(self)).AdjustCommonCamera((num2), (((byte)(1))) != 0, (((byte)(0))) != 0, (479382049));
					goto IL_07dc;
				case 15:
					if (((CameraComponent)(self)).bEditeMode)
					{
						return;
					}
					num = 13;
					break;
				case 52:
					if (num2 == ((CameraComponent)(self)).modeId)
					{
						num = 2;
						break;
					}
					goto IL_07dc;
				case 16:
					cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = 1913848805;
					cinemachineBasicMultiChannelPerlin.m_FrequencyGain = 1913848805;
					goto IL_05db;
				case 25:
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_067a;
				case 44:
					num = ((!(num5 < 1908845755)) ? 34 : 25);
					break;
				case 5:
					num6 = Mathf.Lerp((1908845755), (1913848805), (num5));
					num = ((!((CinemachineBrain)(cinemachineBrain)).IsBlending) ? 36 : 14);
					break;
				case 35:
					if (((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf)
					{
						num = 8;
						break;
					}
					goto IL_0af4;
				case 34:
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_05db;
				case 26:
					cameraComponent = cameraComponent2;
					vector = vector2;
					quaternion2 = quaternion3;
					num3 = 943836882;
					goto IL_0c37;
				default:
					camera = ((CameraComponent)(self)).GetMainCamera();
					if (!EngineRuntime.Pause)
					{
						num = 15;
						break;
					}
					return;
				case 21:
					cinemachineBasicMultiChannelPerlin2 = ((CinemachineVirtualCamera)(self.lastNoiscVCam)).GetCinemachineComponentEx<CinemachineBasicMultiChannelPerlin>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin2) != (UnityEngine.Object)(null))
					{
						num = 49;
						break;
					}
					goto IL_0216;
				case 32:
					self.curFrame = 0;
					goto IL_0b6f;
				case 23:
					cinemachineTargetGroup = null;
					((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(self.vCams[num2])).Follow)).gameObject)).TryGetComponent(out *(CinemachineTargetGroup*)((UIntPtr)(&cinemachineTargetGroup)));
					if ((UnityEngine.Object)(cinemachineTargetGroup) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_07dc;
				case 7:
					if (!(UnityEngine.Object)(self.vCams[num2]) == (UnityEngine.Object)(null))
					{
						num = 47;
						break;
					}
					goto IL_07dc;
				case 33:
					self.lastNoiscVCam = null;
					goto IL_05e7;
				case 46:
					if ((UnityEngine.Object)(self.CamAnimeCruve) != (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_0af4;
				case 24:
					if (((CinemachineVirtualCameraBase)(self.subAnimeCamera)).Priority > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 40;
						break;
					}
					goto IL_0b7b;
				case 19:
				{
					num4 = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.animeCameraTime)))->AsFloat();
					Vector3 vector4 = new Vector3(((AnimationCurve)(self.CamAnimeCruve.positionCurveX)).Evaluate((num4)), ((AnimationCurve)(self.CamAnimeCruve.positionCurveY)).Evaluate((num4)), ((AnimationCurve)(self.CamAnimeCruve.positionCurveZ)).Evaluate((num4)));
					Quaternion quaternion5 = new Quaternion(((AnimationCurve)(self.CamAnimeCruve.rotationCurveX)).Evaluate((num4)), ((AnimationCurve)(self.CamAnimeCruve.rotationCurveY)).Evaluate((num4)), ((AnimationCurve)(self.CamAnimeCruve.rotationCurveZ)).Evaluate((num4)), ((AnimationCurve)(self.CamAnimeCruve.rotationCurveW)).Evaluate((num4)));
					if (((AnimationCurve)(self.CamAnimeCruve.FovCurve)).length <= 0)
					{
						quaternion3 = quaternion5;
						vector2 = vector4;
						cameraComponent2 = self;
						num = 26;
					}
					else
					{
						quaternion3 = quaternion5;
						vector2 = vector4;
						cameraComponent2 = self;
						num = 11;
					}
					break;
				}
				case 18:
					if ((UnityEngine.Object)(self.lastNoiscVCam) != (UnityEngine.Object)(null))
					{
						num = 21;
						break;
					}
					goto IL_0216;
				case 48:
					cinemachineBasicMultiChannelPerlin.m_FrequencyGain = num6;
					cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = num6;
					cinemachineBasicMultiChannelPerlin.m_PivotOffset = Vector3.zero;
					goto IL_067a;
				case 14:
					((CameraComponent)(self)).SetBlendNoise((CinemachineBlend)(((CinemachineBrain)(cinemachineBrain)).ActiveBlend), (num6));
					goto IL_0538;
				case 10:
					num5 = Mathf.Clamp01(((self.CurrentShakeTask.Timer - self.CurrentShakeTask.TimeDuration) / self.CurrentShakeTask.TimeDamp));
					cinemachineVirtualCamera = self.vCams[((CameraComponent)(self)).modeId];
					if (((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf)
					{
						num = 22;
						break;
					}
					goto IL_05c2;
				case 8:
					if (((CinemachineVirtualCameraBase)(self.animeCamera)).Priority > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 46;
						break;
					}
					goto IL_0af4;
				case 22:
					cinemachineVirtualCamera = self.animeCamera;
					goto IL_05c2;
				case 6:
					CameraComponentSystem.RemoveCurrentShakeTask((CameraComponent)(self));
					goto IL_05e7;
				case 43:
					if ((UnityEngine.Object)(self.CurrentShakeTask.NoiseProfile) != (UnityEngine.Object)(cinemachineBasicMultiChannelPerlin.m_NoiseProfile))
					{
						num = 31;
						break;
					}
					goto IL_0ba6;
				case 50:
					cinemachineBasicMultiChannelPerlin.m_NoiseProfile = self.CurrentShakeTask.NoiseProfile;
					self.lastNoiscVCam = cinemachineVirtualCamera;
					goto IL_025c;
				case 4:
					array = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_04af;
				case 0:
					{
						((CameraComponent)(self)).SetCameraAngle();
						return;
					}
					IL_05c2:
					num = 41;
					break;
					IL_0c37:
					num7 = num3;
					quaternion4 = quaternion2;
					vector3 = vector;
					cameraComponent3 = cameraComponent;
					num = 39;
					break;
					IL_0216:
					num = 10;
					break;
					IL_0b6f:
					num = 0;
					break;
					IL_0538:
					num = 48;
					break;
					IL_025c:
					num = 43;
					break;
					IL_0c4b:
					num10 = num9;
					num = 38;
					break;
					IL_0b7b:
					num = 17;
					break;
					IL_067a:
					num = 51;
					break;
					IL_05db:
					num = 6;
					break;
					IL_05e7:
					num = 27;
					break;
					IL_07dc:
					num = 45;
					break;
					IL_0af4:
					num = 12;
					break;
					IL_0ba6:
					num = 44;
					break;
					IL_04af:
					num = 30;
					break;
				}
			}
		}

		public static void UpdateCameraBrain(this CameraComponent self)
		{
			CinemachineBrain cinemachineBrain = default;
						goto __obf_state_112_default;
			__obf_state_112_2:
				((CinemachineBrain)(cinemachineBrain)).ManualUpdate();
				goto IL_00c1;
			__obf_state_112_1:
				if (cinemachineBrain.m_UpdateMethod == (CinemachineBrain.UpdateMethod)3)
				{
					goto __obf_state_112_2;
				}
				goto IL_00c1;
			__obf_state_112_4:
				((CameraComponent)(self)).ChangeFovInUpdate();
				cinemachineBrain = ((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetOrAddComponent<CinemachineBrain>();
				if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_112_1;
				}
				goto IL_00c1;
			__obf_state_112_0:
				((CameraComponent)(self)).ClearAllTemporaryVCams();
				return;
			__obf_state_112_5:
				((CameraComponent)(self)).UpdateCameraInfo();
				if (!((CinemachineBrain)(cinemachineBrain)).IsBlending)
				{
					goto __obf_state_112_0;
				}
				return;
			__obf_state_112_default:
				{
					if (!((CameraComponent)(self)).IsShowcaseSingleCamera())
					{
						goto __obf_state_112_4;
					}
					return;
				}
			IL_00c1:
				goto __obf_state_112_5;


		}

		public static void ClearAllTemporaryVCams(this CameraComponent self)
		{
			switch (0)
			{
			}
			List<GameObject>.Enumerator enumerator = self.temporaryVCames.GetEnumerator();
			try
			{
				GameObject current = default;
				while (true)
				{
					IL_0085:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							((CinemachineVirtualCamera)(((GameObject)(current)).GetComponent<CinemachineVirtualCamera>())).ClearCameraCompCache((CameraComponent)(self));
							((GameObject)(current)).SetActive((((byte)(0))) != 0);
							UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(current));
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							goto end_IL_002e;
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							break;
						}
						goto IL_0085;
						continue;
						end_IL_002e:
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
			}
			self.temporaryVCames.Clear();
		}

		public static void UpdateCameraInfo(this CameraComponent self)
		{
		}

		public static Camera GetMainCamera(this CameraComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return self.MainCamera;
				case 1:
					return Camera.main;
				}
				num = ((UnityEngine.Object)(self.MainCamera) != (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		public static Camera GetSubCamera(this CameraComponent self)
		{
			return self.subCamera;
		}

		public static void SetBlendNoise(this CameraComponent self, CinemachineBlend blend, float value)
		{
			switch (0)
			{
			}
			List<GameObject>.Enumerator enumerator = self.temporaryVCames.GetEnumerator();
			try
			{
				CinemachineVirtualCamera cinemachineVirtualCamera = default;
				CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = default;
				while (true)
				{
					IL_006f:
					int num = 4;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (cinemachineVirtualCamera != blend.CamB)
							{
								num = 2;
								continue;
							}
							break;
						case 4:
							if (enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							goto end_IL_002e;
						default:
							cinemachineVirtualCamera = ((GameObject)(enumerator.Current)).GetComponent<CinemachineVirtualCamera>();
							if (((CinemachineBlend)(blend)).Uses((ICinemachineCamera)(cinemachineVirtualCamera)))
							{
								num = 1;
								continue;
							}
							break;
						case 0:
							cinemachineBasicMultiChannelPerlin.m_NoiseProfile = self.CurrentShakeTask.NoiseProfile;
							cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = value;
							cinemachineBasicMultiChannelPerlin.m_FrequencyGain = value;
							cinemachineBasicMultiChannelPerlin.m_PivotOffset = Vector3.zero;
							((Behaviour)(cinemachineBasicMultiChannelPerlin)).enabled = (((byte)(1))) != 0;
							((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject)).SetActive((((byte)(1))) != 0);
							((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Priority = (0);
							break;
						case 2:
							cinemachineBasicMultiChannelPerlin = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineBasicMultiChannelPerlin>((CameraComponent)(self));
							if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							break;
						}
						goto IL_006f;
						continue;
						end_IL_002e:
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
			}
			self.bLastBlendNoise = (byte)(1) != 0;
		}

		public static void ClearBlendNoise(this CameraComponent self)
		{
			int num = 0;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.bLastBlendNoise)
					{
						break;
					}
					return;
				case 1:
				{
					List<GameObject>.Enumerator enumerator = self.temporaryVCames.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0089:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									cinemachineVirtualCamera = ((GameObject)(enumerator.Current)).GetComponent<CinemachineVirtualCamera>();
									if ((UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(null))
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									cinemachineBasicMultiChannelPerlin = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineBasicMultiChannelPerlin>((CameraComponent)(self));
									if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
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
									goto end_IL_0047;
								case 1:
									cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = 1913848805;
									cinemachineBasicMultiChannelPerlin.m_FrequencyGain = 1913848805;
									break;
								}
								goto IL_0089;
								continue;
								end_IL_0047:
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
					}
					self.bLastBlendNoise = (byte)(0) != 0;
					return;
				}
				}
				num = 1;
			}
		}

		public static Vector3 GetTargetGroupAvgPos(this CameraComponent self, CinemachineTargetGroup targetGroup)
		{
			int num = 2;
			Vector3 vector = default;
			int num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					vector = (vector) + ((((Transform)(targetGroup.m_Targets[num3].target)).position) * (targetGroup.m_Targets[num3].weight));
					num2 += targetGroup.m_Targets[num3].weight;
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0022;
				default:
					vector = Vector3.zero;
					num2 = 1913848805;
					num3 = 0;
					goto IL_0022;
				case 4:
					num = ((num3 >= targetGroup.m_Targets.Length) ? 1 : 0);
					continue;
				case 3:
					vector = (vector) / (num2);
					break;
				case 1:
					{
						if (num2 > 1913848805)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0022:
					num = 4;
					continue;
				}
				break;
			}
			return vector;
		}

		public unsafe static void InitCamState(this CameraComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.bInit)
					{
						return;
					}
					break;
				case 1:
				{
					self.bLockPriority = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					self.curCamPriority = 10;
					self.bAdvantageDutch = (byte)(1) != 0;
					self.dutchStep = 0;
					self.curDutch = 1913848805;
					self.curDutchMax = 1913848805;
					self.lastExecutant = -1;
					self.bReachedCommonLimit = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					self.reachLevelMinusOneCount = 0;
					self.lastSwitchNormalFrame = (FP)(ExprUtility.Xor((1982057506), (-1982058437)));
					int num2 = 0;
					((CameraComponent)(self)).SetAnimationCamera(ref *(int*)((UIntPtr)(&num2)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)(0), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(ExprUtility.Multiply((-1691519837), (0))), (1913848805), (default));
					((CameraComponent)(self)).SwitchToHorizontalNormalCamera();
					self.bPause = (byte)(0) != 0;
					return;
				}
				}
				num = 1;
			}
		}

		public static void SwitchToHorizontalNormalCamera(this CameraComponent self)
		{
			int num = 1;
			int num2 = default;
			CinemachineTargetGroup[] array = default;
			CameraArgvChangeConf cameraArgvChangeConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < array.Length) ? 3 : 2);
					break;
				case 3:
					((CinemachineTargetGroup)(array[num2])).DoUpdate();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0139;
				default:
				{
					cameraArgvChangeConf = new CameraArgvChangeConf
					{
						bChangeBlend = ((byte)(1) != 0),
						blendStyle = (CinemachineBlendDefinition.Style)ExprUtility.Multiply((-1691519837), (0)),
						blendTime = 1913848805
					};
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((99001671));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
					CameraComponentSystem.ApplyLogicTransformToView((CameraComponent)(self), (((BattleWorldSnapshot)(battleWorldSnapshot2)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot2)).MyTeamId))), (BattleWorldSnapshot)(battleWorldSnapshot2));
					CameraComponentSystem.ApplyLogicTransformToView((CameraComponent)(self), (((BattleWorldSnapshot)(battleWorldSnapshot2)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot2)).OpponentTeamId))), (BattleWorldSnapshot)(battleWorldSnapshot2));
					array = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
					num2 = 0;
					goto IL_0139;
				}
				case 2:
					{
						((CameraComponent)(self)).SwitchCamera((ECameraTemplateType)(0), (ExprUtility.Multiply((-1691519837), (0))), (ECameraTargetType)(0), (((byte)(0))) != 0, (2147483647), (((byte)(1))) != 0, (cameraArgvChangeConf), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_0139:
					num = 0;
					break;
				}
			}
		}

		public unsafe static void InitVCam(this CameraComponent self, GameObject root)
		{
			int num = 10;
			ECameraTemplateType key = default;
			int count = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			string text = default;
			GameObject gameObject = default;
			Transform transform = default;
			int num2 = default;
			CinemachineCollider cinemachineCollider = default;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = default;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					self.vCamsNameDic.Add(key, count);
					((CameraComponent)(self)).SetCommonCameraCacheData((count), (CinemachineVirtualCamera)(cinemachineVirtualCamera), (943836882));
					goto IL_012f;
				case 14:
					num = (text.Contains("prebattlecam", (StringComparison)5) ? 19 : 21);
					break;
				case 2:
					gameObject = ((UnityEngine.Component)(((Transform)(transform)).GetChild((num2)))).gameObject;
					cinemachineCollider = ((GameObject)(gameObject)).GetComponent<CinemachineCollider>();
					if ((UnityEngine.Object)(cinemachineCollider))
					{
						num = 7;
						break;
					}
					goto IL_0429;
				case 19:
					self.PrebattleCamera = cinemachineVirtualCamera;
					self.PrebattleCameraIdx = count;
					((GameObject)(((UnityEngine.Component)(self.PrebattleCamera)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_012f;
				case 15:
					self.animeCamera = cinemachineVirtualCamera;
					self.animeCameraIdx = count;
					((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_012f;
				case 5:
					if (num2 >= ((Transform)(transform)).childCount)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					cinemachineVirtualCamera = ((GameObject)(gameObject)).GetComponent<CinemachineVirtualCamera>();
					num = ((!(UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(null)) ? 9 : 1);
					break;
				case 4:
					self.subAnimeCamera = cinemachineVirtualCamera;
					self.subAnimeCameraIdx = count;
					((GameObject)(((UnityEngine.Component)(self.subAnimeCamera)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_012f;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_03a6;
				case 11:
					cinemachineBasicMultiChannelPerlin = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineBasicMultiChannelPerlin>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_03f9;
				case 12:
					count = self.vCams.Count;
					((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetComponentPipeline();
					self.vCams.Add(cinemachineVirtualCamera);
					num = (text.Contains("subanimecam", (StringComparison)5) ? 4 : 17);
					break;
				case 16:
					self.subCamera = camera;
					((GameObject)(((UnityEngine.Component)(self.subCamera)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_03f9;
				case 1:
					text = ((UnityEngine.Object)(gameObject)).name;
					key = (ECameraTemplateType)(0);
					if (!text.Contains("animecam", (StringComparison)5))
					{
						num = 20;
						break;
					}
					goto IL_02d5;
				default:
					transform = ((GameObject)(root)).transform;
					num2 = 0;
					goto IL_03a6;
				case 13:
					if (!((CameraComponent)(self)).IsInCameraPosConf((string)(text), out *(ECameraTemplateType*)((UIntPtr)(&key))))
					{
						num = 8;
						break;
					}
					goto IL_02d5;
				case 8:
					((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_03f9;
				case 7:
					((Behaviour)(cinemachineCollider)).enabled = (((byte)(0))) != 0;
					goto IL_0429;
				case 6:
					((CameraComponent)(self)).InitVCam((GameObject)(gameObject));
					goto IL_03f9;
				case 9:
					camera = ((GameObject)(gameObject)).GetComponent<Camera>();
					num = ((!(UnityEngine.Object)(camera) != (UnityEngine.Object)(null)) ? 6 : 16);
					break;
				case 18:
					cinemachineBasicMultiChannelPerlin.m_PivotOffset = Vector3.zero;
					goto IL_03f9;
				case 17:
					num = (text.Contains("animecam", (StringComparison)5) ? 15 : 14);
					break;
				case 20:
					{
						if (!text.Contains("prebattlecam", (StringComparison)5))
						{
							num = 13;
							break;
						}
						goto IL_02d5;
					}
					IL_0429:
					num = 3;
					break;
					IL_02d5:
					num = 12;
					break;
					IL_012f:
					num = 11;
					break;
					IL_03f9:
					num = 0;
					break;
					IL_03a6:
					num = 5;
					break;
				}
			}
		}

		public unsafe static void SetCommonCameraCacheData(this CameraComponent self, int idx, CinemachineVirtualCamera vcam, float minDis = -1f)
		{
			int num = 9;
			CinemachineComposer cinemachineComposer = default;
			CinemachineTransposer cinemachineTransposer = default;
			CinemachineGroupComposer cinemachineGroupComposer = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					self.vCamsFov[idx] = new Vector2(vcam.m_Lens.FieldOfView, vcam.m_Lens.FieldOfView);
					goto IL_0222;
				case 8:
					self.vCamsTrackedOffset[idx] = cinemachineComposer.m_TrackedObjectOffset;
					goto IL_0067;
				case 4:
				{
					Vector3 followOffset = cinemachineTransposer.m_FollowOffset;
					followOffset.y = 1913848805;
					minDis = ((Vector3*)((nint)(&followOffset)))->magnitude;
					goto IL_00c6;
				}
				case 0:
					if (minDis < 1913848805)
					{
						num = 4;
						break;
					}
					goto IL_00c6;
				case 2:
					self.vCamsMinLength[idx] = minDis;
					self.vCameraDefaultDis[idx] = minDis;
					self.vCamsDamping[idx] = new Vector3(cinemachineTransposer.m_XDamping, cinemachineTransposer.m_YDamping, cinemachineTransposer.m_ZDamping);
					self.vCamsOffset[idx] = cinemachineTransposer.m_FollowOffset;
					goto IL_0216;
				case 1:
					self.vCamsFov[idx] = new Vector2(cinemachineGroupComposer.m_MinimumFOV, cinemachineGroupComposer.m_MaximumFOV);
					goto IL_0222;
				default:
					cinemachineTransposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0216;
				case 3:
					self.vCamsScreenX[idx] = cinemachineComposer.m_ScreenX;
					self.vCamsSoftZoneWidth[idx] = cinemachineComposer.m_SoftZoneWidth;
					cinemachineGroupComposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineGroupComposer>((CameraComponent)(self));
					num = ((!(UnityEngine.Object)(cinemachineGroupComposer) != (UnityEngine.Object)(null)) ? 7 : 1);
					break;
				case 6:
					self.vCamsDutch[idx] = vcam.m_Lens.Dutch;
					cinemachineComposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0067;
				case 5:
					{
						self.vCamsSymmetryState[idx] = (byte)(0) != 0;
						return;
					}
					IL_00c6:
					num = 2;
					break;
					IL_0067:
					num = 5;
					break;
					IL_0216:
					num = 6;
					break;
					IL_0222:
					num = 8;
					break;
				}
			}
		}

		public unsafe static void RegisterCharacterCamera(this CameraComponent self, long unitId, CinemachineVirtualCamera vcam)
		{
			int num = 7;
			int num2 = default;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = default;
			ECameraTemplateType key = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					self.vCharacterCamOwner[num2] = unitId;
					cinemachineBasicMultiChannelPerlin = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineBasicMultiChannelPerlin>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_013a;
				default:
					if (!self.vCharacterCamsNameDic.ContainsKey(unitId))
					{
						num = 8;
						break;
					}
					goto IL_01db;
				case 4:
					num2 = self.vCharacterCamsNameDic[unitId][key];
					self.vCams[num2] = vcam;
					goto IL_0146;
				case 6:
					((CinemachineVirtualCamera)(vcam)).GetComponentPipeline();
					self.vCams.Add(vcam);
					num2 = ExprUtility.Subtract((self.vCams.Count), (1));
					self.vCharacterCamsNameDic[unitId].Add(key, self.vCams.Count - ExprUtility.Xor((-2097817526), (-2097817525)));
					goto IL_0146;
				case 5:
					((GameObject)(((UnityEngine.Component)(vcam)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 8:
					self.vCharacterCamsNameDic.Add(unitId, new Dictionary<ECameraTemplateType, int>());
					goto IL_01db;
				case 2:
					cinemachineBasicMultiChannelPerlin.m_PivotOffset = Vector3.zero;
					goto IL_013a;
				case 3:
					num2 = -1;
					num = ((!self.vCharacterCamsNameDic[unitId].ContainsKey(key)) ? 6 : 4);
					break;
				case 1:
				{
					string text = ((UnityEngine.Object)(((UnityEngine.Component)(vcam)).gameObject)).name;
					num = ((!((CameraComponent)(self)).IsInCameraPosConf((string)(text), out *(ECameraTemplateType*)((UIntPtr)(&key)))) ? 5 : 3);
					break;
				}
				case 0:
					{
						((CameraComponent)(self)).SetCharacterCameraCacheData((num2), (CinemachineVirtualCamera)(vcam));
						return;
					}
					IL_013a:
					num = 0;
					break;
					IL_01db:
					num = 1;
					break;
					IL_0146:
					num = 9;
					break;
				}
			}
		}

		public static void SetCharacterCameraCacheData(this CameraComponent self, int idx, CinemachineVirtualCamera vcam)
		{
			int num = 1;
			CinemachineComposer cinemachineComposer = default;
			CinemachineTransposer cinemachineTransposer = default;
			CinemachineGroupComposer cinemachineGroupComposer = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.vCamsDutch[idx] = vcam.m_Lens.Dutch;
					cinemachineComposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00da;
				case 2:
					self.vCamsDamping[idx] = new Vector3(cinemachineTransposer.m_XDamping, cinemachineTransposer.m_YDamping, cinemachineTransposer.m_ZDamping);
					self.vCamsOffset[idx] = cinemachineTransposer.m_FollowOffset;
					goto IL_0071;
				case 3:
					self.vCamsFov[idx] = new Vector2(cinemachineGroupComposer.m_MinimumFOV, cinemachineGroupComposer.m_MaximumFOV);
					goto IL_00da;
				case 5:
					self.vCamsScreenX[idx] = cinemachineComposer.m_ScreenX;
					self.vCamsTrackedOffset[idx] = cinemachineComposer.m_TrackedObjectOffset;
					self.vCamsSoftZoneWidth[idx] = cinemachineComposer.m_SoftZoneWidth;
					cinemachineGroupComposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineGroupComposer>((CameraComponent)(self));
					num = ((UnityEngine.Object)(cinemachineGroupComposer) != (UnityEngine.Object)(null) ? 3 : 6);
					break;
				case 6:
					self.vCamsFov[idx] = new Vector2(vcam.m_Lens.FieldOfView, vcam.m_Lens.FieldOfView);
					goto IL_00da;
				default:
					cinemachineTransposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0071;
				case 4:
					{
						self.vCamsSymmetryState[idx] = (byte)(0) != 0;
						return;
					}
					IL_0071:
					num = 0;
					break;
					IL_00da:
					num = 4;
					break;
				}
			}
		}

		public static void UnRegisterCharacterCamera(this CameraComponent self, long unitId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.vCharacterCamsNameDic.ContainsKey(unitId))
					{
						return;
					}
					break;
				case 0:
				{
					Dictionary<ECameraTemplateType, int>.ValueCollection.Enumerator enumerator = self.vCharacterCamsNameDic[unitId].Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_008a:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0056;
									}
									num = 1;
									continue;
								}
								int current = enumerator.Current;
								self.vCams[current] = null;
								self.vCharacterCamOwner.Remove(current);
								goto IL_008a;
								continue;
								end_IL_0056:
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
					}
					self.vCharacterCamsNameDic.Remove(unitId);
					return;
				}
				}
				num = 0;
			}
		}

		public unsafe static void OnTeamMemberResume(this CameraComponent self, Evt_ResumeUnitLogic argv)
		{
			int num = 3;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (argv.TeamId == num3)
					{
						goto IL_00bb;
					}
					return;
				case 4:
					if (!CameraComponentSystem.TryCameraTeams((BattleWorldSnapshot)(battleWorldSnapshot), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3))))
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					CameraComponentSystem.RefreshMemberCamera((CameraComponent)(self), (argv.UnitId));
					return;
				case 2:
					{
						if (argv.TeamId != num2)
						{
							num = 0;
							continue;
						}
						goto IL_00bb;
					}
					IL_00bb:
					num = 1;
					continue;
				}
				Scene scene = ((Entity)(self)).CurrentScene();
				TraceRt.ViewEnter((ExprUtility.Xor((492132727), (301032419))));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot != null)
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		public unsafe static void OnTeamMemberChange(this CameraComponent self, Evt_ChangeTeamMainMember argv)
		{
			int num = 5;
			int num5 = default;
			int num3 = default;
			int num4 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (argv.TeamId != num5)
					{
						return;
					}
					goto IL_0055;
				case 0:
					num3 = ((argv.TeamId == num4) ? num5 : num4);
					num = 2;
					continue;
				case 3:
					if (argv.TeamId != num4)
					{
						num = 4;
						continue;
					}
					goto IL_0055;
				case 1:
					if (CameraComponentSystem.TryCameraTeams((BattleWorldSnapshot)(battleWorldSnapshot), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num5))))
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					{
						int num2 = num3;
						self.bSetTargetFail = (byte)(0) != 0;
						CameraComponentSystem.BindTeamLookAt((CameraComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot), (num2), (argv.TeamId));
						CameraComponentSystem.BindLookAtPair((CameraComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
						CameraComponentSystem.RefreshMemberCamera((CameraComponent)(self), (argv.NewUnitId));
						((CameraComponent)(self)).OnForceChangeMainMember((argv));
						return;
					}
					IL_0055:
					num = 0;
					continue;
				}
				Scene scene = ((Entity)(self)).CurrentScene();
				TraceRt.ViewEnter((1009021871 ^ 0x3BC32B83));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 1;
			}
		}

		public static void OnRoundStart(this CameraComponent self, Evt_OnRoundStart argv)
		{
			((CameraComponent)(self)).SetCameraTarget();
		}

		public static void OnForceChangeMainMember(this CameraComponent self, Evt_ChangeTeamMainMember argv)
		{
			long value = default;
						goto __obf_state_113_default;
			__obf_state_113_1:
				if (self.delayAimeSwitchCamOwner == argv.OldUnitId)
				{
					goto __obf_state_113_5;
				}
				goto IL_0041;
			__obf_state_113_7:
				CameraComponentSystem.ForceChangeCharacterCam((CameraComponent)(self), (argv.NewUnitId));
				return;
			__obf_state_113_0:
				if (self.bAimeDelaySwitchCam)
				{
					goto __obf_state_113_6;
				}
				goto IL_0041;
			__obf_state_113_5:
				self.delayAimeSwitchCamOwner = argv.NewUnitId;
				goto IL_0041;
			__obf_state_113_9:
				if (self.lastChangeInfo.ownerLogicId == argv.OldUnitId)
				{
					goto __obf_state_113_8;
				}
				goto IL_0121;
			__obf_state_113_default:
				if (self.lastChangeInfo.ownerLogicId != 0)
				{
					goto __obf_state_113_9;
				}
				goto IL_0121;
			__obf_state_113_4:
				if (self.vCharacterCamOwner.TryGetValue(((CameraComponent)(self)).modeId, out value))
				{
					goto __obf_state_113_2;
				}
				return;
			__obf_state_113_2:
				if (value == argv.OldUnitId)
				{
					goto __obf_state_113_7;
				}
				return;
			__obf_state_113_8:
				self.lastChangeInfo.ownerLogicId = argv.NewUnitId;
				goto IL_0121;
			__obf_state_113_6:
				{
					if (self.delayAimeSwitchCamOwner != 0)
					{
						goto __obf_state_113_1;
					}
					goto IL_0041;
				}
			IL_0041:
				goto __obf_state_113_4;
			IL_0121:
				goto __obf_state_113_0;


		}

		[AsyncStateMachine(typeof(<ForceChangeCharacterCam>d__34))]
		public static System.Threading.Tasks.Task ForceChangeCharacterCam(this CameraComponent self, int newUnitId, int oldUnitId)
		{
			<ForceChangeCharacterCam>d__34 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.self = self;
			stateMachine.newUnitId = newUnitId;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<ForceChangeCharacterCam>d__35))]
		private static System.Threading.Tasks.Task ForceChangeCharacterCam(this CameraComponent self, int newLogicId)
		{
			<ForceChangeCharacterCam>d__35 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.self = self;
			stateMachine.newLogicId = newLogicId;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public unsafe static void SetCameraTarget(this CameraComponent self)
		{
			int num = 1;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (CameraComponentSystem.TryCameraTeams((BattleWorldSnapshot)(battleWorldSnapshot), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3))))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					self.bSetTargetFail = (byte)(0) != 0;
					CameraComponentSystem.BindTeamLookAt((CameraComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot), (num2), (num3));
					CameraComponentSystem.BindTeamLookAt((CameraComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot), (num3), (num2));
					CameraComponentSystem.BindLookAtPair((CameraComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
					self.bInit = (byte)(1) != 0;
					return;
				}
				Scene scene = ((Entity)(self)).CurrentScene();
				TraceRt.ViewEnter((159010838));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 0;
			}
		}

		public static void SetLookAtTarget(this CameraComponent self, GameObjectComponent target1, GameObjectComponent target2)
		{
			if (target1 == null || target2 == null)
			{
				return;
			}
			int num = 7;
			CinemachineTargetGroup cinemachineTargetGroup2 = default;
			Transform transform = default;
			CinemachineTargetGroup cinemachineTargetGroup6 = default;
			Transform transform2 = default;
			int num2 = default;
			CinemachineTargetGroup[] array = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			CinemachineTargetGroup cinemachineTargetGroup4 = default;
			while (true)
			{
				CinemachineTargetGroup cinemachineTargetGroup3;
				CinemachineTargetGroup cinemachineTargetGroup8;
				CinemachineTargetGroup cinemachineTargetGroup7;
				switch (num)
				{
				case 6:
					((CameraComponent)(self)).AdjustCommonCameraTargetGroupWeight((self._modeID));
					return;
				case 2:
					cinemachineTargetGroup3 = cinemachineTargetGroup2;
					transform = ((GameObject)(((GameObjectComponent)(target1)).GameObject_View)).transform;
					self.bSetTargetFail = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0339;
				case 5:
				{
					CinemachineTargetGroup cinemachineTargetGroup5 = cinemachineTargetGroup6;
					cinemachineTargetGroup5.m_Targets[0].target = transform;
					cinemachineTargetGroup5.m_Targets[ExprUtility.Multiply((-1691519837), (0))].weight = 1908845755;
					cinemachineTargetGroup5.m_Targets[0].radius = 1913848805;
					cinemachineTargetGroup5.m_Targets[1].target = transform2;
					cinemachineTargetGroup5.m_Targets[ExprUtility.Xor((-2097817526), (-2097817525))].weight = 1908845755;
					cinemachineTargetGroup5.m_Targets[1].radius = 1913848805;
					((CinemachineTargetGroup)(cinemachineTargetGroup5)).DoUpdate();
					num2 += 1;
					goto IL_0068;
				}
				case 11:
					num = ((num2 < array.Length) ? 4 : 6);
					break;
				case 0:
					cinemachineTargetGroup8 = cinemachineTargetGroup;
					transform = ((GameObject)(((GameObjectComponent)(target1)).FixedCamLookRoot)).transform;
					transform2 = ((GameObject)(((GameObjectComponent)(target2)).FixedCamLookRoot)).transform;
					goto IL_031d;
				case 9:
					cinemachineTargetGroup7 = cinemachineTargetGroup2;
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						cinemachineTargetGroup6 = cinemachineTargetGroup7;
						num = 3;
						break;
					}
					goto IL_0355;
				case 8:
					cinemachineTargetGroup8 = cinemachineTargetGroup;
					transform = ((GameObject)(((GameObjectComponent)(target1)).CamLookRoot)).transform;
					transform2 = ((GameObject)(((GameObjectComponent)(target2)).CamLookRoot)).transform;
					goto IL_031d;
				case 1:
					array = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0068;
				case 3:
					cinemachineTargetGroup7 = cinemachineTargetGroup6;
					transform2 = ((GameObject)(((GameObjectComponent)(target2)).GameObject_View)).transform;
					self.bSetTargetFail = (byte)(1) != 0;
					goto IL_0355;
				default:
					if ((UnityEngine.Object)(self.VCamsRoot) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 10:
					cinemachineTargetGroup3 = cinemachineTargetGroup4;
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						cinemachineTargetGroup2 = cinemachineTargetGroup3;
						num = 2;
						break;
					}
					goto IL_0339;
				case 4:
					{
						CinemachineTargetGroup obj = array[num2];
						transform = null;
						transform2 = null;
						if (((UnityEngine.Object)(((UnityEngine.Component)(obj)).gameObject)).name.StartsWith("Fixed"))
						{
							cinemachineTargetGroup = obj;
							num = 0;
						}
						else
						{
							cinemachineTargetGroup = obj;
							num = 8;
						}
						break;
					}
					IL_0339:
					cinemachineTargetGroup2 = cinemachineTargetGroup3;
					num = 9;
					break;
					IL_0068:
					num = 11;
					break;
					IL_0355:
					cinemachineTargetGroup6 = cinemachineTargetGroup7;
					num = 5;
					break;
					IL_031d:
					cinemachineTargetGroup4 = cinemachineTargetGroup8;
					num = 10;
					break;
				}
			}
		}

		public static void OverrideCameraMode(this CameraComponent self, int modeId, bool bOverridecorrectAT = false, float _correctAT = 30f)
		{
			CinemachineTransposer cinemachineTransposer = default;
						goto __obf_state_114_default;
			__obf_state_114_4:
				if (!self.bInit)
				{
					return;
				}
				goto __obf_state_114_2;
			__obf_state_114_1:
				self.backupModeId = self._modeID;
				goto IL_002e;
			__obf_state_114_5:
				if (self.backupModeId < ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_114_1;
				}
				goto IL_002e;
			__obf_state_114_default:
				if (self.vCams.Count <= modeId)
				{
					return;
				}
				goto __obf_state_114_4;
			__obf_state_114_0:
				self.lastModeId = self._modeID;
				self._modeID = modeId;
				((CameraComponent)(self)).ActivateVCam((modeId));
				cinemachineTransposer = ((CinemachineVirtualCamera)(self.vCams[modeId])).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
				if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_114_7;
				}
				return;
			__obf_state_114_2:
				if (CameraComponentSystem.IsAnimeCamera((CameraComponent)(self), (CinemachineVirtualCamera)(self.vCams[modeId])))
				{
					return;
				}
				goto __obf_state_114_6;
			__obf_state_114_7:
				self.curVCamDamping = new Vector3(cinemachineTransposer.m_XDamping, cinemachineTransposer.m_YDamping, cinemachineTransposer.m_ZDamping);
				self.curChangeDampingTime = self.minChangeDampingTime;
				self.bChangeDamping = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return;
			__obf_state_114_6:
				{
					((CameraComponent)(self)).AdjustCommonCamera((modeId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((bOverridecorrectAT ? ((byte)1) : ((byte)0))) != 0, (_correctAT));
					((CameraComponent)(self)).AdjustCommonCameraTargetGroupWeight((modeId));
					((CameraComponent)(self)).AdjustCommonCameraLen((modeId), (((byte)(1))) != 0);
					if (modeId >= 0)
					{
						goto __obf_state_114_5;
					}
					return;
				}
			IL_002e:
				goto __obf_state_114_0;


		}

		public static void UpdateInput(this CameraComponent self, InputComponent _input)
		{
		}

		public static void SetVCamActive(CinemachineVirtualCamera vcam, bool bActive)
		{
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = ((UnityEngine.Component)(vcam)).transform.GetEnumerator();
				try
				{
					Transform transform = default;
					CinemachineComponentBase[] array = default;
					int num2 = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							default:
								transform = (Transform)enumerator.Current;
								if ((UnityEngine.Object)(((UnityEngine.Component)(transform)).GetComponent<CinemachinePipeline>()) != (UnityEngine.Object)(null))
								{
									num = 4;
									continue;
								}
								break;
							case 4:
								array = ((UnityEngine.Component)(transform)).GetComponents<CinemachineComponentBase>();
								num2 = 0;
								goto IL_0054;
							case 0:
								if (num2 < array.Length)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								{
									((Behaviour)(array[num2])).enabled = ((bActive ? ((byte)1) : ((byte)0))) != 0;
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_0054;
								}
								IL_0054:
								num = 0;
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
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		public static void ActivateVCam(this CameraComponent self, int id)
		{
			int num = 1;
			int num2 = default;
			bool flag = default;
			Transform transform = default;
			CinemachineComponentBase cinemachineComponentBase4 = default;
			int num4 = default;
			CinemachineComponentBase cinemachineComponentBase2 = default;
			CinemachineComponentBase[] array = default;
			int num3 = default;
			CinemachineComponentBase cinemachineComponentBase3 = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			CinemachineTargetGroup cinemachineTargetGroup2 = default;
			object obj2 = default;
			object obj5 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (id < 0)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (id < self.vCams.Count)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					if (!CameraComponentSystem.IsAnimeCamera((CameraComponent)(self), (CinemachineVirtualCamera)(self.vCams[num2])))
					{
						num = 7;
						break;
					}
					goto IL_05d2;
				case 4:
					if ((UnityEngine.Object)(self.vCams[num2]) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_05d2;
				case 5:
					num2 = 0;
					goto IL_05c6;
				case 3:
					((CinemachineVirtualCameraBase)(self.vCams[num2])).Priority = (1000);
					goto IL_00eb;
				case 7:
					flag = ((GameObject)(((UnityEngine.Component)(self.vCams[num2])).gameObject)).activeSelf;
					((GameObject)(((UnityEngine.Component)(self.vCams[num2])).gameObject)).SetActive((((num2 == id) ? ((byte)1) : ((byte)0))) != 0);
					if (num2 == id)
					{
						num = 3;
						break;
					}
					goto IL_00eb;
				case 0:
					{
						IEnumerator enumerator = ((UnityEngine.Component)(self.vCams[num2])).transform.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0245:
								num = 4;
								while (true)
								{
									CinemachineComponentBase cinemachineComponentBase;
									object obj;
									CinemachineComponentBase cinemachineComponentBase5;
									int num5;
									switch (num)
									{
									default:
										transform = (Transform)enumerator.Current;
										if ((UnityEngine.Object)(((UnityEngine.Component)(transform)).GetComponent<CinemachinePipeline>()) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										break;
									case 1:
										cinemachineComponentBase = cinemachineComponentBase4;
										if (ExprUtility.And((num4), (flag ? 1 : 0)) != 0)
										{
											cinemachineComponentBase2 = cinemachineComponentBase;
											num = 9;
											continue;
										}
										goto IL_036e;
									case 3:
										array = ((UnityEngine.Component)(transform)).GetComponents<CinemachineComponentBase>();
										num3 = 0;
										goto IL_01f9;
									case 8:
										obj = cinemachineComponentBase3;
										if (num2 != id)
										{
											cinemachineComponentBase3 = (CinemachineComponentBase)obj;
											num = 5;
											continue;
										}
										goto IL_0342;
									case 10:
										cinemachineComponentBase5 = cinemachineComponentBase3;
										num5 = 0;
										goto IL_0350;
									case 5:
										cinemachineComponentBase5 = cinemachineComponentBase3;
										num5 = ((num2 == self.lastModeId) ? 1 : 0);
										goto IL_0350;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 6;
											continue;
										}
										goto end_IL_0192;
									case 0:
										if (num3 < array.Length)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										obj = array[num3];
										if (((Behaviour)(obj)).enabled)
										{
											cinemachineComponentBase3 = (CinemachineComponentBase)obj;
											num = 8;
											continue;
										}
										goto IL_0342;
									case 7:
										((Behaviour)(cinemachineComponentBase2)).enabled = (((num2 == id) ? ((byte)1) : ((byte)0))) != 0;
										num3 = ExprUtility.Add((num3), (1));
										goto IL_01f9;
									case 9:
										{
											cinemachineComponentBase = cinemachineComponentBase2;
											self.vCams[num2].m_Lens.FieldOfView = ((CinemachineVirtualCameraBase)(self.vCams[num2])).State.Lens.FieldOfView;
											goto IL_036e;
										}
										IL_01f9:
										num = 0;
										continue;
										IL_0350:
										num4 = num5;
										cinemachineComponentBase4 = cinemachineComponentBase5;
										num = 1;
										continue;
										IL_036e:
										cinemachineComponentBase2 = cinemachineComponentBase;
										num = 7;
										continue;
										IL_0342:
										cinemachineComponentBase3 = (CinemachineComponentBase)obj;
										num = 10;
										continue;
									}
									goto IL_0245;
									continue;
									end_IL_0192:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						num = 8;
						goto IL_03bd;
					}
					IL_062b:
					num2 += 1;
					goto IL_05c6;
					IL_00eb:
					num = 0;
					break;
					IL_05c6:
					num = 10;
					goto IL_03bd;
					IL_05d2:
					num = 0;
					goto IL_03bd;
					IL_03bd:
					while (true)
					{
						object obj3;
						object obj4;
						switch (num)
						{
						case 4:
							((CinemachineTargetGroup)(cinemachineTargetGroup)).DoUpdate();
							goto IL_0710;
						case 3:
							obj3 = ((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(self.vCams[num2])).Follow)).gameObject)).GetComponent<CinemachineTargetGroup>();
							goto IL_0750;
						case 13:
							goto end_IL_03bd;
						case 9:
							cinemachineTargetGroup2 = (CinemachineTargetGroup)obj2;
							if ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(self.vCams[num2])).Follow) != (UnityEngine.Object)(null))
							{
								num = 3;
								continue;
							}
							obj3 = null;
							goto IL_0750;
						case 0:
							goto IL_062b;
						case 5:
							if ((UnityEngine.Object)(cinemachineTargetGroup) != (UnityEngine.Object)(null))
							{
								num = 11;
								continue;
							}
							goto IL_0710;
						case 12:
							if ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(self.vCams[num2])).LookAt) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							obj4 = null;
							goto IL_0742;
						case 10:
							goto IL_0698;
						case 6:
							cinemachineTargetGroup = (CinemachineTargetGroup)obj5;
							if ((UnityEngine.Object)(cinemachineTargetGroup2) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							goto IL_05a8;
						case 7:
							goto IL_06c9;
						case 1:
							obj4 = ((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(self.vCams[num2])).LookAt)).gameObject)).GetComponent<CinemachineTargetGroup>();
							goto IL_0742;
						case 2:
							((CinemachineTargetGroup)(cinemachineTargetGroup2)).DoUpdate();
							goto IL_05a8;
						case 11:
							{
								if ((UnityEngine.Object)(cinemachineTargetGroup) != (UnityEngine.Object)(cinemachineTargetGroup2))
								{
									num = 4;
									continue;
								}
								goto IL_0710;
							}
							IL_05a8:
							num = 5;
							continue;
							IL_0710:
							num = 13;
							continue;
							IL_0742:
							obj2 = obj4;
							num = 9;
							continue;
							IL_0750:
							obj5 = obj3;
							num = 6;
							continue;
						}
						num = ((num2 != id) ? 7 : 12);
						continue;
						end_IL_03bd:
						break;
					}
					((CinemachineVirtualCameraBase)(self.vCams[num2])).InternalUpdateCameraState((((CinemachineVirtualCameraBase)(self.vCams[num2])).State.ReferenceUp), (-214368108));
					((CameraComponent)(self)).AdjustCommonCameraTargetGroupWeight((num2));
					((CameraComponent)(self)).AdjustCommonCameraLen((num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CinemachineVirtualCameraBase)(self.vCams[num2])).InternalUpdateCameraState((((CinemachineVirtualCameraBase)(self.vCams[num2])).State.ReferenceUp), (-214368108));
					((CameraComponent)(self)).AdjustCommonCameraTargetGroupWeight((num2));
					((CameraComponent)(self)).AdjustCommonCameraLen((num2), (((byte)(1))) != 0);
					((CinemachineVirtualCameraBase)(self.vCams[num2])).InternalUpdateCameraState((((CinemachineVirtualCameraBase)(self.vCams[num2])).State.ReferenceUp), (-214368108));
					((CameraComponent)(self)).AdjustCommonCameraTargetGroupWeight((num2));
					((CameraComponent)(self)).AdjustCommonCameraLen((num2), (((byte)(1))) != 0);
					((CinemachineVirtualCameraBase)(self.vCams[num2])).InternalUpdateCameraState((((CinemachineVirtualCameraBase)(self.vCams[num2])).State.ReferenceUp), (-214368108));
					goto IL_05d2;
					IL_06c9:
					((CinemachineVirtualCamera)(self.vCams[num2])).InvalidateComponentPipeline();
					goto IL_05d2;
					IL_0698:
					if (num2 < self.vCams.Count)
					{
						num = 4;
						break;
					}
					return;
				}
			}
		}

		public static void ClearCameraCompCache(this CinemachineVirtualCamera self, CameraComponent camSys)
		{
			if (camSys == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!camSys.cameraCompCache.ContainsKey(self))
					{
						return;
					}
					break;
				case 0:
					camSys.cameraCompCache.Remove(self);
					return;
				}
				num = 0;
			}
		}

		public unsafe static T GetCinemachineComponentEx<T>(this CinemachineVirtualCamera self, CameraComponent camSys) where T : CinemachineComponentBase
		{
			if (camSys == null)
			{
				return null;
			}
			if (!camSys.cameraCompCache.TryGetValue(self, out var value))
			{
				value = new Dictionary<System.Type, CinemachineComponentBase>();
				camSys.cameraCompCache[self] = value;
			}
			System.Type typeFromHandle = typeof(T);
			if (value.TryGetValue(typeFromHandle, out var value2))
			{
				return value2 as T;
			}
			CinemachinePipeline cinemachinePipeline = default;
			foreach (Transform item in ((UnityEngine.Component)(self)).transform)
			{
				((UnityEngine.Component)(item)).TryGetComponent(out *(CinemachinePipeline*)((UIntPtr)(&cinemachinePipeline)));
				if ((UnityEngine.Object)(cinemachinePipeline) != (UnityEngine.Object)(null))
				{
					item.TryGetComponent<T>(out var component);
					if ((UnityEngine.Object)(component) != (UnityEngine.Object)(null))
					{
						value[typeFromHandle] = component;
						return component;
					}
				}
			}
			value[typeFromHandle] = null;
			return null;
		}

		public static void AddCLR(this CameraComponent self, CamLookRootComponent clr)
		{
			self.CLRs.Add(clr);
		}

		public static void RemoveCLRsUnder(this CameraComponent self, Transform root)
		{
			if (self == null)
			{
				return;
			}
			CamLookRootComponent camLookRootComponent = default;
			List<CamLookRootComponent> cLRs = default;
			int num2 = default;
						goto __obf_state_115_default;
			__obf_state_115_0:
				if (!((Transform)(((UnityEngine.Component)(camLookRootComponent)).transform)).IsChildOf((Transform)(root)))
				{
					goto IL_003a;
				}
				goto IL_0087;
			__obf_state_115_3:
				camLookRootComponent = cLRs[num2];
				if (!(UnityEngine.Object)(camLookRootComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_115_1;
				}
				goto IL_0087;
			__obf_state_115_5:
				if (num2 >= 0)
				{
					goto __obf_state_115_3;
				}
				return;
			__obf_state_115_4:
				num2 -= 1;
				goto IL_009d;
			__obf_state_115_2:
				cLRs.RemoveAt(num2);
				goto IL_003a;
			__obf_state_115_default:
				cLRs = self.CLRs;
				num2 = ExprUtility.Subtract((cLRs.Count), (1));
				goto IL_009d;
			__obf_state_115_1:
				{
					if ((UnityEngine.Object)(root) != (UnityEngine.Object)(null))
					{
						goto __obf_state_115_0;
					}
					goto IL_003a;
				}
			IL_009d:
				goto __obf_state_115_5;
			IL_0087:
				goto __obf_state_115_2;
			IL_003a:
				goto __obf_state_115_4;


		}

		public static void ViewLateUpdate(this CameraComponent self, Evt_CamerCompLateUpdate evt)
		{
			if (EngineRuntime.Pause)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CameraComponent)(self)).GetMainCamera()) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (!((GameObject)(((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).gameObject)).activeSelf)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					((CameraComponent)(self)).UpdateShowcaseSingleCamera();
					return;
				case 0:
					num = ((!((CameraComponent)(self)).IsShowcaseSingleCamera()) ? 2 : 4);
					break;
				case 2:
					((CameraComponent)(self)).UpdateCamera();
					((CameraComponent)(self)).CamSysLateUpdate();
					((CameraComponent)(self)).UpdateCameraBrain();
					return;
				}
			}
		}

		public static void UpdateCamera(this CameraComponent self)
		{
			switch (0)
			{
			default:
			{
				List<CamLookRootComponent>.Enumerator enumerator = self.CLRs.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((CamLookRootComponent)(enumerator.Current)).UpdatePosition();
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

		public unsafe static void GetObjInScreenInfo(this CameraComponent self, GameObject Go, out float dis, out float angle)
		{
			Vector3 vector = ((Transform)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).transform)).forward;
			Vector3 vector2 = ((Transform)(((GameObject)(Go)).transform)).forward;
			vector2.y = 1913848805;
			vector2 = ((Vector3*)((nint)(&vector2)))->normalized;
			vector.y = 1913848805;
			vector = ((Vector3*)((nint)(&vector)))->normalized;
			angle = Vector3.SignedAngle((vector), (vector2), (Vector3.up));
			Vector3 vector3 = (((Transform)(((GameObject)(Go)).transform)).position) - (((Transform)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).transform)).position);
			vector3.y = 1913848805;
			float num = ((Vector3*)((nint)(&vector3)))->magnitude;
			vector3 = ((Vector3*)((nint)(&vector3)))->normalized;
			float num2 = Vector3.SignedAngle((vector3), (vector), (Vector3.up));
			dis = ExprUtility.Multiply((num), (Mathf.Cos((num2 * -290689601))));
		}

		public static Transform GetCameraTrans(this CameraComponent self)
		{
			int num = ((self == null) ? 4 : 2);
			Camera camera = default;
			Camera camera2 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					camera = ((CameraComponent)(self)).GetMainCamera();
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return null;
				default:
					camera2 = Camera.main;
					if (!(UnityEngine.Object)(camera2) != (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 5;
					break;
				case 2:
					cinemachineVirtualCamera = ((CameraComponent)(self)).GetCurVCam();
					num = ((!(UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				case 5:
					return ((UnityEngine.Component)(camera2)).transform;
				case 0:
					return ((UnityEngine.Component)(cinemachineVirtualCamera)).transform;
				case 3:
					return ((UnityEngine.Component)(camera)).transform;
				}
			}
		}

		public unsafe static void UpdateCameraCacheData(this CameraComponent self, int id, CinemachineVirtualCamera vCam, float minDis)
		{
			int num = 0;
			ECameraTemplateType key = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num2 = self.vCamsNameDic[key];
					((CameraComponent)(self)).SetCommonCameraCacheData((num2), (CinemachineVirtualCamera)(vCam), (minDis));
					return;
				}
				case 2:
				{
					int num2 = -1;
					num = ((id != -1) ? 3 : 1);
					continue;
				}
				case 3:
				{
					int num2 = self.vCharacterCamsNameDic[id][key];
					((CameraComponent)(self)).SetCharacterCameraCacheData((num2), (CinemachineVirtualCamera)(vCam));
					return;
				}
				}
				string text = ((UnityEngine.Object)(((UnityEngine.Component)(vCam)).gameObject)).name;
				if (!((CameraComponent)(self)).IsInCameraPosConf((string)(text), out *(ECameraTemplateType*)((UIntPtr)(&key))))
				{
					return;
				}
				num = 2;
			}
		}

		public static void InitNewVCam(this CameraComponent self, GameObject newVCamGo)
		{
			int num = 0;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = default;
			while (true)
			{
				switch (num)
				{
				default:
					cinemachineBasicMultiChannelPerlin = ((CinemachineVirtualCamera)(((GameObject)(newVCamGo)).GetComponent<CinemachineVirtualCamera>())).GetCinemachineComponentEx<CinemachineBasicMultiChannelPerlin>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = 1913848805;
					cinemachineBasicMultiChannelPerlin.m_FrequencyGain = 1913848805;
					return;
				}
				num = 1;
			}
		}

		public unsafe static void SyncCameraData(this CameraComponent self, int id, CinemachineVirtualCamera vCam)
		{
			int num = 3;
			int num3 = default;
			ECameraTemplateType key = default;
			UnitView unitView = default;
			int num4 = default;
			UnitView unitView2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = -1;
					if (id != -1)
					{
						num = 0;
						break;
					}
					return;
				default:
				{
					string text = ((UnityEngine.Object)(((UnityEngine.Component)(vCam)).gameObject)).name;
					if (((CameraComponent)(self)).IsInCameraPosConf((string)(text), out *(ECameraTemplateType*)((UIntPtr)(&key))))
					{
						num = 1;
						break;
					}
					return;
				}
				case 0:
					unitView = UnitViewRegistry.ViewOf((id));
					if (unitView == null)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					int num2 = ((UnitView)(unitView)).ConfigId;
					string value = ((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2)))).Camera;
					Dictionary<long, Dictionary<ECameraTemplateType, int>>.KeyCollection.Enumerator enumerator = self.vCharacterCamsNameDic.Keys.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 4;
									continue;
								case 1:
								{
									GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(vCam)).gameObject), (Transform)(((Transform)(((UnityEngine.Component)(self.vCams[num3])).transform)).parent));
									((Transform)(((GameObject)(gameObject)).transform)).SetSiblingIndex((((Transform)(((UnityEngine.Component)(self.vCams[num3])).transform)).GetSiblingIndex()));
									CinemachineVirtualCamera cinemachineVirtualCamera = ((GameObject)(gameObject)).GetComponent<CinemachineVirtualCamera>();
									((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt = (Transform)(((CinemachineVirtualCameraBase)(self.vCams[num3])).LookAt);
									((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow = (Transform)(((CinemachineVirtualCameraBase)(self.vCams[num3])).Follow);
									((GameObject)(gameObject)).SetActive(((((GameObject)(((UnityEngine.Component)(self.vCams[num3])).gameObject)).activeSelf ? ((byte)1) : ((byte)0))) != 0);
									UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(self.vCams[num3])).gameObject));
									self.vCams[num3] = cinemachineVirtualCamera;
									((CameraComponent)(self)).SetCharacterCameraCacheData((num3), (CinemachineVirtualCamera)(cinemachineVirtualCamera));
									((CameraComponent)(self)).InitNewVCam((GameObject)(gameObject));
									break;
								}
								default:
									num4 = (int)enumerator.Current;
									unitView2 = UnitViewRegistry.ViewOf((num4));
									if (unitView2 != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((UnitView)(unitView2)).ConfigId)))).Camera.Equals(value, (StringComparison)5))
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									num3 = self.vCharacterCamsNameDic[num4][key];
									if (num4 != id)
									{
										num = 1;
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		public static void SwitchCameraByToolBox(this CameraComponent self, int id, CinemachineVirtualCamera vCam)
		{
			switch (0)
			{
			}
			ECameraTemplateType eCameraTemplateType = (ECameraTemplateType)(0);
			string value = ((UnityEngine.Object)(((UnityEngine.Component)(vCam)).gameObject)).name;
			bool flag = (byte)(0) != 0;
			List<CCameraPosition>.Enumerator enumerator = ((TbCameraPosition)(((Tables)(CfgManager.tables)).TbCameraPosition)).DataList.GetEnumerator();
			int num;
			try
			{
				CCameraPosition current = default;
				while (true)
				{
					IL_00f5:
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							if (((CCameraPosition)(current)).Name.Equals(value, (StringComparison)5))
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							eCameraTemplateType = ((CCameraPosition)(current)).Id;
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_007b;
						}
						goto IL_00f5;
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
			if (!flag)
			{
				return;
			}
			num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((id == -1) ? 0 : 1);
					break;
				case 0:
					((CameraComponent)(self)).SwitchCamera((ECameraTemplateType)((int)eCameraTemplateType), (0), (ECameraTargetType)(0), (((byte)(0))) != 0, (10), (((byte)(0))) != 0, (default), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 1:
					((CameraComponent)(self)).SwitchCamera((ECameraTemplateType)((int)eCameraTemplateType), (id), (ECameraTargetType)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0, (10), (((byte)(0))) != 0, (default), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public static bool IsInCameraPosConf(this CameraComponent self, string name, out ECameraTemplateType type)
		{
			switch (0)
			{
			default:
			{
				bool result = (byte)(0) != 0;
				type = (ECameraTemplateType)(0);
				List<CCameraPosition>.Enumerator enumerator = ((TbCameraPosition)(((Tables)(CfgManager.tables)).TbCameraPosition)).DataList.GetEnumerator();
				try
				{
					CCameraPosition current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								result = (byte)(1) != 0;
								type = ((CCameraPosition)(current)).Id;
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return result;
							default:
								current = enumerator.Current;
								if (((CCameraPosition)(current)).Name.Equals(name, (StringComparison)5))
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static void GetAllVCamsByID(this CameraComponent self, int ownerID, List<CinemachineVirtualCamera> retList)
		{
			int num = 2;
			Dictionary<ECameraTemplateType, int> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					dictionary = self.vCharacterCamsNameDic[ownerID];
					goto IL_0050;
				default:
					retList.Clear();
					dictionary = null;
					num = ((ownerID == -1) ? 3 : 0);
					break;
				case 3:
					dictionary = self.vCamsNameDic;
					goto IL_0050;
				case 1:
					{
						Dictionary<ECameraTemplateType, int>.ValueCollection.Enumerator enumerator = dictionary.Values.GetEnumerator();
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
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									}
									break;
								}
								int current = enumerator.Current;
								retList.Add(self.vCams[current]);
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
					IL_0050:
					if (dictionary != null)
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		public static CinemachineVirtualCamera GetCurVCam(this CameraComponent self)
		{
			int num2 = default;
						goto __obf_state_116_default;
			__obf_state_116_3:
				if (num2 >= self.vCams.Count)
				{
					goto IL_0036;
				}
				goto __obf_state_116_0;
			__obf_state_116_2:
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_116_3;
				}
				goto IL_0036;
			__obf_state_116_default:
				num2 = ((CameraComponent)(self)).modeId;
				if (self.vCams != null)
				{
					goto __obf_state_116_2;
				}
				goto IL_0036;
			__obf_state_116_0:
				{
					return self.vCams[num2];
				}
			IL_0036:
				return null;


		}

		public unsafe static float GetCommonCamMinDis(this CameraComponent self, CinemachineVirtualCamera vCam)
		{
			int num2 = default;
			ECameraTemplateType key = default;
						goto __obf_state_117_default;
			__obf_state_117_2:
				return self.vCameraDefaultDis[num2];
			__obf_state_117_1:
				num2 = -1;
				num2 = self.vCamsNameDic[key];
				if (self.vCameraDefaultDis.ContainsKey(num2))
				{
					goto __obf_state_117_2;
				}
				return 1913848805;
			__obf_state_117_default:
				{
					string text = ((UnityEngine.Object)(((UnityEngine.Component)(vCam)).gameObject)).name;
					if (!((CameraComponent)(self)).IsInCameraPosConf((string)(text), out *(ECameraTemplateType*)((UIntPtr)(&key))))
					{
						return 1913848805;
					}
					goto __obf_state_117_1;
				}


		}

		public static int GetCurVCamOwnerID(this CameraComponent self)
		{
			long value = default;
						goto __obf_state_118_default;
			__obf_state_118_1:
				if (self.vCharacterCamOwner.TryGetValue(((CameraComponent)(self)).modeId, out value))
				{
					goto __obf_state_118_0;
				}
				return -1;
			__obf_state_118_0:
				return (int)value;
			__obf_state_118_default:
				if (!((IEnumerable<int>)(self.vCamsNameDic.Values)).Contains((((CameraComponent)(self)).modeId)))
				{
					goto __obf_state_118_1;
				}
				return -1;


		}

		public static void OnGetCalcCameraAngle(this CameraComponent self, Evt_CalcCameraAngle argv)
		{
			((CameraComponent)(self)).SetCameraAngle();
		}

		public static void SetCameraAngle(this CameraComponent self)
		{
		}

		public static void GetCameraTheoreticalPos(this CameraComponent self, CinemachineVirtualCamera vcam, ref Vector3 pos, ref Vector3 lookAtPos)
		{
			CinemachineComposer cinemachineComposer = default;
			Transform transform2 = default;
			CinemachineTargetGroup cinemachineTargetGroup2 = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			CinemachineTransposer cinemachineTransposer = default;
						goto __obf_state_119_default;
			__obf_state_119_3:
				{
					Vector3 trackedObjectOffset = cinemachineComposer.m_TrackedObjectOffset;
					lookAtPos = ((Transform)(transform2)).TransformPoint((trackedObjectOffset));
					if ((UnityEngine.Object)(cinemachineTargetGroup2) != (UnityEngine.Object)(null))
					{
						goto __obf_state_119_1;
					}
					goto IL_012e;
				}
			__obf_state_119_4:
				{
					Vector3 vector2 = ((CameraComponent)(self)).GetTargetGroupAvgPos((CinemachineTargetGroup)(cinemachineTargetGroup));
					lookAtPos = (lookAtPos) + ((vector2) - (((Transform)(transform2)).position));
					return;
				}
			__obf_state_119_default:
				cinemachineTargetGroup2 = ((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(vcam)).LookAt)).gameObject)).GetComponent<CinemachineTargetGroup>();
				cinemachineTargetGroup = ((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(vcam)).Follow)).gameObject)).GetComponent<CinemachineTargetGroup>();
				cinemachineComposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self));
				transform2 = ((CinemachineComponentBase)(cinemachineComposer)).LookAtTarget;
				lookAtPos = ((Transform)(transform2)).position;
				if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_119_3;
				}
				goto IL_012e;
			__obf_state_119_1:
				{
					Vector3 vector3 = ((CameraComponent)(self)).GetTargetGroupAvgPos((CinemachineTargetGroup)(cinemachineTargetGroup2));
					lookAtPos = (lookAtPos) + ((vector3) - (((Transform)(transform2)).position));
					goto IL_012e;
				}
			__obf_state_119_2:
				cinemachineTransposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
				pos = ((Transform)(((UnityEngine.Component)(vcam)).transform)).position;
				if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_119_0;
				}
				return;
			__obf_state_119_0:
				{
					Vector3 vector = ((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset;
					Transform transform = ((CinemachineComponentBase)(cinemachineTransposer)).FollowTarget;
					pos = ((Transform)(transform)).TransformPoint((vector));
					if ((UnityEngine.Object)(cinemachineTargetGroup) != (UnityEngine.Object)(null))
					{
						goto __obf_state_119_4;
					}
					return;
				}
			IL_012e:
				goto __obf_state_119_2;


		}

		public unsafe static void GetCameraTheoreticalPos(this CameraComponent self, int idx, ref Vector3 pos, ref Vector3 lookAtPos)
		{
			((CameraComponent)(self)).GetCameraTheoreticalPos((CinemachineVirtualCamera)(self.vCams[idx]), ref pos, ref lookAtPos);
		}

		public unsafe static float GetCameraAngle(this CameraComponent self, int unitId)
		{
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num4 = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			float num2 = default;
						goto __obf_state_120_default;
			__obf_state_120_1:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).TryGetUnitIndex((unitId), out *(int*)((UIntPtr)(&num4))))
				{
					goto __obf_state_120_6;
				}
				goto IL_01bd;
			__obf_state_120_6:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamCount > (1))
				{
					goto __obf_state_120_7;
				}
				goto IL_01bd;
			__obf_state_120_3:
				vector = (vector2) - (vector3);
				goto IL_01bd;
			__obf_state_120_5:
				{
					int num3 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot2)).OtherTeamOf((result = ref ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitAt((num4)).Group))));
					if (CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(battleWorldSnapshot2), (num3), out *(Vector3*)((UIntPtr)(&vector2))))
					{
						goto __obf_state_120_8;
					}
					goto IL_01bd;
				}
			__obf_state_120_0:
				num2 += 1151386240;
				goto IL_0082;
			__obf_state_120_7:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamAt((1)).TeamId != 0)
				{
					goto __obf_state_120_5;
				}
				goto IL_01bd;
			__obf_state_120_9:
				{
					vector.y = 1913848805;
					((Vector3*)((nint)(&vector)))->Normalize();
					Vector3 vector4 = ((Transform)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).transform)).forward;
					vector4.y = 1913848805;
					((Vector3*)((nint)(&vector4)))->Normalize();
					num2 = Vector3.SignedAngle((vector4), (vector), (Vector3.up));
					if (num2 < 1913848805)
					{
						goto __obf_state_120_0;
					}
					goto IL_0082;
				}
			__obf_state_120_8:
				if (CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(battleWorldSnapshot2), (unitId), out *(Vector3*)((UIntPtr)(&vector3))))
				{
					goto __obf_state_120_3;
				}
				goto IL_01bd;
			__obf_state_120_default:
				{
					vector = ((Transform)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).transform)).forward;
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((267925410));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null && unitId != 0)
					{
						goto __obf_state_120_1;
					}
					goto IL_01bd;
				}
			__obf_state_120_2:
				{
					return Mathf.Clamp((num2), (1913848805), (1151386240));
				}
			IL_01bd:
				goto __obf_state_120_9;
			IL_0082:
				goto __obf_state_120_2;


		}

		public unsafe static float GetCameraAngle(this CameraComponent self)
		{
			int num = 6;
			float num3 = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num4 = default;
			Vector3 vector3 = default;
			Vector3 vector4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = Vector3.Angle((vector), (vector2));
					goto IL_023b;
				case 10:
				{
					CinemachineTargetGroup cinemachineTargetGroup = ((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).gameObject)).GetComponent<CinemachineTargetGroup>();
					vector2 = (((Transform)(cinemachineTargetGroup.m_Targets[0].target)).position) - (((Transform)(cinemachineTargetGroup.m_Targets[1].target)).position);
					goto IL_02e2;
				}
				case 0:
					if (CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(battleWorldSnapshot), (num4), out *(Vector3*)((UIntPtr)(&vector3))))
					{
						num = 3;
						continue;
					}
					goto IL_02e2;
				case 4:
					if (num3 > -1884000426)
					{
						num = 8;
						continue;
					}
					break;
				case 7:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((1)).TeamId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02e2;
				case 5:
				{
					int num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((ExprUtility.Multiply((-1691519837), (0)))).TeamId));
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((1)).TeamId));
					if (CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(battleWorldSnapshot), (num5), out *(Vector3*)((UIntPtr)(&vector4))))
					{
						num = 0;
						continue;
					}
					goto IL_02e2;
				}
				case 3:
					vector2 = (vector4) - (vector3);
					goto IL_02e2;
				case 9:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((0x52C8FA17 ^ 1484011043));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 11;
						continue;
					}
					goto IL_02e2;
				}
				default:
					cinemachineVirtualCamera = self.vCams[((CameraComponent)(self)).modeId];
					vector2 = ((Transform)(((UnityEngine.Component)(cinemachineVirtualCamera)).transform)).forward;
					num = ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt) != (UnityEngine.Object)(null) ? 10 : 9);
					continue;
				case 2:
					num3 = Vector3.Angle((vector), ((943836882) * (vector2)));
					goto IL_023b;
				case 8:
					num3 -= 1281707553;
					break;
				case 12:
				{
					vector = ((Transform)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).transform)).forward;
					float num2 = Vector3.Angle((((Transform)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).transform)).right), (vector2));
					num3 = 1913848805;
					num = ((num2 < -1884000426) ? 1 : 2);
					continue;
				}
				case 11:
					{
						if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount > (1))
						{
							num = 7;
							continue;
						}
						goto IL_02e2;
					}
					IL_02e2:
					num = 12;
					continue;
					IL_023b:
					num = 4;
					continue;
				}
				break;
			}
			return num3;
		}

		public unsafe static void UpdateBattleCenter(this CameraComponent self)
		{
			Vector3 vector2 = default;
			float num3 = default;
			Vector3 vector = default;
						goto __obf_state_121_default;
			__obf_state_121_4:
				if (Vector3.Angle((vector2), (((Transform)(((GameObject)(self.SceneCameraAnimaGo)).transform)).forward)) < num3)
				{
					goto __obf_state_121_6;
				}
				goto IL_002f;
			__obf_state_121_2:
				vector2 = (Quaternion.Euler((1913848805), (-657091676), (1913848805))) * (vector2);
				goto IL_00b7;
			__obf_state_121_1:
				vector = ((Transform)(((GameObject)(self.SceneCameraAnimaGo)).transform)).position;
				goto IL_009f;
			__obf_state_121_default:
				{
					CinemachineTargetGroup cinemachineTargetGroup = ((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(self.vCams[((CameraComponent)(self)).modeId])).LookAt)).gameObject)).GetComponent<CinemachineTargetGroup>();
					Vector3 vector4 = (((Transform)(cinemachineTargetGroup.m_Targets[0].target)).position) - (((Transform)(cinemachineTargetGroup.m_Targets[1].target)).position);
					vector4.y = 1913848805;
					((Vector3*)((nint)(&vector4)))->Normalize();
					vector2 = (Quaternion.Euler((1913848805), (-296568727), (1913848805))) * (vector4);
					vector = ((((Transform)(cinemachineTargetGroup.m_Targets[0].target)).position) + (((Transform)(cinemachineTargetGroup.m_Targets[1].target)).position)) / (-1492999995);
					((Transform)(((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).transform)).forward;
					if (Vector3.Angle((vector2), (vector4)) > -1884000426)
					{
						goto __obf_state_121_2;
					}
					goto IL_00b7;
				}
			__obf_state_121_6:
				vector2 = ((Transform)(((GameObject)(self.SceneCameraAnimaGo)).transform)).forward;
				goto IL_002f;
			__obf_state_121_5:
				{
					float num2 = 1657413863;
					num3 = -300083321;
					Vector3 vector3 = (vector) - (((Transform)(((GameObject)(self.SceneCameraAnimaGo)).transform)).position);
					if (((Vector3*)((nint)(&vector3)))->magnitude < num2)
					{
						goto __obf_state_121_1;
					}
					goto IL_009f;
				}
			__obf_state_121_3:
				{
					((Transform)(((GameObject)(self.SceneCameraAnimaGo)).transform)).SetLocalPositionAndRotation((vector), (Quaternion.LookRotation((vector2))));
					return;
				}
			IL_002f:
				goto __obf_state_121_3;
			IL_009f:
				goto __obf_state_121_4;
			IL_00b7:
				goto __obf_state_121_5;


		}

		public unsafe static void GetCameraTarget(this CameraComponent self, out Vector3 pos, out Quaternion dir)
		{
			int num = 0;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CinemachineTransposer cinemachineTransposer = default;
			CinemachineComposer cinemachineComposer = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					dir = ((Transform)(((UnityEngine.Component)(cinemachineVirtualCamera)).transform)).rotation;
					cinemachineTransposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 3:
				{
					Vector3 trackedObjectOffset = cinemachineComposer.m_TrackedObjectOffset;
					Transform transform = ((CinemachineComponentBase)(cinemachineComposer)).LookAtTarget;
					pos = ((Transform)(transform)).TransformPoint((trackedObjectOffset));
					break;
				}
				case 1:
				{
					Vector3 vector4 = ((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset;
					Vector3 vector5 = ((Transform)(((CinemachineComponentBase)(cinemachineTransposer)).FollowTarget)).TransformPoint((vector4));
					dir = Quaternion.LookRotation(((pos) - (vector5)));
					return;
				}
				default:
				{
					cinemachineVirtualCamera = self.vCams[((CameraComponent)(self)).modeId];
					CinemachineTargetGroup cinemachineTargetGroup = ((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).gameObject)).GetComponent<CinemachineTargetGroup>();
					Vector3 vector = (((Transform)(cinemachineTargetGroup.m_Targets[ExprUtility.Multiply((-1691519837), (0))].target)).position) - (((Transform)(cinemachineTargetGroup.m_Targets[1].target)).position);
					vector.y = 1913848805;
					((Vector3*)((nint)(&vector)))->Normalize();
					Vector3 vector2 = (Quaternion.Euler((1913848805), (-296568727), (1913848805))) * (vector);
					(Quaternion.Euler((1913848805), (1281707553), (1913848805))) * (vector2);
					Vector3 vector3 = (((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).position) - (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject)).transform)).position);
					vector3.y = 1913848805;
					((Vector3*)((nint)(&vector3)))->Normalize();
					pos = ((Transform)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).position;
					cinemachineComposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				}
				}
				num = 2;
			}
		}

		public static void SetAngle(this CameraComponent self, Vector3 angle)
		{
		}

		public static CinemachineVirtualCamera GetLiveVCam(this CameraComponent self)
		{
			return ((CinemachineBrain)(((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>())).ActiveVirtualCamera as CinemachineVirtualCamera;
		}

		public static void EnableCameraUpdate(this CameraComponent self, bool bEnable)
		{
			((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>();
			CameraComponentSystem.EnableSubCameraUpdate((CameraComponent)(self), ((bEnable ? ((byte)1) : ((byte)0))) != 0);
		}

		public static void StartShake(this CameraComponent self, float time, float dampTime, float amplitudePosX, float amplitudePosY, float amplitudePosZ, float amplitudeRotX, float amplitudeRotY, float amplitudeRotZ, NoiseSettings noiseProfile = null)
		{
			int num = 10;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num3 >= self.CurrentShakeTask.NoiseProfile.OrientationNoise.Length)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					if ((UnityEngine.Object)(noiseProfile) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					continue;
				case 3:
					noiseProfile = self.defaultNoiseProfile;
					break;
				case 1:
				{
					self.CurrentShakeTask.NoiseProfile.OrientationNoise[num3].X.Amplitude *= amplitudeRotX;
					self.CurrentShakeTask.NoiseProfile.OrientationNoise[num3].Y.Amplitude *= amplitudeRotY;
					ref float amplitude = ref self.CurrentShakeTask.NoiseProfile.OrientationNoise[num3].Z.Amplitude;
					amplitude = ExprUtility.Multiply((amplitude), (amplitudeRotZ));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_015d;
				}
				default:
					CameraComponentSystem.RemoveCurrentShakeTask((CameraComponent)(self));
					if ((UnityEngine.Object)(noiseProfile) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 6:
					self.CurrentShakeTask = new CameraComponent.ShakeTask
					{
						Enable = ((byte)(1) != 0),
						TimeDuration = time,
						TimeDamp = dampTime,
						Timer = 1913848805,
						NoiseProfile = UnityEngine.Object.Instantiate((NoiseSettings)(noiseProfile))
					};
					num2 = 0;
					goto IL_01ed;
				case 7:
					num3 = 0;
					goto IL_015d;
				case 0:
					if ((UnityEngine.Object)(self.defaultNoiseProfile) == (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					goto IL_0125;
				case 5:
					num = ((num2 < self.CurrentShakeTask.NoiseProfile.PositionNoise.Length) ? 8 : 7);
					continue;
				case 9:
					self.defaultNoiseProfile = AssetCache.GetCachedAssetAutoLoad<NoiseSettings>((string)("StShake.asset"));
					goto IL_0125;
				case 8:
					{
						self.CurrentShakeTask.NoiseProfile.PositionNoise[num2].X.Amplitude *= amplitudePosX;
						self.CurrentShakeTask.NoiseProfile.PositionNoise[num2].Y.Amplitude *= amplitudePosY;
						self.CurrentShakeTask.NoiseProfile.PositionNoise[num2].Z.Amplitude *= amplitudePosZ;
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_01ed;
					}
					IL_015d:
					num = 4;
					continue;
					IL_0125:
					num = 3;
					continue;
					IL_01ed:
					num = 5;
					continue;
				}
				num = 2;
			}
		}

		private static void RemoveCurrentShakeTask(this CameraComponent self)
		{
			((CameraComponent)(self)).ClearBlendNoise();
			self.CurrentShakeTask.Enable = (byte)(0) != 0;
		}

		public static void ForceClearLock(this CameraComponent self)
		{
			self.bLockPriority = (byte)(0) != 0;
		}

		public static void InvokeDelayChange(this CameraComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CameraComponent)(self)).SwitchCamera((self.delayAimeSwitchCamOwner), (self.delayAimeSwitchCamConf), (((byte)(1))) != 0);
					self.bAimeDelaySwitchCam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					self.delayAimeSwitchCamOwner = 0;
					return;
				default:
					num = (self.bAimeDelaySwitchCam ? 1 : 2);
					break;
				case 2:
					((CameraComponent)(self)).SwitchCamera((self.lastChangeInfo.ownerLogicId), (self.lastChangeInfo.switchConf), (((byte)(1))) != 0);
					return;
				}
			}
		}

		public unsafe static void LateEnterFrame(this CameraComponent self)
		{
			int num = 6;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			ref BattleWorldUnit reference = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((447153836));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 1;
						break;
					}
					return;
				}
				case 3:
					num = ((self.delayTime > ExprUtility.Multiply((-1691519837), (0))) ? 7 : 5);
					break;
				case 2:
					self.delayTime -= 1;
					return;
				case 1:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((self.delayTaskOwner), out *(int*)((UIntPtr)(&num2))))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					reference = ref result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
					if (!reference.Pause)
					{
						num = 4;
						break;
					}
					goto IL_00ab;
				case 4:
					if (!reference.Freeze)
					{
						goto IL_00ab;
					}
					return;
				case 5:
					((CameraComponent)(self)).SwitchCamera((self.delayTaskOwner), (self.delayChangeInfo), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					{
						if (self.delayTaskOwner == 0)
						{
							return;
						}
						num = 3;
						break;
					}
					IL_00ab:
					num = 2;
					break;
				}
			}
		}

		public unsafe static void DelaySwitchCamera(this CameraComponent self, int delayTime, ECameraTemplateType CameraPos, int ownerId, ECameraTargetType type, bool bLockPriority, int priority, CameraArgvChangeConf changeConf)
		{
						goto __obf_state_122_default;
			__obf_state_122_1:
				if (self.curCamPriority > priority)
				{
					return;
				}
				goto IL_0070;
			__obf_state_122_3:
				if (self.bLockPriority)
				{
					goto __obf_state_122_1;
				}
				goto IL_0070;
			__obf_state_122_4:
				if (((Entity)(self)).CurrentScene() == null)
				{
					return;
				}
				goto __obf_state_122_3;
			__obf_state_122_default:
				if (((Entity)(self)).ClientScene() != null)
				{
					goto __obf_state_122_4;
				}
				return;
			__obf_state_122_2:
				{
					self.bLockPriority = bLockPriority;
					self.curCamPriority = priority;
					self.delayTime = delayTime;
					self.delayTaskOwner = ownerId;
					((SwitchVCamDetailConf*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.delayChangeInfo)))->SetData((ECameraTemplateType)((int)CameraPos), (ECameraTargetType)((int)type), ((bLockPriority ? ((byte)1) : ((byte)0))) != 0, (priority), (changeConf));
					return;
				}
			IL_0070:
				goto __obf_state_122_2;


		}

		public static void SwitchCamera(this CameraComponent self, int ownerId, SwitchVCamDetailConf changeConf, bool bExitAnimCam)
		{
			CameraArgvChangeConf cameraArgvChangeConf = new CameraArgvChangeConf(changeConf);
			((CameraComponent)(self)).SwitchCamera((ECameraTemplateType)((int)changeConf.Type), (ownerId), (ECameraTargetType)((int)changeConf.CameraPosType), ((changeConf.bLockPriority ? ((byte)1) : ((byte)0))) != 0, (changeConf.priority), (((byte)(1))) != 0, (cameraArgvChangeConf), (((byte)(0))) != 0, ((bExitAnimCam ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
		}

		public static void SwitchCamera(this CameraComponent self, ECameraTemplateType CameraPos, int ownerId = 0, ECameraTargetType type = ECameraTargetType.common, bool bLockPriority = false, int priority = 10, bool bUseChangeConf = false, CameraArgvChangeConf changeConf = default(CameraArgvChangeConf), bool bSetLog = false, bool bExitAnimCam = false, bool bMustHorizontal = false)
		{
			NoramlSwitchCMD cmd = default;
			cmd.CameraPos = CameraPos;
			cmd.ownerId = ownerId;
			cmd.type = type;
			cmd.bLockPriority = bLockPriority;
			cmd.priority = priority;
			cmd.bUseChangeConf = bUseChangeConf;
			cmd.changeConf = changeConf;
			cmd.bSetLog = bSetLog;
			cmd.bExitAnimCam = bExitAnimCam;
			cmd.bMustHorizontal = bMustHorizontal;
			self.SwitchCamList.Add(new SwitchCameraCMD(cmd));
		}

		public unsafe static void DoSwitchCamera(this CameraComponent self, NoramlSwitchCMD cmd)
		{
			int num = 21;
			ECameraTargetType eCameraTargetType = default;
			ECameraTemplateType eCameraTemplateType = default;
			int ownerId = default;
			bool bLockPriority = default;
			int priority = default;
			bool bUseChangeConf = default;
			CameraArgvChangeConf changeConf = default;
			bool bSetLog = default;
			bool bExitAnimCam = default;
			bool bMustHorizontal = default;
			Timeline timeline = default;
			object obj = default;
			UnitView unitView = default;
			CameraComponent cameraComponent2 = default;
			int num9 = default;
			int num8 = default;
			int num7 = default;
			bool flag = default;
			int num15 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ECameraTemplateType eCameraTemplateType3 = default;
			CCameraPosition cCameraPosition = default;
			CSpChapter cSpChapter = default;
			CameraComponent cameraComponent = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				object obj2;
				CameraComponent cameraComponent3;
				int num10;
				int num11;
				int num12;
				int num13;
				int num16;
				switch (num)
				{
				case 24:
					if (eCameraTargetType == (ECameraTargetType)5)
					{
						return;
					}
					goto IL_0412;
				default:
					eCameraTemplateType = cmd.CameraPos;
					ownerId = cmd.ownerId;
					eCameraTargetType = cmd.type;
					bLockPriority = cmd.bLockPriority;
					priority = cmd.priority;
					bUseChangeConf = cmd.bUseChangeConf;
					changeConf = cmd.changeConf;
					bSetLog = cmd.bSetLog;
					bExitAnimCam = cmd.bExitAnimCam;
					bMustHorizontal = cmd.bMustHorizontal;
					if (((Entity)(self)).ClientScene() == null)
					{
						return;
					}
					num = 30;
					break;
				case 22:
					self.bInChangeFov = (byte)(0) != 0;
					num = ((UnityEngine.Object)(self.animeCamera) != (UnityEngine.Object)(null) ? 4 : 10);
					break;
				case 7:
					timeline = (Timeline)obj;
					if (timeline != null)
					{
						num = 3;
						break;
					}
					goto IL_02d7;
				case 23:
					obj2 = ((UnitView)(unitView)).ActiveTimeline;
					goto IL_06eb;
				case 11:
					if (changeConf.bForceExitAnimCam)
					{
						num = 6;
						break;
					}
					goto IL_01a9;
				case 28:
					if (self.bLockCurCam)
					{
						return;
					}
					num = 22;
					break;
				case 19:
					cameraComponent3 = cameraComponent2;
					num10 = num9;
					num11 = num8;
					num12 = num7;
					num13 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0721;
				case 17:
					if (self.bLockPriority)
					{
						num = 9;
						break;
					}
					goto IL_05ac;
				case 29:
					if (((uint)num15 & (bUseChangeConf ? 1u : 0u)) != 0)
					{
						num = 11;
						break;
					}
					goto IL_01a9;
				case 15:
					self.debugLog += ZString.Concat((string)(eCameraTemplateType.ToString()), (string)("("), (string)(eCameraTargetType.ToString()), (string)(")"));
					self.bLockPriority = bLockPriority;
					self.curCamPriority = priority;
					self.delayTaskOwner = 0;
					num = ((!((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf || bExitAnimCam) ? 1 : 16);
					break;
				case 13:
					cameraComponent3 = cameraComponent2;
					num10 = num9;
					num11 = num8;
					num12 = num7;
					num13 = 0;
					goto IL_0721;
				case 4:
					num16 = (((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf ? 1 : 0);
					goto IL_06dd;
				case 27:
					Log.Error((string)(ZString.Format((string)("No CameraPosition : {0}"), (ECameraTemplateType)((int)eCameraTemplateType))));
					return;
				case 6:
					CameraComponentSystem.ApplyAnimationCamera((CameraComponent)(self), (new AnimeSwitchCMD
					{
						bOn = ((byte)(0) != 0)
					}));
					goto IL_01a9;
				case 25:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).CurSpChapterId != -1)
					{
						num = 12;
						break;
					}
					goto IL_0406;
				case 1:
				{
					eCameraTemplateType3 = eCameraTemplateType;
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((241585078));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (battleWorldSnapshot != null && eCameraTargetType == ECameraTargetType.common && eCameraTemplateType == ECameraTemplateType.Normal)
					{
						num = 25;
						break;
					}
					goto IL_0406;
				}
				case 30:
					if (((Entity)(self)).CurrentScene() != null)
					{
						num = 17;
						break;
					}
					return;
				case 9:
					if (self.curCamPriority > priority)
					{
						return;
					}
					goto IL_05ac;
				case 16:
					self.bAimeDelaySwitchCam = (byte)(1) != 0;
					self.delayAimeSwitchCamOwner = ownerId;
					((SwitchVCamDetailConf*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.delayAimeSwitchCamConf)))->SetData((ECameraTemplateType)((int)eCameraTemplateType), (ECameraTargetType)((int)eCameraTargetType), ((bLockPriority ? ((byte)1) : ((byte)0))) != 0, (priority), (changeConf));
					return;
				case 8:
					Log.Info((string)(ZString.Concat((string)("CameraInfo: SwitchCamera "), (ownerId), (string)(" "), (string)(eCameraTemplateType3.ToString()), (string)("["), (ECameraTargetType)((int)eCameraTargetType), (string)("]: "), (string)(((CCameraPosition)(cCameraPosition)).Name))));
					if (!CameraComponentSystem.IsCameraValidInChapter((BattleWorldSnapshot)(battleWorldSnapshot), (((CCameraPosition)(cCameraPosition)).SpChapterList)))
					{
						return;
					}
					if (battleWorldSnapshot == null)
					{
						num = 5;
						break;
					}
					goto IL_0412;
				case 10:
					num16 = 0;
					goto IL_06dd;
				case 20:
					unitView = UnitViewRegistry.ViewOf((ownerId));
					self.debugLog = "not from timeline ";
					if (!bSetLog || ownerId == 0)
					{
						goto IL_02d7;
					}
					if (unitView == null)
					{
						obj2 = null;
						goto IL_06eb;
					}
					num = 23;
					break;
				case 18:
					((CameraComponent)(self)).curCamPos = (ECameraTemplateType)((int)eCameraTemplateType);
					cCameraPosition = ((TbCameraPosition)(((Tables)(CfgManager.tables)).TbCameraPosition)).GetOrDefault((ECameraTemplateType)((int)eCameraTemplateType));
					num = ((cCameraPosition != null) ? 8 : 27);
					break;
				case 12:
					cSpChapter = ((TbSpChapter)(((Tables)(CfgManager.tables)).TbSpChapter)).GetOrDefault((((BattleWorldSnapshot)(battleWorldSnapshot)).CurSpChapterId));
					if (cSpChapter != null)
					{
						num = 26;
						break;
					}
					goto IL_0406;
				case 5:
					if (eCameraTargetType != (ECameraTargetType)2)
					{
						num = 24;
						break;
					}
					return;
				case 2:
					eCameraTemplateType = ((CSpChapter)(cSpChapter)).NormalCamera;
					flag = (byte)(1) != 0;
					goto IL_0406;
				case 26:
					if (((CSpChapter)(cSpChapter)).NormalCamera != ECameraTemplateType.Normal)
					{
						num = 2;
						break;
					}
					goto IL_0406;
				case 3:
				{
					FP fP = (((Timeline)(timeline)).viewLogicTime) / (EngineTime.fixedDeltaTime_Orignal);
					int num14 = ((FP*)((nint)(&fP)))->AsInt();
					self.debugLog = ZString.Concat((string)("("), (num14), (string)(") "));
					goto IL_02d7;
				}
				case 14:
				{
					self.lastChangeInfo.ownerLogicId = ownerId;
					((SwitchVCamDetailConf*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.lastChangeInfo.switchConf)))->SetData((ECameraTemplateType)((int)eCameraTemplateType), (ECameraTargetType)((int)eCameraTargetType), ((bLockPriority ? ((byte)1) : ((byte)0))) != 0, (priority), (changeConf));
					self.lastChangeInfo.switchConf.bChangeMinAngle = (byte)(0) != 0;
					ECameraTemplateType eCameraTemplateType2 = ((CCameraPosition)(cCameraPosition)).Id;
					int num6 = ownerId;
					ECameraTargetType eCameraTargetType2 = eCameraTargetType;
					if (bUseChangeConf)
					{
						num7 = (int)eCameraTargetType2;
						num8 = num6;
						num9 = (int)eCameraTemplateType2;
						cameraComponent2 = self;
						num = 19;
					}
					else
					{
						num7 = (int)eCameraTargetType2;
						num8 = num6;
						num9 = (int)eCameraTemplateType2;
						cameraComponent2 = self;
						num = 13;
					}
					break;
				}
				case 0:
					{
						CameraComponentSystem.ApplySwitchCameraCore((CameraComponent)(cameraComponent), (ECameraTemplateType)(num2), (num3), (ECameraTargetType)(num4), (((byte)num5)) != 0, (changeConf), (BattleWorldSnapshot)(battleWorldSnapshot), ((bMustHorizontal ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_06eb:
					obj = obj2;
					num = 7;
					break;
					IL_02d7:
					num = 15;
					break;
					IL_05ac:
					num = 28;
					break;
					IL_0721:
					num5 = num13;
					num4 = num12;
					num3 = num11;
					num2 = num10;
					cameraComponent = cameraComponent3;
					num = 0;
					break;
					IL_0412:
					num = 14;
					break;
					IL_01a9:
					num = 20;
					break;
					IL_0406:
					num = 18;
					break;
					IL_06dd:
					num15 = num16;
					num = 29;
					break;
				}
			}
		}

		public static void SetCutsceneBlend(this CameraComponent self, CinemachineBlendDefinition.Style blendStyle, float blendTime)
		{
			int num = 0;
			CinemachineBrain cinemachineBrain = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cinemachineBrain.m_CustomBlends.m_CustomBlends[1].m_From = "**ANY CAMERA**";
					cinemachineBrain.m_CustomBlends.m_CustomBlends[1].m_To = self.CutsceneCameraName;
					cinemachineBrain.m_CustomBlends.m_CustomBlends[1].m_Blend.m_Style = blendStyle;
					cinemachineBrain.m_CustomBlends.m_CustomBlends[ExprUtility.Xor((-2097817526), (-2097817525))].m_Blend.m_Time = blendTime;
					return;
				case 3:
					if ((UnityEngine.Object)(cinemachineBrain.m_CustomBlends) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (cinemachineBrain.m_CustomBlends.m_CustomBlends.Length != 0)
					{
						num = 2;
						continue;
					}
					return;
				}
				cinemachineBrain = ((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>();
				if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		public unsafe static void AdvantageDutch(this CameraComponent self, int ownerId)
		{
			if (ownerId == 0)
			{
				return;
			}
			int num = 4;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self.bAdvantageDutch)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					self.vCams[self._modeID].m_Lens.Dutch = Mathf.Clamp(((float)self.dutchStep * self.curDutch), (943836882 * self.curDutchMax), (self.curDutchMax));
					return;
				default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((390317692));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 7;
						break;
					}
					goto IL_0157;
				}
				case 3:
					num2 = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3)).Group;
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((num2)) >= 0)
					{
						num = 1;
						break;
					}
					goto IL_0157;
				case 6:
					self.dutchStep -= 1;
					goto IL_0157;
				case 5:
					self.dutchStep += 1;
					goto IL_0157;
				case 7:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((ownerId), out *(int*)((UIntPtr)(&num3))))
					{
						num = 3;
						break;
					}
					goto IL_0157;
				case 1:
					{
						num = ((num2 == ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId) ? 5 : 6);
						break;
					}
					IL_0157:
					num = 0;
					break;
				}
			}
		}

		public unsafe static float GetTargetCameraAngle(this CameraComponent self, int ownerId, int cameraIdx)
		{
			int num = 6;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref BattleWorldUnit reference = default;
			Vector3 vector5 = default;
			int num6 = default;
			Vector3 vector4 = default;
			Vector3 vector = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 3:
					if (CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(battleWorldSnapshot), (reference.LogicId), out *(Vector3*)((UIntPtr)(&vector5))))
					{
						num = 5;
						break;
					}
					goto IL_0071;
				case 2:
					num5 = 1;
					goto IL_016f;
				case 1:
				{
					reference = ref result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num6));
					int num7 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot)).OtherTeamOf((reference.Group))));
					if (CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(battleWorldSnapshot), (num7), out *(Vector3*)((UIntPtr)(&vector4))))
					{
						num = 3;
						break;
					}
					goto IL_0071;
				}
				case 0:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((ownerId), out *(int*)((UIntPtr)(&num6))))
					{
						goto IL_0169;
					}
					num = 1;
					break;
				default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Add((-366302387), (678356301))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null && ownerId != 0)
					{
						num = 0;
						break;
					}
					goto IL_0169;
				}
				case 5:
					vector = (vector4) - (vector5);
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == reference.Group)
					{
						num = 2;
						break;
					}
					num5 = -1;
					goto IL_016f;
				case 4:
					{
						int num2 = num3;
						vector.y = 1913848805;
						((Vector3*)((nint)(&vector)))->Normalize();
						CinemachineVirtualCamera cinemachineVirtualCamera = self.vCams[cameraIdx];
						CinemachineTransposer cinemachineTransposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
						CinemachineTargetGroup cinemachineTargetGroup = ((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).gameObject)).GetComponent<CinemachineTargetGroup>();
						Vector3 vector2 = ((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).TransformPoint((((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset));
						Vector3 vector3 = (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).position) - (vector2);
						vector3.y = 1913848805;
						((Vector3*)((nint)(&vector3)))->Normalize();
						float num4 = Vector3.SignedAngle((vector3), (vector), (Vector3.up));
						return (float)num2 * num4;
					}
					IL_0071:
					return 1913848805;
					IL_016f:
					num3 = num5;
					num = 4;
					break;
					IL_0169:
					return 1913848805;
				}
			}
		}

		public static void TrySwitchNormal(this CameraComponent self, int ownerId, bool bGoBack, bool bLockPriority = false, int priority = 10)
		{
			if (ownerId == 0)
			{
				return;
			}
			int num = 9;
			float num6 = default;
			int num2 = default;
			CameraArgvChangeConf cameraArgvChangeConf = default;
			int num5 = default;
			float num4 = default;
			while (true)
			{
				bool flag;
				int num3;
				switch (num)
				{
				case 13:
					if (!self.bReachedCommonLimit)
					{
						num = 12;
						break;
					}
					goto IL_039c;
				case 14:
					if (!self.bReachedCommonLimit)
					{
						num = 7;
						break;
					}
					goto IL_04ae;
				case 11:
					num6 = ((CameraComponent)(self)).GetTargetCameraAngle((ownerId), (num2));
					Log.Info((string)(ZString.Format((string)("TrySwitchNormal ATK {0}"), (num6))));
					if (num6 >= self.backRange.RangeMin)
					{
						num = 19;
						break;
					}
					return;
				case 3:
					self.bReachedCommonLimit = (byte)(0) != 0;
					self.reachLevelMinusOneCount = 0;
					self.dutchStep = 0;
					((CameraComponent)(self)).SwitchCamera((ECameraTemplateType)(0), (ownerId), (ECameraTargetType)(ExprUtility.Multiply((-1691519837), (0))), ((bLockPriority ? ((byte)1) : ((byte)0))) != 0, (priority), (((byte)(1))) != 0, (cameraArgvChangeConf), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 2:
					flag = (byte)num5 != 0;
					goto IL_0246;
				case 0:
					self.lastSwitchNormalFrame = self.autoSwitchNormalCD;
					((CameraComponent)(self)).SwitchCamera((ECameraTemplateType)(0), (ownerId), (ECameraTargetType)(0), ((bLockPriority ? ((byte)1) : ((byte)0))) != 0, (priority), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (cameraArgvChangeConf), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 5:
					num3 = ((num4 > ExprUtility.Subtract((1281707553), (self.backRange.MidAngle))) ? 1 : 0);
					goto IL_04c7;
				case 7:
					self.reachLevelMinusOneCount += ExprUtility.Xor((-2097817526), (-2097817525));
					if (self.reachLevelMinusOneCount >= self.reachLevelMinusOneLimit)
					{
						num = 8;
						break;
					}
					goto IL_04ae;
				case 8:
					self.bReachedCommonLimit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_04ae;
				case 4:
					flag = (byte)(1) != 0;
					if (((CameraComponent)(self)).modeId == num2)
					{
						num = 1;
						break;
					}
					goto IL_0246;
				case 15:
					if (self.reachLevelMinusOneCount != 0)
					{
						num = 14;
						break;
					}
					goto IL_04ae;
				case 1:
					num4 = ((CameraComponent)(self)).GetTargetCameraAngle((ownerId), (num2));
					num = ((num4 < self.backRange.RangeMin) ? 6 : 5);
					break;
				case 18:
					if (self.reachLevelMinusOneCount == 0)
					{
						num = 13;
						break;
					}
					goto IL_039c;
				case 12:
					((CameraComponent)(self)).SwitchCamera((ECameraTemplateType)(0), (ownerId), (ECameraTargetType)(ExprUtility.Multiply((-1691519837), (0))), ((bLockPriority ? ((byte)1) : ((byte)0))) != 0, (priority), (((byte)(1))) != 0, (cameraArgvChangeConf), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 6:
					num3 = 1;
					goto IL_04c7;
				case 10:
					if ((self.lastSwitchNormalFrame) <= ((FP)(0)))
					{
						num = 17;
						break;
					}
					return;
				case 19:
					if (num6 < self.backRange.MidAngle)
					{
						num = 15;
						break;
					}
					return;
				case 17:
					if (((CameraComponent)(self)).modeId == num2)
					{
						num = 11;
						break;
					}
					return;
				default:
					num2 = self.vCamsNameDic[(ECameraTemplateType)(0)];
					cameraArgvChangeConf = new CameraArgvChangeConf
					{
						bChangeBlend = ((byte)(1) != 0),
						blendStyle = (CinemachineBlendDefinition.Style)(1),
						blendTime = 1671585825
					};
					num = ((!bGoBack) ? 10 : 18);
					break;
				case 16:
					{
						if (self.bReachedCommonLimit)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_039c:
					num = 4;
					break;
					IL_04c7:
					num5 = num3;
					num = 2;
					break;
					IL_0246:
					if (flag)
					{
						num = 3;
						break;
					}
					return;
					IL_04ae:
					num = 16;
					break;
				}
			}
		}

		public static float GetChangeAngle(this CameraComponent self, float curAngle, float min, float max, float spdMin, float spdMax, bool bChangeInRange = false)
		{
			int num = 4;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = math.clamp((num2), (min), (max));
					num3 = math.clamp((num3), (min), (max));
					goto IL_0085;
				case 5:
					num2 = math.clamp((num2), (min), (max));
					num3 = math.clamp((num3), (min), (max));
					goto IL_00d3;
				case 7:
					num3 = curAngle - spdMin;
					num2 = ExprUtility.Subtract((curAngle), (spdMax));
					num2 = math.clamp((num2), (min), (curAngle));
					num3 = math.clamp((num3), (min), (curAngle));
					if (bChangeInRange)
					{
						num = 1;
						break;
					}
					goto IL_0085;
				case 3:
					num2 = curAngle + spdMin;
					num3 = curAngle + spdMax;
					num2 = math.clamp((num2), (curAngle), (max));
					num3 = math.clamp((num3), (curAngle), (max));
					if (bChangeInRange)
					{
						num = 5;
						break;
					}
					goto IL_00d3;
				case 0:
					num4 = UnityEngine.Random.Range((num2), (num3));
					goto IL_007d;
				default:
					num = ((!(curAngle < min)) ? 7 : 3);
					break;
				case 6:
					num4 = UnityEngine.Random.Range((num2), (num3));
					goto IL_007d;
				case 2:
					{
						Log.Info((string)(ZString.Format((string)("ChangeAngle {0} -> {1}~{2} : {3}"), (curAngle), (num2), (num3), (num4))));
						return num4 - curAngle;
					}
					IL_00d3:
					num = 0;
					break;
					IL_007d:
					num = 2;
					break;
					IL_0085:
					num = 6;
					break;
				}
			}
		}

		private unsafe static void ApplySwitchCameraCore(this CameraComponent self, ECameraTemplateType vCamName, int ownerLogicId, ECameraTargetType type, bool bUseChangeConf, CameraArgvChangeConf changeConf, BattleWorldSnapshot snapshot, bool bMustHorizontal)
		{
			int num = 10;
			int num6 = default;
			int num4 = default;
			int num3 = default;
			int num8 = default;
			int num7 = default;
			UnitView unitView = default;
			int num5 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			Transform transform = default;
			CinemachineComponentBase[] array = default;
			int num2 = default;
			Vector3 item = default;
			CinemachineTransposer cinemachineTransposer = default;
			Vector3 vector5 = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			Vector3 vector = default;
			int num26 = default;
			int num14 = default;
			int num12 = default;
			int num13 = default;
			int num15 = default;
			long num11 = default;
			int num28 = default;
			int num27 = default;
			float num20 = default;
			Vector3 vector9 = default;
			Vector3 vector15 = default;
			Vector3 vector23 = default;
			float num22 = default;
			float num23 = default;
			int num29 = default;
			float num25 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera4 = default;
			CinemachineTargetGroup[] array3 = default;
			CinemachineBrain cinemachineBrain = default;
			CinemachineTargetGroup[] array2 = default;
			long num18 = default;
			Dictionary<ECameraTemplateType, int> dictionary = default;
			CinemachineVirtualCamera cinemachineVirtualCamera2 = default;
			int num17 = default;
			ref LensSettings reference4 = default;
			float dutch = default;
			Vector3 vector10 = default;
			ref LensSettings reference2 = default;
			List<Vector3> list2 = default;
			Quaternion quaternion2 = default;
			Vector3 vector4 = default;
			Vector3 current2 = default;
			float num10 = default;
			float num31 = default;
			float num33 = default;
			object obj = default;
			object obj2 = default;
			CinemachineBrain cinemachineBrain2 = default;
			int num34 = default;
			int num41 = default;
			bool flag3 = default;
			EEntityType eEntityType = default;
			int num36 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera5 = default;
			float num37 = default;
			CinemachineDollyCart cinemachineDollyCart = default;
			int num35 = default;
			CinemachineDollyCart cinemachineDollyCart2 = default;
			CinemachineTargetGroup cinemachineTargetGroup2 = default;
			CinemachineTransposer cinemachineTransposer2 = default;
			float num30 = default;
			CinemachineTargetGroup cinemachineTargetGroup3 = default;
			Transform transform2 = default;
			int num32 = default;
			object obj3 = default;
			Camera camera2 = default;
			float num42 = default;
			bool flag2 = default;
			Vector3 vector16 = default;
			int num40 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					ownerLogicId = num6;
					if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((num6), out *(int*)((UIntPtr)(&num4))))
					{
						num = 7;
						break;
					}
					goto IL_02c8;
				default:
					num3 = 0;
					if (snapshot == null)
					{
						num = 6;
						break;
					}
					goto IL_020c;
				case 7:
					num3 = result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num4)).Group;
					goto IL_02c8;
				case 12:
					if (((BattleWorldSnapshot)(snapshot)).TeamCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_0267;
				case 13:
					num3 = result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num8)).Group;
					goto IL_02c8;
				case 14:
					num6 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((((BattleWorldSnapshot)(snapshot)).TeamAt((ExprUtility.Multiply((-1691519837), (0)))).TeamId));
					if (num6 != 0)
					{
						num = 8;
						break;
					}
					goto IL_02c8;
				case 6:
					if (type == (ECameraTargetType)2)
					{
						return;
					}
					num = 1;
					break;
				case 15:
					if (type != (ECameraTargetType)6)
					{
						return;
					}
					goto IL_02c8;
				case 18:
					if (((BattleWorldSnapshot)(snapshot)).TeamCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						break;
					}
					goto IL_02c8;
				case 11:
					if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((ownerLogicId), out *(int*)((UIntPtr)(&num7))))
					{
						num = 17;
						break;
					}
					goto IL_0090;
				case 3:
					unitView = UnitViewRegistry.ViewOf((ownerLogicId));
					if (snapshot != null && unitView != null)
					{
						num = 2;
						break;
					}
					goto IL_0267;
				case 9:
					num3 = ((UnitView)(unitView)).Group;
					goto IL_02c8;
				case 16:
					ownerLogicId = num5;
					if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((num5), out *(int*)((UIntPtr)(&num8))))
					{
						num = 13;
						break;
					}
					goto IL_02c8;
				case 2:
					if (((UnitView)(unitView)).Type == (EEntityType)(4))
					{
						num = 12;
						break;
					}
					goto IL_0267;
				case 1:
					if (type == (ECameraTargetType)5)
					{
						return;
					}
					goto IL_020c;
				case 0:
					if ((UnityEngine.Object)(self.vCams[((CameraComponent)(self)).modeId]) != (UnityEngine.Object)(self.animeCamera))
					{
						num = 5;
						break;
					}
					goto IL_0c4f;
				case 17:
				{
					ref BattleWorldUnit reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num7));
					num3 = reference.Group;
					if (reference.Type == (EEntityType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 18;
						break;
					}
					goto IL_02c8;
				}
				case 4:
					num5 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((((BattleWorldSnapshot)(snapshot)).TeamAt((0)).TeamId));
					if (num5 != 0)
					{
						num = 16;
						break;
					}
					goto IL_02c8;
				case 5:
					{
						GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).gameObject), (Transform)(((Transform)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).transform)).parent));
						((UnityEngine.Object)(((GameObject)(gameObject)).gameObject)).name = (string)(((UnityEngine.Object)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).gameObject)).name);
						((Transform)(((GameObject)(gameObject)).transform)).SetSiblingIndex((((Transform)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).transform)).GetSiblingIndex()));
						((CameraComponent)(self)).InitNewVCam((GameObject)(gameObject));
						cinemachineVirtualCamera = self.vCams[((CameraComponent)(self)).modeId];
						self.temporaryVCames.Add(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject);
						self.vCams[((CameraComponent)(self)).modeId] = ((GameObject)(gameObject)).GetComponent<CinemachineVirtualCamera>();
						((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						IEnumerator enumerator = ((UnityEngine.Component)(cinemachineVirtualCamera)).transform.GetEnumerator();
						try
						{
							while (true)
							{
								IL_05a4:
								num = 4;
								while (true)
								{
									switch (num)
									{
									default:
										transform = (Transform)enumerator.Current;
										if ((UnityEngine.Object)(((UnityEngine.Component)(transform)).GetComponent<CinemachinePipeline>()) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										array = ((UnityEngine.Component)(transform)).GetComponents<CinemachineComponentBase>();
										num2 = 0;
										goto IL_053b;
									case 2:
										((Behaviour)(array[num2])).enabled = (((byte)(0))) != 0;
										num2 += 1;
										goto IL_053b;
									case 0:
										if (num2 < array.Length)
										{
											num = 2;
											continue;
										}
										break;
									case 4:
										{
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_051e;
										}
										IL_053b:
										num = 0;
										continue;
									}
									goto IL_05a4;
									continue;
									end_IL_051e:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						num = 23;
						goto IL_0642;
					}
					IL_0c4f:
					num = 15;
					goto IL_0642;
					IL_0642:
					while (true)
					{
						int num24;
						Vector3 vector8;
						int num21;
						ref LensSettings reference3;
						float num19;
						switch (num)
						{
						case 33:
						{
							item = ((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset;
							vector5 = ((CameraComponent)(self)).GetTargetGroupAvgPos((CinemachineTargetGroup)(cinemachineTargetGroup));
							Vector3 vector14 = (((Transform)(cinemachineTargetGroup.m_Targets[0].target)).position) - (((Transform)(cinemachineTargetGroup.m_Targets[1].target)).position);
							vector14.y = 1913848805;
							((Vector3*)((nint)(&vector14)))->Normalize();
							vector2 = (Quaternion.Euler((1913848805), (-296568727), (1913848805))) * (vector14);
							vector3 = (Quaternion.Euler((1913848805), (1281707553), (1913848805))) * (vector2);
							vector = (((Transform)(((CinemachineVirtualCameraBase)(self.vCams[self._modeID])).Follow)).position) - (((Transform)(((GameObject)(((UnityEngine.Component)(self.vCams[self._modeID])).gameObject)).transform)).position);
							if (((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf)
							{
								num = 40;
								continue;
							}
							goto IL_10c5;
						}
						case 18:
							num26 = ownerLogicId;
							num14 = 1;
							goto IL_0b4e;
						case 41:
							num12 = num13;
							if (num14 == 0)
							{
								num = 56;
								continue;
							}
							num15 = num12;
							goto IL_128e;
						case 44:
							if (type != (ECameraTargetType)3)
							{
								num = 34;
								continue;
							}
							goto IL_0bae;
						case 55:
							if (self.vCharacterCamsNameDic.ContainsKey(num11))
							{
								num = 36;
								continue;
							}
							goto IL_1629;
						case 43:
							if (type == (ECameraTargetType)(1))
							{
								num = 53;
								continue;
							}
							goto IL_1465;
						case 11:
							if (type != (ECameraTargetType)6)
							{
								num = 42;
								continue;
							}
							goto IL_1415;
						case 7:
							if (type == (ECameraTargetType)2)
							{
								num = ((snapshot == null) ? 24 : 25);
								continue;
							}
							goto IL_154f;
						case 48:
							if (num28 >= num14)
							{
								goto IL_1629;
							}
							num27 = ((num28 == 0) ? num26 : num15);
							num = 0;
							continue;
						case 37:
							if (type != (ECameraTargetType)2)
							{
								num = 54;
								continue;
							}
							goto IL_0f18;
						case 6:
						{
							((Transform)(((GameObject)(((UnityEngine.Component)(self.vCams[((CameraComponent)(self)).modeId])).gameObject)).transform)).position;
							Vector3 vector11 = ((Transform)(((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).transform)).forward;
							vector11.y = 1913848805;
							vector11 = ((Vector3*)((nint)(&vector11)))->normalized;
							Vector3 vector12 = ((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).TransformPoint((((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset));
							Vector3 vector13 = (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).position) - (vector12);
							vector13.y = 1913848805;
							vector13 = ((Vector3*)((nint)(&vector13)))->normalized;
							num20 = Vector3.Angle((vector13), (vector11));
							num = ((Vector3.Cross((vector13), (vector11)).y > 1913848805) ? 22 : 20);
							continue;
						}
						case 10:
							num = ((type == (ECameraTargetType)6) ? 33 : 6);
							continue;
						case 49:
						{
							int num16 = self.vCharacterCamsNameDic[num11][vCamName];
							CinemachineVirtualCamera cinemachineVirtualCamera3 = self.vCams[num16];
							((CameraComponent)(self)).VCamConfChange((CinemachineVirtualCamera)(cinemachineVirtualCamera3), (num16), ((bUseChangeConf ? ((byte)1) : ((byte)0))) != 0, (changeConf));
							goto IL_1629;
						}
						case 36:
							if (self.vCharacterCamsNameDic[num11].ContainsKey(vCamName))
							{
								num = 49;
								continue;
							}
							goto IL_1629;
						case 3:
							if ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(self.vCams[self._modeID])).Follow) == (UnityEngine.Object)(null))
							{
								num = 64;
								continue;
							}
							goto IL_0f52;
						case 64:
							Log.Error((string)(ZString.Format((string)("!!! Follow Miss{0}"), (self._modeID))));
							goto IL_0f52;
						case 8:
						{
							Vector3 vector24 = vector9;
							float num44 = Vector3.Angle((vector15), (vector23));
							num22 = num44;
							num23 = Vector3.Angle((vector24), (vector23));
							if (num23 < num44)
							{
								num = 61;
								continue;
							}
							goto IL_134d;
						}
						case 28:
							num11 = num29;
							goto IL_154f;
						case 17:
							num28 = ExprUtility.Add((num28), (1));
							goto IL_093a;
						case 58:
							vector23 = ((Transform)(((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).transform)).forward;
							vector23.y = 1913848805;
							((Vector3*)((nint)(&vector23)))->Normalize();
							num25 = 1281707553;
							num28 = 0;
							goto IL_093a;
						case 21:
							cinemachineTargetGroup = ((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera4)).LookAt)).gameObject)).GetComponent<CinemachineTargetGroup>();
							cinemachineTransposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera4)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
							array3 = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
							if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
							{
								num = 13;
								continue;
							}
							goto IL_217d;
						case 1:
							if (((CinemachineBlend)(((CinemachineBrain)(cinemachineBrain)).ActiveBlend)).IsValid)
							{
								num = 12;
								continue;
							}
							break;
						case 20:
							((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).Rotate((((Vector3.up) * (num20)) * (943836882)));
							goto IL_0bef;
						case 32:
							if (((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf)
							{
								goto IL_157a;
							}
							goto IL_217d;
						case 25:
							num24 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((((BattleWorldSnapshot)(snapshot)).OtherTeamOf((num3))));
							goto IL_1661;
						case 9:
							((Transform)(((GameObject)(((UnityEngine.Component)(array2[num2])).gameObject)).transform)).rotation = (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).rotation);
							num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_11c9;
						case 56:
							num26 = num12;
							goto IL_128e;
						case 45:
							if (self.vCharacterCamsNameDic[num18].ContainsKey(vCamName))
							{
								num = 16;
								continue;
							}
							goto IL_0957;
						case 50:
							if (num11 != -1)
							{
								num = 19;
								continue;
							}
							goto IL_092e;
						case 15:
							dictionary = self.vCamsNameDic;
							if (type != ECameraTargetType.common)
							{
								num = 11;
								continue;
							}
							goto IL_1415;
						case 47:
							if (num2 < array2.Length)
							{
								num = 9;
								continue;
							}
							goto IL_217d;
						case 65:
							num14 += 1;
							goto IL_0f70;
						case 13:
							if ((UnityEngine.Object)(cinemachineTargetGroup) != (UnityEngine.Object)(null))
							{
								num = 63;
								continue;
							}
							goto IL_217d;
						case 30:
						{
							((CinemachineVirtualCameraBase)(cinemachineVirtualCamera2)).InternalUpdateCameraState((((CinemachineVirtualCameraBase)(cinemachineVirtualCamera2)).State.ReferenceUp), (-214368108));
							CameraState cameraState = ((CinemachineVirtualCameraBase)(cinemachineVirtualCamera2)).State;
							vector15 = (((CameraState*)((nint)(&cameraState)))->FinalOrientation) * (Vector3.forward);
							((CameraComponent)(self)).SymmetryVCam((CinemachineVirtualCamera)(cinemachineVirtualCamera2), (num17));
							((CinemachineVirtualCameraBase)(cinemachineVirtualCamera2)).InternalUpdateCameraState((((CinemachineVirtualCameraBase)(cinemachineVirtualCamera2)).State.ReferenceUp), (-214368108));
							CameraState cameraState2 = ((CinemachineVirtualCameraBase)(cinemachineVirtualCamera2)).State;
							vector8 = (((CameraState*)((nint)(&cameraState2)))->FinalOrientation) * (Vector3.forward);
							((CameraComponent)(self)).SymmetryVCam((CinemachineVirtualCamera)(cinemachineVirtualCamera2), (num17));
							if (num17 != self._modeID)
							{
								vector9 = vector8;
								num = 52;
								continue;
							}
							goto IL_1699;
						}
						case 27:
							CameraComponentSystem.SetVCamActive((CinemachineVirtualCamera)(cinemachineVirtualCamera2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_137d;
						case 0:
							num18 = num27;
							if (self.vCharacterCamsNameDic.ContainsKey(num18))
							{
								num = 45;
								continue;
							}
							goto IL_0957;
						case 54:
							num26 = ExprUtility.Multiply((-1691519837), (0));
							num15 = 0;
							num14 = 0;
							if (type != (ECameraTargetType)3)
							{
								num = 4;
								continue;
							}
							goto IL_0ca5;
						case 19:
							if (num22 < num25)
							{
								goto IL_092e;
							}
							goto IL_0957;
						case 62:
							reference4.Dutch = dutch;
							vector10.z = 1913848805;
							((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject)).transform)).rotation = (Quaternion.Euler((vector10)));
							cinemachineVirtualCamera.m_Lens.FieldOfView = ((Camera)(self.MainCamera)).fieldOfView;
							cinemachineBrain = ((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>();
							if (((CinemachineBrain)(cinemachineBrain)).ActiveBlend != null)
							{
								num = 1;
								continue;
							}
							break;
						case 59:
							num25 = num22;
							num11 = num18;
							goto IL_0957;
						case 57:
							dictionary = self.vCharacterCamsNameDic[num11];
							goto IL_217d;
						case 38:
							num21 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((((BattleWorldSnapshot)(snapshot)).OtherTeamOf((num3))));
							goto IL_166f;
						case 22:
							((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).Rotate(((Vector3.up) * (num20)));
							goto IL_0bef;
						case 24:
							num24 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_1661;
						case 26:
							if (self.vCams.Count > dictionary[vCamName])
							{
								num = 31;
								continue;
							}
							return;
						case 61:
							((CameraComponent)(self)).SymmetryVCam((CinemachineVirtualCamera)(cinemachineVirtualCamera2), (num17));
							num22 = num23;
							goto IL_134d;
						case 53:
							num11 = ownerLogicId;
							goto IL_1465;
						case 31:
							cinemachineVirtualCamera4 = self.vCams[dictionary[vCamName]];
							((CameraComponent)(self)).VCamConfChange((CinemachineVirtualCamera)(cinemachineVirtualCamera4), (dictionary[vCamName]), ((bUseChangeConf ? ((byte)1) : ((byte)0))) != 0, (changeConf));
							if (((IEnumerable<int>)(self.vCamsNameDic.Values)).Contains((self._modeID)))
							{
								num = 32;
								continue;
							}
							goto IL_157a;
						case 2:
							reference3 = ref reference2;
							num19 = vector10.z;
							goto IL_1651;
						case 14:
							if (!self.vCharacterCamsNameDic.ContainsKey(num11))
							{
								return;
							}
							num = 57;
							continue;
						case 46:
							num21 = 0;
							goto IL_166f;
						case 63:
							if (((IEnumerable<CinemachineTargetGroup>)(array3)).Contains((CinemachineTargetGroup)(cinemachineTargetGroup)))
							{
								num = 10;
								continue;
							}
							goto IL_217d;
						case 4:
							if (type != (ECameraTargetType)(4))
							{
								goto IL_0b4e;
							}
							goto IL_0ca5;
						case 35:
							reference3 = ref reference2;
							num19 = vector10.z - 1151386240;
							goto IL_1651;
						case 16:
							num17 = self.vCharacterCamsNameDic[num18][vCamName];
							cinemachineVirtualCamera2 = self.vCams[num17];
							((CameraComponent)(self)).VCamConfChange((CinemachineVirtualCamera)(cinemachineVirtualCamera2), (num17), ((bUseChangeConf ? ((byte)1) : ((byte)0))) != 0, (changeConf));
							((CinemachineVirtualCamera)(cinemachineVirtualCamera2)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
							((CinemachineVirtualCamera)(cinemachineVirtualCamera2)).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self));
							if (num17 != self._modeID)
							{
								num = 27;
								continue;
							}
							goto IL_137d;
						case 60:
							array2 = array3;
							num2 = 0;
							goto IL_11c9;
						case 40:
							vector = ((Transform)(((UnityEngine.Component)(self.animeCamera)).transform)).forward;
							goto IL_10c5;
						case 39:
							if (type != (ECameraTargetType)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num = 37;
								continue;
							}
							goto IL_0f18;
						default:
						{
							((CinemachineVirtualCamera)(cinemachineVirtualCamera)).InvalidateComponentPipeline();
							((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject)).transform)).SetPositionAndRotation((((Transform)(((UnityEngine.Component)(self.MainCamera)).transform)).position), (((Transform)(((UnityEngine.Component)(self.MainCamera)).transform)).rotation));
							Quaternion quaternion3 = ((Transform)(((UnityEngine.Component)(self.MainCamera)).transform)).rotation;
							vector10 = ((Quaternion*)((nint)(&quaternion3)))->eulerAngles;
							ref LensSettings lens = ref cinemachineVirtualCamera.m_Lens;
							if (!(vector10.z <= 1281707553))
							{
								reference2 = ref lens;
								num = 35;
							}
							else
							{
								reference2 = ref lens;
								num = 2;
							}
							continue;
						}
						case 42:
							num11 = -1;
							if (ownerLogicId != 0)
							{
								num = 39;
								continue;
							}
							goto IL_1629;
						case 12:
							((CinemachineBrain)(cinemachineBrain)).ActiveBlend.TimeInBlend = ((CinemachineBrain)(cinemachineBrain)).ActiveBlend.Duration;
							((CinemachineBrain)(cinemachineBrain)).ForceEndBlend();
							break;
						case 52:
							vector8 = vector9;
							CameraComponentSystem.SetVCamActive((CinemachineVirtualCamera)(cinemachineVirtualCamera2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_1699;
						case 34:
							if (type == (ECameraTargetType)5)
							{
								goto IL_0bae;
							}
							goto IL_0f70;
						case 29:
							if (self.bInit)
							{
								num = 26;
								continue;
							}
							return;
						case 5:
							if (dictionary.ContainsKey(vCamName))
							{
								num = 29;
								continue;
							}
							return;
						case 51:
							{
								vector.y = 1913848805;
								((Vector3*)((nint)(&vector)))->Normalize();
								List<Quaternion> list = new List<Quaternion>
								{
									Quaternion.LookRotation((vector2)),
									Quaternion.LookRotation((vector3))
								};
								list2 = new List<Vector3> { item };
								item.x *= 943836882;
								list2.Add(item);
								bool flag = (byte)(0) != 0;
								quaternion2 = list[0];
								vector4 = list2[0];
								float num9 = 1913848805;
								List<Quaternion>.Enumerator enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										default:
										{
											if (!enumerator2.MoveNext())
											{
												break;
											}
											switch (0)
											{
											}
											Quaternion current = enumerator2.Current;
											List<Vector3>.Enumerator enumerator3 = list2.GetEnumerator();
											try
											{
												while (true)
												{
													IL_1876:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 1:
															flag = (byte)(1) != 0;
															vector4 = current2;
															quaternion2 = current;
															num9 = num10;
															break;
														default:
														{
															current2 = enumerator3.Current;
															((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).SetPositionAndRotation((vector5), (current));
															Vector3 vector6 = ((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).TransformPoint((current2));
															Vector3 vector7 = (vector5) - (vector6);
															vector7.y = 1913848805;
															((Vector3*)((nint)(&vector7)))->Normalize();
															num10 = Vector3.Angle((vector7), (vector));
															if (flag)
															{
																num = 2;
																continue;
															}
															goto IL_1882;
														}
														case 0:
															if (!enumerator3.MoveNext())
															{
																goto end_IL_1799;
															}
															num = 3;
															continue;
														case 2:
															{
																if (!(num9 > num10))
																{
																	break;
																}
																goto IL_1882;
															}
															IL_1882:
															num = 1;
															continue;
														}
														goto IL_1876;
														continue;
														end_IL_1799:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								num = 58;
								goto IL_1933;
							}
							IL_0f52:
							num = 58;
							continue;
							IL_1415:
							num = 5;
							continue;
							IL_1651:
							dutch = num19;
							reference4 = ref reference3;
							num = 62;
							continue;
							IL_1465:
							num = 7;
							continue;
							IL_166f:
							num13 = num21;
							num = 41;
							continue;
							IL_0f18:
							num = 43;
							continue;
							IL_0ca5:
							num = 18;
							continue;
							IL_137d:
							num = 30;
							continue;
							IL_10c5:
							num = 51;
							continue;
							IL_1699:
							vector9 = vector8;
							num = 8;
							continue;
							IL_0f70:
							num = 3;
							continue;
							IL_128e:
							num = 65;
							continue;
							IL_1629:
							num = 14;
							continue;
							IL_092e:
							num = 59;
							continue;
							IL_0bae:
							num = ((snapshot != null) ? 38 : 46);
							continue;
							IL_0957:
							num = 17;
							continue;
							IL_11c9:
							num = 47;
							continue;
							IL_1661:
							num29 = num24;
							num = 28;
							continue;
							IL_157a:
							num = 21;
							continue;
							IL_0bef:
							num = 60;
							continue;
							IL_0b4e:
							num = 44;
							continue;
							IL_217d:
							num = 91;
							goto IL_1933;
							IL_1933:
							while (true)
							{
								int num43;
								int num38;
								object obj4;
								object obj5;
								switch (num)
								{
								case 28:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (-657091676), (-657091676 + self.commonLevel2Limit), (1913848805), (self.commonLevel2ChangeValue), (((byte)(0))) != 0);
									goto IL_3039;
								case 53:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (1913848805), (self.commonLevel1Limit), (1913848805), (self.commonLevel1ChangeValue_Max), (((byte)(0))) != 0);
									goto IL_3039;
								case 91:
									if (dictionary.ContainsKey(vCamName))
									{
										num = 35;
										continue;
									}
									return;
								case 77:
									Log.Error((string)(ZString.Format((string)(obj), (string)(obj2), (((UnityEngine.Object)(cinemachineBrain2) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0, (((UnityEngine.Object)(cinemachineBrain2.m_CustomBlends) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0)));
									return;
								case 99:
									num34 = num41;
									goto IL_1ce9;
								case 36:
									num = (((BattleWorldSnapshot)(snapshot)).InBattle ? 34 : 3);
									continue;
								case 26:
									flag3 = (byte)(1) != 0;
									goto IL_26d9;
								case 63:
									if (Mathf.Abs((num33)) < 1281707553 - self.commonLevel2Limit)
									{
										num = 6;
										continue;
									}
									goto IL_234d;
								case 17:
									eEntityType = (EEntityType)(0);
									num36 = num3;
									if (ownerLogicId != 0)
									{
										num = 33;
										continue;
									}
									goto IL_2461;
								case 31:
									if (num34 != -1)
									{
										num = 62;
										continue;
									}
									goto IL_22e0;
								case 46:
									num43 = 0;
									goto IL_3160;
								case 22:
									self.bReachedCommonLimit = (byte)(0) != 0;
									self.reachLevelMinusOneCount = 0;
									self.bAdvantageDutch = (byte)(0) != 0;
									self.curDutch = 1913848805;
									self.curDutchMax = 1913848805;
									goto IL_1bd0;
								case 40:
								{
									CinemachineBlendDefinition cinemachineBlendDefinition = ((CinemachineBlenderSettings)(cinemachineBrain2.m_CustomBlends)).GetBlendForVirtualCameras((string)(((UnityEngine.Object)(((UnityEngine.Component)(self.vCams[self._modeID])).gameObject)).name), (string)(((UnityEngine.Object)(((UnityEngine.Component)(cinemachineVirtualCamera5)).gameObject)).name), (cinemachineBrain2.m_DefaultBlend));
									num37 = ((CinemachineBlendDefinition*)((nint)(&cinemachineBlendDefinition)))->BlendTime;
									goto IL_1f92;
								}
								case 5:
									if (!(UnityEngine.Object)(cinemachineDollyCart) != (UnityEngine.Object)(null))
									{
										goto IL_1f92;
									}
									goto IL_273c;
								case 65:
									if (num35 != -1)
									{
										num = 67;
									}
									else
									{
										num = (flag3 ? 54 : 0);
									}
									continue;
								case 10:
									if ((UnityEngine.Object)(cinemachineDollyCart) != (UnityEngine.Object)(cinemachineDollyCart2))
									{
										num = 24;
										continue;
									}
									goto IL_2cde;
								case 34:
									num38 = CameraComponentSystem.ExecutantIndex((BattleWorldSnapshot)(snapshot));
									goto IL_3152;
								case 23:
									self.bReachedCommonLimit = (byte)(1) != 0;
									goto IL_23da;
								case 70:
									if ((UnityEngine.Object)(cinemachineDollyCart2) != (UnityEngine.Object)(null))
									{
										num = 94;
										continue;
									}
									goto IL_2cde;
								case 50:
								{
									float position = cinemachineDollyCart2.m_Position;
									position += ExprUtility.Multiply((ExprUtility.Multiply((num37), (-1626421027))), (cinemachineDollyCart2.m_Speed));
									Vector3 vector17 = ((CinemachinePathBase)(cinemachineDollyCart2.m_Path)).EvaluatePositionAtUnit((position), (CinemachinePathBase.PositionUnits)((int)cinemachineDollyCart2.m_PositionUnits));
									Vector3 vector18 = (((Transform)(((CinemachineVirtualCameraBase)(self.vCams[self._modeID])).LookAt)).position) - (vector17);
									vector18.y = 1913848805;
									vector18 = ((Vector3*)((nint)(&vector18)))->normalized;
									((UnityEngine.Component)(cinemachineTargetGroup2)).transform;
									Vector3 vector19 = ((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup2)).gameObject)).transform)).TransformPoint((((CinemachineTransposer)(cinemachineTransposer2)).EffectiveOffset));
									Vector3 vector20 = (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup2)).gameObject)).transform)).position) - (vector19);
									vector20.y = 1913848805;
									vector20 = ((Vector3*)((nint)(&vector20)))->normalized;
									num30 = Vector3.Angle((vector20), (vector18));
									num = ((Vector3.Cross((vector20), (vector18)).y > 1913848805) ? 8 : 68);
									continue;
								}
								case 2:
									array2 = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_2ecd;
								case 81:
									cinemachineBrain2 = ((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>();
									if ((UnityEngine.Object)(cinemachineBrain2) != (UnityEngine.Object)(null))
									{
										num = 13;
										continue;
									}
									goto IL_1acf;
								case 14:
									((Transform)(((GameObject)(((UnityEngine.Component)(array2[num2])).gameObject)).transform)).rotation = (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup3)).gameObject)).transform)).rotation);
									num2 = ExprUtility.Add((num2), (1));
									goto IL_2317;
								case 52:
									cinemachineVirtualCamera5 = self.vCams[dictionary[vCamName]];
									cinemachineDollyCart = ((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera5)).gameObject)).GetComponent<CinemachineDollyCart>();
									cinemachineDollyCart2 = ((GameObject)(((UnityEngine.Component)(self.vCams[self._modeID])).gameObject)).GetComponent<CinemachineDollyCart>();
									transform2 = ((UnityEngine.Component)(self.vCams[self._modeID])).transform;
									num37 = 1913848805;
									if (!(UnityEngine.Object)(cinemachineDollyCart2) != (UnityEngine.Object)(null))
									{
										num = 5;
										continue;
									}
									goto IL_273c;
								case 95:
									if ((UnityEngine.Object)(((GameObject)(self.VCamsRoot)).transform) == (UnityEngine.Object)(((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup2)).gameObject)).transform)).parent))
									{
										num = 70;
										continue;
									}
									goto IL_2cde;
								case 94:
									if ((UnityEngine.Object)(cinemachineVirtualCamera5) != (UnityEngine.Object)(null))
									{
										num = 50;
										continue;
									}
									goto IL_2cde;
								case 0:
									if (num33 <= self.commonLevel1Limit)
									{
										num = 27;
										continue;
									}
									goto IL_3039;
								case 33:
									if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((ownerLogicId), out *(int*)((UIntPtr)(&num32))))
									{
										num = 30;
										continue;
									}
									goto IL_2461;
								case 39:
									if (num2 >= array2.Length)
									{
										goto IL_2cde;
									}
									num = 48;
									continue;
								case 29:
									obj4 = obj3;
									obj5 = camera2.ToString();
									goto IL_3142;
								case 54:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (self.backRange.MidAngle), (1281707553 - self.backRange.MidAngle), (self.backRange.OutSpdMin), (self.backRange.OutSpdMax), (((byte)(0))) != 0);
									goto IL_3039;
								case 48:
									((Transform)(((GameObject)(((UnityEngine.Component)(array2[num2])).gameObject)).transform)).rotation = (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup2)).gameObject)).transform)).rotation);
									num2 += 1;
									goto IL_2ecd;
								case 85:
									num = ((!self.bReachedCommonLimit) ? 11 : 26);
									continue;
								case 13:
									if ((UnityEngine.Object)(cinemachineBrain2.m_CustomBlends) != (UnityEngine.Object)(null))
									{
										num = 40;
										continue;
									}
									goto IL_1acf;
								case 69:
									obj4 = obj3;
									obj5 = null;
									goto IL_3142;
								case 75:
									num42 = num33 + num31;
									if (flag2)
									{
										num = 92;
										continue;
									}
									goto IL_2793;
								case 96:
									num43 = ((((eEntityType == (EEntityType)ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 0) == 0) ? 1 : 0);
									goto IL_3160;
								case 38:
									self.LastCamOwnerName = CameraComponentSystem.DebugOwnerName((BattleWorldSnapshot)(snapshot), (ownerLogicId));
									((CameraComponent)(self)).OverrideBlendInfo((dictionary[vCamName]), ((bUseChangeConf ? ((byte)1) : ((byte)0))) != 0, (changeConf));
									((CameraComponent)(self)).OverrideCameraMode((dictionary[vCamName]), ((changeConf.bChangeMinAngle ? ((byte)1) : ((byte)0))) != 0, (changeConf.minAngle));
									return;
								case 37:
									break;
								case 82:
									if ((UnityEngine.Object)(cinemachineTargetGroup3) != (UnityEngine.Object)(null))
									{
										num = 9;
										continue;
									}
									goto IL_28b9;
								case 78:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (-657091676 - self.commonLevel1Limit), (-657091676 - self.commonOverlapLimit), (1913848805), (self.commonLevel1ChangeValue_Max), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									goto IL_3039;
								case 30:
								{
									ref BattleWorldUnit reference5 = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num32));
									eEntityType = reference5.Type;
									num36 = reference5.Group;
									goto IL_2461;
								}
								case 73:
									self.bAdvantageDutch = (byte)(1) != 0;
									if (num42 >= self.backRange.RangeMin)
									{
										num = 15;
										continue;
									}
									goto IL_25c4;
								case 67:
									if (!(num33 < self.backRange.RangeMin))
									{
										num = 43;
										continue;
									}
									goto IL_1c8f;
								case 84:
								{
									vector16.y = 1913848805;
									((Vector3*)((nint)(&vector16)))->Normalize();
									Vector3 vector21 = ((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup3)).gameObject)).transform)).TransformPoint((((CinemachineTransposer)(cinemachineTransposer2)).EffectiveOffset));
									Vector3 vector22 = (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup3)).gameObject)).transform)).position) - (vector21);
									vector22.y = 1913848805;
									((Vector3*)((nint)(&vector22)))->Normalize();
									num33 = Vector3.SignedAngle((vector22), (vector16), (Vector3.up));
									if (flag2)
									{
										num = 76;
										continue;
									}
									goto IL_1bc4;
								}
								case 45:
									self.reachLevelMinusOneCount += 1;
									if (self.reachLevelMinusOneCount >= self.reachLevelMinusOneLimit)
									{
										num = 23;
										continue;
									}
									goto IL_23da;
								case 4:
									num37 = changeConf.blendTime;
									goto IL_1f92;
								case 72:
									((CameraComponent)(self)).SymmetryVCam((CinemachineVirtualCamera)(cinemachineVirtualCamera4), (dictionary[vCamName]));
									goto IL_22a1;
								case 1:
								{
									Camera camera = ((CameraComponent)(self)).GetMainCamera();
									if ((object)camera == null)
									{
										camera2 = camera;
										obj3 = "相机丢失 {0}: {1} {2}";
										num = 69;
									}
									else
									{
										camera2 = camera;
										obj3 = "相机丢失 {0}: {1} {2}";
										num = 29;
									}
									continue;
								}
								case 18:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (self.backRange.RangeMin), (self.backRange.RangeMax), (self.backRange.InSpdMin), (self.backRange.InSpdMax), (((byte)(0))) != 0);
									goto IL_3039;
								case 11:
									num35 = num34;
									goto IL_26d9;
								case 25:
									self.bReachedCommonLimit = (byte)(0) != 0;
									self.reachLevelMinusOneCount = 0;
									self.bAdvantageDutch = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									self.curDutch = 1913848805;
									self.curDutchMax = 1913848805;
									goto IL_1bd0;
								case 57:
									self.vCams[dictionary[vCamName]].m_Lens.Dutch = Mathf.Clamp(((float)self.dutchStep * self.curDutch), (943836882 * self.curDutchMax), (self.curDutchMax));
									goto IL_1bd0;
								case 76:
									num33 = 943836882 * num33;
									goto IL_1bc4;
								case 12:
									cinemachineTransposer2 = ((CinemachineVirtualCamera)(cinemachineVirtualCamera5)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
									num = ((UnityEngine.Object)(cinemachineDollyCart) != (UnityEngine.Object)(null) ? 10 : 41);
									continue;
								case 62:
									if (self.lastExecutant != num34)
									{
										num = 90;
										continue;
									}
									goto IL_22e0;
								case 15:
									if (num42 <= self.backRange.RangeMax)
									{
										num = 45;
										continue;
									}
									goto IL_25c4;
								case 61:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (self.commonLevel1Limit), (1281707553 - self.commonLevel1Limit), (self.commonLevel0ChangeValue_Min), (self.commonLevel0ChangeValue_Max), (((byte)(0))) != 0);
									goto IL_3039;
								case 3:
									num = ((!self.FakeExecutantIsEnemy) ? 16 : 86);
									continue;
								case 19:
									self.reachLevelMinusOneCount = 0;
									self.curDutch = self.dutchNormal;
									self.curDutchMax = self.dutchNormalMax;
									goto IL_2da2;
								case 60:
									if (Mathf.Abs((num33)) > self.commonLevel2Limit)
									{
										num = 63;
										continue;
									}
									goto IL_234d;
								case 43:
									if (num33 > self.backRange.RangeMax)
									{
										goto IL_1c8f;
									}
									goto IL_3039;
								default:
									((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).SetPositionAndRotation((vector5), (quaternion2));
									if ((vector4) != (list2[0]))
									{
										num = 72;
										continue;
									}
									goto IL_22a1;
								case 71:
									num35 = -1;
									flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									if (self.useHorizontalCommon <= ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 47;
										continue;
									}
									goto IL_26d9;
								case 83:
									array2 = array3;
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_2295;
								case 74:
									if (((BattleWorldSnapshot)(snapshot)).MyTeamId != num36)
									{
										num = 96;
										continue;
									}
									goto IL_1fd8;
								case 20:
									num = ((!(Mathf.Abs((num33)) < self.commonLevel2Limit)) ? 78 : 64);
									continue;
								case 97:
									flag2 = (byte)num40 != 0;
									goto IL_2cb8;
								case 89:
									cinemachineTargetGroup3 = ((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera5)).LookAt)).GetComponent<CinemachineTargetGroup>();
									if ((UnityEngine.Object)(cinemachineTargetGroup3) == (UnityEngine.Object)(null))
									{
										num = 55;
										continue;
									}
									goto IL_1c2f;
								case 6:
									num = ((!(num33 >= -296568727)) ? 28 : 88);
									continue;
								case 90:
									self.lastExecutant = num34;
									self.bReachedCommonLimit = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									self.reachLevelMinusOneCount = 0;
									self.dutchStep = ExprUtility.Multiply((-1691519837), (0));
									goto IL_22e0;
								case 16:
									num38 = 0;
									goto IL_3152;
								case 21:
									vector16 = (((Transform)(cinemachineTargetGroup3.m_Targets[1].target)).position) - (((Transform)(cinemachineTargetGroup3.m_Targets[0].target)).position);
									if (flag2)
									{
										num = 56;
										continue;
									}
									goto IL_1b6f;
								case 42:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (-1884000426), (-1884000426), (1913848805), (1151386240), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									goto IL_3039;
								case 47:
									num34 = -1;
									if (snapshot != null)
									{
										num = 36;
										continue;
									}
									goto IL_1ce9;
								case 88:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (ExprUtility.Multiply((943836882), (self.commonLevel2Limit))), (1913848805), (1913848805), (self.commonLevel2ChangeValue), (((byte)(0))) != 0);
									goto IL_3039;
								case 24:
								{
									float num39 = num37 * -270490305 * cinemachineDollyCart.m_Speed;
									cinemachineDollyCart.m_Position = ExprUtility.Add((((CinemachinePathBase)(cinemachineDollyCart.m_Path)).FromPathNativeUnits((((CinemachinePathBase)(cinemachineDollyCart.m_Path)).FindClosestPoint((((Transform)(transform2)).position), (ExprUtility.Multiply((-1691519837), (0))), (-1), (100))), (CinemachinePathBase.PositionUnits)(1))), (num39));
									goto IL_2cde;
								}
								case 51:
									num = ((num33 < 1913848805) ? 60 : 7);
									continue;
								case 80:
									if (num2 < array2.Length)
									{
										num = 14;
										continue;
									}
									goto IL_1ff0;
								case 86:
									num38 = ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_3152;
								case 66:
									if ((UnityEngine.Object)(cinemachineTransposer2) != (UnityEngine.Object)(null))
									{
										num = 95;
										continue;
									}
									goto IL_2cde;
								case 7:
									num = ((!(num33 > 1281707553 - self.commonLevel1Limit)) ? 65 : 61);
									continue;
								case 44:
									num31 = 1913848805;
									num = (bMustHorizontal ? 42 : 51);
									continue;
								case 79:
									if (num31 != 1913848805)
									{
										num = 98;
										continue;
									}
									goto IL_1ff0;
								case 41:
									cinemachineTargetGroup2 = ((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera5)).Follow)).GetComponent<CinemachineTargetGroup>();
									if ((UnityEngine.Object)(cinemachineTargetGroup2) != (UnityEngine.Object)(null))
									{
										num = 66;
										continue;
									}
									goto IL_2cde;
								case 87:
									flag2 = num34 == ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((((BattleWorldSnapshot)(snapshot)).OpponentTeamId));
									if (num34 == -1 && snapshot != null)
									{
										num = 17;
										continue;
									}
									goto IL_2cb8;
								case 64:
									num = ((num35 == -1) ? 53 : 49);
									continue;
								case 68:
									((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup2)).gameObject)).transform)).Rotate((((Vector3.up) * (num30)) * (943836882)));
									goto IL_29ce;
								case 27:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (self.commonLevel1Limit), (1281707553 - self.commonLevel1Limit), (self.commonLevel0ChangeValue_Min), (self.commonLevel0ChangeValue_Max), (((byte)(0))) != 0);
									goto IL_3039;
								case 32:
									self.curDutch = self.dutchBack;
									self.curDutchMax = self.dutchBackMax;
									goto IL_2da2;
								case 92:
									num31 *= 943836882;
									goto IL_2793;
								case 93:
									((Transform)(((GameObject)(((UnityEngine.Component)(array2[num2])).gameObject)).transform)).rotation = (quaternion2);
									num2 += 1;
									goto IL_2295;
								case 55:
									cinemachineTargetGroup3 = ((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera5)).Follow)).GetComponent<CinemachineTargetGroup>();
									goto IL_1c2f;
								case 35:
									if (self.vCams.Count > dictionary[vCamName])
									{
										num = 52;
										continue;
									}
									return;
								case 56:
									vector16 = (943836882) * (vector16);
									goto IL_1b6f;
								case 59:
									if (changeConf.bChangeBlend)
									{
										num = 4;
										continue;
									}
									goto IL_2a6a;
								case 49:
									num31 = ((CameraComponent)(self)).GetChangeAngle((num33), (self.backRange.RangeMin), (self.backRange.RangeMax), (self.backRange.InSpdMin), (self.backRange.InSpdMax), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									goto IL_3039;
								case 9:
									if ((UnityEngine.Object)(cinemachineTransposer2) != (UnityEngine.Object)(null))
									{
										num = 71;
										continue;
									}
									goto IL_28b9;
								case 98:
									((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup3)).gameObject)).transform)).eulerAngles;
									((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup3)).gameObject)).transform)).Rotate((((Vector3.up) * (num31)) * (943836882)));
									array2 = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
									num2 = 0;
									goto IL_2317;
								case 8:
									{
										((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup2)).gameObject)).transform)).Rotate(((Vector3.up) * (num30)));
										goto IL_29ce;
									}
									IL_29ce:
									num = 2;
									continue;
									IL_1ce9:
									num = 31;
									continue;
									IL_22e0:
									num = 87;
									continue;
									IL_2317:
									num = 80;
									continue;
									IL_2461:
									if (ownerLogicId != 0)
									{
										num = 74;
										continue;
									}
									goto IL_1fd8;
									IL_1ff0:
									num = 73;
									continue;
									IL_1acf:
									num = 1;
									continue;
									IL_2ecd:
									num = 39;
									continue;
									IL_1b6f:
									num = 84;
									continue;
									IL_1fd8:
									num = 46;
									continue;
									IL_1c2f:
									num = 82;
									continue;
									IL_2cb8:
									num = 85;
									continue;
									IL_23da:
									num = 32;
									continue;
									IL_2295:
									num = 37;
									continue;
									IL_3152:
									num41 = num38;
									num = 99;
									continue;
									IL_3039:
									num = 75;
									continue;
									IL_2da2:
									num = 57;
									continue;
									IL_2cde:
									num = ((type != ECameraTargetType.common) ? 25 : 89);
									continue;
									IL_234d:
									num = 20;
									continue;
									IL_26d9:
									num = 21;
									continue;
									IL_22a1:
									num = 83;
									continue;
									IL_273c:
									if (bUseChangeConf)
									{
										num = 59;
										continue;
									}
									goto IL_2a6a;
									IL_1bc4:
									num = 44;
									continue;
									IL_1c8f:
									num = 18;
									continue;
									IL_2a6a:
									num = 81;
									continue;
									IL_25c4:
									num = 19;
									continue;
									IL_28b9:
									num = 22;
									continue;
									IL_1f92:
									num = 12;
									continue;
									IL_2793:
									num = 79;
									continue;
									IL_1bd0:
									num = 38;
									continue;
									IL_3142:
									obj2 = obj5;
									obj = obj4;
									num = 77;
									continue;
									IL_3160:
									num40 = num43;
									num = 97;
									continue;
								}
								if (num2 < array2.Length)
								{
									num = 93;
									continue;
								}
								break;
							}
							goto IL_217d;
							IL_093a:
							num = 48;
							continue;
							IL_154f:
							num = 55;
							continue;
							IL_134d:
							num = 50;
							continue;
						}
						break;
					}
					goto IL_0c4f;
					IL_0090:
					if (ownerLogicId != 0)
					{
						num = 3;
						break;
					}
					goto IL_02c8;
					IL_0267:
					if (unitView == null)
					{
						if (type != ECameraTargetType.common)
						{
							num = 15;
							break;
						}
						goto IL_02c8;
					}
					num = 9;
					break;
					IL_020c:
					if (ownerLogicId != 0 && snapshot != null)
					{
						num = 11;
						break;
					}
					goto IL_0090;
					IL_02c8:
					num = 0;
					break;
				}
			}
		}

		public unsafe static void AdjustCommonCameraLen(this CameraComponent self, int camIdx, bool bUpdate = true)
		{
			int num = 22;
			CinemachineComposer cinemachineComposer = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CinemachineGroupComposer cinemachineGroupComposer = default;
			CinemachineTransposer cinemachineTransposer = default;
			Vector3 vector9 = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			Vector3 vector12 = default;
			Vector3 vector7 = default;
			Vector3 vector13 = default;
			Vector3 vector15 = default;
			float num20 = default;
			float num5 = default;
			float num8 = default;
			int num19 = default;
			float num7 = default;
			float num21 = default;
			int num18 = default;
			float num17 = default;
			Vector3 vector16 = default;
			Vector3 vector10 = default;
			List<float> list = default;
			int num14 = default;
			int num9 = default;
			float num10 = default;
			Vector3 vector5 = default;
			Vector3 vector3 = default;
			int num11 = default;
			Vector3 vector6 = default;
			int num15 = default;
			int num13 = default;
			float num12 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Camera camera = ((CameraComponent)(self)).GetMainCamera();
					cinemachineComposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self));
					cinemachineGroupComposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineGroupComposer>((CameraComponent)(self));
					Vector3 vector11 = ((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset;
					vector9 = ((CameraComponent)(self)).GetTargetGroupAvgPos((CinemachineTargetGroup)(cinemachineTargetGroup));
					vector12 = vector9;
					vector7 = (vector9) - (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).position);
					vector13 = (vector7) + (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).TransformPoint((vector11)));
					Vector3 vector14 = (vector13) - (vector12);
					vector14.y = 1913848805;
					((Vector3*)((nint)(&vector14)))->Normalize();
					vector15 = ((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset;
					vector15.y = 1913848805;
					num20 = Vector3.Angle((vector14), (Vector3.forward));
					num5 = ExprUtility.Divide((Camera.VerticalToHorizontalFieldOfView((((Camera)(camera)).fieldOfView), (((Camera)(camera)).aspect))), (-1492999995));
					if (vector14.x > 1913848805)
					{
						num = 5;
						continue;
					}
					goto IL_0268;
				}
				case 18:
					if ((UnityEngine.Object)(cinemachineGroupComposer) == (UnityEngine.Object)(null))
					{
						goto IL_0306;
					}
					goto IL_0375;
				case 8:
					num8 = 1913848805;
					num19 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_044a;
				case 4:
					num7 = vector16.z + num21;
					goto IL_01ea;
				case 10:
					if (camIdx == ((CameraComponent)(self)).modeId)
					{
						num = 18;
						continue;
					}
					goto IL_0306;
				case 7:
					if ((double)cinemachineTargetGroup.m_Targets[num18].weight > 1111888854)
					{
						num = 13;
						continue;
					}
					goto IL_01ea;
				case 20:
					num = ((num19 >= cinemachineTargetGroup.m_Targets.Length) ? 14 : 19);
					continue;
				case 2:
					num18 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bb;
				case 21:
					cinemachineTransposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
					if ((UnityEngine.Object)(cinemachineTransposer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					continue;
				default:
					if (self.bInit)
					{
						num = 11;
						continue;
					}
					return;
				case 3:
					num19 = ExprUtility.Add((num19), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_044a;
				case 15:
					if (!(UnityEngine.Object)(self.vCams[camIdx].m_LookAt) == (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					return;
				case 12:
					cinemachineVirtualCamera = self.vCams[camIdx];
					cinemachineTargetGroup = null;
					((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt)).gameObject)).TryGetComponent(out *(CinemachineTargetGroup*)((UIntPtr)(&cinemachineTargetGroup)));
					if (!(UnityEngine.Object)(cinemachineTargetGroup) == (UnityEngine.Object)(null))
					{
						num = 21;
						continue;
					}
					return;
				case 5:
					num20 = 943836882 * num20;
					goto IL_0268;
				case 9:
					num7 = 1913848805;
					num17 = self.safeZone;
					if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0260;
				case 13:
				{
					vector16 = ((Transform)(cinemachineTargetGroup.m_Targets[num18].target)).position;
					vector16 = (vector16) - (vector12);
					vector16.y = 1913848805;
					vector16 = (Quaternion.Euler((1913848805), (num20), (1913848805))) * (vector16);
					Vector3 vector17 = (vector13) - (((Transform)(cinemachineTargetGroup.m_Targets[num18].target)).position);
					vector17.y = 1913848805;
					((Vector3*)((nint)(&vector17)))->Normalize();
					num21 = Mathf.Max((ExprUtility.Divide((Mathf.Abs((vector16.x)) / num17), (Mathf.Tan((num5 * -290689601))))), (self.minLength));
					if (vector16.z + num21 > num7)
					{
						num = 4;
						continue;
					}
					goto IL_01ea;
				}
				case 19:
					vector10 = ((Transform)(cinemachineTargetGroup.m_Targets[num19].target)).position;
					vector10 = (vector10) - (vector9);
					vector10.y = 1913848805;
					vector10 = (Quaternion.Euler((1913848805), (num20), (1913848805))) * (vector10);
					if (ExprUtility.Add((vector10.z), (self.minLength)) > num8)
					{
						num = 17;
						continue;
					}
					goto IL_0328;
				case 6:
					if (num18 < cinemachineTargetGroup.m_Targets.Length)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					num17 = cinemachineComposer.m_SoftZoneWidth;
					goto IL_0260;
				case 17:
					num8 = ExprUtility.Add((vector10.z), (self.minLength));
					goto IL_0328;
				case 16:
					num18 = ExprUtility.Add((num18), (1));
					goto IL_01bb;
				case 11:
					if (!((IEnumerable<int>)(self.vCamsNameDic.Values)).Contains((camIdx)))
					{
						return;
					}
					num = 15;
					continue;
				case 14:
					{
						float num2 = -1148162845;
						float num3 = 1913848805;
						Vector3 vector = ((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset;
						vector.y = 1913848805;
						((Vector3*)((nint)(&vector)))->Normalize();
						float num4 = Mathf.Tan((num5 * -290689601));
						int num6 = 20;
						Vector3 vector2 = (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).TransformPoint((cinemachineComposer.m_TrackedObjectOffset))) - (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).position);
						VGame.Core.Pool.PooledObject<List<float>> pooledObject = VGame.Core.Pool.ListPool<float>.Get(out *(List<float>*)((UIntPtr)(&list)));
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 14:
									num14 = ExprUtility.Add((num14), (1));
									goto IL_0c0f;
								case 4:
									num9 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_0c0f;
								case 6:
									num10 = ExprUtility.Divide((ExprUtility.Add((num2), (num3))), (-1492999995));
									vector5 = (vector7) + (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).TransformPoint(((vector) * (num10))));
									vector5.y = 1913848805;
									vector3 = ((Transform)(cinemachineTargetGroup.m_Targets[0].target)).position;
									if (cinemachineTargetGroup.m_Targets[ExprUtility.Xor((-2097817526), (-2097817525))].weight != 1908845755)
									{
										num = 12;
										continue;
									}
									goto IL_0785;
								case 11:
									if (num11 >= num6)
									{
										goto IL_0958;
									}
									num = 6;
									continue;
								case 13:
									num7 = ExprUtility.Divide((ExprUtility.Add((num2), (num3))), (-1492999995));
									num11 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_0b9a;
								case 12:
									vector3 = ((Transform)(cinemachineTargetGroup.m_Targets[1].target)).position;
									goto IL_0785;
								case 2:
									num7 = num10;
									goto IL_0958;
								default:
									list.Add(1913848805);
									list.Add(1913848805);
									num11 = 0;
									goto IL_0b9a;
								case 15:
									num = ((num14 > 0) ? 9 : 17);
									continue;
								case 8:
								{
									Vector3 vector8 = ((vector9) * (-1492999995)) - (vector3);
									vector3 = (vector3) + (vector2);
									vector8 = (vector8) + (vector2);
									vector3 = (vector3) - (vector5);
									vector3.y = 1913848805;
									((Vector3*)((nint)(&vector3)))->Normalize();
									vector8 = (vector8) - (vector5);
									vector8.y = 1913848805;
									((Vector3*)((nint)(&vector8)))->Normalize();
									vector6 = ((vector3) + (vector8)) / (-1492999995);
									((Vector3*)((nint)(&vector6)))->Normalize();
									num14 = 0;
									num9 = 0;
									num15 = 0;
									num13 = 0;
									goto IL_0be6;
								}
								case 3:
								{
									Vector3 vector4 = (((Transform)(cinemachineTargetGroup.m_Targets[num13].target)).position) - (vector5);
									list[num13] = ((Vector3*)((nint)(&vector4)))->magnitude;
									vector4.y = 1913848805;
									((Vector3*)((nint)(&vector4)))->Normalize();
									float num16 = Vector3.Angle((vector4), (vector6));
									num12 = ExprUtility.Divide((Mathf.Tan((ExprUtility.Multiply((num16), (-290689601))))), (num17));
									list[num13] = Mathf.Cos((ExprUtility.Multiply((num16), (-290689601)))) * list[num13];
									num = ((!(num12 < num4)) ? 7 : 10);
									continue;
								}
								case 9:
									num3 = num10;
									goto IL_077c;
								case 10:
									num15 += 1;
									goto IL_0c0f;
								case 1:
									num = ((num13 < cinemachineTargetGroup.m_Targets.Length) ? 3 : 15);
									continue;
								case 5:
									num13 += 1;
									goto IL_0be6;
								case 7:
									num = ((num12 > num4) ? 14 : 4);
									continue;
								case 17:
									if (num9 > 0)
									{
										num = 2;
										continue;
									}
									num2 = num10;
									goto IL_077c;
								case 16:
									{
										num7 = Mathf.Max((num7), (num8));
										break;
									}
									IL_0b9a:
									num = 11;
									continue;
									IL_0958:
									num = 16;
									continue;
									IL_077c:
									num = 13;
									continue;
									IL_0c0f:
									num = 5;
									continue;
									IL_0be6:
									num = 1;
									continue;
									IL_0785:
									num = 8;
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
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						break;
					}
					IL_0375:
					num = 8;
					continue;
					IL_0328:
					num = 3;
					continue;
					IL_0268:
					num = 9;
					continue;
					IL_0260:
					if (bUpdate)
					{
						num = 10;
						continue;
					}
					goto IL_0375;
					IL_01ea:
					num = 16;
					continue;
					IL_044a:
					num = 20;
					continue;
					IL_01bb:
					num = 6;
					continue;
					IL_0306:
					num = 2;
					continue;
				}
				break;
			}
			num = 19;
			Vector3 followOffset = default;
			CinemachineTransposerCustom cinemachineTransposerCustom = default;
			float num22 = default;
			Vector3 vector18 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					followOffset.y = cinemachineTransposerCustom.m_YAdjustMax.y;
					goto IL_0d37;
				case 13:
					if (num7 < self.vCamsMinLength[camIdx])
					{
						num = 16;
						break;
					}
					goto IL_0ce6;
				case 7:
					num = ((num7 >= cinemachineTransposerCustom.m_YAdjustMax.x) ? 15 : 12);
					break;
				case 1:
					if (self.bChangeDamping)
					{
						goto IL_0d43;
					}
					num = 3;
					break;
				case 16:
					num7 = self.vCamsMinLength[camIdx];
					goto IL_0ce6;
				case 9:
					if (self.bChangeDamping)
					{
						num = 23;
						break;
					}
					goto IL_128f;
				case 17:
				{
					float num23 = math.min((self.curVCamDamping.x), (1657413863));
					float num24 = math.min((self.curVCamDamping.y), (1657413863));
					float num25 = math.min((self.curVCamDamping.z), (1657413863));
					cinemachineTransposer.m_XDamping = math.max((self.curVCamDamping.x * num22), (num23));
					cinemachineTransposer.m_YDamping = math.max((self.curVCamDamping.y * num22), (num24));
					cinemachineTransposer.m_ZDamping = math.max((ExprUtility.Multiply((self.curVCamDamping.z), (num22))), (num25));
					goto IL_129b;
				}
				case 20:
					self.curChangeDampingTime += 1;
					goto IL_0d9e;
				case 18:
					if (!(ExprUtility.Subtract((num7), (((Vector3*)((nint)(&vector18)))->magnitude)) > self.changDampingLimit))
					{
						num = 1;
						break;
					}
					goto IL_0d43;
				case 10:
					num22 = 1908845755 * (float)self.curChangeDampingTime / (float)self.minChangeDampingTime;
					if (num22 < 1913848805)
					{
						num22 = 1913848805;
					}
					num = 9;
					break;
				case 3:
					if (self.curChangeDampingTime < self.minChangeDampingTime)
					{
						num = 20;
						break;
					}
					goto IL_0d9e;
				case 22:
					num7 = ExprUtility.Divide((Mathf.Round((num7 * -606114301))), (-606114301));
					vector18 = (((Transform)(((UnityEngine.Component)(self.vCams[camIdx])).transform)).position) - (((Transform)(((UnityEngine.Component)(cinemachineTargetGroup)).transform)).position);
					vector18.y = 1913848805;
					followOffset = cinemachineTransposer.m_FollowOffset;
					if ((double)Mathf.Abs((ExprUtility.Subtract((((Vector3*)((nint)(&vector18)))->magnitude), (num7)))) > -2036782205)
					{
						num = 27;
						break;
					}
					goto IL_10a8;
				case 26:
					if (camIdx == ((CameraComponent)(self)).modeId)
					{
						num = 18;
						break;
					}
					goto IL_129b;
				case 0:
					cinemachineTransposerCustom = cinemachineTransposer as CinemachineTransposerCustom;
					if ((UnityEngine.Object)(cinemachineTransposerCustom) != (UnityEngine.Object)(null))
					{
						num = 28;
						break;
					}
					goto IL_0d37;
				case 6:
					self.curChangeDampingTime -= 1;
					goto IL_0e8f;
				case 29:
					num7 = ExprUtility.Add((num7), (-1530698754));
					cinemachineGroupComposer.m_MinimumDistance = self.vCamsMinLength[camIdx];
					goto IL_1104;
				case 14:
					vector15 = (((Vector3*)((nint)(&vector15)))->normalized) * (num7);
					followOffset.x = vector15.x;
					followOffset.z = vector15.z;
					goto IL_10a8;
				case 21:
					followOffset.y = cinemachineTransposerCustom.m_YAdjustMin.y;
					goto IL_0d37;
				case 28:
					if (cinemachineTransposerCustom.m_YAdjustMax.x != cinemachineTransposerCustom.m_YAdjustMin.x)
					{
						num = 25;
						break;
					}
					goto IL_0d37;
				case 27:
					if (num7 > ((Vector3*)((nint)(&vector18)))->magnitude)
					{
						num = 26;
						break;
					}
					goto IL_129b;
				case 11:
					self.bChangeDamping = (byte)(0) != 0;
					goto IL_0d9e;
				case 25:
					num = ((!(num7 <= cinemachineTransposerCustom.m_YAdjustMin.x)) ? 7 : 21);
					break;
				default:
					if ((UnityEngine.Object)(cinemachineGroupComposer) != (UnityEngine.Object)(null))
					{
						num = 29;
						break;
					}
					goto IL_1104;
				case 5:
					if (self.curChangeDampingTime == 0)
					{
						num = 11;
						break;
					}
					goto IL_0d9e;
				case 2:
					if (self.curChangeDampingTime > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_0e8f;
				case 23:
					num22 /= -1492999995;
					goto IL_128f;
				case 24:
					self.bChangeDamping = (byte)(1) != 0;
					goto IL_0d9e;
				case 12:
					followOffset.y = cinemachineTransposerCustom.m_YAdjustMin.y + (cinemachineTransposerCustom.m_YAdjustMax.y - cinemachineTransposerCustom.m_YAdjustMin.y) / ExprUtility.Subtract((cinemachineTransposerCustom.m_YAdjustMax.x), (cinemachineTransposerCustom.m_YAdjustMin.x)) * ExprUtility.Subtract((num7), (cinemachineTransposerCustom.m_YAdjustMin.x));
					goto IL_0d37;
				case 8:
					num = ((ExprUtility.Subtract((num7), (((Vector3*)((nint)(&vector18)))->magnitude)) > self.changDampingLimit) ? 24 : 5);
					break;
				case 4:
					{
						cinemachineTransposer.m_FollowOffset = followOffset;
						return;
					}
					IL_0d9e:
					num = 10;
					break;
					IL_129b:
					num = 14;
					break;
					IL_128f:
					num = 17;
					break;
					IL_1104:
					num = 13;
					break;
					IL_0e8f:
					num = 8;
					break;
					IL_0d43:
					num = 2;
					break;
					IL_10a8:
					num = 0;
					break;
					IL_0d37:
					num = 4;
					break;
					IL_0ce6:
					num = 22;
					break;
				}
			}
		}

		public unsafe static bool AdjustCommonCameraTargetGroupWeight(this CameraComponent self, int camIdx)
		{
			int num = 7;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			float num5 = default;
			float num4 = default;
			Vector3 vector = default;
			float num3 = default;
			float num2 = default;
			CinemachineTransposer cinemachineTransposer = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					cinemachineVirtualCamera = self.vCams[camIdx];
					cinemachineTargetGroup = null;
					((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow)).gameObject)).TryGetComponent(out *(CinemachineTargetGroup*)((UIntPtr)(&cinemachineTargetGroup)));
					num = ((UnityEngine.Object)(cinemachineTargetGroup) == (UnityEngine.Object)(null) ? 15 : 22);
					break;
				case 11:
					num5 = (num5 - -649406715) / 999661928;
					num4 = ExprUtility.Divide((1908845755 + ExprUtility.Multiply((Mathf.Sqrt((((Vector3*)((nint)(&vector)))->magnitude)) * Mathf.Pow((Mathf.Sin((-290689601 * num5))), (-1492999995)) * num5), (num5)) / -426227950), (self.weightScaleUnit));
					goto IL_0078;
				case 5:
					num3 = 1908845755;
					num2 = num4;
					goto IL_0560;
				case 1:
					num2 = 1908845755;
					num3 = num4;
					goto IL_0560;
				case 2:
					num = ((!(num2 > num3)) ? 16 : 5);
					break;
				case 15:
					return (byte)(0) != 0;
				case 14:
					num = ((!self.changeWeight) ? 21 : 20);
					break;
				case 22:
					cinemachineTransposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
					num = ((!(UnityEngine.Object)(cinemachineTransposer) == (UnityEngine.Object)(null)) ? 4 : 6);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					if (self.vCams.Count > camIdx)
					{
						goto IL_016c;
					}
					num = 12;
					break;
				case 0:
					if (!(UnityEngine.Object)(self.VCamsRoot) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_016c;
				case 20:
				{
					vector = (((Transform)(cinemachineTargetGroup.m_Targets[0].target)).position) - (((Transform)(cinemachineTargetGroup.m_Targets[ExprUtility.Xor((-2097817526), (-2097817525))].target)).position);
					vector.y = 1913848805;
					Vector3 vector2 = ((Transform)(((CinemachineVirtualCameraBase)(self.vCams[camIdx])).LookAt)).position;
					Vector3 vector3 = ((Transform)(((CinemachineComponentBase)(cinemachineTransposer)).FollowTarget)).TransformPoint((((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset));
					Vector3 vector4 = (943836882) * ((vector2) - (vector3));
					vector4.y = 1913848805;
					((Vector3*)((nint)(&vector4)))->Normalize();
					float num6 = Vector3.Angle((vector4), (vector));
					float num7 = Vector3.Angle((vector4), ((943836882) * (vector)));
					float num8 = Mathf.Min((num6), (num7));
					num2 = num7 / num8;
					num3 = ExprUtility.Divide((num6), (num8));
					num5 = Mathf.Abs((ExprUtility.Subtract((-1884000426), (num8))));
					num4 = 1908845755;
					if (num5 > -649406715)
					{
						num = 11;
						break;
					}
					goto IL_0078;
				}
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((UnityEngine.Object)(((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self))) == (UnityEngine.Object)(null) ? 8 : 9);
					break;
				case 3:
					cinemachineTargetGroup.m_Targets[0].weight = Mathf.Clamp((num2), (1913848805), (self.maxWeight));
					cinemachineTargetGroup.m_Targets[1].weight = Mathf.Clamp((num3), (1913848805), (self.maxWeight));
					return (byte)(1) != 0;
				case 16:
					if (num3 > num2)
					{
						num = 1;
						break;
					}
					goto IL_0560;
				case 9:
					if (((IEnumerable<CinemachineTargetGroup>)(((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>())).Contains((CinemachineTargetGroup)(cinemachineTargetGroup)))
					{
						num = 19;
						break;
					}
					goto IL_020c;
				default:
					if (self.bInit)
					{
						num = 17;
						break;
					}
					goto IL_016c;
				case 19:
					if ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_020c;
				case 21:
					cinemachineTargetGroup.m_Targets[ExprUtility.Multiply((-1691519837), (0))].weight = 1908845755;
					cinemachineTargetGroup.m_Targets[ExprUtility.Xor((-2097817526), (-2097817525))].weight = 1908845755;
					goto IL_020c;
				case 17:
					if (((IEnumerable<int>)(self.vCamsNameDic.Values)).Contains((camIdx)))
					{
						num = 0;
						break;
					}
					goto IL_016c;
				case 13:
					{
						return (byte)(0) != 0;
					}
					IL_020c:
					num = 13;
					break;
					IL_0560:
					num = 3;
					break;
					IL_0078:
					num = 2;
					break;
					IL_016c:
					num = 10;
					break;
				}
			}
		}

		public unsafe static bool AdjustCommonCamera(this CameraComponent self, int camIdx, bool bUpdate, bool bOverridecorrectAT = false, float _correctAT = 30f)
		{
			int num = 10;
			float num3 = default;
			float num4 = default;
			CinemachineTargetGroup[] array = default;
			int num10 = default;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			float num5 = default;
			CinemachineTransposer cinemachineTransposer = default;
			float num8 = default;
			float num9 = default;
			bool flag2 = default;
			CinemachineTargetGroup[] array2 = default;
			CinemachineComposer cinemachineComposer = default;
			Vector3 vector3 = default;
			int num7 = default;
			Vector3 vector = default;
			Vector3 vector5 = default;
			int num2 = default;
			bool flag = default;
			CinemachineTargetGroup.Target target = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 13:
					if (num3 > 1281707553 - num4)
					{
						num = 8;
						break;
					}
					goto IL_086e;
				case 25:
					((Transform)(((GameObject)(((UnityEngine.Component)(array[num10])).gameObject)).transform)).rotation = (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).rotation);
					num10 = ExprUtility.Add((num10), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00bf;
				case 38:
				{
					float num12 = ExprUtility.Multiply((Mathf.Atan((self.safeRadiu / (num5 * -1492999995)))), (1645713056));
					if (num4 > num12)
					{
						num4 = num12;
					}
					goto IL_089a;
				}
				case 2:
					cinemachineTransposer = ((CinemachineVirtualCamera)(self.vCams[camIdx])).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
					num = ((UnityEngine.Object)(cinemachineTransposer) == (UnityEngine.Object)(null) ? 3 : 1);
					break;
				case 34:
					if (num3 > ExprUtility.Subtract((1281707553), (num4)))
					{
						num = 26;
						break;
					}
					goto IL_0402;
				case 42:
					num8 = 1913848805;
					num9 = 1908845755;
					if (flag2)
					{
						num = 39;
						break;
					}
					goto IL_03f9;
				case 15:
					if (((IEnumerable<int>)(self.vCamsNameDic.Values)).Contains((camIdx)))
					{
						num = 21;
						break;
					}
					goto IL_082a;
				case 7:
					if (self.curFrame < self.frameThreshold)
					{
						goto IL_035c;
					}
					goto IL_08b1;
				case 0:
					if (cinemachineTargetGroup.m_RotationMode == CinemachineTargetGroup.RotationMode.Manual)
					{
						num = 27;
						break;
					}
					goto IL_035c;
				case 18:
					num6 = ((num3 > 1281707553 - num4) ? 1 : 0);
					goto IL_09fe;
				case 16:
					num = ((!(UnityEngine.Object)(((CinemachineVirtualCameraBase)(self.vCams[camIdx])).Follow) == (UnityEngine.Object)(null)) ? 2 : 31);
					break;
				case 40:
					return (byte)(1) != 0;
				case 21:
					if (!(UnityEngine.Object)(self.VCamsRoot) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_082a;
				default:
					if (self.bInit)
					{
						num = 15;
						break;
					}
					goto IL_082a;
				case 4:
					num8 = ExprUtility.Multiply((Time.unscaledDeltaTime), (self.angleAdjustSpeed));
					goto IL_0445;
				case 28:
					((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).Rotate((((Vector3.up) * (num9)) * (num8)));
					array = array2;
					num10 = 0;
					goto IL_00bf;
				case 6:
					num = ((num3 < num4) ? 9 : 18);
					break;
				case 8:
					num8 = num3 - ExprUtility.Subtract((1281707553), (self.angleAdjustMargin + num4));
					goto IL_086e;
				case 20:
				{
					Vector3 vector7 = (((CameraComponent)(self)).GetTargetGroupAvgPos((CinemachineTargetGroup)(cinemachineTargetGroup))) - (((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineTargetGroup)).gameObject)).transform)).position);
					Vector3 trackedObjectOffset = cinemachineComposer.m_TrackedObjectOffset;
					Vector3 vector8 = (((Transform)(((CinemachineComponentBase)(cinemachineComposer)).FollowTarget)).TransformPoint((trackedObjectOffset))) + (vector7);
					Transform transform = ((CinemachineComponentBase)(cinemachineTransposer)).FollowTarget;
					Vector3 vector9 = ((CinemachineTransposer)(cinemachineTransposer)).EffectiveOffset;
					Vector3 vector10 = (((Transform)(transform)).TransformPoint((vector9))) + (vector7);
					vector3 = (vector8) - (vector10);
					vector3.y = 1913848805;
					vector3 = ((Vector3*)((nint)(&vector3)))->normalized;
					if (cinemachineTargetGroup.m_Targets.Length == 2)
					{
						num = 0;
						break;
					}
					goto IL_035c;
				}
				case 37:
				{
					int num11 = num7;
					flag2 = ((!(Vector3.Angle((vector), (vector5)) <= -1884000426)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					if (num11 != 0)
					{
						num = 19;
						break;
					}
					goto IL_035c;
				}
				case 30:
					self.curFrame = 0;
					goto IL_0598;
				case 23:
					if (((double)num8 > 148753800) | bUpdate)
					{
						num = 28;
						break;
					}
					goto IL_035c;
				case 27:
					num2 = 0;
					if (cinemachineTargetGroup.m_Targets[num2].weight < cinemachineTargetGroup.m_Targets[(1) - num2].weight)
					{
						num = 11;
						break;
					}
					goto IL_060c;
				case 17:
					self.curFrame += 1;
					goto IL_07e4;
				case 41:
					num8 = ExprUtility.Add((self.angleAdjustMargin), (num4)) - num3;
					num9 = 943836882;
					goto IL_040e;
				case 24:
					return (byte)(0) != 0;
				case 29:
					if (num8 > Time.unscaledDeltaTime * self.angleAdjustSpeed)
					{
						num = 4;
						break;
					}
					goto IL_0445;
				case 1:
					cinemachineComposer = ((CinemachineVirtualCamera)(self.vCams[camIdx])).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self));
					flag = (byte)(0) != 0;
					array2 = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
					cinemachineTargetGroup = null;
					((GameObject)(((UnityEngine.Component)(((CinemachineVirtualCameraBase)(self.vCams[camIdx])).Follow)).gameObject)).TryGetComponent(out *(CinemachineTargetGroup*)((UIntPtr)(&cinemachineTargetGroup)));
					if ((UnityEngine.Object)(cinemachineTargetGroup) != (UnityEngine.Object)(null))
					{
						num = 32;
						break;
					}
					goto IL_035c;
				case 39:
					if (num3 < num4)
					{
						num = 14;
						break;
					}
					goto IL_03f9;
				case 32:
					if (((IEnumerable<CinemachineTargetGroup>)(array2)).Contains((CinemachineTargetGroup)(cinemachineTargetGroup)))
					{
						num = 5;
						break;
					}
					goto IL_035c;
				case 3:
					return (byte)(0) != 0;
				case 33:
					target = cinemachineTargetGroup.m_Targets[num2];
					if ((double)target.weight > 1111888854)
					{
						num = 22;
						break;
					}
					goto IL_035c;
				case 36:
					if (num3 < num4)
					{
						num = 41;
						break;
					}
					goto IL_040e;
				case 35:
					num = ((num10 < array.Length) ? 25 : 40);
					break;
				case 26:
					num9 = 943836882;
					num8 = num3 - (1281707553 - (self.angleAdjustMargin + num4));
					goto IL_0402;
				case 19:
					flag = (byte)(1) != 0;
					if (bUpdate)
					{
						num = 17;
						break;
					}
					goto IL_07e4;
				case 11:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525)) - num2;
					goto IL_060c;
				case 9:
					num6 = 1;
					goto IL_09fe;
				case 14:
					num8 = ExprUtility.Subtract((self.angleAdjustMargin + num4), (num3));
					goto IL_03f9;
				case 31:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_035c;
				case 22:
				{
					vector = (((Transform)(cinemachineTargetGroup.m_Targets[(1) - num2].target)).position) - (((Transform)(target.target)).position);
					vector.y = 1913848805;
					vector = ((Vector3*)((nint)(&vector)))->normalized;
					Vector3 vector2 = (Quaternion.Euler((1913848805), (-296568727), (1913848805))) * (vector3);
					Vector3 vector4 = vector3;
					vector5 = vector2;
					num3 = Vector3.Angle((vector), (vector4));
					num4 = self.angleThreshold;
					Vector3 vector6 = (((Transform)(target.target)).position) - (((Transform)(((UnityEngine.Component)(cinemachineTargetGroup)).transform)).position);
					num5 = ((Vector3*)((nint)(&vector6)))->magnitude;
					if (num5 != 1913848805)
					{
						num = 38;
						break;
					}
					goto IL_089a;
				}
				case 12:
					{
						return (byte)(0) != 0;
					}
					IL_09fe:
					num7 = num6;
					num = 37;
					break;
					IL_0445:
					num = 23;
					break;
					IL_08b1:
					num = 42;
					break;
					IL_035c:
					if (bUpdate && !flag)
					{
						num = 30;
						break;
					}
					goto IL_0598;
					IL_0598:
					num = 12;
					break;
					IL_07e4:
					if (bUpdate)
					{
						num = 7;
						break;
					}
					goto IL_08b1;
					IL_00bf:
					num = 35;
					break;
					IL_082a:
					num = 24;
					break;
					IL_060c:
					num = 33;
					break;
					IL_03f9:
					if (!flag2)
					{
						num = 36;
						break;
					}
					goto IL_040e;
					IL_040e:
					if (flag2)
					{
						num = 34;
						break;
					}
					goto IL_0402;
					IL_089a:
					if (bOverridecorrectAT)
					{
						num4 = _correctAT;
					}
					num = 6;
					break;
					IL_086e:
					if (bUpdate)
					{
						num = 29;
						break;
					}
					goto IL_0445;
					IL_0402:
					if (!flag2)
					{
						num = 13;
						break;
					}
					goto IL_086e;
				}
			}
		}

		public static void SetChangeFOV(this CameraComponent self, float FOV_Delta, int frame)
		{
			switch ((frame != 0) ? 1 : 0)
			{
			default:
				((CameraComponent)(self)).ChangeFov((FOV_Delta));
				break;
			case 1:
				self.bInChangeFov = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				self.changFov_CurTime = (FP)(0);
				self.changFov_CurTimeLimit = (FP)(0);
				self.changFov_Frame = frame;
				self.changFov_Value = FOV_Delta;
				break;
			}
		}

		public unsafe static void ChangeFovInFixedUpdate(this CameraComponent self, Evt_OnFixedUpdateTimeScaleFresh argv)
		{
			FP fP3 = default;
			FP fP2 = default;
						goto __obf_state_123_default;
			__obf_state_123_3:
				fP3 = TSMath.Min(((self.changFov_CurTime) / (((FP)(self.changFov_Frame)) * (EngineTime.fixedDeltaTime_Orignal))), ((FP)(ExprUtility.Xor((-2097817526), (-2097817525)))));
				self.changFov_CurTime = self.changFov_CurTimeLimit;
				self.changFov_CurTimeLimit = (self.changFov_CurTimeLimit) + (argv.FixedDelta);
				fP2 = TSMath.Min(((self.changFov_CurTime) / (((FP)(self.changFov_Frame)) * (EngineTime.fixedDeltaTime_Orignal))), ((FP)(ExprUtility.Xor((-2097817526), (-2097817525)))));
				if ((fP2) >= ((FP)(1)))
				{
					goto __obf_state_123_0;
				}
				goto IL_018f;
			__obf_state_123_1:
				{
					float changFov_Value = self.changFov_Value;
					FP fP = (fP2) - (fP3);
					((CameraComponent)(self)).ChangeFov((ExprUtility.Multiply((changFov_Value), (((FP*)((nint)(&fP)))->AsFloat()))));
					return;
				}
			__obf_state_123_0:
				self.bInChangeFov = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				goto IL_018f;
			__obf_state_123_default:
				{
					if (self.bInChangeFov)
					{
						goto __obf_state_123_3;
					}
					return;
				}
			IL_018f:
				goto __obf_state_123_1;


		}

		public unsafe static void ChangeFovInUpdate(this CameraComponent self)
		{
			int num = 7;
			FP fP4 = default;
			FP fP6 = default;
			FP fP2 = default;
			Scene scene = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 2:
				{
					FP fP3 = fP4;
					self.changFov_CurTime = (self.changFov_CurTime) + (fP3);
					if ((self.changFov_CurTime) > (self.changFov_CurTimeLimit))
					{
						num = 3;
						break;
					}
					goto IL_0040;
				}
				case 6:
					fP6 = TSMath.Min(((self.changFov_CurTime) / (((FP)(self.changFov_Frame)) * (EngineTime.fixedDeltaTime_Orignal))), ((FP)(1)));
					if ((fP6) >= ((FP)(1)))
					{
						num = 4;
						break;
					}
					goto IL_01fc;
				case 4:
					self.bInChangeFov = (byte)(0) != 0;
					goto IL_01fc;
				case 1:
				{
					float changFov_Value = self.changFov_Value;
					FP fP5 = (fP6) - (fP2);
					((CameraComponent)(self)).ChangeFov((changFov_Value * ((FP*)((nint)(&fP5)))->AsFloat()));
					return;
				}
				case 5:
					fP = LogicUpdateEvent.PresentationDeltaTime((Scene)(scene));
					goto IL_0225;
				default:
					if (self.bInChangeFov)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					fP2 = TSMath.Min(((self.changFov_CurTime) / (((FP)(self.changFov_Frame)) * (EngineTime.fixedDeltaTime_Orignal))), ((FP)(1)));
					scene = ((Entity)(self)).CurrentScene();
					num = ((scene != null) ? 5 : 8);
					break;
				case 3:
					self.changFov_CurTime = self.changFov_CurTimeLimit;
					goto IL_0040;
				case 8:
					{
						fP = EngineTime.deltaTime;
						goto IL_0225;
					}
					IL_0040:
					num = 6;
					break;
					IL_01fc:
					num = 1;
					break;
					IL_0225:
					fP4 = fP;
					num = 2;
					break;
				}
			}
		}

		public static void ChangeFov(this CameraComponent self, float FOV_Delta)
		{
			int num = 0;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			CinemachineGroupComposer cinemachineGroupComposer = default;
			while (true)
			{
				switch (num)
				{
				default:
					cinemachineVirtualCamera = self.vCams[self._modeID];
					cinemachineGroupComposer = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponentEx<CinemachineGroupComposer>((CameraComponent)(self));
					num = ((!(UnityEngine.Object)(cinemachineGroupComposer) != (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				case 2:
					cinemachineGroupComposer.m_MaximumFOV = (cinemachineGroupComposer.m_MinimumFOV = ((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).State.Lens.FieldOfView + FOV_Delta);
					cinemachineVirtualCamera.m_Lens.FieldOfView = Mathf.Clamp((((CinemachineComponentBase)(cinemachineGroupComposer)).VcamState.Lens.FieldOfView), (cinemachineGroupComposer.m_MinimumFOV), (cinemachineGroupComposer.m_MaximumFOV));
					return;
				case 1:
					cinemachineVirtualCamera.m_Lens.FieldOfView = ((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).State.Lens.FieldOfView + FOV_Delta;
					return;
				}
			}
		}

		public static void VCamConfChange(this CameraComponent self, CinemachineVirtualCamera vcam, int idx, bool bUseChangeConf, CameraArgvChangeConf changeConf)
		{
			CinemachineComposer cinemachineComposer = default;
			CinemachineTransposer cinemachineTransposer = default;
			CinemachineGroupComposer cinemachineGroupComposer = default;
						goto __obf_state_124_default;
			__obf_state_124_30:
				cinemachineComposer.m_TrackedObjectOffset = self.vCamsTrackedOffset[idx];
				goto IL_0499;
			__obf_state_124_24:
				cinemachineComposer.m_SoftZoneWidth = changeConf.SoftZoneWidth;
				goto IL_00cd;
			__obf_state_124_11:
				cinemachineTransposer.m_FollowOffset = self.vCamsOffset[idx];
				goto IL_04cc;
			__obf_state_124_26:
				vcam.m_Lens.FieldOfView = Mathf.Clamp((vcam.m_Lens.FieldOfView), (changeConf.fovMin), (changeConf.fovMax));
				return;
			__obf_state_124_17:
				if (changeConf.bChangeTrackObjOffset)
				{
					goto __obf_state_124_22;
				}
				goto IL_05f6;
			__obf_state_124_19:
				if (changeConf.bChangeFOV)
				{
					goto __obf_state_124_25;
				}
				goto IL_04a1;
			__obf_state_124_8:
				cinemachineGroupComposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineGroupComposer>((CameraComponent)(self));
				if (!(UnityEngine.Object)(cinemachineGroupComposer) != (UnityEngine.Object)(null))
				{
					if (bUseChangeConf)
					{
						goto __obf_state_124_4;
					}
					goto IL_015e;
				}
				if (bUseChangeConf)
				{
					goto __obf_state_124_19;
				}
				goto IL_04a1;
			__obf_state_124_6:
				if (changeConf.bChangeDamping)
				{
					goto __obf_state_124_2;
				}
				goto IL_0236;
			__obf_state_124_10:
				cinemachineGroupComposer.m_MinimumFOV = self.vCamsFov[idx].x;
				cinemachineGroupComposer.m_MaximumFOV = self.vCamsFov[idx].y;
				vcam.m_Lens.FieldOfView = Mathf.Clamp((((CinemachineComponentBase)(cinemachineGroupComposer)).VcamState.Lens.FieldOfView), (cinemachineGroupComposer.m_MinimumFOV), (cinemachineGroupComposer.m_MaximumFOV));
				return;
			__obf_state_124_31:
				if (changeConf.bChangeScreenX)
				{
					goto __obf_state_124_5;
				}
				goto IL_00c2;
			__obf_state_124_23:
				cinemachineTransposer.m_XDamping = self.vCamsDamping[idx].x;
				cinemachineTransposer.m_YDamping = self.vCamsDamping[idx].y;
				cinemachineTransposer.m_ZDamping = self.vCamsDamping[idx].z;
				goto IL_03f7;
			__obf_state_124_3:
				if (changeConf.bChangeDutch)
				{
					goto __obf_state_124_14;
				}
				goto IL_01bb;
			__obf_state_124_12:
				cinemachineComposer.m_ScreenX = self.vCamsScreenX[idx];
				goto IL_0351;
			__obf_state_124_4:
				if (changeConf.bChangeFOV)
				{
					goto __obf_state_124_26;
				}
				goto IL_015e;
			__obf_state_124_29:
				vcam.m_Lens.FieldOfView = self.vCamsFov[idx].x;
				return;
			__obf_state_124_18:
				if (changeConf.bChangeFollowOffset)
				{
					goto __obf_state_124_21;
				}
				goto IL_030c;
			__obf_state_124_20:
				if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
				{
					if (bUseChangeConf)
					{
						goto __obf_state_124_17;
					}
					goto IL_05f6;
				}
				return;
			__obf_state_124_21:
				cinemachineTransposer.m_FollowOffset = changeConf.followOffset;
				goto IL_04cc;
			__obf_state_124_0:
				self.vCamsMinLength[idx] = changeConf.minLen;
				goto IL_02cf;
			__obf_state_124_13:
				vcam.m_Lens.Dutch = self.vCamsDutch[idx];
				goto IL_0569;
			__obf_state_124_1:
				if (self.vCamsMinLength.ContainsKey(idx))
				{
					if (bUseChangeConf)
					{
						goto __obf_state_124_16;
					}
					goto IL_01b0;
				}
				goto IL_02cf;
			__obf_state_124_28:
				if (!(UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
				{
					goto IL_02cf;
				}
				if (bUseChangeConf)
				{
					goto __obf_state_124_18;
				}
				goto IL_030c;
			__obf_state_124_14:
				vcam.m_Lens.Dutch = changeConf.dutch;
				goto IL_0569;
			__obf_state_124_2:
				cinemachineTransposer.m_XDamping = changeConf.damping.x;
				cinemachineTransposer.m_YDamping = changeConf.damping.y;
				cinemachineTransposer.m_ZDamping = changeConf.damping.z;
				goto IL_03f7;
			__obf_state_124_16:
				if (changeConf.bChangeMinLen)
				{
					goto __obf_state_124_0;
				}
				goto IL_01b0;
			__obf_state_124_9:
				if (changeConf.bChangeSoftZoneWidth)
				{
					goto __obf_state_124_24;
				}
				goto IL_040d;
			__obf_state_124_22:
				cinemachineComposer.m_TrackedObjectOffset = changeConf.trackObjOffset;
				goto IL_0499;
			__obf_state_124_15:
				cinemachineComposer.m_SoftZoneWidth = self.vCamsSoftZoneWidth[idx];
				goto IL_00cd;
			__obf_state_124_5:
				cinemachineComposer.m_ScreenX = changeConf.screenX;
				goto IL_0351;
			__obf_state_124_25:
				cinemachineGroupComposer.m_MinimumFOV = changeConf.fovMin;
				cinemachineGroupComposer.m_MaximumFOV = changeConf.fovMax;
				vcam.m_Lens.FieldOfView = Mathf.Clamp((((CinemachineComponentBase)(cinemachineGroupComposer)).VcamState.Lens.FieldOfView), (changeConf.fovMin), (changeConf.fovMax));
				return;
			__obf_state_124_default:
				cinemachineTransposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
				cinemachineComposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self));
				self.vCamsSymmetryState[idx] = (byte)(0) != 0;
				if (bUseChangeConf)
				{
					goto __obf_state_124_3;
				}
				goto IL_01bb;
			__obf_state_124_7:
				{
					self.vCamsMinLength[idx] = self.vCameraDefaultDis[idx];
					goto IL_02cf;
				}
			IL_00c2:
				goto __obf_state_124_12;
			IL_0236:
				goto __obf_state_124_23;
			IL_00cd:
				goto __obf_state_124_8;
			IL_015e:
				goto __obf_state_124_29;
			IL_01b0:
				goto __obf_state_124_7;
			IL_0569:
				goto __obf_state_124_28;
			IL_02cf:
				goto __obf_state_124_20;
			IL_04a1:
				goto __obf_state_124_10;
			IL_030c:
				goto __obf_state_124_11;
			IL_0499:
				if (bUseChangeConf)
				{
					goto __obf_state_124_31;
				}
				goto IL_00c2;
			IL_0351:
				if (bUseChangeConf)
				{
					goto __obf_state_124_9;
				}
				goto IL_040d;
			IL_05f6:
				goto __obf_state_124_30;
			IL_040d:
				goto __obf_state_124_15;
			IL_01bb:
				goto __obf_state_124_13;
			IL_03f7:
				goto __obf_state_124_1;
			IL_04cc:
				if (bUseChangeConf)
				{
					goto __obf_state_124_6;
				}
				goto IL_0236;


		}

		public unsafe static bool IsOnRightSide(this CameraComponent self, int unitId)
		{
			int num = ((unitId != 0) ? 2 : 0);
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			bool flag = default;
			Vector3 vector2 = default;
			ref BattleWorldUnit reference = default;
			Vector3 vector3 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!CameraComponentSystem.TryCameraTeams((BattleWorldSnapshot)(battleWorldSnapshot), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num4)))) ? 9 : 7);
					break;
				case 2:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((137697473));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 12;
						break;
					}
					goto IL_0218;
				}
				case 12:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((unitId), out *(int*)((UIntPtr)(&num3))))
					{
						num = 13;
						break;
					}
					goto IL_0218;
				case 5:
					return (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 6:
					if (CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(battleWorldSnapshot), (((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((num4))), out *(Vector3*)((UIntPtr)(&vector2))))
					{
						num = 4;
						break;
					}
					goto IL_01d4;
				case 10:
					return (byte)(0) != 0;
				case 13:
					reference = ref result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3));
					num = ((reference.Type != (EEntityType)(4)) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					if (CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(battleWorldSnapshot), (((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((num2))), out *(Vector3*)((UIntPtr)(&vector3))))
					{
						num = 8;
						break;
					}
					goto IL_01d4;
				case 7:
					flag = num2 == reference.Group;
					num = ((((CameraComponent)(self)).modeId != self.animeCameraIdx) ? 6 : 14);
					break;
				case 3:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 14:
					return (flag ? 1 : 0) == 0;
				case 8:
					{
						Vector3 vector = (vector2) - (vector3);
						vector.y = 1913848805;
						vector = ((Vector3*)((nint)(&vector)))->normalized;
						Vector3 vector4 = ((Transform)(((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).transform)).forward;
						vector4.y = 1913848805;
						vector4 = ((Vector3*)((nint)(&vector4)))->normalized;
						if (Vector3.SignedAngle((vector), (vector4), (Vector3.up)) > 1913848805)
						{
							num = 5;
							break;
						}
						return flag;
					}
					IL_0218:
					num = 11;
					break;
					IL_01d4:
					num = 10;
					break;
				}
			}
		}

		public static void SymmetryVCam(this CameraComponent self, CinemachineVirtualCamera vcam, int idx)
		{
			CinemachineTransposer cinemachineTransposer = default;
			CinemachineComposer cinemachineComposer = default;
						goto __obf_state_125_default;
			__obf_state_125_default:
				cinemachineTransposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineTransposer>((CameraComponent)(self));
				cinemachineComposer = ((CinemachineVirtualCamera)(vcam)).GetCinemachineComponentEx<CinemachineComposer>((CameraComponent)(self));
				self.vCamsSymmetryState[idx] = (self.vCamsSymmetryState[idx] ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				vcam.m_Lens.Dutch = vcam.m_Lens.Dutch * 943836882;
				if ((UnityEngine.Object)(cinemachineTransposer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_125_0;
				}
				goto IL_00cf;
			__obf_state_125_0:
				cinemachineTransposer.m_FollowOffset.x = ExprUtility.Multiply((cinemachineTransposer.m_FollowOffset.x), (943836882));
				goto IL_00cf;
			__obf_state_125_1:
				cinemachineComposer.m_TrackedObjectOffset.x = cinemachineComposer.m_TrackedObjectOffset.x * 943836882;
				cinemachineComposer.m_ScreenX = 1908845755 - cinemachineComposer.m_ScreenX;
				return;
			__obf_state_125_3:
				{
					if ((UnityEngine.Object)(cinemachineComposer) != (UnityEngine.Object)(null))
					{
						goto __obf_state_125_1;
					}
					return;
				}
			IL_00cf:
				goto __obf_state_125_3;


		}

		public static void OverrideBlendInfo(this CameraComponent self, CinemachineVirtualCamera vcam, bool bChangeBlendIn, CinemachineBlendDefinition.Style blendStyle, float blendTime)
		{
			CameraComponentSystem.OverrideBlendInfo((CinemachineBrain)(((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>()), (CinemachineVirtualCamera)(vcam), ((bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)blendStyle), (blendTime));
		}

		private static void OverrideBlendInfo(CinemachineBrain cameraBrain, CinemachineVirtualCamera vcam, bool bChangeBlendIn, CinemachineBlendDefinition.Style blendStyle, float blendTime)
		{
			int num = 1;
			string to = default;
			string text = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					to = ((UnityEngine.Object)(((UnityEngine.Component)(vcam)).gameObject)).name;
					text = "**ANY CAMERA**";
					if (((CinemachineBrain)(cameraBrain)).ActiveVirtualCamera != null)
					{
						num = 5;
						break;
					}
					goto IL_002f;
				case 3:
					cameraBrain.m_CustomBlends.m_CustomBlends[num2].m_From = text;
					cameraBrain.m_CustomBlends.m_CustomBlends[num2].m_To = to;
					cameraBrain.m_CustomBlends.m_CustomBlends[num2].m_Blend.m_Style = blendStyle;
					cameraBrain.m_CustomBlends.m_CustomBlends[num2].m_Blend.m_Time = blendTime;
					return;
				case 2:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = (bChangeBlendIn ? 0 : 4);
					break;
				case 5:
					text = ((UnityEngine.Object)(((ICinemachineCamera)(((CinemachineBrain)(cameraBrain)).ActiveVirtualCamera)).VirtualCameraGameObject)).name;
					goto IL_002f;
				default:
					num3 = cameraBrain.m_CustomBlends.m_CustomBlends.Length;
					num2 = 0;
					if ((UnityEngine.Object)(cameraBrain) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 6:
					if ((UnityEngine.Object)(cameraBrain.m_CustomBlends) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 4:
					{
						cameraBrain.m_CustomBlends.m_CustomBlends[num2].m_From = "NAN";
						cameraBrain.m_CustomBlends.m_CustomBlends[num2].m_To = "NAN";
						return;
					}
					IL_002f:
					num = 3;
					break;
				}
			}
		}

		public static void OverrideBlendInfo(this CameraComponent self, int idx, bool bUseChangeConf, CameraArgvChangeConf changeConf)
		{
			int num = 0;
			CameraComponent cameraComponent3 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera3 = default;
			CameraComponent cameraComponent = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			int num2 = default;
			while (true)
			{
				CameraComponent cameraComponent2;
				CinemachineVirtualCamera cinemachineVirtualCamera2;
				int num3;
				switch (num)
				{
				case 3:
					cameraComponent2 = cameraComponent3;
					cinemachineVirtualCamera2 = cinemachineVirtualCamera3;
					num3 = 0;
					goto IL_0067;
				case 1:
					cameraComponent2 = cameraComponent3;
					cinemachineVirtualCamera2 = cinemachineVirtualCamera3;
					num3 = (changeConf.bChangeBlend ? 1 : 0);
					goto IL_0067;
				case 2:
					{
						((CameraComponent)(cameraComponent)).OverrideBlendInfo((CinemachineVirtualCamera)(cinemachineVirtualCamera), (((byte)num2)) != 0, (CinemachineBlendDefinition.Style)((int)changeConf.blendStyle), (changeConf.blendTime));
						return;
					}
					IL_0067:
					num2 = num3;
					cinemachineVirtualCamera = cinemachineVirtualCamera2;
					cameraComponent = cameraComponent2;
					num = 2;
					continue;
				}
				CinemachineVirtualCamera cinemachineVirtualCamera4 = self.vCams[idx];
				if (bUseChangeConf)
				{
					cinemachineVirtualCamera3 = cinemachineVirtualCamera4;
					cameraComponent3 = self;
					num = 1;
				}
				else
				{
					cinemachineVirtualCamera3 = cinemachineVirtualCamera4;
					cameraComponent3 = self;
					num = 3;
				}
			}
		}

		public static void OverrideAimCamBlendInfo(this CameraComponent self, bool bChangeBlendIn, CinemachineBlendDefinition.Style blendInStyle, float blendInTime)
		{
			((CameraComponent)(self)).OverrideBlendInfo((CinemachineVirtualCamera)(self.animeCamera), ((bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)blendInStyle), (blendInTime));
		}

		public static void SetHorizontalCommonCamera(this CameraComponent self, bool value)
		{
			switch (value ? 0 : 1)
			{
			default:
				self.useHorizontalCommon += 1;
				break;
			case 1:
				self.useHorizontalCommon -= 1;
				break;
			}
		}

		public static void SetCameraSequence(this CameraComponent self, int id)
		{
			int num3 = default;
			CCameraSequenceSet cCameraSequenceSet = default;
			int num2 = default;
						goto __obf_state_126_default;
			__obf_state_126_1:
				num3 = ExprUtility.Rem((num3 + ExprUtility.Xor((-2097817526), (-2097817525))), (((CCameraSequenceSet)(cCameraSequenceSet)).SeqList.Length));
				num2 = ((CCameraSequenceSet)(cCameraSequenceSet)).SeqList[num3];
				goto IL_0073;
			__obf_state_126_0:
				if (num2 == self.curCameraSeqIdx[id])
				{
					goto __obf_state_126_1;
				}
				goto IL_0073;
			__obf_state_126_3:
				num3 = UnityEngine.Random.Range((ExprUtility.Multiply((-1691519837), (0))), (((CCameraSequenceSet)(cCameraSequenceSet)).SeqList.Length));
				num2 = ((CCameraSequenceSet)(cCameraSequenceSet)).SeqList[num3];
				if (self.curCameraSeqIdx.ContainsKey(id))
				{
					goto __obf_state_126_0;
				}
				goto IL_0073;
			__obf_state_126_2:
				self.curCameraSeqIdx[id] = num2;
				return;
			__obf_state_126_default:
				{
					cCameraSequenceSet = ((TbCameraSequenceSet)(((Tables)(CfgManager.tables)).TbCameraSequenceSet)).GetOrDefault((id));
					if (((CCameraSequenceSet)(cCameraSequenceSet)).SeqList.Length != 0)
					{
						goto __obf_state_126_3;
					}
					return;
				}
			IL_0073:
				goto __obf_state_126_2;


		}

		public static void SwitchCameraInSequence(this CameraComponent self, int id, int idx, int ownerId = 0, bool bLockPriority = false, int priority = 10)
		{
			int num = 4;
			CCameraSequence cCameraSequence = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (self.curCameraSeqIdx.ContainsKey(id))
					{
						num = 0;
						break;
					}
					return;
				case 2:
					((CameraComponent)(self)).SetCameraSequence((id));
					goto IL_0049;
				default:
					if (!self.curCameraSeqIdx.ContainsKey(id))
					{
						num = 2;
						break;
					}
					goto IL_0049;
				case 0:
				{
					int num2 = self.curCameraSeqIdx[id];
					cCameraSequence = ((TbCameraSequence)(((Tables)(CfgManager.tables)).TbCameraSequence)).GetOrDefault((num2));
					if (cCameraSequence != null)
					{
						num = 3;
						break;
					}
					return;
				}
				case 3:
					{
						CCameraConf cCameraConf = null;
						List<CCameraConf>.Enumerator enumerator = ((CCameraSequence)(cCameraSequence)).Cameras.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e7:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											goto IL_0102;
										}
										goto end_IL_00d6;
									default:
									{
										CCameraConf current = enumerator.Current;
										if (((CCameraConf)(current)).Idx == idx)
										{
											cCameraConf = current;
										}
										break;
									}
									}
									goto IL_00e7;
									IL_0102:
									num = 0;
									continue;
									end_IL_00d6:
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
						if (cCameraConf != null)
						{
							switch (0)
							{
							}
							((CameraComponent)(self)).SwitchCamera((ECameraTemplateType)((int)((CCameraConf)(cCameraConf)).CameraPos), (ownerId), (ECameraTargetType)((int)((CCameraConf)(cCameraConf)).Type), ((bLockPriority ? ((byte)1) : ((byte)0))) != 0, (priority), (((byte)(0))) != 0, (default), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						}
						return;
					}
					IL_0049:
					num = 1;
					break;
				}
			}
		}

		public static bool IsCurAnimationCamera(this CameraComponent self, int regID)
		{
			return regID == self.curAnimeRegID;
		}

		public static void LockAnimationCamera(this CameraComponent self, string owner)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!((HashSet<string>)(self.AnimeCameraLockOwners)).Add((string)(owner)))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					Log.Warning((string)(ZString.Format((string)("动画相机重复加锁: {0}"), (string)(owner))));
					return;
				case 2:
					Log.Error((string)("动画相机加锁缺少持有者"));
					return;
				default:
					num = (string.IsNullOrEmpty(owner) ? 2 : 3);
					break;
				}
			}
		}

		public static void UnlockAnimationCamera(this CameraComponent self, string owner)
		{
						goto __obf_state_127_default;
			__obf_state_127_2:
				Log.Warning((string)(ZString.Format((string)("动画相机解锁时未持有锁: {0}"), (string)(owner))));
				return;
			__obf_state_127_1:
				if (!((HashSet<string>)(self.AnimeCameraLockOwners)).Remove((string)(owner)))
				{
					goto IL_0065;
				}
				return;
			__obf_state_127_default:
				{
					if (!string.IsNullOrEmpty(owner))
					{
						goto __obf_state_127_1;
					}
					goto IL_0065;
				}
			IL_0065:
				goto __obf_state_127_2;


		}

		public static bool IsAnimationCameraLocked(this CameraComponent self)
		{
			return ((HashSet<string>)(self.AnimeCameraLockOwners)).Count > ExprUtility.Multiply((-1691519837), (0));
		}

		public static void ClosePrebattleCamera(this CameraComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					self._modeID = -1;
					return;
				}
				Log.Info((string)(ZString.Format((string)("[PVPSelectCam] ClosePrebattleCamera modeId={0} active={1}"), (((CameraComponent)(self)).modeId), ((((GameObject)(((UnityEngine.Component)(self.vCams[self.PrebattleCameraIdx])).gameObject)).activeSelf ? ((byte)1) : ((byte)0))) != 0)));
				((GameObject)(((UnityEngine.Component)(self.vCams[self.PrebattleCameraIdx])).gameObject)).SetActive((((byte)(0))) != 0);
				if (((CameraComponent)(self)).modeId == self.PrebattleCameraIdx)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public unsafe static void StopAnimeCamera(this CameraComponent self)
		{
						goto __obf_state_128_default;
			__obf_state_128_default:
				if (!(UnityEngine.Object)(self.animeCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_128_2;
				}
				return;
			__obf_state_128_2:
				if (((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf)
				{
					goto __obf_state_128_1;
				}
				return;
			__obf_state_128_1:
				{
					int num2 = 0;
					((CameraComponent)(self)).SetAnimationCamera(ref *(int*)((UIntPtr)(&num2)), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)(0), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805), (default));
					return;
				}


		}

		public unsafe static void SwitchPrebattleCamera(this CameraComponent self)
		{
			int num = 6;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref BattleWorldTeam reference = default;
			int num3 = default;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = 0;
					goto IL_01e3;
				case 5:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
					{
						num = 2;
						continue;
					}
					return;
				case 8:
					reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3));
					num2 = reference.ViewForceIdx;
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					goto IL_01e3;
				case 1:
					if (!(UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).PBCamLookRoot) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					gameObjectComponent = CameraComponentSystem.MemberGoComp((((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num2))));
					if (gameObjectComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
					if (num3 < 0)
					{
						return;
					}
					num = 8;
					continue;
				case 4:
					if (num2 >= reference.MemberCount)
					{
						return;
					}
					num = 7;
					continue;
				case 3:
					{
						Transform transform = ((GameObject)(((GameObjectComponent)(gameObjectComponent)).PBCamLookRoot)).transform;
						((CinemachineVirtualCameraBase)(self.vCams[self.PrebattleCameraIdx])).Follow = (Transform)(transform);
						((CinemachineVirtualCameraBase)(self.vCams[self.PrebattleCameraIdx])).LookAt = (Transform)(transform);
						self.vCams[self.PrebattleCameraIdx].m_Lens.NearClipPlane = -1530698754;
						self.vCams[self.PrebattleCameraIdx].m_Lens.FarClipPlane = -1148162845;
						CameraComponentSystem.RestorePrebattleCamFov((CameraComponent)(self));
						self._modeID = self.PrebattleCameraIdx;
						((CameraComponent)(self)).ActivateVCam((self.PrebattleCameraIdx));
						return;
					}
					IL_01e3:
					num = 4;
					continue;
				}
				int num4 = 0;
				((CameraComponent)(self)).SetAnimationCamera(ref *(int*)((UIntPtr)(&num4)), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)(ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805), (default));
				Scene scene = ((Entity)(self)).CurrentScene();
				TraceRt.ViewEnter((77004160));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot != null)
				{
					num = 5;
					continue;
				}
				return;
			}
		}

		public unsafe static void SwitchPrebattleCamera(this CameraComponent self, int unitId)
		{
			int num = 0;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).PBCamLookRoot))
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					Transform transform = ((GameObject)(((GameObjectComponent)(gameObjectComponent)).PBCamLookRoot)).transform;
					((CinemachineVirtualCameraBase)(self.vCams[self.PrebattleCameraIdx])).Follow = (Transform)(transform);
					((CinemachineVirtualCameraBase)(self.vCams[self.PrebattleCameraIdx])).LookAt = (Transform)(transform);
					CameraComponentSystem.RestorePrebattleCamFov((CameraComponent)(self));
					((CameraComponent)(self)).ActivateVCam((self.PrebattleCameraIdx));
					((CinemachineVirtualCameraBase)(self.vCams[self.PrebattleCameraIdx])).InternalUpdateCameraState((((CinemachineVirtualCameraBase)(self.vCams[self.PrebattleCameraIdx])).State.ReferenceUp), (-214368108));
					return;
				}
				}
				int num2 = 0;
				((CameraComponent)(self)).SetAnimationCamera(ref *(int*)((UIntPtr)(&num2)), (((byte)(0))) != 0, (0), (((byte)(1))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(ExprUtility.Multiply((-1691519837), (0))), (1913848805), (default));
				gameObjectComponent = CameraComponentSystem.MemberGoComp((unitId));
				if (gameObjectComponent != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public unsafe static void SwitchPrebattleCamera(this CameraComponent self, Vector3 position, Quaternion rotation, float fov)
		{
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
						goto __obf_state_129_default;
			__obf_state_129_default:
				{
					int num2 = 0;
					((CameraComponent)(self)).SetAnimationCamera(ref *(int*)((UIntPtr)(&num2)), (((byte)(0))) != 0, (0), (((byte)(1))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)(0), (((byte)(1))) != 0, (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(ExprUtility.Multiply((-1691519837), (0))), (1913848805), (default));
					cinemachineVirtualCamera = self.vCams[self.PrebattleCameraIdx];
					if (self.PrebattleCamDefaultFov < 1913848805)
					{
						goto __obf_state_129_1;
					}
					goto IL_001c;
				}
			__obf_state_129_1:
				self.PrebattleCamDefaultFov = cinemachineVirtualCamera.m_Lens.FieldOfView;
				goto IL_001c;
			__obf_state_129_2:
				{
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Follow = (Transform)(null);
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).LookAt = (Transform)(null);
					((Transform)(((UnityEngine.Component)(cinemachineVirtualCamera)).transform)).SetPositionAndRotation((position), (rotation));
					cinemachineVirtualCamera.m_Lens.FieldOfView = fov;
					((CameraComponent)(self)).ActivateVCam((self.PrebattleCameraIdx));
					((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).InternalUpdateCameraState((((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).State.ReferenceUp), (-214368108));
					Log.Info((string)(ZString.Format((string)("[PVPSelectCam] SwitchPrebattleCamera modeId={0} pos={1} rot={2} fov={3:F1}"), (((CameraComponent)(self)).modeId), (string)(((Transform)(((UnityEngine.Component)(cinemachineVirtualCamera)).transform)).position.ToString()), (string)(((Transform)(((UnityEngine.Component)(cinemachineVirtualCamera)).transform)).eulerAngles.ToString()), (cinemachineVirtualCamera.m_Lens.FieldOfView))));
					return;
				}
			IL_001c:
				goto __obf_state_129_2;


		}

		private static void RestorePrebattleCamFov(this CameraComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.PrebattleCamDefaultFov > 1913848805)
					{
						break;
					}
					return;
				case 0:
					self.vCams[self.PrebattleCameraIdx].m_Lens.FieldOfView = self.PrebattleCamDefaultFov;
					return;
				}
				num = 0;
			}
		}

		public static void SetAnimationCamera(this CameraComponent self, ref int regID, bool bOn, int targetId, bool modifiedTargetTransform = true, CameraAnimationCruve cruve = null, ECameraAnimationType type = ECameraAnimationType.Character, bool useMidpointLookAtHeight = true, float midpointYOffset = 0f, bool reverseMidpointSide = false, bool bChangeBlendIn = false, CinemachineBlendDefinition.Style blendInStyle = CinemachineBlendDefinition.Style.Cut, float blendInTime = 0f, FP cutTime = default(FP))
		{
			int num;
			if (bOn)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0077;
			IL_0077:
			if (bOn)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0008:
			AnimeSwitchCMD cmd = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					regID = -1;
					return;
				case 3:
					goto end_IL_0008;
				case 2:
					cmd.regID = regID;
					cmd.bOn = bOn;
					cmd.targetLogicId = targetId;
					cmd.modifiedTargetTransform = modifiedTargetTransform;
					cmd.cruve = cruve;
					cmd.type = type;
					cmd.useMidpointLookAtHeight = useMidpointLookAtHeight;
					cmd.midpointYOffset = midpointYOffset;
					cmd.reverseMidpointSide = reverseMidpointSide;
					cmd.bChangeBlendIn = bChangeBlendIn;
					cmd.blendInStyle = blendInStyle;
					cmd.blendInTime = blendInTime;
					cmd.cutTime = cutTime;
					self.SwitchCamList.Add(new SwitchCameraCMD(cmd));
					return;
				}
				if (((CameraComponent)(self)).IsAnimationCameraLocked())
				{
					num = 1;
					continue;
				}
				goto IL_0077;
				continue;
				end_IL_0008:
				break;
			}
			int animeRegIDMax = self.animeRegIDMax;
			self.animeRegIDMax = animeRegIDMax + ExprUtility.Xor((-2097817526), (-2097817525));
			regID = animeRegIDMax;
			goto IL_0047;
			IL_0047:
			num = 2;
			goto IL_0008;
		}

		private unsafe static void ApplyAnimationCamera(this CameraComponent self, AnimeSwitchCMD cmd)
		{
			int num = 21;
			bool bOn = default;
			BattleWorldSnapshot battleWorldSnapshot5 = default;
			BattleWorldSnapshot battleWorldSnapshot4 = default;
			CinemachineBrain cinemachineBrain = default;
			int targetLogicId = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref LensSettings reference3 = default;
			Vector3 vector = default;
			int regID = default;
			CameraAnimationCruve cruve = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			bool modifiedTargetTransform = default;
			ECameraAnimationType eCameraAnimationType = default;
			bool useMidpointLookAtHeight = default;
			float midpointYOffset = default;
			bool reverseMidpointSide = default;
			Transform transform = default;
			ref LensSettings reference = default;
			float dutch = default;
			while (true)
			{
				BattleWorldSnapshot battleWorldSnapshot3;
				ref LensSettings reference2;
				float num2;
				switch (num)
				{
				case 18:
					((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).SetActive(((bOn ? ((byte)1) : ((byte)0))) != 0);
					num = ((!bOn) ? 5 : 20);
					break;
				case 28:
					if (((CameraComponent)(self)).IsAnimationCameraLocked())
					{
						return;
					}
					goto IL_074b;
				case 24:
					battleWorldSnapshot5 = battleWorldSnapshot4;
					if (battleWorldSnapshot5 != null)
					{
						num = 3;
						break;
					}
					goto IL_08ee;
				case 7:
					((CinemachineBrain)(cinemachineBrain)).ActiveBlend.TimeInBlend = ((CinemachineBrain)(cinemachineBrain)).ActiveBlend.Duration;
					((CinemachineBrain)(cinemachineBrain)).ForceEndBlend();
					goto IL_009b;
				case 25:
					if (!CameraComponentSystem.AllowAnimeTarget((CameraComponent)(self), (targetLogicId), (BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						return;
					}
					goto IL_00fd;
				case 13:
					((CameraComponent)(self)).ClearAllTemporaryVCams();
					goto IL_04c3;
				case 26:
					battleWorldSnapshot3 = battleWorldSnapshot;
					if (battleWorldSnapshot3 == null)
					{
						battleWorldSnapshot4 = battleWorldSnapshot3;
						num = 14;
						break;
					}
					goto IL_0ad0;
				case 11:
					reference2 = ref reference3;
					num2 = vector.z;
					goto IL_0afa;
				case 5:
					self.bTrackBattleCenter = (byte)(0) != 0;
					self.curAnimeRegID = 0;
					Log.Info((string)(ZString.Concat((string)("CameraInfo: SwitchCamera [ Anime ] End: "), (regID))));
					goto IL_078c;
				case 22:
					((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).SetActive(((bOn ? ((byte)1) : ((byte)0))) != 0);
					self.bTrackBattleCenter = (byte)(0) != 0;
					self.animeCameraTarget = null;
					self.CamAnimeCruve = cruve;
					self.animeCameraTime = (FP)(0);
					self.curAnimeRegID = 0;
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(self.PrebattleCamera)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_04cf;
				case 23:
					num = (((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf ? 8 : 15);
					break;
				case 20:
					self.curAnimeRegID = regID;
					((CinemachineVirtualCameraBase)(self.animeCamera)).Priority = (2000);
					self.animeCamera.m_Lens.Dutch = 1913848805;
					self.LastCamOwnerName = CameraComponentSystem.DebugOwnerName((BattleWorldSnapshot)(battleWorldSnapshot), (targetLogicId));
					Log.Info((string)(ZString.Concat((string)("CameraInfo: SwitchCamera [ Anime ] Start: "), (regID))));
					((CameraComponent)(self)).OverrideAimCamBlendInfo(((cmd.bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)cmd.blendInStyle), (cmd.blendInTime));
					goto IL_078c;
				case 1:
					Log.Warning((string)(ZString.Format((string)("Stop AnimationCamera RegID Not Match {0}!={1}"), (regID), (self.curAnimeRegID))));
					return;
				case 8:
				{
					GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject), (Transform)(((Transform)(((UnityEngine.Component)(self.animeCamera)).transform)).parent));
					((UnityEngine.Object)(((GameObject)(gameObject)).gameObject)).name = (string)(((UnityEngine.Object)(((UnityEngine.Component)(self.animeCamera)).gameObject)).name);
					((Transform)(((GameObject)(gameObject)).transform)).SetSiblingIndex((((Transform)(((UnityEngine.Component)(self.animeCamera)).transform)).GetSiblingIndex()));
					((CameraComponent)(self)).InitNewVCam((GameObject)(gameObject));
					((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					self.temporaryVCames.Add(((UnityEngine.Component)(self.animeCamera)).gameObject);
					self.animeCamera = ((GameObject)(gameObject)).GetComponent<CinemachineVirtualCamera>();
					self.vCams[self.animeCameraIdx] = self.animeCamera;
					goto IL_04c3;
				}
				case 0:
					if (((CinemachineBlend)(((CinemachineBrain)(cinemachineBrain)).ActiveBlend)).IsValid)
					{
						num = 7;
						break;
					}
					goto IL_009b;
				case 17:
					self.animeCamera.m_Lens.NearClipPlane = -1530698754;
					self.animeCamera.m_Lens.FarClipPlane = -1148162845;
					goto IL_014d;
				case 15:
				{
					cinemachineVirtualCamera = ((GameObject)(UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject), (Transform)(((Transform)(((UnityEngine.Component)(self.animeCamera)).transform)).parent)))).GetComponent<CinemachineVirtualCamera>();
					((UnityEngine.Object)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject)).name = (string)(ZString.Format((string)("{0}_blendCut"), (string)(((UnityEngine.Object)(((UnityEngine.Component)(self.animeCamera)).gameObject)).name)));
					((Transform)(((UnityEngine.Component)(cinemachineVirtualCamera)).transform)).SetSiblingIndex((((Transform)(((UnityEngine.Component)(self.animeCamera)).transform)).GetSiblingIndex()));
					((CameraComponent)(self)).InitNewVCam((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject));
					((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject)).transform)).SetPositionAndRotation((((Transform)(((UnityEngine.Component)(self.MainCamera)).transform)).position), (((Transform)(((UnityEngine.Component)(self.MainCamera)).transform)).rotation));
					Quaternion quaternion2 = ((Transform)(((UnityEngine.Component)(self.MainCamera)).transform)).rotation;
					vector = ((Quaternion*)((nint)(&quaternion2)))->eulerAngles;
					ref LensSettings lens = ref cinemachineVirtualCamera.m_Lens;
					if (!(vector.z <= 1281707553))
					{
						reference3 = ref lens;
						num = 4;
					}
					else
					{
						reference3 = ref lens;
						num = 11;
					}
					break;
				}
				case 3:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot5)).InPreBattle)
					{
						num = 9;
						break;
					}
					goto IL_08ee;
				case 10:
					((Transform)(((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).transform)).SetPositionAndRotation((((Transform)(((UnityEngine.Component)(self.MainCamera)).transform)).position), (((Transform)(((UnityEngine.Component)(self.MainCamera)).transform)).rotation));
					self.animeCamera.m_Lens.FieldOfView = ((Camera)(self.MainCamera)).fieldOfView;
					cinemachineBrain = ((UnityEngine.Component)(((CameraComponent)(self)).GetMainCamera())).GetComponent<CinemachineBrain>();
					if (((CinemachineBrain)(cinemachineBrain)).ActiveBlend != null)
					{
						num = 0;
						break;
					}
					goto IL_009b;
				case 27:
					if (bOn != ((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf && bOn)
					{
						num = 30;
						break;
					}
					goto IL_00f2;
				case 14:
				{
					Scene scene2 = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((283517604));
					battleWorldSnapshot3 = BattleWorldView.ReadAny((Scene)(scene2));
					TraceRt.ViewExit();
					goto IL_0ad0;
				}
				case 9:
					self.animeCamera.m_Lens.NearClipPlane = 755033775;
					self.animeCamera.m_Lens.FarClipPlane = 804866813;
					goto IL_014d;
				default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((1674993245), (-516257902))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					regID = cmd.regID;
					bOn = cmd.bOn;
					targetLogicId = cmd.targetLogicId;
					modifiedTargetTransform = cmd.modifiedTargetTransform;
					cruve = cmd.cruve;
					eCameraAnimationType = cmd.type;
					useMidpointLookAtHeight = cmd.useMidpointLookAtHeight;
					midpointYOffset = cmd.midpointYOffset;
					reverseMidpointSide = cmd.reverseMidpointSide;
					if (!bOn && targetLogicId == 0)
					{
						num = 22;
						break;
					}
					if (bOn)
					{
						num = 28;
						break;
					}
					goto IL_074b;
				}
				case 19:
					if (regID != self.curAnimeRegID)
					{
						num = 1;
						break;
					}
					goto IL_08d7;
				case 12:
					if ((UnityEngine.Object)(self.animeCamera) != (UnityEngine.Object)(null))
					{
						num = 29;
						break;
					}
					return;
				case 30:
					self.bAimeDelaySwitchCam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_00f2;
				case 29:
					transform = CameraComponentSystem.GetAnimeCameraTargetTransform((CameraComponent)(self), ((bOn ? ((byte)1) : ((byte)0))) != 0, (targetLogicId), ((modifiedTargetTransform ? ((byte)1) : ((byte)0))) != 0, (ECameraAnimationType)((int)eCameraAnimationType), (BattleWorldSnapshot)(battleWorldSnapshot), ((useMidpointLookAtHeight ? ((byte)1) : ((byte)0))) != 0, (midpointYOffset), ((reverseMidpointSide ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						if (!bOn)
						{
							num = 19;
							break;
						}
						goto IL_08d7;
					}
					return;
				case 4:
					reference2 = ref reference3;
					num2 = ExprUtility.Subtract((vector.z), (1151386240));
					goto IL_0afa;
				case 16:
					self.animeCameraTarget = transform;
					self.CamAnimeCruve = cruve;
					self.animeCameraTime = cmd.cutTime;
					return;
				case 6:
					{
						reference.Dutch = dutch;
						vector.z = 1913848805;
						((Transform)(((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject)).transform)).rotation = (Quaternion.Euler((vector)));
						cinemachineVirtualCamera.m_Lens.FieldOfView = ((Camera)(self.MainCamera)).fieldOfView;
						((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Priority = (ExprUtility.Add((1943620627), (-1943618627)));
						((GameObject)(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((CameraComponent)(self)).OverrideBlendInfo((CinemachineVirtualCamera)(cinemachineVirtualCamera), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805));
						((CameraComponent)(self)).UpdateCameraBrain();
						self.temporaryVCames.Add(((UnityEngine.Component)(cinemachineVirtualCamera)).gameObject);
						goto IL_04c3;
					}
					IL_074b:
					if (targetLogicId != 0)
					{
						num = 25;
						break;
					}
					goto IL_00fd;
					IL_08d7:
					num = 27;
					break;
					IL_0afa:
					dutch = num2;
					reference = ref reference2;
					num = 6;
					break;
					IL_078c:
					num = 16;
					break;
					IL_0ad0:
					battleWorldSnapshot4 = battleWorldSnapshot3;
					num = 24;
					break;
					IL_00f2:
					if (bOn)
					{
						num = 26;
						break;
					}
					goto IL_04cf;
					IL_04c3:
					num = 18;
					break;
					IL_009b:
					num = 13;
					break;
					IL_014d:
					num = 2;
					break;
					IL_00fd:
					num = 12;
					break;
					IL_08ee:
					num = 17;
					break;
					IL_04cf:
					num = (bOn ? 23 : 10);
					break;
				}
			}
		}

		public static void SetAnimationCameraTime(this CameraComponent self, ref int regID, FP time)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (regID == self.curAnimeRegID)
					{
						break;
					}
					return;
				case 0:
					self.animeCameraTime = time;
					return;
				}
				num = 0;
			}
		}

		public static void SetAnimationCameraState(this CameraComponent self, Vector3 pos, Quaternion rot, float fov, Transform target)
		{
			int num = 5;
			Transform transform = default;
			GameObject gameObject = default;
			Transform transform3 = default;
			object obj2 = default;
			while (true)
			{
				Transform transform2;
				object obj;
				switch (num)
				{
				case 2:
					transform2 = transform;
					obj = ((GameObject)(gameObject)).transform;
					goto IL_01b5;
				case 9:
					if ((UnityEngine.Object)(transform3) != (UnityEngine.Object)(obj2))
					{
						num = 4;
						break;
					}
					goto IL_00e5;
				default:
					if ((UnityEngine.Object)(self.animeCamera) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 3:
				{
					Transform animeCameraTarget = self.animeCameraTarget;
					((Transform)(((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).transform)).SetPositionAndRotation((((Transform)(animeCameraTarget)).TransformPoint((pos))), ((((Transform)(animeCameraTarget)).rotation) * (rot)));
					if (fov >= 1913848805)
					{
						num = 8;
						break;
					}
					return;
				}
				case 4:
					((CameraComponent)(self)).UpdateBattleCenter();
					goto IL_00e5;
				case 0:
					if (self.bTrackBattleCenter)
					{
						num = 10;
						break;
					}
					goto IL_00e5;
				case 8:
					self.animeCamera.m_Lens.FieldOfView = fov;
					return;
				case 6:
					if ((UnityEngine.Object)(self.animeCameraTarget) == (UnityEngine.Object)(target))
					{
						num = 0;
						break;
					}
					return;
				case 7:
					transform2 = transform;
					obj = null;
					goto IL_01b5;
				case 1:
					if (((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf)
					{
						num = 6;
						break;
					}
					return;
				case 10:
					{
						GameObject midpointCameraAnchor = self.MidpointCameraAnchor;
						if ((object)midpointCameraAnchor == null)
						{
							gameObject = midpointCameraAnchor;
							transform = target;
							num = 7;
						}
						else
						{
							gameObject = midpointCameraAnchor;
							transform = target;
							num = 2;
						}
						break;
					}
					IL_00e5:
					num = 3;
					break;
					IL_01b5:
					obj2 = obj;
					transform3 = transform2;
					num = 9;
					break;
				}
			}
		}

		private unsafe static void ApplyLogicTransformToView(CameraComponent self, int logicId, BattleWorldSnapshot snapshot)
		{
			if (logicId == 0)
			{
				return;
			}
			int num = 1;
			UnitView unitView2 = default;
			int num2 = default;
			GameObjectComponent gameObjectComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
				{
					UnitView unitView = UnitViewRegistry.ViewOf((logicId));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 2;
					}
					else
					{
						unitView2 = unitView;
						num = 5;
					}
					break;
				}
				default:
					if (!FakeViewComponentSystem.IsFakeView((Scene)(((Entity)(self)).CurrentScene())))
					{
						num = 0;
						break;
					}
					return;
				case 4:
					if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out *(int*)((UIntPtr)(&num2))))
					{
						num = 3;
						break;
					}
					return;
				case 5:
					obj = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					goto IL_00d5;
				case 6:
					gameObjectComponent = (GameObjectComponent)obj2;
					if (gameObjectComponent != null && snapshot != null)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					obj = null;
					goto IL_00d5;
				case 3:
					{
						ref BattleWorldUnit reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
						((GameObjectComponent)(gameObjectComponent)).SetPosition(((reference.Position).ToVector3()));
						((GameObjectComponent)(gameObjectComponent)).SetRotation(((reference.Rotation).ToQuaternion()));
						return;
					}
					IL_00d5:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		private unsafe static Transform GetAnimeCameraTargetTransform(this CameraComponent self, bool bOn, int targetLogicId, bool modifiedTargetTransform, ECameraAnimationType type, BattleWorldSnapshot snapshot, bool useMidpointLookAtHeight, float midpointYOffset, bool reverseMidpointSide, bool subCamera = false)
		{
			int num = 22;
			ref GameObject reference4 = default;
			ref GameObject reference = default;
			EEntityType eEntityType = default;
			int num2 = default;
			GameObject gameObject2 = default;
			Transform transform = default;
			bool flag = default;
			int num3 = default;
			GameObject gameObject = default;
			int num6 = default;
			UnitView unitView = default;
			GameObject gameObject3 = default;
			while (true)
			{
				int num4;
				ref GameObject reference2;
				int num5;
				switch (num)
				{
				case 18:
					num4 = 0;
					goto IL_0426;
				case 14:
					reference4 = ref reference;
					num = (bOn ? 10 : 5);
					continue;
				case 23:
					eEntityType = result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).Type;
					goto IL_0290;
				case 12:
				{
					ref BattleWorldUnit reference3 = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					gameObject2 = CameraComponentSystem.MemberGo((targetLogicId));
					((Transform)(transform)).SetPositionAndRotation(((reference3.Position).ToVector3()), ((reference3.Rotation).ToQuaternion()));
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				}
				case 21:
					reference2 = ref self.MidpointCameraAnchor;
					goto IL_03fc;
				case 13:
					if ((type == (ECameraAnimationType)(0)) | modifiedTargetTransform)
					{
						num = 24;
						continue;
					}
					goto IL_0133;
				case 16:
					if (bOn & modifiedTargetTransform & flag)
					{
						num = 12;
						continue;
					}
					break;
				case 24:
					((CameraComponent)(self)).UpdateBattleCenter();
					goto IL_0133;
				case 0:
					flag = (byte)num3 != 0;
					num = (flag ? 23 : 17);
					continue;
				case 8:
					CameraComponentSystem.ApplyLogicTransformToView((CameraComponent)(self), (targetLogicId), (BattleWorldSnapshot)(snapshot));
					goto IL_007b;
				case 19:
					return ((GameObject)(gameObject)).transform;
				case 7:
					eEntityType = (EEntityType)num6;
					goto IL_0290;
				case 9:
					num4 = (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((targetLogicId), out *(int*)((UIntPtr)(&num2))) ? 1 : 0);
					goto IL_0426;
				case 17:
					unitView = UnitViewRegistry.ViewOf((targetLogicId));
					num = ((unitView != null) ? 3 : 15);
					continue;
				case 20:
					self.bTrackBattleCenter = (byte)(1) != 0;
					break;
				case 6:
					gameObject3 = CameraComponentSystem.MemberGo((targetLogicId));
					if ((UnityEngine.Object)(gameObject3) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					((Transform)(transform)).localScale = (((Transform)(((GameObject)(gameObject2)).transform)).localScale);
					break;
				case 3:
					num5 = (int)((UnitView)(unitView)).Type;
					goto IL_0434;
				case 5:
				{
					GameObject obj = reference4;
					if ((object)obj == null)
					{
						gameObject = obj;
						num = 1;
					}
					else
					{
						gameObject = obj;
						num = 19;
					}
					continue;
				}
				default:
					if (type == (ECameraAnimationType)2)
					{
						if (subCamera)
						{
							reference2 = ref self.SubMidpointCameraAnchor;
							goto IL_03fc;
						}
						num = 21;
						continue;
					}
					num = 11;
					continue;
				case 1:
					return null;
				case 10:
					return CameraComponentSystem.SetMidpointCameraAnchor(ref reference4, (BattleWorldSnapshot)(snapshot), ((useMidpointLookAtHeight ? ((byte)1) : ((byte)0))) != 0, (midpointYOffset), ((reverseMidpointSide ? ((byte)1) : ((byte)0))) != 0);
				case 4:
					transform = ((GameObject)(gameObject3)).transform;
					break;
				case 15:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0434;
				case 11:
					transform = ((GameObject)(self.SceneCameraAnimaGo)).transform;
					num2 = -1;
					num = ((snapshot != null && targetLogicId != 0) ? 9 : 18);
					continue;
				case 25:
					{
						if (eEntityType != (EEntityType)(4))
						{
							if (bOn)
							{
								num = 8;
								continue;
							}
							goto IL_007b;
						}
						if (bOn)
						{
							num = 13;
							continue;
						}
						break;
					}
					IL_007b:
					num = ((type != ECameraAnimationType.Character) ? 16 : 6);
					continue;
					IL_03fc:
					reference = ref reference2;
					num = 14;
					continue;
					IL_0426:
					num3 = num4;
					num = 0;
					continue;
					IL_0290:
					num = 25;
					continue;
					IL_0434:
					num6 = num5;
					num = 7;
					continue;
					IL_0133:
					if (type == ECameraAnimationType.Character)
					{
						num = 20;
						continue;
					}
					break;
				}
				break;
			}
			return transform;
		}

		private unsafe static Transform SetMidpointCameraAnchor(ref GameObject anchor, BattleWorldSnapshot snapshot, bool useLookAtHeight, float yOffset, bool reverseSide)
		{
			int num = 2;
			Quaternion quaternion2 = default;
			ref Vector3 reference3 = default;
			float y = default;
			Vector3 vector4 = default;
			Vector3 vector3 = default;
			Vector3 vector2 = default;
			ref Vector3 reference = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			Quaternion quaternion4 = default;
			Vector3 vector = default;
			while (true)
			{
				ref Vector3 reference2;
				float num6;
				Quaternion quaternion3;
				switch (num)
				{
				case 12:
					quaternion2 = (quaternion2) * (Quaternion.Euler((1913848805), (1281707553), (1913848805)));
					goto IL_009a;
				case 10:
					reference3.y = y;
					vector4 = (vector3) - (vector2);
					vector4.y = 1913848805;
					num = ((!(((Vector3*)((nint)(&vector4)))->sqrMagnitude > -1114971619)) ? 5 : 7);
					break;
				case 1:
					reference2 = ref reference;
					num6 = yOffset;
					goto IL_025b;
				case 3:
					num2 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((num3));
					num4 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((num5));
					if (CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(snapshot), (num2), out *(Vector3*)((UIntPtr)(&vector2))))
					{
						num = 0;
						break;
					}
					goto IL_01ec;
				default:
					if (!CameraComponentSystem.TryCameraTeams((BattleWorldSnapshot)(snapshot), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num5))))
					{
						return null;
					}
					num = 3;
					break;
				case 5:
					quaternion3 = Quaternion.identity;
					goto IL_026b;
				case 13:
					quaternion2 = quaternion4;
					if (reverseSide)
					{
						num = 12;
						break;
					}
					goto IL_009a;
				case 8:
					if ((UnityEngine.Object)(anchor) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0054;
				case 0:
					if (!CameraComponentSystem.TryUnitPos((BattleWorldSnapshot)(snapshot), (num4), out *(Vector3*)((UIntPtr)(&vector3))))
					{
						goto IL_01ec;
					}
					num = 6;
					break;
				case 4:
					reference2 = ref reference;
					num6 = (CameraComponentSystem.GetCameraLookAtHeight((num2), (vector2.y)) + CameraComponentSystem.GetCameraLookAtHeight((num4), (vector3.y))) * 1671585825;
					goto IL_025b;
				case 7:
					quaternion3 = Quaternion.LookRotation((vector4));
					goto IL_026b;
				case 6:
					vector = ((vector2) + (vector3)) * (1671585825);
					if (!useLookAtHeight)
					{
						reference = ref vector;
						num = 1;
					}
					else
					{
						reference = ref vector;
						num = 4;
					}
					break;
				case 9:
					anchor = new GameObject("MidpointCameraAnchor");
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(anchor));
					goto IL_0054;
				case 11:
					{
						((Transform)(((GameObject)(anchor)).transform)).SetPositionAndRotation((vector), (quaternion2));
						return ((GameObject)(anchor)).transform;
					}
					IL_009a:
					num = 8;
					break;
					IL_01ec:
					return null;
					IL_0054:
					num = 11;
					break;
					IL_025b:
					y = num6;
					reference3 = ref reference2;
					num = 10;
					break;
					IL_026b:
					quaternion4 = quaternion3;
					num = 13;
					break;
				}
			}
		}

		private static float GetCameraLookAtHeight(int logicId, float fallbackHeight)
		{
			int num = 2;
			Transform transform2 = default;
			GameObjectComponent gameObjectComponent = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((Transform)(transform2)).position.y;
				case 0:
					transform2 = ((GameObject)(((GameObjectComponent)(gameObjectComponent)).GameObject_View)).transform;
					transform = ((GameObject)(((GameObjectComponent)(gameObjectComponent)).CamLookRoot)).transform;
					num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 3 : 1);
					continue;
				case 1:
					return ((Transform)(transform)).position.y;
				}
				gameObjectComponent = CameraComponentSystem.MemberGoComp((logicId));
				if (gameObjectComponent != null)
				{
					num = 0;
					continue;
				}
				return fallbackHeight;
			}
		}

		private static bool IsAnimeCamera(this CameraComponent self, CinemachineVirtualCamera camera)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (UnityEngine.Object)(camera) == (UnityEngine.Object)(self.subAnimeCamera);
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((!(UnityEngine.Object)(camera) == (UnityEngine.Object)(self.animeCamera)) ? 0 : 2);
			}
		}

		private static bool TryCameraTeams(BattleWorldSnapshot snapshot, out int myTeamId, out int otherTeamId)
		{
			int num = 4;
			int num2 = default;
			int teamId = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((num2 >= ((BattleWorldSnapshot)(snapshot)).TeamCount) ? 6 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					teamId = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2)).TeamId;
					if (teamId != 0)
					{
						num = 9;
						break;
					}
					goto IL_0095;
				case 1:
					myTeamId = ((BattleWorldSnapshot)(snapshot)).MyTeamId;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008a;
				default:
					myTeamId = 0;
					otherTeamId = ExprUtility.Multiply((-1691519837), (0));
					if (snapshot != null)
					{
						num = 5;
						break;
					}
					goto IL_0107;
				case 7:
					otherTeamId = teamId;
					goto IL_0095;
				case 5:
					if (((BattleWorldSnapshot)(snapshot)).MyTeamId != 0)
					{
						num = 1;
						break;
					}
					goto IL_0107;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_008a;
				case 9:
					if (teamId != myTeamId)
					{
						num = 7;
						break;
					}
					goto IL_0095;
				case 6:
					{
						return (uint)otherTeamId > (uint)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0095:
					num = 3;
					break;
					IL_0107:
					num = 2;
					break;
					IL_008a:
					num = 8;
					break;
				}
			}
		}

		private static int ExecutantIndex(BattleWorldSnapshot snapshot)
		{
			if (snapshot != null)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((((BattleWorldSnapshot)(snapshot)).ExecutantTeamId));
					}
					if (((BattleWorldSnapshot)(snapshot)).ExecutantTeamId != 0)
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return -1;
		}

		private unsafe static bool TryUnitPos(BattleWorldSnapshot snapshot, int logicId, out Vector3 pos)
		{
			int num2 = default;
						goto __obf_state_130_default;
			__obf_state_130_1:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_130_default:
				pos = default;
				if (snapshot != null && logicId != 0)
				{
					goto __obf_state_130_2;
				}
				goto IL_0069;
			__obf_state_130_2:
				if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out *(int*)((UIntPtr)(&num2))))
				{
					goto __obf_state_130_3;
				}
				goto IL_0069;
			__obf_state_130_3:
				{
					pos = (result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).Position).ToVector3();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0069:
				goto __obf_state_130_1;


		}

		private static bool IsCameraValidInChapter(BattleWorldSnapshot snapshot, int[] spChapterList)
		{
			int num;
			if (snapshot != null)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00bb;
			IL_00bb:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 < spChapterList.Length) ? 4 : 6);
					continue;
				case 7:
					return (byte)(0) != 0;
				case 3:
					num3 = ((BattleWorldSnapshot)(snapshot)).CurSpChapterId;
					num2 = 0;
					goto IL_00f6;
				case 5:
					num2 += 1;
					goto IL_00f6;
				case 4:
					num = ((spChapterList[num2] == num3) ? 7 : 5);
					continue;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00f6:
					num = 2;
					continue;
				}
				if (((BattleWorldSnapshot)(snapshot)).CurSpChapterId != -1 && spChapterList != null)
				{
					num = 3;
					continue;
				}
				break;
			}
			goto IL_00bb;
		}

		private static GameObjectComponent MemberGoComp(int logicId)
		{
			int num = 2;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return ((Entity)(unitView)).GetComponent<GameObjectComponent>();
				}
				UnitView unitView2 = UnitViewRegistry.ViewOf((logicId));
				if (unitView2 == null)
				{
					unitView = unitView2;
					num = 1;
				}
				else
				{
					unitView = unitView2;
					num = 0;
				}
			}
		}

		private static GameObject MemberGo(int logicId)
		{
			int num = 4;
			UnitView unitView2 = default;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 3;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 0;
					}
					break;
				}
				case 3:
					return null;
				case 1:
					return null;
				default:
				{
					UnitView unitView = UnitViewRegistry.ViewOf((logicId));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 1;
					}
					else
					{
						unitView2 = unitView;
						num = 2;
					}
					break;
				}
				case 0:
					return ((GameObjectComponent)(gameObjectComponent)).GameObject_View;
				}
			}
		}

		private unsafe static void BindTeamLookAt(CameraComponent self, BattleWorldSnapshot snapshot, int teamId, int lookTeamId)
		{
			int num = 13;
			int num3 = default;
			BattleWorldTeam battleWorldTeam = default;
			int num2 = default;
			CharacterCameraComponent characterCameraComponent = default;
			UnitView unitView3 = default;
			GameObjectComponent gameObjectComponent = default;
			int num4 = default;
			object obj4 = default;
			object obj3 = default;
			UnitView unitView = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 7:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0118;
				case 10:
					if (num3 >= battleWorldTeam.MemberCount)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					num3 = 0;
					goto IL_0118;
				case 0:
					((CharacterCameraComponent)(characterCameraComponent)).InitCamera((UnitView)(unitView3));
					goto IL_006e;
				case 6:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView3)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 12;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 11;
					}
					continue;
				}
				case 14:
					self.bSetTargetFail = (uint)num4 > (uint)(0);
					return;
				case 2:
					characterCameraComponent = (CharacterCameraComponent)obj4;
					if (characterCameraComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_006e;
				case 4:
					if ((UnityEngine.Object)(obj3) == (UnityEngine.Object)(null))
					{
						goto IL_0144;
					}
					num = 8;
					continue;
				case 11:
					obj = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_021a;
				default:
					num4 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((lookTeamId));
					unitView3 = UnitViewRegistry.ViewOf((num4));
					if (unitView3 != null)
					{
						num = 6;
						continue;
					}
					goto IL_0144;
				case 3:
				{
					UnitView unitView2 = UnitViewRegistry.ViewOf((((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num3))));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 9;
					}
					else
					{
						unitView = unitView2;
						num = 5;
					}
					continue;
				}
				case 5:
					obj2 = ((Entity)(unitView)).GetComponent<CharacterCameraComponent>();
					break;
				case 8:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					if (num2 < 0)
					{
						return;
					}
					num = 1;
					continue;
				case 9:
					obj2 = null;
					break;
				case 12:
					{
						obj = null;
						goto IL_021a;
					}
					IL_0118:
					num = 10;
					continue;
					IL_006e:
					num = 7;
					continue;
					IL_021a:
					obj3 = obj;
					num = 4;
					continue;
					IL_0144:
					num = 14;
					continue;
				}
				obj4 = obj2;
				num = 2;
			}
		}

		private unsafe static void BindLookAtPair(CameraComponent self, BattleWorldSnapshot snapshot)
		{
			int num = 4;
			int num5 = default;
			int num2 = default;
			int num6 = default;
			int num3 = default;
			GameObjectComponent gameObjectComponent = default;
			GameObjectComponent gameObjectComponent2 = default;
			CameraComponent cameraComponent3 = default;
			CameraComponent cameraComponent = default;
			int bSetTargetFail = default;
			while (true)
			{
				CameraComponent cameraComponent2;
				int num4;
				switch (num)
				{
				case 6:
					num5 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((num2));
					num6 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((num3));
					gameObjectComponent = CameraComponentSystem.MemberGoComp((num5));
					gameObjectComponent2 = CameraComponentSystem.MemberGoComp((num6));
					num = ((gameObjectComponent == null || gameObjectComponent2 == null) ? 2 : 3);
					break;
				case 0:
					cameraComponent2 = cameraComponent3;
					num4 = 0;
					goto IL_010c;
				case 1:
					cameraComponent2 = cameraComponent3;
					num4 = (((uint)num6 > (uint)ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_010c;
				case 2:
					if (num5 != 0)
					{
						cameraComponent3 = self;
						num = 1;
					}
					else
					{
						cameraComponent3 = self;
						num = 0;
					}
					break;
				default:
					if (!CameraComponentSystem.TryCameraTeams((BattleWorldSnapshot)(snapshot), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3))))
					{
						return;
					}
					num = 6;
					break;
				case 5:
					cameraComponent.bSetTargetFail = (byte)bSetTargetFail != 0;
					return;
				case 3:
					{
						((CameraComponent)(self)).SetLookAtTarget((GameObjectComponent)(gameObjectComponent), (GameObjectComponent)(gameObjectComponent2));
						return;
					}
					IL_010c:
					bSetTargetFail = num4;
					cameraComponent = cameraComponent2;
					num = 5;
					break;
				}
			}
		}

		private static void RefreshMemberCamera(this CameraComponent self, int logicId)
		{
			int num = 0;
			UnitView unitView = default;
			CharacterCameraComponent characterCameraComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = ((Entity)(unitView)).GetComponent<CharacterCameraComponent>();
					goto IL_007a;
				case 3:
					obj2 = null;
					goto IL_007a;
				case 2:
					((CharacterCameraComponent)(characterCameraComponent)).FreashTargetGroup();
					return;
				case 1:
					{
						characterCameraComponent = (CharacterCameraComponent)obj;
						if (characterCameraComponent != null)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_007a:
					obj = obj2;
					num = 1;
					continue;
				}
				UnitView unitView2 = UnitViewRegistry.ViewOf((logicId));
				if (unitView2 == null)
				{
					unitView = unitView2;
					num = 3;
				}
				else
				{
					unitView = unitView2;
					num = 4;
				}
			}
		}

		private unsafe static string DebugOwnerName(BattleWorldSnapshot snapshot, int logicId)
		{
			if (snapshot != null && logicId != 0)
			{
				int num = 2;
				string text = default;
				object obj = default;
				CUnit cUnit = default;
				ref BattleWorldUnit reference = default;
				int num2 = default;
				while (true)
				{
					string text2;
					switch (num)
					{
					case 4:
						text = (string)obj;
						goto IL_0057;
					case 0:
						cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((reference.ConfigId));
						if (cUnit != null)
						{
							num = 5;
							continue;
						}
						text2 = "";
						goto IL_010b;
					case 3:
						reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
						num = ((reference.Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411))) ? 0 : 6);
						continue;
					case 5:
						text2 = ((CUnit)(cUnit)).Name;
						goto IL_010b;
					case 6:
						text = "导演";
						goto IL_0057;
					case 1:
						{
							return ZString.Concat((logicId), (string)(" - "), (string)(text));
						}
						IL_010b:
						obj = text2;
						num = 4;
						continue;
						IL_0057:
						num = 1;
						continue;
					}
					if (!((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out *(int*)((UIntPtr)(&num2))))
					{
						break;
					}
					num = 3;
				}
			}
			return "Nan";
		}

		private unsafe static bool AllowAnimeTarget(this CameraComponent self, int logicId, BattleWorldSnapshot snapshot)
		{
			int num;
			if (logicId != 0 && snapshot != null)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_01d3;
			IL_000c:
			ref BattleWorldUnit reference = default;
			int num6 = default;
			int viewForceIdx = default;
			int memberIndex = default;
			ref BattleWorldTeam reference2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num6));
					if (reference.TeamId == 0)
					{
						num = 11;
						continue;
					}
					num5 = reference.TeamId;
					goto IL_01f3;
				case 5:
					if (viewForceIdx != memberIndex)
					{
						goto IL_00ad;
					}
					goto IL_0137;
				case 6:
					return (byte)(1) != 0;
				case 4:
					viewForceIdx = reference2.ViewForceIdx;
					memberIndex = reference.MemberIndex;
					if (viewForceIdx != -1 || memberIndex == 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ad;
				case 1:
					return (byte)(0) != 0;
				case 2:
					reference2 = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num4));
					num = ((reference2.State != ETeamState.View) ? 9 : 4);
					continue;
				case 11:
					num5 = reference.Group;
					goto IL_01f3;
				case 12:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					if (viewForceIdx != -1)
					{
						num = 5;
						continue;
					}
					goto IL_0137;
				case 10:
				{
					int num2 = num3;
					num4 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((num2));
					num = ((num4 < 0) ? 6 : 2);
					continue;
				}
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_00ad:
					num = 1;
					continue;
					IL_0137:
					num = 8;
					continue;
					IL_01f3:
					num3 = num5;
					num = 10;
					continue;
				}
				if (!((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out *(int*)((UIntPtr)(&num6))))
				{
					break;
				}
				num = 0;
			}
			goto IL_01d3;
			IL_01d3:
			num = 12;
			goto IL_000c;
		}

		private static bool IsEnemyMember(this CameraComponent self, int logicId)
		{
			object obj;
			if (logicId == 0)
			{
				obj = null;
				goto IL_005e;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			switch (num)
			{
			case 0:
			{
				BattleWorldSnapshot battleWorldSnapshot = (BattleWorldSnapshot)obj2;
				return CameraComponentSystem.IsEnemyMember((CameraComponent)(self), (logicId), (BattleWorldSnapshot)(battleWorldSnapshot));
			}
			}
			Scene scene = ((Entity)(self)).CurrentScene();
			TraceRt.ViewEnter((137658059));
			obj = BattleWorldView.ReadAny((Scene)(scene));
			TraceRt.ViewExit();
			goto IL_005e;
			IL_005e:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		private unsafe static bool IsEnemyMember(this CameraComponent self, int logicId, BattleWorldSnapshot snapshot)
		{
			int num;
			if (logicId != 0 && snapshot != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004c;
			IL_0008:
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return CameraComponentSystem.TeamHasMember((BattleWorldSnapshot)(snapshot), (num2), (logicId));
				}
				if (CameraComponentSystem.TryCameraTeams((BattleWorldSnapshot)(snapshot), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2))))
				{
					num = 0;
					continue;
				}
				break;
			}
			goto IL_004c;
			IL_004c:
			num = 1;
			goto IL_0008;
		}

		private unsafe static bool TeamHasMember(BattleWorldSnapshot snapshot, int teamId, int logicId)
		{
			int num = 7;
			BattleWorldTeam battleWorldTeam = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					num3 = 0;
					goto IL_0041;
				case 0:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num3 += 1;
					goto IL_0041;
				case 5:
					num = ((num3 < battleWorldTeam.MemberCount) ? 1 : 3);
					break;
				case 1:
					num = ((((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num3)) == logicId) ? 0 : 2);
					break;
				default:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 < 0 || logicId == 0) ? 6 : 4);
					break;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0041:
					num = 5;
					break;
				}
			}
		}

		private unsafe static bool TryMainMemberGos(this CameraComponent self, out GameObject myGo, out GameObject otherGo)
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_131_default;
			__obf_state_131_3:
				if (CameraComponentSystem.TryCameraTeams((BattleWorldSnapshot)(battleWorldSnapshot), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3))))
				{
					goto __obf_state_131_0;
				}
				goto IL_00c8;
			__obf_state_131_default:
				{
					myGo = null;
					otherGo = null;
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((255848885));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_131_3;
					}
					goto IL_00c8;
				}
			__obf_state_131_0:
				myGo = CameraComponentSystem.MemberGo((((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((num2))));
				otherGo = CameraComponentSystem.MemberGo((((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((num3))));
				return (byte)(1) != 0;
			__obf_state_131_2:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_00c8:
				goto __obf_state_131_2;


		}

		public static bool IsPvpOpening(this CameraComponent self)
		{
			return self._isPvpOpening;
		}

		public unsafe static void SwitchToPvpOpeningMode(this CameraComponent self)
		{
			List<Camera> list = default;
			Camera camera = default;
			Camera uICamera = default;
			GameObject gameObject = default;
			CinemachineVirtualCamera subAnimeCamera = default;
			GameObject gameObject2 = default;
			int num3 = default;
			int num2 = default;
			CinemachineVirtualCamera animeCamera = default;
			Camera camera2 = default;
						goto __obf_state_132_default;
			__obf_state_132_11:
				list = ((UniversalAdditionalCameraData)(((Camera)(camera)).GetUniversalAdditionalCameraData())).cameraStack;
				if (!list.Contains(uICamera))
				{
					goto __obf_state_132_0;
				}
				goto IL_03c6;
			__obf_state_132_0:
				list.Add(uICamera);
				goto IL_03c6;
			__obf_state_132_4:
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_132_14;
				}
				goto IL_0347;
			__obf_state_132_1:
				if ((UnityEngine.Object)(subAnimeCamera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_132_5;
			__obf_state_132_5:
				((GameObject)(((UnityEngine.Component)(camera)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				uICamera = YIUIFramework.Singleton<PanelMgr>.Inst.UICamera;
				if ((UnityEngine.Object)(uICamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_132_11;
				}
				goto IL_03c6;
			__obf_state_132_10:
				CameraComponentSystem.SetLayerRecursively((CameraComponent)(self), (GameObject)(gameObject2), (num3));
				goto IL_03a1;
			__obf_state_132_9:
				if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_132_10;
				}
				goto IL_03a1;
			__obf_state_132_14:
				CameraComponentSystem.SetLayerRecursively((CameraComponent)(self), (GameObject)(gameObject), (num2));
				goto IL_0347;
			__obf_state_132_6:
				animeCamera = self.animeCamera;
				subAnimeCamera = self.subAnimeCamera;
				if (!(UnityEngine.Object)(animeCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_132_1;
				}
				return;
			__obf_state_132_12:
				{
					((Camera)(camera2)).rect = (new Rect(1913848805, 1913848805, 1671585825, 1908845755));
					((Camera)(camera)).rect = (new Rect(1671585825, 1913848805, 1908845755, 1908845755));
					self._originMainCameraMask = ((Camera)(camera2)).cullingMask;
					self._originAnimeCameraLayer = ((GameObject)(((UnityEngine.Component)(animeCamera)).gameObject)).layer;
					num2 = LayerMask.NameToLayer((string)("Player"));
					num3 = LayerMask.NameToLayer((string)("Npc"));
					Camera camera3 = camera2;
					((Camera)(camera3)).cullingMask = (((Camera)(camera3)).cullingMask & ~(ExprUtility.Xor((-2097817526), (-2097817525)) << (num3 & ExprUtility.Add((-883016648), (883016679)))));
					Camera camera4 = camera;
					((Camera)(camera4)).cullingMask = (((Camera)(camera4)).cullingMask & ~ExprUtility.Or(((1) << (num2 & ExprUtility.Add((-883016648), (883016679)))), (ExprUtility.Xor((-2097817526), (-2097817525)) << (LayerMask.NameToLayer((string)("Weapon")) & (31)))));
					((GameObject)(((UnityEngine.Component)(animeCamera)).gameObject)).layer = (num2);
					((GameObject)(((UnityEngine.Component)(subAnimeCamera)).gameObject)).layer = (num3);
					self.PvpLayerCache.Clear();
					if (CameraComponentSystem.TryMainMemberGos((CameraComponent)(self), out *(GameObject*)((UIntPtr)(&gameObject)), out *(GameObject*)((UIntPtr)(&gameObject2))))
					{
						goto __obf_state_132_4;
					}
					goto IL_03a1;
				}
			__obf_state_132_7:
				if (!self._isPvpOpening)
				{
					goto __obf_state_132_2;
				}
				return;
			__obf_state_132_2:
				camera2 = ((CameraComponent)(self)).GetMainCamera();
				camera = ((CameraComponent)(self)).GetSubCamera();
				if (!(UnityEngine.Object)(camera2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_132_8;
				}
				return;
			__obf_state_132_8:
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_132_6;
			__obf_state_132_default:
				if (((Entity)(self)).GetComponent<ShowcaseCameraComponent>() == null)
				{
					goto __obf_state_132_7;
				}
				return;
			__obf_state_132_13:
				{
					((RenderManager)(RenderManager.Instance)).EnablePvpPlanarReflections((((byte)(0))) != 0);
					self._isPvpOpening = (byte)(1) != 0;
					return;
				}
			IL_03c6:
				goto __obf_state_132_12;
			IL_0347:
				goto __obf_state_132_9;
			IL_03a1:
				goto __obf_state_132_13;


		}

		public unsafe static void SwitchToDefaultMode(this CameraComponent self)
		{
			Camera camera2 = default;
			Camera camera = default;
			GameObject gameObject2 = default;
			CinemachineVirtualCamera subAnimeCamera = default;
			CinemachineVirtualCamera animeCamera = default;
			GameObject gameObject = default;
			Camera uICamera = default;
						goto __obf_state_133_default;
			__obf_state_133_default:
				if (!self._isPvpOpening)
				{
					return;
				}
				goto __obf_state_133_6;
			__obf_state_133_6:
				camera2 = ((CameraComponent)(self)).GetMainCamera();
				camera = ((CameraComponent)(self)).GetSubCamera();
				if (!(UnityEngine.Object)(camera2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_133_5;
				}
				return;
			__obf_state_133_4:
				if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_133_9;
				}
				goto IL_0179;
			__obf_state_133_0:
				((GameObject)(((UnityEngine.Component)(camera)).gameObject)).Active((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(subAnimeCamera)).gameObject)).Active((((byte)(0))) != 0);
				((Camera)(camera2)).rect = (new Rect(1913848805, 1913848805, 1908845755, 1908845755));
				((Camera)(camera2)).cullingMask = (self._originMainCameraMask);
				((GameObject)(((UnityEngine.Component)(animeCamera)).gameObject)).layer = (self._originAnimeCameraLayer);
				if (CameraComponentSystem.TryMainMemberGos((CameraComponent)(self), out *(GameObject*)((UIntPtr)(&gameObject2)), out *(GameObject*)((UIntPtr)(&gameObject))))
				{
					goto __obf_state_133_4;
				}
				goto IL_0249;
			__obf_state_133_9:
				CameraComponentSystem.RevertLayerRecursively((CameraComponent)(self), (GameObject)(gameObject2));
				goto IL_0179;
			__obf_state_133_8:
				animeCamera = self.animeCamera;
				subAnimeCamera = self.subAnimeCamera;
				if (!(UnityEngine.Object)(animeCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_133_1;
				}
				return;
			__obf_state_133_5:
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_133_8;
			__obf_state_133_1:
				if (!(UnityEngine.Object)(subAnimeCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_133_11;
				}
				return;
			__obf_state_133_11:
				uICamera = YIUIFramework.Singleton<PanelMgr>.Inst.UICamera;
				if ((UnityEngine.Object)(uICamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_133_7;
				}
				goto IL_021d;
			__obf_state_133_3:
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_133_10;
				}
				goto IL_0249;
			__obf_state_133_10:
				CameraComponentSystem.RevertLayerRecursively((CameraComponent)(self), (GameObject)(gameObject));
				goto IL_0249;
			__obf_state_133_7:
				((UniversalAdditionalCameraData)(((Camera)(camera)).GetUniversalAdditionalCameraData())).cameraStack.Remove(uICamera);
				goto IL_021d;
			__obf_state_133_2:
				{
					self.PvpLayerCache.Clear();
					((RenderManager)(RenderManager.Instance)).EnablePvpPlanarReflections((((byte)(1))) != 0);
					((ETTask)(BattleScriptComponentViewSystem.ShowBattleUIPanel((Scene)(((Entity)(self)).ClientScene())))).Coroutine();
					self._isPvpOpening = (byte)(0) != 0;
					return;
				}
			IL_0249:
				goto __obf_state_133_2;
			IL_021d:
				goto __obf_state_133_0;
			IL_0179:
				goto __obf_state_133_3;


		}

		public static bool IsShowcaseAnimeCamReady(this CameraComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((GameObject)(((UnityEngine.Component)(self.animeCamera)).gameObject)).activeSelf;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((UnityEngine.Object)(self.animeCamera) != (UnityEngine.Object)(null) ? 1 : 0);
			}
		}

		public static void ForceCompleteCameraBlend(this CameraComponent self)
		{
			int num = 1;
			CinemachineBrain cinemachineBrain = default;
			Camera camera = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					((CinemachineBrain)(cinemachineBrain)).ActiveBlend.TimeInBlend = ((CinemachineBrain)(cinemachineBrain)).ActiveBlend.Duration;
					((CinemachineBrain)(cinemachineBrain)).ForceEndBlend();
					return;
				default:
					camera = ((CameraComponent)(self)).GetMainCamera();
					if (!(UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_00f3;
					}
					num = 0;
					break;
				case 3:
					cinemachineBrain = (CinemachineBrain)obj2;
					if ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 4:
					if (!((CinemachineBlend)(((CinemachineBrain)(cinemachineBrain)).ActiveBlend)).IsComplete)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					obj = ((UnityEngine.Component)(camera)).GetComponent<CinemachineBrain>();
					goto IL_00f3;
				case 5:
					{
						if (((CinemachineBrain)(cinemachineBrain)).ActiveBlend != null)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_00f3:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private static void SetLayerRecursively(this CameraComponent self, GameObject go, int layer)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= ((Transform)(((GameObject)(go)).transform)).childCount)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					CameraComponentSystem.SetLayerRecursively((CameraComponent)(self), (GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(go)).transform)).GetChild((num2)))).gameObject), (layer));
					num2 += 1;
					break;
				default:
					self.PvpLayerCache[((UnityEngine.Object)(go)).GetInstanceID()] = ((GameObject)(go)).layer;
					((GameObject)(go)).layer = (layer);
					num2 = 0;
					break;
				}
				num = 2;
			}
		}

		private static void RevertLayerRecursively(this CameraComponent self, GameObject go)
		{
			int num2 = default;
			int value = default;
						goto __obf_state_134_default;
			__obf_state_134_4:
				num2 = 0;
				goto IL_0022;
			__obf_state_134_2:
				CameraComponentSystem.RevertLayerRecursively((CameraComponent)(self), (GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(go)).transform)).GetChild((num2)))).gameObject));
				num2 += 1;
				goto IL_0022;
			__obf_state_134_default:
				if (self.PvpLayerCache.TryGetValue(((UnityEngine.Object)(go)).GetInstanceID(), out value))
				{
					goto __obf_state_134_3;
				}
				goto IL_002a;
			__obf_state_134_3:
				((GameObject)(go)).layer = (value);
				goto IL_002a;
			__obf_state_134_1:
				{
					if (num2 >= ((Transform)(((GameObject)(go)).transform)).childCount)
					{
						return;
					}
					goto __obf_state_134_2;
				}
			IL_0022:
				goto __obf_state_134_1;
			IL_002a:
				goto __obf_state_134_4;


		}

		private static void EnableSubCameraUpdate(this CameraComponent self, bool bEnable)
		{
			int num = 2;
			CinemachineBrain cinemachineBrain = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cinemachineBrain.m_UpdateMethod = (CinemachineBrain.UpdateMethod)3;
					return;
				default:
					cinemachineBrain = ((UnityEngine.Component)(((CameraComponent)(self)).GetSubCamera())).GetComponent<CinemachineBrain>();
					num = ((!bEnable) ? 1 : 0);
					break;
				case 0:
					cinemachineBrain.m_UpdateMethod = (CinemachineBrain.UpdateMethod)2;
					return;
				}
			}
		}

		public static void OverridePvpAimCamBlendInfo(this CameraComponent self, int targetId, bool bChangeBlendIn, CinemachineBlendDefinition.Style blendStyle, float blendTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					CameraComponentSystem.OverrideSubAimCamBlendInfo((CameraComponent)(self), ((bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)blendStyle), (blendTime));
					return;
				default:
					num = ((!CameraComponentSystem.IsEnemyMember((CameraComponent)(self), (targetId))) ? 3 : 2);
					break;
				case 2:
					if (self._isPvpOpening)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((CameraComponent)(self)).OverrideAimCamBlendInfo(((bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)blendStyle), (blendTime));
					return;
				}
			}
		}

		public static void SetPvpAnimationCamera(this CameraComponent self, ref int regID, bool bOn, int targetId, bool modifiedTargetTransform = true, CameraAnimationCruve cruve = null, ECameraAnimationType type = ECameraAnimationType.Character, bool useMidpointLookAtHeight = true, float midpointYOffset = 0f, bool reverseMidpointSide = false)
		{
		}

		public unsafe static void SetPvpAnimationCameraTime(this CameraComponent self, ref int regID, int targetId, FP time)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!CameraComponentSystem.IsEnemyMember((CameraComponent)(self), (targetId))) ? 2 : 0);
					break;
				case 0:
					if (self._isPvpOpening)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					CameraComponentSystem.SetSubAnimationCameraTime((CameraComponent)(self), (time));
					return;
				case 2:
					((CameraComponent)(self)).SetAnimationCameraTime(ref regID, (time));
					return;
				}
			}
		}

		private static void OverrideSubAimCamBlendInfo(this CameraComponent self, bool bChangeBlendIn, CinemachineBlendDefinition.Style blendStyle, float blendTime)
		{
			CinemachineVirtualCamera subAnimeCamera = self.subAnimeCamera;
			CameraComponentSystem.OverrideBlendInfo((CinemachineBrain)(((UnityEngine.Component)(((CameraComponent)(self)).GetSubCamera())).GetComponent<CinemachineBrain>()), (CinemachineVirtualCamera)(subAnimeCamera), ((bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)blendStyle), (blendTime));
		}

		private static void SetSubAnimationCamera(this CameraComponent self, ref int regID, bool bOn, int targetLogicId, bool modifiedTargetTransform, CameraAnimationCruve cruve, ECameraAnimationType type, BattleWorldSnapshot snapshot, bool useMidpointLookAtHeight, float midpointYOffset, bool reverseMidpointSide)
		{
			int num = 2;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CinemachineVirtualCameraBase)(self.subAnimeCamera)).Priority = (ExprUtility.Add((1943620627), (-1943618627)));
					if (type == (ECameraAnimationType)2)
					{
						num = 0;
						break;
					}
					goto IL_00a0;
				case 0:
					regID = 0;
					goto IL_00a0;
				case 7:
					self.subAnimeCameraTarget = transform;
					self.subCamAnimeCruve = cruve;
					self.subCamAnimeType = type;
					self.subAnimeCameraTime = (FP)(0);
					self.subAnimeCameraLogicTime = (FP)(ExprUtility.Multiply((-1691519837), (0)));
					self.subAnimeCameraLogicTimeLimit = (FP)(0);
					return;
				case 8:
					if (bOn != ((GameObject)(((UnityEngine.Component)(self.subAnimeCamera)).gameObject)).activeSelf && bOn)
					{
						num = 3;
						break;
					}
					goto IL_0039;
				case 9:
					transform = CameraComponentSystem.GetAnimeCameraTargetTransform((CameraComponent)(self), ((bOn ? ((byte)1) : ((byte)0))) != 0, (targetLogicId), ((modifiedTargetTransform ? ((byte)1) : ((byte)0))) != 0, (ECameraAnimationType)((int)type), (BattleWorldSnapshot)(snapshot), ((useMidpointLookAtHeight ? ((byte)1) : ((byte)0))) != 0, (midpointYOffset), ((reverseMidpointSide ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						if (!bOn)
						{
							num = 4;
							break;
						}
						goto IL_0082;
					}
					return;
				case 5:
					((GameObject)(((UnityEngine.Component)(self.subAnimeCamera)).gameObject)).SetActive(((bOn ? ((byte)1) : ((byte)0))) != 0);
					num = (bOn ? 1 : 6);
					break;
				case 3:
					self.bAimeDelaySwitchCam = (byte)(0) != 0;
					goto IL_0039;
				case 6:
					self.bTrackBattleCenter = (byte)(0) != 0;
					goto IL_00a0;
				default:
					if ((UnityEngine.Object)(self.subAnimeCamera) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 4:
					{
						if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(self.subAnimeCameraTarget))
						{
							return;
						}
						goto IL_0082;
					}
					IL_00a0:
					num = 7;
					break;
					IL_0039:
					num = 5;
					break;
					IL_0082:
					num = 8;
					break;
				}
			}
		}

		private static void SetSubAnimationCameraTime(this CameraComponent self, FP time)
		{
			self.subAnimeCameraLogicTime = time;
			self.subAnimeCameraLogicTimeLimit = time;
		}

		private static void SetSubAnimationCameraState(this CameraComponent self, Vector3 pos, Quaternion rot, float fov, Transform target)
		{
			int num = 2;
			Transform transform2 = default;
			Transform transform3 = default;
			object obj2 = default;
			GameObject gameObject = default;
			while (true)
			{
				Transform transform;
				object obj;
				switch (num)
				{
				case 3:
					transform = transform2;
					obj = null;
					goto IL_01c7;
				case 7:
					if (self.bTrackBattleCenter)
					{
						num = 10;
						break;
					}
					goto IL_0046;
				case 4:
					if (((GameObject)(((UnityEngine.Component)(self.subAnimeCamera)).gameObject)).activeSelf)
					{
						num = 6;
						break;
					}
					return;
				case 9:
					if ((UnityEngine.Object)(transform3) != (UnityEngine.Object)(obj2))
					{
						num = 8;
						break;
					}
					goto IL_0046;
				case 1:
					self.subAnimeCamera.m_Lens.FieldOfView = fov;
					return;
				case 10:
				{
					GameObject subMidpointCameraAnchor = self.SubMidpointCameraAnchor;
					if ((object)subMidpointCameraAnchor == null)
					{
						gameObject = subMidpointCameraAnchor;
						transform2 = target;
						num = 3;
					}
					else
					{
						gameObject = subMidpointCameraAnchor;
						transform2 = target;
						num = 5;
					}
					break;
				}
				case 6:
					if ((UnityEngine.Object)(self.subAnimeCameraTarget) == (UnityEngine.Object)(target))
					{
						num = 7;
						break;
					}
					return;
				case 5:
					transform = transform2;
					obj = ((GameObject)(gameObject)).transform;
					goto IL_01c7;
				case 8:
					((CameraComponent)(self)).UpdateBattleCenter();
					goto IL_0046;
				default:
					if ((UnityEngine.Object)(self.subAnimeCamera) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 0:
					{
						Transform subAnimeCameraTarget = self.subAnimeCameraTarget;
						((Transform)(((GameObject)(((UnityEngine.Component)(self.subAnimeCamera)).gameObject)).transform)).SetPositionAndRotation((((Transform)(subAnimeCameraTarget)).TransformPoint((pos))), ((((Transform)(subAnimeCameraTarget)).rotation) * (rot)));
						if (fov >= 1913848805)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_0046:
					num = 0;
					break;
					IL_01c7:
					obj2 = obj;
					transform3 = transform;
					num = 9;
					break;
				}
			}
		}
	}
}
