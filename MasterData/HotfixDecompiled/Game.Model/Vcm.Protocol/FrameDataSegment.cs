namespace Vcm.Protocol
{
	public sealed class FrameDataSegment : IMessage<FrameDataSegment>, IMessage, IEquatable<FrameDataSegment>, IDeepCloneable<FrameDataSegment>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FrameDataSegment> _parser = new MessageParser<FrameDataSegment>(() => new FrameDataSegment());

		private UnknownFieldSet _unknownFields;

		public const int FrameCountFieldNumber = 1;

		private int frameCount_;

		public const int StartFieldNumber = 2;

		private int start_;

		public const int EndFieldNumber = 3;

		private int end_;

		public const int DataLenFieldNumber = 4;

		private int dataLen_;

		[DebuggerNonUserCode]
		public static MessageParser<FrameDataSegment> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[63];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FrameDataSegment.Descriptor;

		[DebuggerNonUserCode]
		public int FrameCount
		{
			get
			{
				return frameCount_;
			}
			set
			{
				frameCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Start
		{
			get
			{
				return start_;
			}
			set
			{
				start_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int End
		{
			get
			{
				return end_;
			}
			set
			{
				end_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DataLen
		{
			get
			{
				return dataLen_;
			}
			set
			{
				dataLen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FrameDataSegment()
		{
		}

		[DebuggerNonUserCode]
		public FrameDataSegment(FrameDataSegment other)
			: this()
		{
			frameCount_ = other.frameCount_;
			start_ = other.start_;
			end_ = other.end_;
			dataLen_ = other.dataLen_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FrameDataSegment Clone()
		{
			return new FrameDataSegment(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FrameDataSegment)(this)).Equals((FrameDataSegment)(other as FrameDataSegment));
		}

		[DebuggerNonUserCode]
		public bool Equals(FrameDataSegment other)
		{
			int num = ((other != null) ? 1 : 9);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 7 : 2);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((FrameDataSegment)(this)).FrameCount == ((FrameDataSegment)(other)).FrameCount) ? 4 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 10:
					num = ((((FrameDataSegment)(this)).End != ((FrameDataSegment)(other)).End) ? 5 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((FrameDataSegment)(this)).DataLen != ((FrameDataSegment)(other)).DataLen) ? 11 : 8);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((((FrameDataSegment)(this)).Start == ((FrameDataSegment)(other)).Start) ? 10 : 6);
					break;
				case 8:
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
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((FrameDataSegment)(this)).FrameCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0158;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((FrameDataSegment)(this)).Start.GetHashCode();
					goto IL_00a7;
				case 1:
					if (((FrameDataSegment)(this)).DataLen != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0116;
				case 4:
					num2 = ExprUtility.Xor((num2), (((FrameDataSegment)(this)).FrameCount.GetHashCode()));
					goto IL_0158;
				case 3:
					if (((FrameDataSegment)(this)).End != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009c;
				case 9:
					if (((FrameDataSegment)(this)).Start != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a7;
				case 8:
					num2 = ExprUtility.Xor((num2), (((FrameDataSegment)(this)).DataLen.GetHashCode()));
					goto IL_0116;
				case 5:
					{
						num2 ^= ((FrameDataSegment)(this)).End.GetHashCode();
						goto IL_009c;
					}
					IL_009c:
					num = 1;
					continue;
					IL_0158:
					num = 9;
					continue;
					IL_0116:
					num = 6;
					continue;
					IL_00a7:
					num = 3;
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
						goto __obf_state_142_default;
			__obf_state_142_default:
				if (((FrameDataSegment)(this)).FrameCount != 0)
				{
					goto __obf_state_142_3;
				}
				goto IL_00c7;
			__obf_state_142_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FrameDataSegment)(this)).FrameCount));
				goto IL_00c7;
			__obf_state_142_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FrameDataSegment)(this)).End));
				goto IL_0075;
			__obf_state_142_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_142_0:
				if (_unknownFields != null)
				{
					goto __obf_state_142_2;
				}
				return;
			__obf_state_142_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FrameDataSegment)(this)).DataLen));
				goto IL_0103;
			__obf_state_142_4:
				if (((FrameDataSegment)(this)).End != 0)
				{
					goto __obf_state_142_5;
				}
				goto IL_0075;
			__obf_state_142_8:
				if (((FrameDataSegment)(this)).DataLen != 0)
				{
					goto __obf_state_142_1;
				}
				goto IL_0103;
			__obf_state_142_9:
				if (((FrameDataSegment)(this)).Start != 0)
				{
					goto __obf_state_142_6;
				}
				goto IL_0119;
			__obf_state_142_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FrameDataSegment)(this)).Start));
					goto IL_0119;
				}
			IL_0075:
				goto __obf_state_142_8;
			IL_0119:
				goto __obf_state_142_4;
			IL_0103:
				goto __obf_state_142_0;
			IL_00c7:
				goto __obf_state_142_9;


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
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((FrameDataSegment)(this)).FrameCount));
					goto IL_00d2;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FrameDataSegment)(this)).DataLen));
					goto IL_011c;
				case 8:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FrameDataSegment)(this)).End));
					goto IL_00f7;
				case 1:
					if (((FrameDataSegment)(this)).Start != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0102;
				case 7:
					if (((FrameDataSegment)(this)).End != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00f7;
				case 9:
					if (((FrameDataSegment)(this)).DataLen != 0)
					{
						num = 4;
						continue;
					}
					goto IL_011c;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((FrameDataSegment)(this)).FrameCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d2;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((FrameDataSegment)(this)).Start));
						goto IL_0102;
					}
					IL_00d2:
					num = 1;
					continue;
					IL_011c:
					num = 8;
					continue;
					IL_0102:
					num = 7;
					continue;
					IL_00f7:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FrameDataSegment other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_143_default;
			__obf_state_143_1:
				((FrameDataSegment)(this)).Start = (((FrameDataSegment)(other)).Start);
				goto IL_011a;
			__obf_state_143_2:
				((FrameDataSegment)(this)).End = (((FrameDataSegment)(other)).End);
				goto IL_00f4;
			__obf_state_143_6:
				if (((FrameDataSegment)(other)).DataLen != 0)
				{
					goto __obf_state_143_0;
				}
				goto IL_00cc;
			__obf_state_143_0:
				((FrameDataSegment)(this)).DataLen = (((FrameDataSegment)(other)).DataLen);
				goto IL_00cc;
			__obf_state_143_3:
				if (((FrameDataSegment)(other)).End != 0)
				{
					goto __obf_state_143_2;
				}
				goto IL_00f4;
			__obf_state_143_8:
				if (((FrameDataSegment)(other)).Start != 0)
				{
					goto __obf_state_143_1;
				}
				goto IL_011a;
			__obf_state_143_4:
				((FrameDataSegment)(this)).FrameCount = (((FrameDataSegment)(other)).FrameCount);
				goto IL_0055;
			__obf_state_143_default:
				if (((FrameDataSegment)(other)).FrameCount != 0)
				{
					goto __obf_state_143_4;
				}
				goto IL_0055;
			__obf_state_143_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0055:
				goto __obf_state_143_8;
			IL_00f4:
				goto __obf_state_143_6;
			IL_011a:
				goto __obf_state_143_3;
			IL_00cc:
				goto __obf_state_143_5;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 4:
						((FrameDataSegment)(this)).DataLen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((FrameDataSegment)(this)).FrameCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((FrameDataSegment)(this)).Start = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 == (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_008a;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)16) ? 10 : 7);
						continue;
					case 2:
						if (num2 == (uint)32)
						{
							num = 4;
							continue;
						}
						goto IL_008a;
					case 10:
						num = ((num2 != (uint)8) ? 5 : 1);
						continue;
					case 6:
						((FrameDataSegment)(this)).End = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 7:
						{
							num = ((num2 != (uint)(24)) ? 2 : 6);
							continue;
						}
						IL_008a:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
