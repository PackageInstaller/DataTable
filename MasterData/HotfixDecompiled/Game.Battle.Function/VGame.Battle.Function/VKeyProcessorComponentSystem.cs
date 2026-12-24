namespace VGame.Battle.Function
{
	[FriendOf(typeof(VKeyProcessorComponent))]
	public static class VKeyProcessorComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_VKeyProcessorComponent_AwakeSystem : AwakeSystem<VKeyProcessorComponent>
		{
			protected override void Awake(VKeyProcessorComponent self)
			{
				VKeyProcessorComponentSystem.Awake((VKeyProcessorComponent)(self));
			}
		}

		[EntitySystem]
		private unsafe static void Awake(this VKeyProcessorComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				HashSet<Type>.Enumerator enumerator = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((Type)(typeof(VKeyProcessAttribute))).GetEnumerator();
				try
				{
					IVKeyHandler iVKeyHandler = default;
					int num3 = default;
					Dictionary<int, IVKeyHandler> dictionary2 = default;
					while (true)
					{
						IL_00ed:
						num = 1;
						while (true)
						{
							Dictionary<int, IVKeyHandler> dictionary;
							int num2;
							object obj;
							switch (num)
							{
							default:
							{
								Type type = ((HashSet<Type>.Enumerator*)((nint)(&enumerator)))->Current;
								VKeyProcessAttribute customAttribute = type.GetCustomAttribute<VKeyProcessAttribute>();
								dictionary = self.handlers;
								num2 = customAttribute.vkey;
								obj = Activator.CreateInstance(type) as IVKeyHandler;
								if (TraceRt.On)
								{
									iVKeyHandler = (IVKeyHandler)obj;
									num3 = num2;
									dictionary2 = dictionary;
									num = 0;
									continue;
								}
								break;
							}
							case 0:
								dictionary = dictionary2;
								num2 = num3;
								obj = iVKeyHandler;
								TraceRt.WS((475276366));
								break;
							case 1:
								if (((HashSet<Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0072;
							case 3:
								goto IL_00fa;
							}
							iVKeyHandler = (IVKeyHandler)obj;
							num3 = num2;
							dictionary2 = dictionary;
							num = 3;
							continue;
							IL_00fa:
							dictionary2.Add(num3, iVKeyHandler);
							goto IL_00ed;
							continue;
							end_IL_0072:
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
				num = 1;
				BattlePlayerComponent battlePlayerComponent2 = default;
				VKeyProcessorContext vKeyProcessorContext3 = default;
				BattleScriptComponent battleScriptComponent = default;
				VKeyProcessorContext vKeyProcessorContext = default;
				while (true)
				{
					VKeyProcessorContext vKeyProcessorContext2;
					BattlePlayerComponent battlePlayerComponent;
					VKeyProcessorContext vKeyProcessorContext4;
					BattleScriptComponent battleScriptComponent2;
					switch (num)
					{
					default:
						vKeyProcessorContext2 = self.context;
						battlePlayerComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattlePlayerComponent>();
						if (TraceRt.On)
						{
							battlePlayerComponent2 = battlePlayerComponent;
							vKeyProcessorContext3 = vKeyProcessorContext2;
							num = 3;
							break;
						}
						goto IL_0215;
					case 4:
						vKeyProcessorContext3.battlePlayerComp = battlePlayerComponent2;
						vKeyProcessorContext4 = self.context;
						battleScriptComponent2 = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleScriptComponent>();
						if (TraceRt.On)
						{
							battleScriptComponent = battleScriptComponent2;
							vKeyProcessorContext = vKeyProcessorContext4;
							num = 0;
							break;
						}
						goto IL_0233;
					case 0:
						vKeyProcessorContext4 = vKeyProcessorContext;
						battleScriptComponent2 = battleScriptComponent;
						TraceRt.WO((battleScriptComponent2), (8698671));
						goto IL_0233;
					case 3:
						vKeyProcessorContext2 = vKeyProcessorContext3;
						battlePlayerComponent = battlePlayerComponent2;
						TraceRt.WO((battlePlayerComponent), (217739986));
						goto IL_0215;
					case 2:
						{
							vKeyProcessorContext.battleScriptComp = battleScriptComponent;
							return;
						}
						IL_0215:
						battlePlayerComponent2 = battlePlayerComponent;
						vKeyProcessorContext3 = vKeyProcessorContext2;
						num = 4;
						break;
						IL_0233:
						battleScriptComponent = battleScriptComponent2;
						vKeyProcessorContext = vKeyProcessorContext4;
						num = 2;
						break;
					}
				}
			}
			}
			TraceRt.E0((305117890));
			goto IL_003a;
		}

		public static void Process(this VKeyProcessorComponent self, BattlePlayerComponent comp, SyncFrame frame, SyncCmd cmd)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_00db;
			IL_00db:
			num = 4;
			goto IL_000c;
			IL_000c:
			BattleExecutionContext battleExecutionContext = default;
			Evt_OnAfterProcessVKey evt_OnAfterProcessVKey = default;
			IVKeyHandler value = default;
			TeamEntity teamEntity = default;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((BattleEventBus)(((BattleExecutionContext)(battleExecutionContext)).Events)).HasListeners<Evt_OnAfterProcessVKey>())
					{
						num = 10;
						continue;
					}
					goto IL_0044;
				case 0:
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((evt_OnAfterProcessVKey));
					goto IL_01bd;
				case 1:
					((IVKeyHandler)(value)).Handle((VKeyProcessorContext)(self.context), (SyncFrame)(frame), (SyncCmd)(cmd), (TeamEntity)(teamEntity));
					goto IL_0069;
				case 8:
					evt_OnAfterProcessVKey = new Evt_OnAfterProcessVKey
					{
						vkey = cmd.vkey
					};
					battleExecutionContext = ((BattlePlayerComponent)(comp)).Context;
					if (battleExecutionContext != null)
					{
						num = 9;
						continue;
					}
					goto IL_0044;
				case 4:
					Log.Info((string)(ZString.Format((string)("VKey process: {0}"), (cmd.vkey))));
					teamEntity = CommandHelper.GetCommandTeam((BattlePlayerComponent)(comp), (SyncCmd)(cmd));
					if (!self.handlers.TryGetValue(cmd.vkey, out value))
					{
						if (teamEntity != null)
						{
							num = 3;
							continue;
						}
						goto IL_0069;
					}
					num = 1;
					continue;
				case 10:
					((BattleEventBus)(((BattleExecutionContext)(battleExecutionContext)).Events)).Publish((evt_OnAfterProcessVKey));
					goto IL_01bd;
				case 2:
					return;
				case 3:
					((TeamInputComponent)(((Entity)(teamEntity)).GetComponent<TeamInputComponent>())).SetInputValue((EInputKey)(cmd.vkey), (((byte)(1))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0069;
				case 5:
				{
					Action<int> action2 = ((BattlePlayerComponent)(comp)).RecordInputProcessed;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 7;
					}
					continue;
				}
				case 7:
					{
						action(cmd.vkey);
						return;
					}
					IL_0069:
					num = 8;
					continue;
					IL_01bd:
					num = 5;
					continue;
					IL_0044:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((98517198));
			goto IL_00db;
		}
	}
}
