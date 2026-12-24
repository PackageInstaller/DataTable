namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(other as TaskCondition_GetVtuberFavorCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetVtuberFavorCnt other)
		{
			int num = ((other != null) ? 2 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel != ((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(other)).FavorLevel) ? 4 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(other)).Cnt) ? 6 : 1);
					break;
				case 3:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00e4;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel.GetHashCode()));
					goto IL_00d9;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Cnt.GetHashCode()));
					goto IL_00e4;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					{
						if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00d9;
					}
					IL_00e4:
					num = 0;
					continue;
					IL_00d9:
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
						goto __obf_state_73_default;
			__obf_state_73_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel));
				goto IL_00d7;
			__obf_state_73_default:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Cnt != 0)
				{
					goto __obf_state_73_2;
				}
				goto IL_00e2;
			__obf_state_73_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Cnt));
				goto IL_00e2;
			__obf_state_73_0:
				if (_unknownFields != null)
				{
					goto __obf_state_73_1;
				}
				return;
			__obf_state_73_5:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel != 0)
				{
					goto __obf_state_73_3;
				}
				goto IL_00d7;
			__obf_state_73_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00e2:
				goto __obf_state_73_5;
			IL_00d7:
				goto __obf_state_73_0;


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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Cnt));
					goto IL_00f2;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005f;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00f2;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel))));
						goto IL_005f;
					}
					IL_005f:
					num = 4;
					continue;
					IL_00f2:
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
						goto __obf_state_74_default;
			__obf_state_74_3:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(other)).FavorLevel != 0)
				{
					goto __obf_state_74_1;
				}
				goto IL_0027;
			__obf_state_74_4:
				((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(other)).Cnt);
				goto IL_005e;
			__obf_state_74_default:
				if (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(other)).Cnt != 0)
				{
					goto __obf_state_74_4;
				}
				goto IL_005e;
			__obf_state_74_1:
				((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel = (((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(other)).FavorLevel);
				goto IL_0027;
			__obf_state_74_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_74_2;
			IL_005e:
				goto __obf_state_74_3;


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
					case 5:
						num = ((num2 == (uint)16) ? 1 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)8) ? 4 : 5);
						continue;
					case 4:
						((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(this)).FavorLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
