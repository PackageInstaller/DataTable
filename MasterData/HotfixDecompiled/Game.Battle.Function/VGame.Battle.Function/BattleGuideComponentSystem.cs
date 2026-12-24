namespace VGame.Battle.Function
{
	[FriendOf(typeof(BattleGuideComponent))]
	public static class BattleGuideComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BattleGuideComponent_AwakeSystem : AwakeSystem<BattleGuideComponent>
		{
			protected override void Awake(BattleGuideComponent self)
			{
				((BattleGuideComponent)(self)).Awake();
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_BattleGuideComponent_DestroySystem : DestroySystem<BattleGuideComponent>
		{
			protected override void Destroy(BattleGuideComponent self)
			{
				BattleGuideComponentSystem.Destroy((BattleGuideComponent)(self));
			}
		}

		[EntitySystem]
		public static void Awake(this BattleGuideComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 0;
			goto IL_0008;
			IL_0008:
			Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> dictionary = default;
			BattleGuideComponent battleGuideComponent = default;
			while (true)
			{
				BattleGuideComponent battleGuideComponent2;
				Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> dictionary2;
				switch (num)
				{
				case 0:
					battleGuideComponent2 = self;
					dictionary2 = new Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>>();
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						battleGuideComponent = battleGuideComponent2;
						num = 3;
						continue;
					}
					goto IL_0084;
				case 3:
					battleGuideComponent2 = battleGuideComponent;
					dictionary2 = dictionary;
					TraceRt.WO((dictionary2), (100225982));
					goto IL_0084;
				case 1:
					{
						battleGuideComponent._guideMap = dictionary;
						return;
					}
					IL_0084:
					dictionary = dictionary2;
					battleGuideComponent = battleGuideComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((301315728));
			goto IL_0047;
		}

		[EntitySystem]
		private static void Destroy(this BattleGuideComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006b;
			IL_006b:
			num = 3;
			goto IL_0008;
			IL_0008:
			object obj = default;
			BattleGuideComponent battleGuideComponent = default;
			while (true)
			{
				BattleGuideComponent battleGuideComponent2;
				object obj2;
				switch (num)
				{
				case 3:
					((BattleGuideComponent)(self)).Clear();
					battleGuideComponent2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						battleGuideComponent = battleGuideComponent2;
						num = 2;
						continue;
					}
					goto IL_0097;
				case 2:
					battleGuideComponent2 = battleGuideComponent;
					obj2 = obj;
					TraceRt.WO((obj2), (ExprUtility.Add((1941016230), (-1457639081))));
					goto IL_0097;
				case 1:
					{
						battleGuideComponent._guideMap = (Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>>)obj;
						return;
					}
					IL_0097:
					obj = obj2;
					battleGuideComponent = battleGuideComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((94939651));
			goto IL_006b;
		}

		public static void Init(this BattleGuideComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				Dictionary<int, BattleGuide>.Enumerator enumerator = BattleGuideComponent.roundStaticGuides.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						KeyValuePair<int, BattleGuide> current = enumerator.Current;
						((BattleGuideComponent)(self)).AddGuide((current.Key), (EBattleGuideTiming)((int)current.Value.Timing), (BattleGuide)(current.Value));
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
			TraceRt.E0((ExprUtility.Add((-1710000724), (1873495271))));
			goto IL_0040;
		}

		public unsafe static void Clear(this BattleGuideComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((BattleGuideComponent)(self)).ClearAllGuides();
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((Entity)(self)).ClientScene();
				Evt_BattleGuideClear evt_BattleGuideClear = default;
				((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_BattleGuideClear*)((UIntPtr)(&evt_BattleGuideClear)));
				return;
			}
			}
			TraceRt.E0((188267478));
			goto IL_002f;
		}

		public static void AddGuide(this BattleGuideComponent self, int turnID, EBattleGuideTiming timing, BattleGuide guide)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00f0;
			IL_00f0:
			num = 7;
			goto IL_000b;
			IL_000b:
			Dictionary<EBattleGuideTiming, BattleGuide> dictionary = default;
			int num2 = default;
			BattleGuide battleGuide = default;
			Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> dictionary6 = default;
			int num5 = default;
			Dictionary<EBattleGuideTiming, BattleGuide> dictionary5 = default;
			while (true)
			{
				Dictionary<EBattleGuideTiming, BattleGuide> dictionary2;
				int num3;
				BattleGuide battleGuide2;
				Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> dictionary3;
				int num4;
				Dictionary<EBattleGuideTiming, BattleGuide> dictionary4;
				switch (num)
				{
				case 2:
					dictionary2 = dictionary;
					num3 = num2;
					battleGuide2 = battleGuide;
					TraceRt.WS((ExprUtility.Add((619562358), (-456462153))));
					goto IL_0128;
				case 7:
					if (!self._guideMap.ContainsKey(turnID))
					{
						num = 5;
						continue;
					}
					goto IL_0078;
				case 3:
					dictionary6[num5] = dictionary5;
					goto IL_0078;
				case 0:
					dictionary3 = dictionary6;
					num4 = num5;
					dictionary4 = dictionary5;
					TraceRt.WS((490721545));
					goto IL_0109;
				case 5:
					dictionary3 = self._guideMap;
					num4 = turnID;
					dictionary4 = new Dictionary<EBattleGuideTiming, BattleGuide>();
					if (TraceRt.On)
					{
						dictionary5 = dictionary4;
						num5 = num4;
						dictionary6 = dictionary3;
						num = 0;
						continue;
					}
					goto IL_0109;
				case 4:
					dictionary2 = self._guideMap[turnID];
					num3 = (int)timing;
					battleGuide2 = guide;
					if (TraceRt.On)
					{
						battleGuide = battleGuide2;
						num2 = num3;
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_0128;
				case 1:
					{
						dictionary[(EBattleGuideTiming)num2] = battleGuide;
						return;
					}
					IL_0078:
					num = 4;
					continue;
					IL_0109:
					dictionary5 = dictionary4;
					num5 = num4;
					dictionary6 = dictionary3;
					num = 3;
					continue;
					IL_0128:
					battleGuide = battleGuide2;
					num2 = num3;
					dictionary = dictionary2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((521886742), (turnID));
			goto IL_00f0;
		}

		public static BattleGuide GetGuide(this BattleGuideComponent self, int turnID, EBattleGuideTiming timing)
		{
			int num = 1;
			Dictionary<EBattleGuideTiming, BattleGuide> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self._guideMap.TryGetValue(turnID, out value))
					{
						goto IL_001e;
					}
					break;
				case 0:
				{
					if (value.TryGetValue(timing, out var value2))
					{
						return value2;
					}
					break;
				}
				}
				break;
				IL_001e:
				num = 0;
			}
			return null;
		}

		public static void RemoveGuide(this BattleGuideComponent self, int turnID, EBattleGuideTiming timing)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0053;
			IL_0053:
			num = 1;
			goto IL_000b;
			IL_000b:
			Dictionary<EBattleGuideTiming, BattleGuide> value = default;
			int num3 = default;
			Dictionary<EBattleGuideTiming, BattleGuide> dictionary2 = default;
			Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> dictionary4 = default;
			int num5 = default;
			while (true)
			{
				Dictionary<EBattleGuideTiming, BattleGuide> dictionary;
				int num2;
				Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> dictionary3;
				int num4;
				switch (num)
				{
				case 4:
					dictionary = value;
					num2 = (int)timing;
					if (TraceRt.On)
					{
						num3 = num2;
						dictionary2 = dictionary;
						num = 2;
						continue;
					}
					goto IL_0113;
				case 6:
					dictionary4.Remove(num5);
					return;
				case 0:
					dictionary3 = self._guideMap;
					num4 = turnID;
					if (TraceRt.On)
					{
						num5 = num4;
						dictionary4 = dictionary3;
						num = 5;
						continue;
					}
					goto IL_012f;
				case 1:
					if (self._guideMap.TryGetValue(turnID, out value))
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					dictionary2.Remove((EBattleGuideTiming)num3);
					if (value.Count == 0)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					dictionary3 = dictionary4;
					num4 = num5;
					TraceRt.WS((247618152));
					goto IL_012f;
				case 2:
					{
						dictionary = dictionary2;
						num2 = num3;
						TraceRt.WS((419148096));
						goto IL_0113;
					}
					IL_0113:
					num3 = num2;
					dictionary2 = dictionary;
					num = 7;
					continue;
					IL_012f:
					num5 = num4;
					dictionary4 = dictionary3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E1((307626654), (turnID));
			goto IL_0053;
		}

		public static void ClearAllGuides(this BattleGuideComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006a;
			IL_006a:
			num = 0;
			goto IL_0008;
			IL_0008:
			Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> dictionary = default;
			while (true)
			{
				Dictionary<int, Dictionary<EBattleGuideTiming, BattleGuide>> dictionary2;
				switch (num)
				{
				case 0:
					dictionary2 = self._guideMap;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_007b;
				case 3:
					dictionary2 = dictionary;
					TraceRt.WS((0x20D18C97 ^ 826709283));
					goto IL_007b;
				case 2:
					{
						dictionary.Clear();
						return;
					}
					IL_007b:
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((306835758));
			goto IL_006a;
		}

		public static bool TriggerGuide(this BattleGuideComponent self, int turnID, EBattleGuideTiming timing, EBattleGuideType specifiedType = EBattleGuideType.None)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_007d;
			IL_007d:
			num = 3;
			goto IL_000b;
			IL_000b:
			BattleGuide battleGuide = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (battleGuide.Type == specifiedType)
					{
						goto IL_0053;
					}
					goto IL_0075;
				case 3:
					battleGuide = ((BattleGuideComponent)(self)).GetGuide((turnID), (EBattleGuideTiming)((int)timing));
					if (battleGuide != null)
					{
						if (specifiedType != EBattleGuideType.None)
						{
							num = 0;
							continue;
						}
						goto IL_0053;
					}
					goto IL_0075;
				case 4:
					return (byte)(0) != 0;
				case 2:
					{
						((BattleGuideComponent)(self)).RemoveGuide((turnID), (EBattleGuideTiming)((int)timing));
						return BattleGuideComponentSystem.ExecuteGuide((BattleGuideComponent)(self), (BattleGuide)(battleGuide));
					}
					IL_0075:
					num = 4;
					continue;
					IL_0053:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((495358424), (turnID));
			goto IL_007d;
		}

		public static bool TriggerGuideDirect(this BattleGuideComponent self, EBattleGuideType type, int guideID = 0)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0050;
			IL_0050:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num5 = default;
			BattleGuide battleGuide10 = default;
			BattleGuide battleGuide8 = default;
			int num2 = default;
			BattleGuide battleGuide3 = default;
			BattleGuide battleGuide2 = default;
			while (true)
			{
				BattleGuide battleGuide7;
				BattleGuide battleGuide9;
				int num4;
				BattleGuide battleGuide5;
				BattleGuide battleGuide6;
				int num3;
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					battleGuide7 = new BattleGuide();
					battleGuide9 = battleGuide7;
					num4 = (int)type;
					if (TraceRt.On)
					{
						num5 = num4;
						battleGuide10 = battleGuide9;
						battleGuide8 = battleGuide7;
						num = 6;
						continue;
					}
					goto IL_00f7;
				case 1:
					num = ((type == EBattleGuideType.None) ? 4 : 0);
					continue;
				case 7:
					battleGuide5 = battleGuide8;
					battleGuide10.Type = (EBattleGuideType)num5;
					battleGuide6 = battleGuide5;
					num3 = guideID;
					if (TraceRt.On)
					{
						num2 = num3;
						battleGuide3 = battleGuide6;
						battleGuide2 = battleGuide5;
						num = 5;
						continue;
					}
					goto IL_0117;
				case 6:
					battleGuide7 = battleGuide8;
					battleGuide9 = battleGuide10;
					num4 = TraceRt.WI((num5), (373007323));
					goto IL_00f7;
				case 5:
					battleGuide5 = battleGuide2;
					battleGuide6 = battleGuide3;
					num3 = TraceRt.WI((num2), (232463018));
					goto IL_0117;
				case 3:
					{
						BattleGuide battleGuide = battleGuide2;
						battleGuide3.ID = num2;
						BattleGuide battleGuide4 = battleGuide;
						return BattleGuideComponentSystem.ExecuteGuide((BattleGuideComponent)(self), (BattleGuide)(battleGuide4));
					}
					IL_0117:
					num2 = num3;
					battleGuide3 = battleGuide6;
					battleGuide2 = battleGuide5;
					num = 3;
					continue;
					IL_00f7:
					num5 = num4;
					battleGuide10 = battleGuide9;
					battleGuide8 = battleGuide7;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((217193851), (guideID));
			goto IL_0050;
		}

		private unsafe static bool ExecuteGuide(this BattleGuideComponent self, BattleGuide guide)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0129;
			IL_0129:
			num = 1;
			goto IL_0008;
			IL_0008:
			EBattleGuideType type = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					BattleGuideComponentSystem.Pause((BattleGuideComponent)(self));
					EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
					Scene scene2 = ((Entity)(self)).ClientScene();
					Evt_UI_NewbieGuide evt_UI_NewbieGuide = new Evt_UI_NewbieGuide
					{
						GuideID = guide.ID,
						CompleteCallback = Resume,
						ForceTrigger = ((byte)(1) != 0)
					};
					((EventSystem)(eventSystem2)).PublishPresentation((Scene)(scene2), in *(Evt_UI_NewbieGuide*)((UIntPtr)(&evt_UI_NewbieGuide)));
					goto IL_00b1;
				}
				case 4:
					num = ((type != (EBattleGuideType)2) ? 2 : 0);
					continue;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					type = guide.Type;
					num = ((type == (EBattleGuideType)(1)) ? 5 : 4);
					continue;
				case 0:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_UIForceShowTactic evt_UIForceShowTactic = default;
					evt_UIForceShowTactic = evt_UIForceShowTactic;
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_UIForceShowTactic*)((UIntPtr)(&evt_UIForceShowTactic)));
					goto IL_00b1;
				}
				case 6:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00b1:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((603986112), (691191623))));
			goto IL_0129;
		}

		private static void Pause(this BattleGuideComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_RealBattleNeedPause
				{
					PauseCamera = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
					PauseSnapshotUpdates = ((byte)(1) != 0)
				}));
				return;
			}
			TraceRt.E0((526027227));
			goto IL_0020;
		}

		private static void Resume()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventDispatcherComponent)(((Entity)(((ClientSceneManagerComponent)(ClientSceneManagerComponent.Instance)).Get((ExprUtility.Xor((-2097817526), (-2097817525)))))).RootDispatcher())).FireEvent((default));
				return;
			}
			TraceRt.E0((510001524));
			goto IL_0032;
		}
	}
}
