namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BattleSubKeyUniqueIPID : IMessage<TaskCondition_BattleSubKeyUniqueIPID>, IMessage, IEquatable<TaskCondition_BattleSubKeyUniqueIPID>, IDeepCloneable<TaskCondition_BattleSubKeyUniqueIPID>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleSubKeyUniqueIPID> _parser = new MessageParser<TaskCondition_BattleSubKeyUniqueIPID>(() => new TaskCondition_BattleSubKeyUniqueIPID());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int SubKeyFieldNumber = 2;

		private global::Cfg.Achievement.EBattleSubKey subKey_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleSubKeyUniqueIPID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[99];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_BattleSubKeyUniqueIPID.Descriptor;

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
		public TaskCondition_BattleSubKeyUniqueIPID()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyUniqueIPID(TaskCondition_BattleSubKeyUniqueIPID other)
			: this()
		{
			cnt_ = other.cnt_;
			subKey_ = other.subKey_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyUniqueIPID Clone()
		{
			return new TaskCondition_BattleSubKeyUniqueIPID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_BattleSubKeyUniqueIPID)(this)).Equals((TaskCondition_BattleSubKeyUniqueIPID)(other as TaskCondition_BattleSubKeyUniqueIPID));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleSubKeyUniqueIPID other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 1 : 4);
					break;
				case 2:
					num = ((((TaskCondition_BattleSubKeyUniqueIPID)(this)).SubKey != ((TaskCondition_BattleSubKeyUniqueIPID)(other)).SubKey) ? 6 : 3);
					break;
				case 1:
					num = ((((TaskCondition_BattleSubKeyUniqueIPID)(this)).Cnt != ((TaskCondition_BattleSubKeyUniqueIPID)(other)).Cnt) ? 0 : 2);
					break;
				case 3:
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
				case 5:
					num2 ^= ((TaskCondition_BattleSubKeyUniqueIPID)(this)).SubKey.GetHashCode();
					goto IL_0026;
				case 0:
					num2 ^= ((TaskCondition_BattleSubKeyUniqueIPID)(this)).Cnt.GetHashCode();
					goto IL_0092;
				default:
					num2 = 1;
					if (((TaskCondition_BattleSubKeyUniqueIPID)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0092;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					{
						if (((TaskCondition_BattleSubKeyUniqueIPID)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
						{
							num = 5;
							continue;
						}
						goto IL_0026;
					}
					IL_0092:
					num = 1;
					continue;
					IL_0026:
					num = 2;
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					if (((TaskCondition_BattleSubKeyUniqueIPID)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0063;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BattleSubKeyUniqueIPID)(this)).Cnt));
					goto IL_0063;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((TaskCondition_BattleSubKeyUniqueIPID)(this)).SubKey));
					break;
				case 0:
					{
						if (((TaskCondition_BattleSubKeyUniqueIPID)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0063:
					num = 0;
					continue;
				}
				num = 3;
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
				default:
					num2 = 0;
					if (((TaskCondition_BattleSubKeyUniqueIPID)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0086;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((TaskCondition_BattleSubKeyUniqueIPID)(this)).SubKey));
					goto IL_0041;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BattleSubKeyUniqueIPID)(this)).Cnt))));
					goto IL_0086;
				case 0:
					{
						if (((TaskCondition_BattleSubKeyUniqueIPID)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
						{
							num = 1;
							continue;
						}
						goto IL_0041;
					}
					IL_0041:
					num = 2;
					continue;
					IL_0086:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleSubKeyUniqueIPID other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_224_default;
			__obf_state_224_1:
				((TaskCondition_BattleSubKeyUniqueIPID)(this)).Cnt = (((TaskCondition_BattleSubKeyUniqueIPID)(other)).Cnt);
				goto IL_0061;
			__obf_state_224_default:
				if (((TaskCondition_BattleSubKeyUniqueIPID)(other)).Cnt != 0)
				{
					goto __obf_state_224_1;
				}
				goto IL_0061;
			__obf_state_224_2:
				((TaskCondition_BattleSubKeyUniqueIPID)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)((int)((TaskCondition_BattleSubKeyUniqueIPID)(other)).SubKey);
				goto IL_0024;
			__obf_state_224_3:
				if (((TaskCondition_BattleSubKeyUniqueIPID)(other)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
				{
					goto __obf_state_224_2;
				}
				goto IL_0024;
			__obf_state_224_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_224_0;
			IL_0061:
				goto __obf_state_224_3;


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
					case 5:
						((TaskCondition_BattleSubKeyUniqueIPID)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)16) ? 2 : 5);
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 1:
						((TaskCondition_BattleSubKeyUniqueIPID)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
