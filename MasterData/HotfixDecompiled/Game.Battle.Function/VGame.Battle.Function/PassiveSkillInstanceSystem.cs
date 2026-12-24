namespace VGame.Battle.Function
{
	[FriendOf(typeof(PassiveSkillInstance))]
	public static class PassiveSkillInstanceSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_PassiveSkillInstance_VGame_Battle_Model_PassiveSkillInfo_Game_Base_UniScript_CanvasCore_NodeCanvas_Framework_Internal_BlackboardSource_AwakeSystem : AwakeSystem<PassiveSkillInstance, PassiveSkillInfo, BlackboardSource>
		{
			protected override void Awake(PassiveSkillInstance self, PassiveSkillInfo data, BlackboardSource _args)
			{
				PassiveSkillInstanceSystem.Awake((PassiveSkillInstance)(self), (data), (BlackboardSource)(_args));
			}
		}

		private const int AttrSourceCount = 4;

		[EntitySystem]
		private static void Awake(this PassiveSkillInstance self, PassiveSkillInfo data, BlackboardSource _args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_014a;
			IL_014a:
			num = 0;
			goto IL_000b;
			IL_000b:
			PassiveSkillInstance passiveSkillInstance3 = default;
			PassiveSkill passiveSkill = default;
			PassiveSkillInstance passiveSkillInstance = default;
			FP fP = default;
			PassiveSkillInstance passiveSkillInstance5 = default;
			BlackboardSource blackboardSource2 = default;
			FP fP4 = default;
			PassiveSkillInstance passiveSkillInstance7 = default;
			PassiveSkillInstance passiveSkillInstance9 = default;
			FP fP6 = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance2;
				FP fP2;
				PassiveSkillInstance passiveSkillInstance8;
				FP fP5;
				PassiveSkillInstance passiveSkillInstance6;
				FP fP3;
				PassiveSkillInstance passiveSkillInstance4;
				BlackboardSource blackboardSource;
				switch (num)
				{
				case 4:
					passiveSkillInstance2 = passiveSkillInstance3;
					fP2 = (((PassiveSkill)(passiveSkill)).CostCharge);
					goto IL_01f8;
				case 2:
					passiveSkillInstance8 = passiveSkillInstance;
					fP5 = __TraceHelpers.W_FP((fP), (357316327));
					goto IL_0216;
				case 5:
					passiveSkillInstance5.extraArgs = blackboardSource2;
					passiveSkillInstance6 = self;
					fP3 = (0);
					if (TraceRt.On)
					{
						fP4 = fP3;
						passiveSkillInstance7 = passiveSkillInstance6;
						num = 10;
						continue;
					}
					goto IL_01cf;
				case 0:
					((PassiveSkillInstance)(self)).skill = (data);
					passiveSkillInstance4 = self;
					blackboardSource = _args;
					if (TraceRt.On)
					{
						blackboardSource2 = blackboardSource;
						passiveSkillInstance5 = passiveSkillInstance4;
						num = 8;
						continue;
					}
					goto IL_01b3;
				case 7:
					passiveSkillInstance8 = passiveSkillInstance9;
					fP5 = fP6;
					if (TraceRt.On)
					{
						fP = fP5;
						passiveSkillInstance = passiveSkillInstance8;
						num = 2;
						continue;
					}
					goto IL_0216;
				case 6:
					passiveSkillInstance7.curCharge = fP4;
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((data.skillID), (data.level));
					if (passiveSkill == null)
					{
						passiveSkillInstance3 = self;
						num = 9;
					}
					else
					{
						passiveSkillInstance3 = self;
						num = 4;
					}
					continue;
				case 10:
					passiveSkillInstance6 = passiveSkillInstance7;
					fP3 = __TraceHelpers.W_FP((fP4), (ExprUtility.Multiply((-181436117), (-2093016872))));
					goto IL_01cf;
				case 8:
					passiveSkillInstance4 = passiveSkillInstance5;
					blackboardSource = blackboardSource2;
					TraceRt.WO((blackboardSource), (0x32955EEB ^ 745288675));
					goto IL_01b3;
				case 9:
					passiveSkillInstance2 = passiveSkillInstance3;
					fP2 = (-1);
					goto IL_01f8;
				case 3:
					{
						passiveSkillInstance.costCharge = fP;
						((PassiveSkillInstance)(self)).useTime = (0);
						((PassiveSkillInstance)(self)).showState = (0);
						((Entity)(self)).AddComponent<EventDispatcherComponent>((((byte)(0))) != 0);
						return;
					}
					IL_01cf:
					fP4 = fP3;
					passiveSkillInstance7 = passiveSkillInstance6;
					num = 6;
					continue;
					IL_0216:
					fP = fP5;
					passiveSkillInstance = passiveSkillInstance8;
					num = 3;
					continue;
					IL_01b3:
					blackboardSource2 = blackboardSource;
					passiveSkillInstance5 = passiveSkillInstance4;
					num = 5;
					continue;
					IL_01f8:
					fP6 = fP2;
					passiveSkillInstance9 = passiveSkillInstance2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1284857674), (-756591177))));
			goto IL_014a;
		}

		public static Entity GetOwner(this PassiveSkillInstance self)
		{
			return ((PassiveSlot)(((Entity)(self)).GetParent<PassiveSlot>())).GetOwner();
		}

		public static void AdvanceShowState(this PassiveSkillInstance self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0042;
			IL_0042:
			num = 2;
			goto IL_0008;
			IL_0008:
			CPSkillShowTips cPSkillShowTips = default;
			PassiveSkillInstance passiveSkillInstance3 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			int num2 = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance2;
				int num3;
				switch (num)
				{
				case 1:
					if (((CPSkillShowTips)(cPSkillShowTips)).NextShowState >= 0)
					{
						passiveSkillInstance3 = self;
						num = 0;
					}
					else
					{
						passiveSkillInstance3 = self;
						num = 7;
					}
					continue;
				case 7:
					passiveSkillInstance2 = passiveSkillInstance3;
					num3 = 0;
					goto IL_0148;
				case 6:
					if (((PassiveSkillInstance)(self)).skill.SourceID == 0)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					cPSkillShowTips = ((TBPSkillShowTips)(((Tables)(CfgManager.tables)).TBPSkillShowTips)).Get((((PassiveSkillInstance)(self)).skill.SourceID), (((PassiveSkillInstance)(self)).showState));
					if (cPSkillShowTips == null)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					if (((PassiveSkillInstance)(self)).skill.sourceType != (EPSkillSourceType)3)
					{
						return;
					}
					num = 6;
					continue;
				case 0:
					passiveSkillInstance2 = passiveSkillInstance3;
					num3 = ((CPSkillShowTips)(cPSkillShowTips)).NextShowState;
					goto IL_0148;
				case 5:
					{
						((PassiveSkillInstance)(passiveSkillInstance)).showState = (num2);
						return;
					}
					IL_0148:
					num2 = num3;
					passiveSkillInstance = passiveSkillInstance2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((206612177));
			goto IL_0042;
		}

		public static void RemoveLogic(this PassiveSkillInstance self)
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
				Dictionary<string, long>.ValueCollection.Enumerator enumerator = self.buffViewHandlers.Values.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00ad:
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
								goto end_IL_006b;
							}
							long current = enumerator.Current;
							((BuffViewComponent)(((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffViewComponent>())).RemoveBuff((current));
							goto IL_00ad;
							continue;
							end_IL_006b:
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
				Dictionary<string, long> dictionary2 = default;
				FP fP = default;
				PassiveSkillInstance passiveSkillInstance = default;
				while (true)
				{
					PassiveSkillInstance passiveSkillInstance2;
					FP fP2;
					Dictionary<string, long> dictionary;
					switch (num)
					{
					case 0:
						((BuffComponent)(((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffComponent>())).RemoveAllBuffByAttachmentImmediately((PassiveSkillInstance)(self));
						((PassiveSkillInstance)(self)).buff = (SimpleBuff)(null);
						goto IL_01e7;
					case 6:
						dictionary2.Clear();
						((PassiveSkillMgrComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).RemoveWaitPSkill((PassiveSkillInstance)(self));
						if (((PassiveSkillInstance)(self)).buff != null)
						{
							num = 0;
							break;
						}
						goto IL_01e7;
					case 3:
						passiveSkillInstance2 = self;
						fP2 = (ExprUtility.Multiply((-1691519837), (0)));
						if (TraceRt.On)
						{
							fP = fP2;
							passiveSkillInstance = passiveSkillInstance2;
							num = 5;
							break;
						}
						goto IL_022e;
					default:
						dictionary = self.buffViewHandlers;
						if (TraceRt.On)
						{
							dictionary2 = dictionary;
							num = 1;
							break;
						}
						goto IL_0213;
					case 1:
						dictionary = dictionary2;
						TraceRt.WS((35116009));
						goto IL_0213;
					case 5:
						passiveSkillInstance2 = passiveSkillInstance;
						fP2 = __TraceHelpers.W_FP((fP), (25067255));
						goto IL_022e;
					case 4:
						{
							passiveSkillInstance.curCharge = fP;
							return;
						}
						IL_01e7:
						num = 3;
						break;
						IL_0213:
						dictionary2 = dictionary;
						num = 6;
						break;
						IL_022e:
						fP = fP2;
						passiveSkillInstance = passiveSkillInstance2;
						num = 4;
						break;
					}
				}
			}
			}
			TraceRt.E0((ExprUtility.Xor((-1137138996), (-1214738817))));
			goto IL_0049;
		}

		public static void OnRemove(this PassiveSkillInstance self, bool bFromGS = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((PassiveSkillMgrComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).SetPSkillCacheDirty();
				((PassiveSkillInstance)(self)).RemoveLogic();
				((PassiveSlot)(((Entity)(self)).GetParent<PassiveSlot>())).OnReomvePSkillGroup((PassiveSkillInstance)(self), ((bFromGS ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			TraceRt.E1((161653033), (bFromGS ? 1 : 0));
			goto IL_003b;
		}

		public static bool CanTriggerEvent(this PassiveSkillInstance self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00b9;
			IL_00b9:
			num = 4;
			goto IL_000b;
			IL_000b:
			PassiveSkill passiveSkill = default;
			BuffComponent buffComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((uint)((PassiveSkill)(passiveSkill)).EffectType & (uint)16) == 0)
					{
						num = 8;
						continue;
					}
					goto IL_00db;
				case 7:
					num = ((!((BuffComponent)(buffComponent)).bSilenced) ? 6 : 3);
					continue;
				case 3:
					return ((uint)((PassiveSkill)(passiveSkill)).EffectType & (uint)32) > (uint)(0);
				case 8:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 4:
					buffComponent = ((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffComponent>();
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((PassiveSkillInstance)(self)).skill.skillID), (((PassiveSkillInstance)(self)).skill.level));
					num = ((buffComponent != null && passiveSkill != null) ? 2 : 5);
					continue;
				case 2:
					if (((BuffComponent)(buffComponent)).bDead)
					{
						num = 1;
						continue;
					}
					goto IL_00db;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_00db:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((285586101));
			goto IL_00b9;
		}

		public static void Invoke(this PassiveSkillInstance self, bool bDelay)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!bDelay) ? 3 : 0);
					continue;
				case 0:
					((PassiveSkillMgrComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).AddWaitInvokePSkill((PassiveSkillInstance)(self));
					return;
				case 3:
					((PassiveSkillInstance)(self)).RealInvoke();
					((PassiveSkillInstance)(self)).RealInit();
					return;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((76276151), (61251101))), (bDelay ? 1 : 0));
			goto IL_0039;
		}

		public static void RealInvoke(this PassiveSkillInstance self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0053;
			IL_0053:
			num = 0;
			goto IL_000b;
			IL_000b:
			Dictionary<string, long> dictionary = default;
			PassiveSkillInstance passiveSkillInstance3 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent3 = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			int num3 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent2 = default;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance4;
				Dictionary<string, long> dictionary2;
				PassiveSkillMgrComponent passiveSkillMgrComponent;
				PassiveSkillInstance passiveSkillInstance;
				int num2;
				PassiveSkillMgrComponent passiveSkillMgrComponent4;
				switch (num)
				{
				case 2:
					passiveSkillInstance4 = self;
					dictionary2 = new Dictionary<string, long>();
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						passiveSkillInstance3 = passiveSkillInstance4;
						num = 6;
						continue;
					}
					goto IL_0258;
				case 8:
					passiveSkillMgrComponent = passiveSkillMgrComponent3;
					passiveSkillInstance = passiveSkillInstance2;
					num2 = TraceRt.WI((num3), (346814859));
					goto IL_029e;
				case 6:
					passiveSkillInstance4 = passiveSkillInstance3;
					dictionary2 = dictionary;
					TraceRt.WO((dictionary2), (27285537));
					goto IL_0258;
				case 5:
					passiveSkillMgrComponent4 = passiveSkillMgrComponent2;
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((PassiveSkillInstance)(self)).skill.skillID), (((PassiveSkillInstance)(self)).skill.level));
					if (passiveSkill != null)
					{
						passiveSkillMgrComponent2 = passiveSkillMgrComponent4;
						num = 9;
						continue;
					}
					goto IL_0280;
				case 9:
				{
					passiveSkillMgrComponent4 = passiveSkillMgrComponent2;
					((PassiveSkillInstance)(self)).priority = (((PassiveSkill)(passiveSkill)).Priority);
					((PassiveSkillInstance)(self)).skillID = (((PassiveSkillInstance)(self)).skill.skillID);
					((PassiveSkillInstance)(self)).level = (((PassiveSkillInstance)(self)).skill.level);
					BuffComponent buffComponent = ((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffComponent>();
					((PassiveSkillInstance)(self)).buff = (SimpleBuff)(((BuffComponent)(buffComponent)).AddBuff((((PassiveSkillInstance)(self)).skill.skillID), (((PassiveSkillInstance)(self)).skill.level), (IBlackboard)(((PassiveSkillInstance)(self)).GetExtraData()), (PassiveSkillInstance)(self), (((byte)(0))) != 0));
					goto IL_0280;
				}
				case 4:
				{
					PassiveSkillMgrComponent passiveSkillMgrComponent5 = passiveSkillMgrComponent3;
					passiveSkillInstance2.bIvoked = (byte)num3 != 0;
					((PassiveSkillMgrComponent)(passiveSkillMgrComponent5)).SetPSkillCacheDirty();
					return;
				}
				case 1:
					passiveSkillInstance3.buffViewHandlers = dictionary;
					passiveSkillMgrComponent4 = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<PassiveSkillMgrComponent>();
					if (((PassiveSkillInstance)(self)).skill.skillID != 0)
					{
						passiveSkillMgrComponent2 = passiveSkillMgrComponent4;
						num = 5;
						continue;
					}
					goto IL_0280;
				case 0:
					if (!self.bIvoked)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					{
						passiveSkillMgrComponent = passiveSkillMgrComponent2;
						passiveSkillInstance = self;
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num3 = num2;
							passiveSkillInstance2 = passiveSkillInstance;
							passiveSkillMgrComponent3 = passiveSkillMgrComponent;
							num = 8;
							continue;
						}
						goto IL_029e;
					}
					IL_029e:
					num3 = num2;
					passiveSkillInstance2 = passiveSkillInstance;
					passiveSkillMgrComponent3 = passiveSkillMgrComponent;
					num = 4;
					continue;
					IL_0258:
					dictionary = dictionary2;
					passiveSkillInstance3 = passiveSkillInstance4;
					num = 1;
					continue;
					IL_0280:
					passiveSkillMgrComponent2 = passiveSkillMgrComponent4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((19225573));
			goto IL_0053;
		}

		public static void RealInit(this PassiveSkillInstance self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_012d;
			IL_012d:
			num = 6;
			goto IL_000c;
			IL_000c:
			EventDispatcherComponent eventDispatcherComponent = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			int num3 = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance;
				int num2;
				switch (num)
				{
				case 3:
				{
					Entity entity2 = ((PassiveSkillInstance)(self)).GetOwner();
					int num6 = ((PassiveSkillInstance)(self)).skillID;
					int num5 = ((PassiveSkillInstance)(self)).skillID;
					BattleTestSession.Emit((Entity)(entity2), (string)("skill.initializing"), (num6), (default), (Entity)(null), (num5), (ExprUtility.Multiply((-1691519837), (0))), (default), (default), (string)(null));
					((Graph)(((PassiveSkillInstance)(self)).buff.graph)).StartGraph((IUniAgent)(((PassiveSkillInstance)(self)).buff.graph.buff.owner as IUniAgent), (IBlackboard)(((Graph)(((PassiveSkillInstance)(self)).buff.graph)).localBlackboard), (Graph.UpdateMode)(3), (Action<bool>)(null), (ETCancellationToken)(null), (((byte)(0))) != 0);
					eventDispatcherComponent = ((Entity)(self)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_027d;
				}
				case 6:
					if (!self.bInit)
					{
						num = 5;
						continue;
					}
					return;
				case 8:
					if (((PassiveSkillInstance)(self)).buff.graph != null)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_PSkillInitEvent
					{
						buff = ((PassiveSkillInstance)(self)).buff
					}));
					goto IL_027d;
				case 0:
					passiveSkillInstance = passiveSkillInstance2;
					num2 = TraceRt.WI((num3), (330425096));
					goto IL_02db;
				case 5:
					if (((PassiveSkillInstance)(self)).buff != null)
					{
						num = 8;
						continue;
					}
					return;
				case 7:
				{
					passiveSkillInstance2.bInit = (byte)num3 != 0;
					Entity entity = ((PassiveSkillInstance)(self)).GetOwner();
					int num4 = ((PassiveSkillInstance)(self)).skillID;
					int num5 = ((PassiveSkillInstance)(self)).skillID;
					BattleTestSession.Emit((Entity)(entity), (string)("skill.initialized"), (num4), (default), (Entity)(null), (num5), (0), (default), (default), (string)(null));
					((PassiveSkillMgrComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).SetPSkillCacheDirty();
					return;
				}
				case 2:
					{
						passiveSkillInstance = self;
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num3 = num2;
							passiveSkillInstance2 = passiveSkillInstance;
							num = 0;
							continue;
						}
						goto IL_02db;
					}
					IL_027d:
					num = 2;
					continue;
					IL_02db:
					num3 = num2;
					passiveSkillInstance2 = passiveSkillInstance;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1079707580), (1351023143))));
			goto IL_012d;
		}

		public static void AddCharge(this PassiveSkillInstance self, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 4;
			goto IL_0008;
			IL_0008:
			PassiveSkillInstance passiveSkillInstance2 = default;
			FP fP2 = default;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance;
				FP fP;
				switch (num)
				{
				case 2:
					passiveSkillInstance2.curCharge = fP2;
					return;
				case 1:
					passiveSkillInstance = passiveSkillInstance2;
					fP = __TraceHelpers.W_FP((fP2), (511708820));
					goto IL_00e6;
				case 4:
					passiveSkill = ((PassiveSkillInstance)(self)).GetConf();
					if (passiveSkill != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					{
						passiveSkillInstance = self;
						fP = TSMath.Min(((value) + (self.curCharge)), ((((PassiveSkill)(passiveSkill)).MaxCharge)));
						if (TraceRt.On)
						{
							fP2 = fP;
							passiveSkillInstance2 = passiveSkillInstance;
							num = 1;
							continue;
						}
						goto IL_00e6;
					}
					IL_00e6:
					fP2 = fP;
					passiveSkillInstance2 = passiveSkillInstance;
					num = 2;
					continue;
				}
				break;
			}
			int num2 = 18122467;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0038;
		}

		public static void SetCharge(this PassiveSkillInstance self, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00c0;
			IL_00c0:
			num = 3;
			goto IL_0008;
			IL_0008:
			PassiveSkillInstance passiveSkillInstance = default;
			FP fP = default;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance2;
				FP fP2;
				switch (num)
				{
				case 0:
					value = (0);
					goto IL_00e1;
				case 5:
					passiveSkillInstance2 = passiveSkillInstance;
					fP2 = __TraceHelpers.W_FP((fP), (132789210));
					goto IL_0143;
				case 2:
					passiveSkillInstance2 = self;
					fP2 = TSMath.Min((value), ((((PassiveSkill)(passiveSkill)).MaxCharge)));
					if (TraceRt.On)
					{
						fP = fP2;
						passiveSkillInstance = passiveSkillInstance2;
						num = 5;
						continue;
					}
					goto IL_0143;
				case 3:
					passiveSkill = ((PassiveSkillInstance)(self)).GetConf();
					if (passiveSkill != null)
					{
						num = 6;
						continue;
					}
					return;
				case 1:
					passiveSkillInstance.curCharge = fP;
					return;
				case 6:
					{
						if ((value) < ((0)))
						{
							num = 0;
							continue;
						}
						goto IL_00e1;
					}
					IL_0143:
					fP = fP2;
					passiveSkillInstance = passiveSkillInstance2;
					num = 1;
					continue;
					IL_00e1:
					num = 2;
					continue;
				}
				break;
			}
			int num2 = 260352486;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00c0;
		}

		public static bool CanUseCharge(this PassiveSkillInstance self, int use = -1)
		{
			int num = 1;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((self.curCharge) >= (fP) ? 4 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
				case 3:
					fP = self.costCharge;
					goto IL_005b;
				default:
					fP = (use);
					if (use == -1)
					{
						num = 3;
						break;
					}
					goto IL_005b;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_005b:
					num = 0;
					break;
				}
			}
		}

		public static bool TryUseCharge(this PassiveSkillInstance self, int use = -1)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_01c2;
			IL_01c2:
			num = 4;
			goto IL_0008;
			IL_0008:
			FP fP2 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			FP fP = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance2;
				FP fP3;
				switch (num)
				{
				case 4:
					fP2 = (use);
					if (use == -1)
					{
						num = 7;
						continue;
					}
					goto IL_009f;
				case 3:
					num = ((self.curCharge) >= (fP2) ? 0 : 2);
					continue;
				case 6:
					passiveSkillInstance2 = passiveSkillInstance;
					fP3 = __TraceHelpers.W_FP((fP), (425982509));
					goto IL_01f2;
				case 0:
					passiveSkillInstance2 = self;
					fP3 = (passiveSkillInstance2.curCharge) - (fP2);
					if (TraceRt.On)
					{
						fP = fP3;
						passiveSkillInstance = passiveSkillInstance2;
						num = 6;
						continue;
					}
					goto IL_01f2;
				case 7:
					fP2 = self.costCharge;
					goto IL_009f;
				case 1:
				{
					passiveSkillInstance.curCharge = fP;
					int num2 = ((PassiveSkillInstance)(self)).useTime;
					((PassiveSkillInstance)(self)).useTime = (ExprUtility.Add((num2), (1)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnUsePSkill
					{
						owner = ((PassiveSkillInstance)(self)).GetOwner(),
						pskill = self,
						OwnerId = ((Entity)(((PassiveSkillInstance)(self)).GetOwner())).LogicIdOrZero(),
						OwnerTeamId = ((Entity)(((PassiveSkillInstance)(self)).GetOwner())).BelongTeamId(),
						PskillId = ((PassiveSkillInstance)(self)).skill.skillID
					}));
					return (byte)(1) != 0;
				}
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_009f:
					num = 3;
					continue;
					IL_01f2:
					fP = fP3;
					passiveSkillInstance = passiveSkillInstance2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((8811882), (use));
			goto IL_01c2;
		}

		public static void ForceUseCharge(this PassiveSkillInstance self, int use = -1)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0181;
			IL_0181:
			num = 1;
			goto IL_0008;
			IL_0008:
			PassiveSkillInstance passiveSkillInstance4 = default;
			FP fP5 = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			FP fP2 = default;
			FP fP3 = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance3;
				FP fP4;
				PassiveSkillInstance passiveSkillInstance;
				FP fP;
				switch (num)
				{
				case 8:
					passiveSkillInstance3 = passiveSkillInstance4;
					fP4 = __TraceHelpers.W_FP((fP5), (234792473));
					goto IL_019b;
				case 5:
					passiveSkillInstance2.curCharge = fP2;
					goto IL_015b;
				case 4:
					passiveSkillInstance4.curCharge = fP5;
					if ((self.curCharge) < ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 3;
						continue;
					}
					goto IL_015b;
				case 1:
					fP3 = (use);
					if (use == -1)
					{
						num = 9;
						continue;
					}
					goto IL_0150;
				case 2:
					passiveSkillInstance3 = self;
					fP4 = (passiveSkillInstance3.curCharge) - (fP3);
					if (TraceRt.On)
					{
						fP5 = fP4;
						passiveSkillInstance4 = passiveSkillInstance3;
						num = 8;
						continue;
					}
					goto IL_019b;
				case 3:
					passiveSkillInstance = self;
					fP = (0);
					if (TraceRt.On)
					{
						fP2 = fP;
						passiveSkillInstance2 = passiveSkillInstance;
						num = 7;
						continue;
					}
					goto IL_01b9;
				case 9:
					fP3 = self.costCharge;
					goto IL_0150;
				case 7:
					passiveSkillInstance = passiveSkillInstance2;
					fP = __TraceHelpers.W_FP((fP2), (332198293));
					goto IL_01b9;
				case 0:
					{
						int num2 = ((PassiveSkillInstance)(self)).useTime;
						((PassiveSkillInstance)(self)).useTime = (num2 + (1));
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnUsePSkill
						{
							owner = ((PassiveSkillInstance)(self)).GetOwner(),
							pskill = self,
							OwnerId = ((Entity)(((PassiveSkillInstance)(self)).GetOwner())).LogicIdOrZero(),
							OwnerTeamId = ((Entity)(((PassiveSkillInstance)(self)).GetOwner())).BelongTeamId(),
							PskillId = ((PassiveSkillInstance)(self)).skill.skillID
						}));
						return;
					}
					IL_01b9:
					fP2 = fP;
					passiveSkillInstance2 = passiveSkillInstance;
					num = 5;
					continue;
					IL_015b:
					num = 0;
					continue;
					IL_0150:
					num = 2;
					continue;
					IL_019b:
					fP5 = fP4;
					passiveSkillInstance4 = passiveSkillInstance3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-1644865091), (-1998852905))), (use));
			goto IL_0181;
		}

		public static void SetCostCharge(this PassiveSkillInstance self, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0073;
			IL_0073:
			num = 6;
			goto IL_0008;
			IL_0008:
			PassiveSkillInstance passiveSkillInstance2 = default;
			PassiveSkillInstance passiveSkillInstance5 = default;
			FP fP4 = default;
			FP fP = default;
			PassiveSkillInstance passiveSkillInstance = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance3;
				FP fP2;
				PassiveSkillInstance passiveSkillInstance4;
				FP fP3;
				switch (num)
				{
				case 2:
					passiveSkillInstance3 = passiveSkillInstance2;
					fP2 = FP.Zero;
					goto IL_00f3;
				case 5:
					passiveSkillInstance3 = passiveSkillInstance2;
					fP2 = value;
					goto IL_00f3;
				case 1:
					passiveSkillInstance4 = passiveSkillInstance5;
					fP3 = fP4;
					if (TraceRt.On)
					{
						fP = fP3;
						passiveSkillInstance = passiveSkillInstance4;
						num = 0;
						continue;
					}
					goto IL_010f;
				case 0:
					passiveSkillInstance4 = passiveSkillInstance;
					fP3 = __TraceHelpers.W_FP((fP), (22857465));
					goto IL_010f;
				case 6:
					if (!(value) < ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						passiveSkillInstance2 = self;
						num = 5;
					}
					else
					{
						passiveSkillInstance2 = self;
						num = 2;
					}
					continue;
				case 3:
					{
						passiveSkillInstance.costCharge = fP;
						return;
					}
					IL_00f3:
					fP4 = fP2;
					passiveSkillInstance5 = passiveSkillInstance3;
					num = 1;
					continue;
					IL_010f:
					fP = fP3;
					passiveSkillInstance = passiveSkillInstance4;
					num = 3;
					continue;
				}
				break;
			}
			int num2 = 648753118 ^ 0x2302528B;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0073;
		}

		public static void AddCostCharge(this PassiveSkillInstance self, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0076;
			IL_0076:
			num = 1;
			goto IL_000b;
			IL_000b:
			FP fP3 = default;
			PassiveSkillInstance passiveSkillInstance3 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			FP fP = default;
			PassiveSkillInstance passiveSkillInstance5 = default;
			FP fP5 = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance2;
				FP fP2;
				PassiveSkillInstance passiveSkillInstance4;
				FP fP4;
				switch (num)
				{
				case 1:
					fP3 = (self.costCharge) + (value);
					if (!(fP3) < ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						passiveSkillInstance3 = self;
						num = 2;
					}
					else
					{
						passiveSkillInstance3 = self;
						num = 4;
					}
					continue;
				case 4:
					passiveSkillInstance2 = passiveSkillInstance3;
					fP2 = FP.Zero;
					goto IL_0109;
				case 5:
					passiveSkillInstance4 = passiveSkillInstance;
					fP4 = __TraceHelpers.W_FP((fP), (ExprUtility.Xor((2144831745), (1863873583))));
					goto IL_0126;
				case 6:
					passiveSkillInstance4 = passiveSkillInstance5;
					fP4 = fP5;
					if (TraceRt.On)
					{
						fP = fP4;
						passiveSkillInstance = passiveSkillInstance4;
						num = 5;
						continue;
					}
					goto IL_0126;
				case 2:
					passiveSkillInstance2 = passiveSkillInstance3;
					fP2 = fP3;
					goto IL_0109;
				case 0:
					{
						passiveSkillInstance.costCharge = fP;
						return;
					}
					IL_0126:
					fP = fP4;
					passiveSkillInstance = passiveSkillInstance4;
					num = 0;
					continue;
					IL_0109:
					fP5 = fP2;
					passiveSkillInstance5 = passiveSkillInstance2;
					num = 6;
					continue;
				}
				break;
			}
			int num2 = 513587224;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0076;
		}

		public static FP GetCostCharge(this PassiveSkillInstance self)
		{
			return self.costCharge;
		}

		public static void TryUnInvoke(this PassiveSkillInstance self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_014d;
			IL_014d:
			num = 8;
			goto IL_000b;
			IL_000b:
			EventDispatcherComponent eventDispatcherComponent = default;
			int num3 = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance;
				int num2;
				switch (num)
				{
				case 8:
					if (self.bIvoked)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_PSkillUnInitEvent
					{
						buff = ((PassiveSkillInstance)(self)).buff
					}));
					goto IL_003a;
				case 0:
					if (!self.bUnIvoked)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					passiveSkillInstance = self;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						passiveSkillInstance2 = passiveSkillInstance;
						num = 7;
						continue;
					}
					goto IL_0166;
				case 6:
					eventDispatcherComponent = ((Entity)(self)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_003a;
				case 2:
					if (((PassiveSkillInstance)(self)).buff != null)
					{
						num = 6;
						continue;
					}
					goto IL_003a;
				case 1:
					passiveSkillInstance2.bUnIvoked = (byte)num3 != 0;
					return;
				case 7:
					{
						passiveSkillInstance = passiveSkillInstance2;
						num2 = TraceRt.WI((num3), (ExprUtility.Multiply((-1219285029), (1793571875))));
						goto IL_0166;
					}
					IL_003a:
					num = 3;
					continue;
					IL_0166:
					num3 = num2;
					passiveSkillInstance2 = passiveSkillInstance;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((0x73123F34 ^ 1614890383));
			goto IL_014d;
		}

		public static void Update(this PassiveSkillInstance self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_004f;
			IL_004f:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					((SimpleBuffHandler)(((SimpleBuff)(((PassiveSkillInstance)(self)).buff)).GetHandler<SimpleBuffHandler>())).Update((SimpleBuff)(((PassiveSkillInstance)(self)).buff));
					goto IL_0057;
				case 3:
					if (((PassiveSkillInstance)(self)).buff != null)
					{
						num = 0;
						continue;
					}
					goto IL_0057;
				case 1:
					{
						PassiveSkillInstanceSystem.RefreshAttrInsufficient((PassiveSkillInstance)(self));
						return;
					}
					IL_0057:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((381397074));
			goto IL_004f;
		}

		public static IBlackboard GetExtraData(this PassiveSkillInstance self)
		{
			return self.extraArgs;
		}

		public static string BuildFeatureDesc(this PassiveSkillInstance self)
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
				return ((PassiveSkill)(((PassiveSkillInstance)(self)).GetConf())).Desc;
			}
			TraceRt.E0((ExprUtility.Xor((-1826448872), (-1832871705))));
			goto IL_0049;
		}

		public static EPSkillSlotType SlotType(this PassiveSkillInstance self)
		{
			return ((PassiveSlot)(((Entity)(self)).GetParent<PassiveSlot>())).Type;
		}

		public static PassiveSkill GetConf(this PassiveSkillInstance self)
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
				return ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((PassiveSkillInstance)(self)).skill.skillID), (((PassiveSkillInstance)(self)).skill.level));
			}
			TraceRt.E0((207247012));
			goto IL_0018;
		}

		public static void SetBuffView(this PassiveSkillInstance self, string key, int _id, int _level, FP value, EBuffViewState newState, EBuffValueState newValueState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_008c;
			IL_008c:
			num = 5;
			goto IL_0008;
			IL_0008:
			long num2 = default;
			object obj = default;
			Dictionary<string, long> dictionary = default;
			while (true)
			{
				Dictionary<string, long> dictionary2;
				object obj2;
				long num3;
				switch (num)
				{
				case 5:
					num = (self.buffViewHandlers.ContainsKey(key) ? 3 : 1);
					continue;
				case 3:
					((BuffViewComponent)(((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffViewComponent>())).ChangeBuffBase((self.buffViewHandlers[key]), (_id), (_level), (value), (EBuffViewState)((int)newState), (EBuffValueState)((int)newValueState));
					return;
				case 1:
					dictionary2 = self.buffViewHandlers;
					obj2 = key;
					num3 = ((BuffViewComponent)(((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffViewComponent>())).AddBuff((_id), (_level), (value), (EBuffViewState)((int)newState), (EBuffValueState)((int)newValueState), (PassiveSkillInstance)(self));
					if (TraceRt.On)
					{
						num2 = num3;
						obj = obj2;
						dictionary = dictionary2;
						num = 4;
						continue;
					}
					goto IL_0128;
				case 4:
					dictionary2 = dictionary;
					obj2 = obj;
					num3 = num2;
					TraceRt.WS((90807573));
					goto IL_0128;
				case 2:
					{
						dictionary[(string)obj] = num2;
						return;
					}
					IL_0128:
					num2 = num3;
					obj = obj2;
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			int num4 = 0x59943DE9 ^ 1355861823;
			long serializedValue = value._serializedValue;
			TraceRt.E3((num4), (_id), (_level), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_008c;
		}

		public static void RemoveBuffView(this PassiveSkillInstance self, string key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0038;
			IL_0038:
			num = 2;
			goto IL_000b;
			IL_000b:
			Dictionary<string, long> dictionary = default;
			object obj = default;
			while (true)
			{
				Dictionary<string, long> dictionary2;
				object obj2;
				switch (num)
				{
				case 1:
					dictionary.Remove((string)obj);
					return;
				case 0:
					((BuffViewComponent)(((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffViewComponent>())).RemoveBuff((self.buffViewHandlers[key]));
					dictionary2 = self.buffViewHandlers;
					obj2 = key;
					if (TraceRt.On)
					{
						obj = obj2;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_00d8;
				case 3:
					dictionary2 = dictionary;
					obj2 = obj;
					TraceRt.WS((324226641));
					goto IL_00d8;
				case 2:
					{
						if (self.buffViewHandlers.ContainsKey(key))
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_00d8:
					obj = obj2;
					dictionary = dictionary2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((453825157));
			goto IL_0038;
		}

		public static void SetBuffViewState(this PassiveSkillInstance self, string key, EBuffViewState newState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self.buffViewHandlers.ContainsKey(key))
					{
						goto IL_0074;
					}
					return;
				case 2:
					((BuffViewComponent)(((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffViewComponent>())).SetBuffViewState((self.buffViewHandlers[key]), (EBuffViewState)((int)newState));
					return;
				}
				break;
				IL_0074:
				num = 2;
			}
			TraceRt.E0((187511167));
			goto IL_001c;
		}

		public static void SetBuffValueState(this PassiveSkillInstance self, string key, EBuffValueState newState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_001f;
			IL_001f:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (self.buffViewHandlers.ContainsKey(key))
					{
						goto IL_008e;
					}
					return;
				case 2:
					((BuffViewComponent)(((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffViewComponent>())).SetBuffValueState((self.buffViewHandlers[key]), (EBuffValueState)((int)newState));
					return;
				}
				break;
				IL_008e:
				num = 2;
			}
			TraceRt.E0((3610077));
			goto IL_001f;
		}

		public static void SetBuffValue(this PassiveSkillInstance self, string key, FP newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (self.buffViewHandlers.ContainsKey(key))
					{
						goto IL_0035;
					}
					return;
				case 1:
					((BuffViewComponent)(((Entity)(((PassiveSkillInstance)(self)).GetOwner())).GetComponent<BuffViewComponent>())).SetBuffValue((self.buffViewHandlers[key]), (newValue));
					return;
				}
				break;
				IL_0035:
				num = 1;
			}
			int num2 = 264990320;
			long serializedValue = newValue._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_001c;
		}

		public static bool CheckAttrCondition(this PassiveSkillInstance self)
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
				PassiveSkillInstanceSystem.RefreshAttrInsufficient((PassiveSkillInstance)(self));
				return (((PassiveSkillInstance)(self)).bAttrInsufficient ? 1 : 0) == 0;
			}
			TraceRt.E0((148447895));
			goto IL_003a;
		}

		private static void RefreshAttrInsufficient(this PassiveSkillInstance self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_018d;
			IL_018d:
			num = 0;
			goto IL_000b;
			IL_000b:
			PassiveSkill passiveSkill2 = default;
			int num2 = default;
			Entity entity = default;
			List<PassiveSkillAttrCheckCondition> list = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					obj = ((PassiveSkill)(passiveSkill2)).AttrCheckCondition;
					goto IL_01ef;
				case 2:
					num2 += 1;
					goto IL_005a;
				case 6:
					((PassiveSkillInstance)(self)).bAttrInsufficient = (((byte)(1))) != 0;
					return;
				case 0:
				{
					PassiveSkill passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((PassiveSkillInstance)(self)).skill.skillID), (((PassiveSkillInstance)(self)).skill.level));
					if (passiveSkill == null)
					{
						passiveSkill2 = passiveSkill;
						num = 12;
					}
					else
					{
						passiveSkill2 = passiveSkill;
						num = 7;
					}
					continue;
				}
				case 12:
					obj = null;
					goto IL_01ef;
				case 1:
					num = ((!PassiveSkillInstanceSystem.CheckOneCondition((Entity)(entity), (PassiveSkillAttrCheckCondition)(list[num2]))) ? 6 : 2);
					continue;
				case 10:
					num = ((num2 < list.Count) ? 1 : 8);
					continue;
				case 9:
					((PassiveSkillInstance)(self)).bAttrInsufficient = (((byte)(0))) != 0;
					return;
				case 11:
					list = (List<PassiveSkillAttrCheckCondition>)obj2;
					entity = ((PassiveSkillInstance)(self)).GetOwner();
					if (entity != null && list != null)
					{
						num = 5;
						continue;
					}
					goto IL_01c0;
				case 4:
					num2 = 0;
					goto IL_005a;
				case 5:
					if (list.Count != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01c0;
				case 8:
					{
						((PassiveSkillInstance)(self)).bAttrInsufficient = (((byte)(0))) != 0;
						return;
					}
					IL_01c0:
					num = 9;
					continue;
					IL_01ef:
					obj2 = obj;
					num = 11;
					continue;
					IL_005a:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((391910760));
			goto IL_018d;
		}

		private unsafe static bool CheckOneCondition(Entity owner, PassiveSkillAttrCheckCondition cond)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_00d1;
			IL_00d1:
			num = 8;
			goto IL_000c;
			IL_000c:
			Entity entity4 = default;
			bool flag3 = default;
			int num8 = default;
			Entity entity5 = default;
			int num2 = default;
			List<Entity> list = default;
			Entity entity = default;
			Entity entity2 = default;
			int num4 = default;
			bool flag2 = default;
			int num3 = default;
			while (true)
			{
				int num7;
				int num6;
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 9:
					num = ((((PassiveSkillAttrCheckCondition)(cond)).Target == EPSkillAttrCheckTarget.EnemyMain) ? 3 : 14);
					continue;
				case 6:
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0272;
				case 4:
					return (byte)(1) != 0;
				case 0:
					num6 = ((((PassiveSkillAttrCheckCondition)(cond)).Target == (EPSkillAttrCheckTarget)(4)) ? 1 : 0);
					goto IL_0280;
				case 8:
					entity4 = ((Entity)(owner)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0);
					num = ((entity4 == null) ? 5 : 11);
					continue;
				case 10:
					flag3 = (byte)num8 != 0;
					num = ((((PassiveSkillAttrCheckCondition)(cond)).Target != (EPSkillAttrCheckTarget)2) ? 0 : 1);
					continue;
				case 12:
					num7 = ((((PassiveSkillAttrCheckCondition)(cond)).Target == (EPSkillAttrCheckTarget)2) ? 1 : 0);
					goto IL_0272;
				case 14:
					num = ((((PassiveSkillAttrCheckCondition)(cond)).Target != (EPSkillAttrCheckTarget)(1)) ? 12 : 6);
					continue;
				case 3:
					entity5 = ((Entity)(owner)).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((entity5 != null) ? 15 : 4);
					continue;
				case 15:
					return PassiveSkillInstanceSystem.CheckAgainstTarget((Entity)(entity4), (Entity)(entity5), (PassiveSkillAttrCheckCondition)(cond));
				case 1:
					num6 = 1;
					goto IL_0280;
				case 11:
					num = ((((PassiveSkillAttrCheckCondition)(cond)).Target != (EPSkillAttrCheckTarget)5) ? 9 : 7);
					continue;
				case 7:
					return PassiveSkillInstanceSystem.CheckAgainstTarget((Entity)(entity4), (Entity)(entity4), (PassiveSkillAttrCheckCondition)(cond));
				case 2:
					{
						bool flag = (byte)num2 != 0;
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							num = 3;
							while (true)
							{
								Entity entity3;
								int num5;
								switch (num)
								{
								case 5:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								case 7:
									entity3 = entity;
									num5 = 3;
									goto IL_044d;
								case 10:
									((Entity)(entity2)).GetRelativeEntity((EOwnerType)(num4), ((flag3 ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
									flag2 = (byte)(0) != 0;
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_03bd;
								case 6:
								{
									flag2 = (byte)(1) != 0;
									bool flag4 = PassiveSkillInstanceSystem.CheckAgainstTarget((Entity)(entity4), (Entity)(list[num3]), (PassiveSkillAttrCheckCondition)(cond));
									if (!flag)
									{
										if (flag4)
										{
											num = 5;
											break;
										}
									}
									else if (!flag4)
									{
										num = 9;
										break;
									}
									goto IL_031f;
								}
								case 9:
									return (byte)(0) != 0;
								case 1:
									num = ((num3 >= list.Count) ? 0 : 8);
									break;
								case 8:
									if (list[num3] != null)
									{
										num = 6;
										break;
									}
									goto IL_031f;
								case 2:
									entity3 = entity;
									num5 = 2;
									goto IL_044d;
								default:
									if (!flag3)
									{
										entity = owner;
										num = 7;
									}
									else
									{
										entity = owner;
										num = 2;
									}
									break;
								case 4:
									num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
									goto IL_03bd;
								case 0:
									{
										return (byte)ExprUtility.Or((((flag2 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0), (flag ? 1 : 0)) != 0;
									}
									IL_044d:
									num4 = num5;
									entity2 = entity3;
									num = 10;
									break;
									IL_031f:
									num = 4;
									break;
									IL_03bd:
									num = 1;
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
					IL_0280:
					num2 = num6;
					num = 2;
					continue;
					IL_0272:
					num8 = num7;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((290905344));
			goto IL_00d1;
		}

		private static bool CheckAgainstTarget(Entity mine, Entity target, PassiveSkillAttrCheckCondition cond)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0105;
			IL_0105:
			num = 5;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
				{
					FP fP = PassiveSkillInstanceSystem.GetAttrSourceValue((Entity)(mine), (EPSkillAttrCheckSource)((int)((PassiveSkillAttrCheckCondition)(cond)).MineAttr), (num2));
					bool flag2 = PassiveSkillInstanceSystem.CheckEnemyAttrSide((Entity)(target), (EPSkillAttrCheckSource)((int)((PassiveSkillAttrCheckCondition)(cond)).EnemyAttr), (EPSkillAttrCheckOp)((int)((PassiveSkillAttrCheckCondition)(cond)).Op), (fP));
					if (!flag)
					{
						if (flag2)
						{
							num = 6;
							continue;
						}
					}
					else if (!flag2)
					{
						num = 2;
						continue;
					}
					num = 0;
					continue;
				}
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0152;
				case 5:
					flag = ((PassiveSkillAttrCheckCondition)(cond)).MineAttr == (EPSkillAttrCheckSource)7;
					num3 = PassiveSkillInstanceSystem.GetAttrSourceCount((EPSkillAttrCheckSource)((int)((PassiveSkillAttrCheckCondition)(cond)).MineAttr));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0152;
				case 2:
					return (byte)(0) != 0;
				case 4:
					{
						if (num2 < num3)
						{
							num = 3;
							continue;
						}
						return flag;
					}
					IL_0152:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1996927267), (327970303))));
			goto IL_0105;
		}

		private static bool CheckEnemyAttrSide(Entity enemy, EPSkillAttrCheckSource enemyAttr, EPSkillAttrCheckOp op, FP mineVal)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0052;
			IL_0052:
			num = 0;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					if (num2 < num3)
					{
						num = 1;
						continue;
					}
					return flag;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
				{
					FP fP = PassiveSkillInstanceSystem.GetAttrSourceValue((Entity)(enemy), (EPSkillAttrCheckSource)((int)enemyAttr), (num2));
					bool flag2 = PassiveSkillInstanceSystem.CompareAttr((mineVal), (fP), (EPSkillAttrCheckOp)((int)op));
					if (!flag)
					{
						if (flag2)
						{
							num = 2;
							continue;
						}
					}
					else if (!flag2)
					{
						num = 4;
						continue;
					}
					num = 5;
					continue;
				}
				case 0:
					flag = enemyAttr == (EPSkillAttrCheckSource)7;
					num3 = PassiveSkillInstanceSystem.GetAttrSourceCount((EPSkillAttrCheckSource)((int)enemyAttr));
					num2 = 0;
					goto IL_0140;
				case 5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0140;
					}
					IL_0140:
					num = 6;
					continue;
				}
				break;
			}
			int num4 = 516523044;
			long serializedValue = mineVal._serializedValue;
			TraceRt.E1((num4), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0052;
		}

		private static int GetAttrSourceCount(EPSkillAttrCheckSource src)
		{
						goto __obf_state_17_default;
			__obf_state_17_default:
				if (src != (EPSkillAttrCheckSource)6)
				{
					goto __obf_state_17_0;
				}
				goto IL_003c;
			__obf_state_17_1:
				return 1;
			__obf_state_17_0:
				if (src != (EPSkillAttrCheckSource)7)
				{
					goto __obf_state_17_1;
				}
				goto IL_003c;
			__obf_state_17_3:
				{
					return ExprUtility.Add((2018297415), (-2018297411));
				}
			IL_003c:
				goto __obf_state_17_3;


		}

		private static ENumericId GetAttrNumericId(int idx)
		{
			int num;
			switch (idx)
			{
			case 0:
				num = 0;
				goto IL_0008;
			case 2:
				num = 2;
				goto IL_0008;
			case 1:
				num = 1;
				goto IL_0008;
			default:
				{
					return (ENumericId)110;
				}
				IL_0008:
				return num switch
				{
					1 => (ENumericId)(114), 
					2 => (ENumericId)(116), 
					_ => (ENumericId)(112), 
				};
			}
		}

		private static FP GetAttrSourceValue(Entity target, EPSkillAttrCheckSource src, int idx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_004c;
			IL_004c:
			num = 2;
			goto IL_000c;
			IL_000c:
			FP fP2 = default;
			int num3 = default;
			int num2 = default;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					fP2 = TSMath.Max((fP2), (PassiveSkillInstanceSystem.ReadAttrValue((Entity)(target), (ENumericId)((int)PassiveSkillInstanceSystem.GetAttrNumericId((num3))))));
					num3 += 1;
					goto IL_0268;
				case 2:
					switch (src)
					{
					case EPSkillAttrCheckSource.Any:
					case EPSkillAttrCheckSource.All:
						num = 1;
						break;
					case EPSkillAttrCheckSource.Dodge:
						num = 4;
						break;
					case EPSkillAttrCheckSource.BreakDefense:
						num = 0;
						break;
					case EPSkillAttrCheckSource.Block:
						num = 6;
						break;
					case EPSkillAttrCheckSource.FourSum:
						num = 9;
						break;
					case EPSkillAttrCheckSource.Advantage:
						num = 5;
						break;
					case EPSkillAttrCheckSource.Focus:
						num = 7;
						break;
					default:
						return FP.Zero;
					}
					continue;
				case 5:
					fP2 = PassiveSkillInstanceSystem.ReadAttrValue((Entity)(target), (ENumericId)((int)PassiveSkillInstanceSystem.GetAttrNumericId((ExprUtility.Multiply((-1691519837), (0))))));
					num3 = 1;
					goto IL_0268;
				case 4:
					return PassiveSkillInstanceSystem.ReadAttrValue((Entity)(target), (ENumericId)(ExprUtility.Multiply((-1283068237), (-1515113008))));
				case 8:
					if (num2 >= 4)
					{
						return fP;
					}
					num = 11;
					continue;
				case 7:
					return PassiveSkillInstanceSystem.ReadAttrValue((Entity)(target), (ENumericId)(110));
				case 9:
					fP = FP.Zero;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0055;
				case 1:
					return PassiveSkillInstanceSystem.ReadAttrValue((Entity)(target), (ENumericId)((int)PassiveSkillInstanceSystem.GetAttrNumericId((idx))));
				case 12:
					if (num3 < 4)
					{
						num = 3;
						continue;
					}
					return fP2;
				case 11:
					fP = (fP) + (PassiveSkillInstanceSystem.ReadAttrValue((Entity)(target), (ENumericId)((int)PassiveSkillInstanceSystem.GetAttrNumericId((num2)))));
					num2 += 1;
					goto IL_0055;
				case 0:
					return PassiveSkillInstanceSystem.ReadAttrValue((Entity)(target), (ENumericId)(116));
				case 6:
					{
						return PassiveSkillInstanceSystem.ReadAttrValue((Entity)(target), (ENumericId)(114));
					}
					IL_0055:
					num = 8;
					continue;
					IL_0268:
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((-1693943873), (2013004509))), (idx));
			goto IL_004c;
		}

		private static FP ReadAttrValue(Entity target, ENumericId nid)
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
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					numericComponent = ((Entity)(target)).GetComponent<NumericComponent>();
					if (numericComponent != null)
					{
						goto IL_0047;
					}
					return FP.Zero;
				case 0:
					return ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)nid));
				}
				break;
				IL_0047:
				num = 0;
			}
			TraceRt.E0((130766507));
			goto IL_001c;
		}

		private static bool CompareAttr(FP left, FP right, EPSkillAttrCheckOp op)
		{
			return (op switch
			{
				EPSkillAttrCheckOp.NotEq => 2, 
				EPSkillAttrCheckOp.Lt => 1, 
				EPSkillAttrCheckOp.Le => 5, 
				EPSkillAttrCheckOp.Eq => 0, 
				EPSkillAttrCheckOp.Ge => 6, 
				EPSkillAttrCheckOp.Gt => 3, 
				_ => 4, 
			}) switch
			{
				6 => (left) >= (right), 
				5 => (left) <= (right), 
				3 => (left) > (right), 
				2 => (left) != (right), 
				1 => (left) < (right), 
				4 => (byte)(0) != 0, 
				_ => (left) == (right), 
			};
		}
	}
}
