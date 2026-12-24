namespace Cfg.Unit
{
	public sealed class CUnit : IMessage<CUnit>, IMessage, IEquatable<CUnit>, IDeepCloneable<CUnit>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			CNpcCharacter = 2,
			CBattleItem = 3,
			CPuppet = 4,
			CCharacter = 1,
			CStoryItem = 5,
			CPlayer = 7,
			Item = 6
		}

		private static readonly MessageParser<CUnit> _parser = new MessageParser<CUnit>(() => new CUnit());

		private UnknownFieldSet _unknownFields;

		public const int CNpcCharacterFieldNumber = 2;

		public const int CBattleItemFieldNumber = 3;

		public const int CPuppetFieldNumber = 4;

		public const int CCharacterFieldNumber = 1;

		public const int CStoryItemFieldNumber = 5;

		public const int CPlayerFieldNumber = 7;

		public const int ItemFieldNumber = 6;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CUnit> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgUnitReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Unit.CUnit.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Character.CNpcCharacter CNpcCharacter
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
						return (global::Cfg.Character.CNpcCharacter)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CUnit cUnit3 = default;
				CUnit cUnit = default;
				int num2 = default;
				while (true)
				{
					CUnit cUnit2;
					int num3;
					switch (num)
					{
					case 3:
						cUnit2 = cUnit3;
						num3 = 2;
						goto IL_0064;
					case 0:
						cUnit2 = cUnit3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						{
							cUnit.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cUnit = cUnit2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cUnit3 = this;
						num = 3;
					}
					else
					{
						cUnit3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Character.CBattleItem CBattleItem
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
						return (global::Cfg.Character.CBattleItem)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CUnit cUnit3 = default;
				CUnit cUnit = default;
				int num2 = default;
				while (true)
				{
					CUnit cUnit2;
					int num3;
					switch (num)
					{
					case 0:
						cUnit2 = cUnit3;
						num3 = 3;
						goto IL_005b;
					case 1:
						cUnit2 = cUnit3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cUnit.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cUnit = cUnit2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cUnit3 = this;
						num = 0;
					}
					else
					{
						cUnit3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Character.CPuppet CPuppet
		{
			get
			{
				int num = 1;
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
					case 0:
						return (global::Cfg.Character.CPuppet)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CUnit cUnit3 = default;
				CUnit cUnit = default;
				int num2 = default;
				while (true)
				{
					CUnit cUnit2;
					int num3;
					switch (num)
					{
					case 2:
						cUnit2 = cUnit3;
						num3 = 4;
						goto IL_006a;
					case 3:
						cUnit2 = cUnit3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						{
							cUnit.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cUnit = cUnit2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cUnit3 = this;
						num = 2;
					}
					else
					{
						cUnit3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Character.CCharacter CCharacter
		{
			get
			{
				int num = 1;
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
					case 0:
						return (global::Cfg.Character.CCharacter)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CUnit cUnit3 = default;
				CUnit cUnit = default;
				int num2 = default;
				while (true)
				{
					CUnit cUnit2;
					int num3;
					switch (num)
					{
					case 2:
						cUnit2 = cUnit3;
						num3 = 1;
						goto IL_0061;
					case 0:
						cUnit2 = cUnit3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cUnit.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cUnit = cUnit2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cUnit3 = this;
						num = 2;
					}
					else
					{
						cUnit3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Character.CStoryItem CStoryItem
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
						return (global::Cfg.Character.CStoryItem)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CUnit cUnit3 = default;
				CUnit cUnit = default;
				int num2 = default;
				while (true)
				{
					CUnit cUnit2;
					int num3;
					switch (num)
					{
					case 3:
						cUnit2 = cUnit3;
						num3 = 5;
						goto IL_005b;
					case 0:
						cUnit2 = cUnit3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cUnit.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cUnit = cUnit2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cUnit3 = this;
						num = 3;
					}
					else
					{
						cUnit3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Player.CPlayer CPlayer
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
						return (global::Cfg.Player.CPlayer)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CUnit cUnit3 = default;
				CUnit cUnit = default;
				int num2 = default;
				while (true)
				{
					CUnit cUnit2;
					int num3;
					switch (num)
					{
					case 0:
						cUnit2 = cUnit3;
						num3 = 7;
						goto IL_005b;
					case 2:
						cUnit2 = cUnit3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cUnit.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cUnit = cUnit2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cUnit3 = this;
						num = 0;
					}
					else
					{
						cUnit3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Item.Item Item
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
						return (global::Cfg.Item.Item)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CUnit cUnit3 = default;
				CUnit cUnit = default;
				int num2 = default;
				while (true)
				{
					CUnit cUnit2;
					int num3;
					switch (num)
					{
					case 2:
						cUnit2 = cUnit3;
						num3 = 6;
						goto IL_005b;
					case 3:
						cUnit2 = cUnit3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							cUnit.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cUnit = cUnit2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cUnit3 = this;
						num = 2;
					}
					else
					{
						cUnit3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CUnit()
		{
		}

		[DebuggerNonUserCode]
		public CUnit(CUnit other)
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Cfg.Unit.CUnit)(this)).CStoryItem = (Cfg.Character.CStoryItem)(((Cfg.Character.CStoryItem)(((Cfg.Unit.CUnit)(other)).CStoryItem)).Clone());
					goto IL_01b3;
				case 6:
					((Cfg.Unit.CUnit)(this)).CPuppet = (Cfg.Character.CPuppet)(((Cfg.Character.CPuppet)(((Cfg.Unit.CUnit)(other)).CPuppet)).Clone());
					goto IL_01b3;
				case 2:
					((Cfg.Unit.CUnit)(this)).Item = (Cfg.Item.Item)(((Cfg.Item.Item)(((Cfg.Unit.CUnit)(other)).Item)).Clone());
					goto IL_01b3;
				case 4:
					((Cfg.Unit.CUnit)(this)).CCharacter = (Cfg.Character.CCharacter)(((Cfg.Character.CCharacter)(((Cfg.Unit.CUnit)(other)).CCharacter)).Clone());
					goto IL_01b3;
				case 0:
					((Cfg.Unit.CUnit)(this)).CNpcCharacter = (Cfg.Character.CNpcCharacter)(((Cfg.Character.CNpcCharacter)(((Cfg.Unit.CUnit)(other)).CNpcCharacter)).Clone());
					goto IL_01b3;
				case 1:
					((Cfg.Unit.CUnit)(this)).CPlayer = (Cfg.Player.CPlayer)(((Cfg.Player.CPlayer)(((Cfg.Unit.CUnit)(other)).CPlayer)).Clone());
					goto IL_01b3;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Unit.CUnit)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 0:
						num = 4;
						goto end_IL_0007;
					case 5:
						num = 2;
						goto end_IL_0007;
					case 4:
						num = 5;
						goto end_IL_0007;
					case 6:
						num = 1;
						goto end_IL_0007;
					case 3:
						num = 6;
						goto end_IL_0007;
					case 2:
						num = 3;
						goto end_IL_0007;
					case 1:
						num = 0;
						goto end_IL_0007;
					}
					goto IL_01b3;
				}
				case 3:
					((Cfg.Unit.CUnit)(this)).CBattleItem = (Cfg.Character.CBattleItem)(((Cfg.Character.CBattleItem)(((Cfg.Unit.CUnit)(other)).CBattleItem)).Clone());
					goto IL_01b3;
				case 7:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01b3:
					num = 7;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CUnit Clone()
		{
			return new CUnit(this);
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
			return ((Cfg.Unit.CUnit)(this)).Equals((Cfg.Unit.CUnit)(other as CUnit));
		}

		[DebuggerNonUserCode]
		public bool Equals(CUnit other)
		{
			int num = ((other != null) ? 16 : 11);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 17:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 12:
					num = (object.Equals(((Cfg.Unit.CUnit)(this)).CBattleItem, ((Cfg.Unit.CUnit)(other)).CBattleItem) ? 6 : 7);
					break;
				case 16:
					num = ((other == this) ? 3 : 5);
					break;
				case 0:
					num = ((!object.Equals(((Cfg.Unit.CUnit)(this)).CPlayer, ((Cfg.Unit.CUnit)(other)).CPlayer)) ? 17 : 19);
					break;
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 13:
					num = ((!object.Equals(((Cfg.Unit.CUnit)(this)).CCharacter, ((Cfg.Unit.CUnit)(other)).CCharacter)) ? 8 : 14);
					break;
				case 10:
					num = ((((Cfg.Unit.CUnit)(this)).ValueCase != ((Cfg.Unit.CUnit)(other)).ValueCase) ? 4 : 1);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((Cfg.Unit.CUnit)(this)).CNpcCharacter, ((Cfg.Unit.CUnit)(other)).CNpcCharacter) ? 12 : 15);
					break;
				case 9:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 19:
					num = (object.Equals(((Cfg.Unit.CUnit)(this)).Item, ((Cfg.Unit.CUnit)(other)).Item) ? 10 : 9);
					break;
				case 14:
					num = ((!object.Equals(((Cfg.Unit.CUnit)(this)).CStoryItem, ((Cfg.Unit.CUnit)(other)).CStoryItem)) ? 2 : 0);
					break;
				case 6:
					num = (object.Equals(((Cfg.Unit.CUnit)(this)).CPuppet, ((Cfg.Unit.CUnit)(other)).CPuppet) ? 13 : 18);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 13:
					num2 ^= ((Cfg.Unit.CUnit)(this)).CCharacter.GetHashCode();
					goto IL_014e;
				case 15:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 11;
						continue;
					}
					goto IL_01c9;
				case 11:
					num2 ^= ((Cfg.Unit.CUnit)(this)).CPlayer.GetHashCode();
					goto IL_01c9;
				case 9:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						continue;
					}
					goto IL_014e;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Unit.CUnit)(this)).CNpcCharacter.GetHashCode()));
					goto IL_01df;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Unit.CUnit)(this)).CStoryItem.GetHashCode()));
					goto IL_0082;
				case 10:
					num2 ^= ((Cfg.Unit.CUnit)(this)).CBattleItem.GetHashCode();
					goto IL_0220;
				case 1:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 10;
						continue;
					}
					goto IL_0220;
				case 4:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 14;
						continue;
					}
					goto IL_01ab;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 5;
						continue;
					}
					goto IL_0261;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Unit.CUnit)(this)).CPuppet.GetHashCode()));
					goto IL_0261;
				case 14:
					num2 = ExprUtility.Xor((num2), (((Cfg.Unit.CUnit)(this)).Item.GetHashCode()));
					goto IL_01ab;
				case 8:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 7;
						continue;
					}
					goto IL_0082;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 3;
							continue;
						}
						goto IL_01df;
					}
					IL_0261:
					num = 9;
					continue;
					IL_01c9:
					num = 4;
					continue;
					IL_01ab:
					num = 0;
					continue;
					IL_0220:
					num = 2;
					continue;
					IL_0082:
					num = 15;
					continue;
					IL_01df:
					num = 1;
					continue;
					IL_014e:
					num = 8;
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
						goto __obf_state_38_default;
			__obf_state_38_8:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_38_6;
				}
				goto IL_00cb;
			__obf_state_38_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_38_12:
				if (_unknownFields != null)
				{
					goto __obf_state_38_10;
				}
				return;
			__obf_state_38_15:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_38_13;
				}
				goto IL_01d7;
			__obf_state_38_9:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_38_5;
				}
				goto IL_026e;
			__obf_state_38_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Unit.CUnit)(this)).CStoryItem));
				goto IL_02e1;
			__obf_state_38_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Unit.CUnit)(this)).Item));
				goto IL_01d7;
			__obf_state_38_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Unit.CUnit)(this)).CPlayer));
				goto IL_00cb;
			__obf_state_38_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_38_3;
				}
				goto IL_01a2;
			__obf_state_38_7:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_38_14;
				}
				goto IL_01e2;
			__obf_state_38_2:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_38_11;
				}
				goto IL_02ec;
			__obf_state_38_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Unit.CUnit)(this)).CNpcCharacter));
				goto IL_02ec;
			__obf_state_38_0:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_38_1;
				}
				goto IL_02e1;
			__obf_state_38_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Unit.CUnit)(this)).CPuppet));
				goto IL_01e2;
			__obf_state_38_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Unit.CUnit)(this)).CBattleItem));
				goto IL_026e;
			__obf_state_38_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Unit.CUnit)(this)).CCharacter));
					goto IL_01a2;
				}
			IL_01d7:
				goto __obf_state_38_8;
			IL_02ec:
				goto __obf_state_38_9;
			IL_01e2:
				goto __obf_state_38_0;
			IL_00cb:
				goto __obf_state_38_12;
			IL_01a2:
				goto __obf_state_38_2;
			IL_02e1:
				goto __obf_state_38_15;
			IL_026e:
				goto __obf_state_38_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Unit.CUnit)(this)).CCharacter))));
					goto IL_0285;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 6;
						continue;
					}
					goto IL_00fb;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Unit.CUnit)(this)).CNpcCharacter));
					goto IL_00fb;
				case 10:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Unit.CUnit)(this)).CStoryItem));
					goto IL_0188;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Unit.CUnit)(this)).Item))))));
					goto IL_027a;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Unit.CUnit)(this)).CBattleItem))));
					goto IL_02ba;
				case 7:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 13;
						continue;
					}
					goto IL_02ba;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Unit.CUnit)(this)).CPuppet));
					goto IL_030d;
				case 1:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						continue;
					}
					goto IL_030d;
				case 3:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 2;
						continue;
					}
					goto IL_0188;
				case 4:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 14;
						continue;
					}
					goto IL_00e0;
				case 15:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 11;
						continue;
					}
					goto IL_0285;
				case 9:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 0;
						continue;
					}
					goto IL_027a;
				case 14:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Unit.CUnit)(this)).CPlayer))));
						goto IL_00e0;
					}
					IL_00e0:
					num = 9;
					continue;
					IL_0285:
					num = 3;
					continue;
					IL_030d:
					num = 15;
					continue;
					IL_00fb:
					num = 7;
					continue;
					IL_02ba:
					num = 1;
					continue;
					IL_027a:
					num = 10;
					continue;
					IL_0188:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CUnit other)
		{
			if (other == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 19:
					if (((Cfg.Unit.CUnit)(this)).CPuppet == null)
					{
						num = 21;
						break;
					}
					goto IL_03a4;
				case 22:
					((Cfg.Unit.CUnit)(this)).CStoryItem = (Cfg.Character.CStoryItem)(new global::Cfg.Character.CStoryItem());
					goto IL_00e1;
				case 6:
					((Cfg.Character.CStoryItem)(((Cfg.Unit.CUnit)(this)).CStoryItem)).MergeFrom((Cfg.Character.CStoryItem)(((Cfg.Unit.CUnit)(other)).CStoryItem));
					goto IL_017c;
				case 15:
					((Cfg.Character.CPuppet)(((Cfg.Unit.CUnit)(this)).CPuppet)).MergeFrom((Cfg.Character.CPuppet)(((Cfg.Unit.CUnit)(other)).CPuppet));
					goto IL_017c;
				case 1:
					((Cfg.Unit.CUnit)(this)).CBattleItem = (Cfg.Character.CBattleItem)(new global::Cfg.Character.CBattleItem());
					goto IL_0308;
				case 10:
					((Cfg.Player.CPlayer)(((Cfg.Unit.CUnit)(this)).CPlayer)).MergeFrom((Cfg.Player.CPlayer)(((Cfg.Unit.CUnit)(other)).CPlayer));
					goto IL_017c;
				case 18:
					((Cfg.Unit.CUnit)(this)).CCharacter = (Cfg.Character.CCharacter)(new global::Cfg.Character.CCharacter());
					goto IL_0166;
				case 9:
					if (((Cfg.Unit.CUnit)(this)).CCharacter == null)
					{
						num = 18;
						break;
					}
					goto IL_0166;
				case 12:
					((Cfg.Character.CCharacter)(((Cfg.Unit.CUnit)(this)).CCharacter)).MergeFrom((Cfg.Character.CCharacter)(((Cfg.Unit.CUnit)(other)).CCharacter));
					goto IL_017c;
				case 2:
					((Cfg.Character.CNpcCharacter)(((Cfg.Unit.CUnit)(this)).CNpcCharacter)).MergeFrom((Cfg.Character.CNpcCharacter)(((Cfg.Unit.CUnit)(other)).CNpcCharacter));
					goto IL_017c;
				case 5:
					if (((Cfg.Unit.CUnit)(this)).CStoryItem == null)
					{
						num = 22;
						break;
					}
					goto IL_00e1;
				case 7:
					if (((Cfg.Unit.CUnit)(this)).CBattleItem == null)
					{
						num = 1;
						break;
					}
					goto IL_0308;
				case 4:
					((Cfg.Unit.CUnit)(this)).CNpcCharacter = (Cfg.Character.CNpcCharacter)(new global::Cfg.Character.CNpcCharacter());
					goto IL_0230;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Unit.CUnit)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 1:
						num = 17;
						goto end_IL_000c;
					case 4:
						num = 5;
						goto end_IL_000c;
					case 0:
						num = 9;
						goto end_IL_000c;
					case 2:
						num = 7;
						goto end_IL_000c;
					case 3:
						num = 19;
						goto end_IL_000c;
					case 6:
						num = 13;
						goto end_IL_000c;
					case 5:
						num = 16;
						goto end_IL_000c;
					}
					goto IL_017c;
				}
				case 16:
					if (((Cfg.Unit.CUnit)(this)).Item == null)
					{
						num = 20;
						break;
					}
					goto IL_034d;
				case 8:
					((Cfg.Item.Item)(((Cfg.Unit.CUnit)(this)).Item)).MergeFrom((Cfg.Item.Item)(((Cfg.Unit.CUnit)(other)).Item));
					goto IL_017c;
				case 13:
					if (((Cfg.Unit.CUnit)(this)).CPlayer == null)
					{
						num = 3;
						break;
					}
					goto IL_023b;
				case 11:
					((Cfg.Character.CBattleItem)(((Cfg.Unit.CUnit)(this)).CBattleItem)).MergeFrom((Cfg.Character.CBattleItem)(((Cfg.Unit.CUnit)(other)).CBattleItem));
					goto IL_017c;
				case 21:
					((Cfg.Unit.CUnit)(this)).CPuppet = (Cfg.Character.CPuppet)(new global::Cfg.Character.CPuppet());
					goto IL_03a4;
				case 20:
					((Cfg.Unit.CUnit)(this)).Item = (Cfg.Item.Item)(new global::Cfg.Item.Item());
					goto IL_034d;
				case 17:
					if (((Cfg.Unit.CUnit)(this)).CNpcCharacter == null)
					{
						num = 4;
						break;
					}
					goto IL_0230;
				case 3:
					((Cfg.Unit.CUnit)(this)).CPlayer = (Cfg.Player.CPlayer)(new global::Cfg.Player.CPlayer());
					goto IL_023b;
				case 14:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_017c:
					num = 14;
					break;
					IL_023b:
					num = 10;
					break;
					IL_034d:
					num = 8;
					break;
					IL_0230:
					num = 2;
					break;
					IL_00e1:
					num = 6;
					break;
					IL_03a4:
					num = 15;
					break;
					IL_0166:
					num = 12;
					break;
					IL_0308:
					num = 11;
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
			global::Cfg.Character.CCharacter cCharacter = default;
			global::Cfg.Character.CBattleItem cBattleItem = default;
			uint num2 = default;
			global::Cfg.Player.CPlayer cPlayer = default;
			global::Cfg.Character.CNpcCharacter cNpcCharacter = default;
			global::Cfg.Character.CStoryItem cStoryItem = default;
			global::Cfg.Character.CPuppet cPuppet = default;
			global::Cfg.Item.Item item = default;
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 31:
						((Cfg.Character.CCharacter)(cCharacter)).MergeFrom((Cfg.Character.CCharacter)(((Cfg.Unit.CUnit)(this)).CCharacter));
						goto IL_0155;
					case 22:
						cBattleItem = new global::Cfg.Character.CBattleItem();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 19;
							continue;
						}
						goto IL_04c9;
					case 17:
						num = ((num2 != (uint)(50)) ? 11 : 6);
						continue;
					case 30:
						cPlayer = new global::Cfg.Player.CPlayer();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 13;
							continue;
						}
						goto IL_046f;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cNpcCharacter));
						((Cfg.Unit.CUnit)(this)).CNpcCharacter = (Cfg.Character.CNpcCharacter)(cNpcCharacter);
						break;
					case 23:
						num = ((num2 == (uint)34) ? 28 : 16);
						continue;
					case 20:
						num = ((num2 != (uint)18) ? 29 : 24);
						continue;
					case 11:
						if (num2 != (uint)(58))
						{
							goto IL_00b5;
						}
						num = 30;
						continue;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cStoryItem));
						((Cfg.Unit.CUnit)(this)).CStoryItem = (Cfg.Character.CStoryItem)(cStoryItem);
						break;
					case 19:
						((Cfg.Character.CBattleItem)(cBattleItem)).MergeFrom((Cfg.Character.CBattleItem)(((Cfg.Unit.CUnit)(this)).CBattleItem));
						goto IL_04c9;
					case 27:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cBattleItem));
						((Cfg.Unit.CUnit)(this)).CBattleItem = (Cfg.Character.CBattleItem)(cBattleItem);
						break;
					case 13:
						((Cfg.Player.CPlayer)(cPlayer)).MergeFrom((Cfg.Player.CPlayer)(((Cfg.Unit.CUnit)(this)).CPlayer));
						goto IL_046f;
					case 28:
						cPuppet = new global::Cfg.Character.CPuppet();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 7;
							continue;
						}
						goto IL_04d5;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 25:
						num = ((num2 == (uint)(10)) ? 14 : 20);
						continue;
					case 3:
						num = ((num2 <= (uint)(42)) ? 23 : 17);
						continue;
					case 2:
						cStoryItem = new global::Cfg.Character.CStoryItem();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 0;
							continue;
						}
						goto IL_00c1;
					case 21:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cPuppet));
						((Cfg.Unit.CUnit)(this)).CPuppet = (Cfg.Character.CPuppet)(cPuppet);
						break;
					case 29:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							goto IL_00b5;
						}
						num = 22;
						continue;
					case 6:
						item = new global::Cfg.Item.Item();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 26;
							continue;
						}
						goto IL_054b;
					case 24:
						cNpcCharacter = new global::Cfg.Character.CNpcCharacter();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 15;
							continue;
						}
						goto IL_03c4;
					case 15:
						((Cfg.Character.CNpcCharacter)(cNpcCharacter)).MergeFrom((Cfg.Character.CNpcCharacter)(((Cfg.Unit.CUnit)(this)).CNpcCharacter));
						goto IL_03c4;
					case 14:
						cCharacter = new global::Cfg.Character.CCharacter();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 31;
							continue;
						}
						goto IL_0155;
					default:
						num = ((num2 > (uint)(26)) ? 3 : 25);
						continue;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cPlayer));
						((Cfg.Unit.CUnit)(this)).CPlayer = (Cfg.Player.CPlayer)(cPlayer);
						break;
					case 0:
						((Cfg.Character.CStoryItem)(cStoryItem)).MergeFrom((Cfg.Character.CStoryItem)(((Cfg.Unit.CUnit)(this)).CStoryItem));
						goto IL_00c1;
					case 26:
						((Cfg.Item.Item)(item)).MergeFrom((Cfg.Item.Item)(((Cfg.Unit.CUnit)(this)).Item));
						goto IL_054b;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cCharacter));
						((Cfg.Unit.CUnit)(this)).CCharacter = (Cfg.Character.CCharacter)(cCharacter);
						break;
					case 7:
						((Cfg.Character.CPuppet)(cPuppet)).MergeFrom((Cfg.Character.CPuppet)(((Cfg.Unit.CUnit)(this)).CPuppet));
						goto IL_04d5;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 16:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_00b5;
						}
						num = 2;
						continue;
					case 9:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(item));
							((Cfg.Unit.CUnit)(this)).Item = (Cfg.Item.Item)(item);
							break;
						}
						IL_00b5:
						num = 12;
						continue;
						IL_046f:
						num = 4;
						continue;
						IL_03c4:
						num = 18;
						continue;
						IL_054b:
						num = 9;
						continue;
						IL_04c9:
						num = 27;
						continue;
						IL_00c1:
						num = 8;
						continue;
						IL_0155:
						num = 5;
						continue;
						IL_04d5:
						num = 21;
						continue;
					}
					break;
				}
			}
		}
	}
}
