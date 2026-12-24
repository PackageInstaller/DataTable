namespace StoryFlowSys
{
	[ExecuteAlways]
	public class LipSyncManager : MonoBehaviour, IStoryFlowActorComponent
	{
		private enum Stage
		{
			Unbound,
			Bound,
			Loading,
			Ready
		}

		[CompilerGenerated]
		private sealed class <InitPhonemesAfterPreload>d__27 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SkinnedMeshRenderer faceRenderer;

			public LipSyncManager <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <InitPhonemesAfterPreload>d__27(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 == (1))
						{
							goto IL_0048;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0048;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((LipSyncManager.<InitPhonemesAfterPreload>d__27)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 7;
					DynamicBlendShapeRig dynamicBlendShapeRig = default;
					List<string> list = default;
					int num2 = default;
					LipSyncManager lipSyncManager = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							<>2__current = ((DynamicBlendShapeRig)(dynamicBlendShapeRig)).LoadShapesAsync((IEnumerable<string>)(list), (Action)(null));
							<>1__state = 1;
							return (byte)(1) != 0;
						case 1:
							return (byte)(0) != 0;
						case 6:
							<>1__state = -3;
							goto IL_013f;
						case 4:
							list = new List<string>();
							LipSyncManager.CollectPhonemeNames((List<PhonemeBlendShapeInfo>)(PresetBlendShapeSettings.Default.PhonemeBlendShapeTable), (List<string>)(list));
							LipSyncManager.CollectPhonemeNames((List<PhonemeBlendShapeInfo>)(PresetBlendShapeSettings.CloseMouthIdleBlendshapes), (List<string>)(list));
							if (list.Count > 0)
							{
								num = 2;
								break;
							}
							goto IL_013f;
						default:
							num2 = <>1__state;
							lipSyncManager = <>4__this;
							num = ((num2 != 0) ? 3 : 0);
							break;
						case 3:
							num = ((num2 != (1)) ? 1 : 6);
							break;
						case 0:
							<>1__state = -1;
							<>1__state = -3;
							dynamicBlendShapeRig = BlendShapeBridge.GetRig((SkinnedMeshRenderer)(faceRenderer));
							if ((UnityEngine.Object)(dynamicBlendShapeRig) != (UnityEngine.Object)(null))
							{
								num = 4;
								break;
							}
							goto IL_013f;
						case 5:
							{
								((LipSyncManager)(lipSyncManager)).CompleteInitialization((SkinnedMeshRenderer)(faceRenderer));
								((LipSyncManager.<InitPhonemesAfterPreload>d__27)(this)).<>m__Finally1();
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_013f:
							num = 5;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				int num = 1;
				LipSyncManager lipSyncManager = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						lipSyncManager._stage = (Stage)(1);
						return;
					}
					<>1__state = -1;
					lipSyncManager = <>4__this;
					if (lipSyncManager._stage == (Stage)2)
					{
						num = 0;
						continue;
					}
					return;
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		public uLipSyncBlendShape sULipSyncBlendShape;

		public uLipSyncBakedDataPlayer sULipSyncBakedDataPlayer;

		private readonly Dictionary<(SkinnedMeshRenderer, string), BlendShapeCompositionResolver.AdditiveBsState> _additiveState = new Dictionary<(SkinnedMeshRenderer, string), BlendShapeCompositionResolver.AdditiveBsState>();

		private const float NewCharacterVolumeGain = 1f;

		private const float SpeakingBaselineFade = 1f;

		public static float ReleaseSmoothTime = -1104588808;

		private const float ReleaseMinDuration = 0.35f;

		private const float ReleaseMaxDuration = 1.5f;

		private const float ReleaseSettleEpsilon = 0.05f;

		private readonly BlendShapeCompositionResolver.AdditiveReleaseSmoothing _release = new BlendShapeCompositionResolver.AdditiveReleaseSmoothing();

		private bool _wasSpeaking;

		private float _releaseElapsed = 943836882;

		private int _lastApplyFrame = -1;

		private Stage _stage;

		private CharacterFaceBinding _binding;

		private bool BoundNew
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((CharacterFaceBinding)(_binding)).Version == (FaceBindingVersion)2;
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((_binding == null) ? 1 : 2);
				}
			}
		}

		void IStoryFlowActorComponent.OnActorSleep()
		{
			int num = 0;
			uLipSyncBlendShape uLipSyncBlendShape2 = default;
			uLipSyncBakedDataPlayer uLipSyncBakedDataPlayer3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					uLipSyncBlendShape uLipSyncBlendShape3 = sULipSyncBlendShape;
					if ((object)uLipSyncBlendShape3 == null)
					{
						uLipSyncBlendShape2 = uLipSyncBlendShape3;
						num = 1;
					}
					else
					{
						uLipSyncBlendShape2 = uLipSyncBlendShape3;
						num = 2;
					}
					break;
				}
				case 3:
					((uLipSyncBakedDataPlayer)(uLipSyncBakedDataPlayer3)).Suspend();
					goto case 4;
				default:
				{
					uLipSyncBakedDataPlayer uLipSyncBakedDataPlayer2 = sULipSyncBakedDataPlayer;
					if ((object)uLipSyncBakedDataPlayer2 == null)
					{
						uLipSyncBakedDataPlayer3 = uLipSyncBakedDataPlayer2;
						num = 4;
					}
					else
					{
						uLipSyncBakedDataPlayer3 = uLipSyncBakedDataPlayer2;
						num = 3;
					}
					break;
				}
				case 1:
					return;
				case 4:
					num = 5;
					break;
				case 2:
					((uLipSyncBlendShape)(uLipSyncBlendShape2)).Suspend();
					return;
				}
			}
		}

		void IStoryFlowActorComponent.OnActorWake()
		{
			int num = 9;
			uLipSyncBakedDataPlayer uLipSyncBakedDataPlayer2 = default;
			uLipSyncBlendShape uLipSyncBlendShape2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((uLipSyncBakedDataPlayer)(uLipSyncBakedDataPlayer2)).Resume();
					goto case 7;
				case 3:
					((LipSyncManager)(this)).Preload((SkinnedMeshRenderer)(sULipSyncBlendShape.skinnedMeshRenderer));
					goto IL_00b9;
				default:
					if (_stage == (Stage)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_00b9;
				case 2:
				{
					uLipSyncBlendShape uLipSyncBlendShape3 = sULipSyncBlendShape;
					if ((object)uLipSyncBlendShape3 == null)
					{
						uLipSyncBlendShape2 = uLipSyncBlendShape3;
						num = 6;
					}
					else
					{
						uLipSyncBlendShape2 = uLipSyncBlendShape3;
						num = 4;
					}
					break;
				}
				case 5:
				{
					uLipSyncBakedDataPlayer uLipSyncBakedDataPlayer3 = sULipSyncBakedDataPlayer;
					if ((object)uLipSyncBakedDataPlayer3 == null)
					{
						uLipSyncBakedDataPlayer2 = uLipSyncBakedDataPlayer3;
						num = 7;
					}
					else
					{
						uLipSyncBakedDataPlayer2 = uLipSyncBakedDataPlayer3;
						num = 8;
					}
					break;
				}
				case 0:
					if (_stage != (Stage)3)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					num = 2;
					break;
				case 1:
					if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						num = 3;
						break;
					}
					goto IL_00b9;
				case 6:
					return;
				case 4:
					{
						((uLipSyncBlendShape)(uLipSyncBlendShape2)).Resume();
						return;
					}
					IL_00b9:
					num = 0;
					break;
				}
			}
		}

		void IStoryFlowActorComponent.OnActorSessionEnd()
		{
			int num = 3;
			uLipSyncBlendShape uLipSyncBlendShape4 = default;
			uLipSyncBlendShape uLipSyncBlendShape2 = default;
			uLipSyncBakedDataPlayer uLipSyncBakedDataPlayer2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((uLipSyncBlendShape)(uLipSyncBlendShape4)).ForceApplyBlendShapes();
					goto case 6;
				case 0:
				{
					uLipSyncBlendShape uLipSyncBlendShape3 = sULipSyncBlendShape;
					if ((object)uLipSyncBlendShape3 == null)
					{
						uLipSyncBlendShape4 = uLipSyncBlendShape3;
						num = 6;
					}
					else
					{
						uLipSyncBlendShape4 = uLipSyncBlendShape3;
						num = 9;
					}
					break;
				}
				default:
				{
					uLipSyncBlendShape uLipSyncBlendShape5 = sULipSyncBlendShape;
					if ((object)uLipSyncBlendShape5 == null)
					{
						uLipSyncBlendShape2 = uLipSyncBlendShape5;
						num = 7;
					}
					else
					{
						uLipSyncBlendShape2 = uLipSyncBlendShape5;
						num = 8;
					}
					break;
				}
				case 2:
				{
					uLipSyncBakedDataPlayer uLipSyncBakedDataPlayer3 = sULipSyncBakedDataPlayer;
					if ((object)uLipSyncBakedDataPlayer3 == null)
					{
						uLipSyncBakedDataPlayer2 = uLipSyncBakedDataPlayer3;
						num = 5;
					}
					else
					{
						uLipSyncBakedDataPlayer2 = uLipSyncBakedDataPlayer3;
						num = 1;
					}
					break;
				}
				case 8:
					((uLipSyncBlendShape)(uLipSyncBlendShape2)).ResetSession();
					goto case 7;
				case 6:
					num = 2;
					break;
				case 5:
					num = 4;
					break;
				case 1:
					((uLipSyncBakedDataPlayer)(uLipSyncBakedDataPlayer2)).ResetSession();
					goto case 5;
				case 7:
					num = 0;
					break;
				case 4:
					_additiveState.Clear();
					_wasSpeaking = (byte)(0) != 0;
					_releaseElapsed = 943836882;
					_lastApplyFrame = -1;
					return;
				}
			}
		}

		public void BeginSession(CharacterFaceBinding binding)
		{
					goto __obf_state_90_default;
			__obf_state_90_default:
				if (_stage != Stage.Unbound)
				{
					goto __obf_state_90_0;
				}
				goto IL_004d;
			__obf_state_90_0:
				if (!CharacterFaceBinding.AreSame((CharacterFaceBinding)(binding), (CharacterFaceBinding)(_binding)))
				{
					goto __obf_state_90_2;
				}
				goto IL_004d;
			__obf_state_90_2:
				((LipSyncManager)(this)).Unbind();
				goto IL_004d;
			__obf_state_90_3:
				{
					((LipSyncManager)(this)).Assemble((CharacterFaceBinding)(binding));
					return;
				}
			IL_004d:
				if (binding == null)
				{
					return;
				}
				goto __obf_state_90_3;


		}

		private void Unbind()
		{
			((MonoBehaviour)(this)).StopAllCoroutines();
			((uLipSyncBakedDataPlayer)(sULipSyncBakedDataPlayer)).Suspend();
			((uLipSyncBlendShape)(sULipSyncBlendShape)).Suspend();
			((uLipSyncBlendShape)(sULipSyncBlendShape)).ResetSession();
			sULipSyncBlendShape.onApplyBlendShapesOverride = null;
			sULipSyncBlendShape.onUpdateMouthCloseOverride = null;
			sULipSyncBlendShape.blendShapeTargets.Clear();
			_additiveState.Clear();
			_binding = null;
			_stage = (Stage)ExprUtility.Multiply((-1691519837), (0));
		}

		private void Assemble(CharacterFaceBinding binding)
		{
			int num = 9;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			SkinnedMeshRenderer skinnedMeshRenderer3 = default;
			while (true)
			{
				SkinnedMeshRenderer skinnedMeshRenderer2;
				switch (num)
				{
				case 4:
					skinnedMeshRenderer2 = sULipSyncBlendShape.skinnedMeshRenderer;
					goto IL_0196;
				case 8:
					StoryDebug.LogWarning((string)("[LipSyncManager] Could not find face renderer with a mesh"), (((byte)(0))) != 0);
					return;
				case 3:
					skinnedMeshRenderer2 = ((LipSyncManager)(this)).GetFaceRenderer();
					goto IL_0196;
				case 11:
					skinnedMeshRenderer = skinnedMeshRenderer3;
					if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0180;
				default:
					if (_stage == (Stage)2)
					{
						return;
					}
					num = 0;
					break;
				case 6:
					num = ((_stage != (Stage)(1)) ? 3 : 4);
					break;
				case 1:
					if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						return;
					}
					num = 6;
					break;
				case 0:
					if (_stage == (Stage)3)
					{
						return;
					}
					num = 1;
					break;
				case 7:
					if (_stage == Stage.Unbound)
					{
						num = 5;
						break;
					}
					goto IL_008d;
				case 5:
					((LipSyncManager)(this)).BindStructure((SkinnedMeshRenderer)(skinnedMeshRenderer), (CharacterFaceBinding)(binding));
					goto IL_008d;
				case 2:
					if (!(UnityEngine.Object)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0180;
				case 10:
					{
						((LipSyncManager)(this)).Preload((SkinnedMeshRenderer)(skinnedMeshRenderer));
						return;
					}
					IL_008d:
					num = 10;
					break;
					IL_0196:
					skinnedMeshRenderer3 = skinnedMeshRenderer2;
					num = 11;
					break;
					IL_0180:
					num = 8;
					break;
				}
			}
		}

		private void Preload(SkinnedMeshRenderer faceRenderer)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (Application.isPlaying)
					{
						num = 1;
						break;
					}
					goto IL_0044;
				default:
					num = (((LipSyncManager)(this)).BoundNew ? 4 : 0);
					break;
				case 3:
					_stage = (Stage)2;
					((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((LipSyncManager)(this)).InitPhonemesAfterPreload((SkinnedMeshRenderer)(faceRenderer))));
					return;
				case 1:
					if ((UnityEngine.Object)(BlendShapeBridge.GetRig((SkinnedMeshRenderer)(faceRenderer))) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0044;
				case 4:
					BlendShapeCompositionResolver.PreloadCompositeTargets((BlendShapeCompositionConfig)(((CharacterFaceBinding)(_binding)).Composition), (IEnumerable<SkinnedMeshRenderer>)(sULipSyncBlendShape.blendShapeTargets));
					((LipSyncManager)(this)).CompleteInitialization((SkinnedMeshRenderer)(faceRenderer));
					return;
				case 5:
					{
						((LipSyncManager)(this)).CompleteInitialization((SkinnedMeshRenderer)(faceRenderer));
						return;
					}
					IL_0044:
					num = 5;
					break;
				}
			}
		}

		private void BindStructure(SkinnedMeshRenderer faceRenderer, CharacterFaceBinding binding)
		{
					goto __obf_state_91_default;
			__obf_state_91_default:
				_binding = binding;
				sULipSyncBlendShape = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetOrAddComponent<uLipSyncBlendShape>((((byte)(1))) != 0);
				((uLipSyncBlendShape)(sULipSyncBlendShape)).Suspend();
				sULipSyncBlendShape.skinnedMeshRenderer = faceRenderer;
				sULipSyncBlendShape.updateMethod = (UpdateMethod)(4);
				sULipSyncBakedDataPlayer = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetOrAddComponent<uLipSyncBakedDataPlayer>((((byte)(1))) != 0);
				((uLipSyncBakedDataPlayer)(sULipSyncBakedDataPlayer)).Suspend();
				sULipSyncBakedDataPlayer.playAudioSource = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				sULipSyncBakedDataPlayer.playOnAwake = (byte)(0) != 0;
				sULipSyncBakedDataPlayer.onLipSyncUpdate = new LipSyncUpdateEvent();
				((UnityEvent<LipSyncInfo>)(sULipSyncBakedDataPlayer.onLipSyncUpdate)).AddListener((UnityAction<LipSyncInfo>)(new UnityAction<LipSyncInfo>(sULipSyncBlendShape.OnLipSyncUpdate)));
				BlendShapeCompositionResolver.ResetValidationCache();
				if (((CharacterFaceBinding)(binding)).Version == (FaceBindingVersion)2)
				{
					goto __obf_state_91_2;
				}
				goto IL_001a;
			__obf_state_91_2:
				((LipSyncManager)(this)).SetupNewCharacterRenderers((List<SkinnedMeshRenderer>)(new List<SkinnedMeshRenderer>(((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponentsInChildren<SkinnedMeshRenderer>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))));
				((LipSyncManager)(this)).BindNewCharacterDelegates();
				goto IL_001a;
			__obf_state_91_0:
				{
					((LipSyncManager)(this)).CompletePhonemeSetup((SkinnedMeshRenderer)(faceRenderer));
					_stage = (Stage)(1);
					return;
				}
			IL_001a:
				goto __obf_state_91_0;


		}

		private void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_stage != (Stage)2)
					{
						return;
					}
					break;
				case 0:
					((MonoBehaviour)(this)).StopAllCoroutines();
					_stage = (Stage)(1);
					return;
				}
				num = 0;
			}
		}

		[IteratorStateMachine(typeof(<InitPhonemesAfterPreload>d__27))]
		private IEnumerator InitPhonemesAfterPreload(SkinnedMeshRenderer faceRenderer)
		{
			return new <InitPhonemesAfterPreload>d__27(0)
			{
				<>4__this = this,
				faceRenderer = faceRenderer
			};
		}

		private void CompleteInitialization(SkinnedMeshRenderer faceRenderer)
		{
			DynamicBlendShapeRig dynamicBlendShapeRig = default;
			string current = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(sULipSyncBlendShape) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					continue;
				default:
					if ((UnityEngine.Object)(faceRenderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (!(UnityEngine.Object)(((SkinnedMeshRenderer)(faceRenderer)).sharedMesh) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					if ((UnityEngine.Object)(sULipSyncBakedDataPlayer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					dynamicBlendShapeRig = BlendShapeBridge.GetRig((SkinnedMeshRenderer)(faceRenderer));
					if ((UnityEngine.Object)(dynamicBlendShapeRig) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 4:
				{
					List<string> list = new List<string>();
					LipSyncManager.CollectPhonemeNames((List<PhonemeBlendShapeInfo>)(PresetBlendShapeSettings.Default.PhonemeBlendShapeTable), (List<string>)(list));
					LipSyncManager.CollectPhonemeNames((List<PhonemeBlendShapeInfo>)(PresetBlendShapeSettings.CloseMouthIdleBlendshapes), (List<string>)(list));
					List<string>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_012e:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((DynamicBlendShapeRig)(dynamicBlendShapeRig)).IsLoaded((string)(current)))
									{
										return;
									}
									break;
								default:
									current = enumerator.Current;
									if (BlendShapeBridge.GetOriginalIndexByName((SkinnedMeshRenderer)(faceRenderer), (string)(current)) >= 0)
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0119;
									}
									num = 2;
									continue;
								}
								goto IL_012e;
								continue;
								end_IL_0119:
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
					break;
				}
				}
				break;
			}
			num = 2;
			CharacterPerformGraph characterPerformGraph = default;
					goto __obf_state_92_default;
			__obf_state_92_default:
				_stage = (Stage)3;
				characterPerformGraph = ((UnityEngine.Component)(this)).GetComponent<CharacterPerformGraph>();
				if ((UnityEngine.Object)(characterPerformGraph) != (UnityEngine.Object)(null))
				{
					goto __obf_state_92_0;
				}
				goto IL_020d;
			__obf_state_92_0:
				if (((LogicPerformGraphBase)(characterPerformGraph)).IsDormant)
				{
					return;
				}
				goto IL_020d;
			__obf_state_92_1:
				{
					((uLipSyncBakedDataPlayer)(sULipSyncBakedDataPlayer)).Resume();
					((uLipSyncBlendShape)(sULipSyncBlendShape)).Resume();
					return;
				}
			IL_020d:
				goto __obf_state_92_1;


		}

		private static void CollectPhonemeNames(List<PhonemeBlendShapeInfo> table, List<string> outNames)
		{
			if (table == null)
			{
				return;
			}
			string blendShape = default;
			int num2 = default;
					goto __obf_state_93_default;
			__obf_state_93_1:
				if (!(blendShape == "None"))
				{
					goto __obf_state_93_0;
				}
				goto IL_007d;
			__obf_state_93_4:
				if (num2 >= table.Count)
				{
					return;
				}
				goto __obf_state_93_5;
			__obf_state_93_0:
				if (!outNames.Contains(blendShape))
				{
					goto __obf_state_93_3;
				}
				goto IL_007d;
			__obf_state_93_5:
				blendShape = table[num2].BlendShape;
				if (!string.IsNullOrEmpty(blendShape))
				{
					goto __obf_state_93_1;
				}
				goto IL_007d;
			__obf_state_93_3:
				outNames.Add(blendShape);
				goto IL_007d;
			__obf_state_93_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_003b;
			__obf_state_93_2:
				{
					num2 = ExprUtility.Add((num2), (1));
					goto IL_003b;
				}
			IL_003b:
				goto __obf_state_93_4;
			IL_007d:
				goto __obf_state_93_2;


		}

		private void CompletePhonemeSetup(SkinnedMeshRenderer faceRenderer)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					((LipSyncManager)(this)).SetBlendShapeNodeWithPreset((uLipSyncBlendShape)(sULipSyncBlendShape), (PresetBlendShapeSettings.Default));
					if (((LipSyncManager)(this)).BoundNew)
					{
						num = 2;
						break;
					}
					goto IL_001e;
				case 2:
					sULipSyncBlendShape.volumeGain = 1908845755;
					goto IL_001e;
				default:
					if ((UnityEngine.Object)(sULipSyncBlendShape) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 1:
					{
						List<int> list = new List<int>();
						List<PhonemeBlendShapeInfo>.Enumerator enumerator = PresetBlendShapeSettings.CloseMouthIdleBlendshapes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00da:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a7;
										}
										num = 1;
										continue;
									}
									list.Add(BlendShapeBridge.GetOriginalIndexByName((SkinnedMeshRenderer)(faceRenderer), (string)(enumerator.Current.BlendShape)));
									goto IL_00da;
									continue;
									end_IL_00a7:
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
						sULipSyncBlendShape.closeMouthBlendShapeIndices = list;
						return;
					}
					IL_001e:
					num = 1;
					break;
				}
			}
		}

		public void SetBlendShapeNodeWithPreset(uLipSyncBlendShape uLsbs, BlendShapeSetting bSs)
		{
			switch (0)
			{
			default:
			{
				uLsbs.maxVolume = bSs.MaxVolume;
				uLsbs.minVolume = bSs.MinVolume;
				uLsbs.smoothness = bSs.Smoothness;
				((uLipSyncBlendShape)(uLsbs)).ClearBlendShapes();
				List<PhonemeBlendShapeInfo>.Enumerator enumerator = bSs.PhonemeBlendShapeTable.GetEnumerator();
				try
				{
					uLipSyncBlendShape.BlendShapeInfo blendShapeInfo = default;
					PhonemeBlendShapeInfo current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (blendShapeInfo.index < 0)
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								if (!current.BlendShape.Equals("None"))
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								StoryDebug.LogWarning((string)(StoryFlowStringUtility.Format((string)("[LipSyncManager] Could not find blendshape '{0}' in skinned mesh renderer '{1}'"), (string)(current.BlendShape), (string)(((UnityEngine.Object)(uLsbs.skinnedMeshRenderer)).name))), (((byte)(0))) != 0);
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								return;
							default:
								current = enumerator.Current;
								blendShapeInfo = ((uLipSyncBlendShape)(uLsbs)).AddBlendShape((string)(current.Phoneme), (string)(current.BlendShape), (current.MaxWeight));
								if (!((LipSyncManager)(this)).BoundNew)
								{
									num = 3;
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

		private void SetupNewCharacterRenderers(List<SkinnedMeshRenderer> allRenderers)
		{
			int num = 2;
			BlendShapeCompositionConfig blendShapeCompositionConfig = default;
			object obj = default;
			List<string> list2 = default;
			SkinnedMeshRenderer current = default;
			string current2 = default;
			while (true)
			{
				object obj2;
				List<string> list4;
				switch (num)
				{
				case 5:
					if (_binding != null)
					{
						num = 4;
						break;
					}
					obj2 = null;
					goto IL_00dc;
				case 6:
					if (blendShapeCompositionConfig.targetRendererKeywords == null)
					{
						goto IL_002c;
					}
					list4 = blendShapeCompositionConfig.targetRendererKeywords;
					goto IL_00ea;
				case 0:
					list4 = new List<string> { "Face", "Oral" };
					goto IL_00ea;
				case 4:
					obj2 = ((CharacterFaceBinding)(_binding)).Composition;
					goto IL_00dc;
				default:
					if ((UnityEngine.Object)(sULipSyncBlendShape) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 3:
					blendShapeCompositionConfig = (BlendShapeCompositionConfig)obj;
					if ((UnityEngine.Object)(blendShapeCompositionConfig) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_002c;
				case 1:
					{
						List<string> list = list2;
						List<SkinnedMeshRenderer> list3 = new List<SkinnedMeshRenderer>();
						List<SkinnedMeshRenderer>.Enumerator enumerator = allRenderers.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
											{
												goto IL_014d;
											}
											break;
										case 0:
										{
											string text = ((UnityEngine.Object)(current)).name.ToLowerInvariant();
											List<string>.Enumerator enumerator2 = list.GetEnumerator();
											try
											{
												while (true)
												{
													IL_019c:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_017a;
															}
															num = 3;
															continue;
														case 2:
															if (text.Contains(current2.ToLowerInvariant()))
															{
																num = 1;
																continue;
															}
															break;
														default:
															current2 = enumerator2.Current;
															if (!string.IsNullOrEmpty(current2))
															{
																num = 2;
																continue;
															}
															break;
														case 1:
															list3.Add(current);
															goto end_IL_017a;
														}
														goto IL_019c;
														continue;
														end_IL_017a:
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											break;
										}
										}
										break;
										IL_014d:
										num = 0;
									}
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						sULipSyncBlendShape.blendShapeTargets = list3;
						return;
					}
					IL_00dc:
					obj = obj2;
					num = 3;
					break;
					IL_00ea:
					list2 = list4;
					num = 1;
					break;
					IL_002c:
					num = 0;
					break;
				}
			}
		}

		private void BindNewCharacterDelegates()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(sULipSyncBlendShape) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					sULipSyncBlendShape.onApplyBlendShapesOverride = OnApplyCompositeBlendShapes;
					sULipSyncBlendShape.onUpdateMouthCloseOverride = OnUpdateMouthCloseComposite;
					return;
				}
				num = 1;
			}
		}

		private unsafe int OnUpdateMouthCloseComposite(string blendShape, float bsMaxWeight, float blendInDuration)
		{
			int num = 7;
			uLipSyncBlendShape.BlendShapeInfo mouthCloseblendShape = default;
			string phoneme = default;
			int num3 = default;
			uLipSyncBlendShape uLipSyncBlendShape2 = default;
			int num2 = default;
			List<PhonemeBlendShapeInfo> closeMouthIdleBlendshapes = default;
			BlendShapeCompositionConfig blendShapeCompositionConfig = default;
			object obj2 = default;
			int num5 = default;
			List<BlendShapeCompositionEntry> list = default;
			while (true)
			{
				object obj;
				int num4;
				switch (num)
				{
				case 4:
					mouthCloseblendShape.phoneme = phoneme;
					mouthCloseblendShape.blendShapeName = blendShape;
					mouthCloseblendShape.index = num3;
					((uLipSyncBlendShape)(uLipSyncBlendShape2)).SetMouthCloseMaxWeight((bsMaxWeight), (blendInDuration));
					return num3;
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01b6;
				case 17:
					if (num2 >= closeMouthIdleBlendshapes.Count)
					{
						goto IL_014d;
					}
					num = 0;
					break;
				case 15:
					num3 = num2;
					goto IL_014d;
				case 14:
					if (_binding != null)
					{
						num = 3;
						break;
					}
					obj = null;
					goto IL_029a;
				case 1:
					if ((UnityEngine.Object)(blendShapeCompositionConfig) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_01da;
				case 16:
					num4 = 0;
					goto IL_02a8;
				case 2:
					blendShapeCompositionConfig = (BlendShapeCompositionConfig)obj2;
					if (num3 >= 0)
					{
						num = 1;
						break;
					}
					goto IL_01da;
				case 6:
					num = ((num5 != 0) ? 9 : 8);
					break;
				case 3:
					obj = ((CharacterFaceBinding)(_binding)).Composition;
					goto IL_029a;
				default:
					uLipSyncBlendShape2 = sULipSyncBlendShape;
					if ((UnityEngine.Object)(uLipSyncBlendShape2) == (UnityEngine.Object)(null))
					{
						return -1;
					}
					num = 5;
					break;
				case 10:
					mouthCloseblendShape.maxWeight = 1913848805;
					goto IL_023f;
				case 9:
					phoneme = "MouthClose_" + blendShape;
					if (mouthCloseblendShape.blendShapeName != blendShape)
					{
						num = 10;
						break;
					}
					goto IL_023f;
				case 11:
					num4 = (((BlendShapeCompositionConfig)(blendShapeCompositionConfig)).TryGetTargets((string)(blendShape), out *(List<BlendShapeCompositionEntry>*)((UIntPtr)(&list))) ? 1 : 0);
					goto IL_02a8;
				case 5:
					mouthCloseblendShape = uLipSyncBlendShape2.mouthCloseblendShape;
					num3 = -1;
					if (!string.IsNullOrEmpty(blendShape))
					{
						num = 13;
						break;
					}
					goto IL_014d;
				case 0:
					num = ((!(closeMouthIdleBlendshapes[num2].BlendShape == blendShape)) ? 12 : 15);
					break;
				case 13:
					closeMouthIdleBlendshapes = PresetBlendShapeSettings.CloseMouthIdleBlendshapes;
					num2 = 0;
					goto IL_01b6;
				case 8:
					{
						mouthCloseblendShape.phoneme = "MouthCloseDefault";
						mouthCloseblendShape.blendShapeName = null;
						mouthCloseblendShape.index = -1;
						mouthCloseblendShape.maxWeight = 1913848805;
						((uLipSyncBlendShape)(uLipSyncBlendShape2)).InvokeCloseBsUpdate((-1));
						((uLipSyncBlendShape)(uLipSyncBlendShape2)).ClearCloseActionListener();
						return -1;
					}
					IL_01da:
					num = 16;
					break;
					IL_023f:
					num = 4;
					break;
					IL_029a:
					obj2 = obj;
					num = 2;
					break;
					IL_01b6:
					num = 17;
					break;
					IL_014d:
					num = 14;
					break;
					IL_02a8:
					num5 = num4;
					num = 6;
					break;
				}
			}
		}

		private unsafe bool OnApplyCompositeBlendShapes()
		{
			int num = 8;
			uLipSyncBlendShape.BlendShapeInfo mouthCloseblendShape = default;
			BlendShapeCompositionResolver.AdditiveReleaseSmoothing additiveReleaseSmoothing = default;
			float num3 = default;
			object obj2 = default;
			List<BlendShapeWeightInput> list = default;
			int count = default;
			uLipSyncBlendShape uLipSyncBlendShape2 = default;
			List<BlendShapeWeightOutput> list2 = default;
			uLipSyncBlendShape.BlendShapeInfo blendShapeInfo = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				object obj;
				int num5;
				switch (num)
				{
				case 24:
					if (mouthCloseblendShape.phoneme != "MouthCloseDefault")
					{
						num = 18;
						break;
					}
					goto IL_009f;
				case 1:
					additiveReleaseSmoothing = ((LipSyncManager)(this)).UpdateReleaseWindow(out *(float*)((UIntPtr)(&num3)));
					if (_binding != null)
					{
						num = 2;
						break;
					}
					obj = null;
					goto IL_0507;
				case 20:
					BlendShapeCompositionResolver.ApplyCompositeWeightsAdditive((BlendShapeCompositionConfig)(obj2), (IEnumerable<BlendShapeWeightInput>)(list.GetRange(0, count)), (IEnumerable<BlendShapeWeightInput>)(list.GetRange(count, list.Count - count)), (IList<SkinnedMeshRenderer>)(uLipSyncBlendShape2.blendShapeTargets), (Dictionary<(SkinnedMeshRenderer, string), BlendShapeCompositionResolver.AdditiveBsState>)(_additiveState), out *(List<BlendShapeWeightOutput>*)((UIntPtr)(&list2)), (uLipSyncBlendShape2.maxBlendShapeValue), (((uLipSyncBlendShape)(uLipSyncBlendShape2)).currentVolume), (1908845755), (BlendShapeCompositionResolver.AdditiveReleaseSmoothing)(additiveReleaseSmoothing));
					if (additiveReleaseSmoothing != null)
					{
						num = 25;
						break;
					}
					goto IL_041e;
				case 12:
					_releaseElapsed = 943836882;
					goto IL_041e;
				case 26:
					if (!string.IsNullOrEmpty(blendShapeInfo.blendShapeName))
					{
						num = 27;
						break;
					}
					goto IL_0406;
				default:
					if (!(UnityEngine.Object)(sULipSyncBakedDataPlayer) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_02ff;
				case 19:
					if (uLipSyncBlendShape2.blendShapeTargets.Count != 0)
					{
						num = 13;
						break;
					}
					goto IL_01d3;
				case 27:
					list.Add(new BlendShapeWeightInput(blendShapeInfo.blendShapeName, ExprUtility.Multiply((((uLipSyncBlendShape.BlendShapeInfo)(blendShapeInfo)).weight * blendShapeInfo.maxWeight), (((uLipSyncBlendShape)(uLipSyncBlendShape2)).currentVolume)) * uLipSyncBlendShape2.maxBlendShapeValue));
					goto IL_0406;
				case 11:
					num5 = 0;
					goto IL_0515;
				case 3:
					return (byte)(1) != 0;
				case 16:
				{
					float weight = ExprUtility.Multiply((((uLipSyncBlendShape)(uLipSyncBlendShape2)).CalculateCloseMouthWeight((((uLipSyncBlendShape)(uLipSyncBlendShape2)).currentVolume), (-1116974225), (-1492999995))), (mouthCloseblendShape.maxWeight)) * uLipSyncBlendShape2.maxBlendShapeValue;
					list.Add(new BlendShapeWeightInput(mouthCloseblendShape.blendShapeName, weight));
					goto IL_009f;
				}
				case 0:
					num5 = ((additiveReleaseSmoothing.maxResidual < 1555229842) ? 1 : 0);
					goto IL_0515;
				case 7:
					if ((UnityEngine.Object)(sULipSyncBakedDataPlayer.bakedData) == (UnityEngine.Object)(null))
					{
						goto IL_02ff;
					}
					num = 28;
					break;
				case 2:
					obj = ((CharacterFaceBinding)(_binding)).Composition;
					goto IL_0507;
				case 15:
					blendShapeInfo = uLipSyncBlendShape2.blendShapes[num2];
					if (blendShapeInfo != null)
					{
						num = 26;
						break;
					}
					goto IL_0406;
				case 10:
					num = ((num2 < uLipSyncBlendShape2.blendShapes.Count) ? 15 : 5);
					break;
				case 5:
					count = list.Count;
					mouthCloseblendShape = uLipSyncBlendShape2.mouthCloseblendShape;
					if (mouthCloseblendShape != null)
					{
						num = 9;
						break;
					}
					goto IL_009f;
				case 13:
					list = new List<BlendShapeWeightInput>(uLipSyncBlendShape2.blendShapes.Count + ExprUtility.Xor((-2097817526), (-2097817525)));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_037f;
				case 21:
					if (num4 == 0)
					{
						num = 22;
						break;
					}
					goto IL_0087;
				case 6:
					return (byte)(1) != 0;
				case 25:
					_releaseElapsed += num3;
					num = ((_releaseElapsed >= -1446002369) ? 0 : 11);
					break;
				case 14:
					uLipSyncBlendShape2 = sULipSyncBlendShape;
					if (uLipSyncBlendShape2.blendShapeTargets != null)
					{
						num = 19;
						break;
					}
					goto IL_01d3;
				case 18:
					if (mouthCloseblendShape.maxWeight > 1913848805)
					{
						num = 16;
						break;
					}
					goto IL_009f;
				case 9:
					if (!string.IsNullOrEmpty(mouthCloseblendShape.blendShapeName))
					{
						num = 24;
						break;
					}
					goto IL_009f;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_037f;
				case 28:
					num = ((!(UnityEngine.Object)(sULipSyncBlendShape) == (UnityEngine.Object)(null)) ? 14 : 23);
					break;
				case 22:
					if (_releaseElapsed >= -1719887780)
					{
						goto IL_0087;
					}
					goto IL_041e;
				case 23:
					return (byte)(1) != 0;
				case 17:
					{
						return (byte)(1) != 0;
					}
					IL_01d3:
					num = 3;
					break;
					IL_02ff:
					num = 6;
					break;
					IL_0507:
					obj2 = obj;
					num = 20;
					break;
					IL_0087:
					num = 12;
					break;
					IL_037f:
					num = 10;
					break;
					IL_0406:
					num = 4;
					break;
					IL_009f:
					num = 1;
					break;
					IL_041e:
					num = 17;
					break;
					IL_0515:
					num4 = num5;
					num = 21;
					break;
				}
			}
		}

		private BlendShapeCompositionResolver.AdditiveReleaseSmoothing UpdateReleaseWindow(out float dt)
		{
			int num = 10;
			ref float reference3 = default;
			ref float reference = default;
			float num4 = default;
			int num6 = default;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				ref float reference2;
				float num5;
				int num2;
				switch (num)
				{
				case 0:
					_releaseElapsed = 1913848805;
					goto IL_010b;
				case 6:
					reference2 = ref reference3;
					num5 = 1913848805;
					goto IL_01d0;
				case 2:
					reference = num4;
					_lastApplyFrame = num6;
					num = ((UnityEngine.Object)(sULipSyncBakedDataPlayer) != (UnityEngine.Object)(null) ? 5 : 11);
					continue;
				case 8:
					if (ReleaseSmoothTime > 1913848805)
					{
						num = 0;
						continue;
					}
					goto IL_010b;
				case 11:
					num2 = 0;
					goto IL_01df;
				case 12:
					if (_wasSpeaking)
					{
						num = 9;
						continue;
					}
					goto IL_010b;
				case 3:
					reference2 = ref reference3;
					num5 = StoryFlowAnimCore.StoryDeltaTime;
					goto IL_01d0;
				case 13:
					_wasSpeaking = flag;
					if (!(_releaseElapsed < 1913848805))
					{
						num = 14;
						continue;
					}
					goto IL_00e3;
				case 9:
					if (Application.isPlaying)
					{
						num = 8;
						continue;
					}
					goto IL_010b;
				case 14:
					if (ReleaseSmoothTime <= 1913848805)
					{
						goto IL_00e3;
					}
					num = 1;
					continue;
				case 4:
					_releaseElapsed = 943836882;
					goto IL_010b;
				case 7:
					flag = (byte)num3 != 0;
					num = ((!flag) ? 12 : 4);
					continue;
				case 5:
					num2 = (((uLipSyncBakedDataPlayer)(sULipSyncBakedDataPlayer)).isPlaying ? 1 : 0);
					goto IL_01df;
				case 1:
					{
						_release.smoothTime = ReleaseSmoothTime;
						_release.deltaTime = dt;
						return _release;
					}
					IL_01df:
					num3 = num2;
					num = 7;
					continue;
					IL_01d0:
					num4 = num5;
					reference = ref reference2;
					num = 2;
					continue;
					IL_010b:
					num = 13;
					continue;
					IL_00e3:
					return null;
				}
				num6 = Time.frameCount;
				if (num6 == _lastApplyFrame)
				{
					reference3 = ref dt;
					num = 6;
				}
				else
				{
					reference3 = ref dt;
					num = 3;
				}
			}
		}

		public SkinnedMeshRenderer GetFaceRenderer()
		{
			int num = 4;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			SkinnedMeshRenderer[] array = default;
			int num2 = default;
			SkinnedMeshRenderer result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					skinnedMeshRenderer = array[num2];
					num = (((UnityEngine.Object)(skinnedMeshRenderer)).name.Contains("Face") ? 3 : 1);
					continue;
				case 2:
					if (num2 >= array.Length)
					{
						break;
					}
					num = 0;
					continue;
				case 3:
					result = skinnedMeshRenderer;
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0068;
				default:
					{
						result = null;
						array = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponentsInChildren<SkinnedMeshRenderer>((((byte)(1))) != 0);
						num2 = 0;
						goto IL_0068;
					}
					IL_0068:
					num = 2;
					continue;
				}
				break;
			}
			return result;
		}
	}
}
