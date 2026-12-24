namespace Cfg.IpCharacter
{
	public sealed class TbIPCharacterCONST : IMessage<TbIPCharacterCONST>, IMessage, IEquatable<TbIPCharacterCONST>, IDeepCloneable<TbIPCharacterCONST>, IBufferMessage
	{
		private static readonly MessageParser<TbIPCharacterCONST> _parser = new MessageParser<TbIPCharacterCONST>(() => new TbIPCharacterCONST());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CIPCharacterCONST> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.IpCharacter.CIPCharacterCONST>)(Cfg.IpCharacter.CIPCharacterCONST.Parser));

		private readonly RepeatedField<CIPCharacterCONST> dataList_ = new RepeatedField<CIPCharacterCONST>();

		[DebuggerNonUserCode]
		public static MessageParser<TbIPCharacterCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Add((878968331), (-878968291))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.TbIPCharacterCONST.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CIPCharacterCONST> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbIPCharacterCONST()
		{
		}

		[DebuggerNonUserCode]
		public TbIPCharacterCONST(TbIPCharacterCONST other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.IpCharacter.CIPCharacterCONST>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbIPCharacterCONST Clone()
		{
			return new TbIPCharacterCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.TbIPCharacterCONST)(this)).Equals((Cfg.IpCharacter.TbIPCharacterCONST)(other as TbIPCharacterCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbIPCharacterCONST other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<Cfg.IpCharacter.CIPCharacterCONST>)(dataList_)).Equals((RepeatedField<Cfg.IpCharacter.CIPCharacterCONST>)(other.dataList_))) ? 0 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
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
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_005b:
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
					((RepeatedField<Cfg.IpCharacter.CIPCharacterCONST>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CIPCharacterCONST>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.IpCharacter.CIPCharacterCONST>)(dataList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CIPCharacterCONST>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbIPCharacterCONST other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.CIPCharacterCONST>)(dataList_)).Add((IEnumerable<Cfg.IpCharacter.CIPCharacterCONST>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 3:
						((RepeatedField<Cfg.IpCharacter.CIPCharacterCONST>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CIPCharacterCONST>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
