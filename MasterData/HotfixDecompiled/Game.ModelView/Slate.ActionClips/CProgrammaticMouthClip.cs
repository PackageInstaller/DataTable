namespace Slate.ActionClips
{
	[Name("面部说话口型配置")]
	[Attachable(new System.Type[] { typeof(CProgrammaticMouthTrack) })]
	[Category("C类编辑器")]
	public class CProgrammaticMouthClip : BaseDialogueActorActionClip<CProgrammaticMouthClipParams>, ICutscenePreload, ICutscenePreloadBlendShape
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorMouthAssets, bool> <>9__3_0;

			internal bool <OnCreate>b__3_0(CEditorMouthAssets x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((CEditorMouthAssets)(x)).ID - ExprUtility.Multiply((-1222258517), (-646131112)) > 0;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((((CEditorMouthAssets)(x)).ID - 200 >= 100) ? 1 : 2);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CProgrammaticMouthClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CProgrammaticMouthClip cProgrammaticMouthClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 5);
					ETTask eTTask = default;
					uLipSyncBlendShape uLipSyncBlendShape2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							string[] array = MouthClipUtility.GetLipsyncBsNames((((BaseDialogueActorActionClip<CProgrammaticMouthClipParams>)(cProgrammaticMouthClip)).GetCfg().animClipKey));
							float[] array2 = MouthClipUtility.GetLipsyncBsMaxWeights((((BaseDialogueActorActionClip<CProgrammaticMouthClipParams>)(cProgrammaticMouthClip)).GetCfg().animClipKey));
							((uLipSyncBlendShape)(uLipSyncBlendShape2)).UpdateLipsyncBlendShapes((array), (array2));
							break;
						}
						case 0:
							((ETTask)(eTTask)).GetResult();
							cProgrammaticMouthClip.performer = ((Slate.ActionClip)(cProgrammaticMouthClip)).GetActor();
							((GameObject)(cProgrammaticMouthClip.performer)).GetComponent<CharacterPerformMaster>();
							uLipSyncBlendShape2 = ((GameObject)(cProgrammaticMouthClip.performer)).GetComponent<uLipSyncBlendShape>();
							if (((BaseDialogueActorActionClip<CProgrammaticMouthClipParams>)(cProgrammaticMouthClip)).GetCfg().animClipKey < 0)
							{
								break;
							}
							num2 = 3;
							continue;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_009b;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009b;
						case 3:
							{
								FaceClipPreloadUtil.EnsureFaceShapesLoadedSync((ICutscenePreloadBlendShape)(cProgrammaticMouthClip));
								if ((UnityEngine.Object)(uLipSyncBlendShape2) != (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_009b:
							num2 = 0;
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

		private GameObject performer;

		public unsafe override string info
		{
			get
			{
				int num = 1;
				CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (CharacterFaceAssetRoute.TryGetMouthAsset((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))), (((BaseDialogueActorActionClip<CProgrammaticMouthClipParams>)(this)).GetCfg().animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
						{
							break;
						}
						return "面部说话口型配置";
					case 0:
						return mouthAssetRef.Detail;
					}
					num = 0;
				}
			}
		}

		protected override void OnCreate()
		{
			int num = 1;
			List<CEditorMouthAssets> list = default;
			List<CEditorMouthAssets> list3 = default;
			Func<CEditorMouthAssets, bool> func2 = default;
			while (true)
			{
				List<CEditorMouthAssets> list2;
				Func<CEditorMouthAssets, bool> func;
				switch (num)
				{
				case 4:
					((BaseDialogueActorActionClip<CProgrammaticMouthClipParams>)(this)).GetCfg().animClipKey = ((CEditorMouthAssets)(list[0])).ID;
					return;
				case 0:
					list2 = list3;
					func = (<>c.<>9__3_0 = (CEditorMouthAssets x) =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((((CEditorMouthAssets)(x)).ID - 200 >= 100) ? 1 : 2);
								break;
							case 2:
								return ((CEditorMouthAssets)(x)).ID - ExprUtility.Multiply((-1222258517), (-646131112)) > 0;
							case 1:
								return (byte)(0) != 0;
							}
						}
					});
					goto IL_00fc;
				case 2:
					list = ((IEnumerable<CEditorMouthAssets>)(((IEnumerable<CEditorMouthAssets>)(list3)).Where((Func<CEditorMouthAssets, bool>)(func2)))).ToList();
					if (list != null)
					{
						num = 3;
						break;
					}
					return;
				default:
					((Slate.ActionClip)(this)).OnCreate();
					list2 = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).DataList;
					func = <>c.<>9__3_0;
					if (func == null)
					{
						func2 = func;
						list3 = list2;
						num = 0;
						break;
					}
					goto IL_00fc;
				case 3:
					{
						if (list.Count > 0)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_00fc:
					func2 = func;
					list3 = list2;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__4))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CProgrammaticMouthClip.<OnEnterAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 1;
			FaceBindingVersion faceBindingVersion = default;
			int animClipKey = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					CProgrammaticMouthClip.AppendDependencyFileName((FaceBindingVersion)((int)faceBindingVersion), (animClipKey), (List<string>)(lstRes));
					return;
				default:
					animClipKey = ((BaseDialogueActorActionClip<CProgrammaticMouthClipParams>)(this)).GetCfg().animClipKey;
					faceBindingVersion = CharacterFaceAssetRoute.GetFaceAssetVersion((GameObject)(FaceClipPreloadUtil.ResolveFaceModelActor((Slate.ActionClip)(this))));
					num = ((faceBindingVersion == FaceBindingVersion.Unknown) ? 0 : 2);
					break;
				case 0:
					CProgrammaticMouthClip.AppendDependencyFileName((FaceBindingVersion)(1), (animClipKey), (List<string>)(lstRes));
					CProgrammaticMouthClip.AppendDependencyFileName((FaceBindingVersion)(2), (animClipKey), (List<string>)(lstRes));
					return;
				}
			}
		}

		private unsafe static void AppendDependencyFileName(FaceBindingVersion version, int animClipKey, List<string> lstRes)
		{
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
			string fileName = default;
						goto __obf_state_634_default;
			__obf_state_634_3:
				if (mouthAssetRef.IsReady)
				{
					goto __obf_state_634_2;
				}
				return;
			__obf_state_634_2:
				fileName = mouthAssetRef.FileName;
				if (!string.IsNullOrEmpty(fileName))
				{
					goto __obf_state_634_0;
				}
				return;
			__obf_state_634_4:
				lstRes.Add(fileName);
				return;
			__obf_state_634_0:
				if (!lstRes.Contains(fileName))
				{
					goto __obf_state_634_4;
				}
				return;
			__obf_state_634_default:
				if (CharacterFaceAssetRoute.TryGetMouthAssetByVersion((FaceBindingVersion)((int)version), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
				{
					goto __obf_state_634_3;
				}
				return;


		}

		public void GetBlendShapeDependencies(out ActorGroup outGroup, List<string> outNames)
		{
			string[] array = default;
			int num2 = default;
						goto __obf_state_635_default;
			__obf_state_635_1:
				CProgrammaticMouthClip.AppendIfNotEmpty((List<string>)(outNames), (string)(array[num2]));
				num2 += 1;
				goto IL_0040;
			__obf_state_635_0:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_635_1;
			__obf_state_635_default:
				{
					outGroup = FaceClipPreloadUtil.ResolveOwningActorGroup((Transform)(((UnityEngine.Component)(this)).transform));
					array = MouthClipUtility.GetLipsyncBsNames((((BaseDialogueActorActionClip<CProgrammaticMouthClipParams>)(this)).GetCfg().animClipKey));
					num2 = 0;
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_635_0;


		}

		private static void AppendIfNotEmpty(List<string> list, string s)
		{
						goto __obf_state_636_default;
			__obf_state_636_default:
				if (!string.IsNullOrEmpty(s))
				{
					goto __obf_state_636_1;
				}
				return;
			__obf_state_636_1:
				if (s.Equals("None", (StringComparison)5))
				{
					return;
				}
				goto __obf_state_636_0;
			__obf_state_636_0:
				list.Add(s);
				return;


		}
	}
}
