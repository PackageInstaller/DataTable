namespace Cfg.Taskconf
{
	public sealed class TaskCondition_GetVtuberCaptainMemoryCardCnt : IMessage<TaskCondition_GetVtuberCaptainMemoryCardCnt>, IMessage, IEquatable<TaskCondition_GetVtuberCaptainMemoryCardCnt>, IDeepCloneable<TaskCondition_GetVtuberCaptainMemoryCardCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GetVtuberCaptainMemoryCardCnt> _parser = new MessageParser<TaskCondition_GetVtuberCaptainMemoryCardCnt>(() => new TaskCondition_GetVtuberCaptainMemoryCardCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int IpIdFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int LevelFieldNumber = 3;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GetVtuberCaptainMemoryCardCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt.Descriptor;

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
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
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
		public TaskCondition_GetVtuberCaptainMemoryCardCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberCaptainMemoryCardCnt(TaskCondition_GetVtuberCaptainMemoryCardCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			ipId_ = other.ipId_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberCaptainMemoryCardCnt Clone()
		{
			return new TaskCondition_GetVtuberCaptainMemoryCardCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other as TaskCondition_GetVtuberCaptainMemoryCardCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetVtuberCaptainMemoryCardCnt other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId != ((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).IpId) ? 0 : 3);
					break;
				case 1:
					num = ((other != this) ? 9 : 2);
					break;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level == ((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Level) ? 6 : 7);
					break;
				case 9:
					num = ((((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Cnt) ? 4 : 8);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt.GetHashCode();
					goto IL_00bf;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0093;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level.GetHashCode()));
					goto IL_0093;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bf;
				case 7:
					if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_00fc;
				case 1:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId.GetHashCode();
						goto IL_00fc;
					}
					IL_00bf:
					num = 7;
					continue;
					IL_00fc:
					num = 4;
					continue;
					IL_0093:
					num = 6;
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
						goto __obf_state_75_default;
			__obf_state_75_7:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_75_4;
				}
				goto IL_0043;
			__obf_state_75_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_75_2:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level != 0)
				{
					goto __obf_state_75_5;
				}
				goto IL_007b;
			__obf_state_75_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level));
				goto IL_007b;
			__obf_state_75_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt));
				goto IL_0083;
			__obf_state_75_3:
				if (_unknownFields != null)
				{
					goto __obf_state_75_6;
				}
				return;
			__obf_state_75_default:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt != 0)
				{
					goto __obf_state_75_0;
				}
				goto IL_0083;
			__obf_state_75_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId));
					goto IL_0043;
				}
			IL_0083:
				goto __obf_state_75_7;
			IL_0043:
				goto __obf_state_75_2;
			IL_007b:
				goto __obf_state_75_3;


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
				case 3:
					if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0048;
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId))));
					goto IL_0068;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_0068;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt))));
					goto IL_00ae;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ae;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level))));
						goto IL_0048;
					}
					IL_0048:
					num = 7;
					continue;
					IL_00ae:
					num = 4;
					continue;
					IL_0068:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GetVtuberCaptainMemoryCardCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_76_default;
			__obf_state_76_1:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Level != 0)
				{
					goto __obf_state_76_0;
				}
				goto IL_0082;
			__obf_state_76_5:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_76_2;
				}
				goto IL_00a5;
			__obf_state_76_0:
				((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level = (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Level);
				goto IL_0082;
			__obf_state_76_2:
				((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).IpId);
				goto IL_00a5;
			__obf_state_76_3:
				((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Cnt);
				goto IL_00e6;
			__obf_state_76_default:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Cnt != 0)
				{
					goto __obf_state_76_3;
				}
				goto IL_00e6;
			__obf_state_76_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e6:
				goto __obf_state_76_5;
			IL_0082:
				goto __obf_state_76_6;
			IL_00a5:
				goto __obf_state_76_1;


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
					case 7:
						num = ((num2 == (uint)(24)) ? 6 : 4);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 5);
						continue;
					case 5:
						num = ((num2 == (uint)16) ? 2 : 7);
						continue;
					case 0:
						((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
