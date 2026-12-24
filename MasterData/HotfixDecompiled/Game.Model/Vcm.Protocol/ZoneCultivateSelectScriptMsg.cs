namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSelectScriptMsg : IMessage<ZoneCultivateSelectScriptMsg>, IMessage, IEquatable<ZoneCultivateSelectScriptMsg>, IDeepCloneable<ZoneCultivateSelectScriptMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSelectScriptMsg> _parser = new MessageParser<ZoneCultivateSelectScriptMsg>(() => new ZoneCultivateSelectScriptMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int ChessBagIdFieldNumber = 2;

		private int chessBagId_;

		public const int SkipConsumePhysicalFieldNumber = 4;

		private int skipConsumePhysical_;

		public const int DifficultyFieldNumber = 5;

		private int difficulty_;

		public const int ChessCardIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_chessCardIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> chessCardIdList_ = new RepeatedField<int>();

		public const int AssistCardListFieldNumber = 12;

		private static readonly FieldCodec<int> _repeated_assistCardList_codec = FieldCodec.ForInt32(((uint)98));

		private readonly RepeatedField<int> assistCardList_ = new RepeatedField<int>();

		public const int CharacterIpIdListFieldNumber = 14;

		private static readonly FieldCodec<int> _repeated_characterIpIdList_codec = FieldCodec.ForInt32(((uint)(114)));

		private readonly RepeatedField<int> characterIpIdList_ = new RepeatedField<int>();

		public const int MemoryCardIdListFieldNumber = 15;

		private static readonly FieldCodec<int> _repeated_memoryCardIdList_codec = FieldCodec.ForInt32(((uint)(122)));

		private readonly RepeatedField<int> memoryCardIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSelectScriptMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((650872778), (650872651))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSelectScriptMsg.Descriptor;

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
		public int SkipConsumePhysical
		{
			get
			{
				return skipConsumePhysical_;
			}
			set
			{
				skipConsumePhysical_ = value;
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
		public RepeatedField<int> ChessCardIdList => chessCardIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> AssistCardList => assistCardList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> CharacterIpIdList => characterIpIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> MemoryCardIdList => memoryCardIdList_;

		[DebuggerNonUserCode]
		public ZoneCultivateSelectScriptMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSelectScriptMsg(ZoneCultivateSelectScriptMsg other)
			: this()
		{
			scriptId_ = other.scriptId_;
			chessBagId_ = other.chessBagId_;
			skipConsumePhysical_ = other.skipConsumePhysical_;
			difficulty_ = other.difficulty_;
			chessCardIdList_ = ((RepeatedField<int>)(other.chessCardIdList_)).Clone();
			assistCardList_ = ((RepeatedField<int>)(other.assistCardList_)).Clone();
			characterIpIdList_ = ((RepeatedField<int>)(other.characterIpIdList_)).Clone();
			memoryCardIdList_ = ((RepeatedField<int>)(other.memoryCardIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSelectScriptMsg Clone()
		{
			return new ZoneCultivateSelectScriptMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSelectScriptMsg)(this)).Equals((ZoneCultivateSelectScriptMsg)(other as ZoneCultivateSelectScriptMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSelectScriptMsg other)
		{
			int num = ((other == null) ? 7 : 9);
			while (true)
			{
				switch (num)
				{
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneCultivateSelectScriptMsg)(this)).SkipConsumePhysical != ((ZoneCultivateSelectScriptMsg)(other)).SkipConsumePhysical) ? 17 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = (((RepeatedField<int>)(memoryCardIdList_)).Equals((RepeatedField<int>)(other.memoryCardIdList_)) ? 0 : 10);
					break;
				case 15:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 19:
					num = ((((ZoneCultivateSelectScriptMsg)(this)).ChessBagId == ((ZoneCultivateSelectScriptMsg)(other)).ChessBagId) ? 13 : 11);
					break;
				case 14:
					num = ((!((RepeatedField<int>)(characterIpIdList_)).Equals((RepeatedField<int>)(other.characterIpIdList_))) ? 3 : 18);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((!((RepeatedField<int>)(chessCardIdList_)).Equals((RepeatedField<int>)(other.chessCardIdList_))) ? 2 : 16);
					break;
				case 12:
					num = ((((ZoneCultivateSelectScriptMsg)(this)).ScriptId == ((ZoneCultivateSelectScriptMsg)(other)).ScriptId) ? 19 : 1);
					break;
				case 5:
					num = ((((ZoneCultivateSelectScriptMsg)(this)).Difficulty != ((ZoneCultivateSelectScriptMsg)(other)).Difficulty) ? 15 : 4);
					break;
				case 10:
					return (byte)(0) != 0;
				case 9:
					num = ((other != this) ? 12 : 8);
					break;
				case 16:
					num = ((!((RepeatedField<int>)(assistCardList_)).Equals((RepeatedField<int>)(other.assistCardList_))) ? 6 : 14);
					break;
				case 2:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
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
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateSelectScriptMsg)(this)).SkipConsumePhysical.GetHashCode()));
					goto IL_0183;
				case 1:
					if (((ZoneCultivateSelectScriptMsg)(this)).ChessBagId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00fe;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateSelectScriptMsg)(this)).ScriptId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0062;
				case 2:
					num2 = ExprUtility.Xor((num2), (chessCardIdList_.GetHashCode()));
					num2 ^= assistCardList_.GetHashCode();
					num2 ^= characterIpIdList_.GetHashCode();
					num2 ^= memoryCardIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					if (((ZoneCultivateSelectScriptMsg)(this)).Difficulty != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01b1;
				case 0:
					num2 ^= ((ZoneCultivateSelectScriptMsg)(this)).ChessBagId.GetHashCode();
					goto IL_00fe;
				case 8:
					num2 ^= ((ZoneCultivateSelectScriptMsg)(this)).ScriptId.GetHashCode();
					goto IL_0062;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((ZoneCultivateSelectScriptMsg)(this)).SkipConsumePhysical != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0183;
				case 4:
					{
						num2 ^= ((ZoneCultivateSelectScriptMsg)(this)).Difficulty.GetHashCode();
						goto IL_01b1;
					}
					IL_0183:
					num = 6;
					continue;
					IL_01b1:
					num = 2;
					continue;
					IL_00fe:
					num = 5;
					continue;
					IL_0062:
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
						goto __obf_state_795_default;
			__obf_state_795_4:
				((RepeatedField<int>)(chessCardIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_chessCardIdList_codec));
				((RepeatedField<int>)(assistCardList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_assistCardList_codec));
				((RepeatedField<int>)(characterIpIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_characterIpIdList_codec));
				((RepeatedField<int>)(memoryCardIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_memoryCardIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_795_3;
				}
				return;
			__obf_state_795_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSelectScriptMsg)(this)).ScriptId));
				goto IL_0039;
			__obf_state_795_default:
				if (((ZoneCultivateSelectScriptMsg)(this)).ScriptId != 0)
				{
					goto __obf_state_795_1;
				}
				goto IL_0039;
			__obf_state_795_6:
				if (((ZoneCultivateSelectScriptMsg)(this)).Difficulty != 0)
				{
					goto __obf_state_795_9;
				}
				goto IL_0147;
			__obf_state_795_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSelectScriptMsg)(this)).Difficulty));
				goto IL_0147;
			__obf_state_795_8:
				if (((ZoneCultivateSelectScriptMsg)(this)).ChessBagId != 0)
				{
					goto __obf_state_795_0;
				}
				goto IL_010e;
			__obf_state_795_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSelectScriptMsg)(this)).ChessBagId));
				goto IL_010e;
			__obf_state_795_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSelectScriptMsg)(this)).SkipConsumePhysical));
				goto IL_01e4;
			__obf_state_795_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_795_2:
				{
					if (((ZoneCultivateSelectScriptMsg)(this)).SkipConsumePhysical != 0)
					{
						goto __obf_state_795_7;
					}
					goto IL_01e4;
				}
			IL_01e4:
				goto __obf_state_795_6;
			IL_010e:
				goto __obf_state_795_2;
			IL_0039:
				goto __obf_state_795_8;
			IL_0147:
				goto __obf_state_795_4;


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
					if (((ZoneCultivateSelectScriptMsg)(this)).ScriptId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_024f;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (((ZoneCultivateSelectScriptMsg)(this)).ChessBagId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0239;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateSelectScriptMsg)(this)).SkipConsumePhysical))));
					goto IL_006f;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateSelectScriptMsg)(this)).ChessBagId))));
					goto IL_0239;
				case 5:
					if (((ZoneCultivateSelectScriptMsg)(this)).SkipConsumePhysical != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006f;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSelectScriptMsg)(this)).Difficulty));
					goto IL_010e;
				case 8:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(chessCardIdList_)).CalculateSize((FieldCodec<int>)(_repeated_chessCardIdList_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(assistCardList_)).CalculateSize((FieldCodec<int>)(_repeated_assistCardList_codec))));
					num2 += ((RepeatedField<int>)(characterIpIdList_)).CalculateSize((FieldCodec<int>)(_repeated_characterIpIdList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(memoryCardIdList_)).CalculateSize((FieldCodec<int>)(_repeated_memoryCardIdList_codec))));
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 4:
					if (((ZoneCultivateSelectScriptMsg)(this)).Difficulty != 0)
					{
						num = 6;
						continue;
					}
					goto IL_010e;
				case 7:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSelectScriptMsg)(this)).ScriptId))));
						goto IL_024f;
					}
					IL_0239:
					num = 5;
					continue;
					IL_010e:
					num = 8;
					continue;
					IL_006f:
					num = 4;
					continue;
					IL_024f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSelectScriptMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_796_default;
			__obf_state_796_4:
				((ZoneCultivateSelectScriptMsg)(this)).SkipConsumePhysical = (((ZoneCultivateSelectScriptMsg)(other)).SkipConsumePhysical);
				goto IL_0137;
			__obf_state_796_0:
				if (((ZoneCultivateSelectScriptMsg)(other)).SkipConsumePhysical != 0)
				{
					goto __obf_state_796_4;
				}
				goto IL_0137;
			__obf_state_796_3:
				if (((ZoneCultivateSelectScriptMsg)(other)).ChessBagId != 0)
				{
					goto __obf_state_796_7;
				}
				goto IL_0065;
			__obf_state_796_1:
				((ZoneCultivateSelectScriptMsg)(this)).Difficulty = (((ZoneCultivateSelectScriptMsg)(other)).Difficulty);
				goto IL_0116;
			__obf_state_796_6:
				((ZoneCultivateSelectScriptMsg)(this)).ScriptId = (((ZoneCultivateSelectScriptMsg)(other)).ScriptId);
				goto IL_012c;
			__obf_state_796_default:
				if (((ZoneCultivateSelectScriptMsg)(other)).ScriptId != 0)
				{
					goto __obf_state_796_6;
				}
				goto IL_012c;
			__obf_state_796_7:
				((ZoneCultivateSelectScriptMsg)(this)).ChessBagId = (((ZoneCultivateSelectScriptMsg)(other)).ChessBagId);
				goto IL_0065;
			__obf_state_796_5:
				if (((ZoneCultivateSelectScriptMsg)(other)).Difficulty != 0)
				{
					goto __obf_state_796_1;
				}
				goto IL_0116;
			__obf_state_796_8:
				{
					((RepeatedField<int>)(chessCardIdList_)).Add((IEnumerable<int>)(other.chessCardIdList_));
					((RepeatedField<int>)(assistCardList_)).Add((IEnumerable<int>)(other.assistCardList_));
					((RepeatedField<int>)(characterIpIdList_)).Add((IEnumerable<int>)(other.characterIpIdList_));
					((RepeatedField<int>)(memoryCardIdList_)).Add((IEnumerable<int>)(other.memoryCardIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0137:
				goto __obf_state_796_5;
			IL_012c:
				goto __obf_state_796_3;
			IL_0116:
				goto __obf_state_796_8;
			IL_0065:
				goto __obf_state_796_0;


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
					case 16:
						num = ((num2 <= (uint)(112)) ? 22 : 15);
						continue;
					case 9:
						((RepeatedField<int>)(chessCardIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_chessCardIdList_codec));
						break;
					case 13:
						if (num2 != (uint)32)
						{
							goto IL_0165;
						}
						num = 19;
						continue;
					case 21:
						((RepeatedField<int>)(memoryCardIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_memoryCardIdList_codec));
						break;
					case 7:
						if (num2 != (uint)ExprUtility.Add((-171522565), (171522685)))
						{
							num = 18;
							continue;
						}
						goto IL_011c;
					case 18:
						if (num2 == (uint)(122))
						{
							goto IL_011c;
						}
						goto IL_0165;
					case 0:
						((ZoneCultivateSelectScriptMsg)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						if (num2 != (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							num = 24;
							continue;
						}
						goto IL_0263;
					case 11:
						num = ((num2 <= (uint)32) ? 2 : 1);
						continue;
					case 6:
						if (num2 != (uint)(88))
						{
							num = 3;
							continue;
						}
						goto IL_00dd;
					case 20:
						((RepeatedField<int>)(characterIpIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_characterIpIdList_codec));
						break;
					case 15:
						if (num2 != (uint)(114))
						{
							num = 7;
							continue;
						}
						goto IL_0170;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)8) ? 8 : 10);
						continue;
					case 24:
						if (num2 != (uint)98)
						{
							num = 5;
							continue;
						}
						goto IL_0263;
					case 19:
						((ZoneCultivateSelectScriptMsg)(this)).SkipConsumePhysical = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)(40)) ? 6 : 0);
						continue;
					case 5:
						if (num2 != (uint)(112))
						{
							goto IL_0165;
						}
						goto IL_0170;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 17;
							continue;
						}
						return;
					case 3:
						if (num2 == (uint)90)
						{
							goto IL_00dd;
						}
						goto IL_0165;
					case 8:
						((ZoneCultivateSelectScriptMsg)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((ZoneCultivateSelectScriptMsg)(this)).ChessBagId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 == (uint)16) ? 23 : 13);
						continue;
					case 12:
						((RepeatedField<int>)(assistCardList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_assistCardList_codec));
						break;
					default:
						{
							num = ((num2 > (uint)90) ? 16 : 11);
							continue;
						}
						IL_0165:
						num = 14;
						continue;
						IL_0263:
						num = 12;
						continue;
						IL_011c:
						num = 21;
						continue;
						IL_0170:
						num = 20;
						continue;
						IL_00dd:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
