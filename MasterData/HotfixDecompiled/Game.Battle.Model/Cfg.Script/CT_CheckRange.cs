namespace Cfg.Script
{
	public sealed class CT_CheckRange : IMessage<CT_CheckRange>, IMessage, IEquatable<CT_CheckRange>, IDeepCloneable<CT_CheckRange>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckRange> _parser = new MessageParser<CT_CheckRange>(() => new CT_CheckRange());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int MinFieldNumber = 2;

		private long min_;

		public const int MaxFieldNumber = 3;

		private long max_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckRange> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[33];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckRange.Descriptor;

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
		public long Min
		{
			get
			{
				return min_;
			}
			set
			{
				min_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long Max
		{
			get
			{
				return max_;
			}
			set
			{
				max_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRange()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckRange(CT_CheckRange other)
			: this()
		{
			invert_ = other.invert_;
			min_ = other.min_;
			max_ = other.max_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckRange Clone()
		{
			return new CT_CheckRange(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckRange)(this)).Equals((Cfg.Script.CT_CheckRange)(other as CT_CheckRange));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckRange other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Script.CT_CheckRange)(this)).Min == ((Cfg.Script.CT_CheckRange)(other)).Min) ? 2 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckRange)(this)).Max != ((Cfg.Script.CT_CheckRange)(other)).Max) ? 5 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 8 : 9);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(1) != 0;
				case 8:
					num = ((((Cfg.Script.CT_CheckRange)(this)).Invert != ((Cfg.Script.CT_CheckRange)(other)).Invert) ? 3 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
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
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckRange)(this)).Min.GetHashCode()));
					goto IL_00d1;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckRange)(this)).Max.GetHashCode();
					goto IL_005a;
				case 7:
					if (((Cfg.Script.CT_CheckRange)(this)).Max != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_005a;
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckRange)(this)).Invert.GetHashCode();
					goto IL_0062;
				case 1:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckRange)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_0062;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						if (((Cfg.Script.CT_CheckRange)(this)).Min != 0L)
						{
							num = 4;
							continue;
						}
						goto IL_00d1;
					}
					IL_005a:
					num = 1;
					continue;
					IL_0062:
					num = 0;
					continue;
					IL_00d1:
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
						goto __obf_state_516_default;
			__obf_state_516_7:
				if (((Cfg.Script.CT_CheckRange)(this)).Max != 0L)
				{
					goto __obf_state_516_5;
				}
				goto IL_0097;
			__obf_state_516_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((1470916642), (1470916667)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Script.CT_CheckRange)(this)).Max));
				goto IL_0097;
			__obf_state_516_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckRange)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0031;
			__obf_state_516_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)17)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Script.CT_CheckRange)(this)).Min));
				goto IL_00f5;
			__obf_state_516_default:
				if (((Cfg.Script.CT_CheckRange)(this)).Invert)
				{
					goto __obf_state_516_0;
				}
				goto IL_0031;
			__obf_state_516_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_516_6:
				if (_unknownFields != null)
				{
					goto __obf_state_516_3;
				}
				return;
			__obf_state_516_1:
				{
					if (((Cfg.Script.CT_CheckRange)(this)).Min != 0L)
					{
						goto __obf_state_516_2;
					}
					goto IL_00f5;
				}
			IL_0097:
				goto __obf_state_516_6;
			IL_00f5:
				goto __obf_state_516_7;
			IL_0031:
				goto __obf_state_516_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += 9;
					goto IL_008e;
				case 1:
					if (((Cfg.Script.CT_CheckRange)(this)).Min != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_00b9;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckRange)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_00ae;
				case 0:
					num2 += 2;
					goto IL_00ae;
				case 4:
					num2 += 9;
					goto IL_00b9;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					{
						if (((Cfg.Script.CT_CheckRange)(this)).Max != 0L)
						{
							num = 5;
							continue;
						}
						goto IL_008e;
					}
					IL_008e:
					num = 6;
					continue;
					IL_00b9:
					num = 2;
					continue;
					IL_00ae:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckRange other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_517_default;
			__obf_state_517_6:
				((Cfg.Script.CT_CheckRange)(this)).Invert = ((((Cfg.Script.CT_CheckRange)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0067;
			__obf_state_517_2:
				if (((Cfg.Script.CT_CheckRange)(other)).Min != 0L)
				{
					goto __obf_state_517_0;
				}
				goto IL_0037;
			__obf_state_517_default:
				if (((Cfg.Script.CT_CheckRange)(other)).Invert)
				{
					goto __obf_state_517_6;
				}
				goto IL_0067;
			__obf_state_517_0:
				((Cfg.Script.CT_CheckRange)(this)).Min = (((Cfg.Script.CT_CheckRange)(other)).Min);
				goto IL_0037;
			__obf_state_517_5:
				((Cfg.Script.CT_CheckRange)(this)).Max = (((Cfg.Script.CT_CheckRange)(other)).Max);
				goto IL_002f;
			__obf_state_517_3:
				if (((Cfg.Script.CT_CheckRange)(other)).Max != 0L)
				{
					goto __obf_state_517_5;
				}
				goto IL_002f;
			__obf_state_517_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_517_3;
			IL_002f:
				goto __obf_state_517_1;
			IL_0067:
				goto __obf_state_517_2;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Script.CT_CheckRange)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)(25)) ? 2 : 0);
						continue;
					default:
						num = ((num2 == (uint)8) ? 7 : 5);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 1:
						((Cfg.Script.CT_CheckRange)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 7:
						((Cfg.Script.CT_CheckRange)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						num = ((num2 == (uint)17) ? 1 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
