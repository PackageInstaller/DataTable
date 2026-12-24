namespace Vcm.Protocol
{
	public sealed class ZoneFightPveGetOpponentReq : IMessage<ZoneFightPveGetOpponentReq>, IMessage, IEquatable<ZoneFightPveGetOpponentReq>, IDeepCloneable<ZoneFightPveGetOpponentReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPveGetOpponentReq> _parser = new MessageParser<ZoneFightPveGetOpponentReq>(() => new ZoneFightPveGetOpponentReq());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveGetOpponentReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveGetOpponentReq.Descriptor;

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
		public ZoneFightPveGetOpponentReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveGetOpponentReq(ZoneFightPveGetOpponentReq other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFightPveGetOpponentReq Clone()
		{
			return new ZoneFightPveGetOpponentReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveGetOpponentReq)(this)).Equals((ZoneFightPveGetOpponentReq)(other as ZoneFightPveGetOpponentReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveGetOpponentReq other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 1 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((((ZoneFightPveGetOpponentReq)(this)).DungeonId == ((ZoneFightPveGetOpponentReq)(other)).DungeonId) ? 0 : 3);
					break;
				case 0:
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
				case 0:
					num2 ^= ((ZoneFightPveGetOpponentReq)(this)).DungeonId.GetHashCode();
					goto IL_001e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneFightPveGetOpponentReq)(this)).DungeonId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_001e:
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
						goto __obf_state_1036_default;
			__obf_state_1036_default:
				if (((ZoneFightPveGetOpponentReq)(this)).DungeonId != 0)
				{
					goto __obf_state_1036_0;
				}
				goto IL_005d;
			__obf_state_1036_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveGetOpponentReq)(this)).DungeonId));
				goto IL_005d;
			__obf_state_1036_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1036_2;
				}
				return;
			__obf_state_1036_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_005d:
				goto __obf_state_1036_1;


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
				default:
					num2 = 0;
					if (((ZoneFightPveGetOpponentReq)(this)).DungeonId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveGetOpponentReq)(this)).DungeonId));
						goto IL_0051;
					}
					IL_0051:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveGetOpponentReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1037_default;
			__obf_state_1037_default:
				if (((ZoneFightPveGetOpponentReq)(other)).DungeonId != 0)
				{
					goto __obf_state_1037_2;
				}
				goto IL_001c;
			__obf_state_1037_2:
				((ZoneFightPveGetOpponentReq)(this)).DungeonId = (((ZoneFightPveGetOpponentReq)(other)).DungeonId);
				goto IL_001c;
			__obf_state_1037_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1037_1;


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
						((ZoneFightPveGetOpponentReq)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
