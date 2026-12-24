namespace Cfg.Task
{
	public sealed class TaskCondition_BattleUseTacticCardCnt : IMessage<TaskCondition_BattleUseTacticCardCnt>, IMessage, IEquatable<TaskCondition_BattleUseTacticCardCnt>, IDeepCloneable<TaskCondition_BattleUseTacticCardCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleUseTacticCardCnt> _parser = new MessageParser<TaskCondition_BattleUseTacticCardCnt>(() => new TaskCondition_BattleUseTacticCardCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleUseTacticCardCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[35];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_BattleUseTacticCardCnt.Descriptor;

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUseTacticCardCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUseTacticCardCnt(TaskCondition_BattleUseTacticCardCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUseTacticCardCnt Clone()
		{
			return new TaskCondition_BattleUseTacticCardCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_BattleUseTacticCardCnt)(this)).Equals((TaskCondition_BattleUseTacticCardCnt)(other as TaskCondition_BattleUseTacticCardCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleUseTacticCardCnt other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 1 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((((TaskCondition_BattleUseTacticCardCnt)(this)).Cnt != ((TaskCondition_BattleUseTacticCardCnt)(other)).Cnt) ? 5 : 2);
					break;
				case 2:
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
				default:
					num2 = 1;
					if (((TaskCondition_BattleUseTacticCardCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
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
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((TaskCondition_BattleUseTacticCardCnt)(this)).Cnt.GetHashCode()));
						goto IL_0049;
					}
					IL_0049:
					num = 1;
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
						goto __obf_state_310_default;
			__obf_state_310_2:
				if (_unknownFields != null)
				{
					goto __obf_state_310_1;
				}
				return;
			__obf_state_310_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_310_default:
				if (((TaskCondition_BattleUseTacticCardCnt)(this)).Cnt != 0)
				{
					goto __obf_state_310_0;
				}
				goto IL_0028;
			__obf_state_310_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BattleUseTacticCardCnt)(this)).Cnt));
					goto IL_0028;
				}
			IL_0028:
				goto __obf_state_310_2;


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
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BattleUseTacticCardCnt)(this)).Cnt))));
					goto IL_0082;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_BattleUseTacticCardCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0082;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0082:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleUseTacticCardCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_311_default;
			__obf_state_311_0:
				((TaskCondition_BattleUseTacticCardCnt)(this)).Cnt = (((TaskCondition_BattleUseTacticCardCnt)(other)).Cnt);
				goto IL_0031;
			__obf_state_311_default:
				if (((TaskCondition_BattleUseTacticCardCnt)(other)).Cnt != 0)
				{
					goto __obf_state_311_0;
				}
				goto IL_0031;
			__obf_state_311_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0031:
				goto __obf_state_311_1;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((TaskCondition_BattleUseTacticCardCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
