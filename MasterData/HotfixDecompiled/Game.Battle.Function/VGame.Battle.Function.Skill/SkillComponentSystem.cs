namespace VGame.Battle.Function.Skill
{
	[FriendOf(typeof(SkillComponent))]
	public static class SkillComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_SkillComponent_AwakeSystem : AwakeSystem<SkillComponent>
		{
			protected override void Awake(SkillComponent self)
			{
				SkillComponentSystem.Awake((SkillComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_SkillComponent_DestroySystem : DestroySystem<SkillComponent>
		{
			protected override void Destroy(SkillComponent self)
			{
				SkillComponentSystem.Destroy((SkillComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_SkillComponent_ResetSystem : ResetSystem<SkillComponent>
		{
			protected override void Reset(SkillComponent self)
			{
				SkillComponentSystem.Reset((SkillComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Start>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SkillGraph skill;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 0);
					ETTask<bool> eTTask = default;
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SkillComponentSystem.<Start>d__10*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							((SkillComponent)(skill.Parent)).CurrentSkill = (SkillGraph)(skill);
							unit = ((Entity)(skill.Parent)).Parent as Unit;
							if (unit != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_00eb;
						case 4:
							((SkillComponent)(skill.Parent)).AtkSourceSkill = (SkillGraph)(skill);
							goto IL_00eb;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f7;
						case 6:
							if (((Unit)(unit)).Type == (EEntityType)(1))
							{
								num2 = 4;
								continue;
							}
							goto IL_00eb;
						case 1:
							SkillComponentSystem._realStart((SkillGraph)(skill));
							eTTask = ((ETTask<bool>)(skill.tcs)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f7;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00eb:
							num2 = 1;
							continue;
							IL_00f7:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartSkill>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SkillComponent self;

			public int skillId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SkillComponentSystem.<StartSkill>d__7*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							eTTask = ((ETTask<bool>)(((SkillGraph)(((SkillComponent)(self)).AddSkillInfo((skillId)))).Start())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b4;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00b4:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[EntitySystem]
		private static void Awake(this SkillComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_SyncLoadedSkill>)(new Action<Evt_SyncLoadedSkill>(self.SyncLoadedSkil)), (((byte)(0))) != 0);
				((SkillComponent)(self)).StopAll();
				return;
			}
			TraceRt.E0((498543115));
			goto IL_002f;
		}

		[EntitySystem]
		private static void Destroy(this SkillComponent self)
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
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_SyncLoadedSkill>)(new Action<Evt_SyncLoadedSkill>(self.SyncLoadedSkil)));
				((SkillComponent)(self)).StopAll();
				return;
			}
			TraceRt.E0((203999636));
			goto IL_0040;
		}

		[EntitySystem]
		private static void Reset(this SkillComponent self)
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
				((SkillComponent)(self)).StopAll();
				((SkillComponent)(self)).ReInit();
				return;
			}
			TraceRt.E0((478989295));
			goto IL_0029;
		}

		public static void ReInit(this SkillComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0064:
			num = 3;
			goto IL_0008;
			IL_0008:
			SkillComponent skillComponent = default;
			int num2 = default;
			while (true)
			{
				SkillComponent skillComponent2;
				int num3;
				switch (num)
				{
				case 0:
					skillComponent2 = skillComponent;
					num3 = TraceRt.WI((num2), (492985964));
					goto IL_0098;
				case 3:
					skillComponent2 = self;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						skillComponent = skillComponent2;
						num = 0;
						continue;
					}
					goto IL_0098;
				case 1:
					{
						skillComponent.bDelayBreakDefense = (byte)num2 != 0;
						return;
					}
					IL_0098:
					num2 = num3;
					skillComponent = skillComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((144464761), (-882620521))));
			goto IL_0064;
		}

		public static void EnterFrame(this SkillComponent self, FP fixedDeltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0056;
			IL_0056:
			num = 2;
			goto IL_000b;
			IL_000b:
			SkillGraph skillGraph = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Graph)(skillGraph)).UpdateGraph((fixedDeltaTime));
					goto IL_013e;
				case 0:
					num2 = 0;
					goto IL_0036;
				case 6:
					if (num2 >= ((SkillComponent)(self)).SkillList.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					if (!((Unit)(((Entity)(self)).GetParent<Unit>())).bHost)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					skillGraph = ((SkillComponent)(self)).SkillList[num2];
					if (((Graph)(skillGraph)).isRunning)
					{
						num = 7;
						continue;
					}
					goto IL_013e;
				case 7:
					if (((Graph)(skillGraph)).updateMode == (Graph.UpdateMode)3)
					{
						num = 5;
						continue;
					}
					goto IL_013e;
				case 1:
					{
						num2 += 1;
						goto IL_0036;
					}
					IL_0036:
					num = 6;
					continue;
					IL_013e:
					num = 1;
					continue;
				}
				break;
			}
			int num3 = 0x39AADD93 ^ 963137475;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num3), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0056;
		}

		internal static void ResetOpeningSkills(this SkillComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0107;
			IL_0107:
			num = 4;
			goto IL_0008;
			IL_0008:
			SkillGraph skillGraph = default;
			int num2 = default;
			SkillGraph skillGraph3 = default;
			int num4 = default;
			List<SkillGraph> list2 = default;
			List<SkillGraph> list3 = default;
			int num5 = default;
			SkillGraph skillGraph4 = default;
			while (true)
			{
				List<SkillGraph> list;
				int num3;
				SkillGraph skillGraph2;
				switch (num)
				{
				case 10:
					skillGraph = ((SkillComponent)(self)).SkillList[num2];
					if (skillGraph.tcs != null)
					{
						num = 7;
						continue;
					}
					goto IL_00b9;
				case 5:
					throw new InvalidOperationException($"开战时无法重建技能 {((Graph)(skillGraph)).graphId}");
				case 7:
				{
					List<SkillGraph> list4 = ((SkillComponent)(self)).SkillList;
					int num6 = num2;
					SkillGraph skillGraph5 = SkillComponentSystem.CreateSkill((SkillComponent)(self), (((Graph)(skillGraph)).graphId));
					if (skillGraph5 == null)
					{
						skillGraph3 = skillGraph5;
						num4 = num6;
						list2 = list4;
						num = 5;
					}
					else
					{
						skillGraph3 = skillGraph5;
						num4 = num6;
						list2 = list4;
						num = 0;
					}
					continue;
				}
				case 9:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00cf;
				case 8:
					list = list3;
					num3 = num5;
					skillGraph2 = skillGraph4;
					TraceRt.WS((76203987));
					goto IL_01ca;
				case 2:
					list3[num5] = skillGraph4;
					goto IL_00b9;
				case 0:
					list = list2;
					num3 = num4;
					skillGraph2 = skillGraph3;
					if (TraceRt.On)
					{
						skillGraph4 = skillGraph2;
						num5 = num3;
						list3 = list;
						num = 8;
						continue;
					}
					goto IL_01ca;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00cf;
				case 3:
					num = ((num2 >= ((SkillComponent)(self)).SkillList.Count) ? 1 : 10);
					continue;
				case 1:
					{
						((SkillComponent)(self)).CurrentSkill = (SkillGraph)(null);
						((SkillComponent)(self)).CurrentSubSkillIndex = (0);
						((SkillComponent)(self)).AtkSourceSkill = (SkillGraph)(null);
						((SkillComponent)(self)).AtkSourceSubSkillIndex = (ExprUtility.Multiply((-1691519837), (0)));
						((SkillComponent)(self)).PoseDirection = (EPoseDirection)(0);
						((SkillComponent)(self)).bInDodge = (((byte)(0))) != 0;
						((SkillComponent)(self)).ClearAbortInput();
						((SkillComponent)(self)).ReInit();
						return;
					}
					IL_00b9:
					num = 9;
					continue;
					IL_01ca:
					skillGraph4 = skillGraph2;
					num5 = num3;
					list3 = list;
					num = 2;
					continue;
					IL_00cf:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((91176223));
			goto IL_0107;
		}

		public static void ResetSkill(this SkillComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<SkillGraph> list = default;
			while (true)
			{
				List<SkillGraph> list2;
				switch (num)
				{
				case 0:
					((SkillComponent)(self)).StopAll();
					list2 = ((SkillComponent)(self)).SkillList;
					if (TraceRt.On)
					{
						list = list2;
						num = 3;
						continue;
					}
					goto IL_009d;
				case 3:
					list2 = list;
					TraceRt.WS((503561430));
					goto IL_009d;
				case 1:
					{
						list.Clear();
						((SkillComponent)(self)).bInDodge = (((byte)(0))) != 0;
						return;
					}
					IL_009d:
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-431072459), (-1734533926))));
			goto IL_0071;
		}

		[AsyncStateMachine(typeof(<StartSkill>d__7))]
		public unsafe static ETTask<bool> StartSkill(this SkillComponent self, int skillId)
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
				<StartSkill>d__7 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.self = self;
				obj.skillId = skillId;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(SkillComponentSystem.<StartSkill>d__7*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E1((361064826), (skillId));
			goto IL_0041;
		}

		public static SkillGraph AddVariable<T>(this SkillGraph skill, string key, T value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((429023215));
			}
			Variable variable = ((IBlackboard)(((Graph)(skill)).localBlackboard)).GetVariable((string)(key), (Type)(null));
			if (variable != null)
			{
				if (((Variable)(variable)).varType == typeof(T))
				{
					((Variable<T>)variable).value = value;
					return skill;
				}
				((Variable)(variable)).value = (value);
				return skill;
			}
			((Graph)(skill)).localBlackboard.AddVariable(key, value);
			return skill;
		}

		public static SkillGraph AddVariable(this SkillGraph skill, string key, Type t, object value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0097;
			IL_0097:
			num = 2;
			goto IL_0008;
			IL_0008:
			Variable variable = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					variable = ((IBlackboard)(((Graph)(skill)).localBlackboard)).GetVariable((string)(key), (Type)(null));
					num = ((variable == null) ? 1 : 0);
					continue;
				case 0:
					_ = ((Variable)(variable)).varType == t;
					((Variable)(variable)).value = (value);
					return skill;
				case 1:
					((Variable)(((IBlackboard)(((Graph)(skill)).localBlackboard)).AddVariable((string)(key), (Type)(t)))).value = (value);
					return skill;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-431640511), (-30907345))));
			goto IL_0097;
		}

		[AsyncStateMachine(typeof(<Start>d__10))]
		public unsafe static ETTask<bool> Start(this SkillGraph skill)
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
				<Start>d__10 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.skill = skill;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(SkillComponentSystem.<Start>d__10*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((276386465));
			goto IL_0040;
		}

		private unsafe static void _realStart(this SkillGraph skill)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0022;
			IL_0022:
			num = 3;
			goto IL_0009;
			IL_0009:
			SkillGraph skillGraph = default;
			ETTask<bool> eTTask = default;
			List<SkillGraph> list = default;
			SkillGraph current = default;
			NestedFSMState nestedFSMState = default;
			FSMComponent fSMComponent3 = default;
			FSMState fSMState = default;
			object obj2 = default;
			cfg.action.EActionType eActionType = default;
			HurtComponent hurtComponent = default;
			Unit unit = default;
			UniFSM uniFSM = default;
			FSMComponent fSMComponent2 = default;
			TSVector attackDirection = default;
			int num3 = default;
			while (true)
			{
				SkillGraph skillGraph2;
				ETTask<bool> eTTask2;
				switch (num)
				{
				case 2:
					skillGraph2 = skillGraph;
					eTTask2 = eTTask;
					TraceRt.WO((eTTask2), (26940981));
					goto IL_009a;
				case 3:
					skillGraph2 = skill;
					eTTask2 = ETTask<bool>.Create((((byte)(0))) != 0);
					if (TraceRt.On)
					{
						eTTask = eTTask2;
						skillGraph = skillGraph2;
						num = 2;
						continue;
					}
					goto IL_009a;
				case 1:
					{
						skillGraph.tcs = eTTask;
						PooledObject<List<SkillGraph>> pooledObject = ListPool<SkillGraph>.Get(out *(List<SkillGraph>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								((SkillComponent)(skill.Parent)).GetCurrentSkills((List<SkillGraph>)(list));
								List<SkillGraph>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_011e:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 3:
												Log.Error((string)(ZString.Format((string)("技能配置不存在: {0}"), (((Graph)(current)).graphId))));
												((ETTask<bool>)(skill.tcs)).SetResult((((byte)(0))) != 0);
												return;
											default:
												current = enumerator.Current;
												num = ((((TbCommonSkill)(((Tables)(CfgManager.tables)).TbCommonSkill)).Get((((Graph)(current)).graphId)) == null) ? 2 : 1);
												continue;
											case 2:
												if (current != skill)
												{
													num = 3;
													continue;
												}
												break;
											case 0:
												if (enumerator.MoveNext())
												{
													num = 4;
													continue;
												}
												goto end_IL_0101;
											case 1:
												SkillComponentSystem.StopSkill((SkillComponent)(skill.Parent), (SkillGraph)(current));
												break;
											}
											goto IL_011e;
											continue;
											end_IL_0101:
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
								num = 6;
								while (true)
								{
									int num2;
									FSMComponent fSMComponent;
									object obj;
									switch (num)
									{
									case 10:
										if (((FSM)(((FSMStateNested<UniFSM>)(nestedFSMState)).subGraph)).currentState.tag == 23)
										{
											goto IL_0599;
										}
										goto IL_05a5;
									case 2:
									{
										FSMComponent fSMComponent5 = fSMComponent3;
										fSMState = (FSMState)obj2;
										eActionType = ((FSMComponent)(fSMComponent5)).CurrentRootStateTag();
										if (eActionType != (cfg.action.EActionType)ExprUtility.Add((2018297415), (-2018297411)))
										{
											num = 14;
											break;
										}
										goto IL_0524;
									}
									case 5:
										if (!((HurtComponent)(hurtComponent)).AttackInfo.IsBackHit)
										{
											num2 = -1;
											goto IL_0605;
										}
										num = 3;
										break;
									case 15:
										if (((FSM)(((FSMStateNested<UniFSM>)(nestedFSMState)).subGraph)).currentState.tag != 10)
										{
											num = 13;
											break;
										}
										goto IL_0599;
									case 12:
										((Graph)(skill)).StartGraph((IUniAgent)(((Entity)(skill.Parent)).Parent as IUniAgent), (IBlackboard)(((Graph)(skill)).localBlackboard), (Graph.UpdateMode)(3), (Action<bool>)(new Action<bool>(skill.OnSkillEnd)), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
										return;
									case 7:
									{
										FSMComponent fSMComponent4 = ((Entity)(unit)).GetComponent<FSMComponent>();
										UniFSM uniFSM2 = ((FSMComponent)(fSMComponent4)).Fsm;
										if (uniFSM2 == null)
										{
											uniFSM = uniFSM2;
											fSMComponent2 = fSMComponent4;
											num = 11;
										}
										else
										{
											uniFSM = uniFSM2;
											fSMComponent2 = fSMComponent4;
											num = 0;
										}
										break;
									}
									case 1:
										if (((Unit)(unit)).Type != (EEntityType)(4))
										{
											num = 7;
											break;
										}
										goto IL_05a5;
									case 11:
										fSMComponent = fSMComponent2;
										obj = null;
										goto IL_05f5;
									case 3:
										num2 = 1;
										goto IL_0605;
									case 4:
										hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
										attackDirection = ((HurtComponent)(hurtComponent)).AttackInfo.AttackDirection;
										((SkillGraph)(skill)).AddVariable((string)("IsBackHit"), ((((HurtComponent)(hurtComponent)).AttackInfo.IsBackHit ? ((byte)1) : ((byte)0))) != 0);
										nestedFSMState = fSMState as NestedFSMState;
										if (nestedFSMState != null)
										{
											num = 9;
											break;
										}
										goto IL_05a5;
									case 13:
										if (((FSM)(((FSMStateNested<UniFSM>)(nestedFSMState)).subGraph)).currentState.tag != 13)
										{
											num = 10;
											break;
										}
										goto IL_0599;
									case 16:
									{
										TSQuaternion tSQuaternion = TSQuaternion.LookRotation((((num3)) * (attackDirection)), (TSVector.up));
										((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).SetRotation((tSQuaternion), (((byte)(1))) != 0);
										goto IL_05a5;
									}
									default:
										unit = ((Entity)(skill.Parent)).GetParent<Unit>();
										if (!((Graph)(skill)).isRunning)
										{
											num = 1;
											break;
										}
										return;
									case 9:
										if (((FSM)(((FSMStateNested<UniFSM>)(nestedFSMState)).subGraph)).currentState.tag != 5)
										{
											num = 15;
											break;
										}
										goto IL_0599;
									case 14:
										if (eActionType == (cfg.action.EActionType)13)
										{
											goto IL_0524;
										}
										goto IL_05a5;
									case 8:
										if (((HurtComponent)(((Entity)(unit)).GetComponent<HurtComponent>())).AttackInfo.Attacker != null)
										{
											num = 4;
											break;
										}
										goto IL_05a5;
									case 0:
										{
											fSMComponent = fSMComponent2;
											obj = ((FSM)(uniFSM)).currentState;
											goto IL_05f5;
										}
										IL_0524:
										num = 8;
										break;
										IL_0605:
										num3 = num2;
										num = 16;
										break;
										IL_05f5:
										obj2 = obj;
										fSMComponent3 = fSMComponent;
										num = 2;
										break;
										IL_0599:
										num = 5;
										break;
										IL_05a5:
										num = 12;
										break;
									}
								}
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
					IL_009a:
					eTTask = eTTask2;
					skillGraph = skillGraph2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((327956934));
			goto IL_0022;
		}

		private static void OnSkillEnd(this SkillGraph skill, bool success)
		{
			((ETTask<bool>)(skill.tcs)).SetResult(((success ? ((byte)1) : ((byte)0))) != 0);
		}

		public static void ReloadSkillCache(this SkillComponent self)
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
			{
				List<SkillGraph>.Enumerator enumerator = ((SkillComponent)(self)).SkillList.GetEnumerator();
				try
				{
					SkillGraph skillGraph2 = default;
					CCommonSkill cCommonSkill2 = default;
					while (true)
					{
						num = 2;
						while (true)
						{
							SkillGraph skillGraph;
							CCommonSkill cCommonSkill;
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 0:
								skillGraph = skillGraph2;
								cCommonSkill = cCommonSkill2;
								TraceRt.WO((cCommonSkill), (457908218));
								break;
							default:
							{
								SkillGraph current = enumerator.Current;
								skillGraph = current;
								cCommonSkill = ((TbCommonSkill)(((Tables)(CfgManager.tables)).TbCommonSkill)).GetOrDefault((((Graph)(current)).graphId));
								if (TraceRt.On)
								{
									cCommonSkill2 = cCommonSkill;
									skillGraph2 = skillGraph;
									num = 0;
									continue;
								}
								break;
							}
							case 1:
								goto end_IL_005c;
							}
							cCommonSkill2 = cCommonSkill;
							skillGraph2 = skillGraph;
							num = 1;
							continue;
							end_IL_005c:
							break;
						}
						skillGraph2.SkillConfig = cCommonSkill2;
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
			TraceRt.E0((230146402));
			goto IL_0029;
		}

		public static void SyncLoadedSkil(this SkillComponent self, Evt_SyncLoadedSkill evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Unit unit = ((Entity)(self)).GetParent<Unit>();
					if (evt.info.confID == ((Unit)(unit)).ConfigId)
					{
						goto IL_004f;
					}
					return;
				}
				case 1:
				{
					List<int>.Enumerator enumerator = evt.info.skillIDs.GetEnumerator();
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
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							int current = enumerator.Current;
							((SkillComponent)(self)).AddSkillInfo((current));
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
				IL_004f:
				num = 1;
			}
			TraceRt.E0((400538500));
			goto IL_0076;
		}

		public static SkillGraph AddSkillInfo(this SkillComponent self, int skillId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_01fc;
			IL_01fc:
			num = 9;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			List<SkillGraph> list = default;
			SkillGraph skillGraph = default;
			SkillGraph skillGraph2 = default;
			while (true)
			{
				List<SkillGraph> list2;
				SkillGraph skillGraph3;
				switch (num)
				{
				case 7:
					if (((Graph)(((SkillComponent)(self)).SkillList[num2])).graphId == skillId)
					{
						num = 10;
						continue;
					}
					goto IL_019d;
				case 4:
					list2 = list;
					skillGraph3 = skillGraph;
					TraceRt.WS((408911359));
					goto IL_0220;
				case 3:
					list2 = ((SkillComponent)(self)).SkillList;
					skillGraph3 = skillGraph2;
					if (TraceRt.On)
					{
						skillGraph = skillGraph3;
						list = list2;
						num = 4;
						continue;
					}
					goto IL_0220;
				case 9:
					skillGraph2 = null;
					num2 = ExprUtility.Subtract((((SkillComponent)(self)).SkillList.Count), (1));
					goto IL_01f1;
				case 0:
					((Graph)(((SkillComponent)(self)).SkillList[num2])).Stop((((byte)(0))) != 0);
					goto IL_0207;
				case 1:
					skillGraph2 = SkillComponentSystem.CreateSkill((SkillComponent)(self), (skillId));
					if (skillGraph2 != null)
					{
						num = 3;
						continue;
					}
					goto IL_022e;
				case 8:
					skillGraph2 = ((SkillComponent)(self)).SkillList[num2];
					goto IL_019d;
				case 10:
					if (((Graph)(((SkillComponent)(self)).SkillList[num2])).isRunning)
					{
						num = 0;
						continue;
					}
					goto IL_0207;
				case 5:
					if (num2 < 0)
					{
						if (skillGraph2 == null)
						{
							num = 1;
							continue;
						}
						goto IL_022e;
					}
					num = 7;
					continue;
				case 2:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_01f1;
				case 11:
					{
						list.Add(skillGraph);
						goto IL_022e;
					}
					IL_019d:
					num = 2;
					continue;
					IL_0220:
					skillGraph = skillGraph3;
					list = list2;
					num = 11;
					continue;
					IL_022e:
					return skillGraph2;
					IL_0207:
					num = 8;
					continue;
					IL_01f1:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-775704773), (-558162045))), (skillId));
			goto IL_01fc;
		}

		private static SkillGraph CreateSkill(this SkillComponent self, int skillId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00c9;
			IL_00c9:
			num = 5;
			goto IL_000b;
			IL_000b:
			SkillGraph skillGraph3 = default;
			SkillComponent skillComponent = default;
			SkillGraph skillGraph2 = default;
			SkillGraph skillGraph = default;
			CCommonSkill cCommonSkill = default;
			while (true)
			{
				SkillGraph skillGraph5;
				SkillComponent skillComponent2;
				SkillGraph skillGraph4;
				CCommonSkill cCommonSkill2;
				switch (num)
				{
				case 3:
					skillGraph5 = skillGraph3;
					skillComponent2 = skillComponent;
					TraceRt.WO((skillComponent2), (454179172));
					goto IL_0139;
				case 5:
					skillGraph2 = SkillComponentSystem.LoadSkillInfo((SkillComponent)(self), (skillId));
					num = ((skillGraph2 == null) ? 7 : 0);
					continue;
				case 6:
					skillGraph4 = skillGraph;
					cCommonSkill2 = cCommonSkill;
					TraceRt.WO((cCommonSkill2), (224049180));
					goto IL_0155;
				case 0:
					skillGraph5 = skillGraph2;
					skillComponent2 = self;
					if (TraceRt.On)
					{
						skillComponent = skillComponent2;
						skillGraph3 = skillGraph5;
						num = 3;
						continue;
					}
					goto IL_0139;
				case 7:
					Log.Error((string)(ZString.Format((string)("skillId:{0}的graph找不到"), (skillId))));
					return null;
				case 4:
					skillGraph3.Parent = skillComponent;
					skillGraph4 = skillGraph2;
					cCommonSkill2 = ((TbCommonSkill)(((Tables)(CfgManager.tables)).TbCommonSkill)).GetOrDefault((skillId));
					if (TraceRt.On)
					{
						cCommonSkill = cCommonSkill2;
						skillGraph = skillGraph4;
						num = 6;
						continue;
					}
					goto IL_0155;
				case 1:
					{
						skillGraph.SkillConfig = cCommonSkill;
						((SkillComponent)(self)).BindPlayTimelineContext((SkillGraph)(skillGraph2));
						return skillGraph2;
					}
					IL_0139:
					skillComponent = skillComponent2;
					skillGraph3 = skillGraph5;
					num = 4;
					continue;
					IL_0155:
					cCommonSkill = cCommonSkill2;
					skillGraph = skillGraph4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-1567683836), (-1236410833))), (skillId));
			goto IL_00c9;
		}

		public static void BindPlayTimelineContext(this SkillComponent self, SkillGraph graph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003c;
			IL_003c:
			num = 1;
			goto IL_0008;
			IL_0008:
			Timeline mTimeline = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (graph != null)
					{
						goto IL_004d;
					}
					return;
				case 2:
				{
					Unit unit = ((Entity)(self)).GetParent<Unit>();
					using IEnumerator<GS_PlayTimeline> enumerator = ((Graph)(graph)).GetAllNodesOfType<GS_PlayTimeline>().GetEnumerator();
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
								num = 2;
								continue;
							case 1:
							{
								Timeline timeline = mTimeline;
								SerializableUnit serializableUnit = new SerializableUnit();
								((SerializableUnit)(serializableUnit)).Unit = (Unit)(unit);
								((Timeline)(timeline)).SetContextOnlyOwner((IActor)(serializableUnit));
								((Timeline)(mTimeline)).SetGraph((Graph)(graph));
								break;
							}
							default:
								mTimeline = enumerator.Current.MTimeline;
								if (mTimeline != null)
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
				}
				break;
				IL_004d:
				num = 2;
			}
			TraceRt.E0((379327849));
			goto IL_003c;
		}

		private static SkillGraph LoadSkillInfo(this SkillComponent self, int skillId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_00e0;
			IL_00e0:
			num = 0;
			goto IL_000c;
			IL_000c:
			Variable<Unit> variable3 = default;
			int num2 = default;
			Variable<Unit> variable = default;
			SkillGraph skillGraph = default;
			Stack<SkillGraph> value = default;
			Stack<SkillGraph> stack = default;
			string text = default;
			while (true)
			{
				Variable<Unit> variable2;
				int num3;
				Stack<SkillGraph> stack2;
				switch (num)
				{
				case 5:
					((Variable<Unit>)(variable3)).value = (Unit)(((Entity)(self)).GetParent<Unit>());
					variable2 = variable3;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						variable = variable2;
						num = 6;
						continue;
					}
					goto IL_027c;
				case 9:
					variable3 = ((IBlackboard)(((Graph)(skillGraph)).localBlackboard)).AddVariable<Unit>((string)("self"));
					goto IL_0193;
				case 4:
					stack2 = value;
					if (TraceRt.On)
					{
						stack = stack2;
						num = 3;
						continue;
					}
					goto IL_025e;
				case 7:
					Log.LogWarning((string)(ZString.Concat((string)("leoth LoadSkillInfo in mainthread skillid="), (skillId))));
					skillGraph = SerializeHelper.Deserialize<SkillGraph>((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (skillGraph == null)
					{
						return null;
					}
					goto IL_01c1;
				case 11:
					((Graph)(skillGraph)).engine = (EngineRuntime)(((BattleComponent)(((Entity)(((Entity)(self)).Domain)).GetComponent<BattleComponent>())).Engine);
					variable3 = ((IBlackboard)(((Graph)(skillGraph)).localBlackboard)).GetVariable<Unit>((string)("self"));
					if (variable3 == null)
					{
						num = 9;
						continue;
					}
					goto IL_0193;
				case 1:
					if (value.Count > 0)
					{
						num = 4;
						continue;
					}
					goto IL_0079;
				case 3:
					stack2 = stack;
					TraceRt.WS((257827406));
					goto IL_025e;
				case 0:
				{
					text = PathUtil.GetSkillGraphPath((skillId));
					UnitComponent unitComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<UnitComponent>();
					skillGraph = null;
					if (((UnitComponent)(unitComponent)).SkillCache.TryGetValue(text, out value))
					{
						num = 1;
						continue;
					}
					goto IL_0079;
				}
				case 10:
					skillGraph = stack.Pop();
					goto IL_0079;
				case 6:
					variable2 = variable;
					num3 = TraceRt.WI((num2), (326134844));
					goto IL_027c;
				case 8:
					{
						variable.isReadonly = (byte)num2 != 0;
						return skillGraph;
					}
					IL_027c:
					num2 = num3;
					variable = variable2;
					num = 8;
					continue;
					IL_025e:
					stack = stack2;
					num = 10;
					continue;
					IL_0079:
					if (skillGraph == null)
					{
						num = 7;
						continue;
					}
					goto IL_01c1;
					IL_0193:
					num = 5;
					continue;
					IL_01c1:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E1((357505895), (skillId));
			goto IL_00e0;
		}

		public static bool IsSkillActive(this SkillComponent self, int skillId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<SkillGraph>.Enumerator enumerator = ((SkillComponent)(self)).SkillList.GetEnumerator();
				try
				{
					SkillGraph current = default;
					while (true)
					{
						IL_0093:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								return ((Graph)(current)).isRunning;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0063;
								}
								num = 0;
								continue;
							}
							current = enumerator.Current;
							if (((Graph)(current)).graphId == skillId)
							{
								num = 2;
								continue;
							}
							goto IL_0093;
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
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
			TraceRt.E1((198603520), (skillId));
			goto IL_0021;
		}

		private static void StopSkill(this SkillComponent self, SkillGraph skillGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((Graph)(skillGraph)).Stop((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 2:
					if (((Graph)(skillGraph)).isRunning)
					{
						goto IL_004c;
					}
					return;
				}
				break;
				IL_004c:
				num = 1;
			}
			TraceRt.E0((204819405));
			goto IL_003b;
		}

		public static void GetCurrentSkills(this SkillComponent self, List<SkillGraph> skillInfos)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<SkillGraph>.Enumerator enumerator = ((SkillComponent)(self)).SkillList.GetEnumerator();
				try
				{
					SkillGraph current = default;
					SkillGraph skillGraph2 = default;
					List<SkillGraph> list2 = default;
					while (true)
					{
						num = 4;
						while (true)
						{
							List<SkillGraph> list;
							SkillGraph skillGraph;
							switch (num)
							{
							case 0:
								list = skillInfos;
								skillGraph = current;
								if (TraceRt.On)
								{
									skillGraph2 = skillGraph;
									list2 = list;
									num = 2;
									continue;
								}
								goto IL_0133;
							case 4:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 2:
								list = list2;
								skillGraph = skillGraph2;
								TraceRt.WS((ExprUtility.Xor((-1570765946), (-1478566821))));
								goto IL_0133;
							case 1:
								list2.Add(skillGraph2);
								break;
							default:
								{
									current = enumerator.Current;
									((TbCommonSkill)(((Tables)(CfgManager.tables)).TbCommonSkill)).Get((((Graph)(current)).graphId));
									if (((Graph)(current)).isRunning)
									{
										num = 0;
										continue;
									}
									break;
								}
								IL_0133:
								skillGraph2 = skillGraph;
								list2 = list;
								num = 1;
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
			TraceRt.E0((131281471));
			goto IL_0021;
		}

		public static void StopAll(this SkillComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00ca;
			IL_00ca:
			num = 1;
			goto IL_000b;
			IL_000b:
			SkillGraph skillGraph = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					skillGraph = ((SkillComponent)(self)).SkillList[num2];
					if (((Graph)(skillGraph)).isRunning)
					{
						num = 3;
						continue;
					}
					goto IL_004f;
				case 2:
					num2 -= 1;
					goto IL_00d5;
				case 1:
					num2 = ExprUtility.Subtract((((SkillComponent)(self)).SkillList.Count), (1));
					goto IL_00d5;
				case 5:
					if (num2 >= 0)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					{
						((Graph)(skillGraph)).Stop((((byte)(0))) != 0);
						goto IL_004f;
					}
					IL_004f:
					num = 2;
					continue;
					IL_00d5:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((291429139));
			goto IL_00ca;
		}

		public static void AddAbortInput(this SkillComponent self, EInputKey key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_009a;
			IL_009a:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num8 = default;
			int num7 = default;
			Dictionary<EInputKey, int> dictionary3 = default;
			HashSet<EInputKey> hashSet = default;
			int num2 = default;
			Dictionary<EInputKey, int> dictionary = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				Dictionary<EInputKey, int> dictionary4;
				int num10;
				int num11;
				HashSet<EInputKey> hashSet2;
				int num12;
				Dictionary<EInputKey, int> dictionary2;
				int num5;
				int num6;
				switch (num)
				{
				case 4:
				{
					dictionary4 = self.AbortInputCnt;
					int num9 = dictionary4[key];
					num10 = (int)key;
					num11 = num9 + (1);
					if (TraceRt.On)
					{
						num8 = num11;
						num7 = num10;
						dictionary3 = dictionary4;
						num = 7;
						continue;
					}
					goto IL_01b7;
				}
				case 9:
					dictionary3[(EInputKey)num7] = num8;
					goto IL_008f;
				case 2:
					hashSet2 = hashSet;
					num12 = num2;
					TraceRt.WS((389037388));
					goto IL_01d7;
				case 6:
					hashSet2 = ((SkillComponent)(self)).AbortInput;
					num12 = (int)key;
					if (TraceRt.On)
					{
						num2 = num12;
						hashSet = hashSet2;
						num = 2;
						continue;
					}
					goto IL_01d7;
				case 7:
					dictionary4 = dictionary3;
					num10 = num7;
					num11 = num8;
					TraceRt.WS((23912810 ^ 0x8EF334B));
					goto IL_01b7;
				case 10:
					dictionary2 = dictionary;
					num5 = num3;
					num6 = num4;
					TraceRt.WS((66646877));
					goto IL_0196;
				case 0:
					num = ((!self.AbortInputCnt.ContainsKey(key)) ? 1 : 4);
					continue;
				case 1:
					dictionary2 = self.AbortInputCnt;
					num5 = (int)key;
					num6 = 1;
					if (TraceRt.On)
					{
						num4 = num6;
						num3 = num5;
						dictionary = dictionary2;
						num = 10;
						continue;
					}
					goto IL_0196;
				case 8:
					dictionary.Add((EInputKey)num3, num4);
					goto IL_008f;
				case 5:
					{
						((HashSet<EInputKey>)(hashSet)).Add((EInputKey)(num2));
						return;
					}
					IL_008f:
					num = 6;
					continue;
					IL_0196:
					num4 = num6;
					num3 = num5;
					dictionary = dictionary2;
					num = 8;
					continue;
					IL_01b7:
					num8 = num11;
					num7 = num10;
					dictionary3 = dictionary4;
					num = 9;
					continue;
					IL_01d7:
					num2 = num12;
					hashSet = hashSet2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((438493872));
			goto IL_009a;
		}

		public static void RemoveAbortInput(this SkillComponent self, EInputKey key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_01bb;
			IL_01bb:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num7 = default;
			HashSet<EInputKey> hashSet4 = default;
			int num5 = default;
			int num4 = default;
			Dictionary<EInputKey, int> dictionary = default;
			HashSet<EInputKey> hashSet2 = default;
			int num3 = default;
			while (true)
			{
				HashSet<EInputKey> hashSet3;
				int num6;
				Dictionary<EInputKey, int> dictionary2;
				int num8;
				int num9;
				HashSet<EInputKey> hashSet;
				int num2;
				switch (num)
				{
				case 8:
					hashSet3 = ((SkillComponent)(self)).AbortInput;
					num6 = (int)key;
					if (TraceRt.On)
					{
						num7 = num6;
						hashSet4 = hashSet3;
						num = 7;
						continue;
					}
					goto IL_01f5;
				case 1:
					num = ((!self.AbortInputCnt.ContainsKey(key)) ? 2 : 4);
					continue;
				case 4:
				{
					dictionary2 = self.AbortInputCnt;
					int num10 = dictionary2[key];
					num8 = (int)key;
					num9 = num10 - ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num5 = num9;
						num4 = num8;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_01d6;
				}
				case 7:
					hashSet3 = hashSet4;
					num6 = num7;
					TraceRt.WS((32634404));
					goto IL_01f5;
				case 6:
					((HashSet<EInputKey>)(hashSet2)).Remove((EInputKey)(num3));
					return;
				case 3:
					dictionary2 = dictionary;
					num8 = num4;
					num9 = num5;
					TraceRt.WS((320264657));
					goto IL_01d6;
				case 10:
					((HashSet<EInputKey>)(hashSet4)).Remove((EInputKey)(num7));
					return;
				case 2:
					hashSet = ((SkillComponent)(self)).AbortInput;
					num2 = (int)key;
					if (TraceRt.On)
					{
						num3 = num2;
						hashSet2 = hashSet;
						num = 9;
						continue;
					}
					goto IL_0213;
				case 0:
					dictionary[(EInputKey)num4] = num5;
					if (self.AbortInputCnt[key] <= 0)
					{
						num = 8;
						continue;
					}
					return;
				case 9:
					{
						hashSet = hashSet2;
						num2 = num3;
						TraceRt.WS((ExprUtility.Multiply((463317143), (412365420))));
						goto IL_0213;
					}
					IL_0213:
					num3 = num2;
					hashSet2 = hashSet;
					num = 6;
					continue;
					IL_01f5:
					num7 = num6;
					hashSet4 = hashSet3;
					num = 10;
					continue;
					IL_01d6:
					num5 = num9;
					num4 = num8;
					dictionary = dictionary2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((160957115));
			goto IL_01bb;
		}

		public static void ClearAbortInput(this SkillComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00a6;
			IL_00a6:
			num = 2;
			goto IL_000b;
			IL_000b:
			HashSet<EInputKey> hashSet = default;
			Dictionary<EInputKey, int> dictionary = default;
			while (true)
			{
				HashSet<EInputKey> hashSet2;
				Dictionary<EInputKey, int> dictionary2;
				switch (num)
				{
				case 1:
					hashSet2 = hashSet;
					TraceRt.WS((13056845));
					goto IL_0148;
				case 4:
					dictionary2 = dictionary;
					TraceRt.WS((ExprUtility.Xor((-2097127560), (-1711652825))));
					goto IL_0130;
				case 3:
					dictionary.Clear();
					hashSet2 = ((SkillComponent)(self)).AbortInput;
					if (TraceRt.On)
					{
						hashSet = hashSet2;
						num = 1;
						continue;
					}
					goto IL_0148;
				case 0:
					Log.Error((string)("self.AbortInput.Count != 0"));
					goto IL_00b1;
				case 5:
					dictionary2 = self.AbortInputCnt;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 4;
						continue;
					}
					goto IL_0130;
				case 2:
					if (((HashSet<EInputKey>)(((SkillComponent)(self)).AbortInput)).Count != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b1;
				case 6:
					{
						((HashSet<EInputKey>)(hashSet)).Clear();
						return;
					}
					IL_0130:
					dictionary = dictionary2;
					num = 3;
					continue;
					IL_00b1:
					num = 5;
					continue;
					IL_0148:
					hashSet = hashSet2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((83223377), (918175815))));
			goto IL_00a6;
		}

		public static void SetInPreCast(this SkillComponent self, bool bIn)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			SkillComponent skillComponent = default;
			int num2 = default;
			while (true)
			{
				SkillComponent skillComponent2;
				int num3;
				switch (num)
				{
				case 1:
					skillComponent2 = skillComponent;
					num3 = TraceRt.WI((num2), (377592853));
					goto IL_008c;
				case 3:
					skillComponent2 = self;
					num3 = (bIn ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						skillComponent = skillComponent2;
						num = 1;
						continue;
					}
					goto IL_008c;
				case 2:
					{
						skillComponent.bInPreCast = (byte)num2 != 0;
						return;
					}
					IL_008c:
					num2 = num3;
					skillComponent = skillComponent2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((1331356877), (-1111791027))), (bIn ? 1 : 0));
			goto IL_0020;
		}

		public static void SetPerCastRestTime(this SkillComponent self, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			SkillComponent skillComponent = default;
			FP fP = default;
			while (true)
			{
				SkillComponent skillComponent2;
				FP fP2;
				switch (num)
				{
				case 0:
					skillComponent2 = skillComponent;
					fP2 = __TraceHelpers.W_FP((fP), (356716103));
					goto IL_0097;
				case 1:
					skillComponent2 = self;
					fP2 = time;
					if (TraceRt.On)
					{
						fP = fP2;
						skillComponent = skillComponent2;
						num = 0;
						continue;
					}
					goto IL_0097;
				case 3:
					{
						skillComponent.RestPreCastDelay = fP;
						return;
					}
					IL_0097:
					fP = fP2;
					skillComponent = skillComponent2;
					num = 3;
					continue;
				}
				break;
			}
			int num2 = 471163288;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0029;
		}

		public static bool IsInPreCast(this SkillComponent self)
		{
			return self.bInPreCast;
		}

		public static FP GetPerCastRestTime(this SkillComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (0);
				case 0:
					return self.RestPreCastDelay;
				}
				num = ((!self.bInPreCast) ? 1 : 0);
			}
		}

		public static void TryBreakDefense(this SkillComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_003a;
			IL_003a:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			SkillComponent skillComponent2 = default;
			Unit unit = default;
			HurtComponent hurtComponent = default;
			while (true)
			{
				SkillComponent skillComponent;
				int num2;
				switch (num)
				{
				case 8:
					skillComponent = self;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						skillComponent2 = skillComponent;
						num = 2;
						continue;
					}
					goto IL_027b;
				case 3:
					unit = ((Entity)(self)).GetParent<Unit>();
					if (!(((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(21))) > ((0)))
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					if (!((FSMComponent)(((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<FSMComponent>())).DoBreakDefense)
					{
						num = 7;
						continue;
					}
					return;
				case 1:
					num = ((((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(self)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).bHoldBreakDefense <= 0) ? 4 : 8);
					continue;
				case 0:
					skillComponent2.bDelayBreakDefense = (byte)num3 != 0;
					return;
				case 7:
					((FSMComponent)(((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<FSMComponent>())).DoBreakDefense = (((byte)(1))) != 0;
					hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
					if (((HurtComponent)(hurtComponent)).AttackInfo.Attacker != null)
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					skillComponent = skillComponent2;
					num2 = TraceRt.WI((num3), (ExprUtility.Multiply((299239749), (1291156207))));
					goto IL_027b;
				case 6:
					{
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_BreakDefense
						{
							atker = ((HurtComponent)(hurtComponent)).AttackInfo.Attacker,
							target = unit,
							AtkerId = ((Unit)(((HurtComponent)(hurtComponent)).AttackInfo.Attacker)).LogicId,
							TargetId = ((Unit)(unit)).LogicId
						}));
						return;
					}
					IL_027b:
					num3 = num2;
					skillComponent2 = skillComponent;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((274222318));
			goto IL_003a;
		}

		public static bool HasDelayBreakDefense(this SkillComponent self)
		{
			return self.bDelayBreakDefense;
		}
	}
}
