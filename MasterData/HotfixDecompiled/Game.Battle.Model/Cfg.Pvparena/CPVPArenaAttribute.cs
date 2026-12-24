namespace Cfg.Pvparena
{
	public sealed class CPVPArenaAttribute : IMessage<CPVPArenaAttribute>, IMessage, IEquatable<CPVPArenaAttribute>, IDeepCloneable<CPVPArenaAttribute>, IBufferMessage
	{
		private static readonly MessageParser<CPVPArenaAttribute> _parser = new MessageParser<CPVPArenaAttribute>(() => new CPVPArenaAttribute());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private EAttributeType iD_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int GradeListFieldNumber = 3;

		private static readonly FieldCodec<AttributeGrade> _repeated_gradeList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<Cfg.Pvparena.AttributeGrade>)(Cfg.Pvparena.AttributeGrade.Parser));

		private readonly RepeatedField<AttributeGrade> gradeList_ = new RepeatedField<AttributeGrade>();

		[DebuggerNonUserCode]
		public static MessageParser<CPVPArenaAttribute> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CPVPArenaAttribute.Descriptor;

		[DebuggerNonUserCode]
		public EAttributeType ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<AttributeGrade> GradeList => gradeList_;

		[DebuggerNonUserCode]
		public CPVPArenaAttribute()
		{
		}

		[DebuggerNonUserCode]
		public CPVPArenaAttribute(CPVPArenaAttribute other)
			: this()
		{
			iD_ = other.iD_;
			name_ = other.name_;
			gradeList_ = ((RepeatedField<Cfg.Pvparena.AttributeGrade>)(other.gradeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPVPArenaAttribute Clone()
		{
			return new CPVPArenaAttribute(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CPVPArenaAttribute)(this)).Equals((CPVPArenaAttribute)(other as CPVPArenaAttribute));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPVPArenaAttribute other)
		{
			int num = ((other == null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 6:
					num = (((RepeatedField<Cfg.Pvparena.AttributeGrade>)(gradeList_)).Equals((RepeatedField<Cfg.Pvparena.AttributeGrade>)(other.gradeList_)) ? 3 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 0 : 1);
					break;
				case 5:
					num = ((!(((CPVPArenaAttribute)(this)).Name != ((CPVPArenaAttribute)(other)).Name)) ? 6 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 0:
					num = ((((CPVPArenaAttribute)(this)).ID != ((CPVPArenaAttribute)(other)).ID) ? 8 : 5);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 ^= ((CPVPArenaAttribute)(this)).ID.GetHashCode();
					goto IL_0026;
				default:
					num2 = 1;
					if (((CPVPArenaAttribute)(this)).ID != EAttributeType.Willpower)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 5:
					if (((CPVPArenaAttribute)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0052;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CPVPArenaAttribute)(this)).Name.GetHashCode()));
					goto IL_0052;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (gradeList_.GetHashCode()));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0026:
					num = 5;
					continue;
					IL_0052:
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
						goto __obf_state_590_default;
			__obf_state_590_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_590_4:
				((RepeatedField<Cfg.Pvparena.AttributeGrade>)(gradeList_)).WriteTo(ref output, (FieldCodec<Cfg.Pvparena.AttributeGrade>)(_repeated_gradeList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_590_1;
				}
				return;
			__obf_state_590_5:
				if (((CPVPArenaAttribute)(this)).Name.Length != 0)
				{
					goto __obf_state_590_2;
				}
				goto IL_00a0;
			__obf_state_590_default:
				if (((CPVPArenaAttribute)(this)).ID != EAttributeType.Willpower)
				{
					goto __obf_state_590_3;
				}
				goto IL_003c;
			__obf_state_590_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CPVPArenaAttribute)(this)).Name));
				goto IL_00a0;
			__obf_state_590_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CPVPArenaAttribute)(this)).ID));
					goto IL_003c;
				}
			IL_003c:
				goto __obf_state_590_5;
			IL_00a0:
				goto __obf_state_590_4;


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
					if (((CPVPArenaAttribute)(this)).ID != EAttributeType.Willpower)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CPVPArenaAttribute)(this)).Name))));
					goto IL_0123;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((CPVPArenaAttribute)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0123;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CPVPArenaAttribute)(this)).ID))))));
					goto IL_0026;
				case 3:
					{
						num2 += ((RepeatedField<Cfg.Pvparena.AttributeGrade>)(gradeList_)).CalculateSize((FieldCodec<Cfg.Pvparena.AttributeGrade>)(_repeated_gradeList_codec));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0026:
					num = 5;
					continue;
					IL_0123:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPVPArenaAttribute other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_591_default;
			__obf_state_591_1:
				if (((CPVPArenaAttribute)(other)).Name.Length != 0)
				{
					goto __obf_state_591_0;
				}
				goto IL_006d;
			__obf_state_591_default:
				if (((CPVPArenaAttribute)(other)).ID != EAttributeType.Willpower)
				{
					goto __obf_state_591_2;
				}
				goto IL_0075;
			__obf_state_591_2:
				((CPVPArenaAttribute)(this)).ID = (Cfg.Pvparena.EAttributeType)((int)((CPVPArenaAttribute)(other)).ID);
				goto IL_0075;
			__obf_state_591_0:
				((CPVPArenaAttribute)(this)).Name = (string)(((CPVPArenaAttribute)(other)).Name);
				goto IL_006d;
			__obf_state_591_3:
				{
					((RepeatedField<Cfg.Pvparena.AttributeGrade>)(gradeList_)).Add((IEnumerable<Cfg.Pvparena.AttributeGrade>)(other.gradeList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006d:
				goto __obf_state_591_3;
			IL_0075:
				goto __obf_state_591_1;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 6:
						((CPVPArenaAttribute)(this)).ID = (Cfg.Pvparena.EAttributeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						((RepeatedField<Cfg.Pvparena.AttributeGrade>)(gradeList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Pvparena.AttributeGrade>)(_repeated_gradeList_codec));
						break;
					case 5:
						num = ((num2 != (uint)(26)) ? 2 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 6 : 4);
						continue;
					case 0:
						((CPVPArenaAttribute)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 4:
						num = ((num2 == (uint)18) ? 0 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
