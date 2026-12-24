namespace Cfg.Commoncondition
{
	public sealed class UsedCardCommonBattle : IMessage<UsedCardCommonBattle>, IMessage, IEquatable<UsedCardCommonBattle>, IDeepCloneable<UsedCardCommonBattle>, IBufferMessage
	{
		private static readonly MessageParser<UsedCardCommonBattle> _parser = new MessageParser<UsedCardCommonBattle>(() => new UsedCardCommonBattle());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ChessIDFieldNumber = 2;

		private int chessID_;

		public const int FinishNumFieldNumber = 3;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<UsedCardCommonBattle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.UsedCardCommonBattle.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChessID
		{
			get
			{
				return chessID_;
			}
			set
			{
				chessID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishNum
		{
			get
			{
				return finishNum_;
			}
			set
			{
				finishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public UsedCardCommonBattle()
		{
		}

		[DebuggerNonUserCode]
		public UsedCardCommonBattle(UsedCardCommonBattle other)
			: this()
		{
			scriptID_ = other.scriptID_;
			chessID_ = other.chessID_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UsedCardCommonBattle Clone()
		{
			return new UsedCardCommonBattle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.UsedCardCommonBattle)(this)).Equals((Cfg.Commoncondition.UsedCardCommonBattle)(other as UsedCardCommonBattle));
		}

		[DebuggerNonUserCode]
		public bool Equals(UsedCardCommonBattle other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 9 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ChessID != ((Cfg.Commoncondition.UsedCardCommonBattle)(other)).ChessID) ? 5 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ScriptID == ((Cfg.Commoncondition.UsedCardCommonBattle)(other)).ScriptID) ? 3 : 6);
					break;
				case 8:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.UsedCardCommonBattle)(this)).FinishNum == ((Cfg.Commoncondition.UsedCardCommonBattle)(other)).FinishNum) ? 2 : 8);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (((Cfg.Commoncondition.UsedCardCommonBattle)(this)).FinishNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006c;
				case 3:
					if (((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ChessID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0084;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ChessID.GetHashCode();
					goto IL_0084;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ScriptID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				case 2:
					num2 ^= ((Cfg.Commoncondition.UsedCardCommonBattle)(this)).FinishNum.GetHashCode();
					goto IL_006c;
				case 5:
					{
						num2 ^= ((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ScriptID.GetHashCode();
						goto IL_0074;
					}
					IL_0074:
					num = 3;
					continue;
					IL_006c:
					num = 7;
					continue;
					IL_0084:
					num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ChessID));
					break;
				case 6:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					if (((Cfg.Commoncondition.UsedCardCommonBattle)(this)).FinishNum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00cb;
				case 3:
					if (((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ChessID != 0)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.UsedCardCommonBattle)(this)).FinishNum));
					goto IL_00cb;
				default:
					if (((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ScriptID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c0;
				case 5:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ScriptID));
						goto IL_00c0;
					}
					IL_00c0:
					num = 3;
					continue;
					IL_00cb:
					num = 7;
					continue;
				}
				num = 2;
			}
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
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ScriptID))));
					goto IL_0120;
				case 7:
					if (((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ChessID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_007a;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Commoncondition.UsedCardCommonBattle)(this)).FinishNum != 0)
					{
						num = 6;
						continue;
					}
					goto IL_002e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ScriptID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0120;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.UsedCardCommonBattle)(this)).FinishNum));
					goto IL_002e;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ChessID))));
						goto IL_007a;
					}
					IL_0120:
					num = 7;
					continue;
					IL_007a:
					num = 1;
					continue;
					IL_002e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UsedCardCommonBattle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1210_default;
			__obf_state_1210_0:
				((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ScriptID = (((Cfg.Commoncondition.UsedCardCommonBattle)(other)).ScriptID);
				goto IL_004a;
			__obf_state_1210_4:
				if (((Cfg.Commoncondition.UsedCardCommonBattle)(other)).ChessID != 0)
				{
					goto __obf_state_1210_3;
				}
				goto IL_002f;
			__obf_state_1210_6:
				((Cfg.Commoncondition.UsedCardCommonBattle)(this)).FinishNum = (((Cfg.Commoncondition.UsedCardCommonBattle)(other)).FinishNum);
				goto IL_00a9;
			__obf_state_1210_3:
				((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ChessID = (((Cfg.Commoncondition.UsedCardCommonBattle)(other)).ChessID);
				goto IL_002f;
			__obf_state_1210_1:
				if (((Cfg.Commoncondition.UsedCardCommonBattle)(other)).FinishNum != 0)
				{
					goto __obf_state_1210_6;
				}
				goto IL_00a9;
			__obf_state_1210_default:
				if (((Cfg.Commoncondition.UsedCardCommonBattle)(other)).ScriptID != 0)
				{
					goto __obf_state_1210_0;
				}
				goto IL_004a;
			__obf_state_1210_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_1210_1;
			IL_00a9:
				goto __obf_state_1210_2;
			IL_004a:
				goto __obf_state_1210_4;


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
					case 0:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 6);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 == (uint)16) ? 4 : 0);
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 7:
						((Cfg.Commoncondition.UsedCardCommonBattle)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Commoncondition.UsedCardCommonBattle)(this)).ChessID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
