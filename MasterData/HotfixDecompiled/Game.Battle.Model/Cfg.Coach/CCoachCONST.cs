namespace Cfg.Coach
{
	public sealed class CCoachCONST : IMessage<CCoachCONST>, IMessage, IEquatable<CCoachCONST>, IDeepCloneable<CCoachCONST>, IBufferMessage
	{
		private static readonly MessageParser<CCoachCONST> _parser = new MessageParser<CCoachCONST>(() => new CCoachCONST());

		private UnknownFieldSet _unknownFields;

		public const int PrivilegeActiveCDFieldNumber = 1;

		private int privilegeActiveCD_;

		public const int SupplyDeliveryTimeFieldNumber = 2;

		private int supplyDeliveryTime_;

		public const int SupplyDeliveryItemIdFieldNumber = 3;

		private int supplyDeliveryItemId_;

		public const int SupplyDeliveryItemQuantityFieldNumber = 4;

		private int supplyDeliveryItemQuantity_;

		public const int SupplyDeliveryMailTitleFieldNumber = 5;

		private string supplyDeliveryMailTitle_ = "";

		public const int SupplyDeliveryMailContentFieldNumber = 6;

		private string supplyDeliveryMailContent_ = "";

		public const int NoRankingFieldNumber = 7;

		private int noRanking_;

		[DebuggerNonUserCode]
		public static MessageParser<CCoachCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCoachCONST.Descriptor;

		[DebuggerNonUserCode]
		public int PrivilegeActiveCD
		{
			get
			{
				return privilegeActiveCD_;
			}
			set
			{
				privilegeActiveCD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SupplyDeliveryTime
		{
			get
			{
				return supplyDeliveryTime_;
			}
			set
			{
				supplyDeliveryTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SupplyDeliveryItemId
		{
			get
			{
				return supplyDeliveryItemId_;
			}
			set
			{
				supplyDeliveryItemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SupplyDeliveryItemQuantity
		{
			get
			{
				return supplyDeliveryItemQuantity_;
			}
			set
			{
				supplyDeliveryItemQuantity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string SupplyDeliveryMailTitle
		{
			get
			{
				return supplyDeliveryMailTitle_;
			}
			set
			{
				supplyDeliveryMailTitle_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string SupplyDeliveryMailContent
		{
			get
			{
				return supplyDeliveryMailContent_;
			}
			set
			{
				supplyDeliveryMailContent_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int NoRanking
		{
			get
			{
				return noRanking_;
			}
			set
			{
				noRanking_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCoachCONST()
		{
		}

		[DebuggerNonUserCode]
		public CCoachCONST(CCoachCONST other)
			: this()
		{
			privilegeActiveCD_ = other.privilegeActiveCD_;
			supplyDeliveryTime_ = other.supplyDeliveryTime_;
			supplyDeliveryItemId_ = other.supplyDeliveryItemId_;
			supplyDeliveryItemQuantity_ = other.supplyDeliveryItemQuantity_;
			supplyDeliveryMailTitle_ = other.supplyDeliveryMailTitle_;
			supplyDeliveryMailContent_ = other.supplyDeliveryMailContent_;
			noRanking_ = other.noRanking_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCoachCONST Clone()
		{
			return new CCoachCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCoachCONST)(this)).Equals((CCoachCONST)(other as CCoachCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCoachCONST other)
		{
			int num = ((other != null) ? 15 : 1);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((CCoachCONST)(this)).SupplyDeliveryItemId != ((CCoachCONST)(other)).SupplyDeliveryItemId) ? 4 : 6);
					break;
				case 3:
					num = ((((CCoachCONST)(this)).NoRanking != ((CCoachCONST)(other)).NoRanking) ? 8 : 11);
					break;
				case 10:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 13:
					num = ((((CCoachCONST)(this)).SupplyDeliveryMailContent != ((CCoachCONST)(other)).SupplyDeliveryMailContent) ? 17 : 3);
					break;
				case 16:
					num = ((((CCoachCONST)(this)).PrivilegeActiveCD != ((CCoachCONST)(other)).PrivilegeActiveCD) ? 2 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 12:
					num = ((!(((CCoachCONST)(this)).SupplyDeliveryMailTitle != ((CCoachCONST)(other)).SupplyDeliveryMailTitle)) ? 13 : 10);
					break;
				case 2:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((((CCoachCONST)(this)).SupplyDeliveryTime != ((CCoachCONST)(other)).SupplyDeliveryTime) ? 5 : 7);
					break;
				case 6:
					num = ((((CCoachCONST)(this)).SupplyDeliveryItemQuantity != ((CCoachCONST)(other)).SupplyDeliveryItemQuantity) ? 14 : 12);
					break;
				case 15:
					num = ((other == this) ? 9 : 16);
					break;
				case 17:
					return (byte)(0) != 0;
				case 11:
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
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 10:
					num2 ^= ((CCoachCONST)(this)).SupplyDeliveryItemId.GetHashCode();
					goto IL_01a4;
				case 15:
					num2 ^= ((CCoachCONST)(this)).PrivilegeActiveCD.GetHashCode();
					goto IL_0142;
				case 13:
					if (((CCoachCONST)(this)).SupplyDeliveryItemId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01a4;
				case 14:
					if (((CCoachCONST)(this)).SupplyDeliveryTime != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0200;
				case 7:
					if (((CCoachCONST)(this)).SupplyDeliveryMailTitle.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0066;
				case 5:
					num2 = ExprUtility.Xor((num2), (((CCoachCONST)(this)).SupplyDeliveryMailContent.GetHashCode()));
					goto IL_0137;
				case 2:
					if (((CCoachCONST)(this)).NoRanking != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b6;
				case 8:
					if (((CCoachCONST)(this)).SupplyDeliveryMailContent.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0137;
				case 9:
					num2 ^= ((CCoachCONST)(this)).SupplyDeliveryItemQuantity.GetHashCode();
					goto IL_0181;
				case 12:
					num2 ^= ((CCoachCONST)(this)).SupplyDeliveryMailTitle.GetHashCode();
					goto IL_0066;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCoachCONST)(this)).PrivilegeActiveCD != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0142;
				case 1:
					if (((CCoachCONST)(this)).SupplyDeliveryItemQuantity != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0181;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((CCoachCONST)(this)).NoRanking.GetHashCode();
					goto IL_00b6;
				case 0:
					{
						num2 ^= ((CCoachCONST)(this)).SupplyDeliveryTime.GetHashCode();
						goto IL_0200;
					}
					IL_0181:
					num = 7;
					continue;
					IL_0142:
					num = 14;
					continue;
					IL_00b6:
					num = 4;
					continue;
					IL_0137:
					num = 2;
					continue;
					IL_0066:
					num = 8;
					continue;
					IL_01a4:
					num = 1;
					continue;
					IL_0200:
					num = 13;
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
						goto __obf_state_1336_default;
			__obf_state_1336_13:
				if (((CCoachCONST)(this)).SupplyDeliveryItemQuantity != 0)
				{
					goto __obf_state_1336_3;
				}
				goto IL_00ca;
			__obf_state_1336_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCoachCONST)(this)).SupplyDeliveryTime));
				goto IL_01f5;
			__obf_state_1336_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCoachCONST)(this)).SupplyDeliveryItemId));
				goto IL_01ba;
			__obf_state_1336_14:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1336_8:
				if (((CCoachCONST)(this)).SupplyDeliveryMailContent.Length != 0)
				{
					goto __obf_state_1336_6;
				}
				goto IL_010c;
			__obf_state_1336_4:
				if (((CCoachCONST)(this)).NoRanking != 0)
				{
					goto __obf_state_1336_1;
				}
				goto IL_022e;
			__obf_state_1336_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCoachCONST)(this)).SupplyDeliveryItemQuantity));
				goto IL_00ca;
			__obf_state_1336_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1336_14;
				}
				return;
			__obf_state_1336_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCoachCONST)(this)).SupplyDeliveryMailTitle));
				goto IL_0223;
			__obf_state_1336_5:
				if (((CCoachCONST)(this)).SupplyDeliveryTime != 0)
				{
					goto __obf_state_1336_12;
				}
				goto IL_01f5;
			__obf_state_1336_11:
				if (((CCoachCONST)(this)).SupplyDeliveryMailTitle.Length != 0)
				{
					goto __obf_state_1336_9;
				}
				goto IL_0223;
			__obf_state_1336_10:
				if (((CCoachCONST)(this)).SupplyDeliveryItemId != 0)
				{
					goto __obf_state_1336_7;
				}
				goto IL_01ba;
			__obf_state_1336_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCoachCONST)(this)).NoRanking));
				goto IL_022e;
			__obf_state_1336_default:
				if (((CCoachCONST)(this)).PrivilegeActiveCD != 0)
				{
					goto __obf_state_1336_15;
				}
				goto IL_01df;
			__obf_state_1336_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCoachCONST)(this)).PrivilegeActiveCD));
				goto IL_01df;
			__obf_state_1336_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCoachCONST)(this)).SupplyDeliveryMailContent));
					goto IL_010c;
				}
			IL_01df:
				goto __obf_state_1336_5;
			IL_01ba:
				goto __obf_state_1336_13;
			IL_0223:
				goto __obf_state_1336_8;
			IL_01f5:
				goto __obf_state_1336_10;
			IL_022e:
				goto __obf_state_1336_2;
			IL_00ca:
				goto __obf_state_1336_11;
			IL_010c:
				goto __obf_state_1336_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCoachCONST)(this)).SupplyDeliveryItemId))))));
					goto IL_0059;
				case 12:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					if (((CCoachCONST)(this)).NoRanking != 0)
					{
						num = 15;
						continue;
					}
					goto IL_018d;
				case 3:
					if (((CCoachCONST)(this)).SupplyDeliveryTime != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0182;
				case 0:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CCoachCONST)(this)).SupplyDeliveryMailTitle));
					goto IL_0051;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCoachCONST)(this)).SupplyDeliveryTime));
					goto IL_0182;
				case 13:
					if (((CCoachCONST)(this)).SupplyDeliveryMailContent.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_02cc;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCoachCONST)(this)).PrivilegeActiveCD));
					goto IL_0061;
				case 11:
					if (((CCoachCONST)(this)).SupplyDeliveryMailTitle.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0051;
				case 8:
					if (((CCoachCONST)(this)).SupplyDeliveryItemQuantity != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01fd;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCoachCONST)(this)).SupplyDeliveryItemQuantity))));
					goto IL_01fd;
				default:
					num2 = 0;
					if (((CCoachCONST)(this)).PrivilegeActiveCD != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0061;
				case 6:
					if (((CCoachCONST)(this)).SupplyDeliveryItemId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0059;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CCoachCONST)(this)).SupplyDeliveryMailContent))));
					goto IL_02cc;
				case 15:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCoachCONST)(this)).NoRanking))));
						goto IL_018d;
					}
					IL_0182:
					num = 6;
					continue;
					IL_01fd:
					num = 11;
					continue;
					IL_0059:
					num = 8;
					continue;
					IL_0061:
					num = 3;
					continue;
					IL_018d:
					num = 0;
					continue;
					IL_02cc:
					num = 7;
					continue;
					IL_0051:
					num = 13;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCoachCONST other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1337_default;
			__obf_state_1337_3:
				((CCoachCONST)(this)).SupplyDeliveryTime = (((CCoachCONST)(other)).SupplyDeliveryTime);
				goto IL_00bf;
			__obf_state_1337_12:
				((CCoachCONST)(this)).SupplyDeliveryMailContent = (string)(((CCoachCONST)(other)).SupplyDeliveryMailContent);
				goto IL_0126;
			__obf_state_1337_10:
				if (((CCoachCONST)(other)).SupplyDeliveryItemId != 0)
				{
					goto __obf_state_1337_6;
				}
				goto IL_011b;
			__obf_state_1337_5:
				if (((CCoachCONST)(other)).SupplyDeliveryTime != 0)
				{
					goto __obf_state_1337_3;
				}
				goto IL_00bf;
			__obf_state_1337_1:
				((CCoachCONST)(this)).PrivilegeActiveCD = (((CCoachCONST)(other)).PrivilegeActiveCD);
				goto IL_0175;
			__obf_state_1337_0:
				((CCoachCONST)(this)).NoRanking = (((CCoachCONST)(other)).NoRanking);
				goto IL_00f8;
			__obf_state_1337_4:
				((CCoachCONST)(this)).SupplyDeliveryMailTitle = (string)(((CCoachCONST)(other)).SupplyDeliveryMailTitle);
				goto IL_0131;
			__obf_state_1337_6:
				((CCoachCONST)(this)).SupplyDeliveryItemId = (((CCoachCONST)(other)).SupplyDeliveryItemId);
				goto IL_011b;
			__obf_state_1337_default:
				if (((CCoachCONST)(other)).PrivilegeActiveCD != 0)
				{
					goto __obf_state_1337_1;
				}
				goto IL_0175;
			__obf_state_1337_8:
				if (((CCoachCONST)(other)).SupplyDeliveryItemQuantity != 0)
				{
					goto __obf_state_1337_11;
				}
				goto IL_00d5;
			__obf_state_1337_2:
				if (((CCoachCONST)(other)).SupplyDeliveryMailContent.Length != 0)
				{
					goto __obf_state_1337_12;
				}
				goto IL_0126;
			__obf_state_1337_9:
				if (((CCoachCONST)(other)).NoRanking != 0)
				{
					goto __obf_state_1337_0;
				}
				goto IL_00f8;
			__obf_state_1337_11:
				((CCoachCONST)(this)).SupplyDeliveryItemQuantity = (((CCoachCONST)(other)).SupplyDeliveryItemQuantity);
				goto IL_00d5;
			__obf_state_1337_14:
				if (((CCoachCONST)(other)).SupplyDeliveryMailTitle.Length != 0)
				{
					goto __obf_state_1337_4;
				}
				goto IL_0131;
			__obf_state_1337_13:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00bf:
				goto __obf_state_1337_10;
			IL_011b:
				goto __obf_state_1337_8;
			IL_00d5:
				goto __obf_state_1337_14;
			IL_0126:
				goto __obf_state_1337_9;
			IL_0131:
				goto __obf_state_1337_2;
			IL_00f8:
				goto __obf_state_1337_13;
			IL_0175:
				goto __obf_state_1337_5;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 6:
						num = ((num2 == (uint)16) ? 16 : 14);
						continue;
					case 13:
						if (num2 == (uint)56)
						{
							num = 8;
							continue;
						}
						goto IL_00b3;
					case 12:
						((CCoachCONST)(this)).SupplyDeliveryItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if (num2 != (uint)(24))
						{
							goto IL_00b3;
						}
						num = 12;
						continue;
					case 17:
						num = ((num2 != (uint)32) ? 9 : 1);
						continue;
					case 15:
						num = ((num2 <= (uint)ExprUtility.Add((-890109571), (890109613))) ? 17 : 10);
						continue;
					case 1:
						((CCoachCONST)(this)).SupplyDeliveryItemQuantity = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((CCoachCONST)(this)).NoRanking = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((CCoachCONST)(this)).SupplyDeliveryMailTitle = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						((CCoachCONST)(this)).PrivilegeActiveCD = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((CCoachCONST)(this)).SupplyDeliveryMailContent = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 9:
						if (num2 == (uint)(42))
						{
							num = 11;
							continue;
						}
						goto IL_00b3;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 <= (uint)(24)) ? 0 : 15);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)8) ? 2 : 6);
						continue;
					case 10:
						num = ((num2 != (uint)(50)) ? 13 : 3);
						continue;
					case 16:
						{
							((CCoachCONST)(this)).SupplyDeliveryTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00b3:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
