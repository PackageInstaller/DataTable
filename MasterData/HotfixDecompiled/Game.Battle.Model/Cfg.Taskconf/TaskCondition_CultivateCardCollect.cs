namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CultivateCardCollect : IMessage<TaskCondition_CultivateCardCollect>, IMessage, IEquatable<TaskCondition_CultivateCardCollect>, IDeepCloneable<TaskCondition_CultivateCardCollect>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateCardCollect> _parser = new MessageParser<TaskCondition_CultivateCardCollect>(() => new TaskCondition_CultivateCardCollect());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int RarityFieldNumber = 2;

		private global::Cfg.Board.ERarityType rarity_;

		public const int LevelFieldNumber = 3;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateCardCollect> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_CultivateCardCollect.Descriptor;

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
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateCardCollect()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateCardCollect(TaskCondition_CultivateCardCollect other)
			: this()
		{
			cnt_ = other.cnt_;
			rarity_ = other.rarity_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateCardCollect Clone()
		{
			return new TaskCondition_CultivateCardCollect(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Equals((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other as TaskCondition_CultivateCardCollect));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateCardCollect other)
		{
			int num = ((other == null) ? 7 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Level == ((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other)).Level) ? 1 : 5);
					break;
				case 3:
					num = ((other != this) ? 8 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Rarity != ((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other)).Rarity) ? 2 : 6);
					break;
				case 8:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other)).Cnt) ? 9 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 1:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Cnt.GetHashCode();
					goto IL_0124;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Level.GetHashCode()));
					goto IL_005d;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Rarity.GetHashCode()));
					goto IL_0039;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_005d;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0124;
				case 0:
					{
						if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
						{
							num = 7;
							continue;
						}
						goto IL_0039;
					}
					IL_005d:
					num = 4;
					continue;
					IL_0124:
					num = 0;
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
						goto __obf_state_71_default;
			__obf_state_71_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Level));
				goto IL_009e;
			__obf_state_71_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Rarity));
				goto IL_0031;
			__obf_state_71_1:
				if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_71_7;
				}
				goto IL_0031;
			__obf_state_71_0:
				if (_unknownFields != null)
				{
					goto __obf_state_71_3;
				}
				return;
			__obf_state_71_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_71_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Cnt != 0)
				{
					goto __obf_state_71_2;
				}
				goto IL_012e;
			__obf_state_71_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Cnt));
				goto IL_012e;
			__obf_state_71_5:
				{
					if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Level != 0)
					{
						goto __obf_state_71_4;
					}
					goto IL_009e;
				}
			IL_0031:
				goto __obf_state_71_5;
			IL_012e:
				goto __obf_state_71_1;
			IL_009e:
				goto __obf_state_71_0;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Rarity))));
					goto IL_00f0;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Level))));
					goto IL_00e5;
				case 6:
					if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 3;
						continue;
					}
					goto IL_00f0;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0181;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Cnt))))));
					goto IL_0181;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e5;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00f0:
					num = 5;
					continue;
					IL_0181:
					num = 6;
					continue;
					IL_00e5:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateCardCollect other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_72_default;
			__obf_state_72_0:
				((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Rarity = (Cfg.Board.ERarityType)((int)((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other)).Rarity);
				goto IL_00a8;
			__obf_state_72_3:
				if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_72_0;
				}
				goto IL_00a8;
			__obf_state_72_6:
				((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other)).Cnt);
				goto IL_004a;
			__obf_state_72_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other)).Cnt != 0)
				{
					goto __obf_state_72_6;
				}
				goto IL_004a;
			__obf_state_72_5:
				((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Level = (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other)).Level);
				goto IL_0052;
			__obf_state_72_1:
				if (((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(other)).Level != 0)
				{
					goto __obf_state_72_5;
				}
				goto IL_0052;
			__obf_state_72_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a8:
				goto __obf_state_72_1;
			IL_0052:
				goto __obf_state_72_4;
			IL_004a:
				goto __obf_state_72_3;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 6:
						((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)16) ? 0 : 1);
						continue;
					default:
						num = ((num2 != (uint)8) ? 7 : 6);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(this)).Rarity = (Cfg.Board.ERarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)(24)) ? 4 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
