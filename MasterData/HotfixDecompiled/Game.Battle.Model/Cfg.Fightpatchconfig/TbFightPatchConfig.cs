namespace Cfg.Fightpatchconfig
{
	public sealed class TbFightPatchConfig : IMessage<TbFightPatchConfig>, IMessage, IEquatable<TbFightPatchConfig>, IDeepCloneable<TbFightPatchConfig>, IBufferMessage
	{
		private static readonly MessageParser<TbFightPatchConfig> _parser = new MessageParser<TbFightPatchConfig>(() => new TbFightPatchConfig());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CFightPatchConfig> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CFightPatchConfig>)(CFightPatchConfig.Parser));

		private readonly RepeatedField<CFightPatchConfig> dataList_ = new RepeatedField<CFightPatchConfig>();

		[DebuggerNonUserCode]
		public static MessageParser<TbFightPatchConfig> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgFightpatchconfigReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbFightPatchConfig.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CFightPatchConfig> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbFightPatchConfig()
		{
		}

		[DebuggerNonUserCode]
		public TbFightPatchConfig(TbFightPatchConfig other)
			: this()
		{
			dataList_ = ((RepeatedField<CFightPatchConfig>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbFightPatchConfig Clone()
		{
			return new TbFightPatchConfig(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbFightPatchConfig)(this)).Equals((TbFightPatchConfig)(other as TbFightPatchConfig));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbFightPatchConfig other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					num = ((other == this) ? 2 : 3);
					break;
				case 3:
					num = (((RepeatedField<CFightPatchConfig>)(dataList_)).Equals((RepeatedField<CFightPatchConfig>)(other.dataList_)) ? 1 : 5);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0016:
				num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<CFightPatchConfig>)(dataList_)).WriteTo(ref output, (FieldCodec<CFightPatchConfig>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
			}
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<CFightPatchConfig>)(dataList_)).CalculateSize((FieldCodec<CFightPatchConfig>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004c;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbFightPatchConfig other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CFightPatchConfig>)(dataList_)).Add((IEnumerable<CFightPatchConfig>)(other.dataList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						((RepeatedField<CFightPatchConfig>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CFightPatchConfig>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
