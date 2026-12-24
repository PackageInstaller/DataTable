namespace Cfg.Script
{
	public sealed class CT_CheckChessCnt : IMessage<CT_CheckChessCnt>, IMessage, IEquatable<CT_CheckChessCnt>, IDeepCloneable<CT_CheckChessCnt>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckChessCnt> _parser = new MessageParser<CT_CheckChessCnt>(() => new CT_CheckChessCnt());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CheckRangeFieldNumber = 2;

		private EChessCheckRange checkRange_;

		public const int CmpTypeFieldNumber = 3;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 4;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckChessCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2107430259), (2107430211))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckChessCnt.Descriptor;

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
		public CT_CheckChessCnt()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckChessCnt(CT_CheckChessCnt other)
			: this()
		{
			invert_ = other.invert_;
			checkRange_ = other.checkRange_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckChessCnt Clone()
		{
			return new CT_CheckChessCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckChessCnt)(this)).Equals((Cfg.Script.CT_CheckChessCnt)(other as CT_CheckChessCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckChessCnt other)
		{
			int num = ((other != null) ? 9 : 7);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Script.CT_CheckChessCnt)(this)).CheckRange == ((Cfg.Script.CT_CheckChessCnt)(other)).CheckRange) ? 1 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Script.CT_CheckChessCnt)(this)).Value == ((Cfg.Script.CT_CheckChessCnt)(other)).Value) ? 0 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 5 : 10);
					break;
				case 10:
					num = ((((Cfg.Script.CT_CheckChessCnt)(this)).Invert != ((Cfg.Script.CT_CheckChessCnt)(other)).Invert) ? 3 : 8);
					break;
				case 1:
					num = ((((Cfg.Script.CT_CheckChessCnt)(this)).CmpType == ((Cfg.Script.CT_CheckChessCnt)(other)).CmpType) ? 11 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckChessCnt)(this)).CheckRange.GetHashCode()));
					goto IL_011d;
				case 1:
					if (((Cfg.Script.CT_CheckChessCnt)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 5;
						continue;
					}
					goto IL_008a;
				case 7:
					if (((Cfg.Script.CT_CheckChessCnt)(this)).Value != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0096;
				case 0:
					num2 ^= ((Cfg.Script.CT_CheckChessCnt)(this)).Invert.GetHashCode();
					goto IL_0135;
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckChessCnt)(this)).CmpType.GetHashCode();
					goto IL_008a;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckChessCnt)(this)).Value.GetHashCode()));
					goto IL_0096;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CheckChessCnt)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_0135;
				case 2:
					if (((Cfg.Script.CT_CheckChessCnt)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 6;
						continue;
					}
					goto IL_011d;
				case 9:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_008a:
					num = 7;
					continue;
					IL_0135:
					num = 2;
					continue;
					IL_011d:
					num = 1;
					continue;
					IL_0096:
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
						goto __obf_state_545_default;
			__obf_state_545_9:
				if (((Cfg.Script.CT_CheckChessCnt)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_545_5;
				}
				goto IL_0049;
			__obf_state_545_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckChessCnt)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0170;
			__obf_state_545_8:
				if (((Cfg.Script.CT_CheckChessCnt)(this)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_545_6;
				}
				goto IL_015a;
			__obf_state_545_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckChessCnt)(this)).Value));
				goto IL_0039;
			__obf_state_545_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessCnt)(this)).CmpType));
				goto IL_0049;
			__obf_state_545_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessCnt)(this)).CheckRange));
				goto IL_015a;
			__obf_state_545_7:
				if (((Cfg.Script.CT_CheckChessCnt)(this)).Value != 0)
				{
					goto __obf_state_545_3;
				}
				goto IL_0039;
			__obf_state_545_2:
				if (_unknownFields != null)
				{
					goto __obf_state_545_4;
				}
				return;
			__obf_state_545_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_545_default:
				{
					if (((Cfg.Script.CT_CheckChessCnt)(this)).Invert)
					{
						goto __obf_state_545_0;
					}
					goto IL_0170;
				}
			IL_0170:
				goto __obf_state_545_8;
			IL_0039:
				goto __obf_state_545_2;
			IL_0049:
				goto __obf_state_545_7;
			IL_015a:
				goto __obf_state_545_9;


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
				case 9:
					if (((Cfg.Script.CT_CheckChessCnt)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 5;
						continue;
					}
					goto IL_0167;
				case 0:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00e4;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckChessCnt)(this)).Value))));
					goto IL_00c1;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessCnt)(this)).CmpType));
					goto IL_0064;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckChessCnt)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_00e4;
				case 6:
					if (((Cfg.Script.CT_CheckChessCnt)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 8;
						continue;
					}
					goto IL_0064;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessCnt)(this)).CheckRange));
					goto IL_0167;
				case 3:
					{
						if (((Cfg.Script.CT_CheckChessCnt)(this)).Value != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00c1;
					}
					IL_00e4:
					num = 9;
					continue;
					IL_0064:
					num = 3;
					continue;
					IL_00c1:
					num = 4;
					continue;
					IL_0167:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckChessCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_546_default;
			__obf_state_546_7:
				((Cfg.Script.CT_CheckChessCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckChessCnt)(other)).CmpType);
				goto IL_0083;
			__obf_state_546_default:
				if (((Cfg.Script.CT_CheckChessCnt)(other)).Invert)
				{
					goto __obf_state_546_6;
				}
				goto IL_008e;
			__obf_state_546_5:
				((Cfg.Script.CT_CheckChessCnt)(this)).CheckRange = (Cfg.Script.EChessCheckRange)((int)((Cfg.Script.CT_CheckChessCnt)(other)).CheckRange);
				goto IL_0131;
			__obf_state_546_8:
				if (((Cfg.Script.CT_CheckChessCnt)(other)).Value != 0)
				{
					goto __obf_state_546_4;
				}
				goto IL_0099;
			__obf_state_546_6:
				((Cfg.Script.CT_CheckChessCnt)(this)).Invert = ((((Cfg.Script.CT_CheckChessCnt)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_008e;
			__obf_state_546_1:
				if (((Cfg.Script.CT_CheckChessCnt)(other)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_546_5;
				}
				goto IL_0131;
			__obf_state_546_4:
				((Cfg.Script.CT_CheckChessCnt)(this)).Value = (((Cfg.Script.CT_CheckChessCnt)(other)).Value);
				goto IL_0099;
			__obf_state_546_2:
				if (((Cfg.Script.CT_CheckChessCnt)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_546_7;
				}
				goto IL_0083;
			__obf_state_546_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0083:
				goto __obf_state_546_8;
			IL_008e:
				goto __obf_state_546_1;
			IL_0099:
				goto __obf_state_546_0;
			IL_0131:
				goto __obf_state_546_2;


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
					case 7:
						((Cfg.Script.CT_CheckChessCnt)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((Cfg.Script.CT_CheckChessCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_00f2;
						}
						num = 4;
						continue;
					case 4:
						((Cfg.Script.CT_CheckChessCnt)(this)).CheckRange = (Cfg.Script.EChessCheckRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((Cfg.Script.CT_CheckChessCnt)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						if (num2 == (uint)32)
						{
							num = 7;
							continue;
						}
						goto IL_00f2;
					case 0:
						num = ((num2 == (uint)(24)) ? 8 : 2);
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 1 : 0);
						continue;
					case 6:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 10;
								continue;
							}
							return;
						}
						IL_00f2:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
