namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt.Descriptor;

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
			return ((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Equals((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other as TaskCondition_GetVtuberCaptainMemoryCardCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetVtuberCaptainMemoryCardCnt other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level == ((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Level) ? 9 : 4);
					break;
				case 7:
					num = ((((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Cnt) ? 0 : 8);
					break;
				case 0:
					num = ((((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId == ((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).IpId) ? 6 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 3 : 7);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 9:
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
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt.GetHashCode();
					goto IL_0053;
				case 6:
					if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00cd;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0053;
				case 7:
					if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_005b;
				case 2:
					num2 ^= ((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level.GetHashCode();
					goto IL_00cd;
				case 5:
					num2 ^= ((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId.GetHashCode();
					goto IL_005b;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_005b:
					num = 6;
					continue;
					IL_0053:
					num = 7;
					continue;
					IL_00cd:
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
						goto __obf_state_282_default;
			__obf_state_282_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId));
				goto IL_0089;
			__obf_state_282_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt));
				goto IL_0094;
			__obf_state_282_6:
				if (_unknownFields != null)
				{
					goto __obf_state_282_3;
				}
				return;
			__obf_state_282_7:
				if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_282_1;
				}
				goto IL_0089;
			__obf_state_282_0:
				if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level != 0)
				{
					goto __obf_state_282_5;
				}
				goto IL_00d1;
			__obf_state_282_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level));
				goto IL_00d1;
			__obf_state_282_default:
				if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt != 0)
				{
					goto __obf_state_282_4;
				}
				goto IL_0094;
			__obf_state_282_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0094:
				goto __obf_state_282_7;
			IL_00d1:
				goto __obf_state_282_6;
			IL_0089:
				goto __obf_state_282_0;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0072;
				case 3:
					if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_012c;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId));
					goto IL_00ab;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level))));
					goto IL_012c;
				case 4:
					if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_00ab;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt));
						goto IL_0072;
					}
					IL_012c:
					num = 7;
					continue;
					IL_00ab:
					num = 3;
					continue;
					IL_0072:
					num = 4;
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
						goto __obf_state_283_default;
			__obf_state_283_2:
				((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level = (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Level);
				goto IL_008d;
			__obf_state_283_4:
				((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Cnt);
				goto IL_005f;
			__obf_state_283_default:
				if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Cnt != 0)
				{
					goto __obf_state_283_4;
				}
				goto IL_005f;
			__obf_state_283_0:
				if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_283_6;
				}
				goto IL_0067;
			__obf_state_283_5:
				if (((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).Level != 0)
				{
					goto __obf_state_283_2;
				}
				goto IL_008d;
			__obf_state_283_6:
				((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(other)).IpId);
				goto IL_0067;
			__obf_state_283_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005f:
				goto __obf_state_283_0;
			IL_0067:
				goto __obf_state_283_5;
			IL_008d:
				goto __obf_state_283_3;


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
					case 6:
						((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						num = ((num2 != (uint)16) ? 7 : 4);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)(24)) ? 5 : 6);
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
