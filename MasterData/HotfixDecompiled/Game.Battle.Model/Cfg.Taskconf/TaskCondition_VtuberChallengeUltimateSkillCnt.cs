namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengeUltimateSkillCnt : IMessage<TaskCondition_VtuberChallengeUltimateSkillCnt>, IMessage, IEquatable<TaskCondition_VtuberChallengeUltimateSkillCnt>, IDeepCloneable<TaskCondition_VtuberChallengeUltimateSkillCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengeUltimateSkillCnt> _parser = new MessageParser<TaskCondition_VtuberChallengeUltimateSkillCnt>(() => new TaskCondition_VtuberChallengeUltimateSkillCnt());

		private UnknownFieldSet _unknownFields;

		public const int UltimateCntFieldNumber = 1;

		private int ultimateCnt_;

		public const int ActIDFieldNumber = 2;

		private int actID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengeUltimateSkillCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[108];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengeUltimateSkillCnt.Descriptor;

		[DebuggerNonUserCode]
		public int UltimateCnt
		{
			get
			{
				return ultimateCnt_;
			}
			set
			{
				ultimateCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ActID
		{
			get
			{
				return actID_;
			}
			set
			{
				actID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeUltimateSkillCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeUltimateSkillCnt(TaskCondition_VtuberChallengeUltimateSkillCnt other)
			: this()
		{
			ultimateCnt_ = other.ultimateCnt_;
			actID_ = other.actID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeUltimateSkillCnt Clone()
		{
			return new TaskCondition_VtuberChallengeUltimateSkillCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).Equals((TaskCondition_VtuberChallengeUltimateSkillCnt)(other as TaskCondition_VtuberChallengeUltimateSkillCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengeUltimateSkillCnt other)
		{
			int num = ((other == null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).ActID != ((TaskCondition_VtuberChallengeUltimateSkillCnt)(other)).ActID) ? 2 : 7);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).UltimateCnt != ((TaskCondition_VtuberChallengeUltimateSkillCnt)(other)).UltimateCnt) ? 3 : 0);
					break;
				case 1:
					num = ((other == this) ? 5 : 4);
					break;
				case 7:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).UltimateCnt.GetHashCode();
					goto IL_00c5;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).UltimateCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c5;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).ActID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 5:
					{
						num2 ^= ((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).ActID.GetHashCode();
						goto IL_0026;
					}
					IL_0026:
					num = 2;
					continue;
					IL_00c5:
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
						goto __obf_state_240_default;
			__obf_state_240_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).UltimateCnt));
				goto IL_00b7;
			__obf_state_240_3:
				if (((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).ActID != 0)
				{
					goto __obf_state_240_2;
				}
				goto IL_004e;
			__obf_state_240_default:
				if (((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).UltimateCnt != 0)
				{
					goto __obf_state_240_0;
				}
				goto IL_00b7;
			__obf_state_240_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).ActID));
				goto IL_004e;
			__obf_state_240_4:
				if (_unknownFields != null)
				{
					goto __obf_state_240_5;
				}
				return;
			__obf_state_240_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_004e:
				goto __obf_state_240_4;
			IL_00b7:
				goto __obf_state_240_3;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).UltimateCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).UltimateCnt));
					goto IL_003e;
				case 3:
					if (((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).ActID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c4;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).ActID))));
						goto IL_00c4;
					}
					IL_003e:
					num = 3;
					continue;
					IL_00c4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberChallengeUltimateSkillCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_241_default;
			__obf_state_241_2:
				if (((TaskCondition_VtuberChallengeUltimateSkillCnt)(other)).ActID != 0)
				{
					goto __obf_state_241_3;
				}
				goto IL_0098;
			__obf_state_241_default:
				if (((TaskCondition_VtuberChallengeUltimateSkillCnt)(other)).UltimateCnt != 0)
				{
					goto __obf_state_241_0;
				}
				goto IL_0078;
			__obf_state_241_3:
				((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).ActID = (((TaskCondition_VtuberChallengeUltimateSkillCnt)(other)).ActID);
				goto IL_0098;
			__obf_state_241_0:
				((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).UltimateCnt = (((TaskCondition_VtuberChallengeUltimateSkillCnt)(other)).UltimateCnt);
				goto IL_0078;
			__obf_state_241_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_241_4;
			IL_0078:
				goto __obf_state_241_2;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 5:
						((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 1:
						((TaskCondition_VtuberChallengeUltimateSkillCnt)(this)).UltimateCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
