namespace VGame.Battle.Function.Skill
{
	[FriendOf(typeof(PuppetOwnerComponent))]
	public static class PuppetOwnerComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_PuppetOwnerComponent_AwakeSystem : AwakeSystem<PuppetOwnerComponent>
		{
			protected override void Awake(PuppetOwnerComponent self)
			{
				PuppetOwnerComponentSystem.Awake((PuppetOwnerComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_PuppetOwnerComponent_DestroySystem : DestroySystem<PuppetOwnerComponent>
		{
			protected override void Destroy(PuppetOwnerComponent self)
			{
				PuppetOwnerComponentSystem.Destroy((PuppetOwnerComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_PuppetOwnerComponent_ResetSystem : ResetSystem<PuppetOwnerComponent>
		{
			protected override void Reset(PuppetOwnerComponent self)
			{
				PuppetOwnerComponentSystem.Reset((PuppetOwnerComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this PuppetOwnerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_008f;
			IL_008f:
			num = 5;
			goto IL_0008;
			IL_0008:
			int num4 = default;
			PuppetOwnerComponent puppetOwnerComponent3 = default;
			int num2 = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			while (true)
			{
				PuppetOwnerComponent puppetOwnerComponent4;
				int num5;
				PuppetOwnerComponent puppetOwnerComponent2;
				int num3;
				switch (num)
				{
				case 5:
					((PuppetOwnerComponent)(self)).PuppetDic = (Dictionary<string, PuppetInfo>)(new Dictionary<string, PuppetInfo>());
					((PuppetOwnerComponent)(self)).PuppetKeyList = (List<string>)(new List<string>());
					puppetOwnerComponent4 = self;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num4 = num5;
						puppetOwnerComponent3 = puppetOwnerComponent4;
						num = 0;
						continue;
					}
					goto IL_00f3;
				case 0:
					puppetOwnerComponent4 = puppetOwnerComponent3;
					num5 = TraceRt.WI((num4), (279071736 ^ 0x15820D27));
					goto IL_00f3;
				case 2:
					puppetOwnerComponent3.bShow = (byte)num4 != 0;
					puppetOwnerComponent2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						puppetOwnerComponent = puppetOwnerComponent2;
						num = 4;
						continue;
					}
					goto IL_010e;
				case 4:
					puppetOwnerComponent2 = puppetOwnerComponent;
					num3 = TraceRt.WI((num2), (140914658));
					goto IL_010e;
				case 3:
					{
						puppetOwnerComponent.bHasEvent = (byte)num2 != 0;
						EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterLogicEvent((Action<Evt_ChangeTeamMainMember>)(new Action<Evt_ChangeTeamMainMember>(self.OnTeamChangeMainMember)), (((byte)(0))) != 0);
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterLogicEvent((Action<Evt_TeamMemberStateChange>)(new Action<Evt_TeamMemberStateChange>(self.OnTeamMemberStateChange)), (((byte)(0))) != 0);
						return;
					}
					IL_00f3:
					num4 = num5;
					puppetOwnerComponent3 = puppetOwnerComponent4;
					num = 2;
					continue;
					IL_010e:
					num2 = num3;
					puppetOwnerComponent = puppetOwnerComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((198354243));
			goto IL_008f;
		}

		[EntitySystem]
		private static void Destroy(this PuppetOwnerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_007c;
			IL_007c:
			num = 4;
			goto IL_0008;
			IL_0008:
			Dictionary<string, PuppetInfo> dictionary2 = default;
			List<string> list = default;
			while (true)
			{
				List<string> list2;
				Dictionary<string, PuppetInfo> dictionary;
				switch (num)
				{
				case 0:
					dictionary2.Clear();
					list2 = ((PuppetOwnerComponent)(self)).PuppetKeyList;
					if (TraceRt.On)
					{
						list = list2;
						num = 1;
						continue;
					}
					goto IL_00de;
				case 1:
					list2 = list;
					TraceRt.WS((104065859));
					goto IL_00de;
				case 4:
					dictionary = ((PuppetOwnerComponent)(self)).PuppetDic;
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						num = 2;
						continue;
					}
					goto IL_00c6;
				case 2:
					dictionary = dictionary2;
					TraceRt.WS((ExprUtility.Xor((-1234108478), (-1201294213))));
					goto IL_00c6;
				case 3:
					{
						list.Clear();
						EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterLogicEvent((Action<Evt_ChangeTeamMainMember>)(new Action<Evt_ChangeTeamMainMember>(self.OnTeamChangeMainMember)));
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterLogicEvent((Action<Evt_TeamMemberStateChange>)(new Action<Evt_TeamMemberStateChange>(self.OnTeamMemberStateChange)));
						return;
					}
					IL_00de:
					list = list2;
					num = 3;
					continue;
					IL_00c6:
					dictionary2 = dictionary;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((53325620));
			goto IL_007c;
		}

		[EntitySystem]
		private static void Reset(this PuppetOwnerComponent self)
		{
		}

		public static void ReInit(this PuppetOwnerComponent self, bool bResetFSM)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			PuppetInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PuppetOwnerComponent)(self)).ShowAllPuppet((((byte)(1))) != 0, (((byte)(0))) != 0);
					PuppetOwnerComponentSystem.RevetFollowUnit((PuppetOwnerComponent)(self));
					((PuppetOwnerComponent)(self)).FreshAllPuppet((((byte)(1))) != 0);
					if (bResetFSM)
					{
						goto IL_0090;
					}
					return;
				case 0:
				{
					Dictionary<string, PuppetInfo>.ValueCollection.Enumerator enumerator = ((PuppetOwnerComponent)(self)).PuppetDic.Values.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current.puppet != null)
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								case 0:
									((FSMComponent)(((Entity)(current.puppet)).GetComponent<FSMComponent>())).RestartFSM();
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
				IL_0090:
				num = 0;
			}
			TraceRt.E1((404119626), (bResetFSM ? 1 : 0));
			goto IL_001c;
		}

		internal static void PrepareOpeningPuppets(this PuppetOwnerComponent self, bool ownerShown, List<Unit> openingUnits)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0052;
			IL_0052:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num10 = default;
			PuppetOwnerComponent puppetOwnerComponent3 = default;
			int num2 = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			PuppetInfo puppetInfo4 = default;
			Dictionary<EStateTag, int> dictionary2 = default;
			List<string> list3 = default;
			PuppetInfo puppetInfo5 = default;
			PuppetInfo puppetInfo11 = default;
			PuppetInfo puppetInfo12 = default;
			int num7 = default;
			PuppetInfo puppetInfo8 = default;
			PuppetInfo puppetInfo10 = default;
			int num6 = default;
			Unit puppet = default;
			int num4 = default;
			PuppetInfo puppetInfo2 = default;
			Unit unit2 = default;
			List<Unit> list2 = default;
			while (true)
			{
				PuppetOwnerComponent puppetOwnerComponent4;
				int num11;
				PuppetOwnerComponent puppetOwnerComponent2;
				int num9;
				switch (num)
				{
				case 0:
					puppetOwnerComponent4 = self;
					num11 = (ownerShown ? 1 : 0);
					if (TraceRt.On)
					{
						num10 = num11;
						puppetOwnerComponent3 = puppetOwnerComponent4;
						num = 4;
						continue;
					}
					goto IL_00d1;
				case 4:
					puppetOwnerComponent4 = puppetOwnerComponent3;
					num11 = TraceRt.WI((num10), (143070496));
					goto IL_00d1;
				case 3:
					puppetOwnerComponent3.bShow = (byte)num10 != 0;
					puppetOwnerComponent2 = self;
					num9 = 0;
					if (TraceRt.On)
					{
						num2 = num9;
						puppetOwnerComponent = puppetOwnerComponent2;
						num = 2;
						continue;
					}
					goto IL_00ef;
				case 2:
					puppetOwnerComponent2 = puppetOwnerComponent;
					num9 = TraceRt.WI((num2), (525969834));
					goto IL_00ef;
				case 5:
					{
						puppetOwnerComponent.bHasEvent = (byte)num2 != 0;
						((PuppetOwnerComponent)(self)).DeltaMotionWarp = (TSVector.zero);
						List<string>.Enumerator enumerator = ((PuppetOwnerComponent)(self)).PuppetKeyList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 12;
								while (true)
								{
									PuppetInfo puppetInfo6;
									List<string> list4;
									PuppetInfo puppetInfo13;
									PuppetInfo puppetInfo14;
									int num8;
									PuppetInfo puppetInfo;
									int num3;
									List<Unit> list;
									Unit unit;
									PuppetInfo puppetInfo7;
									PuppetInfo puppetInfo9;
									int num5;
									PuppetInfo puppetInfo3;
									Dictionary<EStateTag, int> dictionary;
									switch (num)
									{
									case 5:
										puppetInfo6 = puppetInfo4;
										dictionary2.Clear();
										list4 = puppetInfo6.eventList;
										if (TraceRt.On)
										{
											list3 = list4;
											puppetInfo5 = puppetInfo6;
											num = 0;
											continue;
										}
										goto IL_03aa;
									case 0:
										puppetInfo6 = puppetInfo5;
										list4 = list3;
										TraceRt.WS((389802283));
										goto IL_03aa;
									case 10:
										puppetInfo13 = puppetInfo11;
										puppetInfo14 = puppetInfo12;
										num8 = TraceRt.WI((num7), (378530220));
										goto IL_03ca;
									case 3:
										puppetInfo13 = puppetInfo5;
										list3.Clear();
										puppetInfo14 = puppetInfo13;
										num8 = 1;
										if (TraceRt.On)
										{
											num7 = num8;
											puppetInfo12 = puppetInfo14;
											puppetInfo11 = puppetInfo13;
											num = 10;
											continue;
										}
										goto IL_03ca;
									case 4:
										puppetInfo = puppetInfo8;
										puppetInfo10.followMode = (EPuppetFollowMode)num6;
										((Unit)(puppet)).FollowUnit = (Unit)(((Unit)(puppet)).RootUnit);
										num3 = (ownerShown ? 1 : 0);
										if (TraceRt.On)
										{
											num4 = num3;
											puppetInfo2 = puppetInfo;
											num = 7;
											continue;
										}
										goto IL_040c;
									case 2:
										puppetInfo2.bShow = (byte)num4 != 0;
										((Unit)(puppet)).SetLogicActive(((ownerShown ? ((byte)1) : ((byte)0))) != 0);
										((Unit)(puppet)).ResetBattlePauseFlags(((((ownerShown ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (EPauseFlag)(1));
										list = openingUnits;
										unit = puppet;
										if (TraceRt.On)
										{
											unit2 = unit;
											list2 = list;
											num = 13;
											continue;
										}
										break;
									case 12:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 6;
										continue;
									case 9:
										puppetInfo7 = puppetInfo11;
										puppetInfo12.bAlive = (byte)num7 != 0;
										puppetInfo9 = puppetInfo7;
										num5 = 0;
										if (TraceRt.On)
										{
											num6 = num5;
											puppetInfo10 = puppetInfo9;
											puppetInfo8 = puppetInfo7;
											num = 8;
											continue;
										}
										goto IL_03ec;
									case 11:
										puppetInfo3 = puppetInfo4;
										dictionary = dictionary2;
										TraceRt.WS((ExprUtility.Multiply((-404817487), (-694120953))));
										goto IL_038c;
									case 8:
										puppetInfo7 = puppetInfo8;
										puppetInfo9 = puppetInfo10;
										num5 = TraceRt.WI((num6), (ExprUtility.Add((-219932643), (627330989))));
										goto IL_03ec;
									default:
									{
										string current = enumerator.Current;
										puppetInfo3 = ((PuppetOwnerComponent)(self)).PuppetDic[current];
										puppet = puppetInfo3.puppet;
										dictionary = puppetInfo3.stateList;
										if (TraceRt.On)
										{
											dictionary2 = dictionary;
											puppetInfo4 = puppetInfo3;
											num = 11;
											continue;
										}
										goto IL_038c;
									}
									case 13:
										list = list2;
										unit = unit2;
										TraceRt.WS((90415631));
										break;
									case 1:
										goto end_IL_0133;
									case 7:
										{
											puppetInfo = puppetInfo2;
											num3 = TraceRt.WI((num4), (71301811));
											goto IL_040c;
										}
										IL_03aa:
										list3 = list4;
										puppetInfo5 = puppetInfo6;
										num = 3;
										continue;
										IL_038c:
										dictionary2 = dictionary;
										puppetInfo4 = puppetInfo3;
										num = 5;
										continue;
										IL_03ec:
										num6 = num5;
										puppetInfo10 = puppetInfo9;
										puppetInfo8 = puppetInfo7;
										num = 4;
										continue;
										IL_03ca:
										num7 = num8;
										puppetInfo12 = puppetInfo14;
										puppetInfo11 = puppetInfo13;
										num = 9;
										continue;
										IL_040c:
										num4 = num3;
										puppetInfo2 = puppetInfo;
										num = 2;
										continue;
									}
									unit2 = unit;
									list2 = list;
									num = 1;
									continue;
									end_IL_0133:
									break;
								}
								list2.Add(unit2);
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
					IL_00d1:
					num10 = num11;
					puppetOwnerComponent3 = puppetOwnerComponent4;
					num = 3;
					continue;
					IL_00ef:
					num2 = num9;
					puppetOwnerComponent = puppetOwnerComponent2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((-1154347857), (1094611604))), (ownerShown ? 1 : 0));
			goto IL_0052;
		}

		public static void RegisterPuppet(this PuppetOwnerComponent self, string key, Unit puppet)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_003f;
			IL_003f:
			num = 2;
			goto IL_000b;
			IL_000b:
			PuppetInfo puppetInfo2 = default;
			Unit unit2 = default;
			PuppetInfo puppetInfo7 = default;
			int num3 = default;
			PuppetInfo puppetInfo4 = default;
			PuppetInfo puppetInfo6 = default;
			object obj4 = default;
			Dictionary<string, PuppetInfo> dictionary2 = default;
			List<string> list2 = default;
			object obj2 = default;
			while (true)
			{
				PuppetInfo puppetInfo3;
				int num2;
				Dictionary<string, PuppetInfo> dictionary;
				object obj3;
				PuppetInfo puppetInfo5;
				PuppetInfo puppetInfo;
				Unit unit;
				List<string> list;
				object obj;
				switch (num)
				{
				case 3:
					puppetInfo2.puppet = unit2;
					puppetInfo3 = puppetInfo7;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						puppetInfo4 = puppetInfo3;
						num = 7;
						continue;
					}
					goto IL_0239;
				case 5:
					puppetInfo4.bAlive = (byte)num3 != 0;
					dictionary = ((PuppetOwnerComponent)(self)).PuppetDic;
					obj3 = key;
					puppetInfo5 = puppetInfo7;
					if (TraceRt.On)
					{
						puppetInfo6 = puppetInfo5;
						obj4 = obj3;
						dictionary2 = dictionary;
						num = 4;
						continue;
					}
					goto IL_0259;
				case 2:
					if (!((PuppetOwnerComponent)(self)).PuppetDic.ContainsKey(key))
					{
						num = 1;
						continue;
					}
					return;
				case 9:
					list2.Add((string)obj2);
					puppetInfo7 = new PuppetInfo();
					puppetInfo = puppetInfo7;
					unit = puppet;
					if (TraceRt.On)
					{
						unit2 = unit;
						puppetInfo2 = puppetInfo;
						num = 6;
						continue;
					}
					goto IL_021b;
				case 0:
					dictionary2.Add((string)obj4, puppetInfo6);
					BattleTestSession.Emit((Entity)(((Entity)(self)).GetParent<Unit>()), (string)("puppet.created"), (((Unit)(puppet)).ConfigId), (default), (Entity)(puppet), (0), (0), (default), (default), (string)(null));
					return;
				case 1:
					list = ((PuppetOwnerComponent)(self)).PuppetKeyList;
					obj = key;
					if (TraceRt.On)
					{
						obj2 = obj;
						list2 = list;
						num = 10;
						continue;
					}
					goto IL_01fd;
				case 4:
					dictionary = dictionary2;
					obj3 = obj4;
					puppetInfo5 = puppetInfo6;
					TraceRt.WS((210576963));
					goto IL_0259;
				case 7:
					puppetInfo3 = puppetInfo4;
					num2 = TraceRt.WI((num3), (195638813));
					goto IL_0239;
				case 10:
					list = list2;
					obj = obj2;
					TraceRt.WS((521830091));
					goto IL_01fd;
				case 6:
					{
						puppetInfo = puppetInfo2;
						unit = unit2;
						TraceRt.WO((unit), (86586715));
						goto IL_021b;
					}
					IL_0239:
					num3 = num2;
					puppetInfo4 = puppetInfo3;
					num = 5;
					continue;
					IL_01fd:
					obj2 = obj;
					list2 = list;
					num = 9;
					continue;
					IL_0259:
					puppetInfo6 = puppetInfo5;
					obj4 = obj3;
					dictionary2 = dictionary;
					num = 0;
					continue;
					IL_021b:
					unit2 = unit;
					puppetInfo2 = puppetInfo;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((225089040));
			goto IL_003f;
		}

		public static void HiddenAllPuppetWithCheckAssistantState(this PuppetOwnerComponent self, bool bIgnoreEff = false, bool bFromSyncOwnerShowState = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0073;
			IL_0073:
			num = 4;
			goto IL_0008;
			IL_0008:
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			int num5 = default;
			PuppetInfo puppetInfo2 = default;
			int num3 = default;
			while (true)
			{
				PuppetOwnerComponent puppetOwnerComponent;
				int num4;
				switch (num)
				{
				case 0:
					puppetOwnerComponent = puppetOwnerComponent2;
					num4 = TraceRt.WI((num5), (437077982));
					goto IL_00bd;
				case 2:
					puppetOwnerComponent2.bShow = (byte)num5 != 0;
					goto IL_01c6;
				case 1:
					puppetOwnerComponent = self;
					num4 = 0;
					if (TraceRt.On)
					{
						num5 = num4;
						puppetOwnerComponent2 = puppetOwnerComponent;
						num = 0;
						continue;
					}
					goto IL_00bd;
				case 4:
					num = ((!bFromSyncOwnerShowState) ? 5 : 1);
					continue;
				case 5:
					{
						List<string>.Enumerator enumerator = ((PuppetOwnerComponent)(self)).PuppetKeyList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0137:
								num = 0;
								while (true)
								{
									PuppetInfo puppetInfo;
									int num2;
									switch (num)
									{
									case 1:
										goto IL_00fe;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00e4;
									case 3:
										puppetInfo = puppetInfo2;
										num2 = TraceRt.WI((num3), (139532622));
										break;
									default:
									{
										string current = enumerator.Current;
										puppetInfo = ((PuppetOwnerComponent)(self)).PuppetDic[current];
										num2 = 0;
										if (TraceRt.On)
										{
											num3 = num2;
											puppetInfo2 = puppetInfo;
											num = 3;
											continue;
										}
										break;
									}
									}
									num3 = num2;
									puppetInfo2 = puppetInfo;
									num = 1;
									continue;
									IL_00fe:
									puppetInfo2.bAlive = (byte)num3 != 0;
									goto IL_0137;
									continue;
									end_IL_00e4:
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
						goto IL_01c6;
					}
					IL_01c6:
					switch (0)
					{
					}
					((PuppetOwnerComponent)(self)).FreshAllPuppet(((bIgnoreEff ? ((byte)1) : ((byte)0))) != 0);
					return;
					IL_00bd:
					num5 = num4;
					puppetOwnerComponent2 = puppetOwnerComponent;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E2((0x4C3D51CD ^ 1591327703), (bIgnoreEff ? 1 : 0), (bFromSyncOwnerShowState ? 1 : 0));
			goto IL_0073;
		}

		public static void ShowAllPuppet(this PuppetOwnerComponent self, bool bIgnoreEff, bool bFromSyncOwnerShowState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 5;
			goto IL_0008;
			IL_0008:
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			int num5 = default;
			PuppetInfo puppetInfo2 = default;
			int num3 = default;
			while (true)
			{
				PuppetOwnerComponent puppetOwnerComponent;
				int num4;
				switch (num)
				{
				case 0:
					puppetOwnerComponent2.bShow = (byte)num5 != 0;
					goto IL_01c3;
				case 5:
					num = (bFromSyncOwnerShowState ? 1 : 2);
					continue;
				case 4:
					puppetOwnerComponent = puppetOwnerComponent2;
					num4 = TraceRt.WI((num5), (364003219));
					goto IL_00ba;
				case 1:
					puppetOwnerComponent = self;
					num4 = 1;
					if (TraceRt.On)
					{
						num5 = num4;
						puppetOwnerComponent2 = puppetOwnerComponent;
						num = 4;
						continue;
					}
					goto IL_00ba;
				case 2:
					{
						List<string>.Enumerator enumerator = ((PuppetOwnerComponent)(self)).PuppetKeyList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0103:
								num = 0;
								while (true)
								{
									PuppetInfo puppetInfo;
									int num2;
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00e1;
									case 2:
										goto IL_0116;
									case 3:
										puppetInfo = puppetInfo2;
										num2 = TraceRt.WI((num3), (7177488));
										break;
									default:
									{
										string current = enumerator.Current;
										puppetInfo = ((PuppetOwnerComponent)(self)).PuppetDic[current];
										num2 = 1;
										if (TraceRt.On)
										{
											num3 = num2;
											puppetInfo2 = puppetInfo;
											num = 3;
											continue;
										}
										break;
									}
									}
									num3 = num2;
									puppetInfo2 = puppetInfo;
									num = 2;
									continue;
									IL_0116:
									puppetInfo2.bAlive = (byte)num3 != 0;
									goto IL_0103;
									continue;
									end_IL_00e1:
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
						goto IL_01c3;
					}
					IL_01c3:
					switch (0)
					{
					}
					((PuppetOwnerComponent)(self)).FreshAllPuppet(((bIgnoreEff ? ((byte)1) : ((byte)0))) != 0);
					return;
					IL_00ba:
					num5 = num4;
					puppetOwnerComponent2 = puppetOwnerComponent;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E2((331012418), (bIgnoreEff ? 1 : 0), (bFromSyncOwnerShowState ? 1 : 0));
			goto IL_004a;
		}

		public static void FreshAllPuppet(this PuppetOwnerComponent self, bool bIgnoreEff)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= ((PuppetOwnerComponent)(self)).PuppetKeyList.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					string text = ((PuppetOwnerComponent)(self)).PuppetKeyList[num2];
					PuppetOwnerComponentSystem.FreshFollowUnitAndShowState((PuppetOwnerComponent)(self), (string)(text), ((bIgnoreEff ? ((byte)1) : ((byte)0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0020;
				}
				case 3:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0020;
					}
					IL_0020:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((322329232), (bIgnoreEff ? 1 : 0));
			goto IL_0040;
		}

		public static void ResetAllPuppetPos(this PuppetOwnerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00f0;
			IL_00f0:
			num = 4;
			goto IL_0008;
			IL_0008:
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PuppetOwnerComponent)(self)).ResetPuppetPos((string)(text));
					goto IL_00da;
				case 3:
					text = ((PuppetOwnerComponent)(self)).PuppetKeyList[num2];
					if (((PuppetOwnerComponent)(self)).PuppetDic[text].puppet != null)
					{
						num = 2;
						continue;
					}
					goto IL_00da;
				case 4:
					num2 = 0;
					goto IL_0028;
				case 1:
					if (num2 < ((PuppetOwnerComponent)(self)).PuppetKeyList.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0028;
					}
					IL_0028:
					num = 1;
					continue;
					IL_00da:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((288707028));
			goto IL_00f0;
		}

		public static void ResetPuppetPos(this PuppetOwnerComponent self, string key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_00ed;
			IL_00ed:
			num = 0;
			goto IL_000c;
			IL_000c:
			Unit puppet = default;
			Unit unit = default;
			CPuppetFollowInfo cPuppetFollowInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					puppet = ((PuppetOwnerComponent)(self)).PuppetDic[key].puppet;
					unit = ((Entity)(self)).GetParent<Unit>();
					cPuppetFollowInfo = ((TbPuppetFollowInfo)(((Tables)(CfgManager.tables)).TbPuppetFollowInfo)).Get((((Unit)(puppet)).ConfigId), (((Unit)(unit)).ConfigId));
					num = ((cPuppetFollowInfo == null) ? 1 : 2);
					continue;
				case 1:
					Log.LogError((string)("傀儡的跟随信息为空，puppetId={0}，characterId={1}"), (((Unit)(puppet)).ConfigId), (((Unit)(unit)).ConfigId));
					return;
				case 2:
				{
					PhysicsComponent physicsComponent = ((Entity)(puppet)).GetComponent<PhysicsComponent>();
					TSVector tSVector = (((Unit)(unit)).Position) + ((((Unit)(unit)).Rotation) * (new TSVector(((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetX, ((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetY, ((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetZ)));
					((PhysicsComponent)(physicsComponent)).SetPositionAndRotation((tSVector), (((Unit)(unit)).Rotation), (((byte)(1))) != 0);
					return;
				}
				}
				break;
			}
			TraceRt.E0((0x5752F34A ^ 1565815371));
			goto IL_00ed;
		}

		public static int GetPuppetAliveCnt(this PuppetOwnerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				int num2 = 0;
				List<string>.Enumerator enumerator = ((PuppetOwnerComponent)(self)).PuppetKeyList.GetEnumerator();
				try
				{
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								string current = enumerator.Current;
								if (((PuppetOwnerComponent)(self)).PuppetDic[current].bAlive)
								{
									num = 1;
									continue;
								}
								break;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return num2;
							case 1:
								num2 += 1;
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
			TraceRt.E0((ExprUtility.Add((984686793), (-484822035))));
			goto IL_0049;
		}

		public static void SetPuppetAliveState(this PuppetOwnerComponent self, string key, bool bAlive)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0051;
			IL_0051:
			num = 8;
			goto IL_000c;
			IL_000c:
			Unit unit2 = default;
			PuppetInfo puppetInfo = default;
			int num2 = default;
			Unit unit4 = default;
			object obj2 = default;
			while (true)
			{
				Unit unit5;
				string text;
				PuppetInfo puppetInfo2;
				int num4;
				switch (num)
				{
				case 7:
					unit5 = unit2;
					text = "puppet.consumed";
					goto IL_026f;
				case 4:
				{
					puppetInfo.bAlive = (byte)num2 != 0;
					Unit unit = ((Entity)(self)).GetParent<Unit>();
					if (!bAlive)
					{
						unit2 = unit;
						num = 7;
					}
					else
					{
						unit2 = unit;
						num = 2;
					}
					continue;
				}
				case 1:
					puppetInfo2 = puppetInfo;
					num4 = TraceRt.WI((num2), (ExprUtility.Add((1802265545), (-1799534099))));
					goto IL_0243;
				case 3:
					puppetInfo2 = ((PuppetOwnerComponent)(self)).PuppetDic[key];
					num4 = (bAlive ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num4;
						puppetInfo = puppetInfo2;
						num = 1;
						continue;
					}
					goto IL_0243;
				case 8:
					if (((PuppetOwnerComponent)(self)).PuppetDic.ContainsKey(key))
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					unit5 = unit2;
					text = "puppet.restored";
					goto IL_026f;
				case 0:
				{
					Unit unit3 = unit4;
					object obj = obj2;
					int num3 = ((Unit)(((PuppetOwnerComponent)(self)).PuppetDic[key].puppet)).ConfigId;
					Entity puppet = ((PuppetOwnerComponent)(self)).PuppetDic[key].puppet;
					BattleTestSession.Emit((Entity)(unit3), (string)(obj), (num3), (default), (Entity)(puppet), (0), (0), (default), (default), (string)(null));
					Unit owner = ((Entity)(self)).GetParent<Unit>();
					PuppetOwnerComponentSystem.FreshFollowUnitAndShowState((PuppetOwnerComponent)(self), (string)(key), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnPuppetLiveStateChange
					{
						owner = owner,
						puppet = ((PuppetOwnerComponent)(self)).PuppetDic[key].puppet,
						bAlive = bAlive
					}));
					return;
				}
				case 6:
					{
						if (((PuppetOwnerComponent)(self)).PuppetDic[key].bAlive != bAlive)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_026f:
					obj2 = text;
					unit4 = unit5;
					num = 0;
					continue;
					IL_0243:
					num2 = num4;
					puppetInfo = puppetInfo2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((451200689), (bAlive ? 1 : 0));
			goto IL_0051;
		}

		private static void SetPuppetShowState(this PuppetOwnerComponent self, string key, bool newState, bool bIgnoreEff)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_01cd;
			IL_01cd:
			num = 5;
			goto IL_000c;
			IL_000c:
			PuppetInfo puppetInfo2 = default;
			int num3 = default;
			bool flag = default;
			TeamEntity teamEntity = default;
			Unit puppet = default;
			while (true)
			{
				PuppetInfo puppetInfo;
				int num2;
				switch (num)
				{
				case 4:
					puppetInfo2.bShow = (byte)num3 != 0;
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_SetGoShowState
					{
						bShow = flag,
						IgnoreTS = ((TeamEntity)(teamEntity)).bInForceChange,
						bIgnoreEff = bIgnoreEff,
						unit = puppet
					}));
					((Unit)(puppet)).SetBattlePause(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (EPauseFlag)(1));
					return;
				case 5:
					if (((PuppetOwnerComponent)(self)).PuppetDic.ContainsKey(key))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					puppet = ((PuppetOwnerComponent)(self)).PuppetDic[key].puppet;
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(puppet)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(puppet));
					flag = ((PuppetOwnerComponent)(self)).PuppetDic[key].bAlive & newState;
					if (((PuppetOwnerComponent)(self)).PuppetDic[key].bShow != flag)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					puppetInfo = puppetInfo2;
					num2 = TraceRt.WI((num3), (ExprUtility.Multiply((1789067289), (-1229605673))));
					goto IL_01e9;
				case 3:
					{
						puppetInfo = ((PuppetOwnerComponent)(self)).PuppetDic[key];
						num2 = (flag ? 1 : 0);
						if (TraceRt.On)
						{
							num3 = num2;
							puppetInfo2 = puppetInfo;
							num = 1;
							continue;
						}
						goto IL_01e9;
					}
					IL_01e9:
					num3 = num2;
					puppetInfo2 = puppetInfo;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E2((ExprUtility.Xor((1315934619), (1172875907))), (newState ? 1 : 0), (bIgnoreEff ? 1 : 0));
			goto IL_01cd;
		}

		public static void InputKey(this PuppetOwnerComponent self, Unit followUnit, string key, EInputKey vkey)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00c7;
			IL_00c7:
			num = 5;
			goto IL_000b;
			IL_000b:
			Unit puppet = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((PuppetOwnerComponent)(self)).PuppetDic.ContainsKey(key))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					if (!((Unit)(puppet)).BattlePause)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					((VirtualInputComponent)(((Entity)(puppet)).GetComponent<VirtualInputComponent>())).OnTap(((int)vkey));
					((FSMComponent)(((Entity)(puppet)).GetComponent<FSMComponent>())).CheckAnyState();
					return;
				case 1:
					if (((Unit)(puppet)).FollowUnit == followUnit)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
				{
					PuppetInfo puppetInfo = ((PuppetOwnerComponent)(self)).PuppetDic[key];
					puppet = puppetInfo.puppet;
					if (puppetInfo.bAlive)
					{
						num = 1;
						continue;
					}
					return;
				}
				}
				break;
			}
			TraceRt.E0((0x2AFA4DC8 ^ 857766535));
			goto IL_00c7;
		}

		public static void InputKey(this PuppetOwnerComponent self, int puppetConfigId, EInputKey vkey)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_002c;
			IL_002c:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				Dictionary<string, PuppetInfo>.Enumerator enumerator = ((PuppetOwnerComponent)(self)).PuppetDic.GetEnumerator();
				try
				{
					PuppetInfo value = default;
					Unit puppet = default;
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (value.bAlive)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 4:
								((VirtualInputComponent)(((Entity)(puppet)).GetComponent<VirtualInputComponent>())).OnTap(((int)vkey));
								((FSMComponent)(((Entity)(puppet)).GetComponent<FSMComponent>())).CheckAnyState();
								break;
							default:
								value = enumerator.Current.Value;
								puppet = value.puppet;
								if (((Unit)(puppet)).ConfigId == puppetConfigId)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (!((Unit)(puppet)).BattlePause)
								{
									num = 4;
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
			TraceRt.E1((244292937), (puppetConfigId));
			goto IL_002c;
		}

		public static string GetPuppetKey(this PuppetOwnerComponent self, Unit puppet)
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
				List<string>.Enumerator enumerator = ((PuppetOwnerComponent)(self)).PuppetKeyList.GetEnumerator();
				try
				{
					string current = default;
					while (true)
					{
						IL_0076:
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
								goto end_IL_0062;
							case 2:
								return current;
							}
							current = enumerator.Current;
							if (((PuppetOwnerComponent)(self)).PuppetDic[current].puppet == puppet)
							{
								num = 2;
								continue;
							}
							goto IL_0076;
							continue;
							end_IL_0062:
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
				return null;
			}
			}
			TraceRt.E0((0x6D3BFCE2 ^ 2049202491));
			goto IL_002f;
		}

		public static void ClearPuppetState(this PuppetOwnerComponent self, Unit puppet)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0084;
			IL_0084:
			num = 2;
			goto IL_0008;
			IL_0008:
			string text = default;
			Dictionary<EStateTag, int> dictionary2 = default;
			while (true)
			{
				Dictionary<EStateTag, int> dictionary;
				switch (num)
				{
				case 2:
					text = ((PuppetOwnerComponent)(self)).GetPuppetKey((Unit)(puppet));
					if (text != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					dictionary2.Clear();
					return;
				case 0:
					dictionary = dictionary2;
					TraceRt.WS((35354207));
					goto IL_00ba;
				case 1:
					{
						dictionary = ((PuppetOwnerComponent)(self)).PuppetDic[text].stateList;
						if (TraceRt.On)
						{
							dictionary2 = dictionary;
							num = 0;
							continue;
						}
						goto IL_00ba;
					}
					IL_00ba:
					dictionary2 = dictionary;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((262510917));
			goto IL_0084;
		}

		public static void SetPuppetState(this PuppetOwnerComponent self, Unit puppet, EStateTag state, bool bSet)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_01c5;
			IL_01c5:
			num = 9;
			goto IL_000b;
			IL_000b:
			string text = default;
			int num2 = default;
			int num4 = default;
			Dictionary<EStateTag, int> dictionary = default;
			Dictionary<EStateTag, int> dictionary6 = default;
			int num14 = default;
			int num13 = default;
			Dictionary<EStateTag, int> dictionary4 = default;
			int num7 = default;
			int num9 = default;
			while (true)
			{
				Dictionary<EStateTag, int> dictionary2;
				int num5;
				int num3;
				Dictionary<EStateTag, int> dictionary3;
				int num6;
				int num8;
				Dictionary<EStateTag, int> dictionary5;
				int num11;
				int num12;
				switch (num)
				{
				case 3:
					dictionary2 = ((PuppetOwnerComponent)(self)).PuppetDic[text].stateList;
					num5 = (int)state;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						num4 = num5;
						dictionary = dictionary2;
						num = 8;
						continue;
					}
					goto IL_024d;
				case 11:
					dictionary6[(EStateTag)num14] = num13;
					return;
				case 10:
					dictionary3 = dictionary4;
					num6 = num7;
					num8 = num9;
					TraceRt.WS((31098038));
					goto IL_026f;
				case 1:
					dictionary[(EStateTag)num4] = num2;
					goto IL_0043;
				case 4:
				{
					dictionary3 = ((PuppetOwnerComponent)(self)).PuppetDic[text].stateList;
					EStateTag eStateTag = state;
					int num10 = dictionary3[eStateTag];
					num6 = (int)eStateTag;
					num8 = ExprUtility.Add((num10), (1));
					if (TraceRt.On)
					{
						num9 = num8;
						num7 = num6;
						dictionary4 = dictionary3;
						num = 10;
						continue;
					}
					goto IL_026f;
				}
				case 5:
					dictionary5 = dictionary6;
					num11 = num14;
					num12 = num13;
					TraceRt.WS((210196778));
					goto IL_0291;
				case 6:
				{
					dictionary5 = ((PuppetOwnerComponent)(self)).PuppetDic[text].stateList;
					EStateTag eStateTag = state;
					int num10 = dictionary5[eStateTag];
					num11 = (int)eStateTag;
					num12 = ExprUtility.Subtract((num10), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (TraceRt.On)
					{
						num13 = num12;
						num14 = num11;
						dictionary6 = dictionary5;
						num = 5;
						continue;
					}
					goto IL_0291;
				}
				case 2:
					dictionary4[(EStateTag)num7] = num9;
					return;
				case 7:
					if (!((PuppetOwnerComponent)(self)).PuppetDic[text].stateList.ContainsKey(state))
					{
						num = 3;
						continue;
					}
					goto IL_0043;
				case 8:
					dictionary2 = dictionary;
					num5 = num4;
					num3 = num2;
					TraceRt.WS((475193229 ^ 0xF685657));
					goto IL_024d;
				case 9:
					{
						text = ((PuppetOwnerComponent)(self)).GetPuppetKey((Unit)(puppet));
						if (text != null)
						{
							num = 7;
							continue;
						}
						return;
					}
					IL_024d:
					num2 = num3;
					num4 = num5;
					dictionary = dictionary2;
					num = 1;
					continue;
					IL_026f:
					num9 = num8;
					num7 = num6;
					dictionary4 = dictionary3;
					num = 2;
					continue;
					IL_0291:
					num13 = num12;
					num14 = num11;
					dictionary6 = dictionary5;
					num = 11;
					continue;
					IL_0043:
					num = (bSet ? 4 : 6);
					continue;
				}
				break;
			}
			TraceRt.E1((763796640 ^ 0x23AB4CC7), (bSet ? 1 : 0));
			goto IL_01c5;
		}

		public static bool IsPuppetAlive(this PuppetOwnerComponent self, string key)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((PuppetOwnerComponent)(self)).PuppetDic[key].bAlive;
				case 1:
					return (byte)(0) != 0;
				}
				num = (((PuppetOwnerComponent)(self)).PuppetDic.ContainsKey(key) ? 0 : 1);
			}
		}

		public static bool IsPuppetInState(this PuppetOwnerComponent self, string key, EStateTag state)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = (((PuppetOwnerComponent)(self)).PuppetDic[key].stateList.ContainsKey(state) ? 0 : 2);
					break;
				case 0:
					return ((PuppetOwnerComponent)(self)).PuppetDic[key].stateList[state] > 0;
				default:
					num = ((!((PuppetOwnerComponent)(self)).PuppetDic.ContainsKey(key)) ? 4 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static void RecordPuppetEvent(this PuppetOwnerComponent self, Unit puppet, string eventStr)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_009d;
			IL_009d:
			num = 1;
			goto IL_000b;
			IL_000b:
			List<string> list2 = default;
			object obj2 = default;
			int num3 = default;
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			string text = default;
			while (true)
			{
				PuppetOwnerComponent puppetOwnerComponent;
				int num2;
				List<string> list;
				object obj;
				switch (num)
				{
				case 3:
					list2.Add((string)obj2);
					puppetOwnerComponent = self;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						puppetOwnerComponent2 = puppetOwnerComponent;
						num = 2;
						continue;
					}
					goto IL_0139;
				case 1:
					text = ((PuppetOwnerComponent)(self)).GetPuppetKey((Unit)(puppet));
					if (text != null)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					puppetOwnerComponent2.bHasEvent = (byte)num3 != 0;
					return;
				case 0:
					list = ((PuppetOwnerComponent)(self)).PuppetDic[text].eventList;
					obj = eventStr;
					if (TraceRt.On)
					{
						obj2 = obj;
						list2 = list;
						num = 4;
						continue;
					}
					goto IL_011d;
				case 2:
					puppetOwnerComponent = puppetOwnerComponent2;
					num2 = TraceRt.WI((num3), (483536662));
					goto IL_0139;
				case 4:
					{
						list = list2;
						obj = obj2;
						TraceRt.WS((365642630));
						goto IL_011d;
					}
					IL_011d:
					obj2 = obj;
					list2 = list;
					num = 3;
					continue;
					IL_0139:
					num3 = num2;
					puppetOwnerComponent2 = puppetOwnerComponent;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((179186094));
			goto IL_009d;
		}

		public static void FirePuppetEvent(this PuppetOwnerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00b9;
			IL_00b9:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			while (true)
			{
				PuppetOwnerComponent puppetOwnerComponent;
				int num2;
				switch (num)
				{
				case 2:
					if (self.bHasEvent)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					puppetOwnerComponent = self;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						puppetOwnerComponent2 = puppetOwnerComponent;
						num = 0;
						continue;
					}
					goto IL_00e8;
				case 3:
					puppetOwnerComponent2.bHasEvent = (byte)num3 != 0;
					return;
				case 0:
					{
						puppetOwnerComponent = puppetOwnerComponent2;
						num2 = TraceRt.WI((num3), (499945052));
						goto IL_00e8;
					}
					IL_00e8:
					num3 = num2;
					puppetOwnerComponent2 = puppetOwnerComponent;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((380495264));
			goto IL_00b9;
		}

		public static bool CheckPuppetEvent(this PuppetOwnerComponent self, bool bAny, string key, string eventStr)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (bAny)
					{
						goto IL_001c;
					}
					num = 3;
					goto IL_012e;
				case 1:
					{
						List<string>.Enumerator enumerator = ((PuppetOwnerComponent)(self)).PuppetKeyList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0094:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0080;
										}
										num = 2;
										continue;
									case 1:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									string current = enumerator.Current;
									if (((PuppetOwnerComponent)(self)).PuppetDic[current].eventList.Contains(eventStr))
									{
										num = 1;
										continue;
									}
									goto IL_0094;
									continue;
									end_IL_0080:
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
						goto IL_0197;
					}
					IL_0197:
					num = 1;
					goto IL_012e;
					IL_012e:
					while (true)
					{
						switch (num)
						{
						default:
							if (((PuppetOwnerComponent)(self)).PuppetDic.ContainsKey(key))
							{
								num = 2;
								continue;
							}
							break;
						case 0:
							return (byte)(1) != 0;
						case 2:
							if (((PuppetOwnerComponent)(self)).PuppetDic[key].eventList.Contains(eventStr))
							{
								num = 0;
								continue;
							}
							break;
						case 1:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						break;
					}
					goto IL_0197;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E1((ExprUtility.Multiply((1442934579), (1774230099))), (bAny ? 1 : 0));
			goto IL_003e;
		}

		public static void SetPuppetFollowState(this PuppetOwnerComponent self, string key, EPuppetFollowMode mode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0096;
			IL_0096:
			num = 2;
			goto IL_000b;
			IL_000b:
			PuppetInfo puppetInfo2 = default;
			int num3 = default;
			PuppetInfo value = default;
			while (true)
			{
				PuppetInfo puppetInfo;
				int num2;
				switch (num)
				{
				case 0:
					puppetInfo2.followMode = (EPuppetFollowMode)num3;
					PuppetOwnerComponentSystem.FreshFollowUnitAndShowState((PuppetOwnerComponent)(self), (string)(key), (((byte)(1))) != 0);
					return;
				case 3:
					if (value.followMode != mode)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					if (((PuppetOwnerComponent)(self)).PuppetDic.TryGetValue(key, out value))
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					puppetInfo = value;
					num2 = (int)mode;
					if (TraceRt.On)
					{
						num3 = num2;
						puppetInfo2 = puppetInfo;
						num = 5;
						continue;
					}
					goto IL_00e2;
				case 5:
					{
						puppetInfo = puppetInfo2;
						num2 = TraceRt.WI((num3), (353427923));
						goto IL_00e2;
					}
					IL_00e2:
					num3 = num2;
					puppetInfo2 = puppetInfo;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((102059074));
			goto IL_0096;
		}

		private static void FreshFollowUnitAndShowState(this PuppetOwnerComponent self, string key, bool bIgnoreEff)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_003c;
			IL_003c:
			num = 3;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			PuppetInfo value = default;
			bool flag = default;
			EPuppetFollowMode followMode = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					unit = ((Unit)(value.puppet)).FollowUnit;
					flag = (byte)(0) != 0;
					followMode = value.followMode;
					num = ((followMode == EPuppetFollowMode.Onwer) ? 6 : 5);
					continue;
				case 1:
				{
					Unit unit2 = ((Entity)(self)).GetParent<Unit>();
					int num2 = ((Unit)(value.puppet)).ConfigId;
					Entity entity = ((Unit)(value.puppet)).FollowUnit;
					BattleTestSession.Emit((Entity)(unit2), (string)("puppet.followChanged"), (num2), (default), (Entity)(entity), (0), (0), (default), (default), (string)(key));
					goto IL_015a;
				}
				case 7:
					PuppetOwnerComponentSystem.SetPuppetShowState((PuppetOwnerComponent)(self), (string)(key), ((flag ? ((byte)1) : ((byte)0))) != 0, ((bIgnoreEff ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 5:
					if (followMode != (EPuppetFollowMode)(1))
					{
						goto IL_01e9;
					}
					num = 2;
					continue;
				case 2:
				{
					TeamEntity teamEntity = ((TeamComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<TeamComponent>())).GetTeamByTeamID((((Unit)(value.puppet)).Group));
					((Unit)(value.puppet)).FollowUnit = (Unit)(((TeamEntity)(teamEntity)).GetCurMainMember());
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_01e9;
				}
				case 3:
					if (((PuppetOwnerComponent)(self)).PuppetDic.TryGetValue(key, out value))
					{
						num = 4;
						continue;
					}
					return;
				case 8:
					if (unit != ((Unit)(value.puppet)).FollowUnit)
					{
						num = 1;
						continue;
					}
					goto IL_015a;
				case 6:
					{
						((Unit)(value.puppet)).FollowUnit = (Unit)(((Unit)(value.puppet)).RootUnit);
						flag = self.bShow;
						goto IL_01e9;
					}
					IL_015a:
					num = 7;
					continue;
					IL_01e9:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((376638567), (bIgnoreEff ? 1 : 0));
			goto IL_003c;
		}

		private static void RevetFollowUnit(this PuppetOwnerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000c;
			}
			goto IL_01b2;
			IL_01b2:
			num = 10;
			goto IL_000c;
			IL_000c:
			string text = default;
			int num2 = default;
			PuppetInfo value = default;
			Dictionary<string, PuppetInfo> dictionary3 = default;
			object obj4 = default;
			PuppetInfo puppetInfo4 = default;
			int num4 = default;
			Dictionary<string, PuppetInfo> dictionary2 = default;
			object obj3 = default;
			PuppetInfo puppetInfo2 = default;
			List<string> list = default;
			object obj = default;
			List<string> list4 = default;
			int num6 = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			while (true)
			{
				Dictionary<string, PuppetInfo> dictionary4;
				object obj6;
				Dictionary<string, PuppetInfo> dictionary;
				object obj2;
				PuppetInfo puppetInfo;
				List<string> list2;
				object obj5;
				List<string> list3;
				int num5;
				PuppetInfo puppetInfo3;
				int num3;
				switch (num)
				{
				case 8:
					text = ((PuppetOwnerComponent)(self)).PuppetKeyList[num2];
					if (((PuppetOwnerComponent)(self)).PuppetDic.TryGetValue(text, out value))
					{
						num = 2;
						continue;
					}
					goto IL_0261;
				case 1:
					dictionary4 = dictionary3;
					obj6 = obj4;
					TraceRt.WS((381375172));
					goto IL_0394;
				case 17:
					puppetInfo4.followMode = (EPuppetFollowMode)num4;
					goto IL_0261;
				case 12:
					num2 = ExprUtility.Subtract((((PuppetOwnerComponent)(self)).PuppetKeyList.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00b5;
				case 0:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 8;
					continue;
				case 10:
					if (((PuppetOwnerComponent)(self)).PuppetKeyList.Count == 0)
					{
						return;
					}
					num = 12;
					continue;
				case 18:
					dictionary = dictionary2;
					obj2 = obj3;
					puppetInfo = puppetInfo2;
					TraceRt.WS((297462615));
					goto IL_03d6;
				case 3:
					dictionary2.Add((string)obj3, puppetInfo2);
					goto IL_017b;
				case 5:
					list2 = list;
					obj5 = obj;
					TraceRt.WS((49170365));
					goto IL_03b4;
				case 6:
					list3 = list4;
					num5 = num6;
					TraceRt.WS((62897747));
					goto IL_0374;
				case 7:
					list4.RemoveAt(num6);
					dictionary4 = ((PuppetOwnerComponent)(self)).PuppetDic;
					obj6 = text;
					if (TraceRt.On)
					{
						obj4 = obj6;
						dictionary3 = dictionary4;
						num = 1;
						continue;
					}
					goto IL_0394;
				case 13:
					list3 = ((PuppetOwnerComponent)(self)).PuppetKeyList;
					num5 = num2;
					if (TraceRt.On)
					{
						num6 = num5;
						list4 = list3;
						num = 6;
						continue;
					}
					goto IL_0374;
				case 2:
					if (((Unit)(value.puppet)).RootUnit != ((Unit)(value.puppet)).FollowUnit)
					{
						num = 9;
						continue;
					}
					goto IL_0261;
				case 16:
					dictionary3.Remove((string)obj4);
					list2 = ((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetKeyList;
					obj5 = text;
					if (TraceRt.On)
					{
						obj = obj5;
						list = list2;
						num = 5;
						continue;
					}
					goto IL_03b4;
				case 15:
					num2 -= 1;
					goto IL_00b5;
				case 4:
					puppetInfo3 = puppetInfo4;
					num3 = TraceRt.WI((num4), (479058300));
					goto IL_03f8;
				case 14:
					((Unit)(value.puppet)).FollowUnit = (Unit)(((Unit)(value.puppet)).RootUnit);
					puppetInfo3 = value;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						puppetInfo4 = puppetInfo3;
						num = 4;
						continue;
					}
					goto IL_03f8;
				case 19:
					list.Add((string)obj);
					dictionary = ((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetDic;
					obj2 = text;
					puppetInfo = value;
					if (TraceRt.On)
					{
						puppetInfo2 = puppetInfo;
						obj3 = obj2;
						dictionary2 = dictionary;
						num = 18;
						continue;
					}
					goto IL_03d6;
				case 9:
					{
						puppetOwnerComponent = ((Entity)(((Unit)(value.puppet)).RootUnit)).GetComponent<PuppetOwnerComponent>();
						if (self != puppetOwnerComponent)
						{
							num = 13;
							continue;
						}
						goto IL_017b;
					}
					IL_0261:
					num = 15;
					continue;
					IL_03f8:
					num4 = num3;
					puppetInfo4 = puppetInfo3;
					num = 17;
					continue;
					IL_00b5:
					num = 0;
					continue;
					IL_0394:
					obj4 = obj6;
					dictionary3 = dictionary4;
					num = 16;
					continue;
					IL_0374:
					num6 = num5;
					list4 = list3;
					num = 7;
					continue;
					IL_03b4:
					obj = obj5;
					list = list2;
					num = 19;
					continue;
					IL_017b:
					num = 14;
					continue;
					IL_03d6:
					puppetInfo2 = puppetInfo;
					obj3 = obj2;
					dictionary2 = dictionary;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((115367851));
			goto IL_01b2;
		}

		private static void OnTeamChangeMainMember(this PuppetOwnerComponent self, Evt_ChangeTeamMainMember argv)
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
				((PuppetOwnerComponent)(self)).FreshAllPuppet((((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((178605873));
			goto IL_0040;
		}

		private static void OnTeamMemberStateChange(this PuppetOwnerComponent self, Evt_TeamMemberStateChange argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			int num3 = default;
			while (true)
			{
				PuppetOwnerComponent puppetOwnerComponent;
				int num2;
				switch (num)
				{
				case 5:
					puppetOwnerComponent2.bShow = (byte)num3 != 0;
					goto IL_0030;
				case 0:
					if (argv.Unit == ((Entity)(self)).GetParent<Unit>())
					{
						num = 1;
						continue;
					}
					goto IL_0030;
				case 1:
					puppetOwnerComponent = self;
					num2 = (argv.bShow ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						puppetOwnerComponent2 = puppetOwnerComponent;
						num = 3;
						continue;
					}
					goto IL_00b1;
				case 3:
					puppetOwnerComponent = puppetOwnerComponent2;
					num2 = TraceRt.WI((num3), (189633895));
					goto IL_00b1;
				case 2:
					{
						((PuppetOwnerComponent)(self)).FreshAllPuppet((((byte)(0))) != 0);
						return;
					}
					IL_00b1:
					num3 = num2;
					puppetOwnerComponent2 = puppetOwnerComponent;
					num = 5;
					continue;
					IL_0030:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((198304591));
			goto IL_0028;
		}

		public static EPuppetFollowMode GetAssistantState(this PuppetOwnerComponent self, string key)
		{
			int num = 2;
			PuppetInfo value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return value.followMode;
				case 0:
					return (EPuppetFollowMode)(0);
				}
				value = null;
				num = ((!((PuppetOwnerComponent)(self)).PuppetDic.TryGetValue(key, out value)) ? 0 : 1);
			}
		}

		public static Unit GetPuppetByConfigId(this PuppetOwnerComponent self, int configId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Dictionary<string, PuppetInfo>.Enumerator enumerator = ((PuppetOwnerComponent)(self)).PuppetDic.GetEnumerator();
				try
				{
					KeyValuePair<string, PuppetInfo> current = default;
					while (true)
					{
						IL_0086:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_005d;
								}
								num = 0;
								continue;
							case 2:
								return current.Value.puppet;
							}
							current = enumerator.Current;
							if (((Unit)(current.Value.puppet)).ConfigId == configId)
							{
								num = 2;
								continue;
							}
							goto IL_0086;
							continue;
							end_IL_005d:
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
				return null;
			}
			}
			TraceRt.E1((433377587), (configId));
			goto IL_0033;
		}
	}
}
