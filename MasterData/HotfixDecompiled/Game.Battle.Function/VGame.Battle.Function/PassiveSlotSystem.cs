namespace VGame.Battle.Function
{
	[FriendOf(typeof(PassiveSlot))]
	[FriendOf(typeof(PassiveSkillInstance))]
	public static class PassiveSlotSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_PassiveSlot_VGame_Battle_Model_EPSkillSlotType_AwakeSystem : AwakeSystem<PassiveSlot, EPSkillSlotType>
		{
			protected override void Awake(PassiveSlot self, EPSkillSlotType type)
			{
				PassiveSlotSystem.Awake((PassiveSlot)(self), (EPSkillSlotType)((int)type));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_PassiveSlot_DestroySystem : DestroySystem<PassiveSlot>
		{
			protected override void Destroy(PassiveSlot self)
			{
				PassiveSlotSystem.Destroy((PassiveSlot)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this PassiveSlot self, EPSkillSlotType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 1;
			goto IL_0008;
			IL_0008:
			PassiveSlot passiveSlot4 = default;
			List<PassiveSkillInstance> list2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			PassiveSlot passiveSlot = default;
			while (true)
			{
				PassiveSlot passiveSlot2;
				EventDispatcherComponent eventDispatcherComponent2;
				PassiveSlot passiveSlot3;
				List<PassiveSkillInstance> list;
				switch (num)
				{
				case 0:
					passiveSlot4.pSkillList = list2;
					((PassiveSlot)(self)).Type = (EPSkillSlotType)((int)type);
					((PassiveSkillMgrComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).RegisterPassiveSlot((PassiveSlot)(self));
					passiveSlot2 = self;
					eventDispatcherComponent2 = ((Entity)(self)).AddComponent<EventDispatcherComponent>((((byte)(0))) != 0);
					if (TraceRt.On)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						passiveSlot = passiveSlot2;
						num = 5;
						continue;
					}
					goto IL_0115;
				case 3:
					passiveSlot3 = passiveSlot4;
					list = list2;
					TraceRt.WO((list), (30495965));
					goto IL_00fa;
				case 1:
					passiveSlot3 = self;
					list = new List<PassiveSkillInstance>();
					if (TraceRt.On)
					{
						list2 = list;
						passiveSlot4 = passiveSlot3;
						num = 3;
						continue;
					}
					goto IL_00fa;
				case 5:
					passiveSlot2 = passiveSlot;
					eventDispatcherComponent2 = eventDispatcherComponent;
					TraceRt.WO((eventDispatcherComponent2), (381618118));
					goto IL_0115;
				case 2:
					{
						passiveSlot.evtDisp = eventDispatcherComponent;
						return;
					}
					IL_0115:
					eventDispatcherComponent = eventDispatcherComponent2;
					passiveSlot = passiveSlot2;
					num = 2;
					continue;
					IL_00fa:
					list2 = list;
					passiveSlot4 = passiveSlot3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1740444716), (1792797063))));
			goto IL_0030;
		}

		[EntitySystem]
		private static void Destroy(this PassiveSlot self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((PassiveSkillMgrComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).UnRegisterPassiveSlot((PassiveSlot)(self));
				return;
			}
			TraceRt.E0((229820553));
			goto IL_0018;
		}

		public static void AddPassive(this PassiveSlot self, BattleElementConf element, bool bDelayInvoke = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0055;
			IL_0055:
			num = 4;
			goto IL_0008;
			IL_0008:
			List<PassiveSkillInstance> list = default;
			PassiveSkillInstance passiveSkillInstance = default;
			while (true)
			{
				List<PassiveSkillInstance> list2;
				PassiveSkillInstance passiveSkillInstance3;
				switch (num)
				{
				case 2:
					if (element.skill.skillID != 0)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					list.Add(passiveSkillInstance);
					return;
				case 3:
					list2 = list;
					passiveSkillInstance3 = passiveSkillInstance;
					TraceRt.WS((355857417));
					goto IL_00fe;
				case 1:
				{
					PassiveSkillInstance passiveSkillInstance2 = ((Entity)(self)).AddChild<PassiveSkillInstance, PassiveSkillInfo, BlackboardSource>((element.skill), (BlackboardSource)(element.extraArgs), (((byte)(0))) != 0);
					((PassiveSkillInstance)(passiveSkillInstance2)).Invoke(((bDelayInvoke ? ((byte)1) : ((byte)0))) != 0);
					list2 = self.pSkillList;
					passiveSkillInstance3 = passiveSkillInstance2;
					if (TraceRt.On)
					{
						passiveSkillInstance = passiveSkillInstance3;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_00fe;
				}
				case 4:
					{
						if (element != null)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00fe:
					passiveSkillInstance = passiveSkillInstance3;
					list = list2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((132655439), (bDelayInvoke ? 1 : 0));
			goto IL_0055;
		}

		public static void TryAddTokenPassive(this PassiveSlot self, int confID, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00f0;
			IL_00f0:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					PassiveSkillInfo passiveSkillInfo = new PassiveSkillInfo
					{
						sourceType = (EPSkillSourceType)ExprUtility.Multiply((-1698596379), (-1555418321)),
						SourceID = (int)type,
						tacticType = (EAgainstTag)(0),
						skillID = confID,
						level = (1)
					};
					((PassiveSlot)(self)).AddPassiveByID((confID), (ExprUtility.Xor((-2097817526), (-2097817525))), (passiveSkillInfo), (((byte)(0))) != 0);
					return;
				}
				case 1:
					if (((PassiveSlot)(self)).FindPSkillByID((confID)) == null)
					{
						goto IL_00d9;
					}
					return;
				}
				break;
				IL_00d9:
				num = 0;
			}
			TraceRt.E1((526703873), (confID));
			goto IL_00f0;
		}

		public static PassiveSkillInstance AddPassiveByID(this PassiveSlot self, int confID, int level = 1, PassiveSkillInfo sourceInfo = default(PassiveSkillInfo), bool bDelayInvoke = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00a3;
			IL_00a3:
			num = 4;
			goto IL_0008;
			IL_0008:
			List<PassiveSkillInstance> list2 = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			PassiveSkillInstance passiveSkillInstance3 = default;
			PassiveSkillInfo passiveSkillInfo = default;
			while (true)
			{
				List<PassiveSkillInstance> list;
				PassiveSkillInstance passiveSkillInstance;
				switch (num)
				{
				case 6:
					list2.Add(passiveSkillInstance2);
					if (((PassiveSlot)(self)).Type != (EPSkillSlotType)2)
					{
						num = 1;
						continue;
					}
					goto IL_005f;
				case 2:
					passiveSkillInstance3 = ((Entity)(self)).AddChild<PassiveSkillInstance, PassiveSkillInfo, BlackboardSource>((passiveSkillInfo), (BlackboardSource)(null), (((byte)(0))) != 0);
					((PassiveSkillInstance)(passiveSkillInstance3)).Invoke(((bDelayInvoke ? ((byte)1) : ((byte)0))) != 0);
					list = self.pSkillList;
					passiveSkillInstance = passiveSkillInstance3;
					if (TraceRt.On)
					{
						passiveSkillInstance2 = passiveSkillInstance;
						list2 = list;
						num = 0;
						continue;
					}
					goto IL_01b8;
				case 4:
					passiveSkillInfo = new PassiveSkillInfo
					{
						skillID = confID,
						level = level,
						sourceType = sourceInfo.sourceType,
						SourceID = sourceInfo.SourceID,
						tacticType = sourceInfo.tacticType
					};
					if (((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((confID), (level)) != null)
					{
						num = 2;
						continue;
					}
					return null;
				case 1:
					if (((PassiveSlot)(self)).Type == (EPSkillSlotType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto IL_005f;
					}
					goto IL_00ae;
				case 5:
					PassiveSlotSystem.PublishFreshFeature((PassiveSlot)(self));
					goto IL_00ae;
				case 0:
					{
						list = list2;
						passiveSkillInstance = passiveSkillInstance2;
						TraceRt.WS((110925752));
						goto IL_01b8;
					}
					IL_00ae:
					return passiveSkillInstance3;
					IL_01b8:
					passiveSkillInstance2 = passiveSkillInstance;
					list2 = list;
					num = 6;
					continue;
					IL_005f:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E3((ExprUtility.Multiply((2146972589), (-1198334942))), (confID), (level), (bDelayInvoke ? 1 : 0));
			goto IL_00a3;
		}

		public static void ReomvePSkillGroup(this PassiveSlot self, PassiveSkillInstance pg)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((PassiveSkillInstance)(pg)).OnRemove((((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((156569037));
			goto IL_0038;
		}

		public static void OnReomvePSkillGroup(this PassiveSlot self, PassiveSkillInstance pg, bool bFromGS)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0076;
			IL_0076:
			num = 2;
			goto IL_000b;
			IL_000b:
			List<PassiveSkillInstance> list2 = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			while (true)
			{
				List<PassiveSkillInstance> list;
				PassiveSkillInstance passiveSkillInstance;
				switch (num)
				{
				case 6:
					PassiveSlotSystem.PublishFreshFeature((PassiveSlot)(self));
					return;
				case 3:
					if (((PassiveSlot)(self)).Type == (EPSkillSlotType)(1))
					{
						goto IL_00b3;
					}
					return;
				case 0:
					list = list2;
					passiveSkillInstance = passiveSkillInstance2;
					TraceRt.WS((229394910));
					goto IL_0119;
				case 1:
					if (((PassiveSlot)(self)).Type != (EPSkillSlotType)2)
					{
						num = 3;
						continue;
					}
					goto IL_00b3;
				case 5:
					list2.Remove(passiveSkillInstance2);
					((Entity)(self)).RemoveChild((((Entity)(pg)).Id));
					if (bFromGS)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					{
						list = self.pSkillList;
						passiveSkillInstance = pg;
						if (TraceRt.On)
						{
							passiveSkillInstance2 = passiveSkillInstance;
							list2 = list;
							num = 0;
							continue;
						}
						goto IL_0119;
					}
					IL_00b3:
					num = 6;
					continue;
					IL_0119:
					passiveSkillInstance2 = passiveSkillInstance;
					list2 = list;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((121321217), (bFromGS ? 1 : 0));
			goto IL_0076;
		}

		public static void InvokePSkill(this PassiveSlot self, EAgainstTag type)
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
				List<PassiveSkillInstance>.Enumerator enumerator = self.pSkillList.GetEnumerator();
				try
				{
					PassiveSkillInstance current = default;
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								((PassiveSkillInstance)(current)).Invoke((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 0:
								if (((PassiveSkillInstance)(current)).tacticType == type)
								{
									num = 1;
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
			TraceRt.E0((451357037));
			goto IL_003a;
		}

		public static void UnInvokePSkill(this PassiveSlot self, EAgainstTag type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<PassiveSkillInstance>.Enumerator enumerator = self.pSkillList.GetEnumerator();
				try
				{
					PassiveSkillInstance current = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 3:
								if (((PassiveSkillInstance)(current)).tacticType == type)
								{
									num = 2;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								((PassiveSkillInstance)(current)).TryUnInvoke();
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
			TraceRt.E0((ExprUtility.Xor((-233719431), (-235958081))));
			goto IL_0029;
		}

		public static PassiveSkillInstance GetAt(this PassiveSlot self, int idx)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.pSkillList.Count > idx)
					{
						break;
					}
					return null;
				case 0:
					return self.pSkillList[idx];
				}
				num = 0;
			}
		}

		public static void GetAllSkillInfo(this PassiveSlot self, List<int> pskillInt, List<string> pskillStr)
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
			{
				List<PassiveSkillInstance>.Enumerator enumerator = self.pSkillList.GetEnumerator();
				try
				{
					List<int> list = default;
					int num2 = default;
					PassiveSkillInstance current = default;
					List<string> list3 = default;
					object obj2 = default;
					while (true)
					{
						num = 7;
						while (true)
						{
							List<int> list4;
							int num3;
							List<string> list2;
							object obj;
							switch (num)
							{
							case 0:
								list4 = list;
								num3 = num2;
								TraceRt.WS((277688919));
								goto IL_01a9;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								list2 = list3;
								obj = obj2;
								TraceRt.WS((219850949));
								goto IL_01c7;
							case 1:
								if (current.bIvoked)
								{
									num = 8;
									continue;
								}
								break;
							case 5:
								list3.Add((string)obj2);
								break;
							case 3:
								list4 = pskillInt;
								num3 = ((PassiveSkillInstance)(current)).skillID;
								if (TraceRt.On)
								{
									num2 = num3;
									list = list4;
									num = 0;
									continue;
								}
								goto IL_01a9;
							case 7:
								if (enumerator.MoveNext())
								{
									num = 6;
									continue;
								}
								return;
							case 8:
								if (current.bInit)
								{
									num = 3;
									continue;
								}
								break;
							case 4:
								{
									list.Add(num2);
									PassiveSkill passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((PassiveSkillInstance)(current)).skillID), (((PassiveSkillInstance)(current)).level));
									list2 = pskillStr;
									obj = ((PassiveSkill)(passiveSkill)).Name;
									if (TraceRt.On)
									{
										obj2 = obj;
										list3 = list2;
										num = 2;
										continue;
									}
									goto IL_01c7;
								}
								IL_01c7:
								obj2 = obj;
								list3 = list2;
								num = 5;
								continue;
								IL_01a9:
								num2 = num3;
								list = list4;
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
			}
			TraceRt.E0((124914330));
			goto IL_0040;
		}

		public static void GetAllSkill(this PassiveSlot self, List<PassiveSkillInstance> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<PassiveSkillInstance>.Enumerator enumerator = self.pSkillList.GetEnumerator();
				try
				{
					PassiveSkillInstance current = default;
					PassiveSkillInstance passiveSkillInstance2 = default;
					List<PassiveSkillInstance> list2 = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							List<PassiveSkillInstance> list;
							PassiveSkillInstance passiveSkillInstance;
							switch (num)
							{
							case 4:
								if (current.bInit)
								{
									num = 6;
									continue;
								}
								break;
							case 6:
								list = ret;
								passiveSkillInstance = current;
								if (TraceRt.On)
								{
									passiveSkillInstance2 = passiveSkillInstance;
									list2 = list;
									num = 5;
									continue;
								}
								goto IL_0111;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 3:
								if (current.bIvoked)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
								list2.Add(passiveSkillInstance2);
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 5:
								{
									list = list2;
									passiveSkillInstance = passiveSkillInstance2;
									TraceRt.WS((324329342));
									goto IL_0111;
								}
								IL_0111:
								passiveSkillInstance2 = passiveSkillInstance;
								list2 = list;
								num = 0;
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
			TraceRt.E0((520488785));
			goto IL_0029;
		}

		public static PassiveSkillInstance GetFirstSkillById(this PassiveSlot self, int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002a;
			IL_002a:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<PassiveSkillInstance>.Enumerator enumerator = self.pSkillList.GetEnumerator();
				try
				{
					PassiveSkillInstance current = default;
					while (true)
					{
						IL_00a9:
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 3:
								return current;
							case 0:
								if (((PassiveSkillInstance)(current)).buff != null)
								{
									num = 1;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0058;
							case 1:
								if (((PassiveSkillInstance)(current)).buff.buffConfigId == id)
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_00a9;
							continue;
							end_IL_0058:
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
			TraceRt.E1((127725434), (id));
			goto IL_002a;
		}

		public static void Clear(this PassiveSlot self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0151;
			IL_0151:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			List<PassiveSkillInstance> list = default;
			while (true)
			{
				List<PassiveSkillInstance> list2;
				switch (num)
				{
				case 4:
					num = ((num2 >= 0) ? 3 : 5);
					continue;
				case 2:
					((PassiveSlot)(self)).ReomvePSkillGroup((PassiveSkillInstance)(passiveSkillInstance));
					goto IL_00ff;
				case 0:
					list2 = list;
					TraceRt.WS((ExprUtility.Xor((607544127), (632313891))));
					goto IL_0168;
				case 5:
					list2 = self.pSkillList;
					if (TraceRt.On)
					{
						list = list2;
						num = 0;
						continue;
					}
					goto IL_0168;
				case 6:
					num2 = self.pSkillList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0037;
				case 3:
					passiveSkillInstance = self.pSkillList[num2];
					if (passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					goto IL_00ff;
				case 1:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0037;
				case 8:
					{
						list.Clear();
						return;
					}
					IL_00ff:
					num = 1;
					continue;
					IL_0037:
					num = 4;
					continue;
					IL_0168:
					list = list2;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((228566634));
			goto IL_0151;
		}

		[LogTrackIgnore]
		public static bool IsPassiveSkillNull(this PassiveSlot self, int idx)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return self.pSkillList[idx] == null;
				case 0:
					return (byte)(1) != 0;
				}
				num = ((idx < self.pSkillList.Count) ? 2 : 0);
			}
		}

		public static Entity GetOwner(this PassiveSlot self)
		{
			return ((Entity)(((Entity)(self)).GetParent<PassiveSlotComponent>())).GetParent<Entity>();
		}

		public static int GetPSkillIdx(this PassiveSlot self, PassiveSkillInstance PSkill)
		{
			int num2 = default;
			int count = default;
						goto __obf_state_18_default;
			__obf_state_18_2:
				if (num2 < count)
				{
					goto __obf_state_18_3;
				}
				return -1;
			__obf_state_18_3:
				if (PSkill == self.pSkillList[num2])
				{
					return num2;
				}
				goto __obf_state_18_0;
			__obf_state_18_0:
				num2 += 1;
				goto IL_001e;
			__obf_state_18_default:
				{
					count = self.pSkillList.Count;
					num2 = 0;
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_18_2;


		}

		public static PassiveSkillInstance FindPSkillByID(this PassiveSlot self, int skillID)
		{
			int num = 4;
			int num2 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < count)
					{
						num = 2;
						break;
					}
					return null;
				case 1:
					num2 += 1;
					goto IL_0058;
				case 0:
					return self.pSkillList[num2];
				default:
					count = self.pSkillList.Count;
					num2 = 0;
					goto IL_0058;
				case 2:
					{
						num = ((((PassiveSkillInstance)(self.pSkillList[num2])).skillID != skillID) ? 1 : 0);
						break;
					}
					IL_0058:
					num = 3;
					break;
				}
			}
		}

		[LogTrackIgnore]
		private static void PublishFreshFeature(this PassiveSlot self)
		{
			if (ClientSceneManagerComponent.Instance == null)
			{
				return;
			}
			int num = 3;
			int ownerLogicId = default;
			Entity entity = default;
			PassiveSlotComponent passiveSlotComponent = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			object obj4 = default;
			Evt_FreashFeature evt_FreashFeature = default;
			ref Evt_FreashFeature reference3 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			Scene scene = default;
			object obj3 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_FreashFeature reference = default;
			int teamId = default;
			while (true)
			{
				object obj;
				object obj2;
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_FreashFeature reference2;
				int num2;
				switch (num)
				{
				case 5:
					ownerLogicId = ((Entity)(entity)).LogicIdOrZero();
					goto IL_00bc;
				case 1:
					obj = ((Entity)(passiveSlotComponent)).GetParent<Entity>();
					goto IL_017d;
				case 9:
					eventDispatcherComponent5 = (EventDispatcherComponent)obj4;
					if (eventDispatcherComponent5 == null)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					obj2 = null;
					goto IL_016f;
				case 11:
				{
					EventDispatcherComponent eventDispatcherComponent6 = eventDispatcherComponent5;
					evt_FreashFeature = default;
					if (entity == null)
					{
						reference3 = ref evt_FreashFeature;
						eventDispatcherComponent4 = eventDispatcherComponent6;
						num = 10;
					}
					else
					{
						reference3 = ref evt_FreashFeature;
						eventDispatcherComponent4 = eventDispatcherComponent6;
						num = 8;
					}
					break;
				}
				default:
				{
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 4;
					}
					else
					{
						scene = scene2;
						num = 6;
					}
					break;
				}
				case 2:
					entity = (Entity)obj3;
					ownerLogicId = 0;
					if (((PassiveSlot)(self)).Type != (EPSkillSlotType)2 && entity != null)
					{
						num = 5;
						break;
					}
					goto IL_00bc;
				case 6:
					obj2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_016f;
				case 0:
					passiveSlotComponent = ((Entity)(self)).GetParent<PassiveSlotComponent>();
					if (passiveSlotComponent != null)
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_017d;
				case 8:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num2 = ((Entity)(entity)).BelongTeamId();
					goto IL_01ab;
				case 10:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_01ab;
				case 7:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						reference.TeamId = teamId;
						evt_FreashFeature.OwnerLogicId = ownerLogicId;
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_FreashFeature));
						return;
					}
					IL_01ab:
					teamId = num2;
					reference = ref reference2;
					eventDispatcherComponent2 = eventDispatcherComponent3;
					num = 7;
					break;
					IL_016f:
					obj4 = obj2;
					num = 9;
					break;
					IL_00bc:
					num = 11;
					break;
					IL_017d:
					obj3 = obj;
					num = 2;
					break;
				}
			}
		}
	}
}
