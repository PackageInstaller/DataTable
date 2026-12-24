namespace Cfg.Cultivation
{
	public sealed class CultivateStatusTypeBase : IMessage<CultivateStatusTypeBase>, IMessage, IEquatable<CultivateStatusTypeBase>, IDeepCloneable<CultivateStatusTypeBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			CultivateStatusTypeCharacterInit = 4,
			CultivateStatusTypeCharacterRelation = 6,
			CultivateStatusTypeScriptExclusive = 5,
			CultivateStatusTypeLeader = 2,
			CultivateStatusTypeCharacterExclusive = 3,
			CultivateStatusTypeNormal = 1,
			CultivateStatusTypeMemoryCardEffect = 7
		}

		private static readonly MessageParser<CultivateStatusTypeBase> _parser = new MessageParser<CultivateStatusTypeBase>(() => new CultivateStatusTypeBase());

		private UnknownFieldSet _unknownFields;

		public const int CultivateStatusTypeCharacterInitFieldNumber = 4;

		public const int CultivateStatusTypeCharacterRelationFieldNumber = 6;

		public const int CultivateStatusTypeScriptExclusiveFieldNumber = 5;

		public const int CultivateStatusTypeLeaderFieldNumber = 2;

		public const int CultivateStatusTypeCharacterExclusiveFieldNumber = 3;

		public const int CultivateStatusTypeNormalFieldNumber = 1;

		public const int CultivateStatusTypeMemoryCardEffectFieldNumber = 7;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivateStatusTypeBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[47];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CultivateStatusTypeBase.Descriptor;

		[DebuggerNonUserCode]
		public CultivateStatusTypeCharacterInit CultivateStatusTypeCharacterInit
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							return null;
						}
						break;
					case 0:
						return (CultivateStatusTypeCharacterInit)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivateStatusTypeBase cultivateStatusTypeBase3 = default;
				CultivateStatusTypeBase cultivateStatusTypeBase = default;
				int num2 = default;
				while (true)
				{
					CultivateStatusTypeBase cultivateStatusTypeBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = 4;
						goto IL_0061;
					case 2:
						{
							cultivateStatusTypeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivateStatusTypeBase = cultivateStatusTypeBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivateStatusTypeBase3 = this;
						num = 1;
					}
					else
					{
						cultivateStatusTypeBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeCharacterRelation CultivateStatusTypeCharacterRelation
		{
			get
			{
				int num = 1;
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
					case 0:
						return (CultivateStatusTypeCharacterRelation)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivateStatusTypeBase cultivateStatusTypeBase3 = default;
				CultivateStatusTypeBase cultivateStatusTypeBase = default;
				int num2 = default;
				while (true)
				{
					CultivateStatusTypeBase cultivateStatusTypeBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = 6;
						goto IL_005b;
					case 0:
						{
							cultivateStatusTypeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivateStatusTypeBase = cultivateStatusTypeBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivateStatusTypeBase3 = this;
						num = 1;
					}
					else
					{
						cultivateStatusTypeBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeScriptExclusive CultivateStatusTypeScriptExclusive
		{
			get
			{
				int num = 1;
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
					case 0:
						return (CultivateStatusTypeScriptExclusive)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivateStatusTypeBase cultivateStatusTypeBase3 = default;
				CultivateStatusTypeBase cultivateStatusTypeBase = default;
				int num2 = default;
				while (true)
				{
					CultivateStatusTypeBase cultivateStatusTypeBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = 5;
						goto IL_0064;
					case 3:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						{
							cultivateStatusTypeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivateStatusTypeBase = cultivateStatusTypeBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivateStatusTypeBase3 = this;
						num = 1;
					}
					else
					{
						cultivateStatusTypeBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeLeader CultivateStatusTypeLeader
		{
			get
			{
				int num = 1;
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
					case 0:
						return (CultivateStatusTypeLeader)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivateStatusTypeBase cultivateStatusTypeBase3 = default;
				CultivateStatusTypeBase cultivateStatusTypeBase = default;
				int num2 = default;
				while (true)
				{
					CultivateStatusTypeBase cultivateStatusTypeBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = 2;
						goto IL_0064;
					case 1:
						{
							cultivateStatusTypeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivateStatusTypeBase = cultivateStatusTypeBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivateStatusTypeBase3 = this;
						num = 2;
					}
					else
					{
						cultivateStatusTypeBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeCharacterExclusive CultivateStatusTypeCharacterExclusive
		{
			get
			{
				int num = 1;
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
					case 0:
						return (CultivateStatusTypeCharacterExclusive)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivateStatusTypeBase cultivateStatusTypeBase3 = default;
				CultivateStatusTypeBase cultivateStatusTypeBase = default;
				int num2 = default;
				while (true)
				{
					CultivateStatusTypeBase cultivateStatusTypeBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = 3;
						goto IL_0064;
					case 2:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 0:
						{
							cultivateStatusTypeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivateStatusTypeBase = cultivateStatusTypeBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivateStatusTypeBase3 = this;
						num = 3;
					}
					else
					{
						cultivateStatusTypeBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeNormal CultivateStatusTypeNormal
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return null;
						}
						break;
					case 0:
						return (CultivateStatusTypeNormal)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivateStatusTypeBase cultivateStatusTypeBase3 = default;
				CultivateStatusTypeBase cultivateStatusTypeBase = default;
				int num2 = default;
				while (true)
				{
					CultivateStatusTypeBase cultivateStatusTypeBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0073;
					case 2:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 0:
						{
							cultivateStatusTypeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cultivateStatusTypeBase = cultivateStatusTypeBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivateStatusTypeBase3 = this;
						num = 3;
					}
					else
					{
						cultivateStatusTypeBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeMemoryCardEffect CultivateStatusTypeMemoryCardEffect
		{
			get
			{
				int num = 1;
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
					case 0:
						return (CultivateStatusTypeMemoryCardEffect)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivateStatusTypeBase cultivateStatusTypeBase3 = default;
				CultivateStatusTypeBase cultivateStatusTypeBase = default;
				int num2 = default;
				while (true)
				{
					CultivateStatusTypeBase cultivateStatusTypeBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = 7;
						goto IL_0064;
					case 1:
						cultivateStatusTypeBase2 = cultivateStatusTypeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 0:
						{
							cultivateStatusTypeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivateStatusTypeBase = cultivateStatusTypeBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivateStatusTypeBase3 = this;
						num = 3;
					}
					else
					{
						cultivateStatusTypeBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CultivateStatusTypeBase()
		{
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeBase(CultivateStatusTypeBase other)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect = (Cfg.Cultivation.CultivateStatusTypeMemoryCardEffect)(((Cfg.Cultivation.CultivateStatusTypeMemoryCardEffect)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeMemoryCardEffect)).Clone());
					goto IL_0140;
				case 7:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation = (Cfg.Cultivation.CultivateStatusTypeCharacterRelation)(((Cfg.Cultivation.CultivateStatusTypeCharacterRelation)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeCharacterRelation)).Clone());
					goto IL_0140;
				case 2:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal = (Cfg.Cultivation.CultivateStatusTypeNormal)(((Cfg.Cultivation.CultivateStatusTypeNormal)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeNormal)).Clone());
					goto IL_0140;
				case 0:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit = (Cfg.Cultivation.CultivateStatusTypeCharacterInit)(((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeCharacterInit)).Clone());
					goto IL_0140;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 0:
						num = 2;
						goto end_IL_0007;
					case 6:
						num = 1;
						goto end_IL_0007;
					case 5:
						num = 7;
						goto end_IL_0007;
					case 4:
						num = 4;
						goto end_IL_0007;
					case 1:
						num = 6;
						goto end_IL_0007;
					case 2:
						num = 8;
						goto end_IL_0007;
					case 3:
						num = 0;
						goto end_IL_0007;
					}
					goto IL_0140;
				}
				case 4:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive = (Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeScriptExclusive)).Clone());
					goto IL_0140;
				case 8:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive = (Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeCharacterExclusive)).Clone());
					goto IL_0140;
				case 6:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader = (Cfg.Cultivation.CultivateStatusTypeLeader)(((Cfg.Cultivation.CultivateStatusTypeLeader)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeLeader)).Clone());
					goto IL_0140;
				case 5:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0140:
					num = 5;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeBase Clone()
		{
			return new CultivateStatusTypeBase(this);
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
			return ((Cfg.Cultivation.CultivateStatusTypeBase)(this)).Equals((Cfg.Cultivation.CultivateStatusTypeBase)(other as CultivateStatusTypeBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateStatusTypeBase other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 12 : 18);
					break;
				case 0:
					num = ((!object.Equals(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal, ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeNormal)) ? 4 : 14);
					break;
				case 8:
					num = ((!object.Equals(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive, ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeScriptExclusive)) ? 3 : 10);
					break;
				case 13:
					num = ((!object.Equals(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation, ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeCharacterRelation)) ? 11 : 8);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = (object.Equals(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect, ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeMemoryCardEffect) ? 19 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 19:
					num = ((((Cfg.Cultivation.CultivateStatusTypeBase)(this)).ValueCase != ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).ValueCase) ? 15 : 6);
					break;
				case 12:
					num = (object.Equals(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit, ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeCharacterInit) ? 13 : 17);
					break;
				case 16:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!object.Equals(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive, ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeCharacterExclusive)) ? 9 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = (object.Equals(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader, ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeLeader) ? 2 : 16);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(1) != 0;
				case 6:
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
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 1;
						continue;
					}
					goto IL_0178;
				case 10:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 6;
						continue;
					}
					goto IL_0154;
				case 3:
					num2 ^= ((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive.GetHashCode();
					goto IL_01c9;
				case 7:
					num2 ^= ((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit.GetHashCode();
					goto IL_01a4;
				case 1:
					num2 ^= ((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader.GetHashCode();
					goto IL_0178;
				case 13:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 15;
						continue;
					}
					goto IL_010c;
				case 14:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 ^= ((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation.GetHashCode();
					goto IL_0154;
				case 15:
					num2 ^= ((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect.GetHashCode();
					goto IL_010c;
				case 12:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 7;
						continue;
					}
					goto IL_01a4;
				case 4:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 9;
						continue;
					}
					goto IL_01ef;
				case 5:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 2;
						continue;
					}
					goto IL_00c1;
				case 0:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 3;
						continue;
					}
					goto IL_01c9;
				case 2:
					num2 ^= ((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal.GetHashCode();
					goto IL_00c1;
				case 9:
					{
						num2 ^= ((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive.GetHashCode();
						goto IL_01ef;
					}
					IL_01c9:
					num = 5;
					continue;
					IL_00c1:
					num = 13;
					continue;
					IL_01ef:
					num = 8;
					continue;
					IL_0178:
					num = 0;
					continue;
					IL_0154:
					num = 4;
					continue;
					IL_010c:
					num = 12;
					continue;
					IL_01a4:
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
						goto __obf_state_996_default;
			__obf_state_996_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal));
				goto IL_021e;
			__obf_state_996_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive));
				goto IL_029f;
			__obf_state_996_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive));
				goto IL_01ed;
			__obf_state_996_4:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_996_6;
				}
				goto IL_025b;
			__obf_state_996_11:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_996_10;
				}
				goto IL_01ed;
			__obf_state_996_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit));
				goto IL_027e;
			__obf_state_996_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader));
				goto IL_01f8;
			__obf_state_996_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation));
				goto IL_025b;
			__obf_state_996_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_996_13:
				if (_unknownFields != null)
				{
					goto __obf_state_996_2;
				}
				return;
			__obf_state_996_8:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_996_15;
				}
				goto IL_0203;
			__obf_state_996_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_996_7;
				}
				goto IL_021e;
			__obf_state_996_14:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_996_1;
				}
				goto IL_027e;
			__obf_state_996_5:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_996_12;
				}
				goto IL_01f8;
			__obf_state_996_3:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_996_9;
				}
				goto IL_029f;
			__obf_state_996_15:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect));
					goto IL_0203;
				}
			IL_021e:
				goto __obf_state_996_5;
			IL_025b:
				goto __obf_state_996_8;
			IL_01ed:
				goto __obf_state_996_4;
			IL_0203:
				goto __obf_state_996_13;
			IL_029f:
				goto __obf_state_996_14;
			IL_01f8:
				goto __obf_state_996_3;
			IL_027e:
				goto __obf_state_996_11;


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
				case 8:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 15;
						continue;
					}
					goto IL_02e8;
				case 11:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 10;
						continue;
					}
					goto IL_01c9;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive))));
					goto IL_02e8;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive));
					goto IL_01c9;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation))));
					goto IL_023f;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal));
					goto IL_015d;
				case 5:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 2;
						continue;
					}
					goto IL_023f;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader));
					goto IL_0199;
				case 6:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 3;
						continue;
					}
					goto IL_0199;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect))));
					goto IL_0286;
				case 7:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 14;
						continue;
					}
					goto IL_015d;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit));
					goto IL_020e;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 13:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 9;
						continue;
					}
					goto IL_0286;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 12;
						continue;
					}
					goto IL_020e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_020e:
					num = 5;
					continue;
					IL_02e8:
					num = 7;
					continue;
					IL_0286:
					num = 4;
					continue;
					IL_01c9:
					num = 6;
					continue;
					IL_0199:
					num = 8;
					continue;
					IL_015d:
					num = 13;
					continue;
					IL_023f:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateStatusTypeBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 11:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive = (Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(new CultivateStatusTypeScriptExclusive());
					goto IL_0072;
				case 22:
					if (((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation == null)
					{
						num = 19;
						break;
					}
					goto IL_027c;
				case 5:
					if (((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal == null)
					{
						num = 0;
						break;
					}
					goto IL_01c5;
				case 1:
					if (((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive == null)
					{
						num = 20;
						break;
					}
					goto IL_038b;
				case 15:
					((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeCharacterInit));
					goto IL_01a4;
				case 13:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader = (Cfg.Cultivation.CultivateStatusTypeLeader)(new CultivateStatusTypeLeader());
					goto IL_0287;
				case 19:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation = (Cfg.Cultivation.CultivateStatusTypeCharacterRelation)(new CultivateStatusTypeCharacterRelation());
					goto IL_027c;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Cultivation.CultivateStatusTypeBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.CultivateStatusTypeScriptExclusive:
						num = 22;
						goto end_IL_000c;
					case ValueOneofCase.CultivateStatusTypeNormal:
						num = 10;
						goto end_IL_000c;
					case ValueOneofCase.CultivateStatusTypeCharacterExclusive:
						num = 2;
						goto end_IL_000c;
					case ValueOneofCase.CultivateStatusTypeCharacterInit:
						num = 18;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 5;
						goto end_IL_000c;
					case ValueOneofCase.CultivateStatusTypeLeader:
						num = 1;
						goto end_IL_000c;
					case ValueOneofCase.CultivateStatusTypeCharacterRelation:
						num = 8;
						goto end_IL_000c;
					}
					goto IL_01a4;
				}
				case 2:
					if (((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit == null)
					{
						num = 12;
						break;
					}
					goto IL_023a;
				case 8:
					if (((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect == null)
					{
						num = 16;
						break;
					}
					goto IL_010f;
				case 17:
					((Cfg.Cultivation.CultivateStatusTypeNormal)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeNormal)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeNormal));
					goto IL_01a4;
				case 3:
					((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeCharacterExclusive));
					goto IL_01a4;
				case 18:
					if (((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive == null)
					{
						num = 11;
						break;
					}
					goto IL_0072;
				case 0:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal = (Cfg.Cultivation.CultivateStatusTypeNormal)(new CultivateStatusTypeNormal());
					goto IL_01c5;
				case 20:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive = (Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(new CultivateStatusTypeCharacterExclusive());
					goto IL_038b;
				case 7:
					((Cfg.Cultivation.CultivateStatusTypeMemoryCardEffect)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeMemoryCardEffect)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeMemoryCardEffect));
					goto IL_01a4;
				case 14:
					((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeScriptExclusive));
					goto IL_01a4;
				case 9:
					((Cfg.Cultivation.CultivateStatusTypeLeader)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeLeader)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeLeader));
					goto IL_01a4;
				case 16:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect = (Cfg.Cultivation.CultivateStatusTypeMemoryCardEffect)(new CultivateStatusTypeMemoryCardEffect());
					goto IL_010f;
				case 21:
					((Cfg.Cultivation.CultivateStatusTypeCharacterRelation)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeCharacterRelation)(((Cfg.Cultivation.CultivateStatusTypeBase)(other)).CultivateStatusTypeCharacterRelation));
					goto IL_01a4;
				case 12:
					((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit = (Cfg.Cultivation.CultivateStatusTypeCharacterInit)(new CultivateStatusTypeCharacterInit());
					goto IL_023a;
				case 10:
					if (((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader == null)
					{
						num = 13;
						break;
					}
					goto IL_0287;
				case 6:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01c5:
					num = 17;
					break;
					IL_010f:
					num = 7;
					break;
					IL_0072:
					num = 14;
					break;
					IL_023a:
					num = 15;
					break;
					IL_0287:
					num = 9;
					break;
					IL_01a4:
					num = 6;
					break;
					IL_027c:
					num = 21;
					break;
					IL_038b:
					num = 3;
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
			CultivateStatusTypeLeader cultivateStatusTypeLeader = default;
			CultivateStatusTypeNormal cultivateStatusTypeNormal = default;
			CultivateStatusTypeCharacterRelation cultivateStatusTypeCharacterRelation = default;
			CultivateStatusTypeCharacterInit cultivateStatusTypeCharacterInit = default;
			uint num2 = default;
			CultivateStatusTypeScriptExclusive cultivateStatusTypeScriptExclusive = default;
			CultivateStatusTypeCharacterExclusive cultivateStatusTypeCharacterExclusive = default;
			CultivateStatusTypeMemoryCardEffect cultivateStatusTypeMemoryCardEffect = default;
			while (true)
			{
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cultivateStatusTypeLeader));
						((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader = (Cfg.Cultivation.CultivateStatusTypeLeader)(cultivateStatusTypeLeader);
						break;
					case 29:
						cultivateStatusTypeNormal = new CultivateStatusTypeNormal();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 9;
							continue;
						}
						goto IL_015c;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cultivateStatusTypeCharacterRelation));
						((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation = (Cfg.Cultivation.CultivateStatusTypeCharacterRelation)(cultivateStatusTypeCharacterRelation);
						break;
					case 13:
						cultivateStatusTypeCharacterRelation = new CultivateStatusTypeCharacterRelation();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 31;
							continue;
						}
						goto IL_0103;
					case 1:
						cultivateStatusTypeCharacterInit = new CultivateStatusTypeCharacterInit();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 20;
							continue;
						}
						goto IL_036b;
					case 25:
						if (num2 == (uint)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							num = 18;
							continue;
						}
						goto IL_0243;
					case 31:
						((Cfg.Cultivation.CultivateStatusTypeCharacterRelation)(cultivateStatusTypeCharacterRelation)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeCharacterRelation)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterRelation));
						goto IL_0103;
					case 2:
						num = ((num2 == (uint)18) ? 0 : 27);
						continue;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cultivateStatusTypeScriptExclusive));
						((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive = (Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(cultivateStatusTypeScriptExclusive);
						break;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cultivateStatusTypeCharacterExclusive));
						((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive = (Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(cultivateStatusTypeCharacterExclusive);
						break;
					case 9:
						((Cfg.Cultivation.CultivateStatusTypeNormal)(cultivateStatusTypeNormal)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeNormal)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal));
						goto IL_015c;
					case 24:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cultivateStatusTypeCharacterInit));
						((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit = (Cfg.Cultivation.CultivateStatusTypeCharacterInit)(cultivateStatusTypeCharacterInit);
						break;
					case 30:
						((Cfg.Cultivation.CultivateStatusTypeLeader)(cultivateStatusTypeLeader)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeLeader)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeLeader));
						goto IL_0144;
					case 14:
						if (num2 != (uint)(42))
						{
							goto IL_0243;
						}
						num = 22;
						continue;
					case 28:
						num = ((num2 != (uint)34) ? 14 : 1);
						continue;
					case 10:
						num = ((num2 == (uint)ExprUtility.Multiply((204414885), (71198922))) ? 13 : 25);
						continue;
					case 20:
						((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(cultivateStatusTypeCharacterInit)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterInit));
						goto IL_036b;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cultivateStatusTypeNormal));
						((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeNormal = (Cfg.Cultivation.CultivateStatusTypeNormal)(cultivateStatusTypeNormal);
						break;
					default:
						num = ((num2 <= (uint)(26)) ? 26 : 23);
						continue;
					case 0:
						cultivateStatusTypeLeader = new CultivateStatusTypeLeader();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 30;
							continue;
						}
						goto IL_0144;
					case 21:
						cultivateStatusTypeCharacterExclusive = new CultivateStatusTypeCharacterExclusive();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 4;
							continue;
						}
						goto IL_01eb;
					case 27:
						if (num2 == (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							num = 21;
							continue;
						}
						goto IL_0243;
					case 22:
						cultivateStatusTypeScriptExclusive = new CultivateStatusTypeScriptExclusive();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 19;
							continue;
						}
						goto IL_03b8;
					case 23:
						num = ((num2 > (uint)(42)) ? 10 : 28);
						continue;
					case 4:
						((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(cultivateStatusTypeCharacterExclusive)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeCharacterExclusive));
						goto IL_01eb;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cultivateStatusTypeMemoryCardEffect));
						((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect = (Cfg.Cultivation.CultivateStatusTypeMemoryCardEffect)(cultivateStatusTypeMemoryCardEffect);
						break;
					case 19:
						((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(cultivateStatusTypeScriptExclusive)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeScriptExclusive)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeScriptExclusive));
						goto IL_03b8;
					case 26:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 29 : 2);
						continue;
					case 18:
						cultivateStatusTypeMemoryCardEffect = new CultivateStatusTypeMemoryCardEffect();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 3;
							continue;
						}
						goto IL_00a4;
					case 3:
						{
							((Cfg.Cultivation.CultivateStatusTypeMemoryCardEffect)(cultivateStatusTypeMemoryCardEffect)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeMemoryCardEffect)(((Cfg.Cultivation.CultivateStatusTypeBase)(this)).CultivateStatusTypeMemoryCardEffect));
							goto IL_00a4;
						}
						IL_00a4:
						num = 12;
						continue;
						IL_015c:
						num = 17;
						continue;
						IL_03b8:
						num = 5;
						continue;
						IL_0103:
						num = 7;
						continue;
						IL_01eb:
						num = 8;
						continue;
						IL_0243:
						num = 16;
						continue;
						IL_036b:
						num = 24;
						continue;
						IL_0144:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}
