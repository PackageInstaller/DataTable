namespace Cfg.Pvparena
{
	public sealed class TbAttribute : IMessage<TbAttribute>, IMessage, IEquatable<TbAttribute>, IDeepCloneable<TbAttribute>, IBufferMessage
	{
		private static readonly MessageParser<TbAttribute> _parser = new MessageParser<TbAttribute>(() => new TbAttribute());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CPVPArenaAttribute> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CPVPArenaAttribute>)(CPVPArenaAttribute.Parser));

		private readonly RepeatedField<CPVPArenaAttribute> dataList_ = new RepeatedField<CPVPArenaAttribute>();

		[DebuggerNonUserCode]
		public static MessageParser<TbAttribute> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbAttribute.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CPVPArenaAttribute> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbAttribute()
		{
		}

		[DebuggerNonUserCode]
		public TbAttribute(TbAttribute other)
			: this()
		{
			dataList_ = ((RepeatedField<CPVPArenaAttribute>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbAttribute Clone()
		{
			return new TbAttribute(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbAttribute)(this)).Equals((TbAttribute)(other as TbAttribute));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbAttribute other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((RepeatedField<CPVPArenaAttribute>)(dataList_)).Equals((RepeatedField<CPVPArenaAttribute>)(other.dataList_)) ? 4 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<CPVPArenaAttribute>)(dataList_)).WriteTo(ref output, (FieldCodec<CPVPArenaAttribute>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					num2 += ((RepeatedField<CPVPArenaAttribute>)(dataList_)).CalculateSize((FieldCodec<CPVPArenaAttribute>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbAttribute other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CPVPArenaAttribute>)(dataList_)).Add((IEnumerable<CPVPArenaAttribute>)(other.dataList_));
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						((RepeatedField<CPVPArenaAttribute>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CPVPArenaAttribute>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
