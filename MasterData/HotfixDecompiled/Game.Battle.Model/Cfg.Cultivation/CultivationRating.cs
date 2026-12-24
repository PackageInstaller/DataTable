namespace Cfg.Cultivation
{
	public sealed class CultivationRating : IMessage<CultivationRating>, IMessage, IEquatable<CultivationRating>, IDeepCloneable<CultivationRating>, IBufferMessage
	{
		private static readonly MessageParser<CultivationRating> _parser = new MessageParser<CultivationRating>(() => new CultivationRating());

		private UnknownFieldSet _unknownFields;

		public const int GradeIDFieldNumber = 1;

		private int gradeID_;

		public const int GradeNameFieldNumber = 2;

		private int gradeName_;

		public const int GradeTypeFieldNumber = 3;

		private EMemoryCardGradeType gradeType_;

		public const int LimitFieldNumber = 4;

		private int limit_;

		public const int MaxQualityTypeFieldNumber = 5;

		private int maxQualityType_;

		public const int StyleFieldNumber = 6;

		private int style_;

		public const int MaxNumFieldNumber = 7;

		private int maxNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivationRating> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CultivationRating.Descriptor;

		[DebuggerNonUserCode]
		public int GradeID
		{
			get
			{
				return gradeID_;
			}
			set
			{
				gradeID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GradeName
		{
			get
			{
				return gradeName_;
			}
			set
			{
				gradeName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EMemoryCardGradeType GradeType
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
		public int MaxQualityType
		{
			get
			{
				return maxQualityType_;
			}
			set
			{
				maxQualityType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Style
		{
			get
			{
				return style_;
			}
			set
			{
				style_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxNum
		{
			get
			{
				return maxNum_;
			}
			set
			{
				maxNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivationRating()
		{
		}

		[DebuggerNonUserCode]
		public CultivationRating(CultivationRating other)
			: this()
		{
			gradeID_ = other.gradeID_;
			gradeName_ = other.gradeName_;
			gradeType_ = other.gradeType_;
			limit_ = other.limit_;
			maxQualityType_ = other.maxQualityType_;
			style_ = other.style_;
			maxNum_ = other.maxNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivationRating Clone()
		{
			return new CultivationRating(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CultivationRating)(this)).Equals((Cfg.Cultivation.CultivationRating)(other as CultivationRating));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivationRating other)
		{
			int num = ((other != null) ? 15 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Cultivation.CultivationRating)(this)).GradeName == ((Cfg.Cultivation.CultivationRating)(other)).GradeName) ? 10 : 3);
					break;
				case 13:
					num = ((((Cfg.Cultivation.CultivationRating)(this)).Style == ((Cfg.Cultivation.CultivationRating)(other)).Style) ? 6 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 15:
					num = ((other != this) ? 0 : 11);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Cultivation.CultivationRating)(this)).MaxQualityType != ((Cfg.Cultivation.CultivationRating)(other)).MaxQualityType) ? 16 : 13);
					break;
				case 17:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Cultivation.CultivationRating)(this)).MaxNum == ((Cfg.Cultivation.CultivationRating)(other)).MaxNum) ? 9 : 14);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Cultivation.CultivationRating)(this)).GradeID != ((Cfg.Cultivation.CultivationRating)(other)).GradeID) ? 12 : 2);
					break;
				case 8:
					num = ((((Cfg.Cultivation.CultivationRating)(this)).Limit != ((Cfg.Cultivation.CultivationRating)(other)).Limit) ? 7 : 5);
					break;
				case 14:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 11:
					return (byte)(1) != 0;
				case 16:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Cultivation.CultivationRating)(this)).GradeType != ((Cfg.Cultivation.CultivationRating)(other)).GradeType) ? 17 : 8);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 14:
					if (((Cfg.Cultivation.CultivationRating)(this)).GradeName != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01e0;
				case 2:
					num2 ^= ((Cfg.Cultivation.CultivationRating)(this)).Style.GetHashCode();
					goto IL_00f9;
				case 5:
					if (((Cfg.Cultivation.CultivationRating)(this)).MaxNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_010f;
				case 4:
					if (((Cfg.Cultivation.CultivationRating)(this)).Style != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f9;
				case 13:
					num2 ^= ((Cfg.Cultivation.CultivationRating)(this)).MaxQualityType.GetHashCode();
					goto IL_01d5;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CultivationRating)(this)).GradeID.GetHashCode()));
					goto IL_00be;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CultivationRating)(this)).GradeType.GetHashCode()));
					goto IL_0104;
				case 12:
					if (((Cfg.Cultivation.CultivationRating)(this)).Limit != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00ee;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CultivationRating)(this)).GradeID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00be;
				case 15:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 10:
					if (((Cfg.Cultivation.CultivationRating)(this)).GradeType != EMemoryCardGradeType.Level0)
					{
						num = 0;
						continue;
					}
					goto IL_0104;
				case 7:
					num2 ^= ((Cfg.Cultivation.CultivationRating)(this)).MaxNum.GetHashCode();
					goto IL_010f;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CultivationRating)(this)).GradeName.GetHashCode()));
					goto IL_01e0;
				case 3:
					if (((Cfg.Cultivation.CultivationRating)(this)).MaxQualityType != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01d5;
				case 11:
					{
						num2 ^= ((Cfg.Cultivation.CultivationRating)(this)).Limit.GetHashCode();
						goto IL_00ee;
					}
					IL_01e0:
					num = 10;
					continue;
					IL_010f:
					num = 15;
					continue;
					IL_00f9:
					num = 5;
					continue;
					IL_00ee:
					num = 3;
					continue;
					IL_0104:
					num = 12;
					continue;
					IL_00be:
					num = 14;
					continue;
					IL_01d5:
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
						goto __obf_state_957_default;
			__obf_state_957_10:
				if (((Cfg.Cultivation.CultivationRating)(this)).MaxQualityType != 0)
				{
					goto __obf_state_957_7;
				}
				goto IL_00c1;
			__obf_state_957_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CultivationRating)(this)).GradeID));
				goto IL_0213;
			__obf_state_957_15:
				if (_unknownFields != null)
				{
					goto __obf_state_957_13;
				}
				return;
			__obf_state_957_default:
				if (((Cfg.Cultivation.CultivationRating)(this)).GradeID != 0)
				{
					goto __obf_state_957_5;
				}
				goto IL_0213;
			__obf_state_957_12:
				if (((Cfg.Cultivation.CultivationRating)(this)).Style != 0)
				{
					goto __obf_state_957_2;
				}
				goto IL_01c3;
			__obf_state_957_13:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_957_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CultivationRating)(this)).GradeType));
				goto IL_004e;
			__obf_state_957_3:
				if (((Cfg.Cultivation.CultivationRating)(this)).Limit != 0)
				{
					goto __obf_state_957_11;
				}
				goto IL_024f;
			__obf_state_957_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CultivationRating)(this)).MaxNum));
				goto IL_009b;
			__obf_state_957_8:
				if (((Cfg.Cultivation.CultivationRating)(this)).GradeType != EMemoryCardGradeType.Level0)
				{
					goto __obf_state_957_6;
				}
				goto IL_004e;
			__obf_state_957_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CultivationRating)(this)).Limit));
				goto IL_024f;
			__obf_state_957_1:
				if (((Cfg.Cultivation.CultivationRating)(this)).MaxNum != 0)
				{
					goto __obf_state_957_0;
				}
				goto IL_009b;
			__obf_state_957_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CultivationRating)(this)).MaxQualityType));
				goto IL_00c1;
			__obf_state_957_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CultivationRating)(this)).Style));
				goto IL_01c3;
			__obf_state_957_9:
				if (((Cfg.Cultivation.CultivationRating)(this)).GradeName != 0)
				{
					goto __obf_state_957_14;
				}
				goto IL_00de;
			__obf_state_957_14:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CultivationRating)(this)).GradeName));
					goto IL_00de;
				}
			IL_00de:
				goto __obf_state_957_8;
			IL_00c1:
				goto __obf_state_957_12;
			IL_009b:
				goto __obf_state_957_15;
			IL_024f:
				goto __obf_state_957_10;
			IL_004e:
				goto __obf_state_957_3;
			IL_0213:
				goto __obf_state_957_9;
			IL_01c3:
				goto __obf_state_957_1;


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
				case 10:
					if (((Cfg.Cultivation.CultivationRating)(this)).MaxQualityType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01de;
				case 3:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CultivationRating)(this)).Style))));
					goto IL_0059;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CultivationRating)(this)).GradeType))));
					goto IL_010e;
				case 15:
					if (((Cfg.Cultivation.CultivationRating)(this)).Style != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0059;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CultivationRating)(this)).GradeID))));
					goto IL_022e;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CultivationRating)(this)).Limit))))));
					goto IL_0148;
				case 7:
					if (((Cfg.Cultivation.CultivationRating)(this)).Limit != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0148;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CultivationRating)(this)).GradeID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_022e;
				case 0:
					if (((Cfg.Cultivation.CultivationRating)(this)).GradeName != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0069;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CultivationRating)(this)).MaxQualityType))));
					goto IL_01de;
				case 12:
					if (((Cfg.Cultivation.CultivationRating)(this)).GradeType != EMemoryCardGradeType.Level0)
					{
						num = 14;
						continue;
					}
					goto IL_010e;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CultivationRating)(this)).MaxNum));
					goto IL_0061;
				case 9:
					if (((Cfg.Cultivation.CultivationRating)(this)).MaxNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0061;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CultivationRating)(this)).GradeName));
						goto IL_0069;
					}
					IL_0061:
					num = 3;
					continue;
					IL_0059:
					num = 9;
					continue;
					IL_0069:
					num = 12;
					continue;
					IL_01de:
					num = 15;
					continue;
					IL_0148:
					num = 10;
					continue;
					IL_022e:
					num = 0;
					continue;
					IL_010e:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivationRating other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_958_default;
			__obf_state_958_8:
				((Cfg.Cultivation.CultivationRating)(this)).Style = (((Cfg.Cultivation.CultivationRating)(other)).Style);
				goto IL_021f;
			__obf_state_958_2:
				if (((Cfg.Cultivation.CultivationRating)(other)).Style != 0)
				{
					goto __obf_state_958_8;
				}
				goto IL_021f;
			__obf_state_958_3:
				if (((Cfg.Cultivation.CultivationRating)(other)).Limit != 0)
				{
					goto __obf_state_958_5;
				}
				goto IL_01d4;
			__obf_state_958_10:
				if (((Cfg.Cultivation.CultivationRating)(other)).MaxNum != 0)
				{
					goto __obf_state_958_14;
				}
				goto IL_00bc;
			__obf_state_958_12:
				if (((Cfg.Cultivation.CultivationRating)(other)).GradeName != 0)
				{
					goto __obf_state_958_11;
				}
				goto IL_009f;
			__obf_state_958_1:
				((Cfg.Cultivation.CultivationRating)(this)).MaxQualityType = (((Cfg.Cultivation.CultivationRating)(other)).MaxQualityType);
				goto IL_00cf;
			__obf_state_958_9:
				((Cfg.Cultivation.CultivationRating)(this)).GradeID = (((Cfg.Cultivation.CultivationRating)(other)).GradeID);
				goto IL_022a;
			__obf_state_958_5:
				((Cfg.Cultivation.CultivationRating)(this)).Limit = (((Cfg.Cultivation.CultivationRating)(other)).Limit);
				goto IL_01d4;
			__obf_state_958_4:
				((Cfg.Cultivation.CultivationRating)(this)).GradeType = (Cfg.Cultivation.EMemoryCardGradeType)((int)((Cfg.Cultivation.CultivationRating)(other)).GradeType);
				goto IL_0120;
			__obf_state_958_6:
				if (((Cfg.Cultivation.CultivationRating)(other)).MaxQualityType != 0)
				{
					goto __obf_state_958_1;
				}
				goto IL_00cf;
			__obf_state_958_14:
				((Cfg.Cultivation.CultivationRating)(this)).MaxNum = (((Cfg.Cultivation.CultivationRating)(other)).MaxNum);
				goto IL_00bc;
			__obf_state_958_0:
				if (((Cfg.Cultivation.CultivationRating)(other)).GradeType != EMemoryCardGradeType.Level0)
				{
					goto __obf_state_958_4;
				}
				goto IL_0120;
			__obf_state_958_default:
				if (((Cfg.Cultivation.CultivationRating)(other)).GradeID != 0)
				{
					goto __obf_state_958_9;
				}
				goto IL_022a;
			__obf_state_958_11:
				((Cfg.Cultivation.CultivationRating)(this)).GradeName = (((Cfg.Cultivation.CultivationRating)(other)).GradeName);
				goto IL_009f;
			__obf_state_958_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01d4:
				goto __obf_state_958_6;
			IL_0120:
				goto __obf_state_958_3;
			IL_022a:
				goto __obf_state_958_12;
			IL_00cf:
				goto __obf_state_958_2;
			IL_009f:
				goto __obf_state_958_0;
			IL_021f:
				goto __obf_state_958_10;
			IL_00bc:
				goto __obf_state_958_7;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 > (uint)(24)) ? 7 : 16);
						continue;
					case 3:
						num = ((num2 == (uint)32) ? 15 : 1);
						continue;
					case 1:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_023d;
						}
						num = 17;
						continue;
					case 9:
						((Cfg.Cultivation.CultivationRating)(this)).MaxNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 == (uint)56)
						{
							num = 9;
							continue;
						}
						goto IL_023d;
					case 6:
						num = ((num2 != (uint)16) ? 4 : 13);
						continue;
					case 15:
						((Cfg.Cultivation.CultivationRating)(this)).Limit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Cultivation.CultivationRating)(this)).GradeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((Cfg.Cultivation.CultivationRating)(this)).GradeName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 != (uint)8) ? 6 : 11);
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 14;
							continue;
						}
						return;
					case 4:
						if (num2 != (uint)(24))
						{
							goto IL_023d;
						}
						num = 2;
						continue;
					case 2:
						((Cfg.Cultivation.CultivationRating)(this)).GradeType = (Cfg.Cultivation.EMemoryCardGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 17:
						((Cfg.Cultivation.CultivationRating)(this)).MaxQualityType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 8 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((Cfg.Cultivation.CultivationRating)(this)).Style = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						{
							num = ((num2 <= (uint)(40)) ? 3 : 12);
							continue;
						}
						IL_023d:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
