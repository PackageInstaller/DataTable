namespace Cfg.Taskconf
{
	public sealed class CTaskData : IMessage<CTaskData>, IMessage, IEquatable<CTaskData>, IDeepCloneable<CTaskData>, IBufferMessage
	{
		private static readonly MessageParser<CTaskData> _parser = new MessageParser<CTaskData>(() => new CTaskData());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int TypeFieldNumber = 2;

		private ETaskType type_;

		public const int TextIDFieldNumber = 3;

		private int textID_;

		public const int ResetTypeFieldNumber = 4;

		private ResetType resetType_;

		public const int AutoRewardFieldNumber = 5;

		private AutoReward autoReward_;

		public const int TextDescriptionIDFieldNumber = 6;

		private int textDescriptionID_;

		public const int PreTaskListFieldNumber = 7;

		private static readonly FieldCodec<int> _repeated_preTaskList_codec = FieldCodec.ForInt32(((uint)(58)));

		private readonly RepeatedField<int> preTaskList_ = new RepeatedField<int>();

		public const int SubTaskListFieldNumber = 8;

		private static readonly FieldCodec<int> _repeated_subTaskList_codec = FieldCodec.ForInt32(((uint)66));

		private readonly RepeatedField<int> subTaskList_ = new RepeatedField<int>();

		public const int TaskConditionListFieldNumber = 9;

		private static readonly FieldCodec<int> _repeated_taskConditionList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Xor((568831901), (568831959))));

		private readonly RepeatedField<int> taskConditionList_ = new RepeatedField<int>();

		public const int RewardListFieldNumber = 10;

		private static readonly FieldCodec<Reward> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)82), (MessageParser<Cfg.Taskconf.Reward>)(Cfg.Taskconf.Reward.Parser));

		private readonly RepeatedField<Reward> rewardList_ = new RepeatedField<Reward>();

		[DebuggerNonUserCode]
		public static MessageParser<CTaskData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.CTaskData.Descriptor;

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
		public ETaskType Type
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
		public ResetType ResetType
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
		public AutoReward AutoReward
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
		public RepeatedField<int> PreTaskList => preTaskList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> SubTaskList => subTaskList_;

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
			preTaskList_ = ((RepeatedField<int>)(other.preTaskList_)).Clone();
			subTaskList_ = ((RepeatedField<int>)(other.subTaskList_)).Clone();
			taskConditionList_ = ((RepeatedField<int>)(other.taskConditionList_)).Clone();
			rewardList_ = ((RepeatedField<Cfg.Taskconf.Reward>)(other.rewardList_)).Clone();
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
			return ((Cfg.Taskconf.CTaskData)(this)).Equals((Cfg.Taskconf.CTaskData)(other as CTaskData));
		}

		[DebuggerNonUserCode]
		public bool Equals(CTaskData other)
		{
			int num = ((other == null) ? 10 : 23);
			while (true)
			{
				switch (num)
				{
				case 21:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 12:
					num = ((((Cfg.Taskconf.CTaskData)(this)).Type != ((Cfg.Taskconf.CTaskData)(other)).Type) ? 17 : 1);
					break;
				case 8:
					return (byte)(0) != 0;
				case 4:
					num = ((!((RepeatedField<int>)(preTaskList_)).Equals((RepeatedField<int>)(other.preTaskList_))) ? 5 : 3);
					break;
				case 23:
					num = ((other != this) ? 6 : 21);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((!((RepeatedField<int>)(taskConditionList_)).Equals((RepeatedField<int>)(other.taskConditionList_))) ? 18 : 0);
					break;
				case 0:
					num = ((!((RepeatedField<Cfg.Taskconf.Reward>)(rewardList_)).Equals((RepeatedField<Cfg.Taskconf.Reward>)(other.rewardList_))) ? 9 : 14);
					break;
				case 5:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Taskconf.CTaskData)(this)).TextDescriptionID == ((Cfg.Taskconf.CTaskData)(other)).TextDescriptionID) ? 4 : 2);
					break;
				case 3:
					num = ((!((RepeatedField<int>)(subTaskList_)).Equals((RepeatedField<int>)(other.subTaskList_))) ? 15 : 19);
					break;
				case 6:
					num = ((((Cfg.Taskconf.CTaskData)(this)).Id != ((Cfg.Taskconf.CTaskData)(other)).Id) ? 22 : 12);
					break;
				case 1:
					num = ((((Cfg.Taskconf.CTaskData)(this)).TextID == ((Cfg.Taskconf.CTaskData)(other)).TextID) ? 11 : 8);
					break;
				case 20:
					num = ((((Cfg.Taskconf.CTaskData)(this)).AutoReward == ((Cfg.Taskconf.CTaskData)(other)).AutoReward) ? 13 : 7);
					break;
				case 9:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Taskconf.CTaskData)(this)).ResetType != ((Cfg.Taskconf.CTaskData)(other)).ResetType) ? 16 : 20);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((Cfg.Taskconf.CTaskData)(this)).Type.GetHashCode();
					goto IL_0129;
				case 12:
					if (((Cfg.Taskconf.CTaskData)(this)).ResetType != ResetType.No)
					{
						num = 4;
						continue;
					}
					goto IL_021e;
				case 3:
					if (((Cfg.Taskconf.CTaskData)(this)).Type != ETaskType.Main)
					{
						num = 1;
						continue;
					}
					goto IL_0129;
				case 0:
					if (((Cfg.Taskconf.CTaskData)(this)).TextID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01fd;
				case 10:
					num2 ^= preTaskList_.GetHashCode();
					num2 ^= subTaskList_.GetHashCode();
					num2 ^= taskConditionList_.GetHashCode();
					num2 ^= rewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 13:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					num2 ^= ((Cfg.Taskconf.CTaskData)(this)).Id.GetHashCode();
					goto IL_011d;
				case 4:
					num2 ^= ((Cfg.Taskconf.CTaskData)(this)).ResetType.GetHashCode();
					goto IL_021e;
				case 9:
					if (((Cfg.Taskconf.CTaskData)(this)).TextDescriptionID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_027b;
				case 8:
					num2 ^= ((Cfg.Taskconf.CTaskData)(this)).TextDescriptionID.GetHashCode();
					goto IL_027b;
				case 5:
					num2 ^= ((Cfg.Taskconf.CTaskData)(this)).AutoReward.GetHashCode();
					goto IL_0135;
				case 7:
					if (((Cfg.Taskconf.CTaskData)(this)).AutoReward != AutoReward.No)
					{
						num = 5;
						continue;
					}
					goto IL_0135;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.CTaskData)(this)).Id != 0)
					{
						num = 6;
						continue;
					}
					goto IL_011d;
				case 11:
					{
						num2 ^= ((Cfg.Taskconf.CTaskData)(this)).TextID.GetHashCode();
						goto IL_01fd;
					}
					IL_0135:
					num = 9;
					continue;
					IL_027b:
					num = 10;
					continue;
					IL_011d:
					num = 3;
					continue;
					IL_0129:
					num = 0;
					continue;
					IL_021e:
					num = 7;
					continue;
					IL_01fd:
					num = 12;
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
						goto __obf_state_45_default;
			__obf_state_45_10:
				if (((Cfg.Taskconf.CTaskData)(this)).ResetType != ResetType.No)
				{
					goto __obf_state_45_4;
				}
				goto IL_02df;
			__obf_state_45_9:
				if (((Cfg.Taskconf.CTaskData)(this)).Type != ETaskType.Main)
				{
					goto __obf_state_45_5;
				}
				goto IL_0223;
			__obf_state_45_2:
				((RepeatedField<int>)(preTaskList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_preTaskList_codec));
				((RepeatedField<int>)(subTaskList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_subTaskList_codec));
				((RepeatedField<int>)(taskConditionList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_taskConditionList_codec));
				((RepeatedField<Cfg.Taskconf.Reward>)(rewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Taskconf.Reward>)(_repeated_rewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_45_0;
				}
				return;
			__obf_state_45_1:
				if (((Cfg.Taskconf.CTaskData)(this)).AutoReward != AutoReward.No)
				{
					goto __obf_state_45_3;
				}
				goto IL_02c9;
			__obf_state_45_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.CTaskData)(this)).AutoReward));
				goto IL_02c9;
			__obf_state_45_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.CTaskData)(this)).Type));
				goto IL_0223;
			__obf_state_45_12:
				if (((Cfg.Taskconf.CTaskData)(this)).TextDescriptionID != 0)
				{
					goto __obf_state_45_13;
				}
				goto IL_0083;
			__obf_state_45_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_45_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.CTaskData)(this)).Id));
				goto IL_0206;
			__obf_state_45_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.CTaskData)(this)).ResetType));
				goto IL_02df;
			__obf_state_45_default:
				if (((Cfg.Taskconf.CTaskData)(this)).Id != 0)
				{
					goto __obf_state_45_11;
				}
				goto IL_0206;
			__obf_state_45_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.CTaskData)(this)).TextDescriptionID));
				goto IL_0083;
			__obf_state_45_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.CTaskData)(this)).TextID));
				goto IL_02be;
			__obf_state_45_8:
				{
					if (((Cfg.Taskconf.CTaskData)(this)).TextID != 0)
					{
						goto __obf_state_45_7;
					}
					goto IL_02be;
				}
			IL_02be:
				goto __obf_state_45_10;
			IL_0206:
				goto __obf_state_45_9;
			IL_02df:
				goto __obf_state_45_1;
			IL_0083:
				goto __obf_state_45_2;
			IL_0223:
				goto __obf_state_45_8;
			IL_02c9:
				goto __obf_state_45_12;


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
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.CTaskData)(this)).Type))));
					goto IL_0299;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.CTaskData)(this)).Id != 0)
					{
						num = 7;
						continue;
					}
					goto IL_030a;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (((Cfg.Taskconf.CTaskData)(this)).TextID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0156;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.CTaskData)(this)).TextDescriptionID));
					goto IL_00c4;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.CTaskData)(this)).AutoReward))))));
					goto IL_02cc;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.CTaskData)(this)).Id));
					goto IL_030a;
				case 10:
					if (((Cfg.Taskconf.CTaskData)(this)).TextDescriptionID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00c4;
				case 6:
					num2 += ((RepeatedField<int>)(preTaskList_)).CalculateSize((FieldCodec<int>)(_repeated_preTaskList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(subTaskList_)).CalculateSize((FieldCodec<int>)(_repeated_subTaskList_codec))));
					num2 += ((RepeatedField<int>)(taskConditionList_)).CalculateSize((FieldCodec<int>)(_repeated_taskConditionList_codec));
					num2 += ((RepeatedField<Cfg.Taskconf.Reward>)(rewardList_)).CalculateSize((FieldCodec<Cfg.Taskconf.Reward>)(_repeated_rewardList_codec));
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.CTaskData)(this)).TextID))));
					goto IL_0156;
				case 9:
					if (((Cfg.Taskconf.CTaskData)(this)).Type != ETaskType.Main)
					{
						num = 2;
						continue;
					}
					goto IL_0299;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.CTaskData)(this)).ResetType))));
					goto IL_00e1;
				case 1:
					if (((Cfg.Taskconf.CTaskData)(this)).AutoReward != AutoReward.No)
					{
						num = 13;
						continue;
					}
					goto IL_02cc;
				case 3:
					{
						if (((Cfg.Taskconf.CTaskData)(this)).ResetType != ResetType.No)
						{
							num = 0;
							continue;
						}
						goto IL_00e1;
					}
					IL_0156:
					num = 3;
					continue;
					IL_00e1:
					num = 1;
					continue;
					IL_0299:
					num = 8;
					continue;
					IL_030a:
					num = 9;
					continue;
					IL_02cc:
					num = 10;
					continue;
					IL_00c4:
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
						goto __obf_state_46_default;
			__obf_state_46_2:
				if (((Cfg.Taskconf.CTaskData)(other)).ResetType != ResetType.No)
				{
					goto __obf_state_46_10;
				}
				goto IL_0047;
			__obf_state_46_7:
				((Cfg.Taskconf.CTaskData)(this)).TextID = (((Cfg.Taskconf.CTaskData)(other)).TextID);
				goto IL_00bb;
			__obf_state_46_8:
				((Cfg.Taskconf.CTaskData)(this)).Id = (((Cfg.Taskconf.CTaskData)(other)).Id);
				goto IL_00b0;
			__obf_state_46_default:
				if (((Cfg.Taskconf.CTaskData)(other)).Id != 0)
				{
					goto __obf_state_46_8;
				}
				goto IL_00b0;
			__obf_state_46_11:
				if (((Cfg.Taskconf.CTaskData)(other)).Type != ETaskType.Main)
				{
					goto __obf_state_46_12;
				}
				goto IL_00c6;
			__obf_state_46_9:
				((Cfg.Taskconf.CTaskData)(this)).TextDescriptionID = (((Cfg.Taskconf.CTaskData)(other)).TextDescriptionID);
				goto IL_013b;
			__obf_state_46_4:
				if (((Cfg.Taskconf.CTaskData)(other)).TextDescriptionID != 0)
				{
					goto __obf_state_46_9;
				}
				goto IL_013b;
			__obf_state_46_1:
				((Cfg.Taskconf.CTaskData)(this)).AutoReward = (Cfg.Taskconf.AutoReward)((int)((Cfg.Taskconf.CTaskData)(other)).AutoReward);
				goto IL_0096;
			__obf_state_46_5:
				if (((Cfg.Taskconf.CTaskData)(other)).TextID != 0)
				{
					goto __obf_state_46_7;
				}
				goto IL_00bb;
			__obf_state_46_6:
				if (((Cfg.Taskconf.CTaskData)(other)).AutoReward != AutoReward.No)
				{
					goto __obf_state_46_1;
				}
				goto IL_0096;
			__obf_state_46_12:
				((Cfg.Taskconf.CTaskData)(this)).Type = (Cfg.Taskconf.ETaskType)((int)((Cfg.Taskconf.CTaskData)(other)).Type);
				goto IL_00c6;
			__obf_state_46_10:
				((Cfg.Taskconf.CTaskData)(this)).ResetType = (Cfg.Taskconf.ResetType)((int)((Cfg.Taskconf.CTaskData)(other)).ResetType);
				goto IL_0047;
			__obf_state_46_0:
				{
					((RepeatedField<int>)(preTaskList_)).Add((IEnumerable<int>)(other.preTaskList_));
					((RepeatedField<int>)(subTaskList_)).Add((IEnumerable<int>)(other.subTaskList_));
					((RepeatedField<int>)(taskConditionList_)).Add((IEnumerable<int>)(other.taskConditionList_));
					((RepeatedField<Cfg.Taskconf.Reward>)(rewardList_)).Add((IEnumerable<Cfg.Taskconf.Reward>)(other.rewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b0:
				goto __obf_state_46_11;
			IL_0096:
				goto __obf_state_46_4;
			IL_00bb:
				goto __obf_state_46_2;
			IL_013b:
				goto __obf_state_46_0;
			IL_00c6:
				goto __obf_state_46_5;
			IL_0047:
				goto __obf_state_46_6;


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
				int num = 21;
				while (true)
				{
					switch (num)
					{
					case 20:
						num = ((num2 <= (uint)64) ? 19 : 14);
						continue;
					case 22:
						((RepeatedField<int>)(subTaskList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_subTaskList_codec));
						break;
					case 19:
						if (num2 != (uint)56)
						{
							num = 15;
							continue;
						}
						goto IL_028b;
					case 11:
						if (num2 == (uint)72)
						{
							goto IL_018f;
						}
						goto IL_01c2;
					case 14:
						num = ((num2 <= (uint)72) ? 7 : 0);
						continue;
					case 6:
						num = ((num2 == (uint)8) ? 18 : 23);
						continue;
					case 26:
						((RepeatedField<int>)(taskConditionList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_taskConditionList_codec));
						break;
					case 7:
						if (num2 != (uint)66)
						{
							num = 11;
							continue;
						}
						goto IL_032c;
					case 2:
						if (num2 != (uint)64)
						{
							goto IL_01c2;
						}
						goto IL_032c;
					case 25:
						((Cfg.Taskconf.CTaskData)(this)).AutoReward = (Cfg.Taskconf.AutoReward)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						((Cfg.Taskconf.CTaskData)(this)).TextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)32) ? 9 : 13);
						continue;
					case 8:
						((Cfg.Taskconf.CTaskData)(this)).Type = (Cfg.Taskconf.ETaskType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 15:
						if (num2 != (uint)(58))
						{
							num = 2;
							continue;
						}
						goto IL_028b;
					case 13:
						((Cfg.Taskconf.CTaskData)(this)).ResetType = (Cfg.Taskconf.ResetType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 21:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 28;
						continue;
					case 23:
						num = ((num2 != (uint)16) ? 3 : 8);
						continue;
					case 9:
						num = ((num2 == (uint)(40)) ? 25 : 17);
						continue;
					case 3:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 12;
							continue;
						}
						goto IL_01c2;
					case 27:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 24;
							continue;
						}
						goto IL_01c2;
					case 18:
						((Cfg.Taskconf.CTaskData)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 5;
							continue;
						}
						goto IL_018f;
					case 5:
						if (num2 == (uint)82)
						{
							num = 16;
							continue;
						}
						goto IL_01c2;
					case 16:
						((RepeatedField<Cfg.Taskconf.Reward>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Taskconf.Reward>)(_repeated_rewardList_codec));
						break;
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 1 : 20);
						continue;
					case 24:
						((Cfg.Taskconf.CTaskData)(this)).TextDescriptionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 4 : 6);
						continue;
					case 10:
						{
							((RepeatedField<int>)(preTaskList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_preTaskList_codec));
							break;
						}
						IL_01c2:
						num = 27;
						continue;
						IL_018f:
						num = 26;
						continue;
						IL_032c:
						num = 22;
						continue;
						IL_028b:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
