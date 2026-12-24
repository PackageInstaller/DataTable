namespace Cfg.IpCharacter
{
	public sealed class CUpgradeIPCharacter : IMessage<CUpgradeIPCharacter>, IMessage, IEquatable<CUpgradeIPCharacter>, IDeepCloneable<CUpgradeIPCharacter>, IBufferMessage
	{
		private static readonly MessageParser<CUpgradeIPCharacter> _parser = new MessageParser<CUpgradeIPCharacter>(() => new CUpgradeIPCharacter());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private IPCharacterEnum id_;

		public const int UpgradeIPCharacterAttrListFieldNumber = 2;

		private static readonly FieldCodec<UpgradeIPCharacterAttr> _repeated_upgradeIPCharacterAttrList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(Cfg.IpCharacter.UpgradeIPCharacterAttr.Parser));

		private readonly RepeatedField<UpgradeIPCharacterAttr> upgradeIPCharacterAttrList_ = new RepeatedField<UpgradeIPCharacterAttr>();

		[DebuggerNonUserCode]
		public static MessageParser<CUpgradeIPCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[26];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CUpgradeIPCharacter.Descriptor;

		[DebuggerNonUserCode]
		public IPCharacterEnum Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<UpgradeIPCharacterAttr> UpgradeIPCharacterAttrList => upgradeIPCharacterAttrList_;

		[DebuggerNonUserCode]
		public CUpgradeIPCharacter()
		{
		}

		[DebuggerNonUserCode]
		public CUpgradeIPCharacter(CUpgradeIPCharacter other)
			: this()
		{
			id_ = other.id_;
			upgradeIPCharacterAttrList_ = ((RepeatedField<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(other.upgradeIPCharacterAttrList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CUpgradeIPCharacter Clone()
		{
			return new CUpgradeIPCharacter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Equals((Cfg.IpCharacter.CUpgradeIPCharacter)(other as CUpgradeIPCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(CUpgradeIPCharacter other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other == this) ? 7 : 5);
					break;
				case 1:
					num = (((RepeatedField<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(upgradeIPCharacterAttrList_)).Equals((RepeatedField<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(other.upgradeIPCharacterAttrList_)) ? 4 : 3);
					break;
				case 5:
					num = ((((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Id != ((Cfg.IpCharacter.CUpgradeIPCharacter)(other)).Id) ? 6 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 4:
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
				case 1:
					num2 ^= upgradeIPCharacterAttrList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Id.GetHashCode();
					goto IL_009e;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Id != IPCharacterEnum.None)
						{
							num = 2;
							continue;
						}
						goto IL_009e;
					}
					IL_009e:
					num = 1;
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
						goto __obf_state_852_default;
			__obf_state_852_1:
				((RepeatedField<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(upgradeIPCharacterAttrList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(_repeated_upgradeIPCharacterAttrList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_852_3;
				}
				return;
			__obf_state_852_default:
				if (((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_852_2;
				}
				goto IL_007d;
			__obf_state_852_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Id));
				goto IL_007d;
			__obf_state_852_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_007d:
				goto __obf_state_852_1;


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
					num2 += ((RepeatedField<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(upgradeIPCharacterAttrList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(_repeated_upgradeIPCharacterAttrList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Id != IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_00b5;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Id));
						goto IL_00b5;
					}
					IL_00b5:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CUpgradeIPCharacter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_853_default;
			__obf_state_853_default:
				if (((Cfg.IpCharacter.CUpgradeIPCharacter)(other)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_853_2;
				}
				goto IL_0038;
			__obf_state_853_2:
				((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.IpCharacter.CUpgradeIPCharacter)(other)).Id);
				goto IL_0038;
			__obf_state_853_1:
				{
					((RepeatedField<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(upgradeIPCharacterAttrList_)).Add((IEnumerable<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(other.upgradeIPCharacterAttrList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_853_1;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 != (uint)18) ? 0 : 3);
						continue;
					case 4:
						((Cfg.IpCharacter.CUpgradeIPCharacter)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						((RepeatedField<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(upgradeIPCharacterAttrList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.UpgradeIPCharacterAttr>)(_repeated_upgradeIPCharacterAttrList_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
