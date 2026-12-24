namespace Cfg.Board
{
	public sealed class CChessTag : IMessage<CChessTag>, IMessage, IEquatable<CChessTag>, IDeepCloneable<CChessTag>, IBufferMessage
	{
		private static readonly MessageParser<CChessTag> _parser = new MessageParser<CChessTag>(() => new CChessTag());

		private UnknownFieldSet _unknownFields;

		public const int TagFieldNumber = 1;

		private EChessTag tag_;

		public const int TagColorFieldNumber = 2;

		private EChessTagColor tagColor_;

		[DebuggerNonUserCode]
		public static MessageParser<CChessTag> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CChessTag.Descriptor;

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
		public CChessTag()
		{
		}

		[DebuggerNonUserCode]
		public CChessTag(CChessTag other)
			: this()
		{
			tag_ = other.tag_;
			tagColor_ = other.tagColor_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChessTag Clone()
		{
			return new CChessTag(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CChessTag)(this)).Equals((Cfg.Board.CChessTag)(other as CChessTag));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessTag other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 6 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Board.CChessTag)(this)).Tag != ((Cfg.Board.CChessTag)(other)).Tag) ? 7 : 1);
					break;
				case 1:
					num = ((((Cfg.Board.CChessTag)(this)).TagColor != ((Cfg.Board.CChessTag)(other)).TagColor) ? 5 : 2);
					break;
				case 2:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChessTag)(this)).Tag.GetHashCode()));
					goto IL_0079;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Board.CChessTag)(this)).Tag != EChessTag.AllTag)
					{
						num = 3;
						continue;
					}
					goto IL_0079;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChessTag)(this)).TagColor.GetHashCode()));
					goto IL_00b0;
				case 5:
					{
						if (((Cfg.Board.CChessTag)(this)).TagColor != EChessTagColor.AllColor)
						{
							num = 4;
							continue;
						}
						goto IL_00b0;
					}
					IL_00b0:
					num = 1;
					continue;
					IL_0079:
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
						goto __obf_state_1404_default;
			__obf_state_1404_5:
				if (((Cfg.Board.CChessTag)(this)).TagColor != EChessTagColor.AllColor)
				{
					goto __obf_state_1404_4;
				}
				goto IL_002e;
			__obf_state_1404_default:
				if (((Cfg.Board.CChessTag)(this)).Tag != EChessTag.AllTag)
				{
					goto __obf_state_1404_3;
				}
				goto IL_00a4;
			__obf_state_1404_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1404_2;
				}
				return;
			__obf_state_1404_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1404_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessTag)(this)).TagColor));
				goto IL_002e;
			__obf_state_1404_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessTag)(this)).Tag));
					goto IL_00a4;
				}
			IL_002e:
				goto __obf_state_1404_1;
			IL_00a4:
				goto __obf_state_1404_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Board.CChessTag)(this)).Tag != EChessTag.AllTag)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessTag)(this)).TagColor))))));
					goto IL_00b1;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessTag)(this)).Tag))));
					goto IL_0026;
				case 1:
					{
						if (((Cfg.Board.CChessTag)(this)).TagColor != EChessTagColor.AllColor)
						{
							num = 4;
							continue;
						}
						goto IL_00b1;
					}
					IL_00b1:
					num = 5;
					continue;
					IL_0026:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessTag other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1405_default;
			__obf_state_1405_1:
				((Cfg.Board.CChessTag)(this)).Tag = (Cfg.Board.EChessTag)((int)((Cfg.Board.CChessTag)(other)).Tag);
				goto IL_002f;
			__obf_state_1405_default:
				if (((Cfg.Board.CChessTag)(other)).Tag != EChessTag.AllTag)
				{
					goto __obf_state_1405_1;
				}
				goto IL_002f;
			__obf_state_1405_2:
				((Cfg.Board.CChessTag)(this)).TagColor = (Cfg.Board.EChessTagColor)((int)((Cfg.Board.CChessTag)(other)).TagColor);
				goto IL_009b;
			__obf_state_1405_4:
				if (((Cfg.Board.CChessTag)(other)).TagColor != EChessTagColor.AllColor)
				{
					goto __obf_state_1405_2;
				}
				goto IL_009b;
			__obf_state_1405_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_1405_3;
			IL_002f:
				goto __obf_state_1405_4;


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
					default:
						num = ((num2 != (uint)8) ? 5 : 3);
						continue;
					case 5:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 0:
						((Cfg.Board.CChessTag)(this)).TagColor = (Cfg.Board.EChessTagColor)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						((Cfg.Board.CChessTag)(this)).Tag = (Cfg.Board.EChessTag)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
