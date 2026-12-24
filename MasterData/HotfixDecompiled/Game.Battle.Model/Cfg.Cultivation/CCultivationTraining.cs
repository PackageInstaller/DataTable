namespace Cfg.Cultivation
{
	public sealed class CCultivationTraining : IMessage<CCultivationTraining>, IMessage, IEquatable<CCultivationTraining>, IDeepCloneable<CCultivationTraining>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationTraining> _parser = new MessageParser<CCultivationTraining>(() => new CCultivationTraining());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int PoolIDFieldNumber = 2;

		private int poolID_;

		public const int TypeFieldNumber = 3;

		private ETrainingType type_;

		public const int BasicPressureFieldNumber = 4;

		private int basicPressure_;

		public const int RewardListFieldNumber = 5;

		private static readonly FieldCodec<Reward> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<Cfg.Cultivation.Reward>)(Cfg.Cultivation.Reward.Parser));

		private readonly RepeatedField<Reward> rewardList_ = new RepeatedField<Reward>();

		public const int ExtraRewardListFieldNumber = 6;

		private static readonly FieldCodec<Reward> _repeated_extraRewardList_codec = FieldCodec.ForMessage(((uint)(50)), (MessageParser<Cfg.Cultivation.Reward>)(Cfg.Cultivation.Reward.Parser));

		private readonly RepeatedField<Reward> extraRewardList_ = new RepeatedField<Reward>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationTraining> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[58];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationTraining.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PoolID
		{
			get
			{
				return poolID_;
			}
			set
			{
				poolID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ETrainingType Type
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
		public int BasicPressure
		{
			get
			{
				return basicPressure_;
			}
			set
			{
				basicPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<Reward> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public RepeatedField<Reward> ExtraRewardList => extraRewardList_;

		[DebuggerNonUserCode]
		public CCultivationTraining()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationTraining(CCultivationTraining other)
			: this()
		{
			iD_ = other.iD_;
			poolID_ = other.poolID_;
			type_ = other.type_;
			basicPressure_ = other.basicPressure_;
			rewardList_ = ((RepeatedField<Cfg.Cultivation.Reward>)(other.rewardList_)).Clone();
			extraRewardList_ = ((RepeatedField<Cfg.Cultivation.Reward>)(other.extraRewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationTraining Clone()
		{
			return new CCultivationTraining(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationTraining)(this)).Equals((CCultivationTraining)(other as CCultivationTraining));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationTraining other)
		{
			int num = ((other == null) ? 12 : 13);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((CCultivationTraining)(this)).ID != ((CCultivationTraining)(other)).ID) ? 15 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((((CCultivationTraining)(this)).PoolID != ((CCultivationTraining)(other)).PoolID) ? 0 : 10);
					break;
				case 13:
					num = ((other != this) ? 8 : 4);
					break;
				case 6:
					num = ((!((RepeatedField<Cfg.Cultivation.Reward>)(rewardList_)).Equals((RepeatedField<Cfg.Cultivation.Reward>)(other.rewardList_))) ? 9 : 11);
					break;
				case 4:
					return (byte)(1) != 0;
				case 15:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((((CCultivationTraining)(this)).BasicPressure != ((CCultivationTraining)(other)).BasicPressure) ? 2 : 6);
					break;
				case 10:
					num = ((((CCultivationTraining)(this)).Type == ((CCultivationTraining)(other)).Type) ? 14 : 3);
					break;
				case 11:
					num = (((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).Equals((RepeatedField<Cfg.Cultivation.Reward>)(other.extraRewardList_)) ? 1 : 7);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Xor((num2), (rewardList_.GetHashCode()));
					num2 ^= extraRewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 6:
					num2 ^= ((CCultivationTraining)(this)).Type.GetHashCode();
					goto IL_00fb;
				case 8:
					num2 = ExprUtility.Xor((num2), (((CCultivationTraining)(this)).PoolID.GetHashCode()));
					goto IL_00f0;
				case 9:
					num2 ^= ((CCultivationTraining)(this)).BasicPressure.GetHashCode();
					goto IL_007e;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((CCultivationTraining)(this)).Type != ETrainingType.Physical)
					{
						num = 6;
						continue;
					}
					goto IL_00fb;
				case 3:
					if (((CCultivationTraining)(this)).PoolID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00f0;
				case 1:
					num2 ^= ((CCultivationTraining)(this)).ID.GetHashCode();
					goto IL_0076;
				default:
					num2 = 1;
					if (((CCultivationTraining)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0076;
				case 4:
					{
						if (((CCultivationTraining)(this)).BasicPressure != 0)
						{
							num = 9;
							continue;
						}
						goto IL_007e;
					}
					IL_00f0:
					num = 2;
					continue;
					IL_0076:
					num = 3;
					continue;
					IL_00fb:
					num = 4;
					continue;
					IL_007e:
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
						goto __obf_state_1011_default;
			__obf_state_1011_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationTraining)(this)).Type));
				goto IL_018b;
			__obf_state_1011_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationTraining)(this)).BasicPressure));
				goto IL_01be;
			__obf_state_1011_default:
				if (((CCultivationTraining)(this)).ID != 0)
				{
					goto __obf_state_1011_8;
				}
				goto IL_01d4;
			__obf_state_1011_6:
				if (((CCultivationTraining)(this)).PoolID != 0)
				{
					goto __obf_state_1011_7;
				}
				goto IL_01c9;
			__obf_state_1011_1:
				if (((CCultivationTraining)(this)).Type != ETrainingType.Physical)
				{
					goto __obf_state_1011_3;
				}
				goto IL_018b;
			__obf_state_1011_5:
				if (((CCultivationTraining)(this)).BasicPressure != 0)
				{
					goto __obf_state_1011_9;
				}
				goto IL_01be;
			__obf_state_1011_2:
				((RepeatedField<Cfg.Cultivation.Reward>)(rewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.Reward>)(_repeated_rewardList_codec));
				((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.Reward>)(_repeated_extraRewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1011_4;
				}
				return;
			__obf_state_1011_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1011_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationTraining)(this)).PoolID));
				goto IL_01c9;
			__obf_state_1011_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationTraining)(this)).ID));
					goto IL_01d4;
				}
			IL_01d4:
				goto __obf_state_1011_6;
			IL_01be:
				goto __obf_state_1011_2;
			IL_01c9:
				goto __obf_state_1011_1;
			IL_018b:
				goto __obf_state_1011_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((CCultivationTraining)(this)).BasicPressure != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0039;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationTraining)(this)).ID))));
					goto IL_020f;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((CCultivationTraining)(this)).ID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_020f;
				case 5:
					if (((CCultivationTraining)(this)).PoolID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0060;
				case 1:
					if (((CCultivationTraining)(this)).Type != ETrainingType.Physical)
					{
						num = 9;
						continue;
					}
					goto IL_0058;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationTraining)(this)).BasicPressure))));
					goto IL_0039;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationTraining)(this)).Type))));
					goto IL_0058;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CCultivationTraining)(this)).PoolID))));
					goto IL_0060;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.Reward>)(rewardList_)).CalculateSize((FieldCodec<Cfg.Cultivation.Reward>)(_repeated_rewardList_codec))));
						num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).CalculateSize((FieldCodec<Cfg.Cultivation.Reward>)(_repeated_extraRewardList_codec))));
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_020f:
					num = 5;
					continue;
					IL_0058:
					num = 4;
					continue;
					IL_0060:
					num = 1;
					continue;
					IL_0039:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationTraining other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1012_default;
			__obf_state_1012_5:
				if (((CCultivationTraining)(other)).BasicPressure != 0)
				{
					goto __obf_state_1012_6;
				}
				goto IL_00f8;
			__obf_state_1012_1:
				if (((CCultivationTraining)(other)).PoolID != 0)
				{
					goto __obf_state_1012_8;
				}
				goto IL_0037;
			__obf_state_1012_2:
				if (((CCultivationTraining)(other)).Type != ETrainingType.Physical)
				{
					goto __obf_state_1012_0;
				}
				goto IL_00d5;
			__obf_state_1012_default:
				if (((CCultivationTraining)(other)).ID != 0)
				{
					goto __obf_state_1012_3;
				}
				goto IL_00ca;
			__obf_state_1012_6:
				((CCultivationTraining)(this)).BasicPressure = (((CCultivationTraining)(other)).BasicPressure);
				goto IL_00f8;
			__obf_state_1012_3:
				((CCultivationTraining)(this)).ID = (((CCultivationTraining)(other)).ID);
				goto IL_00ca;
			__obf_state_1012_0:
				((CCultivationTraining)(this)).Type = (Cfg.Cultivation.ETrainingType)((int)((CCultivationTraining)(other)).Type);
				goto IL_00d5;
			__obf_state_1012_8:
				((CCultivationTraining)(this)).PoolID = (((CCultivationTraining)(other)).PoolID);
				goto IL_0037;
			__obf_state_1012_4:
				{
					((RepeatedField<Cfg.Cultivation.Reward>)(rewardList_)).Add((IEnumerable<Cfg.Cultivation.Reward>)(other.rewardList_));
					((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).Add((IEnumerable<Cfg.Cultivation.Reward>)(other.extraRewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_1012_2;
			IL_00ca:
				goto __obf_state_1012_1;
			IL_00d5:
				goto __obf_state_1012_5;
			IL_00f8:
				goto __obf_state_1012_4;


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
					case 4:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							goto IL_01ec;
						}
						num = 9;
						continue;
					case 14:
						num = ((num2 == (uint)8) ? 6 : 8);
						continue;
					case 9:
						((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.Reward>)(_repeated_extraRewardList_codec));
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					default:
						num = ((num2 <= (uint)(24)) ? 14 : 13);
						continue;
					case 1:
						((CCultivationTraining)(this)).PoolID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((RepeatedField<Cfg.Cultivation.Reward>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.Reward>)(_repeated_rewardList_codec));
						break;
					case 12:
						num = ((num2 != (uint)(42)) ? 4 : 3);
						continue;
					case 6:
						((CCultivationTraining)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						num = ((num2 == (uint)32) ? 0 : 12);
						continue;
					case 8:
						num = ((num2 == (uint)16) ? 1 : 10);
						continue;
					case 11:
						((CCultivationTraining)(this)).Type = (Cfg.Cultivation.ETrainingType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((CCultivationTraining)(this)).BasicPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						{
							if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
							{
								goto IL_01ec;
							}
							num = 11;
							continue;
						}
						IL_01ec:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
