namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardBriefInfo : IMessage<ZoneMemoryCardBriefInfo>, IMessage, IEquatable<ZoneMemoryCardBriefInfo>, IDeepCloneable<ZoneMemoryCardBriefInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardBriefInfo> _parser = new MessageParser<ZoneMemoryCardBriefInfo>(() => new ZoneMemoryCardBriefInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int MemoryCardIdFieldNumber = 2;

		private int memoryCardId_;

		public const int RatingInfoFieldNumber = 3;

		private PlayerCultivateScriptRatingMsg ratingInfo_;

		public const int PointFieldNumber = 4;

		private int point_;

		public const int PictureUrlFieldNumber = 5;

		private string pictureUrl_;

		public const int CardTextIdFieldNumber = 6;

		private int cardTextId_;

		public const int IsFinalSuccessFieldNumber = 7;

		private int isFinalSuccess_;

		public const int DurabilityFieldNumber = 8;

		private int durability_;

		public const int MaxDurabilityFieldNumber = 9;

		private int maxDurability_;

		public const int IsFavoritedFieldNumber = 10;

		private int isFavorited_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardBriefInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[122];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardBriefInfo.Descriptor;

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
		public int MemoryCardId
		{
			get
			{
				return memoryCardId_;
			}
			set
			{
				memoryCardId_ = value;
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
		public ZoneMemoryCardBriefInfo()
		{
			pictureUrl_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardBriefInfo(ZoneMemoryCardBriefInfo other)
		{
			int num = 2;
			ZoneMemoryCardBriefInfo zoneMemoryCardBriefInfo2 = default;
			ZoneMemoryCardBriefInfo zoneMemoryCardBriefInfo = default;
			object obj = default;
			while (true)
			{
				ZoneMemoryCardBriefInfo zoneMemoryCardBriefInfo3;
				object obj2;
				switch (num)
				{
				case 1:
					zoneMemoryCardBriefInfo3 = zoneMemoryCardBriefInfo2;
					obj2 = null;
					goto IL_0078;
				case 3:
					zoneMemoryCardBriefInfo3 = zoneMemoryCardBriefInfo2;
					obj2 = ((PlayerCultivateScriptRatingMsg)(other.ratingInfo_)).Clone();
					goto IL_0078;
				default:
					this..ctor();
					scriptId_ = other.scriptId_;
					memoryCardId_ = other.memoryCardId_;
					if (other.ratingInfo_ == null)
					{
						zoneMemoryCardBriefInfo2 = this;
						num = 1;
					}
					else
					{
						zoneMemoryCardBriefInfo2 = this;
						num = 3;
					}
					break;
				case 0:
					{
						zoneMemoryCardBriefInfo.ratingInfo_ = (PlayerCultivateScriptRatingMsg)obj;
						point_ = other.point_;
						pictureUrl_ = other.pictureUrl_;
						cardTextId_ = other.cardTextId_;
						isFinalSuccess_ = other.isFinalSuccess_;
						durability_ = other.durability_;
						maxDurability_ = other.maxDurability_;
						isFavorited_ = other.isFavorited_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0078:
					obj = obj2;
					zoneMemoryCardBriefInfo = zoneMemoryCardBriefInfo3;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardBriefInfo Clone()
		{
			return new ZoneMemoryCardBriefInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardBriefInfo)(this)).Equals((ZoneMemoryCardBriefInfo)(other as ZoneMemoryCardBriefInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardBriefInfo other)
		{
			int num = ((other == null) ? 22 : 16);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((ZoneMemoryCardBriefInfo)(this)).Durability == ((ZoneMemoryCardBriefInfo)(other)).Durability) ? 1 : 23);
					break;
				case 10:
					num = ((((ZoneMemoryCardBriefInfo)(this)).ScriptId != ((ZoneMemoryCardBriefInfo)(other)).ScriptId) ? 3 : 21);
					break;
				case 21:
					num = ((((ZoneMemoryCardBriefInfo)(this)).MemoryCardId == ((ZoneMemoryCardBriefInfo)(other)).MemoryCardId) ? 12 : 7);
					break;
				case 1:
					num = ((((ZoneMemoryCardBriefInfo)(this)).MaxDurability == ((ZoneMemoryCardBriefInfo)(other)).MaxDurability) ? 17 : 13);
					break;
				case 16:
					num = ((other == this) ? 2 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((ZoneMemoryCardBriefInfo)(this)).Point != ((ZoneMemoryCardBriefInfo)(other)).Point) ? 11 : 14);
					break;
				case 2:
					return (byte)(1) != 0;
				case 13:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					return (byte)(0) != 0;
				case 14:
					num = ((!(((ZoneMemoryCardBriefInfo)(this)).PictureUrl != ((ZoneMemoryCardBriefInfo)(other)).PictureUrl)) ? 18 : 19);
					break;
				case 0:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 12:
					num = (object.Equals(((ZoneMemoryCardBriefInfo)(this)).RatingInfo, ((ZoneMemoryCardBriefInfo)(other)).RatingInfo) ? 9 : 0);
					break;
				case 6:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 18:
					num = ((((ZoneMemoryCardBriefInfo)(this)).CardTextId != ((ZoneMemoryCardBriefInfo)(other)).CardTextId) ? 5 : 20);
					break;
				case 20:
					num = ((((ZoneMemoryCardBriefInfo)(this)).IsFinalSuccess == ((ZoneMemoryCardBriefInfo)(other)).IsFinalSuccess) ? 8 : 6);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((ZoneMemoryCardBriefInfo)(this)).IsFavorited == ((ZoneMemoryCardBriefInfo)(other)).IsFavorited) ? 4 : 15);
					break;
				case 15:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 ^= ((ZoneMemoryCardBriefInfo)(this)).CardTextId.GetHashCode();
					goto IL_013f;
				case 17:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardBriefInfo)(this)).Point.GetHashCode()));
					goto IL_036f;
				case 21:
					num2 ^= ((ZoneMemoryCardBriefInfo)(this)).Durability.GetHashCode();
					goto IL_021a;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardBriefInfo)(this)).MaxDurability.GetHashCode()));
					goto IL_009a;
				case 19:
					if (((ZoneMemoryCardBriefInfo)(this)).MemoryCardId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01e1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneMemoryCardBriefInfo)(this)).ScriptId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f5;
				case 13:
					num2 ^= ((ZoneMemoryCardBriefInfo)(this)).RatingInfo.GetHashCode();
					goto IL_0364;
				case 14:
					if (((ZoneMemoryCardBriefInfo)(this)).Point != 0)
					{
						num = 17;
						continue;
					}
					goto IL_036f;
				case 20:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardBriefInfo)(this)).PictureUrl.GetHashCode()));
					goto IL_0230;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 11:
					if (ratingInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0364;
				case 5:
					num2 ^= ((ZoneMemoryCardBriefInfo)(this)).MemoryCardId.GetHashCode();
					goto IL_01e1;
				case 3:
					if (((ZoneMemoryCardBriefInfo)(this)).IsFinalSuccess != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00bb;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardBriefInfo)(this)).IsFinalSuccess.GetHashCode()));
					goto IL_00bb;
				case 12:
					if (((ZoneMemoryCardBriefInfo)(this)).Durability != 0)
					{
						num = 21;
						continue;
					}
					goto IL_021a;
				case 18:
					if (((ZoneMemoryCardBriefInfo)(this)).PictureUrl.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0230;
				case 0:
					if (((ZoneMemoryCardBriefInfo)(this)).MaxDurability != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009a;
				case 4:
					if (((ZoneMemoryCardBriefInfo)(this)).IsFavorited != 0)
					{
						num = 1;
						continue;
					}
					goto IL_032d;
				case 7:
					num2 ^= ((ZoneMemoryCardBriefInfo)(this)).ScriptId.GetHashCode();
					goto IL_00f5;
				case 10:
					if (((ZoneMemoryCardBriefInfo)(this)).CardTextId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_013f;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardBriefInfo)(this)).IsFavorited.GetHashCode()));
						goto IL_032d;
					}
					IL_013f:
					num = 3;
					continue;
					IL_032d:
					num = 20;
					continue;
					IL_01e1:
					num = 11;
					continue;
					IL_009a:
					num = 4;
					continue;
					IL_00bb:
					num = 12;
					continue;
					IL_021a:
					num = 0;
					continue;
					IL_0230:
					num = 10;
					continue;
					IL_036f:
					num = 18;
					continue;
					IL_0364:
					num = 14;
					continue;
					IL_00f5:
					num = 19;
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
						goto __obf_state_243_default;
			__obf_state_243_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfo)(this)).CardTextId));
				goto IL_0157;
			__obf_state_243_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfo)(this)).Durability));
				goto IL_00cd;
			__obf_state_243_18:
				if (((ZoneMemoryCardBriefInfo)(this)).MemoryCardId != 0)
				{
					goto __obf_state_243_6;
				}
				goto IL_014c;
			__obf_state_243_2:
				if (((ZoneMemoryCardBriefInfo)(this)).Durability != 0)
				{
					goto __obf_state_243_3;
				}
				goto IL_00cd;
			__obf_state_243_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfo)(this)).IsFinalSuccess));
				goto IL_00fc;
			__obf_state_243_12:
				if (((ZoneMemoryCardBriefInfo)(this)).IsFinalSuccess != 0)
				{
					goto __obf_state_243_10;
				}
				goto IL_00fc;
			__obf_state_243_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfo)(this)).ScriptId));
				goto IL_021d;
			__obf_state_243_16:
				if (((ZoneMemoryCardBriefInfo)(this)).MaxDurability != 0)
				{
					goto __obf_state_243_13;
				}
				goto IL_02ca;
			__obf_state_243_1:
				if (((ZoneMemoryCardBriefInfo)(this)).CardTextId != 0)
				{
					goto __obf_state_243_4;
				}
				goto IL_0157;
			__obf_state_243_9:
				if (_unknownFields != null)
				{
					goto __obf_state_243_17;
				}
				return;
			__obf_state_243_8:
				if (((ZoneMemoryCardBriefInfo)(this)).Point != 0)
				{
					goto __obf_state_243_21;
				}
				goto IL_01e8;
			__obf_state_243_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfo)(this)).MemoryCardId));
				goto IL_014c;
			__obf_state_243_11:
				if (ratingInfo_ != null)
				{
					goto __obf_state_243_5;
				}
				goto IL_00c2;
			__obf_state_243_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfo)(this)).Point));
				goto IL_01e8;
			__obf_state_243_14:
				if (((ZoneMemoryCardBriefInfo)(this)).PictureUrl.Length != 0)
				{
					goto __obf_state_243_20;
				}
				goto IL_0306;
			__obf_state_243_default:
				if (((ZoneMemoryCardBriefInfo)(this)).ScriptId != 0)
				{
					goto __obf_state_243_7;
				}
				goto IL_021d;
			__obf_state_243_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMemoryCardBriefInfo)(this)).RatingInfo));
				goto IL_00c2;
			__obf_state_243_19:
				if (((ZoneMemoryCardBriefInfo)(this)).IsFavorited != 0)
				{
					goto __obf_state_243_0;
				}
				goto IL_03a2;
			__obf_state_243_17:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_243_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfo)(this)).IsFavorited));
				goto IL_03a2;
			__obf_state_243_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfo)(this)).MaxDurability));
				goto IL_02ca;
			__obf_state_243_20:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneMemoryCardBriefInfo)(this)).PictureUrl));
					goto IL_0306;
				}
			IL_03a2:
				goto __obf_state_243_9;
			IL_00fc:
				goto __obf_state_243_2;
			IL_0306:
				goto __obf_state_243_1;
			IL_00c2:
				goto __obf_state_243_8;
			IL_01e8:
				goto __obf_state_243_14;
			IL_0157:
				goto __obf_state_243_12;
			IL_014c:
				goto __obf_state_243_11;
			IL_02ca:
				goto __obf_state_243_19;
			IL_021d:
				goto __obf_state_243_18;
			IL_00cd:
				goto __obf_state_243_16;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfo)(this)).CardTextId));
					goto IL_0393;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfo)(this)).IsFinalSuccess))));
					goto IL_03bb;
				case 1:
					if (((ZoneMemoryCardBriefInfo)(this)).MemoryCardId != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0286;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfo)(this)).Durability))));
					goto IL_039e;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfo)(this)).Point));
					goto IL_027b;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfo)(this)).MaxDurability))));
					goto IL_019d;
				case 5:
					if (((ZoneMemoryCardBriefInfo)(this)).MaxDurability != 0)
					{
						num = 13;
						continue;
					}
					goto IL_019d;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfo)(this)).IsFavorited))));
					goto IL_029c;
				case 2:
					if (ratingInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_01c2;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfo)(this)).MemoryCardId));
					goto IL_0286;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 11:
					if (((ZoneMemoryCardBriefInfo)(this)).PictureUrl.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_014f;
				case 20:
					if (((ZoneMemoryCardBriefInfo)(this)).Point != 0)
					{
						num = 16;
						continue;
					}
					goto IL_027b;
				case 17:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfo)(this)).ScriptId))));
					goto IL_025a;
				case 12:
					if (((ZoneMemoryCardBriefInfo)(this)).CardTextId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0393;
				case 6:
					if (((ZoneMemoryCardBriefInfo)(this)).Durability != 0)
					{
						num = 3;
						continue;
					}
					goto IL_039e;
				case 10:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneMemoryCardBriefInfo)(this)).ScriptId != 0)
					{
						num = 17;
						continue;
					}
					goto IL_025a;
				case 15:
					if (((ZoneMemoryCardBriefInfo)(this)).IsFinalSuccess != 0)
					{
						num = 4;
						continue;
					}
					goto IL_03bb;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneMemoryCardBriefInfo)(this)).PictureUrl));
					goto IL_014f;
				case 9:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMemoryCardBriefInfo)(this)).RatingInfo))));
					goto IL_01c2;
				case 19:
					{
						if (((ZoneMemoryCardBriefInfo)(this)).IsFavorited != 0)
						{
							num = 21;
							continue;
						}
						goto IL_029c;
					}
					IL_027b:
					num = 11;
					continue;
					IL_039e:
					num = 5;
					continue;
					IL_0393:
					num = 15;
					continue;
					IL_025a:
					num = 1;
					continue;
					IL_0286:
					num = 2;
					continue;
					IL_014f:
					num = 12;
					continue;
					IL_03bb:
					num = 6;
					continue;
					IL_01c2:
					num = 20;
					continue;
					IL_029c:
					num = 10;
					continue;
					IL_019d:
					num = 19;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardBriefInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_244_default;
			__obf_state_244_6:
				((ZoneMemoryCardBriefInfo)(this)).Point = (((ZoneMemoryCardBriefInfo)(other)).Point);
				goto IL_015d;
			__obf_state_244_3:
				if (((ZoneMemoryCardBriefInfo)(other)).IsFinalSuccess != 0)
				{
					goto __obf_state_244_18;
				}
				goto IL_0350;
			__obf_state_244_20:
				if (((ZoneMemoryCardBriefInfo)(other)).CardTextId != 0)
				{
					goto __obf_state_244_21;
				}
				goto IL_01a0;
			__obf_state_244_17:
				((ZoneMemoryCardBriefInfo)(this)).Durability = (((ZoneMemoryCardBriefInfo)(other)).Durability);
				goto IL_0239;
			__obf_state_244_19:
				if (((ZoneMemoryCardBriefInfo)(other)).MemoryCardId != 0)
				{
					goto __obf_state_244_13;
				}
				goto IL_0119;
			__obf_state_244_12:
				if (ratingInfo_ == null)
				{
					goto __obf_state_244_0;
				}
				goto IL_02ae;
			__obf_state_244_11:
				((PlayerCultivateScriptRatingMsg)(((ZoneMemoryCardBriefInfo)(this)).RatingInfo)).MergeFrom((PlayerCultivateScriptRatingMsg)(((ZoneMemoryCardBriefInfo)(other)).RatingInfo));
				goto IL_0203;
			__obf_state_244_13:
				((ZoneMemoryCardBriefInfo)(this)).MemoryCardId = (((ZoneMemoryCardBriefInfo)(other)).MemoryCardId);
				goto IL_0119;
			__obf_state_244_10:
				((ZoneMemoryCardBriefInfo)(this)).ScriptId = (((ZoneMemoryCardBriefInfo)(other)).ScriptId);
				goto IL_01f8;
			__obf_state_244_2:
				if (((ZoneMemoryCardBriefInfo)(other)).MaxDurability != 0)
				{
					goto __obf_state_244_7;
				}
				goto IL_030b;
			__obf_state_244_4:
				if (other.ratingInfo_ != null)
				{
					goto __obf_state_244_12;
				}
				goto IL_0203;
			__obf_state_244_8:
				((ZoneMemoryCardBriefInfo)(this)).PictureUrl = (string)(((ZoneMemoryCardBriefInfo)(other)).PictureUrl);
				goto IL_01b8;
			__obf_state_244_5:
				if (((ZoneMemoryCardBriefInfo)(other)).Durability != 0)
				{
					goto __obf_state_244_17;
				}
				goto IL_0239;
			__obf_state_244_16:
				((ZoneMemoryCardBriefInfo)(this)).IsFavorited = (((ZoneMemoryCardBriefInfo)(other)).IsFavorited);
				goto IL_013a;
			__obf_state_244_default:
				if (((ZoneMemoryCardBriefInfo)(other)).ScriptId != 0)
				{
					goto __obf_state_244_10;
				}
				goto IL_01f8;
			__obf_state_244_7:
				((ZoneMemoryCardBriefInfo)(this)).MaxDurability = (((ZoneMemoryCardBriefInfo)(other)).MaxDurability);
				goto IL_030b;
			__obf_state_244_21:
				((ZoneMemoryCardBriefInfo)(this)).CardTextId = (((ZoneMemoryCardBriefInfo)(other)).CardTextId);
				goto IL_01a0;
			__obf_state_244_22:
				if (((ZoneMemoryCardBriefInfo)(other)).Point != 0)
				{
					goto __obf_state_244_6;
				}
				goto IL_015d;
			__obf_state_244_15:
				if (((ZoneMemoryCardBriefInfo)(other)).PictureUrl.Length != 0)
				{
					goto __obf_state_244_8;
				}
				goto IL_01b8;
			__obf_state_244_18:
				((ZoneMemoryCardBriefInfo)(this)).IsFinalSuccess = (((ZoneMemoryCardBriefInfo)(other)).IsFinalSuccess);
				goto IL_0350;
			__obf_state_244_0:
				((ZoneMemoryCardBriefInfo)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
				goto IL_02ae;
			__obf_state_244_9:
				if (((ZoneMemoryCardBriefInfo)(other)).IsFavorited != 0)
				{
					goto __obf_state_244_16;
				}
				goto IL_013a;
			__obf_state_244_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0119:
				goto __obf_state_244_4;
			IL_0239:
				goto __obf_state_244_2;
			IL_013a:
				goto __obf_state_244_1;
			IL_01b8:
				goto __obf_state_244_20;
			IL_01a0:
				goto __obf_state_244_3;
			IL_030b:
				goto __obf_state_244_9;
			IL_01f8:
				goto __obf_state_244_19;
			IL_0203:
				goto __obf_state_244_22;
			IL_015d:
				goto __obf_state_244_15;
			IL_02ae:
				goto __obf_state_244_11;
			IL_0350:
				goto __obf_state_244_5;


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
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 26;
						continue;
					default:
						num = ((num2 > (uint)(42)) ? 16 : 12);
						continue;
					case 19:
						num = ((num2 != (uint)(26)) ? 22 : 6);
						continue;
					case 10:
						((ZoneMemoryCardBriefInfo)(this)).Durability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 15:
						num = ((num2 == (uint)72) ? 17 : 21);
						continue;
					case 23:
						if (num2 == (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 13;
							continue;
						}
						goto IL_01a7;
					case 14:
						((ZoneMemoryCardBriefInfo)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						if (num2 != (uint)80)
						{
							goto IL_01a7;
						}
						num = 20;
						continue;
					case 7:
						if (num2 == (uint)16)
						{
							num = 24;
							continue;
						}
						goto IL_01a7;
					case 6:
						if (ratingInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_014d;
					case 4:
						num = ((num2 == (uint)8) ? 14 : 7);
						continue;
					case 22:
						num = ((num2 == (uint)32) ? 18 : 23);
						continue;
					case 25:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMemoryCardBriefInfo)(this)).RatingInfo));
						break;
					case 12:
						num = ((num2 > (uint)16) ? 19 : 4);
						continue;
					case 20:
						((ZoneMemoryCardBriefInfo)(this)).IsFavorited = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)56)
						{
							goto IL_01a7;
						}
						num = 0;
						continue;
					case 24:
						((ZoneMemoryCardBriefInfo)(this)).MemoryCardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 > (uint)56) ? 3 : 1);
						continue;
					case 3:
						num = ((num2 == (uint)64) ? 10 : 15);
						continue;
					case 18:
						((ZoneMemoryCardBriefInfo)(this)).Point = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((ZoneMemoryCardBriefInfo)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
						goto IL_014d;
					case 13:
						((ZoneMemoryCardBriefInfo)(this)).PictureUrl = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						((ZoneMemoryCardBriefInfo)(this)).CardTextId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((ZoneMemoryCardBriefInfo)(this)).MaxDurability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneMemoryCardBriefInfo)(this)).IsFinalSuccess = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						{
							num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 5 : 11);
							continue;
						}
						IL_014d:
						num = 25;
						continue;
						IL_01a7:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
