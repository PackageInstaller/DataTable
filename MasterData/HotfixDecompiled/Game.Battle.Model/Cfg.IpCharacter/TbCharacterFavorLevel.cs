namespace Cfg.IpCharacter
{
	public sealed class TbCharacterFavorLevel : IMessage<TbCharacterFavorLevel>, IMessage, IEquatable<TbCharacterFavorLevel>, IDeepCloneable<TbCharacterFavorLevel>, IBufferMessage
	{
		private static readonly MessageParser<TbCharacterFavorLevel> _parser = new MessageParser<TbCharacterFavorLevel>(() => new TbCharacterFavorLevel());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterFavorLevel> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.IpCharacter.CCharacterFavorLevel>)(Cfg.IpCharacter.CCharacterFavorLevel.Parser));

		private readonly RepeatedField<CCharacterFavorLevel> dataList_ = new RepeatedField<CCharacterFavorLevel>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCharacterFavorLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Add((-1712765078), (1712765111))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.TbCharacterFavorLevel.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterFavorLevel> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCharacterFavorLevel()
		{
		}

		[DebuggerNonUserCode]
		public TbCharacterFavorLevel(TbCharacterFavorLevel other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.IpCharacter.CCharacterFavorLevel>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCharacterFavorLevel Clone()
		{
			return new TbCharacterFavorLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.TbCharacterFavorLevel)(this)).Equals((Cfg.IpCharacter.TbCharacterFavorLevel)(other as TbCharacterFavorLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCharacterFavorLevel other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((RepeatedField<Cfg.IpCharacter.CCharacterFavorLevel>)(dataList_)).Equals((RepeatedField<Cfg.IpCharacter.CCharacterFavorLevel>)(other.dataList_))) ? 2 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 0:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005c;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_005c:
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.IpCharacter.CCharacterFavorLevel>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CCharacterFavorLevel>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.IpCharacter.CCharacterFavorLevel>)(dataList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CCharacterFavorLevel>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006b;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_006b:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCharacterFavorLevel other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.CCharacterFavorLevel>)(dataList_)).Add((IEnumerable<Cfg.IpCharacter.CCharacterFavorLevel>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 2);
						continue;
					case 1:
						((RepeatedField<Cfg.IpCharacter.CCharacterFavorLevel>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CCharacterFavorLevel>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
