namespace Cfg.Commoncondition
{
	public sealed class HasStatusByBuffType : IMessage<HasStatusByBuffType>, IMessage, IEquatable<HasStatusByBuffType>, IDeepCloneable<HasStatusByBuffType>, IBufferMessage
	{
		private static readonly MessageParser<HasStatusByBuffType> _parser = new MessageParser<HasStatusByBuffType>(() => new HasStatusByBuffType());

		private UnknownFieldSet _unknownFields;

		public const int BuffTypeFieldNumber = 1;

		private global::Cfg.Cultivation.EStatusBuffType buffType_;

		[DebuggerNonUserCode]
		public static MessageParser<HasStatusByBuffType> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[2107430259 ^ 0x7D9CD543];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.HasStatusByBuffType.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EStatusBuffType BuffType
		{
			get
			{
				return buffType_;
			}
			set
			{
				buffType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public HasStatusByBuffType()
		{
		}

		[DebuggerNonUserCode]
		public HasStatusByBuffType(HasStatusByBuffType other)
			: this()
		{
			buffType_ = other.buffType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public HasStatusByBuffType Clone()
		{
			return new HasStatusByBuffType(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.HasStatusByBuffType)(this)).Equals((Cfg.Commoncondition.HasStatusByBuffType)(other as HasStatusByBuffType));
		}

		[DebuggerNonUserCode]
		public bool Equals(HasStatusByBuffType other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Commoncondition.HasStatusByBuffType)(this)).BuffType != ((Cfg.Commoncondition.HasStatusByBuffType)(other)).BuffType) ? 1 : 5);
					break;
				case 0:
					num = ((other != this) ? 2 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((Cfg.Commoncondition.HasStatusByBuffType)(this)).BuffType.GetHashCode();
					goto IL_0044;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoncondition.HasStatusByBuffType)(this)).BuffType != global::Cfg.Cultivation.EStatusBuffType.None)
						{
							num = 0;
							continue;
						}
						goto IL_0044;
					}
					IL_0044:
					num = 3;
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
						goto __obf_state_1263_default;
			__obf_state_1263_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.HasStatusByBuffType)(this)).BuffType));
				goto IL_0026;
			__obf_state_1263_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1263_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1263_2;
				}
				return;
			__obf_state_1263_default:
				{
					if (((Cfg.Commoncondition.HasStatusByBuffType)(this)).BuffType != global::Cfg.Cultivation.EStatusBuffType.None)
					{
						goto __obf_state_1263_0;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_1263_3;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.HasStatusByBuffType)(this)).BuffType != global::Cfg.Cultivation.EStatusBuffType.None)
					{
						num = 0;
						continue;
					}
					goto IL_0095;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.HasStatusByBuffType)(this)).BuffType));
					goto IL_0095;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0095:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(HasStatusByBuffType other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1264_default;
			__obf_state_1264_default:
				if (((Cfg.Commoncondition.HasStatusByBuffType)(other)).BuffType != global::Cfg.Cultivation.EStatusBuffType.None)
				{
					goto __obf_state_1264_2;
				}
				goto IL_001c;
			__obf_state_1264_2:
				((Cfg.Commoncondition.HasStatusByBuffType)(this)).BuffType = (Cfg.Cultivation.EStatusBuffType)((int)((Cfg.Commoncondition.HasStatusByBuffType)(other)).BuffType);
				goto IL_001c;
			__obf_state_1264_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1264_1;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((Cfg.Commoncondition.HasStatusByBuffType)(this)).BuffType = (Cfg.Cultivation.EStatusBuffType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
