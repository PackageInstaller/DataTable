namespace Cfg.Taskconf
{
	public sealed class TaskCondition_GloryMemoryMvpCnt : IMessage<TaskCondition_GloryMemoryMvpCnt>, IMessage, IEquatable<TaskCondition_GloryMemoryMvpCnt>, IDeepCloneable<TaskCondition_GloryMemoryMvpCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryMvpCnt> _parser = new MessageParser<TaskCondition_GloryMemoryMvpCnt>(() => new TaskCondition_GloryMemoryMvpCnt());

		private UnknownFieldSet _unknownFields;

		public const int DungeonTypeFieldNumber = 1;

		private int dungeonType_;

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		public const int IpIdFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int MvpCntFieldNumber = 4;

		private int mvpCnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryMvpCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[60];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_GloryMemoryMvpCnt.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonType
		{
			get
			{
				return dungeonType_;
			}
			set
			{
				dungeonType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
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
		public int MvpCnt
		{
			get
			{
				return mvpCnt_;
			}
			set
			{
				mvpCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryMvpCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryMvpCnt(TaskCondition_GloryMemoryMvpCnt other)
			: this()
		{
			dungeonType_ = other.dungeonType_;
			teamId_ = other.teamId_;
			ipId_ = other.ipId_;
			mvpCnt_ = other.mvpCnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryMvpCnt Clone()
		{
			return new TaskCondition_GloryMemoryMvpCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_GloryMemoryMvpCnt)(this)).Equals((TaskCondition_GloryMemoryMvpCnt)(other as TaskCondition_GloryMemoryMvpCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryMvpCnt other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((TaskCondition_GloryMemoryMvpCnt)(this)).MvpCnt == ((TaskCondition_GloryMemoryMvpCnt)(other)).MvpCnt) ? 11 : 6);
					break;
				case 10:
					return (byte)(0) != 0;
				case 2:
					num = ((((TaskCondition_GloryMemoryMvpCnt)(this)).IpId != ((TaskCondition_GloryMemoryMvpCnt)(other)).IpId) ? 10 : 0);
					break;
				case 9:
					num = ((((TaskCondition_GloryMemoryMvpCnt)(this)).DungeonType != ((TaskCondition_GloryMemoryMvpCnt)(other)).DungeonType) ? 8 : 4);
					break;
				case 4:
					num = ((((TaskCondition_GloryMemoryMvpCnt)(this)).TeamId != ((TaskCondition_GloryMemoryMvpCnt)(other)).TeamId) ? 1 : 2);
					break;
				case 3:
					num = ((other == this) ? 7 : 9);
					break;
				case 7:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 ^= ((TaskCondition_GloryMemoryMvpCnt)(this)).TeamId.GetHashCode();
					goto IL_00db;
				case 9:
					if (((TaskCondition_GloryMemoryMvpCnt)(this)).MvpCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a7;
				case 8:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_GloryMemoryMvpCnt)(this)).IpId.GetHashCode()));
					goto IL_00fc;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((TaskCondition_GloryMemoryMvpCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 8;
						continue;
					}
					goto IL_00fc;
				default:
					num2 = 1;
					if (((TaskCondition_GloryMemoryMvpCnt)(this)).DungeonType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00d0;
				case 6:
					num2 ^= ((TaskCondition_GloryMemoryMvpCnt)(this)).DungeonType.GetHashCode();
					goto IL_00d0;
				case 2:
					if (((TaskCondition_GloryMemoryMvpCnt)(this)).TeamId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00db;
				case 3:
					{
						num2 ^= ((TaskCondition_GloryMemoryMvpCnt)(this)).MvpCnt.GetHashCode();
						goto IL_00a7;
					}
					IL_00a7:
					num = 0;
					continue;
					IL_00d0:
					num = 2;
					continue;
					IL_00db:
					num = 7;
					continue;
					IL_00fc:
					num = 9;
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
						goto __obf_state_150_default;
			__obf_state_150_9:
				if (((TaskCondition_GloryMemoryMvpCnt)(this)).MvpCnt != 0)
				{
					goto __obf_state_150_1;
				}
				goto IL_006f;
			__obf_state_150_6:
				if (((TaskCondition_GloryMemoryMvpCnt)(this)).TeamId != 0)
				{
					goto __obf_state_150_8;
				}
				goto IL_00bc;
			__obf_state_150_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_GloryMemoryMvpCnt)(this)).MvpCnt));
				goto IL_006f;
			__obf_state_150_default:
				if (((TaskCondition_GloryMemoryMvpCnt)(this)).DungeonType != 0)
				{
					goto __obf_state_150_3;
				}
				goto IL_0067;
			__obf_state_150_7:
				if (((TaskCondition_GloryMemoryMvpCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_150_5;
				}
				goto IL_00f1;
			__obf_state_150_2:
				if (_unknownFields != null)
				{
					goto __obf_state_150_0;
				}
				return;
			__obf_state_150_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((TaskCondition_GloryMemoryMvpCnt)(this)).IpId));
				goto IL_00f1;
			__obf_state_150_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_GloryMemoryMvpCnt)(this)).TeamId));
				goto IL_00bc;
			__obf_state_150_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_150_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_GloryMemoryMvpCnt)(this)).DungeonType));
					goto IL_0067;
				}
			IL_006f:
				goto __obf_state_150_2;
			IL_00bc:
				goto __obf_state_150_7;
			IL_00f1:
				goto __obf_state_150_9;
			IL_0067:
				goto __obf_state_150_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((TaskCondition_GloryMemoryMvpCnt)(this)).MvpCnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006e;
				case 9:
					if (((TaskCondition_GloryMemoryMvpCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_009f;
				case 0:
					if (((TaskCondition_GloryMemoryMvpCnt)(this)).TeamId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0066;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((TaskCondition_GloryMemoryMvpCnt)(this)).IpId))));
					goto IL_009f;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_GloryMemoryMvpCnt)(this)).DungeonType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00aa;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_GloryMemoryMvpCnt)(this)).DungeonType))))));
					goto IL_00aa;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_GloryMemoryMvpCnt)(this)).MvpCnt))));
					goto IL_006e;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_GloryMemoryMvpCnt)(this)).TeamId));
						goto IL_0066;
					}
					IL_00aa:
					num = 0;
					continue;
					IL_006e:
					num = 7;
					continue;
					IL_0066:
					num = 9;
					continue;
					IL_009f:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GloryMemoryMvpCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_151_default;
			__obf_state_151_0:
				if (((TaskCondition_GloryMemoryMvpCnt)(other)).MvpCnt != 0)
				{
					goto __obf_state_151_7;
				}
				goto IL_00ff;
			__obf_state_151_3:
				if (((TaskCondition_GloryMemoryMvpCnt)(other)).TeamId != 0)
				{
					goto __obf_state_151_2;
				}
				goto IL_010f;
			__obf_state_151_7:
				((TaskCondition_GloryMemoryMvpCnt)(this)).MvpCnt = (((TaskCondition_GloryMemoryMvpCnt)(other)).MvpCnt);
				goto IL_00ff;
			__obf_state_151_2:
				((TaskCondition_GloryMemoryMvpCnt)(this)).TeamId = (((TaskCondition_GloryMemoryMvpCnt)(other)).TeamId);
				goto IL_010f;
			__obf_state_151_6:
				if (((TaskCondition_GloryMemoryMvpCnt)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_151_8;
				}
				goto IL_00ac;
			__obf_state_151_8:
				((TaskCondition_GloryMemoryMvpCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((TaskCondition_GloryMemoryMvpCnt)(other)).IpId);
				goto IL_00ac;
			__obf_state_151_default:
				if (((TaskCondition_GloryMemoryMvpCnt)(other)).DungeonType != 0)
				{
					goto __obf_state_151_4;
				}
				goto IL_003a;
			__obf_state_151_4:
				((TaskCondition_GloryMemoryMvpCnt)(this)).DungeonType = (((TaskCondition_GloryMemoryMvpCnt)(other)).DungeonType);
				goto IL_003a;
			__obf_state_151_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_010f:
				goto __obf_state_151_6;
			IL_003a:
				goto __obf_state_151_3;
			IL_00ac:
				goto __obf_state_151_0;
			IL_00ff:
				goto __obf_state_151_5;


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
					case 3:
						((TaskCondition_GloryMemoryMvpCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 9:
						num = ((num2 == (uint)(24)) ? 3 : 5);
						continue;
					case 4:
						num = ((num2 != (uint)8) ? 1 : 6);
						continue;
					case 10:
						((TaskCondition_GloryMemoryMvpCnt)(this)).MvpCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((TaskCondition_GloryMemoryMvpCnt)(this)).DungeonType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_016f;
						}
						num = 7;
						continue;
					case 5:
						if (num2 == (uint)32)
						{
							num = 10;
							continue;
						}
						goto IL_016f;
					default:
						num = ((num2 <= (uint)16) ? 4 : 9);
						continue;
					case 7:
						((TaskCondition_GloryMemoryMvpCnt)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_016f:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
