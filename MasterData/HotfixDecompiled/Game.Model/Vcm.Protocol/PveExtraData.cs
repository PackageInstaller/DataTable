namespace Vcm.Protocol
{
	public sealed class PveExtraData : IMessage<PveExtraData>, IMessage, IEquatable<PveExtraData>, IDeepCloneable<PveExtraData>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PveExtraData> _parser = new MessageParser<PveExtraData>(() => new PveExtraData());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int DungeonTypeFieldNumber = 2;

		private int dungeonType_;

		public const int DifficultyFieldNumber = 3;

		private int difficulty_;

		[DebuggerNonUserCode]
		public static MessageParser<PveExtraData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[33];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PveExtraData.Descriptor;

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
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PveExtraData()
		{
		}

		[DebuggerNonUserCode]
		public PveExtraData(PveExtraData other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			dungeonType_ = other.dungeonType_;
			difficulty_ = other.difficulty_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PveExtraData Clone()
		{
			return new PveExtraData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PveExtraData)(this)).Equals((PveExtraData)(other as PveExtraData));
		}

		[DebuggerNonUserCode]
		public bool Equals(PveExtraData other)
		{
			int num = ((other != null) ? 3 : 9);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((PveExtraData)(this)).DungeonId == ((PveExtraData)(other)).DungeonId) ? 6 : 1);
					break;
				case 2:
					num = ((((PveExtraData)(this)).Difficulty != ((PveExtraData)(other)).Difficulty) ? 7 : 8);
					break;
				case 7:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = ((((PveExtraData)(this)).DungeonType == ((PveExtraData)(other)).DungeonType) ? 2 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 5 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					if (((PveExtraData)(this)).DungeonType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b2;
				case 4:
					num2 = ExprUtility.Xor((num2), (((PveExtraData)(this)).DungeonId.GetHashCode()));
					goto IL_0051;
				case 2:
					num2 ^= ((PveExtraData)(this)).Difficulty.GetHashCode();
					goto IL_0146;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PveExtraData)(this)).DungeonId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0051;
				case 3:
					num2 = ExprUtility.Xor((num2), (((PveExtraData)(this)).DungeonType.GetHashCode()));
					goto IL_00b2;
				case 1:
					if (((PveExtraData)(this)).Difficulty != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0146;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00b2:
					num = 1;
					continue;
					IL_0146:
					num = 0;
					continue;
					IL_0051:
					num = 6;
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
						goto __obf_state_88_default;
			__obf_state_88_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveExtraData)(this)).DungeonId));
				goto IL_0041;
			__obf_state_88_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveExtraData)(this)).DungeonType));
				goto IL_0099;
			__obf_state_88_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_88_4:
				if (((PveExtraData)(this)).DungeonType != 0)
				{
					goto __obf_state_88_3;
				}
				goto IL_0099;
			__obf_state_88_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveExtraData)(this)).Difficulty));
				goto IL_0149;
			__obf_state_88_2:
				if (_unknownFields != null)
				{
					goto __obf_state_88_7;
				}
				return;
			__obf_state_88_5:
				if (((PveExtraData)(this)).Difficulty != 0)
				{
					goto __obf_state_88_6;
				}
				goto IL_0149;
			__obf_state_88_default:
				{
					if (((PveExtraData)(this)).DungeonId != 0)
					{
						goto __obf_state_88_1;
					}
					goto IL_0041;
				}
			IL_0099:
				goto __obf_state_88_5;
			IL_0149:
				goto __obf_state_88_2;
			IL_0041:
				goto __obf_state_88_4;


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
				case 5:
					if (((PveExtraData)(this)).DungeonType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0031;
				case 4:
					if (((PveExtraData)(this)).Difficulty != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PveExtraData)(this)).DungeonType))));
					goto IL_0031;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PveExtraData)(this)).DungeonId));
					goto IL_0041;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PveExtraData)(this)).Difficulty))))));
					goto IL_0039;
				default:
					{
						num2 = 0;
						if (((PveExtraData)(this)).DungeonId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0041;
					}
					IL_0039:
					num = 3;
					continue;
					IL_0041:
					num = 5;
					continue;
					IL_0031:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PveExtraData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_89_default;
			__obf_state_89_2:
				((PveExtraData)(this)).Difficulty = (((PveExtraData)(other)).Difficulty);
				goto IL_0061;
			__obf_state_89_default:
				if (((PveExtraData)(other)).DungeonId != 0)
				{
					goto __obf_state_89_1;
				}
				goto IL_0047;
			__obf_state_89_5:
				((PveExtraData)(this)).DungeonType = (((PveExtraData)(other)).DungeonType);
				goto IL_00bf;
			__obf_state_89_4:
				if (((PveExtraData)(other)).DungeonType != 0)
				{
					goto __obf_state_89_5;
				}
				goto IL_00bf;
			__obf_state_89_1:
				((PveExtraData)(this)).DungeonId = (((PveExtraData)(other)).DungeonId);
				goto IL_0047;
			__obf_state_89_6:
				if (((PveExtraData)(other)).Difficulty != 0)
				{
					goto __obf_state_89_2;
				}
				goto IL_0061;
			__obf_state_89_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0047:
				goto __obf_state_89_4;
			IL_00bf:
				goto __obf_state_89_6;
			IL_0061:
				goto __obf_state_89_3;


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
					case 5:
						num = ((num2 == (uint)(24)) ? 0 : 3);
						continue;
					case 6:
						((PveExtraData)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((PveExtraData)(this)).DungeonType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((PveExtraData)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 7 : 5);
						continue;
					default:
						num = ((num2 == (uint)8) ? 6 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
