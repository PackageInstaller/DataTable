namespace Cfg.Task
{
	public sealed class TaskCondition_TotalPvpArenaCharactorWinCnt : IMessage<TaskCondition_TotalPvpArenaCharactorWinCnt>, IMessage, IEquatable<TaskCondition_TotalPvpArenaCharactorWinCnt>, IDeepCloneable<TaskCondition_TotalPvpArenaCharactorWinCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_TotalPvpArenaCharactorWinCnt> _parser = new MessageParser<TaskCondition_TotalPvpArenaCharactorWinCnt>(() => new TaskCondition_TotalPvpArenaCharactorWinCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int IpIdFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_TotalPvpArenaCharactorWinCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_TotalPvpArenaCharactorWinCnt.Descriptor;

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
		public TaskCondition_TotalPvpArenaCharactorWinCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_TotalPvpArenaCharactorWinCnt(TaskCondition_TotalPvpArenaCharactorWinCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_TotalPvpArenaCharactorWinCnt Clone()
		{
			return new TaskCondition_TotalPvpArenaCharactorWinCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Equals((TaskCondition_TotalPvpArenaCharactorWinCnt)(other as TaskCondition_TotalPvpArenaCharactorWinCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_TotalPvpArenaCharactorWinCnt other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Cnt != ((TaskCondition_TotalPvpArenaCharactorWinCnt)(other)).Cnt) ? 1 : 0);
					break;
				case 0:
					num = ((((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).IpId == ((TaskCondition_TotalPvpArenaCharactorWinCnt)(other)).IpId) ? 3 : 2);
					break;
				case 7:
					num = ((other == this) ? 5 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).IpId.GetHashCode()));
					goto IL_00d0;
				default:
					num2 = 1;
					if (((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0073;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 ^= ((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Cnt.GetHashCode();
					goto IL_0073;
				case 2:
					{
						if (((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 4;
							continue;
						}
						goto IL_00d0;
					}
					IL_0073:
					num = 2;
					continue;
					IL_00d0:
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
						goto __obf_state_289_default;
			__obf_state_289_2:
				if (((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_289_1;
				}
				goto IL_0065;
			__obf_state_289_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).IpId));
				goto IL_0065;
			__obf_state_289_default:
				if (((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Cnt != 0)
				{
					goto __obf_state_289_4;
				}
				goto IL_006d;
			__obf_state_289_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Cnt));
				goto IL_006d;
			__obf_state_289_3:
				if (_unknownFields != null)
				{
					goto __obf_state_289_0;
				}
				return;
			__obf_state_289_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0065:
				goto __obf_state_289_3;
			IL_006d:
				goto __obf_state_289_2;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a1;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Cnt))));
					goto IL_00a1;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0102;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).IpId));
						goto IL_0102;
					}
					IL_00a1:
					num = 5;
					continue;
					IL_0102:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_TotalPvpArenaCharactorWinCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_290_default;
			__obf_state_290_default:
				if (((TaskCondition_TotalPvpArenaCharactorWinCnt)(other)).Cnt != 0)
				{
					goto __obf_state_290_4;
				}
				goto IL_002c;
			__obf_state_290_0:
				if (((TaskCondition_TotalPvpArenaCharactorWinCnt)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_290_2;
				}
				goto IL_0041;
			__obf_state_290_2:
				((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((TaskCondition_TotalPvpArenaCharactorWinCnt)(other)).IpId);
				goto IL_0041;
			__obf_state_290_4:
				((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Cnt = (((TaskCondition_TotalPvpArenaCharactorWinCnt)(other)).Cnt);
				goto IL_002c;
			__obf_state_290_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_290_0;
			IL_0041:
				goto __obf_state_290_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num2 != (uint)16) ? 1 : 3);
						continue;
					case 4:
						((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((TaskCondition_TotalPvpArenaCharactorWinCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
