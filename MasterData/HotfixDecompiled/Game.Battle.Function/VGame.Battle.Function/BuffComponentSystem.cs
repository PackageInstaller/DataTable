namespace VGame.Battle.Function
{
	[FriendOf(typeof(BuffComponent))]
	public static class BuffComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BuffComponent_AwakeSystem : AwakeSystem<BuffComponent>
		{
			protected override void Awake(BuffComponent self)
			{
				BuffComponentSystem.Awake((BuffComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_BuffComponent_DestroySystem : DestroySystem<BuffComponent>
		{
			protected override void Destroy(BuffComponent self)
			{
				BuffComponentSystem.Destroy((BuffComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_BuffComponent_ResetSystem : ResetSystem<BuffComponent>
		{
			protected override void Reset(BuffComponent self)
			{
				BuffComponentSystem.Reset((BuffComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this BuffComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			BuffComponent buffComponent = default;
			while (true)
			{
				BuffComponent buffComponent2;
				Entity entity2;
				switch (num)
				{
				case 0:
					buffComponent2 = self;
					entity2 = ((Entity)(self)).Parent;
					if (TraceRt.On)
					{
						entity = entity2;
						buffComponent = buffComponent2;
						num = 3;
						continue;
					}
					goto IL_00a2;
				case 3:
					buffComponent2 = buffComponent;
					entity2 = entity;
					TraceRt.WO((entity2), (ExprUtility.Multiply((-652114661), (1530432584))));
					goto IL_00a2;
				case 1:
					{
						buffComponent.m_owner = entity;
						return;
					}
					IL_00a2:
					entity = entity2;
					buffComponent = buffComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1952572275), (-1820630339))));
			goto IL_0020;
		}

		[EntitySystem]
		private static void Destroy(this BuffComponent self)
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
				List<SimpleBuff>.Enumerator enumerator = ((BuffComponent)(self)).buffs.GetEnumerator();
				try
				{
					VGame.Battle.Model.BuffGraph buffGraph = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								((Graph)(buffGraph)).Stop((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 3:
								break;
							default:
							{
								VGame.Battle.Model.BuffGraph graph = enumerator.Current.graph;
								if (graph == null)
								{
									buffGraph = graph;
									num = 3;
								}
								else
								{
									buffGraph = graph;
									num = 2;
								}
								continue;
							}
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
			TraceRt.E0((90077585));
			goto IL_0029;
		}

		[EntitySystem]
		private static void Reset(this BuffComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_007a;
			IL_007a:
			num = 9;
			goto IL_0008;
			IL_0008:
			List<SimpleBuff> list4 = default;
			List<BuffComponent.BuffOpInfo> list2 = default;
			List<BuffComponent.BuffOpInfo> list = default;
			List<SimpleBuff> list7 = default;
			while (true)
			{
				List<SimpleBuff> list5;
				List<BuffComponent.BuffOpInfo> list8;
				List<BuffComponent.BuffOpInfo> list3;
				List<SimpleBuff> list6;
				switch (num)
				{
				case 7:
					list5 = list4;
					TraceRt.WS((484042563));
					goto IL_014d;
				case 1:
					list4.Clear();
					list8 = self.m_toAddBuffs;
					if (TraceRt.On)
					{
						list2 = list8;
						num = 3;
						continue;
					}
					goto IL_0165;
				case 0:
					list3 = list;
					TraceRt.WS((212445025));
					goto IL_017e;
				case 8:
					list7.Clear();
					list5 = self.buffs2;
					if (TraceRt.On)
					{
						list4 = list5;
						num = 7;
						continue;
					}
					goto IL_014d;
				case 9:
					list6 = ((BuffComponent)(self)).buffs;
					if (TraceRt.On)
					{
						list7 = list6;
						num = 2;
						continue;
					}
					goto IL_0135;
				case 3:
					list8 = list2;
					TraceRt.WS((370194450));
					goto IL_0165;
				case 2:
					list6 = list7;
					TraceRt.WS((402968988));
					goto IL_0135;
				case 4:
					list2.Clear();
					list3 = self.m_toAddBuffs2;
					if (TraceRt.On)
					{
						list = list3;
						num = 0;
						continue;
					}
					goto IL_017e;
				case 6:
					{
						list.Clear();
						((BuffComponent)(self)).bSilenced = (((byte)(0))) != 0;
						return;
					}
					IL_014d:
					list4 = list5;
					num = 1;
					continue;
					IL_0165:
					list2 = list8;
					num = 4;
					continue;
					IL_0135:
					list7 = list6;
					num = 8;
					continue;
					IL_017e:
					list = list3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((415813060));
			goto IL_007a;
		}

		public static SimpleBuff AddBuff(this BuffComponent self, int id, int level = 1, IBlackboard bb = null, PassiveSkillInstance addedby = null, bool bAutoStart = true)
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
			{
				SimpleBuff result = BuffComponentSystem.AddBuffImmediately((BuffComponent)(self), (new BuffComponent.BuffOpInfo
				{
					id = id,
					level = level,
					addedby = addedby,
					bb = bb,
					add = ((byte)(1) != 0)
				}), ((bAutoStart ? ((byte)1) : ((byte)0))) != 0);
				((EventDispatcherComponent)(((Entity)(self.m_owner)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnAddBuff
				{
					BuffId = id,
					Level = level,
					Source = addedby
				}));
				return result;
			}
			}
			TraceRt.E3((21069202), (id), (level), (bAutoStart ? 1 : 0));
			goto IL_0020;
		}

		public static bool HasBuff(this BuffComponent self, int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<SimpleBuff>.Enumerator enumerator = ((BuffComponent)(self)).buffs.GetEnumerator();
				try
				{
					while (true)
					{
						IL_009e:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								return (byte)(1) != 0;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0063;
							}
							if (enumerator.Current.buffConfigId == id)
							{
								num = 2;
								continue;
							}
							goto IL_009e;
							continue;
							end_IL_0063:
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
			TraceRt.E1((157990736 ^ 0x1A027027), (id));
			goto IL_0041;
		}

		public static void RemoveBuff(this BuffComponent self, SimpleBuff buff)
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
				((BuffComponent)(self)).RemoveBuff((new BuffComponent.BuffOpInfo
				{
					add = ((byte)(0) != 0),
					buff = buff
				}));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((1025786675), (1691697232))));
			goto IL_0020;
		}

		public static void RemoveBuff(this BuffComponent self, int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BuffComponent)(self)).RemoveBuff((new BuffComponent.BuffOpInfo
				{
					add = ((byte)(0) != 0),
					id = id
				}));
				return;
			}
			TraceRt.E1((462625495), (id));
			goto IL_0039;
		}

		public static void RemoveBuff(this BuffComponent self, BuffComponent.BuffOpInfo buffOpInfo)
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
				((BuffComponent)(self)).RemoveBuffImmediately((buffOpInfo));
				return;
			}
			TraceRt.E0((295242116));
			goto IL_003a;
		}

		private static SimpleBuff AddBuffImmediately(this BuffComponent self, BuffComponent.BuffOpInfo buffOpInfo, bool bAutoStart = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_004e;
			IL_004e:
			num = 4;
			goto IL_000c;
			IL_000c:
			SimpleBuff simpleBuff = default;
			SimpleBuff simpleBuff2 = default;
			List<SimpleBuff> list = default;
			BattleLogicWriteDigest battleLogicWriteDigest = default;
			while (true)
			{
				List<SimpleBuff> list2;
				SimpleBuff simpleBuff3;
				switch (num)
				{
				case 4:
				{
					int id = buffOpInfo.id;
					int level = buffOpInfo.level;
					PassiveSkillInstance addedby = buffOpInfo.addedby;
					IBlackboard bb = buffOpInfo.bb;
					simpleBuff = new SimpleBuff();
					((SimpleBuffHandler)(((SimpleBuff)(simpleBuff)).GetHandler<SimpleBuffHandler>())).Init((SimpleBuff)(simpleBuff), (Entity)(self.m_owner), (id), (level), (PassiveSkillInstance)(addedby), (IBlackboard)(bb), ((bAutoStart ? ((byte)1) : ((byte)0))) != 0);
					list2 = ((BuffComponent)(self)).buffs;
					simpleBuff3 = simpleBuff;
					if (TraceRt.On)
					{
						simpleBuff2 = simpleBuff3;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_014a;
				}
				case 3:
					list2 = list;
					simpleBuff3 = simpleBuff2;
					TraceRt.WS((489173080));
					goto IL_014a;
				case 1:
				{
					list.Add(simpleBuff2);
					BattleLogicWriteDigest battleLogicWriteDigest2 = BattleLogicWriteDigest.Current;
					if (battleLogicWriteDigest2 == null)
					{
						battleLogicWriteDigest = battleLogicWriteDigest2;
						num = 0;
					}
					else
					{
						battleLogicWriteDigest = battleLogicWriteDigest2;
						num = 5;
					}
					continue;
				}
				case 5:
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Buff((Entity)(self.m_owner), (simpleBuff.buffConfigId), (simpleBuff.level), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto case 0;
				case 0:
					{
						return simpleBuff;
					}
					IL_014a:
					simpleBuff2 = simpleBuff3;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((135825183), (917232331))), (bAutoStart ? 1 : 0));
			goto IL_004e;
		}

		public unsafe static void RemoveBuffImmediately(this BuffComponent self, BuffComponent.BuffOpInfo buffOpInfo)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_0071;
			IL_0071:
			num = 0;
			goto IL_0009;
			IL_0009:
			List<SimpleBuff> list = default;
			List<SimpleBuff> list3 = default;
			SimpleBuff simpleBuff2 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((buffOpInfo.buff == null) ? 1 : 2);
					continue;
				case 2:
					((BuffComponent)(self)).RemoveBuffImmediately((SimpleBuff)(buffOpInfo.buff));
					return;
				case 1:
				{
					PooledObject<List<SimpleBuff>> pooledObject = ListPool<SimpleBuff>.Get(out *(List<SimpleBuff>*)((UIntPtr)(&list)));
					try
					{
						num = 7;
						while (true)
						{
							List<SimpleBuff> list2;
							SimpleBuff simpleBuff;
							switch (num)
							{
							case 1:
								list3.Add(simpleBuff2);
								goto IL_0212;
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_013b;
							case 9:
								list2 = list;
								simpleBuff = ((BuffComponent)(self)).buffs[num3];
								if (TraceRt.On)
								{
									simpleBuff2 = simpleBuff;
									list3 = list2;
									num = 8;
									continue;
								}
								break;
							case 0:
								num = ((num3 >= ((BuffComponent)(self)).buffs.Count) ? 3 : 5);
								continue;
							case 4:
								((BuffComponent)(self)).RemoveBuffImmediately((SimpleBuff)(list[num2]));
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_01fa;
							case 8:
								list2 = list3;
								simpleBuff = simpleBuff2;
								TraceRt.WS((24335239));
								break;
							case 5:
								if (((BuffComponent)(self)).buffs[num3].buffConfigId == buffOpInfo.id)
								{
									num = 9;
									continue;
								}
								goto IL_0212;
							case 6:
								num3 = ExprUtility.Add((num3), (1));
								goto IL_013b;
							case 2:
								if (num2 >= list.Count)
								{
									return;
								}
								num = 4;
								continue;
							case 3:
								{
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_01fa;
								}
								IL_0212:
								num = 6;
								continue;
								IL_01fa:
								num = 2;
								continue;
								IL_013b:
								num = 0;
								continue;
							}
							simpleBuff2 = simpleBuff;
							list3 = list2;
							num = 1;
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
				break;
			}
			TraceRt.E0((150996770));
			goto IL_0071;
		}

		public static void RemoveBuffImmediately(this BuffComponent self, SimpleBuff buff)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 2;
			goto IL_0008;
			IL_0008:
			BattleLogicWriteDigest battleLogicWriteDigest = default;
			List<SimpleBuff> list2 = default;
			SimpleBuff simpleBuff2 = default;
			while (true)
			{
				List<SimpleBuff> list;
				SimpleBuff simpleBuff;
				switch (num)
				{
				case 3:
					return;
				case 5:
				{
					BattleLogicWriteDigest battleLogicWriteDigest2 = BattleLogicWriteDigest.Current;
					if (battleLogicWriteDigest2 == null)
					{
						battleLogicWriteDigest = battleLogicWriteDigest2;
						num = 3;
					}
					else
					{
						battleLogicWriteDigest = battleLogicWriteDigest2;
						num = 4;
					}
					continue;
				}
				case 4:
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Buff((Entity)(self.m_owner), (buff.buffConfigId), (buff.level), (((byte)(0))) != 0);
					return;
				case 1:
					list = list2;
					simpleBuff = simpleBuff2;
					TraceRt.WS((493717643));
					goto IL_0157;
				case 6:
					if (list2.Remove(simpleBuff2))
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(self.m_owner)).GetComponent<EventDispatcherComponent>())).FireEvent((new BuffComponent.BuffEventInfo
						{
							Type = (BuffComponent.EBuffEventType)ExprUtility.Xor((-2097817526), (-2097817525)),
							Buff = buff
						}));
						((SimpleBuffHandler)(((SimpleBuff)(buff)).GetHandler<SimpleBuffHandler>())).Finalize((SimpleBuff)(buff));
						list = ((BuffComponent)(self)).buffs;
						simpleBuff = buff;
						if (TraceRt.On)
						{
							simpleBuff2 = simpleBuff;
							list2 = list;
							num = 1;
							continue;
						}
						goto IL_0157;
					}
					IL_0157:
					simpleBuff2 = simpleBuff;
					list2 = list;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((0x2608C891 ^ 550033551));
			goto IL_0038;
		}

		public static void RemoveAllBuffImmediately(this BuffComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 5;
			goto IL_0008;
			IL_0008:
			List<SimpleBuff> list = default;
			List<SimpleBuff> list2 = default;
			List<SimpleBuff> list3 = default;
			while (true)
			{
				List<SimpleBuff> list4;
				List<SimpleBuff> list5;
				List<SimpleBuff> list6;
				switch (num)
				{
				case 2:
					list4 = list;
					list5 = list2;
					TraceRt.WS((ExprUtility.Add((-2112588669), (-1982097315))));
					goto IL_00f7;
				case 5:
					list6 = self.buffs2;
					if (TraceRt.On)
					{
						list3 = list6;
						num = 0;
						continue;
					}
					goto IL_00dc;
				case 0:
					list6 = list3;
					TraceRt.WS((ExprUtility.Xor((45730607), (189630339))));
					goto IL_00dc;
				case 4:
					list3.Clear();
					list4 = self.buffs2;
					list5 = ((BuffComponent)(self)).buffs;
					if (TraceRt.On)
					{
						list2 = list5;
						list = list4;
						num = 2;
						continue;
					}
					goto IL_00f7;
				case 3:
					{
						list.AddRange(list2);
						List<SimpleBuff>.Enumerator enumerator = self.buffs2.GetEnumerator();
						try
						{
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
									}
									break;
								}
								SimpleBuff current = enumerator.Current;
								((BuffComponent)(self)).RemoveBuffImmediately((SimpleBuff)(current));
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
					IL_00f7:
					list2 = list5;
					list = list4;
					num = 3;
					continue;
					IL_00dc:
					list3 = list6;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((0x1F5BF4D6 ^ 360770395));
			goto IL_0068;
		}

		public static void RemoveAllBuffByAttachmentImmediately(this BuffComponent self, PassiveSkillInstance addBy)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00b6;
			IL_00b6:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<SimpleBuff> list6 = default;
			List<SimpleBuff> list2 = default;
			List<SimpleBuff> list = default;
			SimpleBuff current = default;
			while (true)
			{
				List<SimpleBuff> list5;
				List<SimpleBuff> list3;
				List<SimpleBuff> list4;
				switch (num)
				{
				case 5:
					list5 = list6;
					TraceRt.WS((124849655));
					goto IL_00cd;
				case 4:
					list6.Clear();
					list3 = self.buffs2;
					list4 = ((BuffComponent)(self)).buffs;
					if (TraceRt.On)
					{
						list2 = list4;
						list = list3;
						num = 0;
						continue;
					}
					goto IL_00e8;
				case 1:
					list5 = self.buffs2;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 5;
						continue;
					}
					goto IL_00cd;
				case 0:
					list3 = list;
					list4 = list2;
					TraceRt.WS((343218313));
					goto IL_00e8;
				case 3:
					{
						list.AddRange(list2);
						List<SimpleBuff>.Enumerator enumerator = self.buffs2.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										((BuffComponent)(self)).RemoveBuffImmediately((SimpleBuff)(current));
										break;
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (current.ownerSkill == addBy)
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
					IL_00cd:
					list6 = list5;
					num = 4;
					continue;
					IL_00e8:
					list2 = list4;
					list = list3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((352322751));
			goto IL_00b6;
		}

		public static void OnUpdate(this BuffComponent self)
		{
		}

		public static List<SimpleBuff> GetAllBuffs(this BuffComponent self)
		{
			return ((BuffComponent)(self)).buffs;
		}

		public static void GetBuffListByAttachment(this BuffComponent self, List<SimpleBuff> list, Entity addedby)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 6;
			goto IL_0008;
			IL_0008:
			List<SimpleBuff> list3 = default;
			SimpleBuff simpleBuff2 = default;
			int num2 = default;
			while (true)
			{
				List<SimpleBuff> list2;
				SimpleBuff simpleBuff;
				switch (num)
				{
				case 2:
					list3.Add(simpleBuff2);
					goto IL_0057;
				case 6:
					num2 = 0;
					goto IL_00a5;
				case 5:
					if (num2 < ((BuffComponent)(self)).buffs.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (((BuffComponent)(self)).buffs[num2].ownerSkill == addedby)
					{
						num = 7;
						continue;
					}
					goto IL_0057;
				case 7:
					list2 = list;
					simpleBuff = ((BuffComponent)(self)).buffs[num2];
					if (TraceRt.On)
					{
						simpleBuff2 = simpleBuff;
						list3 = list2;
						num = 4;
						continue;
					}
					goto IL_0116;
				case 1:
					num2 += 1;
					goto IL_00a5;
				case 4:
					{
						list2 = list3;
						simpleBuff = simpleBuff2;
						TraceRt.WS((55946990));
						goto IL_0116;
					}
					IL_00a5:
					num = 5;
					continue;
					IL_0116:
					simpleBuff2 = simpleBuff;
					list3 = list2;
					num = 2;
					continue;
					IL_0057:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((101067130));
			goto IL_0030;
		}
	}
}
