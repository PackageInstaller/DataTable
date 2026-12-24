namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardDetailMsg : IMessage<ZoneMemoryCardDetailMsg>, IMessage, IEquatable<ZoneMemoryCardDetailMsg>, IDeepCloneable<ZoneMemoryCardDetailMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardDetailMsg> _parser = new MessageParser<ZoneMemoryCardDetailMsg>(() => new ZoneMemoryCardDetailMsg());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int RatingInfoFieldNumber = 2;

		private PlayerCultivateScriptRatingMsg ratingInfo_;

		public const int PointFieldNumber = 3;

		private int point_;

		public const int ScriptIdFieldNumber = 4;

		private int scriptId_;

		public const int RecordTimeMsFieldNumber = 6;

		private long recordTimeMs_;

		public const int CustomNameFieldNumber = 7;

		private string customName_;

		public const int IsFinalSuccessFieldNumber = 8;

		private int isFinalSuccess_;

		public const int PictureUrlFieldNumber = 9;

		private string pictureUrl_;

		public const int PictureMd5FieldNumber = 10;

		private string pictureMd5_;

		public const int MaxDurabilityFieldNumber = 11;

		private int maxDurability_;

		public const int IsFavoritedFieldNumber = 12;

		private int isFavorited_;

		public const int PictureFileSizeFieldNumber = 13;

		private int pictureFileSize_;

		public const int DurabilityFieldNumber = 14;

		private int durability_;

		public const int CardTextIdFieldNumber = 15;

		private int cardTextId_;

		public const int TeamNameFieldNumber = 16;

		private int teamName_;

		public const int EffectListFieldNumber = 31;

		private static readonly FieldCodec<ZoneMemoryCardEffectState> _repeated_effectList_codec = FieldCodec.ForMessage(((uint)250), (MessageParser<ZoneMemoryCardEffectState>)(ZoneMemoryCardEffectState.Parser));

		private readonly RepeatedField<ZoneMemoryCardEffectState> effectList_;

		public const int IpIdListFieldNumber = 32;

		private static readonly FieldCodec<int> _repeated_ipIdList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((1918948885), (-1918948627))));

		private readonly RepeatedField<int> ipIdList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardDetailMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1947922066), (-1947921941))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardDetailMsg.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptRatingMsg RatingInfo
		{
			get
			{
				return ratingInfo_;
			}
			set
			{
				ratingInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Point
		{
			get
			{
				return point_;
			}
			set
			{
				point_ = value;
			}
		}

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
		public long RecordTimeMs
		{
			get
			{
				return recordTimeMs_;
			}
			set
			{
				recordTimeMs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string CustomName
		{
			get
			{
				return customName_;
			}
			set
			{
				customName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int IsFinalSuccess
		{
			get
			{
				return isFinalSuccess_;
			}
			set
			{
				isFinalSuccess_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string PictureUrl
		{
			get
			{
				return pictureUrl_;
			}
			set
			{
				pictureUrl_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string PictureMd5
		{
			get
			{
				return pictureMd5_;
			}
			set
			{
				pictureMd5_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int MaxDurability
		{
			get
			{
				return maxDurability_;
			}
			set
			{
				maxDurability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsFavorited
		{
			get
			{
				return isFavorited_;
			}
			set
			{
				isFavorited_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PictureFileSize
		{
			get
			{
				return pictureFileSize_;
			}
			set
			{
				pictureFileSize_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Durability
		{
			get
			{
				return durability_;
			}
			set
			{
				durability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardTextId
		{
			get
			{
				return cardTextId_;
			}
			set
			{
				cardTextId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamName
		{
			get
			{
				return teamName_;
			}
			set
			{
				teamName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneMemoryCardEffectState> EffectList => effectList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> IpIdList => ipIdList_;

		[DebuggerNonUserCode]
		public ZoneMemoryCardDetailMsg()
		{
			customName_ = "";
			pictureUrl_ = "";
			pictureMd5_ = "";
			effectList_ = new RepeatedField<ZoneMemoryCardEffectState>();
			ipIdList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardDetailMsg(ZoneMemoryCardDetailMsg other)
		{
			int num = 3;
			ZoneMemoryCardDetailMsg zoneMemoryCardDetailMsg3 = default;
			ZoneMemoryCardDetailMsg zoneMemoryCardDetailMsg = default;
			object obj = default;
			while (true)
			{
				ZoneMemoryCardDetailMsg zoneMemoryCardDetailMsg2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					id_ = other.id_;
					if (other.ratingInfo_ == null)
					{
						zoneMemoryCardDetailMsg3 = this;
						num = 1;
					}
					else
					{
						zoneMemoryCardDetailMsg3 = this;
						num = 2;
					}
					break;
				case 2:
					zoneMemoryCardDetailMsg2 = zoneMemoryCardDetailMsg3;
					obj2 = ((PlayerCultivateScriptRatingMsg)(other.ratingInfo_)).Clone();
					goto IL_006c;
				case 1:
					zoneMemoryCardDetailMsg2 = zoneMemoryCardDetailMsg3;
					obj2 = null;
					goto IL_006c;
				case 0:
					{
						zoneMemoryCardDetailMsg.ratingInfo_ = (PlayerCultivateScriptRatingMsg)obj;
						point_ = other.point_;
						scriptId_ = other.scriptId_;
						recordTimeMs_ = other.recordTimeMs_;
						customName_ = other.customName_;
						isFinalSuccess_ = other.isFinalSuccess_;
						pictureUrl_ = other.pictureUrl_;
						pictureMd5_ = other.pictureMd5_;
						maxDurability_ = other.maxDurability_;
						isFavorited_ = other.isFavorited_;
						pictureFileSize_ = other.pictureFileSize_;
						durability_ = other.durability_;
						cardTextId_ = other.cardTextId_;
						teamName_ = other.teamName_;
						effectList_ = ((RepeatedField<ZoneMemoryCardEffectState>)(other.effectList_)).Clone();
						ipIdList_ = ((RepeatedField<int>)(other.ipIdList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					zoneMemoryCardDetailMsg = zoneMemoryCardDetailMsg2;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardDetailMsg Clone()
		{
			return new ZoneMemoryCardDetailMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardDetailMsg)(this)).Equals((ZoneMemoryCardDetailMsg)(other as ZoneMemoryCardDetailMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardDetailMsg other)
		{
			int num = ((other == null) ? 24 : 29);
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((((ZoneMemoryCardDetailMsg)(this)).CardTextId == ((ZoneMemoryCardDetailMsg)(other)).CardTextId) ? 28 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((!(((ZoneMemoryCardDetailMsg)(this)).PictureUrl != ((ZoneMemoryCardDetailMsg)(other)).PictureUrl)) ? 22 : 30);
					break;
				case 10:
					return (byte)(1) != 0;
				case 11:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneMemoryCardDetailMsg)(this)).Durability == ((ZoneMemoryCardDetailMsg)(other)).Durability) ? 14 : 3);
					break;
				case 28:
					num = ((((ZoneMemoryCardDetailMsg)(this)).TeamName != ((ZoneMemoryCardDetailMsg)(other)).TeamName) ? 34 : 9);
					break;
				case 0:
					return (byte)(0) != 0;
				case 36:
					num = ((((ZoneMemoryCardDetailMsg)(this)).MaxDurability != ((ZoneMemoryCardDetailMsg)(other)).MaxDurability) ? 1 : 18);
					break;
				case 16:
					return (byte)(0) != 0;
				case 29:
					num = ((other == this) ? 10 : 35);
					break;
				case 25:
					num = ((!((RepeatedField<int>)(ipIdList_)).Equals((RepeatedField<int>)(other.ipIdList_))) ? 27 : 17);
					break;
				case 2:
					return (byte)(0) != 0;
				case 34:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 37:
					num = ((((ZoneMemoryCardDetailMsg)(this)).ScriptId == ((ZoneMemoryCardDetailMsg)(other)).ScriptId) ? 31 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 18:
					num = ((((ZoneMemoryCardDetailMsg)(this)).IsFavorited == ((ZoneMemoryCardDetailMsg)(other)).IsFavorited) ? 33 : 0);
					break;
				case 32:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 35:
					num = ((((ZoneMemoryCardDetailMsg)(this)).Id != ((ZoneMemoryCardDetailMsg)(other)).Id) ? 16 : 19);
					break;
				case 26:
					num = ((((ZoneMemoryCardDetailMsg)(this)).IsFinalSuccess == ((ZoneMemoryCardDetailMsg)(other)).IsFinalSuccess) ? 8 : 12);
					break;
				default:
					return (byte)(0) != 0;
				case 19:
					num = ((!object.Equals(((ZoneMemoryCardDetailMsg)(this)).RatingInfo, ((ZoneMemoryCardDetailMsg)(other)).RatingInfo)) ? 21 : 15);
					break;
				case 33:
					num = ((((ZoneMemoryCardDetailMsg)(this)).PictureFileSize != ((ZoneMemoryCardDetailMsg)(other)).PictureFileSize) ? 32 : 13);
					break;
				case 30:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((ZoneMemoryCardDetailMsg)(this)).Point == ((ZoneMemoryCardDetailMsg)(other)).Point) ? 37 : 20);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 31:
					num = ((((ZoneMemoryCardDetailMsg)(this)).RecordTimeMs != ((ZoneMemoryCardDetailMsg)(other)).RecordTimeMs) ? 5 : 4);
					break;
				case 9:
					num = ((!((RepeatedField<ZoneMemoryCardEffectState>)(effectList_)).Equals((RepeatedField<ZoneMemoryCardEffectState>)(other.effectList_))) ? 11 : 25);
					break;
				case 4:
					num = ((!(((ZoneMemoryCardDetailMsg)(this)).CustomName != ((ZoneMemoryCardDetailMsg)(other)).CustomName)) ? 26 : 23);
					break;
				case 22:
					num = ((!(((ZoneMemoryCardDetailMsg)(this)).PictureMd5 != ((ZoneMemoryCardDetailMsg)(other)).PictureMd5)) ? 36 : 2);
					break;
				case 27:
					return (byte)(0) != 0;
				case 17:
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
				case 25:
					if (((ZoneMemoryCardDetailMsg)(this)).Point != 0)
					{
						num = 22;
						continue;
					}
					goto IL_02b3;
				case 7:
					if (((ZoneMemoryCardDetailMsg)(this)).CustomName.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_034a;
				case 30:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 31:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardDetailMsg)(this)).RecordTimeMs.GetHashCode()));
					goto IL_00d3;
				default:
					num2 = 1;
					if (((ZoneMemoryCardDetailMsg)(this)).Id != 0)
					{
						num = 23;
						continue;
					}
					goto IL_050d;
				case 28:
					if (((ZoneMemoryCardDetailMsg)(this)).TeamName != 0)
					{
						num = 8;
						continue;
					}
					goto IL_022f;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardDetailMsg)(this)).TeamName.GetHashCode()));
					goto IL_022f;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardDetailMsg)(this)).PictureFileSize.GetHashCode()));
					goto IL_01cf;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardDetailMsg)(this)).IsFinalSuccess.GetHashCode()));
					goto IL_0498;
				case 18:
					num2 ^= ((ZoneMemoryCardDetailMsg)(this)).Durability.GetHashCode();
					goto IL_0355;
				case 29:
					if (((ZoneMemoryCardDetailMsg)(this)).CardTextId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_00fc;
				case 23:
					num2 ^= ((ZoneMemoryCardDetailMsg)(this)).Id.GetHashCode();
					goto IL_050d;
				case 20:
					if (((ZoneMemoryCardDetailMsg)(this)).IsFavorited != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0502;
				case 0:
					if (((ZoneMemoryCardDetailMsg)(this)).Durability != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0355;
				case 15:
					if (((ZoneMemoryCardDetailMsg)(this)).RecordTimeMs != 0L)
					{
						num = 31;
						continue;
					}
					goto IL_00d3;
				case 12:
					num2 ^= effectList_.GetHashCode();
					num2 ^= ipIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 30;
						continue;
					}
					break;
				case 16:
					num2 ^= ((ZoneMemoryCardDetailMsg)(this)).IsFavorited.GetHashCode();
					goto IL_0502;
				case 4:
					if (((ZoneMemoryCardDetailMsg)(this)).PictureFileSize != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01cf;
				case 13:
					if (((ZoneMemoryCardDetailMsg)(this)).PictureUrl.Length != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0329;
				case 27:
					num2 ^= ((ZoneMemoryCardDetailMsg)(this)).PictureUrl.GetHashCode();
					goto IL_0329;
				case 19:
					if (ratingInfo_ != null)
					{
						num = 21;
						continue;
					}
					goto IL_0149;
				case 6:
					if (((ZoneMemoryCardDetailMsg)(this)).IsFinalSuccess != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0498;
				case 26:
					if (((ZoneMemoryCardDetailMsg)(this)).PictureMd5.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0257;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardDetailMsg)(this)).MaxDurability.GetHashCode()));
					goto IL_01ae;
				case 14:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardDetailMsg)(this)).CardTextId.GetHashCode()));
					goto IL_00fc;
				case 1:
					if (((ZoneMemoryCardDetailMsg)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01da;
				case 2:
					num2 ^= ((ZoneMemoryCardDetailMsg)(this)).ScriptId.GetHashCode();
					goto IL_01da;
				case 24:
					num2 ^= ((ZoneMemoryCardDetailMsg)(this)).CustomName.GetHashCode();
					goto IL_034a;
				case 17:
					if (((ZoneMemoryCardDetailMsg)(this)).MaxDurability != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01ae;
				case 22:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardDetailMsg)(this)).Point.GetHashCode()));
					goto IL_02b3;
				case 11:
					num2 ^= ((ZoneMemoryCardDetailMsg)(this)).PictureMd5.GetHashCode();
					goto IL_0257;
				case 21:
					{
						num2 ^= ((ZoneMemoryCardDetailMsg)(this)).RatingInfo.GetHashCode();
						goto IL_0149;
					}
					IL_01da:
					num = 15;
					continue;
					IL_01ae:
					num = 20;
					continue;
					IL_034a:
					num = 6;
					continue;
					IL_0257:
					num = 17;
					continue;
					IL_022f:
					num = 12;
					continue;
					IL_0149:
					num = 25;
					continue;
					IL_0329:
					num = 26;
					continue;
					IL_050d:
					num = 19;
					continue;
					IL_00d3:
					num = 7;
					continue;
					IL_0502:
					num = 4;
					continue;
					IL_02b3:
					num = 1;
					continue;
					IL_00fc:
					num = 28;
					continue;
					IL_0355:
					num = 29;
					continue;
					IL_0498:
					num = 13;
					continue;
					IL_01cf:
					num = 0;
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
						goto __obf_state_802_default;
			__obf_state_802_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneMemoryCardDetailMsg)(this)).RecordTimeMs));
				goto IL_0480;
			__obf_state_802_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).IsFinalSuccess));
				goto IL_036e;
			__obf_state_802_19:
				if (ratingInfo_ != null)
				{
					goto __obf_state_802_26;
				}
				goto IL_0363;
			__obf_state_802_25:
				if (((ZoneMemoryCardDetailMsg)(this)).MaxDurability != 0)
				{
					goto __obf_state_802_9;
				}
				goto IL_01ce;
			__obf_state_802_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).Durability));
				goto IL_01d9;
			__obf_state_802_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).MaxDurability));
				goto IL_01ce;
			__obf_state_802_17:
				if (((ZoneMemoryCardDetailMsg)(this)).Point != 0)
				{
					goto __obf_state_802_5;
				}
				goto IL_04f6;
			__obf_state_802_default:
				if (((ZoneMemoryCardDetailMsg)(this)).Id != 0)
				{
					goto __obf_state_802_4;
				}
				goto IL_0241;
			__obf_state_802_24:
				if (((ZoneMemoryCardDetailMsg)(this)).CardTextId != 0)
				{
					goto __obf_state_802_1;
				}
				goto IL_051b;
			__obf_state_802_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).IsFavorited));
				goto IL_0437;
			__obf_state_802_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).CardTextId));
				goto IL_051b;
			__obf_state_802_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).TeamName));
				goto IL_0379;
			__obf_state_802_29:
				if (((ZoneMemoryCardDetailMsg)(this)).PictureMd5.Length != 0)
				{
					goto __obf_state_802_23;
				}
				goto IL_0592;
			__obf_state_802_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneMemoryCardDetailMsg)(this)).CustomName));
				goto IL_00c2;
			__obf_state_802_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMemoryCardDetailMsg)(this)).RatingInfo));
				goto IL_0363;
			__obf_state_802_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).ScriptId));
				goto IL_04cb;
			__obf_state_802_16:
				if (((ZoneMemoryCardDetailMsg)(this)).IsFavorited != 0)
				{
					goto __obf_state_802_2;
				}
				goto IL_0437;
			__obf_state_802_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).Point));
				goto IL_04f6;
			__obf_state_802_8:
				((RepeatedField<ZoneMemoryCardEffectState>)(effectList_)).WriteTo(ref output, (FieldCodec<ZoneMemoryCardEffectState>)(_repeated_effectList_codec));
				((RepeatedField<int>)(ipIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_ipIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_802_0;
				}
				return;
			__obf_state_802_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_802_15:
				if (((ZoneMemoryCardDetailMsg)(this)).RecordTimeMs != 0L)
				{
					goto __obf_state_802_14;
				}
				goto IL_0480;
			__obf_state_802_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneMemoryCardDetailMsg)(this)).PictureMd5));
				goto IL_0592;
			__obf_state_802_13:
				if (((ZoneMemoryCardDetailMsg)(this)).PictureFileSize != 0)
				{
					goto __obf_state_802_3;
				}
				goto IL_0342;
			__obf_state_802_12:
				if (((ZoneMemoryCardDetailMsg)(this)).TeamName != 0)
				{
					goto __obf_state_802_28;
				}
				goto IL_0379;
			__obf_state_802_7:
				if (((ZoneMemoryCardDetailMsg)(this)).CustomName.Length != 0)
				{
					goto __obf_state_802_20;
				}
				goto IL_00c2;
			__obf_state_802_6:
				if (((ZoneMemoryCardDetailMsg)(this)).PictureUrl.Length != 0)
				{
					goto __obf_state_802_27;
				}
				goto IL_062c;
			__obf_state_802_18:
				if (((ZoneMemoryCardDetailMsg)(this)).Durability != 0)
				{
					goto __obf_state_802_31;
				}
				goto IL_01d9;
			__obf_state_802_30:
				if (((ZoneMemoryCardDetailMsg)(this)).ScriptId != 0)
				{
					goto __obf_state_802_21;
				}
				goto IL_04cb;
			__obf_state_802_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).Id));
				goto IL_0241;
			__obf_state_802_10:
				if (((ZoneMemoryCardDetailMsg)(this)).IsFinalSuccess != 0)
				{
					goto __obf_state_802_11;
				}
				goto IL_036e;
			__obf_state_802_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardDetailMsg)(this)).PictureFileSize));
				goto IL_0342;
			__obf_state_802_27:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneMemoryCardDetailMsg)(this)).PictureUrl));
					goto IL_062c;
				}
			IL_036e:
				goto __obf_state_802_6;
			IL_04f6:
				goto __obf_state_802_30;
			IL_062c:
				goto __obf_state_802_29;
			IL_01d9:
				goto __obf_state_802_24;
			IL_0342:
				goto __obf_state_802_18;
			IL_01ce:
				goto __obf_state_802_16;
			IL_04cb:
				goto __obf_state_802_15;
			IL_00c2:
				goto __obf_state_802_10;
			IL_0480:
				goto __obf_state_802_7;
			IL_0592:
				goto __obf_state_802_25;
			IL_0379:
				goto __obf_state_802_8;
			IL_0437:
				goto __obf_state_802_13;
			IL_0363:
				goto __obf_state_802_17;
			IL_051b:
				goto __obf_state_802_12;
			IL_0241:
				goto __obf_state_802_19;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).CardTextId))));
					goto IL_011c;
				case 11:
					if (((ZoneMemoryCardDetailMsg)(this)).PictureUrl.Length != 0)
					{
						num = 30;
						continue;
					}
					goto IL_05e2;
				case 20:
					if (((ZoneMemoryCardDetailMsg)(this)).TeamName != 0)
					{
						num = 15;
						continue;
					}
					goto IL_030d;
				case 25:
					if (((ZoneMemoryCardDetailMsg)(this)).IsFinalSuccess != 0)
					{
						num = 23;
						continue;
					}
					goto IL_02bd;
				case 16:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).MaxDurability));
					goto IL_0111;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ZoneMemoryCardDetailMsg)(this)).CustomName))));
					goto IL_0504;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).PictureFileSize))))));
					goto IL_0318;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((ZoneMemoryCardDetailMsg)(this)).PictureMd5))));
					goto IL_0193;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).Point))));
					goto IL_0302;
				case 13:
					if (((ZoneMemoryCardDetailMsg)(this)).CustomName.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0504;
				case 7:
					if (((ZoneMemoryCardDetailMsg)(this)).Durability != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0127;
				case 5:
					if (((ZoneMemoryCardDetailMsg)(this)).PictureMd5.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0193;
				case 30:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ZoneMemoryCardDetailMsg)(this)).PictureUrl))));
					goto IL_05e2;
				case 15:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).TeamName));
					goto IL_030d;
				case 31:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).IsFavorited));
					goto IL_04d9;
				case 22:
					if (((ZoneMemoryCardDetailMsg)(this)).IsFavorited != 0)
					{
						num = 31;
						continue;
					}
					goto IL_04d9;
				case 3:
					if (((ZoneMemoryCardDetailMsg)(this)).PictureFileSize != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0318;
				case 24:
					num2 += ((RepeatedField<ZoneMemoryCardEffectState>)(effectList_)).CalculateSize((FieldCodec<ZoneMemoryCardEffectState>)(_repeated_effectList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(ipIdList_)).CalculateSize((FieldCodec<int>)(_repeated_ipIdList_codec))));
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 27:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).ScriptId))));
					goto IL_0172;
				case 23:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).IsFinalSuccess))));
					goto IL_02bd;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMemoryCardDetailMsg)(this)).RatingInfo));
					goto IL_04ce;
				case 19:
					if (((ZoneMemoryCardDetailMsg)(this)).ScriptId != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0172;
				case 28:
					if (((ZoneMemoryCardDetailMsg)(this)).MaxDurability != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0111;
				case 14:
					if (((ZoneMemoryCardDetailMsg)(this)).RecordTimeMs != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_009c;
				default:
					num2 = 0;
					if (((ZoneMemoryCardDetailMsg)(this)).Id != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0634;
				case 26:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).Id))));
					goto IL_0634;
				case 10:
					if (ratingInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_04ce;
				case 8:
					if (((ZoneMemoryCardDetailMsg)(this)).CardTextId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_011c;
				case 29:
					if (((ZoneMemoryCardDetailMsg)(this)).Point != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0302;
				case 18:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardDetailMsg)(this)).Durability))));
					goto IL_0127;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt64Size((((ZoneMemoryCardDetailMsg)(this)).RecordTimeMs));
						goto IL_009c;
					}
					IL_0318:
					num = 7;
					continue;
					IL_0504:
					num = 25;
					continue;
					IL_0634:
					num = 10;
					continue;
					IL_0111:
					num = 22;
					continue;
					IL_009c:
					num = 13;
					continue;
					IL_05e2:
					num = 5;
					continue;
					IL_04ce:
					num = 29;
					continue;
					IL_0172:
					num = 14;
					continue;
					IL_02bd:
					num = 11;
					continue;
					IL_04d9:
					num = 3;
					continue;
					IL_030d:
					num = 24;
					continue;
					IL_0127:
					num = 8;
					continue;
					IL_011c:
					num = 20;
					continue;
					IL_0302:
					num = 19;
					continue;
					IL_0193:
					num = 28;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardDetailMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_803_default;
			__obf_state_803_27:
				((PlayerCultivateScriptRatingMsg)(((ZoneMemoryCardDetailMsg)(this)).RatingInfo)).MergeFrom((PlayerCultivateScriptRatingMsg)(((ZoneMemoryCardDetailMsg)(other)).RatingInfo));
				goto IL_00bb;
			__obf_state_803_2:
				((ZoneMemoryCardDetailMsg)(this)).Point = (((ZoneMemoryCardDetailMsg)(other)).Point);
				goto IL_02a5;
			__obf_state_803_30:
				if (((ZoneMemoryCardDetailMsg)(other)).ScriptId != 0)
				{
					goto __obf_state_803_22;
				}
				goto IL_027d;
			__obf_state_803_8:
				((ZoneMemoryCardDetailMsg)(this)).PictureFileSize = (((ZoneMemoryCardDetailMsg)(other)).PictureFileSize);
				goto IL_04ae;
			__obf_state_803_21:
				if (((ZoneMemoryCardDetailMsg)(other)).PictureUrl.Length != 0)
				{
					goto __obf_state_803_32;
				}
				goto IL_00b0;
			__obf_state_803_11:
				((ZoneMemoryCardDetailMsg)(this)).CustomName = (string)(((ZoneMemoryCardDetailMsg)(other)).CustomName);
				goto IL_0353;
			__obf_state_803_19:
				((ZoneMemoryCardDetailMsg)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
				goto IL_0123;
			__obf_state_803_5:
				if (((ZoneMemoryCardDetailMsg)(other)).CardTextId != 0)
				{
					goto __obf_state_803_4;
				}
				goto IL_0416;
			__obf_state_803_10:
				if (((ZoneMemoryCardDetailMsg)(other)).PictureMd5.Length != 0)
				{
					goto __obf_state_803_24;
				}
				goto IL_02e8;
			__obf_state_803_24:
				((ZoneMemoryCardDetailMsg)(this)).PictureMd5 = (string)(((ZoneMemoryCardDetailMsg)(other)).PictureMd5);
				goto IL_02e8;
			__obf_state_803_17:
				if (((ZoneMemoryCardDetailMsg)(other)).PictureFileSize != 0)
				{
					goto __obf_state_803_8;
				}
				goto IL_04ae;
			__obf_state_803_12:
				((ZoneMemoryCardDetailMsg)(this)).RecordTimeMs = (((ZoneMemoryCardDetailMsg)(other)).RecordTimeMs);
				goto IL_00a5;
			__obf_state_803_20:
				((ZoneMemoryCardDetailMsg)(this)).Durability = (((ZoneMemoryCardDetailMsg)(other)).Durability);
				goto IL_03f3;
			__obf_state_803_14:
				if (((ZoneMemoryCardDetailMsg)(other)).MaxDurability != 0)
				{
					goto __obf_state_803_28;
				}
				goto IL_01bf;
			__obf_state_803_9:
				if (((ZoneMemoryCardDetailMsg)(other)).RecordTimeMs != 0L)
				{
					goto __obf_state_803_12;
				}
				goto IL_00a5;
			__obf_state_803_25:
				if (ratingInfo_ == null)
				{
					goto __obf_state_803_19;
				}
				goto IL_0123;
			__obf_state_803_15:
				if (((ZoneMemoryCardDetailMsg)(other)).CustomName.Length != 0)
				{
					goto __obf_state_803_11;
				}
				goto IL_0353;
			__obf_state_803_32:
				((ZoneMemoryCardDetailMsg)(this)).PictureUrl = (string)(((ZoneMemoryCardDetailMsg)(other)).PictureUrl);
				goto IL_00b0;
			__obf_state_803_26:
				((ZoneMemoryCardDetailMsg)(this)).Id = (((ZoneMemoryCardDetailMsg)(other)).Id);
				goto IL_03b0;
			__obf_state_803_18:
				if (((ZoneMemoryCardDetailMsg)(other)).Durability != 0)
				{
					goto __obf_state_803_20;
				}
				goto IL_03f3;
			__obf_state_803_0:
				if (other.ratingInfo_ != null)
				{
					goto __obf_state_803_25;
				}
				goto IL_00bb;
			__obf_state_803_22:
				((ZoneMemoryCardDetailMsg)(this)).ScriptId = (((ZoneMemoryCardDetailMsg)(other)).ScriptId);
				goto IL_027d;
			__obf_state_803_1:
				if (((ZoneMemoryCardDetailMsg)(other)).IsFinalSuccess != 0)
				{
					goto __obf_state_803_31;
				}
				goto IL_0139;
			__obf_state_803_4:
				((ZoneMemoryCardDetailMsg)(this)).CardTextId = (((ZoneMemoryCardDetailMsg)(other)).CardTextId);
				goto IL_0416;
			__obf_state_803_default:
				if (((ZoneMemoryCardDetailMsg)(other)).Id != 0)
				{
					goto __obf_state_803_26;
				}
				goto IL_03b0;
			__obf_state_803_7:
				if (((ZoneMemoryCardDetailMsg)(other)).IsFavorited != 0)
				{
					goto __obf_state_803_6;
				}
				goto IL_02dd;
			__obf_state_803_28:
				((ZoneMemoryCardDetailMsg)(this)).MaxDurability = (((ZoneMemoryCardDetailMsg)(other)).MaxDurability);
				goto IL_01bf;
			__obf_state_803_23:
				if (((ZoneMemoryCardDetailMsg)(other)).Point != 0)
				{
					goto __obf_state_803_2;
				}
				goto IL_02a5;
			__obf_state_803_31:
				((ZoneMemoryCardDetailMsg)(this)).IsFinalSuccess = (((ZoneMemoryCardDetailMsg)(other)).IsFinalSuccess);
				goto IL_0139;
			__obf_state_803_6:
				((ZoneMemoryCardDetailMsg)(this)).IsFavorited = (((ZoneMemoryCardDetailMsg)(other)).IsFavorited);
				goto IL_02dd;
			__obf_state_803_29:
				if (((ZoneMemoryCardDetailMsg)(other)).TeamName != 0)
				{
					goto __obf_state_803_16;
				}
				goto IL_03a5;
			__obf_state_803_16:
				((ZoneMemoryCardDetailMsg)(this)).TeamName = (((ZoneMemoryCardDetailMsg)(other)).TeamName);
				goto IL_03a5;
			__obf_state_803_13:
				{
					((RepeatedField<ZoneMemoryCardEffectState>)(effectList_)).Add((IEnumerable<ZoneMemoryCardEffectState>)(other.effectList_));
					((RepeatedField<int>)(ipIdList_)).Add((IEnumerable<int>)(other.ipIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_03a5:
				goto __obf_state_803_13;
			IL_0123:
				goto __obf_state_803_27;
			IL_02dd:
				goto __obf_state_803_17;
			IL_0353:
				goto __obf_state_803_1;
			IL_0139:
				goto __obf_state_803_21;
			IL_00b0:
				goto __obf_state_803_10;
			IL_03b0:
				goto __obf_state_803_0;
			IL_04ae:
				goto __obf_state_803_18;
			IL_00bb:
				goto __obf_state_803_23;
			IL_01bf:
				goto __obf_state_803_7;
			IL_03f3:
				goto __obf_state_803_5;
			IL_00a5:
				goto __obf_state_803_15;
			IL_027d:
				goto __obf_state_803_9;
			IL_02e8:
				goto __obf_state_803_14;
			IL_02a5:
				goto __obf_state_803_30;
			IL_0416:
				goto __obf_state_803_29;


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
				int num = 38;
				while (true)
				{
					switch (num)
					{
					case 33:
						if (num2 == (uint)(258))
						{
							goto IL_0145;
						}
						goto IL_02aa;
					case 45:
						if (ratingInfo_ == null)
						{
							num = 43;
							continue;
						}
						goto IL_0575;
					case 21:
						num = ((num2 > (uint)(58)) ? 34 : 10);
						continue;
					case 8:
						if (num2 != (uint)(256))
						{
							num = 33;
							continue;
						}
						goto IL_0145;
					case 43:
						((ZoneMemoryCardDetailMsg)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
						goto IL_0575;
					case 14:
						((ZoneMemoryCardDetailMsg)(this)).PictureMd5 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						num = ((num2 > (uint)ExprUtility.Xor((537900291), (537900387))) ? 35 : 18);
						continue;
					case 18:
						num = ((num2 != (uint)(88)) ? 36 : 15);
						continue;
					case 5:
						((RepeatedField<ZoneMemoryCardEffectState>)(effectList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneMemoryCardEffectState>)(_repeated_effectList_codec));
						break;
					case 42:
						((ZoneMemoryCardDetailMsg)(this)).TeamName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((ZoneMemoryCardDetailMsg)(this)).IsFavorited = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 <= (uint)(112)) ? 6 : 44);
						continue;
					case 3:
						((ZoneMemoryCardDetailMsg)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 44:
						num = ((num2 <= (uint)(128)) ? 27 : 2);
						continue;
					case 13:
						((ZoneMemoryCardDetailMsg)(this)).CardTextId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 26:
						((ZoneMemoryCardDetailMsg)(this)).RecordTimeMs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 1:
						((ZoneMemoryCardDetailMsg)(this)).Point = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 != (uint)18)
						{
							goto IL_02aa;
						}
						num = 45;
						continue;
					case 30:
						((ZoneMemoryCardDetailMsg)(this)).Durability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 36:
						if (num2 != (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							goto IL_02aa;
						}
						num = 23;
						continue;
					case 24:
						((ZoneMemoryCardDetailMsg)(this)).PictureFileSize = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneMemoryCardDetailMsg)(this)).CustomName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 25:
						((RepeatedField<int>)(ipIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_ipIdList_codec));
						break;
					case 19:
						if (num2 == (uint)ExprUtility.Multiply((1057169443), (1866974592)))
						{
							num = 42;
							continue;
						}
						goto IL_02aa;
					case 4:
						if (num2 != (uint)32)
						{
							goto IL_02aa;
						}
						num = 22;
						continue;
					case 10:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 39 : 26);
						continue;
					case 9:
						num = ((num2 != (uint)(0x21E7AF9D ^ 568831959)) ? 28 : 37);
						continue;
					case 31:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMemoryCardDetailMsg)(this)).RatingInfo));
						break;
					case 39:
						if (num2 != (uint)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							goto IL_02aa;
						}
						num = 0;
						continue;
					case 38:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 28:
						if (num2 != (uint)82)
						{
							goto IL_02aa;
						}
						num = 14;
						continue;
					case 29:
						num = ((num2 <= (uint)32) ? 17 : 21);
						continue;
					case 20:
						num = ((num2 == (uint)(24)) ? 1 : 4);
						continue;
					case 34:
						num = ((num2 != (uint)64) ? 9 : 40);
						continue;
					case 11:
						num = ((num2 != (uint)8) ? 12 : 3);
						continue;
					case 15:
						((ZoneMemoryCardDetailMsg)(this)).MaxDurability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						((ZoneMemoryCardDetailMsg)(this)).IsFinalSuccess = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)82) ? 29 : 16);
						continue;
					case 37:
						((ZoneMemoryCardDetailMsg)(this)).PictureUrl = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 41:
						if (num2 == (uint)(112))
						{
							num = 30;
							continue;
						}
						goto IL_02aa;
					case 22:
						((ZoneMemoryCardDetailMsg)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 > (uint)18) ? 20 : 11);
						continue;
					case 35:
						num = ((num2 == (uint)104) ? 24 : 41);
						continue;
					case 2:
						num = ((num2 == (uint)250) ? 5 : 8);
						continue;
					case 27:
						{
							num = ((num2 != (uint)(120)) ? 19 : 13);
							continue;
						}
						IL_0145:
						num = 25;
						continue;
						IL_0575:
						num = 31;
						continue;
						IL_02aa:
						num = 32;
						continue;
					}
					break;
				}
			}
		}
	}
}
