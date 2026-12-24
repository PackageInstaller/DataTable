namespace Cfg.Logiccondition
{
	public sealed class ConditionBattleResult : IMessage<ConditionBattleResult>, IMessage, IEquatable<ConditionBattleResult>, IDeepCloneable<ConditionBattleResult>, IBufferMessage
	{
		private static readonly MessageParser<ConditionBattleResult> _parser = new MessageParser<ConditionBattleResult>(() => new ConditionBattleResult());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int CompareFieldNumber = 2;

		private int compare_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionBattleResult> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionBattleResult.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Compare
		{
			get
			{
				return compare_;
			}
			set
			{
				compare_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionBattleResult()
		{
		}

		[DebuggerNonUserCode]
		public ConditionBattleResult(ConditionBattleResult other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			compare_ = other.compare_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionBattleResult Clone()
		{
			return new ConditionBattleResult(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionBattleResult)(this)).Equals((Cfg.Logiccondition.ConditionBattleResult)(other as ConditionBattleResult));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionBattleResult other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 0 : 7);
					break;
				case 2:
					num = ((((Cfg.Logiccondition.ConditionBattleResult)(this)).Compare == ((Cfg.Logiccondition.ConditionBattleResult)(other)).Compare) ? 6 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Logiccondition.ConditionBattleResult)(this)).DungeonId == ((Cfg.Logiccondition.ConditionBattleResult)(other)).DungeonId) ? 2 : 4);
					break;
				case 6:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Logiccondition.ConditionBattleResult)(this)).DungeonId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00bd;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Logiccondition.ConditionBattleResult)(this)).Compare.GetHashCode();
					goto IL_0055;
				case 0:
					if (((Cfg.Logiccondition.ConditionBattleResult)(this)).Compare != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0055;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					{
						num2 ^= ((Cfg.Logiccondition.ConditionBattleResult)(this)).DungeonId.GetHashCode();
						goto IL_00bd;
					}
					IL_0055:
					num = 2;
					continue;
					IL_00bd:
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
						goto __obf_state_732_default;
			__obf_state_732_0:
				if (((Cfg.Logiccondition.ConditionBattleResult)(this)).Compare != 0)
				{
					goto __obf_state_732_1;
				}
				goto IL_0073;
			__obf_state_732_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_732_3:
				if (_unknownFields != null)
				{
					goto __obf_state_732_2;
				}
				return;
			__obf_state_732_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionBattleResult)(this)).DungeonId));
				goto IL_0038;
			__obf_state_732_default:
				if (((Cfg.Logiccondition.ConditionBattleResult)(this)).DungeonId != 0)
				{
					goto __obf_state_732_4;
				}
				goto IL_0038;
			__obf_state_732_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionBattleResult)(this)).Compare));
					goto IL_0073;
				}
			IL_0038:
				goto __obf_state_732_0;
			IL_0073:
				goto __obf_state_732_3;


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
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionBattleResult)(this)).DungeonId))))));
					goto IL_009b;
				case 0:
					if (((Cfg.Logiccondition.ConditionBattleResult)(this)).Compare != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0039;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionBattleResult)(this)).DungeonId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009b;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionBattleResult)(this)).Compare));
						goto IL_0039;
					}
					IL_009b:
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
		public void MergeFrom(ConditionBattleResult other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_733_default;
			__obf_state_733_4:
				((Cfg.Logiccondition.ConditionBattleResult)(this)).Compare = (((Cfg.Logiccondition.ConditionBattleResult)(other)).Compare);
				goto IL_003c;
			__obf_state_733_0:
				if (((Cfg.Logiccondition.ConditionBattleResult)(other)).Compare != 0)
				{
					goto __obf_state_733_4;
				}
				goto IL_003c;
			__obf_state_733_default:
				if (((Cfg.Logiccondition.ConditionBattleResult)(other)).DungeonId != 0)
				{
					goto __obf_state_733_2;
				}
				goto IL_0044;
			__obf_state_733_2:
				((Cfg.Logiccondition.ConditionBattleResult)(this)).DungeonId = (((Cfg.Logiccondition.ConditionBattleResult)(other)).DungeonId);
				goto IL_0044;
			__obf_state_733_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_733_0;
			IL_003c:
				goto __obf_state_733_3;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 3:
						((Cfg.Logiccondition.ConditionBattleResult)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Logiccondition.ConditionBattleResult)(this)).Compare = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 1:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
