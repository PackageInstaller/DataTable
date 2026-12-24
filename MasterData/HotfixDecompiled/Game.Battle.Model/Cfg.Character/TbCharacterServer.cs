namespace Cfg.Character
{
	public sealed class TbCharacterServer : IMessage<TbCharacterServer>, IMessage, IEquatable<TbCharacterServer>, IDeepCloneable<TbCharacterServer>, IBufferMessage
	{
		private static readonly MessageParser<TbCharacterServer> _parser = new MessageParser<TbCharacterServer>(() => new TbCharacterServer());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacter> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Character.CCharacter>)(Cfg.Character.CCharacter.Parser));

		private readonly RepeatedField<CCharacter> dataList_ = new RepeatedField<CCharacter>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCharacterServer> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCharacterReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCharacterServer.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacter> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCharacterServer()
		{
		}

		[DebuggerNonUserCode]
		public TbCharacterServer(TbCharacterServer other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Character.CCharacter>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCharacterServer Clone()
		{
			return new TbCharacterServer(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCharacterServer)(this)).Equals((TbCharacterServer)(other as TbCharacterServer));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCharacterServer other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 0 : 4);
					break;
				case 0:
					num = ((!((RepeatedField<Cfg.Character.CCharacter>)(dataList_)).Equals((RepeatedField<Cfg.Character.CCharacter>)(other.dataList_))) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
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
						goto IL_0064;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0064:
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
				((RepeatedField<Cfg.Character.CCharacter>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Character.CCharacter>)(_repeated_dataList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Character.CCharacter>)(dataList_)).CalculateSize((FieldCodec<Cfg.Character.CCharacter>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCharacterServer other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Character.CCharacter>)(dataList_)).Add((IEnumerable<Cfg.Character.CCharacter>)(other.dataList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						((RepeatedField<Cfg.Character.CCharacter>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Character.CCharacter>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
