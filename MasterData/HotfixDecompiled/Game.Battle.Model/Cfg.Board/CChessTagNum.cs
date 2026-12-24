namespace Cfg.Board
{
	public sealed class CChessTagNum : IMessage<CChessTagNum>, IMessage, IEquatable<CChessTagNum>, IDeepCloneable<CChessTagNum>, IBufferMessage
	{
		private static readonly MessageParser<CChessTagNum> _parser = new MessageParser<CChessTagNum>(() => new CChessTagNum());

		private UnknownFieldSet _unknownFields;

		public const int TagFieldNumber = 1;

		private EChessTag tag_;

		public const int TagColorFieldNumber = 2;

		private EChessTagColor tagColor_;

		public const int NumFieldNumber = 3;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<CChessTagNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CChessTagNum.Descriptor;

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
		public EChessTagColor TagColor
		{
			get
			{
				return tagColor_;
			}
			set
			{
				tagColor_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CChessTagNum()
		{
		}

		[DebuggerNonUserCode]
		public CChessTagNum(CChessTagNum other)
			: this()
		{
			tag_ = other.tag_;
			tagColor_ = other.tagColor_;
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChessTagNum Clone()
		{
			return new CChessTagNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CChessTagNum)(this)).Equals((Cfg.Board.CChessTagNum)(other as CChessTagNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessTagNum other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 8 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Board.CChessTagNum)(this)).TagColor != ((Cfg.Board.CChessTagNum)(other)).TagColor) ? 9 : 3);
					break;
				case 3:
					num = ((((Cfg.Board.CChessTagNum)(this)).Num == ((Cfg.Board.CChessTagNum)(other)).Num) ? 2 : 6);
					break;
				case 8:
					num = ((((Cfg.Board.CChessTagNum)(this)).Tag == ((Cfg.Board.CChessTagNum)(other)).Tag) ? 5 : 7);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((Cfg.Board.CChessTagNum)(this)).Tag.GetHashCode();
					goto IL_0045;
				case 2:
					if (((Cfg.Board.CChessTagNum)(this)).TagColor != EChessTagColor.AllColor)
					{
						num = 7;
						continue;
					}
					goto IL_0140;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChessTagNum)(this)).TagColor.GetHashCode()));
					goto IL_0140;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Board.CChessTagNum)(this)).Tag != EChessTag.AllTag)
					{
						num = 1;
						continue;
					}
					goto IL_0045;
				case 4:
					if (((Cfg.Board.CChessTagNum)(this)).Num != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00fe;
				case 6:
					{
						num2 ^= ((Cfg.Board.CChessTagNum)(this)).Num.GetHashCode();
						goto IL_00fe;
					}
					IL_0045:
					num = 2;
					continue;
					IL_00fe:
					num = 0;
					continue;
					IL_0140:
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
						goto __obf_state_1397_default;
			__obf_state_1397_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChessTagNum)(this)).Num));
				goto IL_00d3;
			__obf_state_1397_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1397_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessTagNum)(this)).TagColor));
				goto IL_015b;
			__obf_state_1397_5:
				if (((Cfg.Board.CChessTagNum)(this)).TagColor != EChessTagColor.AllColor)
				{
					goto __obf_state_1397_7;
				}
				goto IL_015b;
			__obf_state_1397_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessTagNum)(this)).Tag));
				goto IL_0078;
			__obf_state_1397_1:
				if (((Cfg.Board.CChessTagNum)(this)).Num != 0)
				{
					goto __obf_state_1397_2;
				}
				goto IL_00d3;
			__obf_state_1397_default:
				if (((Cfg.Board.CChessTagNum)(this)).Tag != EChessTag.AllTag)
				{
					goto __obf_state_1397_4;
				}
				goto IL_0078;
			__obf_state_1397_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1397_6;
					}
					return;
				}
			IL_015b:
				goto __obf_state_1397_1;
			IL_0078:
				goto __obf_state_1397_5;
			IL_00d3:
				goto __obf_state_1397_3;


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
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((Cfg.Board.CChessTagNum)(this)).TagColor != EChessTagColor.AllColor)
					{
						num = 4;
						continue;
					}
					goto IL_0163;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChessTagNum)(this)).Num))))));
					goto IL_0184;
				case 3:
					if (((Cfg.Board.CChessTagNum)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0184;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessTagNum)(this)).TagColor))));
					goto IL_0163;
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessTagNum)(this)).Tag));
					goto IL_016e;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Board.CChessTagNum)(this)).Tag != EChessTag.AllTag)
						{
							num = 6;
							continue;
						}
						goto IL_016e;
					}
					IL_016e:
					num = 5;
					continue;
					IL_0163:
					num = 3;
					continue;
					IL_0184:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessTagNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1398_default;
			__obf_state_1398_2:
				((Cfg.Board.CChessTagNum)(this)).Num = (((Cfg.Board.CChessTagNum)(other)).Num);
				goto IL_009b;
			__obf_state_1398_4:
				if (((Cfg.Board.CChessTagNum)(other)).TagColor != EChessTagColor.AllColor)
				{
					goto __obf_state_1398_5;
				}
				goto IL_00be;
			__obf_state_1398_5:
				((Cfg.Board.CChessTagNum)(this)).TagColor = (Cfg.Board.EChessTagColor)((int)((Cfg.Board.CChessTagNum)(other)).TagColor);
				goto IL_00be;
			__obf_state_1398_default:
				if (((Cfg.Board.CChessTagNum)(other)).Tag != EChessTag.AllTag)
				{
					goto __obf_state_1398_1;
				}
				goto IL_005e;
			__obf_state_1398_1:
				((Cfg.Board.CChessTagNum)(this)).Tag = (Cfg.Board.EChessTag)((int)((Cfg.Board.CChessTagNum)(other)).Tag);
				goto IL_005e;
			__obf_state_1398_3:
				if (((Cfg.Board.CChessTagNum)(other)).Num != 0)
				{
					goto __obf_state_1398_2;
				}
				goto IL_009b;
			__obf_state_1398_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00be:
				goto __obf_state_1398_3;
			IL_005e:
				goto __obf_state_1398_4;
			IL_009b:
				goto __obf_state_1398_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 6:
						((Cfg.Board.CChessTagNum)(this)).TagColor = (Cfg.Board.EChessTagColor)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						num = ((num2 != (uint)16) ? 1 : 6);
						continue;
					case 1:
						num = ((num2 != (uint)(24)) ? 3 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 5 : 7);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Board.CChessTagNum)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Board.CChessTagNum)(this)).Tag = (Cfg.Board.EChessTag)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
