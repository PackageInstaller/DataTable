namespace Cfg.Story
{
	public sealed class CStoryLogicParam : IMessage<CStoryLogicParam>, IMessage, IEquatable<CStoryLogicParam>, IDeepCloneable<CStoryLogicParam>, IBufferMessage
	{
		private static readonly MessageParser<CStoryLogicParam> _parser = new MessageParser<CStoryLogicParam>(() => new CStoryLogicParam());

		private UnknownFieldSet _unknownFields;

		public const int StoryConditionListFieldNumber = 1;

		private static readonly FieldCodec<global::Cfg.Logiccondition.ConditionBase> _repeated_storyConditionList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Logiccondition.ConditionBase>)(Cfg.Logiccondition.ConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Logiccondition.ConditionBase> storyConditionList_;

		public const int RequireAllConditionsFieldNumber = 2;

		private bool requireAllConditions_;

		public const int StoryTypeFieldNumber = 3;

		private type storyType_;

		public const int StoryIDFieldNumber = 4;

		private int storyID_;

		public const int PriorityFieldNumber = 5;

		private int priority_;

		public const int AfterStoryCommandTriggerTypeFieldNumber = 6;

		private afterStoryCommandTriggerType afterStoryCommandTriggerType_;

		public const int AfterStoryCommandParamFieldNumber = 7;

		private AfterStoryCommandBase afterStoryCommandParam_;

		public const int SkipOneFieldNumber = 9;

		private bool skipOne_;

		public const int SkipTwoFieldNumber = 10;

		private int skipTwo_;

		public const int SkipRewardIDFieldNumber = 11;

		private int skipRewardID_;

		[DebuggerNonUserCode]
		public static MessageParser<CStoryLogicParam> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.CStoryLogicParam.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Logiccondition.ConditionBase> StoryConditionList => storyConditionList_;

		[DebuggerNonUserCode]
		public bool RequireAllConditions
		{
			get
			{
				return requireAllConditions_;
			}
			set
			{
				requireAllConditions_ = value;
			}
		}

		[DebuggerNonUserCode]
		public type StoryType
		{
			get
			{
				return storyType_;
			}
			set
			{
				storyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public afterStoryCommandTriggerType AfterStoryCommandTriggerType
		{
			get
			{
				return afterStoryCommandTriggerType_;
			}
			set
			{
				afterStoryCommandTriggerType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AfterStoryCommandBase AfterStoryCommandParam
		{
			get
			{
				return afterStoryCommandParam_;
			}
			set
			{
				afterStoryCommandParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool SkipOne
		{
			get
			{
				return skipOne_;
			}
			set
			{
				skipOne_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkipTwo
		{
			get
			{
				return skipTwo_;
			}
			set
			{
				skipTwo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkipRewardID
		{
			get
			{
				return skipRewardID_;
			}
			set
			{
				skipRewardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CStoryLogicParam()
		{
			storyConditionList_ = new RepeatedField<global::Cfg.Logiccondition.ConditionBase>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public CStoryLogicParam(CStoryLogicParam other)
		{
			int num = 2;
			CStoryLogicParam cStoryLogicParam3 = default;
			CStoryLogicParam cStoryLogicParam = default;
			object obj = default;
			while (true)
			{
				CStoryLogicParam cStoryLogicParam2;
				object obj2;
				switch (num)
				{
				case 3:
					cStoryLogicParam2 = cStoryLogicParam3;
					obj2 = null;
					goto IL_00be;
				case 1:
					cStoryLogicParam2 = cStoryLogicParam3;
					obj2 = ((Cfg.Story.AfterStoryCommandBase)(other.afterStoryCommandParam_)).Clone();
					goto IL_00be;
				case 0:
					{
						cStoryLogicParam.afterStoryCommandParam_ = (AfterStoryCommandBase)obj;
						skipOne_ = other.skipOne_;
						skipTwo_ = other.skipTwo_;
						skipRewardID_ = other.skipRewardID_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00be:
					obj = obj2;
					cStoryLogicParam = cStoryLogicParam2;
					num = 0;
					continue;
				}
				this..ctor();
				storyConditionList_ = ((RepeatedField<Cfg.Logiccondition.ConditionBase>)(other.storyConditionList_)).Clone();
				requireAllConditions_ = other.requireAllConditions_;
				storyType_ = other.storyType_;
				storyID_ = other.storyID_;
				priority_ = other.priority_;
				afterStoryCommandTriggerType_ = other.afterStoryCommandTriggerType_;
				if (other.afterStoryCommandParam_ == null)
				{
					cStoryLogicParam3 = this;
					num = 3;
				}
				else
				{
					cStoryLogicParam3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public CStoryLogicParam Clone()
		{
			return new CStoryLogicParam(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.CStoryLogicParam)(this)).Equals((Cfg.Story.CStoryLogicParam)(other as CStoryLogicParam));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStoryLogicParam other)
		{
			int num = ((other == null) ? 21 : 19);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Story.CStoryLogicParam)(this)).SkipRewardID == ((Cfg.Story.CStoryLogicParam)(other)).SkipRewardID) ? 16 : 2);
					break;
				case 3:
					num = ((!object.Equals(((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandParam, ((Cfg.Story.CStoryLogicParam)(other)).AfterStoryCommandParam)) ? 22 : 12);
					break;
				case 9:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType != ((Cfg.Story.CStoryLogicParam)(other)).AfterStoryCommandTriggerType) ? 17 : 3);
					break;
				case 14:
					num = ((((Cfg.Story.CStoryLogicParam)(this)).StoryID != ((Cfg.Story.CStoryLogicParam)(other)).StoryID) ? 4 : 23);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Story.CStoryLogicParam)(this)).StoryType != ((Cfg.Story.CStoryLogicParam)(other)).StoryType) ? 9 : 14);
					break;
				default:
					return (byte)(0) != 0;
				case 11:
					num = ((!((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).Equals((RepeatedField<Cfg.Logiccondition.ConditionBase>)(other.storyConditionList_))) ? 8 : 13);
					break;
				case 17:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 19:
					num = ((other != this) ? 11 : 10);
					break;
				case 4:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Story.CStoryLogicParam)(this)).RequireAllConditions != ((Cfg.Story.CStoryLogicParam)(other)).RequireAllConditions) ? 1 : 7);
					break;
				case 20:
					num = ((((Cfg.Story.CStoryLogicParam)(this)).SkipTwo != ((Cfg.Story.CStoryLogicParam)(other)).SkipTwo) ? 15 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					return (byte)(0) != 0;
				case 23:
					num = ((((Cfg.Story.CStoryLogicParam)(this)).Priority != ((Cfg.Story.CStoryLogicParam)(other)).Priority) ? 5 : 18);
					break;
				case 12:
					num = ((((Cfg.Story.CStoryLogicParam)(this)).SkipOne != ((Cfg.Story.CStoryLogicParam)(other)).SkipOne) ? 0 : 20);
					break;
				case 16:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					if (((Cfg.Story.CStoryLogicParam)(this)).Priority != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0121;
				case 5:
					if (((Cfg.Story.CStoryLogicParam)(this)).SkipTwo != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0206;
				case 10:
					if (((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType != afterStoryCommandTriggerType.AllStoryEnd)
					{
						num = 1;
						continue;
					}
					goto IL_0081;
				case 13:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 11:
					num2 ^= ((Cfg.Story.CStoryLogicParam)(this)).SkipTwo.GetHashCode();
					goto IL_0206;
				case 2:
					num2 ^= ((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandParam.GetHashCode();
					goto IL_0115;
				case 6:
					num2 ^= ((Cfg.Story.CStoryLogicParam)(this)).RequireAllConditions.GetHashCode();
					goto IL_01c4;
				case 8:
					if (((Cfg.Story.CStoryLogicParam)(this)).SkipRewardID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_012d;
				case 14:
					if (afterStoryCommandParam_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0115;
				case 0:
					num2 ^= ((Cfg.Story.CStoryLogicParam)(this)).SkipRewardID.GetHashCode();
					goto IL_012d;
				case 3:
					if (((Cfg.Story.CStoryLogicParam)(this)).StoryID != 0)
					{
						num = 18;
						continue;
					}
					goto IL_01fa;
				case 19:
					num2 ^= ((Cfg.Story.CStoryLogicParam)(this)).Priority.GetHashCode();
					goto IL_0121;
				case 7:
					if (((Cfg.Story.CStoryLogicParam)(this)).SkipOne)
					{
						num = 16;
						continue;
					}
					goto IL_023d;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType.GetHashCode()));
					goto IL_0081;
				case 18:
					num2 ^= ((Cfg.Story.CStoryLogicParam)(this)).StoryID.GetHashCode();
					goto IL_01fa;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Story.CStoryLogicParam)(this)).StoryType.GetHashCode()));
					goto IL_02e9;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 16:
					num2 ^= ((Cfg.Story.CStoryLogicParam)(this)).SkipOne.GetHashCode();
					goto IL_023d;
				case 12:
					if (((Cfg.Story.CStoryLogicParam)(this)).StoryType != type.None)
					{
						num = 9;
						continue;
					}
					goto IL_02e9;
				default:
					{
						num2 = 1;
						num2 ^= storyConditionList_.GetHashCode();
						if (((Cfg.Story.CStoryLogicParam)(this)).RequireAllConditions)
						{
							num = 6;
							continue;
						}
						goto IL_01c4;
					}
					IL_0206:
					num = 8;
					continue;
					IL_02e9:
					num = 3;
					continue;
					IL_023d:
					num = 5;
					continue;
					IL_0081:
					num = 14;
					continue;
					IL_01fa:
					num = 17;
					continue;
					IL_0121:
					num = 10;
					continue;
					IL_012d:
					num = 13;
					continue;
					IL_01c4:
					num = 12;
					continue;
					IL_0115:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_440_default;
			__obf_state_440_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Story.CStoryLogicParam)(this)).SkipOne ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0240;
			__obf_state_440_0:
				if (((Cfg.Story.CStoryLogicParam)(this)).SkipRewardID != 0)
				{
					goto __obf_state_440_2;
				}
				goto IL_0169;
			__obf_state_440_6:
				if (((Cfg.Story.CStoryLogicParam)(this)).SkipOne)
				{
					goto __obf_state_440_1;
				}
				goto IL_0240;
			__obf_state_440_14:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_440_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Story.CStoryLogicParam)(this)).StoryType));
				goto IL_0359;
			__obf_state_440_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CStoryLogicParam)(this)).SkipTwo));
				goto IL_0223;
			__obf_state_440_7:
				if (((Cfg.Story.CStoryLogicParam)(this)).StoryType != type.None)
				{
					goto __obf_state_440_13;
				}
				goto IL_0359;
			__obf_state_440_3:
				if (((Cfg.Story.CStoryLogicParam)(this)).Priority != 0)
				{
					goto __obf_state_440_10;
				}
				goto IL_019c;
			__obf_state_440_11:
				if (((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType != afterStoryCommandTriggerType.AllStoryEnd)
				{
					goto __obf_state_440_16;
				}
				goto IL_0069;
			__obf_state_440_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Story.CStoryLogicParam)(this)).RequireAllConditions ? ((byte)1) : ((byte)0))) != 0);
				goto IL_011e;
			__obf_state_440_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType));
				goto IL_0069;
			__obf_state_440_4:
				if (((Cfg.Story.CStoryLogicParam)(this)).StoryID != 0)
				{
					goto __obf_state_440_8;
				}
				goto IL_00b1;
			__obf_state_440_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CStoryLogicParam)(this)).Priority));
				goto IL_019c;
			__obf_state_440_15:
				if (_unknownFields != null)
				{
					goto __obf_state_440_14;
				}
				return;
			__obf_state_440_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CStoryLogicParam)(this)).SkipRewardID));
				goto IL_0169;
			__obf_state_440_17:
				if (((Cfg.Story.CStoryLogicParam)(this)).SkipTwo != 0)
				{
					goto __obf_state_440_19;
				}
				goto IL_0223;
			__obf_state_440_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandParam));
				goto IL_0191;
			__obf_state_440_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CStoryLogicParam)(this)).StoryID));
				goto IL_00b1;
			__obf_state_440_12:
				if (afterStoryCommandParam_ != null)
				{
					goto __obf_state_440_5;
				}
				goto IL_0191;
			__obf_state_440_default:
				{
					((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Logiccondition.ConditionBase>)(_repeated_storyConditionList_codec));
					if (((Cfg.Story.CStoryLogicParam)(this)).RequireAllConditions)
					{
						goto __obf_state_440_9;
					}
					goto IL_011e;
				}
			IL_0359:
				goto __obf_state_440_4;
			IL_0191:
				goto __obf_state_440_6;
			IL_00b1:
				goto __obf_state_440_3;
			IL_011e:
				goto __obf_state_440_7;
			IL_0069:
				goto __obf_state_440_12;
			IL_0240:
				goto __obf_state_440_17;
			IL_019c:
				goto __obf_state_440_11;
			IL_0169:
				goto __obf_state_440_15;
			IL_0223:
				goto __obf_state_440_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandParam));
					goto IL_0215;
				case 3:
					if (((Cfg.Story.CStoryLogicParam)(this)).StoryType != type.None)
					{
						num = 5;
						continue;
					}
					goto IL_00fe;
				case 12:
					num2 += 2;
					goto IL_0238;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Story.CStoryLogicParam)(this)).StoryType));
					goto IL_00fe;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Story.CStoryLogicParam)(this)).SkipTwo));
					goto IL_030a;
				case 2:
					if (((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType != afterStoryCommandTriggerType.AllStoryEnd)
					{
						num = 4;
						continue;
					}
					goto IL_00f3;
				case 0:
					if (((Cfg.Story.CStoryLogicParam)(this)).SkipOne)
					{
						num = 16;
						continue;
					}
					goto IL_0061;
				case 15:
					if (((Cfg.Story.CStoryLogicParam)(this)).StoryID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01b9;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).CalculateSize((FieldCodec<Cfg.Logiccondition.ConditionBase>)(_repeated_storyConditionList_codec));
					if (((Cfg.Story.CStoryLogicParam)(this)).RequireAllConditions)
					{
						num = 12;
						continue;
					}
					goto IL_0238;
				case 16:
					num2 += 2;
					goto IL_0061;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Story.CStoryLogicParam)(this)).SkipRewardID));
					goto IL_0109;
				case 11:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType))));
					goto IL_00f3;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Story.CStoryLogicParam)(this)).Priority));
					goto IL_00dd;
				case 7:
					if (((Cfg.Story.CStoryLogicParam)(this)).Priority != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00dd;
				case 17:
					if (((Cfg.Story.CStoryLogicParam)(this)).SkipRewardID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0109;
				case 13:
					if (((Cfg.Story.CStoryLogicParam)(this)).SkipTwo != 0)
					{
						num = 18;
						continue;
					}
					goto IL_030a;
				case 14:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Story.CStoryLogicParam)(this)).StoryID))));
					goto IL_01b9;
				case 8:
					{
						if (afterStoryCommandParam_ != null)
						{
							num = 10;
							continue;
						}
						goto IL_0215;
					}
					IL_030a:
					num = 17;
					continue;
					IL_00dd:
					num = 2;
					continue;
					IL_0238:
					num = 3;
					continue;
					IL_0109:
					num = 11;
					continue;
					IL_0215:
					num = 0;
					continue;
					IL_01b9:
					num = 7;
					continue;
					IL_00fe:
					num = 15;
					continue;
					IL_0061:
					num = 13;
					continue;
					IL_00f3:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStoryLogicParam other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_441_default;
			__obf_state_441_15:
				((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandParam = (Cfg.Story.AfterStoryCommandBase)(new AfterStoryCommandBase());
				goto IL_021a;
			__obf_state_441_6:
				if (((Cfg.Story.CStoryLogicParam)(other)).SkipOne)
				{
					goto __obf_state_441_10;
				}
				goto IL_0101;
			__obf_state_441_1:
				((Cfg.Story.CStoryLogicParam)(this)).StoryID = (((Cfg.Story.CStoryLogicParam)(other)).StoryID);
				goto IL_00b1;
			__obf_state_441_13:
				((Cfg.Story.CStoryLogicParam)(this)).SkipTwo = (((Cfg.Story.CStoryLogicParam)(other)).SkipTwo);
				goto IL_00df;
			__obf_state_441_7:
				if (((Cfg.Story.CStoryLogicParam)(other)).Priority != 0)
				{
					goto __obf_state_441_14;
				}
				goto IL_0144;
			__obf_state_441_16:
				((Cfg.Story.CStoryLogicParam)(this)).RequireAllConditions = ((((Cfg.Story.CStoryLogicParam)(other)).RequireAllConditions ? ((byte)1) : ((byte)0))) != 0;
				goto IL_02a4;
			__obf_state_441_2:
				if (((Cfg.Story.CStoryLogicParam)(other)).AfterStoryCommandTriggerType != afterStoryCommandTriggerType.AllStoryEnd)
				{
					goto __obf_state_441_0;
				}
				goto IL_02ba;
			__obf_state_441_17:
				((Cfg.Story.CStoryLogicParam)(this)).StoryType = (Cfg.Story.type)((int)((Cfg.Story.CStoryLogicParam)(other)).StoryType);
				goto IL_01a1;
			__obf_state_441_18:
				if (((Cfg.Story.CStoryLogicParam)(other)).StoryType != type.None)
				{
					goto __obf_state_441_17;
				}
				goto IL_01a1;
			__obf_state_441_20:
				if (afterStoryCommandParam_ == null)
				{
					goto __obf_state_441_15;
				}
				goto IL_021a;
			__obf_state_441_default:
				((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).Add((IEnumerable<Cfg.Logiccondition.ConditionBase>)(other.storyConditionList_));
				if (((Cfg.Story.CStoryLogicParam)(other)).RequireAllConditions)
				{
					goto __obf_state_441_16;
				}
				goto IL_02a4;
			__obf_state_441_5:
				if (((Cfg.Story.CStoryLogicParam)(other)).SkipRewardID != 0)
				{
					goto __obf_state_441_8;
				}
				goto IL_02af;
			__obf_state_441_19:
				if (((Cfg.Story.CStoryLogicParam)(other)).SkipTwo != 0)
				{
					goto __obf_state_441_13;
				}
				goto IL_00df;
			__obf_state_441_9:
				((Cfg.Story.AfterStoryCommandBase)(((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandParam)).MergeFrom((Cfg.Story.AfterStoryCommandBase)(((Cfg.Story.CStoryLogicParam)(other)).AfterStoryCommandParam));
				goto IL_0204;
			__obf_state_441_10:
				((Cfg.Story.CStoryLogicParam)(this)).SkipOne = ((((Cfg.Story.CStoryLogicParam)(other)).SkipOne ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0101;
			__obf_state_441_11:
				if (other.afterStoryCommandParam_ != null)
				{
					goto __obf_state_441_20;
				}
				goto IL_0204;
			__obf_state_441_3:
				if (((Cfg.Story.CStoryLogicParam)(other)).StoryID != 0)
				{
					goto __obf_state_441_1;
				}
				goto IL_00b1;
			__obf_state_441_14:
				((Cfg.Story.CStoryLogicParam)(this)).Priority = (((Cfg.Story.CStoryLogicParam)(other)).Priority);
				goto IL_0144;
			__obf_state_441_0:
				((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType = (Cfg.Story.afterStoryCommandTriggerType)((int)((Cfg.Story.CStoryLogicParam)(other)).AfterStoryCommandTriggerType);
				goto IL_02ba;
			__obf_state_441_8:
				((Cfg.Story.CStoryLogicParam)(this)).SkipRewardID = (((Cfg.Story.CStoryLogicParam)(other)).SkipRewardID);
				goto IL_02af;
			__obf_state_441_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0144:
				goto __obf_state_441_2;
			IL_0204:
				goto __obf_state_441_6;
			IL_00df:
				goto __obf_state_441_5;
			IL_02af:
				goto __obf_state_441_12;
			IL_00b1:
				goto __obf_state_441_7;
			IL_021a:
				goto __obf_state_441_9;
			IL_01a1:
				goto __obf_state_441_3;
			IL_0101:
				goto __obf_state_441_19;
			IL_02ba:
				goto __obf_state_441_11;
			IL_02a4:
				goto __obf_state_441_18;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 20;
				while (true)
				{
					switch (num)
					{
					case 19:
						if (num2 != (uint)16)
						{
							goto IL_020e;
						}
						num = 7;
						continue;
					case 3:
						((RepeatedField<Cfg.Logiccondition.ConditionBase>)(storyConditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Logiccondition.ConditionBase>)(_repeated_storyConditionList_codec));
						break;
					case 11:
						((Cfg.Story.CStoryLogicParam)(this)).SkipTwo = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 != (uint)80) ? 22 : 11);
						continue;
					default:
						num = ((num2 <= (uint)(40)) ? 4 : 21);
						continue;
					case 23:
						((Cfg.Story.CStoryLogicParam)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 15 : 14);
						continue;
					case 4:
						num = ((num2 <= (uint)16) ? 17 : 16);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandParam));
						break;
					case 17:
						num = ((num2 != (uint)(10)) ? 19 : 3);
						continue;
					case 26:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 13 : 6);
						continue;
					case 24:
						if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 10;
							continue;
						}
						goto IL_020e;
					case 13:
						((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandTriggerType = (Cfg.Story.afterStoryCommandTriggerType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 14:
						num = ((num2 != (uint)32) ? 24 : 23);
						continue;
					case 15:
						((Cfg.Story.CStoryLogicParam)(this)).StoryType = (Cfg.Story.type)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						((Cfg.Story.CStoryLogicParam)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (afterStoryCommandParam_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_02c9;
					case 2:
						((Cfg.Story.CStoryLogicParam)(this)).AfterStoryCommandParam = (Cfg.Story.AfterStoryCommandBase)(new AfterStoryCommandBase());
						goto IL_02c9;
					case 25:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 22:
						if (num2 == (uint)(88))
						{
							num = 12;
							continue;
						}
						goto IL_020e;
					case 1:
						((Cfg.Story.CStoryLogicParam)(this)).SkipOne = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						if (num2 != (uint)(58))
						{
							goto IL_020e;
						}
						num = 9;
						continue;
					case 21:
						num = ((num2 > (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 5 : 26);
						continue;
					case 12:
						((Cfg.Story.CStoryLogicParam)(this)).SkipRewardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)72) ? 8 : 1);
						continue;
					case 7:
						((Cfg.Story.CStoryLogicParam)(this)).RequireAllConditions = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 20:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 18;
								continue;
							}
							return;
						}
						IL_020e:
						num = 25;
						continue;
						IL_02c9:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
