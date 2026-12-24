namespace Cfg.Commoncondition
{
	public sealed class CompleteBattle : IMessage<CompleteBattle>, IMessage, IEquatable<CompleteBattle>, IDeepCloneable<CompleteBattle>, IBufferMessage
	{
		private static readonly MessageParser<CompleteBattle> _parser = new MessageParser<CompleteBattle>(() => new CompleteBattle());

		private UnknownFieldSet _unknownFields;

		public const int BattleIDFieldNumber = 1;

		private int battleID_;

		public const int BattleResultFieldNumber = 2;

		private int battleResult_;

		public const int FinishNumFieldNumber = 3;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CompleteBattle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CompleteBattle.Descriptor;

		[DebuggerNonUserCode]
		public int BattleID
		{
			get
			{
				return battleID_;
			}
			set
			{
				battleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleResult
		{
			get
			{
				return battleResult_;
			}
			set
			{
				battleResult_ = value;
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
		public CompleteBattle()
		{
		}

		[DebuggerNonUserCode]
		public CompleteBattle(CompleteBattle other)
			: this()
		{
			battleID_ = other.battleID_;
			battleResult_ = other.battleResult_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CompleteBattle Clone()
		{
			return new CompleteBattle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CompleteBattle)(this)).Equals((Cfg.Commoncondition.CompleteBattle)(other as CompleteBattle));
		}

		[DebuggerNonUserCode]
		public bool Equals(CompleteBattle other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Commoncondition.CompleteBattle)(this)).BattleID != ((Cfg.Commoncondition.CompleteBattle)(other)).BattleID) ? 4 : 3);
					break;
				case 3:
					num = ((((Cfg.Commoncondition.CompleteBattle)(this)).BattleResult != ((Cfg.Commoncondition.CompleteBattle)(other)).BattleResult) ? 8 : 2);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.CompleteBattle)(this)).FinishNum == ((Cfg.Commoncondition.CompleteBattle)(other)).FinishNum) ? 9 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 1 : 6);
					break;
				case 9:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Commoncondition.CompleteBattle)(this)).FinishNum.GetHashCode();
					goto IL_010f;
				case 1:
					num2 ^= ((Cfg.Commoncondition.CompleteBattle)(this)).BattleID.GetHashCode();
					goto IL_008c;
				case 6:
					if (((Cfg.Commoncondition.CompleteBattle)(this)).FinishNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_010f;
				case 5:
					if (((Cfg.Commoncondition.CompleteBattle)(this)).BattleResult != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0064;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CompleteBattle)(this)).BattleID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_008c;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CompleteBattle)(this)).BattleResult.GetHashCode()));
						goto IL_0064;
					}
					IL_010f:
					num = 0;
					continue;
					IL_0064:
					num = 6;
					continue;
					IL_008c:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteBattle)(this)).BattleID));
					goto IL_0133;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((Cfg.Commoncondition.CompleteBattle)(this)).BattleID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0133;
				case 1:
					if (((Cfg.Commoncondition.CompleteBattle)(this)).BattleResult != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00b8;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteBattle)(this)).BattleResult));
					goto IL_00b8;
				case 6:
					if (((Cfg.Commoncondition.CompleteBattle)(this)).FinishNum != 0)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteBattle)(this)).FinishNum));
						break;
					}
					IL_0133:
					num = 1;
					continue;
					IL_00b8:
					num = 6;
					continue;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteBattle)(this)).FinishNum))));
					goto IL_00c9;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Commoncondition.CompleteBattle)(this)).BattleResult != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00be;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteBattle)(this)).BattleResult));
					goto IL_00be;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteBattle)(this)).BattleID));
					goto IL_0166;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CompleteBattle)(this)).BattleID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0166;
				case 6:
					{
						if (((Cfg.Commoncondition.CompleteBattle)(this)).FinishNum != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00c9;
					}
					IL_0166:
					num = 1;
					continue;
					IL_00c9:
					num = 4;
					continue;
					IL_00be:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CompleteBattle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1205_default;
			__obf_state_1205_4:
				if (((Cfg.Commoncondition.CompleteBattle)(other)).BattleResult != 0)
				{
					goto __obf_state_1205_0;
				}
				goto IL_009f;
			__obf_state_1205_3:
				((Cfg.Commoncondition.CompleteBattle)(this)).BattleID = (((Cfg.Commoncondition.CompleteBattle)(other)).BattleID);
				goto IL_007c;
			__obf_state_1205_default:
				if (((Cfg.Commoncondition.CompleteBattle)(other)).BattleID != 0)
				{
					goto __obf_state_1205_3;
				}
				goto IL_007c;
			__obf_state_1205_2:
				if (((Cfg.Commoncondition.CompleteBattle)(other)).FinishNum != 0)
				{
					goto __obf_state_1205_1;
				}
				goto IL_00b5;
			__obf_state_1205_0:
				((Cfg.Commoncondition.CompleteBattle)(this)).BattleResult = (((Cfg.Commoncondition.CompleteBattle)(other)).BattleResult);
				goto IL_009f;
			__obf_state_1205_1:
				((Cfg.Commoncondition.CompleteBattle)(this)).FinishNum = (((Cfg.Commoncondition.CompleteBattle)(other)).FinishNum);
				goto IL_00b5;
			__obf_state_1205_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b5:
				goto __obf_state_1205_6;
			IL_009f:
				goto __obf_state_1205_2;
			IL_007c:
				goto __obf_state_1205_4;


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
					case 0:
						((Cfg.Commoncondition.CompleteBattle)(this)).BattleResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Commoncondition.CompleteBattle)(this)).BattleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					default:
						num = ((num2 != (uint)8) ? 7 : 2);
						continue;
					case 6:
						((Cfg.Commoncondition.CompleteBattle)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						num = ((num2 == (uint)(24)) ? 6 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
