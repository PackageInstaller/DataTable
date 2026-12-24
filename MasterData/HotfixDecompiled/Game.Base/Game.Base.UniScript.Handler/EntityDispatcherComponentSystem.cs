namespace Game.Base.UniScript.Handler
{
	[FriendOf(typeof(EntityDispatcherComponent))]
	public static class EntityDispatcherComponentSystem
	{
		[EntitySystem]
		public class Game_Base_UniScript_Handler_EntityDispatcherComponent_AwakeSystem : AwakeSystem<EntityDispatcherComponent>
		{
			protected override void Awake(EntityDispatcherComponent self)
			{
				EntityDispatcherComponentSystem.Awake((EntityDispatcherComponent)(self));
			}
		}

		[EntitySystem]
		public class Game_Base_UniScript_Handler_EntityDispatcherComponent_DestroySystem : DestroySystem<EntityDispatcherComponent>
		{
			protected override void Destroy(EntityDispatcherComponent self)
			{
				EntityDispatcherComponentSystem.Destroy((EntityDispatcherComponent)(self));
			}
		}

		[EntitySystem]
		public class Game_Base_UniScript_Handler_EntityDispatcherComponent_LoadSystem : LoadSystem<EntityDispatcherComponent>
		{
			protected override void Load(EntityDispatcherComponent self)
			{
				EntityDispatcherComponentSystem.Load((EntityDispatcherComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this EntityDispatcherComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0042;
			IL_0042:
			num = 3;
			goto IL_0008;
			IL_0008:
			EntityDispatcherComponent entityDispatcherComponent = default;
			while (true)
			{
				EntityDispatcherComponent entityDispatcherComponent2;
				switch (num)
				{
				case 3:
					entityDispatcherComponent2 = self;
					if (TraceRt.On)
					{
						entityDispatcherComponent = entityDispatcherComponent2;
						num = 2;
						continue;
					}
					goto IL_0077;
				case 2:
					entityDispatcherComponent2 = entityDispatcherComponent;
					TraceRt.WO((entityDispatcherComponent2), (106701100));
					goto IL_0077;
				case 1:
					{
						EntityDispatcherComponent.Instance = entityDispatcherComponent;
						EntityDispatcherComponentSystem.Load((EntityDispatcherComponent)(self));
						return;
					}
					IL_0077:
					entityDispatcherComponent = entityDispatcherComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((467751733));
			goto IL_0042;
		}

		[EntitySystem]
		private static void Destroy(this EntityDispatcherComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0073;
			IL_0073:
			num = 2;
			goto IL_0008;
			IL_0008:
			Dictionary<Type, AHandler> dictionary = default;
			object obj = default;
			while (true)
			{
				Dictionary<Type, AHandler> dictionary2;
				object obj2;
				switch (num)
				{
				case 3:
					dictionary2 = dictionary;
					TraceRt.WS((ExprUtility.Add((1808896983), (-1297047267))));
					goto IL_00b5;
				case 2:
					dictionary2 = self.Handlers;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_00b5;
				case 1:
					dictionary.Clear();
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						num = 5;
						continue;
					}
					goto IL_00cd;
				case 5:
					obj2 = obj;
					TraceRt.WO((obj2), (278152132));
					goto IL_00cd;
				case 0:
					{
						EntityDispatcherComponent.Instance = (EntityDispatcherComponent)obj;
						return;
					}
					IL_00cd:
					obj = obj2;
					num = 0;
					continue;
					IL_00b5:
					dictionary = dictionary2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((471758782));
			goto IL_0073;
		}

		[EntitySystem]
		private unsafe static void Load(this EntityDispatcherComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0022;
			IL_0022:
			num = 2;
			goto IL_0009;
			IL_0009:
			Dictionary<Type, AHandler> dictionary = default;
			List<Type> list = default;
			Type type2 = default;
			List<Type> list3 = default;
			while (true)
			{
				Dictionary<Type, AHandler> dictionary2;
				switch (num)
				{
				case 2:
					dictionary2 = self.Handlers;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_007c;
				case 3:
					dictionary2 = dictionary;
					TraceRt.WS((514459646));
					goto IL_007c;
				case 0:
					{
						dictionary.Clear();
						HashSet<Type> hashSet = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((Type)(typeof(HandlerAttribute)));
						PooledObject<List<Type>> pooledObject = ListPool<Type>.Get(out *(List<Type>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							}
							HashSet<Type>.Enumerator enumerator = hashSet.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0150:
									num = 0;
									while (true)
									{
										List<Type> list2;
										Type type;
										switch (num)
										{
										default:
										{
											Type type3 = ((HashSet<Type>.Enumerator*)((nint)(&enumerator)))->Current;
											list2 = list;
											type = type3;
											if (TraceRt.On)
											{
												type2 = type;
												list3 = list2;
												num = 2;
												continue;
											}
											break;
										}
										case 0:
											if (!((HashSet<Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												goto end_IL_00e7;
											}
											num = 1;
											continue;
										case 2:
											list2 = list3;
											type = type2;
											TraceRt.WS((ExprUtility.Multiply((1580210955), (1836972664))));
											break;
										case 3:
											goto IL_0159;
										}
										type2 = type;
										list3 = list2;
										num = 3;
										continue;
										IL_0159:
										list3.Add(type2);
										goto IL_0150;
										continue;
										end_IL_00e7:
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
							EntityDispatcherComponent.LoadHandlers((IEnumerable<Type>)(list), (Dictionary<Type, AHandler>)(self.Handlers));
							return;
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
					IL_007c:
					dictionary = dictionary2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((463403608));
			goto IL_0022;
		}
	}
}
