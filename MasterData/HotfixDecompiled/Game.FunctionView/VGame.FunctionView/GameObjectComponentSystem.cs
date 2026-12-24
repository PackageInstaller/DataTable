namespace VGame.FunctionView
{
	[FriendOf(typeof(GameObjectComponent))]
	public static class GameObjectComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_GameObjectComponent_DestroySystem : DestroySystem<GameObjectComponent>
		{
			protected override void Destroy(GameObjectComponent self)
			{
				GameObjectComponentSystem.Destroy((GameObjectComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_GameObjectComponent_int_AwakeSystem : AwakeSystem<GameObjectComponent, int>
		{
			protected override void Awake(GameObjectComponent self, int OwnerID)
			{
				GameObjectComponentSystem.Awake((GameObjectComponent)(self), (OwnerID));
			}
		}

		[EntitySystem]
		private static void Destroy(this GameObjectComponent self)
		{
			((GameObjectComponent)(self)).OnTransformApplied = (System.Action)(null);
			UnityEngine.Object.Destroy((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject));
			UnityEngine.Object.Destroy((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject_View));
			((GameObjectComponent)(self)).GameObject = (GameObject)(null);
			((GameObjectComponent)(self)).GameObject_View = (GameObject)(null);
			((GameObjectComponent)(self)).FixedCamLookRoot = (GameObject)(null);
			((GameObjectComponent)(self)).CamLookRoot = (GameObject)(null);
			((GameObjectComponent)(self)).PBCamLookRoot = (GameObject)(null);
		}

		public static void ReleaseGameObject(this GameObjectComponent self)
		{
			if (self == null)
			{
				return;
			}
			GameObject gameObject = default;
						goto __obf_state_386_default;
			__obf_state_386_2:
				((GameObjectComponent)(self)).OnTransformApplied = (System.Action)(null);
				((GameObjectComponent)(self)).bTransformHeld = (((byte)(0))) != 0;
				((GameObjectComponent)(self)).CharacterController = (CharacterController)(null);
				self._dummys.Clear();
				gameObject = ((GameObjectComponent)(self)).GameObject_View;
				((GameObjectComponent)(self)).GameObject = (GameObject)(null);
				((GameObjectComponent)(self)).GameObject_View = (GameObject)(null);
				((GameObjectComponent)(self)).FixedCamLookRoot = (GameObject)(null);
				((GameObjectComponent)(self)).CamLookRoot = (GameObject)(null);
				((GameObjectComponent)(self)).PBCamLookRoot = (GameObject)(null);
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_386_0;
				}
				return;
			__obf_state_386_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_386_2;
			__obf_state_386_0:
				UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
				return;


		}

		[EntitySystem]
		private static void Awake(this GameObjectComponent self, int OwnerID)
		{
			self.OwnerLogicID = OwnerID;
			((GameObjectComponent)(self)).GameObject_View = (GameObject)(new GameObject(ZString.Format((string)("Unit_{0}"), (OwnerID))));
			UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject_View));
		}

		public static void SetChildObjShowState(this GameObjectComponent self, List<string> paths, bool bShow)
		{
			int num = 0;
			string current2 = default;
			Transform transform2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject) == (UnityEngine.Object)(null))
					{
						break;
					}
					switch (0)
					{
					default:
					{
						Transform transform = ((GameObject)(((GameObjectComponent)(self)).GameObject)).transform;
						List<string>.Enumerator enumerator = paths.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									default:
										current2 = enumerator.Current;
										transform2 = ((Transform)(transform)).Find((string)(current2));
										num = ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null) ? 1 : 3);
										continue;
									case 3:
										((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).Active(((bShow ? ((byte)1) : ((byte)0))) != 0);
										break;
									case 1:
										Log.Error((string)(ZString.Format((string)("gameObject未找到: {0}"), (string)(current2))));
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
				case 1:
				{
					List<string>.Enumerator enumerator = paths.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							string current = enumerator.Current;
							self.childObjShowState[current] = bShow;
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

		public static void ApplyChildObjShowState(this GameObjectComponent self)
		{
			int num = 0;
			Transform transform2 = default;
			bool value = default;
			string key = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					Transform transform = ((GameObject)(((GameObjectComponent)(self)).GameObject)).transform;
					Dictionary<string, bool>.Enumerator enumerator = self.childObjShowState.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ec:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).activeSelf != value)
									{
										num = 4;
										continue;
									}
									break;
								case 4:
									((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).Active(((value ? ((byte)1) : ((byte)0))) != 0);
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0070;
								case 1:
									Log.Error((string)(ZString.Format((string)("gameObject未找到: {0}"), (string)(key))));
									break;
								default:
								{
									KeyValuePair<string, bool> current = enumerator.Current;
									key = current.Key;
									value = current.Value;
									transform2 = ((Transform)(transform)).Find((string)(key));
									num = ((!(UnityEngine.Object)(transform2) == (UnityEngine.Object)(null)) ? 3 : 1);
									continue;
								}
								}
								goto IL_00ec;
								continue;
								end_IL_0070:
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
					self.childObjShowState.Clear();
					return;
				}
				}
				num = 1;
			}
		}

		public static void AddChildTransform(this GameObjectComponent self, Entity child, bool worldPositionStays, string dummyName = "")
		{
			Transform transform = default;
			Transform transform2 = default;
						goto __obf_state_387_default;
			__obf_state_387_1:
				((Transform)(((GameObject)(((GameObjectComponent)(((Entity)(child)).GetComponent<GameObjectComponent>())).GameObject)).transform)).SetParent((Transform)(transform), ((worldPositionStays ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_387_3:
				transform2 = null;
				transform = ((GameObject)(((GameObjectComponent)(self)).GameObject)).transform;
				transform2 = GameObjectComponentSystem.SearchDummy((Transform)(transform), (string)(dummyName));
				if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_387_2;
				}
				goto IL_00ab;
			__obf_state_387_default:
				if (!string.IsNullOrEmpty(dummyName))
				{
					goto __obf_state_387_3;
				}
				return;
			__obf_state_387_2:
				{
					transform = ((UnityEngine.Component)(transform2)).transform;
					goto IL_00ab;
				}
			IL_00ab:
				goto __obf_state_387_1;


		}

		private static Transform SearchDummy(Transform root, string name)
		{
			int num2 = default;
			Transform transform = default;
						goto __obf_state_388_default;
			__obf_state_388_1:
				num2 += 1;
				goto IL_0022;
			__obf_state_388_3:
				transform = ((Transform)(root)).GetChild((num2));
				if (!(((UnityEngine.Object)(transform)).name == name))
				{
					goto __obf_state_388_0;
				}
				return transform;
			__obf_state_388_default:
				num2 = 0;
				goto IL_0022;
			__obf_state_388_0:
				{
					Transform transform2 = GameObjectComponentSystem.SearchDummy((Transform)(transform), (string)(name));
					if (!(UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						goto __obf_state_388_1;
					}
					return transform2;
				}
			__obf_state_388_2:
				{
					if (num2 < ((Transform)(root)).childCount)
					{
						goto __obf_state_388_3;
					}
					return null;
				}
			IL_0022:
				goto __obf_state_388_2;


		}

		public static bool IsLogicActive(this GameObjectComponent self, bool bActive)
		{
			int num = 0;
			BattleWorldUnit battleWorldUnit = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 2:
					battleWorldUnit = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
					num = ((battleWorldUnit.bLogicActive == bActive) ? 3 : 5);
					continue;
				case 3:
					return battleWorldUnit.bSetLogicActive;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((self.OwnerLogicID));
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 1);
					continue;
				case 5:
					return (byte)(0) != 0;
				}
				Scene scene = ((Entity)(self)).CurrentScene();
				TraceRt.ViewEnter((ExprUtility.Xor((2082917598), (1916061835))));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				num = ((battleWorldSnapshot != null) ? 6 : 4);
			}
		}

		public static Vector3 GetPosition(this GameObjectComponent self)
		{
			return self.pos;
		}

		public static bool IsNeedSyncExternalTransform(this GameObjectComponent self)
		{
			IPauseState pauseState = default;
						goto __obf_state_389_default;
			__obf_state_389_0:
				if (!((IPauseState)(pauseState)).PauseOrFreeze)
				{
					goto IL_004b;
				}
				goto __obf_state_389_3;
			__obf_state_389_default:
				pauseState = ((Entity)(self)).Parent as IPauseState;
				if (pauseState != null)
				{
					goto __obf_state_389_0;
				}
				goto IL_004b;
			__obf_state_389_2:
				return (((GameObjectComponent)(self)).bTransformHeld ? 1 : 0) == 0;
			__obf_state_389_3:
				{
					return (byte)(1) != 0;
				}
			IL_004b:
				goto __obf_state_389_2;


		}

		public static void SetPosition(this GameObjectComponent self, Vector3 pos)
		{
			self.pos = pos;
			self.bSetPos = (byte)(1) != 0;
			((GameObjectComponent)(self)).ApplyPosition();
		}

		public static void ApplyPosition(this GameObjectComponent self)
		{
			int num = 0;
			System.Action action2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action2();
					return;
				case 4:
					((Transform)(((GameObject)(((GameObjectComponent)(self)).GameObject_View)).transform)).position = (self.pos);
					if (((GameObjectComponent)(self)).IsNeedSyncExternalTransform())
					{
						num = 3;
						break;
					}
					return;
				default:
					if ((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject_View) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 3:
				{
					System.Action action = ((GameObjectComponent)(self)).OnTransformApplied;
					if (action == null)
					{
						action2 = action;
						num = 1;
					}
					else
					{
						action2 = action;
						num = 2;
					}
					break;
				}
				}
			}
		}

		public static Quaternion GetRotation(this GameObjectComponent self)
		{
			return self.rot;
		}

		public static void SetRotation(this GameObjectComponent self, Quaternion rot)
		{
			self.rot = rot;
			self.bSetRot = (byte)(1) != 0;
			((GameObjectComponent)(self)).ApplyRotation();
		}

		public static void ApplyRotation(this GameObjectComponent self)
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Transform)(((GameObject)(((GameObjectComponent)(self)).GameObject_View)).transform)).rotation = (self.rot);
					if (((GameObjectComponent)(self)).IsNeedSyncExternalTransform())
					{
						num = 0;
						break;
					}
					return;
				default:
					if ((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject_View) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 2:
					return;
				case 0:
				{
					System.Action action2 = ((GameObjectComponent)(self)).OnTransformApplied;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 4;
					}
					break;
				}
				case 4:
					action();
					return;
				}
			}
		}

		public static void SetScale(this GameObjectComponent self, Vector3 scale)
		{
			self.scale = scale;
			self.bSetScale = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((GameObjectComponent)(self)).ApplyScale();
		}

		public static void ApplyScale(this GameObjectComponent self)
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject_View) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 3:
					((Transform)(((GameObject)(((GameObjectComponent)(self)).GameObject_View)).transform)).localScale = (self.scale);
					if (((GameObjectComponent)(self)).IsNeedSyncExternalTransform())
					{
						num = 1;
						break;
					}
					return;
				case 0:
					return;
				case 1:
				{
					System.Action action2 = ((GameObjectComponent)(self)).OnTransformApplied;
					if (action2 == null)
					{
						action = action2;
						num = 0;
					}
					else
					{
						action = action2;
						num = 4;
					}
					break;
				}
				case 4:
					action();
					return;
				}
			}
		}

		public static void SetParent(this GameObjectComponent self, Transform Parent)
		{
			((Transform)(((GameObject)(((GameObjectComponent)(self)).GameObject_View)).transform)).SetParent((Transform)(Parent));
		}

		public unsafe static void SetGameObject(this GameObjectComponent self, GameObject gameObject)
		{
			int num = 7;
			TSVector tSVector2 = default;
			ITransform transform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObjectComponent)(self)).ApplyLogicActive();
					num = ((!self.bSetPos) ? 2 : 10);
					break;
				case 12:
					((GameObjectComponent)(self)).ApplyRotation();
					goto IL_0238;
				case 9:
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (new Vector3(((FP*)((nint)(&tSVector2.x)))->AsFloat(), ((FP*)((nint)(&tSVector2.y)))->AsFloat(), ((FP*)((nint)(&tSVector2.z)))->AsFloat()));
					goto IL_01e5;
				case 11:
					num = ((!self.bSetScale) ? 8 : 0);
					break;
				default:
					((GameObjectComponent)(self)).bSetGameObject = (((byte)(1))) != 0;
					((GameObjectComponent)(self)).GameObject = (GameObject)(gameObject);
					((Transform)(((GameObject)(((GameObjectComponent)(self)).GameObject)).transform)).SetParent((Transform)(((GameObject)(((GameObjectComponent)(self)).GameObject_View)).transform));
					((GameObjectComponent)(self)).CharacterController = (CharacterController)(((GameObject)(gameObject)).GetComponent<CharacterController>());
					transform = ((Entity)(self)).Parent as ITransform;
					if (transform != null)
					{
						num = 5;
						break;
					}
					goto IL_01e5;
				case 8:
					((GameObjectComponent)(self)).SetScale((((Transform)(((GameObject)(gameObject)).transform)).localScale));
					goto IL_01d9;
				case 0:
					((GameObjectComponent)(self)).ApplyScale();
					goto IL_01d9;
				case 10:
					((GameObjectComponent)(self)).ApplyPosition();
					goto IL_01c0;
				case 2:
					((GameObjectComponent)(self)).SetPosition((((Transform)(((GameObject)(gameObject)).transform)).position));
					goto IL_01c0;
				case 3:
					num = ((!self.bSetRot) ? 4 : 12);
					break;
				case 5:
				{
					TSVector tSVector = ((ITransform)(transform)).Position;
					TSQuaternion tSQuaternion = ((ITransform)(transform)).Rotation;
					tSVector2 = ((ITransform)(transform)).LocalScale;
					((Transform)(((GameObject)(gameObject)).transform)).position = (new Vector3(((FP*)((nint)(&tSVector.x)))->AsFloat(), ((FP*)((nint)(&tSVector.y)))->AsFloat(), ((FP*)((nint)(&tSVector.z)))->AsFloat()));
					((Transform)(((GameObject)(gameObject)).transform)).rotation = (new Quaternion(((FP*)((nint)(&tSQuaternion.x)))->AsFloat(), ((FP*)((nint)(&tSQuaternion.y)))->AsFloat(), ((FP*)((nint)(&tSQuaternion.z)))->AsFloat(), ((FP*)((nint)(&tSQuaternion.w)))->AsFloat()));
					if ((tSVector2) != (TSVector.zero))
					{
						num = 9;
						break;
					}
					goto IL_01e5;
				}
				case 4:
					((GameObjectComponent)(self)).SetRotation((((Transform)(((GameObject)(gameObject)).transform)).rotation));
					goto IL_0238;
				case 6:
					{
						((GameObjectComponent)(self)).ApplyChildObjShowState();
						return;
					}
					IL_01e5:
					num = 1;
					break;
					IL_01c0:
					num = 3;
					break;
					IL_01d9:
					num = 6;
					break;
					IL_0238:
					num = 11;
					break;
				}
			}
		}

		public static void AfterGameObjectCreateFinish(this GameObjectComponent self)
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(((Entity)(self)).Parent)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		public unsafe static void ApplyLogicActive(this GameObjectComponent self)
		{
			bool flag = default;
						goto __obf_state_390_default;
			__obf_state_390_3:
				((GameObject)(((GameObjectComponent)(self)).GameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_390_default:
				if ((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_390_0;
			__obf_state_390_2:
				if (((GameObject)(((GameObjectComponent)(self)).GameObject)).activeSelf != flag)
				{
					goto __obf_state_390_3;
				}
				return;
			__obf_state_390_0:
				if (!GameObjectComponentSystem.TryGetLogicActive((GameObjectComponent)(self), out *(bool*)((UIntPtr)(&flag))))
				{
					return;
				}
				goto __obf_state_390_2;


		}

		private unsafe static bool TryGetLogicActive(this GameObjectComponent self, out bool active)
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
						goto __obf_state_391_default;
			__obf_state_391_1:
				return (byte)(0) != 0;
			__obf_state_391_default:
				{
					active = (byte)(0) != 0;
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((2496815));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_391_2;
					}
					goto IL_001e;
				}
			__obf_state_391_2:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((self.OwnerLogicID), out *(int*)((UIntPtr)(&num2))))
				{
					goto __obf_state_391_0;
				}
				goto IL_001e;
			__obf_state_391_0:
				{
					BattleWorldUnit battleWorldUnit = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
					active = battleWorldUnit.bLogicActive;
					return battleWorldUnit.bSetLogicActive;
				}
			IL_001e:
				goto __obf_state_391_1;


		}

		public static void ApplyViewActive(this GameObjectComponent self, bool bActive)
		{
						goto __obf_state_392_default;
			__obf_state_392_default:
				if ((UnityEngine.Object)(((GameObjectComponent)(self)).GameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_392_2;
			__obf_state_392_2:
				if (((GameObject)(((GameObjectComponent)(self)).GameObject)).activeSelf != bActive)
				{
					goto __obf_state_392_1;
				}
				return;
			__obf_state_392_1:
				((GameObject)(((GameObjectComponent)(self)).GameObject)).SetActive(((bActive ? ((byte)1) : ((byte)0))) != 0);
				return;


		}
	}
}
