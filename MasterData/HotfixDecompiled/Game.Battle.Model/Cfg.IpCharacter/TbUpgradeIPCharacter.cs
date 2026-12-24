namespace Cfg.IpCharacter
{
	public sealed class TbUpgradeIPCharacter : IMessage<TbUpgradeIPCharacter>, IMessage, IEquatable<TbUpgradeIPCharacter>, IDeepCloneable<TbUpgradeIPCharacter>, IBufferMessage
	{
		private static readonly MessageParser<TbUpgradeIPCharacter> _parser = new MessageParser<TbUpgradeIPCharacter>(() => new TbUpgradeIPCharacter());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CUpgradeIPCharacter> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.IpCharacter.CUpgradeIPCharacter>)(Cfg.IpCharacter.CUpgradeIPCharacter.Parser));

		private readonly RepeatedField<CUpgradeIPCharacter> dataList_ = new RepeatedField<CUpgradeIPCharacter>();

		[DebuggerNonUserCode]
		public static MessageParser<TbUpgradeIPCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1358065151), (-1358065105))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.TbUpgradeIPCharacter.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CUpgradeIPCharacter> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbUpgradeIPCharacter()
		{
		}

		[DebuggerNonUserCode]
		public TbUpgradeIPCharacter(TbUpgradeIPCharacter other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.IpCharacter.CUpgradeIPCharacter>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbUpgradeIPCharacter Clone()
		{
			return new TbUpgradeIPCharacter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.TbUpgradeIPCharacter)(this)).Equals((Cfg.IpCharacter.TbUpgradeIPCharacter)(other as TbUpgradeIPCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbUpgradeIPCharacter other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 4 : 0);
					break;
				case 4:
					num = (((RepeatedField<Cfg.IpCharacter.CUpgradeIPCharacter>)(dataList_)).Equals((RepeatedField<Cfg.IpCharacter.CUpgradeIPCharacter>)(other.dataList_)) ? 2 : 3);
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
					((RepeatedField<Cfg.IpCharacter.CUpgradeIPCharacter>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CUpgradeIPCharacter>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.IpCharacter.CUpgradeIPCharacter>)(dataList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CUpgradeIPCharacter>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbUpgradeIPCharacter other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.CUpgradeIPCharacter>)(dataList_)).Add((IEnumerable<Cfg.IpCharacter.CUpgradeIPCharacter>)(other.dataList_));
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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 2:
						((RepeatedField<Cfg.IpCharacter.CUpgradeIPCharacter>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CUpgradeIPCharacter>)(_repeated_dataList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
