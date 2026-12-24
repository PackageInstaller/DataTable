namespace Cfg.Commoneffect
{
	public sealed class SpecialityModification : IMessage<SpecialityModification>, IMessage, IEquatable<SpecialityModification>, IDeepCloneable<SpecialityModification>, IBufferMessage
	{
		private static readonly MessageParser<SpecialityModification> _parser = new MessageParser<SpecialityModification>(() => new SpecialityModification());

		private UnknownFieldSet _unknownFields;

		public const int SpecialityTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ESpecialityType specialityType_;

		[DebuggerNonUserCode]
		public static MessageParser<SpecialityModification> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[0x23965891 ^ 597055631];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.SpecialityModification.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ESpecialityType SpecialityType
		{
			get
			{
				return specialityType_;
			}
			set
			{
				specialityType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public SpecialityModification()
		{
		}

		[DebuggerNonUserCode]
		public SpecialityModification(SpecialityModification other)
			: this()
		{
			specialityType_ = other.specialityType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public SpecialityModification Clone()
		{
			return new SpecialityModification(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.SpecialityModification)(this)).Equals((Cfg.Commoneffect.SpecialityModification)(other as SpecialityModification));
		}

		[DebuggerNonUserCode]
		public bool Equals(SpecialityModification other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.SpecialityModification)(this)).SpecialityType != ((Cfg.Commoneffect.SpecialityModification)(other)).SpecialityType) ? 4 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((other != this) ? 5 : 1);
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
					num2 = 1;
					if (((Cfg.Commoneffect.SpecialityModification)(this)).SpecialityType != global::Cfg.Cultivation.ESpecialityType.Sing)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 ^= ((Cfg.Commoneffect.SpecialityModification)(this)).SpecialityType.GetHashCode();
					goto IL_0026;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0026:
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
						goto __obf_state_1096_default;
			__obf_state_1096_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1096_3;
				}
				return;
			__obf_state_1096_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.SpecialityModification)(this)).SpecialityType));
				goto IL_0082;
			__obf_state_1096_default:
				if (((Cfg.Commoneffect.SpecialityModification)(this)).SpecialityType != global::Cfg.Cultivation.ESpecialityType.Sing)
				{
					goto __obf_state_1096_1;
				}
				goto IL_0082;
			__obf_state_1096_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0082:
				goto __obf_state_1096_0;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.SpecialityModification)(this)).SpecialityType))));
					goto IL_0074;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoneffect.SpecialityModification)(this)).SpecialityType != global::Cfg.Cultivation.ESpecialityType.Sing)
						{
							num = 1;
							continue;
						}
						goto IL_0074;
					}
					IL_0074:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(SpecialityModification other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1097_default;
			__obf_state_1097_default:
				if (((Cfg.Commoneffect.SpecialityModification)(other)).SpecialityType != global::Cfg.Cultivation.ESpecialityType.Sing)
				{
					goto __obf_state_1097_2;
				}
				goto IL_0039;
			__obf_state_1097_2:
				((Cfg.Commoneffect.SpecialityModification)(this)).SpecialityType = (Cfg.Cultivation.ESpecialityType)((int)((Cfg.Commoneffect.SpecialityModification)(other)).SpecialityType);
				goto IL_0039;
			__obf_state_1097_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_1097_1;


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
					case 3:
						((Cfg.Commoneffect.SpecialityModification)(this)).SpecialityType = (Cfg.Cultivation.ESpecialityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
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
