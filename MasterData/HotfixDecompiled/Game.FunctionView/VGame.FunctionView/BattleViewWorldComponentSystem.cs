namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleViewWorldComponent))]
	[FriendOf(typeof(UnitView))]
	public static class BattleViewWorldComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_BattleViewWorldComponent_AwakeSystem : AwakeSystem<BattleViewWorldComponent>
		{
			protected override void Awake(BattleViewWorldComponent self)
			{
				BattleViewWorldComponentSystem.Awake((BattleViewWorldComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleViewWorldComponent_DestroySystem : DestroySystem<BattleViewWorldComponent>
		{
			protected override void Destroy(BattleViewWorldComponent self)
			{
				BattleViewWorldComponentSystem.Destroy((BattleViewWorldComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this BattleViewWorldComponent self)
		{
			UnitViewRegistry.Bind((BattleViewWorldComponent)(self));
			ViewMirror.Resolve = ResolveDispatcher;
			int num = 0;
			TraceRt.ViewEnter((145335797));
			((Entity)(self)).AddComponent<BattleBackupResComponent>((((byte)num)) != 0);
			TraceRt.ViewExit();
		}

		[EntitySystem]
		private static void Destroy(this BattleViewWorldComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					self.Units.Clear();
					if (UnitViewRegistry.Current == self)
					{
						break;
					}
					return;
				case 0:
					UnitViewRegistry.Unbind((BattleViewWorldComponent)(self));
					ViewMirror.Resolve = null;
					return;
				}
				num = 0;
			}
		}

		private static EventDispatcher ResolveDispatcher(int logicId)
		{
			int num = 0;
			UnitView unitView = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					UnitView unitView2 = UnitViewRegistry.ViewOf((logicId));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 1;
					}
					else
					{
						unitView = unitView2;
						num = 2;
					}
					break;
				}
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(unitView)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					break;
				}
				case 4:
					return null;
				case 1:
					return null;
				case 3:
					return ((EventDispatcherComponent)(eventDispatcherComponent)).Dispatcher;
				}
			}
		}

		public static UnitView Create(this BattleViewWorldComponent self, in Evt_ViewUnitCreated args)
		{
			((BattleViewWorldComponent)(self)).Remove((args.LogicId));
			int num = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((432039761));
			UnitView unitView = ((Entity)(self)).AddChild<UnitView>((((byte)num)) != 0);
			TraceRt.ViewExit();
			UnitView unitView2 = unitView;
			((UnitView)(unitView2)).LogicId = (args.LogicId);
			((UnitView)(unitView2)).ParentLogicId = (args.ParentLogicId);
			((UnitView)(unitView2)).RootLogicId = (args.RootLogicId);
			((UnitView)(unitView2)).ConfigId = (args.ConfigId);
			((UnitView)(unitView2)).Type = (EEntityType)((int)args.Type);
			((UnitView)(unitView2)).Group = (args.Group);
			((UnitView)(unitView2)).TeamCode = (args.TeamCode);
			unitView2.SyncTransform = args.SyncTransform;
			((UnitView)(unitView2)).Position = (args.Position);
			((UnitView)(unitView2)).Rotation = (args.Rotation);
			((UnitView)(unitView2)).LocalScale = (args.Scale);
			unitView2.PrevPosition = args.Position;
			unitView2.PrevRotation = args.Rotation;
			((UnitView)(unitView2)).FixedTime = (args.FixedTime);
			((UnitView)(unitView2)).InterpolatedTime = (args.FixedTime);
			unitView2.SyncTick = -1;
			self.Units[args.LogicId] = unitView2;
			int num2 = 0;
			TraceRt.ViewEnter((231947571 ^ 0x4800CC3));
			((Entity)(unitView2)).AddComponent<EventDispatcherComponent>((((byte)num2)) != 0);
			TraceRt.ViewExit();
			int logicId = args.LogicId;
			int num3 = 0;
			TraceRt.ViewEnter((317760284));
			((Entity)(unitView2)).AddComponent<GameObjectComponent, int>((logicId), (((byte)num3)) != 0);
			TraceRt.ViewExit();
			int num4 = 0;
			TraceRt.ViewEnter((229253078));
			((Entity)(unitView2)).AddComponent<AnchorLineComponent>((((byte)num4)) != 0);
			TraceRt.ViewExit();
			int num5 = 0;
			TraceRt.ViewEnter((481877929));
			((Entity)(unitView2)).AddComponent<LightGOCollectorComponent>((((byte)num5)) != 0);
			TraceRt.ViewExit();
			int num6 = 0;
			TraceRt.ViewEnter((ExprUtility.Xor((-1623517356), (-1624898929))));
			((Entity)(unitView2)).AddComponent<CharacterMaterialComponent>((((byte)num6)) != 0);
			TraceRt.ViewExit();
			return unitView2;
		}

		public unsafe static UnitView CreateWithGameObject(this BattleViewWorldComponent self, Scene scene, in Evt_ViewUnitCreated args)
		{
			int num = 1;
			UnitView unitView = default;
			TerrainViewComponent terrainViewComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UnitView)(unitView)).CreateGameObject();
					break;
				default:
					unitView = ((BattleViewWorldComponent)(self)).Create(in *(Evt_ViewUnitCreated*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref args)));
					terrainViewComponent = ((Entity)(scene)).GetComponent<TerrainViewComponent>();
					num = ((args.Type != (EEntityType)2 && terrainViewComponent != null) ? 0 : 2);
					continue;
				case 0:
					((TerrainViewComponent)(terrainViewComponent)).EnqueueGameObject((args.LogicId));
					break;
				}
				break;
			}
			return unitView;
		}

		public unsafe static void Restore(this BattleViewWorldComponent self, Scene scene, BattleWorldSnapshot snapshot)
		{
			switch (0)
			{
			default:
			{
				List<int> list = default;
				VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = self.Units.Values.GetEnumerator();
						int num;
						try
						{
							UnitView current = default;
							int num2 = default;
							while (true)
							{
								IL_00dc:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0061;
										}
										num = 3;
										continue;
									case 2:
										if (!((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((((UnitView)(current)).LogicId), out *(int*)((UIntPtr)(&num2))))
										{
											num = 4;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (!((Entity)(current)).IsDisposed)
										{
											num = 2;
											continue;
										}
										goto IL_007e;
									case 4:
										if (BattleViewWorldComponentSystem.IsRecycled((BattleWorldSnapshot)(snapshot), (((UnitView)(current)).LogicId)))
										{
											break;
										}
										goto IL_007e;
									case 0:
										{
											list.Add(((UnitView)(current)).LogicId);
											break;
										}
										IL_007e:
										num = 0;
										continue;
									}
									goto IL_00dc;
									continue;
									end_IL_0061:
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
						num = 8;
						int num5 = default;
						int num4 = default;
						int num3 = default;
						while (true)
						{
							switch (num)
							{
							case 0:
								num5 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_02ec;
							case 2:
								BattleViewWorldComponentSystem.RestoreUnit((BattleViewWorldComponent)(self), (Scene)(scene), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num5)))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								num5 = ExprUtility.Add((num5), (1));
								goto IL_02ec;
							case 3:
								num = ((num4 < ((BattleWorldSnapshot)(snapshot)).RecycledUnitCount) ? 1 : 7);
								break;
							case 9:
								num4 = 0;
								goto IL_028d;
							case 1:
								BattleViewWorldComponentSystem.RestoreUnit((BattleViewWorldComponent)(self), (Scene)(scene), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref result = ref ((BattleWorldSnapshot)(snapshot)).RecycledUnitAt((num4)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								num4 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_028d;
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0332;
							case 6:
								num = ((num5 < ((BattleWorldSnapshot)(snapshot)).UnitCount) ? 2 : 9);
								break;
							case 5:
								num = ((num3 < list.Count) ? 4 : 0);
								break;
							case 4:
								((BattleViewWorldComponent)(self)).Remove((list[num3]));
								num3 = ExprUtility.Add((num3), (1));
								goto IL_0332;
							case 7:
								{
									self.SnapshotSequence = -1;
									((BattleViewWorldComponent)(self)).Sync((BattleWorldSnapshot)(snapshot));
									return;
								}
								IL_02ec:
								num = 6;
								break;
								IL_0332:
								num = 5;
								break;
								IL_028d:
								num = 3;
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe static void RestoreUnit(BattleViewWorldComponent self, Scene scene, in BattleWorldUnit state, bool hidden)
		{
			int num = 5;
			int num3 = default;
			int num5 = default;
			int num6 = default;
			UnitView value = default;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 8:
					num2 = num3;
					num4 = 0;
					goto IL_022d;
				case 1:
					hidden = (byte)(num5 | num6) != 0;
					((UnitView)(value)).SetHidden(((hidden ? ((byte)1) : ((byte)0))) != 0);
					if (!hidden)
					{
						num = 9;
						break;
					}
					return;
				case 0:
					if (((Entity)(value)).IsDisposed)
					{
						goto IL_004f;
					}
					goto IL_0082;
				case 9:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(value)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 7;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 2;
					}
					break;
				}
				default:
					if (self.Units.TryGetValue(state.LogicId, out value))
					{
						num = 0;
						break;
					}
					goto IL_004f;
				case 6:
				{
					Evt_ViewUnitCreated evt_ViewUnitCreated = new Evt_ViewUnitCreated
					{
						LogicId = state.LogicId,
						ParentLogicId = state.ParentLogicId,
						RootLogicId = state.RootLogicId,
						ConfigId = state.ConfigId,
						Type = state.Type,
						Group = state.Group,
						TeamCode = state.TeamCode,
						SyncTransform = state.SyncTransform,
						Position = state.Position,
						Rotation = state.Rotation,
						Scale = state.Scale,
						FixedTime = state.FixedTime
					};
					value = ((BattleViewWorldComponent)(self)).CreateWithGameObject((Scene)(scene), in *(Evt_ViewUnitCreated*)((UIntPtr)(&evt_ViewUnitCreated)));
					goto IL_0082;
				}
				case 2:
					((GameObjectComponent)(gameObjectComponent)).ApplyLogicActive();
					return;
				case 3:
				{
					((UnitView)(value)).FixedTime = (state.FixedTime);
					((UnitView)(value)).InterpolatedTime = (state.FixedTime);
					value.Teleported = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					value.SyncTick = -1;
					((UnitView)(value)).EnterFxPending = (((byte)(0))) != 0;
					bool flag = hidden;
					if (state.bSetLogicActive)
					{
						num3 = (flag ? 1 : 0);
						num = 4;
					}
					else
					{
						num3 = (flag ? 1 : 0);
						num = 8;
					}
					break;
				}
				case 4:
					num2 = num3;
					num4 = (((state.bLogicActive ? 1 : 0) == 0) ? 1 : 0);
					goto IL_022d;
				case 7:
					return;
					IL_004f:
					num = 6;
					break;
					IL_0082:
					num = 3;
					break;
					IL_022d:
					num6 = num4;
					num5 = num2;
					num = 1;
					break;
				}
			}
		}

		private static bool IsRecycled(BattleWorldSnapshot snapshot, int logicId)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((result = ref ((BattleWorldSnapshot)(snapshot)).RecycledUnitAt((num2)).LogicId == logicId) ? 0 : 1);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b7;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b7;
				case 3:
					num = ((num2 < ((BattleWorldSnapshot)(snapshot)).RecycledUnitCount) ? 5 : 4);
					break;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_00b7:
					num = 3;
					break;
				}
			}
		}

		public unsafe static void ApplyRoundStartVisibility(Scene scene)
		{
			int num = 1;
			BattleViewWorldComponent battleViewWorldComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref BattleWorldUnit reference = default;
			int num2 = default;
			UnitView current = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					battleViewWorldComponent = UnitViewRegistry.Current;
					TraceRt.ViewEnter((40016196));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleViewWorldComponent != null)
					{
						num = 2;
						break;
					}
					return;
				}
				case 2:
					if (((Entity)(battleViewWorldComponent)).IsDisposed || battleWorldSnapshot == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = battleViewWorldComponent.Units.Values.GetEnumerator();
					try
					{
						while (true)
						{
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 3:
									reference = ref result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
									if (reference.bSetLogicActive)
									{
										num = 2;
										continue;
									}
									break;
								case 4:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									if (!((Entity)(current)).IsDisposed)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((((UnitView)(current)).LogicId), out *(int*)((UIntPtr)(&num2))))
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									((UnitView)(current)).SetHidden(((((reference.bLogicActive ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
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
		}

		public static void Remove(this BattleViewWorldComponent self, int logicId)
		{
			UnitView value = default;
						goto __obf_state_350_default;
			__obf_state_350_default:
				if (self.Units.Remove(logicId, out value))
				{
					goto __obf_state_350_1;
				}
				return;
			__obf_state_350_2:
				{
					UnitView unitView = value;
					TraceRt.ViewEnter((453782315));
					((DisposeObject)(unitView)).Dispose();
					TraceRt.ViewExit();
					return;
				}
			__obf_state_350_1:
				if (!((Entity)(value)).IsDisposed)
				{
					goto __obf_state_350_2;
				}
				return;


		}

		public static void Rekey(this BattleViewWorldComponent self, int oldLogicId, int newLogicId)
		{
			UnitView value = default;
						goto __obf_state_351_default;
			__obf_state_351_default:
				if (self.Units.Remove(oldLogicId, out value))
				{
					goto __obf_state_351_0;
				}
				return;
			__obf_state_351_0:
				if (!((Entity)(value)).IsDisposed)
				{
					goto __obf_state_351_1;
				}
				return;
			__obf_state_351_1:
				((BattleViewWorldComponent)(self)).Remove((newLogicId));
				((UnitView)(value)).LogicId = (newLogicId);
				value.SyncTick = -1;
				self.Units[newLogicId] = value;
				return;


		}

		public static void ResetOpeningPoses(this BattleViewWorldComponent self)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = self.Units.Values.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						enumerator.Current.SyncTick = -1;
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

		public unsafe static void Sync(this BattleViewWorldComponent self, BattleWorldSnapshot snapshot)
		{
			if (snapshot == null)
			{
				return;
			}
			int num = 0;
			UnitView current = default;
			int num2 = default;
			GameObjectComponent gameObjectComponent = default;
			ref BattleWorldUnit reference = default;
			GameObjectComponent gameObjectComponent4 = default;
			GameObjectComponent gameObjectComponent3 = default;
			GameObjectComponent gameObjectComponent5 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleWorldSnapshot)(snapshot)).Sequence == self.SnapshotSequence)
					{
						return;
					}
					break;
				case 1:
				{
					self.SnapshotSequence = ((BattleWorldSnapshot)(snapshot)).Sequence;
					Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = self.Units.Values.GetEnumerator();
					try
					{
						while (true)
						{
							num = 13;
							while (true)
							{
								GameObjectComponent gameObjectComponent2;
								switch (num)
								{
								case 4:
									if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((((UnitView)(current)).LogicId), out *(int*)((UIntPtr)(&num2))))
									{
										num = 9;
										continue;
									}
									break;
								case 0:
									((UnitView)(current)).PrevPoseTime = (((UnitView)(current)).PoseTime);
									current.PrevPosition = ((UnitView)(current)).Position;
									current.PrevRotation = ((UnitView)(current)).Rotation;
									goto IL_01d4;
								case 11:
									((GameObjectComponent)(gameObjectComponent)).SetRotation(((reference.Rotation).ToQuaternion()));
									break;
								case 10:
									if ((reference.FixedTime) > (((UnitView)(current)).PoseTime))
									{
										num = 0;
										continue;
									}
									goto IL_01d4;
								case 5:
									((UnitView)(current)).PoseTime = (reference.FixedTime);
									((UnitView)(current)).Position = (reference.Position);
									((UnitView)(current)).Rotation = (reference.Rotation);
									current.SyncTick = ((BattleWorldSnapshot)(snapshot)).Tick;
									if (current.SyncTransform)
									{
										num = 15;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (!((Entity)(current)).IsDisposed)
									{
										num = 4;
										continue;
									}
									break;
								case 8:
								{
									GameObjectComponent gameObjectComponent7 = ((Entity)(current)).GetComponent<GameObjectComponent>();
									if (gameObjectComponent7 == null)
									{
										gameObjectComponent4 = gameObjectComponent7;
										gameObjectComponent3 = gameObjectComponent7;
										num = 6;
									}
									else
									{
										gameObjectComponent4 = gameObjectComponent7;
										gameObjectComponent3 = gameObjectComponent7;
										num = 12;
									}
									continue;
								}
								case 13:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 14;
									continue;
								case 7:
									if (((UnitView)(current)).PauseOrFreeze)
									{
										goto IL_0120;
									}
									num = 10;
									continue;
								case 3:
								{
									GameObjectComponent gameObjectComponent6 = gameObjectComponent5;
									if (gameObjectComponent6 == null)
									{
										gameObjectComponent = gameObjectComponent6;
										num = 1;
									}
									else
									{
										gameObjectComponent = gameObjectComponent6;
										num = 11;
									}
									continue;
								}
								case 1:
									break;
								case 15:
									if (!FakeViewComponentSystem.IsFakeView((Scene)(((Entity)(self)).CurrentScene())))
									{
										num = 8;
										continue;
									}
									break;
								case 12:
									gameObjectComponent2 = gameObjectComponent3;
									((GameObjectComponent)(gameObjectComponent4)).SetPosition(((reference.Position).ToVector3()));
									goto IL_03f6;
								case 6:
									gameObjectComponent2 = gameObjectComponent3;
									goto IL_03f6;
								case 2:
									((UnitView)(current)).PrevPoseTime = (reference.FixedTime);
									current.PrevPosition = reference.Position;
									current.PrevRotation = reference.Rotation;
									goto IL_01d4;
								case 9:
									{
										reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
										((UnitView)(current)).Group = (reference.Group);
										((UnitView)(current)).TeamCode = (reference.TeamCode);
										((UnitView)(current)).RootLogicId = (reference.RootLogicId);
										((UnitView)(current)).Pause = ((reference.Pause ? ((byte)1) : ((byte)0))) != 0;
										((UnitView)(current)).Freeze = ((reference.Freeze ? ((byte)1) : ((byte)0))) != 0;
										((UnitView)(current)).FixedTime = (reference.FixedTime);
										((UnitView)(current)).Guard = (reference.Guard);
										((UnitView)(current)).GuardMax = (reference.GuardMax);
										((UnitView)(current)).LocalScale = (reference.Scale);
										if (current.SyncTick >= 0)
										{
											num = 7;
											continue;
										}
										goto IL_0120;
									}
									IL_03f6:
									gameObjectComponent5 = gameObjectComponent2;
									num = 3;
									continue;
									IL_0120:
									num = 2;
									continue;
									IL_01d4:
									num = 5;
									continue;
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
				num = 1;
			}
		}

		public unsafe static void Interpolate(this BattleViewWorldComponent self, FP? presentationLag)
		{
			int num = 1;
			UnitView current = default;
			FP fP4 = default;
			FP fP5 = default;
			GameObject gameObject = default;
			object obj2 = default;
			bool teleported = default;
			FP fP = default;
			float num2 = default;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (FakeViewComponentSystem.IsFakeView((Scene)(((Entity)(self)).CurrentScene())))
					{
						return;
					}
					break;
				case 0:
				{
					Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = self.Units.Values.GetEnumerator();
					try
					{
						while (true)
						{
							num = 5;
							while (true)
							{
								FP fP2;
								float num3;
								object obj;
								switch (num)
								{
								case 0:
									fP2 = (((UnitView)(current)).PoseTime) - (presentationLag.Value);
									goto IL_03ac;
								case 1:
								{
									FP fP3 = (fP4) - (((UnitView)(current)).PrevPoseTime);
									num3 = ExprUtility.Divide((((FP*)((nint)(&fP3)))->AsFloat()), (((FP*)((nint)(&fP5)))->AsFloat()));
									goto IL_03ba;
								}
								default:
									current = enumerator.Current;
									if (!((Entity)(current)).IsDisposed)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									((UnitView)(current)).PrevPoseTime = (((UnitView)(current)).PoseTime);
									current.PrevPosition = ((UnitView)(current)).Position;
									current.PrevRotation = ((UnitView)(current)).Rotation;
									goto IL_0325;
								case 3:
									if (current.SyncTransform)
									{
										num = 11;
										continue;
									}
									break;
								case 10:
									gameObject = (GameObject)obj2;
									if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
									{
										break;
									}
									if (teleported)
									{
										num = 2;
										continue;
									}
									goto IL_0325;
								case 13:
									fP4 = fP;
									if (!(fP5) > (FP.Zero))
									{
										num3 = 1908845755;
										goto IL_03ba;
									}
									num = 1;
									continue;
								case 6:
								{
									float num4 = num2;
									((Transform)(((GameObject)(gameObject)).transform)).SetPositionAndRotation((Vector3.Lerp(((current.PrevPosition).ToVector3()), ((((UnitView)(current)).Position).ToVector3()), (num4))), (Quaternion.Slerp(((current.PrevRotation).ToQuaternion()), ((((UnitView)(current)).Rotation).ToQuaternion()), (num4))));
									break;
								}
								case 7:
									fP5 = (((UnitView)(current)).PoseTime) - (((UnitView)(current)).PrevPoseTime);
									num = ((!presentationLag.HasValue) ? 8 : 0);
									continue;
								case 4:
									obj = null;
									goto IL_039e;
								case 15:
								{
									GameObjectComponent gameObjectComponent2 = ((Entity)(current)).GetComponent<GameObjectComponent>();
									if (gameObjectComponent2 == null)
									{
										gameObjectComponent = gameObjectComponent2;
										num = 4;
									}
									else
									{
										gameObjectComponent = gameObjectComponent2;
										num = 14;
									}
									continue;
								}
								case 8:
									fP2 = ((UnitView)(current)).InterpolatedTime;
									goto IL_03ac;
								case 9:
									teleported = current.Teleported;
									current.Teleported = (byte)(0) != 0;
									if (!((UnitView)(current)).PauseOrFreeze || teleported)
									{
										num = 15;
										continue;
									}
									break;
								case 11:
									if (current.SyncTick >= 0)
									{
										num = 9;
										continue;
									}
									break;
								case 14:
									obj = ((GameObjectComponent)(gameObjectComponent)).GameObject_View;
									goto IL_039e;
								case 5:
									{
										if (enumerator.MoveNext())
										{
											num = 12;
											continue;
										}
										return;
									}
									IL_03ac:
									fP = fP2;
									num = 13;
									continue;
									IL_03ba:
									num2 = num3;
									num = 6;
									continue;
									IL_039e:
									obj2 = obj;
									num = 10;
									continue;
									IL_0325:
									num = 7;
									continue;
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
				num = 0;
			}
		}

		public unsafe static void UpdateTime(this BattleViewWorldComponent self, BattleWorldSnapshot snapshot, FP deltaTime, FP interpolationWindow)
		{
			switch (0)
			{
			default:
			{
				List<UnitView> list = default;
				VGame.Core.Pool.PooledObject<List<UnitView>> pooledObject = VGame.Core.Pool.ListPool<UnitView>.Get(out *(List<UnitView>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = self.Units.Values.GetEnumerator();
						int num;
						try
						{
							while (true)
							{
								IL_0086:
								num = 1;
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
										goto end_IL_0061;
									}
									UnitView current = enumerator.Current;
									list.Add(current);
									goto IL_0086;
									continue;
									end_IL_0061:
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
						num = 4;
						UnitView unitView = default;
						UnitView unitView2 = default;
						int num4 = default;
						Timeline timeline = default;
						int num3 = default;
						int num2 = default;
						while (true)
						{
							switch (num)
							{
							case 10:
								if (!((UnitView)(unitView)).PauseOrFreeze)
								{
									num = 1;
									break;
								}
								goto IL_01ae;
							case 16:
								if (!((UnitView)(unitView2)).PauseOrFreeze)
								{
									num = 13;
									break;
								}
								goto IL_01a2;
							case 5:
							{
								ref BattleWorldUnit reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num4));
								((UnitView)(unitView2)).Pause = ((reference.Pause ? ((byte)1) : ((byte)0))) != 0;
								((UnitView)(unitView2)).Freeze = ((reference.Freeze ? ((byte)1) : ((byte)0))) != 0;
								((UnitView)(unitView2)).FixedTime = (reference.FixedTime);
								goto IL_0200;
							}
							case 12:
							{
								Timeline timeline2 = timeline;
								TraceRt.ViewEnter((1266014904 ^ 0x548C3327));
								((Timeline)(timeline2)).ViewUpdate((deltaTime));
								TraceRt.ViewExit();
								goto IL_01ae;
							}
							case 6:
								if (!((Timeline)(timeline)).isViewPaused)
								{
									num = 12;
									break;
								}
								goto IL_01ae;
							case 3:
								num3 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_02f4;
							case 2:
								if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((((UnitView)(unitView2)).LogicId), out *(int*)((UIntPtr)(&num4))))
								{
									num = 5;
									break;
								}
								goto IL_01a2;
							case 15:
								num = ((num2 < list.Count) ? 9 : 14);
								break;
							case 1:
								timeline = ((UnitView)(unitView)).ActiveTimeline;
								if (timeline != null)
								{
									num = 11;
									break;
								}
								goto IL_01ae;
							case 13:
								BattleViewWorldComponentSystem.AdvanceInterpolatedTime((UnitView)(unitView2), (deltaTime), (interpolationWindow));
								goto IL_01a2;
							case 11:
								if (((Timeline)(timeline)).isViewActive)
								{
									num = 6;
									break;
								}
								goto IL_01ae;
							case 0:
								if (num3 >= list.Count)
								{
									return;
								}
								num = 8;
								break;
							case 14:
								num3 = 0;
								goto IL_02f4;
							case 7:
								num2 += 1;
								goto IL_035f;
							case 9:
								unitView2 = list[num2];
								if (((Entity)(unitView2)).IsDisposed)
								{
									goto IL_01a2;
								}
								if (snapshot != null)
								{
									num = 2;
									break;
								}
								goto IL_0200;
							case 8:
								unitView = list[num3];
								if (!((Entity)(unitView)).IsDisposed)
								{
									num = 10;
									break;
								}
								goto IL_01ae;
							default:
								{
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_035f;
								}
								IL_02f4:
								num = 0;
								break;
								IL_035f:
								num = 15;
								break;
								IL_0200:
								num = 16;
								break;
								IL_01ae:
								num = 3;
								break;
								IL_01a2:
								num = 7;
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static void AdvanceInterpolatedTime(UnitView view, FP deltaTime, FP interpolationWindow)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((deltaTime) <= (FP.Zero))
					{
						return;
					}
					break;
				case 1:
				{
					FP fP = ((UnitView)(view)).FixedTime;
					((UnitView)(view)).InterpolatedTime = (TSMath.Clamp(((((UnitView)(view)).InterpolatedTime) + (deltaTime)), ((fP) - (interpolationWindow)), (fP)));
					return;
				}
				}
				num = 1;
			}
		}
	}
}
