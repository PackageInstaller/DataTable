namespace Cfg.IpCharacter
{
	public sealed class TBIPCharacterCycle : IMessage<TBIPCharacterCycle>, IMessage, IEquatable<TBIPCharacterCycle>, IDeepCloneable<TBIPCharacterCycle>, IBufferMessage
	{
		private static readonly MessageParser<TBIPCharacterCycle> _parser = new MessageParser<TBIPCharacterCycle>(() => new TBIPCharacterCycle());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CIPCharacterCycle> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.IpCharacter.CIPCharacterCycle>)(Cfg.IpCharacter.CIPCharacterCycle.Parser));

		private readonly RepeatedField<CIPCharacterCycle> dataList_ = new RepeatedField<CIPCharacterCycle>();

		[DebuggerNonUserCode]
		public static MessageParser<TBIPCharacterCycle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Add((589979090), (-589979049))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.TBIPCharacterCycle.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CIPCharacterCycle> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBIPCharacterCycle()
		{
		}

		[DebuggerNonUserCode]
		public TBIPCharacterCycle(TBIPCharacterCycle other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBIPCharacterCycle Clone()
		{
			return new TBIPCharacterCycle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.TBIPCharacterCycle)(this)).Equals((Cfg.IpCharacter.TBIPCharacterCycle)(other as TBIPCharacterCycle));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBIPCharacterCycle other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 4 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(dataList_)).Equals((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(other.dataList_)) ? 5 : 2);
					break;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CIPCharacterCycle>)(_repeated_dataList_codec));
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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(dataList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CIPCharacterCycle>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBIPCharacterCycle other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(dataList_)).Add((IEnumerable<Cfg.IpCharacter.CIPCharacterCycle>)(other.dataList_));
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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CIPCharacterCycle>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
