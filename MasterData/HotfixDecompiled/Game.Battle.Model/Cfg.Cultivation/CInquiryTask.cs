namespace Cfg.Cultivation
{
	public sealed class CInquiryTask : IMessage<CInquiryTask>, IMessage, IEquatable<CInquiryTask>, IDeepCloneable<CInquiryTask>, IBufferMessage
	{
		private static readonly MessageParser<CInquiryTask> _parser = new MessageParser<CInquiryTask>(() => new CInquiryTask());

		private UnknownFieldSet _unknownFields;

		public const int TaskIDFieldNumber = 1;

		private int taskID_;

		public const int ScriptIDFieldNumber = 2;

		private int scriptID_;

		public const int InquiryTaskTypeFieldNumber = 3;

		private EInquiryTaskType inquiryTaskType_;

		public const int InquiryTextIDFieldNumber = 4;

		private int inquiryTextID_;

		public const int NumFieldNumber = 5;

		private int num_;

		public const int InquiryTaskConditionListFieldNumber = 6;

		private static readonly FieldCodec<global::Cfg.Commoncondition.CultivationConditionBase> _repeated_inquiryTaskConditionList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((204414885), (71198922))), (MessageParser<Cfg.Commoncondition.CultivationConditionBase>)(Cfg.Commoncondition.CultivationConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Commoncondition.CultivationConditionBase> inquiryTaskConditionList_ = new RepeatedField<global::Cfg.Commoncondition.CultivationConditionBase>();

		public const int BindTaskIDFieldNumber = 7;

		private int bindTaskID_;

		[DebuggerNonUserCode]
		public static MessageParser<CInquiryTask> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[75];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CInquiryTask.Descriptor;

		[DebuggerNonUserCode]
		public int TaskID
		{
			get
			{
				return taskID_;
			}
			set
			{
				taskID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EInquiryTaskType InquiryTaskType
		{
			get
			{
				return inquiryTaskType_;
			}
			set
			{
				inquiryTaskType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InquiryTextID
		{
			get
			{
				return inquiryTextID_;
			}
			set
			{
				inquiryTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Commoncondition.CultivationConditionBase> InquiryTaskConditionList => inquiryTaskConditionList_;

		[DebuggerNonUserCode]
		public int BindTaskID
		{
			get
			{
				return bindTaskID_;
			}
			set
			{
				bindTaskID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CInquiryTask()
		{
		}

		[DebuggerNonUserCode]
		public CInquiryTask(CInquiryTask other)
			: this()
		{
			taskID_ = other.taskID_;
			scriptID_ = other.scriptID_;
			inquiryTaskType_ = other.inquiryTaskType_;
			inquiryTextID_ = other.inquiryTextID_;
			num_ = other.num_;
			inquiryTaskConditionList_ = ((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(other.inquiryTaskConditionList_)).Clone();
			bindTaskID_ = other.bindTaskID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CInquiryTask Clone()
		{
			return new CInquiryTask(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CInquiryTask)(this)).Equals((Cfg.Cultivation.CInquiryTask)(other as CInquiryTask));
		}

		[DebuggerNonUserCode]
		public bool Equals(CInquiryTask other)
		{
			int num = ((other == null) ? 3 : 8);
			while (true)
			{
				switch (num)
				{
				case 16:
					num = ((!((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(inquiryTaskConditionList_)).Equals((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(other.inquiryTaskConditionList_))) ? 9 : 12);
					break;
				case 13:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 12:
					num = ((((Cfg.Cultivation.CInquiryTask)(this)).BindTaskID == ((Cfg.Cultivation.CInquiryTask)(other)).BindTaskID) ? 10 : 6);
					break;
				case 11:
					num = ((((Cfg.Cultivation.CInquiryTask)(this)).TaskID != ((Cfg.Cultivation.CInquiryTask)(other)).TaskID) ? 15 : 14);
					break;
				case 8:
					num = ((other != this) ? 11 : 7);
					break;
				case 2:
					num = ((((Cfg.Cultivation.CInquiryTask)(this)).InquiryTextID != ((Cfg.Cultivation.CInquiryTask)(other)).InquiryTextID) ? 5 : 17);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((Cfg.Cultivation.CInquiryTask)(this)).Num == ((Cfg.Cultivation.CInquiryTask)(other)).Num) ? 16 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType == ((Cfg.Cultivation.CInquiryTask)(other)).InquiryTaskType) ? 2 : 1);
					break;
				case 14:
					num = ((((Cfg.Cultivation.CInquiryTask)(this)).ScriptID == ((Cfg.Cultivation.CInquiryTask)(other)).ScriptID) ? 4 : 13);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CInquiryTask)(this)).TaskID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01d7;
				case 8:
					num2 ^= inquiryTaskConditionList_.GetHashCode();
					if (((Cfg.Cultivation.CInquiryTask)(this)).BindTaskID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0222;
				case 2:
					num2 ^= ((Cfg.Cultivation.CInquiryTask)(this)).Num.GetHashCode();
					goto IL_00b5;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType.GetHashCode()));
					goto IL_00f2;
				case 11:
					num2 ^= ((Cfg.Cultivation.CInquiryTask)(this)).ScriptID.GetHashCode();
					goto IL_01cc;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CInquiryTask)(this)).TaskID.GetHashCode()));
					goto IL_01d7;
				case 4:
					if (((Cfg.Cultivation.CInquiryTask)(this)).Num != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b5;
				case 9:
					if (((Cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType != EInquiryTaskType.None)
					{
						num = 13;
						continue;
					}
					goto IL_00f2;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (((Cfg.Cultivation.CInquiryTask)(this)).InquiryTextID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fd;
				case 7:
					num2 ^= ((Cfg.Cultivation.CInquiryTask)(this)).InquiryTextID.GetHashCode();
					goto IL_00fd;
				case 0:
					if (((Cfg.Cultivation.CInquiryTask)(this)).ScriptID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01cc;
				case 5:
					{
						num2 ^= ((Cfg.Cultivation.CInquiryTask)(this)).BindTaskID.GetHashCode();
						goto IL_0222;
					}
					IL_00b5:
					num = 8;
					continue;
					IL_00fd:
					num = 4;
					continue;
					IL_01d7:
					num = 0;
					continue;
					IL_0222:
					num = 3;
					continue;
					IL_01cc:
					num = 9;
					continue;
					IL_00f2:
					num = 10;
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
						goto __obf_state_1040_default;
			__obf_state_1040_1:
				if (((Cfg.Cultivation.CInquiryTask)(this)).ScriptID != 0)
				{
					goto __obf_state_1040_4;
				}
				goto IL_01bc;
			__obf_state_1040_default:
				if (((Cfg.Cultivation.CInquiryTask)(this)).TaskID != 0)
				{
					goto __obf_state_1040_13;
				}
				goto IL_0075;
			__obf_state_1040_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1040_9:
				((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(inquiryTaskConditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoncondition.CultivationConditionBase>)(_repeated_inquiryTaskConditionList_codec));
				if (((Cfg.Cultivation.CInquiryTask)(this)).BindTaskID != 0)
				{
					goto __obf_state_1040_11;
				}
				goto IL_0116;
			__obf_state_1040_2:
				if (((Cfg.Cultivation.CInquiryTask)(this)).InquiryTextID != 0)
				{
					goto __obf_state_1040_8;
				}
				goto IL_005b;
			__obf_state_1040_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryTask)(this)).TaskID));
				goto IL_0075;
			__obf_state_1040_12:
				if (_unknownFields != null)
				{
					goto __obf_state_1040_0;
				}
				return;
			__obf_state_1040_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType));
				goto IL_0100;
			__obf_state_1040_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryTask)(this)).ScriptID));
				goto IL_01bc;
			__obf_state_1040_10:
				if (((Cfg.Cultivation.CInquiryTask)(this)).Num != 0)
				{
					goto __obf_state_1040_7;
				}
				goto IL_010b;
			__obf_state_1040_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryTask)(this)).Num));
				goto IL_010b;
			__obf_state_1040_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryTask)(this)).InquiryTextID));
				goto IL_005b;
			__obf_state_1040_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryTask)(this)).BindTaskID));
				goto IL_0116;
			__obf_state_1040_6:
				{
					if (((Cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType != EInquiryTaskType.None)
					{
						goto __obf_state_1040_5;
					}
					goto IL_0100;
				}
			IL_010b:
				goto __obf_state_1040_9;
			IL_0100:
				goto __obf_state_1040_2;
			IL_01bc:
				goto __obf_state_1040_6;
			IL_0075:
				goto __obf_state_1040_1;
			IL_005b:
				goto __obf_state_1040_10;
			IL_0116:
				goto __obf_state_1040_12;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((Cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType != EInquiryTaskType.None)
					{
						num = 13;
						continue;
					}
					goto IL_02a5;
				case 13:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType))));
					goto IL_02a5;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.CInquiryTask)(this)).TaskID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01f5;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryTask)(this)).InquiryTextID))));
					goto IL_01ea;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(inquiryTaskConditionList_)).CalculateSize((FieldCodec<Cfg.Commoncondition.CultivationConditionBase>)(_repeated_inquiryTaskConditionList_codec));
					if (((Cfg.Cultivation.CInquiryTask)(this)).BindTaskID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_029a;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryTask)(this)).Num))));
					goto IL_005b;
				case 8:
					if (((Cfg.Cultivation.CInquiryTask)(this)).ScriptID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01ca;
				case 4:
					if (((Cfg.Cultivation.CInquiryTask)(this)).Num != 0)
					{
						num = 6;
						continue;
					}
					goto IL_005b;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryTask)(this)).BindTaskID));
					goto IL_029a;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryTask)(this)).ScriptID));
					goto IL_01ca;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryTask)(this)).TaskID))));
					goto IL_01f5;
				case 3:
					{
						if (((Cfg.Cultivation.CInquiryTask)(this)).InquiryTextID != 0)
						{
							num = 10;
							continue;
						}
						goto IL_01ea;
					}
					IL_02a5:
					num = 3;
					continue;
					IL_01f5:
					num = 8;
					continue;
					IL_01ca:
					num = 12;
					continue;
					IL_005b:
					num = 2;
					continue;
					IL_029a:
					num = 1;
					continue;
					IL_01ea:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CInquiryTask other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1041_default;
			__obf_state_1041_2:
				((Cfg.Cultivation.CInquiryTask)(this)).ScriptID = (((Cfg.Cultivation.CInquiryTask)(other)).ScriptID);
				goto IL_014e;
			__obf_state_1041_4:
				((Cfg.Cultivation.CInquiryTask)(this)).InquiryTextID = (((Cfg.Cultivation.CInquiryTask)(other)).InquiryTextID);
				goto IL_017e;
			__obf_state_1041_1:
				if (((Cfg.Cultivation.CInquiryTask)(other)).InquiryTaskType != EInquiryTaskType.None)
				{
					goto __obf_state_1041_0;
				}
				goto IL_0189;
			__obf_state_1041_0:
				((Cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType = (Cfg.Cultivation.EInquiryTaskType)((int)((Cfg.Cultivation.CInquiryTask)(other)).InquiryTaskType);
				goto IL_0189;
			__obf_state_1041_9:
				if (((Cfg.Cultivation.CInquiryTask)(other)).InquiryTextID != 0)
				{
					goto __obf_state_1041_4;
				}
				goto IL_017e;
			__obf_state_1041_11:
				if (((Cfg.Cultivation.CInquiryTask)(other)).ScriptID != 0)
				{
					goto __obf_state_1041_2;
				}
				goto IL_014e;
			__obf_state_1041_7:
				((Cfg.Cultivation.CInquiryTask)(this)).TaskID = (((Cfg.Cultivation.CInquiryTask)(other)).TaskID);
				goto IL_00fb;
			__obf_state_1041_default:
				if (((Cfg.Cultivation.CInquiryTask)(other)).TaskID != 0)
				{
					goto __obf_state_1041_7;
				}
				goto IL_00fb;
			__obf_state_1041_12:
				if (((Cfg.Cultivation.CInquiryTask)(other)).Num != 0)
				{
					goto __obf_state_1041_6;
				}
				goto IL_0111;
			__obf_state_1041_5:
				((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(inquiryTaskConditionList_)).Add((IEnumerable<Cfg.Commoncondition.CultivationConditionBase>)(other.inquiryTaskConditionList_));
				if (((Cfg.Cultivation.CInquiryTask)(other)).BindTaskID != 0)
				{
					goto __obf_state_1041_10;
				}
				goto IL_0093;
			__obf_state_1041_10:
				((Cfg.Cultivation.CInquiryTask)(this)).BindTaskID = (((Cfg.Cultivation.CInquiryTask)(other)).BindTaskID);
				goto IL_0093;
			__obf_state_1041_6:
				((Cfg.Cultivation.CInquiryTask)(this)).Num = (((Cfg.Cultivation.CInquiryTask)(other)).Num);
				goto IL_0111;
			__obf_state_1041_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_014e:
				goto __obf_state_1041_1;
			IL_0093:
				goto __obf_state_1041_8;
			IL_0189:
				goto __obf_state_1041_9;
			IL_0111:
				goto __obf_state_1041_5;
			IL_00fb:
				goto __obf_state_1041_11;
			IL_017e:
				goto __obf_state_1041_12;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_014d;
						}
						num = 14;
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 6 : 4);
						continue;
					case 10:
						((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(inquiryTaskConditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoncondition.CultivationConditionBase>)(_repeated_inquiryTaskConditionList_codec));
						break;
					case 15:
						num = ((num2 != (uint)8) ? 2 : 11);
						continue;
					case 1:
						((Cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType = (Cfg.Cultivation.EInquiryTaskType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 17:
						if (num2 != (uint)56)
						{
							goto IL_014d;
						}
						num = 8;
						continue;
					case 12:
						num = ((num2 <= (uint)ExprUtility.Add((878968331), (-878968291))) ? 9 : 0);
						continue;
					case 0:
						num = ((num2 != (uint)(50)) ? 17 : 10);
						continue;
					case 6:
						((Cfg.Cultivation.CInquiryTask)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Cultivation.CInquiryTask)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 == (uint)(24))
						{
							num = 1;
							continue;
						}
						goto IL_014d;
					default:
						num = ((num2 <= (uint)(24)) ? 15 : 12);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 16;
						continue;
					case 9:
						num = ((num2 == (uint)32) ? 13 : 5);
						continue;
					case 8:
						((Cfg.Cultivation.CInquiryTask)(this)).BindTaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						((Cfg.Cultivation.CInquiryTask)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						{
							((Cfg.Cultivation.CInquiryTask)(this)).InquiryTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_014d:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
