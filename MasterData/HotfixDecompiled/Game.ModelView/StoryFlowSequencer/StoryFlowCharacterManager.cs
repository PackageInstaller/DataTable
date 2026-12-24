namespace StoryFlowSequencer
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public sealed class StoryFlowCharacterManager : StoryFlowSingletonManagerBase<StoryFlowCharacterManager>
	{
		public readonly struct SlotOption(int slotId, string displayName)
		{
			public readonly int slotId = slotId;

			public readonly string displayName = displayName;
		}

		public enum ActorRegistrationSource
		{
			SlotAssignment,
			CharacterDirect
		}

		[Serializable]
		public sealed class RegisteredSlotInfo
		{
			[InspectorName("Slot ID")]
			public int slotId;

			[InspectorName("Actor引用")]
			public GameObject actor;

			[InspectorName("Character ID")]
			public int characterId;

			[InspectorName("是否立牌")]
			public bool isSignBoard;

			[InspectorName("运行时组件")]
			public StoryFlowCharacterRuntimeComponent runtime;

			[InspectorName("挂点集合")]
			public StoryFlowCharacterAnchorCollection anchorCollection;

			[InspectorName("外置StaticHangings实例")]
			public GameObject staticHangingsInstance;

			[InspectorName("外置StaticHangings根节点")]
			public Transform staticHangingsRoot;

			[InspectorName("登记来源")]
			public ActorRegistrationSource registrationSource;
		}

		public readonly struct RegisteredSlotDebugInfo
		{
			public readonly int slotId;

			public readonly GameObject actor;

			public readonly int characterId;

			public readonly bool isSignBoard;

			public readonly ActorRegistrationSource registrationSource;

			public readonly bool hasRuntime;

			public readonly bool hasAnchorCollection;

			public readonly bool hasStaticHangingsInstance;

			public readonly bool hasStaticHangingsRoot;

			public bool hasValidSlot => (uint)slotId > (uint)ExprUtility.Multiply((-1691519837), (0));

			public RegisteredSlotDebugInfo(RegisteredSlotInfo info)
			{
				int num = 20;
				ref RegisteredSlotDebugInfo reference12 = default;
				ref RegisteredSlotDebugInfo reference9 = default;
				ref RegisteredSlotDebugInfo reference26 = default;
				int num16 = default;
				ref RegisteredSlotDebugInfo reference7 = default;
				ref RegisteredSlotDebugInfo reference21 = default;
				ref RegisteredSlotDebugInfo reference22 = default;
				int num12 = default;
				ref RegisteredSlotDebugInfo reference4 = default;
				ref RegisteredSlotDebugInfo reference17 = default;
				ref RegisteredSlotDebugInfo reference14 = default;
				ref RegisteredSlotDebugInfo reference23 = default;
				int num13 = default;
				ref RegisteredSlotDebugInfo reference10 = default;
				object obj2 = default;
				ref RegisteredSlotDebugInfo reference20 = default;
				ref RegisteredSlotDebugInfo reference2 = default;
				ref RegisteredSlotDebugInfo reference15 = default;
				int num8 = default;
				ref RegisteredSlotDebugInfo reference5 = default;
				int num4 = default;
				ref RegisteredSlotDebugInfo reference16 = default;
				int num9 = default;
				ref RegisteredSlotDebugInfo reference11 = default;
				int num6 = default;
				ref RegisteredSlotDebugInfo reference = default;
				int num2 = default;
				while (true)
				{
					ref RegisteredSlotDebugInfo reference27;
					int num17;
					ref RegisteredSlotDebugInfo reference8;
					int num5;
					ref RegisteredSlotDebugInfo reference25;
					int num15;
					ref RegisteredSlotDebugInfo reference18;
					int num10;
					ref RegisteredSlotDebugInfo reference13;
					int num7;
					ref RegisteredSlotDebugInfo reference3;
					int num3;
					ref RegisteredSlotDebugInfo reference24;
					int num14;
					ref RegisteredSlotDebugInfo reference19;
					int num11;
					ref RegisteredSlotDebugInfo reference6;
					object obj;
					switch (num)
					{
					case 14:
						reference27 = ref reference12;
						num17 = 0;
						goto IL_0355;
					case 24:
						reference8 = ref reference9;
						num5 = 0;
						goto IL_032c;
					case 15:
						reference26.slotId = num16;
						if (info == null)
						{
							reference7 = ref this;
							num = 27;
						}
						else
						{
							reference7 = ref this;
							num = 5;
						}
						break;
					case 9:
						reference25 = ref reference21;
						num15 = ((UnityEngine.Object)(info.staticHangingsInstance) != (UnityEngine.Object)(null) ? 1 : 0);
						goto IL_03a7;
					case 8:
						reference22.hasRuntime = (byte)num12 != 0;
						if (info != null)
						{
							reference4 = ref this;
							num = 16;
						}
						else
						{
							reference4 = ref this;
							num = 10;
						}
						break;
					case 3:
						reference18 = ref reference17;
						num10 = 0;
						goto IL_03d0;
					case 21:
						reference13 = ref reference14;
						num7 = (info.isSignBoard ? 1 : 0);
						goto IL_0303;
					case 16:
						reference3 = ref reference4;
						num3 = ((UnityEngine.Object)(info.anchorCollection) != (UnityEngine.Object)(null) ? 1 : 0);
						goto IL_037e;
					case 7:
						reference27 = ref reference12;
						num17 = ((UnityEngine.Object)(info.runtime) != (UnityEngine.Object)(null) ? 1 : 0);
						goto IL_0355;
					case 2:
						reference18 = ref reference17;
						num10 = ((UnityEngine.Object)(info.staticHangingsRoot) != (UnityEngine.Object)(null) ? 1 : 0);
						goto IL_03d0;
					case 17:
						reference23.characterId = num13;
						if (info != null)
						{
							reference14 = ref this;
							num = 21;
						}
						else
						{
							reference14 = ref this;
							num = 18;
						}
						break;
					case 12:
						reference10.actor = (GameObject)obj2;
						if (info == null)
						{
							reference20 = ref this;
							num = 0;
						}
						else
						{
							reference20 = ref this;
							num = 11;
						}
						break;
					case 22:
						reference24 = ref reference2;
						num14 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_028a;
					case 1:
						reference15.isSignBoard = (byte)num8 != 0;
						if (info == null)
						{
							reference9 = ref this;
							num = 24;
						}
						else
						{
							reference9 = ref this;
							num = 25;
						}
						break;
					case 4:
						reference25 = ref reference21;
						num15 = 0;
						goto IL_03a7;
					case 13:
						reference24 = ref reference2;
						num14 = info.slotId;
						goto IL_028a;
					case 10:
						reference3 = ref reference4;
						num3 = 0;
						goto IL_037e;
					case 11:
						reference19 = ref reference20;
						num11 = info.characterId;
						goto IL_02da;
					case 19:
						reference5.hasAnchorCollection = (byte)num4 != 0;
						if (info != null)
						{
							reference21 = ref this;
							num = 9;
						}
						else
						{
							reference21 = ref this;
							num = 4;
						}
						break;
					case 0:
						reference19 = ref reference20;
						num11 = 0;
						goto IL_02da;
					case 18:
						reference13 = ref reference14;
						num7 = 0;
						goto IL_0303;
					case 26:
						reference16.hasStaticHangingsInstance = (byte)num9 != 0;
						if (info != null)
						{
							reference17 = ref this;
							num = 2;
						}
						else
						{
							reference17 = ref this;
							num = 3;
						}
						break;
					case 23:
						reference11.registrationSource = (ActorRegistrationSource)num6;
						if (info != null)
						{
							reference12 = ref this;
							num = 7;
						}
						else
						{
							reference12 = ref this;
							num = 14;
						}
						break;
					case 5:
						reference6 = ref reference7;
						obj = info.actor;
						goto IL_02b1;
					case 25:
						reference8 = ref reference9;
						num5 = (int)info.registrationSource;
						goto IL_032c;
					case 27:
						reference6 = ref reference7;
						obj = null;
						goto IL_02b1;
					default:
						if (info == null)
						{
							reference2 = ref this;
							num = 22;
						}
						else
						{
							reference2 = ref this;
							num = 13;
						}
						break;
					case 6:
						{
							reference.hasStaticHangingsRoot = (byte)num2 != 0;
							return;
						}
						IL_037e:
						num4 = num3;
						reference5 = ref reference3;
						num = 19;
						break;
						IL_02b1:
						obj2 = obj;
						reference10 = ref reference6;
						num = 12;
						break;
						IL_0303:
						num8 = num7;
						reference15 = ref reference13;
						num = 1;
						break;
						IL_03d0:
						num2 = num10;
						reference = ref reference18;
						num = 6;
						break;
						IL_02da:
						num13 = num11;
						reference23 = ref reference19;
						num = 17;
						break;
						IL_032c:
						num6 = num5;
						reference11 = ref reference8;
						num = 23;
						break;
						IL_028a:
						num16 = num14;
						reference26 = ref reference24;
						num = 15;
						break;
						IL_03a7:
						num9 = num15;
						reference16 = ref reference25;
						num = 26;
						break;
						IL_0355:
						num12 = num17;
						reference22 = ref reference27;
						num = 8;
						break;
					}
				}
			}
		}

		public delegate void SlotOptionsResolver(object editorContext, List<SlotOption> results);

		public delegate bool ActorResolverBySlotId(object editorContext, int slotId, out GameObject actor, out int characterId, out bool isSignBoard);

		private const string ManagerObjectName = "StoryFlowCharacterManager";

		public const int InvalidCharacterId = 0;

		public const int InvalidSlotId = 0;

		public static SlotOptionsResolver externalSlotOptionsResolver;

		public static ActorResolverBySlotId externalActorResolverBySlotId;

		[UnityEngine.Header("角色列表")]
		[InspectorName("按站位组织的已登记角色列表")]
		[SerializeField]
		private List<RegisteredSlotInfo> _registeredSlotInfos = new List<RegisteredSlotInfo>();

		private StoryFlowCharacterActorRegistry _actorRegistry;

		private StoryFlowCharacterAnchorResolver _anchorResolver;

		public static StoryFlowCharacterManager EnsureInstance()
		{
			return StoryFlowSingletonManagerBase<StoryFlowCharacterManager>.EnsureManagerInstance((string)("StoryFlowCharacterManager"));
		}

		public StoryFlowCharacterRuntimeComponent RegisterActor(GameObject actor, int characterId = 0, int slotId = 0, bool? isSignBoard = null)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowCharacterRuntimeComponent.CanAttachToActor((GameObject)(actor), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						return null;
					}
					break;
				case 1:
				{
					((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
					StoryFlowCharacterRuntimeComponent result = ((StoryFlowCharacterActorRegistry)(_actorRegistry)).RegisterActor((GameObject)(actor), (characterId), (slotId), (isSignBoard));
					((StoryFlowCharacterActorRegistry)(_actorRegistry)).RefreshRegisteredDebugInfo();
					return result;
				}
				}
				num = 1;
			}
		}

		public StoryFlowCharacterRuntimeComponent RegisterCharacterDirectActor(GameObject actor, int characterId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowCharacterRuntimeComponent.CanAttachToActor((GameObject)(actor), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						return null;
					}
					break;
				case 0:
				{
					((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
					StoryFlowCharacterRuntimeComponent result = ((StoryFlowCharacterActorRegistry)(_actorRegistry)).RegisterDirectCharacter((GameObject)(actor), (characterId));
					((StoryFlowCharacterActorRegistry)(_actorRegistry)).RefreshRegisteredDebugInfo();
					return result;
				}
				}
				num = 0;
			}
		}

		public void RegisterCharacterIdentity(GameObject actor, int characterId)
		{
			((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
			((StoryFlowCharacterActorRegistry)(_actorRegistry)).RegisterCharacterIdentity((GameObject)(actor), (characterId));
		}

		public void GetAvailableSlotOptions(List<SlotOption> results)
		{
			((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
			((StoryFlowCharacterActorRegistry)(_actorRegistry)).GetAvailableSlotOptions((List<StoryFlowCharacterManager.SlotOption>)(results));
		}

		public static void GetAvailableSlotOptionsSafe(List<SlotOption> results)
		{
			StoryFlowCharacterManager.GetAvailableSlotOptionsSafe((null), (List<StoryFlowCharacterManager.SlotOption>)(results));
		}

		public unsafe static void GetAvailableSlotOptionsSafe(object editorContext, List<SlotOption> results)
		{
			if (results == null)
			{
				return;
			}
			int num = 1;
			StoryFlowCharacterManager storyFlowCharacterManager = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					StoryFlowCharacterActorRegistry.GetAvailableSlotOptionsWithoutManager((List<StoryFlowCharacterManager.SlotOption>)(results));
					goto IL_0069;
				default:
					num = (StoryFlowSingletonManagerBase<StoryFlowCharacterManager>.TryRecoverExisting(out *(StoryFlowCharacterManager*)((UIntPtr)(&storyFlowCharacterManager))) ? 3 : 2);
					break;
				case 3:
					((StoryFlowCharacterManager)(storyFlowCharacterManager)).GetAvailableSlotOptions((List<StoryFlowCharacterManager.SlotOption>)(results));
					goto IL_0069;
				case 0:
					{
						StoryFlowCharacterManager.AppendExternalSlotOptions((editorContext), (List<StoryFlowCharacterManager.SlotOption>)(results));
						return;
					}
					IL_0069:
					num = 0;
					break;
				}
			}
		}

		public unsafe bool TryResolveActorBySlotId(int slotId, out GameObject actor)
		{
			((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
			return ((StoryFlowCharacterActorRegistry)(_actorRegistry)).TryResolveActorBySlotId((slotId), out actor);
		}

		public bool TryGetRegisteredSlotDebugInfo(GameObject actor, out RegisteredSlotDebugInfo info)
		{
			int num = 4;
			RegisteredSlotInfo registeredSlotInfo = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					info = new RegisteredSlotDebugInfo(registeredSlotInfo);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num2 = 0;
					goto IL_00b6;
				default:
					info = default;
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0067;
				case 1:
					num = ((num2 < _registeredSlotInfos.Count) ? 0 : 2);
					break;
				case 3:
					if (_registeredSlotInfos == null)
					{
						goto IL_0067;
					}
					num = 5;
					break;
				case 9:
					if ((UnityEngine.Object)(registeredSlotInfo.actor) == (UnityEngine.Object)(actor))
					{
						num = 6;
						break;
					}
					goto IL_00f7;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00b6;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					registeredSlotInfo = _registeredSlotInfos[num2];
					if (registeredSlotInfo != null)
					{
						num = 9;
						break;
					}
					goto IL_00f7;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00f7:
					num = 8;
					break;
					IL_0067:
					num = 7;
					break;
					IL_00b6:
					num = 1;
					break;
				}
			}
		}

		public unsafe static bool TryGetRegisteredSlotDebugInfoSafe(GameObject actor, out RegisteredSlotDebugInfo info)
		{
			StoryFlowCharacterManager storyFlowCharacterManager = default;
						goto __obf_state_175_default;
			__obf_state_175_0:
				if (StoryFlowSingletonManagerBase<StoryFlowCharacterManager>.TryGetExisting(out *(StoryFlowCharacterManager*)((UIntPtr)(&storyFlowCharacterManager))))
				{
					goto __obf_state_175_1;
				}
				goto IL_0045;
			__obf_state_175_default:
				info = default;
				if ((UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_175_0;
				}
				goto IL_0045;
			__obf_state_175_1:
				return ((StoryFlowCharacterManager)(storyFlowCharacterManager)).TryGetRegisteredSlotDebugInfo((GameObject)(actor), out info);
			__obf_state_175_3:
				{
					return (byte)(0) != 0;
				}
			IL_0045:
				goto __obf_state_175_3;


		}

		public unsafe static bool TryResolveActorBySlotIdSafe(int slotId, out GameObject actor)
		{
			int num = 3;
			StoryFlowCharacterManager storyFlowCharacterManager = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!StoryFlowSingletonManagerBase<StoryFlowCharacterManager>.TryGetExisting(out *(StoryFlowCharacterManager*)((UIntPtr)(&storyFlowCharacterManager)))) ? 0 : 2);
					break;
				case 2:
					return ((StoryFlowCharacterManager)(storyFlowCharacterManager)).TryResolveActorBySlotId((slotId), out actor);
				case 1:
					return (byte)(0) != 0;
				default:
					actor = null;
					num = ((slotId != 0) ? 4 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public unsafe static bool TryResolveActorBySlotIdSafe(object editorContext, int slotId, out GameObject actor)
		{
			int num = 0;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return StoryFlowCharacterManager.TryResolveActorBySlotIdExternal((editorContext), (slotId), out actor, out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)));
				}
				num = (StoryFlowCharacterManager.TryResolveActorBySlotIdSafe((slotId), out actor) ? 1 : 2);
			}
		}

		public unsafe static int GetRegisteredCharacterId(GameObject actor)
		{
			int num = 1;
			RegisteredSlotDebugInfo registeredSlotDebugInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 0:
					return registeredSlotDebugInfo.characterId;
				}
				num = ((!StoryFlowCharacterManager.TryGetRegisteredSlotDebugInfoSafe((GameObject)(actor), out *(StoryFlowCharacterManager.RegisteredSlotDebugInfo*)((UIntPtr)(&registeredSlotDebugInfo)))) ? 2 : 0);
			}
		}

		public unsafe bool TryGetRuntime(GameObject actor, out StoryFlowCharacterRuntimeComponent runtime)
		{
			((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
			return ((StoryFlowCharacterActorRegistry)(_actorRegistry)).TryGetRuntime((GameObject)(actor), out runtime);
		}

		public Transform ResolveAnchorBySlotId(int slotId, string anchorName, Vector3 localOffset, object owner)
		{
			return ((StoryFlowCharacterManager)(this)).ResolveAnchorBySlotId((slotId), (string)(anchorName), (localOffset), (owner), (StoryFlowCameraAnchorResolveMode)(0));
		}

		public unsafe Transform ResolveAnchorBySlotId(int slotId, string anchorName, Vector3 localOffset, object owner, StoryFlowCameraAnchorResolveMode resolveMode)
		{
			GameObject gameObject = default;
			int num2 = default;
			bool value = default;
						goto __obf_state_176_default;
			__obf_state_176_5:
				((StoryFlowCharacterManager)(this)).RegisterActor((GameObject)(gameObject), (num2), (slotId), (value));
				goto IL_003d;
			__obf_state_176_1:
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_176_2;
				}
				return null;
			__obf_state_176_default:
				((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
				if (!((StoryFlowCharacterActorRegistry)(_actorRegistry)).TryResolveActorBySlotId((slotId), out *(GameObject*)((UIntPtr)(&gameObject))))
				{
					goto __obf_state_176_0;
				}
				goto IL_003d;
			__obf_state_176_3:
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_176_5;
				}
				goto IL_003d;
			__obf_state_176_0:
				if (StoryFlowCharacterManager.TryResolveActorBySlotIdExternal((owner), (slotId), out *(GameObject*)((UIntPtr)(&gameObject)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&value))))
				{
					goto __obf_state_176_3;
				}
				goto IL_003d;
			__obf_state_176_2:
				{
					return ((StoryFlowCharacterAnchorResolver)(_anchorResolver)).ResolveAnchor((GameObject)(gameObject), (string)(anchorName), (localOffset), (owner), (StoryFlowCameraAnchorResolveMode)((int)resolveMode));
				}
			IL_003d:
				goto __obf_state_176_1;


		}

		public Transform ResolveAnchor(GameObject actor, string anchorName, Vector3 localOffset, object owner)
		{
			((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
			return ((StoryFlowCharacterAnchorResolver)(_anchorResolver)).ResolveAnchor((GameObject)(actor), (string)(anchorName), (localOffset), (owner));
		}

		public static void GetAvailableAnchorNames(GameObject actor, List<string> results)
		{
			StoryFlowCharacterAnchorResolver.GetAvailableAnchorNames((GameObject)(actor), (List<string>)(results));
		}

		public unsafe static void ApplyStaticHangingsPlacementSafe(GameObject actor, StoryFlowTransformState placementState)
		{
			StoryFlowCharacterManager storyFlowCharacterManager = default;
						goto __obf_state_177_default;
			__obf_state_177_1:
				if (!StoryFlowSingletonManagerBase<StoryFlowCharacterManager>.TryGetExisting(out *(StoryFlowCharacterManager*)((UIntPtr)(&storyFlowCharacterManager))))
				{
					return;
				}
				goto __obf_state_177_3;
			__obf_state_177_2:
				if (placementState.isValid)
				{
					goto __obf_state_177_1;
				}
				return;
			__obf_state_177_default:
				if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_177_2;
			__obf_state_177_3:
				((StoryFlowCharacterManager)(storyFlowCharacterManager)).ApplyStaticHangingsPlacement((GameObject)(actor), (placementState));
				return;


		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void RegisterCharacterSceneQueries()
		{
			StoryFlowSingletonManagerBase<StoryFlowCharacterManager>.TryRecoverExisting(out var _);
			StoryFlowCharacterSceneQueries.resolveActorBySlotId = TryResolveActorBySlotIdSafe;
			StoryFlowCharacterSceneQueries.applyStaticHangingsPlacement = ApplyStaticHangingsPlacementSafe;
		}

		public void ReleaseOwner(object owner)
		{
			((StoryFlowCharacterManager)(this)).ReleaseOwnedObjects((owner));
		}

		protected override void OnSingletonActivated()
		{
			((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
		}

		protected override void OnSingletonDestroyed()
		{
			((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
			((StoryFlowCharacterActorRegistry)(_actorRegistry)).Clear();
			((StoryFlowCharacterAnchorResolver)(_anchorResolver)).Clear();
		}

		private void ReleaseOwnedObjects(object owner)
		{
			((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
			((StoryFlowCharacterAnchorResolver)(_anchorResolver)).ReleaseOwner((owner));
		}

		private void ApplyStaticHangingsPlacement(GameObject actor, StoryFlowTransformState placementState)
		{
			((StoryFlowCharacterManager)(this)).EnsureCharacterServices();
			((StoryFlowCharacterAnchorResolver)(_anchorResolver)).ApplyStaticHangingsPlacement((GameObject)(actor), (placementState));
		}

		private static void AppendExternalSlotOptions(object editorContext, List<SlotOption> results)
		{
			switch (0)
			{
			}
			SlotOptionsResolver slotOptionsResolver = externalSlotOptionsResolver;
			if (slotOptionsResolver == null || results == null)
			{
				return;
			}
			try
			{
				switch (0)
				{
				}
				slotOptionsResolver(editorContext, results);
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow slot options resolver failed: "), (string)(ex2.Message))), (UnityEngine.Object)(null));
			}
		}

		private static bool TryResolveActorBySlotIdExternal(object editorContext, int slotId, out GameObject actor, out int characterId, out bool isSignBoard)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				}
				actor = null;
				characterId = 0;
				isSignBoard = (byte)(0) != 0;
				ActorResolverBySlotId actorResolverBySlotId = externalActorResolverBySlotId;
				if (actorResolverBySlotId == null)
				{
					num = 1;
					continue;
				}
				try
				{
					return 0 switch
					{
						_ => actorResolverBySlotId(editorContext, slotId, out actor, out characterId, out isSignBoard), 
					};
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow actor resolver by slotId failed. SlotId="), (slotId), (string)(", Error="), (string)(ex2.Message))), (UnityEngine.Object)(null));
						actor = null;
						characterId = 0;
						isSignBoard = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					}
				}
			}
		}

		private void EnsureCharacterServices()
		{
						goto __obf_state_178_default;
			__obf_state_178_2:
				if (_actorRegistry == null)
				{
					goto __obf_state_178_1;
				}
				goto IL_00ba;
			__obf_state_178_0:
				if (_anchorResolver == null)
				{
					goto __obf_state_178_4;
				}
				return;
			__obf_state_178_default:
				if (_registeredSlotInfos == null)
				{
					goto __obf_state_178_3;
				}
				goto IL_00af;
			__obf_state_178_4:
				_anchorResolver = new StoryFlowCharacterAnchorResolver(_actorRegistry, ((UnityEngine.Component)(this)).transform);
				return;
			__obf_state_178_3:
				_registeredSlotInfos = new List<RegisteredSlotInfo>();
				goto IL_00af;
			__obf_state_178_1:
				{
					_actorRegistry = new StoryFlowCharacterActorRegistry(_registeredSlotInfos, OnActorEntryRemoved);
					goto IL_00ba;
				}
			IL_00af:
				goto __obf_state_178_2;
			IL_00ba:
				goto __obf_state_178_0;


		}

		private void OnActorEntryRemoved(RegisteredSlotInfo slotInfo)
		{
			int num = 0;
			StoryFlowCharacterAnchorResolver storyFlowCharacterAnchorResolver = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((StoryFlowCharacterAnchorResolver)(storyFlowCharacterAnchorResolver)).ReleaseActorAnchorResources((StoryFlowCharacterManager.RegisteredSlotInfo)(slotInfo));
					return;
				}
				StoryFlowCharacterAnchorResolver anchorResolver = _anchorResolver;
				if (anchorResolver == null)
				{
					storyFlowCharacterAnchorResolver = anchorResolver;
					num = 2;
				}
				else
				{
					storyFlowCharacterAnchorResolver = anchorResolver;
					num = 1;
				}
			}
		}
	}
}
