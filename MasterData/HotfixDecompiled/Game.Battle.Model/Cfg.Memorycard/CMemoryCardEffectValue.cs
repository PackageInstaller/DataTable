namespace Cfg.Memorycard
{
	public sealed class CMemoryCardEffectValue : IMessage<CMemoryCardEffectValue>, IMessage, IEquatable<CMemoryCardEffectValue>, IDeepCloneable<CMemoryCardEffectValue>, IBufferMessage
	{
		private static readonly MessageParser<CMemoryCardEffectValue> _parser = new MessageParser<CMemoryCardEffectValue>(() => new CMemoryCardEffectValue());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int MaxScoreFieldNumber = 2;

		private int maxScore_;

		public const int Grade1FieldNumber = 3;

		private int grade1_;

		public const int Grade1ProbabiltyFieldNumber = 4;

		private int grade1Probabilty_;

		public const int Grade2FieldNumber = 5;

		private int grade2_;

		public const int Grade2ProbabiltyFieldNumber = 6;

		private int grade2Probabilty_;

		[DebuggerNonUserCode]
		public static MessageParser<CMemoryCardEffectValue> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CMemoryCardEffectValue.Descriptor;

		[DebuggerNonUserCode]
		public int ID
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
		public int MaxScore
		{
			get
			{
				return maxScore_;
			}
			set
			{
				maxScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Grade1
		{
			get
			{
				return grade1_;
			}
			set
			{
				grade1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Grade1Probabilty
		{
			get
			{
				return grade1Probabilty_;
			}
			set
			{
				grade1Probabilty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Grade2
		{
			get
			{
				return grade2_;
			}
			set
			{
				grade2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Grade2Probabilty
		{
			get
			{
				return grade2Probabilty_;
			}
			set
			{
				grade2Probabilty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CMemoryCardEffectValue()
		{
		}

		[DebuggerNonUserCode]
		public CMemoryCardEffectValue(CMemoryCardEffectValue other)
			: this()
		{
			iD_ = other.iD_;
			maxScore_ = other.maxScore_;
			grade1_ = other.grade1_;
			grade1Probabilty_ = other.grade1Probabilty_;
			grade2_ = other.grade2_;
			grade2Probabilty_ = other.grade2Probabilty_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CMemoryCardEffectValue Clone()
		{
			return new CMemoryCardEffectValue(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CMemoryCardEffectValue)(this)).Equals((CMemoryCardEffectValue)(other as CMemoryCardEffectValue));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMemoryCardEffectValue other)
		{
			int num = ((other != null) ? 5 : 8);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((((CMemoryCardEffectValue)(this)).Grade1 != ((CMemoryCardEffectValue)(other)).Grade1) ? 12 : 7);
					break;
				case 7:
					num = ((((CMemoryCardEffectValue)(this)).Grade1Probabilty == ((CMemoryCardEffectValue)(other)).Grade1Probabilty) ? 4 : 1);
					break;
				case 12:
					return (byte)(0) != 0;
				case 0:
					num = ((((CMemoryCardEffectValue)(this)).ID != ((CMemoryCardEffectValue)(other)).ID) ? 6 : 14);
					break;
				case 11:
					num = ((((CMemoryCardEffectValue)(this)).Grade2Probabilty != ((CMemoryCardEffectValue)(other)).Grade2Probabilty) ? 3 : 10);
					break;
				case 6:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((CMemoryCardEffectValue)(this)).Grade2 == ((CMemoryCardEffectValue)(other)).Grade2) ? 11 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 14:
					num = ((((CMemoryCardEffectValue)(this)).MaxScore == ((CMemoryCardEffectValue)(other)).MaxScore) ? 13 : 15);
					break;
				case 5:
					num = ((other != this) ? 0 : 9);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((CMemoryCardEffectValue)(this)).Grade1Probabilty != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0156;
				case 6:
					if (((CMemoryCardEffectValue)(this)).MaxScore != 0)
					{
						num = 8;
						continue;
					}
					goto IL_008d;
				case 9:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 11:
					num2 ^= ((CMemoryCardEffectValue)(this)).Grade2Probabilty.GetHashCode();
					goto IL_017e;
				case 1:
					num2 = ExprUtility.Xor((num2), (((CMemoryCardEffectValue)(this)).Grade1.GetHashCode()));
					goto IL_006d;
				case 13:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((CMemoryCardEffectValue)(this)).Grade1 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006d;
				case 7:
					num2 ^= ((CMemoryCardEffectValue)(this)).Grade1Probabilty.GetHashCode();
					goto IL_0156;
				case 10:
					num2 = ExprUtility.Xor((num2), (((CMemoryCardEffectValue)(this)).ID.GetHashCode()));
					goto IL_0189;
				case 12:
					if (((CMemoryCardEffectValue)(this)).Grade2 != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0173;
				default:
					num2 = 1;
					if (((CMemoryCardEffectValue)(this)).ID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0189;
				case 5:
					num2 ^= ((CMemoryCardEffectValue)(this)).Grade2.GetHashCode();
					goto IL_0173;
				case 8:
					num2 ^= ((CMemoryCardEffectValue)(this)).MaxScore.GetHashCode();
					goto IL_008d;
				case 0:
					{
						if (((CMemoryCardEffectValue)(this)).Grade2Probabilty != 0)
						{
							num = 11;
							continue;
						}
						goto IL_017e;
					}
					IL_0156:
					num = 12;
					continue;
					IL_0173:
					num = 0;
					continue;
					IL_0189:
					num = 6;
					continue;
					IL_008d:
					num = 2;
					continue;
					IL_006d:
					num = 4;
					continue;
					IL_017e:
					num = 9;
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
						goto __obf_state_708_default;
			__obf_state_708_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMemoryCardEffectValue)(this)).Grade1Probabilty));
				goto IL_0265;
			__obf_state_708_5:
				if (((CMemoryCardEffectValue)(this)).Grade1Probabilty != 0)
				{
					goto __obf_state_708_11;
				}
				goto IL_0265;
			__obf_state_708_13:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_708_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMemoryCardEffectValue)(this)).Grade2Probabilty));
				goto IL_008f;
			__obf_state_708_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMemoryCardEffectValue)(this)).ID));
				goto IL_01f5;
			__obf_state_708_9:
				if (((CMemoryCardEffectValue)(this)).MaxScore != 0)
				{
					goto __obf_state_708_1;
				}
				goto IL_0143;
			__obf_state_708_10:
				if (((CMemoryCardEffectValue)(this)).Grade2 != 0)
				{
					goto __obf_state_708_2;
				}
				goto IL_016b;
			__obf_state_708_default:
				if (((CMemoryCardEffectValue)(this)).ID != 0)
				{
					goto __obf_state_708_6;
				}
				goto IL_01f5;
			__obf_state_708_0:
				if (((CMemoryCardEffectValue)(this)).Grade1 != 0)
				{
					goto __obf_state_708_8;
				}
				goto IL_0084;
			__obf_state_708_4:
				if (_unknownFields != null)
				{
					goto __obf_state_708_13;
				}
				return;
			__obf_state_708_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMemoryCardEffectValue)(this)).Grade2));
				goto IL_016b;
			__obf_state_708_12:
				if (((CMemoryCardEffectValue)(this)).Grade2Probabilty != 0)
				{
					goto __obf_state_708_7;
				}
				goto IL_008f;
			__obf_state_708_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMemoryCardEffectValue)(this)).MaxScore));
				goto IL_0143;
			__obf_state_708_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMemoryCardEffectValue)(this)).Grade1));
					goto IL_0084;
				}
			IL_008f:
				goto __obf_state_708_4;
			IL_0084:
				goto __obf_state_708_5;
			IL_0265:
				goto __obf_state_708_10;
			IL_016b:
				goto __obf_state_708_12;
			IL_0143:
				goto __obf_state_708_0;
			IL_01f5:
				goto __obf_state_708_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMemoryCardEffectValue)(this)).Grade2Probabilty));
					goto IL_0258;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CMemoryCardEffectValue)(this)).ID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0135;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMemoryCardEffectValue)(this)).Grade1Probabilty));
					goto IL_0263;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (((CMemoryCardEffectValue)(this)).Grade1 != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0100;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CMemoryCardEffectValue)(this)).ID))));
					goto IL_0135;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMemoryCardEffectValue)(this)).Grade2));
					goto IL_0207;
				case 6:
					if (((CMemoryCardEffectValue)(this)).Grade1Probabilty != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0263;
				case 12:
					if (((CMemoryCardEffectValue)(this)).Grade2 != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0207;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CMemoryCardEffectValue)(this)).MaxScore))))));
					goto IL_01fc;
				case 0:
					if (((CMemoryCardEffectValue)(this)).MaxScore != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01fc;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMemoryCardEffectValue)(this)).Grade1));
					goto IL_0100;
				case 7:
					{
						if (((CMemoryCardEffectValue)(this)).Grade2Probabilty != 0)
						{
							num = 10;
							continue;
						}
						goto IL_0258;
					}
					IL_01fc:
					num = 1;
					continue;
					IL_0135:
					num = 0;
					continue;
					IL_0207:
					num = 7;
					continue;
					IL_0258:
					num = 8;
					continue;
					IL_0100:
					num = 6;
					continue;
					IL_0263:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMemoryCardEffectValue other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_709_default;
			__obf_state_709_12:
				((CMemoryCardEffectValue)(this)).MaxScore = (((CMemoryCardEffectValue)(other)).MaxScore);
				goto IL_0071;
			__obf_state_709_2:
				if (((CMemoryCardEffectValue)(other)).MaxScore != 0)
				{
					goto __obf_state_709_12;
				}
				goto IL_0071;
			__obf_state_709_5:
				((CMemoryCardEffectValue)(this)).Grade2Probabilty = (((CMemoryCardEffectValue)(other)).Grade2Probabilty);
				goto IL_013b;
			__obf_state_709_10:
				if (((CMemoryCardEffectValue)(other)).Grade1 != 0)
				{
					goto __obf_state_709_7;
				}
				goto IL_009f;
			__obf_state_709_7:
				((CMemoryCardEffectValue)(this)).Grade1 = (((CMemoryCardEffectValue)(other)).Grade1);
				goto IL_009f;
			__obf_state_709_11:
				if (((CMemoryCardEffectValue)(other)).Grade1Probabilty != 0)
				{
					goto __obf_state_709_3;
				}
				goto IL_010c;
			__obf_state_709_3:
				((CMemoryCardEffectValue)(this)).Grade1Probabilty = (((CMemoryCardEffectValue)(other)).Grade1Probabilty);
				goto IL_010c;
			__obf_state_709_6:
				((CMemoryCardEffectValue)(this)).Grade2 = (((CMemoryCardEffectValue)(other)).Grade2);
				goto IL_00e0;
			__obf_state_709_1:
				((CMemoryCardEffectValue)(this)).ID = (((CMemoryCardEffectValue)(other)).ID);
				goto IL_01ac;
			__obf_state_709_8:
				if (((CMemoryCardEffectValue)(other)).Grade2 != 0)
				{
					goto __obf_state_709_6;
				}
				goto IL_00e0;
			__obf_state_709_default:
				if (((CMemoryCardEffectValue)(other)).ID != 0)
				{
					goto __obf_state_709_1;
				}
				goto IL_01ac;
			__obf_state_709_4:
				if (((CMemoryCardEffectValue)(other)).Grade2Probabilty != 0)
				{
					goto __obf_state_709_5;
				}
				goto IL_013b;
			__obf_state_709_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_013b:
				goto __obf_state_709_0;
			IL_01ac:
				goto __obf_state_709_2;
			IL_00e0:
				goto __obf_state_709_4;
			IL_0071:
				goto __obf_state_709_10;
			IL_010c:
				goto __obf_state_709_8;
			IL_009f:
				goto __obf_state_709_11;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 7:
						num = ((num2 == (uint)32) ? 0 : 8);
						continue;
					case 9:
						((CMemoryCardEffectValue)(this)).Grade2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((CMemoryCardEffectValue)(this)).Grade2Probabilty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((CMemoryCardEffectValue)(this)).MaxScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((CMemoryCardEffectValue)(this)).Grade1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 14;
							continue;
						}
						goto IL_0057;
					case 10:
						if (num2 == (uint)(24))
						{
							num = 11;
							continue;
						}
						goto IL_0057;
					default:
						num = ((num2 > (uint)(24)) ? 7 : 6);
						continue;
					case 6:
						num = ((num2 == (uint)8) ? 5 : 13);
						continue;
					case 5:
						((CMemoryCardEffectValue)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 == (uint)16) ? 3 : 10);
						continue;
					case 0:
						((CMemoryCardEffectValue)(this)).Grade1Probabilty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						{
							num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 9 : 12);
							continue;
						}
						IL_0057:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
