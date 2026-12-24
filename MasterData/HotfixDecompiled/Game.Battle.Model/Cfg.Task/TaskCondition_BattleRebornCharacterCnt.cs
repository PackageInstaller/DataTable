namespace Cfg.Task
{
	public sealed class TaskCondition_BattleRebornCharacterCnt : IMessage<TaskCondition_BattleRebornCharacterCnt>, IMessage, IEquatable<TaskCondition_BattleRebornCharacterCnt>, IDeepCloneable<TaskCondition_BattleRebornCharacterCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleRebornCharacterCnt> _parser = new MessageParser<TaskCondition_BattleRebornCharacterCnt>(() => new TaskCondition_BattleRebornCharacterCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int VtypeFieldNumber = 2;

		private int vtype_;

		public const int RebornCntFieldNumber = 3;

		private int rebornCnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleRebornCharacterCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[45];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleRebornCharacterCnt.Descriptor;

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
		public int Vtype
		{
			get
			{
				return vtype_;
			}
			set
			{
				vtype_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RebornCnt
		{
			get
			{
				return rebornCnt_;
			}
			set
			{
				rebornCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleRebornCharacterCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleRebornCharacterCnt(TaskCondition_BattleRebornCharacterCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			vtype_ = other.vtype_;
			rebornCnt_ = other.rebornCnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleRebornCharacterCnt Clone()
		{
			return new TaskCondition_BattleRebornCharacterCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Equals((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other as TaskCondition_BattleRebornCharacterCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleRebornCharacterCnt other)
		{
			int num = ((other != null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 8:
					num = ((((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype == ((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other)).Vtype) ? 6 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt != ((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other)).RebornCnt) ? 3 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other)).Cnt) ? 8 : 0);
					break;
				case 5:
					num = ((other == this) ? 4 : 2);
					break;
				case 1:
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
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a6;
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype.GetHashCode();
					goto IL_0079;
				case 5:
					num2 ^= ((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt.GetHashCode();
					goto IL_00a6;
				case 3:
					if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0081;
				case 6:
					{
						num2 ^= ((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt.GetHashCode();
						goto IL_0081;
					}
					IL_00a6:
					num = 4;
					continue;
					IL_0081:
					num = 7;
					continue;
					IL_0079:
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
						goto __obf_state_330_default;
			__obf_state_330_default:
				if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt != 0)
				{
					goto __obf_state_330_4;
				}
				goto IL_00d4;
			__obf_state_330_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_330_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt));
				goto IL_00d4;
			__obf_state_330_7:
				if (_unknownFields != null)
				{
					goto __obf_state_330_0;
				}
				return;
			__obf_state_330_3:
				if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype != 0)
				{
					goto __obf_state_330_2;
				}
				goto IL_00af;
			__obf_state_330_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype));
				goto IL_00af;
			__obf_state_330_6:
				if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt != 0)
				{
					goto __obf_state_330_5;
				}
				goto IL_008c;
			__obf_state_330_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt));
					goto IL_008c;
				}
			IL_008c:
				goto __obf_state_330_7;
			IL_00af:
				goto __obf_state_330_6;
			IL_00d4:
				goto __obf_state_330_3;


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
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype));
					goto IL_0086;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt))));
					goto IL_0091;
				case 4:
					if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a7;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt));
					goto IL_00a7;
				case 7:
					if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0086;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0091;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0091:
					num = 7;
					continue;
					IL_0086:
					num = 4;
					continue;
					IL_00a7:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleRebornCharacterCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_331_default;
			__obf_state_331_3:
				if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other)).Vtype != 0)
				{
					goto __obf_state_331_1;
				}
				goto IL_00c1;
			__obf_state_331_6:
				if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other)).RebornCnt != 0)
				{
					goto __obf_state_331_4;
				}
				goto IL_00b6;
			__obf_state_331_5:
				((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other)).Cnt);
				goto IL_0066;
			__obf_state_331_4:
				((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt = (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other)).RebornCnt);
				goto IL_00b6;
			__obf_state_331_1:
				((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype = (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other)).Vtype);
				goto IL_00c1;
			__obf_state_331_default:
				if (((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(other)).Cnt != 0)
				{
					goto __obf_state_331_5;
				}
				goto IL_0066;
			__obf_state_331_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0066:
				goto __obf_state_331_3;
			IL_00c1:
				goto __obf_state_331_6;
			IL_00b6:
				goto __obf_state_331_2;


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
						((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)(24)) ? 7 : 5);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 7:
						((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
