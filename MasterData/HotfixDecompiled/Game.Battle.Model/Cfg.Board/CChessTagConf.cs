namespace Cfg.Board
{
	public sealed class CChessTagConf : IMessage<CChessTagConf>, IMessage, IEquatable<CChessTagConf>, IDeepCloneable<CChessTagConf>, IBufferMessage
	{
		private static readonly MessageParser<CChessTagConf> _parser = new MessageParser<CChessTagConf>(() => new CChessTagConf());

		private UnknownFieldSet _unknownFields;

		public const int TagFieldNumber = 1;

		private EChessTag tag_;

		public const int NumericFieldNumber = 5;

		private global::Cfg.Numeric.ENumericId numeric_;

		[DebuggerNonUserCode]
		public static MessageParser<CChessTagConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CChessTagConf.Descriptor;

		[DebuggerNonUserCode]
		public EChessTag Tag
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
		public global::Cfg.Numeric.ENumericId Numeric
		{
			get
			{
				return numeric_;
			}
			set
			{
				numeric_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CChessTagConf()
		{
		}

		[DebuggerNonUserCode]
		public CChessTagConf(CChessTagConf other)
			: this()
		{
			tag_ = other.tag_;
			numeric_ = other.numeric_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChessTagConf Clone()
		{
			return new CChessTagConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CChessTagConf)(this)).Equals((Cfg.Board.CChessTagConf)(other as CChessTagConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessTagConf other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 4 : 7);
					break;
				case 6:
					num = ((((Cfg.Board.CChessTagConf)(this)).Numeric != ((Cfg.Board.CChessTagConf)(other)).Numeric) ? 0 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Board.CChessTagConf)(this)).Tag != ((Cfg.Board.CChessTagConf)(other)).Tag) ? 1 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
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
				case 4:
					num2 ^= ((Cfg.Board.CChessTagConf)(this)).Tag.GetHashCode();
					goto IL_005c;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Board.CChessTagConf)(this)).Numeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 1;
						continue;
					}
					goto IL_00c6;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Board.CChessTagConf)(this)).Tag != EChessTag.AllTag)
					{
						num = 4;
						continue;
					}
					goto IL_005c;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChessTagConf)(this)).Numeric.GetHashCode()));
					goto IL_00c6;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_005c:
					num = 2;
					continue;
					IL_00c6:
					num = 5;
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
						goto __obf_state_1414_default;
			__obf_state_1414_default:
				if (((Cfg.Board.CChessTagConf)(this)).Tag != EChessTag.AllTag)
				{
					goto __obf_state_1414_3;
				}
				goto IL_0045;
			__obf_state_1414_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1414_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1414_2;
				}
				return;
			__obf_state_1414_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessTagConf)(this)).Numeric));
				goto IL_0063;
			__obf_state_1414_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessTagConf)(this)).Tag));
				goto IL_0045;
			__obf_state_1414_4:
				{
					if (((Cfg.Board.CChessTagConf)(this)).Numeric != global::Cfg.Numeric.ENumericId.None)
					{
						goto __obf_state_1414_1;
					}
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_1414_0;
			IL_0045:
				goto __obf_state_1414_4;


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
				case 0:
					if (((Cfg.Board.CChessTagConf)(this)).Numeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 4;
						continue;
					}
					goto IL_00b7;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Board.CChessTagConf)(this)).Tag != EChessTag.AllTag)
					{
						num = 3;
						continue;
					}
					goto IL_00ac;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessTagConf)(this)).Numeric));
					goto IL_00b7;
				case 3:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessTagConf)(this)).Tag));
						goto IL_00ac;
					}
					IL_00ac:
					num = 0;
					continue;
					IL_00b7:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessTagConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1415_default;
			__obf_state_1415_default:
				if (((Cfg.Board.CChessTagConf)(other)).Tag != EChessTag.AllTag)
				{
					goto __obf_state_1415_4;
				}
				goto IL_0088;
			__obf_state_1415_4:
				((Cfg.Board.CChessTagConf)(this)).Tag = (Cfg.Board.EChessTag)((int)((Cfg.Board.CChessTagConf)(other)).Tag);
				goto IL_0088;
			__obf_state_1415_2:
				if (((Cfg.Board.CChessTagConf)(other)).Numeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_1415_0;
				}
				goto IL_009e;
			__obf_state_1415_0:
				((Cfg.Board.CChessTagConf)(this)).Numeric = (Cfg.Numeric.ENumericId)((int)((Cfg.Board.CChessTagConf)(other)).Numeric);
				goto IL_009e;
			__obf_state_1415_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0088:
				goto __obf_state_1415_2;
			IL_009e:
				goto __obf_state_1415_1;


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
					case 3:
						((Cfg.Board.CChessTagConf)(this)).Tag = (Cfg.Board.EChessTag)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 1:
						num = ((num2 == (uint)(40)) ? 4 : 0);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Board.CChessTagConf)(this)).Numeric = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
