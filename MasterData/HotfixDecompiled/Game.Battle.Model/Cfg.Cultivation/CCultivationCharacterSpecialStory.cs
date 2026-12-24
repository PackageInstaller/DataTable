namespace Cfg.Cultivation
{
	public sealed class CCultivationCharacterSpecialStory : IMessage<CCultivationCharacterSpecialStory>, IMessage, IEquatable<CCultivationCharacterSpecialStory>, IDeepCloneable<CCultivationCharacterSpecialStory>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationCharacterSpecialStory> _parser = new MessageParser<CCultivationCharacterSpecialStory>(() => new CCultivationCharacterSpecialStory());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ScriptIDFieldNumber = 2;

		private int scriptID_;

		public const int IpIdFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int SepcialInviteLogicIDFieldNumber = 4;

		private int sepcialInviteLogicID_;

		public const int SepcialHealingLogicIDFieldNumber = 5;

		private int sepcialHealingLogicID_;

		public const int NormalInviteLogicIDFieldNumber = 6;

		private int normalInviteLogicID_;

		public const int NormalHealingLogicIDFieldNumber = 7;

		private int normalHealingLogicID_;

		public const int CommonHealingLogicIDFieldNumber = 8;

		private int commonHealingLogicID_;

		public const int FirstOverPressureLogicIDFieldNumber = 9;

		private int firstOverPressureLogicID_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationCharacterSpecialStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationCharacterSpecialStory.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SepcialInviteLogicID
		{
			get
			{
				return sepcialInviteLogicID_;
			}
			set
			{
				sepcialInviteLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SepcialHealingLogicID
		{
			get
			{
				return sepcialHealingLogicID_;
			}
			set
			{
				sepcialHealingLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NormalInviteLogicID
		{
			get
			{
				return normalInviteLogicID_;
			}
			set
			{
				normalInviteLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NormalHealingLogicID
		{
			get
			{
				return normalHealingLogicID_;
			}
			set
			{
				normalHealingLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CommonHealingLogicID
		{
			get
			{
				return commonHealingLogicID_;
			}
			set
			{
				commonHealingLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FirstOverPressureLogicID
		{
			get
			{
				return firstOverPressureLogicID_;
			}
			set
			{
				firstOverPressureLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationCharacterSpecialStory()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationCharacterSpecialStory(CCultivationCharacterSpecialStory other)
			: this()
		{
			iD_ = other.iD_;
			scriptID_ = other.scriptID_;
			ipId_ = other.ipId_;
			sepcialInviteLogicID_ = other.sepcialInviteLogicID_;
			sepcialHealingLogicID_ = other.sepcialHealingLogicID_;
			normalInviteLogicID_ = other.normalInviteLogicID_;
			normalHealingLogicID_ = other.normalHealingLogicID_;
			commonHealingLogicID_ = other.commonHealingLogicID_;
			firstOverPressureLogicID_ = other.firstOverPressureLogicID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationCharacterSpecialStory Clone()
		{
			return new CCultivationCharacterSpecialStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationCharacterSpecialStory)(this)).Equals((CCultivationCharacterSpecialStory)(other as CCultivationCharacterSpecialStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationCharacterSpecialStory other)
		{
			int num = ((other == null) ? 16 : 18);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((((CCultivationCharacterSpecialStory)(this)).CommonHealingLogicID == ((CCultivationCharacterSpecialStory)(other)).CommonHealingLogicID) ? 8 : 0);
					break;
				case 11:
					num = ((((CCultivationCharacterSpecialStory)(this)).IpId != ((CCultivationCharacterSpecialStory)(other)).IpId) ? 21 : 14);
					break;
				case 12:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 15:
					num = ((((CCultivationCharacterSpecialStory)(this)).NormalHealingLogicID == ((CCultivationCharacterSpecialStory)(other)).NormalHealingLogicID) ? 13 : 12);
					break;
				case 4:
					num = ((((CCultivationCharacterSpecialStory)(this)).ID != ((CCultivationCharacterSpecialStory)(other)).ID) ? 5 : 19);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((((CCultivationCharacterSpecialStory)(this)).SepcialInviteLogicID == ((CCultivationCharacterSpecialStory)(other)).SepcialInviteLogicID) ? 2 : 7);
					break;
				case 18:
					num = ((other != this) ? 4 : 1);
					break;
				case 9:
					num = ((((CCultivationCharacterSpecialStory)(this)).NormalInviteLogicID != ((CCultivationCharacterSpecialStory)(other)).NormalInviteLogicID) ? 10 : 15);
					break;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((((CCultivationCharacterSpecialStory)(this)).ScriptID == ((CCultivationCharacterSpecialStory)(other)).ScriptID) ? 11 : 17);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((CCultivationCharacterSpecialStory)(this)).SepcialHealingLogicID == ((CCultivationCharacterSpecialStory)(other)).SepcialHealingLogicID) ? 9 : 6);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((CCultivationCharacterSpecialStory)(this)).FirstOverPressureLogicID != ((CCultivationCharacterSpecialStory)(other)).FirstOverPressureLogicID) ? 20 : 3);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 18;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((CCultivationCharacterSpecialStory)(this)).SepcialHealingLogicID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0304;
				case 16:
					num2 ^= ((CCultivationCharacterSpecialStory)(this)).SepcialInviteLogicID.GetHashCode();
					goto IL_011e;
				case 5:
					num2 ^= ((CCultivationCharacterSpecialStory)(this)).NormalInviteLogicID.GetHashCode();
					goto IL_00fe;
				case 0:
					if (((CCultivationCharacterSpecialStory)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 10;
						continue;
					}
					goto IL_0245;
				case 6:
					num2 ^= ((CCultivationCharacterSpecialStory)(this)).NormalHealingLogicID.GetHashCode();
					goto IL_022f;
				case 17:
					if (((CCultivationCharacterSpecialStory)(this)).FirstOverPressureLogicID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0212;
				case 4:
					if (((CCultivationCharacterSpecialStory)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_023a;
				case 12:
					num2 ^= ((CCultivationCharacterSpecialStory)(this)).CommonHealingLogicID.GetHashCode();
					goto IL_0129;
				case 15:
					if (((CCultivationCharacterSpecialStory)(this)).NormalInviteLogicID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00fe;
				case 7:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 10:
					num2 = ExprUtility.Xor((num2), (((CCultivationCharacterSpecialStory)(this)).IpId.GetHashCode()));
					goto IL_0245;
				case 13:
					num2 = ExprUtility.Xor((num2), (((CCultivationCharacterSpecialStory)(this)).SepcialHealingLogicID.GetHashCode()));
					goto IL_0304;
				case 11:
					if (((CCultivationCharacterSpecialStory)(this)).CommonHealingLogicID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0129;
				case 14:
					if (((CCultivationCharacterSpecialStory)(this)).SepcialInviteLogicID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_011e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCultivationCharacterSpecialStory)(this)).ID != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0061;
				case 1:
					num2 ^= ((CCultivationCharacterSpecialStory)(this)).ScriptID.GetHashCode();
					goto IL_023a;
				case 8:
					num2 = ExprUtility.Xor((num2), (((CCultivationCharacterSpecialStory)(this)).FirstOverPressureLogicID.GetHashCode()));
					goto IL_0212;
				case 19:
					num2 ^= ((CCultivationCharacterSpecialStory)(this)).ID.GetHashCode();
					goto IL_0061;
				case 2:
					if (((CCultivationCharacterSpecialStory)(this)).NormalHealingLogicID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_022f;
				case 9:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0304:
					num = 15;
					continue;
					IL_0061:
					num = 4;
					continue;
					IL_0245:
					num = 14;
					continue;
					IL_00fe:
					num = 2;
					continue;
					IL_0129:
					num = 17;
					continue;
					IL_011e:
					num = 3;
					continue;
					IL_023a:
					num = 0;
					continue;
					IL_0212:
					num = 7;
					continue;
					IL_022f:
					num = 11;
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
						goto __obf_state_911_default;
			__obf_state_911_14:
				if (((CCultivationCharacterSpecialStory)(this)).SepcialInviteLogicID != 0)
				{
					goto __obf_state_911_16;
				}
				goto IL_0189;
			__obf_state_911_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCharacterSpecialStory)(this)).NormalInviteLogicID));
				goto IL_02df;
			__obf_state_911_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCharacterSpecialStory)(this)).SepcialHealingLogicID));
				goto IL_0143;
			__obf_state_911_12:
				if (_unknownFields != null)
				{
					goto __obf_state_911_9;
				}
				return;
			__obf_state_911_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCharacterSpecialStory)(this)).CommonHealingLogicID));
				goto IL_0061;
			__obf_state_911_4:
				if (((CCultivationCharacterSpecialStory)(this)).ScriptID != 0)
				{
					goto __obf_state_911_10;
				}
				goto IL_0281;
			__obf_state_911_default:
				if (((CCultivationCharacterSpecialStory)(this)).ID != 0)
				{
					goto __obf_state_911_8;
				}
				goto IL_0319;
			__obf_state_911_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCharacterSpecialStory)(this)).FirstOverPressureLogicID));
				goto IL_0083;
			__obf_state_911_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationCharacterSpecialStory)(this)).IpId));
				goto IL_028c;
			__obf_state_911_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCharacterSpecialStory)(this)).ID));
				goto IL_0319;
			__obf_state_911_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCharacterSpecialStory)(this)).NormalHealingLogicID));
				goto IL_00ba;
			__obf_state_911_3:
				if (((CCultivationCharacterSpecialStory)(this)).FirstOverPressureLogicID != 0)
				{
					goto __obf_state_911_6;
				}
				goto IL_0083;
			__obf_state_911_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCharacterSpecialStory)(this)).ScriptID));
				goto IL_0281;
			__obf_state_911_15:
				if (((CCultivationCharacterSpecialStory)(this)).NormalInviteLogicID != 0)
				{
					goto __obf_state_911_13;
				}
				goto IL_02df;
			__obf_state_911_17:
				if (((CCultivationCharacterSpecialStory)(this)).SepcialHealingLogicID != 0)
				{
					goto __obf_state_911_19;
				}
				goto IL_0143;
			__obf_state_911_1:
				if (((CCultivationCharacterSpecialStory)(this)).NormalHealingLogicID != 0)
				{
					goto __obf_state_911_18;
				}
				goto IL_00ba;
			__obf_state_911_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_911_0:
				if (((CCultivationCharacterSpecialStory)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_911_2;
				}
				goto IL_028c;
			__obf_state_911_5:
				if (((CCultivationCharacterSpecialStory)(this)).CommonHealingLogicID != 0)
				{
					goto __obf_state_911_11;
				}
				goto IL_0061;
			__obf_state_911_16:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCharacterSpecialStory)(this)).SepcialInviteLogicID));
					goto IL_0189;
				}
			IL_0061:
				goto __obf_state_911_3;
			IL_0189:
				goto __obf_state_911_17;
			IL_0143:
				goto __obf_state_911_15;
			IL_00ba:
				goto __obf_state_911_5;
			IL_028c:
				goto __obf_state_911_14;
			IL_0083:
				goto __obf_state_911_12;
			IL_02df:
				goto __obf_state_911_1;
			IL_0319:
				goto __obf_state_911_4;
			IL_0281:
				goto __obf_state_911_0;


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
				case 1:
					if (((CCultivationCharacterSpecialStory)(this)).SepcialHealingLogicID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01a8;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationCharacterSpecialStory)(this)).NormalInviteLogicID));
					goto IL_0076;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationCharacterSpecialStory)(this)).ScriptID))));
					goto IL_013f;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationCharacterSpecialStory)(this)).SepcialHealingLogicID))));
					goto IL_01a8;
				case 11:
					if (((CCultivationCharacterSpecialStory)(this)).ScriptID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_013f;
				case 4:
					if (((CCultivationCharacterSpecialStory)(this)).NormalInviteLogicID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0076;
				case 8:
					if (((CCultivationCharacterSpecialStory)(this)).FirstOverPressureLogicID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0340;
				default:
					num2 = 0;
					if (((CCultivationCharacterSpecialStory)(this)).ID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0284;
				case 17:
					if (((CCultivationCharacterSpecialStory)(this)).SepcialInviteLogicID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_028f;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationCharacterSpecialStory)(this)).SepcialInviteLogicID))));
					goto IL_028f;
				case 16:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationCharacterSpecialStory)(this)).IpId));
					goto IL_02e9;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationCharacterSpecialStory)(this)).FirstOverPressureLogicID))));
					goto IL_0340;
				case 2:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationCharacterSpecialStory)(this)).CommonHealingLogicID));
					goto IL_0213;
				case 15:
					if (((CCultivationCharacterSpecialStory)(this)).CommonHealingLogicID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0213;
				case 7:
					if (((CCultivationCharacterSpecialStory)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 18;
						continue;
					}
					goto IL_02e9;
				case 14:
					if (((CCultivationCharacterSpecialStory)(this)).NormalHealingLogicID != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01b3;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationCharacterSpecialStory)(this)).ID))));
					goto IL_0284;
				case 19:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CCultivationCharacterSpecialStory)(this)).NormalHealingLogicID))));
						goto IL_01b3;
					}
					IL_01b3:
					num = 15;
					continue;
					IL_01a8:
					num = 4;
					continue;
					IL_0213:
					num = 8;
					continue;
					IL_02e9:
					num = 17;
					continue;
					IL_013f:
					num = 7;
					continue;
					IL_028f:
					num = 1;
					continue;
					IL_0284:
					num = 11;
					continue;
					IL_0076:
					num = 14;
					continue;
					IL_0340:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationCharacterSpecialStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_912_default;
			__obf_state_912_8:
				if (((CCultivationCharacterSpecialStory)(other)).FirstOverPressureLogicID != 0)
				{
					goto __obf_state_912_12;
				}
				goto IL_00d6;
			__obf_state_912_16:
				((CCultivationCharacterSpecialStory)(this)).SepcialInviteLogicID = (((CCultivationCharacterSpecialStory)(other)).SepcialInviteLogicID);
				goto IL_01a9;
			__obf_state_912_17:
				if (((CCultivationCharacterSpecialStory)(other)).NormalHealingLogicID != 0)
				{
					goto __obf_state_912_15;
				}
				goto IL_00aa;
			__obf_state_912_2:
				((CCultivationCharacterSpecialStory)(this)).CommonHealingLogicID = (((CCultivationCharacterSpecialStory)(other)).CommonHealingLogicID);
				goto IL_00cb;
			__obf_state_912_7:
				if (((CCultivationCharacterSpecialStory)(other)).SepcialInviteLogicID != 0)
				{
					goto __obf_state_912_16;
				}
				goto IL_01a9;
			__obf_state_912_15:
				((CCultivationCharacterSpecialStory)(this)).NormalHealingLogicID = (((CCultivationCharacterSpecialStory)(other)).NormalHealingLogicID);
				goto IL_00aa;
			__obf_state_912_12:
				((CCultivationCharacterSpecialStory)(this)).FirstOverPressureLogicID = (((CCultivationCharacterSpecialStory)(other)).FirstOverPressureLogicID);
				goto IL_00d6;
			__obf_state_912_10:
				if (((CCultivationCharacterSpecialStory)(other)).ScriptID != 0)
				{
					goto __obf_state_912_13;
				}
				goto IL_006a;
			__obf_state_912_6:
				if (((CCultivationCharacterSpecialStory)(other)).CommonHealingLogicID != 0)
				{
					goto __obf_state_912_2;
				}
				goto IL_00cb;
			__obf_state_912_9:
				((CCultivationCharacterSpecialStory)(this)).ID = (((CCultivationCharacterSpecialStory)(other)).ID);
				goto IL_0116;
			__obf_state_912_4:
				if (((CCultivationCharacterSpecialStory)(other)).SepcialHealingLogicID != 0)
				{
					goto __obf_state_912_1;
				}
				goto IL_02c4;
			__obf_state_912_3:
				if (((CCultivationCharacterSpecialStory)(other)).NormalInviteLogicID != 0)
				{
					goto __obf_state_912_14;
				}
				goto IL_009f;
			__obf_state_912_default:
				if (((CCultivationCharacterSpecialStory)(other)).ID != 0)
				{
					goto __obf_state_912_9;
				}
				goto IL_0116;
			__obf_state_912_1:
				((CCultivationCharacterSpecialStory)(this)).SepcialHealingLogicID = (((CCultivationCharacterSpecialStory)(other)).SepcialHealingLogicID);
				goto IL_02c4;
			__obf_state_912_5:
				((CCultivationCharacterSpecialStory)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((CCultivationCharacterSpecialStory)(other)).IpId);
				goto IL_0133;
			__obf_state_912_13:
				((CCultivationCharacterSpecialStory)(this)).ScriptID = (((CCultivationCharacterSpecialStory)(other)).ScriptID);
				goto IL_006a;
			__obf_state_912_14:
				((CCultivationCharacterSpecialStory)(this)).NormalInviteLogicID = (((CCultivationCharacterSpecialStory)(other)).NormalInviteLogicID);
				goto IL_009f;
			__obf_state_912_18:
				if (((CCultivationCharacterSpecialStory)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_912_5;
				}
				goto IL_0133;
			__obf_state_912_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00cb:
				goto __obf_state_912_8;
			IL_0133:
				goto __obf_state_912_7;
			IL_00d6:
				goto __obf_state_912_0;
			IL_009f:
				goto __obf_state_912_17;
			IL_00aa:
				goto __obf_state_912_6;
			IL_02c4:
				goto __obf_state_912_3;
			IL_0116:
				goto __obf_state_912_10;
			IL_01a9:
				goto __obf_state_912_4;
			IL_006a:
				goto __obf_state_912_18;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 15:
						((CCultivationCharacterSpecialStory)(this)).NormalInviteLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 == (uint)32)
						{
							num = 6;
							continue;
						}
						goto IL_00d3;
					case 17:
						((CCultivationCharacterSpecialStory)(this)).FirstOverPressureLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 15;
							continue;
						}
						goto IL_00d3;
					case 14:
						num = ((num2 != (uint)64) ? 4 : 0);
						continue;
					case 4:
						if (num2 == (uint)72)
						{
							num = 17;
							continue;
						}
						goto IL_00d3;
					case 2:
						((CCultivationCharacterSpecialStory)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 21;
						continue;
					case 20:
						num = ((num2 != (uint)(40)) ? 8 : 5);
						continue;
					case 19:
						num = ((num2 != (uint)(24)) ? 7 : 10);
						continue;
					case 5:
						((CCultivationCharacterSpecialStory)(this)).SepcialHealingLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((CCultivationCharacterSpecialStory)(this)).CommonHealingLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 != (uint)8) ? 11 : 2);
						continue;
					default:
						num = ((num2 <= (uint)32) ? 22 : 3);
						continue;
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_00d3;
						}
						num = 1;
						continue;
					case 18:
						((CCultivationCharacterSpecialStory)(this)).NormalHealingLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 13 : 20);
						continue;
					case 13:
						num = ((num2 != (uint)56) ? 14 : 18);
						continue;
					case 10:
						((CCultivationCharacterSpecialStory)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 22:
						num = ((num2 <= (uint)16) ? 16 : 19);
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((CCultivationCharacterSpecialStory)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							((CCultivationCharacterSpecialStory)(this)).SepcialInviteLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00d3:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
