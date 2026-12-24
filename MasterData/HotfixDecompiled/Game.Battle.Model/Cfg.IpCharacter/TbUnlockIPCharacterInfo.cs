namespace Cfg.IpCharacter
{
	public sealed class TbUnlockIPCharacterInfo : IMessage<TbUnlockIPCharacterInfo>, IMessage, IEquatable<TbUnlockIPCharacterInfo>, IDeepCloneable<TbUnlockIPCharacterInfo>, IBufferMessage
	{
		private static readonly MessageParser<TbUnlockIPCharacterInfo> _parser = new MessageParser<TbUnlockIPCharacterInfo>(() => new TbUnlockIPCharacterInfo());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CUnlockIPCharacterInfo> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CUnlockIPCharacterInfo>)(CUnlockIPCharacterInfo.Parser));

		private readonly RepeatedField<CUnlockIPCharacterInfo> dataList_ = new RepeatedField<CUnlockIPCharacterInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<TbUnlockIPCharacterInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1719841873), (-1719841917))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbUnlockIPCharacterInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CUnlockIPCharacterInfo> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbUnlockIPCharacterInfo()
		{
		}

		[DebuggerNonUserCode]
		public TbUnlockIPCharacterInfo(TbUnlockIPCharacterInfo other)
			: this()
		{
			dataList_ = ((RepeatedField<CUnlockIPCharacterInfo>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbUnlockIPCharacterInfo Clone()
		{
			return new TbUnlockIPCharacterInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbUnlockIPCharacterInfo)(this)).Equals((TbUnlockIPCharacterInfo)(other as TbUnlockIPCharacterInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbUnlockIPCharacterInfo other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 1 : 2);
					break;
				case 2:
					num = ((!((RepeatedField<CUnlockIPCharacterInfo>)(dataList_)).Equals((RepeatedField<CUnlockIPCharacterInfo>)(other.dataList_))) ? 4 : 0);
					break;
				case 1:
					return (byte)(1) != 0;
				case 0:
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
					((RepeatedField<CUnlockIPCharacterInfo>)(dataList_)).WriteTo(ref output, (FieldCodec<CUnlockIPCharacterInfo>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CUnlockIPCharacterInfo>)(dataList_)).CalculateSize((FieldCodec<CUnlockIPCharacterInfo>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0055;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0055:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbUnlockIPCharacterInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CUnlockIPCharacterInfo>)(dataList_)).Add((IEnumerable<CUnlockIPCharacterInfo>)(other.dataList_));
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
						((RepeatedField<CUnlockIPCharacterInfo>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CUnlockIPCharacterInfo>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 1);
						continue;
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
