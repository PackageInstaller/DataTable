namespace Vcm.Protocol
{
	public sealed class PlayerCultivateScriptCompleteChessCardsMsg : IMessage<PlayerCultivateScriptCompleteChessCardsMsg>, IMessage, IEquatable<PlayerCultivateScriptCompleteChessCardsMsg>, IDeepCloneable<PlayerCultivateScriptCompleteChessCardsMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateScriptCompleteChessCardsMsg> _parser = new MessageParser<PlayerCultivateScriptCompleteChessCardsMsg>(() => new PlayerCultivateScriptCompleteChessCardsMsg());

		private UnknownFieldSet _unknownFields;

		public const int SaveRarityFieldNumber = 1;

		private int saveRarity_;

		public const int SaveNumFieldNumber = 2;

		private int saveNum_;

		public const int BackpackListFieldNumber = 11;

		private static readonly FieldCodec<PlayerCultivateChessCardSimpleInfoMsg> _repeated_backpackList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PlayerCultivateChessCardSimpleInfoMsg>)(PlayerCultivateChessCardSimpleInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> backpackList_ = new RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateScriptCompleteChessCardsMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[72];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateScriptCompleteChessCardsMsg.Descriptor;

		[DebuggerNonUserCode]
		public int SaveRarity
		{
			get
			{
				return saveRarity_;
			}
			set
			{
				saveRarity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SaveNum
		{
			get
			{
				return saveNum_;
			}
			set
			{
				saveNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateChessCardSimpleInfoMsg> BackpackList => backpackList_;

		[DebuggerNonUserCode]
		public PlayerCultivateScriptCompleteChessCardsMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptCompleteChessCardsMsg(PlayerCultivateScriptCompleteChessCardsMsg other)
			: this()
		{
			saveRarity_ = other.saveRarity_;
			saveNum_ = other.saveNum_;
			backpackList_ = ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.backpackList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptCompleteChessCardsMsg Clone()
		{
			return new PlayerCultivateScriptCompleteChessCardsMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateScriptCompleteChessCardsMsg)(this)).Equals((PlayerCultivateScriptCompleteChessCardsMsg)(other as PlayerCultivateScriptCompleteChessCardsMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateScriptCompleteChessCardsMsg other)
		{
			int num = ((other != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(backpackList_)).Equals((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(other.backpackList_)) ? 2 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveRarity == ((PlayerCultivateScriptCompleteChessCardsMsg)(other)).SaveRarity) ? 3 : 8);
					break;
				case 9:
					return (byte)(1) != 0;
				case 3:
					num = ((((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveNum != ((PlayerCultivateScriptCompleteChessCardsMsg)(other)).SaveNum) ? 7 : 0);
					break;
				case 8:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 9 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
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
				case 5:
					num2 ^= ((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveRarity.GetHashCode();
					goto IL_0051;
				case 2:
					num2 ^= backpackList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				default:
					num2 = 1;
					if (((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveRarity != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0051;
				case 4:
					{
						num2 ^= ((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveNum.GetHashCode();
						goto IL_0049;
					}
					IL_0051:
					num = 3;
					continue;
					IL_0049:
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
						goto __obf_state_156_default;
			__obf_state_156_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_156_default:
				if (((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveRarity != 0)
				{
					goto __obf_state_156_2;
				}
				goto IL_0063;
			__obf_state_156_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveNum));
				goto IL_003c;
			__obf_state_156_3:
				if (((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveNum != 0)
				{
					goto __obf_state_156_0;
				}
				goto IL_003c;
			__obf_state_156_4:
				((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(backpackList_)).WriteTo(ref output, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_backpackList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_156_5;
				}
				return;
			__obf_state_156_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveRarity));
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_156_3;
			IL_003c:
				goto __obf_state_156_4;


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
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveNum))));
					goto IL_005e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveRarity != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d5;
				case 0:
					num2 += ((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(backpackList_)).CalculateSize((FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_backpackList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveRarity))));
					goto IL_00d5;
				case 3:
					if (((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_005e;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00d5:
					num = 3;
					continue;
					IL_005e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateScriptCompleteChessCardsMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_157_default;
			__obf_state_157_1:
				((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveNum = (((PlayerCultivateScriptCompleteChessCardsMsg)(other)).SaveNum);
				goto IL_0044;
			__obf_state_157_4:
				((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveRarity = (((PlayerCultivateScriptCompleteChessCardsMsg)(other)).SaveRarity);
				goto IL_008c;
			__obf_state_157_default:
				if (((PlayerCultivateScriptCompleteChessCardsMsg)(other)).SaveRarity != 0)
				{
					goto __obf_state_157_4;
				}
				goto IL_008c;
			__obf_state_157_3:
				if (((PlayerCultivateScriptCompleteChessCardsMsg)(other)).SaveNum != 0)
				{
					goto __obf_state_157_1;
				}
				goto IL_0044;
			__obf_state_157_2:
				{
					((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(backpackList_)).Add((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(other.backpackList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_157_2;
			IL_008c:
				goto __obf_state_157_3;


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
					case 7:
						num = ((num2 != (uint)90) ? 0 : 2);
						continue;
					case 4:
						((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)16) ? 4 : 7);
						continue;
					case 6:
						((PlayerCultivateScriptCompleteChessCardsMsg)(this)).SaveRarity = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<PlayerCultivateChessCardSimpleInfoMsg>)(backpackList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateChessCardSimpleInfoMsg>)(_repeated_backpackList_codec));
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 6);
						continue;
					}
					break;
				}
			}
		}
	}
}
