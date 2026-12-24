namespace Vcm.Protocol
{
	public sealed class ZoneCommissionPregenReward : IMessage<ZoneCommissionPregenReward>, IMessage, IEquatable<ZoneCommissionPregenReward>, IDeepCloneable<ZoneCommissionPregenReward>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCommissionPregenReward> _parser = new MessageParser<ZoneCommissionPregenReward>(() => new ZoneCommissionPregenReward());

		private UnknownFieldSet _unknownFields;

		public const int GradeFieldNumber = 1;

		private int grade_;

		public const int AssistExpFieldNumber = 2;

		private int assistExp_;

		public const int PointFieldNumber = 3;

		private int point_;

		public const int RatingFieldNumber = 4;

		private Cfg.Cultivation.CultivationRating rating_;

		public const int AwardListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCommissionUpgradeResult> _repeated_awardList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCommissionUpgradeResult>)(ZoneCommissionUpgradeResult.Parser));

		private readonly RepeatedField<ZoneCommissionUpgradeResult> awardList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCommissionPregenReward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[156];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCommissionPregenReward.Descriptor;

		[DebuggerNonUserCode]
		public int Grade
		{
			get
			{
				return grade_;
			}
			set
			{
				grade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AssistExp
		{
			get
			{
				return assistExp_;
			}
			set
			{
				assistExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Point
		{
			get
			{
				return point_;
			}
			set
			{
				point_ = value;
			}
		}

		[DebuggerNonUserCode]
		public Cfg.Cultivation.CultivationRating Rating
		{
			get
			{
				return rating_;
			}
			set
			{
				rating_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCommissionUpgradeResult> AwardList => awardList_;

		[DebuggerNonUserCode]
		public ZoneCommissionPregenReward()
		{
			awardList_ = new RepeatedField<ZoneCommissionUpgradeResult>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCommissionPregenReward(ZoneCommissionPregenReward other)
		{
			int num = 3;
			ZoneCommissionPregenReward zoneCommissionPregenReward3 = default;
			ZoneCommissionPregenReward zoneCommissionPregenReward = default;
			object obj = default;
			while (true)
			{
				ZoneCommissionPregenReward zoneCommissionPregenReward2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCommissionPregenReward2 = zoneCommissionPregenReward3;
					obj2 = ((Cfg.Cultivation.CultivationRating)(other.rating_)).Clone();
					goto IL_0084;
				case 1:
					zoneCommissionPregenReward2 = zoneCommissionPregenReward3;
					obj2 = null;
					goto IL_0084;
				case 2:
					{
						zoneCommissionPregenReward.rating_ = (Cfg.Cultivation.CultivationRating)obj;
						awardList_ = ((RepeatedField<ZoneCommissionUpgradeResult>)(other.awardList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0084:
					obj = obj2;
					zoneCommissionPregenReward = zoneCommissionPregenReward2;
					num = 2;
					continue;
				}
				this..ctor();
				grade_ = other.grade_;
				assistExp_ = other.assistExp_;
				point_ = other.point_;
				if (other.rating_ == null)
				{
					zoneCommissionPregenReward3 = this;
					num = 1;
				}
				else
				{
					zoneCommissionPregenReward3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCommissionPregenReward Clone()
		{
			return new ZoneCommissionPregenReward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCommissionPregenReward)(this)).Equals((ZoneCommissionPregenReward)(other as ZoneCommissionPregenReward));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCommissionPregenReward other)
		{
			int num = ((other == null) ? 8 : 9);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 12:
					return (byte)(1) != 0;
				case 3:
					num = (object.Equals(((ZoneCommissionPregenReward)(this)).Rating, ((ZoneCommissionPregenReward)(other)).Rating) ? 10 : 1);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 10:
					num = (((RepeatedField<ZoneCommissionUpgradeResult>)(awardList_)).Equals((RepeatedField<ZoneCommissionUpgradeResult>)(other.awardList_)) ? 5 : 7);
					break;
				case 9:
					num = ((other == this) ? 12 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCommissionPregenReward)(this)).AssistExp != ((ZoneCommissionPregenReward)(other)).AssistExp) ? 11 : 2);
					break;
				case 4:
					num = ((((ZoneCommissionPregenReward)(this)).Grade == ((ZoneCommissionPregenReward)(other)).Grade) ? 0 : 6);
					break;
				case 2:
					num = ((((ZoneCommissionPregenReward)(this)).Point != ((ZoneCommissionPregenReward)(other)).Point) ? 13 : 3);
					break;
				case 11:
					return (byte)(0) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= ((ZoneCommissionPregenReward)(this)).AssistExp.GetHashCode();
					goto IL_0103;
				case 0:
					num2 ^= ((ZoneCommissionPregenReward)(this)).Rating.GetHashCode();
					goto IL_0095;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCommissionPregenReward)(this)).Grade != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b8;
				case 1:
					num2 ^= ((ZoneCommissionPregenReward)(this)).Grade.GetHashCode();
					goto IL_00b8;
				case 5:
					if (rating_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0095;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= awardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					if (((ZoneCommissionPregenReward)(this)).AssistExp != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0103;
				case 8:
					if (((ZoneCommissionPregenReward)(this)).Point != 0)
					{
						num = 9;
						continue;
					}
					goto IL_010e;
				case 9:
					{
						num2 ^= ((ZoneCommissionPregenReward)(this)).Point.GetHashCode();
						goto IL_010e;
					}
					IL_00b8:
					num = 4;
					continue;
					IL_010e:
					num = 5;
					continue;
					IL_0095:
					num = 3;
					continue;
					IL_0103:
					num = 8;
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
						goto __obf_state_842_default;
			__obf_state_842_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCommissionPregenReward)(this)).AssistExp));
				goto IL_0051;
			__obf_state_842_4:
				if (((ZoneCommissionPregenReward)(this)).Point != 0)
				{
					goto __obf_state_842_6;
				}
				goto IL_00ec;
			__obf_state_842_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCommissionPregenReward)(this)).Grade));
				goto IL_018c;
			__obf_state_842_7:
				((RepeatedField<ZoneCommissionUpgradeResult>)(awardList_)).WriteTo(ref output, (FieldCodec<ZoneCommissionUpgradeResult>)(_repeated_awardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_842_2;
				}
				return;
			__obf_state_842_5:
				if (((ZoneCommissionPregenReward)(this)).AssistExp != 0)
				{
					goto __obf_state_842_8;
				}
				goto IL_0051;
			__obf_state_842_default:
				if (((ZoneCommissionPregenReward)(this)).Grade != 0)
				{
					goto __obf_state_842_1;
				}
				goto IL_018c;
			__obf_state_842_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCommissionPregenReward)(this)).Rating));
				goto IL_010c;
			__obf_state_842_3:
				if (rating_ != null)
				{
					goto __obf_state_842_9;
				}
				goto IL_010c;
			__obf_state_842_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCommissionPregenReward)(this)).Point));
				goto IL_00ec;
			__obf_state_842_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_010c:
				goto __obf_state_842_7;
			IL_0051:
				goto __obf_state_842_4;
			IL_00ec:
				goto __obf_state_842_3;
			IL_018c:
				goto __obf_state_842_5;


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
				case 7:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCommissionUpgradeResult>)(awardList_)).CalculateSize((FieldCodec<ZoneCommissionUpgradeResult>)(_repeated_awardList_codec))));
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCommissionPregenReward)(this)).Point));
					goto IL_007a;
				case 2:
					if (((ZoneCommissionPregenReward)(this)).Point != 0)
					{
						num = 0;
						continue;
					}
					goto IL_007a;
				case 3:
					if (((ZoneCommissionPregenReward)(this)).AssistExp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01de;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCommissionPregenReward)(this)).Grade))));
					goto IL_0072;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCommissionPregenReward)(this)).AssistExp))));
					goto IL_01de;
				default:
					num2 = 0;
					if (((ZoneCommissionPregenReward)(this)).Grade != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0072;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCommissionPregenReward)(this)).Rating))));
					goto IL_01a4;
				case 5:
					{
						if (rating_ != null)
						{
							num = 9;
							continue;
						}
						goto IL_01a4;
					}
					IL_01a4:
					num = 7;
					continue;
					IL_0072:
					num = 3;
					continue;
					IL_007a:
					num = 5;
					continue;
					IL_01de:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCommissionPregenReward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_843_default;
			__obf_state_843_0:
				if (((ZoneCommissionPregenReward)(other)).AssistExp != 0)
				{
					goto __obf_state_843_5;
				}
				goto IL_0113;
			__obf_state_843_8:
				((ZoneCommissionPregenReward)(this)).Point = (((ZoneCommissionPregenReward)(other)).Point);
				goto IL_0054;
			__obf_state_843_5:
				((ZoneCommissionPregenReward)(this)).AssistExp = (((ZoneCommissionPregenReward)(other)).AssistExp);
				goto IL_0113;
			__obf_state_843_7:
				if (other.rating_ != null)
				{
					goto __obf_state_843_2;
				}
				goto IL_0108;
			__obf_state_843_6:
				((ZoneCommissionPregenReward)(this)).Grade = (((ZoneCommissionPregenReward)(other)).Grade);
				goto IL_00f1;
			__obf_state_843_default:
				if (((ZoneCommissionPregenReward)(other)).Grade != 0)
				{
					goto __obf_state_843_6;
				}
				goto IL_00f1;
			__obf_state_843_9:
				if (((ZoneCommissionPregenReward)(other)).Point != 0)
				{
					goto __obf_state_843_8;
				}
				goto IL_0054;
			__obf_state_843_3:
				((ZoneCommissionPregenReward)(this)).Rating = (Cfg.Cultivation.CultivationRating)(new Cfg.Cultivation.CultivationRating());
				goto IL_0169;
			__obf_state_843_4:
				((Cfg.Cultivation.CultivationRating)(((ZoneCommissionPregenReward)(this)).Rating)).MergeFrom((Cfg.Cultivation.CultivationRating)(((ZoneCommissionPregenReward)(other)).Rating));
				goto IL_0108;
			__obf_state_843_2:
				if (rating_ == null)
				{
					goto __obf_state_843_3;
				}
				goto IL_0169;
			__obf_state_843_10:
				{
					((RepeatedField<ZoneCommissionUpgradeResult>)(awardList_)).Add((IEnumerable<ZoneCommissionUpgradeResult>)(other.awardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0169:
				goto __obf_state_843_4;
			IL_0054:
				goto __obf_state_843_7;
			IL_00f1:
				goto __obf_state_843_0;
			IL_0113:
				goto __obf_state_843_9;
			IL_0108:
				goto __obf_state_843_10;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCommissionPregenReward)(this)).Rating));
						break;
					case 2:
						((ZoneCommissionPregenReward)(this)).Point = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if (num2 != (uint)90)
						{
							goto IL_0079;
						}
						num = 7;
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 12:
						num = ((num2 != (uint)8) ? 9 : 10);
						continue;
					case 13:
						((ZoneCommissionPregenReward)(this)).AssistExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((ZoneCommissionPregenReward)(this)).Grade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 0 : 12);
						continue;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_0079;
						}
						num = 13;
						continue;
					case 0:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 4);
						continue;
					case 7:
						((RepeatedField<ZoneCommissionUpgradeResult>)(awardList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCommissionUpgradeResult>)(_repeated_awardList_codec));
						break;
					case 4:
						num = ((num2 == (uint)34) ? 14 : 3);
						continue;
					case 1:
						((ZoneCommissionPregenReward)(this)).Rating = (Cfg.Cultivation.CultivationRating)(new Cfg.Cultivation.CultivationRating());
						goto IL_0141;
					case 14:
						if (rating_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0141;
					case 5:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0141:
						num = 6;
						continue;
						IL_0079:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
