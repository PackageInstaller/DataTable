namespace Cfg.Cultivation
{
	public sealed class CCultivationAttributeGrade : IMessage<CCultivationAttributeGrade>, IMessage, IEquatable<CCultivationAttributeGrade>, IDeepCloneable<CCultivationAttributeGrade>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationAttributeGrade> _parser = new MessageParser<CCultivationAttributeGrade>(() => new CCultivationAttributeGrade());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private EAttributeType iD_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int GradeListFieldNumber = 3;

		private static readonly FieldCodec<AttributeGrade> _repeated_gradeList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<Cfg.Cultivation.AttributeGrade>)(Cfg.Cultivation.AttributeGrade.Parser));

		private readonly RepeatedField<AttributeGrade> gradeList_ = new RepeatedField<AttributeGrade>();

		public const int ColorFieldNumber = 4;

		private string color_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationAttributeGrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationAttributeGrade.Descriptor;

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
		public string Color
		{
			get
			{
				return color_;
			}
			set
			{
				color_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CCultivationAttributeGrade()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationAttributeGrade(CCultivationAttributeGrade other)
			: this()
		{
			iD_ = other.iD_;
			name_ = other.name_;
			gradeList_ = ((RepeatedField<Cfg.Cultivation.AttributeGrade>)(other.gradeList_)).Clone();
			color_ = other.color_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationAttributeGrade Clone()
		{
			return new CCultivationAttributeGrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Equals((Cfg.Cultivation.CCultivationAttributeGrade)(other as CCultivationAttributeGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationAttributeGrade other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Color != ((Cfg.Cultivation.CCultivationAttributeGrade)(other)).Color) ? 7 : 6);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!((RepeatedField<Cfg.Cultivation.AttributeGrade>)(gradeList_)).Equals((RepeatedField<Cfg.Cultivation.AttributeGrade>)(other.gradeList_))) ? 4 : 9);
					break;
				case 2:
					num = ((other != this) ? 3 : 8);
					break;
				case 7:
					return (byte)(0) != 0;
				case 11:
					num = ((!(((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Name != ((Cfg.Cultivation.CCultivationAttributeGrade)(other)).Name)) ? 0 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Cultivation.CCultivationAttributeGrade)(this)).ID != ((Cfg.Cultivation.CCultivationAttributeGrade)(other)).ID) ? 10 : 11);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= gradeList_.GetHashCode();
					if (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Color.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004c;
				case 1:
					num2 ^= ((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Color.GetHashCode();
					goto IL_004c;
				case 2:
					if (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c0;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).ID.GetHashCode()));
					goto IL_0044;
				case 5:
					num2 ^= ((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Name.GetHashCode();
					goto IL_00c0;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).ID != EAttributeType.Willpower)
					{
						num = 0;
						continue;
					}
					goto IL_0044;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0044:
					num = 2;
					continue;
					IL_004c:
					num = 3;
					continue;
					IL_00c0:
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
						goto __obf_state_901_default;
			__obf_state_901_7:
				((RepeatedField<Cfg.Cultivation.AttributeGrade>)(gradeList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.AttributeGrade>)(_repeated_gradeList_codec));
				if (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Color.Length != 0)
				{
					goto __obf_state_901_1;
				}
				goto IL_009e;
			__obf_state_901_default:
				if (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).ID != EAttributeType.Willpower)
				{
					goto __obf_state_901_2;
				}
				goto IL_00e7;
			__obf_state_901_4:
				if (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Name.Length != 0)
				{
					goto __obf_state_901_5;
				}
				goto IL_00d1;
			__obf_state_901_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Color));
				goto IL_009e;
			__obf_state_901_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationAttributeGrade)(this)).ID));
				goto IL_00e7;
			__obf_state_901_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_901_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Name));
				goto IL_00d1;
			__obf_state_901_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_901_0;
					}
					return;
				}
			IL_00e7:
				goto __obf_state_901_4;
			IL_00d1:
				goto __obf_state_901_7;
			IL_009e:
				goto __obf_state_901_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationAttributeGrade)(this)).ID));
					goto IL_0101;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Color));
					goto IL_014f;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Name));
					goto IL_00bc;
				case 2:
					if (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bc;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.AttributeGrade>)(gradeList_)).CalculateSize((FieldCodec<Cfg.Cultivation.AttributeGrade>)(_repeated_gradeList_codec))));
					if (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Color.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_014f;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Cultivation.CCultivationAttributeGrade)(this)).ID != EAttributeType.Willpower)
						{
							num = 0;
							continue;
						}
						goto IL_0101;
					}
					IL_014f:
					num = 4;
					continue;
					IL_0101:
					num = 2;
					continue;
					IL_00bc:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationAttributeGrade other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_902_default;
			__obf_state_902_4:
				((RepeatedField<Cfg.Cultivation.AttributeGrade>)(gradeList_)).Add((IEnumerable<Cfg.Cultivation.AttributeGrade>)(other.gradeList_));
				if (((Cfg.Cultivation.CCultivationAttributeGrade)(other)).Color.Length != 0)
				{
					goto __obf_state_902_0;
				}
				goto IL_00c1;
			__obf_state_902_6:
				((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Name = (string)(((Cfg.Cultivation.CCultivationAttributeGrade)(other)).Name);
				goto IL_010c;
			__obf_state_902_1:
				if (((Cfg.Cultivation.CCultivationAttributeGrade)(other)).Name.Length != 0)
				{
					goto __obf_state_902_6;
				}
				goto IL_010c;
			__obf_state_902_2:
				((Cfg.Cultivation.CCultivationAttributeGrade)(this)).ID = (Cfg.Cultivation.EAttributeType)((int)((Cfg.Cultivation.CCultivationAttributeGrade)(other)).ID);
				goto IL_0034;
			__obf_state_902_default:
				if (((Cfg.Cultivation.CCultivationAttributeGrade)(other)).ID != EAttributeType.Willpower)
				{
					goto __obf_state_902_2;
				}
				goto IL_0034;
			__obf_state_902_0:
				((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Color = (string)(((Cfg.Cultivation.CCultivationAttributeGrade)(other)).Color);
				goto IL_00c1;
			__obf_state_902_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_902_1;
			IL_00c1:
				goto __obf_state_902_5;
			IL_010c:
				goto __obf_state_902_4;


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
						num = 0;
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((RepeatedField<Cfg.Cultivation.AttributeGrade>)(gradeList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.AttributeGrade>)(_repeated_gradeList_codec));
						break;
					case 10:
						((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Color = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						if (num2 != (uint)34)
						{
							goto IL_0108;
						}
						num = 10;
						continue;
					default:
						num = ((num2 <= (uint)18) ? 7 : 2);
						continue;
					case 7:
						num = ((num2 == (uint)8) ? 6 : 8);
						continue;
					case 2:
						num = ((num2 == (uint)(26)) ? 4 : 5);
						continue;
					case 6:
						((Cfg.Cultivation.CCultivationAttributeGrade)(this)).ID = (Cfg.Cultivation.EAttributeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						if (num2 == (uint)18)
						{
							num = 1;
							continue;
						}
						goto IL_0108;
					case 1:
						{
							((Cfg.Cultivation.CCultivationAttributeGrade)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_0108:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
