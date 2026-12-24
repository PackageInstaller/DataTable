namespace Vcm.Protocol
{
	public sealed class ZoneMyidolStreamerInfo : IMessage<ZoneMyidolStreamerInfo>, IMessage, IEquatable<ZoneMyidolStreamerInfo>, IDeepCloneable<ZoneMyidolStreamerInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMyidolStreamerInfo> _parser = new MessageParser<ZoneMyidolStreamerInfo>(() => new ZoneMyidolStreamerInfo());

		private UnknownFieldSet _unknownFields;

		public const int TotalDisplayLetterNumFieldNumber = 1;

		private long totalDisplayLetterNum_;

		public const int LastCalcTimestampFieldNumber = 2;

		private long lastCalcTimestamp_;

		public const int TagDistributionFieldNumber = 3;

		private static readonly FieldCodec<MyidolTagDistributionItem> _repeated_tagDistribution_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<MyidolTagDistributionItem>)(MyidolTagDistributionItem.Parser));

		private readonly RepeatedField<MyidolTagDistributionItem> tagDistribution_ = new RepeatedField<MyidolTagDistributionItem>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolStreamerInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolStreamerInfo.Descriptor;

		[DebuggerNonUserCode]
		public long TotalDisplayLetterNum
		{
			get
			{
				return totalDisplayLetterNum_;
			}
			set
			{
				totalDisplayLetterNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long LastCalcTimestamp
		{
			get
			{
				return lastCalcTimestamp_;
			}
			set
			{
				lastCalcTimestamp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<MyidolTagDistributionItem> TagDistribution => tagDistribution_;

		[DebuggerNonUserCode]
		public ZoneMyidolStreamerInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMyidolStreamerInfo(ZoneMyidolStreamerInfo other)
			: this()
		{
			totalDisplayLetterNum_ = other.totalDisplayLetterNum_;
			lastCalcTimestamp_ = other.lastCalcTimestamp_;
			tagDistribution_ = ((RepeatedField<MyidolTagDistributionItem>)(other.tagDistribution_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMyidolStreamerInfo Clone()
		{
			return new ZoneMyidolStreamerInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolStreamerInfo)(this)).Equals((ZoneMyidolStreamerInfo)(other as ZoneMyidolStreamerInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolStreamerInfo other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).Equals((RepeatedField<MyidolTagDistributionItem>)(other.tagDistribution_))) ? 0 : 7);
					break;
				case 9:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneMyidolStreamerInfo)(this)).TotalDisplayLetterNum != ((ZoneMyidolStreamerInfo)(other)).TotalDisplayLetterNum) ? 1 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 4 : 6);
					break;
				case 8:
					num = ((((ZoneMyidolStreamerInfo)(this)).LastCalcTimestamp != ((ZoneMyidolStreamerInfo)(other)).LastCalcTimestamp) ? 9 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneMyidolStreamerInfo)(this)).TotalDisplayLetterNum != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_00fd;
				case 0:
					num2 = ExprUtility.Xor((num2), (tagDistribution_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneMyidolStreamerInfo)(this)).LastCalcTimestamp.GetHashCode()));
					goto IL_0084;
				case 5:
					if (((ZoneMyidolStreamerInfo)(this)).LastCalcTimestamp != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0084;
				case 1:
					num2 ^= ((ZoneMyidolStreamerInfo)(this)).TotalDisplayLetterNum.GetHashCode();
					goto IL_00fd;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0084:
					num = 0;
					continue;
					IL_00fd:
					num = 5;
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
						goto __obf_state_1000_default;
			__obf_state_1000_default:
				if (((ZoneMyidolStreamerInfo)(this)).TotalDisplayLetterNum != 0L)
				{
					goto __obf_state_1000_2;
				}
				goto IL_00f0;
			__obf_state_1000_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneMyidolStreamerInfo)(this)).TotalDisplayLetterNum));
				goto IL_00f0;
			__obf_state_1000_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneMyidolStreamerInfo)(this)).LastCalcTimestamp));
				goto IL_00fb;
			__obf_state_1000_1:
				if (((ZoneMyidolStreamerInfo)(this)).LastCalcTimestamp != 0L)
				{
					goto __obf_state_1000_4;
				}
				goto IL_00fb;
			__obf_state_1000_5:
				((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).WriteTo(ref output, (FieldCodec<MyidolTagDistributionItem>)(_repeated_tagDistribution_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1000_3;
				}
				return;
			__obf_state_1000_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00f0:
				goto __obf_state_1000_1;
			IL_00fb:
				goto __obf_state_1000_5;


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
				case 5:
					if (((ZoneMyidolStreamerInfo)(this)).LastCalcTimestamp != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0131;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((ZoneMyidolStreamerInfo)(this)).LastCalcTimestamp))))));
					goto IL_0131;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((ZoneMyidolStreamerInfo)(this)).TotalDisplayLetterNum))));
					goto IL_008c;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneMyidolStreamerInfo)(this)).TotalDisplayLetterNum != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_008c;
				case 1:
					{
						num2 += ((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).CalculateSize((FieldCodec<MyidolTagDistributionItem>)(_repeated_tagDistribution_codec));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0131:
					num = 1;
					continue;
					IL_008c:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolStreamerInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1001_default;
			__obf_state_1001_3:
				if (((ZoneMyidolStreamerInfo)(other)).LastCalcTimestamp != 0L)
				{
					goto __obf_state_1001_0;
				}
				goto IL_0043;
			__obf_state_1001_1:
				((ZoneMyidolStreamerInfo)(this)).TotalDisplayLetterNum = (((ZoneMyidolStreamerInfo)(other)).TotalDisplayLetterNum);
				goto IL_0080;
			__obf_state_1001_default:
				if (((ZoneMyidolStreamerInfo)(other)).TotalDisplayLetterNum != 0L)
				{
					goto __obf_state_1001_1;
				}
				goto IL_0080;
			__obf_state_1001_0:
				((ZoneMyidolStreamerInfo)(this)).LastCalcTimestamp = (((ZoneMyidolStreamerInfo)(other)).LastCalcTimestamp);
				goto IL_0043;
			__obf_state_1001_4:
				{
					((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).Add((IEnumerable<MyidolTagDistributionItem>)(other.tagDistribution_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0043:
				goto __obf_state_1001_4;
			IL_0080:
				goto __obf_state_1001_3;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 6:
						((ZoneMyidolStreamerInfo)(this)).TotalDisplayLetterNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					default:
						num = ((num2 != (uint)8) ? 7 : 6);
						continue;
					case 7:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					case 2:
						((ZoneMyidolStreamerInfo)(this)).LastCalcTimestamp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 5:
						num = ((num2 != (uint)(26)) ? 3 : 4);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((RepeatedField<MyidolTagDistributionItem>)(tagDistribution_)).AddEntriesFrom(ref input, (FieldCodec<MyidolTagDistributionItem>)(_repeated_tagDistribution_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
