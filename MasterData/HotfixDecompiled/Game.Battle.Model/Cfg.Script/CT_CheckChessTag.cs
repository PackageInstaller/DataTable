namespace Cfg.Script
{
	public sealed class CT_CheckChessTag : IMessage<CT_CheckChessTag>, IMessage, IEquatable<CT_CheckChessTag>, IDeepCloneable<CT_CheckChessTag>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckChessTag> _parser = new MessageParser<CT_CheckChessTag>(() => new CT_CheckChessTag());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CheckRangeFieldNumber = 2;

		private EChessCheckRange checkRange_;

		public const int CmpTypeFieldNumber = 3;

		private ENumericCmpType cmpType_;

		public const int TagFieldNumber = 4;

		private global::Cfg.Board.EChessTag tag_;

		public const int BuffFieldNumber = 5;

		private global::Cfg.Board.ECellBuff buff_;

		public const int ValueFieldNumber = 6;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckChessTag> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[54];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckChessTag.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EChessCheckRange CheckRange
		{
			get
			{
				return checkRange_;
			}
			set
			{
				checkRange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ENumericCmpType CmpType
		{
			get
			{
				return cmpType_;
			}
			set
			{
				cmpType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Board.EChessTag Tag
		{
			get
			{
				return tag_;
			}
			set
			{
				tag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Board.ECellBuff Buff
		{
			get
			{
				return buff_;
			}
			set
			{
				buff_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckChessTag()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckChessTag(CT_CheckChessTag other)
			: this()
		{
			invert_ = other.invert_;
			checkRange_ = other.checkRange_;
			cmpType_ = other.cmpType_;
			tag_ = other.tag_;
			buff_ = other.buff_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckChessTag Clone()
		{
			return new CT_CheckChessTag(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckChessTag)(this)).Equals((Cfg.Script.CT_CheckChessTag)(other as CT_CheckChessTag));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckChessTag other)
		{
			int num = ((other != null) ? 10 : 11);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((other == this) ? 5 : 6);
					break;
				case 1:
					num = ((((Cfg.Script.CT_CheckChessTag)(this)).CmpType == ((Cfg.Script.CT_CheckChessTag)(other)).CmpType) ? 7 : 13);
					break;
				case 12:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Script.CT_CheckChessTag)(this)).Value == ((Cfg.Script.CT_CheckChessTag)(other)).Value) ? 3 : 9);
					break;
				case 14:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Script.CT_CheckChessTag)(this)).Invert == ((Cfg.Script.CT_CheckChessTag)(other)).Invert) ? 15 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Script.CT_CheckChessTag)(this)).CheckRange != ((Cfg.Script.CT_CheckChessTag)(other)).CheckRange) ? 0 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Script.CT_CheckChessTag)(this)).Tag != ((Cfg.Script.CT_CheckChessTag)(other)).Tag) ? 14 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckChessTag)(this)).Buff == ((Cfg.Script.CT_CheckChessTag)(other)).Buff) ? 8 : 12);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= ((Cfg.Script.CT_CheckChessTag)(this)).Buff.GetHashCode();
					goto IL_016f;
				case 3:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 13:
					num2 ^= ((Cfg.Script.CT_CheckChessTag)(this)).Tag.GetHashCode();
					goto IL_01b1;
				case 1:
					num2 ^= ((Cfg.Script.CT_CheckChessTag)(this)).CheckRange.GetHashCode();
					goto IL_024b;
				case 8:
					if (((Cfg.Script.CT_CheckChessTag)(this)).Tag != global::Cfg.Board.EChessTag.AllTag)
					{
						num = 13;
						continue;
					}
					goto IL_01b1;
				case 6:
					if (((Cfg.Script.CT_CheckChessTag)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 1;
						continue;
					}
					goto IL_024b;
				case 4:
					if (((Cfg.Script.CT_CheckChessTag)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 5;
						continue;
					}
					goto IL_0070;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckChessTag)(this)).Invert.GetHashCode();
					goto IL_0157;
				case 9:
					if (((Cfg.Script.CT_CheckChessTag)(this)).Buff != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 0;
						continue;
					}
					goto IL_016f;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckChessTag)(this)).CmpType.GetHashCode()));
					goto IL_0070;
				case 12:
					if (((Cfg.Script.CT_CheckChessTag)(this)).Value != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0163;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckChessTag)(this)).Value.GetHashCode()));
					goto IL_0163;
				default:
					{
						num2 = 1;
						if (((Cfg.Script.CT_CheckChessTag)(this)).Invert)
						{
							num = 2;
							continue;
						}
						goto IL_0157;
					}
					IL_01b1:
					num = 9;
					continue;
					IL_0163:
					num = 3;
					continue;
					IL_0157:
					num = 6;
					continue;
					IL_0070:
					num = 8;
					continue;
					IL_016f:
					num = 12;
					continue;
					IL_024b:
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
						goto __obf_state_555_default;
			__obf_state_555_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_555_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessTag)(this)).CmpType));
				goto IL_00f7;
			__obf_state_555_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessTag)(this)).Tag));
				goto IL_015c;
			__obf_state_555_9:
				if (_unknownFields != null)
				{
					goto __obf_state_555_6;
				}
				return;
			__obf_state_555_7:
				if (((Cfg.Script.CT_CheckChessTag)(this)).Value != 0)
				{
					goto __obf_state_555_10;
				}
				goto IL_0270;
			__obf_state_555_12:
				if (((Cfg.Script.CT_CheckChessTag)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_555_8;
				}
				goto IL_00f7;
			__obf_state_555_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckChessTag)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00b4;
			__obf_state_555_default:
				if (((Cfg.Script.CT_CheckChessTag)(this)).Invert)
				{
					goto __obf_state_555_13;
				}
				goto IL_00b4;
			__obf_state_555_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckChessTag)(this)).Value));
				goto IL_0270;
			__obf_state_555_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessTag)(this)).Buff));
				goto IL_009e;
			__obf_state_555_4:
				if (((Cfg.Script.CT_CheckChessTag)(this)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_555_1;
				}
				goto IL_01c3;
			__obf_state_555_5:
				if (((Cfg.Script.CT_CheckChessTag)(this)).Tag != global::Cfg.Board.EChessTag.AllTag)
				{
					goto __obf_state_555_11;
				}
				goto IL_015c;
			__obf_state_555_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessTag)(this)).CheckRange));
				goto IL_01c3;
			__obf_state_555_2:
				{
					if (((Cfg.Script.CT_CheckChessTag)(this)).Buff != global::Cfg.Board.ECellBuff.Nan)
					{
						goto __obf_state_555_0;
					}
					goto IL_009e;
				}
			IL_01c3:
				goto __obf_state_555_12;
			IL_009e:
				goto __obf_state_555_7;
			IL_015c:
				goto __obf_state_555_2;
			IL_00b4:
				goto __obf_state_555_4;
			IL_00f7:
				goto __obf_state_555_5;
			IL_0270:
				goto __obf_state_555_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckChessTag)(this)).Invert)
					{
						num = 8;
						continue;
					}
					goto IL_00c0;
				case 5:
					if (((Cfg.Script.CT_CheckChessTag)(this)).Buff != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 12;
						continue;
					}
					goto IL_007c;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Script.CT_CheckChessTag)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 10;
						continue;
					}
					goto IL_020e;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckChessTag)(this)).Value));
					goto IL_00cb;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessTag)(this)).Tag));
					goto IL_0084;
				case 8:
					num2 += 2;
					goto IL_00c0;
				case 9:
					if (((Cfg.Script.CT_CheckChessTag)(this)).Tag != global::Cfg.Board.EChessTag.AllTag)
					{
						num = 11;
						continue;
					}
					goto IL_0084;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessTag)(this)).CheckRange))))));
					goto IL_0164;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessTag)(this)).CmpType))))));
					goto IL_020e;
				case 2:
					if (((Cfg.Script.CT_CheckChessTag)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 7;
						continue;
					}
					goto IL_0164;
				case 0:
					if (((Cfg.Script.CT_CheckChessTag)(this)).Value != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00cb;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessTag)(this)).Buff));
					goto IL_007c;
				case 6:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0164:
					num = 1;
					continue;
					IL_00c0:
					num = 2;
					continue;
					IL_0084:
					num = 5;
					continue;
					IL_00cb:
					num = 4;
					continue;
					IL_007c:
					num = 0;
					continue;
					IL_020e:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckChessTag other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_556_default;
			__obf_state_556_default:
				if (((Cfg.Script.CT_CheckChessTag)(other)).Invert)
				{
					goto __obf_state_556_9;
				}
				goto IL_0047;
			__obf_state_556_9:
				((Cfg.Script.CT_CheckChessTag)(this)).Invert = ((((Cfg.Script.CT_CheckChessTag)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0047;
			__obf_state_556_1:
				if (((Cfg.Script.CT_CheckChessTag)(other)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_556_11;
				}
				goto IL_0069;
			__obf_state_556_10:
				if (((Cfg.Script.CT_CheckChessTag)(other)).Tag != global::Cfg.Board.EChessTag.AllTag)
				{
					goto __obf_state_556_3;
				}
				goto IL_01af;
			__obf_state_556_7:
				if (((Cfg.Script.CT_CheckChessTag)(other)).Buff != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_556_4;
				}
				goto IL_0091;
			__obf_state_556_0:
				((Cfg.Script.CT_CheckChessTag)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckChessTag)(other)).CmpType);
				goto IL_00c0;
			__obf_state_556_6:
				if (((Cfg.Script.CT_CheckChessTag)(other)).Value != 0)
				{
					goto __obf_state_556_5;
				}
				goto IL_00e5;
			__obf_state_556_11:
				((Cfg.Script.CT_CheckChessTag)(this)).CheckRange = (Cfg.Script.EChessCheckRange)((int)((Cfg.Script.CT_CheckChessTag)(other)).CheckRange);
				goto IL_0069;
			__obf_state_556_12:
				if (((Cfg.Script.CT_CheckChessTag)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_556_0;
				}
				goto IL_00c0;
			__obf_state_556_3:
				((Cfg.Script.CT_CheckChessTag)(this)).Tag = (Cfg.Board.EChessTag)((int)((Cfg.Script.CT_CheckChessTag)(other)).Tag);
				goto IL_01af;
			__obf_state_556_5:
				((Cfg.Script.CT_CheckChessTag)(this)).Value = (((Cfg.Script.CT_CheckChessTag)(other)).Value);
				goto IL_00e5;
			__obf_state_556_4:
				((Cfg.Script.CT_CheckChessTag)(this)).Buff = (Cfg.Board.ECellBuff)((int)((Cfg.Script.CT_CheckChessTag)(other)).Buff);
				goto IL_0091;
			__obf_state_556_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0047:
				goto __obf_state_556_1;
			IL_0069:
				goto __obf_state_556_12;
			IL_00e5:
				goto __obf_state_556_8;
			IL_00c0:
				goto __obf_state_556_10;
			IL_0091:
				goto __obf_state_556_6;
			IL_01af:
				goto __obf_state_556_7;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 14:
						((Cfg.Script.CT_CheckChessTag)(this)).Buff = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_01ce;
						}
						num = 0;
						continue;
					case 12:
						if (num2 != (uint)(24))
						{
							goto IL_01ce;
						}
						num = 11;
						continue;
					case 9:
						num = ((num2 == (uint)16) ? 4 : 12);
						continue;
					case 5:
						num = ((num2 == (uint)8) ? 3 : 9);
						continue;
					case 8:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 14 : 13);
						continue;
					default:
						num = ((num2 > (uint)(24)) ? 10 : 5);
						continue;
					case 0:
						((Cfg.Script.CT_CheckChessTag)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Script.CT_CheckChessTag)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						((Cfg.Script.CT_CheckChessTag)(this)).CheckRange = (Cfg.Script.EChessCheckRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						((Cfg.Script.CT_CheckChessTag)(this)).Tag = (Cfg.Board.EChessTag)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						((Cfg.Script.CT_CheckChessTag)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 10:
						num = ((num2 != (uint)32) ? 8 : 7);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 2;
								continue;
							}
							return;
						}
						IL_01ce:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
