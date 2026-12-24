namespace Vcm.Protocol
{
	public sealed class ZoneCultivateUpgradeChessCardResp : IMessage<ZoneCultivateUpgradeChessCardResp>, IMessage, IEquatable<ZoneCultivateUpgradeChessCardResp>, IDeepCloneable<ZoneCultivateUpgradeChessCardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateUpgradeChessCardResp> _parser = new MessageParser<ZoneCultivateUpgradeChessCardResp>(() => new ZoneCultivateUpgradeChessCardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CardFieldNumber = 2;

		private ChessCardShopCardInfo card_;

		public const int NextUpgradeCostFieldNumber = 3;

		private int nextUpgradeCost_;

		public const int ChessCardUpgradeMaxTimesFieldNumber = 4;

		private int chessCardUpgradeMaxTimes_;

		public const int ChessCardUpgradeTimesFieldNumber = 5;

		private int chessCardUpgradeTimes_;

		public const int RemainPointsFieldNumber = 6;

		private int remainPoints_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateUpgradeChessCardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[84];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateUpgradeChessCardResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessCardShopCardInfo Card
		{
			get
			{
				return card_;
			}
			set
			{
				card_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NextUpgradeCost
		{
			get
			{
				return nextUpgradeCost_;
			}
			set
			{
				nextUpgradeCost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChessCardUpgradeMaxTimes
		{
			get
			{
				return chessCardUpgradeMaxTimes_;
			}
			set
			{
				chessCardUpgradeMaxTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChessCardUpgradeTimes
		{
			get
			{
				return chessCardUpgradeTimes_;
			}
			set
			{
				chessCardUpgradeTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainPoints
		{
			get
			{
				return remainPoints_;
			}
			set
			{
				remainPoints_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUpgradeChessCardResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUpgradeChessCardResp(ZoneCultivateUpgradeChessCardResp other)
		{
			int num = 0;
			ZoneCultivateUpgradeChessCardResp zoneCultivateUpgradeChessCardResp5 = default;
			ZoneCultivateUpgradeChessCardResp zoneCultivateUpgradeChessCardResp2 = default;
			ZoneCultivateUpgradeChessCardResp zoneCultivateUpgradeChessCardResp4 = default;
			object obj3 = default;
			ZoneCultivateUpgradeChessCardResp zoneCultivateUpgradeChessCardResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateUpgradeChessCardResp zoneCultivateUpgradeChessCardResp6;
				object obj4;
				ZoneCultivateUpgradeChessCardResp zoneCultivateUpgradeChessCardResp3;
				object obj2;
				switch (num)
				{
				case 4:
					zoneCultivateUpgradeChessCardResp6 = zoneCultivateUpgradeChessCardResp5;
					obj4 = ((ChessCardShopCardInfo)(other.card_)).Clone();
					goto IL_00c7;
				case 2:
					zoneCultivateUpgradeChessCardResp3 = zoneCultivateUpgradeChessCardResp2;
					obj2 = null;
					goto IL_00a0;
				case 3:
					zoneCultivateUpgradeChessCardResp6 = zoneCultivateUpgradeChessCardResp5;
					obj4 = null;
					goto IL_00c7;
				case 6:
					zoneCultivateUpgradeChessCardResp4.retInfo_ = (RetInfo)obj3;
					if (other.card_ == null)
					{
						zoneCultivateUpgradeChessCardResp5 = this;
						num = 3;
					}
					else
					{
						zoneCultivateUpgradeChessCardResp5 = this;
						num = 4;
					}
					break;
				case 5:
					zoneCultivateUpgradeChessCardResp3 = zoneCultivateUpgradeChessCardResp2;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateUpgradeChessCardResp2 = this;
						num = 2;
					}
					else
					{
						zoneCultivateUpgradeChessCardResp2 = this;
						num = 5;
					}
					break;
				case 1:
					{
						zoneCultivateUpgradeChessCardResp.card_ = (ChessCardShopCardInfo)obj;
						nextUpgradeCost_ = other.nextUpgradeCost_;
						chessCardUpgradeMaxTimes_ = other.chessCardUpgradeMaxTimes_;
						chessCardUpgradeTimes_ = other.chessCardUpgradeTimes_;
						remainPoints_ = other.remainPoints_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a0:
					obj3 = obj2;
					zoneCultivateUpgradeChessCardResp4 = zoneCultivateUpgradeChessCardResp3;
					num = 6;
					break;
					IL_00c7:
					obj = obj4;
					zoneCultivateUpgradeChessCardResp = zoneCultivateUpgradeChessCardResp6;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUpgradeChessCardResp Clone()
		{
			return new ZoneCultivateUpgradeChessCardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateUpgradeChessCardResp)(this)).Equals((ZoneCultivateUpgradeChessCardResp)(other as ZoneCultivateUpgradeChessCardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateUpgradeChessCardResp other)
		{
			int num = ((other != null) ? 12 : 9);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!object.Equals(((ZoneCultivateUpgradeChessCardResp)(this)).Card, ((ZoneCultivateUpgradeChessCardResp)(other)).Card)) ? 7 : 6);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneCultivateUpgradeChessCardResp)(this)).NextUpgradeCost != ((ZoneCultivateUpgradeChessCardResp)(other)).NextUpgradeCost) ? 2 : 8);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = (object.Equals(((ZoneCultivateUpgradeChessCardResp)(this)).RetInfo, ((ZoneCultivateUpgradeChessCardResp)(other)).RetInfo) ? 0 : 4);
					break;
				case 15:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZoneCultivateUpgradeChessCardResp)(this)).RemainPoints != ((ZoneCultivateUpgradeChessCardResp)(other)).RemainPoints) ? 1 : 14);
					break;
				case 5:
					num = ((((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeTimes != ((ZoneCultivateUpgradeChessCardResp)(other)).ChessCardUpgradeTimes) ? 3 : 11);
					break;
				case 8:
					num = ((((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeMaxTimes != ((ZoneCultivateUpgradeChessCardResp)(other)).ChessCardUpgradeMaxTimes) ? 15 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((other != this) ? 13 : 10);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateUpgradeChessCardResp)(this)).RemainPoints.GetHashCode()));
					goto IL_01f2;
				case 4:
					num2 ^= ((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeMaxTimes.GetHashCode();
					goto IL_00fd;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeTimes.GetHashCode()));
					goto IL_013f;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateUpgradeChessCardResp)(this)).Card.GetHashCode()));
					goto IL_019d;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00f2;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateUpgradeChessCardResp)(this)).NextUpgradeCost.GetHashCode()));
					goto IL_021d;
				case 12:
					if (((ZoneCultivateUpgradeChessCardResp)(this)).NextUpgradeCost != 0)
					{
						num = 13;
						continue;
					}
					goto IL_021d;
				case 0:
					if (((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeMaxTimes != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00fd;
				case 3:
					if (card_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_019d;
				case 7:
					num2 ^= ((ZoneCultivateUpgradeChessCardResp)(this)).RetInfo.GetHashCode();
					goto IL_00f2;
				case 10:
					if (((ZoneCultivateUpgradeChessCardResp)(this)).RemainPoints != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01f2;
				case 9:
					{
						if (((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeTimes != 0)
						{
							num = 2;
							continue;
						}
						goto IL_013f;
					}
					IL_00fd:
					num = 9;
					continue;
					IL_01f2:
					num = 6;
					continue;
					IL_021d:
					num = 0;
					continue;
					IL_00f2:
					num = 3;
					continue;
					IL_019d:
					num = 12;
					continue;
					IL_013f:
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
						goto __obf_state_733_default;
			__obf_state_733_10:
				if (((ZoneCultivateUpgradeChessCardResp)(this)).RemainPoints != 0)
				{
					goto __obf_state_733_7;
				}
				goto IL_0277;
			__obf_state_733_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateUpgradeChessCardResp)(this)).RemainPoints));
				goto IL_0277;
			__obf_state_733_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_733_3:
				if (card_ != null)
				{
					goto __obf_state_733_8;
				}
				goto IL_00da;
			__obf_state_733_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateUpgradeChessCardResp)(this)).RetInfo));
				goto IL_0051;
			__obf_state_733_default:
				if (retInfo_ != null)
				{
					goto __obf_state_733_11;
				}
				goto IL_0051;
			__obf_state_733_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateUpgradeChessCardResp)(this)).NextUpgradeCost));
				goto IL_01b8;
			__obf_state_733_12:
				if (((ZoneCultivateUpgradeChessCardResp)(this)).NextUpgradeCost != 0)
				{
					goto __obf_state_733_13;
				}
				goto IL_01b8;
			__obf_state_733_5:
				if (((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeTimes != 0)
				{
					goto __obf_state_733_0;
				}
				goto IL_0049;
			__obf_state_733_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeMaxTimes));
				goto IL_0139;
			__obf_state_733_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeTimes));
				goto IL_0049;
			__obf_state_733_9:
				if (((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeMaxTimes != 0)
				{
					goto __obf_state_733_2;
				}
				goto IL_0139;
			__obf_state_733_1:
				if (_unknownFields != null)
				{
					goto __obf_state_733_6;
				}
				return;
			__obf_state_733_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateUpgradeChessCardResp)(this)).Card));
					goto IL_00da;
				}
			IL_0277:
				goto __obf_state_733_1;
			IL_00da:
				goto __obf_state_733_12;
			IL_0139:
				goto __obf_state_733_5;
			IL_0049:
				goto __obf_state_733_10;
			IL_01b8:
				goto __obf_state_733_9;
			IL_0051:
				goto __obf_state_733_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateUpgradeChessCardResp)(this)).RemainPoints))));
					goto IL_018a;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateUpgradeChessCardResp)(this)).NextUpgradeCost));
					goto IL_0162;
				case 6:
					if (card_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_0125;
				case 0:
					if (((ZoneCultivateUpgradeChessCardResp)(this)).NextUpgradeCost != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0162;
				case 4:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_01ed;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateUpgradeChessCardResp)(this)).RetInfo))));
					goto IL_01ed;
				case 3:
					if (((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeMaxTimes != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0288;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeTimes))));
					goto IL_0203;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeMaxTimes));
					goto IL_0288;
				case 9:
					if (((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeTimes != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0203;
				case 5:
					if (((ZoneCultivateUpgradeChessCardResp)(this)).RemainPoints != 0)
					{
						num = 2;
						continue;
					}
					goto IL_018a;
				case 10:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateUpgradeChessCardResp)(this)).Card))));
						goto IL_0125;
					}
					IL_018a:
					num = 4;
					continue;
					IL_0125:
					num = 0;
					continue;
					IL_0203:
					num = 5;
					continue;
					IL_0288:
					num = 9;
					continue;
					IL_0162:
					num = 3;
					continue;
					IL_01ed:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateUpgradeChessCardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_734_default;
			__obf_state_734_16:
				if (((ZoneCultivateUpgradeChessCardResp)(other)).NextUpgradeCost != 0)
				{
					goto __obf_state_734_14;
				}
				goto IL_0149;
			__obf_state_734_4:
				((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeMaxTimes = (((ZoneCultivateUpgradeChessCardResp)(other)).ChessCardUpgradeMaxTimes);
				goto IL_00d8;
			__obf_state_734_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_734_1;
				}
				goto IL_01a7;
			__obf_state_734_14:
				((ZoneCultivateUpgradeChessCardResp)(this)).NextUpgradeCost = (((ZoneCultivateUpgradeChessCardResp)(other)).NextUpgradeCost);
				goto IL_0149;
			__obf_state_734_5:
				if (((ZoneCultivateUpgradeChessCardResp)(other)).ChessCardUpgradeMaxTimes != 0)
				{
					goto __obf_state_734_4;
				}
				goto IL_00d8;
			__obf_state_734_9:
				if (other.card_ != null)
				{
					goto __obf_state_734_13;
				}
				goto IL_00e3;
			__obf_state_734_12:
				((ChessCardShopCardInfo)(((ZoneCultivateUpgradeChessCardResp)(this)).Card)).MergeFrom((ChessCardShopCardInfo)(((ZoneCultivateUpgradeChessCardResp)(other)).Card));
				goto IL_00e3;
			__obf_state_734_7:
				((ZoneCultivateUpgradeChessCardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_019c;
			__obf_state_734_6:
				((RetInfo)(((ZoneCultivateUpgradeChessCardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateUpgradeChessCardResp)(other)).RetInfo));
				goto IL_01a7;
			__obf_state_734_11:
				if (((ZoneCultivateUpgradeChessCardResp)(other)).RemainPoints != 0)
				{
					goto __obf_state_734_3;
				}
				goto IL_0189;
			__obf_state_734_3:
				((ZoneCultivateUpgradeChessCardResp)(this)).RemainPoints = (((ZoneCultivateUpgradeChessCardResp)(other)).RemainPoints);
				goto IL_0189;
			__obf_state_734_10:
				((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeTimes = (((ZoneCultivateUpgradeChessCardResp)(other)).ChessCardUpgradeTimes);
				goto IL_00cd;
			__obf_state_734_13:
				if (card_ == null)
				{
					goto __obf_state_734_2;
				}
				goto IL_01fd;
			__obf_state_734_15:
				if (((ZoneCultivateUpgradeChessCardResp)(other)).ChessCardUpgradeTimes != 0)
				{
					goto __obf_state_734_10;
				}
				goto IL_00cd;
			__obf_state_734_2:
				((ZoneCultivateUpgradeChessCardResp)(this)).Card = (ChessCardShopCardInfo)(new ChessCardShopCardInfo());
				goto IL_01fd;
			__obf_state_734_1:
				if (retInfo_ == null)
				{
					goto __obf_state_734_7;
				}
				goto IL_019c;
			__obf_state_734_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0149:
				goto __obf_state_734_5;
			IL_01a7:
				goto __obf_state_734_9;
			IL_01fd:
				goto __obf_state_734_12;
			IL_00cd:
				goto __obf_state_734_11;
			IL_0189:
				goto __obf_state_734_0;
			IL_019c:
				goto __obf_state_734_6;
			IL_00d8:
				goto __obf_state_734_15;
			IL_00e3:
				goto __obf_state_734_16;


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
				int num = 14;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 12 : 3);
						continue;
					case 9:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_00f0;
						}
						num = 4;
						continue;
					case 5:
						num = ((num2 != (uint)(40)) ? 9 : 18);
						continue;
					case 2:
						((ZoneCultivateUpgradeChessCardResp)(this)).NextUpgradeCost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_011b;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateUpgradeChessCardResp)(this)).Card));
						break;
					case 8:
						((ZoneCultivateUpgradeChessCardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_011b;
					case 15:
						((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeMaxTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 13;
						continue;
					case 17:
						if (card_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_020d;
					case 4:
						((ZoneCultivateUpgradeChessCardResp)(this)).RemainPoints = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 == (uint)(24))
						{
							num = 2;
							continue;
						}
						goto IL_00f0;
					case 18:
						((ZoneCultivateUpgradeChessCardResp)(this)).ChessCardUpgradeTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)32) ? 15 : 5);
						continue;
					case 12:
						num = ((num2 == (uint)(10)) ? 6 : 10);
						continue;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateUpgradeChessCardResp)(this)).RetInfo));
						break;
					case 11:
						((ZoneCultivateUpgradeChessCardResp)(this)).Card = (ChessCardShopCardInfo)(new ChessCardShopCardInfo());
						goto IL_020d;
					case 10:
						{
							num = ((num2 != (uint)18) ? 7 : 17);
							continue;
						}
						IL_00f0:
						num = 1;
						continue;
						IL_011b:
						num = 16;
						continue;
						IL_020d:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
