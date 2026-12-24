namespace StoryFlowSequencer
{
	public sealed class StoryFlowMirrorPoseCache
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			public int[] depths;

			internal int <BuildSharedArrays>b__0(int left, int right)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = depths[left].CompareTo(depths[right]);
						if (num2 == 0)
						{
							break;
						}
						return num2;
					}
					case 0:
						return left.CompareTo(right);
					}
					num = 0;
				}
			}
		}

		private readonly List<Transform> _sourceBones = new List<Transform>();

		private readonly List<Transform> _targetBones = new List<Transform>();

		private Animator _animator;

		private NativeArray<TransformStreamHandle> _sourceHandles;

		private NativeArray<TransformStreamHandle> _targetHandles;

		private TransformStreamHandle _rootHandle;

		private NativeArray<int> _targetWriteOrder;

		private Quaternion _boneBasisCorrection;

		private Transform _mirrorRoot;

		public unsafe int entryCount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return 0;
					case 2:
						return ((NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _sourceHandles)))->Length;
					}
					num = (((NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _sourceHandles)))->IsCreated ? 2 : 0);
				}
			}
		}

		public int skippedEntryCount { get; private set; }

		public Transform mirrorRoot => _mirrorRoot;

		public bool isValid
		{
			get
			{
								goto __obf_state_10_default;
				__obf_state_10_default:
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_10_0;
					}
					goto IL_001e;
				__obf_state_10_0:
					if (((StoryFlowMirrorPoseCache)(this)).entryCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_10_1;
					}
					goto IL_001e;
				__obf_state_10_1:
					return (UnityEngine.Object)(_mirrorRoot) != (UnityEngine.Object)(null);
				__obf_state_10_3:
					{
						return (byte)(0) != 0;
					}
				IL_001e:
					goto __obf_state_10_3;


			}
		}

		public void Build(Animator animator, StoryFlowMirrorTable mirrorTable)
		{
			int num = 20;
			Transform transform3 = default;
			StoryFlowMirrorPoseCache storyFlowMirrorPoseCache = default;
			StoryFlowMirrorEntry storyFlowMirrorEntry = default;
			Transform transform2 = default;
			List<string> list = default;
			int num2 = default;
			StoryFlowMirrorPoseCache storyFlowMirrorPoseCache3 = default;
			int num4 = default;
			Transform transform = default;
			while (true)
			{
				StoryFlowMirrorPoseCache storyFlowMirrorPoseCache2;
				int num3;
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(transform3) == (UnityEngine.Object)(null))
					{
						goto IL_019a;
					}
					num = 12;
					break;
				case 11:
					storyFlowMirrorPoseCache2 = storyFlowMirrorPoseCache;
					num3 = 0;
					goto IL_0386;
				case 16:
					if (!string.IsNullOrEmpty(storyFlowMirrorEntry.sourceBonePath))
					{
						num = 18;
						break;
					}
					goto IL_01f8;
				case 14:
					transform2 = (_mirrorRoot = ((UnityEngine.Component)(animator)).transform);
					_boneBasisCorrection = StoryFlowMirrorPoseUtility.GetBoneBasisCorrection((StoryFlowMirrorFlipAxis)((int)mirrorTable.boneReflectionAxis));
					_animator = animator;
					list = null;
					num2 = 0;
					goto IL_01e0;
				case 9:
					storyFlowMirrorPoseCache2 = storyFlowMirrorPoseCache;
					num3 = list.Count;
					goto IL_0386;
				default:
					((StoryFlowMirrorPoseCache)(this)).Clear();
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					return;
				case 3:
					list.Add(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(storyFlowMirrorEntry.sourceBonePath), (string)("→"), (string)(storyFlowMirrorEntry.targetBonePath)));
					goto IL_01f8;
				case 6:
					((StoryFlowMirrorPoseCache)(storyFlowMirrorPoseCache3)).skippedEntryCount = (num4);
					if (list != null)
					{
						num = 10;
						break;
					}
					goto IL_0259;
				case 1:
					num = ((num2 < mirrorTable.entries.Count) ? 13 : 15);
					break;
				case 12:
					_sourceBones.Add(transform);
					_targetBones.Add(transform3);
					goto IL_01f8;
				case 13:
					storyFlowMirrorEntry = mirrorTable.entries[num2];
					if (storyFlowMirrorEntry != null)
					{
						num = 16;
						break;
					}
					goto IL_01f8;
				case 17:
					if (!(UnityEngine.Object)(mirrorTable) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 8:
					if (_sourceBones.Count != 0)
					{
						num = 0;
						break;
					}
					return;
				case 18:
					if (!string.IsNullOrEmpty(storyFlowMirrorEntry.targetBonePath))
					{
						num = 4;
						break;
					}
					goto IL_01f8;
				case 5:
					if (mirrorTable.entries != null)
					{
						num = 2;
						break;
					}
					return;
				case 19:
					num2 += 1;
					goto IL_01e0;
				case 4:
					transform = ((Transform)(transform2)).Find((string)(storyFlowMirrorEntry.sourceBonePath));
					transform3 = ((Transform)(transform2)).Find((string)(storyFlowMirrorEntry.targetBonePath));
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_019a;
				case 15:
					if (list == null)
					{
						storyFlowMirrorPoseCache = this;
						num = 11;
					}
					else
					{
						storyFlowMirrorPoseCache = this;
						num = 9;
					}
					break;
				case 10:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[StoryFlowMirrorPoseCache] 镜像条目被跳过（骨骼路径未命中；旧骨名数据需用建表工具升级为路径条目）："), (string)(StoryFlowMirrorPoseCache.ConcatSkippedEntries((List<string>)(list), (string)(", "))))), (UnityEngine.Object)(null));
					goto IL_0259;
				case 2:
					if (mirrorTable.entries.Count != 0)
					{
						num = 14;
						break;
					}
					return;
				case 0:
					{
						((StoryFlowMirrorPoseCache)(this)).BuildSharedArrays();
						return;
					}
					IL_0259:
					num = 8;
					break;
					IL_01e0:
					num = 1;
					break;
					IL_019a:
					if (list == null)
					{
						list = new List<string>();
					}
					num = 3;
					break;
					IL_01f8:
					num = 19;
					break;
					IL_0386:
					num4 = num3;
					storyFlowMirrorPoseCache3 = storyFlowMirrorPoseCache2;
					num = 6;
					break;
				}
			}
		}

		private static string ConcatSkippedEntries(List<string> entries, string separator)
		{
			int num = 4;
			int num2 = default;
			string text = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 3:
					if (num2 < entries.Count)
					{
						num = 1;
						continue;
					}
					return text;
				case 0:
					text = (string)obj;
					num2 = 1;
					goto IL_0072;
				case 2:
					text2 = entries[0];
					break;
				default:
					if (entries.Count > 0)
					{
						num = 2;
						continue;
					}
					text2 = string.Empty;
					break;
				case 1:
					{
						text = StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(text), (string)(separator), (string)(entries[num2]));
						num2 += 1;
						goto IL_0072;
					}
					IL_0072:
					num = 3;
					continue;
				}
				obj = text2;
				num = 0;
			}
		}

		public unsafe StoryFlowMirrorPoseJob CreateJob(bool mirrorEnabled)
		{
			int num = 3;
			int num2 = default;
			StoryFlowMirrorPoseJob result = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((StoryFlowMirrorPoseCache)(this)).entryCount;
					result.sourceBones = new NativeArray<TransformStreamHandle>(num2, (Allocator)ExprUtility.Add((2018297415), (-2018297411)), (NativeArrayOptions)(0));
					result.targetBones = new NativeArray<TransformStreamHandle>(num2, (Allocator)(4), (NativeArrayOptions)ExprUtility.Multiply((-1691519837), (0)));
					num3 = 0;
					goto IL_014b;
				case 1:
					num = ((num3 >= num2) ? 4 : 0);
					continue;
				case 0:
					(*(NativeArray<TransformStreamHandle>*)((nint)(&result.sourceBones)))[(num3)] = ((*(NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _sourceHandles)))[(num3)]);
					(*(NativeArray<TransformStreamHandle>*)((nint)(&result.targetBones)))[(num3)] = ((*(NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _targetHandles)))[(num3)]);
					num3 += 1;
					goto IL_014b;
				case 4:
					{
						result.rootBone = _rootHandle;
						result.targetWriteOrder = _targetWriteOrder;
						result.boneBasisCorrection = _boneBasisCorrection;
						result.rotationBuffer = new NativeArray<Quaternion>(num2, (Allocator)(4), (NativeArrayOptions)(0));
						result.positionBuffer = new NativeArray<Vector3>(num2, (Allocator)(4), (NativeArrayOptions)(0));
						return result;
					}
					IL_014b:
					num = 1;
					continue;
				}
				result = new StoryFlowMirrorPoseJob
				{
					mirrorEnabled = mirrorEnabled
				};
				if (!((StoryFlowMirrorPoseCache)(this)).isValid)
				{
					return result;
				}
				num = 2;
			}
		}

		public unsafe void Clear()
		{
						goto __obf_state_11_default;
			__obf_state_11_default:
				_sourceBones.Clear();
				_targetBones.Clear();
				_animator = null;
				if (((NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _sourceHandles)))->IsCreated)
				{
					goto __obf_state_11_5;
				}
				goto IL_00ed;
			__obf_state_11_0:
				if (((NativeArray<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _targetWriteOrder)))->IsCreated)
				{
					goto __obf_state_11_4;
				}
				goto IL_007a;
			__obf_state_11_5:
				((NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _sourceHandles)))->Dispose();
				goto IL_00ed;
			__obf_state_11_3:
				((NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _targetHandles)))->Dispose();
				goto IL_00f8;
			__obf_state_11_4:
				((NativeArray<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _targetWriteOrder)))->Dispose();
				goto IL_007a;
			__obf_state_11_6:
				if (((NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _targetHandles)))->IsCreated)
				{
					goto __obf_state_11_3;
				}
				goto IL_00f8;
			__obf_state_11_1:
				{
					_sourceHandles = default;
					_targetHandles = default;
					_targetWriteOrder = default;
					_rootHandle = default;
					_boneBasisCorrection = Quaternion.identity;
					_mirrorRoot = null;
					((StoryFlowMirrorPoseCache)(this)).skippedEntryCount = (0);
					return;
				}
			IL_00f8:
				goto __obf_state_11_0;
			IL_00ed:
				goto __obf_state_11_6;
			IL_007a:
				goto __obf_state_11_1;


		}

		private unsafe void BuildSharedArrays()
		{
			int num = 5;
			int num2 = default;
			int count = default;
			int num3 = default;
			int[] array = default;
			<>c__DisplayClass23_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 < count) ? 2 : 3);
					continue;
				case 1:
					(*(NativeArray<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _targetWriteOrder)))[(num3)] = (array[num3]);
					num3 += 1;
					goto IL_0134;
				case 0:
					if (num3 < count)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					Array.Sort(array, obj.<BuildSharedArrays>b__0);
					num3 = 0;
					goto IL_0134;
				case 2:
					(*(NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _sourceHandles)))[(num2)] = (StoryFlowSequencerAnimationApi.BindStreamTransform((Animator)(_animator), (Transform)(_sourceBones[num2])));
					(*(NativeArray<TransformStreamHandle>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _targetHandles)))[(num2)] = (StoryFlowSequencerAnimationApi.BindStreamTransform((Animator)(_animator), (Transform)(_targetBones[num2])));
					array[num2] = num2;
					obj.depths[num2] = StoryFlowMirrorPoseCache.GetHierarchyDepth((Transform)(_targetBones[num2]));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					{
						obj = new <>c__DisplayClass23_0();
						count = _sourceBones.Count;
						_sourceHandles = new NativeArray<TransformStreamHandle>(count, (Allocator)(4), (NativeArrayOptions)(0));
						_targetHandles = new NativeArray<TransformStreamHandle>(count, (Allocator)(4), (NativeArrayOptions)(0));
						_targetWriteOrder = new NativeArray<int>(count, (Allocator)(4), (NativeArrayOptions)(0));
						array = new int[count];
						obj.depths = new int[count];
						_rootHandle = StoryFlowSequencerAnimationApi.BindStreamTransform((Animator)(_animator), (Transform)(_mirrorRoot));
						num2 = ExprUtility.Multiply((-1691519837), (0));
						break;
					}
					IL_0134:
					num = 0;
					continue;
				}
				num = 4;
			}
		}

		private static int GetHierarchyDepth(Transform bone)
		{
			int num2 = default;
			Transform transform = default;
						goto __obf_state_12_default;
			__obf_state_12_default:
				num2 = 0;
				transform = ((Transform)(bone)).parent;
				goto IL_001a;
			__obf_state_12_1:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_12_2;
				}
				return num2;
			__obf_state_12_2:
				{
					num2 = ExprUtility.Add((num2), (1));
					transform = ((Transform)(transform)).parent;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_12_1;


		}
	}
}
