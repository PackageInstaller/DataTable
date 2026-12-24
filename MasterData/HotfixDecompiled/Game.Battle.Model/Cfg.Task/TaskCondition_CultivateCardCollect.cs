namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_CultivateCardCollect.Descriptor;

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
			return ((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Equals((Cfg.Task.TaskCondition_CultivateCardCollect)(other as TaskCondition_CultivateCardCollect));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateCardCollect other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Level != ((Cfg.Task.TaskCondition_CultivateCardCollect)(other)).Level) ? 5 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Rarity != ((Cfg.Task.TaskCondition_CultivateCardCollect)(other)).Rarity) ? 2 : 4);
					break;
				case 9:
					num = ((((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Cnt == ((Cfg.Task.TaskCondition_CultivateCardCollect)(other)).Cnt) ? 7 : 0);
					break;
				case 1:
					num = ((other != this) ? 9 : 8);
					break;
				case 6:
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
				case 7:
					num2 ^= ((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Rarity.GetHashCode();
					goto IL_0128;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 7;
						continue;
					}
					goto IL_0128;
				case 4:
					num2 ^= ((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Level.GetHashCode();
					goto IL_0082;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Cnt.GetHashCode();
					goto IL_00dd;
				case 0:
					if (((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0082;
				default:
					{
						num2 = 1;
						if (((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Cnt != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00dd;
					}
					IL_0128:
					num = 0;
					continue;
					IL_00dd:
					num = 6;
					continue;
					IL_0082:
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
						goto __obf_state_279_default;
			__obf_state_279_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Level));
				goto IL_00f3;
			__obf_state_279_0:
				if (((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Level != 0)
				{
					goto __obf_state_279_2;
				}
				goto IL_00f3;
			__obf_state_279_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Cnt));
				goto IL_0076;
			__obf_state_279_default:
				if (((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Cnt != 0)
				{
					goto __obf_state_279_6;
				}
				goto IL_0076;
			__obf_state_279_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_279_1:
				if (_unknownFields != null)
				{
					goto __obf_state_279_3;
				}
				return;
			__obf_state_279_4:
				if (((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_279_7;
				}
				goto IL_0140;
			__obf_state_279_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Rarity));
					goto IL_0140;
				}
			IL_0140:
				goto __obf_state_279_0;
			IL_00f3:
				goto __obf_state_279_1;
			IL_0076:
				goto __obf_state_279_4;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Rarity));
					goto IL_0138;
				case 2:
					if (((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_016c;
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Level))))));
					goto IL_016c;
				case 5:
					if (((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 3;
						continue;
					}
					goto IL_0138;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Cnt));
					goto IL_007c;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_007c;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0138:
					num = 2;
					continue;
					IL_007c:
					num = 5;
					continue;
					IL_016c:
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
						goto __obf_state_280_default;
			__obf_state_280_6:
				if (((Cfg.Task.TaskCondition_CultivateCardCollect)(other)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_280_4;
				}
				goto IL_0080;
			__obf_state_280_3:
				((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Cnt = (((Cfg.Task.TaskCondition_CultivateCardCollect)(other)).Cnt);
				goto IL_0078;
			__obf_state_280_default:
				if (((Cfg.Task.TaskCondition_CultivateCardCollect)(other)).Cnt != 0)
				{
					goto __obf_state_280_3;
				}
				goto IL_0078;
			__obf_state_280_5:
				if (((Cfg.Task.TaskCondition_CultivateCardCollect)(other)).Level != 0)
				{
					goto __obf_state_280_0;
				}
				goto IL_00a2;
			__obf_state_280_4:
				((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Rarity = (Cfg.Board.ERarityType)((int)((Cfg.Task.TaskCondition_CultivateCardCollect)(other)).Rarity);
				goto IL_0080;
			__obf_state_280_0:
				((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Level = (((Cfg.Task.TaskCondition_CultivateCardCollect)(other)).Level);
				goto IL_00a2;
			__obf_state_280_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a2:
				goto __obf_state_280_1;
			IL_0080:
				goto __obf_state_280_5;
			IL_0078:
				goto __obf_state_280_6;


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
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Rarity = (Cfg.Board.ERarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)(24)) ? 3 : 2);
						continue;
					case 2:
						((Cfg.Task.TaskCondition_CultivateCardCollect)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 6 : 7);
						continue;
					}
					break;
				}
			}
		}
	}
}
