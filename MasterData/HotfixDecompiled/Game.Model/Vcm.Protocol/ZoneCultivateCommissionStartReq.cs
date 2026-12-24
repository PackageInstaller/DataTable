namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionStartReq : IMessage<ZoneCultivateCommissionStartReq>, IMessage, IEquatable<ZoneCultivateCommissionStartReq>, IDeepCloneable<ZoneCultivateCommissionStartReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionStartReq> _parser = new MessageParser<ZoneCultivateCommissionStartReq>(() => new ZoneCultivateCommissionStartReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int ChessBagIdFieldNumber = 2;

		private int chessBagId_;

		public const int DifficultyFieldNumber = 3;

		private int difficulty_;

		public const int CharacterIpIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_characterIpIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> characterIpIdList_ = new RepeatedField<int>();

		public const int MemoryCardIdListFieldNumber = 12;

		private static readonly FieldCodec<int> _repeated_memoryCardIdList_codec = FieldCodec.ForInt32(((uint)98));

		private readonly RepeatedField<int> memoryCardIdList_ = new RepeatedField<int>();

		public const int AssistCardIdListFieldNumber = 13;

		private static readonly FieldCodec<int> _repeated_assistCardIdList_codec = FieldCodec.ForInt32(((uint)106));

		private readonly RepeatedField<int> assistCardIdList_ = new RepeatedField<int>();

		public const int ChessCardIdListFieldNumber = 14;

		private static readonly FieldCodec<int> _repeated_chessCardIdList_codec = FieldCodec.ForInt32(((uint)(114)));

		private readonly RepeatedField<int> chessCardIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionStartReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[0x40640411 ^ 1080296591];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionStartReq.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChessBagId
		{
			get
			{
				return chessBagId_;
			}
			set
			{
				chessBagId_ = value;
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
		public RepeatedField<int> CharacterIpIdList => characterIpIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> MemoryCardIdList => memoryCardIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> AssistCardIdList => assistCardIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ChessCardIdList => chessCardIdList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionStartReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionStartReq(ZoneCultivateCommissionStartReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			chessBagId_ = other.chessBagId_;
			difficulty_ = other.difficulty_;
			characterIpIdList_ = ((RepeatedField<int>)(other.characterIpIdList_)).Clone();
			memoryCardIdList_ = ((RepeatedField<int>)(other.memoryCardIdList_)).Clone();
			assistCardIdList_ = ((RepeatedField<int>)(other.assistCardIdList_)).Clone();
			chessCardIdList_ = ((RepeatedField<int>)(other.chessCardIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionStartReq Clone()
		{
			return new ZoneCultivateCommissionStartReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionStartReq)(this)).Equals((ZoneCultivateCommissionStartReq)(other as ZoneCultivateCommissionStartReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionStartReq other)
		{
			int num = ((other != null) ? 0 : 17);
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((((ZoneCultivateCommissionStartReq)(this)).ScriptId != ((ZoneCultivateCommissionStartReq)(other)).ScriptId) ? 5 : 13);
					break;
				case 13:
					num = ((((ZoneCultivateCommissionStartReq)(this)).ChessBagId != ((ZoneCultivateCommissionStartReq)(other)).ChessBagId) ? 9 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<int>)(characterIpIdList_)).Equals((RepeatedField<int>)(other.characterIpIdList_)) ? 12 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 1 : 15);
					break;
				case 7:
					return (byte)(0) != 0;
				case 14:
					num = (((RepeatedField<int>)(chessCardIdList_)).Equals((RepeatedField<int>)(other.chessCardIdList_)) ? 11 : 8);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((!((RepeatedField<int>)(assistCardIdList_)).Equals((RepeatedField<int>)(other.assistCardIdList_))) ? 16 : 14);
					break;
				case 2:
					num = ((((ZoneCultivateCommissionStartReq)(this)).Difficulty != ((ZoneCultivateCommissionStartReq)(other)).Difficulty) ? 6 : 3);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 12:
					num = ((!((RepeatedField<int>)(memoryCardIdList_)).Equals((RepeatedField<int>)(other.memoryCardIdList_))) ? 4 : 10);
					break;
				case 8:
					return (byte)(0) != 0;
				case 11:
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
				case 1:
					if (((ZoneCultivateCommissionStartReq)(this)).Difficulty != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0083;
				case 0:
					num2 ^= ((ZoneCultivateCommissionStartReq)(this)).ScriptId.GetHashCode();
					goto IL_0124;
				case 2:
					num2 ^= ((ZoneCultivateCommissionStartReq)(this)).Difficulty.GetHashCode();
					goto IL_0083;
				case 5:
					num2 ^= ((ZoneCultivateCommissionStartReq)(this)).ChessBagId.GetHashCode();
					goto IL_00cc;
				default:
					num2 = 1;
					if (((ZoneCultivateCommissionStartReq)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0124;
				case 3:
					num2 ^= characterIpIdList_.GetHashCode();
					num2 ^= memoryCardIdList_.GetHashCode();
					num2 ^= assistCardIdList_.GetHashCode();
					num2 ^= chessCardIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					if (((ZoneCultivateCommissionStartReq)(this)).ChessBagId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00cc;
				case 6:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0124:
					num = 7;
					continue;
					IL_0083:
					num = 3;
					continue;
					IL_00cc:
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
						goto __obf_state_846_default;
			__obf_state_846_7:
				if (((ZoneCultivateCommissionStartReq)(this)).ChessBagId != 0)
				{
					goto __obf_state_846_2;
				}
				goto IL_0055;
			__obf_state_846_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionStartReq)(this)).ScriptId));
				goto IL_00cf;
			__obf_state_846_default:
				if (((ZoneCultivateCommissionStartReq)(this)).ScriptId != 0)
				{
					goto __obf_state_846_5;
				}
				goto IL_00cf;
			__obf_state_846_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionStartReq)(this)).ChessBagId));
				goto IL_0055;
			__obf_state_846_1:
				if (((ZoneCultivateCommissionStartReq)(this)).Difficulty != 0)
				{
					goto __obf_state_846_0;
				}
				goto IL_0036;
			__obf_state_846_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionStartReq)(this)).Difficulty));
				goto IL_0036;
			__obf_state_846_3:
				((RepeatedField<int>)(characterIpIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_characterIpIdList_codec));
				((RepeatedField<int>)(memoryCardIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_memoryCardIdList_codec));
				((RepeatedField<int>)(assistCardIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_assistCardIdList_codec));
				((RepeatedField<int>)(chessCardIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_chessCardIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_846_6;
				}
				return;
			__obf_state_846_6:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00cf:
				goto __obf_state_846_7;
			IL_0036:
				goto __obf_state_846_3;
			IL_0055:
				goto __obf_state_846_1;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateCommissionStartReq)(this)).ScriptId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_007a;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((ZoneCultivateCommissionStartReq)(this)).ChessBagId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d9;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionStartReq)(this)).ChessBagId))));
					goto IL_00d9;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionStartReq)(this)).Difficulty))))));
					goto IL_0082;
				case 0:
					if (((ZoneCultivateCommissionStartReq)(this)).Difficulty != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0082;
				case 7:
					num2 += ((RepeatedField<int>)(characterIpIdList_)).CalculateSize((FieldCodec<int>)(_repeated_characterIpIdList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(memoryCardIdList_)).CalculateSize((FieldCodec<int>)(_repeated_memoryCardIdList_codec))));
					num2 += ((RepeatedField<int>)(assistCardIdList_)).CalculateSize((FieldCodec<int>)(_repeated_assistCardIdList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(chessCardIdList_)).CalculateSize((FieldCodec<int>)(_repeated_chessCardIdList_codec))));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionStartReq)(this)).ScriptId));
						goto IL_007a;
					}
					IL_0082:
					num = 7;
					continue;
					IL_007a:
					num = 3;
					continue;
					IL_00d9:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionStartReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_847_default;
			__obf_state_847_3:
				if (((ZoneCultivateCommissionStartReq)(other)).ChessBagId != 0)
				{
					goto __obf_state_847_6;
				}
				goto IL_009f;
			__obf_state_847_1:
				if (((ZoneCultivateCommissionStartReq)(other)).Difficulty != 0)
				{
					goto __obf_state_847_0;
				}
				goto IL_0094;
			__obf_state_847_0:
				((ZoneCultivateCommissionStartReq)(this)).Difficulty = (((ZoneCultivateCommissionStartReq)(other)).Difficulty);
				goto IL_0094;
			__obf_state_847_default:
				if (((ZoneCultivateCommissionStartReq)(other)).ScriptId != 0)
				{
					goto __obf_state_847_4;
				}
				goto IL_00e4;
			__obf_state_847_6:
				((ZoneCultivateCommissionStartReq)(this)).ChessBagId = (((ZoneCultivateCommissionStartReq)(other)).ChessBagId);
				goto IL_009f;
			__obf_state_847_4:
				((ZoneCultivateCommissionStartReq)(this)).ScriptId = (((ZoneCultivateCommissionStartReq)(other)).ScriptId);
				goto IL_00e4;
			__obf_state_847_5:
				{
					((RepeatedField<int>)(characterIpIdList_)).Add((IEnumerable<int>)(other.characterIpIdList_));
					((RepeatedField<int>)(memoryCardIdList_)).Add((IEnumerable<int>)(other.memoryCardIdList_));
					((RepeatedField<int>)(assistCardIdList_)).Add((IEnumerable<int>)(other.assistCardIdList_));
					((RepeatedField<int>)(chessCardIdList_)).Add((IEnumerable<int>)(other.chessCardIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e4:
				goto __obf_state_847_3;
			IL_009f:
				goto __obf_state_847_1;
			IL_0094:
				goto __obf_state_847_5;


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
				int num = 21;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ZoneCultivateCommissionStartReq)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((RepeatedField<int>)(memoryCardIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_memoryCardIdList_codec));
						break;
					case 8:
						num = ((num2 > (uint)16) ? 22 : 10);
						continue;
					case 11:
						num = ((num2 > (uint)104) ? 3 : 20);
						continue;
					case 14:
						((RepeatedField<int>)(characterIpIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_characterIpIdList_codec));
						break;
					case 6:
						if (num2 == (uint)(114))
						{
							goto IL_0108;
						}
						goto IL_027f;
					case 1:
						((RepeatedField<int>)(assistCardIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_assistCardIdList_codec));
						break;
					case 12:
						if (num2 != (uint)(112))
						{
							num = 6;
							continue;
						}
						goto IL_0108;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_027f;
						}
						num = 19;
						continue;
					case 21:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 15:
						((RepeatedField<int>)(chessCardIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_chessCardIdList_codec));
						break;
					case 3:
						if (num2 != (uint)106)
						{
							num = 12;
							continue;
						}
						goto IL_008d;
					case 19:
						((ZoneCultivateCommissionStartReq)(this)).ChessBagId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)90) ? 8 : 11);
						continue;
					case 7:
						if (num2 != (uint)(88))
						{
							num = 0;
							continue;
						}
						goto IL_02d5;
					case 10:
						num = ((num2 != (uint)8) ? 9 : 16);
						continue;
					case 17:
						if (num2 == (uint)104)
						{
							goto IL_008d;
						}
						goto IL_027f;
					case 16:
						((ZoneCultivateCommissionStartReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (num2 != (uint)98)
						{
							num = 17;
							continue;
						}
						goto IL_01cc;
					case 20:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							num = 13;
							continue;
						}
						goto IL_01cc;
					case 22:
						num = ((num2 == (uint)(24)) ? 4 : 7);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						{
							if (num2 != (uint)90)
							{
								goto IL_027f;
							}
							goto IL_02d5;
						}
						IL_01cc:
						num = 18;
						continue;
						IL_027f:
						num = 5;
						continue;
						IL_02d5:
						num = 14;
						continue;
						IL_0108:
						num = 15;
						continue;
						IL_008d:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
