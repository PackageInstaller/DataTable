namespace VGame.FunctionView
{
	[RequireComponent(typeof(Transform))]
	public class SceneCharacterManager : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateCharacters>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneCharacterManager <>4__this;

			public bool isWin;

			public (string characterPath, string anim, string anim2, List<string> hideParts, float WinCreateYoffset, float FailCreateYoffset)[] charaterIdAnimInfos;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneCharacterManager sceneCharacterManager = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 18);
					CharMaterialController charMaterialController = default;
					int num3 = default;
					GameObject gameObject = default;
					ETTask eTTask = default;
					Transform transform = default;
					float y = default;
					(string, string, string, List<string>, float, float) tuple = default;
					CharacterFormShowGroup characterFormShowGroup2 = default;
					GameObject gameObject2 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							charMaterialController.UseBaseOutlineColor = (byte)(1) != 0;
							((CharMaterialController)(charMaterialController)).SwitchFaceLod((ExprUtility.Multiply((-1691519837), (0))));
							goto IL_02dd;
						case 21:
							num2 = ((num3 >= charaterIdAnimInfos.Length) ? 17 : 2);
							continue;
						case 25:
							((GameObject)(((UnityEngine.Component)(sceneCharacterManager.Camera)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_0272;
						case 16:
							((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
							if ((UnityEngine.Object)(gameObject))
							{
								num2 = 12;
								continue;
							}
							goto IL_00af;
						case 17:
							((GameObject)(((UnityEngine.Component)(sceneCharacterManager.winFlag)).gameObject)).SetActive(((isWin ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(sceneCharacterManager.failFlag)).gameObject)).SetActive(((((isWin ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							eTTask = ((ETTask)(((SceneCharacterManager)(sceneCharacterManager)).LoadSettleAnimClips())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_02a1;
						case 9:
							num3 += 1;
							goto IL_042f;
						case 1:
							if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto IL_00af;
						case 24:
							transform = sceneCharacterManager.characterFailPositions[num3];
							y = tuple.Item6;
							goto IL_020a;
						case 5:
							y = tuple.Item5;
							transform = sceneCharacterManager.characterWinPositions[num3];
							if (!isWin)
							{
								num2 = 26;
								continue;
							}
							goto IL_020a;
						case 23:
							if (charaterIdAnimInfos.Length == 0)
							{
								break;
							}
							num2 = 15;
							continue;
						case 14:
							((CharacterFormShowGroup)(characterFormShowGroup2)).Apply((0));
							goto case 19;
						case 12:
							((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((Transform)(((GameObject)(gameObject)).transform)).localPosition = (new Vector3(1913848805, y, 1913848805));
							((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
							if (((UnityEngine.Object)(gameObject2)).name.StartsWith("YiWan_", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
							{
								num2 = 22;
								continue;
							}
							goto case 19;
						case 7:
							gameObject = UnityEngine.Object.Instantiate((GameObject)(gameObject2));
							charMaterialController = ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							goto IL_02dd;
						case 8:
							gameObject2 = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(tuple.Item1));
							if (!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto IL_00af;
						case 2:
							tuple = charaterIdAnimInfos[num3];
							if (!string.IsNullOrWhiteSpace(tuple.Item1))
							{
								num2 = 6;
								continue;
							}
							goto IL_00af;
						case 22:
						{
							CharacterFormShowGroup characterFormShowGroup = ((GameObject)(gameObject)).GetComponent<CharacterFormShowGroup>();
							if ((object)characterFormShowGroup == null)
							{
								characterFormShowGroup2 = characterFormShowGroup;
								num2 = 19;
							}
							else
							{
								characterFormShowGroup2 = characterFormShowGroup;
								num2 = 14;
							}
							continue;
						}
						case 19:
							num2 = 13;
							continue;
						case 26:
							if (num3 >= sceneCharacterManager.characterFailPositions.Length)
							{
								break;
							}
							num2 = 24;
							continue;
						case 10:
							((SceneCharacterManager)(sceneCharacterManager)).SetBattleResult(((isWin ? ((byte)1) : ((byte)0))) != 0);
							if (charaterIdAnimInfos == null)
							{
								break;
							}
							num2 = 23;
							continue;
						case 13:
							((SceneCharacterManager)(sceneCharacterManager)).HideParts((GameObject)(gameObject), (List<string>)(tuple.Item4));
							sceneCharacterManager.characters[num3] = gameObject;
							goto IL_00af;
						case 20:
							if (num3 >= sceneCharacterManager.characterWinPositions.Length)
							{
								break;
							}
							num2 = 5;
							continue;
						case 15:
							sceneCharacterManager.isShowing = (byte)(0) != 0;
							sceneCharacterManager.characters = new GameObject[charaterIdAnimInfos.Length];
							sceneCharacterManager.charaterIdAnimInfos = charaterIdAnimInfos;
							num3 = 0;
							goto IL_042f;
						case 6:
							if (!string.IsNullOrWhiteSpace(tuple.Item2))
							{
								num2 = 20;
								continue;
							}
							goto IL_00af;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a1;
						default:
							if ((UnityEngine.Object)(sceneCharacterManager.Camera))
							{
								num2 = 25;
								continue;
							}
							goto IL_0272;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_020a:
							num2 = 8;
							continue;
							IL_042f:
							num2 = 21;
							continue;
							IL_02a1:
							num2 = 4;
							continue;
							IL_02dd:
							num2 = 16;
							continue;
							IL_00af:
							num2 = 9;
							continue;
							IL_0272:
							num2 = 10;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadSettleAnimClips>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneCharacterManager <>4__this;

			private int <i>5__2;

			private (string characterPath, string anim, string anim2, List<string> hideParts, float WinCreateYoffset, float FailCreateYoffset) <info>5__3;

			private AnimationClip[] <>7__wrap3;

			private int <>7__wrap4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneCharacterManager sceneCharacterManager = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 15 : 9);
					ETTask<AnimationClip> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<AnimationClip>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
							if ((UnityEngine.Object)(sceneCharacterManager) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 14;
							break;
						case 21:
							if (sceneCharacterManager.charaterIdAnimInfos != null)
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
						case 14:
							<info>5__3 = default;
							goto IL_0535;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 22 : 21);
							break;
						case 24:
							if (!(UnityEngine.Object)(sceneCharacterManager.characters[<i>5__2]) == (UnityEngine.Object)(null))
							{
								num2 = 12;
								break;
							}
							goto IL_0535;
						case 16:
							if (sceneCharacterManager.characters != null)
							{
								num2 = 24;
								break;
							}
							goto IL_0535;
						case 3:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<AnimationClip>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							if (sceneCharacterManager.charaterIdAnimInfos.Length != 0)
							{
								num2 = 8;
								break;
							}
							goto end_IL_0037;
						case 7:
							if (sceneCharacterManager.loopClips.Length == sceneCharacterManager.charaterIdAnimInfos.Length)
							{
								goto IL_02dc;
							}
							goto IL_03f8;
						case 20:
							if (!string.IsNullOrWhiteSpace(<info>5__3.anim2))
							{
								num2 = 10;
								break;
							}
							goto IL_029e;
						case 9:
							eTTask = (ETTask<AnimationClip>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0529;
						case 0:
						{
							AnimationClip animationClip = ((ETTask<AnimationClip>)(eTTask)).GetResult();
							<>7__wrap3[<>7__wrap4] = animationClip;
							<>7__wrap3 = null;
							goto IL_029e;
						}
						case 13:
						{
							AnimationClip animationClip = ((ETTask<AnimationClip>)(eTTask)).GetResult();
							<>7__wrap3[<>7__wrap4] = animationClip;
							<>7__wrap3 = null;
							goto IL_03ec;
						}
						case 17:
							<>7__wrap3 = sceneCharacterManager.loopClips;
							<>7__wrap4 = <i>5__2;
							eTTask = ((ETTask<AnimationClip>)(((YIUILoader)(YIUILoader.Instance)).LoadAssetAsync<AnimationClip>((string)(<info>5__3.anim), (string)("SceneCharacterManager")))).GetAwaiter();
							if (!((ETTask<AnimationClip>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0529;
						case 2:
						{
							int num3 = <i>5__2;
							<i>5__2 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_0114;
						}
						case 11:
							<i>5__2 = 0;
							goto IL_0114;
						case 12:
							<info>5__3 = sceneCharacterManager.charaterIdAnimInfos[<i>5__2];
							if ((UnityEngine.Object)(sceneCharacterManager.loopClips[<i>5__2]) == (UnityEngine.Object)(null))
							{
								num2 = 6;
								break;
							}
							goto IL_03ec;
						case 6:
							if (!string.IsNullOrWhiteSpace(<info>5__3.anim))
							{
								num2 = 17;
								break;
							}
							goto IL_03ec;
						case 8:
							if (sceneCharacterManager.loopClips != null)
							{
								num2 = 7;
								break;
							}
							goto IL_03f8;
						case 19:
							sceneCharacterManager.loopClips = new AnimationClip[sceneCharacterManager.charaterIdAnimInfos.Length];
							sceneCharacterManager.enterClips = new AnimationClip[sceneCharacterManager.charaterIdAnimInfos.Length];
							goto IL_02dc;
						case 10:
							<>7__wrap3 = sceneCharacterManager.enterClips;
							<>7__wrap4 = <i>5__2;
							eTTask = ((ETTask<AnimationClip>)(((YIUILoader)(YIUILoader.Instance)).LoadAssetAsync<AnimationClip>((string)(<info>5__3.anim2), (string)("SceneCharacterManager")))).GetAwaiter();
							if (!((ETTask<AnimationClip>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_01c4;
						case 23:
							if (<i>5__2 < sceneCharacterManager.charaterIdAnimInfos.Length)
							{
								num2 = 16;
								break;
							}
							goto end_IL_0037;
						case 22:
							eTTask = (ETTask<AnimationClip>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c4;
						case 1:
							{
								if ((UnityEngine.Object)(sceneCharacterManager.enterClips[<i>5__2]) == (UnityEngine.Object)(null))
								{
									num2 = 20;
									break;
								}
								goto IL_029e;
							}
							IL_0535:
							num2 = 2;
							break;
							IL_01c4:
							num2 = 0;
							break;
							IL_0114:
							num2 = 23;
							break;
							IL_03ec:
							num2 = 1;
							break;
							IL_0529:
							num2 = 13;
							break;
							IL_029e:
							num2 = 18;
							break;
							IL_03f8:
							num2 = 19;
							break;
							IL_02dc:
							num2 = 11;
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
		private struct <PlayEnterAnimation>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneCharacterManager <>4__this;

			private bool <inBattle>5__2;

			private int <i>5__3;

			private GameObject <tempCharObj>5__4;

			private (string characterPath, string anim, string anim2, List<string> hideParts, float WinCreateYoffset, float FailCreateYoffset) <info>5__5;

			private CharacterAnimator <characterAnimator>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneCharacterManager sceneCharacterManager = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 20 : 37);
					int num12 = default;
					ETTask eTTask = default;
					ref <PlayEnterAnimation>d__20 reference = default;
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					ref <PlayEnterAnimation>d__20 reference2 = default;
					int num8 = default;
					int num4 = default;
					int num6 = default;
					AnimationClip animationClip = default;
					int num15 = default;
					float num7 = default;
					int num10 = default;
					AnimationClip animationClip2 = default;
					BattleSettleCameraAnimController battleSettleCameraAnimController = default;
					while (true)
					{
						int num11;
						object obj;
						ref <PlayEnterAnimation>d__20 reference3;
						int num16;
						int num5;
						int num3;
						int num9;
						switch (num2)
						{
						case 17:
							num11 = num12;
							obj = sceneCharacterManager.loopClips[<i>5__3];
							goto IL_0804;
						case 25:
							((ETTask)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(sceneCharacterManager) == (UnityEngine.Object)(null))
							{
								num2 = 33;
								continue;
							}
							goto end_IL_0037;
						case 12:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 30:
							if (sceneCharacterManager.charaterIdAnimInfos.Length == 0)
							{
								goto end_IL_0037;
							}
							num2 = 4;
							continue;
						case 3:
							reference3 = ref reference;
							num16 = (((BattleWorldSnapshot)(battleWorldSnapshot2)).InBattle ? 1 : 0);
							goto IL_07ca;
						case 5:
							((AnimancerComponent)(<characterAnimator>5__6)).Play((AnimationClip)(sceneCharacterManager.loopClips[<i>5__3]));
							goto IL_0254;
						case 19:
							<info>5__5 = sceneCharacterManager.charaterIdAnimInfos[<i>5__3];
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_0122;
						case 24:
							<tempCharObj>5__4 = null;
							<info>5__5 = default;
							<characterAnimator>5__6 = null;
							goto IL_0508;
						case 9:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(sceneCharacterManager) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 28;
							continue;
						case 6:
							reference2.<inBattle>5__2 = (byte)num8 != 0;
							<i>5__3 = sceneCharacterManager.charaterIdAnimInfos.Length - (1);
							goto IL_0786;
						case 23:
							num5 = num4;
							if (num5 != 0)
							{
								num6 = num5;
								num2 = 36;
								continue;
							}
							break;
						case 26:
							num3 = num4;
							((AnimancerComponent)(<characterAnimator>5__6)).Play((AnimationClip)(animationClip));
							((AnimancerComponent)(<characterAnimator>5__6)).Evaluate();
							goto IL_0822;
						case 33:
							if (!sceneCharacterManager.isShowing)
							{
								goto end_IL_0037;
							}
							goto IL_069d;
						case 29:
						{
							int num17 = num15;
							if (num17 == 0)
							{
								num12 = num17;
								num2 = 17;
							}
							else
							{
								num12 = num17;
								num2 = 13;
							}
							continue;
						}
						case 37:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0122;
						case 11:
							if (sceneCharacterManager.charaterIdAnimInfos == null)
							{
								goto end_IL_0037;
							}
							num2 = 30;
							continue;
						case 34:
							if (<i>5__3 < 0)
							{
								goto end_IL_0037;
							}
							num2 = 15;
							continue;
						case 2:
							reference3 = ref reference;
							num16 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_07ca;
						case 28:
							if (!sceneCharacterManager.isShowing)
							{
								goto end_IL_0037;
							}
							num2 = 8;
							continue;
						case 7:
							if ((UnityEngine.Object)(sceneCharacterManager.loopClips[<i>5__3]) != (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							goto IL_0254;
						case 32:
							num9 = 0;
							goto IL_07da;
						case 8:
						{
							((GameObject)(<tempCharObj>5__4)).SetActive((((byte)(1))) != 0);
							<characterAnimator>5__6 = GameObjectExt.GetOrAddComponent<CharacterAnimator>((GameObject)(<tempCharObj>5__4));
							((Animator)(((AnimancerComponent)(<characterAnimator>5__6)).Animator)).applyRootMotion = (((byte)(0))) != 0;
							((CharacterAnimator)(<characterAnimator>5__6)).BindAnimContext();
							bool flag = (string.IsNullOrWhiteSpace(<info>5__5.anim2) ? 1 : 0) == 0;
							num7 = 1913848805;
							num2 = ((!flag) ? 32 : 31);
							continue;
						}
						case 22:
						{
							int num14 = num6;
							DirectorUpdateMode directorUpdateMode = (DirectorUpdateMode)(1);
							((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).PlayHeroEnterEffect((GameObject)(<tempCharObj>5__4), (Func<System.Threading.Tasks.Task>)(null), (DirectorUpdateMode)((int)directorUpdateMode), ((((<inBattle>5__2 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							if (num14 != 0)
							{
								num2 = 35;
								continue;
							}
							goto IL_0508;
						}
						case 36:
							num5 = num6;
							num7 = ((AnimationClip)(sceneCharacterManager.enterClips[<i>5__3])).length;
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c3;
						case 1:
						{
							int num13 = <i>5__3;
							<i>5__3 = ExprUtility.Subtract((num13), (1));
							goto IL_0786;
						}
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 16);
							continue;
						case 13:
							num11 = num12;
							obj = sceneCharacterManager.enterClips[<i>5__3];
							goto IL_0804;
						case 10:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)(num7 * 474423589)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_02c3;
						case 15:
							<tempCharObj>5__4 = sceneCharacterManager.characters[<i>5__3];
							if (!(UnityEngine.Object)(<tempCharObj>5__4) == (UnityEngine.Object)(null))
							{
								num2 = 19;
								continue;
							}
							goto IL_0508;
						case 18:
							num3 = num10;
							animationClip = animationClip2;
							if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
							{
								num4 = num3;
								num2 = 26;
								continue;
							}
							goto IL_0822;
						case 14:
							num2 = 11;
							continue;
						case 31:
							num9 = ((UnityEngine.Object)(sceneCharacterManager.enterClips[<i>5__3]) != (UnityEngine.Object)(null) ? 1 : 0);
							goto IL_07da;
						case 35:
							if (num7 > 1913848805)
							{
								num2 = 10;
								continue;
							}
							goto IL_069d;
						case 4:
						{
							sceneCharacterManager.isShowing = (byte)(1) != 0;
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((ExprUtility.Add((1352395437), (-1215217843))));
							BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.ReadAny((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot2 = battleWorldSnapshot;
							if (battleWorldSnapshot2 != null)
							{
								reference = ref this;
								num2 = 3;
							}
							else
							{
								reference = ref this;
								num2 = 2;
							}
							continue;
						}
						case 21:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 16:
						{
							BattleSettleCameraAnimController battleSettleCameraAnimController2 = ((UnityEngine.Component)(sceneCharacterManager)).GetComponentInChildren<BattleSettleCameraAnimController>((((byte)(1))) != 0);
							if ((object)battleSettleCameraAnimController2 == null)
							{
								battleSettleCameraAnimController = battleSettleCameraAnimController2;
								num2 = 14;
							}
							else
							{
								battleSettleCameraAnimController = battleSettleCameraAnimController2;
								num2 = 27;
							}
							continue;
						}
						case 27:
							{
								((BattleSettleCameraAnimController)(battleSettleCameraAnimController)).Play(((sceneCharacterManager.isWin ? ((byte)1) : ((byte)0))) != 0);
								goto case 14;
							}
							IL_0822:
							num4 = num3;
							num2 = 23;
							continue;
							IL_0786:
							num2 = 34;
							continue;
							IL_0508:
							num2 = 1;
							continue;
							IL_02c3:
							num2 = 25;
							continue;
							IL_0804:
							animationClip2 = (AnimationClip)obj;
							num10 = num11;
							num2 = 18;
							continue;
							IL_0122:
							num2 = 9;
							continue;
							IL_07da:
							num15 = num9;
							num2 = 29;
							continue;
							IL_0254:
							num2 = 24;
							continue;
							IL_07ca:
							num8 = num16;
							reference2 = ref reference3;
							num2 = 6;
							continue;
							IL_069d:
							num2 = 7;
							continue;
						}
						num6 = num5;
						num2 = 22;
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
		private struct <PlayExitAnimation>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneCharacterManager <>4__this;

			private int <i>5__2;

			private GameObject <tempCharObj>5__3;

			private DirectorUpdateMode <updatemode>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneCharacterManager sceneCharacterManager = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 13 : 14);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							((SceneCharacterManager)(sceneCharacterManager)).StopEnterAnimation();
							if (sceneCharacterManager.charaterIdAnimInfos == null)
							{
								goto end_IL_0037;
							}
							num2 = 5;
							break;
						case 12:
							if (((GameObject)(<tempCharObj>5__3)).activeInHierarchy)
							{
								num2 = 7;
								break;
							}
							goto IL_025a;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).PlayHeroExitEffect((GameObject)(<tempCharObj>5__3), (Func<System.Threading.Tasks.Task>)(null), (DirectorUpdateMode)((int)<updatemode>5__4));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_01f5;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018b;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f5;
						case 3:
							if ((UnityEngine.Object)(<tempCharObj>5__3))
							{
								num2 = 12;
								break;
							}
							goto IL_025a;
						case 5:
							if (sceneCharacterManager.charaterIdAnimInfos.Length != 0)
							{
								num2 = 6;
								break;
							}
							goto end_IL_0037;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 10);
							break;
						case 9:
							((ETTask)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(sceneCharacterManager))
							{
								goto end_IL_0037;
							}
							num2 = 3;
							break;
						case 6:
							<i>5__2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_029a;
						case 11:
							if (<i>5__2 < sceneCharacterManager.charaterIdAnimInfos.Length)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0037;
						case 8:
							((ETTask)(eTTask)).GetResult();
							<tempCharObj>5__3 = null;
							goto IL_025a;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 15:
						{
							int num3 = <i>5__2;
							<i>5__2 = num3 + (1);
							goto IL_029a;
						}
						case 1:
							{
								<tempCharObj>5__3 = sceneCharacterManager.characters[<i>5__2];
								<updatemode>5__4 = (DirectorUpdateMode)(1);
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									break;
								}
								goto IL_018b;
							}
							IL_018b:
							num2 = 9;
							break;
							IL_029a:
							num2 = 11;
							break;
							IL_025a:
							num2 = 15;
							break;
							IL_01f5:
							num2 = 8;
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

		[Tooltip("角色胜利站位点")]
		public Transform[] characterWinPositions;

		[Tooltip("角色失败站位点")]
		public Transform[] characterFailPositions;

		[Tooltip("胜利旗帜")]
		public Transform winFlag;

		[Tooltip("胜利旗帜动画")]
		public Animator winAnimator;

		[Tooltip("失败旗帜")]
		public Transform failFlag;

		[Tooltip("失败旗帜动画")]
		public Animator failAnimator;

		[SerializeField]
		public Camera Camera;

		private (string characterPath, string anim, string anim2, List<string> hideParts, float WinCreateYoffset, float FailCreateYoffset)[] charaterIdAnimInfos;

		private GameObject[] characters;

		private bool isShowing;

		private bool isWin;

		private AnimationClip[] loopClips;

		private AnimationClip[] enterClips;

		private void Awake()
		{
						goto __obf_state_88_default;
			__obf_state_88_default:
				if ((UnityEngine.Object)(Camera))
				{
					goto __obf_state_88_1;
				}
				goto IL_0065;
			__obf_state_88_1:
				((GameObject)(((UnityEngine.Component)(Camera)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_0065;
			__obf_state_88_2:
				{
					SceneCharacterManager.HoldFlagAtFirstFrame((Transform)(winFlag));
					SceneCharacterManager.HoldFlagAtFirstFrame((Transform)(failFlag));
					return;
				}
			IL_0065:
				goto __obf_state_88_2;


		}

		private unsafe static void HoldFlagAtFirstFrame(Transform flag)
		{
			EffectController effectController = default;
						goto __obf_state_89_default;
			__obf_state_89_4:
				if (!(UnityEngine.Object)(effectController.animationClip))
				{
					return;
				}
				goto __obf_state_89_2;
			__obf_state_89_1:
				if ((UnityEngine.Object)(effectController.animator))
				{
					goto __obf_state_89_4;
				}
				return;
			__obf_state_89_0:
				if (!((UnityEngine.Component)(flag)).TryGetComponent(out *(EffectController*)((UIntPtr)(&effectController))))
				{
					return;
				}
				goto __obf_state_89_1;
			__obf_state_89_default:
				if (!(UnityEngine.Object)(flag))
				{
					return;
				}
				goto __obf_state_89_0;
			__obf_state_89_2:
				((Behaviour)(effectController.animator)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				((EffectController)(effectController)).SampleAnimation((1913848805));
				return;


		}

		[AsyncStateMachine(typeof(<CreateCharacters>d__13))]
		public unsafe ETTask CreateCharacters((string characterPath, string anim, string anim2, List<string> hideParts, float WinCreateYoffset, float FailCreateYoffset)[] charaterIdAnimInfos, bool isWin)
		{
			<CreateCharacters>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.charaterIdAnimInfos = charaterIdAnimInfos;
			obj.isWin = isWin;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneCharacterManager.<CreateCharacters>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadSettleAnimClips>d__16))]
		private unsafe ETTask LoadSettleAnimClips()
		{
			<LoadSettleAnimClips>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneCharacterManager.<LoadSettleAnimClips>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void HideParts(GameObject gameObject, List<string> hideParts)
		{
			Transform transform = default;
			int num2 = default;
						goto __obf_state_90_default;
			__obf_state_90_4:
				((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_006a;
			__obf_state_90_2:
				num2 += 1;
				goto IL_0062;
			__obf_state_90_3:
				if (num2 >= hideParts.Count)
				{
					return;
				}
				goto __obf_state_90_0;
			__obf_state_90_0:
				{
					string text = hideParts[num2];
					transform = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)(text));
					if ((UnityEngine.Object)(transform))
					{
						goto __obf_state_90_4;
					}
					goto IL_006a;
				}
			__obf_state_90_default:
				{
					num2 = 0;
					goto IL_0062;
				}
			IL_006a:
				goto __obf_state_90_2;
			IL_0062:
				goto __obf_state_90_3;


		}

		public Animator GetAnimator(bool isWin)
		{
			return (isWin ? 1 : 0) switch
			{
				1 => winAnimator, 
				_ => failAnimator, 
			};
		}

		public void SetBattleResult(bool isWin)
		{
			this.isWin = isWin;
		}

		[AsyncStateMachine(typeof(<PlayEnterAnimation>d__20))]
		public unsafe ETTask PlayEnterAnimation()
		{
			<PlayEnterAnimation>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneCharacterManager.<PlayEnterAnimation>d__20*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void StopEnterAnimation()
		{
			isShowing = (byte)(0) != 0;
		}

		[AsyncStateMachine(typeof(<PlayExitAnimation>d__22))]
		public unsafe ETTask PlayExitAnimation()
		{
			<PlayExitAnimation>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneCharacterManager.<PlayExitAnimation>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void DestroyCharacters()
		{
			int num = 6;
			Transform transform = default;
			int num3 = default;
			int num2 = default;
			Transform transform2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
					goto IL_0047;
				case 2:
					num3 -= 1;
					goto IL_0115;
				case 1:
					num2 += 1;
					goto IL_00c7;
				default:
					num2 = 0;
					goto IL_00c7;
				case 5:
					num = ((num3 < 0) ? 1 : 7);
					break;
				case 4:
					transform2 = characterWinPositions[num2];
					num3 = ((Transform)(transform2)).childCount - (1);
					goto IL_0115;
				case 7:
					transform = ((Transform)(transform2)).GetChild((num3));
					if ((UnityEngine.Object)(transform))
					{
						num = 0;
						break;
					}
					goto IL_0047;
				case 3:
					{
						if (num2 < characterWinPositions.Length)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0115:
					num = 5;
					break;
					IL_0047:
					num = 2;
					break;
					IL_00c7:
					num = 3;
					break;
				}
			}
		}

		private void OnDestroy()
		{
			((SceneCharacterManager)(this)).DestroyCharacters();
		}
	}
}
