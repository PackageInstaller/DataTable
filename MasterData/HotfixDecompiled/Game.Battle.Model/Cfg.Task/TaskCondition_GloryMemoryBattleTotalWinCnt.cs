namespace Cfg.Task
{
	public sealed class TaskCondition_GloryMemoryBattleTotalWinCnt : IMessage<TaskCondition_GloryMemoryBattleTotalWinCnt>, IMessage, IEquatable<TaskCondition_GloryMemoryBattleTotalWinCnt>, IDeepCloneable<TaskCondition_GloryMemoryBattleTotalWinCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryBattleTotalWinCnt> _parser = new MessageParser<TaskCondition_GloryMemoryBattleTotalWinCnt>(() => new TaskCondition_GloryMemoryBattleTotalWinCnt());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int IpIdFieldNumber = 2;

		private int ipId_;

		public const int CntFieldNumber = 3;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryBattleTotalWinCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[56];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt.Descriptor;

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IpId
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
		public TaskCondition_GloryMemoryBattleTotalWinCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryBattleTotalWinCnt(TaskCondition_GloryMemoryBattleTotalWinCnt other)
			: this()
		{
			type_ = other.type_;
			ipId_ = other.ipId_;
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryBattleTotalWinCnt Clone()
		{
			return new TaskCondition_GloryMemoryBattleTotalWinCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Equals((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other as TaskCondition_GloryMemoryBattleTotalWinCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryBattleTotalWinCnt other)
		{
			int num = ((other != null) ? 5 : 9);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).Cnt) ? 8 : 7);
					break;
				case 6:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Type != ((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).Type) ? 4 : 3);
					break;
				case 5:
					num = ((other == this) ? 2 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId != ((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).IpId) ? 0 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId.GetHashCode();
					goto IL_0039;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt.GetHashCode();
					goto IL_00af;
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Type != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0119;
				case 5:
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00af;
				case 6:
					num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Type.GetHashCode();
					goto IL_0119;
				case 2:
					{
						if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0039;
					}
					IL_00af:
					num = 1;
					continue;
					IL_0119:
					num = 2;
					continue;
					IL_0039:
					num = 5;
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
						goto __obf_state_350_default;
			__obf_state_350_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_350_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId));
				goto IL_00af;
			__obf_state_350_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Type));
				goto IL_0152;
			__obf_state_350_3:
				if (_unknownFields != null)
				{
					goto __obf_state_350_7;
				}
				return;
			__obf_state_350_default:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Type != 0)
				{
					goto __obf_state_350_4;
				}
				goto IL_0152;
			__obf_state_350_5:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt != 0)
				{
					goto __obf_state_350_2;
				}
				goto IL_0047;
			__obf_state_350_1:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId != 0)
				{
					goto __obf_state_350_6;
				}
				goto IL_00af;
			__obf_state_350_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt));
					goto IL_0047;
				}
			IL_0152:
				goto __obf_state_350_1;
			IL_0047:
				goto __obf_state_350_3;
			IL_00af:
				goto __obf_state_350_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Type));
					goto IL_0059;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0087;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt));
					goto IL_0087;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId))));
					goto IL_0157;
				case 0:
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0157;
				default:
					{
						num2 = 0;
						if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Type != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0059;
					}
					IL_0157:
					num = 2;
					continue;
					IL_0059:
					num = 0;
					continue;
					IL_0087:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GloryMemoryBattleTotalWinCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_351_default;
			__obf_state_351_3:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).Cnt != 0)
				{
					goto __obf_state_351_2;
				}
				goto IL_0089;
			__obf_state_351_4:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).IpId != 0)
				{
					goto __obf_state_351_1;
				}
				goto IL_00ec;
			__obf_state_351_5:
				((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Type = (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).Type);
				goto IL_00c4;
			__obf_state_351_2:
				((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).Cnt);
				goto IL_0089;
			__obf_state_351_1:
				((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId = (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).IpId);
				goto IL_00ec;
			__obf_state_351_default:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).Type != 0)
				{
					goto __obf_state_351_5;
				}
				goto IL_00c4;
			__obf_state_351_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c4:
				goto __obf_state_351_4;
			IL_0089:
				goto __obf_state_351_0;
			IL_00ec:
				goto __obf_state_351_3;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						num = ((num2 == (uint)(24)) ? 3 : 6);
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 2);
						continue;
					case 7:
						((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)16) ? 5 : 7);
						continue;
					case 3:
						((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
