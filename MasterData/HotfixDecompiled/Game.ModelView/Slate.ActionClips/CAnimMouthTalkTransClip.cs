namespace Slate.ActionClips
{
	[Name("面部嘴巴说话资产配置")]
	[Attachable(new System.Type[] { typeof(CAnimMouthTransTrack) })]
	[Category("C类编辑器")]
	public class CAnimMouthTalkTransClip : BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>, ICutscenePreload, ICutscenePreloadBlendShape, IPrepareAbleClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorMouthAssets, bool> <>9__11_0;

			internal bool <OnCreate>b__11_0(CEditorMouthAssets x)
			{
								goto __obf_state_624_default;
				__obf_state_624_default:
					if (((CEditorMouthAssets)(x)).IsReady)
					{
						goto __obf_state_624_1;
					}
					goto IL_00a5;
				__obf_state_624_3:
					return ((CEditorMouthAssets)(x)).ID - ExprUtility.Multiply((-1222258517), (-646131112)) > 0;
				__obf_state_624_1:
					if (((CEditorMouthAssets)(x)).ID - 200 < ExprUtility.Add((-2060908889), (2060908989)))
					{
						goto __obf_state_624_3;
					}
					goto IL_00a5;
				__obf_state_624_2:
					{
						return (byte)(0) != 0;
					}
				IL_00a5:
					goto __obf_state_624_2;


			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimMouthTalkTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimMouthTalkTransClip cAnimMouthTalkTransClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					CharacterPerformMaster characterPerformMaster = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if ((UnityEngine.Object)(cAnimMouthTalkTransClip.performer) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
						case 5:
							((ETTask)(eTTask)).GetResult();
							cAnimMouthTalkTransClip.performer = ((Slate.ActionClip)(cAnimMouthTalkTransClip)).GetActor();
							characterPerformMaster = ((GameObject)(cAnimMouthTalkTransClip.performer)).GetComponent<CharacterPerformMaster>();
							FaceClipPreloadUtil.EnsureFaceShapesLoadedSync((ICutscenePreloadBlendShape)(cAnimMouthTalkTransClip));
							FaceClipPreloadUtil.ClearFaceWeights((ICutscenePreloadBlendShape)(cAnimMouthTalkTransClip));
							if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								break;
							}
							goto end_IL_0037;
						default:
							if (cAnimMouthTalkTransClip._entered)
							{
								goto end_IL_0037;
							}
							num2 = 6;
							break;
						case 4:
							((CharacterPerformMaster)(characterPerformMaster)).MouthTransAnim((MouthPerformConfig)(new MouthPerformConfig
							{
								mouthPerformConfig = 
								{
									animationClip = ((CAnimMouthTalkTransClipParams)(((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg())).GetPreloadedClip((GameObject)(cAnimMouthTalkTransClip.performer)),
									startCutTime = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthStartTime,
									endCutTime = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthEndTime,
									playingMode = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthPlayingMode,
									transABBlendType = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthBlendType,
									transABFullTime = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthBlendInDuration,
									transABCustomCurve = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthBlendCurve,
									transStaticBlendType = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthStaticBlendType,
									transStaticFullTime = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthStaticBlendInDuration,
									transStaticCustomCurve = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthStaticBlendCurve,
									weight = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(cAnimMouthTalkTransClip)).GetCfg().mouthWeight,
									mirror = ((byte)(0) != 0)
								}
							}));
							goto end_IL_0037;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							cAnimMouthTalkTransClip._entered = (byte)(1) != 0;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_00d2;
						case 3:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00d2;
							}
							IL_00d2:
							num2 = 5;
							break;
						}
						continue;
						end_IL_0037:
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
		private struct <Prepare>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimMouthTalkTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimMouthTalkTransClip cAnimMouthTalkTransClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						default:
							eTTask = ((ETTask)(((Slate.ActionClip)(cAnimMouthTalkTransClip)).OnEnterAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0086;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0086:
							num2 = 1;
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

		private GameObject performer;

		[SerializeField]
		[HideInInspector]
		private float _length = 1657413863;

		private bool _entered;

		public unsafe override string info
		{
			get
			{
				int num = 0;
				CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (CharacterFaceAssetRoute.TryGetMouthAsset((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))), (((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(this)).GetCfg().animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
						{
							break;
						}
						return "面部嘴巴说话资产配置";
					case 1:
						return mouthAssetRef.Detail;
					}
					num = 1;
				}
			}
		}

		public override float length
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(this)).GetCfg().mouthBlendInDuration;
					case 1:
						return _length;
					}
					num = ((_length > ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(this)).GetCfg().mouthBlendInDuration) ? 1 : 2);
				}
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(this)).GetCfg().mouthBlendInDuration;
			}
			set
			{
			}
		}

		protected override void OnCreate()
		{
			int num = 0;
			List<CEditorMouthAssets> list3 = default;
			List<CEditorMouthAssets> list2 = default;
			Func<CEditorMouthAssets, bool> func2 = default;
			while (true)
			{
				List<CEditorMouthAssets> list;
				Func<CEditorMouthAssets, bool> func;
				switch (num)
				{
				case 4:
					((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(this)).GetCfg().animClipKey = ((CEditorMouthAssets)(list3[ExprUtility.Multiply((-1691519837), (0))])).ID;
					return;
				case 2:
					list = list2;
					func = (<>c.<>9__11_0 = (CEditorMouthAssets x) =>
					{
												goto __obf_state_625_default;
						__obf_state_625_default:
							if (((CEditorMouthAssets)(x)).IsReady)
							{
								goto __obf_state_625_1;
							}
							goto IL_00a5;
						__obf_state_625_3:
							return ((CEditorMouthAssets)(x)).ID - ExprUtility.Multiply((-1222258517), (-646131112)) > 0;
						__obf_state_625_1:
							if (((CEditorMouthAssets)(x)).ID - 200 < ExprUtility.Add((-2060908889), (2060908989)))
							{
								goto __obf_state_625_3;
							}
							goto IL_00a5;
						__obf_state_625_2:
							{
								return (byte)(0) != 0;
							}
						IL_00a5:
							goto __obf_state_625_2;


					});
					goto IL_011a;
				case 3:
					list3 = ((IEnumerable<CEditorMouthAssets>)(((IEnumerable<CEditorMouthAssets>)(list2)).Where((Func<CEditorMouthAssets, bool>)(func2)))).ToList();
					if (list3 != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (list3.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					return;
				default:
					{
						((Slate.ActionClip)(this)).OnCreate();
						list = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).DataList;
						func = <>c.<>9__11_0;
						if (func == null)
						{
							func2 = func;
							list2 = list;
							num = 2;
							break;
						}
						goto IL_011a;
					}
					IL_011a:
					func2 = func;
					list2 = list;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__12))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimMouthTalkTransClip.<Prepare>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__13))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimMouthTalkTransClip.<OnEnterAsync>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
			_entered = (byte)(0) != 0;
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
			_entered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 2;
			int animClipKey = default;
			FaceBindingVersion faceBindingVersion = default;
			while (true)
			{
				switch (num)
				{
				default:
					animClipKey = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(this)).GetCfg().animClipKey;
					faceBindingVersion = CharacterFaceAssetRoute.GetFaceAssetVersion((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))));
					num = ((faceBindingVersion != FaceBindingVersion.Unknown) ? 1 : 0);
					break;
				case 1:
					CAnimMouthTalkTransClip.AppendDependencyFileName((FaceBindingVersion)((int)faceBindingVersion), (animClipKey), (List<string>)(lstRes));
					return;
				case 0:
					CAnimMouthTalkTransClip.AppendDependencyFileName((FaceBindingVersion)(ExprUtility.Xor((-2097817526), (-2097817525))), (animClipKey), (List<string>)(lstRes));
					CAnimMouthTalkTransClip.AppendDependencyFileName((FaceBindingVersion)(2), (animClipKey), (List<string>)(lstRes));
					return;
				}
			}
		}

		private unsafe static void AppendDependencyFileName(FaceBindingVersion version, int animClipKey, List<string> lstRes)
		{
			string fileName = default;
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
						goto __obf_state_626_default;
			__obf_state_626_4:
				if (lstRes.Contains(fileName))
				{
					return;
				}
				goto __obf_state_626_2;
			__obf_state_626_1:
				if (mouthAssetRef.IsReady)
				{
					goto __obf_state_626_3;
				}
				return;
			__obf_state_626_2:
				lstRes.Add(fileName);
				return;
			__obf_state_626_default:
				if (CharacterFaceAssetRoute.TryGetMouthAssetByVersion((FaceBindingVersion)((int)version), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
				{
					goto __obf_state_626_1;
				}
				return;
			__obf_state_626_3:
				fileName = mouthAssetRef.FileName;
				if (string.IsNullOrEmpty(fileName))
				{
					return;
				}
				goto __obf_state_626_4;


		}

		public void GetBlendShapeDependencies(out ActorGroup outGroup, List<string> outNames)
		{
			int num = 2;
			FaceBindingVersion faceBindingVersion = default;
			int animClipKey = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					CAnimMouthTalkTransClip.AppendMouthBlendShapes((FaceBindingVersion)((int)faceBindingVersion), (animClipKey), (List<string>)(outNames));
					return;
				default:
					outGroup = FaceClipPreloadUtil.ResolveOwningActorGroup((Transform)(((UnityEngine.Component)(this)).transform));
					animClipKey = ((BaseDialogueActorActionClip<CAnimMouthTalkTransClipParams>)(this)).GetCfg().animClipKey;
					faceBindingVersion = CharacterFaceAssetRoute.GetFaceAssetVersion((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))));
					num = ((faceBindingVersion != FaceBindingVersion.Unknown) ? 0 : 1);
					break;
				case 1:
					CAnimMouthTalkTransClip.AppendMouthBlendShapes((FaceBindingVersion)(1), (animClipKey), (List<string>)(outNames));
					CAnimMouthTalkTransClip.AppendMouthBlendShapes((FaceBindingVersion)(2), (animClipKey), (List<string>)(outNames));
					return;
				}
			}
		}

		private unsafe static void AppendMouthBlendShapes(FaceBindingVersion version, int animClipKey, List<string> outNames)
		{
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
						goto __obf_state_627_default;
			__obf_state_627_default:
				if (CharacterFaceAssetRoute.TryGetMouthAssetByVersion((FaceBindingVersion)((int)version), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
				{
					goto __obf_state_627_1;
				}
				return;
			__obf_state_627_1:
				if (mouthAssetRef.IsReady)
				{
					goto __obf_state_627_2;
				}
				return;
			__obf_state_627_2:
				if (!string.IsNullOrEmpty(mouthAssetRef.FileName))
				{
					goto __obf_state_627_3;
				}
				return;
			__obf_state_627_3:
				FaceClipPreloadUtil.AppendBlendShapesByClipName((string)(mouthAssetRef.FileName), (List<string>)(outNames));
				return;


		}
	}
}
