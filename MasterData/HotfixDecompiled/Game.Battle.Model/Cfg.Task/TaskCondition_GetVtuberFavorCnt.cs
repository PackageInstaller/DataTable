namespace Cfg.Task
{
	public sealed class TaskCondition_GetVtuberFavorCnt : IMessage<TaskCondition_GetVtuberFavorCnt>, IMessage, IEquatable<TaskCondition_GetVtuberFavorCnt>, IDeepCloneable<TaskCondition_GetVtuberFavorCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GetVtuberFavorCnt> _parser = new MessageParser<TaskCondition_GetVtuberFavorCnt>(() => new TaskCondition_GetVtuberFavorCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int FavorLevelFieldNumber = 2;

		private int favorLevel_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GetVtuberFavorCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GetVtuberFavorCnt.Descriptor;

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
		public int FavorLevel
		{
			get
			{
				return favorLevel_;
			}
			set
			{
				favorLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberFavorCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberFavorCnt(TaskCondition_GetVtuberFavorCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			favorLevel_ = other.favorLevel_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberFavorCnt Clone()
		{
			return new TaskCondition_GetVtuberFavorCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Equals((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(other as TaskCondition_GetVtuberFavorCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetVtuberFavorCnt other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Cnt != ((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(other)).Cnt) ? 4 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				case 1:
					num = ((((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel == ((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(other)).FavorLevel) ? 6 : 7);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00e0;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel.GetHashCode()));
					goto IL_0026;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 1:
					{
						num2 ^= ((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Cnt.GetHashCode();
						goto IL_00e0;
					}
					IL_00e0:
					num = 5;
					continue;
					IL_0026:
					num = 0;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel));
					goto IL_002e;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				default:
					if (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Cnt));
					break;
				case 1:
					{
						if (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel != 0)
						{
							num = 4;
							continue;
						}
						goto IL_002e;
					}
					IL_002e:
					num = 3;
					continue;
				}
				num = 1;
			}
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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006a;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0062;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel));
					goto IL_006a;
				case 1:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Cnt));
						goto IL_0062;
					}
					IL_0062:
					num = 4;
					continue;
					IL_006a:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GetVtuberFavorCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_281_default;
			__obf_state_281_default:
				if (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(other)).Cnt != 0)
				{
					goto __obf_state_281_2;
				}
				goto IL_003a;
			__obf_state_281_4:
				((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel = (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(other)).FavorLevel);
				goto IL_0051;
			__obf_state_281_1:
				if (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(other)).FavorLevel != 0)
				{
					goto __obf_state_281_4;
				}
				goto IL_0051;
			__obf_state_281_2:
				((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(other)).Cnt);
				goto IL_003a;
			__obf_state_281_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003a:
				goto __obf_state_281_1;
			IL_0051:
				goto __obf_state_281_0;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 5:
						((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)16) ? 3 : 0);
						continue;
					case 3:
						((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
