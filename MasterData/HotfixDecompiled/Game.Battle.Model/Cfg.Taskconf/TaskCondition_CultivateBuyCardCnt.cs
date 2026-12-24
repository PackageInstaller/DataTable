namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CultivateBuyCardCnt : IMessage<TaskCondition_CultivateBuyCardCnt>, IMessage, IEquatable<TaskCondition_CultivateBuyCardCnt>, IDeepCloneable<TaskCondition_CultivateBuyCardCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateBuyCardCnt> _parser = new MessageParser<TaskCondition_CultivateBuyCardCnt>(() => new TaskCondition_CultivateBuyCardCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int RarityFieldNumber = 2;

		private global::Cfg.Board.ERarityType rarity_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateBuyCardCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt.Descriptor;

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
		public global::Cfg.Board.ERarityType Rarity
		{
			get
			{
				return rarity_;
			}
			set
			{
				rarity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateBuyCardCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateBuyCardCnt(TaskCondition_CultivateBuyCardCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			rarity_ = other.rarity_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateBuyCardCnt Clone()
		{
			return new TaskCondition_CultivateBuyCardCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(other as TaskCondition_CultivateBuyCardCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateBuyCardCnt other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Rarity != ((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(other)).Rarity) ? 6 : 3);
					break;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(other)).Cnt) ? 7 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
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
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Cnt.GetHashCode();
					goto IL_0097;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Rarity.GetHashCode();
					goto IL_00a2;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0097;
				case 2:
					{
						if (((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
						{
							num = 1;
							continue;
						}
						goto IL_00a2;
					}
					IL_00a2:
					num = 4;
					continue;
					IL_0097:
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
						goto __obf_state_77_default;
			__obf_state_77_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Rarity));
				goto IL_00b6;
			__obf_state_77_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Cnt));
				goto IL_00ab;
			__obf_state_77_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Cnt != 0)
				{
					goto __obf_state_77_4;
				}
				goto IL_00ab;
			__obf_state_77_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_77_2:
				if (((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_77_1;
				}
				goto IL_00b6;
			__obf_state_77_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_77_5;
					}
					return;
				}
			IL_00ab:
				goto __obf_state_77_2;
			IL_00b6:
				goto __obf_state_77_0;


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
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Rarity));
					goto IL_00d5;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Cnt))));
					goto IL_00ca;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00ca;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 1;
						continue;
					}
					goto IL_00d5;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_00d5:
					num = 0;
					continue;
					IL_00ca:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateBuyCardCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_78_default;
			__obf_state_78_2:
				((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Rarity = (Cfg.Board.ERarityType)((int)((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(other)).Rarity);
				goto IL_0047;
			__obf_state_78_4:
				((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(other)).Cnt);
				goto IL_0067;
			__obf_state_78_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(other)).Cnt != 0)
				{
					goto __obf_state_78_4;
				}
				goto IL_0067;
			__obf_state_78_3:
				if (((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(other)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_78_2;
				}
				goto IL_0047;
			__obf_state_78_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0047:
				goto __obf_state_78_1;
			IL_0067:
				goto __obf_state_78_3;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Rarity = (Cfg.Board.ERarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 3 : 2);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
