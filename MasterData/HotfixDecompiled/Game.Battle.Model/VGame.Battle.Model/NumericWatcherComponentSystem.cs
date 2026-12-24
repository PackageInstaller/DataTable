namespace VGame.Battle.Model
{
	[FriendOf(typeof(NumericWatcherComponent))]
	public static class NumericWatcherComponentSystem
	{
		public class NumericWatcherComponentAwakeSystem : AwakeSystem<NumericWatcherComponent>
		{
			protected override void Awake(NumericWatcherComponent self)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					NumericWatcherComponent.Instance = (NumericWatcherComponent)(self);
					NumericWatcherComponentSystem.Init((NumericWatcherComponent)(self));
					return;
				}
				TraceRt.E0((504111230));
				goto IL_0040;
			}
		}

		public class NumericWatcherComponentLoadSystem : LoadSystem<NumericWatcherComponent>
		{
			protected override void Load(NumericWatcherComponent self)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					NumericWatcherComponentSystem.Init((NumericWatcherComponent)(self));
					return;
				}
				TraceRt.E0((450050410));
				goto IL_0029;
			}
		}

		private unsafe static void Init(this NumericWatcherComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003c;
			IL_003c:
			num = 3;
			goto IL_0009;
			IL_0009:
			NumericWatcherComponent numericWatcherComponent = default;
			Dictionary<int, List<NumericWatcherInfo>> dictionary = default;
			Dictionary<int, List<NumericWatcherInfo>> dictionary3 = default;
			int num3 = default;
			List<NumericWatcherInfo> list2 = default;
			NumericWatcherAttribute numericWatcherAttribute = default;
			NumericWatcherInfo numericWatcherInfo2 = default;
			NumericWatcherInfo numericWatcherInfo3 = default;
			List<NumericWatcherInfo> list4 = default;
			int num4 = default;
			object[] customAttributes = default;
			System.Type type2 = default;
			while (true)
			{
				NumericWatcherComponent numericWatcherComponent2;
				Dictionary<int, List<NumericWatcherInfo>> dictionary4;
				switch (num)
				{
				case 1:
					numericWatcherComponent2 = numericWatcherComponent;
					dictionary4 = dictionary;
					TraceRt.WO((dictionary4), (ExprUtility.Add((-731817923), (1196212909))));
					goto IL_0093;
				case 3:
					numericWatcherComponent2 = self;
					dictionary4 = new Dictionary<int, List<NumericWatcherInfo>>();
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						numericWatcherComponent = numericWatcherComponent2;
						num = 1;
						continue;
					}
					goto IL_0093;
				case 2:
					{
						numericWatcherComponent.allWatchers = dictionary;
						HashSet<System.Type>.Enumerator enumerator = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((System.Type)(typeof(NumericWatcherAttribute))).GetEnumerator();
						try
						{
							while (true)
							{
								num = 8;
								while (true)
								{
									List<NumericWatcherInfo> list3;
									NumericWatcherInfo numericWatcherInfo;
									Dictionary<int, List<NumericWatcherInfo>> dictionary2;
									int num2;
									List<NumericWatcherInfo> list;
									switch (num)
									{
									case 9:
										dictionary3.Add(num3, list2);
										goto IL_011b;
									case 5:
										list3 = self.allWatchers[((NumericWatcherAttribute)(numericWatcherAttribute)).NumericType];
										numericWatcherInfo = numericWatcherInfo2;
										if (TraceRt.On)
										{
											numericWatcherInfo3 = numericWatcherInfo;
											list4 = list3;
											num = 2;
											continue;
										}
										break;
									case 6:
										list4.Add(numericWatcherInfo3);
										num4 += 1;
										goto IL_0165;
									case 0:
										dictionary2 = dictionary3;
										num2 = num3;
										list = list2;
										TraceRt.WS((61027014));
										goto IL_02ab;
									case 4:
									{
										numericWatcherAttribute = (NumericWatcherAttribute)customAttributes[num4];
										INumericWatcher numericWatcher = (INumericWatcher)Activator.CreateInstance(type2);
										numericWatcherInfo2 = new NumericWatcherInfo(((NumericWatcherAttribute)(numericWatcherAttribute)).SceneType, numericWatcher);
										if (!self.allWatchers.ContainsKey(((NumericWatcherAttribute)(numericWatcherAttribute)).NumericType))
										{
											num = 7;
											continue;
										}
										goto IL_011b;
									}
									case 2:
										list3 = list4;
										numericWatcherInfo = numericWatcherInfo3;
										TraceRt.WS((174568960));
										break;
									default:
										type2 = ((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->Current;
										customAttributes = type2.GetCustomAttributes(typeof(NumericWatcherAttribute), (byte)(0) != 0);
										num4 = 0;
										goto IL_0165;
									case 8:
										if (((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									case 7:
										dictionary2 = self.allWatchers;
										num2 = ((NumericWatcherAttribute)(numericWatcherAttribute)).NumericType;
										list = new List<NumericWatcherInfo>();
										if (TraceRt.On)
										{
											list2 = list;
											num3 = num2;
											dictionary3 = dictionary2;
											num = 0;
											continue;
										}
										goto IL_02ab;
									case 3:
										goto IL_028e;
										IL_011b:
										num = 5;
										continue;
										IL_02ab:
										list2 = list;
										num3 = num2;
										dictionary3 = dictionary2;
										num = 9;
										continue;
										IL_0165:
										num = 3;
										continue;
									}
									numericWatcherInfo3 = numericWatcherInfo;
									list4 = list3;
									num = 6;
									continue;
									IL_028e:
									if (num4 < customAttributes.Length)
									{
										num = 4;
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
					IL_0093:
					dictionary = dictionary4;
					numericWatcherComponent = numericWatcherComponent2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((75056078));
			goto IL_003c;
		}

		public static void Run(this NumericWatcherComponent self, Entity entity, NumericChange args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 0;
			goto IL_0009;
			IL_0009:
			List<NumericWatcherInfo> value = default;
			NumericWatcherInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self.allWatchers.TryGetValue(args.NumericType, out value))
					{
						goto IL_0069;
					}
					return;
				case 1:
				{
					SceneType sceneType = ((Scene)(((Entity)(entity)).DomainScene())).SceneType;
					List<NumericWatcherInfo>.Enumerator enumerator = value.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									((INumericWatcher)(((NumericWatcherInfo)(current)).INumericWatcher)).Run((Entity)(entity), (args));
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									if (((NumericWatcherInfo)(current)).SceneType == sceneType)
									{
										num = 0;
										continue;
									}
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
				break;
				IL_0069:
				num = 1;
			}
			TraceRt.E0((37629957));
			goto IL_001e;
		}
	}
}
