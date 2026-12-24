namespace VGame.Battle.API
{
	internal static class GraphLiveLinkDebug
	{
		internal struct BuffGraphRow
		{
			public bool GroupStart;

			public string GroupLabel;

			public bool Highlight;

			public int TeamId;

			public int UnitLogicId;

			public bool HasGraph;

			public string EntryLabel;

			public int GraphId;

			public VGame.Battle.Model.BuffGraph Graph;
		}

		internal struct SkillGraphRow
		{
			public string GroupLabel;

			public bool Highlight;

			public bool HasGraph;

			public string EntryLabel;

			public int GraphId;

			public SkillGraph Graph;
		}

		internal struct BTGraphRow
		{
			public string Label;

			public int GraphId;

			public UniBT Graph;

			public BTComponent Component;
		}

		internal struct FSMGraphRow
		{
			public string Label;

			public bool Highlight;

			public int GraphId;

			public UniFSM Graph;

			public FSMComponent Component;
		}

		[Flags]
		private enum CollectMask : byte
		{
			None = 0,
			Buffs = 1,
			Skills = 2,
			BTs = 4,
			FSMs = 8
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass30_0
		{
			public VGame.Battle.Model.BuffGraph graph;

			internal void <RemoveBuff>b__0()
			{
				int num = 2;
				BuffComponent buffComponent = default;
				SimpleBuff buff = default;
				Entity entity = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						((BuffComponent)(buffComponent)).RemoveBuff((SimpleBuff)(buff));
						return;
					default:
						buff = graph.buff;
						if (buff != null)
						{
							num = 4;
							break;
						}
						return;
					case 0:
					{
						BuffComponent buffComponent2 = ((Entity)(entity)).GetComponent<BuffComponent>();
						if (buffComponent2 == null)
						{
							buffComponent = buffComponent2;
							num = 3;
						}
						else
						{
							buffComponent = buffComponent2;
							num = 5;
						}
						break;
					}
					case 4:
					{
						Entity owner = buff.owner;
						if (owner == null)
						{
							entity = owner;
							num = 1;
						}
						else
						{
							entity = owner;
							num = 0;
						}
						break;
					}
					case 1:
						return;
					case 3:
						return;
					}
				}
			}
		}

		private static readonly object cacheSync = new object();

		private static Scene cacheTargetScene;

		private static long cacheLeaseUntilTicks;

		private static long cacheLastSampleTicks;

		private static CollectMask cacheSubscribedMask;

		private static bool cacheHookRegistered;

		private static bool cachePulseQueued;

		private static List<BuffGraphRow> publishedBuffs = new List<BuffGraphRow>();

		private static List<BuffGraphRow> stagingBuffs = new List<BuffGraphRow>();

		private static List<SkillGraphRow> publishedSkills = new List<SkillGraphRow>();

		private static List<SkillGraphRow> stagingSkills = new List<SkillGraphRow>();

		private static List<BTGraphRow> publishedBTs = new List<BTGraphRow>();

		private static List<BTGraphRow> stagingBTs = new List<BTGraphRow>();

		private static List<FSMGraphRow> publishedFsms = new List<FSMGraphRow>();

		private static List<FSMGraphRow> stagingFsms = new List<FSMGraphRow>();

		private static readonly Action<Scene, int> cacheFrameEndAction = OnCacheLogicFrameEnd;

		private static readonly System.Action cachePulseAction = SampleCacheOnWorkerPulse;

		private static bool IsDirectLogicAccess(Scene scene, out BattleExecutionContext context)
		{
			int num = 6;
			ref BattleExecutionContext reference3 = default;
			ref BattleExecutionContext reference = default;
			object obj = default;
			while (true)
			{
				ref BattleExecutionContext reference2;
				object obj2;
				switch (num)
				{
				case 1:
					reference2 = ref reference3;
					obj2 = null;
					goto IL_00aa;
				default:
					if (scene == null)
					{
						reference3 = ref context;
						num = 1;
					}
					else
					{
						reference3 = ref context;
						num = 4;
					}
					break;
				case 2:
					if (((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						num = 5;
						break;
					}
					goto IL_0044;
				case 4:
					reference2 = ref reference3;
					obj2 = ((Entity)(scene)).BattleContext();
					goto IL_00aa;
				case 3:
					reference = (BattleExecutionContext)obj;
					if (context != null)
					{
						num = 2;
						break;
					}
					goto IL_0044;
				case 5:
					return ((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicThread;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_00aa:
					obj = obj2;
					reference = ref reference2;
					num = 3;
					break;
					IL_0044:
					num = 0;
					break;
				}
			}
		}

		private static void TouchCache(Scene scene, BattleExecutionContext context, CollectMask mask)
		{
			switch (0)
			{
			}
			long num = Stopwatch.GetTimestamp();
			long num2 = num + Stopwatch.Frequency / 2;
			object obj = cacheSync;
			bool lockTaken = (byte)(0) != 0;
			bool flag = default;
			try
			{
				int num3 = 1;
				int num5 = default;
				while (true)
				{
					int num4;
					switch (num3)
					{
					case 4:
						cachePulseQueued = (byte)(1) != 0;
						goto end_IL_0051;
					case 0:
					{
						bool flag2 = (((cacheSubscribedMask & mask) == mask) ? 1 : 0) == 0;
						cacheSubscribedMask |= mask;
						cacheLeaseUntilTicks = num2;
						if (cachePulseQueued)
						{
							num3 = 8;
						}
						else
						{
							num3 = ((!flag2 && cacheLastSampleTicks != 0L) ? 6 : 5);
						}
						continue;
					}
					case 7:
						cacheTargetScene = scene;
						publishedBuffs.Clear();
						publishedSkills.Clear();
						publishedBTs.Clear();
						publishedFsms.Clear();
						cacheSubscribedMask = (CollectMask)(0);
						cacheLastSampleTicks = 0;
						goto IL_014f;
					case 8:
						num4 = 0;
						break;
					default:
						Monitor.Enter(obj, ref lockTaken);
						if (!cacheHookRegistered)
						{
							num3 = 3;
							continue;
						}
						goto IL_0227;
					case 2:
						if (cacheTargetScene != scene)
						{
							num3 = 7;
							continue;
						}
						goto IL_014f;
					case 3:
						cacheHookRegistered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						BattleDebugAPI.RegisterLogicFrameEnd((Action<Scene, int>)(cacheFrameEndAction));
						goto IL_0227;
					case 9:
						flag = (byte)num5 != 0;
						if (flag)
						{
							num3 = 4;
							continue;
						}
						goto end_IL_0051;
					case 5:
						num4 = 1;
						break;
					case 6:
						{
							num4 = ((ExprUtility.Subtract((num), (cacheLastSampleTicks)) > Stopwatch.Frequency / (10)) ? 1 : 0);
							break;
						}
						IL_014f:
						num3 = 0;
						continue;
						IL_0227:
						num3 = 2;
						continue;
					}
					num5 = num4;
					num3 = 9;
					continue;
					end_IL_0051:
					break;
				}
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
			if (flag)
			{
				switch (0)
				{
				}
				BattleDebugAPI.Post((BattleExecutionContext)(context), (System.Action)(cachePulseAction), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}
		}

		private static void SampleCacheOnWorkerPulse()
		{
			switch (0)
			{
			}
			object obj = cacheSync;
			bool lockTaken = (byte)(0) != 0;
			Scene scene;
			try
			{
				switch (0)
				{
				default:
					Monitor.Enter(obj, ref lockTaken);
					cachePulseQueued = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					scene = cacheTargetScene;
					break;
				}
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
			if (scene == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Entity)(scene)).IsDisposed)
					{
						break;
					}
					return;
				case 0:
					GraphLiveLinkDebug.OnCacheLogicFrameEnd((Scene)(scene), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
				num = 0;
			}
		}

		private static void OnCacheLogicFrameEnd(Scene scene, int frame)
		{
			switch (0)
			{
			default:
			{
				long num = Stopwatch.GetTimestamp();
				object obj = cacheSync;
				bool lockTaken = (byte)(0) != 0;
				CollectMask collectMask;
				int num2;
				try
				{
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (num > cacheLeaseUntilTicks || cacheSubscribedMask == CollectMask.None)
							{
								return;
							}
							num2 = 1;
							continue;
						default:
							Monitor.Enter(obj, ref lockTaken);
							if (cacheTargetScene != scene)
							{
								return;
							}
							num2 = 2;
							continue;
						case 1:
							collectMask = cacheSubscribedMask;
							break;
						}
						break;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
				num2 = 7;
				while (true)
				{
					switch (num2)
					{
					case 6:
						if (((uint)collectMask & (uint)8) != 0)
						{
							num2 = 1;
							break;
						}
						goto IL_0117;
					case 5:
						GraphLiveLinkDebug.CollectSkillsCore((Scene)(scene), (List<GraphLiveLinkDebug.SkillGraphRow>)(stagingSkills));
						goto IL_0120;
					default:
						if (((uint)collectMask & (uint)ExprUtility.Xor((-2097817526), (-2097817525))) != 0)
						{
							num2 = 3;
							break;
						}
						goto IL_01b6;
					case 2:
						if (((uint)collectMask & (uint)(4)) != 0)
						{
							num2 = 8;
							break;
						}
						goto IL_019e;
					case 0:
						if (ExprUtility.And(((int)collectMask), (2)) != 0)
						{
							num2 = 5;
							break;
						}
						goto IL_0120;
					case 8:
						GraphLiveLinkDebug.CollectBTsCore((Scene)(scene), (List<GraphLiveLinkDebug.BTGraphRow>)(stagingBTs));
						goto IL_019e;
					case 1:
						GraphLiveLinkDebug.CollectFsmsCore((Scene)(scene), (List<GraphLiveLinkDebug.FSMGraphRow>)(stagingFsms));
						goto IL_0117;
					case 3:
						GraphLiveLinkDebug.CollectBuffsCore((Scene)(scene), (List<GraphLiveLinkDebug.BuffGraphRow>)(stagingBuffs));
						goto IL_01b6;
					case 4:
						{
							obj = cacheSync;
							lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							try
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (((uint)collectMask & (uint)(1)) != 0)
										{
											num2 = 7;
											continue;
										}
										goto IL_02b0;
									case 5:
										if (((uint)collectMask & (uint)(4)) != 0)
										{
											num2 = 6;
											continue;
										}
										goto IL_0301;
									case 8:
									{
										List<FSMGraphRow> list4 = publishedFsms;
										publishedFsms = stagingFsms;
										stagingFsms = list4;
										goto IL_033c;
									}
									case 4:
									{
										List<SkillGraphRow> list3 = publishedSkills;
										publishedSkills = stagingSkills;
										stagingSkills = list3;
										goto IL_023f;
									}
									case 2:
										if (((uint)collectMask & (uint)8) != 0)
										{
											num2 = 8;
											continue;
										}
										goto IL_033c;
									case 7:
									{
										List<BuffGraphRow> list2 = publishedBuffs;
										publishedBuffs = stagingBuffs;
										stagingBuffs = list2;
										goto IL_02b0;
									}
									case 3:
										if (ExprUtility.And(((int)collectMask), (2)) != 0)
										{
											num2 = 4;
											continue;
										}
										goto IL_023f;
									case 6:
									{
										List<BTGraphRow> list = publishedBTs;
										publishedBTs = stagingBTs;
										stagingBTs = list;
										goto IL_0301;
									}
									case 9:
										{
											cacheLastSampleTicks = num;
											return;
										}
										IL_02b0:
										num2 = 3;
										continue;
										IL_0301:
										num2 = 2;
										continue;
										IL_023f:
										num2 = 5;
										continue;
										IL_033c:
										num2 = 9;
										continue;
									}
									Monitor.Enter(obj, ref lockTaken);
									if (cacheTargetScene == scene)
									{
										num2 = 1;
										continue;
									}
									return;
								}
							}
							finally
							{
								if (lockTaken)
								{
									Monitor.Exit(obj);
								}
							}
						}
						IL_0120:
						num2 = 2;
						break;
						IL_019e:
						num2 = 6;
						break;
						IL_0117:
						num2 = 4;
						break;
						IL_01b6:
						num2 = 0;
						break;
					}
				}
			}
			}
		}

		internal unsafe static void CollectBuffs(Scene scene, List<BuffGraphRow> dest)
		{
			if (dest == null)
			{
				return;
			}
			int num = 0;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (GraphLiveLinkDebug.IsDirectLogicAccess((Scene)(scene), out *(BattleExecutionContext*)((UIntPtr)(&battleExecutionContext))) ? 1 : 2);
					break;
				case 1:
					GraphLiveLinkDebug.CollectBuffsCore((Scene)(scene), (List<GraphLiveLinkDebug.BuffGraphRow>)(dest));
					return;
				case 2:
				{
					GraphLiveLinkDebug.TouchCache((Scene)(scene), (BattleExecutionContext)(battleExecutionContext), (GraphLiveLinkDebug.CollectMask)(((byte)(1))));
					dest.Clear();
					object obj = cacheSync;
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						switch (0)
						{
						}
						Monitor.Enter(obj, ref lockTaken);
						dest.AddRange(publishedBuffs);
						return;
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		internal unsafe static void CollectSkills(Scene scene, List<SkillGraphRow> dest)
		{
			if (dest == null)
			{
				return;
			}
			int num = 0;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (GraphLiveLinkDebug.IsDirectLogicAccess((Scene)(scene), out *(BattleExecutionContext*)((UIntPtr)(&battleExecutionContext))) ? 2 : 1);
					break;
				case 2:
					GraphLiveLinkDebug.CollectSkillsCore((Scene)(scene), (List<GraphLiveLinkDebug.SkillGraphRow>)(dest));
					return;
				case 1:
				{
					GraphLiveLinkDebug.TouchCache((Scene)(scene), (BattleExecutionContext)(battleExecutionContext), (GraphLiveLinkDebug.CollectMask)(((byte)2)));
					dest.Clear();
					object obj = cacheSync;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						}
						Monitor.Enter(obj, ref lockTaken);
						dest.AddRange(publishedSkills);
						return;
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		internal unsafe static void CollectBTs(Scene scene, List<BTGraphRow> dest)
		{
			if (dest == null)
			{
				return;
			}
			int num = 0;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (GraphLiveLinkDebug.IsDirectLogicAccess((Scene)(scene), out *(BattleExecutionContext*)((UIntPtr)(&battleExecutionContext))) ? 1 : 2);
					break;
				case 1:
					GraphLiveLinkDebug.CollectBTsCore((Scene)(scene), (List<GraphLiveLinkDebug.BTGraphRow>)(dest));
					return;
				case 2:
				{
					GraphLiveLinkDebug.TouchCache((Scene)(scene), (BattleExecutionContext)(battleExecutionContext), (GraphLiveLinkDebug.CollectMask)(((byte)(4))));
					dest.Clear();
					object obj = cacheSync;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						}
						Monitor.Enter(obj, ref lockTaken);
						dest.AddRange(publishedBTs);
						return;
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		internal unsafe static void CollectFSMs(Scene scene, List<FSMGraphRow> dest)
		{
			if (dest == null)
			{
				return;
			}
			int num = 0;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					GraphLiveLinkDebug.CollectFsmsCore((Scene)(scene), (List<GraphLiveLinkDebug.FSMGraphRow>)(dest));
					return;
				default:
					num = (GraphLiveLinkDebug.IsDirectLogicAccess((Scene)(scene), out *(BattleExecutionContext*)((UIntPtr)(&battleExecutionContext))) ? 1 : 2);
					break;
				case 2:
				{
					GraphLiveLinkDebug.TouchCache((Scene)(scene), (BattleExecutionContext)(battleExecutionContext), (GraphLiveLinkDebug.CollectMask)(((byte)8)));
					dest.Clear();
					object obj = cacheSync;
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						switch (0)
						{
						}
						Monitor.Enter(obj, ref lockTaken);
						dest.AddRange(publishedFsms);
						return;
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		internal static void RemoveBuff(Scene scene, VGame.Battle.Model.BuffGraph graph)
		{
			int num = 0;
			<>c__DisplayClass30_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass30_0();
					obj.graph = graph;
					if (obj.graph == null)
					{
						return;
					}
					break;
				case 1:
					BattleDebugAPI.Post((Entity)(scene), (System.Action)(new System.Action(obj.<RemoveBuff>b__0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private static void CollectBuffsCore(Scene scene, List<BuffGraphRow> dest)
		{
			int num = 15;
			int num3 = default;
			TeamComponent teamComponent = default;
			List<TeamEntity> list4 = default;
			object obj3 = default;
			List<Unit> list2 = default;
			TeamEntity teamEntity = default;
			int num2 = default;
			Unit unit3 = default;
			object obj8 = default;
			List<BuffGraphRow> list7 = default;
			BattleScriptComponent battleScriptComponent = default;
			List<BuffGraphRow> list3 = default;
			List<BuffGraphRow> list8 = default;
			object obj7 = default;
			Unit unit2 = default;
			List<BuffGraphRow> list = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj5;
				List<BuffGraphRow> list6;
				object obj6;
				List<BuffGraphRow> list5;
				object obj4;
				switch (num)
				{
				default:
					dest.Clear();
					if (scene != null)
					{
						num = 14;
						break;
					}
					obj2 = null;
					goto IL_0294;
				case 10:
					num3 += 1;
					goto IL_00a8;
				case 22:
					obj2 = teamComponent.teamList;
					goto IL_0294;
				case 7:
					list4 = (List<TeamEntity>)obj3;
					if (list4 != null)
					{
						num = 16;
						break;
					}
					goto IL_01ff;
				case 8:
					list2 = ((TeamEntity)(teamEntity)).TeamMember;
					num2 = 0;
					goto IL_023e;
				case 13:
					unit3 = (Unit)obj8;
					if (unit3 == null)
					{
						list7 = dest;
						num = 3;
					}
					else
					{
						list7 = dest;
						num = 2;
					}
					break;
				case 9:
				{
					BattleScriptComponent battleScriptComponent2 = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent2 == null)
					{
						battleScriptComponent = battleScriptComponent2;
						num = 11;
					}
					else
					{
						battleScriptComponent = battleScriptComponent2;
						num = 20;
					}
					break;
				}
				case 20:
					obj5 = battleScriptComponent.DirectorUnit;
					goto IL_02ee;
				case 3:
					list6 = list7;
					obj6 = null;
					goto IL_0318;
				case 0:
					list5 = list3;
					obj4 = null;
					goto IL_02c2;
				case 1:
					GraphLiveLinkDebug.AppendBuffOwner((List<GraphLiveLinkDebug.BuffGraphRow>)(list8), (BuffComponent)(obj7));
					num2 += 1;
					goto IL_023e;
				case 16:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a8;
				case 11:
					obj5 = null;
					goto IL_02ee;
				case 2:
					list6 = list7;
					obj6 = ((Entity)(unit3)).GetComponent<BuffComponent>();
					goto IL_0318;
				case 6:
					if (num3 < list4.Count)
					{
						num = 17;
						break;
					}
					goto IL_01ff;
				case 14:
				{
					TeamComponent teamComponent2 = ((Entity)(scene)).GetComponent<TeamComponent>();
					if (teamComponent2 == null)
					{
						teamComponent = teamComponent2;
						num = 18;
					}
					else
					{
						teamComponent = teamComponent2;
						num = 22;
					}
					break;
				}
				case 4:
					list5 = list3;
					obj4 = ((Entity)(unit2)).GetComponent<BuffComponent>();
					goto IL_02c2;
				case 19:
					GraphLiveLinkDebug.AppendBuffOwner((List<GraphLiveLinkDebug.BuffGraphRow>)(dest), (BuffComponent)(((Entity)(teamEntity)).GetComponent<BuffComponent>()));
					goto IL_0075;
				case 18:
					obj2 = null;
					goto IL_0294;
				case 12:
					num = ((num2 >= list2.Count) ? 19 : 5);
					break;
				case 17:
					teamEntity = list4[num3];
					if (teamEntity != null)
					{
						num = 8;
						break;
					}
					goto IL_0075;
				case 5:
				{
					Unit unit = list2[num2];
					if (unit == null)
					{
						unit2 = unit;
						list3 = dest;
						num = 0;
					}
					else
					{
						unit2 = unit;
						list3 = dest;
						num = 4;
					}
					break;
				}
				case 21:
					{
						GraphLiveLinkDebug.AppendBuffOwner((List<GraphLiveLinkDebug.BuffGraphRow>)(list), (BuffComponent)(obj));
						return;
					}
					IL_023e:
					num = 12;
					break;
					IL_0075:
					num = 10;
					break;
					IL_00a8:
					num = 6;
					break;
					IL_01ff:
					if (scene != null)
					{
						num = 9;
						break;
					}
					obj5 = null;
					goto IL_02ee;
					IL_02c2:
					obj7 = obj4;
					list8 = list5;
					num = 1;
					break;
					IL_0318:
					obj = obj6;
					list = list6;
					num = 21;
					break;
					IL_02ee:
					obj8 = obj5;
					num = 13;
					break;
					IL_0294:
					obj3 = obj2;
					num = 7;
					break;
				}
			}
		}

		private unsafe static void AppendBuffOwner(List<BuffGraphRow> dest, BuffComponent buffComp)
		{
			if (buffComp == null)
			{
				return;
			}
			int num = 3;
			string groupLabel = default;
			bool highlight = default;
			int unitLogicId = default;
			Unit unit2 = default;
			TeamEntity teamEntity = default;
			Entity entity = default;
			int? num4 = default;
			int teamId = default;
			Unit unit = default;
			TeamComponent teamComponent = default;
			TeamEntity teamEntity3 = default;
			List<BuffGraphRow> list = default;
			int num3 = default;
			List<SimpleBuff> list2 = default;
			SimpleBuff simpleBuff = default;
			VGame.Battle.Model.BuffGraph graph = default;
			int num2 = default;
			while (true)
			{
				int? num5;
				switch (num)
				{
				case 7:
					groupLabel = "Director";
					highlight = (byte)(1) != 0;
					unitLogicId = ((Unit)(unit2)).LogicId;
					goto IL_00d8;
				case 9:
					num5 = null;
					goto IL_0269;
				case 2:
					teamEntity = entity as TeamEntity;
					if (teamEntity == null)
					{
						goto IL_00d8;
					}
					num = 5;
					break;
				case 6:
					num = ((((Unit)(unit2)).Type == (EEntityType)(4)) ? 7 : 4);
					break;
				case 1:
					num5 = null;
					goto IL_0269;
				case 10:
				{
					int? num6 = num4;
					teamId = num6.GetValueOrDefault();
					goto IL_00d8;
				}
				case 4:
				{
					unit = unit2;
					groupLabel = ZString.Format((string)("Unit-{0}-{1}"), (((Unit)(unit)).Id), (string)(((Unit)(unit)).Name()));
					highlight = GraphLiveLinkDebug.IsMainMember((Unit)(unit));
					unitLogicId = ((Unit)(unit)).LogicId;
					TeamComponent teamComponent2 = ((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>();
					if (teamComponent2 == null)
					{
						teamComponent = teamComponent2;
						num = 1;
					}
					else
					{
						teamComponent = teamComponent2;
						num = 8;
					}
					break;
				}
				case 11:
					num5 = ((TeamEntity)(teamEntity3)).TeamId;
					goto IL_0269;
				default:
					groupLabel = string.Empty;
					highlight = (byte)(0) != 0;
					teamId = 0;
					unitLogicId = ExprUtility.Multiply((-1691519837), (0));
					entity = ((Entity)(buffComp)).Parent;
					unit2 = entity as Unit;
					num = ((unit2 != null) ? 6 : 2);
					break;
				case 8:
				{
					TeamEntity teamEntity2 = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
					if (teamEntity2 == null)
					{
						teamEntity3 = teamEntity2;
						num = 9;
					}
					else
					{
						teamEntity3 = teamEntity2;
						num = 11;
					}
					break;
				}
				case 5:
					groupLabel = ZString.Format((string)("Team-{0}"), (((Entity)(teamEntity)).Id));
					teamId = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_00d8;
				case 0:
					{
						PooledObject<List<BuffGraphRow>> pooledObject = ListPool<GraphLiveLinkDebug.BuffGraphRow>.Get(out *(List<GraphLiveLinkDebug.BuffGraphRow>*)((UIntPtr)(&list)));
						try
						{
							num = 8;
							while (true)
							{
								switch (num)
								{
								case 7:
									num = ((num3 < list2.Count) ? 2 : 4);
									break;
								default:
									list2 = ((BuffComponent)(buffComp)).buffs;
									num3 = 0;
									goto IL_02e9;
								case 4:
									num = ((list.Count == 0) ? 1 : 5);
									break;
								case 2:
									simpleBuff = list2[num3];
									graph = simpleBuff.graph;
									if (graph != null)
									{
										num = 9;
										break;
									}
									goto IL_0360;
								case 6:
									if (num2 >= list.Count)
									{
										return;
									}
									num = 3;
									break;
								case 3:
								{
									BuffGraphRow item = list[num2];
									item.GroupStart = num2 == ExprUtility.Multiply((-1691519837), (0));
									dest.Add(item);
									num2 += 1;
									goto IL_03b0;
								}
								case 1:
									dest.Add(new BuffGraphRow
									{
										GroupStart = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
										GroupLabel = groupLabel,
										Highlight = highlight,
										TeamId = teamId,
										UnitLogicId = unitLogicId
									});
									return;
								case 9:
									list.Add(new BuffGraphRow
									{
										GroupLabel = groupLabel,
										Highlight = highlight,
										TeamId = teamId,
										UnitLogicId = unitLogicId,
										HasGraph = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
										EntryLabel = ZString.Format((string)("{0}-{1}-Lv.{2}"), (simpleBuff.buffConfigId), (string)(graph.name), (simpleBuff.level)),
										GraphId = ((Graph)(graph)).graphId,
										Graph = graph
									});
									goto IL_0360;
								case 0:
									num3 += 1;
									goto IL_02e9;
								case 5:
									{
										num2 = 0;
										goto IL_03b0;
									}
									IL_03b0:
									num = 6;
									break;
									IL_0360:
									num = 0;
									break;
									IL_02e9:
									num = 7;
									break;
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
					IL_0269:
					num4 = num5;
					num = 10;
					break;
					IL_00d8:
					num = 0;
					break;
				}
			}
		}

		private static void CollectSkillsCore(Scene scene, List<SkillGraphRow> dest)
		{
			int num = 9;
			BattleScriptComponent battleScriptComponent2 = default;
			TeamEntity teamEntity2 = default;
			List<TeamEntity> list = default;
			int num3 = default;
			List<Unit> list2 = default;
			object obj11 = default;
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			Unit unit2 = default;
			object obj8 = default;
			Unit unit3 = default;
			int num2 = default;
			TeamComponent teamComponent = default;
			object obj5 = default;
			Dictionary<string, PuppetInfo> dictionary = default;
			object obj4 = default;
			PuppetInfo puppetInfo = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			object obj2 = default;
			object obj10 = default;
			SkillComponent skillComponent2 = default;
			while (true)
			{
				object obj3;
				object obj6;
				object obj12;
				object obj7;
				object obj9;
				switch (num)
				{
				case 19:
					obj3 = battleScriptComponent2.DirectorUnit;
					goto IL_0241;
				case 18:
					obj6 = ((TeamEntity)(teamEntity2)).TeamMember;
					goto IL_0295;
				case 1:
				{
					TeamEntity teamEntity = list[num3];
					if (teamEntity == null)
					{
						teamEntity2 = teamEntity;
						num = 0;
					}
					else
					{
						teamEntity2 = teamEntity;
						num = 18;
					}
					break;
				}
				case 7:
					obj12 = null;
					goto IL_02bf;
				case 3:
					list2 = (List<Unit>)obj11;
					if (list2 != null)
					{
						num = 5;
						break;
					}
					goto IL_04bc;
				default:
					dest.Clear();
					if (scene != null)
					{
						num = 6;
						break;
					}
					obj3 = null;
					goto IL_0241;
				case 14:
					obj12 = ((PuppetOwnerComponent)(puppetOwnerComponent2)).PuppetDic;
					goto IL_02bf;
				case 6:
				{
					BattleScriptComponent battleScriptComponent = ((Entity)(scene)).GetBattleScriptComponent();
					if (battleScriptComponent == null)
					{
						battleScriptComponent2 = battleScriptComponent;
						num = 15;
					}
					else
					{
						battleScriptComponent2 = battleScriptComponent;
						num = 19;
					}
					break;
				}
				case 16:
					unit2 = (Unit)obj8;
					if (scene != null)
					{
						num = 12;
						break;
					}
					obj7 = null;
					goto IL_026b;
				case 10:
					obj7 = null;
					goto IL_026b;
				case 2:
					unit3 = list2[num2];
					if (unit3 != null)
					{
						num = 20;
						break;
					}
					goto IL_043f;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04ad;
				case 12:
				{
					TeamComponent teamComponent2 = ((Entity)(scene)).GetComponent<TeamComponent>();
					if (teamComponent2 == null)
					{
						teamComponent = teamComponent2;
						num = 10;
					}
					else
					{
						teamComponent = teamComponent2;
						num = 11;
					}
					break;
				}
				case 13:
					num3 = 0;
					goto IL_04c8;
				case 20:
				{
					GraphLiveLinkDebug.AppendSkill((List<GraphLiveLinkDebug.SkillGraphRow>)(dest), (SkillComponent)(((Entity)(unit3)).GetComponent<SkillComponent>()), (Unit)(unit2));
					PuppetOwnerComponent puppetOwnerComponent = ((Entity)(unit3)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent == null)
					{
						puppetOwnerComponent2 = puppetOwnerComponent;
						num = 7;
					}
					else
					{
						puppetOwnerComponent2 = puppetOwnerComponent;
						num = 14;
					}
					break;
				}
				case 11:
					obj7 = teamComponent.teamList;
					goto IL_026b;
				case 0:
					obj6 = null;
					goto IL_0295;
				case 17:
					list = (List<TeamEntity>)obj5;
					if (list != null)
					{
						num = 13;
						break;
					}
					goto IL_047a;
				case 4:
					dictionary = (Dictionary<string, PuppetInfo>)obj4;
					if (dictionary != null)
					{
						num = 8;
						break;
					}
					goto IL_043f;
				case 15:
					obj3 = null;
					goto IL_0241;
				case 8:
					{
						Dictionary<string, PuppetInfo>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0392:
								num = 1;
								while (true)
								{
									object obj;
									switch (num)
									{
									case 2:
									{
										Unit puppet = puppetInfo.puppet;
										if (puppet == null)
										{
											unit = puppet;
											num = 3;
										}
										else
										{
											unit = puppet;
											num = 4;
										}
										continue;
									}
									case 3:
										obj = null;
										goto IL_03d8;
									case 0:
										obj = null;
										goto IL_03d8;
									case 7:
										skillComponent = (SkillComponent)obj2;
										if (skillComponent != null)
										{
											num = 6;
											continue;
										}
										break;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_02e2;
										}
										num = 5;
										continue;
									default:
									{
										PuppetInfo value = enumerator.Current.Value;
										if (value == null)
										{
											puppetInfo = value;
											num = 0;
										}
										else
										{
											puppetInfo = value;
											num = 2;
										}
										continue;
									}
									case 6:
										GraphLiveLinkDebug.AppendSkill((List<GraphLiveLinkDebug.SkillGraphRow>)(dest), (SkillComponent)(skillComponent), (Unit)(unit2));
										break;
									case 4:
										{
											obj = ((Entity)(unit)).GetComponent<SkillComponent>();
											goto IL_03d8;
										}
										IL_03d8:
										obj2 = obj;
										num = 7;
										continue;
									}
									goto IL_0392;
									continue;
									end_IL_02e2:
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
						goto IL_043f;
					}
					IL_04c8:
					num = 1;
					goto IL_041a;
					IL_0495:
					if (num2 < list2.Count)
					{
						num = 2;
						break;
					}
					goto IL_04bc;
					IL_0241:
					obj8 = obj3;
					num = 16;
					break;
					IL_0488:
					obj9 = ((Entity)(unit2)).GetComponent<SkillComponent>();
					goto IL_04f0;
					IL_0468:
					num2 += 1;
					goto IL_04ad;
					IL_04ad:
					num = 5;
					goto IL_041a;
					IL_043f:
					num = 2;
					goto IL_041a;
					IL_047a:
					if (unit2 == null)
					{
						obj9 = null;
						goto IL_04f0;
					}
					num = 4;
					goto IL_041a;
					IL_026b:
					obj5 = obj7;
					num = 17;
					break;
					IL_04f0:
					obj10 = obj9;
					num = 3;
					goto IL_041a;
					IL_0295:
					obj11 = obj6;
					num = 3;
					break;
					IL_02bf:
					obj4 = obj12;
					num = 4;
					break;
					IL_04bc:
					num = 0;
					goto IL_041a;
					IL_041a:
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						case 6:
							GraphLiveLinkDebug.AppendSkill((List<GraphLiveLinkDebug.SkillGraphRow>)(dest), (SkillComponent)(skillComponent2), (Unit)(unit2));
							return;
						default:
							goto IL_0468;
						case 4:
							goto IL_0488;
						case 5:
							goto IL_0495;
						case 3:
							skillComponent2 = (SkillComponent)obj10;
							if (skillComponent2 != null)
							{
								num = 6;
								continue;
							}
							return;
						case 0:
							goto IL_04d4;
						}
						break;
					}
					if (num3 < list.Count)
					{
						num = 1;
						break;
					}
					goto IL_047a;
					IL_04d4:
					num3 += 1;
					goto IL_04c8;
				}
			}
		}

		private static void AppendSkill(List<SkillGraphRow> dest, SkillComponent skillComp, Unit director)
		{
			int num;
			if (skillComp != null)
			{
				num = 4;
				goto IL_0009;
			}
			object obj = null;
			goto IL_017c;
			IL_0009:
			ref SkillGraphRow reference2 = default;
			SkillGraph skillGraph = default;
			SkillGraphRow skillGraphRow = default;
			Unit unit = default;
			object obj2 = default;
			SkillGraphRow item = default;
			ref SkillGraphRow reference3 = default;
			int highlight = default;
			while (true)
			{
				ref SkillGraphRow reference;
				int num2;
				switch (num)
				{
				case 7:
					reference = ref reference2;
					num2 = 1;
					goto IL_01a6;
				case 5:
					skillGraph = ((SkillComponent)(skillComp)).CurrentSkill;
					skillGraphRow = new SkillGraphRow
					{
						GroupLabel = ZString.Format((string)("Unit-{0}-{1}"), (((Unit)(unit)).Id), (string)(((Unit)(unit)).Name()))
					};
					if (unit != director)
					{
						reference2 = ref skillGraphRow;
						num = 6;
					}
					else
					{
						reference2 = ref skillGraphRow;
						num = 7;
					}
					continue;
				case 3:
					unit = obj2 as Unit;
					if (unit != null)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					item.HasGraph = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					item.EntryLabel = ZString.Format((string)("{0}-{1}"), (((Graph)(skillGraph)).graphId), (string)(((Graph)(skillGraph)).Name));
					item.GraphId = ((Graph)(skillGraph)).graphId;
					item.Graph = skillGraph;
					goto IL_0050;
				case 0:
					reference3.Highlight = (byte)highlight != 0;
					item = skillGraphRow;
					if (skillGraph != null)
					{
						num = 2;
						continue;
					}
					goto IL_0050;
				case 6:
					reference = ref reference2;
					num2 = (GraphLiveLinkDebug.IsMainMember((Unit)(unit)) ? 1 : 0);
					goto IL_01a6;
				case 1:
					{
						dest.Add(item);
						return;
					}
					IL_0050:
					num = 1;
					continue;
					IL_01a6:
					highlight = num2;
					reference3 = ref reference;
					num = 0;
					continue;
				}
				break;
			}
			obj = ((Entity)(skillComp)).Parent;
			goto IL_017c;
			IL_017c:
			obj2 = obj;
			num = 3;
			goto IL_0009;
		}

		private unsafe static void CollectBTsCore(Scene scene, List<BTGraphRow> dest)
		{
			switch (0)
			{
			default:
			{
				dest.Clear();
				List<Unit> list = default;
				PooledObject<List<Unit>> pooledObject = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list)));
				try
				{
					int num;
					if (scene != null)
					{
						num = 2;
						goto IL_0039;
					}
					goto IL_009b;
					IL_009b:
					num = 11;
					goto IL_0039;
					IL_0039:
					int num2 = default;
					TeamEntity teamEntity = default;
					List<TeamEntity> list2 = default;
					TeamComponent teamComponent = default;
					object obj = default;
					UnitComponent unitComponent2 = default;
					int num3 = default;
					while (true)
					{
						object obj2;
						switch (num)
						{
						case 4:
							break;
						case 3:
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0081;
						case 8:
							GraphLiveLinkDebug.AppendBT((List<GraphLiveLinkDebug.BTGraphRow>)(dest), (BTComponent)(((Entity)(teamEntity)).GetComponent<BTComponent>()), (string)(ZString.Concat((string)("Team"), (((Entity)(teamEntity)).Id))));
							goto IL_0198;
						case 5:
							obj2 = null;
							goto IL_02ad;
						case 10:
							teamEntity = list2[num2];
							if (teamEntity != null)
							{
								num = 8;
								continue;
							}
							goto IL_0198;
						case 12:
							obj2 = teamComponent.teamList;
							goto IL_02ad;
						case 1:
							list2 = (List<TeamEntity>)obj;
							if (list2 == null)
							{
								return;
							}
							num = 3;
							continue;
						case 7:
							if (num2 < list2.Count)
							{
								num = 10;
								continue;
							}
							return;
						case 9:
							((UnitComponent)(unitComponent2)).GetUnits((List<Unit>)(list), (EEntityType)(0), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							break;
						case 13:
						{
							Unit unit = list[num3];
							GraphLiveLinkDebug.AppendBT((List<GraphLiveLinkDebug.BTGraphRow>)(dest), (BTComponent)(((Entity)(unit)).GetComponent<BTComponent>()), (string)(((Unit)(unit)).Name()));
							num3 += 1;
							goto IL_0187;
						}
						case 14:
						{
							TeamComponent teamComponent2 = ((Entity)(scene)).GetComponent<TeamComponent>();
							if (teamComponent2 == null)
							{
								teamComponent = teamComponent2;
								num = 5;
							}
							else
							{
								teamComponent = teamComponent2;
								num = 12;
							}
							continue;
						}
						case 6:
							if (num3 >= list.Count)
							{
								if (scene == null)
								{
									obj2 = null;
									goto IL_02ad;
								}
								num = 14;
								continue;
							}
							num = 13;
							continue;
						case 0:
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0081;
						case 11:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0187;
						default:
							{
								UnitComponent unitComponent = ((Entity)(scene)).GetComponent<UnitComponent>();
								if (unitComponent == null)
								{
									unitComponent2 = unitComponent;
									num = 4;
								}
								else
								{
									unitComponent2 = unitComponent;
									num = 9;
								}
								continue;
							}
							IL_0081:
							num = 7;
							continue;
							IL_02ad:
							obj = obj2;
							num = 1;
							continue;
							IL_0187:
							num = 6;
							continue;
							IL_0198:
							num = 0;
							continue;
						}
						break;
					}
					goto IL_009b;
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

		private static void AppendBT(List<BTGraphRow> dest, BTComponent btComp, string label)
		{
			int num;
			if (btComp != null)
			{
				num = 2;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0047;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (obj2 != null)
					{
						goto IL_002a;
					}
					return;
				case 1:
					dest.Add(new BTGraphRow
					{
						Label = label,
						GraphId = ((Graph)(((BTComponent)(btComp)).BT)).graphId,
						Graph = ((BTComponent)(btComp)).BT,
						Component = btComp
					});
					return;
				}
				break;
				IL_002a:
				num = 1;
			}
			obj = ((BTComponent)(btComp)).BT;
			goto IL_0047;
			IL_0047:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		private unsafe static void CollectFsmsCore(Scene scene, List<FSMGraphRow> dest)
		{
			switch (0)
			{
			default:
			{
				dest.Clear();
				List<Unit> list = default;
				PooledObject<List<Unit>> pooledObject = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list)));
				try
				{
					int num;
					if (scene != null)
					{
						num = 0;
						goto IL_003c;
					}
					goto IL_01ec;
					IL_01ec:
					num = 9;
					goto IL_003c;
					IL_003c:
					UnitComponent unitComponent = default;
					object obj2 = default;
					int num2 = default;
					Unit unit = default;
					FSMComponent fSMComponent = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 8:
							((UnitComponent)(unitComponent)).GetUnits((List<Unit>)(list), (EEntityType)(0), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							break;
						default:
						{
							UnitComponent unitComponent2 = ((Entity)(scene)).GetComponent<UnitComponent>();
							if (unitComponent2 == null)
							{
								unitComponent = unitComponent2;
								num = 3;
							}
							else
							{
								unitComponent = unitComponent2;
								num = 8;
							}
							continue;
						}
						case 7:
							if (obj2 != null)
							{
								num = 2;
								continue;
							}
							goto IL_00ff;
						case 5:
							if (num2 < list.Count)
							{
								num = 1;
								continue;
							}
							return;
						case 6:
							num2 += 1;
							goto IL_006d;
						case 2:
							dest.Add(new FSMGraphRow
							{
								Label = ZString.Concat((string)(((Unit)(unit)).Name()), (((Unit)(unit)).Id)),
								Highlight = GraphLiveLinkDebug.IsMainMember((Unit)(unit)),
								GraphId = ((Graph)(((FSMComponent)(fSMComponent)).Fsm)).graphId,
								Graph = ((FSMComponent)(fSMComponent)).Fsm,
								Component = fSMComponent
							});
							goto IL_00ff;
						case 9:
							num2 = 0;
							goto IL_006d;
						case 4:
							obj = ((FSMComponent)(fSMComponent)).Fsm;
							goto IL_0220;
						case 1:
							unit = list[num2];
							fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
							if (fSMComponent == null)
							{
								obj = null;
								goto IL_0220;
							}
							num = 4;
							continue;
						case 3:
							break;
							IL_00ff:
							num = 6;
							continue;
							IL_0220:
							obj2 = obj;
							num = 7;
							continue;
							IL_006d:
							num = 5;
							continue;
						}
						break;
					}
					goto IL_01ec;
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

		private static bool IsMainMember(Unit unit)
		{
			switch (0)
			{
			default:
			{
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
				try
				{
					int num = 2;
					TeamEntity teamEntity = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num)
						{
						case 0:
							obj2 = null;
							goto IL_009f;
						case 1:
							obj2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
							goto IL_009f;
						case 3:
							{
								return obj == unit;
							}
							IL_009f:
							obj = obj2;
							num = 3;
							continue;
						}
						TeamEntity teamEntity2 = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
						if (teamEntity2 == null)
						{
							teamEntity = teamEntity2;
							num = 0;
						}
						else
						{
							teamEntity = teamEntity2;
							num = 1;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
