namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ScriptRefreshShopCnt : IMessage<TaskCondition_ScriptRefreshShopCnt>, IMessage, IEquatable<TaskCondition_ScriptRefreshShopCnt>, IDeepCloneable<TaskCondition_ScriptRefreshShopCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ScriptRefreshShopCnt> _parser = new MessageParser<TaskCondition_ScriptRefreshShopCnt>(() => new TaskCondition_ScriptRefreshShopCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ScriptRefreshShopCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt.Descriptor;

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
		public TaskCondition_ScriptRefreshShopCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ScriptRefreshShopCnt(TaskCondition_ScriptRefreshShopCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ScriptRefreshShopCnt Clone()
		{
			return new TaskCondition_ScriptRefreshShopCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(other as TaskCondition_ScriptRefreshShopCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ScriptRefreshShopCnt other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(other)).Cnt) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004b;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt.GetHashCode();
					goto IL_004b;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_004b:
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
						goto __obf_state_65_default;
			__obf_state_65_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_65_default:
				if (((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt != 0)
				{
					goto __obf_state_65_1;
				}
				goto IL_0048;
			__obf_state_65_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt));
				goto IL_0048;
			__obf_state_65_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_65_3;
					}
					return;
				}
			IL_0048:
				goto __obf_state_65_0;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0060;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt))));
						goto IL_0060;
					}
					IL_0060:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ScriptRefreshShopCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_66_default;
			__obf_state_66_default:
				if (((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(other)).Cnt != 0)
				{
					goto __obf_state_66_2;
				}
				goto IL_002c;
			__obf_state_66_2:
				((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(other)).Cnt);
				goto IL_002c;
			__obf_state_66_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_66_1;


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
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 3:
						((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
