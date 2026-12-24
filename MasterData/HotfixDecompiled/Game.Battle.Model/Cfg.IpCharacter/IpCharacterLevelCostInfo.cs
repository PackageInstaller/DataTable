namespace Cfg.IpCharacter
{
	public sealed class IpCharacterLevelCostInfo : IMessage<IpCharacterLevelCostInfo>, IMessage, IEquatable<IpCharacterLevelCostInfo>, IDeepCloneable<IpCharacterLevelCostInfo>, IBufferMessage
	{
		private static readonly MessageParser<IpCharacterLevelCostInfo> _parser = new MessageParser<IpCharacterLevelCostInfo>(() => new IpCharacterLevelCostInfo());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int ItemFieldNumber = 2;

		private static readonly FieldCodec<UpgradIPCharacterItem> _repeated_item_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<UpgradIPCharacterItem>)(UpgradIPCharacterItem.Parser));

		private readonly RepeatedField<UpgradIPCharacterItem> item_ = new RepeatedField<UpgradIPCharacterItem>();

		[DebuggerNonUserCode]
		public static MessageParser<IpCharacterLevelCostInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => IpCharacterLevelCostInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<UpgradIPCharacterItem> Item => item_;

		[DebuggerNonUserCode]
		public IpCharacterLevelCostInfo()
		{
		}

		[DebuggerNonUserCode]
		public IpCharacterLevelCostInfo(IpCharacterLevelCostInfo other)
			: this()
		{
			level_ = other.level_;
			item_ = ((RepeatedField<UpgradIPCharacterItem>)(other.item_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public IpCharacterLevelCostInfo Clone()
		{
			return new IpCharacterLevelCostInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((IpCharacterLevelCostInfo)(this)).Equals((IpCharacterLevelCostInfo)(other as IpCharacterLevelCostInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(IpCharacterLevelCostInfo other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!((RepeatedField<UpgradIPCharacterItem>)(item_)).Equals((RepeatedField<UpgradIPCharacterItem>)(other.item_))) ? 5 : 2);
					break;
				case 3:
					num = ((other != this) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((IpCharacterLevelCostInfo)(this)).Level == ((IpCharacterLevelCostInfo)(other)).Level) ? 7 : 6);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((IpCharacterLevelCostInfo)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006a;
				case 2:
					num2 = ExprUtility.Xor((num2), (item_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= ((IpCharacterLevelCostInfo)(this)).Level.GetHashCode();
						goto IL_006a;
					}
					IL_006a:
					num = 2;
					continue;
				}
				break;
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
						goto __obf_state_858_default;
			__obf_state_858_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_858_default:
				if (((IpCharacterLevelCostInfo)(this)).Level != 0)
				{
					goto __obf_state_858_1;
				}
				goto IL_0090;
			__obf_state_858_0:
				((RepeatedField<UpgradIPCharacterItem>)(item_)).WriteTo(ref output, (FieldCodec<UpgradIPCharacterItem>)(_repeated_item_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_858_3;
				}
				return;
			__obf_state_858_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((IpCharacterLevelCostInfo)(this)).Level));
					goto IL_0090;
				}
			IL_0090:
				goto __obf_state_858_0;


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
				case 2:
					num2 += ((RepeatedField<UpgradIPCharacterItem>)(item_)).CalculateSize((FieldCodec<UpgradIPCharacterItem>)(_repeated_item_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((IpCharacterLevelCostInfo)(this)).Level));
					goto IL_0058;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((IpCharacterLevelCostInfo)(this)).Level != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0058;
					}
					IL_0058:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(IpCharacterLevelCostInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_859_default;
			__obf_state_859_0:
				((IpCharacterLevelCostInfo)(this)).Level = (((IpCharacterLevelCostInfo)(other)).Level);
				goto IL_0058;
			__obf_state_859_default:
				if (((IpCharacterLevelCostInfo)(other)).Level != 0)
				{
					goto __obf_state_859_0;
				}
				goto IL_0058;
			__obf_state_859_2:
				{
					((RepeatedField<UpgradIPCharacterItem>)(item_)).Add((IEnumerable<UpgradIPCharacterItem>)(other.item_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_859_2;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((RepeatedField<UpgradIPCharacterItem>)(item_)).AddEntriesFrom(ref input, (FieldCodec<UpgradIPCharacterItem>)(_repeated_item_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					case 5:
						((IpCharacterLevelCostInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)18) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
