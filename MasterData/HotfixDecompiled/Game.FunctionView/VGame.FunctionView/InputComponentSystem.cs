namespace VGame.FunctionView
{
	[FriendOf(typeof(InputComponent))]
	public static class InputComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_InputComponent_AwakeSystem : AwakeSystem<InputComponent>
		{
			protected override void Awake(InputComponent self)
			{
				InputComponentSystem.Awake((InputComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_InputComponent_DestroySystem : DestroySystem<InputComponent>
		{
			protected override void Destroy(InputComponent self)
			{
				InputComponentSystem.Destroy((InputComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_InputComponent_UpdateSystem : UpdateSystem<InputComponent>
		{
			protected override void Update(InputComponent self)
			{
				InputComponentSystem.Update((InputComponent)(self));
			}
		}

		private static string SkillInputFilePath => GameCfgFileSystem.SourcePath((string)(UnityEngine.Application.dataPath), (string)(GameCfgPath.Input((string)("SkillInput.json"))));

		[EntitySystem]
		private static void Awake(this InputComponent self)
		{
			int num = 3;
			string text2 = default;
			System.Action action = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					((GameObject)(((UnityEngine.Component)(self._playerInput)).gameObject)).AddComponent<Rumbler>();
					goto IL_0337;
				case 4:
					self.InputSystem = new VGameInputSystem(((Entity)(self)).ClientScene());
					((VGameInputSystem)(self.InputSystem)).Create((List<List<int>>)(self.CombineButtons));
					UIController.RegistEvent((InputComponent)(self));
					((InputComponent)(self)).DeactivateUI((((byte)(1))) != 0);
					self.OperateTypeHandler[ExprUtility.Multiply((-1691519837), (0))] = self.OnDefaultInputUpdate;
					num = (Index.Define.IsEditor ? 1 : 5);
					break;
				case 5:
					self.skillInputConf = default;
					self.skillInputConf.vkeyDic = new Dictionary<string, skillKeyInputConf>();
					self.skillInputConf.camDic = new Dictionary<string, CameraInputConf>();
					goto IL_0054;
				case 9:
					self.skillInputConf.camDic = new Dictionary<string, CameraInputConf>();
					goto IL_0054;
				case 2:
				{
					string text = text2;
					TraceRt.ViewEnter((464441712));
					SkillInputConf skillInputConf = JSONSerializer.Deserialize<SkillInputConf>((string)(text));
					TraceRt.ViewExit();
					self.skillInputConf = skillInputConf;
					goto IL_005c;
				}
				case 8:
					num = 4;
					break;
				case 14:
					if (self.skillInputConf.vkeyDic == null)
					{
						num = 7;
						break;
					}
					goto IL_0278;
				case 12:
					action();
					goto case 8;
				case 10:
				{
					((InputComponent)(self)).IsUI = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((UnityEngine.EventSystems.EventSystem)(UnityEngine.EventSystems.EventSystem.current)).sendNavigationEvents = (((byte)(0))) != 0;
					System.Action controlChange = self.ControlChange;
					if (controlChange == null)
					{
						action = controlChange;
						num = 8;
					}
					else
					{
						action = controlChange;
						num = 12;
					}
					break;
				}
				case 13:
					text2 = (string)obj;
					self.skillInputConf = default;
					if (!string.IsNullOrEmpty(text2))
					{
						num = 2;
						break;
					}
					goto IL_005c;
				case 1:
				{
					string path = InputComponentSystem.SkillInputFilePath;
					obj = (File.Exists(path) ? File.ReadAllText(path) : null);
					num = 13;
					break;
				}
				default:
					InputComponent.Instance = self;
					self._playerInput = ((UnityEngine.Component)(((GlobalComponent)(GlobalComponent.Instance)).Global)).GetComponent<PlayerInput>();
					((PlayerInput)(self._playerInput)).onActionTriggered += (Action<InputAction.CallbackContext>)(new Action<InputAction.CallbackContext>(self.PlayerInputOnActionTriggered));
					((PlayerInput)(self._playerInput)).onControlsChanged += (Action<PlayerInput>)(new Action<PlayerInput>(self.HandleControlChange));
					if ((UnityEngine.Object)(((UnityEngine.Component)(self._playerInput)).GetComponent<Rumbler>()) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0337;
				case 6:
					if (self.skillInputConf.camDic == null)
					{
						num = 9;
						break;
					}
					goto IL_0054;
				case 7:
					self.skillInputConf.vkeyDic = new Dictionary<string, skillKeyInputConf>();
					goto IL_0278;
				case 0:
					{
						InputComponentSystem.RegisterKeyListen((InputComponent)(self));
						return;
					}
					IL_005c:
					num = 14;
					break;
					IL_0054:
					num = 0;
					break;
					IL_0337:
					num = 10;
					break;
					IL_0278:
					num = 6;
					break;
				}
			}
		}

		[EntitySystem]
		private static void Destroy(this InputComponent self)
		{
			InputComponentSystem.UnregisterKeyListen((InputComponent)(self));
			((VGameInputSystem)(self.InputSystem)).Reset();
			((VGameInputSystem)(self.InputSystem)).Clear();
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_InputVKey>)(new Action<Evt_InputVKey>(self.OnInputVKey)));
			self._playerInput = ((UnityEngine.Component)(((GlobalComponent)(GlobalComponent.Instance)).Global)).GetComponent<PlayerInput>();
			((PlayerInput)(self._playerInput)).onActionTriggered -= (Action<InputAction.CallbackContext>)(new Action<InputAction.CallbackContext>(self.PlayerInputOnActionTriggered));
			((PlayerInput)(self._playerInput)).onControlsChanged -= (Action<PlayerInput>)(new Action<PlayerInput>(self.HandleControlChange));
		}

		[EntitySystem]
		private static void Update(this InputComponent self)
		{
			int num = 2;
			Action<int> value2 = default;
			int num2 = default;
			List<LongPressInfo> value = default;
			Action<int> action = default;
			int key = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (self.OperateTypeHandler.TryGetValue((int)self.CurrentOperateInfo.OperateType, out value2))
					{
						num = 1;
						break;
					}
					goto IL_0020;
				default:
					InputComponentSystem.SyncManualInputTarget((InputComponent)(self));
					((InputComponent)(self)).RawMove = (self.move);
					((InputComponent)(self)).RawJump = ((self.jump ? ((byte)1) : ((byte)0))) != 0;
					((InputComponent)(self)).RawSprint = ((self.sprint ? ((byte)1) : ((byte)0))) != 0;
					if (self.CurrentOperateInfo.OperateTeamId != 0)
					{
						num = 3;
						break;
					}
					goto IL_0020;
				case 1:
					value2(self.CurrentOperateInfo.OperateTeamId);
					goto IL_0020;
				case 0:
					{
						Dictionary<int, List<LongPressInfo>>.Enumerator enumerator = self.InputSystem.LongPressInfos.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 7:
										num2 = ExprUtility.Add((num2), (1));
										goto IL_01db;
									case 2:
									{
										value[num2].press = (byte)(0) != 0;
										value[num2].time = 1913848805;
										Action<int> callback = value[num2].callback;
										if (callback == null)
										{
											action = callback;
											num = 3;
										}
										else
										{
											action = callback;
											num = 5;
										}
										continue;
									}
									case 0:
										value[num2].time += Time.deltaTime;
										if (value[num2].time >= value[num2].totalTime)
										{
											num = 2;
											continue;
										}
										goto case 3;
									case 4:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									default:
									{
										KeyValuePair<int, List<LongPressInfo>> current = enumerator.Current;
										key = current.Key;
										value = current.Value;
										num2 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_01db;
									}
									case 8:
										if (value[num2].press)
										{
											num = 0;
											continue;
										}
										goto case 3;
									case 5:
										action(key);
										goto case 3;
									case 6:
										break;
									case 3:
										{
											num = 7;
											continue;
										}
										IL_01db:
										num = 6;
										continue;
									}
									if (num2 < value.Count)
									{
										num = 8;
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
					IL_0020:
					num = 0;
					break;
				}
			}
		}

		private static void SyncManualInputTarget(this InputComponent self)
		{
			int num = 0;
			int num3 = default;
			int num7 = default;
			int num2 = default;
			Scene scene2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num5 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				int num6;
				int num4;
				switch (num)
				{
				case 12:
					num3 = num7;
					if (self.PlayerInputTeamId == num2)
					{
						num = 7;
						break;
					}
					goto IL_0116;
				default:
					scene2 = ((Scene)(((Entity)(self)).DomainScene())).CurrentScene();
					if (scene2 != null)
					{
						num = 10;
						break;
					}
					obj = null;
					goto IL_01c2;
				case 2:
					num = (((BattleWorldSnapshot)(battleWorldSnapshot)).ManualInput ? 8 : 13);
					break;
				case 6:
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).OpponentTeamId;
					goto IL_01de;
				case 3:
					num2 = num5;
					num = (((BattleWorldSnapshot)(battleWorldSnapshot)).ManualInput ? 6 : 9);
					break;
				case 9:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01de;
				case 11:
					if (self.CurrentOperateInfo.OperateTeamId == num2)
					{
						return;
					}
					goto IL_0116;
				case 8:
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					goto IL_01d0;
				case 13:
					num4 = 0;
					goto IL_01d0;
				case 7:
					if (self.EnemyInputTeamId == num3)
					{
						num = 11;
						break;
					}
					goto IL_0116;
				case 4:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount != 0)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					battleWorldSnapshot = (BattleWorldSnapshot)obj2;
					if (battleWorldSnapshot != null)
					{
						num = 4;
						break;
					}
					return;
				case 10:
				{
					Scene scene = scene2;
					TraceRt.ViewEnter((455158777));
					obj = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					goto IL_01c2;
				}
				case 5:
					{
						self.PlayerInputTeamId = num2;
						self.EnemyInputTeamId = num3;
						((InputComponent)(self)).ChangeOperateTarget((num2), (EPlayerInputOperateType)(0));
						return;
					}
					IL_0116:
					num = 5;
					break;
					IL_01c2:
					obj2 = obj;
					num = 1;
					break;
					IL_01d0:
					num5 = num4;
					num = 3;
					break;
					IL_01de:
					num7 = num6;
					num = 12;
					break;
				}
			}
		}

		public static void ChangeOperateTarget(this InputComponent self, int teamId, EPlayerInputOperateType operateType)
		{
			self.CurrentOperateInfo = new InputComponent.SOperateInfo
			{
				OperateTeamId = teamId,
				OperateType = operateType
			};
		}

		public unsafe static void OnDefaultInputUpdate(this InputComponent self, int teamId)
		{
			CameraComponent cameraComponent = default;
			Vector3 vector = default;
			float num3 = default;
			Transform transform = default;
						goto __obf_state_356_default;
			__obf_state_356_default:
				cameraComponent = ((Entity)(((Scene)(((Entity)(self)).DomainScene())).CurrentScene())).GetComponent<CameraComponent>();
				if (cameraComponent != null)
				{
					goto __obf_state_356_1;
				}
				goto IL_00f0;
			__obf_state_356_0:
				{
					Vector3 vector3 = new Vector3(self.move.x, 1913848805, self.move.y);
					vector = ((Vector3*)((nint)(&vector3)))->normalized;
					num3 = 1913848805;
					transform = ((CameraComponent)(cameraComponent)).GetCameraTrans();
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_356_2;
					}
					goto IL_0055;
				}
			__obf_state_356_2:
				num3 = ((Transform)(transform)).eulerAngles.y;
				goto IL_0055;
			__obf_state_356_1:
				((CameraComponent)(cameraComponent)).UpdateInput((InputComponent)(self));
				((CameraComponent)(cameraComponent)).UpdateCamera();
				goto IL_00f0;
			__obf_state_356_3:
				{
					float num2 = ExprUtility.Multiply((Mathf.Atan2((vector.x), (vector.z))), (1645713056)) + num3;
					Vector3 vector2 = (Quaternion.Euler((1913848805), (num2), (1913848805))) * (Vector3.forward);
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_InputVKey
					{
						TeamId = teamId,
						key = (EInputKey)18,
						vector = ((vector2) * (((Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.move)))->magnitude)).ToTSVector()
					}));
					return;
				}
			IL_00f0:
				goto __obf_state_356_0;
			IL_0055:
				goto __obf_state_356_3;


		}

		public static void RegisterInput(this InputComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_InputVKey>)(new Action<Evt_InputVKey>(self.OnInputVKey)), (((byte)(0))) != 0);
		}

		private unsafe static void OnInputVKey(this InputComponent self, Evt_InputVKey evt)
		{
			int num = 2;
			Scene scene2 = default;
			while (true)
			{
				BattleDirectInput battleDirectInput;
				switch (num)
				{
				case 1:
					num = ((evt.key == (EInputKey)18) ? 3 : 5);
					break;
				case 4:
					scene2 = ((Scene)(((Entity)(self)).DomainScene())).CurrentScene();
					if (scene2 == null)
					{
						return;
					}
					num = 0;
					break;
				default:
					if (evt.TeamId == 0)
					{
						return;
					}
					num = 4;
					break;
				case 3:
				{
					Scene scene3 = scene2;
					battleDirectInput = new BattleDirectInput
					{
						Kind = (EBattleDirectInputKind)5,
						TeamId = evt.TeamId,
						Key = (EInputKey)18,
						Vector = evt.vector
					};
					TraceRt.ViewEnter((ExprUtility.Add((390881421), (-200020915))));
					BattleDirectInputSystem.Post((Entity)(scene3), in *(BattleDirectInput*)((UIntPtr)(&battleDirectInput)));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					if (((Entity)(scene2)).IsRecordReplay())
					{
						return;
					}
					num = 1;
					break;
				case 5:
				{
					Scene scene = scene2;
					battleDirectInput = new BattleDirectInput
					{
						Kind = (EBattleDirectInputKind)(4),
						TeamId = evt.TeamId,
						Key = evt.key,
						Value = ((byte)(1) != 0),
						Tap = ((byte)(1) != 0),
						ExtraInfo = evt.extraInfo
					};
					TraceRt.ViewEnter((103215028));
					BattleDirectInputSystem.Post((Entity)(scene), in *(BattleDirectInput*)((UIntPtr)(&battleDirectInput)));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private static void RegisterKeyListen(this InputComponent self)
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_357_default;
			__obf_state_357_default:
				if (!self.keyListenRegistered)
				{
					goto __obf_state_357_1;
				}
				return;
			__obf_state_357_1:
				eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_357_2;
				}
				return;
			__obf_state_357_2:
				self.onTap = self.OnPlayerTap;
				self.onBeginHold = self.OnPlayerBeginHold;
				self.onEndHold = self.OnPlayerEndHold;
				self.onAllMemberTap = self.OnAllMemberTap;
				self.onEnemyTap = self.OnEnemyTap;
				self.onEnemyBeginHold = self.OnEnemyBeginHold;
				self.onEnemyEndHold = self.OnEnemyEndHold;
				self.keyListenRegistered = (byte)(1) != 0;
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnTap>)(self.onTap), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnBeginHold>)(self.onBeginHold), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnEndHold>)(self.onEndHold), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnAllTeamMemberTap>)(self.onAllMemberTap), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnEnemyTap>)(self.onEnemyTap), (((byte)(0))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnEnemyBeginHold>)(self.onEnemyBeginHold), (((byte)(0))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnEnemyEndHold>)(self.onEnemyEndHold), (((byte)(0))) != 0);
				return;


		}

		private static void UnregisterKeyListen(this InputComponent self)
		{
			int num = 5;
			EventDispatcherComponent eventDispatcherComponent = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = null;
					goto IL_0159;
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnTap>)(self.onTap));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnBeginHold>)(self.onBeginHold));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnEndHold>)(self.onEndHold));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnAllTeamMemberTap>)(self.onAllMemberTap));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnEnemyTap>)(self.onEnemyTap));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnEnemyBeginHold>)(self.onEnemyBeginHold));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnEnemyEndHold>)(self.onEnemyEndHold));
					goto IL_00dc;
				case 4:
				{
					self.keyListenRegistered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					break;
				}
				case 0:
					obj2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_0159;
				case 7:
					eventDispatcherComponent = (EventDispatcherComponent)obj;
					if (eventDispatcherComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_00dc;
				case 6:
					if (!((Entity)(eventDispatcherComponent)).IsDisposed)
					{
						num = 3;
						break;
					}
					goto IL_00dc;
				default:
					if (self.keyListenRegistered)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					{
						self.onTap = null;
						self.onBeginHold = null;
						self.onEndHold = null;
						self.onAllMemberTap = null;
						self.onEnemyTap = null;
						self.onEnemyBeginHold = null;
						self.onEnemyEndHold = null;
						self.PlayerInputTeamId = ExprUtility.Multiply((-1691519837), (0));
						self.EnemyInputTeamId = 0;
						return;
					}
					IL_0159:
					obj = obj2;
					num = 7;
					break;
					IL_00dc:
					num = 2;
					break;
				}
			}
		}

		private static void OnPlayerTap(this InputComponent self, Evt_OnTap evt)
		{
			InputComponentSystem.PostDirect((InputComponent)(self), (self.PlayerInputTeamId), (EBattleDirectInputKind)(((byte)ExprUtility.Add((2018297415), (-2018297411)))), (evt.Key), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0, (evt.ExtraInfo));
		}

		private static void OnAllMemberTap(this InputComponent self, Evt_OnAllTeamMemberTap evt)
		{
			InputComponentSystem.PostDirect((InputComponent)(self), (self.PlayerInputTeamId), (EBattleDirectInputKind)(((byte)3)), (evt.Key), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0));
		}

		private static void OnPlayerBeginHold(this InputComponent self, Evt_OnBeginHold evt)
		{
			InputComponentSystem.PostDirect((InputComponent)(self), (self.PlayerInputTeamId), (EBattleDirectInputKind)(((byte)(1))), (evt.Key), (((byte)(0))) != 0, (((byte)(0))) != 0, (0));
		}

		private static void OnPlayerEndHold(this InputComponent self, Evt_OnEndHold evt)
		{
			InputComponentSystem.PostDirect((InputComponent)(self), (self.PlayerInputTeamId), (EBattleDirectInputKind)(((byte)2)), (evt.Key), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0));
		}

		private static void OnEnemyTap(this InputComponent self, Evt_OnEnemyTap evt)
		{
			InputComponentSystem.PostDirect((InputComponent)(self), (self.EnemyInputTeamId), (EBattleDirectInputKind)(((byte)(0))), (evt.Key), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))));
		}

		private static void OnEnemyBeginHold(this InputComponent self, Evt_OnEnemyBeginHold evt)
		{
			InputComponentSystem.PostDirect((InputComponent)(self), (self.EnemyInputTeamId), (EBattleDirectInputKind)(((byte)(1))), (evt.Key), (((byte)(0))) != 0, (((byte)(0))) != 0, (0));
		}

		private static void OnEnemyEndHold(this InputComponent self, Evt_OnEnemyEndHold evt)
		{
			InputComponentSystem.PostDirect((InputComponent)(self), (self.EnemyInputTeamId), (EBattleDirectInputKind)(((byte)2)), (evt.Key), (((byte)(0))) != 0, (((byte)(0))) != 0, (0));
		}

		private unsafe static void PostDirect(this InputComponent self, int teamId, EBattleDirectInputKind kind, int key, bool value = false, bool tap = false, int extraInfo = 0)
		{
			if (teamId == 0)
			{
				return;
			}
			Scene scene2 = default;
						goto __obf_state_358_default;
			__obf_state_358_1:
				if (!((Entity)(scene2)).IsRecordReplay())
				{
					goto __obf_state_358_0;
				}
				return;
			__obf_state_358_default:
				scene2 = ((Scene)(((Entity)(self)).DomainScene())).CurrentScene();
				if (scene2 == null)
				{
					return;
				}
				goto __obf_state_358_1;
			__obf_state_358_0:
				{
					Scene scene = scene2;
					BattleDirectInput battleDirectInput = new BattleDirectInput
					{
						Kind = kind,
						TeamId = teamId,
						Key = (EInputKey)key,
						Value = value,
						Tap = tap,
						ExtraInfo = extraInfo
					};
					TraceRt.ViewEnter((ExprUtility.Multiply((-2020288799), (-1766186873))));
					BattleDirectInputSystem.Post((Entity)(scene), in *(BattleDirectInput*)((UIntPtr)(&battleDirectInput)));
					TraceRt.ViewExit();
					return;
				}


		}

		public static void HandleControlChange(this InputComponent self, PlayerInput obj)
		{
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action();
					return;
				}
				System.Action controlChange = self.ControlChange;
				if (controlChange == null)
				{
					action = controlChange;
					num = 0;
				}
				else
				{
					action = controlChange;
					num = 1;
				}
			}
		}

		public static void PlayerInputOnActionTriggered(this InputComponent self, InputAction.CallbackContext ctx)
		{
			int num;
			try
			{
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						((InputComponent)(self)).HandleAction_UI((ctx));
						goto end_IL_0006;
					case 3:
						((InputComponent)(self)).HandleAction_Player((ctx));
						goto end_IL_0006;
					case 0:
						self.processing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						num = ((!((InputComponent)(self)).IsUI) ? 3 : 2);
						continue;
					}
					if (self.processing)
					{
						return;
					}
					num = 0;
					continue;
					end_IL_0006:
					break;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					UnityEngine.Debug.LogException((Exception)(ex));
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					self.processing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					break;
				}
			}
			if (self == null)
			{
				return;
			}
			num = 2;
						goto __obf_state_359_default;
			__obf_state_359_default:
				if (((InputComponent)(self)).IsUI)
				{
					return;
				}
				goto __obf_state_359_0;
			__obf_state_359_1:
				((VGameInputSystem)(self.InputSystem)).UpdateInputData((ctx), (Dictionary<string, skillKeyInputConf>)(self.skillInputConf.vkeyDic), (self.skillInputConf.change), (self.skillInputConf.bonusScene), ((self.BlockPlayerInput ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_359_0:
				if (self.InputSystem != null)
				{
					goto __obf_state_359_1;
				}
				return;


		}

		public unsafe static void HandleAction_UI(this InputComponent self, InputAction.CallbackContext context)
		{
			int num = 68;
			string text = default;
			Vector2 vector = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action4 = default;
			uint num2 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action6 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action2 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action8 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action3 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action11 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action9 = default;
			Vector2 vector3 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action12 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action7 = default;
			Vector2 vector2 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action5 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action13 = default;
			Vector2 vector4 = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action10 = default;
			while (true)
			{
				switch (num)
				{
				case 53:
					if (!(text == "Move"))
					{
						return;
					}
					num = 65;
					break;
				case 37:
				{
					vector = ((InputAction.CallbackContext*)((nint)(&context)))->ReadValue<Vector2>();
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput3 = self.OnUIInput;
					if (onUIInput3 == null)
					{
						action4 = onUIInput3;
						num = 45;
					}
					else
					{
						action4 = onUIInput3;
						num = 32;
					}
					break;
				}
				default:
					text = ((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name;
					num2 = <PrivateImplementationDetails>.ComputeStringHash((string)(text));
					num = ((num2 > (uint)(2145456686 ^ 0x3F99F76B)) ? 56 : 12);
					break;
				case 31:
					if (!(text == "Interact3"))
					{
						return;
					}
					num = 36;
					break;
				case 51:
					action6(self, context, 3, 1913848805, 1913848805);
					return;
				case 48:
					if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).WasReleasedThisFrame())
					{
						num = 61;
						break;
					}
					return;
				case 74:
					return;
				case 21:
					num = ((num2 == (uint)1210467524) ? 75 : 63);
					break;
				case 64:
					return;
				case 1:
					action2(self, context, 9, 1913848805, 1913848805);
					return;
				case 24:
					if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).WasReleasedThisFrame())
					{
						num = 34;
						break;
					}
					return;
				case 7:
					action8(self, context, 7, 1913848805, 1913848805);
					return;
				case 42:
				{
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput2 = self.OnUIInput;
					if (onUIInput2 == null)
					{
						action2 = onUIInput2;
						num = 20;
					}
					else
					{
						action2 = onUIInput2;
						num = 1;
					}
					break;
				}
				case 10:
					if (num2 != (uint)ExprUtility.Add((1213241940), (-829345657)))
					{
						return;
					}
					num = 8;
					break;
				case 41:
				{
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput12 = self.OnUIInput;
					if (onUIInput12 == null)
					{
						action3 = onUIInput12;
						num = 0;
					}
					else
					{
						action3 = onUIInput12;
						num = 19;
					}
					break;
				}
				case 33:
					if (!(text == "R1"))
					{
						return;
					}
					num = 17;
					break;
				case 34:
				{
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput8 = self.OnUIInput;
					if (onUIInput8 == null)
					{
						action11 = onUIInput8;
						num = 47;
					}
					else
					{
						action11 = onUIInput8;
						num = 40;
					}
					break;
				}
				case 17:
					if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).WasReleasedThisFrame())
					{
						num = 9;
						break;
					}
					return;
				case 29:
					if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
					{
						num = 22;
						break;
					}
					return;
				case 63:
					num = ((num2 == (uint)(1603179860)) ? 31 : 27);
					break;
				case 50:
					if (!(text == "UIStart"))
					{
						return;
					}
					num = 29;
					break;
				case 35:
					return;
				case 2:
					num = ((num2 == (uint)ExprUtility.Xor((-1840496274), (-1656221205))) ? 66 : 10);
					break;
				case 40:
					action11(self, context, 5, 1913848805, 1913848805);
					return;
				case 36:
					if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).WasReleasedThisFrame())
					{
						num = 42;
						break;
					}
					return;
				case 20:
					return;
				case 45:
					return;
				case 11:
					action9(self, context, 6, 1913848805, 1913848805);
					return;
				case 23:
					return;
				case 9:
				{
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput11 = self.OnUIInput;
					if (onUIInput11 == null)
					{
						action8 = onUIInput11;
						num = 16;
					}
					else
					{
						action8 = onUIInput11;
						num = 7;
					}
					break;
				}
				case 27:
					if (num2 != (uint)1619957479)
					{
						return;
					}
					num = 57;
					break;
				case 0:
					return;
				case 65:
				{
					vector3 = ((InputAction.CallbackContext*)((nint)(&context)))->ReadValue<Vector2>();
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput9 = self.OnUIInput;
					if (onUIInput9 == null)
					{
						action12 = onUIInput9;
						num = 23;
					}
					else
					{
						action12 = onUIInput9;
						num = 4;
					}
					break;
				}
				case 15:
				{
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput6 = self.OnUIInput;
					if (onUIInput6 == null)
					{
						action9 = onUIInput6;
						num = 55;
					}
					else
					{
						action9 = onUIInput6;
						num = 11;
					}
					break;
				}
				case 30:
					action7(self, context, 11, vector2.x, vector2.y);
					return;
				case 69:
					if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).WasReleasedThisFrame())
					{
						num = 41;
						break;
					}
					return;
				case 58:
					num = ((num2 != (uint)(1681839604)) ? 71 : 70);
					break;
				case 49:
					return;
				case 60:
				{
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput4 = self.OnUIInput;
					if (onUIInput4 == null)
					{
						action5 = onUIInput4;
						num = 64;
					}
					else
					{
						action5 = onUIInput4;
						num = 62;
					}
					break;
				}
				case 57:
					if (text == "Interact2")
					{
						num = 48;
						break;
					}
					return;
				case 61:
				{
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput = self.OnUIInput;
					if (onUIInput == null)
					{
						action = onUIInput;
						num = 74;
					}
					else
					{
						action = onUIInput;
						num = 54;
					}
					break;
				}
				case 3:
					num = ((num2 == (uint)(2133600820)) ? 53 : 77);
					break;
				case 62:
					action5(self, context, ExprUtility.Xor((-2097817526), (-2097817525)), 1913848805, 1913848805);
					return;
				case 28:
					if (!(text == "Navigate"))
					{
						return;
					}
					num = 37;
					break;
				case 25:
					action13(self, context, ExprUtility.Xor((-2121671537), (-2121671549)), vector4.x, vector4.y);
					return;
				case 52:
					num = ((num2 == (uint)ExprUtility.Add((-1299414092), (-2094840185))) ? 67 : 26);
					break;
				case 76:
				{
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput13 = self.OnUIInput;
					if (onUIInput13 == null)
					{
						action6 = onUIInput13;
						num = 49;
					}
					else
					{
						action6 = onUIInput13;
						num = 51;
					}
					break;
				}
				case 5:
					if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).WasReleasedThisFrame())
					{
						num = 60;
						break;
					}
					return;
				case 73:
					action10(self, context, 2, 1908845755, 1913848805);
					return;
				case 54:
					action(self, context, 8, 1913848805, 1913848805);
					return;
				case 14:
					if (text == "L1")
					{
						num = 38;
						break;
					}
					return;
				case 4:
					action12(self, context, ExprUtility.Add((-201418147), (201418157)), vector3.x, vector3.y);
					return;
				case 12:
					num = ((num2 <= (uint)(383896283)) ? 44 : 72);
					break;
				case 46:
					num = ((num2 > (uint)(2045844646)) ? 3 : 58);
					break;
				case 13:
				{
					vector4 = ((InputAction.CallbackContext*)((nint)(&context)))->ReadValue<Vector2>();
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput10 = self.OnUIInput;
					if (onUIInput10 == null)
					{
						action13 = onUIInput10;
						num = 59;
					}
					else
					{
						action13 = onUIInput10;
						num = 25;
					}
					break;
				}
				case 67:
					if (text == "Cancel")
					{
						num = 39;
						break;
					}
					return;
				case 22:
				{
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput7 = self.OnUIInput;
					if (onUIInput7 == null)
					{
						action10 = onUIInput7;
						num = 6;
					}
					else
					{
						action10 = onUIInput7;
						num = 73;
					}
					break;
				}
				case 75:
					if (text == "DPad")
					{
						num = 13;
						break;
					}
					return;
				case 16:
					return;
				case 39:
					if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).WasReleasedThisFrame())
					{
						num = 76;
						break;
					}
					return;
				case 77:
					if (num2 == (uint)ExprUtility.Xor((462744738), (-1449745605)))
					{
						num = 50;
						break;
					}
					return;
				case 32:
					action4(self, context, 0, vector.x, vector.y);
					return;
				case 55:
					return;
				case 38:
					if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).WasReleasedThisFrame())
					{
						num = 15;
						break;
					}
					return;
				case 59:
					return;
				case 56:
					num = ((num2 <= (uint)1619957479) ? 21 : 46);
					break;
				case 18:
				{
					vector2 = ((InputAction.CallbackContext*)((nint)(&context)))->ReadValue<Vector2>();
					Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput5 = self.OnUIInput;
					if (onUIInput5 == null)
					{
						action7 = onUIInput5;
						num = 35;
					}
					else
					{
						action7 = onUIInput5;
						num = 30;
					}
					break;
				}
				case 71:
					if (num2 == (uint)(2045844646))
					{
						num = 28;
						break;
					}
					return;
				case 8:
					if (!(text == "L2"))
					{
						return;
					}
					num = 69;
					break;
				case 44:
					num = ((num2 == (uint)ExprUtility.Multiply((1988026191), (-2099239820))) ? 33 : 2);
					break;
				case 70:
					if (!(text == "RightMove"))
					{
						return;
					}
					num = 18;
					break;
				case 19:
					action3(self, context, 4, 1913848805, 1913848805);
					return;
				case 47:
					return;
				case 72:
					num = ((num2 == (uint)400673902) ? 14 : 52);
					break;
				case 26:
					if (num2 != (uint)ExprUtility.Xor((2145456686), (1067054955)))
					{
						return;
					}
					num = 43;
					break;
				case 43:
					if (text == "Submit")
					{
						num = 5;
						break;
					}
					return;
				case 66:
					if (!(text == "R2"))
					{
						return;
					}
					num = 24;
					break;
				case 6:
					return;
				}
			}
		}

		public static void BlockPlayerInput(this InputComponent self, bool block)
		{
			int num;
			if (block)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00be;
			IL_00be:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				self.BlockPlayerInput = block;
				((VGameInputSystem)(self.InputSystem)).ClearHoldingState();
				return;
			}
			self.move = Vector2.zero;
			((InputComponent)(self)).RawMove = (Vector2.zero);
			self.jump = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((InputComponent)(self)).RawJump = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			self.sprint = (byte)(0) != 0;
			((InputComponent)(self)).RawSprint = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			goto IL_00be;
		}

		public unsafe static void HandleAction_Player(this InputComponent self, InputAction.CallbackContext context)
		{
			int num = 98;
			string text = default;
			uint num2 = default;
			CameraComponent cameraComponent = default;
			UnitView current = default;
			CameraComponent cameraComponent2 = default;
			UnitView current2 = default;
			Scene scene = default;
			CameraComponent cameraComponent3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Action<InputComponent, InputAction.CallbackContext, int, float, float> action2 = default;
			Action<InputAction.CallbackContext> action = default;
			while (true)
			{
				UnitView unitView3;
				UnitView unitView4;
				Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator;
				switch (num)
				{
				case 97:
					if (!(text == "Log"))
					{
						goto IL_19ce;
					}
					num = 11;
					goto IL_1711;
				case 83:
					num = ((num2 != (uint)(-1579274275)) ? 91 : 1);
					break;
				case 78:
					if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
					{
						num = 116;
						break;
					}
					return;
				case 54:
					num = ((num2 == (uint)ExprUtility.Add((-1961039494), (1333372695))) ? 0 : 28);
					break;
				case 14:
					num = ((((InputAction.CallbackContext*)((nint)(&context)))->interaction is PressInteraction) ? 20 : 85);
					break;
				case 87:
					if (!(text == "Start"))
					{
						goto IL_19ce;
					}
					num = 9;
					goto IL_1711;
				case 69:
					self.interact = (uint)ExprUtility.Or(((int)self.interact), (8));
					return;
				case 18:
					((InputComponent)(self)).RawJump = (((self.jump = ((InputAction.CallbackContext*)((nint)(&context)))->performed) ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 70:
					self.interact = (uint)ExprUtility.Or(((int)self.interact), (536870912));
					return;
				case 46:
					num = ((num2 != (uint)(1904583910)) ? 79 : 38);
					break;
				case 67:
					num = ((num2 <= (uint)1969630088) ? 46 : 21);
					break;
				case 61:
					if (!(text == "Camera1"))
					{
						goto IL_19ce;
					}
					goto IL_19f6;
				case 53:
					if (((InputAction.CallbackContext*)((nint)(&context)))->duration > 1124146265)
					{
						num = 74;
						break;
					}
					return;
				case 106:
					if (num2 != (uint)-677999656)
					{
						goto IL_19ce;
					}
					num = 24;
					break;
				case 21:
					num = ((num2 == (uint)1986407707) ? 4 : 55);
					break;
				case 52:
					if (((InputAction.CallbackContext*)((nint)(&context)))->duration > 1124146265)
					{
						num = 32;
						break;
					}
					return;
				case 4:
					if (!(text == "Camera7"))
					{
						goto IL_19ce;
					}
					goto IL_19f6;
				case 36:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 26;
						break;
					}
					return;
				case 34:
					num = ((!(((InputAction.CallbackContext*)((nint)(&context)))->interaction is PressInteraction)) ? 56 : 71);
					break;
				case 60:
					if (text == "R1")
					{
						num = 35;
						break;
					}
					goto IL_19ce;
				case 39:
					self.btnState[5] = (self.btnState[5] ? 1 : 0) == 0;
					num = (self.btnState[5] ? 37 : 70);
					break;
				case 101:
					if (num2 == (uint)236909357)
					{
						num = 22;
						break;
					}
					goto IL_19ce;
				case 95:
					self.interact |= (uint)(256);
					return;
				case 33:
					if (!(text == "Camera6"))
					{
						goto IL_19ce;
					}
					goto IL_19f6;
				case 96:
					num = ((num2 > (uint)1871028672) ? 67 : 65);
					break;
				case 79:
					num = ((num2 == (uint)1921361529) ? 6 : 93);
					break;
				case 6:
					if (text == "Ms2")
					{
						num = 9;
						break;
					}
					goto IL_19ce;
				case 30:
					if (text == "CamLockPitch")
					{
						num = 59;
						break;
					}
					goto IL_19ce;
				case 1:
					if (!(text == "Change"))
					{
						goto IL_19ce;
					}
					return;
				case 72:
					if (!(text == "Atk3"))
					{
						goto IL_19ce;
					}
					num = 64;
					break;
				case 27:
					if (!(text == "Camera4"))
					{
						goto IL_19ce;
					}
					goto IL_19f6;
				case 26:
					num = ((((InputAction.CallbackContext*)((nint)(&context)))->interaction is PressInteraction) ? 45 : 66);
					break;
				default:
					if (!self.BlockPlayerInput && self != null && Index.Define.IsEditor)
					{
						num = 82;
						break;
					}
					return;
				case 112:
					num = ((!(((InputAction.CallbackContext*)((nint)(&context)))->interaction is PressInteraction)) ? 107 : 86);
					break;
				case 25:
					self.btnState[2] = (self.btnState[2] ? 1 : 0) == 0;
					num = (self.btnState[2] ? 88 : 108);
					break;
				case 11:
					self.interact = (uint)ExprUtility.Or(((int)self.interact), (2));
					return;
				case 12:
					self.interact |= (uint)512;
					return;
				case 15:
					num = ((num2 == (uint)(2133600820)) ? 104 : 63);
					break;
				case 77:
					if (num2 == (uint)1871028672)
					{
						num = 7;
						break;
					}
					goto IL_19ce;
				case 89:
					self.look = ((InputAction.CallbackContext*)((nint)(&context)))->ReadValue<Vector2>();
					return;
				case 68:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 112;
						break;
					}
					return;
				case 82:
					if (((InputAction.CallbackContext*)((nint)(&context)))->action == null)
					{
						return;
					}
					num = 44;
					break;
				case 108:
					self.interact |= (uint)ExprUtility.Xor((-188772189), (-188771165));
					return;
				case 86:
					self.btnState[ExprUtility.Xor((-2097817526), (-2097817525))] = (self.btnState[1] ? 1 : 0) == 0;
					num = (self.btnState[1] ? 100 : 12);
					break;
				case 105:
					if (!(text == "Camera5"))
					{
						goto IL_19ce;
					}
					goto IL_19f6;
				case 44:
					text = ((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name;
					num2 = <PrivateImplementationDetails>.ComputeStringHash((string)(text));
					num = ((num2 > (uint)(2019962945)) ? 48 : 96);
					break;
				case 107:
					if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
					{
						num = 110;
						break;
					}
					return;
				case 38:
					if (text == "Ms3")
					{
						num = 90;
						break;
					}
					goto IL_19ce;
				case 49:
					self.interact |= (uint)(1);
					return;
				case 24:
					if (!(text == "Atk1"))
					{
						goto IL_19ce;
					}
					num = 16;
					break;
				case 10:
					self.interact = (uint)ExprUtility.Or(((int)self.interact), (2048));
					return;
				case 74:
					self.interact |= (uint)ExprUtility.Xor((-1376947037), (-1381141341));
					return;
				case 13:
					if (!(text == "CamLockYaw"))
					{
						goto IL_19ce;
					}
					num = 1;
					goto IL_1570;
				case 81:
					if (self.cursorInputForLook)
					{
						num = 89;
						break;
					}
					return;
				case 62:
					num = ((num2 != (uint)182978943) ? 113 : 87);
					break;
				case 17:
					if (!(text == "Camera3"))
					{
						goto IL_19ce;
					}
					goto IL_19f6;
				case 7:
					if (text == "Ms1")
					{
						num = 34;
						break;
					}
					goto IL_19ce;
				case 9:
					num = ((((InputAction.CallbackContext*)((nint)(&context)))->interaction is PressInteraction) ? 39 : 73);
					break;
				case 8:
					if (((InputAction.CallbackContext*)((nint)(&context)))->duration > 1124146265)
					{
						num = 102;
						break;
					}
					return;
				case 45:
					self.btnState[3] = (self.btnState[3] ? 1 : 0) == 0;
					num = (self.btnState[3] ? 99 : 10);
					break;
				case 75:
					num = ((((InputAction.CallbackContext*)((nint)(&context)))->interaction is PressInteraction) ? 25 : 78);
					break;
				case 23:
					self.interact |= (uint)(268435456);
					return;
				case 116:
					if (((InputAction.CallbackContext*)((nint)(&context)))->duration > 1124146265)
					{
						num = 41;
						break;
					}
					return;
				case 90:
					num = ((((InputAction.CallbackContext*)((nint)(&context)))->interaction is PressInteraction) ? 76 : 57);
					break;
				case 42:
					self.interact |= (uint)(33554432);
					return;
				case 109:
					num = ((num2 == (uint)ExprUtility.Multiply((-879480111), (1825621502))) ? 13 : 15);
					break;
				case 110:
					if (((InputAction.CallbackContext*)((nint)(&context)))->duration > 1124146265)
					{
						num = 11;
						break;
					}
					return;
				case 76:
					self.btnState[6] = (self.btnState[6] ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					num = ((!self.btnState[6]) ? 103 : 5);
					break;
				case 22:
					if (!(text == "Jump"))
					{
						goto IL_19ce;
					}
					num = 18;
					break;
				case 102:
					self.interact |= (uint)(16777216);
					return;
				case 47:
					num = ((num2 > (uint)-677999656) ? 43 : 83);
					break;
				case 65:
					num = ((num2 > (uint)236909357) ? 19 : 62);
					break;
				case 73:
					if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
					{
						num = 52;
						break;
					}
					return;
				case 80:
					num = ((num2 != (uint)ExprUtility.Multiply((-1833680479), (-932222969))) ? 40 : 17);
					break;
				case 28:
					if (num2 != (uint)(0x18A82C90 ^ -1002520793))
					{
						goto IL_19ce;
					}
					num = 111;
					break;
				case 40:
					if (num2 == (uint)2087073421)
					{
						num = 61;
						break;
					}
					goto IL_19ce;
				case 94:
					num = ((num2 <= (uint)2087073421) ? 29 : 109);
					break;
				case 31:
					self.cycleCamMode = ((InputAction.CallbackContext*)((nint)(&context)))->performed;
					return;
				case 63:
					if (num2 == (uint)-1579320335)
					{
						num = 97;
						break;
					}
					goto IL_19ce;
				case 56:
					if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
					{
						num = 53;
						break;
					}
					return;
				case 115:
					if (!(text == "L1"))
					{
						goto IL_19ce;
					}
					num = 31;
					break;
				case 29:
					num = ((num2 != (uint)(2036740564)) ? 80 : 3);
					break;
				case 20:
					self.btnState[ExprUtility.Multiply((-1691519837), (0))] = (self.btnState[0] ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					num = (self.btnState[ExprUtility.Multiply((-1691519837), (0))] ? 2 : 95);
					break;
				case 35:
					self.cycleCamModeRev = ((InputAction.CallbackContext*)((nint)(&context)))->performed;
					return;
				case 111:
					if (text == "Atk4")
					{
						num = 36;
						break;
					}
					goto IL_19ce;
				case 19:
					num = ((num2 == (uint)400673902) ? 115 : 114);
					break;
				case 50:
					((InputComponent)(self)).RawMove = (self.move = ((InputAction.CallbackContext*)((nint)(&context)))->ReadValue<Vector2>());
					return;
				case 48:
					num = ((num2 > (uint)-1579320335) ? 47 : 94);
					break;
				case 66:
					if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
					{
						num = 92;
						break;
					}
					return;
				case 103:
					self.interact = (uint)ExprUtility.Or(((int)self.interact), (ExprUtility.Xor((1529705635), (455963811))));
					return;
				case 88:
					self.interact = (uint)ExprUtility.Or(((int)self.interact), (64));
					return;
				case 84:
					if (((InputAction.CallbackContext*)((nint)(&context)))->duration > 1124146265)
					{
						num = 49;
						break;
					}
					return;
				case 114:
					num = ((num2 == (uint)(1771441078)) ? 51 : 77);
					break;
				case 55:
					num = ((num2 != (uint)(2003185326)) ? 58 : 27);
					break;
				case 85:
					if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
					{
						num = 84;
						break;
					}
					return;
				case 32:
					self.interact |= (uint)(8388608);
					return;
				case 64:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 75;
						break;
					}
					return;
				case 58:
					if (num2 != (uint)(2019962945))
					{
						goto IL_19ce;
					}
					num = 105;
					break;
				case 16:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 14;
						break;
					}
					return;
				case 37:
					self.interact |= (uint)ExprUtility.Multiply((925725859), (738197504));
					return;
				case 51:
					if (text == "Look")
					{
						num = 81;
						break;
					}
					goto IL_19ce;
				case 2:
					self.interact |= (uint)16;
					return;
				case 99:
					self.interact = (uint)ExprUtility.Or(((int)self.interact), (128));
					return;
				case 43:
					num = ((num2 == (uint)(-52786319 ^ 0x254C058F)) ? 72 : 54);
					break;
				case 3:
					if (!(text == "Camera2"))
					{
						goto IL_19ce;
					}
					goto IL_19f6;
				case 100:
					self.interact |= (uint)32;
					return;
				case 91:
					num = ((num2 != (uint)-825440033) ? 106 : 30);
					break;
				case 113:
					num = ((num2 == (uint)(201608140)) ? 60 : 101);
					break;
				case 92:
					if (((InputAction.CallbackContext*)((nint)(&context)))->duration > 1124146265)
					{
						num = 69;
						break;
					}
					return;
				case 93:
					if (num2 != (uint)1969630088)
					{
						goto IL_19ce;
					}
					num = 33;
					break;
				case 41:
					self.interact |= (uint)(4);
					return;
				case 57:
					if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
					{
						num = 8;
						break;
					}
					return;
				case 5:
					self.interact = (uint)ExprUtility.Or(((int)self.interact), (134217728));
					return;
				case 71:
					self.btnState[4] = (self.btnState[ExprUtility.Add((2018297415), (-2018297411))] ? 1 : 0) == 0;
					num = ((!self.btnState[4]) ? 23 : 42);
					break;
				case 104:
					if (!(text == "Move"))
					{
						goto IL_19ce;
					}
					num = 50;
					break;
				case 0:
					if (!(text == "Atk2"))
					{
						goto IL_19ce;
					}
					num = 68;
					break;
				case 59:
					{
						cameraComponent = ((Entity)(((Scene)(((Entity)(self)).DomainScene())).CurrentScene())).GetComponent<CameraComponent>();
						UnitView unitView = null;
						UnitView unitView2 = null;
						enumerator = UnitViewRegistry.All.GetEnumerator();
						try
						{
							while (true)
							{
								IL_152a:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 2:
										((CameraComponent)(cameraComponent)).SetLookAtTarget((GameObjectComponent)(((Entity)(unitView)).GetComponent<GameObjectComponent>()), (GameObjectComponent)(((Entity)(unitView2)).GetComponent<GameObjectComponent>()));
										goto end_IL_1456;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_1456;
									default:
										current = enumerator.Current;
										num = ((((UnitView)(current)).Group != 2) ? 0 : 1);
										continue;
									case 0:
										if (((UnitView)(current)).Group == 3)
										{
											unitView2 = current;
										}
										goto IL_147c;
									case 1:
										{
											unitView = current;
											goto IL_147c;
										}
										IL_147c:
										if (unitView != null && unitView2 != null)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_152a;
									continue;
									end_IL_1456:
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
						num = 0;
						goto IL_1570;
					}
					IL_1570:
					switch (num)
					{
					default:
						((CameraComponent)(cameraComponent)).modeId = (ExprUtility.Add((2018297415), (-2018297411)));
						self.cycleCamMode = (byte)(1) != 0;
						return;
					case 1:
						break;
					}
					cameraComponent2 = ((Entity)(((Scene)(((Entity)(self)).DomainScene())).CurrentScene())).GetComponent<CameraComponent>();
					unitView3 = null;
					unitView4 = null;
					enumerator = UnitViewRegistry.All.GetEnumerator();
					try
					{
						while (true)
						{
							IL_16cc:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 3:
									((CameraComponent)(cameraComponent2)).SetLookAtTarget((GameObjectComponent)(((Entity)(unitView3)).GetComponent<GameObjectComponent>()), (GameObjectComponent)(((Entity)(unitView4)).GetComponent<GameObjectComponent>()));
									goto end_IL_1609;
								default:
									current2 = enumerator.Current;
									num = ((((UnitView)(current2)).Group != 2) ? 0 : 2);
									continue;
								case 2:
									unitView3 = current2;
									goto IL_16c0;
								case 0:
									if (((UnitView)(current2)).Group == 3)
									{
										unitView4 = current2;
									}
									goto IL_16c0;
								case 4:
									{
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_1609;
									}
									IL_16c0:
									if (unitView3 != null && unitView4 != null)
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_16cc;
								continue;
								end_IL_1609:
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
					goto IL_1711;
					IL_19f6:
					num = 1;
					goto IL_1711;
					IL_19ce:
					num = 14;
					goto IL_1711;
					IL_1711:
					while (true)
					{
						switch (num)
						{
						case 1:
							if (((InputAction.CallbackContext*)((nint)(&context)))->phase == (InputActionPhase)2)
							{
								num = 6;
								break;
							}
							return;
						default:
							((CameraComponent)(cameraComponent2)).modeId = (5);
							self.cycleCamMode = (byte)(1) != 0;
							return;
						case 6:
							scene = ((Scene)(((Entity)(self)).DomainScene())).CurrentScene();
							if (scene != null)
							{
								num = 13;
								break;
							}
							return;
						case 13:
						{
							cameraComponent3 = ((Entity)(scene)).GetComponent<CameraComponent>();
							Scene scene2 = scene;
							TraceRt.ViewEnter((ExprUtility.Add((-352523982), (729252951))));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene2));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (self.skillInputConf.camDic.ContainsKey(((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name) && battleWorldSnapshot != null)
							{
								num = 8;
								break;
							}
							return;
						}
						case 3:
						{
							int num3 = 0;
							int num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((0)).TeamId));
							((CameraComponent)(cameraComponent3)).SetAnimationCamera(ref *(int*)((UIntPtr)(&num3)), (((byte)(0))) != 0, (0), (((byte)(1))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)(0), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (CinemachineBlendDefinition.Style)(ExprUtility.Multiply((-1691519837), (0))), (1913848805), (default));
							((CameraComponent)(cameraComponent3)).SwitchCamera((ECameraTemplateType)(self.skillInputConf.camDic[((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name].cam), (num4), (ECameraTargetType)(self.skillInputConf.camDic[((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name].target), (((byte)(0))) != 0, (10), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (default), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
							return;
						}
						case 12:
							action2(self, context, 2, 1913848805, 1913848805);
							return;
						case 4:
							return;
						case 7:
							return;
						case 9:
							if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
							{
								num = 10;
								break;
							}
							return;
						case 8:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount > ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num = 3;
								break;
							}
							return;
						case 5:
							action(context);
							return;
						case 10:
						{
							Action<InputComponent, InputAction.CallbackContext, int, float, float> onUIInput = self.OnUIInput;
							if (onUIInput == null)
							{
								action2 = onUIInput;
								num = 4;
							}
							else
							{
								action2 = onUIInput;
								num = 12;
							}
							break;
						}
						case 11:
							if (((InputAction.CallbackContext*)((nint)(&context)))->phase == (InputActionPhase)2)
							{
								num = 0;
								break;
							}
							return;
						case 14:
						{
							Action<InputAction.CallbackContext> onInput = self.OnInput;
							if (onInput == null)
							{
								action = onInput;
								num = 7;
							}
							else
							{
								action = onInput;
								num = 5;
							}
							break;
						}
						case 0:
							BattleInfoToScreenViewSystem.SwitchLogEnable();
							return;
						}
					}
				}
			}
		}

		public static void AddCombineButtons(this InputComponent self, EInputKey key1, EInputKey key2)
		{
			List<int> list = new List<int>();
			list.Add((int)key1);
			list.Add((int)key2);
			self.CombineButtons.Add(list);
		}

		public static bool IsCombineButton(this InputComponent self, int key1, int key2)
		{
			int num = 6;
			List<int> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					list = self.CombineButtons[num2];
					if (list.Contains(key1))
					{
						num = 5;
						break;
					}
					goto IL_0070;
				default:
					num2 = 0;
					goto IL_0032;
				case 5:
					if (list.Contains(key2))
					{
						num = 1;
						break;
					}
					goto IL_0070;
				case 3:
					num = ((num2 >= self.CombineButtons.Count) ? 4 : 2);
					break;
				case 0:
					num2 += 1;
					goto IL_0032;
				case 1:
					return (byte)(1) != 0;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0032:
					num = 3;
					break;
					IL_0070:
					num = 0;
					break;
				}
			}
		}

		public static uint GetAndUseInteractFlag(this InputComponent self)
		{
			uint num2 = default;
						goto __obf_state_360_default;
			__obf_state_360_default:
				num2 = self.interact;
				if (self.btnState[0])
				{
					goto __obf_state_360_5;
				}
				goto IL_0124;
			__obf_state_360_4:
				num2 = (uint)ExprUtility.Or(((int)num2), (524288));
				goto IL_012f;
			__obf_state_360_3:
				num2 = (uint)ExprUtility.Or(((int)num2), (1048576));
				goto IL_0091;
			__obf_state_360_7:
				if (self.btnState[3])
				{
					goto __obf_state_360_2;
				}
				goto IL_010e;
			__obf_state_360_5:
				num2 = (uint)ExprUtility.Or(((int)num2), (1703507107 ^ 0x658D74A3));
				goto IL_0124;
			__obf_state_360_2:
				num2 |= (uint)2097152;
				goto IL_010e;
			__obf_state_360_6:
				if (self.btnState[2])
				{
					goto __obf_state_360_3;
				}
				goto IL_0091;
			__obf_state_360_0:
				if (self.btnState[1])
				{
					goto __obf_state_360_4;
				}
				goto IL_012f;
			__obf_state_360_8:
				{
					self.interact = (uint)(0);
					return num2;
				}
			IL_012f:
				goto __obf_state_360_6;
			IL_0124:
				goto __obf_state_360_0;
			IL_010e:
				goto __obf_state_360_8;
			IL_0091:
				goto __obf_state_360_7;


		}

		private static void _ActivateUI(this InputComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((InputComponent)(self)).IsUI)
					{
						return;
					}
					break;
				case 1:
					((PlayerInput)(self._playerInput)).SwitchCurrentActionMap((string)("UI"));
					((InputSystemUIInputModule)(((InputComponent)(self)).ui)).leftClick = (InputActionReference)(InputActionReference.Create((InputAction)(((InputActionAsset)(((PlayerInput)(self._playerInput)).actions)).FindAction((string)("UI/Click"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))));
					((InputSystemUIInputModule)(((InputComponent)(self)).ui)).point = (InputActionReference)(InputActionReference.Create((InputAction)(((InputActionAsset)(((PlayerInput)(self._playerInput)).actions)).FindAction((string)("UI/Point"), (((byte)(0))) != 0))));
					((InputComponent)(self)).IsUI = (((byte)(1))) != 0;
					self.cursorLocked = (byte)(0) != 0;
					InputComponentSystem.SetCursorState((InputComponent)(self), ((self.cursorLocked ? ((byte)1) : ((byte)0))) != 0);
					((VGameInputSystem)(self.InputSystem)).ClearHoldingState();
					return;
				}
				num = 1;
			}
		}

		private static void _DeactivateUI(this InputComponent self, bool force = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((InputComponent)(self)).IsUI && !force)
					{
						return;
					}
					break;
				case 1:
					((InputComponent)(self)).IsUI = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					self.cursorLocked = (byte)(1) != 0;
					InputComponentSystem.SetCursorState((InputComponent)(self), ((self.cursorLocked ? ((byte)1) : ((byte)0))) != 0);
					((PlayerInput)(self._playerInput)).SwitchCurrentActionMap((string)("Player"));
					((InputSystemUIInputModule)(((InputComponent)(self)).ui)).leftClick = (InputActionReference)(InputActionReference.Create((InputAction)(((InputActionAsset)(((PlayerInput)(self._playerInput)).actions)).FindAction((string)("Player/Click"), (((byte)(0))) != 0))));
					((InputSystemUIInputModule)(((InputComponent)(self)).ui)).point = (InputActionReference)(InputActionReference.Create((InputAction)(((InputActionAsset)(((PlayerInput)(self._playerInput)).actions)).FindAction((string)("Player/Point"), (((byte)(0))) != 0))));
					((VGameInputSystem)(self.InputSystem)).ClearHoldingState();
					return;
				}
				num = 1;
			}
		}

		public static void ActivateUI(this InputComponent self)
		{
			InputComponentSystem._ActivateUI((InputComponent)(self));
		}

		public static void DeactivateUI(this InputComponent self, bool force = false)
		{
			InputComponentSystem._DeactivateUI((InputComponent)(self), ((force ? ((byte)1) : ((byte)0))) != 0);
		}

		public static void MoveInput(this InputComponent self, Vector2 newMoveDirection)
		{
			self.move = newMoveDirection;
		}

		public static void LookInput(this InputComponent self, Vector2 newLookDirection)
		{
			self.look = newLookDirection;
		}

		public static void JumpInput(this InputComponent self, bool newJumpState)
		{
			self.jump = newJumpState;
		}

		public static void SprintInput(this InputComponent self, bool newSprintState)
		{
			self.sprint = newSprintState;
		}

		public static void FreshSkillInputConf(this InputComponent self, string key, int value, bool bEnemy)
		{
			self.skillInputConf.vkeyDic[key] = new skillKeyInputConf
			{
				value = value,
				bEnemy = bEnemy
			};
		}

		public static void FreshChangeInputConf(this InputComponent self, int value, int unitID, bool bEnemy)
		{
			int num = 1;
			Scene scene2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					self.skillInputConf.change.value = value;
					self.skillInputConf.change.bEnemy = bEnemy;
					self.skillInputConf.change.unitID = unitID;
					scene2 = ((Scene)(((Entity)(self)).DomainScene())).CurrentScene();
					if (scene2 == null)
					{
						return;
					}
					break;
				case 0:
				{
					Scene scene = scene2;
					bool flag = bEnemy;
					TraceRt.ViewEnter((ExprUtility.Multiply((-505017731), (-1896690190))));
					BattleAPI.SetManualChange((Scene)(scene), (value), (unitID), ((flag ? ((byte)1) : ((byte)0))) != 0);
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		public static void FreshBSInputConf(this InputComponent self, int value, bool bEnemy)
		{
			self.skillInputConf.bonusScene.value = value;
			self.skillInputConf.bonusScene.bEnemy = bEnemy;
		}

		public static void FreshCameraInputConf(this InputComponent self, string key, int camera, int target)
		{
			self.skillInputConf.camDic[key] = new CameraInputConf
			{
				cam = camera,
				target = target
			};
		}

		private static void OnApplicationFocus(this InputComponent self, bool hasFocus)
		{
			InputComponentSystem.SetCursorState((InputComponent)(self), ((self.cursorLocked ? ((byte)1) : ((byte)0))) != 0);
		}

		private static void SetCursorState(this InputComponent self, bool newState)
		{
			Cursor.lockState = (CursorLockMode)(0);
		}
	}
}
