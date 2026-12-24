namespace Vcm.Protocol
{
	public sealed class ZoneArenaIpCharacterVtypeStyleInfo : IMessage<ZoneArenaIpCharacterVtypeStyleInfo>, IMessage, IEquatable<ZoneArenaIpCharacterVtypeStyleInfo>, IDeepCloneable<ZoneArenaIpCharacterVtypeStyleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaIpCharacterVtypeStyleInfo> _parser = new MessageParser<ZoneArenaIpCharacterVtypeStyleInfo>(() => new ZoneArenaIpCharacterVtypeStyleInfo());

		private UnknownFieldSet _unknownFields;

		public const int StyleIdFieldNumber = 1;

		private int styleId_;

		public const int SkillIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_skillIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> skillIdList_ = new RepeatedField<int>();

		public const int ExtraNumericListFieldNumber = 12;

		private static readonly FieldCodec<ChessNumericPair> _repeated_extraNumericList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<ChessNumericPair>)(ChessNumericPair.Parser));

		private readonly RepeatedField<ChessNumericPair> extraNumericList_ = new RepeatedField<ChessNumericPair>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaIpCharacterVtypeStyleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaIpCharacterVtypeStyleInfo.Descriptor;

		[DebuggerNonUserCode]
		public int StyleId
		{
			get
			{
				return styleId_;
			}
			set
			{
				styleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> SkillIdList => skillIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<ChessNumericPair> ExtraNumericList => extraNumericList_;

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterVtypeStyleInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterVtypeStyleInfo(ZoneArenaIpCharacterVtypeStyleInfo other)
			: this()
		{
			styleId_ = other.styleId_;
			skillIdList_ = ((RepeatedField<int>)(other.skillIdList_)).Clone();
			extraNumericList_ = ((RepeatedField<ChessNumericPair>)(other.extraNumericList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterVtypeStyleInfo Clone()
		{
			return new ZoneArenaIpCharacterVtypeStyleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaIpCharacterVtypeStyleInfo)(this)).Equals((ZoneArenaIpCharacterVtypeStyleInfo)(other as ZoneArenaIpCharacterVtypeStyleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaIpCharacterVtypeStyleInfo other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((ZoneArenaIpCharacterVtypeStyleInfo)(this)).StyleId == ((ZoneArenaIpCharacterVtypeStyleInfo)(other)).StyleId) ? 0 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 3 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (((RepeatedField<int>)(skillIdList_)).Equals((RepeatedField<int>)(other.skillIdList_)) ? 9 : 6);
					break;
				case 9:
					num = (((RepeatedField<ChessNumericPair>)(extraNumericList_)).Equals((RepeatedField<ChessNumericPair>)(other.extraNumericList_)) ? 4 : 5);
					break;
				case 3:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaIpCharacterVtypeStyleInfo)(this)).StyleId.GetHashCode()));
					goto IL_0039;
				default:
					num2 = 1;
					if (((ZoneArenaIpCharacterVtypeStyleInfo)(this)).StyleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (skillIdList_.GetHashCode()));
						num2 ^= extraNumericList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0039:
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
						goto __obf_state_402_default;
			__obf_state_402_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_402_default:
				if (((ZoneArenaIpCharacterVtypeStyleInfo)(this)).StyleId != 0)
				{
					goto __obf_state_402_0;
				}
				goto IL_004b;
			__obf_state_402_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaIpCharacterVtypeStyleInfo)(this)).StyleId));
				goto IL_004b;
			__obf_state_402_3:
				{
					((RepeatedField<int>)(skillIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_skillIdList_codec));
					((RepeatedField<ChessNumericPair>)(extraNumericList_)).WriteTo(ref output, (FieldCodec<ChessNumericPair>)(_repeated_extraNumericList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_402_1;
					}
					return;
				}
			IL_004b:
				goto __obf_state_402_3;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(skillIdList_)).CalculateSize((FieldCodec<int>)(_repeated_skillIdList_codec))));
					num2 += ((RepeatedField<ChessNumericPair>)(extraNumericList_)).CalculateSize((FieldCodec<ChessNumericPair>)(_repeated_extraNumericList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaIpCharacterVtypeStyleInfo)(this)).StyleId));
					goto IL_0077;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneArenaIpCharacterVtypeStyleInfo)(this)).StyleId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0077;
					}
					IL_0077:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaIpCharacterVtypeStyleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_403_default;
			__obf_state_403_0:
				((ZoneArenaIpCharacterVtypeStyleInfo)(this)).StyleId = (((ZoneArenaIpCharacterVtypeStyleInfo)(other)).StyleId);
				goto IL_001d;
			__obf_state_403_default:
				if (((ZoneArenaIpCharacterVtypeStyleInfo)(other)).StyleId != 0)
				{
					goto __obf_state_403_0;
				}
				goto IL_001d;
			__obf_state_403_2:
				{
					((RepeatedField<int>)(skillIdList_)).Add((IEnumerable<int>)(other.skillIdList_));
					((RepeatedField<ChessNumericPair>)(extraNumericList_)).Add((IEnumerable<ChessNumericPair>)(other.extraNumericList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001d:
				goto __obf_state_403_2;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 != (uint)98)
						{
							goto IL_00aa;
						}
						num = 9;
						continue;
					case 0:
						((ZoneArenaIpCharacterVtypeStyleInfo)(this)).StyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)8) ? 0 : 8);
						continue;
					default:
						num = ((num2 <= (uint)(88)) ? 6 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 8:
						if (num2 != (uint)(88))
						{
							goto IL_00aa;
						}
						goto IL_0106;
					case 1:
						if (num2 != (uint)90)
						{
							num = 4;
							continue;
						}
						goto IL_0106;
					case 9:
						((RepeatedField<ChessNumericPair>)(extraNumericList_)).AddEntriesFrom(ref input, (FieldCodec<ChessNumericPair>)(_repeated_extraNumericList_codec));
						break;
					case 7:
						{
							((RepeatedField<int>)(skillIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_skillIdList_codec));
							break;
						}
						IL_00aa:
						num = 5;
						continue;
						IL_0106:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
