namespace Cfg.Script
{
	public sealed class CT_CompareExpression : IMessage<CT_CompareExpression>, IMessage, IEquatable<CT_CompareExpression>, IDeepCloneable<CT_CompareExpression>, IBufferMessage
	{
		private static readonly MessageParser<CT_CompareExpression> _parser = new MessageParser<CT_CompareExpression>(() => new CT_CompareExpression());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int ExpressionFieldNumber = 2;

		private global::Cfg.Numeric.EExpression expression_;

		public const int CmpTypeFieldNumber = 3;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 4;

		private long value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CompareExpression> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Add((-225272162), (225272183))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CompareExpression.Descriptor;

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
		public global::Cfg.Numeric.EExpression Expression
		{
			get
			{
				return expression_;
			}
			set
			{
				expression_ = value;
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
		public long Value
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
		public CT_CompareExpression()
		{
		}

		[DebuggerNonUserCode]
		public CT_CompareExpression(CT_CompareExpression other)
			: this()
		{
			invert_ = other.invert_;
			expression_ = other.expression_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CompareExpression Clone()
		{
			return new CT_CompareExpression(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CompareExpression)(this)).Equals((Cfg.Script.CT_CompareExpression)(other as CT_CompareExpression));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CompareExpression other)
		{
			int num = ((other == null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Script.CT_CompareExpression)(this)).Value != ((Cfg.Script.CT_CompareExpression)(other)).Value) ? 3 : 8);
					break;
				case 9:
					num = ((((Cfg.Script.CT_CompareExpression)(this)).CmpType == ((Cfg.Script.CT_CompareExpression)(other)).CmpType) ? 5 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Script.CT_CompareExpression)(this)).Expression != ((Cfg.Script.CT_CompareExpression)(other)).Expression) ? 10 : 9);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((Cfg.Script.CT_CompareExpression)(this)).Invert == ((Cfg.Script.CT_CompareExpression)(other)).Invert) ? 0 : 2);
					break;
				case 6:
					num = ((other != this) ? 11 : 7);
					break;
				case 8:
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
				case 9:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CompareExpression)(this)).Invert)
					{
						num = 8;
						continue;
					}
					goto IL_00f2;
				case 3:
					num2 ^= ((Cfg.Script.CT_CompareExpression)(this)).CmpType.GetHashCode();
					goto IL_014c;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareExpression)(this)).Value.GetHashCode()));
					goto IL_00a0;
				case 5:
					num2 ^= ((Cfg.Script.CT_CompareExpression)(this)).Expression.GetHashCode();
					goto IL_00da;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareExpression)(this)).Invert.GetHashCode()));
					goto IL_00f2;
				case 7:
					if (((Cfg.Script.CT_CompareExpression)(this)).Value != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_00a0;
				case 1:
					if (((Cfg.Script.CT_CompareExpression)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 3;
						continue;
					}
					goto IL_014c;
				case 0:
					{
						if (((Cfg.Script.CT_CompareExpression)(this)).Expression != global::Cfg.Numeric.EExpression.Nan)
						{
							num = 5;
							continue;
						}
						goto IL_00da;
					}
					IL_00f2:
					num = 0;
					continue;
					IL_00da:
					num = 1;
					continue;
					IL_00a0:
					num = 9;
					continue;
					IL_014c:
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
						goto __obf_state_492_default;
			__obf_state_492_7:
				if (((Cfg.Script.CT_CompareExpression)(this)).Value != 0L)
				{
					goto __obf_state_492_6;
				}
				goto IL_00c1;
			__obf_state_492_default:
				if (((Cfg.Script.CT_CompareExpression)(this)).Invert)
				{
					goto __obf_state_492_2;
				}
				goto IL_016f;
			__obf_state_492_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareExpression)(this)).CmpType));
				goto IL_0185;
			__obf_state_492_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareExpression)(this)).Expression));
				goto IL_00cc;
			__obf_state_492_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_492_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1712765078), (1712765111)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Script.CT_CompareExpression)(this)).Value));
				goto IL_00c1;
			__obf_state_492_3:
				if (_unknownFields != null)
				{
					goto __obf_state_492_0;
				}
				return;
			__obf_state_492_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareExpression)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_016f;
			__obf_state_492_9:
				if (((Cfg.Script.CT_CompareExpression)(this)).Expression != global::Cfg.Numeric.EExpression.Nan)
				{
					goto __obf_state_492_5;
				}
				goto IL_00cc;
			__obf_state_492_8:
				{
					if (((Cfg.Script.CT_CompareExpression)(this)).CmpType != ENumericCmpType.Equal)
					{
						goto __obf_state_492_4;
					}
					goto IL_0185;
				}
			IL_00c1:
				goto __obf_state_492_3;
			IL_016f:
				goto __obf_state_492_9;
			IL_00cc:
				goto __obf_state_492_8;
			IL_0185:
				goto __obf_state_492_7;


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
				case 9:
					if (((Cfg.Script.CT_CompareExpression)(this)).Expression != global::Cfg.Numeric.EExpression.Nan)
					{
						num = 5;
						continue;
					}
					goto IL_00f1;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CompareExpression)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_006d;
				case 0:
					num2 += 2;
					goto IL_006d;
				case 2:
					if (((Cfg.Script.CT_CompareExpression)(this)).Value != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_00d9;
				case 8:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareExpression)(this)).CmpType));
					goto IL_007d;
				case 1:
					num2 += 9;
					goto IL_00d9;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareExpression)(this)).Expression))));
					goto IL_00f1;
				case 6:
					{
						if (((Cfg.Script.CT_CompareExpression)(this)).CmpType != ENumericCmpType.Equal)
						{
							num = 3;
							continue;
						}
						goto IL_007d;
					}
					IL_00f1:
					num = 6;
					continue;
					IL_007d:
					num = 2;
					continue;
					IL_006d:
					num = 9;
					continue;
					IL_00d9:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CompareExpression other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_493_default;
			__obf_state_493_6:
				if (((Cfg.Script.CT_CompareExpression)(other)).Expression != global::Cfg.Numeric.EExpression.Nan)
				{
					goto __obf_state_493_8;
				}
				goto IL_011d;
			__obf_state_493_3:
				if (((Cfg.Script.CT_CompareExpression)(other)).Value != 0L)
				{
					goto __obf_state_493_7;
				}
				goto IL_0128;
			__obf_state_493_default:
				if (((Cfg.Script.CT_CompareExpression)(other)).Invert)
				{
					goto __obf_state_493_2;
				}
				goto IL_004e;
			__obf_state_493_4:
				if (((Cfg.Script.CT_CompareExpression)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_493_5;
				}
				goto IL_00df;
			__obf_state_493_8:
				((Cfg.Script.CT_CompareExpression)(this)).Expression = (Cfg.Numeric.EExpression)((int)((Cfg.Script.CT_CompareExpression)(other)).Expression);
				goto IL_011d;
			__obf_state_493_5:
				((Cfg.Script.CT_CompareExpression)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CompareExpression)(other)).CmpType);
				goto IL_00df;
			__obf_state_493_7:
				((Cfg.Script.CT_CompareExpression)(this)).Value = (((Cfg.Script.CT_CompareExpression)(other)).Value);
				goto IL_0128;
			__obf_state_493_2:
				((Cfg.Script.CT_CompareExpression)(this)).Invert = ((((Cfg.Script.CT_CompareExpression)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_004e;
			__obf_state_493_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0128:
				goto __obf_state_493_0;
			IL_00df:
				goto __obf_state_493_3;
			IL_004e:
				goto __obf_state_493_6;
			IL_011d:
				goto __obf_state_493_4;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 7:
						((Cfg.Script.CT_CompareExpression)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if (num2 != (uint)(33))
						{
							goto IL_008a;
						}
						num = 8;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 1 : 4);
						continue;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_008a;
						}
						num = 2;
						continue;
					case 4:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 0);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 2:
						((Cfg.Script.CT_CompareExpression)(this)).Expression = (Cfg.Numeric.EExpression)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						((Cfg.Script.CT_CompareExpression)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((Cfg.Script.CT_CompareExpression)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 1:
						{
							num = ((num2 != (uint)8) ? 3 : 6);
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
