namespace Slate.ActionClips
{
	[Name("面部嘴巴Idle资产配置")]
	[Attachable(new System.Type[] { typeof(CAnimMouthTransTrack) })]
	[Category("C类编辑器")]
	public class CAnimMouthTransClip : BaseDialogueActorActionClip<CAnimMouthTransClipParams>, ICutscenePreload, ICutscenePreloadBlendShape, IPrepareAbleClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorMouthAssets, bool> <>9__12_0;

			public static Func<CEditorMouthAssets, bool> <>9__12_1;

			internal bool <OnCreate>b__12_0(CEditorMouthAssets x)
			{
								goto __obf_state_630_default;
				__obf_state_630_default:
					if (((CEditorMouthAssets)(x)).IsReady)
					{
						goto __obf_state_630_3;
					}
					goto IL_001e;
				__obf_state_630_0:
					return ExprUtility.Subtract((((CEditorMouthAssets)(x)).ID), (ExprUtility.Add((-2060908889), (2060908989)))) > 0;
				__obf_state_630_3:
					if (((CEditorMouthAssets)(x)).ID - (100) < ExprUtility.Add((-2060908889), (2060908989)))
					{
						goto __obf_state_630_0;
					}
					goto IL_001e;
				__obf_state_630_2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_001e:
					goto __obf_state_630_2;


			}

			internal bool <OnCreate>b__12_1(CEditorMouthAssets x)
			{
				return ((CEditorMouthAssets)(x)).ID == 113;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimMouthTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimMouthTransClip cAnimMouthTransClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 11 : 7);
					CharacterPerformMaster characterPerformMaster = default;
					uLipSyncBlendShape uLipSyncBlendShape2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							((CharacterPerformMaster)(characterPerformMaster)).MouthTransAnim((MouthPerformConfig)(new MouthPerformConfig
							{
								mouthPerformConfig = 
								{
									animationClip = ((CAnimMouthTransClipParams)(((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg())).GetPreloadedClip((GameObject)(cAnimMouthTransClip.performer)),
									startCutTime = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthStartTime,
									endCutTime = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthEndTime,
									playingMode = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthPlayingMode,
									transABBlendType = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthBlendType,
									transABFullTime = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthBlendInDuration,
									transABCustomCurve = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthBlendCurve,
									transStaticBlendType = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthStaticBlendType,
									transStaticFullTime = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthStaticBlendInDuration,
									transStaticCustomCurve = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthStaticBlendCurve,
									weight = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthWeight,
									mirror = ((byte)(0) != 0)
								}
							}));
							cAnimMouthTransClip._entered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto IL_035d;
						case 4:
							if ((UnityEngine.Object)(uLipSyncBlendShape2) != (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024b;
						default:
							if (cAnimMouthTransClip._entered)
							{
								break;
							}
							num2 = 0;
							continue;
						case 6:
							if (((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().isSetLipSyncBlendShape)
							{
								num2 = 2;
								continue;
							}
							goto IL_02ab;
						case 10:
							if ((UnityEngine.Object)(cAnimMouthTransClip.performer) != (UnityEngine.Object)(null))
							{
								num2 = 9;
								continue;
							}
							goto IL_035d;
						case 0:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_024b;
						case 1:
							FaceClipPreloadUtil.EnsureFaceShapesLoadedSync((ICutscenePreloadBlendShape)(cAnimMouthTransClip));
							FaceClipPreloadUtil.ClearFaceWeights((ICutscenePreloadBlendShape)(cAnimMouthTransClip));
							if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							goto IL_035d;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
						{
							string text = ((CAnimMouthTransClipParams)(((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg())).GetCloseBlendShape((GameObject)(cAnimMouthTransClip.performer));
							float num3 = ((CAnimMouthTransClipParams)(((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg())).GetCloseBlendShapeMaxWeight((GameObject)(cAnimMouthTransClip.performer));
							((uLipSyncBlendShape)(uLipSyncBlendShape2)).UpdateMouthCloseBlendShape((string)(text), (num3), (((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().mouthBlendInDuration));
							break;
						}
						case 2:
						{
							string[] array = MouthClipUtility.GetLipsyncBsNames((((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().animClipKey));
							float[] array2 = MouthClipUtility.GetLipsyncBsMaxWeights((((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().animClipKey));
							((uLipSyncBlendShape)(uLipSyncBlendShape2)).UpdateLipsyncBlendShapes((array), (array2));
							goto IL_02ab;
						}
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								cAnimMouthTransClip.performer = ((Slate.ActionClip)(cAnimMouthTransClip)).GetActor();
								characterPerformMaster = ((GameObject)(cAnimMouthTransClip.performer)).GetComponent<CharacterPerformMaster>();
								uLipSyncBlendShape2 = ((GameObject)(cAnimMouthTransClip.performer)).GetComponent<uLipSyncBlendShape>();
								if (((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(cAnimMouthTransClip)).GetCfg().animClipKey >= 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							IL_024b:
							num2 = 5;
							continue;
							IL_035d:
							num2 = 4;
							continue;
							IL_02ab:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <Prepare>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimMouthTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimMouthTransClip cAnimMouthTransClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((Slate.ActionClip)(cAnimMouthTransClip)).OnEnterAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f5;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f5;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f5:
							num2 = 2;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const int DefaultMouthAnimClipKey = 113;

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
					case 1:
						return mouthAssetRef.Detail;
					}
					if (CharacterFaceAssetRoute.TryGetMouthAsset((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))), (((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(this)).GetCfg().animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
					{
						num = 1;
						continue;
					}
					return "面部嘴巴Idle资产配置";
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
						return ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(this)).GetCfg().mouthBlendInDuration;
					case 1:
						return _length;
					}
					num = ((_length > ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(this)).GetCfg().mouthBlendInDuration) ? 1 : 2);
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
				return ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(this)).GetCfg().mouthBlendInDuration;
			}
			set
			{
			}
		}

		protected override void OnCreate()
		{
			int num = 2;
			CEditorMouthAssets cEditorMouthAssets = default;
			List<CEditorMouthAssets> list4 = default;
			Func<CEditorMouthAssets, bool> func3 = default;
			CAnimMouthTransClipParams cAnimMouthTransClipParams2 = default;
			Func<CEditorMouthAssets, bool> func4 = default;
			List<CEditorMouthAssets> list2 = default;
			List<CEditorMouthAssets> list5 = default;
			CAnimMouthTransClipParams cAnimMouthTransClipParams4 = default;
			int animClipKey = default;
			while (true)
			{
				List<CEditorMouthAssets> list;
				Func<CEditorMouthAssets, bool> func;
				CAnimMouthTransClipParams cAnimMouthTransClipParams;
				int num2;
				List<CEditorMouthAssets> list3;
				Func<CEditorMouthAssets, bool> func2;
				switch (num)
				{
				case 3:
				{
					cEditorMouthAssets = ((IEnumerable<CEditorMouthAssets>)(list4)).FirstOrDefault((Func<CEditorMouthAssets, bool>)(func3));
					CAnimMouthTransClipParams cAnimMouthTransClipParams3 = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(this)).GetCfg();
					if (cEditorMouthAssets == null)
					{
						cAnimMouthTransClipParams2 = cAnimMouthTransClipParams3;
						num = 7;
					}
					else
					{
						cAnimMouthTransClipParams2 = cAnimMouthTransClipParams3;
						num = 4;
					}
					break;
				}
				default:
					((Slate.ActionClip)(this)).OnCreate();
					list = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).DataList;
					func = <>c.<>9__12_0;
					if (func == null)
					{
						func4 = func;
						list2 = list;
						num = 8;
						break;
					}
					goto IL_016a;
				case 6:
					list5 = ((IEnumerable<CEditorMouthAssets>)(((IEnumerable<CEditorMouthAssets>)(list2)).Where((Func<CEditorMouthAssets, bool>)(func4)))).ToList();
					if (list5.Count > 0)
					{
						num = 0;
						break;
					}
					return;
				case 5:
					cAnimMouthTransClipParams4.animClipKey = animClipKey;
					return;
				case 7:
					cAnimMouthTransClipParams = cAnimMouthTransClipParams2;
					num2 = ((CEditorMouthAssets)(list5[0])).ID;
					goto IL_01b0;
				case 0:
					list3 = list5;
					func2 = <>c.<>9__12_1;
					if (func2 == null)
					{
						func3 = func2;
						list4 = list3;
						num = 1;
						break;
					}
					goto IL_0187;
				case 1:
					list3 = list4;
					func2 = (<>c.<>9__12_1 = (CEditorMouthAssets x) => ((CEditorMouthAssets)(x)).ID == 113);
					goto IL_0187;
				case 8:
					list = list2;
					func = (<>c.<>9__12_0 = (CEditorMouthAssets x) =>
					{
												goto __obf_state_631_default;
						__obf_state_631_default:
							if (((CEditorMouthAssets)(x)).IsReady)
							{
								goto __obf_state_631_3;
							}
							goto IL_001e;
						__obf_state_631_0:
							return ExprUtility.Subtract((((CEditorMouthAssets)(x)).ID), (ExprUtility.Add((-2060908889), (2060908989)))) > 0;
						__obf_state_631_3:
							if (((CEditorMouthAssets)(x)).ID - (100) < ExprUtility.Add((-2060908889), (2060908989)))
							{
								goto __obf_state_631_0;
							}
							goto IL_001e;
						__obf_state_631_2:
							{
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
						IL_001e:
							goto __obf_state_631_2;


					});
					goto IL_016a;
				case 4:
					{
						cAnimMouthTransClipParams = cAnimMouthTransClipParams2;
						num2 = ((CEditorMouthAssets)(cEditorMouthAssets)).ID;
						goto IL_01b0;
					}
					IL_0187:
					func3 = func2;
					list4 = list3;
					num = 3;
					break;
					IL_01b0:
					animClipKey = num2;
					cAnimMouthTransClipParams4 = cAnimMouthTransClipParams;
					num = 5;
					break;
					IL_016a:
					func4 = func;
					list2 = list;
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__13))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimMouthTransClip.<Prepare>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__14))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimMouthTransClip.<OnEnterAsync>d__14*)((UIntPtr)(&obj)));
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
			FaceBindingVersion faceBindingVersion = default;
			int animClipKey = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					CAnimMouthTransClip.AppendDependencyFileName((FaceBindingVersion)((int)faceBindingVersion), (animClipKey), (List<string>)(lstRes));
					return;
				default:
					animClipKey = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(this)).GetCfg().animClipKey;
					faceBindingVersion = CharacterFaceAssetRoute.GetFaceAssetVersion((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))));
					num = ((faceBindingVersion != FaceBindingVersion.Unknown) ? 1 : 0);
					break;
				case 0:
					CAnimMouthTransClip.AppendDependencyFileName((FaceBindingVersion)(1), (animClipKey), (List<string>)(lstRes));
					CAnimMouthTransClip.AppendDependencyFileName((FaceBindingVersion)(2), (animClipKey), (List<string>)(lstRes));
					return;
				}
			}
		}

		private unsafe static void AppendDependencyFileName(FaceBindingVersion version, int animClipKey, List<string> lstRes)
		{
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
			string fileName = default;
						goto __obf_state_632_default;
			__obf_state_632_2:
				if (mouthAssetRef.IsReady)
				{
					goto __obf_state_632_1;
				}
				return;
			__obf_state_632_4:
				lstRes.Add(fileName);
				return;
			__obf_state_632_default:
				if (CharacterFaceAssetRoute.TryGetMouthAssetByVersion((FaceBindingVersion)((int)version), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
				{
					goto __obf_state_632_2;
				}
				return;
			__obf_state_632_1:
				fileName = mouthAssetRef.FileName;
				if (string.IsNullOrEmpty(fileName))
				{
					return;
				}
				goto __obf_state_632_0;
			__obf_state_632_0:
				if (lstRes.Contains(fileName))
				{
					return;
				}
				goto __obf_state_632_4;


		}

		public void GetBlendShapeDependencies(out ActorGroup outGroup, List<string> outNames)
		{
			int num = 6;
			int animClipKey = default;
			FaceBindingVersion faceBindingVersion = default;
			int num2 = default;
			string[] array = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				default:
					outGroup = FaceClipPreloadUtil.ResolveOwningActorGroup((Transform)(((UnityEngine.Component)(this)).transform));
					animClipKey = ((BaseDialogueActorActionClip<CAnimMouthTransClipParams>)(this)).GetCfg().animClipKey;
					faceBindingVersion = CharacterFaceAssetRoute.GetFaceAssetVersion((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))));
					num = ((faceBindingVersion == FaceBindingVersion.Unknown) ? 4 : 1);
					continue;
				case 1:
					flag = CAnimMouthTransClip.AppendMouthBlendShapes((FaceBindingVersion)((int)faceBindingVersion), (animClipKey), (List<string>)(outNames));
					break;
				case 4:
					flag = CAnimMouthTransClip.AppendMouthBlendShapes((FaceBindingVersion)(1), (animClipKey), (List<string>)(outNames));
					flag |= CAnimMouthTransClip.AppendMouthBlendShapes((FaceBindingVersion)(2), (animClipKey), (List<string>)(outNames));
					break;
				case 7:
					num2 = 0;
					goto IL_00d2;
				case 3:
					UnityEngine.Debug.Log((string.Format("BSLOG [MouthDep] animClipKey={0} bsNames=[{1}]", animClipKey, string.Join(",", array))));
					goto IL_0121;
				case 5:
					CAnimMouthTransClip.AppendIfNotEmpty((List<string>)(outNames), (string)(array[num2]));
					num2 += 1;
					goto IL_00d2;
				case 0:
					if (num2 < array.Length)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					{
						array = MouthClipUtility.GetLipsyncBsNames((animClipKey));
						if (BlendShapeOptPrefs.VerboseLogging)
						{
							num = 3;
							continue;
						}
						goto IL_0121;
					}
					IL_0121:
					num = 7;
					continue;
					IL_00d2:
					num = 0;
					continue;
				}
				if (!flag)
				{
					break;
				}
				num = 2;
			}
		}

		private unsafe static bool AppendMouthBlendShapes(FaceBindingVersion version, int animClipKey, List<string> outNames)
		{
			int num = 4;
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!string.IsNullOrEmpty(mouthAssetRef.FileName))
					{
						num = 2;
						break;
					}
					goto IL_0026;
				case 2:
					FaceClipPreloadUtil.AppendBlendShapesByClipName((string)(mouthAssetRef.FileName), (List<string>)(outNames));
					goto IL_0026;
				case 0:
					if (mouthAssetRef.IsReady)
					{
						num = 1;
						break;
					}
					goto IL_0026;
				default:
					num = ((!CharacterFaceAssetRoute.TryGetMouthAssetByVersion((FaceBindingVersion)((int)version), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef)))) ? 3 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					{
						CAnimMouthTransClip.AppendIfNotEmpty((List<string>)(outNames), (string)(mouthAssetRef.CloseBS));
						return (byte)(1) != 0;
					}
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		private static void AppendIfNotEmpty(List<string> list, string s)
		{
						goto __obf_state_633_default;
			__obf_state_633_default:
				if (!string.IsNullOrEmpty(s))
				{
					goto __obf_state_633_2;
				}
				return;
			__obf_state_633_2:
				if (!s.Equals("None", (StringComparison)5))
				{
					goto __obf_state_633_0;
				}
				return;
			__obf_state_633_0:
				list.Add(s);
				return;


		}
	}
}
