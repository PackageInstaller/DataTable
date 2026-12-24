namespace Cfg.Board
{
	public sealed class CChessNumericConf : IMessage<CChessNumericConf>, IMessage, IEquatable<CChessNumericConf>, IDeepCloneable<CChessNumericConf>, IBufferMessage
	{
		private static readonly MessageParser<CChessNumericConf> _parser = new MessageParser<CChessNumericConf>(() => new CChessNumericConf());

		private UnknownFieldSet _unknownFields;

		public const int TagFieldNumber = 1;

		private EChessNumericType tag_;

		public const int NumericIdFieldNumber = 3;

		private global::Cfg.Numeric.ENumericId numericId_;

		public const int NumericPartFieldNumber = 4;

		private global::Cfg.Numeric.ENumericPart numericPart_;

		[DebuggerNonUserCode]
		public static MessageParser<CChessNumericConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CChessNumericConf.Descriptor;

		[DebuggerNonUserCode]
		public EChessNumericType Tag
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
		public global::Cfg.Numeric.ENumericId NumericId
		{
			get
			{
				return numericId_;
			}
			set
			{
				numericId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Numeric.ENumericPart NumericPart
		{
			get
			{
				return numericPart_;
			}
			set
			{
				numericPart_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CChessNumericConf()
		{
		}

		[DebuggerNonUserCode]
		public CChessNumericConf(CChessNumericConf other)
			: this()
		{
			tag_ = other.tag_;
			numericId_ = other.numericId_;
			numericPart_ = other.numericPart_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChessNumericConf Clone()
		{
			return new CChessNumericConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CChessNumericConf)(this)).Equals((Cfg.Board.CChessNumericConf)(other as CChessNumericConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessNumericConf other)
		{
			int num = ((other == null) ? 1 : 8);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((other != this) ? 5 : 9);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Board.CChessNumericConf)(this)).Tag == ((Cfg.Board.CChessNumericConf)(other)).Tag) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Board.CChessNumericConf)(this)).NumericPart != ((Cfg.Board.CChessNumericConf)(other)).NumericPart) ? 2 : 7);
					break;
				case 3:
					num = ((((Cfg.Board.CChessNumericConf)(this)).NumericId != ((Cfg.Board.CChessNumericConf)(other)).NumericId) ? 6 : 4);
					break;
				case 7:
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
				case 0:
					num2 ^= ((Cfg.Board.CChessNumericConf)(this)).Tag.GetHashCode();
					goto IL_0087;
				default:
					num2 = 1;
					if (((Cfg.Board.CChessNumericConf)(this)).Tag != EChessNumericType.None)
					{
						num = 0;
						continue;
					}
					goto IL_0087;
				case 2:
					if (((Cfg.Board.CChessNumericConf)(this)).NumericId != global::Cfg.Numeric.ENumericId.None)
					{
						num = 6;
						continue;
					}
					goto IL_00c1;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 ^= ((Cfg.Board.CChessNumericConf)(this)).NumericId.GetHashCode();
					goto IL_00c1;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Board.CChessNumericConf)(this)).NumericPart.GetHashCode();
					goto IL_004e;
				case 4:
					{
						if (((Cfg.Board.CChessNumericConf)(this)).NumericPart != global::Cfg.Numeric.ENumericPart.EmptyPlaceholder)
						{
							num = 5;
							continue;
						}
						goto IL_004e;
					}
					IL_004e:
					num = 1;
					continue;
					IL_0087:
					num = 2;
					continue;
					IL_00c1:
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
						goto __obf_state_1412_default;
			__obf_state_1412_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessNumericConf)(this)).Tag));
				goto IL_00c9;
			__obf_state_1412_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1412_3;
				}
				return;
			__obf_state_1412_0:
				if (((Cfg.Board.CChessNumericConf)(this)).NumericId != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_1412_6;
				}
				goto IL_010d;
			__obf_state_1412_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessNumericConf)(this)).NumericPart));
				goto IL_008b;
			__obf_state_1412_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessNumericConf)(this)).NumericId));
				goto IL_010d;
			__obf_state_1412_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1412_default:
				if (((Cfg.Board.CChessNumericConf)(this)).Tag != EChessNumericType.None)
				{
					goto __obf_state_1412_4;
				}
				goto IL_00c9;
			__obf_state_1412_2:
				{
					if (((Cfg.Board.CChessNumericConf)(this)).NumericPart != global::Cfg.Numeric.ENumericPart.EmptyPlaceholder)
					{
						goto __obf_state_1412_5;
					}
					goto IL_008b;
				}
			IL_00c9:
				goto __obf_state_1412_0;
			IL_008b:
				goto __obf_state_1412_1;
			IL_010d:
				goto __obf_state_1412_2;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessNumericConf)(this)).NumericId));
					goto IL_010a;
				case 0:
					if (((Cfg.Board.CChessNumericConf)(this)).NumericId != global::Cfg.Numeric.ENumericId.None)
					{
						num = 4;
						continue;
					}
					goto IL_010a;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessNumericConf)(this)).Tag))));
					goto IL_00ff;
				default:
					num2 = 0;
					if (((Cfg.Board.CChessNumericConf)(this)).Tag != EChessNumericType.None)
					{
						num = 6;
						continue;
					}
					goto IL_00ff;
				case 7:
					if (((Cfg.Board.CChessNumericConf)(this)).NumericPart != global::Cfg.Numeric.ENumericPart.EmptyPlaceholder)
					{
						num = 2;
						continue;
					}
					goto IL_005a;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessNumericConf)(this)).NumericPart));
					goto IL_005a;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_010a:
					num = 7;
					continue;
					IL_005a:
					num = 5;
					continue;
					IL_00ff:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessNumericConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1413_default;
			__obf_state_1413_1:
				((Cfg.Board.CChessNumericConf)(this)).Tag = (Cfg.Board.EChessNumericType)((int)((Cfg.Board.CChessNumericConf)(other)).Tag);
				goto IL_0048;
			__obf_state_1413_3:
				if (((Cfg.Board.CChessNumericConf)(other)).NumericPart != global::Cfg.Numeric.ENumericPart.EmptyPlaceholder)
				{
					goto __obf_state_1413_2;
				}
				goto IL_0099;
			__obf_state_1413_6:
				if (((Cfg.Board.CChessNumericConf)(other)).NumericId != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_1413_5;
				}
				goto IL_0079;
			__obf_state_1413_5:
				((Cfg.Board.CChessNumericConf)(this)).NumericId = (Cfg.Numeric.ENumericId)((int)((Cfg.Board.CChessNumericConf)(other)).NumericId);
				goto IL_0079;
			__obf_state_1413_default:
				if (((Cfg.Board.CChessNumericConf)(other)).Tag != EChessNumericType.None)
				{
					goto __obf_state_1413_1;
				}
				goto IL_0048;
			__obf_state_1413_2:
				((Cfg.Board.CChessNumericConf)(this)).NumericPart = (Cfg.Numeric.ENumericPart)((int)((Cfg.Board.CChessNumericConf)(other)).NumericPart);
				goto IL_0099;
			__obf_state_1413_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0099:
				goto __obf_state_1413_0;
			IL_0079:
				goto __obf_state_1413_3;
			IL_0048:
				goto __obf_state_1413_6;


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
						num = 7;
						continue;
					case 3:
						num = ((num2 == (uint)32) ? 0 : 2);
						continue;
					case 1:
						((Cfg.Board.CChessNumericConf)(this)).NumericId = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						num = ((num2 != (uint)(24)) ? 3 : 1);
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 6);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Board.CChessNumericConf)(this)).Tag = (Cfg.Board.EChessNumericType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((Cfg.Board.CChessNumericConf)(this)).NumericPart = (Cfg.Numeric.ENumericPart)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
