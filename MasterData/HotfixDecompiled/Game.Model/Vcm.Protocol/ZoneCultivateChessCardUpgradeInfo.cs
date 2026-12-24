namespace Vcm.Protocol
{
	public sealed class ZoneCultivateChessCardUpgradeInfo : IMessage<ZoneCultivateChessCardUpgradeInfo>, IMessage, IEquatable<ZoneCultivateChessCardUpgradeInfo>, IDeepCloneable<ZoneCultivateChessCardUpgradeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateChessCardUpgradeInfo> _parser = new MessageParser<ZoneCultivateChessCardUpgradeInfo>(() => new ZoneCultivateChessCardUpgradeInfo());

		private UnknownFieldSet _unknownFields;

		public const int ShopLevelFieldNumber = 1;

		private int shopLevel_;

		public const int ChessCardUpgradeUnlockedFieldNumber = 2;

		private bool chessCardUpgradeUnlocked_;

		public const int ChessCardUpgradeMaxTimesFieldNumber = 3;

		private int chessCardUpgradeMaxTimes_;

		public const int ChessCardUpgradeTimesFieldNumber = 4;

		private int chessCardUpgradeTimes_;

		public const int NextUpgradeCostFieldNumber = 5;

		private int nextUpgradeCost_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateChessCardUpgradeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Add((2138361805), (-2138361779))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateChessCardUpgradeInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ShopLevel
		{
			get
			{
				return shopLevel_;
			}
			set
			{
				shopLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool ChessCardUpgradeUnlocked
		{
			get
			{
				return chessCardUpgradeUnlocked_;
			}
			set
			{
				chessCardUpgradeUnlocked_ = value;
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
		public ZoneCultivateChessCardUpgradeInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChessCardUpgradeInfo(ZoneCultivateChessCardUpgradeInfo other)
			: this()
		{
			shopLevel_ = other.shopLevel_;
			chessCardUpgradeUnlocked_ = other.chessCardUpgradeUnlocked_;
			chessCardUpgradeMaxTimes_ = other.chessCardUpgradeMaxTimes_;
			chessCardUpgradeTimes_ = other.chessCardUpgradeTimes_;
			nextUpgradeCost_ = other.nextUpgradeCost_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChessCardUpgradeInfo Clone()
		{
			return new ZoneCultivateChessCardUpgradeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateChessCardUpgradeInfo)(this)).Equals((ZoneCultivateChessCardUpgradeInfo)(other as ZoneCultivateChessCardUpgradeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateChessCardUpgradeInfo other)
		{
			int num = ((other == null) ? 9 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 0 : 3);
					break;
				case 10:
					num = ((((ZoneCultivateChessCardUpgradeInfo)(this)).NextUpgradeCost != ((ZoneCultivateChessCardUpgradeInfo)(other)).NextUpgradeCost) ? 8 : 7);
					break;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((((ZoneCultivateChessCardUpgradeInfo)(this)).ShopLevel == ((ZoneCultivateChessCardUpgradeInfo)(other)).ShopLevel) ? 13 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeTimes == ((ZoneCultivateChessCardUpgradeInfo)(other)).ChessCardUpgradeTimes) ? 10 : 6);
					break;
				case 13:
					num = ((((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeUnlocked != ((ZoneCultivateChessCardUpgradeInfo)(other)).ChessCardUpgradeUnlocked) ? 1 : 12);
					break;
				case 12:
					num = ((((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeMaxTimes != ((ZoneCultivateChessCardUpgradeInfo)(other)).ChessCardUpgradeMaxTimes) ? 4 : 11);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeUnlocked.GetHashCode()));
					goto IL_0134;
				case 5:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeMaxTimes.GetHashCode()));
					goto IL_0075;
				case 4:
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).NextUpgradeCost != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01b9;
				case 0:
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeMaxTimes != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0075;
				case 8:
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeTimes != 0)
					{
						num = 2;
						continue;
					}
					goto IL_011e;
				case 3:
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeUnlocked)
					{
						num = 10;
						continue;
					}
					goto IL_0134;
				case 7:
					num2 ^= ((ZoneCultivateChessCardUpgradeInfo)(this)).ShopLevel.GetHashCode();
					goto IL_0041;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).ShopLevel != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0041;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChessCardUpgradeInfo)(this)).NextUpgradeCost.GetHashCode()));
					goto IL_01b9;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeTimes.GetHashCode()));
					goto IL_011e;
				case 9:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0041:
					num = 3;
					continue;
					IL_0075:
					num = 8;
					continue;
					IL_011e:
					num = 4;
					continue;
					IL_0134:
					num = 0;
					continue;
					IL_01b9:
					num = 5;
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
						goto __obf_state_651_default;
			__obf_state_651_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeMaxTimes));
				goto IL_006f;
			__obf_state_651_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_651_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeUnlocked ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0179;
			__obf_state_651_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChessCardUpgradeInfo)(this)).ShopLevel));
				goto IL_00cb;
			__obf_state_651_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeTimes));
				goto IL_011f;
			__obf_state_651_3:
				if (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeUnlocked)
				{
					goto __obf_state_651_6;
				}
				goto IL_0179;
			__obf_state_651_11:
				if (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeMaxTimes != 0)
				{
					goto __obf_state_651_1;
				}
				goto IL_006f;
			__obf_state_651_default:
				if (((ZoneCultivateChessCardUpgradeInfo)(this)).ShopLevel != 0)
				{
					goto __obf_state_651_7;
				}
				goto IL_00cb;
			__obf_state_651_5:
				if (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeTimes != 0)
				{
					goto __obf_state_651_2;
				}
				goto IL_011f;
			__obf_state_651_0:
				if (((ZoneCultivateChessCardUpgradeInfo)(this)).NextUpgradeCost != 0)
				{
					goto __obf_state_651_4;
				}
				goto IL_01bd;
			__obf_state_651_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChessCardUpgradeInfo)(this)).NextUpgradeCost));
				goto IL_01bd;
			__obf_state_651_9:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_651_10;
					}
					return;
				}
			IL_00cb:
				goto __obf_state_651_3;
			IL_01bd:
				goto __obf_state_651_9;
			IL_0179:
				goto __obf_state_651_11;
			IL_006f:
				goto __obf_state_651_5;
			IL_011f:
				goto __obf_state_651_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 11:
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeMaxTimes != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00dc;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChessCardUpgradeInfo)(this)).ShopLevel))));
					goto IL_0173;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeTimes))));
					goto IL_0168;
				case 8:
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeUnlocked)
					{
						num = 5;
						continue;
					}
					goto IL_01ff;
				case 3:
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).NextUpgradeCost != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00e7;
				case 0:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_01ff;
				default:
					num2 = 0;
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).ShopLevel != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0173;
				case 9:
					if (((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeTimes != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0168;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateChessCardUpgradeInfo)(this)).NextUpgradeCost))));
					goto IL_00e7;
				case 7:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeMaxTimes));
						goto IL_00dc;
					}
					IL_0173:
					num = 8;
					continue;
					IL_00e7:
					num = 0;
					continue;
					IL_00dc:
					num = 9;
					continue;
					IL_01ff:
					num = 11;
					continue;
					IL_0168:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateChessCardUpgradeInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_652_default;
			__obf_state_652_6:
				((ZoneCultivateChessCardUpgradeInfo)(this)).NextUpgradeCost = (((ZoneCultivateChessCardUpgradeInfo)(other)).NextUpgradeCost);
				goto IL_0091;
			__obf_state_652_9:
				((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeMaxTimes = (((ZoneCultivateChessCardUpgradeInfo)(other)).ChessCardUpgradeMaxTimes);
				goto IL_0133;
			__obf_state_652_7:
				((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeUnlocked = ((((ZoneCultivateChessCardUpgradeInfo)(other)).ChessCardUpgradeUnlocked ? ((byte)1) : ((byte)0))) != 0;
				goto IL_007e;
			__obf_state_652_3:
				if (((ZoneCultivateChessCardUpgradeInfo)(other)).ChessCardUpgradeUnlocked)
				{
					goto __obf_state_652_7;
				}
				goto IL_007e;
			__obf_state_652_5:
				if (((ZoneCultivateChessCardUpgradeInfo)(other)).ChessCardUpgradeMaxTimes != 0)
				{
					goto __obf_state_652_9;
				}
				goto IL_0133;
			__obf_state_652_2:
				if (((ZoneCultivateChessCardUpgradeInfo)(other)).NextUpgradeCost != 0)
				{
					goto __obf_state_652_6;
				}
				goto IL_0091;
			__obf_state_652_4:
				((ZoneCultivateChessCardUpgradeInfo)(this)).ShopLevel = (((ZoneCultivateChessCardUpgradeInfo)(other)).ShopLevel);
				goto IL_00eb;
			__obf_state_652_8:
				if (((ZoneCultivateChessCardUpgradeInfo)(other)).ChessCardUpgradeTimes != 0)
				{
					goto __obf_state_652_1;
				}
				goto IL_009c;
			__obf_state_652_1:
				((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeTimes = (((ZoneCultivateChessCardUpgradeInfo)(other)).ChessCardUpgradeTimes);
				goto IL_009c;
			__obf_state_652_default:
				if (((ZoneCultivateChessCardUpgradeInfo)(other)).ShopLevel != 0)
				{
					goto __obf_state_652_4;
				}
				goto IL_00eb;
			__obf_state_652_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007e:
				goto __obf_state_652_5;
			IL_009c:
				goto __obf_state_652_2;
			IL_00eb:
				goto __obf_state_652_3;
			IL_0133:
				goto __obf_state_652_8;
			IL_0091:
				goto __obf_state_652_0;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)(24)) ? 2 : 9);
						continue;
					case 0:
						num = ((num2 == (uint)8) ? 3 : 10);
						continue;
					case 12:
						((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
						((ZoneCultivateChessCardUpgradeInfo)(this)).ShopLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeMaxTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 0 : 1);
						continue;
					case 4:
						((ZoneCultivateChessCardUpgradeInfo)(this)).ChessCardUpgradeUnlocked = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						num = ((num2 == (uint)32) ? 12 : 11);
						continue;
					case 10:
						if (num2 != (uint)16)
						{
							goto IL_0169;
						}
						num = 4;
						continue;
					case 11:
						if (num2 == (uint)(40))
						{
							num = 8;
							continue;
						}
						goto IL_0169;
					case 8:
						{
							((ZoneCultivateChessCardUpgradeInfo)(this)).NextUpgradeCost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0169:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
