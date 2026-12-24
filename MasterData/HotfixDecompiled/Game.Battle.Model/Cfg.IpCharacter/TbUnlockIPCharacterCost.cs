namespace Cfg.IpCharacter
{
	public sealed class TbUnlockIPCharacterCost : IMessage<TbUnlockIPCharacterCost>, IMessage, IEquatable<TbUnlockIPCharacterCost>, IDeepCloneable<TbUnlockIPCharacterCost>, IBufferMessage
	{
		private static readonly MessageParser<TbUnlockIPCharacterCost> _parser = new MessageParser<TbUnlockIPCharacterCost>(() => new TbUnlockIPCharacterCost());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CUnlockIPCharacterCost> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CUnlockIPCharacterCost>)(CUnlockIPCharacterCost.Parser));

		private readonly RepeatedField<CUnlockIPCharacterCost> dataList_ = new RepeatedField<CUnlockIPCharacterCost>();

		[DebuggerNonUserCode]
		public static MessageParser<TbUnlockIPCharacterCost> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[43];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbUnlockIPCharacterCost.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CUnlockIPCharacterCost> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbUnlockIPCharacterCost()
		{
		}

		[DebuggerNonUserCode]
		public TbUnlockIPCharacterCost(TbUnlockIPCharacterCost other)
			: this()
		{
			dataList_ = ((RepeatedField<CUnlockIPCharacterCost>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbUnlockIPCharacterCost Clone()
		{
			return new TbUnlockIPCharacterCost(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbUnlockIPCharacterCost)(this)).Equals((TbUnlockIPCharacterCost)(other as TbUnlockIPCharacterCost));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbUnlockIPCharacterCost other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 0 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!((RepeatedField<CUnlockIPCharacterCost>)(dataList_)).Equals((RepeatedField<CUnlockIPCharacterCost>)(other.dataList_))) ? 3 : 5);
					break;
				case 5:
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
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004a:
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
					((RepeatedField<CUnlockIPCharacterCost>)(dataList_)).WriteTo(ref output, (FieldCodec<CUnlockIPCharacterCost>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CUnlockIPCharacterCost>)(dataList_)).CalculateSize((FieldCodec<CUnlockIPCharacterCost>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbUnlockIPCharacterCost other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CUnlockIPCharacterCost>)(dataList_)).Add((IEnumerable<CUnlockIPCharacterCost>)(other.dataList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<CUnlockIPCharacterCost>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CUnlockIPCharacterCost>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
