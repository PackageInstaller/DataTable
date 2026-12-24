namespace Cfg.Task
{
	public sealed class CTaskData : IMessage<CTaskData>, IMessage, IEquatable<CTaskData>, IDeepCloneable<CTaskData>, IBufferMessage
	{
		private static readonly MessageParser<CTaskData> _parser = new MessageParser<CTaskData>(() => new CTaskData());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int TypeFieldNumber = 2;

		private global::Cfg.Taskconf.ETaskType type_;

		public const int TextIDFieldNumber = 3;

		private int textID_;

		public const int ResetTypeFieldNumber = 4;

		private global::Cfg.Taskconf.ResetType resetType_;

		public const int AutoRewardFieldNumber = 5;

		private global::Cfg.Taskconf.AutoReward autoReward_;

		public const int TextDescriptionIDFieldNumber = 6;

		private int textDescriptionID_;

		public const int TaskConditionListFieldNumber = 7;

		private static readonly FieldCodec<int> _repeated_taskConditionList_codec = FieldCodec.ForInt32(((uint)(58)));

		private readonly RepeatedField<int> taskConditionList_ = new RepeatedField<int>();

		public const int RewardListFieldNumber = 8;

		private static readonly FieldCodec<Reward> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)66), (MessageParser<Cfg.Task.Reward>)(Cfg.Task.Reward.Parser));

		private readonly RepeatedField<Reward> rewardList_ = new RepeatedField<Reward>();

		[DebuggerNonUserCode]
		public static MessageParser<CTaskData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.CTaskData.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Taskconf.ETaskType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TextID
		{
			get
			{
				return textID_;
			}
			set
			{
				textID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Taskconf.ResetType ResetType
		{
			get
			{
				return resetType_;
			}
			set
			{
				resetType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Taskconf.AutoReward AutoReward
		{
			get
			{
				return autoReward_;
			}
			set
			{
				autoReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TextDescriptionID
		{
			get
			{
				return textDescriptionID_;
			}
			set
			{
				textDescriptionID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> TaskConditionList => taskConditionList_;

		[DebuggerNonUserCode]
		public RepeatedField<Reward> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public CTaskData()
		{
		}

		[DebuggerNonUserCode]
		public CTaskData(CTaskData other)
			: this()
		{
			id_ = other.id_;
			type_ = other.type_;
			textID_ = other.textID_;
			resetType_ = other.resetType_;
			autoReward_ = other.autoReward_;
			textDescriptionID_ = other.textDescriptionID_;
			taskConditionList_ = ((RepeatedField<int>)(other.taskConditionList_)).Clone();
			rewardList_ = ((RepeatedField<Cfg.Task.Reward>)(other.rewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CTaskData Clone()
		{
			return new CTaskData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.CTaskData)(this)).Equals((Cfg.Task.CTaskData)(other as CTaskData));
		}

		[DebuggerNonUserCode]
		public bool Equals(CTaskData other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Task.CTaskData)(this)).TextID != ((Cfg.Task.CTaskData)(other)).TextID) ? 0 : 4);
					break;
				case 17:
					num = (((RepeatedField<Cfg.Task.Reward>)(rewardList_)).Equals((RepeatedField<Cfg.Task.Reward>)(other.rewardList_)) ? 13 : 11);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Task.CTaskData)(this)).TextDescriptionID == ((Cfg.Task.CTaskData)(other)).TextDescriptionID) ? 1 : 10);
					break;
				case 15:
					num = ((((Cfg.Task.CTaskData)(this)).AutoReward == ((Cfg.Task.CTaskData)(other)).AutoReward) ? 9 : 19);
					break;
				case 4:
					num = ((((Cfg.Task.CTaskData)(this)).ResetType == ((Cfg.Task.CTaskData)(other)).ResetType) ? 15 : 14);
					break;
				case 12:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Task.CTaskData)(this)).Type != ((Cfg.Task.CTaskData)(other)).Type) ? 16 : 3);
					break;
				case 7:
					num = ((other == this) ? 2 : 18);
					break;
				default:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Task.CTaskData)(this)).Id == ((Cfg.Task.CTaskData)(other)).Id) ? 8 : 12);
					break;
				case 1:
					num = (((RepeatedField<int>)(taskConditionList_)).Equals((RepeatedField<int>)(other.taskConditionList_)) ? 17 : 6);
					break;
				case 13:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.CTaskData)(this)).ResetType.GetHashCode()));
					goto IL_0265;
				case 1:
					if (((Cfg.Task.CTaskData)(this)).TextID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_022b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.CTaskData)(this)).Id != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00a2;
				case 10:
					num2 ^= ((Cfg.Task.CTaskData)(this)).TextID.GetHashCode();
					goto IL_022b;
				case 4:
					if (((Cfg.Task.CTaskData)(this)).ResetType != global::Cfg.Taskconf.ResetType.No)
					{
						num = 5;
						continue;
					}
					goto IL_0265;
				case 13:
					num2 ^= ((Cfg.Task.CTaskData)(this)).AutoReward.GetHashCode();
					goto IL_01d1;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.CTaskData)(this)).Id.GetHashCode()));
					goto IL_00a2;
				case 8:
					num2 ^= taskConditionList_.GetHashCode();
					num2 ^= rewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 7:
					if (((Cfg.Task.CTaskData)(this)).TextDescriptionID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01e9;
				case 0:
					num2 ^= ((Cfg.Task.CTaskData)(this)).Type.GetHashCode();
					goto IL_00f9;
				case 2:
					num2 ^= ((Cfg.Task.CTaskData)(this)).TextDescriptionID.GetHashCode();
					goto IL_01e9;
				case 3:
					if (((Cfg.Task.CTaskData)(this)).Type != global::Cfg.Taskconf.ETaskType.Main)
					{
						num = 0;
						continue;
					}
					goto IL_00f9;
				case 12:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					{
						if (((Cfg.Task.CTaskData)(this)).AutoReward != global::Cfg.Taskconf.AutoReward.No)
						{
							num = 13;
							continue;
						}
						goto IL_01d1;
					}
					IL_00a2:
					num = 3;
					continue;
					IL_00f9:
					num = 1;
					continue;
					IL_01e9:
					num = 8;
					continue;
					IL_0265:
					num = 6;
					continue;
					IL_01d1:
					num = 7;
					continue;
					IL_022b:
					num = 4;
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
						goto __obf_state_254_default;
			__obf_state_254_6:
				if (((Cfg.Task.CTaskData)(this)).TextID != 0)
				{
					goto __obf_state_254_7;
				}
				goto IL_0090;
			__obf_state_254_10:
				if (((Cfg.Task.CTaskData)(this)).ResetType != global::Cfg.Taskconf.ResetType.No)
				{
					goto __obf_state_254_12;
				}
				goto IL_02b3;
			__obf_state_254_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.CTaskData)(this)).TextDescriptionID));
				goto IL_011f;
			__obf_state_254_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.CTaskData)(this)).AutoReward));
				goto IL_012a;
			__obf_state_254_13:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_254_5:
				((RepeatedField<int>)(taskConditionList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_taskConditionList_codec));
				((RepeatedField<Cfg.Task.Reward>)(rewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Task.Reward>)(_repeated_rewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_254_13;
				}
				return;
			__obf_state_254_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.CTaskData)(this)).ResetType));
				goto IL_02b3;
			__obf_state_254_3:
				if (((Cfg.Task.CTaskData)(this)).AutoReward != global::Cfg.Taskconf.AutoReward.No)
				{
					goto __obf_state_254_1;
				}
				goto IL_012a;
			__obf_state_254_2:
				if (((Cfg.Task.CTaskData)(this)).TextDescriptionID != 0)
				{
					goto __obf_state_254_0;
				}
				goto IL_011f;
			__obf_state_254_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.CTaskData)(this)).TextID));
				goto IL_0090;
			__obf_state_254_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.CTaskData)(this)).Type));
				goto IL_007d;
			__obf_state_254_default:
				if (((Cfg.Task.CTaskData)(this)).Id != 0)
				{
					goto __obf_state_254_11;
				}
				goto IL_0085;
			__obf_state_254_8:
				if (((Cfg.Task.CTaskData)(this)).Type != global::Cfg.Taskconf.ETaskType.Main)
				{
					goto __obf_state_254_4;
				}
				goto IL_007d;
			__obf_state_254_11:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.CTaskData)(this)).Id));
					goto IL_0085;
				}
			IL_011f:
				goto __obf_state_254_5;
			IL_0085:
				goto __obf_state_254_8;
			IL_007d:
				goto __obf_state_254_6;
			IL_0090:
				goto __obf_state_254_10;
			IL_02b3:
				goto __obf_state_254_3;
			IL_012a:
				goto __obf_state_254_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.CTaskData)(this)).Type));
					goto IL_0294;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.CTaskData)(this)).AutoReward));
					goto IL_0208;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.CTaskData)(this)).ResetType));
					goto IL_0106;
				default:
					num2 = 0;
					if (((Cfg.Task.CTaskData)(this)).Id != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00dd;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(taskConditionList_)).CalculateSize((FieldCodec<int>)(_repeated_taskConditionList_codec))));
					num2 += ((RepeatedField<Cfg.Task.Reward>)(rewardList_)).CalculateSize((FieldCodec<Cfg.Task.Reward>)(_repeated_rewardList_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.CTaskData)(this)).TextID));
					goto IL_02aa;
				case 10:
					if (((Cfg.Task.CTaskData)(this)).AutoReward != global::Cfg.Taskconf.AutoReward.No)
					{
						num = 11;
						continue;
					}
					goto IL_0208;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.CTaskData)(this)).TextDescriptionID));
					goto IL_0162;
				case 9:
					if (((Cfg.Task.CTaskData)(this)).TextDescriptionID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0162;
				case 6:
					if (((Cfg.Task.CTaskData)(this)).TextID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02aa;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.CTaskData)(this)).Id));
					goto IL_00dd;
				case 12:
					if (((Cfg.Task.CTaskData)(this)).ResetType != global::Cfg.Taskconf.ResetType.No)
					{
						num = 13;
						continue;
					}
					goto IL_0106;
				case 3:
					{
						if (((Cfg.Task.CTaskData)(this)).Type != global::Cfg.Taskconf.ETaskType.Main)
						{
							num = 1;
							continue;
						}
						goto IL_0294;
					}
					IL_00dd:
					num = 3;
					continue;
					IL_0106:
					num = 10;
					continue;
					IL_0162:
					num = 2;
					continue;
					IL_0208:
					num = 9;
					continue;
					IL_02aa:
					num = 12;
					continue;
					IL_0294:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CTaskData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_255_default;
			__obf_state_255_2:
				if (((Cfg.Task.CTaskData)(other)).ResetType != global::Cfg.Taskconf.ResetType.No)
				{
					goto __obf_state_255_7;
				}
				goto IL_015f;
			__obf_state_255_12:
				((Cfg.Task.CTaskData)(this)).TextDescriptionID = (((Cfg.Task.CTaskData)(other)).TextDescriptionID);
				goto IL_00b4;
			__obf_state_255_4:
				((Cfg.Task.CTaskData)(this)).Id = (((Cfg.Task.CTaskData)(other)).Id);
				goto IL_00ca;
			__obf_state_255_11:
				if (((Cfg.Task.CTaskData)(other)).TextID != 0)
				{
					goto __obf_state_255_6;
				}
				goto IL_016a;
			__obf_state_255_0:
				if (((Cfg.Task.CTaskData)(other)).TextDescriptionID != 0)
				{
					goto __obf_state_255_12;
				}
				goto IL_00b4;
			__obf_state_255_7:
				((Cfg.Task.CTaskData)(this)).ResetType = (Cfg.Taskconf.ResetType)((int)((Cfg.Task.CTaskData)(other)).ResetType);
				goto IL_015f;
			__obf_state_255_default:
				if (((Cfg.Task.CTaskData)(other)).Id != 0)
				{
					goto __obf_state_255_4;
				}
				goto IL_00ca;
			__obf_state_255_8:
				((Cfg.Task.CTaskData)(this)).AutoReward = (Cfg.Taskconf.AutoReward)((int)((Cfg.Task.CTaskData)(other)).AutoReward);
				goto IL_004a;
			__obf_state_255_10:
				if (((Cfg.Task.CTaskData)(other)).AutoReward != global::Cfg.Taskconf.AutoReward.No)
				{
					goto __obf_state_255_8;
				}
				goto IL_004a;
			__obf_state_255_1:
				((Cfg.Task.CTaskData)(this)).Type = (Cfg.Taskconf.ETaskType)((int)((Cfg.Task.CTaskData)(other)).Type);
				goto IL_01cd;
			__obf_state_255_6:
				((Cfg.Task.CTaskData)(this)).TextID = (((Cfg.Task.CTaskData)(other)).TextID);
				goto IL_016a;
			__obf_state_255_3:
				if (((Cfg.Task.CTaskData)(other)).Type != global::Cfg.Taskconf.ETaskType.Main)
				{
					goto __obf_state_255_1;
				}
				goto IL_01cd;
			__obf_state_255_5:
				{
					((RepeatedField<int>)(taskConditionList_)).Add((IEnumerable<int>)(other.taskConditionList_));
					((RepeatedField<Cfg.Task.Reward>)(rewardList_)).Add((IEnumerable<Cfg.Task.Reward>)(other.rewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ca:
				goto __obf_state_255_3;
			IL_01cd:
				goto __obf_state_255_11;
			IL_004a:
				goto __obf_state_255_0;
			IL_00b4:
				goto __obf_state_255_5;
			IL_015f:
				goto __obf_state_255_10;
			IL_016a:
				goto __obf_state_255_2;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 15:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 17 : 14);
						continue;
					case 12:
						if (num2 != (uint)66)
						{
							goto IL_0076;
						}
						num = 20;
						continue;
					case 1:
						if (num2 != (uint)56)
						{
							num = 18;
							continue;
						}
						goto IL_01de;
					case 3:
						((Cfg.Task.CTaskData)(this)).TextDescriptionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((RepeatedField<int>)(taskConditionList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_taskConditionList_codec));
						break;
					case 18:
						if (num2 != (uint)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							num = 12;
							continue;
						}
						goto IL_01de;
					case 11:
						((Cfg.Task.CTaskData)(this)).AutoReward = (Cfg.Taskconf.AutoReward)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 11 : 0);
						continue;
					case 0:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0076;
						}
						num = 3;
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 19;
						continue;
					case 21:
						num = ((num2 <= (uint)16) ? 10 : 15);
						continue;
					case 14:
						((Cfg.Task.CTaskData)(this)).TextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						((Cfg.Task.CTaskData)(this)).Type = (Cfg.Taskconf.ETaskType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 17:
						if (num2 == (uint)32)
						{
							num = 7;
							continue;
						}
						goto IL_0076;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((Cfg.Task.CTaskData)(this)).ResetType = (Cfg.Taskconf.ResetType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						if (num2 == (uint)16)
						{
							num = 16;
							continue;
						}
						goto IL_0076;
					case 20:
						((RepeatedField<Cfg.Task.Reward>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Task.Reward>)(_repeated_rewardList_codec));
						break;
					case 10:
						num = ((num2 == (uint)8) ? 13 : 6);
						continue;
					case 13:
						((Cfg.Task.CTaskData)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)32) ? 8 : 21);
						continue;
					case 8:
						{
							num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 1 : 2);
							continue;
						}
						IL_01de:
						num = 4;
						continue;
						IL_0076:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
