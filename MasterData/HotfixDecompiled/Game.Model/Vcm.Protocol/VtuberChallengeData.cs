namespace Vcm.Protocol
{
	public sealed class VtuberChallengeData : IMessage<VtuberChallengeData>, IMessage, IEquatable<VtuberChallengeData>, IDeepCloneable<VtuberChallengeData>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<VtuberChallengeData> _parser = new MessageParser<VtuberChallengeData>(() => new VtuberChallengeData());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int LevelNameFieldNumber = 3;

		private string levelName_ = "";

		public const int TrashTalkFieldNumber = 4;

		private string trashTalk_ = "";

		public const int GloryMemoryIdFieldNumber = 6;

		private int gloryMemoryId_;

		public const int UpdateTimeFieldNumber = 7;

		private long updateTime_;

		public const int ChessboardIdFieldNumber = 8;

		private int chessboardId_;

		public const int EntryListFieldNumber = 21;

		private static readonly FieldCodec<VtuberChallengeEntryData> _repeated_entryList_codec = FieldCodec.ForMessage(((uint)170), (MessageParser<VtuberChallengeEntryData>)(VtuberChallengeEntryData.Parser));

		private readonly RepeatedField<VtuberChallengeEntryData> entryList_ = new RepeatedField<VtuberChallengeEntryData>();

		[DebuggerNonUserCode]
		public static MessageParser<VtuberChallengeData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[137];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => VtuberChallengeData.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string LevelName
		{
			get
			{
				return levelName_;
			}
			set
			{
				levelName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TrashTalk
		{
			get
			{
				return trashTalk_;
			}
			set
			{
				trashTalk_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int GloryMemoryId
		{
			get
			{
				return gloryMemoryId_;
			}
			set
			{
				gloryMemoryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long UpdateTime
		{
			get
			{
				return updateTime_;
			}
			set
			{
				updateTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChessboardId
		{
			get
			{
				return chessboardId_;
			}
			set
			{
				chessboardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<VtuberChallengeEntryData> EntryList => entryList_;

		[DebuggerNonUserCode]
		public VtuberChallengeData()
		{
		}

		[DebuggerNonUserCode]
		public VtuberChallengeData(VtuberChallengeData other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			levelName_ = other.levelName_;
			trashTalk_ = other.trashTalk_;
			gloryMemoryId_ = other.gloryMemoryId_;
			updateTime_ = other.updateTime_;
			chessboardId_ = other.chessboardId_;
			entryList_ = ((RepeatedField<VtuberChallengeEntryData>)(other.entryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public VtuberChallengeData Clone()
		{
			return new VtuberChallengeData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((VtuberChallengeData)(this)).Equals((VtuberChallengeData)(other as VtuberChallengeData));
		}

		[DebuggerNonUserCode]
		public bool Equals(VtuberChallengeData other)
		{
			int num = ((other == null) ? 11 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 12:
					num = ((((VtuberChallengeData)(this)).ChessboardId == ((VtuberChallengeData)(other)).ChessboardId) ? 5 : 7);
					break;
				case 2:
					return (byte)(1) != 0;
				case 14:
					return (byte)(0) != 0;
				case 15:
					num = ((((VtuberChallengeData)(this)).UpdateTime == ((VtuberChallengeData)(other)).UpdateTime) ? 12 : 10);
					break;
				case 17:
					return (byte)(0) != 0;
				case 4:
					num = ((!(((VtuberChallengeData)(this)).TrashTalk != ((VtuberChallengeData)(other)).TrashTalk)) ? 8 : 9);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 16:
					num = ((!(((VtuberChallengeData)(this)).LevelName != ((VtuberChallengeData)(other)).LevelName)) ? 4 : 17);
					break;
				case 0:
					num = ((other == this) ? 2 : 13);
					break;
				case 5:
					num = ((!((RepeatedField<VtuberChallengeEntryData>)(entryList_)).Equals((RepeatedField<VtuberChallengeEntryData>)(other.entryList_))) ? 14 : 6);
					break;
				case 8:
					num = ((((VtuberChallengeData)(this)).GloryMemoryId == ((VtuberChallengeData)(other)).GloryMemoryId) ? 15 : 3);
					break;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((((VtuberChallengeData)(this)).VtuberIpId == ((VtuberChallengeData)(other)).VtuberIpId) ? 16 : 1);
					break;
				case 6:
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
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 12:
					if (((VtuberChallengeData)(this)).GloryMemoryId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0051;
				case 3:
					num2 = ExprUtility.Xor((num2), (((VtuberChallengeData)(this)).UpdateTime.GetHashCode()));
					goto IL_0135;
				case 10:
					num2 ^= ((VtuberChallengeData)(this)).GloryMemoryId.GetHashCode();
					goto IL_0051;
				default:
					num2 = 1;
					if (((VtuberChallengeData)(this)).VtuberIpId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0239;
				case 11:
					num2 ^= ((VtuberChallengeData)(this)).VtuberIpId.GetHashCode();
					goto IL_0239;
				case 6:
					if (((VtuberChallengeData)(this)).ChessboardId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0152;
				case 13:
					num2 ^= ((VtuberChallengeData)(this)).TrashTalk.GetHashCode();
					goto IL_0214;
				case 8:
					if (((VtuberChallengeData)(this)).TrashTalk.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0214;
				case 2:
					num2 ^= ((VtuberChallengeData)(this)).ChessboardId.GetHashCode();
					goto IL_0152;
				case 5:
					num2 = ExprUtility.Xor((num2), (((VtuberChallengeData)(this)).LevelName.GetHashCode()));
					goto IL_0059;
				case 0:
					num2 = ExprUtility.Xor((num2), (entryList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					if (((VtuberChallengeData)(this)).UpdateTime != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0135;
				case 9:
					{
						if (((VtuberChallengeData)(this)).LevelName.Length != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0059;
					}
					IL_0135:
					num = 6;
					continue;
					IL_0059:
					num = 8;
					continue;
					IL_0214:
					num = 12;
					continue;
					IL_0152:
					num = 0;
					continue;
					IL_0051:
					num = 4;
					continue;
					IL_0239:
					num = 9;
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
						goto __obf_state_265_default;
			__obf_state_265_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_265_4:
				if (((VtuberChallengeData)(this)).ChessboardId != 0)
				{
					goto __obf_state_265_0;
				}
				goto IL_027c;
			__obf_state_265_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((VtuberChallengeData)(this)).ChessboardId));
				goto IL_027c;
			__obf_state_265_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((VtuberChallengeData)(this)).TrashTalk));
				goto IL_00ac;
			__obf_state_265_9:
				if (((VtuberChallengeData)(this)).TrashTalk.Length != 0)
				{
					goto __obf_state_265_7;
				}
				goto IL_00ac;
			__obf_state_265_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((VtuberChallengeData)(this)).VtuberIpId));
				goto IL_01f4;
			__obf_state_265_10:
				if (((VtuberChallengeData)(this)).GloryMemoryId != 0)
				{
					goto __obf_state_265_13;
				}
				goto IL_01de;
			__obf_state_265_2:
				((RepeatedField<VtuberChallengeEntryData>)(entryList_)).WriteTo(ref output, (FieldCodec<VtuberChallengeEntryData>)(_repeated_entryList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_265_6;
				}
				return;
			__obf_state_265_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((VtuberChallengeData)(this)).LevelName));
				goto IL_00ea;
			__obf_state_265_3:
				if (((VtuberChallengeData)(this)).LevelName.Length != 0)
				{
					goto __obf_state_265_1;
				}
				goto IL_00ea;
			__obf_state_265_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((VtuberChallengeData)(this)).UpdateTime));
				goto IL_0292;
			__obf_state_265_default:
				if (((VtuberChallengeData)(this)).VtuberIpId != 0)
				{
					goto __obf_state_265_5;
				}
				goto IL_01f4;
			__obf_state_265_12:
				if (((VtuberChallengeData)(this)).UpdateTime != 0L)
				{
					goto __obf_state_265_11;
				}
				goto IL_0292;
			__obf_state_265_13:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((VtuberChallengeData)(this)).GloryMemoryId));
					goto IL_01de;
				}
			IL_00ac:
				goto __obf_state_265_10;
			IL_0292:
				goto __obf_state_265_4;
			IL_00ea:
				goto __obf_state_265_9;
			IL_01de:
				goto __obf_state_265_12;
			IL_01f4:
				goto __obf_state_265_3;
			IL_027c:
				goto __obf_state_265_2;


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
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((VtuberChallengeData)(this)).ChessboardId));
					goto IL_0200;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((VtuberChallengeData)(this)).UpdateTime));
					goto IL_01b6;
				case 10:
					if (((VtuberChallengeData)(this)).GloryMemoryId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00ce;
				case 3:
					if (((VtuberChallengeData)(this)).LevelName.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00c3;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((VtuberChallengeData)(this)).TrashTalk));
					goto IL_02a3;
				case 12:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((VtuberChallengeData)(this)).GloryMemoryId));
					goto IL_00ce;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((VtuberChallengeData)(this)).LevelName))));
					goto IL_00c3;
				case 9:
					if (((VtuberChallengeData)(this)).TrashTalk.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02a3;
				case 8:
					if (((VtuberChallengeData)(this)).UpdateTime != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_01b6;
				default:
					num2 = 0;
					if (((VtuberChallengeData)(this)).VtuberIpId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_02ae;
				case 4:
					num2 = ExprUtility.Add((num2), (((RepeatedField<VtuberChallengeEntryData>)(entryList_)).CalculateSize((FieldCodec<VtuberChallengeEntryData>)(_repeated_entryList_codec))));
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 1:
					if (((VtuberChallengeData)(this)).ChessboardId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0200;
				case 11:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((VtuberChallengeData)(this)).VtuberIpId));
						goto IL_02ae;
					}
					IL_0200:
					num = 4;
					continue;
					IL_00ce:
					num = 8;
					continue;
					IL_02ae:
					num = 3;
					continue;
					IL_01b6:
					num = 1;
					continue;
					IL_02a3:
					num = 10;
					continue;
					IL_00c3:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(VtuberChallengeData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_266_default;
			__obf_state_266_12:
				if (((VtuberChallengeData)(other)).UpdateTime != 0L)
				{
					goto __obf_state_266_5;
				}
				goto IL_00bb;
			__obf_state_266_2:
				if (((VtuberChallengeData)(other)).LevelName.Length != 0)
				{
					goto __obf_state_266_11;
				}
				goto IL_00d6;
			__obf_state_266_10:
				if (((VtuberChallengeData)(other)).GloryMemoryId != 0)
				{
					goto __obf_state_266_1;
				}
				goto IL_005c;
			__obf_state_266_11:
				((VtuberChallengeData)(this)).LevelName = (string)(((VtuberChallengeData)(other)).LevelName);
				goto IL_00d6;
			__obf_state_266_5:
				((VtuberChallengeData)(this)).UpdateTime = (((VtuberChallengeData)(other)).UpdateTime);
				goto IL_00bb;
			__obf_state_266_1:
				((VtuberChallengeData)(this)).GloryMemoryId = (((VtuberChallengeData)(other)).GloryMemoryId);
				goto IL_005c;
			__obf_state_266_8:
				if (((VtuberChallengeData)(other)).ChessboardId != 0)
				{
					goto __obf_state_266_9;
				}
				goto IL_00cb;
			__obf_state_266_4:
				((VtuberChallengeData)(this)).VtuberIpId = (((VtuberChallengeData)(other)).VtuberIpId);
				goto IL_01a6;
			__obf_state_266_3:
				if (((VtuberChallengeData)(other)).TrashTalk.Length != 0)
				{
					goto __obf_state_266_6;
				}
				goto IL_01b1;
			__obf_state_266_6:
				((VtuberChallengeData)(this)).TrashTalk = (string)(((VtuberChallengeData)(other)).TrashTalk);
				goto IL_01b1;
			__obf_state_266_default:
				if (((VtuberChallengeData)(other)).VtuberIpId != 0)
				{
					goto __obf_state_266_4;
				}
				goto IL_01a6;
			__obf_state_266_9:
				((VtuberChallengeData)(this)).ChessboardId = (((VtuberChallengeData)(other)).ChessboardId);
				goto IL_00cb;
			__obf_state_266_0:
				{
					((RepeatedField<VtuberChallengeEntryData>)(entryList_)).Add((IEnumerable<VtuberChallengeEntryData>)(other.entryList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00bb:
				goto __obf_state_266_8;
			IL_01b1:
				goto __obf_state_266_10;
			IL_01a6:
				goto __obf_state_266_2;
			IL_00d6:
				goto __obf_state_266_3;
			IL_00cb:
				goto __obf_state_266_0;
			IL_005c:
				goto __obf_state_266_12;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						num = ((num2 > (uint)56) ? 1 : 13);
						continue;
					case 1:
						num = ((num2 != (uint)64) ? 16 : 2);
						continue;
					case 12:
						((VtuberChallengeData)(this)).TrashTalk = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						num = ((num2 != (uint)8) ? 10 : 7);
						continue;
					case 6:
						((VtuberChallengeData)(this)).GloryMemoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if (num2 == (uint)170)
						{
							num = 0;
							continue;
						}
						goto IL_007a;
					case 10:
						num = ((num2 != (uint)(26)) ? 5 : 15);
						continue;
					case 0:
						((RepeatedField<VtuberChallengeEntryData>)(entryList_)).AddEntriesFrom(ref input, (FieldCodec<VtuberChallengeEntryData>)(_repeated_entryList_codec));
						break;
					case 11:
						((VtuberChallengeData)(this)).UpdateTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 7:
						((VtuberChallengeData)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 6 : 3);
						continue;
					case 2:
						((VtuberChallengeData)(this)).ChessboardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)34) ? 14 : 4);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 17;
							continue;
						}
						return;
					case 5:
						if (num2 != (uint)34)
						{
							goto IL_007a;
						}
						num = 12;
						continue;
					case 3:
						if (num2 != (uint)56)
						{
							goto IL_007a;
						}
						num = 11;
						continue;
					case 15:
						{
							((VtuberChallengeData)(this)).LevelName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_007a:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
