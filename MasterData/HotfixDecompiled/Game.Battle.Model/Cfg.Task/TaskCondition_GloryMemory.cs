namespace Cfg.Task
{
	public sealed class TaskCondition_GloryMemory : IMessage<TaskCondition_GloryMemory>, IMessage, IEquatable<TaskCondition_GloryMemory>, IDeepCloneable<TaskCondition_GloryMemory>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemory> _parser = new MessageParser<TaskCondition_GloryMemory>(() => new TaskCondition_GloryMemory());

		private UnknownFieldSet _unknownFields;

		public const int DungeonTypeFieldNumber = 1;

		private int dungeonType_;

		public const int IpIdFieldNumber = 2;

		private int ipId_;

		public const int MvpCntFieldNumber = 3;

		private int mvpCnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[60];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_GloryMemory.Descriptor;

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
		public TaskCondition_GloryMemory()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemory(TaskCondition_GloryMemory other)
			: this()
		{
			dungeonType_ = other.dungeonType_;
			ipId_ = other.ipId_;
			mvpCnt_ = other.mvpCnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemory Clone()
		{
			return new TaskCondition_GloryMemory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_GloryMemory)(this)).Equals((TaskCondition_GloryMemory)(other as TaskCondition_GloryMemory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemory other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((TaskCondition_GloryMemory)(this)).IpId == ((TaskCondition_GloryMemory)(other)).IpId) ? 4 : 2);
					break;
				case 4:
					num = ((((TaskCondition_GloryMemory)(this)).MvpCnt != ((TaskCondition_GloryMemory)(other)).MvpCnt) ? 6 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((TaskCondition_GloryMemory)(this)).DungeonType == ((TaskCondition_GloryMemory)(other)).DungeonType) ? 3 : 8);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other != this) ? 5 : 9);
					break;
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
				case 1:
					if (((TaskCondition_GloryMemory)(this)).MvpCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bc;
				case 6:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_GloryMemory)(this)).DungeonType.GetHashCode()));
					goto IL_00c7;
				case 4:
					num2 ^= ((TaskCondition_GloryMemory)(this)).IpId.GetHashCode();
					goto IL_0081;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_GloryMemory)(this)).MvpCnt.GetHashCode()));
					goto IL_00bc;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((TaskCondition_GloryMemory)(this)).IpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0081;
				default:
					{
						num2 = 1;
						if (((TaskCondition_GloryMemory)(this)).DungeonType != 0)
						{
							num = 6;
							continue;
						}
						goto IL_00c7;
					}
					IL_00c7:
					num = 2;
					continue;
					IL_00bc:
					num = 5;
					continue;
					IL_0081:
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
						goto __obf_state_358_default;
			__obf_state_358_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_GloryMemory)(this)).DungeonType));
				goto IL_0112;
			__obf_state_358_2:
				if (((TaskCondition_GloryMemory)(this)).IpId != 0)
				{
					goto __obf_state_358_6;
				}
				goto IL_0107;
			__obf_state_358_0:
				if (((TaskCondition_GloryMemory)(this)).MvpCnt != 0)
				{
					goto __obf_state_358_4;
				}
				goto IL_013d;
			__obf_state_358_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_GloryMemory)(this)).IpId));
				goto IL_0107;
			__obf_state_358_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_GloryMemory)(this)).MvpCnt));
				goto IL_013d;
			__obf_state_358_1:
				if (_unknownFields != null)
				{
					goto __obf_state_358_3;
				}
				return;
			__obf_state_358_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_358_default:
				{
					if (((TaskCondition_GloryMemory)(this)).DungeonType != 0)
					{
						goto __obf_state_358_5;
					}
					goto IL_0112;
				}
			IL_0112:
				goto __obf_state_358_2;
			IL_0107:
				goto __obf_state_358_0;
			IL_013d:
				goto __obf_state_358_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					if (((TaskCondition_GloryMemory)(this)).MvpCnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00f7;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_GloryMemory)(this)).DungeonType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0091;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_GloryMemory)(this)).DungeonType))));
					goto IL_0091;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_GloryMemory)(this)).MvpCnt));
					goto IL_00f7;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_GloryMemory)(this)).IpId))));
					goto IL_00a7;
				case 6:
					{
						if (((TaskCondition_GloryMemory)(this)).IpId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00a7;
					}
					IL_00f7:
					num = 2;
					continue;
					IL_00a7:
					num = 7;
					continue;
					IL_0091:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GloryMemory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_359_default;
			__obf_state_359_2:
				if (((TaskCondition_GloryMemory)(other)).IpId != 0)
				{
					goto __obf_state_359_5;
				}
				goto IL_00e3;
			__obf_state_359_6:
				((TaskCondition_GloryMemory)(this)).MvpCnt = (((TaskCondition_GloryMemory)(other)).MvpCnt);
				goto IL_0089;
			__obf_state_359_default:
				if (((TaskCondition_GloryMemory)(other)).DungeonType != 0)
				{
					goto __obf_state_359_1;
				}
				goto IL_0051;
			__obf_state_359_1:
				((TaskCondition_GloryMemory)(this)).DungeonType = (((TaskCondition_GloryMemory)(other)).DungeonType);
				goto IL_0051;
			__obf_state_359_5:
				((TaskCondition_GloryMemory)(this)).IpId = (((TaskCondition_GloryMemory)(other)).IpId);
				goto IL_00e3;
			__obf_state_359_4:
				if (((TaskCondition_GloryMemory)(other)).MvpCnt != 0)
				{
					goto __obf_state_359_6;
				}
				goto IL_0089;
			__obf_state_359_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e3:
				goto __obf_state_359_4;
			IL_0051:
				goto __obf_state_359_2;
			IL_0089:
				goto __obf_state_359_0;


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
					case 4:
						num = ((num2 != (uint)(24)) ? 1 : 0);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 2:
						((TaskCondition_GloryMemory)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((TaskCondition_GloryMemory)(this)).MvpCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((TaskCondition_GloryMemory)(this)).DungeonType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 4 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
