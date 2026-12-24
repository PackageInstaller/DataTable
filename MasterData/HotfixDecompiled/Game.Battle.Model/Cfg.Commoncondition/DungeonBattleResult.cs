namespace Cfg.Commoncondition
{
	public sealed class DungeonBattleResult : IMessage<DungeonBattleResult>, IMessage, IEquatable<DungeonBattleResult>, IDeepCloneable<DungeonBattleResult>, IBufferMessage
	{
		private static readonly MessageParser<DungeonBattleResult> _parser = new MessageParser<DungeonBattleResult>(() => new DungeonBattleResult());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIDFieldNumber = 1;

		private int dungeonID_;

		public const int BattleResultFieldNumber = 2;

		private int battleResult_;

		[DebuggerNonUserCode]
		public static MessageParser<DungeonBattleResult> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((1442610990), (-1442610921))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.DungeonBattleResult.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonID
		{
			get
			{
				return dungeonID_;
			}
			set
			{
				dungeonID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleResult
		{
			get
			{
				return battleResult_;
			}
			set
			{
				battleResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DungeonBattleResult()
		{
		}

		[DebuggerNonUserCode]
		public DungeonBattleResult(DungeonBattleResult other)
			: this()
		{
			dungeonID_ = other.dungeonID_;
			battleResult_ = other.battleResult_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DungeonBattleResult Clone()
		{
			return new DungeonBattleResult(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.DungeonBattleResult)(this)).Equals((Cfg.Commoncondition.DungeonBattleResult)(other as DungeonBattleResult));
		}

		[DebuggerNonUserCode]
		public bool Equals(DungeonBattleResult other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.DungeonBattleResult)(this)).DungeonID != ((Cfg.Commoncondition.DungeonBattleResult)(other)).DungeonID) ? 3 : 0);
					break;
				case 2:
					num = ((other == this) ? 6 : 7);
					break;
				case 0:
					num = ((((Cfg.Commoncondition.DungeonBattleResult)(this)).BattleResult != ((Cfg.Commoncondition.DungeonBattleResult)(other)).BattleResult) ? 1 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 4:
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
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.DungeonBattleResult)(this)).DungeonID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Commoncondition.DungeonBattleResult)(this)).DungeonID.GetHashCode();
					goto IL_0026;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (((Cfg.Commoncondition.DungeonBattleResult)(this)).BattleResult != 0)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 3:
					{
						num2 ^= ((Cfg.Commoncondition.DungeonBattleResult)(this)).BattleResult.GetHashCode();
						goto IL_002e;
					}
					IL_002e:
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
						goto __obf_state_1293_default;
			__obf_state_1293_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.DungeonBattleResult)(this)).DungeonID));
				goto IL_00eb;
			__obf_state_1293_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1293_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1293_4;
				}
				return;
			__obf_state_1293_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.DungeonBattleResult)(this)).BattleResult));
				goto IL_00d1;
			__obf_state_1293_0:
				if (((Cfg.Commoncondition.DungeonBattleResult)(this)).BattleResult != 0)
				{
					goto __obf_state_1293_3;
				}
				goto IL_00d1;
			__obf_state_1293_default:
				{
					if (((Cfg.Commoncondition.DungeonBattleResult)(this)).DungeonID != 0)
					{
						goto __obf_state_1293_1;
					}
					goto IL_00eb;
				}
			IL_00d1:
				goto __obf_state_1293_5;
			IL_00eb:
				goto __obf_state_1293_0;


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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.DungeonBattleResult)(this)).BattleResult))));
					goto IL_0100;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.DungeonBattleResult)(this)).DungeonID))));
					goto IL_0116;
				case 0:
					if (((Cfg.Commoncondition.DungeonBattleResult)(this)).BattleResult != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0100;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.DungeonBattleResult)(this)).DungeonID != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0116;
					}
					IL_0100:
					num = 2;
					continue;
					IL_0116:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DungeonBattleResult other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1294_default;
			__obf_state_1294_1:
				if (((Cfg.Commoncondition.DungeonBattleResult)(other)).BattleResult != 0)
				{
					goto __obf_state_1294_3;
				}
				goto IL_0098;
			__obf_state_1294_3:
				((Cfg.Commoncondition.DungeonBattleResult)(this)).BattleResult = (((Cfg.Commoncondition.DungeonBattleResult)(other)).BattleResult);
				goto IL_0098;
			__obf_state_1294_4:
				((Cfg.Commoncondition.DungeonBattleResult)(this)).DungeonID = (((Cfg.Commoncondition.DungeonBattleResult)(other)).DungeonID);
				goto IL_0033;
			__obf_state_1294_default:
				if (((Cfg.Commoncondition.DungeonBattleResult)(other)).DungeonID != 0)
				{
					goto __obf_state_1294_4;
				}
				goto IL_0033;
			__obf_state_1294_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_1294_0;
			IL_0033:
				goto __obf_state_1294_1;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Commoncondition.DungeonBattleResult)(this)).BattleResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Commoncondition.DungeonBattleResult)(this)).DungeonID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
