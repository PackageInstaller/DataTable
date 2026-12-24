namespace Vcm.Protocol
{
	public sealed class GameHashRecord : IMessage<GameHashRecord>, IMessage, IEquatable<GameHashRecord>, IDeepCloneable<GameHashRecord>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<GameHashRecord> _parser = new MessageParser<GameHashRecord>(() => new GameHashRecord());

		private UnknownFieldSet _unknownFields;

		public const int FramIdFieldNumber = 1;

		private uint framId_;

		public const int HashCodeFieldNumber = 2;

		private ulong hashCode_;

		[DebuggerNonUserCode]
		public static MessageParser<GameHashRecord> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => GameHashRecord.Descriptor;

		[DebuggerNonUserCode]
		public uint FramId
		{
			get
			{
				return framId_;
			}
			set
			{
				framId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong HashCode
		{
			get
			{
				return hashCode_;
			}
			set
			{
				hashCode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GameHashRecord()
		{
		}

		[DebuggerNonUserCode]
		public GameHashRecord(GameHashRecord other)
			: this()
		{
			framId_ = other.framId_;
			hashCode_ = other.hashCode_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GameHashRecord Clone()
		{
			return new GameHashRecord(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((GameHashRecord)(this)).Equals((GameHashRecord)(other as GameHashRecord));
		}

		[DebuggerNonUserCode]
		public bool Equals(GameHashRecord other)
		{
			int num = ((other == null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((GameHashRecord)(this)).FramId == ((GameHashRecord)(other)).FramId) ? 3 : 6);
					break;
				case 7:
					num = ((other == this) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((GameHashRecord)(this)).HashCode != ((GameHashRecord)(other)).HashCode) ? 5 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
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
				case 1:
					num2 ^= ((GameHashRecord)(this)).FramId.GetHashCode();
					goto IL_0071;
				default:
					num2 = 1;
					if (((GameHashRecord)(this)).FramId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0071;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((GameHashRecord)(this)).HashCode.GetHashCode();
					goto IL_00b5;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					{
						if (((GameHashRecord)(this)).HashCode != 0L)
						{
							num = 3;
							continue;
						}
						goto IL_00b5;
					}
					IL_0071:
					num = 5;
					continue;
					IL_00b5:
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
						goto __obf_state_17_default;
			__obf_state_17_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((GameHashRecord)(this)).HashCode));
				goto IL_00d4;
			__obf_state_17_default:
				if (((GameHashRecord)(this)).FramId != 0)
				{
					goto __obf_state_17_2;
				}
				goto IL_0066;
			__obf_state_17_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((GameHashRecord)(this)).FramId));
				goto IL_0066;
			__obf_state_17_4:
				if (((GameHashRecord)(this)).HashCode != 0L)
				{
					goto __obf_state_17_3;
				}
				goto IL_00d4;
			__obf_state_17_5:
				if (_unknownFields != null)
				{
					goto __obf_state_17_1;
				}
				return;
			__obf_state_17_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0066:
				goto __obf_state_17_4;
			IL_00d4:
				goto __obf_state_17_5;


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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((GameHashRecord)(this)).FramId));
					goto IL_0064;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt64Size((((GameHashRecord)(this)).HashCode));
					goto IL_0107;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((GameHashRecord)(this)).FramId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0064;
				case 4:
					if (((GameHashRecord)(this)).HashCode != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0107;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0064:
					num = 4;
					continue;
					IL_0107:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GameHashRecord other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_18_default;
			__obf_state_18_3:
				((GameHashRecord)(this)).FramId = (((GameHashRecord)(other)).FramId);
				goto IL_004d;
			__obf_state_18_0:
				((GameHashRecord)(this)).HashCode = (((GameHashRecord)(other)).HashCode);
				goto IL_003d;
			__obf_state_18_1:
				if (((GameHashRecord)(other)).HashCode != 0L)
				{
					goto __obf_state_18_0;
				}
				goto IL_003d;
			__obf_state_18_default:
				if (((GameHashRecord)(other)).FramId != 0)
				{
					goto __obf_state_18_3;
				}
				goto IL_004d;
			__obf_state_18_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004d:
				goto __obf_state_18_1;
			IL_003d:
				goto __obf_state_18_2;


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
					case 5:
						num = ((num2 != (uint)16) ? 0 : 2);
						continue;
					case 2:
						((GameHashRecord)(this)).HashCode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 1:
						((GameHashRecord)(this)).FramId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 1 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
