namespace Cfg.Commoncondition
{
	public sealed class GlobalStoryField : IMessage<GlobalStoryField>, IMessage, IEquatable<GlobalStoryField>, IDeepCloneable<GlobalStoryField>, IBufferMessage
	{
		private static readonly MessageParser<GlobalStoryField> _parser = new MessageParser<GlobalStoryField>(() => new GlobalStoryField());

		private UnknownFieldSet _unknownFields;

		public const int FieldNameFieldNumber = 1;

		private global::Cfg.Dialogue.GlobalStoryFieldType fieldName_;

		public const int MinFieldNumber = 2;

		private int min_;

		public const int MaxFieldNumber = 3;

		private int max_;

		[DebuggerNonUserCode]
		public static MessageParser<GlobalStoryField> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((575908696), (-575908633))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.GlobalStoryField.Descriptor;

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
		public int Min
		{
			get
			{
				return min_;
			}
			set
			{
				min_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Max
		{
			get
			{
				return max_;
			}
			set
			{
				max_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GlobalStoryField()
		{
		}

		[DebuggerNonUserCode]
		public GlobalStoryField(GlobalStoryField other)
			: this()
		{
			fieldName_ = other.fieldName_;
			min_ = other.min_;
			max_ = other.max_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GlobalStoryField Clone()
		{
			return new GlobalStoryField(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.GlobalStoryField)(this)).Equals((Cfg.Commoncondition.GlobalStoryField)(other as GlobalStoryField));
		}

		[DebuggerNonUserCode]
		public bool Equals(GlobalStoryField other)
		{
			int num = ((other != null) ? 9 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Commoncondition.GlobalStoryField)(this)).Min == ((Cfg.Commoncondition.GlobalStoryField)(other)).Min) ? 0 : 8);
					break;
				case 7:
					num = ((((Cfg.Commoncondition.GlobalStoryField)(this)).FieldName != ((Cfg.Commoncondition.GlobalStoryField)(other)).FieldName) ? 3 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 4 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Commoncondition.GlobalStoryField)(this)).Max != ((Cfg.Commoncondition.GlobalStoryField)(other)).Max) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Commoncondition.GlobalStoryField)(this)).Max != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00df;
				case 5:
					num2 ^= ((Cfg.Commoncondition.GlobalStoryField)(this)).FieldName.GetHashCode();
					goto IL_00c9;
				case 0:
					num2 ^= ((Cfg.Commoncondition.GlobalStoryField)(this)).Max.GetHashCode();
					goto IL_00df;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.GlobalStoryField)(this)).FieldName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
					{
						num = 5;
						continue;
					}
					goto IL_00c9;
				case 7:
					if (((Cfg.Commoncondition.GlobalStoryField)(this)).Min != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d4;
				case 1:
					{
						num2 ^= ((Cfg.Commoncondition.GlobalStoryField)(this)).Min.GetHashCode();
						goto IL_00d4;
					}
					IL_00df:
					num = 6;
					continue;
					IL_00d4:
					num = 2;
					continue;
					IL_00c9:
					num = 7;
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
						goto __obf_state_1281_default;
			__obf_state_1281_7:
				if (((Cfg.Commoncondition.GlobalStoryField)(this)).Min != 0)
				{
					goto __obf_state_1281_5;
				}
				goto IL_00e8;
			__obf_state_1281_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.GlobalStoryField)(this)).FieldName));
				goto IL_00f3;
			__obf_state_1281_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.GlobalStoryField)(this)).Max));
				goto IL_0076;
			__obf_state_1281_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1281_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1281_3;
				}
				return;
			__obf_state_1281_default:
				if (((Cfg.Commoncondition.GlobalStoryField)(this)).FieldName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
				{
					goto __obf_state_1281_2;
				}
				goto IL_00f3;
			__obf_state_1281_0:
				if (((Cfg.Commoncondition.GlobalStoryField)(this)).Max != 0)
				{
					goto __obf_state_1281_6;
				}
				goto IL_0076;
			__obf_state_1281_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.GlobalStoryField)(this)).Min));
					goto IL_00e8;
				}
			IL_00f3:
				goto __obf_state_1281_7;
			IL_00e8:
				goto __obf_state_1281_0;
			IL_0076:
				goto __obf_state_1281_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.GlobalStoryField)(this)).FieldName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_007c;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((Cfg.Commoncondition.GlobalStoryField)(this)).Min != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ad;
				case 2:
					if (((Cfg.Commoncondition.GlobalStoryField)(this)).Max != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0074;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.GlobalStoryField)(this)).FieldName));
					goto IL_007c;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.GlobalStoryField)(this)).Min));
					goto IL_00ad;
				case 6:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.GlobalStoryField)(this)).Max))));
						goto IL_0074;
					}
					IL_0074:
					num = 7;
					continue;
					IL_007c:
					num = 3;
					continue;
					IL_00ad:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GlobalStoryField other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1282_default;
			__obf_state_1282_4:
				if (((Cfg.Commoncondition.GlobalStoryField)(other)).Min != 0)
				{
					goto __obf_state_1282_3;
				}
				goto IL_0095;
			__obf_state_1282_2:
				((Cfg.Commoncondition.GlobalStoryField)(this)).FieldName = (Cfg.Dialogue.GlobalStoryFieldType)((int)((Cfg.Commoncondition.GlobalStoryField)(other)).FieldName);
				goto IL_0082;
			__obf_state_1282_3:
				((Cfg.Commoncondition.GlobalStoryField)(this)).Min = (((Cfg.Commoncondition.GlobalStoryField)(other)).Min);
				goto IL_0095;
			__obf_state_1282_5:
				if (((Cfg.Commoncondition.GlobalStoryField)(other)).Max != 0)
				{
					goto __obf_state_1282_0;
				}
				goto IL_0032;
			__obf_state_1282_default:
				if (((Cfg.Commoncondition.GlobalStoryField)(other)).FieldName != global::Cfg.Dialogue.GlobalStoryFieldType.EmptyPlaceholder)
				{
					goto __obf_state_1282_2;
				}
				goto IL_0082;
			__obf_state_1282_0:
				((Cfg.Commoncondition.GlobalStoryField)(this)).Max = (((Cfg.Commoncondition.GlobalStoryField)(other)).Max);
				goto IL_0032;
			__obf_state_1282_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0095:
				goto __obf_state_1282_5;
			IL_0032:
				goto __obf_state_1282_6;
			IL_0082:
				goto __obf_state_1282_4;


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
					case 3:
						((Cfg.Commoncondition.GlobalStoryField)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Commoncondition.GlobalStoryField)(this)).FieldName = (Cfg.Dialogue.GlobalStoryFieldType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 3);
						continue;
					case 1:
						num = ((num2 == (uint)16) ? 2 : 7);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 2:
						((Cfg.Commoncondition.GlobalStoryField)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 4);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
