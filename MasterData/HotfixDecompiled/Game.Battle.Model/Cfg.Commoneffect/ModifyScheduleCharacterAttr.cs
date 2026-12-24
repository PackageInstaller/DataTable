namespace Cfg.Commoneffect
{
	public sealed class ModifyScheduleCharacterAttr : IMessage<ModifyScheduleCharacterAttr>, IMessage, IEquatable<ModifyScheduleCharacterAttr>, IDeepCloneable<ModifyScheduleCharacterAttr>, IBufferMessage
	{
		private static readonly MessageParser<ModifyScheduleCharacterAttr> _parser = new MessageParser<ModifyScheduleCharacterAttr>(() => new ModifyScheduleCharacterAttr());

		private UnknownFieldSet _unknownFields;

		public const int AttributeTypeFieldNumber = 1;

		private global::Cfg.Cultivation.EAttributeType attributeType_;

		[DebuggerNonUserCode]
		public static MessageParser<ModifyScheduleCharacterAttr> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ModifyScheduleCharacterAttr.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EAttributeType AttributeType
		{
			get
			{
				return attributeType_;
			}
			set
			{
				attributeType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ModifyScheduleCharacterAttr()
		{
		}

		[DebuggerNonUserCode]
		public ModifyScheduleCharacterAttr(ModifyScheduleCharacterAttr other)
			: this()
		{
			attributeType_ = other.attributeType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ModifyScheduleCharacterAttr Clone()
		{
			return new ModifyScheduleCharacterAttr(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).Equals((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(other as ModifyScheduleCharacterAttr));
		}

		[DebuggerNonUserCode]
		public bool Equals(ModifyScheduleCharacterAttr other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).AttributeType != ((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(other)).AttributeType) ? 3 : 5);
					break;
				case 0:
					num = ((other == this) ? 2 : 1);
					break;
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
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).AttributeType != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 1;
						continue;
					}
					goto IL_007a;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).AttributeType.GetHashCode()));
					goto IL_007a;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_007a:
					num = 0;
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
						goto __obf_state_1092_default;
			__obf_state_1092_default:
				if (((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).AttributeType != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_1092_2;
				}
				goto IL_001e;
			__obf_state_1092_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).AttributeType));
				goto IL_001e;
			__obf_state_1092_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1092_3;
				}
				return;
			__obf_state_1092_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1092_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).AttributeType))))));
					goto IL_00b8;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).AttributeType != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 1;
						continue;
					}
					goto IL_00b8;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00b8:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ModifyScheduleCharacterAttr other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1093_default;
			__obf_state_1093_default:
				if (((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(other)).AttributeType != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_1093_1;
				}
				goto IL_0059;
			__obf_state_1093_1:
				((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).AttributeType = (Cfg.Cultivation.EAttributeType)((int)((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(other)).AttributeType);
				goto IL_0059;
			__obf_state_1093_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1093_0;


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
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(this)).AttributeType = (Cfg.Cultivation.EAttributeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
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
