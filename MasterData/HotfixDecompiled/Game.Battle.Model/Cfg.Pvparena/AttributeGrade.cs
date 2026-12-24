namespace Cfg.Pvparena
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Pvparena.AttributeGrade.Descriptor;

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
			return ((Cfg.Pvparena.AttributeGrade)(this)).Equals((Cfg.Pvparena.AttributeGrade)(other as AttributeGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(AttributeGrade other)
		{
			int num = ((other != null) ? 14 : 10);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((((Cfg.Pvparena.AttributeGrade)(this)).GrowthLargeLimit != ((Cfg.Pvparena.AttributeGrade)(other)).GrowthLargeLimit) ? 0 : 1);
					break;
				case 15:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Pvparena.AttributeGrade)(this)).GrowthMidLimit != ((Cfg.Pvparena.AttributeGrade)(other)).GrowthMidLimit) ? 15 : 13);
					break;
				case 11:
					num = ((((Cfg.Pvparena.AttributeGrade)(this)).Name != ((Cfg.Pvparena.AttributeGrade)(other)).Name) ? 9 : 12);
					break;
				case 9:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((Cfg.Pvparena.AttributeGrade)(this)).Limit != ((Cfg.Pvparena.AttributeGrade)(other)).Limit) ? 5 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 14:
					num = ((other != this) ? 4 : 6);
					break;
				case 4:
					num = ((((Cfg.Pvparena.AttributeGrade)(this)).GradeType != ((Cfg.Pvparena.AttributeGrade)(other)).GradeType) ? 3 : 11);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Pvparena.AttributeGrade)(this)).GrowthSmallLimit != ((Cfg.Pvparena.AttributeGrade)(other)).GrowthSmallLimit) ? 7 : 8);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (((Cfg.Pvparena.AttributeGrade)(this)).GrowthMidLimit != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00f2;
				case 9:
					num2 ^= ((Cfg.Pvparena.AttributeGrade)(this)).GrowthMidLimit.GetHashCode();
					goto IL_00f2;
				case 2:
					num2 ^= ((Cfg.Pvparena.AttributeGrade)(this)).Limit.GetHashCode();
					goto IL_0135;
				case 3:
					num2 ^= ((Cfg.Pvparena.AttributeGrade)(this)).GradeType.GetHashCode();
					goto IL_01d1;
				case 0:
					if (((Cfg.Pvparena.AttributeGrade)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01dc;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.AttributeGrade)(this)).Name.GetHashCode()));
					goto IL_01dc;
				case 1:
					if (((Cfg.Pvparena.AttributeGrade)(this)).Limit != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0135;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 13:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Pvparena.AttributeGrade)(this)).GrowthLargeLimit.GetHashCode();
					goto IL_00fd;
				case 7:
					if (((Cfg.Pvparena.AttributeGrade)(this)).GrowthSmallLimit != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01ae;
				case 4:
					num2 ^= ((Cfg.Pvparena.AttributeGrade)(this)).GrowthSmallLimit.GetHashCode();
					goto IL_01ae;
				case 11:
					if (((Cfg.Pvparena.AttributeGrade)(this)).GrowthLargeLimit != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00fd;
				default:
					{
						num2 = 1;
						if (((Cfg.Pvparena.AttributeGrade)(this)).GradeType != EAttributeGradeType.E)
						{
							num = 3;
							continue;
						}
						goto IL_01d1;
					}
					IL_01d1:
					num = 0;
					continue;
					IL_0135:
					num = 7;
					continue;
					IL_01ae:
					num = 10;
					continue;
					IL_00fd:
					num = 13;
					continue;
					IL_00f2:
					num = 11;
					continue;
					IL_01dc:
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
						goto __obf_state_592_default;
			__obf_state_592_12:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_592_7:
				if (((Cfg.Pvparena.AttributeGrade)(this)).GrowthSmallLimit != 0)
				{
					goto __obf_state_592_2;
				}
				goto IL_018d;
			__obf_state_592_8:
				if (((Cfg.Pvparena.AttributeGrade)(this)).Name.Length != 0)
				{
					goto __obf_state_592_1;
				}
				goto IL_00a0;
			__obf_state_592_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.AttributeGrade)(this)).GrowthLargeLimit));
				goto IL_0125;
			__obf_state_592_default:
				if (((Cfg.Pvparena.AttributeGrade)(this)).GradeType != EAttributeGradeType.E)
				{
					goto __obf_state_592_9;
				}
				goto IL_01fb;
			__obf_state_592_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Pvparena.AttributeGrade)(this)).Name));
				goto IL_00a0;
			__obf_state_592_11:
				if (((Cfg.Pvparena.AttributeGrade)(this)).GrowthLargeLimit != 0)
				{
					goto __obf_state_592_5;
				}
				goto IL_0125;
			__obf_state_592_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.AttributeGrade)(this)).GrowthMidLimit));
				goto IL_01e5;
			__obf_state_592_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.AttributeGrade)(this)).Limit));
				goto IL_01f0;
			__obf_state_592_10:
				if (_unknownFields != null)
				{
					goto __obf_state_592_12;
				}
				return;
			__obf_state_592_13:
				if (((Cfg.Pvparena.AttributeGrade)(this)).Limit != 0)
				{
					goto __obf_state_592_4;
				}
				goto IL_01f0;
			__obf_state_592_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Pvparena.AttributeGrade)(this)).GradeType));
				goto IL_01fb;
			__obf_state_592_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.AttributeGrade)(this)).GrowthSmallLimit));
				goto IL_018d;
			__obf_state_592_0:
				{
					if (((Cfg.Pvparena.AttributeGrade)(this)).GrowthMidLimit != 0)
					{
						goto __obf_state_592_3;
					}
					goto IL_01e5;
				}
			IL_018d:
				goto __obf_state_592_0;
			IL_00a0:
				goto __obf_state_592_13;
			IL_01f0:
				goto __obf_state_592_7;
			IL_01e5:
				goto __obf_state_592_11;
			IL_01fb:
				goto __obf_state_592_8;
			IL_0125:
				goto __obf_state_592_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Pvparena.AttributeGrade)(this)).Name))));
					goto IL_00df;
				case 1:
					if (((Cfg.Pvparena.AttributeGrade)(this)).Limit != 0)
					{
						num = 6;
						continue;
					}
					goto IL_019e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Pvparena.AttributeGrade)(this)).GradeType != EAttributeGradeType.E)
					{
						num = 3;
						continue;
					}
					goto IL_0101;
				case 7:
					if (((Cfg.Pvparena.AttributeGrade)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00df;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.AttributeGrade)(this)).GrowthSmallLimit))))));
					goto IL_01a9;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.AttributeGrade)(this)).Limit))));
					goto IL_019e;
				case 2:
					if (((Cfg.Pvparena.AttributeGrade)(this)).GrowthMidLimit != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0260;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.AttributeGrade)(this)).GrowthLargeLimit));
					goto IL_008f;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Pvparena.AttributeGrade)(this)).GradeType));
					goto IL_0101;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.AttributeGrade)(this)).GrowthMidLimit));
					goto IL_0260;
				case 11:
					if (((Cfg.Pvparena.AttributeGrade)(this)).GrowthLargeLimit != 0)
					{
						num = 12;
						continue;
					}
					goto IL_008f;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 8:
					{
						if (((Cfg.Pvparena.AttributeGrade)(this)).GrowthSmallLimit != 0)
						{
							num = 5;
							continue;
						}
						goto IL_01a9;
					}
					IL_0101:
					num = 7;
					continue;
					IL_008f:
					num = 0;
					continue;
					IL_00df:
					num = 1;
					continue;
					IL_0260:
					num = 11;
					continue;
					IL_01a9:
					num = 2;
					continue;
					IL_019e:
					num = 8;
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
						goto __obf_state_593_default;
			__obf_state_593_0:
				((Cfg.Pvparena.AttributeGrade)(this)).GrowthLargeLimit = (((Cfg.Pvparena.AttributeGrade)(other)).GrowthLargeLimit);
				goto IL_0067;
			__obf_state_593_7:
				((Cfg.Pvparena.AttributeGrade)(this)).Name = (string)(((Cfg.Pvparena.AttributeGrade)(other)).Name);
				goto IL_015d;
			__obf_state_593_1:
				if (((Cfg.Pvparena.AttributeGrade)(other)).GrowthMidLimit != 0)
				{
					goto __obf_state_593_6;
				}
				goto IL_00ce;
			__obf_state_593_3:
				if (((Cfg.Pvparena.AttributeGrade)(other)).GrowthLargeLimit != 0)
				{
					goto __obf_state_593_0;
				}
				goto IL_0067;
			__obf_state_593_default:
				if (((Cfg.Pvparena.AttributeGrade)(other)).GradeType != EAttributeGradeType.E)
				{
					goto __obf_state_593_8;
				}
				goto IL_012f;
			__obf_state_593_10:
				if (((Cfg.Pvparena.AttributeGrade)(other)).Limit != 0)
				{
					goto __obf_state_593_4;
				}
				goto IL_0152;
			__obf_state_593_12:
				if (((Cfg.Pvparena.AttributeGrade)(other)).Name.Length != 0)
				{
					goto __obf_state_593_7;
				}
				goto IL_015d;
			__obf_state_593_5:
				if (((Cfg.Pvparena.AttributeGrade)(other)).GrowthSmallLimit != 0)
				{
					goto __obf_state_593_2;
				}
				goto IL_00f3;
			__obf_state_593_2:
				((Cfg.Pvparena.AttributeGrade)(this)).GrowthSmallLimit = (((Cfg.Pvparena.AttributeGrade)(other)).GrowthSmallLimit);
				goto IL_00f3;
			__obf_state_593_8:
				((Cfg.Pvparena.AttributeGrade)(this)).GradeType = (Cfg.Pvparena.EAttributeGradeType)((int)((Cfg.Pvparena.AttributeGrade)(other)).GradeType);
				goto IL_012f;
			__obf_state_593_6:
				((Cfg.Pvparena.AttributeGrade)(this)).GrowthMidLimit = (((Cfg.Pvparena.AttributeGrade)(other)).GrowthMidLimit);
				goto IL_00ce;
			__obf_state_593_4:
				((Cfg.Pvparena.AttributeGrade)(this)).Limit = (((Cfg.Pvparena.AttributeGrade)(other)).Limit);
				goto IL_0152;
			__obf_state_593_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0067:
				goto __obf_state_593_9;
			IL_00f3:
				goto __obf_state_593_1;
			IL_00ce:
				goto __obf_state_593_3;
			IL_0152:
				goto __obf_state_593_5;
			IL_015d:
				goto __obf_state_593_10;
			IL_012f:
				goto __obf_state_593_12;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 12:
						((Cfg.Pvparena.AttributeGrade)(this)).GrowthLargeLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Pvparena.AttributeGrade)(this)).Limit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if (num2 != (uint)(24))
						{
							goto IL_011d;
						}
						num = 7;
						continue;
					case 6:
						((Cfg.Pvparena.AttributeGrade)(this)).GrowthMidLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 3 : 9);
						continue;
					case 2:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_011d;
						}
						num = 12;
						continue;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)32) ? 4 : 11);
						continue;
					case 4:
						((Cfg.Pvparena.AttributeGrade)(this)).GrowthSmallLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Pvparena.AttributeGrade)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 9:
						num = ((num2 == (uint)8) ? 10 : 5);
						continue;
					case 5:
						num = ((num2 == (uint)18) ? 1 : 14);
						continue;
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 11:
						num = ((num2 != (uint)(40)) ? 2 : 6);
						continue;
					case 10:
						{
							((Cfg.Pvparena.AttributeGrade)(this)).GradeType = (Cfg.Pvparena.EAttributeGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_011d:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
