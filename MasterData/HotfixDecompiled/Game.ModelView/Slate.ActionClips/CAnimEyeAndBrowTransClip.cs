namespace Slate.ActionClips
{
	[Name("面部眉眼动作配置")]
	[Attachable(new System.Type[] { typeof(CAnimEyeAndBrowTransTrack) })]
	[Category("C类编辑器")]
	public class CAnimEyeAndBrowTransClip : BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>, ICutscenePreload, ICutscenePreloadBlendShape, IPrepareAbleClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorEyeAndBrowAssets, bool> <>9__11_0;

			internal bool <OnCreate>b__11_0(CEditorEyeAndBrowAssets x)
			{
				return ((CEditorEyeAndBrowAssets)(x)).IsReady;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimEyeAndBrowTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimEyeAndBrowTransClip cAnimEyeAndBrowTransClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					ETTask eTTask = default;
					CharacterPerformMaster characterPerformMaster = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if ((UnityEngine.Object)(cAnimEyeAndBrowTransClip.performer) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							break;
						case 3:
							cAnimEyeAndBrowTransClip._entered = (byte)(1) != 0;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_047f;
						case 7:
						{
							EyebrowPerformConfig eyebrowPerformConfig = new EyebrowPerformConfig
							{
								eyebrowPerformConfig = 
								{
									animationClip = ((CAnimEyeAndBrowTransClipParams)(((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg())).GetPreloadedClip((GameObject)(cAnimEyeAndBrowTransClip.performer)),
									startCutTime = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyebrowStartTime,
									endCutTime = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyebrowEndTime,
									playingMode = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyebrowPlayingMode,
									transABBlendType = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyebrowBlendType,
									transABFullTime = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyebrowBlendInDuration,
									transABCustomCurve = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyebrowBlendCurve,
									transStaticBlendType = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyebrowStaticBlendType,
									transStaticFullTime = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyebrowStaticBlendInDuration,
									transStaticCustomCurve = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyebrowStaticBlendCurve,
									weight = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyeAndBrowWeight,
									mirror = ((byte)(0) != 0)
								}
							};
							EyesPerformConfig eyesPerformConfig = new EyesPerformConfig
							{
								eyesPerformConfig = 
								{
									animationClip = ((CAnimEyeAndBrowTransClipParams)(((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg())).GetPreloadedClip((GameObject)(cAnimEyeAndBrowTransClip.performer)),
									startCutTime = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyesStartTime,
									endCutTime = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyesEndTime,
									playingMode = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyesPlayingMode,
									transABBlendType = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyesBlendType,
									transABFullTime = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyesBlendInDuration,
									transABCustomCurve = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyesBlendCurve,
									transStaticBlendType = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyesStaticBlendType,
									transStaticFullTime = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyesStaticBlendInDuration,
									transStaticCustomCurve = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyesStaticBlendCurve,
									weight = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().eyeAndBrowWeight,
									mirror = ((byte)(0) != 0)
								}
							};
							((CharacterPerformMaster)(characterPerformMaster)).useEyesOverwriteAnim = ((((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().useEyesOverwriteAnim ? ((byte)1) : ((byte)0))) != 0;
							((CharacterPerformMaster)(characterPerformMaster)).EyebrowTransAnim((EyebrowPerformConfig)(eyebrowPerformConfig));
							((CharacterPerformMaster)(characterPerformMaster)).EyesTransAnim((EyesPerformConfig)(eyesPerformConfig));
							break;
						}
						case 0:
							FaceClipPreloadUtil.EnsureFaceShapesLoadedSync((ICutscenePreloadBlendShape)(cAnimEyeAndBrowTransClip));
							FaceClipPreloadUtil.ClearFaceWeights((ICutscenePreloadBlendShape)(cAnimEyeAndBrowTransClip));
							if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							break;
						case 6:
							((ETTask)(eTTask)).GetResult();
							cAnimEyeAndBrowTransClip.performer = ((Slate.ActionClip)(cAnimEyeAndBrowTransClip)).GetActor();
							characterPerformMaster = ((GameObject)(cAnimEyeAndBrowTransClip.performer)).GetComponent<CharacterPerformMaster>();
							if (((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(cAnimEyeAndBrowTransClip)).GetCfg().animClipKey < 0)
							{
								break;
							}
							num2 = 0;
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_047f;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							{
								if (cAnimEyeAndBrowTransClip._entered)
								{
									break;
								}
								num2 = 3;
								continue;
							}
							IL_047f:
							num2 = 6;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimEyeAndBrowTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimEyeAndBrowTransClip cAnimEyeAndBrowTransClip = <>4__this;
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
							eTTask = ((ETTask)(((Slate.ActionClip)(cAnimEyeAndBrowTransClip)).OnEnterAsync())).GetAwaiter();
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
				int num = 1;
				CharacterFaceAssetRoute.EyeAndBrowAssetRef eyeAndBrowAssetRef = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return eyeAndBrowAssetRef.Detail;
					}
					if (CharacterFaceAssetRoute.TryGetEyeAndBrowAsset((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))), (((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(this)).GetCfg().animClipKey), out *(CharacterFaceAssetRoute.EyeAndBrowAssetRef*)((UIntPtr)(&eyeAndBrowAssetRef))))
					{
						num = 0;
						continue;
					}
					return "眉眼动作配置";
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
					default:
					{
						float num2 = Mathf.Max((((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(this)).GetCfg().eyesBlendInDuration), (((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(this)).GetCfg().eyebrowBlendInDuration));
						if (!(_length > num2))
						{
							return num2;
						}
						break;
					}
					case 1:
						return _length;
					}
					num = 1;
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
				return Mathf.Max((((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(this)).GetCfg().eyesBlendInDuration), (((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(this)).GetCfg().eyebrowBlendInDuration));
			}
			set
			{
			}
		}

		protected override void OnCreate()
		{
			int num = 1;
			List<CEditorEyeAndBrowAssets> list2 = default;
			List<CEditorEyeAndBrowAssets> list = default;
			Func<CEditorEyeAndBrowAssets, bool> func = default;
			while (true)
			{
				List<CEditorEyeAndBrowAssets> list3;
				Func<CEditorEyeAndBrowAssets, bool> func2;
				switch (num)
				{
				case 0:
					list3 = list2;
					func2 = (<>c.<>9__11_0 = (CEditorEyeAndBrowAssets x) => ((CEditorEyeAndBrowAssets)(x)).IsReady);
					goto IL_0111;
				case 4:
					list = ((IEnumerable<CEditorEyeAndBrowAssets>)(((IEnumerable<CEditorEyeAndBrowAssets>)(list2)).Where((Func<CEditorEyeAndBrowAssets, bool>)(func)))).ToList();
					if (list != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(this)).GetCfg().animClipKey = ((CEditorEyeAndBrowAssets)(list[ExprUtility.Multiply((-1691519837), (0))])).ID;
					return;
				default:
					((Slate.ActionClip)(this)).OnCreate();
					list3 = ((TbCEditorEyeAndBrowAssets)(((Tables)(CfgManager.tables)).TbCEditorEyeAndBrowAssets)).DataList;
					func2 = <>c.<>9__11_0;
					if (func2 == null)
					{
						func = func2;
						list2 = list3;
						num = 0;
						break;
					}
					goto IL_0111;
				case 3:
					{
						if (list.Count > 0)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_0111:
					func = func2;
					list2 = list3;
					num = 4;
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
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimEyeAndBrowTransClip.<Prepare>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__13))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimEyeAndBrowTransClip.<OnEnterAsync>d__13*)((UIntPtr)(&obj)));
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
			_entered = (byte)(0) != 0;
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 2;
			FaceBindingVersion faceBindingVersion = default;
			int animClipKey = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					CAnimEyeAndBrowTransClip.AppendDependencyFileName((FaceBindingVersion)((int)faceBindingVersion), (animClipKey), (List<string>)(lstRes));
					return;
				default:
					animClipKey = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(this)).GetCfg().animClipKey;
					faceBindingVersion = CharacterFaceAssetRoute.GetFaceAssetVersion((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))));
					num = ((faceBindingVersion == FaceBindingVersion.Unknown) ? 1 : 0);
					break;
				case 1:
					CAnimEyeAndBrowTransClip.AppendDependencyFileName((FaceBindingVersion)(1), (animClipKey), (List<string>)(lstRes));
					CAnimEyeAndBrowTransClip.AppendDependencyFileName((FaceBindingVersion)(2), (animClipKey), (List<string>)(lstRes));
					return;
				}
			}
		}

		private unsafe static void AppendDependencyFileName(FaceBindingVersion version, int animClipKey, List<string> lstRes)
		{
			string fileName = default;
			CharacterFaceAssetRoute.EyeAndBrowAssetRef eyeAndBrowAssetRef = default;
						goto __obf_state_618_default;
			__obf_state_618_2:
				lstRes.Add(fileName);
				return;
			__obf_state_618_default:
				if (CharacterFaceAssetRoute.TryGetEyeAndBrowAssetByVersion((FaceBindingVersion)((int)version), (animClipKey), out *(CharacterFaceAssetRoute.EyeAndBrowAssetRef*)((UIntPtr)(&eyeAndBrowAssetRef))))
				{
					goto __obf_state_618_3;
				}
				return;
			__obf_state_618_3:
				if (eyeAndBrowAssetRef.IsReady)
				{
					goto __obf_state_618_4;
				}
				return;
			__obf_state_618_0:
				if (lstRes.Contains(fileName))
				{
					return;
				}
				goto __obf_state_618_2;
			__obf_state_618_4:
				fileName = eyeAndBrowAssetRef.FileName;
				if (string.IsNullOrEmpty(fileName))
				{
					return;
				}
				goto __obf_state_618_0;


		}

		public void GetBlendShapeDependencies(out ActorGroup outGroup, List<string> outNames)
		{
			int num = 2;
			int animClipKey = default;
			FaceBindingVersion faceBindingVersion = default;
			while (true)
			{
				switch (num)
				{
				default:
					outGroup = FaceClipPreloadUtil.ResolveOwningActorGroup((Transform)(((UnityEngine.Component)(this)).transform));
					animClipKey = ((BaseDialogueActorActionClip<CAnimEyeAndBrowTransClipParams>)(this)).GetCfg().animClipKey;
					faceBindingVersion = CharacterFaceAssetRoute.GetFaceAssetVersion((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))));
					num = ((faceBindingVersion != FaceBindingVersion.Unknown) ? 1 : 0);
					break;
				case 1:
					CAnimEyeAndBrowTransClip.AppendEyeAndBrowBlendShapes((FaceBindingVersion)((int)faceBindingVersion), (animClipKey), (List<string>)(outNames));
					return;
				case 0:
					CAnimEyeAndBrowTransClip.AppendEyeAndBrowBlendShapes((FaceBindingVersion)(1), (animClipKey), (List<string>)(outNames));
					CAnimEyeAndBrowTransClip.AppendEyeAndBrowBlendShapes((FaceBindingVersion)(2), (animClipKey), (List<string>)(outNames));
					return;
				}
			}
		}

		private unsafe static void AppendEyeAndBrowBlendShapes(FaceBindingVersion version, int animClipKey, List<string> outNames)
		{
			CharacterFaceAssetRoute.EyeAndBrowAssetRef eyeAndBrowAssetRef = default;
						goto __obf_state_619_default;
			__obf_state_619_default:
				if (CharacterFaceAssetRoute.TryGetEyeAndBrowAssetByVersion((FaceBindingVersion)((int)version), (animClipKey), out *(CharacterFaceAssetRoute.EyeAndBrowAssetRef*)((UIntPtr)(&eyeAndBrowAssetRef))))
				{
					goto __obf_state_619_1;
				}
				return;
			__obf_state_619_3:
				FaceClipPreloadUtil.AppendBlendShapesByClipName((string)(eyeAndBrowAssetRef.FileName), (List<string>)(outNames));
				return;
			__obf_state_619_1:
				if (eyeAndBrowAssetRef.IsReady)
				{
					goto __obf_state_619_2;
				}
				return;
			__obf_state_619_2:
				if (!string.IsNullOrEmpty(eyeAndBrowAssetRef.FileName))
				{
					goto __obf_state_619_3;
				}
				return;


		}
	}
}
