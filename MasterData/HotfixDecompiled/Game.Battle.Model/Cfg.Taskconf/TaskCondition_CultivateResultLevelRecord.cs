namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CultivateResultLevelRecord : IMessage<TaskCondition_CultivateResultLevelRecord>, IMessage, IEquatable<TaskCondition_CultivateResultLevelRecord>, IDeepCloneable<TaskCondition_CultivateResultLevelRecord>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateResultLevelRecord> _parser = new MessageParser<TaskCondition_CultivateResultLevelRecord>(() => new TaskCondition_CultivateResultLevelRecord());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateResultLevelRecord> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[114];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CultivateResultLevelRecord.Descriptor;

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
		public TaskCondition_CultivateResultLevelRecord()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateResultLevelRecord(TaskCondition_CultivateResultLevelRecord other)
			: this()
		{
			cnt_ = other.cnt_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateResultLevelRecord Clone()
		{
			return new TaskCondition_CultivateResultLevelRecord(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CultivateResultLevelRecord)(this)).Equals((TaskCondition_CultivateResultLevelRecord)(other as TaskCondition_CultivateResultLevelRecord));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateResultLevelRecord other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 4 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((((TaskCondition_CultivateResultLevelRecord)(this)).Level == ((TaskCondition_CultivateResultLevelRecord)(other)).Level) ? 2 : 7);
					break;
				case 4:
					num = ((((TaskCondition_CultivateResultLevelRecord)(this)).Cnt == ((TaskCondition_CultivateResultLevelRecord)(other)).Cnt) ? 5 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				default:
					num2 = 1;
					if (((TaskCondition_CultivateResultLevelRecord)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 1:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_CultivateResultLevelRecord)(this)).Cnt.GetHashCode()));
					goto IL_002e;
				case 3:
					num2 ^= ((TaskCondition_CultivateResultLevelRecord)(this)).Level.GetHashCode();
					goto IL_00b9;
				case 5:
					if (((TaskCondition_CultivateResultLevelRecord)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b9;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_002e:
					num = 5;
					continue;
					IL_00b9:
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
						goto __obf_state_252_default;
			__obf_state_252_default:
				if (((TaskCondition_CultivateResultLevelRecord)(this)).Cnt != 0)
				{
					goto __obf_state_252_2;
				}
				goto IL_00eb;
			__obf_state_252_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_252_4:
				if (_unknownFields != null)
				{
					goto __obf_state_252_1;
				}
				return;
			__obf_state_252_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CultivateResultLevelRecord)(this)).Level));
				goto IL_0093;
			__obf_state_252_5:
				if (((TaskCondition_CultivateResultLevelRecord)(this)).Level != 0)
				{
					goto __obf_state_252_3;
				}
				goto IL_0093;
			__obf_state_252_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CultivateResultLevelRecord)(this)).Cnt));
					goto IL_00eb;
				}
			IL_0093:
				goto __obf_state_252_4;
			IL_00eb:
				goto __obf_state_252_5;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CultivateResultLevelRecord)(this)).Cnt));
					goto IL_0107;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((TaskCondition_CultivateResultLevelRecord)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00f1;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CultivateResultLevelRecord)(this)).Level))));
					goto IL_00f1;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((TaskCondition_CultivateResultLevelRecord)(this)).Cnt != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0107;
					}
					IL_0107:
					num = 0;
					continue;
					IL_00f1:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateResultLevelRecord other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_253_default;
			__obf_state_253_default:
				if (((TaskCondition_CultivateResultLevelRecord)(other)).Cnt != 0)
				{
					goto __obf_state_253_1;
				}
				goto IL_0029;
			__obf_state_253_1:
				((TaskCondition_CultivateResultLevelRecord)(this)).Cnt = (((TaskCondition_CultivateResultLevelRecord)(other)).Cnt);
				goto IL_0029;
			__obf_state_253_2:
				((TaskCondition_CultivateResultLevelRecord)(this)).Level = (((TaskCondition_CultivateResultLevelRecord)(other)).Level);
				goto IL_0040;
			__obf_state_253_0:
				if (((TaskCondition_CultivateResultLevelRecord)(other)).Level != 0)
				{
					goto __obf_state_253_2;
				}
				goto IL_0040;
			__obf_state_253_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_253_0;
			IL_0040:
				goto __obf_state_253_3;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						((TaskCondition_CultivateResultLevelRecord)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 4);
						continue;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 2:
						((TaskCondition_CultivateResultLevelRecord)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
