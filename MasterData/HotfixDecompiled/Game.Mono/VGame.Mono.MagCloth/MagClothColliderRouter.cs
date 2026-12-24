namespace VGame.Mono.MagCloth
{
	[DefaultExecutionOrder(100090)]
	internal sealed class MagClothColliderRouter : MonoBehaviour
	{
		private struct ActorEntry
		{
			public MagClothHandler actor;

			public Vector3 lastEvalBodyCenter;

			public bool needsImmediateEval;
		}

		public const int MaxAutoHandlersPerActor = 4;

		private const int CheckIntervalFrames = 8;

		private const float ActorMoveThresholdSqr = 0.0064f;

		private static readonly List<ActorEntry> s_Actors = new List<ActorEntry>(8);

		private static readonly List<MagColliderHandler> s_Colliders = new List<MagColliderHandler>(16);

		private static readonly List<(MagColliderHandler handler, float score)> s_CandidateScratch = new List<(MagColliderHandler, float)>(8);

		private static readonly List<MagColliderHandler> s_SelectedScratch = new List<MagColliderHandler>(4);

		private static MagClothColliderRouter s_Instance;

		private static bool s_AnyImmediateDirty;

		private static int s_FrameCounter;

		private static bool s_IsQuitting;

		public static int ActiveColliderGroupCount => s_Colliders.Count;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStaticState()
		{
			s_Actors.Clear();
			s_Colliders.Clear();
			s_CandidateScratch.Clear();
			s_SelectedScratch.Clear();
			s_Instance = null;
			s_AnyImmediateDirty = false;
			s_FrameCounter = 0;
			s_IsQuitting = false;
		}

		public static void RegisterActor(MagClothHandler actor)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 5:
					num2 = 0;
					goto IL_013b;
				case 6:
				{
					ActorEntry value = s_Actors[num2];
					value.needsImmediateEval = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					s_Actors[num2] = value;
					s_AnyImmediateDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					MagClothColliderRouter.SyncRunnerActiveState();
					return;
				}
				case 3:
					num = ((num2 >= s_Actors.Count) ? 0 : 4);
					break;
				case 4:
					num = ((UnityEngine.Object)(s_Actors[num2].actor) == (UnityEngine.Object)(actor) ? 6 : 1);
					break;
				case 1:
					num2 += 1;
					goto IL_013b;
				default:
					if (!Application.isPlaying || s_IsQuitting)
					{
						return;
					}
					num = 7;
					break;
				case 0:
					{
						s_Actors.Add(new ActorEntry
						{
							actor = actor,
							lastEvalBodyCenter = new Vector3(198212703, 198212703, 198212703),
							needsImmediateEval = ((byte)(1) != 0)
						});
						s_AnyImmediateDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						MagClothColliderRouter.SyncRunnerActiveState();
						return;
					}
					IL_013b:
					num = 3;
					break;
				}
			}
		}

		public static void UnregisterActor(MagClothHandler actor)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ea;
				case 3:
					num2 = ExprUtility.Subtract((s_Actors.Count), (1));
					goto IL_00ea;
				case 0:
					s_Actors.RemoveAt(num2);
					goto IL_005b;
				default:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 4:
					num = ((UnityEngine.Object)(s_Actors[num2].actor) == (UnityEngine.Object)(actor) ? 0 : 5);
					break;
				case 7:
					if (num2 >= 0)
					{
						num = 4;
						break;
					}
					goto IL_005b;
				case 6:
					if (s_Actors.Count == 0)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					{
						MagClothColliderRouter.SyncRunnerActiveState();
						return;
					}
					IL_005b:
					num = 2;
					break;
					IL_00ea:
					num = 7;
					break;
				}
			}
		}

		public static void RegisterCollider(MagColliderHandler collider)
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					s_Colliders.Add(collider);
					goto IL_0138;
				case 2:
					if (!s_Colliders.Contains(collider))
					{
						num = 1;
						break;
					}
					goto IL_0138;
				default:
					if (!Application.isPlaying || s_IsQuitting)
					{
						return;
					}
					num = 7;
					break;
				case 0:
					num = ((num2 >= s_Actors.Count) ? 5 : 3);
					break;
				case 3:
				{
					ActorEntry value = s_Actors[num2];
					value.needsImmediateEval = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					s_Actors[num2] = value;
					num2 += 1;
					goto IL_005a;
				}
				case 7:
					if (!(UnityEngine.Object)(collider) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 8:
					num2 = 0;
					goto IL_005a;
				case 4:
					if (!collider.autoRegisterToNearbyActors)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					{
						s_AnyImmediateDirty = (byte)(1) != 0;
						MagClothColliderRouter.SyncRunnerActiveState();
						return;
					}
					IL_0138:
					num = 8;
					break;
					IL_005a:
					num = 0;
					break;
				}
			}
		}

		public static void UnregisterCollider(MagColliderHandler collider)
		{
			int num2 = default;
			bool flag = default;
			ActorEntry value = default;
						goto __obf_state_431_default;
			__obf_state_431_6:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00c9;
			__obf_state_431_4:
				if (num2 < s_Actors.Count)
				{
					goto __obf_state_431_0;
				}
				if (flag)
				{
					MagClothColliderRouter.SyncRunnerActiveState();
				}
				return;
			__obf_state_431_0:
				value = s_Actors[num2];
				if ((UnityEngine.Object)(value.actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_431_3;
				}
				goto IL_0036;
			__obf_state_431_default:
				if ((UnityEngine.Object)(collider) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_431_7;
			__obf_state_431_1:
				value.needsImmediateEval = (byte)(1) != 0;
				s_Actors[num2] = value;
				s_AnyImmediateDirty = (byte)(1) != 0;
				goto IL_0036;
			__obf_state_431_5:
				if (s_Colliders.Count > 0)
				{
					goto __obf_state_431_1;
				}
				goto IL_0036;
			__obf_state_431_3:
				if (((MagClothHandler)(value.actor)).RemoveAutoExternalHandler((MagColliderHandler)(collider)))
				{
					goto __obf_state_431_5;
				}
				goto IL_0036;
			__obf_state_431_7:
				{
					flag = s_Colliders.Remove(collider);
					num2 = 0;
					goto IL_00c9;
				}
			IL_0036:
				goto __obf_state_431_6;
			IL_00c9:
				goto __obf_state_431_4;


		}

		public unsafe static void EvaluateActorImmediate(MagClothHandler actor)
		{
			int num = 18;
			MagColliderHandler magColliderHandler = default;
			int num4 = default;
			int num3 = default;
			Vector3 vector = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					magColliderHandler = s_Colliders[num4];
					if (!(UnityEngine.Object)(magColliderHandler) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01e4;
				case 6:
					if (num3 >= s_Actors.Count)
					{
						goto IL_0090;
					}
					num = 7;
					break;
				case 17:
					vector = ((MagClothHandler)(actor)).GetActorBodyCenter();
					num2 = -1;
					num3 = 0;
					goto IL_02b0;
				case 7:
					num = ((!(UnityEngine.Object)(s_Actors[num3].actor) == (UnityEngine.Object)(actor)) ? 9 : 13);
					break;
				case 10:
					if (magColliderHandler.autoRegisterToNearbyActors)
					{
						num = 4;
						break;
					}
					goto IL_01e4;
				default:
					if (!Application.isPlaying || s_IsQuitting)
					{
						return;
					}
					num = 0;
					break;
				case 20:
				{
					Vector3 vector2 = (vector) - (s_Actors[num2].lastEvalBodyCenter);
					if (((Vector3*)((nint)(&vector2)))->sqrMagnitude < 238015710)
					{
						return;
					}
					goto IL_013f;
				}
				case 16:
					MagClothColliderRouter.EvaluateSingleActor((MagClothHandler)(actor), (vector));
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					return;
				case 14:
					num = ((num4 < s_Colliders.Count) ? 11 : 16);
					break;
				case 8:
					((MagColliderHandler)(magColliderHandler)).RefreshWorldBoundsIfNeeded();
					goto IL_01e4;
				case 19:
					((MagClothHandler)(actor)).ClearAutoExternalHandlers();
					return;
				case 9:
					num3 += 1;
					goto IL_02b0;
				case 21:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ae;
				case 1:
					if (!s_Actors[num2].needsImmediateEval)
					{
						num = 20;
						break;
					}
					goto IL_013f;
				case 3:
					if (((Behaviour)(magColliderHandler)).isActiveAndEnabled)
					{
						num = 10;
						break;
					}
					goto IL_01e4;
				case 0:
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					return;
				case 2:
					s_Actors[num2] = new ActorEntry
					{
						actor = actor,
						lastEvalBodyCenter = vector,
						needsImmediateEval = ((byte)(0) != 0)
					};
					return;
				case 4:
					if ((object)((MagColliderHandler)(magColliderHandler)).AttachedActorRoot != ((UnityEngine.Component)(actor)).transform)
					{
						num = 8;
						break;
					}
					goto IL_01e4;
				case 15:
					num = ((s_Colliders.Count != 0) ? 17 : 19);
					break;
				case 12:
					num4 += 1;
					goto IL_00ae;
				case 5:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_013f;
				case 13:
					{
						num2 = num3;
						goto IL_0090;
					}
					IL_013f:
					num = 21;
					break;
					IL_02b0:
					num = 6;
					break;
					IL_0090:
					num = 5;
					break;
					IL_00ae:
					num = 14;
					break;
					IL_01e4:
					num = 12;
					break;
				}
			}
		}

		private unsafe void LateUpdate()
		{
			int num = 34;
			ActorEntry value = default;
			Vector3 vector = default;
			int num2 = default;
			MagClothHandler actor = default;
			int num3 = default;
			Transform transform2 = default;
			MagColliderHandler magColliderHandler = default;
			MagClothHandler magClothHandler = default;
			int num4 = default;
			bool flag = default;
			bool flag2 = default;
			Transform transform = default;
			bool flag4 = default;
			int num6 = default;
			object obj = default;
			while (true)
			{
				int num5;
				object obj2;
				switch (num)
				{
				case 12:
					value.lastEvalBodyCenter = vector;
					value.needsImmediateEval = (byte)(0) != 0;
					s_Actors[num2] = value;
					MagClothColliderRouter.EvaluateSingleActor((MagClothHandler)(actor), (vector));
					goto IL_04ba;
				case 5:
					num = ((num2 < 0) ? 3 : 13);
					break;
				case 43:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_030a;
				case 30:
					num2 -= 1;
					goto IL_01b2;
				case 7:
					num2 = ExprUtility.Subtract((s_Actors.Count), (1));
					goto IL_01b2;
				case 33:
					transform2 = ((MagColliderHandler)(magColliderHandler)).AttachedActorRoot;
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0171;
				case 41:
					if (((Behaviour)(magColliderHandler)).isActiveAndEnabled)
					{
						num = 2;
						break;
					}
					goto IL_02a3;
				case 18:
				{
					MagClothHandler actor2 = s_Actors[num3].actor;
					if ((object)actor2 == null)
					{
						magClothHandler = actor2;
						num = 40;
					}
					else
					{
						magClothHandler = actor2;
						num = 22;
					}
					break;
				}
				case 23:
					if (s_FrameCounter < 8)
					{
						return;
					}
					goto IL_048c;
				case 32:
					if (((GameObject)(((UnityEngine.Component)(actor)).gameObject)).activeInHierarchy)
					{
						num = 14;
						break;
					}
					goto IL_07e0;
				case 42:
					num4 = ExprUtility.Subtract((num4), (1));
					goto IL_0132;
				case 3:
					s_AnyImmediateDirty = (byte)(0) != 0;
					if (s_Actors.Count != 0)
					{
						num = 0;
						break;
					}
					goto IL_017d;
				case 8:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_030a;
				case 17:
					s_Colliders.RemoveAt(num4);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0316;
				case 13:
					value = s_Actors[num2];
					actor = value.actor;
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 32;
						break;
					}
					goto IL_07e0;
				case 25:
					s_FrameCounter += 1;
					if (!s_AnyImmediateDirty)
					{
						num = 23;
						break;
					}
					goto IL_048c;
				case 44:
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					if (flag2)
					{
						num = 4;
						break;
					}
					goto IL_03f7;
				case 26:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_084e;
				default:
					if (s_Actors.Count != 0)
					{
						num = 38;
						break;
					}
					goto IL_07d4;
				case 22:
					((MagClothHandler)(magClothHandler)).ClearAutoExternalHandlers();
					goto case 40;
				case 27:
					s_Actors.RemoveAt(num2);
					goto IL_04ba;
				case 15:
					s_FrameCounter = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					transform = null;
					num4 = s_Colliders.Count - (1);
					goto IL_0132;
				case 35:
					if (((MagColliderHandler)(magColliderHandler)).ColliderCount != 0)
					{
						num = 33;
						break;
					}
					goto IL_02a3;
				case 20:
					flag = (byte)(1) != 0;
					goto IL_0316;
				case 40:
					num = 8;
					break;
				case 36:
					num = ((num4 < 0) ? 10 : 21);
					break;
				case 9:
				{
					vector = ((MagClothHandler)(actor)).GetActorBodyCenter();
					Vector3 vector2 = (vector) - (value.lastEvalBodyCenter);
					flag4 = ((!(((Vector3*)((nint)(&vector2)))->sqrMagnitude >= 238015710)) ? 1 : 0) == 0;
					num = ((!flag2) ? 26 : 16);
					break;
				}
				case 37:
					if ((object)((UnityEngine.Component)(s_Actors[ExprUtility.Multiply((-1691519837), (0))].actor)).transform != transform2)
					{
						goto IL_0171;
					}
					goto IL_0316;
				case 28:
					((Behaviour)(this)).enabled = (((byte)(0))) != 0;
					return;
				case 31:
					((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				case 38:
					if (s_Colliders.Count != 0)
					{
						num = 25;
						break;
					}
					goto IL_07d4;
				case 4:
					if ((object)transform == transform2)
					{
						goto IL_03f7;
					}
					obj2 = null;
					goto IL_0824;
				case 19:
				{
					bool flag3 = (byte)num6 != 0;
					if (value.needsImmediateEval || flag4 || flag || flag3)
					{
						num = 12;
						break;
					}
					goto IL_04ba;
				}
				case 16:
					num5 = (((((object)transform == ((UnityEngine.Component)(actor)).transform) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_084e;
				case 6:
					if ((UnityEngine.Object)(s_Actors[ExprUtility.Multiply((-1691519837), (0))].actor) != (UnityEngine.Object)(null))
					{
						num = 37;
						break;
					}
					goto IL_0171;
				case 1:
					if (((MagColliderHandler)(magColliderHandler)).RefreshWorldBoundsIfNeeded())
					{
						num = 44;
						break;
					}
					goto IL_0316;
				case 39:
					s_AnyImmediateDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((Behaviour)(this)).enabled = (((byte)(0))) != 0;
					return;
				case 10:
					num = ((s_Colliders.Count != 0) ? 7 : 43);
					break;
				case 24:
					transform = (Transform)obj;
					flag2 = (byte)(1) != 0;
					goto IL_0316;
				case 21:
					magColliderHandler = s_Colliders[num4];
					if (!(UnityEngine.Object)(magColliderHandler) == (UnityEngine.Object)(null))
					{
						num = 41;
						break;
					}
					goto IL_02a3;
				case 2:
					if (magColliderHandler.autoRegisterToNearbyActors)
					{
						num = 35;
						break;
					}
					goto IL_02a3;
				case 0:
					if (s_Colliders.Count == 0)
					{
						goto IL_017d;
					}
					return;
				case 11:
					if (s_Actors.Count == (1))
					{
						num = 6;
						break;
					}
					goto IL_0171;
				case 29:
					num = ((num3 < s_Actors.Count) ? 18 : 39);
					break;
				case 14:
					{
						if (((MagClothHandler)(actor)).IsActiveForAutoRouting)
						{
							num = 9;
							break;
						}
						goto IL_07e0;
					}
					IL_0316:
					num = 42;
					break;
					IL_01b2:
					num = 5;
					break;
					IL_017d:
					num = 31;
					break;
					IL_07e0:
					num = 27;
					break;
					IL_0132:
					num = 36;
					break;
					IL_048c:
					num = 15;
					break;
					IL_030a:
					num = 29;
					break;
					IL_02a3:
					num = 17;
					break;
					IL_07d4:
					num = 28;
					break;
					IL_084e:
					num6 = num5;
					num = 19;
					break;
					IL_04ba:
					num = 30;
					break;
					IL_0171:
					num = 1;
					break;
					IL_03f7:
					obj2 = transform2;
					goto IL_0824;
					IL_0824:
					obj = obj2;
					num = 24;
					break;
				}
			}
		}

		private void OnApplicationQuit()
		{
			s_IsQuitting = (byte)(1) != 0;
		}

		private unsafe static void EvaluateSingleActor(MagClothHandler actor, Vector3 bodyCenter)
		{
			int num = 18;
			float num6 = default;
			int num4 = default;
			MagColliderHandler magColliderHandler = default;
			Transform transform = default;
			int num5 = default;
			Bounds bounds2 = default;
			Bounds bounds = default;
			int index = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!(num6 < s_CandidateScratch[num4].score)) ? 21 : 8);
					break;
				case 3:
					num = (((object)((MagColliderHandler)(magColliderHandler)).AttachedActorRoot != transform) ? 20 : 9);
					break;
				case 21:
					num4 += 1;
					goto IL_00ba;
				case 17:
					num = ((num5 < s_Colliders.Count) ? 2 : 6);
					break;
				case 5:
					if (!(UnityEngine.Object)(((UnityEngine.Component)(magColliderHandler)).gameObject) == (UnityEngine.Object)(((UnityEngine.Component)(actor)).gameObject))
					{
						num = 16;
						break;
					}
					goto IL_00c6;
				case 20:
					bounds2 = ((MagColliderHandler)(magColliderHandler)).CachedWorldBounds;
					if (((Bounds*)((nint)(&bounds)))->Intersects((bounds2)))
					{
						num = 1;
						break;
					}
					goto IL_00c6;
				case 16:
					if (((MagColliderHandler)(magColliderHandler)).ColliderCount != 0)
					{
						num = 3;
						break;
					}
					goto IL_00c6;
				case 12:
					if (((Behaviour)(magColliderHandler)).isActiveAndEnabled)
					{
						num = 14;
						break;
					}
					goto IL_00c6;
				case 13:
					if (num4 < s_CandidateScratch.Count)
					{
						num = 7;
						break;
					}
					goto IL_01fb;
				case 10:
					s_CandidateScratch.Insert(index, (magColliderHandler, num6));
					goto IL_00c6;
				case 6:
					num3 = Mathf.Min((s_CandidateScratch.Count), (4));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f3;
				case 8:
					index = num4;
					goto IL_01fb;
				case 9:
					num6 = 943836882;
					goto IL_0181;
				case 15:
					index = s_CandidateScratch.Count;
					num4 = 0;
					goto IL_00ba;
				case 14:
					if (magColliderHandler.autoRegisterToNearbyActors)
					{
						num = 5;
						break;
					}
					goto IL_00c6;
				case 4:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01b1;
				case 1:
					num6 = ((Bounds*)((nint)(&bounds2)))->SqrDistance((bodyCenter));
					goto IL_0181;
				case 0:
					s_SelectedScratch.Add(s_CandidateScratch[num2].handler);
					num2 += 1;
					goto IL_00f3;
				case 2:
					magColliderHandler = s_Colliders[num5];
					if (!(UnityEngine.Object)(magColliderHandler) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_00c6;
				default:
					s_CandidateScratch.Clear();
					s_SelectedScratch.Clear();
					transform = ((UnityEngine.Component)(actor)).transform;
					bounds = ((MagClothHandler)(actor)).GetActorWorldBounds((bodyCenter));
					num5 = 0;
					goto IL_01b1;
				case 19:
					num = ((num2 < num3) ? 0 : 11);
					break;
				case 11:
					{
						((MagClothHandler)(actor)).SyncAutoExternalHandlers((List<MagColliderHandler>)(s_SelectedScratch));
						return;
					}
					IL_00ba:
					num = 13;
					break;
					IL_01b1:
					num = 17;
					break;
					IL_00c6:
					num = 4;
					break;
					IL_0181:
					num = 15;
					break;
					IL_00f3:
					num = 19;
					break;
					IL_01fb:
					num = 10;
					break;
				}
			}
		}

		private static void SyncRunnerActiveState()
		{
			int num = 11;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
				{
					GameObject gameObject = new GameObject("[MagClothColliderRouter]");
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(52);
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
					s_Instance = ((GameObject)(gameObject)).AddComponent<MagClothColliderRouter>();
					goto IL_01f1;
				}
				case 10:
					if (((Behaviour)(s_Instance)).enabled != flag)
					{
						num = 0;
						break;
					}
					return;
				case 8:
					if (!(UnityEngine.Object)(s_Instance) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 3:
					num = ((s_Actors.Count <= 0) ? 9 : 5);
					break;
				case 2:
					((Behaviour)(s_Instance)).enabled = (((byte)(0))) != 0;
					return;
				case 5:
					num2 = ((s_Colliders.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01fc;
				case 0:
					((Behaviour)(s_Instance)).enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				default:
					if (!Application.isPlaying || s_IsQuitting)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					flag = (byte)num3 != 0;
					num = ((!flag) ? 8 : 7);
					break;
				case 7:
					if ((UnityEngine.Object)(s_Instance) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_01f1;
				case 6:
					if (!((Behaviour)(s_Instance)).enabled)
					{
						return;
					}
					num = 2;
					break;
				case 9:
					{
						num2 = 0;
						goto IL_01fc;
					}
					IL_01f1:
					num = 10;
					break;
					IL_01fc:
					num3 = num2;
					num = 4;
					break;
				}
			}
		}
	}
}
