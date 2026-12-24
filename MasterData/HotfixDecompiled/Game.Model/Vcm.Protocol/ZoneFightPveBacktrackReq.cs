namespace Vcm.Protocol
{
	public sealed class ZoneFightPveBacktrackReq : IMessage<ZoneFightPveBacktrackReq>, IMessage, IEquatable<ZoneFightPveBacktrackReq>, IDeepCloneable<ZoneFightPveBacktrackReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPveBacktrackReq> _parser = new MessageParser<ZoneFightPveBacktrackReq>(() => new ZoneFightPveBacktrackReq());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int DungeonBattleIdFieldNumber = 2;

		private int dungeonBattleId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveBacktrackReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveBacktrackReq.Descriptor;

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
		public int DungeonBattleId
		{
			get
			{
				return dungeonBattleId_;
			}
			set
			{
				dungeonBattleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveBacktrackReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveBacktrackReq(ZoneFightPveBacktrackReq other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			dungeonBattleId_ = other.dungeonBattleId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFightPveBacktrackReq Clone()
		{
			return new ZoneFightPveBacktrackReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveBacktrackReq)(this)).Equals((ZoneFightPveBacktrackReq)(other as ZoneFightPveBacktrackReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveBacktrackReq other)
		{
			int num = ((other != null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneFightPveBacktrackReq)(this)).DungeonId != ((ZoneFightPveBacktrackReq)(other)).DungeonId) ? 6 : 0);
					break;
				case 7:
					num = ((other != this) ? 1 : 5);
					break;
				case 0:
					num = ((((ZoneFightPveBacktrackReq)(this)).DungeonBattleId == ((ZoneFightPveBacktrackReq)(other)).DungeonBattleId) ? 3 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneFightPveBacktrackReq)(this)).DungeonId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b8;
				case 1:
					num2 ^= ((ZoneFightPveBacktrackReq)(this)).DungeonBattleId.GetHashCode();
					goto IL_007e;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (((ZoneFightPveBacktrackReq)(this)).DungeonBattleId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007e;
				case 3:
					{
						num2 ^= ((ZoneFightPveBacktrackReq)(this)).DungeonId.GetHashCode();
						goto IL_00b8;
					}
					IL_00b8:
					num = 5;
					continue;
					IL_007e:
					num = 4;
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
						goto __obf_state_1053_default;
			__obf_state_1053_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveBacktrackReq)(this)).DungeonBattleId));
				goto IL_00c0;
			__obf_state_1053_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1053_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1053_2;
				}
				return;
			__obf_state_1053_default:
				if (((ZoneFightPveBacktrackReq)(this)).DungeonId != 0)
				{
					goto __obf_state_1053_4;
				}
				goto IL_0076;
			__obf_state_1053_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveBacktrackReq)(this)).DungeonId));
				goto IL_0076;
			__obf_state_1053_5:
				{
					if (((ZoneFightPveBacktrackReq)(this)).DungeonBattleId != 0)
					{
						goto __obf_state_1053_1;
					}
					goto IL_00c0;
				}
			IL_0076:
				goto __obf_state_1053_5;
			IL_00c0:
				goto __obf_state_1053_3;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveBacktrackReq)(this)).DungeonId));
					goto IL_003e;
				case 0:
					if (((ZoneFightPveBacktrackReq)(this)).DungeonBattleId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00f3;
				default:
					num2 = 0;
					if (((ZoneFightPveBacktrackReq)(this)).DungeonId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_003e;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneFightPveBacktrackReq)(this)).DungeonBattleId))))));
					goto IL_00f3;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_003e:
					num = 0;
					continue;
					IL_00f3:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveBacktrackReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1054_default;
			__obf_state_1054_3:
				((ZoneFightPveBacktrackReq)(this)).DungeonId = (((ZoneFightPveBacktrackReq)(other)).DungeonId);
				goto IL_003f;
			__obf_state_1054_0:
				((ZoneFightPveBacktrackReq)(this)).DungeonBattleId = (((ZoneFightPveBacktrackReq)(other)).DungeonBattleId);
				goto IL_0087;
			__obf_state_1054_1:
				if (((ZoneFightPveBacktrackReq)(other)).DungeonBattleId != 0)
				{
					goto __obf_state_1054_0;
				}
				goto IL_0087;
			__obf_state_1054_default:
				if (((ZoneFightPveBacktrackReq)(other)).DungeonId != 0)
				{
					goto __obf_state_1054_3;
				}
				goto IL_003f;
			__obf_state_1054_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003f:
				goto __obf_state_1054_1;
			IL_0087:
				goto __obf_state_1054_4;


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
					case 2:
						((ZoneFightPveBacktrackReq)(this)).DungeonBattleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ZoneFightPveBacktrackReq)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 5);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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
