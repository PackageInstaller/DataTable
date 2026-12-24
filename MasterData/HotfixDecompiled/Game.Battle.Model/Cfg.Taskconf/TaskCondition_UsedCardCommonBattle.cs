namespace Cfg.Taskconf
{
	public sealed class TaskCondition_UsedCardCommonBattle : IMessage<TaskCondition_UsedCardCommonBattle>, IMessage, IEquatable<TaskCondition_UsedCardCommonBattle>, IDeepCloneable<TaskCondition_UsedCardCommonBattle>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UsedCardCommonBattle> _parser = new MessageParser<TaskCondition_UsedCardCommonBattle>(() => new TaskCondition_UsedCardCommonBattle());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ChessIDFieldNumber = 2;

		private int chessID_;

		public const int FinishNumFieldNumber = 3;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UsedCardCommonBattle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-2022886147), (-1018384833))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_UsedCardCommonBattle.Descriptor;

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
		public TaskCondition_UsedCardCommonBattle()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UsedCardCommonBattle(TaskCondition_UsedCardCommonBattle other)
			: this()
		{
			scriptID_ = other.scriptID_;
			chessID_ = other.chessID_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UsedCardCommonBattle Clone()
		{
			return new TaskCondition_UsedCardCommonBattle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_UsedCardCommonBattle)(this)).Equals((TaskCondition_UsedCardCommonBattle)(other as TaskCondition_UsedCardCommonBattle));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UsedCardCommonBattle other)
		{
			int num = ((other != null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((TaskCondition_UsedCardCommonBattle)(this)).FinishNum != ((TaskCondition_UsedCardCommonBattle)(other)).FinishNum) ? 9 : 8);
					break;
				case 7:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((TaskCondition_UsedCardCommonBattle)(this)).ChessID == ((TaskCondition_UsedCardCommonBattle)(other)).ChessID) ? 0 : 7);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 5 : 1);
					break;
				case 5:
					num = ((((TaskCondition_UsedCardCommonBattle)(this)).ScriptID != ((TaskCondition_UsedCardCommonBattle)(other)).ScriptID) ? 2 : 3);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((TaskCondition_UsedCardCommonBattle)(this)).FinishNum != 0)
					{
						num = 6;
						continue;
					}
					goto IL_004b;
				case 7:
					if (((TaskCondition_UsedCardCommonBattle)(this)).ChessID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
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
				case 6:
					num2 ^= ((TaskCondition_UsedCardCommonBattle)(this)).FinishNum.GetHashCode();
					goto IL_004b;
				case 5:
					num2 ^= ((TaskCondition_UsedCardCommonBattle)(this)).ScriptID.GetHashCode();
					goto IL_00aa;
				default:
					num2 = 1;
					if (((TaskCondition_UsedCardCommonBattle)(this)).ScriptID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00aa;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((TaskCondition_UsedCardCommonBattle)(this)).ChessID.GetHashCode()));
						goto IL_0031;
					}
					IL_0031:
					num = 1;
					continue;
					IL_00aa:
					num = 7;
					continue;
					IL_004b:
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
						goto __obf_state_163_default;
			__obf_state_163_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_163_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UsedCardCommonBattle)(this)).FinishNum));
				goto IL_004c;
			__obf_state_163_default:
				if (((TaskCondition_UsedCardCommonBattle)(this)).ScriptID != 0)
				{
					goto __obf_state_163_0;
				}
				goto IL_0093;
			__obf_state_163_5:
				if (_unknownFields != null)
				{
					goto __obf_state_163_3;
				}
				return;
			__obf_state_163_4:
				if (((TaskCondition_UsedCardCommonBattle)(this)).FinishNum != 0)
				{
					goto __obf_state_163_6;
				}
				goto IL_004c;
			__obf_state_163_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UsedCardCommonBattle)(this)).ScriptID));
				goto IL_0093;
			__obf_state_163_7:
				if (((TaskCondition_UsedCardCommonBattle)(this)).ChessID != 0)
				{
					goto __obf_state_163_2;
				}
				goto IL_00c3;
			__obf_state_163_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UsedCardCommonBattle)(this)).ChessID));
					goto IL_00c3;
				}
			IL_0093:
				goto __obf_state_163_7;
			IL_00c3:
				goto __obf_state_163_4;
			IL_004c:
				goto __obf_state_163_5;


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
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_UsedCardCommonBattle)(this)).ScriptID));
					goto IL_013a;
				default:
					num2 = 0;
					if (((TaskCondition_UsedCardCommonBattle)(this)).ScriptID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_013a;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((TaskCondition_UsedCardCommonBattle)(this)).FinishNum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c7;
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_UsedCardCommonBattle)(this)).ChessID))));
					goto IL_00d2;
				case 3:
					if (((TaskCondition_UsedCardCommonBattle)(this)).ChessID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d2;
				case 0:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_UsedCardCommonBattle)(this)).FinishNum))));
						goto IL_00c7;
					}
					IL_00d2:
					num = 4;
					continue;
					IL_013a:
					num = 3;
					continue;
					IL_00c7:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UsedCardCommonBattle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_164_default;
			__obf_state_164_5:
				((TaskCondition_UsedCardCommonBattle)(this)).FinishNum = (((TaskCondition_UsedCardCommonBattle)(other)).FinishNum);
				goto IL_0071;
			__obf_state_164_1:
				((TaskCondition_UsedCardCommonBattle)(this)).ScriptID = (((TaskCondition_UsedCardCommonBattle)(other)).ScriptID);
				goto IL_00a0;
			__obf_state_164_default:
				if (((TaskCondition_UsedCardCommonBattle)(other)).ScriptID != 0)
				{
					goto __obf_state_164_1;
				}
				goto IL_00a0;
			__obf_state_164_0:
				if (((TaskCondition_UsedCardCommonBattle)(other)).ChessID != 0)
				{
					goto __obf_state_164_6;
				}
				goto IL_005c;
			__obf_state_164_6:
				((TaskCondition_UsedCardCommonBattle)(this)).ChessID = (((TaskCondition_UsedCardCommonBattle)(other)).ChessID);
				goto IL_005c;
			__obf_state_164_4:
				if (((TaskCondition_UsedCardCommonBattle)(other)).FinishNum != 0)
				{
					goto __obf_state_164_5;
				}
				goto IL_0071;
			__obf_state_164_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a0:
				goto __obf_state_164_0;
			IL_005c:
				goto __obf_state_164_4;
			IL_0071:
				goto __obf_state_164_2;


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
					case 0:
						((TaskCondition_UsedCardCommonBattle)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)16) ? 2 : 7);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 1);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						((TaskCondition_UsedCardCommonBattle)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((TaskCondition_UsedCardCommonBattle)(this)).ChessID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)(24)) ? 0 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
