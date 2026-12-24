namespace Slate.ActionClips
{
	[Name("场景动画")]
	public class PlayNormalAnimation : ActorActionClip, ICutscenePreload
	{
		[Serializable]
		public struct TransformState
		{
			public Vector3 localPosition;

			public Quaternion localRotation;

			public Vector3 localScale;

			public TransformState(Transform transform)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null) ? 2 : 1);
						break;
					case 2:
						localPosition = ((Transform)(transform)).localPosition;
						localRotation = ((Transform)(transform)).localRotation;
						localScale = ((Transform)(transform)).localScale;
						return;
					case 1:
						localPosition = Vector3.zero;
						localRotation = Quaternion.identity;
						localScale = Vector3.one;
						return;
					}
				}
			}

			public void ApplyTo(Transform transform)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 1:
						((Transform)(transform)).localPosition = (localPosition);
						((Transform)(transform)).localRotation = (localRotation);
						((Transform)(transform)).localScale = (localScale);
						return;
					}
					num = 1;
				}
			}
		}

		public bool isStatic = (byte)(1) != 0;

		public GameObject target;

		public bool useCustomLength;

		[HideInInspector]
		public bool isSelectActor = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		protected float _length;

		[SerializeField]
		public Animator animator;

		[SerializeField]
		public AnimationClip animationClip;

		[SerializeField]
		public RuntimeAnimatorController animationController;

		public bool resetOnExit;

		public float beginTimeOffset;

		protected PlayableGraph graph;

		private AnimationClipPlayable playable;

		private AnimationPlayableOutput output;

		private Dictionary<string, TransformState> _savedTransformStates;

		private bool _hasSavedStates;

		public override bool isValid => (byte)(1) != 0;

		public override float length
		{
			get
			{
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0047;
					case 2:
						num = ((!useCustomLength) ? 3 : 0);
						break;
					default:
						if (!Application.isPlaying)
						{
							num = 5;
							break;
						}
						goto IL_003f;
					case 5:
						((PlayNormalAnimation)(this)).InitAnimation();
						goto IL_003f;
					case 4:
						_length = ((Slate.ActionClip)(this)).GetAnimationTime() + 269102542;
						goto IL_0047;
					case 0:
						return _length;
					case 1:
						{
							return _length;
						}
						IL_0047:
						num = 1;
						break;
						IL_003f:
						num = 2;
						break;
					}
				}
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_length = value;
						return;
					}
					if (useCustomLength)
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		public void CreateInstObj()
		{
			int num = 0;
			CharacterActorGroup characterActorGroup = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!characterActorGroup.HasInitLocalActor)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 2:
					((CutsceneGroup)(characterActorGroup)).TryInstantiateLocalActor();
					goto IL_0026;
				case 3:
					{
						((PlayNormalAnimation)(this)).EnsurePlaybackReady();
						return;
					}
					IL_0026:
					num = 3;
					continue;
				}
				characterActorGroup = ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent as CharacterActorGroup;
				if (!(UnityEngine.Object)(characterActorGroup) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void EnsurePlaybackReady()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PlayNormalAnimation)(this)).AttachPlayableOutput();
					((PlayNormalAnimation)(this)).SetActive((((byte)(1))) != 0);
					return;
				default:
					num = ((!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->IsValid()) ? 2 : 0);
					break;
				case 2:
					((PlayNormalAnimation)(this)).InitTarget();
					((PlayNormalAnimation)(this)).InitAnimation();
					((PlayNormalAnimation)(this)).InitPlayableGraph();
					((PlayNormalAnimation)(this)).SetActive((((byte)(1))) != 0);
					return;
				}
			}
		}

		protected virtual void InitTarget()
		{
						goto __obf_state_435_default;
			__obf_state_435_2:
				if (isSelectActor)
				{
					goto __obf_state_435_1;
				}
				return;
			__obf_state_435_default:
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_435_2;
				}
				return;
			__obf_state_435_1:
				target = ((Slate.ActionClip)(this)).actor;
				return;


		}

		protected override bool OnInitialize()
		{
			int num = 1;
			Animator animator = default;
			GameObject gameObject = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					((Behaviour)(animator)).enabled = (((byte)(0))) != 0;
					goto IL_0091;
				default:
					if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
					{
						obj = target;
						goto IL_00e6;
					}
					num = 4;
					break;
				case 6:
					animator = ((GameObject)(gameObject)).GetComponent<Animator>();
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0091;
				case 4:
					if (isSelectActor)
					{
						num = 0;
						break;
					}
					obj = null;
					goto IL_00e6;
				case 5:
					gameObject = (GameObject)obj2;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0091;
				case 0:
					obj = ((Slate.ActionClip)(this)).actor;
					goto IL_00e6;
				case 3:
					{
						return ((Slate.ActionClip)(this)).OnInitialize();
					}
					IL_0091:
					num = 3;
					break;
					IL_00e6:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		protected override void OnEnter()
		{
						goto __obf_state_436_default;
			__obf_state_436_3:
				if (!_hasSavedStates)
				{
					goto __obf_state_436_2;
				}
				goto IL_0079;
			__obf_state_436_default:
				((PlayNormalAnimation)(this)).EnsurePlaybackReady();
				if (resetOnExit)
				{
					goto __obf_state_436_3;
				}
				goto IL_0079;
			__obf_state_436_2:
				_savedTransformStates = ((PlayNormalAnimation)(this)).SaveChildrenTransforms();
				_hasSavedStates = (byte)(1) != 0;
				goto IL_0079;
			__obf_state_436_0:
				{
					((PlayNormalAnimation)(this)).AutoToggleSelelction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			IL_0079:
				goto __obf_state_436_0;


		}

		protected unsafe void InitPlayableGraph()
		{
						goto __obf_state_437_default;
			__obf_state_437_default:
				if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_437_4;
			__obf_state_437_0:
				graph = PlayableGraph.Create((string)(((UnityEngine.Object)(target)).name));
				playable = AnimationClipPlayable.Create((graph), (AnimationClip)(animationClip));
				(playable).SetSpeed((1124146265));
				(playable).SetTime((beginTimeOffset));
				PlayableExtensions.Pause((playable));
				output = AnimationPlayableOutput.Create((graph), (string)("NormalAnimation"), (Animator)(animator));
				(output).SetSourcePlayable((playable));
				return;
			__obf_state_437_3:
				Log.Info((string)(ZString.Format((string)("[PlayNormalAnimation]InitPlayableGraph, target:{0}"), (string)(((UnityEngine.Object)(target)).name))));
				if (!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->IsValid())
				{
					goto __obf_state_437_2;
				}
				return;
			__obf_state_437_4:
				if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					goto __obf_state_437_3;
				}
				return;
			__obf_state_437_2:
				if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_437_0;
				}
				return;


		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num2 = default;
						goto __obf_state_438_default;
			__obf_state_438_default:
				num2 = Mathf.FloorToInt((ExprUtility.Divide((time), (-406687305)) + 269102542));
				if (num2 < 0)
				{
					goto __obf_state_438_1;
				}
				goto IL_006a;
			__obf_state_438_1:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_006a;
			__obf_state_438_0:
				{
					((Slate.ActionClip)(this)).OnUpdate(((float)num2 * -406687305));
					return;
				}
			IL_006a:
				goto __obf_state_438_0;


		}

		protected unsafe override void OnUpdate(float time)
		{
						goto __obf_state_439_default;
			__obf_state_439_5:
				if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_439_3;
				}
				return;
			__obf_state_439_1:
				if (((GameObject)(((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject)).activeSelf)
				{
					goto __obf_state_439_5;
				}
				return;
			__obf_state_439_4:
				((PlayNormalAnimation)(this)).EnsurePlaybackReady();
				goto IL_009e;
			__obf_state_439_0:
				if (!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->IsValid())
				{
					return;
				}
				goto __obf_state_439_1;
			__obf_state_439_2:
				((Slate.ActionClip)(this)).OnUpdate((time));
				if (!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->IsValid())
				{
					goto __obf_state_439_4;
				}
				goto IL_009e;
			__obf_state_439_default:
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_439_2;
			__obf_state_439_3:
				{
					((Behaviour)(animator)).enabled = (((byte)(1))) != 0;
					PlayableExtensions.Pause((playable));
					(playable).SetTime((time + beginTimeOffset));
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->Evaluate((1913848805));
					((Behaviour)(animator)).enabled = (((byte)(0))) != 0;
					return;
				}
			IL_009e:
				goto __obf_state_439_0;


		}

		protected override void OnExit()
		{
						goto __obf_state_440_default;
			__obf_state_440_0:
				if (_savedTransformStates != null)
				{
					goto __obf_state_440_3;
				}
				goto IL_00b2;
			__obf_state_440_2:
				if (_hasSavedStates)
				{
					goto __obf_state_440_0;
				}
				goto IL_00b2;
			__obf_state_440_default:
				((PlayNormalAnimation)(this)).DetachPlayableOutput();
				((PlayNormalAnimation)(this)).SetActive((((byte)(0))) != 0);
				if (resetOnExit)
				{
					goto __obf_state_440_2;
				}
				goto IL_00b2;
			__obf_state_440_3:
				((PlayNormalAnimation)(this)).RestoreChildrenTransforms((Dictionary<string, PlayNormalAnimation.TransformState>)(_savedTransformStates));
				_savedTransformStates = null;
				_hasSavedStates = (byte)(0) != 0;
				goto IL_00b2;
			__obf_state_440_1:
				{
					((PlayNormalAnimation)(this)).AutoToggleSelelction((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_00b2:
				goto __obf_state_440_1;


		}

		protected override void OnReverse()
		{
						goto __obf_state_441_default;
			__obf_state_441_2:
				if (_hasSavedStates)
				{
					goto __obf_state_441_0;
				}
				goto IL_0044;
			__obf_state_441_3:
				((PlayNormalAnimation)(this)).RestoreChildrenTransforms((Dictionary<string, PlayNormalAnimation.TransformState>)(_savedTransformStates));
				_savedTransformStates = null;
				_hasSavedStates = (byte)(0) != 0;
				goto IL_0044;
			__obf_state_441_default:
				((PlayNormalAnimation)(this)).DetachPlayableOutput();
				((PlayNormalAnimation)(this)).SetActive((((byte)(0))) != 0);
				if (resetOnExit)
				{
					goto __obf_state_441_2;
				}
				goto IL_0044;
			__obf_state_441_0:
				if (_savedTransformStates != null)
				{
					goto __obf_state_441_3;
				}
				goto IL_0044;
			__obf_state_441_4:
				{
					((PlayNormalAnimation)(this)).AutoToggleSelelction((((byte)(0))) != 0);
					return;
				}
			IL_0044:
				goto __obf_state_441_4;


		}

		protected override void OnRootDisabled()
		{
						goto __obf_state_442_default;
			__obf_state_442_2:
				if (_savedTransformStates != null)
				{
					goto __obf_state_442_0;
				}
				goto IL_0079;
			__obf_state_442_3:
				if (_hasSavedStates)
				{
					goto __obf_state_442_2;
				}
				goto IL_0079;
			__obf_state_442_default:
				((PlayNormalAnimation)(this)).DestroyPlayableGraph();
				((PlayNormalAnimation)(this)).SetActive((((byte)(0))) != 0);
				if (resetOnExit)
				{
					goto __obf_state_442_3;
				}
				goto IL_0079;
			__obf_state_442_0:
				((PlayNormalAnimation)(this)).RestoreChildrenTransforms((Dictionary<string, PlayNormalAnimation.TransformState>)(_savedTransformStates));
				_savedTransformStates = null;
				_hasSavedStates = (byte)(0) != 0;
				goto IL_0079;
			__obf_state_442_1:
				{
					((PlayNormalAnimation)(this)).AutoToggleSelelction((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_0079:
				goto __obf_state_442_1;


		}

		private unsafe void DetachPlayableOutput()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AnimationPlayableOutput*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->SetTarget((Animator)(null));
					return;
				}
				if ((output).IsOutputValid())
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void AttachPlayableOutput()
		{
						goto __obf_state_443_default;
			__obf_state_443_0:
				((AnimationPlayableOutput*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->SetTarget((Animator)(animator));
				return;
			__obf_state_443_2:
				if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_443_0;
				}
				return;
			__obf_state_443_default:
				if ((output).IsOutputValid())
				{
					goto __obf_state_443_2;
				}
				return;


		}

		private unsafe void DestroyPlayableGraph()
		{
						goto __obf_state_444_default;
			__obf_state_444_0:
				Log.Info((string)(ZString.Format((string)("[PlayNormalAnimation]DestroyPlayableGraph, target:{0}"), (string)(((UnityEngine.Object)(target)).name))));
				goto IL_0051;
			__obf_state_444_2:
				((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->Destroy();
				return;
			__obf_state_444_3:
				if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->IsValid())
				{
					goto __obf_state_444_2;
				}
				return;
			__obf_state_444_default:
				{
					if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
					{
						goto __obf_state_444_0;
					}
					goto IL_0051;
				}
			IL_0051:
				goto __obf_state_444_3;


		}

		public override AnimationClip GetAnimationClip()
		{
			return animationClip;
		}

		public override float GetAnimationTime()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((AnimationClip)(animationClip)).length;
				case 1:
					return ((Slate.ActionClip)(this)).GetAnimationTime();
				}
				num = ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		public string GetAnimationName()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						break;
					}
					return string.Empty;
				case 1:
					return ((UnityEngine.Object)(animationClip)).name;
				}
				num = 1;
			}
		}

		public void SetActive(bool b)
		{
						goto __obf_state_445_default;
			__obf_state_445_4:
				((GameObject)(((GameObject)(target)).gameObject)).SetActive(((b ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_445_0:
				((Behaviour)(animator)).enabled = ((b ? ((byte)1) : ((byte)0))) != 0;
				goto IL_006a;
			__obf_state_445_1:
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_445_4;
				}
				return;
			__obf_state_445_3:
				if (!isStatic)
				{
					goto __obf_state_445_1;
				}
				return;
			__obf_state_445_default:
				{
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_445_0;
					}
					goto IL_006a;
				}
			IL_006a:
				goto __obf_state_445_3;


		}

		public override GameObject GetSelectObject()
		{
			return null;
		}

		public void InitAnimation()
		{
						goto __obf_state_446_default;
			__obf_state_446_2:
				if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_446_6;
				}
				goto IL_0102;
			__obf_state_446_5:
				if ((UnityEngine.Object)(animationController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_446_4;
				}
				goto IL_0102;
			__obf_state_446_6:
				if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
				{
					goto __obf_state_446_5;
				}
				goto IL_0102;
			__obf_state_446_4:
				((Animator)(animator)).runtimeAnimatorController = (RuntimeAnimatorController)(animationController);
				goto IL_0102;
			__obf_state_446_0:
				animator = ((GameObject)(target)).GetComponent<Animator>();
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_446_1;
				}
				goto IL_0086;
			__obf_state_446_1:
				animator = ((GameObject)(target)).AddComponent<Animator>();
				goto IL_0086;
			__obf_state_446_default:
				if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_446_0;
			__obf_state_446_3:
				{
					((PlayNormalAnimation)(this)).AutoIndexAnimation();
					return;
				}
			IL_0102:
				goto __obf_state_446_3;
			IL_0086:
				goto __obf_state_446_2;


		}

		protected unsafe virtual void AutoIndexAnimation()
		{
			AnimatorClipInfo[] array = default;
						goto __obf_state_447_default;
			__obf_state_447_default:
				if (Application.isPlaying)
				{
					goto __obf_state_447_5;
				}
				goto IL_0026;
			__obf_state_447_3:
				animationClip = ((AnimatorClipInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[0])))->clip;
				return;
			__obf_state_447_1:
				if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_447_0;
				}
				return;
			__obf_state_447_5:
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto IL_0026;
			__obf_state_447_0:
				array = ((Animator)(animator)).GetCurrentAnimatorClipInfo((0));
				if (array.Length != 0)
				{
					goto __obf_state_447_3;
				}
				return;
			__obf_state_447_2:
				{
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_447_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_447_2;


		}

		public void GetDependencies(List<string> lstRes)
		{
			((PlayNormalAnimation)(this)).InitAnimation();
		}

		public Dictionary<string, TransformState> SaveChildrenTransforms()
		{
			int num = 0;
			Dictionary<string, TransformState> dictionary = default;
			while (true)
			{
				switch (num)
				{
				default:
					dictionary = new Dictionary<string, TransformState>();
					num = ((!(UnityEngine.Object)(target) == (UnityEngine.Object)(null)) ? 2 : 1);
					break;
				case 1:
					UnityEngine.Debug.LogWarning(("PlayNormalAnimation: target is null, cannot save children transforms"));
					return dictionary;
				case 2:
				{
					string key = ((PlayNormalAnimation)(this)).GetTransformPath((Transform)(((GameObject)(target)).transform), (Transform)(null));
					dictionary[key] = new TransformState(((GameObject)(target)).transform);
					((PlayNormalAnimation)(this)).SaveChildrenRecursive((Transform)(((GameObject)(target)).transform), (Dictionary<string, PlayNormalAnimation.TransformState>)(dictionary));
					UnityEngine.Debug.Log(($"PlayNormalAnimation: Saved {dictionary.Count} transform states for object pool management"));
					return dictionary;
				}
				}
			}
		}

		public unsafe void RestoreChildrenTransforms(Dictionary<string, TransformState> savedStates)
		{
			TransformState value = default;
						goto __obf_state_448_default;
			__obf_state_448_1:
				{
					string key = ((PlayNormalAnimation)(this)).GetTransformPath((Transform)(((GameObject)(target)).transform), (Transform)(null));
					if (savedStates.TryGetValue(key, out value))
					{
						goto __obf_state_448_0;
					}
					goto IL_005d;
				}
			__obf_state_448_3:
				if (savedStates.Count == 0)
				{
					goto IL_008b;
				}
				goto __obf_state_448_1;
			__obf_state_448_0:
				((PlayNormalAnimation.TransformState*)((nint)(&value)))->ApplyTo((Transform)(((GameObject)(target)).transform));
				goto IL_005d;
			__obf_state_448_default:
				if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null) && savedStates != null)
				{
					goto __obf_state_448_3;
				}
				goto IL_008b;
			__obf_state_448_4:
				UnityEngine.Debug.LogWarning(("PlayNormalAnimation: target is null or saved states are empty, cannot restore transforms"));
				return;
			__obf_state_448_2:
				{
					((PlayNormalAnimation)(this)).RestoreChildrenRecursive((Transform)(((GameObject)(target)).transform), (Dictionary<string, PlayNormalAnimation.TransformState>)(savedStates));
					UnityEngine.Debug.Log(($"PlayNormalAnimation: Restored {savedStates.Count} transform states for object pool management"));
					return;
				}
			IL_005d:
				goto __obf_state_448_2;
			IL_008b:
				goto __obf_state_448_4;


		}

		public void ManualSaveTransforms()
		{
			_savedTransformStates = ((PlayNormalAnimation)(this)).SaveChildrenTransforms();
			_hasSavedStates = (byte)(1) != 0;
		}

		public void ManualRestoreTransforms()
		{
						goto __obf_state_449_default;
			__obf_state_449_1:
				if (_savedTransformStates != null)
				{
					goto __obf_state_449_0;
				}
				return;
			__obf_state_449_0:
				((PlayNormalAnimation)(this)).RestoreChildrenTransforms((Dictionary<string, PlayNormalAnimation.TransformState>)(_savedTransformStates));
				_savedTransformStates = null;
				_hasSavedStates = (byte)(0) != 0;
				return;
			__obf_state_449_default:
				if (_hasSavedStates)
				{
					goto __obf_state_449_1;
				}
				return;


		}

		public void ClearSavedTransforms()
		{
			_savedTransformStates = null;
			_hasSavedStates = (byte)(0) != 0;
		}

		private void SaveChildrenRecursive(Transform parent, Dictionary<string, TransformState> savedStates)
		{
			int num2 = default;
						goto __obf_state_450_default;
			__obf_state_450_2:
				{
					Transform transform = ((Transform)(parent)).GetChild((num2));
					string key = ((PlayNormalAnimation)(this)).GetTransformPath((Transform)(transform), (Transform)(parent));
					savedStates[key] = new TransformState(transform);
					((PlayNormalAnimation)(this)).SaveChildrenRecursive((Transform)(transform), (Dictionary<string, PlayNormalAnimation.TransformState>)(savedStates));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0078;
				}
			__obf_state_450_1:
				if (num2 >= ((Transform)(parent)).childCount)
				{
					return;
				}
				goto __obf_state_450_2;
			__obf_state_450_default:
				{
					num2 = 0;
					goto IL_0078;
				}
			IL_0078:
				goto __obf_state_450_1;


		}

		private unsafe void RestoreChildrenRecursive(Transform parent, Dictionary<string, TransformState> savedStates)
		{
			Transform transform = default;
			int num2 = default;
			TransformState value = default;
						goto __obf_state_451_default;
			__obf_state_451_1:
				((PlayNormalAnimation)(this)).RestoreChildrenRecursive((Transform)(transform), (Dictionary<string, PlayNormalAnimation.TransformState>)(savedStates));
				num2 += 1;
				goto IL_005f;
			__obf_state_451_4:
				{
					transform = ((Transform)(parent)).GetChild((num2));
					string key = ((PlayNormalAnimation)(this)).GetTransformPath((Transform)(transform), (Transform)(parent));
					if (savedStates.TryGetValue(key, out value))
					{
						goto __obf_state_451_0;
					}
					goto IL_0027;
				}
			__obf_state_451_0:
				((PlayNormalAnimation.TransformState*)((nint)(&value)))->ApplyTo((Transform)(transform));
				goto IL_0027;
			__obf_state_451_default:
				num2 = 0;
				goto IL_005f;
			__obf_state_451_2:
				{
					if (num2 < ((Transform)(parent)).childCount)
					{
						goto __obf_state_451_4;
					}
					return;
				}
			IL_005f:
				goto __obf_state_451_2;
			IL_0027:
				goto __obf_state_451_1;


		}

		private string GetTransformPath(Transform transform, Transform relativeTo)
		{
			int num = 2;
			string text = default;
			Transform transform2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					text = ((UnityEngine.Object)(transform)).name;
					transform2 = ((Transform)(transform)).parent;
					goto IL_00a2;
				case 4:
					text = ((UnityEngine.Object)(transform2)).name + "/" + text;
					transform2 = ((Transform)(transform2)).parent;
					goto IL_00a2;
				case 3:
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					return ((UnityEngine.Object)(transform)).name;
				default:
					num = ((!(UnityEngine.Object)(relativeTo) == (UnityEngine.Object)(null)) ? 5 : 1);
					continue;
				case 0:
					{
						if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(relativeTo))
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00a2:
					num = 3;
					continue;
				}
				break;
			}
			return text;
		}

		public void AutoToggleSelelction(bool enable)
		{
		}
	}
}
