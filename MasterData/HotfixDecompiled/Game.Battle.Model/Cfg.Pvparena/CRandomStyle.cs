namespace Cfg.Pvparena
{
	public sealed class CRandomStyle : IMessage<CRandomStyle>, IMessage, IEquatable<CRandomStyle>, IDeepCloneable<CRandomStyle>, IBufferMessage
	{
		private static readonly MessageParser<CRandomStyle> _parser = new MessageParser<CRandomStyle>(() => new CRandomStyle());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int StyleIdFieldNumber = 2;

		private int styleId_;

		public const int StyleVtypeFieldNumber = 3;

		private int styleVtype_;

		public const int IpIdFieldNumber = 4;

		private int ipId_;

		public const int StyleNameFieldNumber = 5;

		private string styleName_ = "";

		public const int Tag1FieldNumber = 6;

		private string tag1_ = "";

		public const int Tag2FieldNumber = 7;

		private string tag2_ = "";

		public const int Tag3FieldNumber = 8;

		private string tag3_ = "";

		public const int Tag4FieldNumber = 9;

		private string tag4_ = "";

		public const int RateFieldNumber = 10;

		private int rate_;

		public const int BondIconFieldNumber = 11;

		private string bondIcon_ = "";

		public const int BackGroundBondFieldNumber = 12;

		private string backGroundBond_ = "";

		public const int AttributeIconFieldNumber = 13;

		private string attributeIcon_ = "";

		public const int RandomWeightFieldNumber = 14;

		private int randomWeight_;

		public const int RandomAttributeIdFieldNumber = 15;

		private int randomAttributeId_;

		public const int FavourNumericSkillFieldNumber = 16;

		private int favourNumericSkill_;

		[DebuggerNonUserCode]
		public static MessageParser<CRandomStyle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CRandomStyle.Descriptor;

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
		public int StyleId
		{
			get
			{
				return styleId_;
			}
			set
			{
				styleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StyleVtype
		{
			get
			{
				return styleVtype_;
			}
			set
			{
				styleVtype_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IpId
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
		public string StyleName
		{
			get
			{
				return styleName_;
			}
			set
			{
				styleName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Tag1
		{
			get
			{
				return tag1_;
			}
			set
			{
				tag1_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Tag2
		{
			get
			{
				return tag2_;
			}
			set
			{
				tag2_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Tag3
		{
			get
			{
				return tag3_;
			}
			set
			{
				tag3_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Tag4
		{
			get
			{
				return tag4_;
			}
			set
			{
				tag4_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Rate
		{
			get
			{
				return rate_;
			}
			set
			{
				rate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string BondIcon
		{
			get
			{
				return bondIcon_;
			}
			set
			{
				bondIcon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string BackGroundBond
		{
			get
			{
				return backGroundBond_;
			}
			set
			{
				backGroundBond_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string AttributeIcon
		{
			get
			{
				return attributeIcon_;
			}
			set
			{
				attributeIcon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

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
		public int RandomAttributeId
		{
			get
			{
				return randomAttributeId_;
			}
			set
			{
				randomAttributeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FavourNumericSkill
		{
			get
			{
				return favourNumericSkill_;
			}
			set
			{
				favourNumericSkill_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CRandomStyle()
		{
		}

		[DebuggerNonUserCode]
		public CRandomStyle(CRandomStyle other)
			: this()
		{
			id_ = other.id_;
			styleId_ = other.styleId_;
			styleVtype_ = other.styleVtype_;
			ipId_ = other.ipId_;
			styleName_ = other.styleName_;
			tag1_ = other.tag1_;
			tag2_ = other.tag2_;
			tag3_ = other.tag3_;
			tag4_ = other.tag4_;
			rate_ = other.rate_;
			bondIcon_ = other.bondIcon_;
			backGroundBond_ = other.backGroundBond_;
			attributeIcon_ = other.attributeIcon_;
			randomWeight_ = other.randomWeight_;
			randomAttributeId_ = other.randomAttributeId_;
			favourNumericSkill_ = other.favourNumericSkill_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRandomStyle Clone()
		{
			return new CRandomStyle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CRandomStyle)(this)).Equals((CRandomStyle)(other as CRandomStyle));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRandomStyle other)
		{
			int num = ((other == null) ? 3 : 20);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((CRandomStyle)(this)).Tag2 != ((CRandomStyle)(other)).Tag2) ? 19 : 32);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					num = ((other == this) ? 21 : 8);
					break;
				case 2:
					return (byte)(0) != 0;
				case 33:
					num = ((((CRandomStyle)(this)).RandomAttributeId == ((CRandomStyle)(other)).RandomAttributeId) ? 22 : 15);
					break;
				case 23:
					num = ((((CRandomStyle)(this)).AttributeIcon != ((CRandomStyle)(other)).AttributeIcon) ? 7 : 25);
					break;
				case 14:
					num = ((((CRandomStyle)(this)).StyleName != ((CRandomStyle)(other)).StyleName) ? 27 : 5);
					break;
				case 18:
					num = ((((CRandomStyle)(this)).BondIcon != ((CRandomStyle)(other)).BondIcon) ? 34 : 11);
					break;
				case 25:
					num = ((((CRandomStyle)(this)).RandomWeight != ((CRandomStyle)(other)).RandomWeight) ? 12 : 33);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					return (byte)(0) != 0;
				case 22:
					num = ((((CRandomStyle)(this)).FavourNumericSkill == ((CRandomStyle)(other)).FavourNumericSkill) ? 13 : 0);
					break;
				case 12:
					return (byte)(0) != 0;
				case 5:
					num = ((((CRandomStyle)(this)).Tag1 != ((CRandomStyle)(other)).Tag1) ? 2 : 1);
					break;
				case 28:
					num = ((((CRandomStyle)(this)).StyleVtype != ((CRandomStyle)(other)).StyleVtype) ? 16 : 17);
					break;
				case 6:
					num = ((((CRandomStyle)(this)).StyleId != ((CRandomStyle)(other)).StyleId) ? 10 : 28);
					break;
				case 27:
					return (byte)(0) != 0;
				case 26:
					num = ((((CRandomStyle)(this)).Tag4 != ((CRandomStyle)(other)).Tag4) ? 4 : 35);
					break;
				case 8:
					num = ((((CRandomStyle)(this)).Id != ((CRandomStyle)(other)).Id) ? 30 : 6);
					break;
				case 10:
					return (byte)(0) != 0;
				case 21:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					num = ((((CRandomStyle)(this)).BackGroundBond != ((CRandomStyle)(other)).BackGroundBond) ? 24 : 23);
					break;
				case 34:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 31:
					return (byte)(0) != 0;
				case 29:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((CRandomStyle)(this)).IpId == ((CRandomStyle)(other)).IpId) ? 14 : 9);
					break;
				case 35:
					num = ((((CRandomStyle)(this)).Rate == ((CRandomStyle)(other)).Rate) ? 18 : 31);
					break;
				case 32:
					num = ((!(((CRandomStyle)(this)).Tag3 != ((CRandomStyle)(other)).Tag3)) ? 26 : 29);
					break;
				case 7:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					num2 ^= ((CRandomStyle)(this)).Rate.GetHashCode();
					goto IL_0191;
				case 11:
					if (((CRandomStyle)(this)).Tag2.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_019c;
				case 14:
					num2 = ExprUtility.Xor((num2), (((CRandomStyle)(this)).Id.GetHashCode()));
					goto IL_0261;
				case 31:
					num2 ^= ((CRandomStyle)(this)).BackGroundBond.GetHashCode();
					goto IL_0381;
				case 6:
					num2 ^= ((CRandomStyle)(this)).FavourNumericSkill.GetHashCode();
					goto IL_0458;
				case 21:
					num2 ^= ((CRandomStyle)(this)).BondIcon.GetHashCode();
					goto IL_0166;
				case 16:
					if (((CRandomStyle)(this)).IpId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fd;
				case 2:
					if (((CRandomStyle)(this)).Rate != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0191;
				case 24:
					if (((CRandomStyle)(this)).RandomAttributeId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_03ec;
				case 22:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CRandomStyle)(this)).Id != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0261;
				case 33:
					if (((CRandomStyle)(this)).Tag1.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_04b2;
				case 10:
					if (_unknownFields != null)
					{
						num = 22;
						continue;
					}
					break;
				case 25:
					num2 = ExprUtility.Xor((num2), (((CRandomStyle)(this)).StyleVtype.GetHashCode()));
					goto IL_04c8;
				case 8:
					if (((CRandomStyle)(this)).StyleVtype != 0)
					{
						num = 25;
						continue;
					}
					goto IL_04c8;
				case 12:
					num2 ^= ((CRandomStyle)(this)).RandomAttributeId.GetHashCode();
					goto IL_03ec;
				case 1:
					num2 ^= ((CRandomStyle)(this)).Tag2.GetHashCode();
					goto IL_019c;
				case 7:
					num2 = ExprUtility.Xor((num2), (((CRandomStyle)(this)).IpId.GetHashCode()));
					goto IL_00fd;
				case 26:
					if (((CRandomStyle)(this)).BondIcon.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0166;
				case 30:
					num2 ^= ((CRandomStyle)(this)).Tag3.GetHashCode();
					goto IL_01a7;
				case 20:
					if (((CRandomStyle)(this)).FavourNumericSkill != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0458;
				case 23:
					num2 ^= ((CRandomStyle)(this)).Tag4.GetHashCode();
					goto IL_0120;
				case 27:
					if (((CRandomStyle)(this)).Tag3.Length != 0)
					{
						num = 30;
						continue;
					}
					goto IL_01a7;
				case 0:
					if (((CRandomStyle)(this)).Tag4.Length != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0120;
				case 13:
					num2 ^= ((CRandomStyle)(this)).Tag1.GetHashCode();
					goto IL_04b2;
				case 4:
					if (((CRandomStyle)(this)).BackGroundBond.Length != 0)
					{
						num = 31;
						continue;
					}
					goto IL_0381;
				case 18:
					if (((CRandomStyle)(this)).StyleId != 0)
					{
						num = 15;
						continue;
					}
					goto IL_024b;
				case 5:
					if (((CRandomStyle)(this)).RandomWeight != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01c4;
				case 15:
					num2 = ExprUtility.Xor((num2), (((CRandomStyle)(this)).StyleId.GetHashCode()));
					goto IL_024b;
				case 3:
					num2 ^= ((CRandomStyle)(this)).RandomWeight.GetHashCode();
					goto IL_01c4;
				case 28:
					num2 = ExprUtility.Xor((num2), (((CRandomStyle)(this)).AttributeIcon.GetHashCode()));
					goto IL_0489;
				case 29:
					if (((CRandomStyle)(this)).StyleName.Length != 0)
					{
						num = 32;
						continue;
					}
					goto IL_04f5;
				case 19:
					if (((CRandomStyle)(this)).AttributeIcon.Length != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0489;
				case 32:
					{
						num2 ^= ((CRandomStyle)(this)).StyleName.GetHashCode();
						goto IL_04f5;
					}
					IL_019c:
					num = 27;
					continue;
					IL_04f5:
					num = 33;
					continue;
					IL_0489:
					num = 5;
					continue;
					IL_01c4:
					num = 24;
					continue;
					IL_00fd:
					num = 29;
					continue;
					IL_024b:
					num = 8;
					continue;
					IL_0166:
					num = 4;
					continue;
					IL_0120:
					num = 2;
					continue;
					IL_0458:
					num = 10;
					continue;
					IL_01a7:
					num = 0;
					continue;
					IL_0381:
					num = 19;
					continue;
					IL_04c8:
					num = 16;
					continue;
					IL_0261:
					num = 18;
					continue;
					IL_04b2:
					num = 11;
					continue;
					IL_0191:
					num = 26;
					continue;
					IL_03ec:
					num = 20;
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
						goto __obf_state_602_default;
			__obf_state_602_17:
				if (((CRandomStyle)(this)).AttributeIcon.Length != 0)
				{
					goto __obf_state_602_26;
				}
				goto IL_03fa;
			__obf_state_602_29:
				if (((CRandomStyle)(this)).StyleId != 0)
				{
					goto __obf_state_602_15;
				}
				goto IL_05e4;
			__obf_state_602_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CRandomStyle)(this)).BackGroundBond));
				goto IL_056e;
			__obf_state_602_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomStyle)(this)).RandomAttributeId));
				goto IL_00b3;
			__obf_state_602_7:
				if (((CRandomStyle)(this)).Tag3.Length != 0)
				{
					goto __obf_state_602_25;
				}
				goto IL_0208;
			__obf_state_602_13:
				if (((CRandomStyle)(this)).Tag4.Length != 0)
				{
					goto __obf_state_602_20;
				}
				goto IL_0154;
			__obf_state_602_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CRandomStyle)(this)).Tag2));
				goto IL_05b0;
			__obf_state_602_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomStyle)(this)).IpId));
				goto IL_059a;
			__obf_state_602_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CRandomStyle)(this)).BondIcon));
				goto IL_05a5;
			__obf_state_602_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CRandomStyle)(this)).StyleName));
				goto IL_00fe;
			__obf_state_602_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomStyle)(this)).FavourNumericSkill));
				goto IL_05ef;
			__obf_state_602_11:
				if (((CRandomStyle)(this)).StyleVtype != 0)
				{
					goto __obf_state_602_6;
				}
				goto IL_029d;
			__obf_state_602_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomStyle)(this)).StyleId));
				goto IL_05e4;
			__obf_state_602_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomStyle)(this)).RandomWeight));
				goto IL_03d8;
			__obf_state_602_28:
				if (((CRandomStyle)(this)).BondIcon.Length != 0)
				{
					goto __obf_state_602_12;
				}
				goto IL_05a5;
			__obf_state_602_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomStyle)(this)).Rate));
				goto IL_058f;
			__obf_state_602_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CRandomStyle)(this)).Tag4));
				goto IL_0154;
			__obf_state_602_2:
				if (((CRandomStyle)(this)).StyleName.Length != 0)
				{
					goto __obf_state_602_32;
				}
				goto IL_00fe;
			__obf_state_602_10:
				if (((CRandomStyle)(this)).Tag2.Length != 0)
				{
					goto __obf_state_602_16;
				}
				goto IL_05b0;
			__obf_state_602_18:
				if (((CRandomStyle)(this)).RandomAttributeId != 0)
				{
					goto __obf_state_602_27;
				}
				goto IL_00b3;
			__obf_state_602_33:
				if (((CRandomStyle)(this)).FavourNumericSkill != 0)
				{
					goto __obf_state_602_14;
				}
				goto IL_05ef;
			__obf_state_602_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CRandomStyle)(this)).AttributeIcon));
				goto IL_03fa;
			__obf_state_602_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomStyle)(this)).Id));
				goto IL_02d3;
			__obf_state_602_30:
				if (((CRandomStyle)(this)).Rate != 0)
				{
					goto __obf_state_602_3;
				}
				goto IL_058f;
			__obf_state_602_1:
				if (((CRandomStyle)(this)).Tag1.Length != 0)
				{
					goto __obf_state_602_21;
				}
				goto IL_0292;
			__obf_state_602_0:
				if (((CRandomStyle)(this)).RandomWeight != 0)
				{
					goto __obf_state_602_9;
				}
				goto IL_03d8;
			__obf_state_602_24:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_602_4:
				if (_unknownFields != null)
				{
					goto __obf_state_602_24;
				}
				return;
			__obf_state_602_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomStyle)(this)).StyleVtype));
				goto IL_029d;
			__obf_state_602_default:
				if (((CRandomStyle)(this)).Id != 0)
				{
					goto __obf_state_602_23;
				}
				goto IL_02d3;
			__obf_state_602_8:
				if (((CRandomStyle)(this)).BackGroundBond.Length != 0)
				{
					goto __obf_state_602_19;
				}
				goto IL_056e;
			__obf_state_602_5:
				if (((CRandomStyle)(this)).IpId != 0)
				{
					goto __obf_state_602_31;
				}
				goto IL_059a;
			__obf_state_602_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CRandomStyle)(this)).Tag1));
				goto IL_0292;
			__obf_state_602_25:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CRandomStyle)(this)).Tag3));
					goto IL_0208;
				}
			IL_05b0:
				goto __obf_state_602_7;
			IL_05e4:
				goto __obf_state_602_11;
			IL_0154:
				goto __obf_state_602_30;
			IL_0292:
				goto __obf_state_602_10;
			IL_0208:
				goto __obf_state_602_13;
			IL_02d3:
				goto __obf_state_602_29;
			IL_00b3:
				goto __obf_state_602_33;
			IL_056e:
				goto __obf_state_602_17;
			IL_058f:
				goto __obf_state_602_28;
			IL_03d8:
				goto __obf_state_602_18;
			IL_03fa:
				goto __obf_state_602_0;
			IL_029d:
				goto __obf_state_602_5;
			IL_05ef:
				goto __obf_state_602_4;
			IL_00fe:
				goto __obf_state_602_1;
			IL_05a5:
				goto __obf_state_602_8;
			IL_059a:
				goto __obf_state_602_2;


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
				case 22:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CRandomStyle)(this)).IpId))));
					goto IL_046a;
				default:
					num2 = 0;
					if (((CRandomStyle)(this)).Id != 0)
					{
						num = 21;
						continue;
					}
					goto IL_02c3;
				case 1:
					if (((CRandomStyle)(this)).AttributeIcon.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0145;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CRandomStyle)(this)).RandomAttributeId))));
					goto IL_02ce;
				case 17:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CRandomStyle)(this)).Tag3));
					goto IL_049b;
				case 3:
					if (((CRandomStyle)(this)).Tag2.Length != 0)
					{
						num = 30;
						continue;
					}
					goto IL_0560;
				case 30:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((CRandomStyle)(this)).Tag2))));
					goto IL_0560;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CRandomStyle)(this)).RandomWeight))));
					goto IL_0581;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CRandomStyle)(this)).BackGroundBond));
					goto IL_056b;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CRandomStyle)(this)).StyleId))));
					goto IL_0298;
				case 26:
					if (_unknownFields != null)
					{
						num = 29;
						continue;
					}
					break;
				case 23:
					if (((CRandomStyle)(this)).FavourNumericSkill != 0)
					{
						num = 10;
						continue;
					}
					goto IL_067d;
				case 16:
					if (((CRandomStyle)(this)).Tag4.Length != 0)
					{
						num = 20;
						continue;
					}
					goto IL_018d;
				case 20:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((CRandomStyle)(this)).Tag4))));
					goto IL_018d;
				case 11:
					if (((CRandomStyle)(this)).StyleName.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_00f4;
				case 13:
					if (((CRandomStyle)(this)).RandomAttributeId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02ce;
				case 27:
					if (((CRandomStyle)(this)).IpId != 0)
					{
						num = 22;
						continue;
					}
					goto IL_046a;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CRandomStyle)(this)).Id))));
					goto IL_02c3;
				case 9:
					if (((CRandomStyle)(this)).RandomWeight != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0581;
				case 8:
					if (((CRandomStyle)(this)).StyleId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0298;
				case 33:
					if (((CRandomStyle)(this)).BondIcon.Length != 0)
					{
						num = 19;
						continue;
					}
					goto IL_062d;
				case 18:
					if (((CRandomStyle)(this)).Tag1.Length != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0622;
				case 15:
					if (((CRandomStyle)(this)).BackGroundBond.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_056b;
				case 32:
					if (((CRandomStyle)(this)).StyleVtype != 0)
					{
						num = 25;
						continue;
					}
					goto IL_04ba;
				case 25:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CRandomStyle)(this)).StyleVtype));
					goto IL_04ba;
				case 12:
					if (((CRandomStyle)(this)).Tag3.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_049b;
				case 29:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 19:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CRandomStyle)(this)).BondIcon));
					goto IL_062d;
				case 24:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((CRandomStyle)(this)).StyleName))));
					goto IL_00f4;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CRandomStyle)(this)).AttributeIcon));
					goto IL_0145;
				case 10:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((CRandomStyle)(this)).FavourNumericSkill))));
					goto IL_067d;
				case 6:
					if (((CRandomStyle)(this)).Rate != 0)
					{
						num = 31;
						continue;
					}
					goto IL_04dd;
				case 28:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CRandomStyle)(this)).Tag1))));
					goto IL_0622;
				case 31:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CRandomStyle)(this)).Rate));
						goto IL_04dd;
					}
					IL_0581:
					num = 13;
					continue;
					IL_04dd:
					num = 33;
					continue;
					IL_04ba:
					num = 27;
					continue;
					IL_02c3:
					num = 8;
					continue;
					IL_0560:
					num = 12;
					continue;
					IL_0622:
					num = 3;
					continue;
					IL_062d:
					num = 15;
					continue;
					IL_049b:
					num = 16;
					continue;
					IL_02ce:
					num = 23;
					continue;
					IL_00f4:
					num = 18;
					continue;
					IL_0145:
					num = 9;
					continue;
					IL_018d:
					num = 6;
					continue;
					IL_067d:
					num = 26;
					continue;
					IL_046a:
					num = 11;
					continue;
					IL_0298:
					num = 32;
					continue;
					IL_056b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRandomStyle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_603_default;
			__obf_state_603_18:
				((CRandomStyle)(this)).Rate = (((CRandomStyle)(other)).Rate);
				goto IL_0276;
			__obf_state_603_31:
				if (((CRandomStyle)(other)).StyleVtype != 0)
				{
					goto __obf_state_603_22;
				}
				goto IL_0363;
			__obf_state_603_8:
				if (((CRandomStyle)(other)).Tag2.Length != 0)
				{
					goto __obf_state_603_1;
				}
				goto IL_023c;
			__obf_state_603_25:
				if (((CRandomStyle)(other)).Tag1.Length != 0)
				{
					goto __obf_state_603_10;
				}
				goto IL_03e5;
			__obf_state_603_10:
				((CRandomStyle)(this)).Tag1 = (string)(((CRandomStyle)(other)).Tag1);
				goto IL_03e5;
			__obf_state_603_26:
				if (((CRandomStyle)(other)).RandomWeight != 0)
				{
					goto __obf_state_603_9;
				}
				goto IL_0301;
			__obf_state_603_13:
				if (((CRandomStyle)(other)).Rate != 0)
				{
					goto __obf_state_603_18;
				}
				goto IL_0276;
			__obf_state_603_21:
				((CRandomStyle)(this)).RandomAttributeId = (((CRandomStyle)(other)).RandomAttributeId);
				goto IL_030c;
			__obf_state_603_23:
				((CRandomStyle)(this)).BondIcon = (string)(((CRandomStyle)(other)).BondIcon);
				goto IL_0332;
			__obf_state_603_12:
				((CRandomStyle)(this)).FavourNumericSkill = (((CRandomStyle)(other)).FavourNumericSkill);
				goto IL_0178;
			__obf_state_603_15:
				((CRandomStyle)(this)).IpId = (((CRandomStyle)(other)).IpId);
				goto IL_0394;
			__obf_state_603_11:
				if (((CRandomStyle)(other)).BondIcon.Length != 0)
				{
					goto __obf_state_603_23;
				}
				goto IL_0332;
			__obf_state_603_7:
				if (((CRandomStyle)(other)).FavourNumericSkill != 0)
				{
					goto __obf_state_603_12;
				}
				goto IL_0178;
			__obf_state_603_3:
				if (((CRandomStyle)(other)).AttributeIcon.Length != 0)
				{
					goto __obf_state_603_5;
				}
				goto IL_047d;
			__obf_state_603_20:
				if (((CRandomStyle)(other)).Tag4.Length != 0)
				{
					goto __obf_state_603_16;
				}
				goto IL_014d;
			__obf_state_603_16:
				((CRandomStyle)(this)).Tag4 = (string)(((CRandomStyle)(other)).Tag4);
				goto IL_014d;
			__obf_state_603_22:
				((CRandomStyle)(this)).StyleVtype = (((CRandomStyle)(other)).StyleVtype);
				goto IL_0363;
			__obf_state_603_14:
				if (((CRandomStyle)(other)).BackGroundBond.Length != 0)
				{
					goto __obf_state_603_19;
				}
				goto IL_01fc;
			__obf_state_603_19:
				((CRandomStyle)(this)).BackGroundBond = (string)(((CRandomStyle)(other)).BackGroundBond);
				goto IL_01fc;
			__obf_state_603_5:
				((CRandomStyle)(this)).AttributeIcon = (string)(((CRandomStyle)(other)).AttributeIcon);
				goto IL_047d;
			__obf_state_603_1:
				((CRandomStyle)(this)).Tag2 = (string)(((CRandomStyle)(other)).Tag2);
				goto IL_023c;
			__obf_state_603_28:
				if (((CRandomStyle)(other)).StyleId != 0)
				{
					goto __obf_state_603_17;
				}
				goto IL_0442;
			__obf_state_603_9:
				((CRandomStyle)(this)).RandomWeight = (((CRandomStyle)(other)).RandomWeight);
				goto IL_0301;
			__obf_state_603_17:
				((CRandomStyle)(this)).StyleId = (((CRandomStyle)(other)).StyleId);
				goto IL_0442;
			__obf_state_603_32:
				((CRandomStyle)(this)).Tag3 = (string)(((CRandomStyle)(other)).Tag3);
				goto IL_033d;
			__obf_state_603_2:
				((CRandomStyle)(this)).Id = (((CRandomStyle)(other)).Id);
				goto IL_0424;
			__obf_state_603_30:
				((CRandomStyle)(this)).StyleName = (string)(((CRandomStyle)(other)).StyleName);
				goto IL_0488;
			__obf_state_603_27:
				if (((CRandomStyle)(other)).RandomAttributeId != 0)
				{
					goto __obf_state_603_21;
				}
				goto IL_030c;
			__obf_state_603_default:
				if (((CRandomStyle)(other)).Id != 0)
				{
					goto __obf_state_603_2;
				}
				goto IL_0424;
			__obf_state_603_4:
				if (((CRandomStyle)(other)).Tag3.Length != 0)
				{
					goto __obf_state_603_32;
				}
				goto IL_033d;
			__obf_state_603_24:
				if (((CRandomStyle)(other)).StyleName.Length != 0)
				{
					goto __obf_state_603_30;
				}
				goto IL_0488;
			__obf_state_603_0:
				if (((CRandomStyle)(other)).IpId != 0)
				{
					goto __obf_state_603_15;
				}
				goto IL_0394;
			__obf_state_603_29:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0276:
				goto __obf_state_603_11;
			IL_0301:
				goto __obf_state_603_27;
			IL_0488:
				goto __obf_state_603_25;
			IL_0424:
				goto __obf_state_603_28;
			IL_033d:
				goto __obf_state_603_20;
			IL_0442:
				goto __obf_state_603_31;
			IL_0363:
				goto __obf_state_603_0;
			IL_01fc:
				goto __obf_state_603_3;
			IL_03e5:
				goto __obf_state_603_8;
			IL_014d:
				goto __obf_state_603_13;
			IL_047d:
				goto __obf_state_603_26;
			IL_023c:
				goto __obf_state_603_4;
			IL_0394:
				goto __obf_state_603_24;
			IL_0178:
				goto __obf_state_603_29;
			IL_0332:
				goto __obf_state_603_14;
			IL_030c:
				goto __obf_state_603_7;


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
					case 36:
						((CRandomStyle)(this)).FavourNumericSkill = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						if (num2 != (uint)(50))
						{
							goto IL_02eb;
						}
						num = 5;
						continue;
					case 2:
						if (num2 != (uint)(112))
						{
							goto IL_02eb;
						}
						num = 1;
						continue;
					case 3:
						num = ((num2 <= (uint)(50)) ? 6 : 28);
						continue;
					case 17:
						num = ((num2 == (uint)(120)) ? 0 : 15);
						continue;
					case 18:
						((CRandomStyle)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						if (num2 != (uint)80)
						{
							goto IL_02eb;
						}
						num = 7;
						continue;
					case 16:
						num = ((num2 > (uint)16) ? 21 : 25);
						continue;
					case 26:
						((CRandomStyle)(this)).StyleVtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						((CRandomStyle)(this)).StyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (num2 != (uint)(128))
						{
							goto IL_02eb;
						}
						num = 36;
						continue;
					case 29:
						((CRandomStyle)(this)).StyleName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 23:
						num = ((num2 > (uint)80) ? 4 : 8);
						continue;
					case 20:
						if (num2 != (uint)98)
						{
							goto IL_02eb;
						}
						num = 37;
						continue;
					case 0:
						((CRandomStyle)(this)).RandomAttributeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						((CRandomStyle)(this)).AttributeIcon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						num = ((num2 > (uint)98) ? 33 : 23);
						continue;
					case 25:
						num = ((num2 == (uint)8) ? 30 : 13);
						continue;
					case 33:
						num = ((num2 > (uint)ExprUtility.Multiply((-1283068237), (-1515113008))) ? 17 : 19);
						continue;
					case 12:
						((CRandomStyle)(this)).Tag4 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						num = ((num2 != (uint)90) ? 20 : 31);
						continue;
					case 24:
						num = ((num2 > (uint)32) ? 3 : 16);
						continue;
					case 37:
						((CRandomStyle)(this)).BackGroundBond = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 7:
						((CRandomStyle)(this)).Rate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						((CRandomStyle)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						num = ((num2 == (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 9 : 39);
						continue;
					case 31:
						((CRandomStyle)(this)).BondIcon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 19:
						num = ((num2 != (uint)106) ? 2 : 40);
						continue;
					case 8:
						num = ((num2 == (uint)(0x21E7AF9D ^ 568831959)) ? 12 : 34);
						continue;
					case 22:
						if (num2 != (uint)32)
						{
							goto IL_02eb;
						}
						num = 18;
						continue;
					case 5:
						((CRandomStyle)(this)).Tag1 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 35:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((CRandomStyle)(this)).RandomWeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 39:
						if (num2 != (uint)66)
						{
							goto IL_02eb;
						}
						num = 38;
						continue;
					case 38:
						((CRandomStyle)(this)).Tag3 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						num = ((num2 != (uint)(42)) ? 32 : 29);
						continue;
					case 13:
						if (num2 == (uint)16)
						{
							num = 27;
							continue;
						}
						goto IL_02eb;
					default:
						num = ((num2 <= (uint)66) ? 24 : 10);
						continue;
					case 9:
						((CRandomStyle)(this)).Tag2 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 21:
						{
							num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 22 : 26);
							continue;
						}
						IL_02eb:
						num = 35;
						continue;
					}
					break;
				}
			}
		}
	}
}
