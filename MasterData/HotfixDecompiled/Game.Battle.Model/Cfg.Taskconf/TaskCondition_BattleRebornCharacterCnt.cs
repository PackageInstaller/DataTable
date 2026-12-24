namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[41];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other as TaskCondition_BattleRebornCharacterCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleRebornCharacterCnt other)
		{
			int num = ((other == null) ? 9 : 8);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((other == this) ? 7 : 6);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype == ((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other)).Vtype) ? 1 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other)).Cnt) ? 3 : 0);
					break;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt != ((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other)).RebornCnt) ? 5 : 2);
					break;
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
				case 1:
					if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0078;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype.GetHashCode();
					goto IL_0058;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0058;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt.GetHashCode();
					goto IL_0078;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ad;
				case 0:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt.GetHashCode();
						goto IL_00ad;
					}
					IL_0058:
					num = 1;
					continue;
					IL_00ad:
					num = 3;
					continue;
					IL_0078:
					num = 7;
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
						goto __obf_state_119_default;
			__obf_state_119_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype));
				goto IL_00a8;
			__obf_state_119_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt));
				goto IL_009d;
			__obf_state_119_7:
				if (_unknownFields != null)
				{
					goto __obf_state_119_6;
				}
				return;
			__obf_state_119_3:
				if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype != 0)
				{
					goto __obf_state_119_0;
				}
				goto IL_00a8;
			__obf_state_119_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_119_1:
				if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt != 0)
				{
					goto __obf_state_119_5;
				}
				goto IL_009d;
			__obf_state_119_default:
				if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt != 0)
				{
					goto __obf_state_119_2;
				}
				goto IL_0087;
			__obf_state_119_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt));
					goto IL_0087;
				}
			IL_0087:
				goto __obf_state_119_3;
			IL_009d:
				goto __obf_state_119_7;
			IL_00a8:
				goto __obf_state_119_1;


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
				case 7:
					if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ae;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt))));
					goto IL_008b;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt));
					goto IL_00b9;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00b9;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008b;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype));
						goto IL_00ae;
					}
					IL_008b:
					num = 7;
					continue;
					IL_00b9:
					num = 2;
					continue;
					IL_00ae:
					num = 0;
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
						goto __obf_state_120_default;
			__obf_state_120_1:
				if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other)).RebornCnt != 0)
				{
					goto __obf_state_120_5;
				}
				goto IL_0046;
			__obf_state_120_4:
				((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other)).Cnt);
				goto IL_003e;
			__obf_state_120_6:
				if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other)).Vtype != 0)
				{
					goto __obf_state_120_2;
				}
				goto IL_004e;
			__obf_state_120_default:
				if (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other)).Cnt != 0)
				{
					goto __obf_state_120_4;
				}
				goto IL_003e;
			__obf_state_120_5:
				((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt = (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other)).RebornCnt);
				goto IL_0046;
			__obf_state_120_2:
				((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype = (((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(other)).Vtype);
				goto IL_004e;
			__obf_state_120_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_120_0;
			IL_004e:
				goto __obf_state_120_1;
			IL_003e:
				goto __obf_state_120_6;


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
					default:
						num = ((num2 == (uint)8) ? 2 : 5);
						continue;
					case 7:
						((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).RebornCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 5:
						num = ((num2 == (uint)16) ? 1 : 0);
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)(24)) ? 4 : 7);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
