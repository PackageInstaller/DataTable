namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CompletePvpArenaTimes : IMessage<TaskCondition_CompletePvpArenaTimes>, IMessage, IEquatable<TaskCondition_CompletePvpArenaTimes>, IDeepCloneable<TaskCondition_CompletePvpArenaTimes>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CompletePvpArenaTimes> _parser = new MessageParser<TaskCondition_CompletePvpArenaTimes>(() => new TaskCondition_CompletePvpArenaTimes());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int WinTimesFieldNumber = 2;

		private int winTimes_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CompletePvpArenaTimes> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((1531728474), (-1531728361))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CompletePvpArenaTimes.Descriptor;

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
		public int WinTimes
		{
			get
			{
				return winTimes_;
			}
			set
			{
				winTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompletePvpArenaTimes()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompletePvpArenaTimes(TaskCondition_CompletePvpArenaTimes other)
			: this()
		{
			cnt_ = other.cnt_;
			winTimes_ = other.winTimes_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompletePvpArenaTimes Clone()
		{
			return new TaskCondition_CompletePvpArenaTimes(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CompletePvpArenaTimes)(this)).Equals((TaskCondition_CompletePvpArenaTimes)(other as TaskCondition_CompletePvpArenaTimes));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CompletePvpArenaTimes other)
		{
			int num = ((other != null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 4 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((((TaskCondition_CompletePvpArenaTimes)(this)).WinTimes == ((TaskCondition_CompletePvpArenaTimes)(other)).WinTimes) ? 1 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((TaskCondition_CompletePvpArenaTimes)(this)).Cnt != ((TaskCondition_CompletePvpArenaTimes)(other)).Cnt) ? 5 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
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
				case 4:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_CompletePvpArenaTimes)(this)).Cnt.GetHashCode()));
					goto IL_0047;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((TaskCondition_CompletePvpArenaTimes)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0047;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((TaskCondition_CompletePvpArenaTimes)(this)).WinTimes != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0087;
				case 5:
					{
						num2 ^= ((TaskCondition_CompletePvpArenaTimes)(this)).WinTimes.GetHashCode();
						goto IL_0087;
					}
					IL_0047:
					num = 3;
					continue;
					IL_0087:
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
						goto __obf_state_250_default;
			__obf_state_250_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompletePvpArenaTimes)(this)).Cnt));
				goto IL_004e;
			__obf_state_250_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_250_3:
				if (((TaskCondition_CompletePvpArenaTimes)(this)).WinTimes != 0)
				{
					goto __obf_state_250_0;
				}
				goto IL_005e;
			__obf_state_250_default:
				if (((TaskCondition_CompletePvpArenaTimes)(this)).Cnt != 0)
				{
					goto __obf_state_250_5;
				}
				goto IL_004e;
			__obf_state_250_4:
				if (_unknownFields != null)
				{
					goto __obf_state_250_2;
				}
				return;
			__obf_state_250_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompletePvpArenaTimes)(this)).WinTimes));
					goto IL_005e;
				}
			IL_004e:
				goto __obf_state_250_3;
			IL_005e:
				goto __obf_state_250_4;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompletePvpArenaTimes)(this)).WinTimes));
					goto IL_009e;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((TaskCondition_CompletePvpArenaTimes)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e4;
				case 3:
					if (((TaskCondition_CompletePvpArenaTimes)(this)).WinTimes != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009e;
				case 4:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_CompletePvpArenaTimes)(this)).Cnt))));
						goto IL_00e4;
					}
					IL_009e:
					num = 0;
					continue;
					IL_00e4:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CompletePvpArenaTimes other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_251_default;
			__obf_state_251_2:
				if (((TaskCondition_CompletePvpArenaTimes)(other)).WinTimes != 0)
				{
					goto __obf_state_251_0;
				}
				goto IL_0068;
			__obf_state_251_3:
				((TaskCondition_CompletePvpArenaTimes)(this)).Cnt = (((TaskCondition_CompletePvpArenaTimes)(other)).Cnt);
				goto IL_0024;
			__obf_state_251_default:
				if (((TaskCondition_CompletePvpArenaTimes)(other)).Cnt != 0)
				{
					goto __obf_state_251_3;
				}
				goto IL_0024;
			__obf_state_251_0:
				((TaskCondition_CompletePvpArenaTimes)(this)).WinTimes = (((TaskCondition_CompletePvpArenaTimes)(other)).WinTimes);
				goto IL_0068;
			__obf_state_251_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_251_1;
			IL_0024:
				goto __obf_state_251_2;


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
						num = ((num2 != (uint)8) ? 4 : 0);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 2);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						((TaskCondition_CompletePvpArenaTimes)(this)).WinTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((TaskCondition_CompletePvpArenaTimes)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
