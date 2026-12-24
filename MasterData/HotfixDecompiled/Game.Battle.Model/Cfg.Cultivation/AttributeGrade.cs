namespace Cfg.Cultivation
{
	public sealed class AttributeGrade : IMessage<AttributeGrade>, IMessage, IEquatable<AttributeGrade>, IDeepCloneable<AttributeGrade>, IBufferMessage
	{
		private static readonly MessageParser<AttributeGrade> _parser = new MessageParser<AttributeGrade>(() => new AttributeGrade());

		private UnknownFieldSet _unknownFields;

		public const int GradeTypeFieldNumber = 1;

		private EAttributeGradeType gradeType_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int LimitFieldNumber = 3;

		private int limit_;

		public const int GrowthSmallLimitFieldNumber = 4;

		private int growthSmallLimit_;

		public const int GrowthMidLimitFieldNumber = 5;

		private int growthMidLimit_;

		public const int GrowthLargeLimitFieldNumber = 6;

		private int growthLargeLimit_;

		[DebuggerNonUserCode]
		public static MessageParser<AttributeGrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.AttributeGrade.Descriptor;

		[DebuggerNonUserCode]
		public EAttributeGradeType GradeType
		{
			get
			{
				return gradeType_;
			}
			set
			{
				gradeType_ = value;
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
		public int Limit
		{
			get
			{
				return limit_;
			}
			set
			{
				limit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GrowthSmallLimit
		{
			get
			{
				return growthSmallLimit_;
			}
			set
			{
				growthSmallLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GrowthMidLimit
		{
			get
			{
				return growthMidLimit_;
			}
			set
			{
				growthMidLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GrowthLargeLimit
		{
			get
			{
				return growthLargeLimit_;
			}
			set
			{
				growthLargeLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AttributeGrade()
		{
		}

		[DebuggerNonUserCode]
		public AttributeGrade(AttributeGrade other)
			: this()
		{
			gradeType_ = other.gradeType_;
			name_ = other.name_;
			limit_ = other.limit_;
			growthSmallLimit_ = other.growthSmallLimit_;
			growthMidLimit_ = other.growthMidLimit_;
			growthLargeLimit_ = other.growthLargeLimit_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AttributeGrade Clone()
		{
			return new AttributeGrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.AttributeGrade)(this)).Equals((Cfg.Cultivation.AttributeGrade)(other as AttributeGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(AttributeGrade other)
		{
			int num = ((other == null) ? 7 : 14);
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((other != this) ? 8 : 2);
					break;
				case 9:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit == ((Cfg.Cultivation.AttributeGrade)(other)).GrowthMidLimit) ? 1 : 15);
					break;
				case 6:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Cultivation.AttributeGrade)(this)).Limit != ((Cfg.Cultivation.AttributeGrade)(other)).Limit) ? 6 : 0);
					break;
				case 15:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit != ((Cfg.Cultivation.AttributeGrade)(other)).GrowthLargeLimit) ? 12 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Cultivation.AttributeGrade)(this)).GradeType != ((Cfg.Cultivation.AttributeGrade)(other)).GradeType) ? 9 : 11);
					break;
				case 11:
					num = ((!(((Cfg.Cultivation.AttributeGrade)(this)).Name != ((Cfg.Cultivation.AttributeGrade)(other)).Name)) ? 13 : 3);
					break;
				case 0:
					num = ((((Cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit == ((Cfg.Cultivation.AttributeGrade)(other)).GrowthSmallLimit) ? 4 : 10);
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
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.AttributeGrade)(this)).Name.GetHashCode()));
					goto IL_0102;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.AttributeGrade)(this)).GradeType != EAttributeGradeType.F)
					{
						num = 7;
						continue;
					}
					goto IL_0131;
				case 3:
					if (((Cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit.GetHashCode()));
					goto IL_024a;
				case 4:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit.GetHashCode()));
					goto IL_0046;
				case 10:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					if (((Cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit != 0)
					{
						num = 13;
						continue;
					}
					goto IL_009b;
				case 11:
					num2 ^= ((Cfg.Cultivation.AttributeGrade)(this)).Limit.GetHashCode();
					goto IL_023f;
				case 12:
					if (((Cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit != 0)
					{
						num = 1;
						continue;
					}
					goto IL_024a;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit.GetHashCode()));
					goto IL_009b;
				case 7:
					num2 ^= ((Cfg.Cultivation.AttributeGrade)(this)).GradeType.GetHashCode();
					goto IL_0131;
				case 9:
					if (((Cfg.Cultivation.AttributeGrade)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0102;
				case 8:
					{
						if (((Cfg.Cultivation.AttributeGrade)(this)).Limit != 0)
						{
							num = 11;
							continue;
						}
						goto IL_023f;
					}
					IL_0046:
					num = 6;
					continue;
					IL_023f:
					num = 3;
					continue;
					IL_0102:
					num = 8;
					continue;
					IL_009b:
					num = 12;
					continue;
					IL_0131:
					num = 9;
					continue;
					IL_024a:
					num = 4;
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
						goto __obf_state_903_default;
			__obf_state_903_5:
				if (((Cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit != 0)
				{
					goto __obf_state_903_3;
				}
				goto IL_0286;
			__obf_state_903_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit));
				goto IL_0159;
			__obf_state_903_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.AttributeGrade)(this)).Name));
				goto IL_006b;
			__obf_state_903_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit));
				goto IL_0286;
			__obf_state_903_default:
				if (((Cfg.Cultivation.AttributeGrade)(this)).GradeType != EAttributeGradeType.F)
				{
					goto __obf_state_903_13;
				}
				goto IL_00d5;
			__obf_state_903_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_903_10:
				if (((Cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit != 0)
				{
					goto __obf_state_903_8;
				}
				goto IL_0159;
			__obf_state_903_12:
				if (((Cfg.Cultivation.AttributeGrade)(this)).Limit != 0)
				{
					goto __obf_state_903_0;
				}
				goto IL_014e;
			__obf_state_903_1:
				if (_unknownFields != null)
				{
					goto __obf_state_903_11;
				}
				return;
			__obf_state_903_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.AttributeGrade)(this)).GradeType));
				goto IL_00d5;
			__obf_state_903_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit));
				goto IL_00b4;
			__obf_state_903_9:
				if (((Cfg.Cultivation.AttributeGrade)(this)).Name.Length != 0)
				{
					goto __obf_state_903_4;
				}
				goto IL_006b;
			__obf_state_903_2:
				if (((Cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit != 0)
				{
					goto __obf_state_903_7;
				}
				goto IL_00b4;
			__obf_state_903_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.AttributeGrade)(this)).Limit));
					goto IL_014e;
				}
			IL_006b:
				goto __obf_state_903_12;
			IL_00b4:
				goto __obf_state_903_1;
			IL_0159:
				goto __obf_state_903_5;
			IL_014e:
				goto __obf_state_903_10;
			IL_0286:
				goto __obf_state_903_2;
			IL_00d5:
				goto __obf_state_903_9;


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
				case 12:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit));
					goto IL_02c1;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.AttributeGrade)(this)).GradeType != EAttributeGradeType.F)
					{
						num = 0;
						continue;
					}
					goto IL_0053;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.AttributeGrade)(this)).Name))))));
					goto IL_02b6;
				case 4:
					if (((Cfg.Cultivation.AttributeGrade)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02b6;
				case 10:
					if (((Cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005b;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit))))));
					goto IL_02a0;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.AttributeGrade)(this)).GradeType))));
					goto IL_0053;
				case 9:
					if (((Cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit != 0)
					{
						num = 8;
						continue;
					}
					goto IL_02a0;
				case 6:
					if (((Cfg.Cultivation.AttributeGrade)(this)).Limit != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00e6;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.AttributeGrade)(this)).Limit))));
					goto IL_00e6;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit))));
					goto IL_005b;
				case 3:
					{
						if (((Cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit != 0)
						{
							num = 11;
							continue;
						}
						goto IL_02c1;
					}
					IL_00e6:
					num = 10;
					continue;
					IL_0053:
					num = 4;
					continue;
					IL_02a0:
					num = 12;
					continue;
					IL_005b:
					num = 3;
					continue;
					IL_02c1:
					num = 9;
					continue;
					IL_02b6:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AttributeGrade other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_904_default;
			__obf_state_904_10:
				if (((Cfg.Cultivation.AttributeGrade)(other)).Limit != 0)
				{
					goto __obf_state_904_12;
				}
				goto IL_00fe;
			__obf_state_904_7:
				((Cfg.Cultivation.AttributeGrade)(this)).Name = (string)(((Cfg.Cultivation.AttributeGrade)(other)).Name);
				goto IL_0124;
			__obf_state_904_default:
				if (((Cfg.Cultivation.AttributeGrade)(other)).GradeType != EAttributeGradeType.F)
				{
					goto __obf_state_904_6;
				}
				goto IL_0173;
			__obf_state_904_0:
				((Cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit = (((Cfg.Cultivation.AttributeGrade)(other)).GrowthLargeLimit);
				goto IL_007f;
			__obf_state_904_12:
				((Cfg.Cultivation.AttributeGrade)(this)).Limit = (((Cfg.Cultivation.AttributeGrade)(other)).Limit);
				goto IL_00fe;
			__obf_state_904_1:
				if (((Cfg.Cultivation.AttributeGrade)(other)).GrowthSmallLimit != 0)
				{
					goto __obf_state_904_2;
				}
				goto IL_01d8;
			__obf_state_904_6:
				((Cfg.Cultivation.AttributeGrade)(this)).GradeType = (Cfg.Cultivation.EAttributeGradeType)((int)((Cfg.Cultivation.AttributeGrade)(other)).GradeType);
				goto IL_0173;
			__obf_state_904_2:
				((Cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit = (((Cfg.Cultivation.AttributeGrade)(other)).GrowthSmallLimit);
				goto IL_01d8;
			__obf_state_904_4:
				if (((Cfg.Cultivation.AttributeGrade)(other)).GrowthLargeLimit != 0)
				{
					goto __obf_state_904_0;
				}
				goto IL_007f;
			__obf_state_904_5:
				((Cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit = (((Cfg.Cultivation.AttributeGrade)(other)).GrowthMidLimit);
				goto IL_0099;
			__obf_state_904_9:
				if (((Cfg.Cultivation.AttributeGrade)(other)).Name.Length != 0)
				{
					goto __obf_state_904_7;
				}
				goto IL_0124;
			__obf_state_904_3:
				if (((Cfg.Cultivation.AttributeGrade)(other)).GrowthMidLimit != 0)
				{
					goto __obf_state_904_5;
				}
				goto IL_0099;
			__obf_state_904_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0173:
				goto __obf_state_904_9;
			IL_0099:
				goto __obf_state_904_4;
			IL_0124:
				goto __obf_state_904_10;
			IL_01d8:
				goto __obf_state_904_3;
			IL_007f:
				goto __obf_state_904_8;
			IL_00fe:
				goto __obf_state_904_1;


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
					case 6:
						((Cfg.Cultivation.AttributeGrade)(this)).Limit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 != (uint)18) ? 12 : 2);
						continue;
					case 4:
						((Cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Cultivation.AttributeGrade)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 8:
						num = ((num2 == (uint)32) ? 10 : 14);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 13;
							continue;
						}
						return;
					case 11:
						((Cfg.Cultivation.AttributeGrade)(this)).GradeType = (Cfg.Cultivation.EAttributeGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)(24)) ? 8 : 5);
						continue;
					case 12:
						if (num2 == (uint)(24))
						{
							num = 6;
							continue;
						}
						goto IL_0075;
					case 5:
						num = ((num2 != (uint)8) ? 9 : 11);
						continue;
					case 3:
						((Cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0075;
						}
						num = 4;
						continue;
					case 10:
						((Cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						{
							num = ((num2 != (uint)(40)) ? 7 : 3);
							continue;
						}
						IL_0075:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
