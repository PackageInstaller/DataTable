namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	public sealed class StoryFlowHandheldRuntime : StoryFlowRuntimeBehaviourBase
	{
		private sealed class SlotRuntime
		{
			public GameObject hangingNode;

			public GameObject instance;

			public StoryFlowHandheldInstanceKey instanceKey;

			public StoryFlowHandheldSourceKind sourceKind;

			public StoryFlowObjectAnimationGraphRuntime graphRuntime;

			public StoryFlowObjectAnimationTransition transition;

			public readonly List<StoryFlowAnimationClipState> animStateBuffer = new List<StoryFlowAnimationClipState>();
		}

		private readonly Dictionary<int, SlotRuntime> _slots = new Dictionary<int, SlotRuntime>();

		private StoryFlowHandheldContext _boundContext;

		private StoryFlowResolvedHandheldFrame? _pendingFrame;

		private readonly List<int> _staleSlotBuffer = new List<int>();

		internal void StageResolvedFrame(StoryFlowResolvedHandheldFrame frame)
		{
			_pendingFrame = frame;
		}

		internal void BindContext(StoryFlowHandheldContext context)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_boundContext == context)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowHandheldRuntime)(this)).ClearAll();
					_boundContext = context;
					return;
				}
				num = 0;
			}
		}

		protected override void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
			int num = 0;
			StoryFlowHandheldRuntime storyFlowHandheldRuntime3 = default;
			StoryFlowResolvedHandheldFrame? storyFlowResolvedHandheldFrame3 = default;
			StoryFlowResolvedHandheldFrame? pendingFrame = default;
			StoryFlowHandheldRuntime storyFlowHandheldRuntime = default;
			StoryFlowResolvedHandheldFrame storyFlowResolvedHandheldFrame = default;
			while (true)
			{
				StoryFlowHandheldRuntime storyFlowHandheldRuntime2;
				StoryFlowResolvedHandheldFrame storyFlowResolvedHandheldFrame2;
				switch (num)
				{
				case 3:
					storyFlowHandheldRuntime2 = storyFlowHandheldRuntime3;
					storyFlowResolvedHandheldFrame2 = storyFlowResolvedHandheldFrame3.GetValueOrDefault();
					goto IL_0090;
				case 2:
					storyFlowHandheldRuntime2 = storyFlowHandheldRuntime3;
					storyFlowResolvedHandheldFrame2 = ((StoryFlowHandheldContext)(_boundContext)).resolvedFrame;
					goto IL_0090;
				case 4:
					pendingFrame = _pendingFrame;
					_pendingFrame = null;
					storyFlowResolvedHandheldFrame3 = pendingFrame;
					if (!storyFlowResolvedHandheldFrame3.HasValue)
					{
						storyFlowHandheldRuntime3 = this;
						num = 2;
					}
					else
					{
						storyFlowHandheldRuntime3 = this;
						num = 3;
					}
					break;
				default:
					if (_boundContext == null)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					{
						((StoryFlowHandheldRuntime)(storyFlowHandheldRuntime)).SyncFrame((storyFlowResolvedHandheldFrame), ((pendingFrame.HasValue ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0090:
					storyFlowResolvedHandheldFrame = storyFlowResolvedHandheldFrame2;
					storyFlowHandheldRuntime = storyFlowHandheldRuntime2;
					num = 1;
					break;
				}
			}
		}

		internal void ClearAll()
		{
			switch (0)
			{
			}
			_pendingFrame = null;
			Dictionary<int, SlotRuntime>.Enumerator enumerator = _slots.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0066:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_003a;
							}
							num = 1;
							continue;
						}
						((StoryFlowHandheldRuntime)(this)).DestroySlot((StoryFlowHandheldRuntime.SlotRuntime)(enumerator.Current.Value));
						goto IL_0066;
						continue;
						end_IL_003a:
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
			_slots.Clear();
		}

		private void OnDestroy()
		{
			switch (0)
			{
			}
			StoryFlowRuntimeObjectUtility.HostDestructionScope hostDestructionScope = StoryFlowRuntimeObjectUtility.BeginHostDestruction((Transform)(((UnityEngine.Component)(this)).transform));
			try
			{
				switch (0)
				{
				}
				((StoryFlowHandheldRuntime)(this)).ClearAll();
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)hostDestructionScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		private void SyncFrame(StoryFlowResolvedHandheldFrame frame, bool hasNewFrame)
		{
			int num = 3;
			IList<StoryFlowResolvedHandheldSlotFrame> slots = default;
			int num4 = default;
			int num2 = default;
			int num6 = default;
			KeyValuePair<int, SlotRuntime> current = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				default:
					slots = frame.slots;
					if (slots == null)
					{
						num = 0;
						break;
					}
					num5 = slots.Count;
					goto IL_00b6;
				case 4:
					((StoryFlowHandheldRuntime)(this)).SyncSlot((slots[num4]), ((hasNewFrame ? ((byte)1) : ((byte)0))) != 0);
					num4 += 1;
					goto IL_0034;
				case 2:
					num2 = num6;
					num4 = 0;
					goto IL_0034;
				case 0:
					num5 = 0;
					goto IL_00b6;
				case 5:
					num = ((num4 < num2) ? 4 : 1);
					break;
				case 1:
					{
						_staleSlotBuffer.Clear();
						Dictionary<int, SlotRuntime>.Enumerator enumerator = _slots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_014c:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00e4;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (!StoryFlowHandheldRuntime.IsSlotInFrame((current.Key), (IList<StoryFlowResolvedHandheldSlotFrame>)(slots), (num2)))
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										_staleSlotBuffer.Add(current.Key);
										break;
									}
									goto IL_014c;
									continue;
									end_IL_00e4:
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
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (num3 >= _staleSlotBuffer.Count)
								{
									return;
								}
								num = 0;
								continue;
							default:
								num3 = 0;
								break;
							case 0:
								((StoryFlowHandheldRuntime)(this)).DestroySlot((StoryFlowHandheldRuntime.SlotRuntime)(_slots[_staleSlotBuffer[num3]]));
								_slots.Remove(_staleSlotBuffer[num3]);
								num3 += 1;
								break;
							}
							num = 1;
						}
					}
					IL_0034:
					num = 5;
					break;
					IL_00b6:
					num6 = num5;
					num = 2;
					break;
				}
			}
		}

		private unsafe void SyncSlot(StoryFlowResolvedHandheldSlotFrame slotFrame, bool hasNewFrame)
		{
			int num = 14;
			SlotRuntime slotRuntime = default;
			StoryFlowHandheldSlotState slotState = default;
			int num5 = default;
			bool flag = default;
			StoryFlowObjectAnimationGraphRuntime storyFlowObjectAnimationGraphRuntime = default;
			int num4 = default;
			IList<StoryFlowAnimationClipState> objectAnimationStates = default;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 0:
					num3 = ((slotRuntime.sourceKind == slotFrame.sourceKind) ? 1 : 0);
					goto IL_02c5;
				case 13:
					((StoryFlowObjectAnimationTransition)(slotRuntime.transition)).Clear();
					goto IL_024e;
				case 11:
					((StoryFlowHandheldRuntime)(this)).DestroySlot((StoryFlowHandheldRuntime.SlotRuntime)(slotRuntime));
					((StoryFlowHandheldRuntime)(this)).CreateSlotInstance((StoryFlowHandheldRuntime.SlotRuntime)(slotRuntime), (slotState), (StoryFlowHandheldSourceKind)((int)slotFrame.sourceKind));
					goto IL_0242;
				case 12:
				{
					StoryFlowTransitionMode storyFlowTransitionMode = (StoryFlowTransitionMode)num5;
					((StoryFlowClipStateTransitionBase)(slotRuntime.transition)).SetPoseStates((IList<StoryFlowAnimationClipState>)(slotRuntime.animStateBuffer), (StoryFlowTransitionMode)((int)storyFlowTransitionMode), (slotFrame.transitionDuration), (AnimationCurve)(slotFrame.transitionCurve));
					goto IL_024e;
				}
				case 4:
					return;
				case 5:
					if (slotState.objectStateCount > 0)
					{
						num = 9;
						break;
					}
					goto IL_0236;
				case 10:
					num = ((!((StoryFlowHandheldInstanceKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref slotRuntime.instanceKey)))->Equals((slotState.instanceKey))) ? 2 : 0);
					break;
				case 6:
					((StoryFlowHandheldRuntime)(this)).DestroySlot((StoryFlowHandheldRuntime.SlotRuntime)(slotRuntime));
					return;
				case 15:
					if (slotRuntime.transition == null)
					{
						return;
					}
					if (hasNewFrame || !flag)
					{
						num = 17;
						break;
					}
					goto IL_024e;
				case 1:
				{
					((StoryFlowObjectAnimationTransition)(slotRuntime.transition)).ApplyToGraph();
					StoryFlowObjectAnimationGraphRuntime graphRuntime = slotRuntime.graphRuntime;
					if ((object)graphRuntime == null)
					{
						storyFlowObjectAnimationGraphRuntime = graphRuntime;
						num = 4;
					}
					else
					{
						storyFlowObjectAnimationGraphRuntime = graphRuntime;
						num = 16;
					}
					break;
				}
				case 3:
					num2 = 1;
					goto IL_02d3;
				case 7:
					flag = (byte)num4 != 0;
					if (!flag)
					{
						num = 11;
						break;
					}
					goto IL_0242;
				case 17:
					objectAnimationStates = slotFrame.objectAnimationStates;
					if (objectAnimationStates != null)
					{
						num = 5;
						break;
					}
					goto IL_0236;
				default:
					slotRuntime = ((StoryFlowHandheldRuntime)(this)).GetOrCreateSlot((slotFrame.slotId));
					((StoryFlowHandheldRuntime)(this)).ValidateSlotAlive((StoryFlowHandheldRuntime.SlotRuntime)(slotRuntime));
					slotState = slotFrame.slotState;
					num = (((StoryFlowHandheldSlotState*)((nint)(&slotState)))->hasHandheld ? 10 : 8);
					break;
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02c5;
				case 8:
					if (((StoryFlowHandheldInstanceKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref slotRuntime.instanceKey)))->isValid)
					{
						num = 6;
						break;
					}
					return;
				case 9:
					StoryFlowAnimationStateUtility.CopyStateRange((IList<StoryFlowAnimationClipState>)(objectAnimationStates), (slotState.objectStateStart), (slotState.objectStateCount), (List<StoryFlowAnimationClipState>)(slotRuntime.animStateBuffer));
					if (!flag)
					{
						num = 3;
						break;
					}
					num2 = (int)slotFrame.transitionMode;
					goto IL_02d3;
				case 16:
					{
						((StoryFlowObjectAnimationGraphRuntime)(storyFlowObjectAnimationGraphRuntime)).EvaluateFrame();
						return;
					}
					IL_0242:
					num = 15;
					break;
					IL_024e:
					num = 1;
					break;
					IL_02c5:
					num4 = num3;
					num = 7;
					break;
					IL_02d3:
					num5 = num2;
					num = 12;
					break;
					IL_0236:
					num = 13;
					break;
				}
			}
		}

		private void ValidateSlotAlive(SlotRuntime slot)
		{
						goto __obf_state_92_default;
			__obf_state_92_2:
				if ((UnityEngine.Object)(slot.hangingNode) != (UnityEngine.Object)(null))
				{
					goto __obf_state_92_0;
				}
				goto IL_0076;
			__obf_state_92_0:
				if ((UnityEngine.Object)(slot.graphRuntime) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto IL_0076;
			__obf_state_92_default:
				if ((UnityEngine.Object)(slot.instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_92_2;
				}
				goto IL_0076;
			__obf_state_92_1:
				{
					((StoryFlowHandheldRuntime)(this)).DestroySlot((StoryFlowHandheldRuntime.SlotRuntime)(slot));
					return;
				}
			IL_0076:
				goto __obf_state_92_1;


		}

		private void CreateSlotInstance(SlotRuntime slot, StoryFlowHandheldSlotState target, StoryFlowHandheldSourceKind sourceKind)
		{
			int num = 2;
			StoryFlowHandheldAttachment attachment = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					attachment = target.attachment;
					if ((UnityEngine.Object)(attachment.prefab) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 1:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[Handheld] 手持物挂点解析失败，实例未创建。挂点 = "), (string)(attachment.anchorName))), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				case 0:
					if (string.IsNullOrEmpty(attachment.anchorName))
					{
						return;
					}
					num = 3;
					break;
				case 3:
					transform = StoryFlowTransformUtility.FindChildRecursive((Transform)(((UnityEngine.Component)(this)).transform), (string)(attachment.anchorName));
					num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 4 : 1);
					break;
				case 4:
				{
					GameObject gameObject = new GameObject(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(attachment.anchorName), (string)("_HandheldHanging")));
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (attachment.positionOffset);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.Euler((attachment.rotationOffset)));
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (attachment.localScale);
					GameObject gameObject2 = UnityEngine.Object.Instantiate((GameObject)(attachment.prefab), (Transform)(((GameObject)(gameObject)).transform));
					((Transform)(((GameObject)(gameObject2)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(gameObject2)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject2)).transform)).localScale = (Vector3.one);
					((GameObject)(gameObject2)).SetActive((((byte)(1))) != 0);
					StoryFlowObjectAnimationGraphRuntime graphRuntime = ((GameObject)(gameObject2)).AddComponent<StoryFlowObjectAnimationGraphRuntime>();
					slot.hangingNode = gameObject;
					slot.instance = gameObject2;
					slot.instanceKey = target.instanceKey;
					slot.sourceKind = sourceKind;
					slot.graphRuntime = graphRuntime;
					slot.transition = new StoryFlowObjectAnimationTransition(graphRuntime, StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("Handheld:Slot"), (target.slotId)));
					StoryFlowHandheldInstanceHook.NotifyCreated((GameObject)(((UnityEngine.Component)(this)).gameObject), (GameObject)(gameObject2));
					return;
				}
				}
			}
		}

		private void DestroySlot(SlotRuntime slot)
		{
						goto __obf_state_93_default;
			__obf_state_93_default:
				if ((UnityEngine.Object)(slot.instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_93_3;
				}
				goto IL_0059;
			__obf_state_93_3:
				StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(slot.instance));
				goto IL_0059;
			__obf_state_93_2:
				StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(slot.hangingNode));
				goto IL_003f;
			__obf_state_93_4:
				if ((UnityEngine.Object)(slot.hangingNode) != (UnityEngine.Object)(null))
				{
					goto __obf_state_93_2;
				}
				goto IL_003f;
			__obf_state_93_0:
				{
					slot.instance = null;
					slot.hangingNode = null;
					slot.graphRuntime = null;
					slot.transition = null;
					slot.instanceKey = default;
					return;
				}
			IL_0059:
				goto __obf_state_93_4;
			IL_003f:
				goto __obf_state_93_0;


		}

		private SlotRuntime GetOrCreateSlot(int slotId)
		{
			int num = 1;
			SlotRuntime value;
			while (true)
			{
				switch (num)
				{
				case 0:
					value = new SlotRuntime();
					_slots[slotId] = value;
					break;
				default:
					if (!_slots.TryGetValue(slotId, out value))
					{
						goto IL_0045;
					}
					break;
				}
				break;
				IL_0045:
				num = 0;
			}
			return value;
		}

		private static bool IsSlotInFrame(int slotId, IList<StoryFlowResolvedHandheldSlotFrame> slots, int slotCount)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0047;
				case 3:
					num = ((slots[num2].slotId == slotId) ? 1 : 5);
					break;
				case 4:
					num = ((num2 < slotCount) ? 3 : 2);
					break;
				default:
					num2 = 0;
					goto IL_0047;
				case 1:
					return (byte)(1) != 0;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_0047:
					num = 4;
					break;
				}
			}
		}
	}
}
