namespace Cfg.IpCharacter
{
	public sealed class TbCharacterRoom : IMessage<TbCharacterRoom>, IMessage, IEquatable<TbCharacterRoom>, IDeepCloneable<TbCharacterRoom>, IBufferMessage
	{
		private static readonly MessageParser<TbCharacterRoom> _parser = new MessageParser<TbCharacterRoom>(() => new TbCharacterRoom());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterRoom> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.IpCharacter.CCharacterRoom>)(Cfg.IpCharacter.CCharacterRoom.Parser));

		private readonly RepeatedField<CCharacterRoom> dataList_ = new RepeatedField<CCharacterRoom>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCharacterRoom> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.TbCharacterRoom.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterRoom> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCharacterRoom()
		{
		}

		[DebuggerNonUserCode]
		public TbCharacterRoom(TbCharacterRoom other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.IpCharacter.CCharacterRoom>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCharacterRoom Clone()
		{
			return new TbCharacterRoom(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.TbCharacterRoom)(this)).Equals((Cfg.IpCharacter.TbCharacterRoom)(other as TbCharacterRoom));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCharacterRoom other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = ((other == this) ? 1 : 4);
					break;
				case 4:
					num = ((!((RepeatedField<Cfg.IpCharacter.CCharacterRoom>)(dataList_)).Equals((RepeatedField<Cfg.IpCharacter.CCharacterRoom>)(other.dataList_))) ? 5 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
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
						goto IL_0042;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0042:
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
					((RepeatedField<Cfg.IpCharacter.CCharacterRoom>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CCharacterRoom>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.IpCharacter.CCharacterRoom>)(dataList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CCharacterRoom>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCharacterRoom other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.CCharacterRoom>)(dataList_)).Add((IEnumerable<Cfg.IpCharacter.CCharacterRoom>)(other.dataList_));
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
						((RepeatedField<Cfg.IpCharacter.CCharacterRoom>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CCharacterRoom>)(_repeated_dataList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 0);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
