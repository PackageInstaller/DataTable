namespace Cfg.IpCharacter
{
	public sealed class TbCultivationAttribute : IMessage<TbCultivationAttribute>, IMessage, IEquatable<TbCultivationAttribute>, IDeepCloneable<TbCultivationAttribute>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationAttribute> _parser = new MessageParser<TbCultivationAttribute>(() => new TbCultivationAttribute());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationAttribute> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CCultivationAttribute>)(CCultivationAttribute.Parser));

		private readonly RepeatedField<CCultivationAttribute> dataList_ = new RepeatedField<CCultivationAttribute>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationAttribute> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationAttribute.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationAttribute> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationAttribute()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationAttribute(TbCultivationAttribute other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationAttribute>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationAttribute Clone()
		{
			return new TbCultivationAttribute(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationAttribute)(this)).Equals((TbCultivationAttribute)(other as TbCultivationAttribute));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationAttribute other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((!((RepeatedField<CCultivationAttribute>)(dataList_)).Equals((RepeatedField<CCultivationAttribute>)(other.dataList_))) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 4);
					break;
				case 2:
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_001e:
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
					((RepeatedField<CCultivationAttribute>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationAttribute>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CCultivationAttribute>)(dataList_)).CalculateSize((FieldCodec<CCultivationAttribute>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationAttribute other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationAttribute>)(dataList_)).Add((IEnumerable<CCultivationAttribute>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((RepeatedField<CCultivationAttribute>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationAttribute>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
