namespace StoryFlowSequencer
{
	internal sealed class StoryFlowCharacterAnchorResolver
	{
		private readonly struct AnchorOffsetKey : IEquatable<AnchorOffsetKey>
		{
			private readonly int _anchorInstanceId;

			private readonly string _anchorName;

			private readonly int _quantizedOffsetX;

			private readonly int _quantizedOffsetY;

			private readonly int _quantizedOffsetZ;

			public AnchorOffsetKey(Transform anchor, string anchorName, Vector3 localOffset)
			{
				int num = 1;
				ref AnchorOffsetKey reference3 = default;
				ref AnchorOffsetKey reference = default;
				int anchorInstanceId = default;
				while (true)
				{
					ref AnchorOffsetKey reference2;
					int num2;
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(anchor) != (UnityEngine.Object)(null))
						{
							reference3 = ref this;
							num = 0;
						}
						else
						{
							reference3 = ref this;
							num = 2;
						}
						break;
					case 0:
						reference2 = ref reference3;
						num2 = 0;
						goto IL_0065;
					case 2:
						reference2 = ref reference3;
						num2 = ((UnityEngine.Object)(anchor)).GetInstanceID();
						goto IL_0065;
					case 3:
						{
							reference._anchorInstanceId = anchorInstanceId;
							_anchorName = anchorName;
							_quantizedOffsetX = StoryFlowQuantizeUtility.ToThousandths((localOffset.x));
							_quantizedOffsetY = StoryFlowQuantizeUtility.ToThousandths((localOffset.y));
							_quantizedOffsetZ = StoryFlowQuantizeUtility.ToThousandths((localOffset.z));
							return;
						}
						IL_0065:
						anchorInstanceId = num2;
						reference = ref reference2;
						num = 3;
						break;
					}
				}
			}

			public bool Equals(AnchorOffsetKey other)
			{
								goto __obf_state_170_default;
				__obf_state_170_2:
					if (_quantizedOffsetX == other._quantizedOffsetX)
					{
						goto __obf_state_170_1;
					}
					goto IL_004d;
				__obf_state_170_3:
					return _quantizedOffsetZ == other._quantizedOffsetZ;
				__obf_state_170_0:
					if (string.Equals(_anchorName, other._anchorName))
					{
						goto __obf_state_170_2;
					}
					goto IL_004d;
				__obf_state_170_default:
					if (_anchorInstanceId == other._anchorInstanceId)
					{
						goto __obf_state_170_0;
					}
					goto IL_004d;
				__obf_state_170_1:
					if (_quantizedOffsetY == other._quantizedOffsetY)
					{
						goto __obf_state_170_3;
					}
					goto IL_004d;
				__obf_state_170_4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_004d:
					goto __obf_state_170_4;


			}

			public unsafe override bool Equals(object obj)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						AnchorOffsetKey anchorOffsetKey = (AnchorOffsetKey)obj;
						return ((StoryFlowCharacterAnchorResolver.AnchorOffsetKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((anchorOffsetKey));
					}
					default:
						num = ((obj is AnchorOffsetKey) ? 2 : 0);
						break;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			}

			public override int GetHashCode()
			{
				return HashCode.Combine(_anchorInstanceId, _anchorName, _quantizedOffsetX, _quantizedOffsetY, _quantizedOffsetZ);
			}
		}

		private const string AnchorOffsetPrefix = "StoryFlow Anchor Offset - ";

		private const string StaticHangingsObjectName = "StaticHangings";

		private static readonly object UnownedAnchorOffsetOwner = new object();

		private readonly StoryFlowCharacterActorRegistry _actorRegistry;

		private readonly Transform _staticHangingsRootParent;

		private readonly Dictionary<object, Dictionary<AnchorOffsetKey, GameObject>> _anchorOffsetsByOwner = new Dictionary<object, Dictionary<AnchorOffsetKey, GameObject>>();

		private readonly List<AnchorOffsetKey> _scratchStaleOffsetKeys = new List<AnchorOffsetKey>();

		private readonly List<GameObject> _staticHangingsInstances = new List<GameObject>();

		private readonly Dictionary<GameObject, Dictionary<string, Transform>> _realtimeBoneCache = new Dictionary<GameObject, Dictionary<string, Transform>>();

		public StoryFlowCharacterAnchorResolver(StoryFlowCharacterActorRegistry actorRegistry, Transform staticHangingsRootParent)
		{
			_actorRegistry = actorRegistry;
			_staticHangingsRootParent = staticHangingsRootParent;
		}

		public Transform ResolveAnchor(GameObject actor, string anchorName, Vector3 localOffset, object owner)
		{
			return ((StoryFlowCharacterAnchorResolver)(this)).ResolveAnchor((GameObject)(actor), (string)(anchorName), (localOffset), (owner), (StoryFlowCameraAnchorResolveMode)(0));
		}

		public unsafe Transform ResolveAnchor(GameObject actor, string anchorName, Vector3 localOffset, object owner, StoryFlowCameraAnchorResolveMode resolveMode)
		{
			int num = 11;
			string text = default;
			Transform transform = default;
			object obj3 = default;
			StoryFlowCharacterActorRegistry storyFlowCharacterActorRegistry = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_007f;
				case 0:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow anchor was not found on actor. Actor="), (string)(((UnityEngine.Object)(actor)).name), (string)(", Anchor="), (string)(anchorName), (string)(", Resolved="), (string)(text), (string)(", Mode="), (string)(resolveMode.ToString()))), (UnityEngine.Object)(actor));
					return null;
				case 19:
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_036f;
				case 22:
					num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 5 : 0);
					break;
				case 14:
					obj2 = ((StoryFlowCharacterAnchorResolver)(this)).ResolveRealtimeBoneAnchor((GameObject)(actor), (string)(text));
					if (obj2 == null)
					{
						obj3 = obj2;
						num = 15;
						break;
					}
					goto IL_03b3;
				case 6:
					return ((StoryFlowCharacterAnchorResolver)(this)).GetOrCreateAnchorOffset((Transform)(transform), (string)(anchorName), (localOffset), (owner));
				case 2:
					transform = ((StoryFlowCharacterAnchorResolver)(this)).ResolveExternalStaticHangingAnchor((GameObject)(actor), (string)(text));
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_01f9;
				case 9:
					if (text != anchorName)
					{
						num = 13;
						break;
					}
					goto IL_01f9;
				case 4:
					((StoryFlowCharacterActorRegistry)(storyFlowCharacterActorRegistry)).RegisterActor((GameObject)(actor), (0), (ExprUtility.Multiply((-1691519837), (0))), (null));
					goto case 20;
				case 20:
					num = 21;
					break;
				case 12:
				{
					StoryFlowCharacterActorRegistry actorRegistry = _actorRegistry;
					if (actorRegistry == null)
					{
						storyFlowCharacterActorRegistry = actorRegistry;
						num = 20;
					}
					else
					{
						storyFlowCharacterActorRegistry = actorRegistry;
						num = 4;
					}
					break;
				}
				case 8:
					if (!string.IsNullOrEmpty(anchorName))
					{
						num = 12;
						break;
					}
					goto IL_007f;
				case 13:
					transform = ((StoryFlowCharacterAnchorResolver)(this)).ResolveExternalStaticHangingAnchor((GameObject)(actor), (string)(anchorName));
					goto IL_01f9;
				case 16:
					transform = ((StoryFlowCharacterAnchorResolver)(this)).ResolveDeclaredAnchor((GameObject)(actor), (string)(anchorName));
					goto IL_01cf;
				case 10:
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_01cf;
				case 17:
					if (text != anchorName)
					{
						num = 16;
						break;
					}
					goto IL_01cf;
				case 1:
					transform = ((StoryFlowCharacterAnchorResolver)(this)).ResolveDeclaredAnchor((GameObject)(actor), (string)(text));
					goto IL_036f;
				case 7:
					transform = (Transform)obj3;
					goto IL_01cf;
				case 21:
				{
					((StoryFlowCharacterAnchorResolver)(this)).EnsureStaticHangingsInstance((GameObject)(actor));
					string text2 = StoryFlowSequencerConfigManager.GetAnchorBoneNameMapping((string)(anchorName));
					obj = (string.IsNullOrEmpty(text2) ? anchorName : text2);
					num = 18;
					break;
				}
				case 15:
					if (!(text != anchorName))
					{
						obj2 = null;
						goto IL_03b3;
					}
					num = 3;
					break;
				case 3:
					obj2 = ((StoryFlowCharacterAnchorResolver)(this)).ResolveRealtimeBoneAnchor((GameObject)(actor), (string)(anchorName));
					goto IL_03b3;
				case 18:
					text = (string)obj;
					num = ((resolveMode != (StoryFlowCameraAnchorResolveMode)(1)) ? 2 : 14);
					break;
				case 5:
					{
						if (!(((Vector3*)((nint)(&localOffset)))->sqrMagnitude <= 240918158))
						{
							num = 6;
							break;
						}
						return transform;
					}
					IL_007f:
					return null;
					IL_01f9:
					num = 19;
					break;
					IL_036f:
					num = 10;
					break;
					IL_03b3:
					obj3 = obj2;
					num = 7;
					break;
					IL_01cf:
					num = 22;
					break;
				}
			}
		}

		private Transform ResolveRealtimeBoneAnchor(GameObject actor, string boneName)
		{
			Dictionary<string, Transform> value = default;
			Transform value2 = default;
						goto __obf_state_171_default;
			__obf_state_171_default:
				if (!_realtimeBoneCache.TryGetValue(actor, out value))
				{
					goto __obf_state_171_0;
				}
				goto IL_005e;
			__obf_state_171_1:
				if ((UnityEngine.Object)(value2) != (UnityEngine.Object)(null))
				{
					return value2;
				}
				goto IL_0073;
			__obf_state_171_2:
				if (value.TryGetValue(boneName, out value2))
				{
					goto __obf_state_171_1;
				}
				goto IL_0073;
			__obf_state_171_0:
				value = new Dictionary<string, Transform>();
				_realtimeBoneCache[actor] = value;
				goto IL_005e;
			__obf_state_171_4:
				{
					return value[boneName] = StoryFlowCharacterAnchorResolver.FindRealtimeBoneRecursive((Transform)(((GameObject)(actor)).transform), (string)(boneName));
				}
			IL_005e:
				goto __obf_state_171_2;
			IL_0073:
				goto __obf_state_171_4;


		}

		private static Transform FindRealtimeBoneRecursive(Transform current, string boneName)
		{
			int num2 = default;
			Transform transform2 = default;
						goto __obf_state_172_default;
			__obf_state_172_3:
				if (num2 < ((Transform)(current)).childCount)
				{
					goto __obf_state_172_5;
				}
				return null;
			__obf_state_172_1:
				num2 = 0;
				goto IL_00b1;
			__obf_state_172_5:
				transform2 = ((Transform)(current)).GetChild((num2));
				if (!(((UnityEngine.Object)(transform2)).name == "StaticHangings"))
				{
					goto __obf_state_172_0;
				}
				goto IL_0064;
			__obf_state_172_0:
				{
					Transform transform = StoryFlowCharacterAnchorResolver.FindRealtimeBoneRecursive((Transform)(transform2), (string)(boneName));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						return transform;
					}
					goto IL_0064;
				}
			__obf_state_172_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00b1;
			__obf_state_172_default:
				{
					if (((UnityEngine.Object)(current)).name == boneName)
					{
						return current;
					}
					goto __obf_state_172_1;
				}
			IL_0064:
				goto __obf_state_172_2;
			IL_00b1:
				goto __obf_state_172_3;


		}

		public static void GetAvailableAnchorNames(GameObject actor, List<string> results)
		{
			if (results == null)
			{
				return;
			}
			int num = 1;
			StoryFlowCharacterAnchorCollection storyFlowCharacterAnchorCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					storyFlowCharacterAnchorCollection = ((GameObject)(actor)).GetComponentInChildren<StoryFlowCharacterAnchorCollection>((((byte)(1))) != 0);
					if ((UnityEngine.Object)(storyFlowCharacterAnchorCollection) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_00dc;
				case 2:
					((StoryFlowCharacterAnchorCollection)(storyFlowCharacterAnchorCollection)).GetAnchorNames((List<string>)(results));
					if (results.Count > 0)
					{
						return;
					}
					goto IL_00dc;
				case 4:
					{
						StoryFlowCharacterAnchorResolver.GetStaticHangingAnchorNames((GameObject)(actor), (List<string>)(results));
						return;
					}
					IL_00dc:
					num = 4;
					continue;
				}
				results.Clear();
				StoryFlowCharacterAnchorResolver.CollectConfiguredAnchorNames((List<string>)(results));
				if (results.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				num = 0;
			}
		}

		public void ReleaseOwner(object owner)
		{
			if (owner == null)
			{
				return;
			}
			int num = 0;
			Dictionary<AnchorOffsetKey, GameObject> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_anchorOffsetsByOwner.TryGetValue(owner, out value))
					{
						return;
					}
					break;
				case 1:
					StoryFlowCharacterAnchorResolver.DestroyAnchorOffsets((Dictionary<StoryFlowCharacterAnchorResolver.AnchorOffsetKey, GameObject>)(value));
					_anchorOffsetsByOwner.Remove(owner);
					return;
				}
				num = 1;
			}
		}

		public void Clear()
		{
			switch (0)
			{
			}
			Dictionary<object, Dictionary<AnchorOffsetKey, GameObject>>.Enumerator enumerator = _anchorOffsetsByOwner.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0046:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_002e;
						}
						StoryFlowCharacterAnchorResolver.DestroyAnchorOffsets((Dictionary<StoryFlowCharacterAnchorResolver.AnchorOffsetKey, GameObject>)(enumerator.Current.Value));
						goto IL_0046;
						continue;
						end_IL_002e:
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
			_anchorOffsetsByOwner.Clear();
			_scratchStaleOffsetKeys.Clear();
			_realtimeBoneCache.Clear();
			((StoryFlowCharacterAnchorResolver)(this)).DestroyStaticHangingsInstances();
		}

		private unsafe Transform ResolveDeclaredAnchor(GameObject actor, string anchorName)
		{
			int num = 1;
			StoryFlowCharacterActorRegistry storyFlowCharacterActorRegistry = default;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
			StoryFlowCharacterAnchorCollection storyFlowCharacterAnchorCollection = default;
			Transform result = default;
			StoryFlowCharacterAnchorCollection storyFlowCharacterAnchorCollection2 = default;
			while (true)
			{
				StoryFlowCharacterAnchorCollection storyFlowCharacterAnchorCollection3;
				switch (num)
				{
				case 3:
					((StoryFlowCharacterActorRegistry)(storyFlowCharacterActorRegistry)).TryGetSlotInfo((GameObject)(actor), out *(StoryFlowCharacterManager.RegisteredSlotInfo*)((UIntPtr)(&registeredSlotInfo)));
					goto case 4;
				default:
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_00d2;
				case 4:
					if (registeredSlotInfo != null)
					{
						storyFlowCharacterAnchorCollection3 = registeredSlotInfo.anchorCollection;
						goto IL_0117;
					}
					num = 7;
					continue;
				case 5:
				{
					registeredSlotInfo = null;
					StoryFlowCharacterActorRegistry actorRegistry = _actorRegistry;
					if (actorRegistry == null)
					{
						storyFlowCharacterActorRegistry = actorRegistry;
						num = 4;
					}
					else
					{
						storyFlowCharacterActorRegistry = actorRegistry;
						num = 3;
					}
					continue;
				}
				case 0:
					if (!string.IsNullOrEmpty(anchorName))
					{
						num = 5;
						continue;
					}
					goto IL_00d2;
				case 7:
					storyFlowCharacterAnchorCollection3 = ((GameObject)(actor)).GetComponentInChildren<StoryFlowCharacterAnchorCollection>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0117;
				case 6:
					if (((StoryFlowCharacterAnchorCollection)(storyFlowCharacterAnchorCollection)).TryGetAnchor((string)(anchorName), out *(Transform*)((UIntPtr)(&result))))
					{
						return result;
					}
					break;
				case 2:
					{
						storyFlowCharacterAnchorCollection = storyFlowCharacterAnchorCollection2;
						if ((UnityEngine.Object)(storyFlowCharacterAnchorCollection) != (UnityEngine.Object)(null))
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_0117:
					storyFlowCharacterAnchorCollection2 = storyFlowCharacterAnchorCollection3;
					num = 2;
					continue;
					IL_00d2:
					return null;
				}
				break;
			}
			return null;
		}

		private static void CollectConfiguredAnchorNames(List<string> results)
		{
			int num = 0;
			IEnumerable<string> enumerable = default;
			string current = default;
			while (true)
			{
				switch (num)
				{
				default:
					enumerable = StoryFlowSequencerConfigManager.GetAnchorNames();
					if (enumerable == null || results == null)
					{
						return;
					}
					break;
				case 1:
				{
					using IEnumerator<string> enumerator = enumerable.GetEnumerator();
					while (true)
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (!string.IsNullOrEmpty(current))
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (!results.Contains(current))
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 1:
								results.Add(current);
								break;
							}
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private static void GetStaticHangingAnchorNames(GameObject actor, List<string> results)
		{
			int num = 1;
			Transform transform = default;
			int num2 = default;
			Transform transform2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!string.IsNullOrEmpty(((UnityEngine.Object)(transform)).name))
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (num2 < ((Transform)(transform2)).childCount)
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					num2 = 0;
					goto IL_005b;
				case 5:
					num2 += 1;
					goto IL_005b;
				default:
					transform2 = StoryFlowCharacterAnchorResolver.FindStaticHangingsRoot((GameObject)(actor));
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null) || results == null)
					{
						return;
					}
					num = 6;
					continue;
				case 3:
					results.Add(((UnityEngine.Object)(transform)).name);
					break;
				case 0:
					if (!results.Contains(((UnityEngine.Object)(transform)).name))
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					{
						transform = ((Transform)(transform2)).GetChild((num2));
						if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_005b:
					num = 4;
					continue;
				}
				num = 5;
			}
		}

		public unsafe Transform EnsureStaticHangingsInstance(GameObject actor)
		{
			int num = 3;
			StoryFlowCharacterManager.RegisteredSlotInfo registeredSlotInfo = default;
			GameObject gameObject = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!(UnityEngine.Object)(registeredSlotInfo.staticHangingsRoot) != (UnityEngine.Object)(null)) ? 9 : 5);
					break;
				case 4:
					if (((StoryFlowCharacterActorRegistry)(_actorRegistry)).TryGetSlotInfo((GameObject)(actor), out *(StoryFlowCharacterManager.RegisteredSlotInfo*)((UIntPtr)(&registeredSlotInfo))) && registeredSlotInfo != null)
					{
						num = 1;
						break;
					}
					goto IL_01da;
				case 6:
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (((Transform)(transform)).localScale);
					registeredSlotInfo.staticHangingsInstance = gameObject;
					registeredSlotInfo.staticHangingsRoot = ((GameObject)(gameObject)).transform;
					if (!_staticHangingsInstances.Contains(gameObject))
					{
						num = 7;
						break;
					}
					goto IL_008b;
				case 8:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(transform)).gameObject));
					((UnityEngine.Object)(gameObject)).name = (string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow StaticHangings - "), (string)(((UnityEngine.Object)(actor)).name)));
					if ((UnityEngine.Object)(_staticHangingsRootParent) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0197;
				case 9:
					transform = StoryFlowCharacterAnchorResolver.FindStaticHangingsRoot((GameObject)(actor));
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 8;
					break;
				case 2:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_staticHangingsRootParent), (((byte)(0))) != 0);
					goto IL_0197;
				default:
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_01da;
				case 7:
					_staticHangingsInstances.Add(gameObject);
					goto IL_008b;
				case 5:
					return registeredSlotInfo.staticHangingsRoot;
				case 0:
					{
						((StoryFlowCharacterActorRegistry)(_actorRegistry)).RefreshRegisteredDebugInfo();
						return registeredSlotInfo.staticHangingsRoot;
					}
					IL_008b:
					num = 0;
					break;
					IL_01da:
					return null;
					IL_0197:
					num = 6;
					break;
				}
			}
		}

		public unsafe void ApplyStaticHangingsPlacement(GameObject actor, StoryFlowTransformState placementState)
		{
			int num = 3;
			Transform transform3 = default;
			Quaternion quaternion2 = default;
			Quaternion quaternion7 = default;
			Transform transform2 = default;
			Quaternion quaternion3 = default;
			Quaternion quaternion6 = default;
			Vector3 vector3 = default;
			Vector3 vector2 = default;
			while (true)
			{
				Quaternion quaternion4;
				Quaternion quaternion5;
				Vector3 vector;
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(transform3) != (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					return;
				case 8:
					quaternion2 = quaternion7;
					if (placementState.hasPosition)
					{
						num = 6;
						continue;
					}
					goto IL_01f9;
				case 7:
					transform2 = ((StoryFlowCharacterAnchorResolver)(this)).EnsureStaticHangingsInstance((GameObject)(actor));
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 14;
					continue;
				case 4:
					quaternion4 = Quaternion.identity;
					goto IL_027b;
				default:
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 13;
						continue;
					}
					return;
				case 15:
					if (placementState.hasRotation)
					{
						num = 11;
						continue;
					}
					goto IL_011a;
				case 0:
					quaternion3 = quaternion6;
					if (placementState.hasRotation)
					{
						quaternion5 = placementState.rotation;
						break;
					}
					num = 1;
					continue;
				case 10:
					((Transform)(transform2)).localScale = (((Transform)(transform3)).localScale);
					return;
				case 14:
					transform3 = StoryFlowCharacterAnchorResolver.FindStaticHangingsRoot((GameObject)(actor));
					num = ((!(UnityEngine.Object)(transform3) != (UnityEngine.Object)(null)) ? 2 : 12);
					continue;
				case 6:
					((Transform)(transform2)).position = ((placementState.position) + ((quaternion2) * (vector3)));
					goto IL_01f9;
				case 16:
					vector3 = vector2;
					num = ((!(UnityEngine.Object)(transform3) != (UnityEngine.Object)(null)) ? 4 : 9);
					continue;
				case 12:
					vector = ((Transform)(transform3)).localPosition;
					goto IL_026d;
				case 13:
					if (!placementState.isValid)
					{
						return;
					}
					num = 7;
					continue;
				case 1:
					quaternion5 = Quaternion.identity;
					break;
				case 9:
					quaternion4 = ((Transform)(transform3)).localRotation;
					goto IL_027b;
				case 2:
					vector = Vector3.zero;
					goto IL_026d;
				case 11:
					{
						Transform transform = transform2;
						Quaternion quaternion = (quaternion2) * (quaternion3);
						((Transform)(transform)).rotation = (((Quaternion*)((nint)(&quaternion)))->normalized);
						goto IL_011a;
					}
					IL_011a:
					num = 5;
					continue;
					IL_026d:
					vector2 = vector;
					num = 16;
					continue;
					IL_027b:
					quaternion6 = quaternion4;
					num = 0;
					continue;
					IL_01f9:
					num = 15;
					continue;
				}
				quaternion7 = quaternion5;
				num = 8;
			}
		}

		public void ReleaseActorAnchorResources(StoryFlowCharacterManager.RegisteredSlotInfo slotInfo)
		{
			int num = 1;
			StoryFlowCharacterAnchorResolver storyFlowCharacterAnchorResolver3 = default;
			StoryFlowCharacterAnchorResolver storyFlowCharacterAnchorResolver = default;
			object obj = default;
			while (true)
			{
				StoryFlowCharacterAnchorResolver storyFlowCharacterAnchorResolver2;
				object obj2;
				switch (num)
				{
				case 0:
					storyFlowCharacterAnchorResolver2 = storyFlowCharacterAnchorResolver3;
					obj2 = null;
					goto IL_0057;
				case 2:
					storyFlowCharacterAnchorResolver2 = storyFlowCharacterAnchorResolver3;
					obj2 = slotInfo.actor;
					goto IL_0057;
				case 3:
					{
						((StoryFlowCharacterAnchorResolver)(storyFlowCharacterAnchorResolver)).ReleaseRealtimeBoneCache((GameObject)(obj));
						((StoryFlowCharacterAnchorResolver)(this)).RemoveDestroyedAnchorOffsets();
						return;
					}
					IL_0057:
					obj = obj2;
					storyFlowCharacterAnchorResolver = storyFlowCharacterAnchorResolver2;
					num = 3;
					continue;
				}
				((StoryFlowCharacterAnchorResolver)(this)).DestroyStaticHangingsInstance((StoryFlowCharacterManager.RegisteredSlotInfo)(slotInfo));
				if (slotInfo == null)
				{
					storyFlowCharacterAnchorResolver3 = this;
					num = 0;
				}
				else
				{
					storyFlowCharacterAnchorResolver3 = this;
					num = 2;
				}
			}
		}

		public void DestroyStaticHangingsInstance(StoryFlowCharacterManager.RegisteredSlotInfo slotInfo)
		{
			if (slotInfo == null)
			{
				return;
			}
			GameObject staticHangingsInstance = default;
						goto __obf_state_173_default;
			__obf_state_173_2:
				_staticHangingsInstances.Remove(staticHangingsInstance);
				StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(staticHangingsInstance));
				goto IL_002c;
			__obf_state_173_default:
				staticHangingsInstance = slotInfo.staticHangingsInstance;
				if ((UnityEngine.Object)(staticHangingsInstance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_173_2;
				}
				goto IL_002c;
			__obf_state_173_0:
				{
					slotInfo.staticHangingsInstance = null;
					slotInfo.staticHangingsRoot = null;
					return;
				}
			IL_002c:
				goto __obf_state_173_0;


		}

		public void ReleaseRealtimeBoneCache(GameObject actor)
		{
			_realtimeBoneCache.Remove(actor);
		}

		public void RemoveDestroyedAnchorOffsets()
		{
			switch (0)
			{
			default:
			{
				Dictionary<object, Dictionary<AnchorOffsetKey, GameObject>>.Enumerator enumerator = _anchorOffsetsByOwner.GetEnumerator();
				try
				{
					Dictionary<AnchorOffsetKey, GameObject> value = default;
					KeyValuePair<AnchorOffsetKey, GameObject> current = default;
					int num2 = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									return;
								}
								switch (0)
								{
								}
								value = enumerator.Current.Value;
								_scratchStaleOffsetKeys.Clear();
								Dictionary<AnchorOffsetKey, GameObject>.Enumerator enumerator2 = value.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0098:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0078;
												}
												num = 0;
												continue;
											default:
												current = enumerator2.Current;
												if ((UnityEngine.Object)(current.Value) == (UnityEngine.Object)(null))
												{
													num = 2;
													continue;
												}
												break;
											case 2:
												_scratchStaleOffsetKeys.Add(current.Key);
												break;
											}
											goto IL_0098;
											continue;
											end_IL_0078:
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
								num = 0;
								continue;
							}
							case 3:
								goto IL_014c;
							case 1:
								value.Remove(_scratchStaleOffsetKeys[num2]);
								num2 += 1;
								break;
							default:
								num2 = 0;
								break;
							}
							num = 3;
							continue;
							IL_014c:
							if (num2 >= _scratchStaleOffsetKeys.Count)
							{
								break;
							}
							num = 1;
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

		private Transform ResolveExternalStaticHangingAnchor(GameObject actor, string anchorName)
		{
			return StoryFlowTransformUtility.FindDirectChild((Transform)(((StoryFlowCharacterAnchorResolver)(this)).EnsureStaticHangingsInstance((GameObject)(actor))), (string)(anchorName));
		}

		private static Transform FindStaticHangingsRoot(GameObject actor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return ((Transform)(((GameObject)(actor)).transform)).Find((string)("StaticHangings"));
				}
				num = 1;
			}
		}

		private unsafe Transform GetOrCreateAnchorOffset(Transform anchor, string anchorName, Vector3 localOffset, object owner)
		{
			GameObject value = default;
			Dictionary<AnchorOffsetKey, GameObject> dictionary = default;
			AnchorOffsetKey key = default;
						goto __obf_state_174_default;
			__obf_state_174_3:
				if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
				{
					goto __obf_state_174_1;
				}
				goto IL_0039;
			__obf_state_174_1:
				return ((GameObject)(value)).transform;
			__obf_state_174_default:
				dictionary = ((StoryFlowCharacterAnchorResolver)(this)).GetOrCreateOwnerOffsets((owner));
				key = new AnchorOffsetKey(anchor, anchorName, localOffset);
				if (dictionary.TryGetValue(key, out value))
				{
					goto __obf_state_174_3;
				}
				goto IL_0039;
			__obf_state_174_0:
				{
					GameObject gameObject = new GameObject(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow Anchor Offset - "), (string)(StoryFlowCharacterAnchorResolver.SanitizeName((string)(anchorName))), (string)(" - "), (string)(((Vector3*)((nint)(&localOffset)))->ToString((string)("F3")))));
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(anchor), (((byte)(0))) != 0);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (localOffset);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
					dictionary[key] = gameObject;
					return ((GameObject)(gameObject)).transform;
				}
			IL_0039:
				goto __obf_state_174_0;


		}

		private Dictionary<AnchorOffsetKey, GameObject> GetOrCreateOwnerOffsets(object owner)
		{
			int num = 1;
			object obj = default;
			Dictionary<AnchorOffsetKey, GameObject> value;
			object key = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					obj2 = owner;
					if (obj2 == null)
					{
						obj = obj2;
						num = 3;
						continue;
					}
					goto IL_0074;
				case 3:
					obj2 = UnownedAnchorOffsetOwner;
					goto IL_0074;
				case 2:
					value = new Dictionary<AnchorOffsetKey, GameObject>();
					_anchorOffsetsByOwner[key] = value;
					break;
				case 0:
					{
						key = obj;
						if (!_anchorOffsetsByOwner.TryGetValue(key, out value) || value == null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0074:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			return value;
		}

		private static void DestroyAnchorOffsets(Dictionary<AnchorOffsetKey, GameObject> offsets)
		{
			if (offsets == null)
			{
				return;
			}
			switch (0)
			{
			}
			Dictionary<AnchorOffsetKey, GameObject>.Enumerator enumerator = offsets.GetEnumerator();
			try
			{
				KeyValuePair<AnchorOffsetKey, GameObject> current = default;
				while (true)
				{
					IL_0080:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(current.Value));
							break;
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current.Value) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_0031;
						}
						goto IL_0080;
						continue;
						end_IL_0031:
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
			offsets.Clear();
		}

		private void DestroyStaticHangingsInstances()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(_staticHangingsInstances[num2]));
					goto IL_00b0;
				default:
					num2 = 0;
					goto IL_007d;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007d;
				case 1:
					num = ((num2 < _staticHangingsInstances.Count) ? 4 : 3);
					break;
				case 4:
					if ((UnityEngine.Object)(_staticHangingsInstances[num2]) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00b0;
				case 3:
					{
						_staticHangingsInstances.Clear();
						return;
					}
					IL_007d:
					num = 1;
					break;
					IL_00b0:
					num = 5;
					break;
				}
			}
		}

		private static string SanitizeName(string value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(value))
					{
						break;
					}
					return "None";
				case 0:
					return value.Replace((char)47, (char)(95)).Replace((char)ExprUtility.Multiply((1139550335), (1714057636)), (char)(95));
				}
				num = 0;
			}
		}
	}
}
