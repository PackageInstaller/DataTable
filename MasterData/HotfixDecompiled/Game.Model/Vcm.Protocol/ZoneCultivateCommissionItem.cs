namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionItem : IMessage<ZoneCultivateCommissionItem>, IMessage, IEquatable<ZoneCultivateCommissionItem>, IDeepCloneable<ZoneCultivateCommissionItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionItem> _parser = new MessageParser<ZoneCultivateCommissionItem>(() => new ZoneCultivateCommissionItem());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int StatusFieldNumber = 2;

		private int status_;

		public const int StartTsFieldNumber = 3;

		private long startTs_;

		public const int FinishTsFieldNumber = 4;

		private long finishTs_;

		public const int DifficultyFieldNumber = 5;

		private int difficulty_;

		public const int ChessBagIdFieldNumber = 6;

		private int chessBagId_;

		public const int PregenRewardFieldNumber = 7;

		private ZoneCommissionPregenReward pregenReward_;

		public const int CharacterIpIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_characterIpIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> characterIpIdList_;

		public const int MemoryCardIdListFieldNumber = 12;

		private static readonly FieldCodec<long> _repeated_memoryCardIdList_codec = FieldCodec.ForInt64(((uint)98));

		private readonly RepeatedField<long> memoryCardIdList_;

		public const int AssistCardIdListFieldNumber = 13;

		private static readonly FieldCodec<int> _repeated_assistCardIdList_codec = FieldCodec.ForInt32(((uint)106));

		private readonly RepeatedField<int> assistCardIdList_;

		public const int ChessCardIdListFieldNumber = 14;

		private static readonly FieldCodec<int> _repeated_chessCardIdList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((1108619749), (-1108619635))));

		private readonly RepeatedField<int> chessCardIdList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1486725447), (560341243))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionItem.Descriptor;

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
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long StartTs
		{
			get
			{
				return startTs_;
			}
			set
			{
				startTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long FinishTs
		{
			get
			{
				return finishTs_;
			}
			set
			{
				finishTs_ = value;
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
		public ZoneCommissionPregenReward PregenReward
		{
			get
			{
				return pregenReward_;
			}
			set
			{
				pregenReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> CharacterIpIdList => characterIpIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<long> MemoryCardIdList => memoryCardIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> AssistCardIdList => assistCardIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ChessCardIdList => chessCardIdList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionItem()
		{
			characterIpIdList_ = new RepeatedField<int>();
			memoryCardIdList_ = new RepeatedField<long>();
			assistCardIdList_ = new RepeatedField<int>();
			chessCardIdList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionItem(ZoneCultivateCommissionItem other)
		{
			int num = 2;
			ZoneCultivateCommissionItem zoneCultivateCommissionItem3 = default;
			ZoneCultivateCommissionItem zoneCultivateCommissionItem = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCommissionItem zoneCultivateCommissionItem2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCultivateCommissionItem2 = zoneCultivateCommissionItem3;
					obj2 = null;
					goto IL_00b1;
				case 1:
					zoneCultivateCommissionItem2 = zoneCultivateCommissionItem3;
					obj2 = ((ZoneCommissionPregenReward)(other.pregenReward_)).Clone();
					goto IL_00b1;
				case 3:
					{
						zoneCultivateCommissionItem.pregenReward_ = (ZoneCommissionPregenReward)obj;
						characterIpIdList_ = ((RepeatedField<int>)(other.characterIpIdList_)).Clone();
						memoryCardIdList_ = ((RepeatedField<long>)(other.memoryCardIdList_)).Clone();
						assistCardIdList_ = ((RepeatedField<int>)(other.assistCardIdList_)).Clone();
						chessCardIdList_ = ((RepeatedField<int>)(other.chessCardIdList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00b1:
					obj = obj2;
					zoneCultivateCommissionItem = zoneCultivateCommissionItem2;
					num = 3;
					continue;
				}
				this..ctor();
				scriptId_ = other.scriptId_;
				status_ = other.status_;
				startTs_ = other.startTs_;
				finishTs_ = other.finishTs_;
				difficulty_ = other.difficulty_;
				chessBagId_ = other.chessBagId_;
				if (other.pregenReward_ == null)
				{
					zoneCultivateCommissionItem3 = this;
					num = 0;
				}
				else
				{
					zoneCultivateCommissionItem3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionItem Clone()
		{
			return new ZoneCultivateCommissionItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionItem)(this)).Equals((ZoneCultivateCommissionItem)(other as ZoneCultivateCommissionItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionItem other)
		{
			int num = ((other != null) ? 21 : 15);
			while (true)
			{
				switch (num)
				{
				case 22:
					num = ((((ZoneCultivateCommissionItem)(this)).StartTs != ((ZoneCultivateCommissionItem)(other)).StartTs) ? 6 : 0);
					break;
				case 1:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneCultivateCommissionItem)(this)).ChessBagId != ((ZoneCultivateCommissionItem)(other)).ChessBagId) ? 24 : 17);
					break;
				case 16:
					num = (((RepeatedField<int>)(assistCardIdList_)).Equals((RepeatedField<int>)(other.assistCardIdList_)) ? 18 : 13);
					break;
				case 3:
					return (byte)(0) != 0;
				case 10:
					num = ((((ZoneCultivateCommissionItem)(this)).Difficulty != ((ZoneCultivateCommissionItem)(other)).Difficulty) ? 3 : 4);
					break;
				case 20:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 8:
					num = (((RepeatedField<long>)(memoryCardIdList_)).Equals((RepeatedField<long>)(other.memoryCardIdList_)) ? 16 : 14);
					break;
				case 21:
					num = ((other == this) ? 1 : 25);
					break;
				case 24:
					return (byte)(0) != 0;
				case 17:
					num = (object.Equals(((ZoneCultivateCommissionItem)(this)).PregenReward, ((ZoneCultivateCommissionItem)(other)).PregenReward) ? 19 : 23);
					break;
				default:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 25:
					num = ((((ZoneCultivateCommissionItem)(this)).ScriptId == ((ZoneCultivateCommissionItem)(other)).ScriptId) ? 5 : 20);
					break;
				case 19:
					num = (((RepeatedField<int>)(characterIpIdList_)).Equals((RepeatedField<int>)(other.characterIpIdList_)) ? 8 : 12);
					break;
				case 18:
					num = (((RepeatedField<int>)(chessCardIdList_)).Equals((RepeatedField<int>)(other.chessCardIdList_)) ? 9 : 7);
					break;
				case 5:
					num = ((((ZoneCultivateCommissionItem)(this)).Status == ((ZoneCultivateCommissionItem)(other)).Status) ? 22 : 2);
					break;
				case 0:
					num = ((((ZoneCultivateCommissionItem)(this)).FinishTs != ((ZoneCultivateCommissionItem)(other)).FinishTs) ? 11 : 10);
					break;
				case 14:
					return (byte)(0) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (((ZoneCultivateCommissionItem)(this)).ChessBagId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01d6;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCommissionItem)(this)).FinishTs.GetHashCode()));
					goto IL_00a2;
				case 12:
					if (((ZoneCultivateCommissionItem)(this)).Status != 0)
					{
						num = 8;
						continue;
					}
					goto IL_025e;
				case 3:
					num2 = ExprUtility.Xor((num2), (characterIpIdList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (memoryCardIdList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (assistCardIdList_.GetHashCode()));
					num2 ^= chessCardIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 11:
					num2 ^= ((ZoneCultivateCommissionItem)(this)).ChessBagId.GetHashCode();
					goto IL_01d6;
				case 2:
					num2 ^= ((ZoneCultivateCommissionItem)(this)).StartTs.GetHashCode();
					goto IL_017b;
				case 8:
					num2 ^= ((ZoneCultivateCommissionItem)(this)).Status.GetHashCode();
					goto IL_025e;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCommissionItem)(this)).ScriptId.GetHashCode()));
					goto IL_0253;
				default:
					num2 = 1;
					if (((ZoneCultivateCommissionItem)(this)).ScriptId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0253;
				case 7:
					if (((ZoneCultivateCommissionItem)(this)).FinishTs != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_00a2;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((ZoneCultivateCommissionItem)(this)).StartTs != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_017b;
				case 9:
					if (((ZoneCultivateCommissionItem)(this)).Difficulty != 0)
					{
						num = 5;
						continue;
					}
					goto IL_008c;
				case 14:
					num2 ^= ((ZoneCultivateCommissionItem)(this)).PregenReward.GetHashCode();
					goto IL_021e;
				case 5:
					num2 ^= ((ZoneCultivateCommissionItem)(this)).Difficulty.GetHashCode();
					goto IL_008c;
				case 4:
					{
						if (pregenReward_ != null)
						{
							num = 14;
							continue;
						}
						goto IL_021e;
					}
					IL_021e:
					num = 3;
					continue;
					IL_01d6:
					num = 4;
					continue;
					IL_008c:
					num = 15;
					continue;
					IL_025e:
					num = 6;
					continue;
					IL_00a2:
					num = 9;
					continue;
					IL_0253:
					num = 12;
					continue;
					IL_017b:
					num = 7;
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
						goto __obf_state_844_default;
			__obf_state_844_4:
				if (((ZoneCultivateCommissionItem)(this)).Status != 0)
				{
					goto __obf_state_844_11;
				}
				goto IL_01f6;
			__obf_state_844_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionItem)(this)).ChessBagId));
				goto IL_032e;
			__obf_state_844_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneCultivateCommissionItem)(this)).FinishTs));
				goto IL_01e0;
			__obf_state_844_7:
				if (((ZoneCultivateCommissionItem)(this)).FinishTs != 0L)
				{
					goto __obf_state_844_5;
				}
				goto IL_01e0;
			__obf_state_844_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_844_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionItem)(this)).ScriptId));
				goto IL_0136;
			__obf_state_844_1:
				((RepeatedField<int>)(characterIpIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_characterIpIdList_codec));
				((RepeatedField<long>)(memoryCardIdList_)).WriteTo(ref output, (FieldCodec<long>)(_repeated_memoryCardIdList_codec));
				((RepeatedField<int>)(assistCardIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_assistCardIdList_codec));
				((RepeatedField<int>)(chessCardIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_chessCardIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_844_3;
				}
				return;
			__obf_state_844_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCommissionItem)(this)).PregenReward));
				goto IL_02e9;
			__obf_state_844_2:
				if (((ZoneCultivateCommissionItem)(this)).Difficulty != 0)
				{
					goto __obf_state_844_14;
				}
				goto IL_02b3;
			__obf_state_844_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionItem)(this)).Status));
				goto IL_01f6;
			__obf_state_844_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionItem)(this)).Difficulty));
				goto IL_02b3;
			__obf_state_844_6:
				if (pregenReward_ != null)
				{
					goto __obf_state_844_13;
				}
				goto IL_02e9;
			__obf_state_844_default:
				if (((ZoneCultivateCommissionItem)(this)).ScriptId != 0)
				{
					goto __obf_state_844_12;
				}
				goto IL_0136;
			__obf_state_844_15:
				if (((ZoneCultivateCommissionItem)(this)).ChessBagId != 0)
				{
					goto __obf_state_844_0;
				}
				goto IL_032e;
			__obf_state_844_9:
				if (((ZoneCultivateCommissionItem)(this)).StartTs != 0L)
				{
					goto __obf_state_844_10;
				}
				goto IL_00ed;
			__obf_state_844_10:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneCultivateCommissionItem)(this)).StartTs));
					goto IL_00ed;
				}
			IL_01f6:
				goto __obf_state_844_9;
			IL_00ed:
				goto __obf_state_844_7;
			IL_01e0:
				goto __obf_state_844_2;
			IL_032e:
				goto __obf_state_844_6;
			IL_02b3:
				goto __obf_state_844_15;
			IL_02e9:
				goto __obf_state_844_1;
			IL_0136:
				goto __obf_state_844_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((ZoneCultivateCommissionItem)(this)).StartTs != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_02c7;
				default:
					num2 = 0;
					if (((ZoneCultivateCommissionItem)(this)).ScriptId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0154;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionItem)(this)).ScriptId));
					goto IL_0154;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(characterIpIdList_)).CalculateSize((FieldCodec<int>)(_repeated_characterIpIdList_codec))));
					num2 += ((RepeatedField<long>)(memoryCardIdList_)).CalculateSize((FieldCodec<long>)(_repeated_memoryCardIdList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(assistCardIdList_)).CalculateSize((FieldCodec<int>)(_repeated_assistCardIdList_codec))));
					num2 += ((RepeatedField<int>)(chessCardIdList_)).CalculateSize((FieldCodec<int>)(_repeated_chessCardIdList_codec));
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 15:
					if (((ZoneCultivateCommissionItem)(this)).FinishTs != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0353;
				case 2:
					if (pregenReward_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0274;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCommissionItem)(this)).PregenReward))));
					goto IL_0274;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionItem)(this)).Difficulty));
					goto IL_016a;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((ZoneCultivateCommissionItem)(this)).StartTs))));
					goto IL_02c7;
				case 0:
					if (((ZoneCultivateCommissionItem)(this)).ChessBagId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_02b1;
				case 7:
					if (((ZoneCultivateCommissionItem)(this)).Status != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0084;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionItem)(this)).Status))));
					goto IL_0084;
				case 8:
					if (((ZoneCultivateCommissionItem)(this)).Difficulty != 0)
					{
						num = 6;
						continue;
					}
					goto IL_016a;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((ZoneCultivateCommissionItem)(this)).FinishTs))));
					goto IL_0353;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionItem)(this)).ChessBagId))));
					goto IL_02b1;
				case 12:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0084:
					num = 4;
					continue;
					IL_02b1:
					num = 2;
					continue;
					IL_016a:
					num = 0;
					continue;
					IL_02c7:
					num = 15;
					continue;
					IL_0274:
					num = 3;
					continue;
					IL_0154:
					num = 7;
					continue;
					IL_0353:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_845_default;
			__obf_state_845_6:
				((ZoneCultivateCommissionItem)(this)).FinishTs = (((ZoneCultivateCommissionItem)(other)).FinishTs);
				goto IL_0250;
			__obf_state_845_13:
				((ZoneCultivateCommissionItem)(this)).Status = (((ZoneCultivateCommissionItem)(other)).Status);
				goto IL_005a;
			__obf_state_845_16:
				((ZoneCultivateCommissionItem)(this)).StartTs = (((ZoneCultivateCommissionItem)(other)).StartTs);
				goto IL_01e2;
			__obf_state_845_1:
				((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(this)).PregenReward)).MergeFrom((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(other)).PregenReward));
				goto IL_0138;
			__obf_state_845_7:
				if (((ZoneCultivateCommissionItem)(other)).Status != 0)
				{
					goto __obf_state_845_13;
				}
				goto IL_005a;
			__obf_state_845_default:
				if (((ZoneCultivateCommissionItem)(other)).ScriptId != 0)
				{
					goto __obf_state_845_14;
				}
				goto IL_00c4;
			__obf_state_845_10:
				if (pregenReward_ == null)
				{
					goto __obf_state_845_8;
				}
				goto IL_0225;
			__obf_state_845_15:
				if (((ZoneCultivateCommissionItem)(other)).StartTs != 0L)
				{
					goto __obf_state_845_16;
				}
				goto IL_01e2;
			__obf_state_845_14:
				((ZoneCultivateCommissionItem)(this)).ScriptId = (((ZoneCultivateCommissionItem)(other)).ScriptId);
				goto IL_00c4;
			__obf_state_845_3:
				if (((ZoneCultivateCommissionItem)(other)).FinishTs != 0L)
				{
					goto __obf_state_845_6;
				}
				goto IL_0250;
			__obf_state_845_5:
				((ZoneCultivateCommissionItem)(this)).ChessBagId = (((ZoneCultivateCommissionItem)(other)).ChessBagId);
				goto IL_0143;
			__obf_state_845_12:
				if (((ZoneCultivateCommissionItem)(other)).Difficulty != 0)
				{
					goto __obf_state_845_2;
				}
				goto IL_012d;
			__obf_state_845_2:
				((ZoneCultivateCommissionItem)(this)).Difficulty = (((ZoneCultivateCommissionItem)(other)).Difficulty);
				goto IL_012d;
			__obf_state_845_0:
				if (((ZoneCultivateCommissionItem)(other)).ChessBagId != 0)
				{
					goto __obf_state_845_5;
				}
				goto IL_0143;
			__obf_state_845_8:
				((ZoneCultivateCommissionItem)(this)).PregenReward = (ZoneCommissionPregenReward)(new ZoneCommissionPregenReward());
				goto IL_0225;
			__obf_state_845_4:
				if (other.pregenReward_ != null)
				{
					goto __obf_state_845_10;
				}
				goto IL_0138;
			__obf_state_845_11:
				{
					((RepeatedField<int>)(characterIpIdList_)).Add((IEnumerable<int>)(other.characterIpIdList_));
					((RepeatedField<long>)(memoryCardIdList_)).Add((IEnumerable<long>)(other.memoryCardIdList_));
					((RepeatedField<int>)(assistCardIdList_)).Add((IEnumerable<int>)(other.assistCardIdList_));
					((RepeatedField<int>)(chessCardIdList_)).Add((IEnumerable<int>)(other.chessCardIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0138:
				goto __obf_state_845_11;
			IL_012d:
				goto __obf_state_845_0;
			IL_0143:
				goto __obf_state_845_4;
			IL_01e2:
				goto __obf_state_845_3;
			IL_005a:
				goto __obf_state_845_15;
			IL_0225:
				goto __obf_state_845_1;
			IL_00c4:
				goto __obf_state_845_7;
			IL_0250:
				goto __obf_state_845_12;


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
					case 15:
						((RepeatedField<int>)(characterIpIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_characterIpIdList_codec));
						break;
					case 13:
						if (num2 != (uint)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							goto IL_03b8;
						}
						num = 16;
						continue;
					case 7:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_03b8;
						}
						num = 18;
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCommissionItem)(this)).PregenReward));
						break;
					case 35:
						if (num2 == (uint)90)
						{
							goto IL_0377;
						}
						goto IL_03b8;
					case 10:
						num = ((num2 > (uint)(24)) ? 1 : 19);
						continue;
					case 34:
						if (num2 == (uint)(114))
						{
							goto IL_031a;
						}
						goto IL_03b8;
					case 28:
						if (num2 != (uint)104)
						{
							num = 26;
							continue;
						}
						goto IL_01bd;
					case 29:
						((ZoneCultivateCommissionItem)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						((RepeatedField<int>)(chessCardIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_chessCardIdList_codec));
						break;
					case 31:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							num = 4;
							continue;
						}
						goto IL_0262;
					case 22:
						num = ((num2 == (uint)32) ? 30 : 24);
						continue;
					case 30:
						((ZoneCultivateCommissionItem)(this)).FinishTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 11:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 33 : 13);
						continue;
					case 18:
						((ZoneCultivateCommissionItem)(this)).StartTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 19:
						num = ((num2 != (uint)8) ? 2 : 6);
						continue;
					case 27:
						if (num2 != (uint)(88))
						{
							num = 35;
							continue;
						}
						goto IL_0377;
					case 6:
						((ZoneCultivateCommissionItem)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						num = ((num2 <= (uint)106) ? 28 : 9);
						continue;
					case 33:
						((ZoneCultivateCommissionItem)(this)).ChessBagId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 == (uint)98)
						{
							goto IL_0262;
						}
						goto IL_03b8;
					case 25:
						((RepeatedField<long>)(memoryCardIdList_)).AddEntriesFrom(ref input, (FieldCodec<long>)(_repeated_memoryCardIdList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 20;
							continue;
						}
						return;
					case 24:
						if (num2 != (uint)(40))
						{
							goto IL_03b8;
						}
						num = 17;
						continue;
					case 26:
						if (num2 == (uint)106)
						{
							goto IL_01bd;
						}
						goto IL_03b8;
					case 2:
						num = ((num2 == (uint)16) ? 29 : 7);
						continue;
					case 0:
						num = ((num2 <= (uint)90) ? 27 : 31);
						continue;
					case 12:
						((RepeatedField<int>)(assistCardIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_assistCardIdList_codec));
						break;
					case 1:
						num = ((num2 > (uint)(40)) ? 11 : 22);
						continue;
					case 17:
						((ZoneCultivateCommissionItem)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if (pregenReward_ == null)
						{
							num = 21;
							continue;
						}
						goto IL_00a6;
					case 23:
						num = ((num2 > (uint)98) ? 14 : 0);
						continue;
					case 9:
						if (num2 != (uint)(112))
						{
							num = 34;
							continue;
						}
						goto IL_031a;
					case 21:
						((ZoneCultivateCommissionItem)(this)).PregenReward = (ZoneCommissionPregenReward)(new ZoneCommissionPregenReward());
						goto IL_00a6;
					default:
						{
							num = ((num2 > (uint)(58)) ? 23 : 10);
							continue;
						}
						IL_03b8:
						num = 8;
						continue;
						IL_0377:
						num = 15;
						continue;
						IL_00a6:
						num = 5;
						continue;
						IL_0262:
						num = 25;
						continue;
						IL_01bd:
						num = 12;
						continue;
						IL_031a:
						num = 32;
						continue;
					}
					break;
				}
			}
		}
	}
}
