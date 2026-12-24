namespace Cfg.Character
{
	public sealed class CBaseCharacter : IMessage<CBaseCharacter>, IMessage, IEquatable<CBaseCharacter>, IDeepCloneable<CBaseCharacter>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			CNpcCharacter = 2,
			CBattleItem = 3,
			CPuppet = 4,
			CCharacter = 1
		}

		private static readonly MessageParser<CBaseCharacter> _parser = new MessageParser<CBaseCharacter>(() => new CBaseCharacter());

		private UnknownFieldSet _unknownFields;

		public const int CNpcCharacterFieldNumber = 2;

		public const int CBattleItemFieldNumber = 3;

		public const int CPuppetFieldNumber = 4;

		public const int CCharacterFieldNumber = 1;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CBaseCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Character.CBaseCharacter.Descriptor;

		[DebuggerNonUserCode]
		public CNpcCharacter CNpcCharacter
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
						return (CNpcCharacter)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				CBaseCharacter cBaseCharacter3 = default;
				CBaseCharacter cBaseCharacter = default;
				int num2 = default;
				while (true)
				{
					CBaseCharacter cBaseCharacter2;
					int num3;
					switch (num)
					{
					case 1:
						cBaseCharacter2 = cBaseCharacter3;
						num3 = 2;
						goto IL_005b;
					case 3:
						cBaseCharacter2 = cBaseCharacter3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							cBaseCharacter.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cBaseCharacter = cBaseCharacter2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cBaseCharacter3 = this;
						num = 1;
					}
					else
					{
						cBaseCharacter3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CBattleItem CBattleItem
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
						return (CBattleItem)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				CBaseCharacter cBaseCharacter3 = default;
				CBaseCharacter cBaseCharacter = default;
				int num2 = default;
				while (true)
				{
					CBaseCharacter cBaseCharacter2;
					int num3;
					switch (num)
					{
					case 1:
						cBaseCharacter2 = cBaseCharacter3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cBaseCharacter2 = cBaseCharacter3;
						num3 = 3;
						goto IL_0064;
					case 0:
						{
							cBaseCharacter.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cBaseCharacter = cBaseCharacter2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cBaseCharacter3 = this;
						num = 2;
					}
					else
					{
						cBaseCharacter3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CPuppet CPuppet
		{
			get
			{
				int num = 0;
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
					case 1:
						return (CPuppet)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				CBaseCharacter cBaseCharacter3 = default;
				CBaseCharacter cBaseCharacter = default;
				int num2 = default;
				while (true)
				{
					CBaseCharacter cBaseCharacter2;
					int num3;
					switch (num)
					{
					case 2:
						cBaseCharacter2 = cBaseCharacter3;
						num3 = 4;
						goto IL_006a;
					case 0:
						cBaseCharacter2 = cBaseCharacter3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							cBaseCharacter.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cBaseCharacter = cBaseCharacter2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cBaseCharacter3 = this;
						num = 2;
					}
					else
					{
						cBaseCharacter3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CCharacter CCharacter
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
						return (CCharacter)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				CBaseCharacter cBaseCharacter3 = default;
				CBaseCharacter cBaseCharacter = default;
				int num2 = default;
				while (true)
				{
					CBaseCharacter cBaseCharacter2;
					int num3;
					switch (num)
					{
					case 1:
						cBaseCharacter2 = cBaseCharacter3;
						num3 = 0;
						goto IL_006a;
					case 2:
						cBaseCharacter2 = cBaseCharacter3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_006a;
					case 0:
						{
							cBaseCharacter.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cBaseCharacter = cBaseCharacter2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cBaseCharacter3 = this;
						num = 2;
					}
					else
					{
						cBaseCharacter3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CBaseCharacter()
		{
		}

		[DebuggerNonUserCode]
		public CBaseCharacter(CBaseCharacter other)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter = (Cfg.Character.CNpcCharacter)(((Cfg.Character.CNpcCharacter)(((Cfg.Character.CBaseCharacter)(other)).CNpcCharacter)).Clone());
					goto IL_00f3;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Character.CBaseCharacter)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.None:
						num = 3;
						goto end_IL_0007;
					case ValueOneofCase.CCharacter:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.CBattleItem:
						num = 1;
						goto end_IL_0007;
					case ValueOneofCase.CNpcCharacter:
						num = 2;
						goto end_IL_0007;
					}
					goto IL_00f3;
				}
				case 1:
					((Cfg.Character.CBaseCharacter)(this)).CPuppet = (Cfg.Character.CPuppet)(((Cfg.Character.CPuppet)(((Cfg.Character.CBaseCharacter)(other)).CPuppet)).Clone());
					goto IL_00f3;
				case 3:
					((Cfg.Character.CBaseCharacter)(this)).CCharacter = (Cfg.Character.CCharacter)(((Cfg.Character.CCharacter)(((Cfg.Character.CBaseCharacter)(other)).CCharacter)).Clone());
					goto IL_00f3;
				case 2:
					((Cfg.Character.CBaseCharacter)(this)).CBattleItem = (Cfg.Character.CBattleItem)(((Cfg.Character.CBattleItem)(((Cfg.Character.CBaseCharacter)(other)).CBattleItem)).Clone());
					goto IL_00f3;
				case 0:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00f3:
					num = 0;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CBaseCharacter Clone()
		{
			return new CBaseCharacter(this);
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
			return ((Cfg.Character.CBaseCharacter)(this)).Equals((Cfg.Character.CBaseCharacter)(other as CBaseCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBaseCharacter other)
		{
			int num = ((other != null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((Cfg.Character.CBaseCharacter)(this)).CBattleItem, ((Cfg.Character.CBaseCharacter)(other)).CBattleItem)) ? 2 : 12);
					break;
				case 4:
					num = ((other != this) ? 8 : 11);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((!object.Equals(((Cfg.Character.CBaseCharacter)(this)).CCharacter, ((Cfg.Character.CBaseCharacter)(other)).CCharacter)) ? 5 : 7);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((!object.Equals(((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter, ((Cfg.Character.CBaseCharacter)(other)).CNpcCharacter)) ? 10 : 3);
					break;
				case 12:
					num = (object.Equals(((Cfg.Character.CBaseCharacter)(this)).CPuppet, ((Cfg.Character.CBaseCharacter)(other)).CPuppet) ? 0 : 1);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Character.CBaseCharacter)(this)).ValueCase != ((Cfg.Character.CBaseCharacter)(other)).ValueCase) ? 13 : 9);
					break;
				case 11:
					return (byte)(1) != 0;
				case 9:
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
				case 0:
					num2 ^= ((Cfg.Character.CBaseCharacter)(this)).CPuppet.GetHashCode();
					goto IL_010b;
				case 6:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 9:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 0;
						continue;
					}
					goto IL_010b;
				case 7:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 3;
						continue;
					}
					goto IL_012b;
				case 3:
					num2 ^= ((Cfg.Character.CBaseCharacter)(this)).CBattleItem.GetHashCode();
					goto IL_012b;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter.GetHashCode()));
					goto IL_0136;
				case 2:
					num2 ^= ((Cfg.Character.CBaseCharacter)(this)).CCharacter.GetHashCode();
					goto IL_00be;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 5;
						continue;
					}
					goto IL_0136;
				case 4:
					{
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 2;
							continue;
						}
						goto IL_00be;
					}
					IL_00be:
					num = 6;
					continue;
					IL_0136:
					num = 7;
					continue;
					IL_010b:
					num = 4;
					continue;
					IL_012b:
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
						goto __obf_state_1378_default;
			__obf_state_1378_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Character.CBaseCharacter)(this)).CCharacter));
				goto IL_0164;
			__obf_state_1378_7:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_1378_3;
				}
				goto IL_017a;
			__obf_state_1378_2:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_1378_6;
				}
				goto IL_0072;
			__obf_state_1378_0:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_1378_5;
				}
				goto IL_008f;
			__obf_state_1378_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_1378_8;
				}
				goto IL_0164;
			__obf_state_1378_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1378_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter));
				goto IL_017a;
			__obf_state_1378_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Character.CBaseCharacter)(this)).CBattleItem));
				goto IL_008f;
			__obf_state_1378_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Character.CBaseCharacter)(this)).CPuppet));
				goto IL_0072;
			__obf_state_1378_9:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1378_4;
					}
					return;
				}
			IL_0164:
				goto __obf_state_1378_7;
			IL_017a:
				goto __obf_state_1378_0;
			IL_008f:
				goto __obf_state_1378_2;
			IL_0072:
				goto __obf_state_1378_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Character.CBaseCharacter)(this)).CCharacter))));
					goto IL_0101;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 2;
						continue;
					}
					goto IL_0169;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Character.CBaseCharacter)(this)).CPuppet));
					goto IL_017f;
				case 0:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 3;
						continue;
					}
					goto IL_015e;
				case 8:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Character.CBaseCharacter)(this)).CBattleItem))));
					goto IL_015e;
				case 4:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 5;
						continue;
					}
					goto IL_017f;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter));
					goto IL_0169;
				case 9:
					{
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 1;
							continue;
						}
						goto IL_0101;
					}
					IL_0101:
					num = 8;
					continue;
					IL_0169:
					num = 0;
					continue;
					IL_015e:
					num = 4;
					continue;
					IL_017f:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBaseCharacter other)
		{
			if (other == null)
			{
				return;
			}
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((Cfg.Character.CBaseCharacter)(this)).CCharacter == null)
					{
						num = 5;
						break;
					}
					goto IL_01ea;
				case 5:
					((Cfg.Character.CBaseCharacter)(this)).CCharacter = (Cfg.Character.CCharacter)(new CCharacter());
					goto IL_01ea;
				case 13:
					((Cfg.Character.CPuppet)(((Cfg.Character.CBaseCharacter)(this)).CPuppet)).MergeFrom((Cfg.Character.CPuppet)(((Cfg.Character.CBaseCharacter)(other)).CPuppet));
					goto IL_00a0;
				case 12:
					if (((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter == null)
					{
						num = 3;
						break;
					}
					goto IL_0121;
				case 3:
					((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter = (Cfg.Character.CNpcCharacter)(new CNpcCharacter());
					goto IL_0121;
				case 9:
					((Cfg.Character.CBaseCharacter)(this)).CBattleItem = (Cfg.Character.CBattleItem)(new CBattleItem());
					goto IL_0142;
				case 10:
					((Cfg.Character.CBaseCharacter)(this)).CPuppet = (Cfg.Character.CPuppet)(new CPuppet());
					goto IL_00b6;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Character.CBaseCharacter)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.None:
						num = 8;
						goto end_IL_0009;
					case ValueOneofCase.CCharacter:
						num = 12;
						goto end_IL_0009;
					case ValueOneofCase.CNpcCharacter:
						num = 2;
						goto end_IL_0009;
					case ValueOneofCase.CBattleItem:
						num = 1;
						goto end_IL_0009;
					}
					goto IL_00a0;
				}
				case 1:
					if (((Cfg.Character.CBaseCharacter)(this)).CPuppet == null)
					{
						num = 10;
						break;
					}
					goto IL_00b6;
				case 7:
					((Cfg.Character.CNpcCharacter)(((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter)).MergeFrom((Cfg.Character.CNpcCharacter)(((Cfg.Character.CBaseCharacter)(other)).CNpcCharacter));
					goto IL_00a0;
				case 4:
					((Cfg.Character.CCharacter)(((Cfg.Character.CBaseCharacter)(this)).CCharacter)).MergeFrom((Cfg.Character.CCharacter)(((Cfg.Character.CBaseCharacter)(other)).CCharacter));
					goto IL_00a0;
				case 11:
					((Cfg.Character.CBattleItem)(((Cfg.Character.CBaseCharacter)(this)).CBattleItem)).MergeFrom((Cfg.Character.CBattleItem)(((Cfg.Character.CBaseCharacter)(other)).CBattleItem));
					goto IL_00a0;
				case 2:
					if (((Cfg.Character.CBaseCharacter)(this)).CBattleItem == null)
					{
						num = 9;
						break;
					}
					goto IL_0142;
				case 0:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00b6:
					num = 13;
					break;
					IL_0142:
					num = 11;
					break;
					IL_01ea:
					num = 4;
					break;
					IL_0121:
					num = 7;
					break;
					IL_00a0:
					num = 0;
					break;
					end_IL_0009:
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
			uint num2 = default;
			CCharacter cCharacter = default;
			CNpcCharacter cNpcCharacter = default;
			CBattleItem cBattleItem = default;
			CPuppet cPuppet = default;
			while (true)
			{
				int num = 15;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num2 == (uint)(26)) ? 17 : 6);
						continue;
					case 6:
						if (num2 != (uint)34)
						{
							goto IL_02b5;
						}
						num = 12;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						num = ((num2 == (uint)(10)) ? 7 : 4);
						continue;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 16;
							continue;
						}
						return;
					default:
						num = ((num2 <= (uint)18) ? 10 : 2);
						continue;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cCharacter));
						((Cfg.Character.CBaseCharacter)(this)).CCharacter = (Cfg.Character.CCharacter)(cCharacter);
						break;
					case 18:
						((Cfg.Character.CNpcCharacter)(cNpcCharacter)).MergeFrom((Cfg.Character.CNpcCharacter)(((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter));
						goto IL_01f0;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cBattleItem));
						((Cfg.Character.CBaseCharacter)(this)).CBattleItem = (Cfg.Character.CBattleItem)(cBattleItem);
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cPuppet));
						((Cfg.Character.CBaseCharacter)(this)).CPuppet = (Cfg.Character.CPuppet)(cPuppet);
						break;
					case 11:
						((Cfg.Character.CPuppet)(cPuppet)).MergeFrom((Cfg.Character.CPuppet)(((Cfg.Character.CBaseCharacter)(this)).CPuppet));
						goto IL_008a;
					case 1:
						cNpcCharacter = new CNpcCharacter();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 18;
							continue;
						}
						goto IL_01f0;
					case 17:
						cBattleItem = new CBattleItem();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 8;
							continue;
						}
						goto IL_0279;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cNpcCharacter));
						((Cfg.Character.CBaseCharacter)(this)).CNpcCharacter = (Cfg.Character.CNpcCharacter)(cNpcCharacter);
						break;
					case 12:
						cPuppet = new CPuppet();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 11;
							continue;
						}
						goto IL_008a;
					case 9:
						((Cfg.Character.CCharacter)(cCharacter)).MergeFrom((Cfg.Character.CCharacter)(((Cfg.Character.CBaseCharacter)(this)).CCharacter));
						goto IL_0285;
					case 4:
						if (num2 != (uint)18)
						{
							goto IL_02b5;
						}
						num = 1;
						continue;
					case 8:
						((Cfg.Character.CBattleItem)(cBattleItem)).MergeFrom((Cfg.Character.CBattleItem)(((Cfg.Character.CBaseCharacter)(this)).CBattleItem));
						goto IL_0279;
					case 7:
						{
							cCharacter = new CCharacter();
							if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num = 9;
								continue;
							}
							goto IL_0285;
						}
						IL_0285:
						num = 14;
						continue;
						IL_0279:
						num = 5;
						continue;
						IL_02b5:
						num = 3;
						continue;
						IL_008a:
						num = 0;
						continue;
						IL_01f0:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
