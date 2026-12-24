namespace Vcm.Protocol
{
	public sealed class ZoneVtuberUpgradeAttributeInfoMsg : IMessage<ZoneVtuberUpgradeAttributeInfoMsg>, IMessage, IEquatable<ZoneVtuberUpgradeAttributeInfoMsg>, IDeepCloneable<ZoneVtuberUpgradeAttributeInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberUpgradeAttributeInfoMsg> _parser = new MessageParser<ZoneVtuberUpgradeAttributeInfoMsg>(() => new ZoneVtuberUpgradeAttributeInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int StarLevelFieldNumber = 2;

		private int starLevel_;

		public const int MaxLeaderStatusIdFieldNumber = 3;

		private int maxLeaderStatusId_;

		public const int AttrInfoFieldNumber = 11;

		private Cfg.IpCharacter.UpgradeIPCharacterAttr attrInfo_;

		public const int CostInfoFieldNumber = 12;

		private IpCharacterLevelCostInfo costInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberUpgradeAttributeInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberUpgradeAttributeInfoMsg.Descriptor;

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
		public int StarLevel
		{
			get
			{
				return starLevel_;
			}
			set
			{
				starLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxLeaderStatusId
		{
			get
			{
				return maxLeaderStatusId_;
			}
			set
			{
				maxLeaderStatusId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public Cfg.IpCharacter.UpgradeIPCharacterAttr AttrInfo
		{
			get
			{
				return attrInfo_;
			}
			set
			{
				attrInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public IpCharacterLevelCostInfo CostInfo
		{
			get
			{
				return costInfo_;
			}
			set
			{
				costInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeInfoMsg(ZoneVtuberUpgradeAttributeInfoMsg other)
		{
			int num = 1;
			ZoneVtuberUpgradeAttributeInfoMsg zoneVtuberUpgradeAttributeInfoMsg5 = default;
			ZoneVtuberUpgradeAttributeInfoMsg zoneVtuberUpgradeAttributeInfoMsg3 = default;
			ZoneVtuberUpgradeAttributeInfoMsg zoneVtuberUpgradeAttributeInfoMsg2 = default;
			object obj2 = default;
			ZoneVtuberUpgradeAttributeInfoMsg zoneVtuberUpgradeAttributeInfoMsg = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberUpgradeAttributeInfoMsg zoneVtuberUpgradeAttributeInfoMsg4;
				object obj3;
				ZoneVtuberUpgradeAttributeInfoMsg zoneVtuberUpgradeAttributeInfoMsg6;
				object obj4;
				switch (num)
				{
				case 6:
					zoneVtuberUpgradeAttributeInfoMsg4 = zoneVtuberUpgradeAttributeInfoMsg5;
					obj3 = null;
					goto IL_00c4;
				case 0:
					zoneVtuberUpgradeAttributeInfoMsg4 = zoneVtuberUpgradeAttributeInfoMsg5;
					obj3 = ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other.attrInfo_)).Clone();
					goto IL_00c4;
				case 3:
					zoneVtuberUpgradeAttributeInfoMsg6 = zoneVtuberUpgradeAttributeInfoMsg3;
					obj4 = null;
					goto IL_00eb;
				case 2:
					zoneVtuberUpgradeAttributeInfoMsg6 = zoneVtuberUpgradeAttributeInfoMsg3;
					obj4 = ((IpCharacterLevelCostInfo)(other.costInfo_)).Clone();
					goto IL_00eb;
				case 5:
					zoneVtuberUpgradeAttributeInfoMsg2.attrInfo_ = (Cfg.IpCharacter.UpgradeIPCharacterAttr)obj2;
					if (other.costInfo_ == null)
					{
						zoneVtuberUpgradeAttributeInfoMsg3 = this;
						num = 3;
					}
					else
					{
						zoneVtuberUpgradeAttributeInfoMsg3 = this;
						num = 2;
					}
					continue;
				case 4:
					{
						zoneVtuberUpgradeAttributeInfoMsg.costInfo_ = (IpCharacterLevelCostInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj2 = obj3;
					zoneVtuberUpgradeAttributeInfoMsg2 = zoneVtuberUpgradeAttributeInfoMsg4;
					num = 5;
					continue;
					IL_00eb:
					obj = obj4;
					zoneVtuberUpgradeAttributeInfoMsg = zoneVtuberUpgradeAttributeInfoMsg6;
					num = 4;
					continue;
				}
				this..ctor();
				vtuberIpId_ = other.vtuberIpId_;
				starLevel_ = other.starLevel_;
				maxLeaderStatusId_ = other.maxLeaderStatusId_;
				if (other.attrInfo_ == null)
				{
					zoneVtuberUpgradeAttributeInfoMsg5 = this;
					num = 6;
				}
				else
				{
					zoneVtuberUpgradeAttributeInfoMsg5 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUpgradeAttributeInfoMsg Clone()
		{
			return new ZoneVtuberUpgradeAttributeInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberUpgradeAttributeInfoMsg)(this)).Equals((ZoneVtuberUpgradeAttributeInfoMsg)(other as ZoneVtuberUpgradeAttributeInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberUpgradeAttributeInfoMsg other)
		{
			int num = ((other != null) ? 10 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((ZoneVtuberUpgradeAttributeInfoMsg)(this)).MaxLeaderStatusId != ((ZoneVtuberUpgradeAttributeInfoMsg)(other)).MaxLeaderStatusId) ? 4 : 9);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					num = ((other == this) ? 7 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ZoneVtuberUpgradeAttributeInfoMsg)(this)).StarLevel == ((ZoneVtuberUpgradeAttributeInfoMsg)(other)).StarLevel) ? 6 : 11);
					break;
				case 9:
					num = ((!object.Equals(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).AttrInfo, ((ZoneVtuberUpgradeAttributeInfoMsg)(other)).AttrInfo)) ? 3 : 12);
					break;
				case 13:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneVtuberUpgradeAttributeInfoMsg)(this)).VtuberIpId != ((ZoneVtuberUpgradeAttributeInfoMsg)(other)).VtuberIpId) ? 13 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((!object.Equals(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).CostInfo, ((ZoneVtuberUpgradeAttributeInfoMsg)(other)).CostInfo)) ? 8 : 5);
					break;
				case 5:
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
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).MaxLeaderStatusId.GetHashCode()));
					goto IL_012f;
				case 10:
					if (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).StarLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_006c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).VtuberIpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005c;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).CostInfo.GetHashCode()));
					goto IL_00b8;
				case 0:
					if (costInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00b8;
				case 6:
					num2 ^= ((ZoneVtuberUpgradeAttributeInfoMsg)(this)).AttrInfo.GetHashCode();
					goto IL_0124;
				case 5:
					num2 ^= ((ZoneVtuberUpgradeAttributeInfoMsg)(this)).StarLevel.GetHashCode();
					goto IL_006c;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).VtuberIpId.GetHashCode()));
					goto IL_005c;
				case 1:
					if (attrInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0124;
				case 9:
					{
						if (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).MaxLeaderStatusId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_012f;
					}
					IL_006c:
					num = 9;
					continue;
					IL_0124:
					num = 0;
					continue;
					IL_012f:
					num = 1;
					continue;
					IL_00b8:
					num = 3;
					continue;
					IL_005c:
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
						goto __obf_state_1156_default;
			__obf_state_1156_10:
				if (_unknownFields != null)
				{
					goto __obf_state_1156_0;
				}
				return;
			__obf_state_1156_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberUpgradeAttributeInfoMsg)(this)).StarLevel));
				goto IL_015d;
			__obf_state_1156_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).CostInfo));
				goto IL_0152;
			__obf_state_1156_1:
				if (attrInfo_ != null)
				{
					goto __obf_state_1156_6;
				}
				goto IL_01bf;
			__obf_state_1156_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberUpgradeAttributeInfoMsg)(this)).VtuberIpId));
				goto IL_00bf;
			__obf_state_1156_9:
				if (costInfo_ != null)
				{
					goto __obf_state_1156_3;
				}
				goto IL_0152;
			__obf_state_1156_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1156_8:
				if (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).StarLevel != 0)
				{
					goto __obf_state_1156_4;
				}
				goto IL_015d;
			__obf_state_1156_default:
				if (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).VtuberIpId != 0)
				{
					goto __obf_state_1156_5;
				}
				goto IL_00bf;
			__obf_state_1156_2:
				if (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).MaxLeaderStatusId != 0)
				{
					goto __obf_state_1156_7;
				}
				goto IL_01b4;
			__obf_state_1156_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).AttrInfo));
				goto IL_01bf;
			__obf_state_1156_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberUpgradeAttributeInfoMsg)(this)).MaxLeaderStatusId));
					goto IL_01b4;
				}
			IL_01b4:
				goto __obf_state_1156_1;
			IL_0152:
				goto __obf_state_1156_10;
			IL_015d:
				goto __obf_state_1156_2;
			IL_00bf:
				goto __obf_state_1156_8;
			IL_01bf:
				goto __obf_state_1156_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (attrInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0053;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneVtuberUpgradeAttributeInfoMsg)(this)).VtuberIpId))))));
					goto IL_00a7;
				case 7:
					if (costInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_018f;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberUpgradeAttributeInfoMsg)(this)).MaxLeaderStatusId));
					goto IL_00c2;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).AttrInfo));
					goto IL_0053;
				default:
					num2 = 0;
					if (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).VtuberIpId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00a7;
				case 10:
					if (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).StarLevel != 0)
					{
						num = 2;
						continue;
					}
					goto IL_019a;
				case 11:
					if (((ZoneVtuberUpgradeAttributeInfoMsg)(this)).MaxLeaderStatusId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00c2;
				case 4:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).CostInfo))));
					goto IL_018f;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneVtuberUpgradeAttributeInfoMsg)(this)).StarLevel))));
					goto IL_019a;
				case 9:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_018f:
					num = 4;
					continue;
					IL_00a7:
					num = 10;
					continue;
					IL_019a:
					num = 11;
					continue;
					IL_00c2:
					num = 1;
					continue;
					IL_0053:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberUpgradeAttributeInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1157_default;
			__obf_state_1157_default:
				if (((ZoneVtuberUpgradeAttributeInfoMsg)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1157_8;
				}
				goto IL_00c9;
			__obf_state_1157_14:
				((ZoneVtuberUpgradeAttributeInfoMsg)(this)).CostInfo = (IpCharacterLevelCostInfo)(new IpCharacterLevelCostInfo());
				goto IL_008f;
			__obf_state_1157_2:
				((ZoneVtuberUpgradeAttributeInfoMsg)(this)).MaxLeaderStatusId = (((ZoneVtuberUpgradeAttributeInfoMsg)(other)).MaxLeaderStatusId);
				goto IL_0145;
			__obf_state_1157_0:
				if (((ZoneVtuberUpgradeAttributeInfoMsg)(other)).StarLevel != 0)
				{
					goto __obf_state_1157_9;
				}
				goto IL_00e1;
			__obf_state_1157_5:
				if (other.attrInfo_ != null)
				{
					goto __obf_state_1157_6;
				}
				goto IL_013a;
			__obf_state_1157_8:
				((ZoneVtuberUpgradeAttributeInfoMsg)(this)).VtuberIpId = (((ZoneVtuberUpgradeAttributeInfoMsg)(other)).VtuberIpId);
				goto IL_00c9;
			__obf_state_1157_6:
				if (attrInfo_ == null)
				{
					goto __obf_state_1157_13;
				}
				goto IL_01e4;
			__obf_state_1157_11:
				if (costInfo_ == null)
				{
					goto __obf_state_1157_14;
				}
				goto IL_008f;
			__obf_state_1157_10:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).AttrInfo)).MergeFrom((Cfg.IpCharacter.UpgradeIPCharacterAttr)(((ZoneVtuberUpgradeAttributeInfoMsg)(other)).AttrInfo));
				goto IL_013a;
			__obf_state_1157_13:
				((ZoneVtuberUpgradeAttributeInfoMsg)(this)).AttrInfo = (Cfg.IpCharacter.UpgradeIPCharacterAttr)(new Cfg.IpCharacter.UpgradeIPCharacterAttr());
				goto IL_01e4;
			__obf_state_1157_12:
				if (((ZoneVtuberUpgradeAttributeInfoMsg)(other)).MaxLeaderStatusId != 0)
				{
					goto __obf_state_1157_2;
				}
				goto IL_0145;
			__obf_state_1157_3:
				if (other.costInfo_ != null)
				{
					goto __obf_state_1157_11;
				}
				goto IL_0184;
			__obf_state_1157_9:
				((ZoneVtuberUpgradeAttributeInfoMsg)(this)).StarLevel = (((ZoneVtuberUpgradeAttributeInfoMsg)(other)).StarLevel);
				goto IL_00e1;
			__obf_state_1157_1:
				((IpCharacterLevelCostInfo)(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).CostInfo)).MergeFrom((IpCharacterLevelCostInfo)(((ZoneVtuberUpgradeAttributeInfoMsg)(other)).CostInfo));
				goto IL_0184;
			__obf_state_1157_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0184:
				goto __obf_state_1157_4;
			IL_0145:
				goto __obf_state_1157_5;
			IL_008f:
				goto __obf_state_1157_1;
			IL_01e4:
				goto __obf_state_1157_10;
			IL_013a:
				goto __obf_state_1157_3;
			IL_00c9:
				goto __obf_state_1157_0;
			IL_00e1:
				goto __obf_state_1157_12;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						((ZoneVtuberUpgradeAttributeInfoMsg)(this)).StarLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 14:
						if (costInfo_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_015e;
					case 15:
						((ZoneVtuberUpgradeAttributeInfoMsg)(this)).CostInfo = (IpCharacterLevelCostInfo)(new IpCharacterLevelCostInfo());
						goto IL_015e;
					case 12:
						if (num2 == (uint)98)
						{
							num = 14;
							continue;
						}
						goto IL_0117;
					case 8:
						((ZoneVtuberUpgradeAttributeInfoMsg)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 9 : 11);
						continue;
					case 5:
						((ZoneVtuberUpgradeAttributeInfoMsg)(this)).AttrInfo = (Cfg.IpCharacter.UpgradeIPCharacterAttr)(new Cfg.IpCharacter.UpgradeIPCharacterAttr());
						goto IL_012d;
					case 6:
						((ZoneVtuberUpgradeAttributeInfoMsg)(this)).MaxLeaderStatusId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						num = ((num2 == (uint)8) ? 8 : 13);
						continue;
					case 10:
						num = ((num2 != (uint)90) ? 12 : 4);
						continue;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).CostInfo));
						break;
					case 4:
						if (attrInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_012d;
					case 9:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 10);
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberUpgradeAttributeInfoMsg)(this)).AttrInfo));
						break;
					case 13:
						{
							if (num2 == (uint)16)
							{
								num = 2;
								continue;
							}
							goto IL_0117;
						}
						IL_015e:
						num = 7;
						continue;
						IL_0117:
						num = 16;
						continue;
						IL_012d:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
