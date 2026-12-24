namespace Cfg.Feedback
{
	public sealed class CFeedbackCONST : IMessage<CFeedbackCONST>, IMessage, IEquatable<CFeedbackCONST>, IDeepCloneable<CFeedbackCONST>, IBufferMessage
	{
		private static readonly MessageParser<CFeedbackCONST> _parser = new MessageParser<CFeedbackCONST>(() => new CFeedbackCONST());

		private UnknownFieldSet _unknownFields;

		public const int DailyFeedbackNumFieldNumber = 1;

		private int dailyFeedbackNum_;

		public const int SketchLenFieldNumber = 2;

		private int sketchLen_;

		public const int ContenLenFieldNumber = 3;

		private int contenLen_;

		public const int ImageNumFieldNumber = 4;

		private int imageNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CFeedbackCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgFeedbackReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CFeedbackCONST.Descriptor;

		[DebuggerNonUserCode]
		public int DailyFeedbackNum
		{
			get
			{
				return dailyFeedbackNum_;
			}
			set
			{
				dailyFeedbackNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SketchLen
		{
			get
			{
				return sketchLen_;
			}
			set
			{
				sketchLen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ContenLen
		{
			get
			{
				return contenLen_;
			}
			set
			{
				contenLen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ImageNum
		{
			get
			{
				return imageNum_;
			}
			set
			{
				imageNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CFeedbackCONST()
		{
		}

		[DebuggerNonUserCode]
		public CFeedbackCONST(CFeedbackCONST other)
			: this()
		{
			dailyFeedbackNum_ = other.dailyFeedbackNum_;
			sketchLen_ = other.sketchLen_;
			contenLen_ = other.contenLen_;
			imageNum_ = other.imageNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CFeedbackCONST Clone()
		{
			return new CFeedbackCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CFeedbackCONST)(this)).Equals((CFeedbackCONST)(other as CFeedbackCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(CFeedbackCONST other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((((CFeedbackCONST)(this)).SketchLen != ((CFeedbackCONST)(other)).SketchLen) ? 7 : 6);
					break;
				case 9:
					num = ((((CFeedbackCONST)(this)).DailyFeedbackNum == ((CFeedbackCONST)(other)).DailyFeedbackNum) ? 10 : 1);
					break;
				case 2:
					num = ((((CFeedbackCONST)(this)).ImageNum != ((CFeedbackCONST)(other)).ImageNum) ? 0 : 11);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 9 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((CFeedbackCONST)(this)).ContenLen == ((CFeedbackCONST)(other)).ContenLen) ? 2 : 8);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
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
				default:
					num2 = 1;
					if (((CFeedbackCONST)(this)).DailyFeedbackNum != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0133;
				case 5:
					num2 ^= ((CFeedbackCONST)(this)).SketchLen.GetHashCode();
					goto IL_0107;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((CFeedbackCONST)(this)).ImageNum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0128;
				case 8:
					if (((CFeedbackCONST)(this)).ContenLen != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e4;
				case 0:
					num2 ^= ((CFeedbackCONST)(this)).ImageNum.GetHashCode();
					goto IL_0128;
				case 3:
					num2 ^= ((CFeedbackCONST)(this)).ContenLen.GetHashCode();
					goto IL_00e4;
				case 6:
					num2 ^= ((CFeedbackCONST)(this)).DailyFeedbackNum.GetHashCode();
					goto IL_0133;
				case 9:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					{
						if (((CFeedbackCONST)(this)).SketchLen != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0107;
					}
					IL_0107:
					num = 8;
					continue;
					IL_00e4:
					num = 7;
					continue;
					IL_0133:
					num = 2;
					continue;
					IL_0128:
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
						goto __obf_state_880_default;
			__obf_state_880_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CFeedbackCONST)(this)).ImageNum));
				goto IL_0128;
			__obf_state_880_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CFeedbackCONST)(this)).ContenLen));
				goto IL_0166;
			__obf_state_880_default:
				if (((CFeedbackCONST)(this)).DailyFeedbackNum != 0)
				{
					goto __obf_state_880_5;
				}
				goto IL_017c;
			__obf_state_880_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CFeedbackCONST)(this)).SketchLen));
				goto IL_015b;
			__obf_state_880_0:
				if (_unknownFields != null)
				{
					goto __obf_state_880_2;
				}
				return;
			__obf_state_880_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_880_9:
				if (((CFeedbackCONST)(this)).ContenLen != 0)
				{
					goto __obf_state_880_4;
				}
				goto IL_0166;
			__obf_state_880_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CFeedbackCONST)(this)).DailyFeedbackNum));
				goto IL_017c;
			__obf_state_880_8:
				if (((CFeedbackCONST)(this)).SketchLen != 0)
				{
					goto __obf_state_880_3;
				}
				goto IL_015b;
			__obf_state_880_7:
				{
					if (((CFeedbackCONST)(this)).ImageNum != 0)
					{
						goto __obf_state_880_1;
					}
					goto IL_0128;
				}
			IL_017c:
				goto __obf_state_880_8;
			IL_0166:
				goto __obf_state_880_7;
			IL_015b:
				goto __obf_state_880_9;
			IL_0128:
				goto __obf_state_880_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CFeedbackCONST)(this)).ContenLen))));
					goto IL_00d2;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CFeedbackCONST)(this)).SketchLen));
					goto IL_018d;
				case 7:
					if (((CFeedbackCONST)(this)).SketchLen != 0)
					{
						num = 6;
						continue;
					}
					goto IL_018d;
				case 3:
					if (((CFeedbackCONST)(this)).ImageNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0198;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CFeedbackCONST)(this)).DailyFeedbackNum));
					goto IL_01c1;
				case 9:
					if (((CFeedbackCONST)(this)).ContenLen != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d2;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CFeedbackCONST)(this)).ImageNum))));
					goto IL_0198;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((CFeedbackCONST)(this)).DailyFeedbackNum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01c1;
				case 8:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00d2:
					num = 3;
					continue;
					IL_018d:
					num = 9;
					continue;
					IL_01c1:
					num = 7;
					continue;
					IL_0198:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CFeedbackCONST other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_881_default;
			__obf_state_881_0:
				if (((CFeedbackCONST)(other)).ImageNum != 0)
				{
					goto __obf_state_881_1;
				}
				goto IL_0070;
			__obf_state_881_default:
				if (((CFeedbackCONST)(other)).DailyFeedbackNum != 0)
				{
					goto __obf_state_881_4;
				}
				goto IL_0134;
			__obf_state_881_6:
				if (((CFeedbackCONST)(other)).ContenLen != 0)
				{
					goto __obf_state_881_5;
				}
				goto IL_0129;
			__obf_state_881_3:
				if (((CFeedbackCONST)(other)).SketchLen != 0)
				{
					goto __obf_state_881_8;
				}
				goto IL_0068;
			__obf_state_881_4:
				((CFeedbackCONST)(this)).DailyFeedbackNum = (((CFeedbackCONST)(other)).DailyFeedbackNum);
				goto IL_0134;
			__obf_state_881_8:
				((CFeedbackCONST)(this)).SketchLen = (((CFeedbackCONST)(other)).SketchLen);
				goto IL_0068;
			__obf_state_881_5:
				((CFeedbackCONST)(this)).ContenLen = (((CFeedbackCONST)(other)).ContenLen);
				goto IL_0129;
			__obf_state_881_1:
				((CFeedbackCONST)(this)).ImageNum = (((CFeedbackCONST)(other)).ImageNum);
				goto IL_0070;
			__obf_state_881_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0134:
				goto __obf_state_881_3;
			IL_0068:
				goto __obf_state_881_6;
			IL_0129:
				goto __obf_state_881_0;
			IL_0070:
				goto __obf_state_881_7;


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
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((CFeedbackCONST)(this)).ContenLen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 4);
						continue;
					case 1:
						((CFeedbackCONST)(this)).SketchLen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 5:
						if (num2 == (uint)32)
						{
							num = 7;
							continue;
						}
						goto IL_0042;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_0042;
						}
						num = 1;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 8 : 2);
						continue;
					case 7:
						((CFeedbackCONST)(this)).ImageNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						{
							((CFeedbackCONST)(this)).DailyFeedbackNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0042:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
