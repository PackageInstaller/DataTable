namespace VGame.UniScript.Impl
{
	public class AT_PlayEffectHandler : ASimpleTaskHandler<AT_PlayEffect>
	{
		private sealed class MaterialBind
		{
			public bool NeedClean;

			public bool Released;

			public FxInfo Fx;

			public PlayableDirector Director;

			public EffectController Effect;

			public readonly System.Action TimelineOver;

			public readonly Action<FxInfo> Destroyed;

			public MaterialBind()
			{
				TimelineOver = OnTimelineOver;
				Destroyed = OnDestroyed;
			}

			private void OnTimelineOver()
			{
								goto __obf_state_22_default;
				__obf_state_22_1:
					Fx.removed = (byte)(1) != 0;
					return;
				__obf_state_22_default:
					if (Released)
					{
						return;
					}
					goto __obf_state_22_2;
				__obf_state_22_2:
					((AT_PlayEffectHandler.MaterialBind)(this)).ClearBinds();
					if (Fx != null)
					{
						goto __obf_state_22_1;
					}
					return;


			}

			private void OnDestroyed(FxInfo fxInfo)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (Released)
						{
							return;
						}
						break;
					case 0:
						Released = (byte)(1) != 0;
						((AT_PlayEffectHandler.MaterialBind)(this)).ClearBinds();
						((AT_PlayEffectHandler.MaterialBind)(this)).Unsubscribe();
						((VGame.Core.Pool.ObjectPool<AT_PlayEffectHandler.MaterialBind>)(MaterialBindPool)).Release((AT_PlayEffectHandler.MaterialBind)(this));
						return;
					}
					num = 0;
				}
			}

			private void ClearBinds()
			{
								goto __obf_state_23_default;
				__obf_state_23_3:
					NeedClean = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (Fx != null)
					{
						goto __obf_state_23_0;
					}
					return;
				__obf_state_23_2:
					((IEffectController)(Fx.controller)).ClearTimelineBinds();
					return;
				__obf_state_23_default:
					if (!NeedClean)
					{
						return;
					}
					goto __obf_state_23_3;
				__obf_state_23_0:
					if (Fx.controller != null)
					{
						goto __obf_state_23_2;
					}
					return;


			}

			private void Unsubscribe()
			{
				int num = 3;
				EffectController effect = default;
				PlayableDirector director = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (effect.timelineOverCallBack != null)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						((PlayableDirector)(director)).stopped -= (Action<PlayableDirector>)(effect.timelineOverCallBack);
						effect.timelineOverCallBack = null;
						return;
					case 0:
						if ((UnityEngine.Object)(director) != (UnityEngine.Object)(null))
						{
							num = 1;
							continue;
						}
						return;
					}
					effect = Effect;
					director = Director;
					Effect = null;
					Director = null;
					if ((UnityEngine.Object)(effect) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayMaterialEffectAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public FxInfo fxInfo;

			public GameObject obj;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 9 : 7);
					ETTask eTTask2 = default;
					MaterialBind materialBind = default;
					CharMaterialController charMaterialController = default;
					PlayableDirector director = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 0:
							materialBind = ((VGame.Core.Pool.ObjectPool<AT_PlayEffectHandler.MaterialBind>)(MaterialBindPool)).Get();
							materialBind.NeedClean = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							materialBind.Fx = fxInfo;
							fxInfo.onDestroy = materialBind.Destroyed;
							((CharMaterialController)(charMaterialController)).PlayEffectTimeline((GameObject)(fxInfo.go), (string)(fxInfo.path), out *(PlayableDirector*)((UIntPtr)(&director)), (System.Action)(materialBind.TimelineOver), (DirectorUpdateMode)(1));
							if (!materialBind.Released)
							{
								num2 = 2;
								continue;
							}
							break;
						case 8:
							num2 = ((UnityEngine.Object)(obj) == (UnityEngine.Object)(null) ? 4 : 1);
							continue;
						case 9:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0208;
						case 5:
							materialBind.Director = director;
							materialBind.Effect = ((GameObject)(fxInfo.go)).GetComponent<EffectController>();
							break;
						case 3:
							((ETTask)(eTTask2)).GetResult();
							if ((UnityEngine.Object)(fxInfo.go) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 8;
							continue;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = this.scene;
							Evt_ShowFx evt_ShowFx = new Evt_ShowFx
							{
								FxInfo = fxInfo,
								LoadRes = ((byte)(1) != 0)
							};
							TraceRt.ViewEnter((371763805));
							ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowFx));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0208;
						}
						case 4:
							fxInfo.removed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 1:
							charMaterialController = ((GameObject)(obj)).GetComponentInChildren<CharMaterialController>();
							if (!(UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							{
								if ((UnityEngine.Object)(fxInfo.go) != (UnityEngine.Object)(null))
								{
									num2 = 5;
									continue;
								}
								break;
							}
							IL_0208:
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

		private static readonly Action<FxInfo> ResumeAfterPause = OnResumeAfterPause;

		[PoolManualRelease("材质特效销毁时归还")]
		private static readonly VGame.Core.Pool.ObjectPool<MaterialBind> MaterialBindPool = new VGame.Core.Pool.ObjectPool<MaterialBind>(CreateMaterialBind, PrepareMaterialBind, ClearMaterialBind);

		protected override PresentationTaskInputRequest GetPresentationInput(AT_PlayEffect task)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				case 1:
					return BattlePresentationTaskInputs.BattleItemFixedTime;
				}
				num = ((task.mode == (AT_PlayEffect.EEffectPosMode)(4)) ? 1 : 2);
			}
		}

		protected unsafe override void OnExecute(AT_PlayEffect task)
		{
			int num2 = default;
			int num3 = default;
			GameObject gameObject = default;
			FP? fP = default;
			FP value = default;
			Scene scene = default;
						goto __obf_state_24_default;
			__obf_state_24_default:
				num2 = BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
				num3 = BattleViewActor.TeamIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
				gameObject = null;
				fP = null;
				if (task.mode == (AT_PlayEffect.EEffectPosMode)(4))
				{
					goto __obf_state_24_3;
				}
				goto IL_0020;
			__obf_state_24_2:
				fP = value;
				goto IL_0020;
			__obf_state_24_3:
				gameObject = AT_PlayEffectHandler.ViewObject((num2));
				if (ASimpleTaskHandler.TryGetPresentationInput<FP>(out *(Scene*)((UIntPtr)(&scene)), out *(FP*)((UIntPtr)(&value))))
				{
					goto __obf_state_24_2;
				}
				goto IL_0020;
			__obf_state_24_0:
				{
					AT_PlayEffectHandler.PlayCore((AT_PlayEffect)(task), (num2), (num3), (Scene)(BattleViewActor.Scene), (GameObject)(gameObject), (fP));
					return;
				}
			IL_0020:
				goto __obf_state_24_0;


		}

		public static void Play(AT_PlayEffect task, int unitLogicId)
		{
			GameObject gameObject = default;
						goto __obf_state_25_default;
			__obf_state_25_1:
				gameObject = AT_PlayEffectHandler.ViewObject((unitLogicId));
				goto IL_001a;
			__obf_state_25_default:
				gameObject = null;
				if (task.mode == (AT_PlayEffect.EEffectPosMode)(4))
				{
					goto __obf_state_25_1;
				}
				goto IL_001a;
			__obf_state_25_0:
				{
					AT_PlayEffectHandler.PlayCore((AT_PlayEffect)(task), (unitLogicId), (0), (Scene)(BattleViewActor.Scene), (GameObject)(gameObject), (null));
					return;
				}
			IL_001a:
				goto __obf_state_25_0;


		}

		public unsafe static string EffectPathOf(AT_PlayEffect task, int unitLogicId, BattleWorldSnapshot snapshot, out bool suppress)
		{
						goto __obf_state_26_default;
			__obf_state_26_default:
				if (task.useEffectId)
				{
					goto __obf_state_26_1;
				}
				goto IL_0028;
			__obf_state_26_3:
				return EffectConfUtil.ResolveEffectPath((AT_PlayEffectHandler.ConfigIdOf((unitLogicId), (BattleWorldSnapshot)(snapshot))), (task.effectId), out suppress);
			__obf_state_26_1:
				if (task.effectId > 0)
				{
					goto __obf_state_26_3;
				}
				goto IL_0028;
			__obf_state_26_2:
				{
					suppress = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return ZString.Format((string)("Effects/{0}"), (string)(System.IO.Path.GetFileName(task.res)));
				}
			IL_0028:
				goto __obf_state_26_2;


		}

		private unsafe static void PlayCore(AT_PlayEffect task, int unitLogicId, int teamId, Scene scene, GameObject battleItemGo, FP? logicFixedTime = null)
		{
			int num = 23;
			FxInfo fxInfo = default;
			Transform transform2 = default;
			int num3 = default;
			int num4 = default;
			string text = default;
			Camera camera = default;
			object obj14 = default;
			Scene scene2 = default;
			object obj19 = default;
			object obj9 = default;
			object obj13 = default;
			GameObject gameObject = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			bool flag = default;
			UnitView unitView2 = default;
			object obj8 = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			object obj2 = default;
			int num2 = default;
			object obj18 = default;
			UnitView unitView = default;
			CameraComponent cameraComponent = default;
			Vector3 vector = default;
			Quaternion quaternion2 = default;
			Transform transform = default;
			object obj15 = default;
			object obj11 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj16;
				object obj6;
				object obj4;
				object obj10;
				int num5;
				object obj5;
				object obj17;
				object obj12;
				switch (num)
				{
				case 11:
					fxInfo.target = transform2;
					if (task.follow)
					{
						num = 35;
						break;
					}
					goto IL_07bd;
				case 16:
					num3 = num4;
					num = ((num3 != 0) ? 31 : 41);
					break;
				case 56:
					fxInfo = new FxInfo
					{
						path = text,
						key = task.effectKey,
						pos = (task.pos).ToVector3(),
						rot = Quaternion.Euler(((task.rot).ToVector3())),
						scale = (task.scale).ToVector3(),
						unitFromId = unitLogicId,
						logicFixedTime = logicFixedTime,
						treatTargetYAsGround = task.treatTargetYAsGround
					};
					switch (task.mode)
					{
					case AT_PlayEffect.EEffectPosMode.Camera:
						break;
					case AT_PlayEffect.EEffectPosMode.Point:
						goto IL_01ee;
					case AT_PlayEffect.EEffectPosMode.BattleItem:
						goto IL_03d9;
					case AT_PlayEffect.EEffectPosMode.Material:
						goto IL_0440;
					case AT_PlayEffect.EEffectPosMode.Current:
						goto IL_0545;
					case AT_PlayEffect.EEffectPosMode.EnemyPoint:
						goto IL_077a;
					case AT_PlayEffect.EEffectPosMode.AgainstMidPoint:
						goto IL_07a7;
					default:
						goto IL_07bd;
					}
					if (scene != null)
					{
						num = 38;
						break;
					}
					obj3 = null;
					goto IL_0ba7;
				case 43:
					camera = (Camera)obj14;
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 27;
					break;
				case 25:
					scene2 = (Scene)obj19;
					if (scene2 != null)
					{
						num = 18;
						break;
					}
					goto IL_055d;
				case 55:
					obj16 = null;
					goto IL_0b99;
				case 30:
					task.scale = TSVector.one;
					goto IL_0518;
				case 21:
					obj6 = null;
					goto IL_0b6f;
				case 20:
					obj16 = ((VirtualSkeletonPointComponent)(obj9)).GetEffectPointByID((task.pointID));
					goto IL_0b99;
				case 13:
					obj4 = null;
					goto IL_0b37;
				case 48:
					obj10 = ((CameraComponent)(obj13)).GetMainCamera();
					goto IL_0bdf;
				case 3:
					fxInfo.target = ((GameObject)(gameObject)).transform;
					fxInfo.ignorePause = task.ignorePause;
					((ETTask)(AT_PlayEffectHandler.PlayMaterialEffectAsync((Scene)(scene), (GameObject)(gameObject), (FxInfo)(fxInfo)))).Coroutine();
					goto IL_07bd;
				case 24:
					Log.Error((string)(ZString.Format((string)("挂点ID配置不存在: id = {0}"), (task.pointID))));
					return;
				case 17:
					Log.Error((string)(ZString.Format((string)("挂点transform未找到: id = {0}"), (task.pointID))));
					return;
				case 26:
					text = AT_PlayEffectHandler.EffectPathOf((AT_PlayEffect)(task), (unitLogicId), (BattleWorldSnapshot)(battleWorldSnapshot), out *(bool*)((UIntPtr)(&flag)));
					if (flag)
					{
						return;
					}
					num = 56;
					break;
				case 31:
				{
					UnitView unitView3 = UnitViewRegistry.ViewOf((num3));
					if (unitView3 == null)
					{
						unitView2 = unitView3;
						num = 21;
					}
					else
					{
						unitView2 = unitView3;
						num = 53;
					}
					break;
				}
				case 29:
				{
					object obj7 = obj8;
					if (obj7 == null)
					{
						obj9 = obj7;
						num = 55;
					}
					else
					{
						obj9 = obj7;
						num = 20;
					}
					break;
				}
				case 49:
					virtualSkeletonPointComponent = (VirtualSkeletonPointComponent)obj2;
					num = ((virtualSkeletonPointComponent == null) ? 51 : 36);
					break;
				case 27:
					fxInfo.target = ((UnityEngine.Component)(camera)).transform;
					fxInfo.lockMask = (LockMask)ExprUtility.Multiply((-1691519837), (0));
					goto IL_07bd;
				case 34:
				{
					Quaternion quaternion3 = (result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)).Rotation).ToQuaternion();
					fxInfo.pos = ((((BattleWorldSnapshot)(battleWorldSnapshot)).AgainstMidPoint).ToVector3()) + ((quaternion3) * ((task.pos).ToVector3()));
					fxInfo.rot = (quaternion3) * (Quaternion.Euler(((task.rot).ToVector3())));
					goto IL_07bd;
				}
				case 1:
					num5 = 0;
					goto IL_0b45;
				case 19:
					fxInfo.ignorePause = (byte)(1) != 0;
					fxInfo.onDestroy = ResumeAfterPause;
					if (scene != null)
					{
						num = 32;
						break;
					}
					obj5 = null;
					goto IL_0bed;
				case 35:
					fxInfo.lockMask = AT_PlayEffectHandler.GetLockMaskFromTask((AT_PlayEffect)(task));
					goto IL_07bd;
				case 57:
				{
					object obj20 = obj18;
					if (obj20 == null)
					{
						obj13 = obj20;
						num = 39;
					}
					else
					{
						obj13 = obj20;
						num = 48;
					}
					break;
				}
				case 8:
					if (((TbCharacterEffectVP)(((Tables)(CfgManager.tables)).TbCharacterEffectVP)).GetOrDefault((task.pointID)) == null)
					{
						num = 24;
						break;
					}
					if (unitLogicId == 0 && teamId != 0 && battleWorldSnapshot == null)
					{
						return;
					}
					num = 12;
					break;
				case 12:
				{
					UnitView unitView4 = UnitViewRegistry.ViewOf((AT_PlayEffectHandler.PointOwnerId((unitLogicId), (teamId), (BattleWorldSnapshot)(battleWorldSnapshot))));
					if (unitView4 == null)
					{
						unitView = unitView4;
						num = 13;
					}
					else
					{
						unitView = unitView4;
						num = 50;
					}
					break;
				}
				case 45:
					((CameraComponent)(cameraComponent)).GetCameraTarget(out *(Vector3*)((UIntPtr)(&vector)), out *(Quaternion*)((UIntPtr)(&quaternion2)));
					fxInfo.pos = (vector) + ((quaternion2) * ((task.pos).ToVector3()));
					fxInfo.rot = (quaternion2) * (Quaternion.Euler(((task.rot).ToVector3())));
					goto IL_07bd;
				case 15:
					Log.Warning((string)(ZString.Format((string)("AT_PlayEffect(BattleItem) skipped: target GameObject not ready. unit={0} path={1}"), (unitLogicId), (string)(text))));
					return;
				case 47:
					TraceRt.ViewEnter((96140650));
					obj17 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					goto IL_0b0d;
				case 44:
					obj12 = ((Entity)(scene)).GetComponent<CameraComponent>();
					goto IL_0bb5;
				case 33:
					num = ((UnityEngine.Object)(battleItemGo) == (UnityEngine.Object)(null) ? 15 : 10);
					break;
				case 0:
					fxInfo.target = transform;
					if (task.follow)
					{
						num = 4;
						break;
					}
					goto IL_07bd;
				case 22:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Evt_ShowFx evt_ShowFx = new Evt_ShowFx
					{
						FxInfo = fxInfo,
						LoadRes = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					};
					TraceRt.ViewEnter((ExprUtility.Add((-1000580546), (1207306615))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowFx));
					TraceRt.ViewExit();
					return;
				}
				case 6:
					fxInfo.ignorePause = task.ignorePause;
					if (task.needPause)
					{
						num = 19;
						break;
					}
					goto IL_055d;
				case 46:
					Log.Error((string)(ZString.Format((string)("挂点transform未找到: id = {0}"), (task.pointID))));
					return;
				case 5:
					battleWorldSnapshot = (BattleWorldSnapshot)obj15;
					if (teamId == 0 && unitLogicId != 0 && battleWorldSnapshot != null)
					{
						num = 37;
						break;
					}
					goto IL_0523;
				case 51:
					Log.Error((string)(ZString.Format((string)("挂点transform未找到: id = {0}"), (task.pointID))));
					return;
				case 54:
					Log.Error((string)(ZString.Format((string)("挂点ID配置不存在: id = {0}"), (task.pointID))));
					return;
				case 7:
					if (((TbCharacterEffectVP)(((Tables)(CfgManager.tables)).TbCharacterEffectVP)).GetOrDefault((task.pointID)) != null)
					{
						num = ((battleWorldSnapshot == null || teamId == 0) ? 1 : 9);
					}
					else
					{
						num = 54;
					}
					break;
				case 37:
					teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamOfUnit((unitLogicId));
					goto IL_0523;
				case 40:
					fxInfo.lockMask = AT_PlayEffectHandler.GetLockMaskFromTask((AT_PlayEffect)(task));
					goto IL_07bd;
				case 4:
					fxInfo.lockMask = AT_PlayEffectHandler.GetLockMaskFromTask((AT_PlayEffect)(task));
					goto IL_07bd;
				case 52:
					if (task.mode != (AT_PlayEffect.EEffectPosMode)3)
					{
						num = 6;
						break;
					}
					return;
				case 36:
					transform2 = ((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).GetEffectPointByID((task.pointID));
					num = ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null) ? 17 : 11);
					break;
				default:
					if ((task.scale) == (TSVector.zero))
					{
						num = 30;
						break;
					}
					goto IL_0518;
				case 9:
					num5 = BattleWorldView.EnemyMainOfTeam((BattleWorldSnapshot)(battleWorldSnapshot), (teamId));
					goto IL_0b45;
				case 28:
					transform = (Transform)obj11;
					num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 0 : 46);
					break;
				case 39:
					obj10 = null;
					goto IL_0bdf;
				case 2:
					gameObject = AT_PlayEffectHandler.ViewObject((unitLogicId));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null) && scene != null)
					{
						num = 3;
						break;
					}
					goto IL_07bd;
				case 53:
					obj6 = ((Entity)(unitView2)).GetComponent<VirtualSkeletonPointComponent>();
					goto IL_0b6f;
				case 18:
					((EventDispatcherComponent)(((Entity)(scene2)).RootDispatcher())).FireEvent((default));
					goto IL_055d;
				case 32:
					obj5 = ((Entity)(scene)).ClientScene();
					goto IL_0bed;
				case 38:
					obj3 = ((Entity)(scene)).GetComponent<CameraComponent>();
					goto IL_0ba7;
				case 42:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((unitLogicId));
					if (num2 < 0)
					{
						return;
					}
					num = 34;
					break;
				case 50:
					obj4 = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					goto IL_0b37;
				case 10:
					fxInfo.target = ((GameObject)(battleItemGo)).transform;
					if (task.follow)
					{
						num = 40;
						break;
					}
					goto IL_07bd;
				case 14:
					cameraComponent = (CameraComponent)obj;
					if (cameraComponent == null)
					{
						return;
					}
					num = 45;
					break;
				case 41:
					{
						Log.Warning((string)(ZString.Format((string)("AT_PlayEffect(EnemyPoint) skipped: enemy main member not found. unit={0} team={1} pointID={2}"), (unitLogicId), (teamId), (task.pointID))));
						return;
					}
					IL_07a7:
					if (unitLogicId != 0 && battleWorldSnapshot != null)
					{
						num = 42;
						break;
					}
					return;
					IL_0ba7:
					obj = obj3;
					num = 14;
					break;
					IL_077a:
					num = 7;
					break;
					IL_0545:
					if (scene == null)
					{
						obj12 = null;
						goto IL_0bb5;
					}
					num = 44;
					break;
					IL_0bdf:
					obj14 = obj10;
					num = 43;
					break;
					IL_0b37:
					obj2 = obj4;
					num = 49;
					break;
					IL_0523:
					num = 26;
					break;
					IL_0b6f:
					obj8 = obj6;
					num = 29;
					break;
					IL_0518:
					if (scene != null)
					{
						num = 47;
						break;
					}
					obj17 = null;
					goto IL_0b0d;
					IL_0bb5:
					obj18 = obj12;
					num = 57;
					break;
					IL_0b0d:
					obj15 = obj17;
					num = 5;
					break;
					IL_07bd:
					num = 52;
					break;
					IL_0440:
					num = 2;
					break;
					IL_0b99:
					obj11 = obj16;
					num = 28;
					break;
					IL_055d:
					if (scene == null)
					{
						return;
					}
					num = 22;
					break;
					IL_03d9:
					num = 33;
					break;
					IL_0bed:
					obj19 = obj5;
					num = 25;
					break;
					IL_01ee:
					num = 8;
					break;
					IL_0b45:
					num4 = num5;
					num = 16;
					break;
				}
			}
		}

		private static int PointOwnerId(int unitLogicId, int teamId, BattleWorldSnapshot snapshot)
		{
			if (unitLogicId == 0)
			{
				return ((snapshot != null && teamId != 0) ? 0 : 1) switch
				{
					0 => ((BattleWorldSnapshot)(snapshot)).MainMemberOf((teamId)), 
					_ => ExprUtility.Multiply((-1691519837), (0)), 
				};
			}
			return unitLogicId;
		}

		private static int ConfigIdOf(int unitLogicId, BattleWorldSnapshot snapshot)
		{
			int num;
			if (unitLogicId != 0)
			{
				if (snapshot == null)
				{
					goto IL_0037;
				}
				num = 2;
			}
			else
			{
				num = 4;
			}
			goto IL_000b;
			IL_000b:
			UnitView unitView = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					return 0;
				case 2:
					break;
				case 5:
					unitView = UnitViewRegistry.ViewOf((unitLogicId));
					num = ((unitView == null) ? 0 : 3);
					continue;
				case 1:
					return result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).ConfigId;
				case 0:
					return 0;
				case 3:
					return ((UnitView)(unitView)).ConfigId;
				}
				num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((unitLogicId));
				if (num2 < 0)
				{
					break;
				}
				num = 1;
			}
			goto IL_0037;
			IL_0037:
			num = 5;
			goto IL_000b;
		}

		private static GameObject ViewObject(int logicId)
		{
			int num = 0;
			UnitView unitView2 = default;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 4;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 3;
					}
					break;
				}
				default:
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
						num = 1;
					}
					break;
				}
				case 2:
					return null;
				case 4:
					return null;
				case 3:
					return ((GameObjectComponent)(gameObjectComponent)).GameObject;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayMaterialEffectAsync>d__8))]
		private unsafe static ETTask PlayMaterialEffectAsync(Scene scene, GameObject obj, FxInfo fxInfo)
		{
			<PlayMaterialEffectAsync>d__8 obj2 = default;
			obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj2.scene = scene;
			obj2.obj = obj;
			obj2.fxInfo = fxInfo;
			obj2.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref *(AT_PlayEffectHandler.<PlayMaterialEffectAsync>d__8*)((UIntPtr)(&obj2)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
		}

		private static LockMask GetLockMaskFromTask(AT_PlayEffect task)
		{
			int num = 3;
			LockMask lockMask = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					lockMask = (LockMask)(0);
					if (task.lockYPos)
					{
						num = 2;
						continue;
					}
					goto IL_0052;
				default:
					if (task.follow)
					{
						num = 4;
						continue;
					}
					return (LockMask)3;
				case 1:
					lockMask = (LockMask)((uint)lockMask | (uint)(1));
					break;
				case 2:
					lockMask = (LockMask)((uint)lockMask | (uint)8);
					goto IL_0052;
				case 0:
					{
						if (task.lockRot)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0052:
					num = 0;
					continue;
				}
				break;
			}
			return lockMask;
		}

		private static void OnResumeAfterPause(FxInfo fxInfo)
		{
			ClientSceneManagerComponent instance = default;
			Scene scene = default;
						goto __obf_state_27_default;
			__obf_state_27_default:
				instance = ClientSceneManagerComponent.Instance;
				if (instance == null)
				{
					return;
				}
				goto __obf_state_27_1;
			__obf_state_27_1:
				scene = ((ClientSceneManagerComponent)(instance)).Get((1));
				if (scene == null)
				{
					return;
				}
				goto __obf_state_27_0;
			__obf_state_27_0:
				((EventDispatcherComponent)(((Entity)(scene)).RootDispatcher())).FireEvent((default));
				return;


		}

		private static MaterialBind CreateMaterialBind()
		{
			return new MaterialBind();
		}

		private static void PrepareMaterialBind(MaterialBind bind)
		{
			bind.NeedClean = (byte)(0) != 0;
			bind.Released = (byte)(0) != 0;
			bind.Fx = null;
			bind.Director = null;
			bind.Effect = null;
		}

		private static void ClearMaterialBind(MaterialBind bind)
		{
			bind.NeedClean = (byte)(0) != 0;
			bind.Fx = null;
			bind.Director = null;
			bind.Effect = null;
		}
	}
}
