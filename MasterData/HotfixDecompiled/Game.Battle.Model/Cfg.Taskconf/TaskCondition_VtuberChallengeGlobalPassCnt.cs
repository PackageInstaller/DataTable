namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengeGlobalPassCnt : IMessage<TaskCondition_VtuberChallengeGlobalPassCnt>, IMessage, IEquatable<TaskCondition_VtuberChallengeGlobalPassCnt>, IDeepCloneable<TaskCondition_VtuberChallengeGlobalPassCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengeGlobalPassCnt> _parser = new MessageParser<TaskCondition_VtuberChallengeGlobalPassCnt>(() => new TaskCondition_VtuberChallengeGlobalPassCnt());

		private UnknownFieldSet _unknownFields;

		public const int CountFieldNumber = 1;

		private int count_;

		public const int NeedParticipateFieldNumber = 2;

		private bool needParticipate_;

		public const int ActIDFieldNumber = 3;

		private int actID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengeGlobalPassCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[75];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengeGlobalPassCnt.Descriptor;

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool NeedParticipate
		{
			get
			{
				return needParticipate_;
			}
			set
			{
				needParticipate_ = value;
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
		public TaskCondition_VtuberChallengeGlobalPassCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeGlobalPassCnt(TaskCondition_VtuberChallengeGlobalPassCnt other)
			: this()
		{
			count_ = other.count_;
			needParticipate_ = other.needParticipate_;
			actID_ = other.actID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeGlobalPassCnt Clone()
		{
			return new TaskCondition_VtuberChallengeGlobalPassCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Equals((TaskCondition_VtuberChallengeGlobalPassCnt)(other as TaskCondition_VtuberChallengeGlobalPassCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengeGlobalPassCnt other)
		{
			int num = ((other != null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 8 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					num = ((((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Count != ((TaskCondition_VtuberChallengeGlobalPassCnt)(other)).Count) ? 0 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = ((((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).NeedParticipate != ((TaskCondition_VtuberChallengeGlobalPassCnt)(other)).NeedParticipate) ? 4 : 9);
					break;
				case 9:
					num = ((((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).ActID == ((TaskCondition_VtuberChallengeGlobalPassCnt)(other)).ActID) ? 7 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).NeedParticipate)
					{
						num = 2;
						continue;
					}
					goto IL_00c3;
				case 0:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Count.GetHashCode()));
					goto IL_00d9;
				case 4:
					if (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).ActID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ce;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).NeedParticipate.GetHashCode();
					goto IL_00c3;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).ActID.GetHashCode();
					goto IL_00ce;
				default:
					{
						num2 = 1;
						if (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Count != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00d9;
					}
					IL_00d9:
					num = 6;
					continue;
					IL_00c3:
					num = 4;
					continue;
					IL_00ce:
					num = 1;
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
						goto __obf_state_177_default;
			__obf_state_177_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Count));
				goto IL_00dc;
			__obf_state_177_0:
				if (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).ActID != 0)
				{
					goto __obf_state_177_2;
				}
				goto IL_00ae;
			__obf_state_177_1:
				if (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).NeedParticipate)
				{
					goto __obf_state_177_5;
				}
				goto IL_0098;
			__obf_state_177_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_177_6:
				if (_unknownFields != null)
				{
					goto __obf_state_177_3;
				}
				return;
			__obf_state_177_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).NeedParticipate ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0098;
			__obf_state_177_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).ActID));
				goto IL_00ae;
			__obf_state_177_default:
				{
					if (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Count != 0)
					{
						goto __obf_state_177_4;
					}
					goto IL_00dc;
				}
			IL_00dc:
				goto __obf_state_177_1;
			IL_00ae:
				goto __obf_state_177_6;
			IL_0098:
				goto __obf_state_177_0;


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
				case 7:
					if (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).ActID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ea;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Count != 0)
					{
						num = 5;
						continue;
					}
					goto IL_006c;
				case 6:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 += 2;
					goto IL_002e;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).ActID))))));
					goto IL_00ea;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Count))));
					goto IL_006c;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					{
						if (((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).NeedParticipate)
						{
							num = 2;
							continue;
						}
						goto IL_002e;
					}
					IL_006c:
					num = 4;
					continue;
					IL_002e:
					num = 7;
					continue;
					IL_00ea:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberChallengeGlobalPassCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_178_default;
			__obf_state_178_3:
				if (((TaskCondition_VtuberChallengeGlobalPassCnt)(other)).ActID != 0)
				{
					goto __obf_state_178_2;
				}
				goto IL_0079;
			__obf_state_178_2:
				((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).ActID = (((TaskCondition_VtuberChallengeGlobalPassCnt)(other)).ActID);
				goto IL_0079;
			__obf_state_178_6:
				if (((TaskCondition_VtuberChallengeGlobalPassCnt)(other)).NeedParticipate)
				{
					goto __obf_state_178_4;
				}
				goto IL_0051;
			__obf_state_178_default:
				if (((TaskCondition_VtuberChallengeGlobalPassCnt)(other)).Count != 0)
				{
					goto __obf_state_178_0;
				}
				goto IL_0081;
			__obf_state_178_4:
				((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).NeedParticipate = ((((TaskCondition_VtuberChallengeGlobalPassCnt)(other)).NeedParticipate ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0051;
			__obf_state_178_0:
				((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Count = (((TaskCondition_VtuberChallengeGlobalPassCnt)(other)).Count);
				goto IL_0081;
			__obf_state_178_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0081:
				goto __obf_state_178_6;
			IL_0079:
				goto __obf_state_178_1;
			IL_0051:
				goto __obf_state_178_3;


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
					case 2:
						((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)(24)) ? 4 : 5);
						continue;
					case 1:
						num = ((num2 != (uint)16) ? 3 : 0);
						continue;
					case 4:
						((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 0:
						((TaskCondition_VtuberChallengeGlobalPassCnt)(this)).NeedParticipate = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
