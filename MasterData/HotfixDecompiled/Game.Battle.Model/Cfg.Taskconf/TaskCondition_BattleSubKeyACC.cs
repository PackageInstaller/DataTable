namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BattleSubKeyACC : IMessage<TaskCondition_BattleSubKeyACC>, IMessage, IEquatable<TaskCondition_BattleSubKeyACC>, IDeepCloneable<TaskCondition_BattleSubKeyACC>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleSubKeyACC> _parser = new MessageParser<TaskCondition_BattleSubKeyACC>(() => new TaskCondition_BattleSubKeyACC());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int SubKeyFieldNumber = 2;

		private global::Cfg.Achievement.EBattleSubKey subKey_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleSubKeyACC> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[98];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_BattleSubKeyACC.Descriptor;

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
		public TaskCondition_BattleSubKeyACC()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyACC(TaskCondition_BattleSubKeyACC other)
			: this()
		{
			cnt_ = other.cnt_;
			subKey_ = other.subKey_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyACC Clone()
		{
			return new TaskCondition_BattleSubKeyACC(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_BattleSubKeyACC)(this)).Equals((TaskCondition_BattleSubKeyACC)(other as TaskCondition_BattleSubKeyACC));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleSubKeyACC other)
		{
			int num = ((other != null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((((TaskCondition_BattleSubKeyACC)(this)).Cnt != ((TaskCondition_BattleSubKeyACC)(other)).Cnt) ? 5 : 0);
					break;
				case 6:
					num = ((other == this) ? 2 : 7);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((TaskCondition_BattleSubKeyACC)(this)).SubKey != ((TaskCondition_BattleSubKeyACC)(other)).SubKey) ? 1 : 3);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((TaskCondition_BattleSubKeyACC)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
					{
						num = 5;
						continue;
					}
					goto IL_0095;
				case 5:
					num2 ^= ((TaskCondition_BattleSubKeyACC)(this)).SubKey.GetHashCode();
					goto IL_0095;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_BattleSubKeyACC)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					{
						num2 ^= ((TaskCondition_BattleSubKeyACC)(this)).Cnt.GetHashCode();
						goto IL_0026;
					}
					IL_0095:
					num = 0;
					continue;
					IL_0026:
					num = 3;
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
						goto __obf_state_222_default;
			__obf_state_222_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_222_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((TaskCondition_BattleSubKeyACC)(this)).SubKey));
				goto IL_003c;
			__obf_state_222_default:
				if (((TaskCondition_BattleSubKeyACC)(this)).Cnt != 0)
				{
					goto __obf_state_222_0;
				}
				goto IL_0044;
			__obf_state_222_3:
				if (((TaskCondition_BattleSubKeyACC)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
				{
					goto __obf_state_222_5;
				}
				goto IL_003c;
			__obf_state_222_1:
				if (_unknownFields != null)
				{
					goto __obf_state_222_4;
				}
				return;
			__obf_state_222_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BattleSubKeyACC)(this)).Cnt));
					goto IL_0044;
				}
			IL_003c:
				goto __obf_state_222_1;
			IL_0044:
				goto __obf_state_222_3;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((TaskCondition_BattleSubKeyACC)(this)).SubKey))));
					goto IL_0098;
				case 3:
					if (((TaskCondition_BattleSubKeyACC)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
					{
						num = 2;
						continue;
					}
					goto IL_0098;
				default:
					num2 = 0;
					if (((TaskCondition_BattleSubKeyACC)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0036;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BattleSubKeyACC)(this)).Cnt));
						goto IL_0036;
					}
					IL_0098:
					num = 0;
					continue;
					IL_0036:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleSubKeyACC other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_223_default;
			__obf_state_223_4:
				if (((TaskCondition_BattleSubKeyACC)(other)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
				{
					goto __obf_state_223_3;
				}
				goto IL_007e;
			__obf_state_223_3:
				((TaskCondition_BattleSubKeyACC)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)((int)((TaskCondition_BattleSubKeyACC)(other)).SubKey);
				goto IL_007e;
			__obf_state_223_2:
				((TaskCondition_BattleSubKeyACC)(this)).Cnt = (((TaskCondition_BattleSubKeyACC)(other)).Cnt);
				goto IL_0036;
			__obf_state_223_default:
				if (((TaskCondition_BattleSubKeyACC)(other)).Cnt != 0)
				{
					goto __obf_state_223_2;
				}
				goto IL_0036;
			__obf_state_223_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007e:
				goto __obf_state_223_0;
			IL_0036:
				goto __obf_state_223_4;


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
					case 0:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					case 5:
						((TaskCondition_BattleSubKeyACC)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((TaskCondition_BattleSubKeyACC)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
