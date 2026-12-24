namespace Vcm.Protocol
{
	public sealed class PlayerCultivateChessCardSimpleInfoMsg : IMessage<PlayerCultivateChessCardSimpleInfoMsg>, IMessage, IEquatable<PlayerCultivateChessCardSimpleInfoMsg>, IDeepCloneable<PlayerCultivateChessCardSimpleInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateChessCardSimpleInfoMsg> _parser = new MessageParser<PlayerCultivateChessCardSimpleInfoMsg>(() => new PlayerCultivateChessCardSimpleInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int RarityFieldNumber = 3;

		private int rarity_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateChessCardSimpleInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((1804370304), (-1804370233))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateChessCardSimpleInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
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
		public int Rarity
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
		public PlayerCultivateChessCardSimpleInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCultivateChessCardSimpleInfoMsg(PlayerCultivateChessCardSimpleInfoMsg other)
			: this()
		{
			id_ = other.id_;
			level_ = other.level_;
			rarity_ = other.rarity_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerCultivateChessCardSimpleInfoMsg Clone()
		{
			return new PlayerCultivateChessCardSimpleInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateChessCardSimpleInfoMsg)(this)).Equals((PlayerCultivateChessCardSimpleInfoMsg)(other as PlayerCultivateChessCardSimpleInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateChessCardSimpleInfoMsg other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((PlayerCultivateChessCardSimpleInfoMsg)(this)).Rarity == ((PlayerCultivateChessCardSimpleInfoMsg)(other)).Rarity) ? 2 : 8);
					break;
				case 0:
					num = ((((PlayerCultivateChessCardSimpleInfoMsg)(this)).Id != ((PlayerCultivateChessCardSimpleInfoMsg)(other)).Id) ? 7 : 4);
					break;
				case 5:
					num = ((other == this) ? 6 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 4:
					num = ((((PlayerCultivateChessCardSimpleInfoMsg)(this)).Level == ((PlayerCultivateChessCardSimpleInfoMsg)(other)).Level) ? 3 : 9);
					break;
				case 9:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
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
					num2 = 1;
					if (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Id != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00de;
				case 0:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Rarity.GetHashCode()));
					goto IL_0137;
				case 5:
					if (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009a;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Level.GetHashCode()));
					goto IL_009a;
				case 1:
					if (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Rarity != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0137;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					{
						num2 ^= ((PlayerCultivateChessCardSimpleInfoMsg)(this)).Id.GetHashCode();
						goto IL_00de;
					}
					IL_0137:
					num = 6;
					continue;
					IL_00de:
					num = 5;
					continue;
					IL_009a:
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
						goto __obf_state_154_default;
			__obf_state_154_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_154_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateChessCardSimpleInfoMsg)(this)).Level));
				goto IL_0133;
			__obf_state_154_2:
				if (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Level != 0)
				{
					goto __obf_state_154_3;
				}
				goto IL_0133;
			__obf_state_154_4:
				if (_unknownFields != null)
				{
					goto __obf_state_154_7;
				}
				return;
			__obf_state_154_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateChessCardSimpleInfoMsg)(this)).Rarity));
				goto IL_0158;
			__obf_state_154_default:
				if (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Id != 0)
				{
					goto __obf_state_154_1;
				}
				goto IL_013e;
			__obf_state_154_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateChessCardSimpleInfoMsg)(this)).Id));
				goto IL_013e;
			__obf_state_154_6:
				{
					if (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Rarity != 0)
					{
						goto __obf_state_154_0;
					}
					goto IL_0158;
				}
			IL_013e:
				goto __obf_state_154_2;
			IL_0158:
				goto __obf_state_154_4;
			IL_0133:
				goto __obf_state_154_6;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0046;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateChessCardSimpleInfoMsg)(this)).Id))))));
					goto IL_0046;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateChessCardSimpleInfoMsg)(this)).Rarity))));
					goto IL_00ef;
				case 2:
					if (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Level != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0138;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateChessCardSimpleInfoMsg)(this)).Level));
					goto IL_0138;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					{
						if (((PlayerCultivateChessCardSimpleInfoMsg)(this)).Rarity != 0)
						{
							num = 6;
							continue;
						}
						goto IL_00ef;
					}
					IL_0046:
					num = 2;
					continue;
					IL_0138:
					num = 4;
					continue;
					IL_00ef:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateChessCardSimpleInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_155_default;
			__obf_state_155_1:
				if (((PlayerCultivateChessCardSimpleInfoMsg)(other)).Rarity != 0)
				{
					goto __obf_state_155_4;
				}
				goto IL_0037;
			__obf_state_155_6:
				((PlayerCultivateChessCardSimpleInfoMsg)(this)).Id = (((PlayerCultivateChessCardSimpleInfoMsg)(other)).Id);
				goto IL_005e;
			__obf_state_155_default:
				if (((PlayerCultivateChessCardSimpleInfoMsg)(other)).Id != 0)
				{
					goto __obf_state_155_6;
				}
				goto IL_005e;
			__obf_state_155_0:
				((PlayerCultivateChessCardSimpleInfoMsg)(this)).Level = (((PlayerCultivateChessCardSimpleInfoMsg)(other)).Level);
				goto IL_007f;
			__obf_state_155_4:
				((PlayerCultivateChessCardSimpleInfoMsg)(this)).Rarity = (((PlayerCultivateChessCardSimpleInfoMsg)(other)).Rarity);
				goto IL_0037;
			__obf_state_155_3:
				if (((PlayerCultivateChessCardSimpleInfoMsg)(other)).Level != 0)
				{
					goto __obf_state_155_0;
				}
				goto IL_007f;
			__obf_state_155_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007f:
				goto __obf_state_155_1;
			IL_0037:
				goto __obf_state_155_5;
			IL_005e:
				goto __obf_state_155_3;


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
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 3);
						continue;
					case 0:
						((PlayerCultivateChessCardSimpleInfoMsg)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)16) ? 7 : 2);
						continue;
					case 7:
						((PlayerCultivateChessCardSimpleInfoMsg)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((PlayerCultivateChessCardSimpleInfoMsg)(this)).Rarity = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 4 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
