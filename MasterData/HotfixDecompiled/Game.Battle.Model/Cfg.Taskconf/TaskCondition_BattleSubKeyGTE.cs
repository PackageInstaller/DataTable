namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BattleSubKeyGTE : IMessage<TaskCondition_BattleSubKeyGTE>, IMessage, IEquatable<TaskCondition_BattleSubKeyGTE>, IDeepCloneable<TaskCondition_BattleSubKeyGTE>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleSubKeyGTE> _parser = new MessageParser<TaskCondition_BattleSubKeyGTE>(() => new TaskCondition_BattleSubKeyGTE());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int SubKeyFieldNumber = 2;

		private global::Cfg.Achievement.EBattleSubKey subKey_;

		public const int ValueFieldNumber = 3;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleSubKeyGTE> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[97];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_BattleSubKeyGTE.Descriptor;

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
		public global::Cfg.Achievement.EBattleSubKey SubKey
		{
			get
			{
				return subKey_;
			}
			set
			{
				subKey_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyGTE()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyGTE(TaskCondition_BattleSubKeyGTE other)
			: this()
		{
			cnt_ = other.cnt_;
			subKey_ = other.subKey_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyGTE Clone()
		{
			return new TaskCondition_BattleSubKeyGTE(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_BattleSubKeyGTE)(this)).Equals((TaskCondition_BattleSubKeyGTE)(other as TaskCondition_BattleSubKeyGTE));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleSubKeyGTE other)
		{
			int num = ((other != null) ? 9 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((((TaskCondition_BattleSubKeyGTE)(this)).SubKey == ((TaskCondition_BattleSubKeyGTE)(other)).SubKey) ? 7 : 8);
					break;
				case 5:
					return (byte)(1) != 0;
				case 9:
					num = ((other == this) ? 5 : 2);
					break;
				case 7:
					num = ((((TaskCondition_BattleSubKeyGTE)(this)).Value == ((TaskCondition_BattleSubKeyGTE)(other)).Value) ? 6 : 1);
					break;
				case 2:
					num = ((((TaskCondition_BattleSubKeyGTE)(this)).Cnt != ((TaskCondition_BattleSubKeyGTE)(other)).Cnt) ? 3 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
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
				case 1:
					num2 ^= ((TaskCondition_BattleSubKeyGTE)(this)).SubKey.GetHashCode();
					goto IL_0069;
				case 5:
					if (((TaskCondition_BattleSubKeyGTE)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
					{
						num = 1;
						continue;
					}
					goto IL_0069;
				case 3:
					num2 ^= ((TaskCondition_BattleSubKeyGTE)(this)).Cnt.GetHashCode();
					goto IL_0061;
				case 6:
					if (((TaskCondition_BattleSubKeyGTE)(this)).Value != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0071;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_BattleSubKeyGTE)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0061;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					num2 ^= ((TaskCondition_BattleSubKeyGTE)(this)).Value.GetHashCode();
					goto IL_0071;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0069:
					num = 6;
					continue;
					IL_0071:
					num = 2;
					continue;
					IL_0061:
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
						goto __obf_state_220_default;
			__obf_state_220_1:
				if (((TaskCondition_BattleSubKeyGTE)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
				{
					goto __obf_state_220_2;
				}
				goto IL_0135;
			__obf_state_220_6:
				if (((TaskCondition_BattleSubKeyGTE)(this)).Value != 0)
				{
					goto __obf_state_220_7;
				}
				goto IL_012a;
			__obf_state_220_5:
				if (_unknownFields != null)
				{
					goto __obf_state_220_0;
				}
				return;
			__obf_state_220_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BattleSubKeyGTE)(this)).Value));
				goto IL_012a;
			__obf_state_220_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_220_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((TaskCondition_BattleSubKeyGTE)(this)).SubKey));
				goto IL_0135;
			__obf_state_220_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BattleSubKeyGTE)(this)).Cnt));
				goto IL_004e;
			__obf_state_220_default:
				{
					if (((TaskCondition_BattleSubKeyGTE)(this)).Cnt != 0)
					{
						goto __obf_state_220_3;
					}
					goto IL_004e;
				}
			IL_012a:
				goto __obf_state_220_5;
			IL_004e:
				goto __obf_state_220_1;
			IL_0135:
				goto __obf_state_220_6;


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
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((TaskCondition_BattleSubKeyGTE)(this)).SubKey))))));
					goto IL_00a6;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((TaskCondition_BattleSubKeyGTE)(this)).Value != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0171;
				case 1:
					if (((TaskCondition_BattleSubKeyGTE)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
					{
						num = 2;
						continue;
					}
					goto IL_00a6;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_BattleSubKeyGTE)(this)).Value))));
					goto IL_0171;
				default:
					num2 = 0;
					if (((TaskCondition_BattleSubKeyGTE)(this)).Cnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f2;
				case 7:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_BattleSubKeyGTE)(this)).Cnt))));
						goto IL_00f2;
					}
					IL_00f2:
					num = 1;
					continue;
					IL_00a6:
					num = 5;
					continue;
					IL_0171:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleSubKeyGTE other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_221_default;
			__obf_state_221_2:
				((TaskCondition_BattleSubKeyGTE)(this)).Cnt = (((TaskCondition_BattleSubKeyGTE)(other)).Cnt);
				goto IL_00c3;
			__obf_state_221_default:
				if (((TaskCondition_BattleSubKeyGTE)(other)).Cnt != 0)
				{
					goto __obf_state_221_2;
				}
				goto IL_00c3;
			__obf_state_221_0:
				if (((TaskCondition_BattleSubKeyGTE)(other)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
				{
					goto __obf_state_221_4;
				}
				goto IL_002f;
			__obf_state_221_4:
				((TaskCondition_BattleSubKeyGTE)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)((int)((TaskCondition_BattleSubKeyGTE)(other)).SubKey);
				goto IL_002f;
			__obf_state_221_3:
				((TaskCondition_BattleSubKeyGTE)(this)).Value = (((TaskCondition_BattleSubKeyGTE)(other)).Value);
				goto IL_00e2;
			__obf_state_221_6:
				if (((TaskCondition_BattleSubKeyGTE)(other)).Value != 0)
				{
					goto __obf_state_221_3;
				}
				goto IL_00e2;
			__obf_state_221_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c3:
				goto __obf_state_221_0;
			IL_00e2:
				goto __obf_state_221_5;
			IL_002f:
				goto __obf_state_221_6;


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
					default:
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 0);
						continue;
					case 3:
						num = ((num2 == (uint)16) ? 4 : 5);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((TaskCondition_BattleSubKeyGTE)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((TaskCondition_BattleSubKeyGTE)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((TaskCondition_BattleSubKeyGTE)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
