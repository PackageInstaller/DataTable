namespace VGame.UniScript.Impl
{
	[Name("通用攻击开始", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("旋转校正\n切换机位\n攻击格挡闪避框\n判定攻击结果\n判定换人防御\n标记Counter区间", "https://iwiki.woa.com/p/4017298874#%E9%80%9A%E7%94%A8%E6%94%BB%E5%87%BB%E5%BC%80%E5%A7%8B")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("通用Clip")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_UniAttackBegin : EventClip, IMemoryPackable<CLIP_UniAttackBegin>, IMemoryPackFormatterRegister
	{
		public enum UnStopStage
		{
			Start,
			Mid,
			End,
			EndCanCounter
		}

		[Preserve]
		private sealed class CLIP_UniAttackBeginFormatter : MemoryPackFormatter<CLIP_UniAttackBegin>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UniAttackBegin value)
			{
				CLIP_UniAttackBegin.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_UniAttackBegin value)
			{
				CLIP_UniAttackBegin.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("dr")]
		[MemoryPackOrder(5)]
		public bool disableRotation;

		[fsSerializeAs("dc")]
		[MemoryPackOrder(11)]
		public bool disableCamera;

		[fsSerializeAs("dad")]
		[MemoryPackOrder(12)]
		public bool disableAutoSwitchNoraml;

		[fsSerializeAs("uad")]
		[MemoryPackOrder(2)]
		public bool unAvoidDamage;

		[fsSerializeAs("datk")]
		[MemoryPackOrder(1)]
		public bool disableAttackCollider;

		[fsSerializeAs("nds")]
		[MemoryPackOrder(8)]
		public bool noDmgSkill;

		[fsSerializeAs("bExitOnDodge")]
		[MemoryPackOrder(13)]
		public bool bExitOnDodge;

		[fsSerializeAs("cancelInputs_Dodge")]
		[MemoryPackOrder(14)]
		public List<CancelInput> cancelInputs_Dodge = new List<CancelInput>();

		[fsSerializeAs("bExitOnBlock")]
		[MemoryPackOrder(15)]
		public bool bExitOnBlock;

		[fsSerializeAs("cancelInputs_Block")]
		[MemoryPackOrder(16)]
		public List<CancelInput> cancelInputs_Block = new List<CancelInput>();

		[fsSerializeAs("bExitOnParry")]
		[MemoryPackOrder(17)]
		public bool bExitOnParry;

		[fsSerializeAs("cancelInputs_Parry")]
		[MemoryPackOrder(18)]
		public List<CancelInput> cancelInputs_Parry = new List<CancelInput>();

		[fsSerializeAs("us")]
		[MemoryPackOrder(3)]
		public bool unStopSkill;

		[fsSerializeAs("uss")]
		[MemoryPackOrder(4)]
		public UnStopStage unStopStage;

		[fsSerializeAs("ular")]
		[MemoryPackOrder(7)]
		public bool useLastAtkResult;

		[fsSerializeAs("ats")]
		[MemoryPackOrder(17)]
		public List<cfg.Perform.EActionTag> actionTags = new List<cfg.Perform.EActionTag>();

		[fsSerializeAs("dcd")]
		[MemoryPackOrder(6)]
		public bool disableChangeDef;

		[fsSerializeAs("cdf")]
		[MemoryPackOrder(9)]
		public int changeDefFrame = ExprUtility.Xor((-2121671537), (-2121671549));

		[fsSerializeAs("bfscd")]
		[MemoryPackOrder(10)]
		public bool bForceSuccessChangeDef;

		[fsSerializeAs("bForceChangeID")]
		[MemoryPackOrder(11)]
		public bool bForceChangeID;

		[fsSerializeAs("ChangeID")]
		[MemoryPackOrder(12)]
		public int ChangeID;

		[fsHideInInspector]
		public int triggerChangeDefTime;

		[fsHideInInspector]
		public int triggerChangeDefEndTime;

		[fsHideInInspector]
		public int setParryDodgeColliderTime;

		[fsHideInInspector]
		public int setAttackColliderTime;

		[fsHideInInspector]
		[fsSerializeAs("attackFrame")]
		[MemoryPackOrder(18)]
		public int attackFrame;

		[fsSerializeAs("atkFrames")]
		[MemoryPackOrder(19)]
		public List<int> atkFrames = new List<int>();

		[NonSerialized]
		public int firstAtkColliderTime;

		[NonSerialized]
		public int lastAtkColliderTime;

		[fsHideInInspector]
		public int counterAttackTime;

		[fsHideInInspector]
		public int counterAttackEndTime;

		public BattleScriptComponent bsComp;

		public TeamEntity team;

		public TeamEntity otherTeam;

		public SkillComponent skillComp;

		public List<Unit> changeDefs = new List<Unit>();

		[fsHideInInspector]
		public bool bpCounterAtk;

		[fsHideInInspector]
		public bool changeDefTriggered;

		[fsHideInInspector]
		public ColliderInfo parryCollider = new ColliderInfo
		{
			size = (TSVector.one) * ((FP)(1275490744 ^ 0x4C07F727))
		};

		[fsHideInInspector]
		public ColliderInfo dodgeCollider = new ColliderInfo
		{
			size = (TSVector.one) * ((FP)(1275490744 ^ 0x4C07F727))
		};

		[fsHideInInspector]
		public ColliderInfo attackCollider = new ColliderInfo
		{
			size = (TSVector.one) * ((FP)(1275490744 ^ 0x4C07F727))
		};

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 9;
					goto IL_000b;
				}
				goto IL_0177;
				IL_0177:
				num = 7;
				goto IL_000b;
				IL_000b:
				FP fP3 = default;
				CLIP_UniAttackBegin cLIP_UniAttackBegin = default;
				FP fP = default;
				while (true)
				{
					CLIP_UniAttackBegin cLIP_UniAttackBegin2;
					FP fP2;
					switch (num)
					{
					case 1:
						if (((FP)(ExprUtility.Add((changeDefFrame), (1)))) > (fP3))
						{
							num = 4;
							continue;
						}
						goto IL_01e9;
					case 6:
						cLIP_UniAttackBegin2 = cLIP_UniAttackBegin;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((492456629), (-359394257))));
						goto IL_0201;
					case 10:
						if (((CLIP_UniAttackBegin)(this)).HasChangeDef)
						{
							num = 1;
							continue;
						}
						goto IL_01e9;
					case 7:
						fP3 = (FP)(1);
						if (((CLIP_UniAttackBegin)(this)).HasCounter)
						{
							num = 0;
							continue;
						}
						goto IL_01de;
					case 0:
						fP3 = (FP)(5);
						goto IL_01de;
					case 2:
						fP3 = (FP)(7);
						goto IL_0079;
					case 4:
						fP3 = (FP)(changeDefFrame + (1));
						goto IL_01e9;
					case 5:
						if (((CLIP_UniAttackBegin)(this)).bHasDodgeAndBlock)
						{
							num = 2;
							continue;
						}
						goto IL_0079;
					case 8:
						cLIP_UniAttackBegin2 = this;
						fP2 = TSMath.Max((value), ((fP3) * (EngineTime.fixedDeltaTime_Orignal)));
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_UniAttackBegin = cLIP_UniAttackBegin2;
							num = 6;
							continue;
						}
						goto IL_0201;
					case 3:
						{
							cLIP_UniAttackBegin._length = fP;
							return;
						}
						IL_0201:
						fP = fP2;
						cLIP_UniAttackBegin = cLIP_UniAttackBegin2;
						num = 3;
						continue;
						IL_0079:
						num = 10;
						continue;
						IL_01de:
						num = 5;
						continue;
						IL_01e9:
						num = 8;
						continue;
					}
					break;
				}
				int num2 = 382507410;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0177;
			}
		}

		public bool bHasDodgeAndBlock
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (noDmgSkill ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 1:
						return (byte)(0) != 0;
					}
					num = (unAvoidDamage ? 1 : 0);
				}
			}
		}

		public bool bHasAtk
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (noDmgSkill ? 1 : 0) == 0;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((!disableAttackCollider) ? 1 : 0);
				}
			}
		}

		public bool HasCounter
		{
			get
			{
								goto __obf_state_2367_default;
				__obf_state_2367_1:
					return (noDmgSkill ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				__obf_state_2367_5:
					if (unStopStage != (UnStopStage)3)
					{
						goto IL_005a;
					}
					goto IL_009b;
				__obf_state_2367_default:
					if (!unAvoidDamage)
					{
						goto __obf_state_2367_3;
					}
					goto IL_005a;
				__obf_state_2367_3:
					if (unStopSkill)
					{
						goto __obf_state_2367_2;
					}
					goto IL_009b;
				__obf_state_2367_2:
					if (unStopSkill)
					{
						goto __obf_state_2367_5;
					}
					goto IL_005a;
				__obf_state_2367_4:
					{
						return (byte)(0) != 0;
					}
				IL_009b:
					goto __obf_state_2367_1;
				IL_005a:
					goto __obf_state_2367_4;


			}
		}

		public bool HasChangeDef
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_0008;
				}
				goto IL_00b8;
				IL_00b8:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 2:
						return changeDefFrame < ((ActionClip)(this)).endFrameIndex - ((ActionClip)(this)).startFrameIndex;
					case 3:
						if (!unAvoidDamage)
						{
							num = 1;
							continue;
						}
						goto IL_0028;
					case 1:
						if (!noDmgSkill)
						{
							num = 2;
							continue;
						}
						goto IL_0028;
					case 0:
						if (!disableChangeDef)
						{
							num = 3;
							continue;
						}
						goto IL_0028;
					case 5:
						{
							return (byte)(0) != 0;
						}
						IL_0028:
						num = 5;
						continue;
					}
					break;
				}
				TraceRt.E0((313151544));
				goto IL_00b8;
			}
		}

		public bool HasCamera
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						return (unStopSkill ? 1 : 0) == 0;
					case 0:
						if (unStopSkill)
						{
							num = 3;
							break;
						}
						goto IL_0054;
					case 3:
						if (unStopStage == UnStopStage.Start)
						{
							num = 5;
							break;
						}
						goto IL_0054;
					default:
						num = (disableCamera ? 2 : 0);
						break;
					case 5:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 2:
						{
							return (byte)(0) != 0;
						}
						IL_0054:
						num = 4;
						break;
					}
				}
			}
		}

		public int atkRangeMin
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_000b;
				}
				goto IL_0125;
				IL_0125:
				num = 4;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						num2 = TSMath.Max((((ActionClip)(this)).startFrameIndex + 6), (num2));
						goto IL_0146;
					case 4:
						num2 = ((ActionClip)(this)).startFrameIndex;
						if (((CLIP_UniAttackBegin)(this)).HasChangeDef)
						{
							num = 2;
							continue;
						}
						goto IL_013b;
					case 2:
						num2 = TSMath.Max((((ActionClip)(this)).startFrameIndex + changeDefFrame), (num2));
						goto IL_013b;
					case 3:
						num2 = TSMath.Max((((ActionClip)(this)).startFrameIndex + (4)), (num2));
						goto IL_0146;
					case 6:
						num = ((!((CLIP_UniAttackBegin)(this)).bHasDodgeAndBlock) ? 1 : 0);
						continue;
					case 1:
						{
							if (((CLIP_UniAttackBegin)(this)).HasCounter)
							{
								num = 3;
								continue;
							}
							goto IL_0146;
						}
						IL_0146:
						return num2;
						IL_013b:
						num = 6;
						continue;
					}
					break;
				}
				TraceRt.E0((73033390));
				goto IL_0125;
			}
		}

		public int atkRangeMax
		{
			get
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
					return ((ActionClip)(this)).endFrameIndex - ExprUtility.Xor((-2097817526), (-2097817525));
				}
				TraceRt.E0((230935420));
				goto IL_0029;
			}
		}

		private void GetEffectiveAtkRange(out int min, out int max)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0069;
			IL_0069:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					max = Math.Max(((ActionClip)(this)).startFrameIndex, max);
					min = max;
					return;
				case 1:
					min = ((CLIP_UniAttackBegin)(this)).atkRangeMin;
					max = ((CLIP_UniAttackBegin)(this)).atkRangeMax;
					if (max < min)
					{
						goto IL_0061;
					}
					return;
				}
				break;
				IL_0061:
				num = 0;
			}
			TraceRt.E0((ExprUtility.Xor((-683542625), (-805375773))));
			goto IL_0069;
		}

		public unsafe void InitConstFrame()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_080e;
			IL_080e:
			num = 18;
			goto IL_000c;
			IL_000c:
			CLIP_UniAttackBegin cLIP_UniAttackBegin24 = default;
			int num28 = default;
			int num33 = default;
			int num34 = default;
			int num20 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin16 = default;
			int num18 = default;
			int num4 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin3 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin32 = default;
			int num40 = default;
			int num25 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin21 = default;
			int num14 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin10 = default;
			int num9 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin7 = default;
			List<int> list2 = default;
			int num13 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin14 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin8 = default;
			int num7 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin = default;
			int num2 = default;
			List<int> list6 = default;
			int num36 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin22 = default;
			int num26 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin26 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin28 = default;
			int num30 = default;
			int num47 = default;
			int num41 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin33 = default;
			int num11 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin12 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin5 = default;
			int num6 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin35 = default;
			int num43 = default;
			int num21 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin17 = default;
			List<int> list3 = default;
			int num15 = default;
			int num16 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin19 = default;
			int num23 = default;
			int num17 = default;
			while (true)
			{
				CLIP_UniAttackBegin cLIP_UniAttackBegin23;
				int num27;
				CLIP_UniAttackBegin cLIP_UniAttackBegin15;
				int num19;
				CLIP_UniAttackBegin cLIP_UniAttackBegin2;
				int num3;
				CLIP_UniAttackBegin cLIP_UniAttackBegin20;
				int num24;
				CLIP_UniAttackBegin cLIP_UniAttackBegin13;
				int num12;
				CLIP_UniAttackBegin cLIP_UniAttackBegin9;
				int num8;
				CLIP_UniAttackBegin cLIP_UniAttackBegin30;
				int num38;
				CLIP_UniAttackBegin cLIP_UniAttackBegin6;
				List<int> list;
				CLIP_UniAttackBegin cLIP_UniAttackBegin29;
				int num37;
				List<int> list5;
				int num35;
				CLIP_UniAttackBegin cLIP_UniAttackBegin38;
				int num46;
				CLIP_UniAttackBegin cLIP_UniAttackBegin37;
				int num45;
				CLIP_UniAttackBegin cLIP_UniAttackBegin11;
				int num10;
				CLIP_UniAttackBegin cLIP_UniAttackBegin25;
				CLIP_UniAttackBegin cLIP_UniAttackBegin27;
				int num29;
				CLIP_UniAttackBegin cLIP_UniAttackBegin34;
				int num42;
				CLIP_UniAttackBegin cLIP_UniAttackBegin31;
				int num39;
				CLIP_UniAttackBegin cLIP_UniAttackBegin36;
				int num44;
				List<int> list4;
				int num31;
				int num32;
				CLIP_UniAttackBegin cLIP_UniAttackBegin18;
				int num22;
				CLIP_UniAttackBegin cLIP_UniAttackBegin4;
				int num5;
				switch (num)
				{
				case 57:
					cLIP_UniAttackBegin23 = cLIP_UniAttackBegin24;
					num27 = TraceRt.WI((num28), (533892832));
					goto IL_0bb0;
				case 39:
					cLIP_UniAttackBegin15 = this;
					num19 = (int)Math.Clamp((long)((ActionClip)(this)).startFrameIndex + (long)attackFrame, num33, num34);
					if (TraceRt.On)
					{
						num20 = num19;
						cLIP_UniAttackBegin16 = cLIP_UniAttackBegin15;
						num = 37;
						continue;
					}
					goto IL_0a8c;
				case 23:
					cLIP_UniAttackBegin2 = this;
					num3 = num18;
					if (TraceRt.On)
					{
						num4 = num3;
						cLIP_UniAttackBegin3 = cLIP_UniAttackBegin2;
						num = 6;
						continue;
					}
					goto IL_0a6c;
				case 38:
					cLIP_UniAttackBegin32.firstAtkColliderTime = num40;
					cLIP_UniAttackBegin20 = this;
					num24 = firstAtkColliderTime;
					if (TraceRt.On)
					{
						num25 = num24;
						cLIP_UniAttackBegin21 = cLIP_UniAttackBegin20;
						num = 40;
						continue;
					}
					goto IL_09c8;
				case 8:
					num18 = ((ActionClip)(this)).startFrameIndex + atkFrames[num14];
					if (num18 < firstAtkColliderTime)
					{
						num = 13;
						continue;
					}
					goto IL_0777;
				case 14:
					cLIP_UniAttackBegin10.counterAttackTime = num9;
					cLIP_UniAttackBegin23 = this;
					num27 = lastAtkColliderTime;
					if (TraceRt.On)
					{
						num28 = num27;
						cLIP_UniAttackBegin24 = cLIP_UniAttackBegin23;
						num = 57;
						continue;
					}
					goto IL_0bb0;
				case 9:
					cLIP_UniAttackBegin7.atkFrames = list2;
					goto IL_076b;
				case 13:
					cLIP_UniAttackBegin13 = this;
					num12 = num18;
					if (TraceRt.On)
					{
						num13 = num12;
						cLIP_UniAttackBegin14 = cLIP_UniAttackBegin13;
						num = 24;
						continue;
					}
					goto IL_0a4c;
				case 11:
					cLIP_UniAttackBegin3.lastAtkColliderTime = num4;
					goto IL_02fe;
				case 47:
					if (atkFrames != null)
					{
						num = 56;
						continue;
					}
					goto IL_070f;
				case 30:
					cLIP_UniAttackBegin8.triggerChangeDefEndTime = num7;
					cLIP_UniAttackBegin9 = this;
					num8 = ExprUtility.Subtract((lastAtkColliderTime), (ExprUtility.Add((2018297415), (-2018297411))));
					if (TraceRt.On)
					{
						num9 = num8;
						cLIP_UniAttackBegin10 = cLIP_UniAttackBegin9;
						num = 33;
						continue;
					}
					goto IL_0b90;
				case 17:
					cLIP_UniAttackBegin30 = cLIP_UniAttackBegin8;
					num38 = TraceRt.WI((num7), (289223438));
					goto IL_0b70;
				case 42:
					cLIP_UniAttackBegin6 = this;
					list = new List<int>();
					if (TraceRt.On)
					{
						list2 = list;
						cLIP_UniAttackBegin7 = cLIP_UniAttackBegin6;
						num = 31;
						continue;
					}
					goto IL_0968;
				case 19:
					cLIP_UniAttackBegin29 = cLIP_UniAttackBegin;
					num37 = TraceRt.WI((num2), (183161963));
					goto IL_0bd0;
				case 58:
					list5 = list6;
					num35 = num36;
					TraceRt.WS((412549887));
					goto IL_0988;
				case 2:
					cLIP_UniAttackBegin38 = cLIP_UniAttackBegin22;
					num46 = TraceRt.WI((num26), (525016789));
					goto IL_0a2c;
				case 49:
					cLIP_UniAttackBegin37 = cLIP_UniAttackBegin26;
					cLIP_UniAttackBegin28.lastAtkColliderTime = num30;
					num45 = num47;
					if (TraceRt.On)
					{
						num41 = num45;
						cLIP_UniAttackBegin33 = cLIP_UniAttackBegin37;
						num = 7;
						continue;
					}
					goto IL_0af0;
				case 27:
					cLIP_UniAttackBegin16.setAttackColliderTime = num20;
					cLIP_UniAttackBegin11 = this;
					num10 = ExprUtility.Subtract((setAttackColliderTime), (((ActionClip)(this)).startFrameIndex));
					if (TraceRt.On)
					{
						num11 = num10;
						cLIP_UniAttackBegin12 = cLIP_UniAttackBegin11;
						num = 32;
						continue;
					}
					goto IL_0aac;
				case 29:
					if (atkFrames == null)
					{
						num = 42;
						continue;
					}
					goto IL_076b;
				case 35:
					cLIP_UniAttackBegin12.attackFrame = num11;
					cLIP_UniAttackBegin25 = this;
					cLIP_UniAttackBegin27 = this;
					num29 = (num47 = setAttackColliderTime);
					if (TraceRt.On)
					{
						num30 = num29;
						cLIP_UniAttackBegin28 = cLIP_UniAttackBegin27;
						cLIP_UniAttackBegin26 = cLIP_UniAttackBegin25;
						num = 22;
						continue;
					}
					goto IL_0ace;
				case 18:
					((CLIP_UniAttackBegin)(this)).GetEffectiveAtkRange(out num33, out num34);
					num = ((!((CLIP_UniAttackBegin)(this)).bHasAtk) ? 39 : 47);
					continue;
				case 36:
					cLIP_UniAttackBegin5.firstAtkColliderTime = num6;
					cLIP_UniAttackBegin38 = this;
					num46 = firstAtkColliderTime;
					if (TraceRt.On)
					{
						num26 = num46;
						cLIP_UniAttackBegin22 = cLIP_UniAttackBegin38;
						num = 2;
						continue;
					}
					goto IL_0a2c;
				case 4:
					cLIP_UniAttackBegin34 = cLIP_UniAttackBegin35;
					num42 = TraceRt.WI((num43), (160157606));
					goto IL_0b10;
				case 7:
					cLIP_UniAttackBegin37 = cLIP_UniAttackBegin33;
					num45 = TraceRt.WI((num41), (ExprUtility.Multiply((33410537), (49600614))));
					goto IL_0af0;
				case 45:
					list6.Add(num36);
					cLIP_UniAttackBegin31 = this;
					num39 = ((ActionClip)(this)).startFrameIndex + atkFrames[ExprUtility.Multiply((-1691519837), (0))];
					if (TraceRt.On)
					{
						num40 = num39;
						cLIP_UniAttackBegin32 = cLIP_UniAttackBegin31;
						num = 34;
						continue;
					}
					goto IL_09a8;
				case 56:
					if (atkFrames.Count != 0)
					{
						goto IL_0222;
					}
					goto IL_070f;
				case 46:
					cLIP_UniAttackBegin35.setAttackColliderTime = num43;
					cLIP_UniAttackBegin36 = this;
					num44 = Math.Min(changeDefFrame, ExprUtility.Subtract((firstAtkColliderTime), (((ActionClip)(this)).startFrameIndex)));
					if (TraceRt.On)
					{
						num21 = num44;
						cLIP_UniAttackBegin17 = cLIP_UniAttackBegin36;
						num = 28;
						continue;
					}
					goto IL_0b30;
				case 28:
					cLIP_UniAttackBegin36 = cLIP_UniAttackBegin17;
					num44 = TraceRt.WI((num21), (285336597));
					goto IL_0b30;
				case 52:
					cLIP_UniAttackBegin14.firstAtkColliderTime = num13;
					goto IL_0777;
				case 43:
					cLIP_UniAttackBegin34 = this;
					num42 = firstAtkColliderTime;
					if (TraceRt.On)
					{
						num43 = num42;
						cLIP_UniAttackBegin35 = cLIP_UniAttackBegin34;
						num = 4;
						continue;
					}
					goto IL_0b10;
				case 53:
					cLIP_UniAttackBegin33.firstAtkColliderTime = num41;
					goto IL_02f2;
				case 34:
					cLIP_UniAttackBegin31 = cLIP_UniAttackBegin32;
					num39 = TraceRt.WI((num40), (487152790));
					goto IL_09a8;
				case 12:
					list4 = list3;
					num31 = num15;
					num32 = num16;
					TraceRt.WS((ExprUtility.Add((2202341), (97306765))));
					goto IL_09ea;
				case 51:
					cLIP_UniAttackBegin18 = cLIP_UniAttackBegin19;
					num22 = TraceRt.WI((num23), (274004046));
					goto IL_0b50;
				case 48:
					if (num14 < atkFrames.Count)
					{
						num = 8;
						continue;
					}
					goto IL_02f2;
				case 33:
					cLIP_UniAttackBegin9 = cLIP_UniAttackBegin10;
					num8 = TraceRt.WI((num9), (424459016));
					goto IL_0b90;
				case 1:
					cLIP_UniAttackBegin19.triggerChangeDefTime = num23;
					cLIP_UniAttackBegin30 = this;
					num38 = triggerChangeDefTime + (1);
					if (TraceRt.On)
					{
						num7 = num38;
						cLIP_UniAttackBegin8 = cLIP_UniAttackBegin30;
						num = 17;
						continue;
					}
					goto IL_0b70;
				case 15:
					cLIP_UniAttackBegin24.counterAttackEndTime = num28;
					cLIP_UniAttackBegin29 = this;
					num37 = firstAtkColliderTime - 6;
					if (TraceRt.On)
					{
						num2 = num37;
						cLIP_UniAttackBegin = cLIP_UniAttackBegin29;
						num = 19;
						continue;
					}
					goto IL_0bd0;
				case 26:
					list5 = atkFrames;
					num35 = ExprUtility.Subtract(((int)Math.Clamp((long)((ActionClip)(this)).startFrameIndex + (long)attackFrame, num33, num34)), (((ActionClip)(this)).startFrameIndex));
					if (TraceRt.On)
					{
						num36 = num35;
						list6 = list5;
						num = 58;
						continue;
					}
					goto IL_0988;
				case 50:
					list4 = atkFrames;
					num31 = num17;
					num32 = (int)Math.Clamp((long)((ActionClip)(this)).startFrameIndex + (long)atkFrames[num17], num33, num34) - ((ActionClip)(this)).startFrameIndex;
					if (TraceRt.On)
					{
						num16 = num32;
						num15 = num31;
						list3 = list4;
						num = 12;
						continue;
					}
					goto IL_09ea;
				case 22:
					cLIP_UniAttackBegin25 = cLIP_UniAttackBegin26;
					cLIP_UniAttackBegin27 = cLIP_UniAttackBegin28;
					num29 = TraceRt.WI((num30), (1628951583 ^ 0x7251CEE3));
					goto IL_0ace;
				case 5:
					cLIP_UniAttackBegin21.lastAtkColliderTime = num25;
					goto IL_0222;
				case 16:
					num = ((num17 < ExprUtility.Multiply((-1691519837), (0))) ? 10 : 50);
					continue;
				case 54:
					cLIP_UniAttackBegin22.lastAtkColliderTime = num26;
					num14 = 1;
					goto IL_0624;
				case 40:
					cLIP_UniAttackBegin20 = cLIP_UniAttackBegin21;
					num24 = TraceRt.WI((num25), (ExprUtility.Xor((182442394), (472113963))));
					goto IL_09c8;
				case 0:
					cLIP_UniAttackBegin17.changeDefFrame = num21;
					cLIP_UniAttackBegin18 = this;
					num22 = firstAtkColliderTime - changeDefFrame;
					if (TraceRt.On)
					{
						num23 = num22;
						cLIP_UniAttackBegin19 = cLIP_UniAttackBegin18;
						num = 51;
						continue;
					}
					goto IL_0b50;
				case 55:
					num17 = atkFrames.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_06e3;
				case 37:
					cLIP_UniAttackBegin15 = cLIP_UniAttackBegin16;
					num19 = TraceRt.WI((num20), (166883664));
					goto IL_0a8c;
				case 44:
					if (num18 > lastAtkColliderTime)
					{
						num = 23;
						continue;
					}
					goto IL_02fe;
				case 20:
					list3[num15] = num16;
					num17 = ExprUtility.Subtract((num17), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_06e3;
				case 21:
					num14 += 1;
					goto IL_0624;
				case 24:
					cLIP_UniAttackBegin13 = cLIP_UniAttackBegin14;
					num12 = TraceRt.WI((num13), (473472601));
					goto IL_0a4c;
				case 32:
					cLIP_UniAttackBegin11 = cLIP_UniAttackBegin12;
					num10 = TraceRt.WI((num11), (392892889));
					goto IL_0aac;
				case 10:
					cLIP_UniAttackBegin4 = this;
					num5 = ExprUtility.Add((((ActionClip)(this)).startFrameIndex), (atkFrames[0]));
					if (TraceRt.On)
					{
						num6 = num5;
						cLIP_UniAttackBegin5 = cLIP_UniAttackBegin4;
						num = 41;
						continue;
					}
					goto IL_0a0c;
				case 31:
					cLIP_UniAttackBegin6 = cLIP_UniAttackBegin7;
					list = list2;
					TraceRt.WO((list), (0x64DC802 ^ 131245307));
					goto IL_0968;
				case 41:
					cLIP_UniAttackBegin4 = cLIP_UniAttackBegin5;
					num5 = TraceRt.WI((num6), (381184880));
					goto IL_0a0c;
				case 6:
					cLIP_UniAttackBegin2 = cLIP_UniAttackBegin3;
					num3 = TraceRt.WI((num4), (507118701));
					goto IL_0a6c;
				case 25:
					{
						cLIP_UniAttackBegin.setParryDodgeColliderTime = num2;
						return;
					}
					IL_0a0c:
					num6 = num5;
					cLIP_UniAttackBegin5 = cLIP_UniAttackBegin4;
					num = 36;
					continue;
					IL_06e3:
					num = 16;
					continue;
					IL_0b90:
					num9 = num8;
					cLIP_UniAttackBegin10 = cLIP_UniAttackBegin9;
					num = 14;
					continue;
					IL_0624:
					num = 48;
					continue;
					IL_070f:
					num = 29;
					continue;
					IL_02fe:
					num = 21;
					continue;
					IL_0a6c:
					num4 = num3;
					cLIP_UniAttackBegin3 = cLIP_UniAttackBegin2;
					num = 11;
					continue;
					IL_0b50:
					num23 = num22;
					cLIP_UniAttackBegin19 = cLIP_UniAttackBegin18;
					num = 1;
					continue;
					IL_09ea:
					num16 = num32;
					num15 = num31;
					list3 = list4;
					num = 20;
					continue;
					IL_02f2:
					num = 43;
					continue;
					IL_0a4c:
					num13 = num12;
					cLIP_UniAttackBegin14 = cLIP_UniAttackBegin13;
					num = 52;
					continue;
					IL_0b30:
					num21 = num44;
					cLIP_UniAttackBegin17 = cLIP_UniAttackBegin36;
					num = 0;
					continue;
					IL_0222:
					num = 55;
					continue;
					IL_076b:
					num = 26;
					continue;
					IL_09a8:
					num40 = num39;
					cLIP_UniAttackBegin32 = cLIP_UniAttackBegin31;
					num = 38;
					continue;
					IL_0b10:
					num43 = num42;
					cLIP_UniAttackBegin35 = cLIP_UniAttackBegin34;
					num = 46;
					continue;
					IL_0bb0:
					num28 = num27;
					cLIP_UniAttackBegin24 = cLIP_UniAttackBegin23;
					num = 15;
					continue;
					IL_0ace:
					num30 = num29;
					cLIP_UniAttackBegin28 = cLIP_UniAttackBegin27;
					cLIP_UniAttackBegin26 = cLIP_UniAttackBegin25;
					num = 49;
					continue;
					IL_0777:
					num = 44;
					continue;
					IL_0aac:
					num11 = num10;
					cLIP_UniAttackBegin12 = cLIP_UniAttackBegin11;
					num = 35;
					continue;
					IL_0a8c:
					num20 = num19;
					cLIP_UniAttackBegin16 = cLIP_UniAttackBegin15;
					num = 27;
					continue;
					IL_0af0:
					num41 = num45;
					cLIP_UniAttackBegin33 = cLIP_UniAttackBegin37;
					num = 53;
					continue;
					IL_0a2c:
					num26 = num46;
					cLIP_UniAttackBegin22 = cLIP_UniAttackBegin38;
					num = 54;
					continue;
					IL_0988:
					num36 = num35;
					list6 = list5;
					num = 45;
					continue;
					IL_0bd0:
					num2 = num37;
					cLIP_UniAttackBegin = cLIP_UniAttackBegin29;
					num = 25;
					continue;
					IL_09c8:
					num25 = num24;
					cLIP_UniAttackBegin21 = cLIP_UniAttackBegin20;
					num = 5;
					continue;
					IL_0968:
					list2 = list;
					cLIP_UniAttackBegin7 = cLIP_UniAttackBegin6;
					num = 9;
					continue;
					IL_0b70:
					num7 = num38;
					cLIP_UniAttackBegin8 = cLIP_UniAttackBegin30;
					num = 30;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1529450247), (686860278))));
			goto IL_080e;
		}

		public void NormalizeAttackFrames()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_013e;
			IL_013e:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<int> list3 = default;
			int num7 = default;
			int num8 = default;
			int num9 = default;
			int num6 = default;
			int num3 = default;
			int num2 = default;
			List<int> list = default;
			List<int> list4 = default;
			while (true)
			{
				List<int> list2;
				int num4;
				int num5;
				List<int> list5;
				List<int> list6;
				int num10;
				int num11;
				switch (num)
				{
				case 6:
					list3[num7] = num8;
					goto IL_00de;
				case 1:
					if (atkFrames[num9] == atkFrames[num6 - ExprUtility.Xor((-2097817526), (-2097817525))])
					{
						goto IL_00de;
					}
					goto IL_01fb;
				case 4:
					list2 = atkFrames;
					num4 = num6;
					num5 = atkFrames.Count - num6;
					if (TraceRt.On)
					{
						num3 = num5;
						num2 = num4;
						list = list2;
						num = 14;
						continue;
					}
					goto IL_02f1;
				case 5:
					list5 = atkFrames;
					if (TraceRt.On)
					{
						list4 = list5;
						num = 9;
						continue;
					}
					goto IL_02b2;
				case 12:
					num9 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00e9;
				case 10:
					if (atkFrames == null)
					{
						return;
					}
					num = 5;
					continue;
				case 16:
					list4.Sort();
					num6 = ExprUtility.Multiply((-1691519837), (0));
					num9 = 0;
					goto IL_00e9;
				case 2:
					list6 = list3;
					num10 = num7;
					num11 = num8;
					TraceRt.WS((221268865));
					goto IL_02cf;
				case 0:
					list6 = atkFrames;
					num10 = num6;
					num6 = num10 + (1);
					num11 = atkFrames[num9];
					if (TraceRt.On)
					{
						num8 = num11;
						num7 = num10;
						list3 = list6;
						num = 2;
						continue;
					}
					goto IL_02cf;
				case 3:
					if (((CLIP_UniAttackBegin)(this)).bHasAtk)
					{
						num = 10;
						continue;
					}
					return;
				case 13:
					num = ((num9 < atkFrames.Count) ? 11 : 8);
					continue;
				case 9:
					list5 = list4;
					TraceRt.WS((494147381));
					goto IL_02b2;
				case 11:
					if (num6 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					goto IL_01fb;
				case 8:
					if (num6 < atkFrames.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 14:
					list2 = list;
					num4 = num2;
					num5 = num3;
					TraceRt.WS((ExprUtility.Multiply((-1010507485), (-24448384))));
					goto IL_02f1;
				case 15:
					{
						list.RemoveRange(num2, num3);
						return;
					}
					IL_02b2:
					list4 = list5;
					num = 16;
					continue;
					IL_00de:
					num = 12;
					continue;
					IL_02f1:
					num3 = num5;
					num2 = num4;
					list = list2;
					num = 15;
					continue;
					IL_02cf:
					num8 = num11;
					num7 = num10;
					list3 = list6;
					num = 6;
					continue;
					IL_01fb:
					num = 0;
					continue;
					IL_00e9:
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((310650035));
			goto IL_013e;
		}

		public bool IsAttackColliderFrame(int frame)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00fa;
				case 5:
					num = ((ExprUtility.Add((((ActionClip)(this)).startFrameIndex), (atkFrames[num2])) == frame) ? 4 : 1);
					break;
				default:
					if (((CLIP_UniAttackBegin)(this)).bHasAtk)
					{
						num = 6;
						break;
					}
					goto IL_00d9;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fa;
				case 6:
					if (atkFrames != null)
					{
						num = 8;
						break;
					}
					goto IL_00d9;
				case 7:
					num = ((num2 >= atkFrames.Count) ? 0 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00d9:
					num = 2;
					break;
					IL_00fa:
					num = 7;
					break;
				}
			}
		}

		public bool IsAttackFrameTime(int frame)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((CLIP_UniAttackBegin)(this)).bHasAtk) ? 3 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					num = ((!noDmgSkill) ? 4 : 2);
					break;
				case 3:
					return frame == setAttackColliderTime;
				case 0:
					return ((CLIP_UniAttackBegin)(this)).IsAttackColliderFrame((frame));
				}
			}
		}

		public bool IsFirstAttackColliderFrame(int frame)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return frame == firstAtkColliderTime;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!noDmgSkill) ? 2 : 0);
			}
		}

		private unsafe int CreateAtkFrame()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_00bc;
			IL_00bc:
			num = 4;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			int num5 = default;
			int num6 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 > num5)
					{
						num = 5;
						continue;
					}
					goto IL_010b;
				case 0:
					num2 = num6;
					goto IL_00e8;
				case 4:
					((CLIP_UniAttackBegin)(this)).InitConstFrame();
					((CLIP_UniAttackBegin)(this)).GetEffectiveAtkRange(out num3, out num4);
					num5 = num3 - ((ActionClip)(this)).startFrameIndex;
					num6 = num4 - ((ActionClip)(this)).startFrameIndex;
					if (num6 < num5)
					{
						num6 = num5;
					}
					num = 0;
					continue;
				case 2:
					num2 -= 1;
					goto IL_00e8;
				case 5:
					{
						if (((CLIP_UniAttackBegin)(this)).IsRelativeAtkUsed((num2)))
						{
							num = 2;
							continue;
						}
						goto IL_010b;
					}
					IL_00e8:
					num = 3;
					continue;
					IL_010b:
					return num2;
				}
				break;
			}
			TraceRt.E0((286915157));
			goto IL_00bc;
		}

		private bool IsRelativeAtkUsed(int relative)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = 0;
					goto IL_004f;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004f;
				case 1:
					num = ((num2 < atkFrames.Count) ? 3 : 0);
					break;
				case 3:
					num = ((atkFrames[num2] == relative) ? 2 : 6);
					break;
				default:
					num = ((atkFrames == null) ? 4 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_004f:
					num = 1;
					break;
				}
			}
		}

		private unsafe void AddAtkFrameAt(int relative)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0043;
			IL_0043:
			num = 6;
			goto IL_0009;
			IL_0009:
			int num6 = default;
			int num7 = default;
			List<int> list = default;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin = default;
			List<int> list3 = default;
			while (true)
			{
				List<int> list2;
				int num3;
				CLIP_UniAttackBegin cLIP_UniAttackBegin2;
				List<int> list4;
				switch (num)
				{
				case 7:
					relative = Math.Clamp(relative, num6, num7);
					if (((CLIP_UniAttackBegin)(this)).IsRelativeAtkUsed((relative)))
					{
						return;
					}
					num = 8;
					continue;
				case 4:
					list2 = list;
					num3 = num2;
					TraceRt.WS((233016450));
					goto IL_019a;
				case 6:
					((CLIP_UniAttackBegin)(this)).InitConstFrame();
					if (atkFrames == null)
					{
						num = 5;
						continue;
					}
					goto IL_004c;
				case 0:
					((CLIP_UniAttackBegin)(this)).GetEffectiveAtkRange(out num4, out num5);
					num6 = num4 - ((ActionClip)(this)).startFrameIndex;
					num7 = num5 - ((ActionClip)(this)).startFrameIndex;
					if (num7 < num6)
					{
						return;
					}
					num = 7;
					continue;
				case 9:
					cLIP_UniAttackBegin2 = cLIP_UniAttackBegin;
					list4 = list3;
					TraceRt.WO((list4), (45125612));
					goto IL_017a;
				case 5:
					cLIP_UniAttackBegin2 = this;
					list4 = new List<int>();
					if (TraceRt.On)
					{
						list3 = list4;
						cLIP_UniAttackBegin = cLIP_UniAttackBegin2;
						num = 9;
						continue;
					}
					goto IL_017a;
				case 1:
					cLIP_UniAttackBegin.atkFrames = list3;
					goto IL_004c;
				case 8:
					list2 = atkFrames;
					num3 = relative;
					if (TraceRt.On)
					{
						num2 = num3;
						list = list2;
						num = 4;
						continue;
					}
					goto IL_019a;
				case 3:
					{
						list.Add(num2);
						((CLIP_UniAttackBegin)(this)).NormalizeAttackFrames();
						((CLIP_UniAttackBegin)(this)).InitConstFrame();
						return;
					}
					IL_004c:
					num = 0;
					continue;
					IL_017a:
					list3 = list4;
					cLIP_UniAttackBegin = cLIP_UniAttackBegin2;
					num = 1;
					continue;
					IL_019a:
					num2 = num3;
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((112055250), (relative));
			goto IL_0043;
		}

		static CLIP_UniAttackBegin()
		{
			CLIP_UniAttackBegin.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2368_default;
			__obf_state_2368_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2368_7;
				}
				return;
			__obf_state_2368_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UniAttackBegin.UnStopStage>)(new UnmanagedFormatter<UnStopStage>()));
				goto IL_00df;
			__obf_state_2368_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UniAttackBegin.UnStopStage>())
				{
					goto __obf_state_2368_2;
				}
				goto IL_00df;
			__obf_state_2368_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.Perform.EActionTag>>)(new ListFormatter<cfg.Perform.EActionTag>()));
				goto IL_009d;
			__obf_state_2368_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CancelInput>>())
				{
					goto __obf_state_2368_11;
				}
				goto IL_00d4;
			__obf_state_2368_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UniAttackBegin>())
				{
					goto __obf_state_2368_6;
				}
				goto IL_01a8;
			__obf_state_2368_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UniAttackBegin[]>())
				{
					goto __obf_state_2368_13;
				}
				goto IL_00b3;
			__obf_state_2368_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.Perform.EActionTag>>())
				{
					goto __obf_state_2368_12;
				}
				goto IL_009d;
			__obf_state_2368_8:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EActionTag>())
				{
					goto __obf_state_2368_5;
				}
				goto IL_01b3;
			__obf_state_2368_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2368_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UniAttackBegin[]>)(new ArrayFormatter<CLIP_UniAttackBegin>()));
				goto IL_00b3;
			__obf_state_2368_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CancelInput>>)(new ListFormatter<CancelInput>()));
				goto IL_00d4;
			__obf_state_2368_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EActionTag>)(new UnmanagedFormatter<cfg.Perform.EActionTag>()));
				goto IL_01b3;
			__obf_state_2368_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UniAttackBegin>)(new CLIP_UniAttackBeginFormatter()));
					goto IL_01a8;
				}
			IL_009d:
				goto __obf_state_2368_8;
			IL_01b3:
				goto __obf_state_2368_4;
			IL_00b3:
				goto __obf_state_2368_0;
			IL_01a8:
				goto __obf_state_2368_1;
			IL_00df:
				goto __obf_state_2368_9;
			IL_00d4:
				goto __obf_state_2368_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UniAttackBegin? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (31) : (31));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid, in value.disableAttackCollider, in value.unAvoidDamage, in value.unStopSkill, in value.unStopStage, in value.disableRotation, in value.disableChangeDef, in value.useLastAtkResult, in value.noDmgSkill, in value.changeDefFrame, in value.bForceSuccessChangeDef, in value.disableCamera, in value.bForceChangeID, in value.disableAutoSwitchNoraml, in value.ChangeID);
			writer.WriteUnmanaged(in value.bExitOnDodge);
			ListFormatter.SerializePackable(ref writer, value.cancelInputs_Dodge);
			writer.WriteUnmanaged(in value.bExitOnBlock);
			ListFormatter.SerializePackable(ref writer, value.cancelInputs_Block);
			writer.WriteUnmanaged(in value.bExitOnParry);
			writer.WriteValue(in value.actionTags);
			ListFormatter.SerializePackable(ref writer, value.cancelInputs_Parry);
			writer.WriteUnmanaged(in value.attackFrame);
			writer.WriteValue(in value.atkFrames);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_UniAttackBegin? value)
		{
			int num = 48;
			List<int> list = default;
			List<CancelInput> list5 = default;
			byte b = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			bool once = default;
			FP fP2 = default;
			int uid = default;
			bool flag3 = default;
			bool flag4 = default;
			bool flag5 = default;
			UnStopStage unStopStage = default;
			bool flag = default;
			bool flag6 = default;
			bool flag7 = default;
			bool flag8 = default;
			int num2 = default;
			bool flag9 = default;
			bool flag2 = default;
			bool flag10 = default;
			bool flag11 = default;
			int changeID = default;
			bool flag12 = default;
			List<CancelInput> list2 = default;
			bool flag13 = default;
			List<CancelInput> list3 = default;
			bool flag14 = default;
			List<cfg.Perform.EActionTag> list4 = default;
			int num3 = default;
			string text = default;
			string text2 = default;
			byte b2 = default;
			int num5 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 193:
					value.atkFrames = list;
					return;
				case 64:
					ListFormatter.DeserializePackable(ref reader, ref list5);
					if (b != ExprUtility.Xor((886044102), (886044123)))
					{
						num = 190;
						break;
					}
					goto IL_14d4;
				case 194:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					flag3 = value.disableAttackCollider;
					flag4 = value.unAvoidDamage;
					flag5 = value.unStopSkill;
					unStopStage = value.unStopStage;
					flag = value.disableRotation;
					flag6 = value.disableChangeDef;
					flag7 = value.useLastAtkResult;
					flag8 = value.noDmgSkill;
					num2 = value.changeDefFrame;
					flag9 = value.bForceSuccessChangeDef;
					flag2 = value.disableCamera;
					flag10 = value.bForceChangeID;
					flag11 = value.disableAutoSwitchNoraml;
					changeID = value.ChangeID;
					flag12 = value.bExitOnDodge;
					list2 = value.cancelInputs_Dodge;
					flag13 = value.bExitOnBlock;
					list3 = value.cancelInputs_Block;
					flag14 = value.bExitOnParry;
					list4 = value.actionTags;
					list5 = value.cancelInputs_Parry;
					num3 = value.attackFrame;
					list = value.atkFrames;
					goto IL_1cef;
				case 146:
					value.bExitOnBlock = flag13;
					goto IL_1923;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 19)
					{
						num = 81;
						break;
					}
					goto IL_14d4;
				case 183:
					value.bExitOnDodge = flag12;
					goto IL_2543;
				case 112:
					if (16 <= b)
					{
						num = 156;
						break;
					}
					goto IL_1c6a;
				case 125:
					value.cancelInputs_Parry = list5;
					goto IL_1330;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 118;
						break;
					}
					goto IL_14d4;
				case 14:
					value = null;
					return;
				case 109:
					value.changeDefFrame = num2;
					goto IL_0a30;
				case 144:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 13)
					{
						num = 172;
						break;
					}
					goto IL_14d4;
				case 120:
					value.cancelInputs_Block = list3;
					goto IL_0bf1;
				case 191:
					if ((29) <= b)
					{
						num = 125;
						break;
					}
					goto IL_1330;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag12);
					if (b != 23)
					{
						num = 46;
						break;
					}
					goto IL_14d4;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list4);
					if (b != 28)
					{
						num = 64;
						break;
					}
					goto IL_14d4;
				case 171:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					flag3 = value.disableAttackCollider;
					flag4 = value.unAvoidDamage;
					flag5 = value.unStopSkill;
					unStopStage = value.unStopStage;
					flag = value.disableRotation;
					flag6 = value.disableChangeDef;
					flag7 = value.useLastAtkResult;
					flag8 = value.noDmgSkill;
					num2 = value.changeDefFrame;
					flag9 = value.bForceSuccessChangeDef;
					flag2 = value.disableCamera;
					flag10 = value.bForceChangeID;
					flag11 = value.disableAutoSwitchNoraml;
					changeID = value.ChangeID;
					flag12 = value.bExitOnDodge;
					list2 = value.cancelInputs_Dodge;
					flag13 = value.bExitOnBlock;
					list3 = value.cancelInputs_Block;
					flag14 = value.bExitOnParry;
					list4 = value.actionTags;
					list5 = value.cancelInputs_Parry;
					num3 = value.attackFrame;
					list = value.atkFrames;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CLIP_UniAttackBegin.UnStopStage>(out unStopStage);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag9);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag10);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out changeID);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag12);
					ListFormatter.DeserializePackable(ref reader, ref list2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					ListFormatter.DeserializePackable(ref reader, ref list3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag14);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list4);
					ListFormatter.DeserializePackable(ref reader, ref list5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_1076;
				case 33:
					value.attackFrame = num3;
					goto IL_08b6;
				case 170:
					if ((24) <= b)
					{
						num = 79;
						break;
					}
					goto IL_16e2;
				case 62:
					value._startTime = fP;
					goto IL_2234;
				case 174:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_14d4;
				case 107:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag14);
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 40;
						break;
					}
					goto IL_14d4;
				case 83:
					if (6 <= b)
					{
						num = 84;
						break;
					}
					goto IL_1d19;
				case 74:
					if (28 <= b)
					{
						num = 132;
						break;
					}
					goto IL_1d31;
				case 60:
					value.disableChangeDef = flag6;
					goto IL_1589;
				case 159:
					if (6 <= b)
					{
						num = 141;
						break;
					}
					goto IL_098f;
				case 58:
					value.actionTags = list4;
					goto IL_19f1;
				case 108:
					if (7 <= b)
					{
						num = 137;
						break;
					}
					goto IL_0add;
				case 106:
					if (13 <= b)
					{
						num = 138;
						break;
					}
					goto IL_1ed6;
				case 124:
					value.cancelInputs_Block = list3;
					goto IL_1370;
				case 157:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 87;
						break;
					}
					goto IL_14d4;
				case 167:
					value.atkFrames = list;
					return;
				case 132:
					value.actionTags = list4;
					goto IL_1d31;
				case 154:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 56;
						break;
					}
					goto IL_1259;
				case 54:
					if (5 <= b)
					{
						num = 162;
						break;
					}
					goto IL_1509;
				case 114:
					value.Name = text2;
					goto IL_1b13;
				case 37:
					if (18 <= b)
					{
						num = 98;
						break;
					}
					goto IL_0f83;
				case 151:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 10)
					{
						num = 139;
						break;
					}
					goto IL_14d4;
				case 126:
					value.disableRotation = flag;
					goto IL_1695;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_14d4;
				case 177:
					value.ChangeID = changeID;
					goto IL_21d1;
				case 78:
					value = new CLIP_UniAttackBegin();
					num = ((!MemoryPackSerializer.release) ? 133 : 4);
					break;
				case 141:
					value._length = fP2;
					goto IL_098f;
				case 27:
					if (3 <= b)
					{
						num = 142;
						break;
					}
					goto IL_1ee2;
				case 123:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 140;
						break;
					}
					goto IL_14d4;
				case 119:
					if ((25) <= b)
					{
						num = 39;
						break;
					}
					goto IL_1119;
				case 186:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 95;
						break;
					}
					goto IL_14d4;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, bool, bool, CLIP_UniAttackBegin.UnStopStage, bool, bool, bool, bool, int, bool, bool, bool, bool, int>(out uid, out flag3, out flag4, out flag5, out unStopStage, out flag, out flag6, out flag7, out flag8, out uid0, out uid1, out uid2, out uid3, out uid4, out uid5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag12);
					list2 = ListFormatter.DeserializePackable<CancelInput>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					list3 = ListFormatter.DeserializePackable<CancelInput>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag14);
					list4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.Perform.EActionTag>>();
					list5 = ListFormatter.DeserializePackable<CancelInput>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_2485;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 197);
					}
					else
					{
						num = 14;
					}
					break;
				case 69:
					value.cancelInputs_Dodge = list2;
					goto IL_251d;
				case 89:
					num = ((value != null) ? 194 : 35);
					break;
				case 172:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 42;
						break;
					}
					goto IL_14d4;
				case 137:
					value.Name = text2;
					goto IL_0add;
				case 101:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 47;
						break;
					}
					goto IL_094f;
				case 166:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list4);
					if (b != 28)
					{
						num = 130;
						break;
					}
					goto IL_14d4;
				case 199:
					if (11 <= b)
					{
						num = 97;
						break;
					}
					goto IL_21af;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 157;
						break;
					}
					goto IL_14d4;
				case 26:
					if (2 <= b)
					{
						num = 62;
						break;
					}
					goto IL_2234;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 9)
					{
						num = 198;
						break;
					}
					goto IL_14d4;
				case 130:
					ListFormatter.DeserializePackable(ref reader, ref list5);
					if (b != ExprUtility.Xor((886044102), (886044123)))
					{
						num = 200;
						break;
					}
					goto IL_14d4;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_UniAttackBegin)), ((b2)), ((b)));
					return;
				case 138:
					value.disableRotation = flag;
					goto IL_1ed6;
				case 41:
					num4 = 31;
					goto IL_255b;
				case 86:
					if ((24) <= b)
					{
						num = 69;
						break;
					}
					goto IL_251d;
				case 188:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 17)
					{
						num = 122;
						break;
					}
					goto IL_14d4;
				case 156:
					value.noDmgSkill = flag8;
					goto IL_1c6a;
				case 66:
					value.bExitOnParry = flag14;
					goto IL_09e5;
				case 1:
					value.Once = once;
					goto IL_194d;
				case 189:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0b50;
				case 135:
					if (7 <= b)
					{
						num = 114;
						break;
					}
					goto IL_1b13;
				case 30:
					value.disableAttackCollider = flag3;
					goto IL_137c;
				case 43:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_1dc8;
				case 16:
					if (ExprUtility.Xor((886044102), (886044123)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_1bde;
				case 164:
					if (14 <= b)
					{
						num = 61;
						break;
					}
					goto IL_14bc;
				case 140:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 31;
						break;
					}
					goto IL_14d4;
				case 47:
					value.useLastAtkResult = flag7;
					goto IL_094f;
				case 39:
					value.bExitOnBlock = flag13;
					goto IL_1119;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 174;
						break;
					}
					goto IL_14d4;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 9)
					{
						num = 151;
						break;
					}
					goto IL_14d4;
				case 90:
					if (ExprUtility.Xor((597055633), (597055631)) <= b)
					{
						num = 85;
						break;
					}
					goto IL_0a0a;
				case 181:
					value.unStopSkill = flag5;
					goto IL_0e1a;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 123;
						break;
					}
					goto IL_14d4;
				case 158:
					value.bForceChangeID = flag10;
					goto IL_1c9f;
				case 122:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag9);
					if (b != 18)
					{
						num = 65;
						break;
					}
					goto IL_14d4;
				case 160:
					value.disableAutoSwitchNoraml = flag11;
					goto IL_1989;
				case 139:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 11)
					{
						num = 121;
						break;
					}
					goto IL_14d4;
				case 75:
					if (19 <= b)
					{
						num = 134;
						break;
					}
					goto IL_1faf;
				case 168:
					value.noDmgSkill = flag8;
					goto IL_04bf;
				case 56:
					value.bExitOnParry = flag14;
					goto IL_1259;
				case 196:
					b2 = (byte)num5;
					num = ((b != b2) ? 104 : 131);
					break;
				case 72:
					if (ExprUtility.Multiply((-875938825), (1760768908)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_1f4f;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag10);
					if (b != 20)
					{
						num = 148;
						break;
					}
					goto IL_14d4;
				case 161:
					if (ExprUtility.Add((-225272162), (225272183)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_1133;
				case 165:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 155;
						break;
					}
					goto IL_14d4;
				case 55:
					value.changeDefFrame = num2;
					goto IL_124d;
				case 22:
					value.unAvoidDamage = flag4;
					goto IL_22df;
				case 117:
					if (21 <= b)
					{
						num = 160;
						break;
					}
					goto IL_1989;
				case 185:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != 14)
					{
						num = 178;
						break;
					}
					goto IL_14d4;
				case 46:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != (24))
					{
						num = 184;
						break;
					}
					goto IL_14d4;
				case 100:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_22df;
				case 133:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 80;
						break;
					}
					goto IL_22bd;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					if (b != 16)
					{
						num = 201;
						break;
					}
					goto IL_14d4;
				case 198:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 10)
					{
						num = 175;
						break;
					}
					goto IL_14d4;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_14d4;
				case 93:
					value.ChangeID = changeID;
					goto IL_1554;
				case 67:
					if (9 <= b)
					{
						num = 30;
						break;
					}
					goto IL_137c;
				case 104:
					num = ((b > b2) ? 7 : 89);
					break;
				case 13:
					value.unAvoidDamage = flag4;
					goto IL_1433;
				case 36:
					value.bForceChangeID = flag10;
					goto IL_1f4f;
				case 131:
					num = ((value != null) ? 171 : 94);
					break;
				case 136:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 31)
					{
					}
					goto IL_14d4;
				case 87:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 186;
						break;
					}
					goto IL_14d4;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag10);
					if (b != 20)
					{
						num = 102;
						break;
					}
					goto IL_14d4;
				case 162:
					value.fireEventName = text;
					goto IL_1509;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out changeID);
					if (b != 22)
					{
						num = 115;
						break;
					}
					goto IL_14d4;
				case 4:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_1ebe;
				case 38:
					value.disableAttackCollider = flag3;
					goto IL_0d7f;
				case 201:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 17)
					{
						num = 29;
						break;
					}
					goto IL_14d4;
				case 35:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)(0) != 0;
					text = null;
					fP2 = default;
					text2 = null;
					uid = 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag4 = (byte)(0) != 0;
					flag5 = (byte)(0) != 0;
					unStopStage = (UnStopStage)ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					flag6 = (byte)(0) != 0;
					flag7 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag8 = (byte)(0) != 0;
					num2 = 0;
					flag9 = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag10 = (byte)(0) != 0;
					flag11 = (byte)(0) != 0;
					changeID = 0;
					flag12 = (byte)(0) != 0;
					list2 = null;
					flag13 = (byte)(0) != 0;
					list3 = null;
					flag14 = (byte)(0) != 0;
					list4 = null;
					list5 = null;
					num3 = 0;
					list = null;
					goto IL_1cef;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 19)
					{
						num = 24;
						break;
					}
					goto IL_14d4;
				case 17:
					if (23 <= b)
					{
						num = 18;
						break;
					}
					goto IL_1c47;
				case 169:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					if (b != 16)
					{
						num = 188;
						break;
					}
					goto IL_14d4;
				case 0:
					if (28 <= b)
					{
						num = 58;
						break;
					}
					goto IL_19f1;
				case 88:
					if (31 <= b)
					{
						num = 167;
						break;
					}
					return;
				case 197:
					num4 = 31;
					goto IL_255b;
				case 92:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0904;
				case 163:
					value.unStopStage = unStopStage;
					goto IL_109f;
				case 111:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 13)
					{
						num = 185;
						break;
					}
					goto IL_14d4;
				case 145:
					if (22 <= b)
					{
						num = 93;
						break;
					}
					goto IL_1554;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 165;
						break;
					}
					goto IL_14d4;
				case 12:
					if (31 <= b)
					{
						num = 193;
						break;
					}
					return;
				case 127:
					if ((12) <= b)
					{
						num = 163;
						break;
					}
					goto IL_109f;
				case 147:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					if (b != ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 9;
						break;
					}
					goto IL_14d4;
				case 155:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 32;
						break;
					}
					goto IL_14d4;
				case 63:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 70;
						break;
					}
					goto IL_21f7;
				case 70:
					value.unStopStage = unStopStage;
					goto IL_21f7;
				case 152:
					if (23 <= b)
					{
						num = 183;
						break;
					}
					goto IL_2543;
				case 121:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CLIP_UniAttackBegin.UnStopStage>(out unStopStage);
					if (b != (12))
					{
						num = 144;
						break;
					}
					goto IL_14d4;
				case 148:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					if (b != 21)
					{
						num = 173;
						break;
					}
					goto IL_14d4;
				case 80:
					value._id = id;
					goto IL_22bd;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag9);
					if (b != 18)
					{
						num = 77;
						break;
					}
					goto IL_14d4;
				case 85:
					value.attackFrame = num3;
					goto IL_0a0a;
				case 57:
					value.fireEventName = text;
					goto IL_0b50;
				case 97:
					value.unStopSkill = flag5;
					goto IL_21af;
				case 5:
					value.bForceSuccessChangeDef = flag9;
					goto IL_121b;
				case 200:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != ExprUtility.Xor((597055633), (597055631)))
					{
						num = 136;
						break;
					}
					goto IL_14d4;
				case 61:
					value.disableChangeDef = flag6;
					goto IL_14bc;
				case 6:
					value.cancelInputs_Parry = list5;
					goto IL_1bde;
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag12);
					if (b != 23)
					{
						num = 76;
						break;
					}
					goto IL_14d4;
				case 10:
					if (value != null)
					{
						goto IL_1076;
					}
					goto IL_2485;
				case 52:
					value._id = id;
					goto IL_1ebe;
				case 2:
					if (20 <= b)
					{
						num = 158;
						break;
					}
					goto IL_1c9f;
				case 71:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 105;
						break;
					}
					goto IL_110d;
				case 53:
					value.disableAutoSwitchNoraml = flag11;
					goto IL_1133;
				case 128:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 181;
						break;
					}
					goto IL_0e1a;
				case 184:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					if (b != ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 15;
						break;
					}
					goto IL_14d4;
				case 50:
					value._uid = uid;
					goto IL_0ef6;
				case 182:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 68;
						break;
					}
					goto IL_14d4;
				case 59:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0ef6;
				case 179:
					if (22 <= b)
					{
						num = 177;
						break;
					}
					goto IL_21d1;
				case 82:
					if (ExprUtility.Xor((1470916642), (1470916667)) <= b)
					{
						num = 146;
						break;
					}
					goto IL_1923;
				case 9:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != 26)
					{
						num = 107;
						break;
					}
					goto IL_14d4;
				case 129:
					if (19 <= b)
					{
						num = 180;
						break;
					}
					goto IL_1408;
				case 110:
					if (17 <= b)
					{
						num = 55;
						break;
					}
					goto IL_124d;
				case 25:
					if (13 <= b)
					{
						num = 126;
						break;
					}
					goto IL_1695;
				case 142:
					value._enable = enable;
					goto IL_1ee2;
				case 173:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out changeID);
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 116;
						break;
					}
					goto IL_14d4;
				case 20:
					value._enable = enable;
					goto IL_0904;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					if (b != 21)
					{
						num = 49;
						break;
					}
					goto IL_14d4;
				case 3:
					if ((0x23965891 ^ 597055631) <= b)
					{
						num = 33;
						break;
					}
					goto IL_08b6;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 44;
						break;
					}
					goto IL_14d4;
				case 18:
					value.bExitOnDodge = flag12;
					goto IL_1c47;
				case 176:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 96;
						break;
					}
					goto IL_0f51;
				case 19:
					if (ExprUtility.Xor((1715253908), (1715253903)) <= b)
					{
						num = 66;
						break;
					}
					goto IL_09e5;
				case 34:
					value._startTime = fP;
					goto IL_1dc8;
				case 91:
					if (18 <= b)
					{
						num = 5;
						break;
					}
					goto IL_121b;
				case 134:
					value.disableCamera = flag2;
					goto IL_1faf;
				case 195:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 60;
						break;
					}
					goto IL_1589;
				case 190:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (0x23965891 ^ 597055631))
					{
						num = 11;
						break;
					}
					goto IL_14d4;
				case 21:
					if (17 <= b)
					{
						num = 109;
						break;
					}
					goto IL_0a30;
				case 178:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 169;
						break;
					}
					goto IL_14d4;
				case 103:
					if (ExprUtility.Add((2138361805), (-2138361779)) <= b)
					{
						num = 120;
						break;
					}
					goto IL_0bf1;
				case 15:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != 26)
					{
						num = 149;
						break;
					}
					goto IL_14d4;
				case 8:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_194d;
				case 98:
					value.bForceSuccessChangeDef = flag9;
					goto IL_0f83;
				case 105:
					value.useLastAtkResult = flag7;
					goto IL_110d;
				case 149:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag14);
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 166;
						break;
					}
					goto IL_14d4;
				case 96:
					value.Once = once;
					goto IL_0f51;
				case 143:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_1433;
				case 187:
					if (9 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0d7f;
				case 45:
					if (16 <= b)
					{
						num = 168;
						break;
					}
					goto IL_04bf;
				case 192:
					if (26 <= b)
					{
						num = 124;
						break;
					}
					goto IL_1370;
				case 175:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 11)
					{
						num = 73;
						break;
					}
					goto IL_14d4;
				case 84:
					value._length = fP2;
					goto IL_1d19;
				case 76:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 147;
						break;
					}
					goto IL_14d4;
				case 153:
					if (8 <= b)
					{
						num = 150;
						break;
					}
					goto IL_2299;
				case 113:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value._length = fP2;
					value.Name = text2;
					value._uid = uid;
					value.disableAttackCollider = flag3;
					value.unAvoidDamage = flag4;
					value.unStopSkill = flag5;
					value.unStopStage = unStopStage;
					value.disableRotation = flag;
					value.disableChangeDef = flag6;
					value.useLastAtkResult = flag7;
					value.noDmgSkill = flag8;
					value.changeDefFrame = num2;
					value.bForceSuccessChangeDef = flag9;
					value.disableCamera = flag2;
					value.bForceChangeID = flag10;
					value.disableAutoSwitchNoraml = flag11;
					value.ChangeID = changeID;
					value.bExitOnDodge = flag12;
					value.cancelInputs_Dodge = list2;
					value.bExitOnBlock = flag13;
					value.cancelInputs_Block = list3;
					value.bExitOnParry = flag14;
					value.actionTags = list4;
					value.cancelInputs_Parry = list5;
					value.attackFrame = num3;
					value.atkFrames = list;
					return;
				case 180:
					value.disableCamera = flag2;
					goto IL_1408;
				case 79:
					value.cancelInputs_Dodge = list2;
					goto IL_16e2;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CLIP_UniAttackBegin.UnStopStage>(out unStopStage);
					if (b != (12))
					{
						num = 111;
						break;
					}
					goto IL_14d4;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					ExprUtility.Add((-883016648), (883016679));
					goto IL_14d4;
				case 150:
					{
						value._uid = uid;
						goto IL_2299;
					}
					IL_2299:
					num = 187;
					break;
					IL_2234:
					num = 27;
					break;
					IL_14d4:
					num = 10;
					break;
					IL_21af:
					num = 127;
					break;
					IL_16e2:
					num = 82;
					break;
					IL_094f:
					num = 112;
					break;
					IL_0f51:
					num = 189;
					break;
					IL_08b6:
					num = 88;
					break;
					IL_1076:
					num = 113;
					break;
					IL_251d:
					num = 119;
					break;
					IL_1408:
					num = 72;
					break;
					IL_1923:
					num = 192;
					break;
					IL_0ef6:
					num = 67;
					break;
					IL_2485:
					num = 78;
					break;
					IL_110d:
					num = 45;
					break;
					IL_121b:
					num = 129;
					break;
					IL_1119:
					num = 103;
					break;
					IL_0bf1:
					num = 19;
					break;
					IL_21f7:
					num = 25;
					break;
					IL_1ee2:
					num = 8;
					break;
					IL_1cef:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 182 : 99);
						break;
					}
					goto IL_14d4;
					IL_21d1:
					num = 152;
					break;
					IL_109f:
					num = 106;
					break;
					IL_0904:
					num = 176;
					break;
					IL_1695:
					num = 164;
					break;
					IL_1c47:
					num = 170;
					break;
					IL_0a30:
					num = 37;
					break;
					IL_0d7f:
					num = 143;
					break;
					IL_1ebe:
					num = 43;
					break;
					IL_0f83:
					num = 75;
					break;
					IL_1b13:
					num = 153;
					break;
					IL_1433:
					num = 199;
					break;
					IL_1509:
					num = 83;
					break;
					IL_1554:
					num = 17;
					break;
					IL_1259:
					num = 74;
					break;
					IL_22bd:
					num = 26;
					break;
					IL_1370:
					num = 154;
					break;
					IL_22df:
					num = 128;
					break;
					IL_124d:
					num = 91;
					break;
					IL_1330:
					num = 3;
					break;
					IL_1ed6:
					num = 195;
					break;
					IL_1133:
					num = 179;
					break;
					IL_1f4f:
					num = 117;
					break;
					IL_0add:
					num = 59;
					break;
					IL_04bf:
					num = 110;
					break;
					IL_19f1:
					num = 191;
					break;
					IL_1faf:
					num = 2;
					break;
					IL_1989:
					num = 145;
					break;
					IL_1c9f:
					num = 161;
					break;
					IL_098f:
					num = 108;
					break;
					IL_0e1a:
					num = 63;
					break;
					IL_0a0a:
					num = 12;
					break;
					IL_1589:
					num = 101;
					break;
					IL_1c6a:
					num = 21;
					break;
					IL_1d31:
					num = 16;
					break;
					IL_14bc:
					num = 71;
					break;
					IL_1bde:
					num = 90;
					break;
					IL_1dc8:
					num = 92;
					break;
					IL_137c:
					num = 100;
					break;
					IL_1d19:
					num = 135;
					break;
					IL_0b50:
					num = 159;
					break;
					IL_194d:
					num = 54;
					break;
					IL_09e5:
					num = 0;
					break;
					IL_2543:
					num = 86;
					break;
					IL_255b:
					num5 = num4;
					num = 196;
					break;
				}
			}
		}
	}
}
