namespace Cfg.Item
{
	public sealed class RewardItem : IMessage<RewardItem>, IMessage, IEquatable<RewardItem>, IDeepCloneable<RewardItem>, IBufferMessage
	{
		private static readonly MessageParser<RewardItem> _parser = new MessageParser<RewardItem>(() => new RewardItem());

		private UnknownFieldSet _unknownFields;

		public const int RandomWeightFieldNumber = 1;

		private int randomWeight_;

		public const int ItemTypeFieldNumber = 2;

		private int itemType_;

		public const int ItemIDFieldNumber = 3;

		private int itemID_;

		public const int ItemNameFieldNumber = 4;

		private string itemName_ = "";

		public const int MinCountFieldNumber = 5;

		private int minCount_;

		public const int MaxCountFieldNumber = 6;

		private int maxCount_;

		public const int ChessCardLevelFieldNumber = 7;

		private int chessCardLevel_;

		[DebuggerNonUserCode]
		public static MessageParser<RewardItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgItemReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RewardItem.Descriptor;

		[DebuggerNonUserCode]
		public int RandomWeight
		{
			get
			{
				return randomWeight_;
			}
			set
			{
				randomWeight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemType
		{
			get
			{
				return itemType_;
			}
			set
			{
				itemType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemID
		{
			get
			{
				return itemID_;
			}
			set
			{
				itemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ItemName
		{
			get
			{
				return itemName_;
			}
			set
			{
				itemName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int MinCount
		{
			get
			{
				return minCount_;
			}
			set
			{
				minCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxCount
		{
			get
			{
				return maxCount_;
			}
			set
			{
				maxCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChessCardLevel
		{
			get
			{
				return chessCardLevel_;
			}
			set
			{
				chessCardLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RewardItem()
		{
		}

		[DebuggerNonUserCode]
		public RewardItem(RewardItem other)
			: this()
		{
			randomWeight_ = other.randomWeight_;
			itemType_ = other.itemType_;
			itemID_ = other.itemID_;
			itemName_ = other.itemName_;
			minCount_ = other.minCount_;
			maxCount_ = other.maxCount_;
			chessCardLevel_ = other.chessCardLevel_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RewardItem Clone()
		{
			return new RewardItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RewardItem)(this)).Equals((RewardItem)(other as RewardItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(RewardItem other)
		{
			int num = ((other == null) ? 14 : 10);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((RewardItem)(this)).ChessCardLevel != ((RewardItem)(other)).ChessCardLevel) ? 17 : 16);
					break;
				case 6:
					return (byte)(0) != 0;
				case 13:
					num = ((((RewardItem)(this)).ItemType == ((RewardItem)(other)).ItemType) ? 0 : 6);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((RewardItem)(this)).MaxCount == ((RewardItem)(other)).MaxCount) ? 1 : 11);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((RewardItem)(this)).RandomWeight != ((RewardItem)(other)).RandomWeight) ? 12 : 13);
					break;
				case 15:
					num = ((((RewardItem)(this)).MinCount != ((RewardItem)(other)).MinCount) ? 5 : 8);
					break;
				case 0:
					num = ((((RewardItem)(this)).ItemID == ((RewardItem)(other)).ItemID) ? 4 : 7);
					break;
				case 4:
					num = ((!(((RewardItem)(this)).ItemName != ((RewardItem)(other)).ItemName)) ? 15 : 2);
					break;
				case 10:
					num = ((other != this) ? 3 : 9);
					break;
				case 9:
					return (byte)(1) != 0;
				case 12:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 16:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((RewardItem)(this)).ItemID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c9;
				case 10:
					if (((RewardItem)(this)).MaxCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_024e;
				case 2:
					num2 ^= ((RewardItem)(this)).MaxCount.GetHashCode();
					goto IL_024e;
				case 15:
					if (((RewardItem)(this)).MinCount != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0159;
				default:
					num2 = 1;
					if (((RewardItem)(this)).RandomWeight != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01ed;
				case 13:
					num2 = ExprUtility.Xor((num2), (((RewardItem)(this)).MinCount.GetHashCode()));
					goto IL_0159;
				case 11:
					num2 ^= ((RewardItem)(this)).ChessCardLevel.GetHashCode();
					goto IL_00a3;
				case 14:
					if (((RewardItem)(this)).ItemName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d4;
				case 1:
					num2 = ExprUtility.Xor((num2), (((RewardItem)(this)).ItemName.GetHashCode()));
					goto IL_00d4;
				case 9:
					if (((RewardItem)(this)).ChessCardLevel != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00a3;
				case 0:
					num2 ^= ((RewardItem)(this)).ItemID.GetHashCode();
					goto IL_00c9;
				case 12:
					if (((RewardItem)(this)).ItemType != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0274;
				case 8:
					num2 = ExprUtility.Xor((num2), (((RewardItem)(this)).ItemType.GetHashCode()));
					goto IL_0274;
				case 5:
					{
						num2 ^= ((RewardItem)(this)).RandomWeight.GetHashCode();
						goto IL_01ed;
					}
					IL_0274:
					num = 7;
					continue;
					IL_024e:
					num = 9;
					continue;
					IL_00d4:
					num = 15;
					continue;
					IL_00a3:
					num = 4;
					continue;
					IL_01ed:
					num = 12;
					continue;
					IL_00c9:
					num = 14;
					continue;
					IL_0159:
					num = 10;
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
			__obf_state_802_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RewardItem)(this)).MinCount));
				goto IL_0112;
			__obf_state_802_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RewardItem)(this)).ItemType));
				goto IL_0188;
			__obf_state_802_7:
				if (((RewardItem)(this)).ItemID != 0)
				{
					goto __obf_state_802_12;
				}
				goto IL_011d;
			__obf_state_802_15:
				if (((RewardItem)(this)).MinCount != 0)
				{
					goto __obf_state_802_5;
				}
				goto IL_0112;
			__obf_state_802_0:
				if (_unknownFields != null)
				{
					goto __obf_state_802_9;
				}
				return;
			__obf_state_802_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RewardItem)(this)).ChessCardLevel));
				goto IL_00b5;
			__obf_state_802_11:
				if (((RewardItem)(this)).ChessCardLevel != 0)
				{
					goto __obf_state_802_4;
				}
				goto IL_00b5;
			__obf_state_802_10:
				if (((RewardItem)(this)).MaxCount != 0)
				{
					goto __obf_state_802_3;
				}
				goto IL_02e7;
			__obf_state_802_8:
				if (((RewardItem)(this)).ItemName.Length != 0)
				{
					goto __obf_state_802_14;
				}
				goto IL_00c0;
			__obf_state_802_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RewardItem)(this)).RandomWeight));
				goto IL_01ad;
			__obf_state_802_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RewardItem)(this)).MaxCount));
				goto IL_02e7;
			__obf_state_802_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RewardItem)(this)).ItemID));
				goto IL_011d;
			__obf_state_802_default:
				if (((RewardItem)(this)).RandomWeight != 0)
				{
					goto __obf_state_802_13;
				}
				goto IL_01ad;
			__obf_state_802_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((RewardItem)(this)).ItemName));
				goto IL_00c0;
			__obf_state_802_1:
				if (((RewardItem)(this)).ItemType != 0)
				{
					goto __obf_state_802_6;
				}
				goto IL_0188;
			__obf_state_802_9:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_01ad:
				goto __obf_state_802_1;
			IL_0112:
				goto __obf_state_802_10;
			IL_00c0:
				goto __obf_state_802_15;
			IL_011d:
				goto __obf_state_802_8;
			IL_02e7:
				goto __obf_state_802_11;
			IL_00b5:
				goto __obf_state_802_0;
			IL_0188:
				goto __obf_state_802_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (((RewardItem)(this)).ItemID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0251;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((RewardItem)(this)).RandomWeight != 0)
					{
						num = 4;
						continue;
					}
					goto IL_010a;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RewardItem)(this)).RandomWeight))));
					goto IL_010a;
				case 1:
					if (((RewardItem)(this)).ItemType != 0)
					{
						num = 13;
						continue;
					}
					goto IL_006b;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RewardItem)(this)).ItemID))));
					goto IL_0251;
				case 9:
					if (((RewardItem)(this)).MinCount != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00f4;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RewardItem)(this)).ChessCardLevel));
					goto IL_0302;
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RewardItem)(this)).MinCount))))));
					goto IL_00f4;
				case 6:
					if (((RewardItem)(this)).MaxCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0063;
				case 10:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((RewardItem)(this)).ItemName));
					goto IL_023b;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RewardItem)(this)).MaxCount))));
					goto IL_0063;
				case 14:
					if (((RewardItem)(this)).ItemName.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_023b;
				case 0:
					if (((RewardItem)(this)).ChessCardLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0302;
				case 13:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((RewardItem)(this)).ItemType))));
						goto IL_006b;
					}
					IL_023b:
					num = 9;
					continue;
					IL_0251:
					num = 14;
					continue;
					IL_0063:
					num = 0;
					continue;
					IL_0302:
					num = 10;
					continue;
					IL_010a:
					num = 1;
					continue;
					IL_00f4:
					num = 6;
					continue;
					IL_006b:
					num = 15;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RewardItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_803_default;
			__obf_state_803_default:
				if (((RewardItem)(other)).RandomWeight != 0)
				{
					goto __obf_state_803_3;
				}
				goto IL_00f1;
			__obf_state_803_0:
				((RewardItem)(this)).MaxCount = (((RewardItem)(other)).MaxCount);
				goto IL_01a9;
			__obf_state_803_1:
				((RewardItem)(this)).ItemID = (((RewardItem)(other)).ItemID);
				goto IL_00c9;
			__obf_state_803_14:
				if (((RewardItem)(other)).ChessCardLevel != 0)
				{
					goto __obf_state_803_2;
				}
				goto IL_004f;
			__obf_state_803_2:
				((RewardItem)(this)).ChessCardLevel = (((RewardItem)(other)).ChessCardLevel);
				goto IL_004f;
			__obf_state_803_5:
				if (((RewardItem)(other)).ItemID != 0)
				{
					goto __obf_state_803_1;
				}
				goto IL_00c9;
			__obf_state_803_12:
				if (((RewardItem)(other)).ItemType != 0)
				{
					goto __obf_state_803_8;
				}
				goto IL_00b3;
			__obf_state_803_9:
				((RewardItem)(this)).ItemName = (string)(((RewardItem)(other)).ItemName);
				goto IL_0204;
			__obf_state_803_6:
				if (((RewardItem)(other)).ItemName.Length != 0)
				{
					goto __obf_state_803_9;
				}
				goto IL_0204;
			__obf_state_803_8:
				((RewardItem)(this)).ItemType = (((RewardItem)(other)).ItemType);
				goto IL_00b3;
			__obf_state_803_11:
				((RewardItem)(this)).MinCount = (((RewardItem)(other)).MinCount);
				goto IL_021a;
			__obf_state_803_3:
				((RewardItem)(this)).RandomWeight = (((RewardItem)(other)).RandomWeight);
				goto IL_00f1;
			__obf_state_803_4:
				if (((RewardItem)(other)).MinCount != 0)
				{
					goto __obf_state_803_11;
				}
				goto IL_021a;
			__obf_state_803_7:
				if (((RewardItem)(other)).MaxCount != 0)
				{
					goto __obf_state_803_0;
				}
				goto IL_01a9;
			__obf_state_803_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c9:
				goto __obf_state_803_6;
			IL_021a:
				goto __obf_state_803_7;
			IL_0204:
				goto __obf_state_803_4;
			IL_01a9:
				goto __obf_state_803_14;
			IL_00b3:
				goto __obf_state_803_5;
			IL_00f1:
				goto __obf_state_803_12;
			IL_004f:
				goto __obf_state_803_10;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 11:
						if (num2 != (uint)56)
						{
							goto IL_0212;
						}
						num = 17;
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 17:
						((RewardItem)(this)).ChessCardLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 != (uint)34) ? 7 : 13);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (num2 != (uint)(24))
						{
							goto IL_0212;
						}
						num = 6;
						continue;
					case 1:
						num = ((num2 != (uint)16) ? 5 : 8);
						continue;
					case 3:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 15 : 11);
						continue;
					case 9:
						num = ((num2 != (uint)8) ? 1 : 16);
						continue;
					case 12:
						((RewardItem)(this)).MinCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((RewardItem)(this)).MaxCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((RewardItem)(this)).ItemName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 0 : 9);
						continue;
					case 8:
						((RewardItem)(this)).ItemType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_0212;
						}
						num = 12;
						continue;
					case 16:
						((RewardItem)(this)).RandomWeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((RewardItem)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						{
							num = ((num2 > (uint)(40)) ? 3 : 14);
							continue;
						}
						IL_0212:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
