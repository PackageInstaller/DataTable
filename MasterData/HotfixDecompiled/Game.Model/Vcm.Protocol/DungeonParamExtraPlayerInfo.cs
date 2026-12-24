namespace Vcm.Protocol
{
	public sealed class DungeonParamExtraPlayerInfo : IMessage<DungeonParamExtraPlayerInfo>, IMessage, IEquatable<DungeonParamExtraPlayerInfo>, IDeepCloneable<DungeonParamExtraPlayerInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DungeonParamExtraPlayerInfo> _parser = new MessageParser<DungeonParamExtraPlayerInfo>(() => new DungeonParamExtraPlayerInfo());

		private UnknownFieldSet _unknownFields;

		public const int HashCodeFieldNumber = 1;

		private ulong hashCode_;

		public const int CharaterIdFieldNumber = 2;

		private uint charaterId_;

		public const int HashsFieldNumber = 3;

		private static readonly FieldCodec<GameHashRecord> _repeated_hashs_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<GameHashRecord>)(GameHashRecord.Parser));

		private readonly RepeatedField<GameHashRecord> hashs_ = new RepeatedField<GameHashRecord>();

		[DebuggerNonUserCode]
		public static MessageParser<DungeonParamExtraPlayerInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DungeonParamExtraPlayerInfo.Descriptor;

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
		public uint CharaterId
		{
			get
			{
				return charaterId_;
			}
			set
			{
				charaterId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<GameHashRecord> Hashs => hashs_;

		[DebuggerNonUserCode]
		public DungeonParamExtraPlayerInfo()
		{
		}

		[DebuggerNonUserCode]
		public DungeonParamExtraPlayerInfo(DungeonParamExtraPlayerInfo other)
			: this()
		{
			hashCode_ = other.hashCode_;
			charaterId_ = other.charaterId_;
			hashs_ = ((RepeatedField<GameHashRecord>)(other.hashs_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DungeonParamExtraPlayerInfo Clone()
		{
			return new DungeonParamExtraPlayerInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DungeonParamExtraPlayerInfo)(this)).Equals((DungeonParamExtraPlayerInfo)(other as DungeonParamExtraPlayerInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(DungeonParamExtraPlayerInfo other)
		{
			int num = ((other != null) ? 9 : 2);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((DungeonParamExtraPlayerInfo)(this)).HashCode != ((DungeonParamExtraPlayerInfo)(other)).HashCode) ? 3 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 9:
					num = ((other != this) ? 8 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = (((RepeatedField<GameHashRecord>)(hashs_)).Equals((RepeatedField<GameHashRecord>)(other.hashs_)) ? 1 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((((DungeonParamExtraPlayerInfo)(this)).CharaterId == ((DungeonParamExtraPlayerInfo)(other)).CharaterId) ? 7 : 4);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 5:
					num2 = ExprUtility.Xor((num2), (((DungeonParamExtraPlayerInfo)(this)).HashCode.GetHashCode()));
					goto IL_005a;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((DungeonParamExtraPlayerInfo)(this)).HashCode != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_005a;
				case 1:
					num2 = ExprUtility.Xor((num2), (hashs_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((DungeonParamExtraPlayerInfo)(this)).CharaterId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_009b;
				case 4:
					{
						num2 ^= ((DungeonParamExtraPlayerInfo)(this)).CharaterId.GetHashCode();
						goto IL_009b;
					}
					IL_009b:
					num = 1;
					continue;
					IL_005a:
					num = 3;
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
						goto __obf_state_19_default;
			__obf_state_19_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((DungeonParamExtraPlayerInfo)(this)).HashCode));
				goto IL_009a;
			__obf_state_19_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_19_2:
				((RepeatedField<GameHashRecord>)(hashs_)).WriteTo(ref output, (FieldCodec<GameHashRecord>)(_repeated_hashs_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_19_0;
				}
				return;
			__obf_state_19_3:
				if (((DungeonParamExtraPlayerInfo)(this)).CharaterId != 0)
				{
					goto __obf_state_19_5;
				}
				goto IL_00a5;
			__obf_state_19_default:
				if (((DungeonParamExtraPlayerInfo)(this)).HashCode != 0L)
				{
					goto __obf_state_19_4;
				}
				goto IL_009a;
			__obf_state_19_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DungeonParamExtraPlayerInfo)(this)).CharaterId));
					goto IL_00a5;
				}
			IL_00a5:
				goto __obf_state_19_2;
			IL_009a:
				goto __obf_state_19_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((DungeonParamExtraPlayerInfo)(this)).HashCode != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt64Size((((DungeonParamExtraPlayerInfo)(this)).HashCode))));
					goto IL_0026;
				case 4:
					num2 += ((RepeatedField<GameHashRecord>)(hashs_)).CalculateSize((FieldCodec<GameHashRecord>)(_repeated_hashs_codec));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt32Size((((DungeonParamExtraPlayerInfo)(this)).CharaterId))));
					goto IL_0088;
				case 3:
					if (((DungeonParamExtraPlayerInfo)(this)).CharaterId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0088;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0088:
					num = 4;
					continue;
					IL_0026:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DungeonParamExtraPlayerInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_20_default;
			__obf_state_20_0:
				((DungeonParamExtraPlayerInfo)(this)).CharaterId = (((DungeonParamExtraPlayerInfo)(other)).CharaterId);
				goto IL_006f;
			__obf_state_20_4:
				((DungeonParamExtraPlayerInfo)(this)).HashCode = (((DungeonParamExtraPlayerInfo)(other)).HashCode);
				goto IL_0095;
			__obf_state_20_default:
				if (((DungeonParamExtraPlayerInfo)(other)).HashCode != 0L)
				{
					goto __obf_state_20_4;
				}
				goto IL_0095;
			__obf_state_20_2:
				if (((DungeonParamExtraPlayerInfo)(other)).CharaterId != 0)
				{
					goto __obf_state_20_0;
				}
				goto IL_006f;
			__obf_state_20_3:
				{
					((RepeatedField<GameHashRecord>)(hashs_)).Add((IEnumerable<GameHashRecord>)(other.hashs_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006f:
				goto __obf_state_20_3;
			IL_0095:
				goto __obf_state_20_2;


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
					case 7:
						((RepeatedField<GameHashRecord>)(hashs_)).AddEntriesFrom(ref input, (FieldCodec<GameHashRecord>)(_repeated_hashs_codec));
						break;
					case 1:
						((DungeonParamExtraPlayerInfo)(this)).HashCode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 0:
						((DungeonParamExtraPlayerInfo)(this)).CharaterId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 6:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					default:
						num = ((num2 != (uint)8) ? 6 : 1);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)(26)) ? 7 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
