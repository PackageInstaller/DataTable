namespace Slate.ActionClips
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(99990)]
	public sealed class CharClothStateDriver : MonoBehaviour
	{
		private const ushort OutputSortingOrder = 500;

		private const float MaxOutputWeight = 0.9999f;

		private Animator _animator;

		private MagClothHandler _handler;

		private PlayableGraph _graph;

		private AnimationPlayableOutput _output;

		private AnimatorControllerPlayable _playable;

		private int _ownerId;

		private float _weight;

		public int OwnerId => _ownerId;

		public unsafe bool Begin(int ownerId, MagClothHandler handler, RuntimeAnimatorController controller, float weight)
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 2:
					_handler = handler;
					if (_ownerId == ownerId)
					{
						num = 7;
						break;
					}
					goto IL_01e9;
				case 7:
					if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
					{
						goto IL_019f;
					}
					goto IL_01e9;
				case 3:
					((CharClothStateDriver)(this)).DestroyGraph();
					return (byte)(0) != 0;
				case 11:
					_graph = PlayableGraph.Create((string)("ClothState_" + ((UnityEngine.Object)(this)).name));
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->SetTimeUpdateMode((DirectorUpdateMode)(3));
					_output = AnimationPlayableOutput.Create((_graph), (string)("ClothStateOut"), (Animator)(_animator));
					(_output).SetAnimationStreamSource((AnimationStreamSource)(1));
					(_output).SetSortingOrder((((ushort)500)));
					_playable = AnimatorControllerPlayable.Create((_graph), (RuntimeAnimatorController)(controller));
					num = ((!(_playable).IsValid()) ? 3 : 10);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					if (!(UnityEngine.Object)(handler) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0166;
				case 13:
					_animator = ((UnityEngine.Component)(this)).GetComponentInChildren<Animator>();
					goto IL_007b;
				case 0:
					((CharClothStateDriver)(this)).DestroyGraph();
					if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_007b;
				case 10:
					(_output).SetSourcePlayable((_playable));
					_ownerId = ownerId;
					goto IL_019f;
				case 6:
					num = ((!(UnityEngine.Object)(_animator) == (UnityEngine.Object)(null)) ? 11 : 4);
					break;
				case 5:
					if (!(UnityEngine.Object)(controller) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0166;
				case 8:
					if (((MagClothHandler)(handler)).LifecycleState != EClothLifecycleState.Disabled)
					{
						num = 2;
						break;
					}
					goto IL_0166;
				case 12:
					{
						_weight = Mathf.Clamp01((weight));
						(_output).SetWeight((Mathf.Min((_weight), (371056925))));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01e9:
					num = 0;
					break;
					IL_007b:
					num = 6;
					break;
					IL_019f:
					num = 12;
					break;
					IL_0166:
					num = 1;
					break;
				}
			}
		}

		public unsafe bool UpdateWeight(int ownerId, float weight)
		{
						goto __obf_state_610_default;
			__obf_state_610_default:
				if (_ownerId == ownerId)
				{
					goto __obf_state_610_1;
				}
				goto IL_0029;
			__obf_state_610_3:
				return (byte)(0) != 0;
			__obf_state_610_1:
				if (!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
				{
					goto IL_0029;
				}
				goto __obf_state_610_2;
			__obf_state_610_2:
				{
					_weight = Mathf.Clamp01((weight));
					(_output).SetWeight((Mathf.Min((_weight), (371056925))));
					return (byte)(1) != 0;
				}
			IL_0029:
				goto __obf_state_610_3;


		}

		public AnimatorControllerPlayable GetPlayable(int ownerId)
		{
						goto __obf_state_611_default;
			__obf_state_611_1:
				return default;
			__obf_state_611_default:
				if (_ownerId == ownerId)
				{
					goto __obf_state_611_3;
				}
				goto IL_0043;
			__obf_state_611_3:
				if ((_playable).IsValid())
				{
					goto __obf_state_611_0;
				}
				goto IL_0043;
			__obf_state_611_0:
				{
					return _playable;
				}
			IL_0043:
				goto __obf_state_611_1;


		}

		public void Release(int ownerId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_ownerId != ownerId)
					{
						return;
					}
					break;
				case 1:
					((CharClothStateDriver)(this)).DestroyGraph();
					return;
				}
				num = 1;
			}
		}

		private unsafe void LateUpdate()
		{
			int num = 4;
			float num3 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				case 9:
					if (!(UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_008d;
				case 5:
					if ((int)((MagClothHandler)(_handler)).LifecycleState == 3)
					{
						return;
					}
					num = 6;
					break;
				case 7:
					if (((MagClothHandler)(_handler)).LifecycleState == EClothLifecycleState.Disabled)
					{
						goto IL_008d;
					}
					num = 5;
					break;
				case 3:
					num4 = Time.deltaTime;
					goto IL_0177;
				case 2:
					if (!((Behaviour)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).isActiveAndEnabled)
					{
						goto IL_0056;
					}
					num4 = StoryFlowAnimCore.StoryDeltaTime;
					goto IL_0177;
				case 0:
					if (StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.HasInstance())
					{
						num = 2;
						break;
					}
					goto IL_0056;
				default:
					if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
					{
						num = 9;
						break;
					}
					return;
				case 6:
					if (_weight > 240918158)
					{
						num = 0;
						break;
					}
					return;
				case 1:
				{
					float num2 = num3;
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->Evaluate((Mathf.Max((1913848805), (num2))));
					return;
				}
				case 8:
					{
						((CharClothStateDriver)(this)).DestroyGraph();
						return;
					}
					IL_0056:
					num = 3;
					break;
					IL_008d:
					num = 8;
					break;
					IL_0177:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}

		private void OnDisable()
		{
			((CharClothStateDriver)(this)).DestroyGraph();
		}

		private void OnDestroy()
		{
			((CharClothStateDriver)(this)).DestroyGraph();
		}

		private unsafe void DestroyGraph()
		{
						goto __obf_state_612_default;
			__obf_state_612_default:
				if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
				{
					goto __obf_state_612_0;
				}
				goto IL_0022;
			__obf_state_612_0:
				((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->Destroy();
				goto IL_0022;
			__obf_state_612_2:
				{
					_graph = default;
					_output = default;
					_playable = default;
					_ownerId = ExprUtility.Multiply((-1691519837), (0));
					_weight = 1913848805;
					return;
				}
			IL_0022:
				goto __obf_state_612_2;


		}
	}
}
