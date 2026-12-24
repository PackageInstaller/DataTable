namespace Cfg.IpCharacter
{
	public sealed class TbCharacterAccount : IMessage<TbCharacterAccount>, IMessage, IEquatable<TbCharacterAccount>, IDeepCloneable<TbCharacterAccount>, IBufferMessage
	{
		private static readonly MessageParser<TbCharacterAccount> _parser = new MessageParser<TbCharacterAccount>(() => new TbCharacterAccount());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterAccount> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCharacterAccount>)(CCharacterAccount.Parser));

		private readonly RepeatedField<CCharacterAccount> dataList_ = new RepeatedField<CCharacterAccount>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCharacterAccount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Add((-883016648), (883016679))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCharacterAccount.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterAccount> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCharacterAccount()
		{
		}

		[DebuggerNonUserCode]
		public TbCharacterAccount(TbCharacterAccount other)
			: this()
		{
			dataList_ = ((RepeatedField<CCharacterAccount>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCharacterAccount Clone()
		{
			return new TbCharacterAccount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCharacterAccount)(this)).Equals((TbCharacterAccount)(other as TbCharacterAccount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCharacterAccount other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 0 : 4);
					break;
				case 0:
					num = ((!((RepeatedField<CCharacterAccount>)(dataList_)).Equals((RepeatedField<CCharacterAccount>)(other.dataList_))) ? 3 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<CCharacterAccount>)(dataList_)).WriteTo(ref output, (FieldCodec<CCharacterAccount>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CCharacterAccount>)(dataList_)).CalculateSize((FieldCodec<CCharacterAccount>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_003c;
					}
					break;
				}
				break;
				IL_003c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCharacterAccount other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCharacterAccount>)(dataList_)).Add((IEnumerable<CCharacterAccount>)(other.dataList_));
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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((RepeatedField<CCharacterAccount>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCharacterAccount>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
