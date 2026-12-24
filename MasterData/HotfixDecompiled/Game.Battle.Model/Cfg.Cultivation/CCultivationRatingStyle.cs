namespace Cfg.Cultivation
{
	public sealed class CCultivationRatingStyle : IMessage<CCultivationRatingStyle>, IMessage, IEquatable<CCultivationRatingStyle>, IDeepCloneable<CCultivationRatingStyle>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationRatingStyle> _parser = new MessageParser<CCultivationRatingStyle>(() => new CCultivationRatingStyle());

		private UnknownFieldSet _unknownFields;

		public const int RatingGradeTypeFieldNumber = 1;

		private EMemoryCardGradeType ratingGradeType_;

		public const int GradeNameFieldNumber = 2;

		private int gradeName_;

		public const int ImageColorFieldNumber = 3;

		private string imageColor_ = "";

		public const int TextColorFieldNumber = 4;

		private string textColor_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationRatingStyle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationRatingStyle.Descriptor;

		[DebuggerNonUserCode]
		public EMemoryCardGradeType RatingGradeType
		{
			get
			{
				return ratingGradeType_;
			}
			set
			{
				ratingGradeType_ = value;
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
		public string ImageColor
		{
			get
			{
				return imageColor_;
			}
			set
			{
				imageColor_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TextColor
		{
			get
			{
				return textColor_;
			}
			set
			{
				textColor_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CCultivationRatingStyle()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationRatingStyle(CCultivationRatingStyle other)
			: this()
		{
			ratingGradeType_ = other.ratingGradeType_;
			gradeName_ = other.gradeName_;
			imageColor_ = other.imageColor_;
			textColor_ = other.textColor_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationRatingStyle Clone()
		{
			return new CCultivationRatingStyle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationRatingStyle)(this)).Equals((Cfg.Cultivation.CCultivationRatingStyle)(other as CCultivationRatingStyle));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationRatingStyle other)
		{
			int num = ((other != null) ? 10 : 9);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!(((Cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor != ((Cfg.Cultivation.CCultivationRatingStyle)(other)).TextColor)) ? 1 : 7);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType == ((Cfg.Cultivation.CCultivationRatingStyle)(other)).RatingGradeType) ? 0 : 2);
					break;
				case 8:
					return (byte)(0) != 0;
				case 10:
					num = ((other != this) ? 5 : 3);
					break;
				case 0:
					num = ((((Cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName != ((Cfg.Cultivation.CCultivationRatingStyle)(other)).GradeName) ? 8 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((!(((Cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor != ((Cfg.Cultivation.CCultivationRatingStyle)(other)).ImageColor)) ? 4 : 11);
					break;
				case 11:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 1:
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
				case 7:
					num2 ^= ((Cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName.GetHashCode();
					goto IL_00f8;
				case 4:
					num2 ^= ((Cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor.GetHashCode();
					goto IL_0092;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType != EMemoryCardGradeType.Level0)
					{
						num = 2;
						continue;
					}
					goto IL_00e2;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0092;
				case 8:
					if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f8;
				case 6:
					if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b5;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor.GetHashCode()));
					goto IL_00b5;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					{
						num2 ^= ((Cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType.GetHashCode();
						goto IL_00e2;
					}
					IL_00e2:
					num = 8;
					continue;
					IL_00b5:
					num = 1;
					continue;
					IL_0092:
					num = 5;
					continue;
					IL_00f8:
					num = 6;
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
						goto __obf_state_959_default;
			__obf_state_959_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType));
				goto IL_0103;
			__obf_state_959_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor));
				goto IL_014f;
			__obf_state_959_default:
				if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType != EMemoryCardGradeType.Level0)
				{
					goto __obf_state_959_2;
				}
				goto IL_0103;
			__obf_state_959_8:
				if (_unknownFields != null)
				{
					goto __obf_state_959_6;
				}
				return;
			__obf_state_959_5:
				if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor.Length != 0)
				{
					goto __obf_state_959_9;
				}
				goto IL_00e1;
			__obf_state_959_3:
				if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName != 0)
				{
					goto __obf_state_959_7;
				}
				goto IL_0061;
			__obf_state_959_0:
				if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor.Length != 0)
				{
					goto __obf_state_959_1;
				}
				goto IL_014f;
			__obf_state_959_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName));
				goto IL_0061;
			__obf_state_959_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor));
				goto IL_00e1;
			__obf_state_959_6:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0103:
				goto __obf_state_959_3;
			IL_0061:
				goto __obf_state_959_5;
			IL_014f:
				goto __obf_state_959_8;
			IL_00e1:
				goto __obf_state_959_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor))));
					goto IL_0098;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType != EMemoryCardGradeType.Level0)
					{
						num = 4;
						continue;
					}
					goto IL_01aa;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName))))));
					goto IL_0121;
				case 2:
					if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_008d;
				case 5:
					if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0121;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType))));
					goto IL_01aa;
				case 1:
					if (((Cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0098;
				case 8:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor));
						goto IL_008d;
					}
					IL_01aa:
					num = 5;
					continue;
					IL_0098:
					num = 2;
					continue;
					IL_008d:
					num = 7;
					continue;
					IL_0121:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationRatingStyle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_960_default;
			__obf_state_960_6:
				((Cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor = (string)(((Cfg.Cultivation.CCultivationRatingStyle)(other)).TextColor);
				goto IL_0106;
			__obf_state_960_7:
				if (((Cfg.Cultivation.CCultivationRatingStyle)(other)).TextColor.Length != 0)
				{
					goto __obf_state_960_6;
				}
				goto IL_0106;
			__obf_state_960_2:
				if (((Cfg.Cultivation.CCultivationRatingStyle)(other)).GradeName != 0)
				{
					goto __obf_state_960_8;
				}
				goto IL_003a;
			__obf_state_960_5:
				if (((Cfg.Cultivation.CCultivationRatingStyle)(other)).ImageColor.Length != 0)
				{
					goto __obf_state_960_3;
				}
				goto IL_009f;
			__obf_state_960_1:
				((Cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType = (Cfg.Cultivation.EMemoryCardGradeType)((int)((Cfg.Cultivation.CCultivationRatingStyle)(other)).RatingGradeType);
				goto IL_0111;
			__obf_state_960_3:
				((Cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor = (string)(((Cfg.Cultivation.CCultivationRatingStyle)(other)).ImageColor);
				goto IL_009f;
			__obf_state_960_default:
				if (((Cfg.Cultivation.CCultivationRatingStyle)(other)).RatingGradeType != EMemoryCardGradeType.Level0)
				{
					goto __obf_state_960_1;
				}
				goto IL_0111;
			__obf_state_960_8:
				((Cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName = (((Cfg.Cultivation.CCultivationRatingStyle)(other)).GradeName);
				goto IL_003a;
			__obf_state_960_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0111:
				goto __obf_state_960_2;
			IL_0106:
				goto __obf_state_960_4;
			IL_009f:
				goto __obf_state_960_7;
			IL_003a:
				goto __obf_state_960_5;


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
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 10:
						((Cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)16) ? 8 : 5);
						continue;
					case 3:
						((Cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType = (Cfg.Cultivation.EMemoryCardGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						num = ((num2 != (uint)8) ? 7 : 3);
						continue;
					case 1:
						((Cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)(26)) ? 10 : 9);
						continue;
					case 0:
						((Cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 9:
						if (num2 == (uint)34)
						{
							num = 0;
							continue;
						}
						goto IL_0053;
					case 7:
						{
							if (num2 != (uint)16)
							{
								goto IL_0053;
							}
							num = 1;
							continue;
						}
						IL_0053:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
