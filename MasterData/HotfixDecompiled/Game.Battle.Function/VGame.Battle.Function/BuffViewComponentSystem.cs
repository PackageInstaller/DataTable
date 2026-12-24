namespace VGame.Battle.Function
{
	[FriendOf(typeof(BuffViewComponent))]
	public static class BuffViewComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BuffViewComponent_AwakeSystem : AwakeSystem<BuffViewComponent>
		{
			protected override void Awake(BuffViewComponent self)
			{
				BuffViewComponentSystem.Awake((BuffViewComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_BuffViewComponent_DestroySystem : DestroySystem<BuffViewComponent>
		{
			protected override void Destroy(BuffViewComponent self)
			{
				BuffViewComponentSystem.Destroy((BuffViewComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_BuffViewComponent_ResetSystem : ResetSystem<BuffViewComponent>
		{
			protected override void Reset(BuffViewComponent self)
			{
				BuffViewComponentSystem.Reset((BuffViewComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this BuffViewComponent self)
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
			Dictionary<long, BuffViewInfo> dictionary = default;
			BuffViewComponent buffViewComponent = default;
			while (true)
			{
				BuffViewComponent buffViewComponent2;
				Dictionary<long, BuffViewInfo> dictionary2;
				switch (num)
				{
				case 3:
					buffViewComponent2 = self;
					dictionary2 = new Dictionary<long, BuffViewInfo>();
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						buffViewComponent = buffViewComponent2;
						num = 2;
						continue;
					}
					goto IL_0078;
				case 2:
					buffViewComponent2 = buffViewComponent;
					dictionary2 = dictionary;
					TraceRt.WO((dictionary2), (536413520));
					goto IL_0078;
				case 1:
					{
						buffViewComponent.allBuffs = dictionary;
						return;
					}
					IL_0078:
					dictionary = dictionary2;
					buffViewComponent = buffViewComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((502223024));
			goto IL_0020;
		}

		[EntitySystem]
		private static void Destroy(this BuffViewComponent self)
		{
		}

		[EntitySystem]
		private static void Reset(this BuffViewComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00a7;
			IL_00a7:
			num = 4;
			goto IL_0008;
			IL_0008:
			BuffViewComponent buffViewComponent = default;
			int num2 = default;
			BuffViewComponent buffViewComponent2 = default;
			int num3 = default;
			Dictionary<long, BuffViewInfo> dictionary2 = default;
			while (true)
			{
				BuffViewComponent buffViewComponent3;
				int num4;
				BuffViewComponent buffViewComponent4;
				int num5;
				Dictionary<long, BuffViewInfo> dictionary;
				switch (num)
				{
				case 1:
					buffViewComponent3 = buffViewComponent;
					num4 = TraceRt.WI((num2), (131299221));
					goto IL_0137;
				case 2:
					buffViewComponent4 = buffViewComponent2;
					num5 = TraceRt.WI((num3), (301955828));
					goto IL_011b;
				case 7:
					dictionary2.Clear();
					buffViewComponent4 = self;
					num5 = 0;
					if (TraceRt.On)
					{
						num3 = num5;
						buffViewComponent2 = buffViewComponent4;
						num = 2;
						continue;
					}
					goto IL_011b;
				case 4:
					dictionary = self.allBuffs;
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						num = 5;
						continue;
					}
					goto IL_0102;
				case 5:
					dictionary = dictionary2;
					TraceRt.WS((326763225));
					goto IL_0102;
				case 6:
					buffViewComponent2.PreModifyType = (ETokenType)num3;
					buffViewComponent3 = self;
					num4 = 0;
					if (TraceRt.On)
					{
						num2 = num4;
						buffViewComponent = buffViewComponent3;
						num = 1;
						continue;
					}
					goto IL_0137;
				case 3:
					{
						buffViewComponent.PreModifyNum = num2;
						return;
					}
					IL_011b:
					num3 = num5;
					buffViewComponent2 = buffViewComponent4;
					num = 6;
					continue;
					IL_0102:
					dictionary2 = dictionary;
					num = 7;
					continue;
					IL_0137:
					num2 = num4;
					buffViewComponent = buffViewComponent3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((319902660));
			goto IL_00a7;
		}

		public static Dictionary<long, BuffViewInfo> GetAllBuffs(this BuffViewComponent self)
		{
			return self.allBuffs;
		}

		public static BuffViewInfo GetBuff(this BuffViewComponent self, long handler)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
					return self.allBuffs[handler];
				case 0:
					num = (self.allBuffs.ContainsKey(handler) ? 3 : 2);
					continue;
				case 2:
					return new BuffViewInfo(-1, -1, (ExprUtility.Multiply((-1691519837), (0))), (EBuffViewState)2, (EBuffValueState)ExprUtility.Xor((-2097817526), (-2097817525)), null);
				}
				break;
			}
			TraceRt.E1((71370236), ((int)ExprUtility.Xor((handler), (ExprUtility.ShiftRight((handler), (32))))));
			goto IL_002b;
		}

		public static long AddBuff(this BuffViewComponent self, int id, int level, FP value, EBuffViewState newState, EBuffValueState newValueState, PassiveSkillInstance pSkill)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0061;
			IL_0061:
			num = 7;
			goto IL_000b;
			IL_000b:
			int num10 = default;
			int num9 = default;
			Dictionary<long, BuffViewInfo> dictionary = default;
			long num5 = default;
			BuffViewInfo buffViewInfo = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_AddBuffItem reference3 = default;
			long num2 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			ref Evt_AddBuffItem reference6 = default;
			int sourceSkillId = default;
			ref Evt_AddBuffItem reference5 = default;
			Evt_AddBuffItem evt_AddBuffItem = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_AddBuffItem reference = default;
			int sourceType = default;
			while (true)
			{
				int num7;
				int num8;
				Dictionary<long, BuffViewInfo> dictionary2;
				long num6;
				BuffViewInfo buffViewInfo2;
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_AddBuffItem reference2;
				int num3;
				EventDispatcherComponent eventDispatcherComponent5;
				ref Evt_AddBuffItem reference4;
				int num4;
				switch (num)
				{
				case 8:
					num7 = num10;
					num8 = TraceRt.WI((num9), (252904155));
					goto IL_022e;
				case 7:
					num7 = ExprUtility.Add((BuffViewComponent.curHandlerMax), (1));
					num8 = num7;
					if (TraceRt.On)
					{
						num9 = num8;
						num10 = num7;
						num = 8;
						continue;
					}
					goto IL_022e;
				case 11:
					dictionary2 = dictionary;
					num6 = num5;
					buffViewInfo2 = buffViewInfo;
					TraceRt.WS((ExprUtility.Add((488260771), (-81056931))));
					goto IL_024e;
				case 1:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num3 = ((PassiveSkillInstance)(pSkill)).skillID;
					goto IL_027d;
				case 0:
				{
					int num11 = num10;
					BuffViewComponent.curHandlerMax = num9;
					num2 = num11;
					BuffViewInfo buffViewInfo3 = new BuffViewInfo(id, level, value, newState, newValueState, pSkill);
					dictionary2 = self.allBuffs;
					num6 = num2;
					buffViewInfo2 = buffViewInfo3;
					if (TraceRt.On)
					{
						buffViewInfo = buffViewInfo2;
						num5 = num6;
						dictionary = dictionary2;
						num = 11;
						continue;
					}
					goto IL_024e;
				}
				case 10:
				{
					EventDispatcherComponent eventDispatcherComponent8 = eventDispatcherComponent9;
					reference6.SourceSkillId = sourceSkillId;
					if (pSkill == null)
					{
						reference5 = ref evt_AddBuffItem;
						eventDispatcherComponent6 = eventDispatcherComponent8;
						num = 5;
					}
					else
					{
						reference5 = ref evt_AddBuffItem;
						eventDispatcherComponent6 = eventDispatcherComponent8;
						num = 3;
					}
					continue;
				}
				case 2:
				{
					dictionary.Add(num5, buffViewInfo);
					EventDispatcherComponent eventDispatcherComponent7 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					evt_AddBuffItem = new Evt_AddBuffItem
					{
						owner = ((Entity)(self)).Parent,
						handler = num2,
						OwnerId = ((Entity)(((Entity)(self)).Parent)).LogicIdOrZero(),
						OwnerTeamId = ((Entity)(((Entity)(self)).Parent)).BelongTeamId()
					};
					if (pSkill == null)
					{
						reference3 = ref evt_AddBuffItem;
						eventDispatcherComponent4 = eventDispatcherComponent7;
						num = 9;
					}
					else
					{
						reference3 = ref evt_AddBuffItem;
						eventDispatcherComponent4 = eventDispatcherComponent7;
						num = 1;
					}
					continue;
				}
				case 5:
					eventDispatcherComponent5 = eventDispatcherComponent6;
					reference4 = ref reference5;
					num4 = 0;
					goto IL_02ac;
				case 3:
					eventDispatcherComponent5 = eventDispatcherComponent6;
					reference4 = ref reference5;
					num4 = (int)((PassiveSkillInstance)(pSkill)).skill.sourceType;
					goto IL_02ac;
				case 9:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num3 = 0;
					goto IL_027d;
				case 4:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						reference.SourceType = (EPSkillSourceType)sourceType;
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_AddBuffItem));
						return num2;
					}
					IL_02ac:
					sourceType = num4;
					reference = ref reference4;
					eventDispatcherComponent2 = eventDispatcherComponent5;
					num = 4;
					continue;
					IL_024e:
					buffViewInfo = buffViewInfo2;
					num5 = num6;
					dictionary = dictionary2;
					num = 2;
					continue;
					IL_022e:
					num9 = num8;
					num10 = num7;
					num = 0;
					continue;
					IL_027d:
					sourceSkillId = num3;
					reference6 = ref reference2;
					eventDispatcherComponent9 = eventDispatcherComponent3;
					num = 10;
					continue;
				}
				break;
			}
			int num12 = 342898437;
			long serializedValue = value._serializedValue;
			TraceRt.E3((num12), (id), (level), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0061;
		}

		public static void RemoveBuff(this BuffViewComponent self, long handler)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_007d;
			IL_007d:
			num = 0;
			goto IL_0008;
			IL_0008:
			Dictionary<long, BuffViewInfo> dictionary = default;
			long num2 = default;
			while (true)
			{
				Dictionary<long, BuffViewInfo> dictionary2;
				long num3;
				switch (num)
				{
				case 1:
					dictionary2 = dictionary;
					num3 = num2;
					TraceRt.WS((200592281));
					goto IL_009d;
				case 0:
					dictionary2 = self.allBuffs;
					num3 = handler;
					if (TraceRt.On)
					{
						num2 = num3;
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_009d;
				case 2:
					{
						dictionary.Remove(num2);
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_RemoveBuffItem
						{
							owner = ((Entity)(self)).Parent,
							handler = handler,
							OwnerId = ((Entity)(((Entity)(self)).Parent)).LogicIdOrZero(),
							OwnerTeamId = ((Entity)(((Entity)(self)).Parent)).BelongTeamId()
						}));
						return;
					}
					IL_009d:
					num2 = num3;
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((84629455), (2125693))), ((int)(handler ^ (handler >> 32))));
			goto IL_007d;
		}

		public static void SetBuffViewState(this BuffViewComponent self, long handler, EBuffViewState newState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_002e;
			IL_002e:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (self.allBuffs[handler].viewState != newState)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((BuffViewInfo)(self.allBuffs[handler])).SetViewState((EBuffViewState)((int)newState));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_BuffViewChangeState
					{
						owner = ((Entity)(self)).Parent,
						handler = handler,
						OwnerId = ((Entity)(((Entity)(self)).Parent)).LogicIdOrZero(),
						OwnerTeamId = ((Entity)(((Entity)(self)).Parent)).BelongTeamId()
					}));
					return;
				case 0:
					if (self.allBuffs.ContainsKey(handler))
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((1073585766), (-722320297))), ((int)(handler ^ (handler >> 32))));
			goto IL_002e;
		}

		public static void SetBuffValueState(this BuffViewComponent self, long handler, EBuffValueState newState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_003d;
			IL_003d:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (self.allBuffs.ContainsKey(handler))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (self.allBuffs[handler].valueState != newState)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((BuffViewInfo)(self.allBuffs[handler])).SetValueState((EBuffValueState)((int)newState));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_BuffValueChangeState
					{
						owner = ((Entity)(self)).Parent,
						handler = handler,
						OwnerId = ((Entity)(((Entity)(self)).Parent)).LogicIdOrZero(),
						OwnerTeamId = ((Entity)(((Entity)(self)).Parent)).BelongTeamId()
					}));
					return;
				}
				break;
			}
			TraceRt.E1((122238703), ((int)(handler ^ (handler >> 32))));
			goto IL_003d;
		}

		public static void SetBuffValue(this BuffViewComponent self, long handler, FP newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0099;
			IL_0099:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((BuffViewComponent)(self)).ChangeBuffValue((handler), (newValue));
					return;
				case 3:
					((BuffViewComponent)(self)).ChangeBuffValue((handler), ((int)(long)(newValue)));
					return;
				case 4:
					switch (((CBuffView)(((TbBuffView)(((Tables)(CfgManager.tables)).TbBuffView)).Get((self.allBuffs[handler].id), (self.allBuffs[handler].level)))).Type)
					{
					default:
						return;
					case EBuffViewType.Num:
						num = 3;
						break;
					case EBuffViewType.Percent:
						num = 1;
						break;
					case EBuffViewType.Normal:
						return;
					}
					continue;
				case 2:
					if (self.allBuffs.ContainsKey(handler))
					{
						num = 4;
						continue;
					}
					return;
				}
				break;
			}
			int num2 = ExprUtility.Multiply((-1856068475), (-1146541718));
			int num3 = (int)(handler ^ (handler >> 32));
			long serializedValue = newValue._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0099;
		}

		public static void ChangeBuffValue(this BuffViewComponent self, long handler, int newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00bd;
			IL_00bd:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					((BuffViewInfo)(self.allBuffs[handler])).ChangeValue((newValue));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_BuffViewChangeValue
					{
						owner = ((Entity)(self)).Parent,
						handler = handler,
						OwnerId = ((Entity)(((Entity)(self)).Parent)).LogicIdOrZero(),
						OwnerTeamId = ((Entity)(((Entity)(self)).Parent)).BelongTeamId()
					}));
					return;
				case 2:
					if (self.allBuffs.ContainsKey(handler))
					{
						goto IL_0022;
					}
					return;
				}
				break;
				IL_0022:
				num = 1;
			}
			TraceRt.E2((357140364), ((int)(handler ^ (handler >> 32))), (newValue));
			goto IL_00bd;
		}

		public static void ChangeBuffValue(this BuffViewComponent self, long handler, FP newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					((BuffViewInfo)(self.allBuffs[handler])).ChangeValue((newValue));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_BuffViewChangeValue
					{
						owner = ((Entity)(self)).Parent,
						handler = handler,
						OwnerId = ((Entity)(((Entity)(self)).Parent)).LogicIdOrZero(),
						OwnerTeamId = ((Entity)(((Entity)(self)).Parent)).BelongTeamId()
					}));
					return;
				case 1:
					if (self.allBuffs.ContainsKey(handler))
					{
						goto IL_001f;
					}
					return;
				}
				break;
				IL_001f:
				num = 2;
			}
			int num2 = 210604198;
			int num3 = (int)(handler ^ (handler >> 32));
			long serializedValue = newValue._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_002f;
		}

		public static void ChangeBuffBase(this BuffViewComponent self, long handler, int _id, int _level, FP value, EBuffViewState newState, EBuffValueState newValueState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00c7;
			IL_00c7:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					((BuffViewInfo)(self.allBuffs[handler])).ChangeBuff((_id), (_level), (value), (EBuffViewState)((int)newState), (EBuffValueState)((int)newValueState));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_BuffViewChangeBase
					{
						owner = ((Entity)(self)).Parent,
						handler = handler,
						OwnerId = ((Entity)(((Entity)(self)).Parent)).LogicIdOrZero(),
						OwnerTeamId = ((Entity)(((Entity)(self)).Parent)).BelongTeamId()
					}));
					return;
				case 2:
					if (self.allBuffs.ContainsKey(handler))
					{
						goto IL_00d2;
					}
					return;
				}
				break;
				IL_00d2:
				num = 1;
			}
			int num2 = 259933816;
			int num3 = (int)(handler ^ ExprUtility.ShiftRight((handler), (32)));
			long serializedValue = value._serializedValue;
			TraceRt.E4((num2), (num3), (_id), (_level), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00c7;
		}

		public static CTokenTemplete GetTokenDetail(this BuffViewComponent self, EBoxType type)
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
			{
				CTokenTemplete result = null;
				List<CTokenTemplete>.Enumerator enumerator = ((TbTokenTemplete)(((Tables)(CfgManager.tables)).TbTokenTemplete)).DataList.GetEnumerator();
				try
				{
					CTokenTemplete current = default;
					while (true)
					{
						IL_00ab:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								result = current;
								goto end_IL_0071;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0071;
							}
							current = enumerator.Current;
							if (((CTokenTemplete)(current)).DefaultBoxType == type)
							{
								num = 0;
								continue;
							}
							goto IL_00ab;
							continue;
							end_IL_0071:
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
				return result;
			}
			}
			TraceRt.E0((514797144));
			goto IL_0018;
		}

		public static void ChangeActiveTokenNum(this BuffViewComponent self, ETokenType type, int num)
		{
			int num2;
			if (TraceRt.On)
			{
				num2 = 2;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num2 = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num2)
				{
				case 0:
					if (((Entity)(self)).GetParent<Unit>() != null)
					{
						goto IL_003f;
					}
					return;
				case 1:
				{
					Unit unit = ((Entity)(self)).GetParent<Unit>();
					NumericComponent numericComponent = ((Entity)(unit)).GetOrAddComponent<NumericComponent>();
					CToken cToken = ((ETokenType)((int)type)).GetTokenCfg((0));
					((NumericComponent)(numericComponent)).Set((ENumericId)((int)((CToken)(cToken)).ActiveNum), ((num)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TokenActive
					{
						Owner = unit,
						Type = type,
						Num = num
					}));
					return;
				}
				}
				break;
				IL_003f:
				num2 = 1;
			}
			TraceRt.E1((202524758), (num));
			goto IL_0047;
		}

		public static void ColliderUseToken(this BuffViewComponent self, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((BattleScriptComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>())).IsReady())
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					if (((Entity)(self)).GetParent<Unit>() != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
				{
					Unit owner = ((Entity)(self)).GetParent<Unit>();
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_ColliderUseToken
					{
						Owner = owner,
						Type = type
					}));
					return;
				}
				}
				break;
			}
			TraceRt.E0((233135220));
			goto IL_0020;
		}

		[LogTrackIgnore]
		public unsafe static int GetTokenNum(this BuffViewComponent self, ETokenType type, ETokenPartType part = ETokenPartType.Cnt)
		{
			int num = 4;
			NumericComponent numericComponent = default;
			CToken cToken = default;
			NumericComponent numericComponent2 = default;
			Unit unit = default;
			Entity entity = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				default:
					num = ((((Entity)(self)).GetParent<Unit>() == null) ? 5 : 8);
					break;
				case 1:
				{
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
					int num2 = ((FP*)((nint)(&fP)))->AsInt();
					fP = ((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
					return ExprUtility.Add((num2), (((FP*)((nint)(&fP)))->AsInt()));
				}
				case 3:
					Log.Error((string)(ZString.Format((string)("Token配置未找到, type: {0}"), (ETokenType)((int)type))));
					return 0;
				case 5:
					return ExprUtility.Multiply((-1691519837), (0));
				case 8:
					unit = ((Entity)(self)).GetParent<Unit>();
					entity = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					num = ((entity != null) ? 2 : 0);
					break;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 9:
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).ActiveNum));
					return ((FP*)((nint)(&fP)))->AsInt();
				case 7:
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).CostNum));
					return ((FP*)((nint)(&fP)))->AsInt();
				case 2:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					numericComponent2 = ((Entity)(entity)).GetComponent<NumericComponent>();
					cToken = ((ETokenType)((int)type)).GetTokenCfg((ExprUtility.Multiply((-1691519837), (0))));
					num = ((cToken == null) ? 3 : (part switch
					{
						ETokenPartType.Cost => 7, 
						ETokenPartType.Cnt => 1, 
						ETokenPartType.Active => 9, 
						_ => 6, 
					}));
					break;
				case 6:
					return 0;
				}
			}
		}

		public unsafe static int UseToken(this BuffViewComponent self, ETokenType type, int cost, PassiveSkillInstance pSkill = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_0303;
			IL_0303:
			num = 2;
			goto IL_000c;
			IL_000c:
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_TokenCommon reference2 = default;
			TeamEntity teamEntity = default;
			NumericComponent numericComponent3 = default;
			NumericComponent numericComponent = default;
			CToken cToken = default;
			Unit unit = default;
			int num3 = default;
			Evt_TokenCommon evt_TokenCommon = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_TokenCommon reference3 = default;
			int pSkillId = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent;
				ref Evt_TokenCommon reference;
				int num2;
				NumericComponent numericComponent2;
				switch (num)
				{
				case 9:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num2 = ((PassiveSkillInstance)(pSkill)).skill.skillID;
					goto IL_04c8;
				case 11:
					num = ((!((BattleScriptComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>())).IsReady()) ? 6 : 12);
					continue;
				case 8:
					numericComponent2 = ((Entity)(teamEntity)).GetOrAddComponent<NumericComponent>();
					goto IL_049a;
				case 5:
				{
					numericComponent3 = numericComponent;
					FP fP = ((NumericComponent)(numericComponent3)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
					int num4 = ((FP*)((nint)(&fP)))->AsInt();
					int num5 = TSMath.Min((cost), (num4));
					((BuffViewComponent)(self)).ResetPreModifyToken((ETokenType)((int)type), (ExprUtility.Negate((num5))));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PreTokenModify
					{
						Owner = unit,
						Type = self.PreModifyType,
						Num = self.PreModifyNum
					}));
					fP = TSMath.Max((-(((NumericComponent)(numericComponent3)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum)))), ((self.PreModifyNum)));
					num3 = ((FP*)((nint)(&fP)))->AsInt();
					BattleTestHooks.NumericSnapshot numericSnapshot = BattleTestHooks.BeforeNumeric((Entity)(unit), (NumericComponent)(numericComponent3), (ENumericId)((int)((CToken)(cToken)).HoldNum));
					((NumericComponent)(numericComponent3)).ModifyPart((ENumericId)((int)((CToken)(cToken)).HoldNum), (ENumericPart)(1), ((num3)), (null));
					BattleTestHooks.TokenChanged(in *(BattleTestHooks.NumericSnapshot*)((UIntPtr)(&numericSnapshot)), ((int)type), (num3), (PassiveSkillInstance)(pSkill), (((byte)(1))) != 0);
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnTokenModify
					{
						Owner = unit,
						Type = self.PreModifyType,
						Num = num3,
						pSkill = pSkill
					}));
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					evt_TokenCommon = new Evt_TokenCommon
					{
						Owner = unit,
						Type = self.PreModifyType,
						Num = num3,
						pSkill = pSkill,
						OwnerId = ((Unit)(unit)).LogicId
					};
					if (pSkill == null)
					{
						reference2 = ref evt_TokenCommon;
						eventDispatcherComponent2 = eventDispatcherComponent5;
						num = 1;
					}
					else
					{
						reference2 = ref evt_TokenCommon;
						eventDispatcherComponent2 = eventDispatcherComponent5;
						num = 9;
					}
					continue;
				}
				case 3:
					numericComponent2 = ((Entity)(unit)).GetOrAddComponent<NumericComponent>();
					goto IL_049a;
				case 0:
					num = ((((Entity)(self)).GetParent<Unit>() == null) ? 4 : 11);
					continue;
				case 6:
					return 0;
				case 12:
					unit = ((Entity)(self)).GetParent<Unit>();
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					cToken = ((ETokenType)((int)type)).GetTokenCfg((0));
					num = ((!((CToken)(cToken)).IsTeamToken) ? 3 : 8);
					continue;
				case 4:
					return 0;
				case 10:
				{
					EventDispatcherComponent eventDispatcherComponent3 = eventDispatcherComponent4;
					reference3.PSkillId = pSkillId;
					evt_TokenCommon.TokenState = ((Entity)(unit)).GetTokenState((ETokenType)((int)self.PreModifyType));
					((EventDispatcherComponent)(eventDispatcherComponent3)).FireEvent((evt_TokenCommon));
					Log.LogBattleInfo((BattleLogTag)(12), (((Unit)(unit)).Id), (ETokenType)((int)type), (-num3));
					((BuffViewComponent)(self)).ChangeActiveTokenNum((ETokenType)((int)type), (ExprUtility.Negate((num3))));
					if (((CToken)(cToken)).IsTeamToken)
					{
						num = 14;
						continue;
					}
					num = 0;
					goto IL_0577;
				}
				case 1:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04c8;
				case 2:
					num = ((cost > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 7);
					continue;
				case 7:
					return 0;
				case 14:
					{
						List<Unit>.Enumerator enumerator = ((TeamEntity)(teamEntity)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0526:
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
										goto end_IL_04f5;
									}
									((NumericComponent)(((Entity)(enumerator.Current)).GetComponent<NumericComponent>())).FleshTokenNumecic((ETokenType)((int)type));
									goto IL_0526;
									continue;
									end_IL_04f5:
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
						goto IL_0588;
					}
					IL_049a:
					numericComponent = numericComponent2;
					num = 5;
					continue;
					IL_0577:
					switch (num)
					{
					case 1:
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TokenNumChange
						{
							owner = unit,
							type = type,
							OwnerId = ((Unit)(unit)).LogicId,
							OwnerTeamId = ((Entity)(unit)).BelongTeamId()
						}));
						return -num3;
					}
					((NumericComponent)(numericComponent3)).FleshTokenNumecic((ETokenType)((int)type));
					goto IL_0588;
					IL_0588:
					num = 1;
					goto IL_0577;
					IL_04c8:
					pSkillId = num2;
					reference3 = ref reference;
					eventDispatcherComponent4 = eventDispatcherComponent;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E1((115267415), (cost));
			goto IL_0303;
		}

		public static void ChangeTokenCost(this BuffViewComponent self, ETokenType type, int Num)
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
					if (((Entity)(self)).GetParent<Unit>() != null)
					{
						goto IL_003c;
					}
					return;
				case 1:
				{
					CToken cToken = ((ETokenType)((int)type)).GetTokenCfg((0));
					((NumericComponent)(((Entity)(((Entity)(self)).GetParent<Unit>())).GetOrAddComponent<NumericComponent>())).Set((ENumericId)((int)((CToken)(cToken)).CostNum), ((Num)));
					return;
				}
				}
				break;
				IL_003c:
				num = 1;
			}
			TraceRt.E1((76183659), (Num));
			goto IL_001c;
		}

		public static void ResetPreModifyToken(this BuffViewComponent self, ETokenType type, int num)
		{
			int num2;
			if (TraceRt.On)
			{
				num2 = 4;
				goto IL_0008;
			}
			goto IL_0097;
			IL_0097:
			num2 = 1;
			goto IL_0008;
			IL_0008:
			BuffViewComponent buffViewComponent = default;
			int num3 = default;
			BuffViewComponent buffViewComponent2 = default;
			int num4 = default;
			while (true)
			{
				BuffViewComponent buffViewComponent3;
				int num5;
				BuffViewComponent buffViewComponent4;
				int num6;
				switch (num2)
				{
				case 3:
					buffViewComponent3 = buffViewComponent;
					num5 = TraceRt.WI((num3), (371647973));
					goto IL_00d5;
				case 5:
					buffViewComponent4 = buffViewComponent2;
					num6 = TraceRt.WI((num4), (304492398));
					goto IL_00ba;
				case 1:
					buffViewComponent4 = self;
					num6 = (int)type;
					if (TraceRt.On)
					{
						num4 = num6;
						buffViewComponent2 = buffViewComponent4;
						num2 = 5;
						continue;
					}
					goto IL_00ba;
				case 2:
					buffViewComponent2.PreModifyType = (ETokenType)num4;
					buffViewComponent3 = self;
					num5 = num;
					if (TraceRt.On)
					{
						num3 = num5;
						buffViewComponent = buffViewComponent3;
						num2 = 3;
						continue;
					}
					goto IL_00d5;
				case 0:
					{
						buffViewComponent.PreModifyNum = num3;
						return;
					}
					IL_00d5:
					num3 = num5;
					buffViewComponent = buffViewComponent3;
					num2 = 0;
					continue;
					IL_00ba:
					num4 = num6;
					buffViewComponent2 = buffViewComponent4;
					num2 = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((448321628), (num));
			goto IL_0097;
		}

		public unsafe static int ModifyToken(this BuffViewComponent self, ETokenType type, int num, PassiveSkillInstance pSkill)
		{
			int num2;
			if (TraceRt.On)
			{
				num2 = 11;
				goto IL_0009;
			}
			goto IL_010c;
			IL_010c:
			num2 = 10;
			goto IL_0009;
			IL_0009:
			EPSkillType? ePSkillType2 = default;
			NumericComponent numericComponent = default;
			EPSkillSlotType ePSkillSlotType = default;
			bool flag = default;
			Entity entity = default;
			Unit unit = default;
			CToken cToken = default;
			int num3 = default;
			int num5 = default;
			TeamEntity teamEntity = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_TokenCommon reference2 = default;
			Evt_TokenCommon evt_TokenCommon = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_TokenCommon reference3 = default;
			int pSkillId = default;
			while (true)
			{
				EPSkillType? ePSkillType3;
				Entity entity2;
				FP fP;
				switch (num2)
				{
				case 4:
					ePSkillType3 = ((PassiveSkill)(((PassiveSkillInstance)(pSkill)).GetConf())).Type;
					goto IL_041a;
				case 2:
				{
					EPSkillType? ePSkillType = ePSkillType2;
					Log.LogInfo((string)(ZString.Format((string)("Modify Token {0}"), (ePSkillType))));
					num2 = ((((Entity)(self)).GetParent<Unit>() == null) ? 5 : 1);
					continue;
				}
				case 13:
					entity2 = ((Entity)(numericComponent)).GetParent<Entity>();
					ePSkillSlotType = (EPSkillSlotType)(1);
					if (flag)
					{
						entity = entity2;
						num2 = 12;
						continue;
					}
					goto IL_0436;
				case 9:
					numericComponent = ((Entity)(unit)).GetOrAddComponent<NumericComponent>();
					goto IL_016f;
				case 5:
					return ExprUtility.Multiply((-1691519837), (0));
				case 14:
					ePSkillType3 = null;
					goto IL_041a;
				case 6:
					((PassiveSlot)(((PassiveSlotComponent)(((Entity)(entity)).GetComponent<PassiveSlotComponent>())).GetSlot((EPSkillSlotType)((int)ePSkillSlotType)))).TryAddTokenPassive((((CToken)(cToken)).PSkill), (ETokenType)((int)type));
					goto IL_0136;
				case 10:
					flag = ((CToken)(((ETokenType)((int)type)).GetTokenCfg((ExprUtility.Multiply((-1691519837), (0)))))).IsTeamToken;
					num2 = ((pSkill == null) ? 14 : 4);
					continue;
				case 3:
				{
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
					int num6 = ((FP*)((nint)(&fP)))->AsInt();
					BattleTestHooks.NumericSnapshot numericSnapshot = BattleTestHooks.BeforeNumeric((Entity)(unit), (NumericComponent)(numericComponent), (ENumericId)((int)((CToken)(cToken)).HoldNum));
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)((int)((CToken)(cToken)).HoldNum), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((num3)), (null));
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
					num5 = ((FP*)((nint)(&fP)))->AsInt() - num6;
					BattleTestHooks.TokenChanged(in *(BattleTestHooks.NumericSnapshot*)((UIntPtr)(&numericSnapshot)), ((int)self.PreModifyType), (num3), (PassiveSkillInstance)(pSkill), (((byte)(0))) != 0);
					if (flag)
					{
						num2 = 0;
						continue;
					}
					num2 = 2;
					goto IL_04e5;
				}
				case 7:
					((BuffViewComponent)(self)).ResetPreModifyToken((ETokenType)((int)type), (num));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PreTokenModify
					{
						Owner = unit,
						Type = self.PreModifyType,
						Num = self.PreModifyNum
					}));
					cToken = ((ETokenType)((int)self.PreModifyType)).GetTokenCfg((ExprUtility.Multiply((-1691519837), (0))));
					fP = TSMath.Max((-(((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum)))), ((self.PreModifyNum)));
					num3 = ((FP*)((nint)(&fP)))->AsInt();
					if (((CToken)(cToken)).PSkill != 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_0136;
				case 12:
					entity2 = entity;
					ePSkillSlotType = (EPSkillSlotType)2;
					goto IL_0436;
				case 8:
					numericComponent = ((Entity)(teamEntity)).GetOrAddComponent<NumericComponent>();
					goto IL_016f;
				case 1:
					unit = ((Entity)(self)).GetParent<Unit>();
					numericComponent = null;
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					num2 = (flag ? 8 : 9);
					continue;
				case 0:
					{
						List<Unit>.Enumerator enumerator = ((TeamEntity)(teamEntity)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_04a5:
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num2 = 0;
											continue;
										}
										goto end_IL_0460;
									}
									((NumericComponent)(((Entity)(enumerator.Current)).GetComponent<NumericComponent>())).FleshTokenNumecic((ETokenType)((int)type));
									goto IL_04a5;
									continue;
									end_IL_0460:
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
						goto IL_06d7;
					}
					IL_0436:
					entity = entity2;
					num2 = 6;
					continue;
					IL_04e5:
					while (true)
					{
						EventDispatcherComponent eventDispatcherComponent;
						ref Evt_TokenCommon reference;
						int num4;
						switch (num2)
						{
						case 5:
							eventDispatcherComponent = eventDispatcherComponent2;
							reference = ref reference2;
							num4 = ((PassiveSkillInstance)(pSkill)).skill.skillID;
							goto IL_0703;
						case 4:
						{
							((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnTokenModify
							{
								Owner = unit,
								Type = self.PreModifyType,
								Num = num5,
								pSkill = pSkill
							}));
							EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
							evt_TokenCommon = new Evt_TokenCommon
							{
								Owner = unit,
								Type = self.PreModifyType,
								Num = num5,
								pSkill = pSkill,
								OwnerId = ((Unit)(unit)).LogicId
							};
							if (pSkill == null)
							{
								reference2 = ref evt_TokenCommon;
								eventDispatcherComponent2 = eventDispatcherComponent5;
								num2 = 3;
							}
							else
							{
								reference2 = ref evt_TokenCommon;
								eventDispatcherComponent2 = eventDispatcherComponent5;
								num2 = 5;
							}
							continue;
						}
						case 0:
						{
							EventDispatcherComponent eventDispatcherComponent3 = eventDispatcherComponent4;
							reference3.PSkillId = pSkillId;
							evt_TokenCommon.TokenState = ((Entity)(unit)).GetTokenState((ETokenType)((int)self.PreModifyType));
							((EventDispatcherComponent)(eventDispatcherComponent3)).FireEvent((evt_TokenCommon));
							Log.LogBattleInfo((BattleLogTag)(11), (((Unit)(unit)).Id), (ETokenType)((int)type), (num5));
							((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TokenNumChange
							{
								owner = ((Entity)(numericComponent)).Parent,
								type = type,
								OwnerId = ((Entity)(((Entity)(numericComponent)).Parent)).LogicIdOrZero(),
								OwnerTeamId = ((Entity)(((Entity)(numericComponent)).Parent)).BelongTeamId()
							}));
							return num5;
						}
						case 3:
							eventDispatcherComponent = eventDispatcherComponent2;
							reference = ref reference2;
							num4 = 0;
							goto IL_0703;
						case 1:
							{
								return ExprUtility.Multiply((-1691519837), (0));
							}
							IL_0703:
							pSkillId = num4;
							reference3 = ref reference;
							eventDispatcherComponent4 = eventDispatcherComponent;
							num2 = 0;
							continue;
						}
						break;
					}
					((NumericComponent)(numericComponent)).FleshTokenNumecic((ETokenType)((int)type));
					goto IL_06d7;
					IL_06d7:
					num2 = 4;
					goto IL_04e5;
					IL_041a:
					ePSkillType2 = ePSkillType3;
					num2 = 2;
					continue;
					IL_0136:
					num2 = 3;
					continue;
					IL_016f:
					if (numericComponent != null)
					{
						num2 = 7;
						continue;
					}
					num2 = 1;
					goto IL_04e5;
				}
				break;
			}
			TraceRt.E1((35918592), (num));
			goto IL_010c;
		}

		public unsafe static int GetCharacterTokenHold(this BuffViewComponent self, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_005e;
			IL_005e:
			num = 4;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			CToken cToken = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 4:
					unit = ((Entity)(self)).GetParent<Unit>();
					num = ((unit != null) ? 0 : 2);
					continue;
				case 0:
					cToken = ((ETokenType)((int)type)).GetTokenCfg((Entity)(unit));
					if (cToken != null)
					{
						num = 5;
						continue;
					}
					goto IL_0055;
				case 6:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					num = ((numericComponent == null) ? 3 : 9);
					continue;
				case 5:
					if (((CToken)(cToken)).IsCharacterSpecial)
					{
						num = 7;
						continue;
					}
					goto IL_0055;
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				case 7:
					if (!((CToken)(cToken)).IsTeamToken)
					{
						num = 6;
						continue;
					}
					goto IL_0055;
				case 9:
					{
						FP fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
						return ((FP*)((nint)(&fP)))->AsInt();
					}
					IL_0055:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((61862697));
			goto IL_005e;
		}

		public unsafe static int ForceClearCharacterToken(this BuffViewComponent self, ETokenType type, int num)
		{
			int num2;
			if (TraceRt.On)
			{
				num2 = 19;
				goto IL_000c;
			}
			goto IL_0196;
			IL_0196:
			num2 = 7;
			goto IL_000c;
			IL_000c:
			NumericComponent numericComponent = default;
			Unit unit = default;
			Scene scene2 = default;
			object obj4 = default;
			object obj = default;
			CToken cToken = default;
			int num4 = default;
			object obj3 = default;
			int num5 = default;
			while (true)
			{
				object obj5;
				FP fP;
				object obj2;
				switch (num2)
				{
				case 17:
					obj5 = null;
					goto IL_03a5;
				case 18:
					return 0;
				case 12:
				{
					((NumericComponent)(numericComponent)).FleshTokenNumecic((ETokenType)((int)type));
					Log.LogBattleInfo((BattleLogTag)(13), (((Unit)(unit)).Id), (ETokenType)((int)type));
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num2 = 17;
					}
					else
					{
						scene2 = scene;
						num2 = 13;
					}
					continue;
				}
				case 13:
					obj5 = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					goto IL_03a5;
				case 20:
				{
					object obj6 = obj4;
					if (obj6 == null)
					{
						obj = obj6;
						num2 = 0;
					}
					else
					{
						obj = obj6;
						num2 = 14;
					}
					continue;
				}
				case 8:
					if (num <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_031e;
					}
					num2 = 21;
					continue;
				case 15:
					cToken = ((ETokenType)((int)type)).GetTokenCfg((Entity)(unit));
					if (cToken != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_0296;
				case 3:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					num2 = ((numericComponent != null) ? 4 : 6);
					continue;
				case 4:
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
					num4 = ((FP*)((nint)(&fP)))->AsInt();
					if (num4 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num2 = 8;
						continue;
					}
					goto IL_031e;
				case 6:
					return 0;
				case 2:
					if (!((CToken)(cToken)).IsTeamToken)
					{
						num2 = 3;
						continue;
					}
					goto IL_0296;
				case 1:
					obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num2 = 5;
						continue;
					}
					goto IL_03c1;
				case 16:
					if (((CToken)(cToken)).IsCharacterSpecial)
					{
						num2 = 2;
						continue;
					}
					goto IL_0296;
				case 9:
					return 0;
				case 5:
					obj2 = ((Entity)(self)).RootDispatcher();
					goto IL_03c1;
				case 10:
					return ExprUtility.Multiply((-1691519837), (0));
				case 11:
					return 0;
				case 7:
					unit = ((Entity)(self)).GetParent<Unit>();
					num2 = ((unit == null) ? 9 : 15);
					continue;
				case 14:
					((EventDispatcherComponent)(obj)).FireEvent((new Evt_TokenNumChange
					{
						owner = unit,
						type = type,
						OwnerId = ((Unit)(unit)).LogicId,
						OwnerTeamId = ((Entity)(unit)).BelongTeamId()
					}));
					goto case 0;
				case 21:
				{
					((NumericComponent)(numericComponent)).ForceClearTokenHold((ENumericId)((int)((CToken)(cToken)).HoldNum), (num));
					int num3 = num4;
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
					num5 = num3 - ((FP*)((nint)(&fP)))->AsInt();
					num2 = ((num5 <= ExprUtility.Multiply((-1691519837), (0))) ? 10 : 12);
					continue;
				}
				case 0:
					{
						return num5;
					}
					IL_0296:
					num2 = 18;
					continue;
					IL_031e:
					num2 = 11;
					continue;
					IL_03c1:
					obj4 = obj2;
					num2 = 20;
					continue;
					IL_03a5:
					obj3 = obj5;
					num2 = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((49147849), (num));
			goto IL_0196;
		}

		public static void UseTokens(this BuffViewComponent self, EBoxType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0048;
			IL_0048:
			num = 1;
			goto IL_0009;
			IL_0009:
			BattleScriptComponent battleScriptComponent = default;
			CTokenTemplete cTokenTemplete = default;
			CostToken current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					battleScriptComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>();
					if (!((BattleScriptComponent)(battleScriptComponent)).IsReady())
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					cTokenTemplete = null;
					cTokenTemplete = ((BuffViewComponent)(self)).GetTokenDetail((EBoxType)((int)type));
					if (cTokenTemplete == null)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					BuffViewComponent buffViewComponent = ((Entity)(((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((Unit)(((Entity)(self)).GetParent<Unit>())))).GetCurMainMember())).GetComponent<BuffViewComponent>();
					List<CostToken>.Enumerator enumerator = ((CTokenTemplete)(cTokenTemplete)).CostTokens.GetEnumerator();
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
									num = ((!((CostToken)(current)).BEnemy) ? 2 : 3);
									continue;
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								case 2:
									((BuffViewComponent)(self)).ColliderUseToken((ETokenType)((int)((CostToken)(current)).Type));
									break;
								case 3:
									((BuffViewComponent)(buffViewComponent)).ColliderUseToken((ETokenType)((int)((CostToken)(current)).Type));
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
			}
			TraceRt.E0((215333239));
			goto IL_0048;
		}

		public static void ClearToken(this BuffViewComponent self, ETokenType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0046;
			IL_0046:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Entity)(self)).GetParent<Unit>() != null)
					{
						goto IL_003e;
					}
					return;
				case 0:
					Log.LogBattleInfo((BattleLogTag)(13), (((Unit)(((Entity)(self)).GetParent<Unit>())).Id), (ETokenType)((int)type));
					((BuffViewComponent)(self)).ChangeActiveTokenNum((ETokenType)((int)type), (0));
					return;
				}
				break;
				IL_003e:
				num = 0;
			}
			TraceRt.E0((253645886));
			goto IL_0046;
		}
	}
}
