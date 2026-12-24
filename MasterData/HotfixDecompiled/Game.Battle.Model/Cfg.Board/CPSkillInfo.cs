namespace Cfg.Board
{
	public sealed class CPSkillInfo : IMessage<CPSkillInfo>, IMessage, IEquatable<CPSkillInfo>, IDeepCloneable<CPSkillInfo>, IBufferMessage
	{
		private static readonly MessageParser<CPSkillInfo> _parser = new MessageParser<CPSkillInfo>(() => new CPSkillInfo());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<CPSkillInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CPSkillInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CPSkillInfo()
		{
		}

		[DebuggerNonUserCode]
		public CPSkillInfo(CPSkillInfo other)
			: this()
		{
			iD_ = other.iD_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPSkillInfo Clone()
		{
			return new CPSkillInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CPSkillInfo)(this)).Equals((Cfg.Board.CPSkillInfo)(other as CPSkillInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPSkillInfo other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Board.CPSkillInfo)(this)).ID == ((Cfg.Board.CPSkillInfo)(other)).ID) ? 0 : 1);
					break;
				case 2:
					num = ((other != this) ? 5 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Board.CPSkillInfo)(this)).Level != ((Cfg.Board.CPSkillInfo)(other)).Level) ? 7 : 6);
					break;
				case 6:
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
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CPSkillInfo)(this)).ID.GetHashCode()));
					goto IL_0095;
				default:
					num2 = 1;
					if (((Cfg.Board.CPSkillInfo)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0095;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Board.CPSkillInfo)(this)).Level.GetHashCode();
					goto IL_003b;
				case 1:
					{
						if (((Cfg.Board.CPSkillInfo)(this)).Level != 0)
						{
							num = 2;
							continue;
						}
						goto IL_003b;
					}
					IL_0095:
					num = 1;
					continue;
					IL_003b:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					return;
				default:
					if (((Cfg.Board.CPSkillInfo)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CPSkillInfo)(this)).Level));
					goto IL_0026;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CPSkillInfo)(this)).ID));
					break;
				case 0:
					{
						if (((Cfg.Board.CPSkillInfo)(this)).Level != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0026;
					}
					IL_0026:
					num = 4;
					continue;
				}
				num = 0;
			}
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
				case 1:
					if (((Cfg.Board.CPSkillInfo)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Board.CPSkillInfo)(this)).ID))));
					goto IL_0095;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CPSkillInfo)(this)).Level));
					goto IL_0031;
				default:
					num2 = 0;
					if (((Cfg.Board.CPSkillInfo)(this)).ID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0095;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0031:
					num = 2;
					continue;
					IL_0095:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPSkillInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1418_default;
			__obf_state_1418_2:
				if (((Cfg.Board.CPSkillInfo)(other)).Level != 0)
				{
					goto __obf_state_1418_0;
				}
				goto IL_0050;
			__obf_state_1418_default:
				if (((Cfg.Board.CPSkillInfo)(other)).ID != 0)
				{
					goto __obf_state_1418_4;
				}
				goto IL_0029;
			__obf_state_1418_0:
				((Cfg.Board.CPSkillInfo)(this)).Level = (((Cfg.Board.CPSkillInfo)(other)).Level);
				goto IL_0050;
			__obf_state_1418_4:
				((Cfg.Board.CPSkillInfo)(this)).ID = (((Cfg.Board.CPSkillInfo)(other)).ID);
				goto IL_0029;
			__obf_state_1418_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0050:
				goto __obf_state_1418_1;
			IL_0029:
				goto __obf_state_1418_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 5:
						((Cfg.Board.CPSkillInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Board.CPSkillInfo)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 0:
						num = ((num2 == (uint)16) ? 5 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
