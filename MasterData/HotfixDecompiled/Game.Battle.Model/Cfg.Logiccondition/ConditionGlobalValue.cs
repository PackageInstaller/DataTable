namespace Cfg.Logiccondition
{
	public sealed class ConditionGlobalValue : IMessage<ConditionGlobalValue>, IMessage, IEquatable<ConditionGlobalValue>, IDeepCloneable<ConditionGlobalValue>, IBufferMessage
	{
		private static readonly MessageParser<ConditionGlobalValue> _parser = new MessageParser<ConditionGlobalValue>(() => new ConditionGlobalValue());

		private UnknownFieldSet _unknownFields;

		public const int FieldNameFieldNumber = 1;

		private global::Cfg.Dialogue.GlobalStoryFieldType fieldName_;

		public const int CompareFieldNumber = 2;

		private int compare_;

		public const int ValueLimitFieldNumber = 3;

		private int valueLimit_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionGlobalValue> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionGlobalValue.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Dialogue.GlobalStoryFieldType FieldName
		{
			get
			{
				return fieldName_;
			}
			set
			{
				fieldName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Compare
		{
			get
			{
				return compare_;
			}
			set
			{
				compare_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ValueLimit
		{
			get
			{
				return valueLimit_;
			}
			set
			{
				valueLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionGlobalValue()
		{
		}

		[DebuggerNonUserCode]
		public ConditionGlobalValue(ConditionGlobalValue other)
			: this()
		{
			fieldName_ = other.fieldName_;
			compare_ = other.compare_;
			valueLimit_ = other.valueLimit_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionGlobalValue Clone()
		{
			return new ConditionGlobalValue(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionGlobalValue)(this)).Equals((Cfg.Logiccondition.ConditionGlobalValue)(other as ConditionGlobalValue));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionGlobalValue other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Logiccondition.ConditionGlobalValue)(this)).FieldName != ((Cfg.Logiccondition.ConditionGlobalValue)(other)).FieldName) ? 6 : 4);
					break;
				case 3:
					num = ((((Cfg.Logiccondition.ConditionGlobalValue)(this)).ValueLimit != ((Cfg.Logiccondition.ConditionGlobalValue)(other)).ValueLimit) ? 7 : 1);
					break;
				case 0:
					num = ((other == this) ? 9 : 5);
					break;
				case 8:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Logiccondition.ConditionGlobalValue)(this)).Compare == ((Cfg.Logiccondition.ConditionGlobalValue)(other)).Compare) ? 3 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= ((Cfg.Logiccondition.ConditionGlobalValue)(this)).FieldName.GetHashCode();
					goto IL_00f7;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionGlobalValue)(this)).FieldName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
					{
						num = 6;
						continue;
					}
					goto IL_00f7;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 ^= ((Cfg.Logiccondition.ConditionGlobalValue)(this)).ValueLimit.GetHashCode();
					goto IL_004f;
				case 0:
					if (((Cfg.Logiccondition.ConditionGlobalValue)(this)).Compare != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ec;
				case 4:
					num2 ^= ((Cfg.Logiccondition.ConditionGlobalValue)(this)).Compare.GetHashCode();
					goto IL_00ec;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						if (((Cfg.Logiccondition.ConditionGlobalValue)(this)).ValueLimit != 0)
						{
							num = 5;
							continue;
						}
						goto IL_004f;
					}
					IL_00f7:
					num = 0;
					continue;
					IL_00ec:
					num = 1;
					continue;
					IL_004f:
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
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionGlobalValue)(this)).ValueLimit));
					break;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionGlobalValue)(this)).Compare));
					goto IL_011b;
				default:
					if (((Cfg.Logiccondition.ConditionGlobalValue)(this)).FieldName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
					{
						num = 5;
						continue;
					}
					goto IL_0126;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionGlobalValue)(this)).FieldName));
					goto IL_0126;
				case 1:
					if (((Cfg.Logiccondition.ConditionGlobalValue)(this)).Compare != 0)
					{
						num = 2;
						continue;
					}
					goto IL_011b;
				case 0:
					{
						if (((Cfg.Logiccondition.ConditionGlobalValue)(this)).ValueLimit != 0)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_0126:
					num = 1;
					continue;
					IL_011b:
					num = 0;
					continue;
				}
				num = 4;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionGlobalValue)(this)).Compare));
					goto IL_00e5;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((Cfg.Logiccondition.ConditionGlobalValue)(this)).ValueLimit != 0)
					{
						num = 1;
						continue;
					}
					goto IL_008b;
				case 2:
					if (((Cfg.Logiccondition.ConditionGlobalValue)(this)).Compare != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00e5;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionGlobalValue)(this)).FieldName));
					goto IL_00fb;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionGlobalValue)(this)).ValueLimit));
					goto IL_008b;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Logiccondition.ConditionGlobalValue)(this)).FieldName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_00fb;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_008b:
					num = 5;
					continue;
					IL_00fb:
					num = 2;
					continue;
					IL_00e5:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionGlobalValue other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_731_default;
			__obf_state_731_1:
				if (((Cfg.Logiccondition.ConditionGlobalValue)(other)).ValueLimit != 0)
				{
					goto __obf_state_731_5;
				}
				goto IL_0076;
			__obf_state_731_0:
				((Cfg.Logiccondition.ConditionGlobalValue)(this)).Compare = (((Cfg.Logiccondition.ConditionGlobalValue)(other)).Compare);
				goto IL_00d0;
			__obf_state_731_default:
				if (((Cfg.Logiccondition.ConditionGlobalValue)(other)).FieldName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
				{
					goto __obf_state_731_4;
				}
				goto IL_00e6;
			__obf_state_731_5:
				((Cfg.Logiccondition.ConditionGlobalValue)(this)).ValueLimit = (((Cfg.Logiccondition.ConditionGlobalValue)(other)).ValueLimit);
				goto IL_0076;
			__obf_state_731_4:
				((Cfg.Logiccondition.ConditionGlobalValue)(this)).FieldName = (Cfg.Dialogue.GlobalStoryFieldType)((int)((Cfg.Logiccondition.ConditionGlobalValue)(other)).FieldName);
				goto IL_00e6;
			__obf_state_731_2:
				if (((Cfg.Logiccondition.ConditionGlobalValue)(other)).Compare != 0)
				{
					goto __obf_state_731_0;
				}
				goto IL_00d0;
			__obf_state_731_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0076:
				goto __obf_state_731_6;
			IL_00e6:
				goto __obf_state_731_2;
			IL_00d0:
				goto __obf_state_731_1;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 == (uint)16) ? 2 : 6);
						continue;
					case 3:
						((Cfg.Logiccondition.ConditionGlobalValue)(this)).ValueLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)(24)) ? 3 : 5);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 0:
						((Cfg.Logiccondition.ConditionGlobalValue)(this)).FieldName = (Cfg.Dialogue.GlobalStoryFieldType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 1);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Logiccondition.ConditionGlobalValue)(this)).Compare = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
