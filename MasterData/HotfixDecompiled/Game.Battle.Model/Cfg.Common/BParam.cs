namespace Cfg.Common
{
	public sealed class BParam : IMessage<BParam>, IMessage, IEquatable<BParam>, IDeepCloneable<BParam>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			BInt = 1,
			BBool = 8,
			BListInt = 5,
			BSingle = 2,
			BString = 3,
			BListSkillID = 7,
			BFP = 4,
			BSkillID = 6
		}

		private static readonly MessageParser<BParam> _parser = new MessageParser<BParam>(() => new BParam());

		private UnknownFieldSet _unknownFields;

		public const int BIntFieldNumber = 1;

		public const int BBoolFieldNumber = 8;

		public const int BListIntFieldNumber = 5;

		public const int BSingleFieldNumber = 2;

		public const int BStringFieldNumber = 3;

		public const int BListSkillIDFieldNumber = 7;

		public const int BFPFieldNumber = 4;

		public const int BSkillIDFieldNumber = 6;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<BParam> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Common.BParam.Descriptor;

		[DebuggerNonUserCode]
		public BInt BInt
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(1))
						{
							return null;
						}
						break;
					case 1:
						return (BInt)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				BParam bParam3 = default;
				BParam bParam = default;
				int num2 = default;
				while (true)
				{
					BParam bParam2;
					int num3;
					switch (num)
					{
					case 1:
						bParam2 = bParam3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 2:
						bParam2 = bParam3;
						num3 = 1;
						goto IL_006a;
					case 0:
						{
							bParam.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						bParam = bParam2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						bParam3 = this;
						num = 2;
					}
					else
					{
						bParam3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BBool BBool
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)8)
						{
							return null;
						}
						break;
					case 1:
						return (BBool)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				BParam bParam3 = default;
				BParam bParam = default;
				int num2 = default;
				while (true)
				{
					BParam bParam2;
					int num3;
					switch (num)
					{
					case 2:
						bParam2 = bParam3;
						num3 = 0;
						goto IL_005b;
					case 3:
						bParam2 = bParam3;
						num3 = 8;
						goto IL_005b;
					case 0:
						{
							bParam.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						bParam = bParam2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						bParam3 = this;
						num = 3;
					}
					else
					{
						bParam3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BListInt BListInt
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)5)
						{
							return null;
						}
						break;
					case 1:
						return (BListInt)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				BParam bParam3 = default;
				BParam bParam = default;
				int num2 = default;
				while (true)
				{
					BParam bParam2;
					int num3;
					switch (num)
					{
					case 1:
						bParam2 = bParam3;
						num3 = 5;
						goto IL_005b;
					case 3:
						bParam2 = bParam3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							bParam.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						bParam = bParam2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						bParam3 = this;
						num = 1;
					}
					else
					{
						bParam3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BSingle BSingle
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 1:
						return (BSingle)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				BParam bParam3 = default;
				BParam bParam = default;
				int num2 = default;
				while (true)
				{
					BParam bParam2;
					int num3;
					switch (num)
					{
					case 3:
						bParam2 = bParam3;
						num3 = 2;
						goto IL_0064;
					case 2:
						bParam2 = bParam3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 0:
						{
							bParam.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						bParam = bParam2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						bParam3 = this;
						num = 3;
					}
					else
					{
						bParam3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BString BString
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)3)
						{
							return null;
						}
						break;
					case 1:
						return (BString)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				BParam bParam3 = default;
				BParam bParam = default;
				int num2 = default;
				while (true)
				{
					BParam bParam2;
					int num3;
					switch (num)
					{
					case 3:
						bParam2 = bParam3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						bParam2 = bParam3;
						num3 = 3;
						goto IL_0064;
					case 2:
						{
							bParam.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						bParam = bParam2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						bParam3 = this;
						num = 1;
					}
					else
					{
						bParam3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BListSkillID BListSkillID
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)7)
						{
							return null;
						}
						break;
					case 1:
						return (BListSkillID)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				BParam bParam3 = default;
				BParam bParam = default;
				int num2 = default;
				while (true)
				{
					BParam bParam2;
					int num3;
					switch (num)
					{
					case 3:
						bParam2 = bParam3;
						num3 = 7;
						goto IL_005b;
					case 2:
						bParam2 = bParam3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							bParam.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						bParam = bParam2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						bParam3 = this;
						num = 3;
					}
					else
					{
						bParam3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BFP BFP
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(4))
						{
							return null;
						}
						break;
					case 1:
						return (BFP)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				BParam bParam3 = default;
				BParam bParam = default;
				int num2 = default;
				while (true)
				{
					BParam bParam2;
					int num3;
					switch (num)
					{
					case 3:
						bParam2 = bParam3;
						num3 = ExprUtility.Add((2018297415), (-2018297411));
						goto IL_006a;
					case 0:
						bParam2 = bParam3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							bParam.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						bParam = bParam2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						bParam3 = this;
						num = 3;
					}
					else
					{
						bParam3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BSkillID BSkillID
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)6)
						{
							return null;
						}
						break;
					case 1:
						return (BSkillID)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				BParam bParam3 = default;
				BParam bParam = default;
				int num2 = default;
				while (true)
				{
					BParam bParam2;
					int num3;
					switch (num)
					{
					case 2:
						bParam2 = bParam3;
						num3 = 0;
						goto IL_005b;
					case 3:
						bParam2 = bParam3;
						num3 = 6;
						goto IL_005b;
					case 0:
						{
							bParam.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						bParam = bParam2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						bParam3 = this;
						num = 3;
					}
					else
					{
						bParam3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public BParam()
		{
		}

		[DebuggerNonUserCode]
		public BParam(BParam other)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Cfg.Common.BParam)(this)).BFP = (Cfg.Common.BFP)(((Cfg.Common.BFP)(((Cfg.Common.BParam)(other)).BFP)).Clone());
					goto IL_0106;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Common.BParam)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 4:
						num = 5;
						goto end_IL_0007;
					case 5:
						num = 8;
						goto end_IL_0007;
					case 7:
						num = 0;
						goto end_IL_0007;
					case 1:
						num = 7;
						goto end_IL_0007;
					case 3:
						num = 3;
						goto end_IL_0007;
					case 0:
						num = 4;
						goto end_IL_0007;
					case 6:
						num = 9;
						goto end_IL_0007;
					case 2:
						num = 2;
						goto end_IL_0007;
					}
					goto IL_0106;
				}
				case 9:
					((Cfg.Common.BParam)(this)).BListSkillID = (Cfg.Common.BListSkillID)(((Cfg.Common.BListSkillID)(((Cfg.Common.BParam)(other)).BListSkillID)).Clone());
					goto IL_0106;
				case 8:
					((Cfg.Common.BParam)(this)).BSkillID = (Cfg.Common.BSkillID)(((Cfg.Common.BSkillID)(((Cfg.Common.BParam)(other)).BSkillID)).Clone());
					goto IL_0106;
				case 5:
					((Cfg.Common.BParam)(this)).BListInt = (Cfg.Common.BListInt)(((Cfg.Common.BListInt)(((Cfg.Common.BParam)(other)).BListInt)).Clone());
					goto IL_0106;
				case 2:
					((Cfg.Common.BParam)(this)).BString = (Cfg.Common.BString)(((Cfg.Common.BString)(((Cfg.Common.BParam)(other)).BString)).Clone());
					goto IL_0106;
				case 7:
					((Cfg.Common.BParam)(this)).BSingle = (Cfg.Common.BSingle)(((Cfg.Common.BSingle)(((Cfg.Common.BParam)(other)).BSingle)).Clone());
					goto IL_0106;
				case 0:
					((Cfg.Common.BParam)(this)).BBool = (Cfg.Common.BBool)(((Cfg.Common.BBool)(((Cfg.Common.BParam)(other)).BBool)).Clone());
					goto IL_0106;
				case 4:
					((Cfg.Common.BParam)(this)).BInt = (Cfg.Common.BInt)(((Cfg.Common.BInt)(((Cfg.Common.BParam)(other)).BInt)).Clone());
					goto IL_0106;
				case 1:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0106:
					num = 1;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public BParam Clone()
		{
			return new BParam(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Common.BParam)(this)).Equals((Cfg.Common.BParam)(other as BParam));
		}

		[DebuggerNonUserCode]
		public bool Equals(BParam other)
		{
			int num = ((other != null) ? 20 : 6);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 19:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 21:
					num = ((((Cfg.Common.BParam)(this)).ValueCase == ((Cfg.Common.BParam)(other)).ValueCase) ? 18 : 13);
					break;
				case 10:
					return (byte)(0) != 0;
				case 9:
					num = (object.Equals(((Cfg.Common.BParam)(this)).BListSkillID, ((Cfg.Common.BParam)(other)).BListSkillID) ? 11 : 8);
					break;
				case 0:
					num = (object.Equals(((Cfg.Common.BParam)(this)).BString, ((Cfg.Common.BParam)(other)).BString) ? 9 : 3);
					break;
				case 20:
					num = ((other == this) ? 1 : 17);
					break;
				case 17:
					num = ((!object.Equals(((Cfg.Common.BParam)(this)).BInt, ((Cfg.Common.BParam)(other)).BInt)) ? 2 : 5);
					break;
				case 7:
					num = (object.Equals(((Cfg.Common.BParam)(this)).BSingle, ((Cfg.Common.BParam)(other)).BSingle) ? 0 : 10);
					break;
				case 15:
					return (byte)(0) != 0;
				case 16:
					num = ((!object.Equals(((Cfg.Common.BParam)(this)).BListInt, ((Cfg.Common.BParam)(other)).BListInt)) ? 15 : 7);
					break;
				case 14:
					num = (object.Equals(((Cfg.Common.BParam)(this)).BSkillID, ((Cfg.Common.BParam)(other)).BSkillID) ? 21 : 12);
					break;
				case 5:
					num = ((!object.Equals(((Cfg.Common.BParam)(this)).BBool, ((Cfg.Common.BParam)(other)).BBool)) ? 19 : 16);
					break;
				case 4:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((!object.Equals(((Cfg.Common.BParam)(this)).BFP, ((Cfg.Common.BParam)(other)).BFP)) ? 4 : 14);
					break;
				default:
					return (byte)(0) != 0;
				case 18:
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
					num2 = ExprUtility.Xor((num2), (((Cfg.Common.BParam)(this)).BListInt.GetHashCode()));
					goto IL_0217;
				case 9:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 3:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 13;
						continue;
					}
					goto IL_00f6;
				case 13:
					num2 ^= ((Cfg.Common.BParam)(this)).BFP.GetHashCode();
					goto IL_00f6;
				case 2:
					num2 ^= ((Cfg.Common.BParam)(this)).BString.GetHashCode();
					goto IL_0145;
				case 10:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 6;
						continue;
					}
					goto IL_01de;
				case 1:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 5;
						continue;
					}
					goto IL_0093;
				case 16:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 12;
						continue;
					}
					goto IL_00cb;
				case 17:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 8;
						continue;
					}
					goto IL_0217;
				case 15:
					num2 ^= ((Cfg.Common.BParam)(this)).BSingle.GetHashCode();
					goto IL_02b1;
				case 0:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 15;
						continue;
					}
					goto IL_02b1;
				case 14:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Common.BParam)(this)).BListSkillID.GetHashCode();
					goto IL_0093;
				case 12:
					num2 ^= ((Cfg.Common.BParam)(this)).BBool.GetHashCode();
					goto IL_00cb;
				case 4:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 2;
						continue;
					}
					goto IL_0145;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 7;
						continue;
					}
					goto IL_01a8;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Common.BParam)(this)).BInt.GetHashCode()));
					goto IL_01a8;
				case 6:
					{
						num2 ^= ((Cfg.Common.BParam)(this)).BSkillID.GetHashCode();
						goto IL_01de;
					}
					IL_0145:
					num = 1;
					continue;
					IL_01a8:
					num = 16;
					continue;
					IL_02b1:
					num = 4;
					continue;
					IL_00f6:
					num = 10;
					continue;
					IL_00cb:
					num = 17;
					continue;
					IL_0093:
					num = 3;
					continue;
					IL_0217:
					num = 0;
					continue;
					IL_01de:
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
						goto __obf_state_1320_default;
			__obf_state_1320_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Common.BParam)(this)).BListInt));
				goto IL_00b9;
			__obf_state_1320_8:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_1320_13;
				}
				goto IL_00b9;
			__obf_state_1320_6:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_1320_0;
				}
				goto IL_0165;
			__obf_state_1320_17:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_1320_15;
				}
				goto IL_0255;
			__obf_state_1320_9:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_1320_16;
				}
				goto IL_0115;
			__obf_state_1320_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1320_2;
				}
				return;
			__obf_state_1320_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Common.BParam)(this)).BListSkillID));
				goto IL_02db;
			__obf_state_1320_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Common.BParam)(this)).BSingle));
				goto IL_0099;
			__obf_state_1320_14:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_1320_12;
				}
				goto IL_02db;
			__obf_state_1320_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Common.BParam)(this)).BBool));
				goto IL_0165;
			__obf_state_1320_1:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_1320_3;
				}
				goto IL_0099;
			__obf_state_1320_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Common.BParam)(this)).BSkillID));
				goto IL_0115;
			__obf_state_1320_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Common.BParam)(this)).BInt));
				goto IL_02a2;
			__obf_state_1320_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_1320_7;
				}
				goto IL_02a2;
			__obf_state_1320_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1320_11:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_1320_4;
				}
				goto IL_00c4;
			__obf_state_1320_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Common.BParam)(this)).BFP));
				goto IL_0255;
			__obf_state_1320_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Common.BParam)(this)).BString));
					goto IL_00c4;
				}
			IL_00b9:
				goto __obf_state_1320_9;
			IL_00c4:
				goto __obf_state_1320_17;
			IL_0255:
				goto __obf_state_1320_8;
			IL_02a2:
				goto __obf_state_1320_1;
			IL_0099:
				goto __obf_state_1320_11;
			IL_02db:
				goto __obf_state_1320_6;
			IL_0165:
				goto __obf_state_1320_5;
			IL_0115:
				goto __obf_state_1320_14;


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
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Common.BParam)(this)).BFP))));
					goto IL_02da;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 2;
						continue;
					}
					goto IL_02c4;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Common.BParam)(this)).BSingle))));
					goto IL_0291;
				case 6:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 1;
						continue;
					}
					goto IL_0291;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Common.BParam)(this)).BSkillID));
					goto IL_00f7;
				case 17:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 3;
						continue;
					}
					goto IL_00f7;
				case 0:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 15;
						continue;
					}
					goto IL_027b;
				case 12:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 10;
						continue;
					}
					goto IL_029c;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Common.BParam)(this)).BListInt))))));
					goto IL_02cf;
				case 5:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 13;
						continue;
					}
					goto IL_02cf;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Common.BParam)(this)).BListSkillID))));
					goto IL_029c;
				case 14:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 7;
						continue;
					}
					goto IL_02da;
				case 11:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 16:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 8;
						continue;
					}
					goto IL_0286;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Common.BParam)(this)).BBool));
					goto IL_027b;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Common.BParam)(this)).BInt))));
					goto IL_02c4;
				case 8:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Common.BParam)(this)).BString))));
						goto IL_0286;
					}
					IL_0286:
					num = 9;
					continue;
					IL_0291:
					num = 16;
					continue;
					IL_02cf:
					num = 6;
					continue;
					IL_029c:
					num = 14;
					continue;
					IL_02da:
					num = 17;
					continue;
					IL_027b:
					num = 5;
					continue;
					IL_02c4:
					num = 0;
					continue;
					IL_00f7:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BParam other)
		{
			if (other == null)
			{
				return;
			}
			int num = 14;
			while (true)
			{
				switch (num)
				{
				case 18:
					((Cfg.Common.BParam)(this)).BBool = (Cfg.Common.BBool)(new BBool());
					goto IL_045a;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Common.BParam)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 1:
						num = 21;
						goto end_IL_000c;
					case 0:
						num = 3;
						goto end_IL_000c;
					case 4:
						num = 22;
						goto end_IL_000c;
					case 3:
						num = 25;
						goto end_IL_000c;
					case 2:
						num = 1;
						goto end_IL_000c;
					case 7:
						num = 8;
						goto end_IL_000c;
					case 6:
						num = 16;
						goto end_IL_000c;
					case 5:
						num = 12;
						goto end_IL_000c;
					}
					goto IL_02c1;
				}
				case 1:
					if (((Cfg.Common.BParam)(this)).BString == null)
					{
						num = 11;
						break;
					}
					goto IL_02b6;
				case 9:
					((Cfg.Common.BSkillID)(((Cfg.Common.BParam)(this)).BSkillID)).MergeFrom((Cfg.Common.BSkillID)(((Cfg.Common.BParam)(other)).BSkillID));
					goto IL_02c1;
				case 25:
					if (((Cfg.Common.BParam)(this)).BFP == null)
					{
						num = 23;
						break;
					}
					goto IL_0315;
				case 15:
					((Cfg.Common.BParam)(this)).BInt = (Cfg.Common.BInt)(new BInt());
					goto IL_0107;
				case 22:
					if (((Cfg.Common.BParam)(this)).BListInt == null)
					{
						num = 0;
						break;
					}
					goto IL_02cc;
				case 24:
					((Cfg.Common.BInt)(((Cfg.Common.BParam)(this)).BInt)).MergeFrom((Cfg.Common.BInt)(((Cfg.Common.BParam)(other)).BInt));
					goto IL_02c1;
				case 23:
					((Cfg.Common.BParam)(this)).BFP = (Cfg.Common.BFP)(new BFP());
					goto IL_0315;
				case 5:
					((Cfg.Common.BSingle)(((Cfg.Common.BParam)(this)).BSingle)).MergeFrom((Cfg.Common.BSingle)(((Cfg.Common.BParam)(other)).BSingle));
					goto IL_02c1;
				case 3:
					if (((Cfg.Common.BParam)(this)).BInt == null)
					{
						num = 15;
						break;
					}
					goto IL_0107;
				case 12:
					if (((Cfg.Common.BParam)(this)).BSkillID == null)
					{
						num = 13;
						break;
					}
					goto IL_014d;
				case 0:
					((Cfg.Common.BParam)(this)).BListInt = (Cfg.Common.BListInt)(new BListInt());
					goto IL_02cc;
				case 8:
					if (((Cfg.Common.BParam)(this)).BBool == null)
					{
						num = 18;
						break;
					}
					goto IL_045a;
				case 13:
					((Cfg.Common.BParam)(this)).BSkillID = (Cfg.Common.BSkillID)(new BSkillID());
					goto IL_014d;
				case 16:
					if (((Cfg.Common.BParam)(this)).BListSkillID == null)
					{
						num = 7;
						break;
					}
					goto IL_01f7;
				case 11:
					((Cfg.Common.BParam)(this)).BString = (Cfg.Common.BString)(new BString());
					goto IL_02b6;
				case 21:
					if (((Cfg.Common.BParam)(this)).BSingle == null)
					{
						num = 2;
						break;
					}
					goto IL_044f;
				case 7:
					((Cfg.Common.BParam)(this)).BListSkillID = (Cfg.Common.BListSkillID)(new BListSkillID());
					goto IL_01f7;
				case 4:
					((Cfg.Common.BBool)(((Cfg.Common.BParam)(this)).BBool)).MergeFrom((Cfg.Common.BBool)(((Cfg.Common.BParam)(other)).BBool));
					goto IL_02c1;
				case 2:
					((Cfg.Common.BParam)(this)).BSingle = (Cfg.Common.BSingle)(new BSingle());
					goto IL_044f;
				case 20:
					((Cfg.Common.BListInt)(((Cfg.Common.BParam)(this)).BListInt)).MergeFrom((Cfg.Common.BListInt)(((Cfg.Common.BParam)(other)).BListInt));
					goto IL_02c1;
				case 6:
					((Cfg.Common.BFP)(((Cfg.Common.BParam)(this)).BFP)).MergeFrom((Cfg.Common.BFP)(((Cfg.Common.BParam)(other)).BFP));
					goto IL_02c1;
				case 19:
					((Cfg.Common.BListSkillID)(((Cfg.Common.BParam)(this)).BListSkillID)).MergeFrom((Cfg.Common.BListSkillID)(((Cfg.Common.BParam)(other)).BListSkillID));
					goto IL_02c1;
				case 17:
					((Cfg.Common.BString)(((Cfg.Common.BParam)(this)).BString)).MergeFrom((Cfg.Common.BString)(((Cfg.Common.BParam)(other)).BString));
					goto IL_02c1;
				case 10:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_044f:
					num = 5;
					break;
					IL_01f7:
					num = 19;
					break;
					IL_045a:
					num = 4;
					break;
					IL_02b6:
					num = 17;
					break;
					IL_014d:
					num = 9;
					break;
					IL_02c1:
					num = 10;
					break;
					IL_02cc:
					num = 20;
					break;
					IL_0107:
					num = 24;
					break;
					IL_0315:
					num = 6;
					break;
					end_IL_000c:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			BSingle bSingle = default;
			BString bString = default;
			uint num2 = default;
			BFP bFP = default;
			BBool bBool = default;
			BListInt bListInt = default;
			BListSkillID bListSkillID = default;
			BSkillID bSkillID = default;
			BInt bInt = default;
			while (true)
			{
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(bSingle));
						((Cfg.Common.BParam)(this)).BSingle = (Cfg.Common.BSingle)(bSingle);
						break;
					case 22:
						bString = new BString();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 15;
							continue;
						}
						goto IL_051e;
					case 6:
						num = ((num2 != (uint)(58)) ? 33 : 23);
						continue;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(bFP));
						((Cfg.Common.BParam)(this)).BFP = (Cfg.Common.BFP)(bFP);
						break;
					case 0:
						((Cfg.Common.BBool)(bBool)).MergeFrom((Cfg.Common.BBool)(((Cfg.Common.BParam)(this)).BBool));
						goto IL_0620;
					case 7:
						bFP = new BFP();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 28;
							continue;
						}
						goto IL_0260;
					case 35:
						bListInt = new BListInt();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 27;
							continue;
						}
						goto IL_026c;
					case 27:
						((Cfg.Common.BListInt)(bListInt)).MergeFrom((Cfg.Common.BListInt)(((Cfg.Common.BParam)(this)).BListInt));
						goto IL_026c;
					case 32:
						if (num2 == (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							num = 21;
							continue;
						}
						goto IL_00f0;
					case 24:
						num = ((num2 != (uint)(26)) ? 25 : 22);
						continue;
					case 36:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(bString));
						((Cfg.Common.BParam)(this)).BString = (Cfg.Common.BString)(bString);
						break;
					case 23:
						bListSkillID = new BListSkillID();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 19;
							continue;
						}
						goto IL_0479;
					case 17:
						((Cfg.Common.BSkillID)(bSkillID)).MergeFrom((Cfg.Common.BSkillID)(((Cfg.Common.BParam)(this)).BSkillID));
						goto IL_0512;
					case 20:
						bBool = new BBool();
						if (valueCase_ == (ValueOneofCase)8)
						{
							num = 0;
							continue;
						}
						goto IL_0620;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(bListSkillID));
						((Cfg.Common.BParam)(this)).BListSkillID = (Cfg.Common.BListSkillID)(bListSkillID);
						break;
					case 15:
						((Cfg.Common.BString)(bString)).MergeFrom((Cfg.Common.BString)(((Cfg.Common.BParam)(this)).BString));
						goto IL_051e;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(bBool));
						((Cfg.Common.BParam)(this)).BBool = (Cfg.Common.BBool)(bBool);
						break;
					case 16:
						bInt = new BInt();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 26;
							continue;
						}
						goto IL_0582;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 34;
						continue;
					case 29:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 5 : 16);
						continue;
					case 33:
						if (num2 != (uint)66)
						{
							goto IL_00f0;
						}
						num = 20;
						continue;
					case 25:
						if (num2 == (uint)34)
						{
							num = 7;
							continue;
						}
						goto IL_00f0;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(bListInt));
						((Cfg.Common.BParam)(this)).BListInt = (Cfg.Common.BListInt)(bListInt);
						break;
					case 5:
						if (num2 != (uint)18)
						{
							goto IL_00f0;
						}
						num = 9;
						continue;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(bSkillID));
						((Cfg.Common.BParam)(this)).BSkillID = (Cfg.Common.BSkillID)(bSkillID);
						break;
					case 21:
						bSkillID = new BSkillID();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 17;
							continue;
						}
						goto IL_0512;
					case 30:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						num = ((num2 <= (uint)18) ? 29 : 24);
						continue;
					case 31:
						num = ((num2 == (uint)ExprUtility.Add((-890109571), (890109613))) ? 35 : 32);
						continue;
					default:
						num = ((num2 <= (uint)34) ? 11 : 4);
						continue;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(bInt));
						((Cfg.Common.BParam)(this)).BInt = (Cfg.Common.BInt)(bInt);
						break;
					case 19:
						((Cfg.Common.BListSkillID)(bListSkillID)).MergeFrom((Cfg.Common.BListSkillID)(((Cfg.Common.BParam)(this)).BListSkillID));
						goto IL_0479;
					case 9:
						bSingle = new BSingle();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 10;
							continue;
						}
						goto IL_0542;
					case 4:
						num = ((num2 <= (uint)(50)) ? 31 : 6);
						continue;
					case 26:
						((Cfg.Common.BInt)(bInt)).MergeFrom((Cfg.Common.BInt)(((Cfg.Common.BParam)(this)).BInt));
						goto IL_0582;
					case 28:
						((Cfg.Common.BFP)(bFP)).MergeFrom((Cfg.Common.BFP)(((Cfg.Common.BParam)(this)).BFP));
						goto IL_0260;
					case 10:
						{
							((Cfg.Common.BSingle)(bSingle)).MergeFrom((Cfg.Common.BSingle)(((Cfg.Common.BParam)(this)).BSingle));
							goto IL_0542;
						}
						IL_0620:
						num = 3;
						continue;
						IL_0479:
						num = 1;
						continue;
						IL_0542:
						num = 12;
						continue;
						IL_00f0:
						num = 30;
						continue;
						IL_051e:
						num = 36;
						continue;
						IL_026c:
						num = 2;
						continue;
						IL_0260:
						num = 14;
						continue;
						IL_0582:
						num = 18;
						continue;
						IL_0512:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
