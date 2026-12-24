namespace Vcm.Protocol
{
	public sealed class ZoneCultivatesCycleSettleMsg : IMessage<ZoneCultivatesCycleSettleMsg>, IMessage, IEquatable<ZoneCultivatesCycleSettleMsg>, IDeepCloneable<ZoneCultivatesCycleSettleMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatesCycleSettleMsg> _parser = new MessageParser<ZoneCultivatesCycleSettleMsg>(() => new ZoneCultivatesCycleSettleMsg());

		private UnknownFieldSet _unknownFields;

		public const int GloryTeamIdFieldNumber = 1;

		private int gloryTeamId_;

		public const int MemoryCardDetailInfoFieldNumber = 2;

		private ZoneMemoryCardDetailMsg memoryCardDetailInfo_;

		public const int CompleteTaskIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_completeTaskIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> completeTaskIdList_;

		public const int ChessListFieldNumber = 12;

		private static readonly FieldCodec<PlayerCultivateChessCardSimpleInfoMsg> _repeated_chessList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<PlayerCultivateChessCardSimpleInfoMsg>)(PlayerCultivateChessCardSimpleInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> chessList_;

		public const int CharacterListFieldNumber = 13;

		private static readonly FieldCodec<CellBoxCharacterUpdateInfoMsg> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<CellBoxCharacterUpdateInfoMsg>)(CellBoxCharacterUpdateInfoMsg.Parser));

		private readonly RepeatedField<CellBoxCharacterUpdateInfoMsg> characterList_;

		public const int UnlockCellBoxIdListFieldNumber = 14;

		private static readonly FieldCodec<int> _repeated_unlockCellBoxIdList_codec = FieldCodec.ForInt32(((uint)(114)));

		private readonly RepeatedField<int> unlockCellBoxIdList_;

		public const int OriginAssistListFieldNumber = 15;

		private static readonly FieldCodec<ZoneAssistCardCardInfo> _repeated_originAssistList_codec = FieldCodec.ForMessage(((uint)(122)), (MessageParser<ZoneAssistCardCardInfo>)(ZoneAssistCardCardInfo.Parser));

		private readonly RepeatedField<ZoneAssistCardCardInfo> originAssistList_;

		public const int UpdateAssistListFieldNumber = 16;

		private static readonly FieldCodec<ZoneAssistCardCardInfo> _repeated_updateAssistList_codec = FieldCodec.ForMessage(((uint)(130)), (MessageParser<ZoneAssistCardCardInfo>)(ZoneAssistCardCardInfo.Parser));

		private readonly RepeatedField<ZoneAssistCardCardInfo> updateAssistList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatesCycleSettleMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[134];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatesCycleSettleMsg.Descriptor;

		[DebuggerNonUserCode]
		public int GloryTeamId
		{
			get
			{
				return gloryTeamId_;
			}
			set
			{
				gloryTeamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardDetailMsg MemoryCardDetailInfo
		{
			get
			{
				return memoryCardDetailInfo_;
			}
			set
			{
				memoryCardDetailInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> CompleteTaskIdList => completeTaskIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> ChessList => chessList_;

		[DebuggerNonUserCode]
		public RepeatedField<CellBoxCharacterUpdateInfoMsg> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> UnlockCellBoxIdList => unlockCellBoxIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneAssistCardCardInfo> OriginAssistList => originAssistList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneAssistCardCardInfo> UpdateAssistList => updateAssistList_;

		[DebuggerNonUserCode]
		public ZoneCultivatesCycleSettleMsg()
		{
			completeTaskIdList_ = new RepeatedField<int>();
			chessList_ = new RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>();
			characterList_ = new RepeatedField<CellBoxCharacterUpdateInfoMsg>();
			unlockCellBoxIdList_ = new RepeatedField<int>();
			originAssistList_ = new RepeatedField<ZoneAssistCardCardInfo>();
			updateAssistList_ = new RepeatedField<ZoneAssistCardCardInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesCycleSettleMsg(ZoneCultivatesCycleSettleMsg other)
		{
			int num = 2;
			ZoneCultivatesCycleSettleMsg zoneCultivatesCycleSettleMsg3 = default;
			ZoneCultivatesCycleSettleMsg zoneCultivatesCycleSettleMsg = default;
			object obj = default;
			while (true)
			{
				ZoneCultivatesCycleSettleMsg zoneCultivatesCycleSettleMsg2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					gloryTeamId_ = other.gloryTeamId_;
					if (other.memoryCardDetailInfo_ == null)
					{
						zoneCultivatesCycleSettleMsg3 = this;
						num = 0;
					}
					else
					{
						zoneCultivatesCycleSettleMsg3 = this;
						num = 1;
					}
					break;
				case 0:
					zoneCultivatesCycleSettleMsg2 = zoneCultivatesCycleSettleMsg3;
					obj2 = null;
					goto IL_006c;
				case 1:
					zoneCultivatesCycleSettleMsg2 = zoneCultivatesCycleSettleMsg3;
					obj2 = ((ZoneMemoryCardDetailMsg)(other.memoryCardDetailInfo_)).Clone();
					goto IL_006c;
				case 3:
					{
						zoneCultivatesCycleSettleMsg.memoryCardDetailInfo_ = (ZoneMemoryCardDetailMsg)obj;
						completeTaskIdList_ = ((RepeatedField<int>)(other.completeTaskIdList_)).Clone();
						chessList_ = ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.chessList_)).Clone();
						characterList_ = ((RepeatedField<CellBoxCharacterUpdateInfoMsg>)(other.characterList_)).Clone();
						unlockCellBoxIdList_ = ((RepeatedField<int>)(other.unlockCellBoxIdList_)).Clone();
						originAssistList_ = ((RepeatedField<ZoneAssistCardCardInfo>)(other.originAssistList_)).Clone();
						updateAssistList_ = ((RepeatedField<ZoneAssistCardCardInfo>)(other.updateAssistList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					zoneCultivatesCycleSettleMsg = zoneCultivatesCycleSettleMsg2;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesCycleSettleMsg Clone()
		{
			return new ZoneCultivatesCycleSettleMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatesCycleSettleMsg)(this)).Equals((ZoneCultivatesCycleSettleMsg)(other as ZoneCultivatesCycleSettleMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatesCycleSettleMsg other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!((RepeatedField<int>)(completeTaskIdList_)).Equals((RepeatedField<int>)(other.completeTaskIdList_))) ? 18 : 15);
					break;
				case 19:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 19 : 17);
					break;
				case 7:
					num = (((RepeatedField<ZoneAssistCardCardInfo>)(updateAssistList_)).Equals((RepeatedField<ZoneAssistCardCardInfo>)(other.updateAssistList_)) ? 9 : 12);
					break;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((ZoneCultivatesCycleSettleMsg)(this)).GloryTeamId == ((ZoneCultivatesCycleSettleMsg)(other)).GloryTeamId) ? 11 : 13);
					break;
				case 15:
					num = ((!((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessList_)).Equals((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.chessList_))) ? 4 : 8);
					break;
				case 12:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 16:
					num = (((RepeatedField<int>)(unlockCellBoxIdList_)).Equals((RepeatedField<int>)(other.unlockCellBoxIdList_)) ? 5 : 6);
					break;
				case 11:
					num = ((!object.Equals(((ZoneCultivatesCycleSettleMsg)(this)).MemoryCardDetailInfo, ((ZoneCultivatesCycleSettleMsg)(other)).MemoryCardDetailInfo)) ? 0 : 3);
					break;
				case 8:
					num = ((!((RepeatedField<CellBoxCharacterUpdateInfoMsg>)(characterList_)).Equals((RepeatedField<CellBoxCharacterUpdateInfoMsg>)(other.characterList_))) ? 14 : 16);
					break;
				case 14:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<ZoneAssistCardCardInfo>)(originAssistList_)).Equals((RepeatedField<ZoneAssistCardCardInfo>)(other.originAssistList_)) ? 7 : 10);
					break;
				case 13:
					return (byte)(0) != 0;
				case 9:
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
				case 3:
					if (memoryCardDetailInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0056;
				case 0:
					num2 ^= ((ZoneCultivatesCycleSettleMsg)(this)).GloryTeamId.GetHashCode();
					goto IL_005e;
				case 2:
					num2 ^= completeTaskIdList_.GetHashCode();
					num2 ^= chessList_.GetHashCode();
					num2 ^= characterList_.GetHashCode();
					num2 ^= unlockCellBoxIdList_.GetHashCode();
					num2 ^= originAssistList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (updateAssistList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivatesCycleSettleMsg)(this)).GloryTeamId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005e;
				case 1:
					{
						num2 ^= ((ZoneCultivatesCycleSettleMsg)(this)).MemoryCardDetailInfo.GetHashCode();
						goto IL_0056;
					}
					IL_0056:
					num = 2;
					continue;
					IL_005e:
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
						goto __obf_state_804_default;
			__obf_state_804_3:
				if (memoryCardDetailInfo_ != null)
				{
					goto __obf_state_804_5;
				}
				goto IL_0142;
			__obf_state_804_default:
				if (((ZoneCultivatesCycleSettleMsg)(this)).GloryTeamId != 0)
				{
					goto __obf_state_804_4;
				}
				goto IL_003e;
			__obf_state_804_2:
				((RepeatedField<int>)(completeTaskIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_completeTaskIdList_codec));
				((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessList_)).WriteTo(ref output, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_chessList_codec));
				((RepeatedField<CellBoxCharacterUpdateInfoMsg>)(characterList_)).WriteTo(ref output, (FieldCodec<CellBoxCharacterUpdateInfoMsg>)(_repeated_characterList_codec));
				((RepeatedField<int>)(unlockCellBoxIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_unlockCellBoxIdList_codec));
				((RepeatedField<ZoneAssistCardCardInfo>)(originAssistList_)).WriteTo(ref output, (FieldCodec<ZoneAssistCardCardInfo>)(_repeated_originAssistList_codec));
				((RepeatedField<ZoneAssistCardCardInfo>)(updateAssistList_)).WriteTo(ref output, (FieldCodec<ZoneAssistCardCardInfo>)(_repeated_updateAssistList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_804_0;
				}
				return;
			__obf_state_804_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_804_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatesCycleSettleMsg)(this)).GloryTeamId));
				goto IL_003e;
			__obf_state_804_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatesCycleSettleMsg)(this)).MemoryCardDetailInfo));
					goto IL_0142;
				}
			IL_0142:
				goto __obf_state_804_2;
			IL_003e:
				goto __obf_state_804_3;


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
				case 4:
					if (memoryCardDetailInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0183;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatesCycleSettleMsg)(this)).MemoryCardDetailInfo));
					goto IL_0183;
				default:
					num2 = 0;
					if (((ZoneCultivatesCycleSettleMsg)(this)).GloryTeamId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0074;
				case 3:
					num2 += ((RepeatedField<int>)(completeTaskIdList_)).CalculateSize((FieldCodec<int>)(_repeated_completeTaskIdList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessList_)).CalculateSize((FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_chessList_codec))));
					num2 += ((RepeatedField<CellBoxCharacterUpdateInfoMsg>)(characterList_)).CalculateSize((FieldCodec<CellBoxCharacterUpdateInfoMsg>)(_repeated_characterList_codec));
					num2 += ((RepeatedField<int>)(unlockCellBoxIdList_)).CalculateSize((FieldCodec<int>)(_repeated_unlockCellBoxIdList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneAssistCardCardInfo>)(originAssistList_)).CalculateSize((FieldCodec<ZoneAssistCardCardInfo>)(_repeated_originAssistList_codec))));
					num2 += ((RepeatedField<ZoneAssistCardCardInfo>)(updateAssistList_)).CalculateSize((FieldCodec<ZoneAssistCardCardInfo>)(_repeated_updateAssistList_codec));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivatesCycleSettleMsg)(this)).GloryTeamId))));
					goto IL_0074;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0183:
					num = 3;
					continue;
					IL_0074:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatesCycleSettleMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_805_default;
			__obf_state_805_0:
				((ZoneCultivatesCycleSettleMsg)(this)).GloryTeamId = (((ZoneCultivatesCycleSettleMsg)(other)).GloryTeamId);
				goto IL_0076;
			__obf_state_805_5:
				if (other.memoryCardDetailInfo_ != null)
				{
					goto __obf_state_805_3;
				}
				goto IL_00d4;
			__obf_state_805_3:
				if (memoryCardDetailInfo_ == null)
				{
					goto __obf_state_805_4;
				}
				goto IL_002c;
			__obf_state_805_4:
				((ZoneCultivatesCycleSettleMsg)(this)).MemoryCardDetailInfo = (ZoneMemoryCardDetailMsg)(new ZoneMemoryCardDetailMsg());
				goto IL_002c;
			__obf_state_805_default:
				if (((ZoneCultivatesCycleSettleMsg)(other)).GloryTeamId != 0)
				{
					goto __obf_state_805_0;
				}
				goto IL_0076;
			__obf_state_805_1:
				((ZoneMemoryCardDetailMsg)(((ZoneCultivatesCycleSettleMsg)(this)).MemoryCardDetailInfo)).MergeFrom((ZoneMemoryCardDetailMsg)(((ZoneCultivatesCycleSettleMsg)(other)).MemoryCardDetailInfo));
				goto IL_00d4;
			__obf_state_805_2:
				{
					((RepeatedField<int>)(completeTaskIdList_)).Add((IEnumerable<int>)(other.completeTaskIdList_));
					((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessList_)).Add((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(other.chessList_));
					((RepeatedField<CellBoxCharacterUpdateInfoMsg>)(characterList_)).Add((IEnumerable<CellBoxCharacterUpdateInfoMsg>)(other.characterList_));
					((RepeatedField<int>)(unlockCellBoxIdList_)).Add((IEnumerable<int>)(other.unlockCellBoxIdList_));
					((RepeatedField<ZoneAssistCardCardInfo>)(originAssistList_)).Add((IEnumerable<ZoneAssistCardCardInfo>)(other.originAssistList_));
					((RepeatedField<ZoneAssistCardCardInfo>)(updateAssistList_)).Add((IEnumerable<ZoneAssistCardCardInfo>)(other.updateAssistList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d4:
				goto __obf_state_805_2;
			IL_002c:
				goto __obf_state_805_1;
			IL_0076:
				goto __obf_state_805_5;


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
						num = 20;
						continue;
					case 12:
						((RepeatedField<int>)(unlockCellBoxIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_unlockCellBoxIdList_codec));
						break;
					case 15:
						num = ((num2 == (uint)(122)) ? 23 : 2);
						continue;
					case 23:
						((RepeatedField<ZoneAssistCardCardInfo>)(originAssistList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneAssistCardCardInfo>)(_repeated_originAssistList_codec));
						break;
					case 14:
						((ZoneCultivatesCycleSettleMsg)(this)).GloryTeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)ExprUtility.Multiply((-846042475), (-2037088262)))
						{
							goto IL_0364;
						}
						num = 4;
						continue;
					case 13:
						if (num2 == (uint)(112))
						{
							goto IL_017b;
						}
						goto IL_0364;
					case 0:
						((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(chessList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_chessList_codec));
						break;
					default:
						num = ((num2 > (uint)98) ? 6 : 22);
						continue;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatesCycleSettleMsg)(this)).MemoryCardDetailInfo));
						break;
					case 10:
						if (num2 != (uint)(114))
						{
							num = 15;
							continue;
						}
						goto IL_017b;
					case 4:
						((RepeatedField<ZoneAssistCardCardInfo>)(updateAssistList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneAssistCardCardInfo>)(_repeated_updateAssistList_codec));
						break;
					case 19:
						if (num2 != (uint)90)
						{
							num = 24;
							continue;
						}
						goto IL_0116;
					case 7:
						if (num2 == (uint)18)
						{
							num = 17;
							continue;
						}
						goto IL_0364;
					case 17:
						if (memoryCardDetailInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_02e3;
					case 18:
						if (num2 != (uint)(88))
						{
							num = 19;
							continue;
						}
						goto IL_0116;
					case 11:
						num = ((num2 == (uint)8) ? 14 : 7);
						continue;
					case 16:
						num = ((num2 == (uint)106) ? 9 : 13);
						continue;
					case 21:
						((RepeatedField<int>)(completeTaskIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_completeTaskIdList_codec));
						break;
					case 6:
						num = ((num2 > (uint)(112)) ? 10 : 16);
						continue;
					case 22:
						num = ((num2 <= (uint)18) ? 11 : 18);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneCultivatesCycleSettleMsg)(this)).MemoryCardDetailInfo = (ZoneMemoryCardDetailMsg)(new ZoneMemoryCardDetailMsg());
						goto IL_02e3;
					case 9:
						((RepeatedField<CellBoxCharacterUpdateInfoMsg>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<CellBoxCharacterUpdateInfoMsg>)(_repeated_characterList_codec));
						break;
					case 24:
						{
							if (num2 == (uint)98)
							{
								num = 0;
								continue;
							}
							goto IL_0364;
						}
						IL_017b:
						num = 12;
						continue;
						IL_0364:
						num = 3;
						continue;
						IL_02e3:
						num = 8;
						continue;
						IL_0116:
						num = 21;
						continue;
					}
					break;
				}
			}
		}
	}
}
