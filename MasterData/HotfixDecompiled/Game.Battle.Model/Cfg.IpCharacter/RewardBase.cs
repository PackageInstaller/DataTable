namespace Cfg.IpCharacter
{
	public sealed class RewardBase : IMessage<RewardBase>, IMessage, IEquatable<RewardBase>, IDeepCloneable<RewardBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			VtypeSkill = 3,
			CaptainStatus = 1,
			CharacterModelItem = 4,
			CharacterExclusiveStatus = 2
		}

		private static readonly MessageParser<RewardBase> _parser = new MessageParser<RewardBase>(() => new RewardBase());

		private UnknownFieldSet _unknownFields;

		public const int VtypeSkillFieldNumber = 3;

		public const int CaptainStatusFieldNumber = 1;

		public const int CharacterModelItemFieldNumber = 4;

		public const int CharacterExclusiveStatusFieldNumber = 2;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<RewardBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.RewardBase.Descriptor;

		[DebuggerNonUserCode]
		public VtypeSkill VtypeSkill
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
						return (VtypeSkill)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 3:
						rewardBase2 = rewardBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						rewardBase2 = rewardBase3;
						num3 = 3;
						goto IL_0064;
					case 0:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 1;
					}
					else
					{
						rewardBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CaptainStatus CaptainStatus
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
						return (CaptainStatus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 3:
						rewardBase2 = rewardBase3;
						num3 = 1;
						goto IL_0061;
					case 1:
						rewardBase2 = rewardBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 3;
					}
					else
					{
						rewardBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterModelItem CharacterModelItem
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
						return (CharacterModelItem)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 1:
						rewardBase2 = rewardBase3;
						num3 = ExprUtility.Add((2018297415), (-2018297411));
						goto IL_006a;
					case 3:
						rewardBase2 = rewardBase3;
						num3 = 0;
						goto IL_006a;
					case 0:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 1;
					}
					else
					{
						rewardBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterExclusiveStatus CharacterExclusiveStatus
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
						return (CharacterExclusiveStatus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				RewardBase rewardBase3 = default;
				RewardBase rewardBase = default;
				int num2 = default;
				while (true)
				{
					RewardBase rewardBase2;
					int num3;
					switch (num)
					{
					case 2:
						rewardBase2 = rewardBase3;
						num3 = 2;
						goto IL_005b;
					case 3:
						rewardBase2 = rewardBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							rewardBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						rewardBase = rewardBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						rewardBase3 = this;
						num = 2;
					}
					else
					{
						rewardBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public RewardBase()
		{
		}

		[DebuggerNonUserCode]
		public RewardBase(RewardBase other)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus = (Cfg.IpCharacter.CaptainStatus)(((Cfg.IpCharacter.CaptainStatus)(((Cfg.IpCharacter.RewardBase)(other)).CaptainStatus)).Clone());
					goto IL_00f6;
				case 4:
					((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus = (Cfg.IpCharacter.CharacterExclusiveStatus)(((Cfg.IpCharacter.CharacterExclusiveStatus)(((Cfg.IpCharacter.RewardBase)(other)).CharacterExclusiveStatus)).Clone());
					goto IL_00f6;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.IpCharacter.RewardBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.CaptainStatus:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.CharacterExclusiveStatus:
						num = 1;
						goto end_IL_0007;
					case ValueOneofCase.None:
						num = 0;
						goto end_IL_0007;
					case ValueOneofCase.VtypeSkill:
						num = 3;
						goto end_IL_0007;
					}
					goto IL_00f6;
				}
				case 3:
					((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem = (Cfg.IpCharacter.CharacterModelItem)(((Cfg.IpCharacter.CharacterModelItem)(((Cfg.IpCharacter.RewardBase)(other)).CharacterModelItem)).Clone());
					goto IL_00f6;
				case 1:
					((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill = (Cfg.IpCharacter.VtypeSkill)(((Cfg.IpCharacter.VtypeSkill)(((Cfg.IpCharacter.RewardBase)(other)).VtypeSkill)).Clone());
					goto IL_00f6;
				case 2:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00f6:
					num = 2;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public RewardBase Clone()
		{
			return new RewardBase(this);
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
			return ((Cfg.IpCharacter.RewardBase)(this)).Equals((Cfg.IpCharacter.RewardBase)(other as RewardBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(RewardBase other)
		{
			int num = ((other != null) ? 2 : 10);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 9 : 4);
					break;
				case 1:
					num = ((!object.Equals(((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus, ((Cfg.IpCharacter.RewardBase)(other)).CaptainStatus)) ? 12 : 5);
					break;
				case 5:
					num = (object.Equals(((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem, ((Cfg.IpCharacter.RewardBase)(other)).CharacterModelItem) ? 3 : 11);
					break;
				case 13:
					return (byte)(0) != 0;
				case 9:
					num = (object.Equals(((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill, ((Cfg.IpCharacter.RewardBase)(other)).VtypeSkill) ? 1 : 13);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!object.Equals(((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus, ((Cfg.IpCharacter.RewardBase)(other)).CharacterExclusiveStatus)) ? 6 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.IpCharacter.RewardBase)(this)).ValueCase != ((Cfg.IpCharacter.RewardBase)(other)).ValueCase) ? 8 : 7);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem.GetHashCode()));
					goto IL_0104;
				case 9:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 3;
						continue;
					}
					goto IL_0104;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 5;
						continue;
					}
					goto IL_00a7;
				case 8:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 1;
						continue;
					}
					goto IL_0046;
				case 6:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 4;
						continue;
					}
					goto IL_006f;
				case 5:
					num2 ^= ((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill.GetHashCode();
					goto IL_00a7;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus.GetHashCode()));
					goto IL_0046;
				case 4:
					{
						num2 ^= ((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus.GetHashCode();
						goto IL_006f;
					}
					IL_00a7:
					num = 6;
					continue;
					IL_006f:
					num = 9;
					continue;
					IL_0104:
					num = 8;
					continue;
					IL_0046:
					num = 2;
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
						goto __obf_state_823_default;
			__obf_state_823_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem));
				goto IL_00f9;
			__obf_state_823_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus));
				goto IL_0153;
			__obf_state_823_7:
				if (_unknownFields != null)
				{
					goto __obf_state_823_2;
				}
				return;
			__obf_state_823_4:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_823_0;
				}
				goto IL_0064;
			__obf_state_823_3:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_823_1;
				}
				goto IL_00f9;
			__obf_state_823_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill));
				goto IL_00c5;
			__obf_state_823_9:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_823_5;
				}
				goto IL_00c5;
			__obf_state_823_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_823_6;
				}
				goto IL_0153;
			__obf_state_823_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus));
				goto IL_0064;
			__obf_state_823_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00f9:
				goto __obf_state_823_7;
			IL_00c5:
				goto __obf_state_823_3;
			IL_0153:
				goto __obf_state_823_4;
			IL_0064:
				goto __obf_state_823_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 5;
						continue;
					}
					goto IL_008f;
				case 7:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						continue;
					}
					goto IL_0036;
				case 4:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 0:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 6;
						continue;
					}
					goto IL_0147;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill))));
					goto IL_008f;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus))));
					goto IL_0061;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem));
					goto IL_0036;
				case 6:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus))));
						goto IL_0147;
					}
					IL_008f:
					num = 0;
					continue;
					IL_0036:
					num = 4;
					continue;
					IL_0147:
					num = 7;
					continue;
					IL_0061:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RewardBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 13:
					((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus = (Cfg.IpCharacter.CaptainStatus)(new CaptainStatus());
					goto IL_015a;
				case 0:
					((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus = (Cfg.IpCharacter.CharacterExclusiveStatus)(new CharacterExclusiveStatus());
					goto IL_0115;
				case 4:
					((Cfg.IpCharacter.CharacterExclusiveStatus)(((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus)).MergeFrom((Cfg.IpCharacter.CharacterExclusiveStatus)(((Cfg.IpCharacter.RewardBase)(other)).CharacterExclusiveStatus));
					goto IL_00cb;
				case 11:
					((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem = (Cfg.IpCharacter.CharacterModelItem)(new CharacterModelItem());
					goto IL_009e;
				case 12:
					((Cfg.IpCharacter.VtypeSkill)(((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill)).MergeFrom((Cfg.IpCharacter.VtypeSkill)(((Cfg.IpCharacter.RewardBase)(other)).VtypeSkill));
					goto IL_00cb;
				case 1:
					if (((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem == null)
					{
						num = 11;
						break;
					}
					goto IL_009e;
				case 3:
					((Cfg.IpCharacter.CharacterModelItem)(((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem)).MergeFrom((Cfg.IpCharacter.CharacterModelItem)(((Cfg.IpCharacter.RewardBase)(other)).CharacterModelItem));
					goto IL_00cb;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.IpCharacter.RewardBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.VtypeSkill:
						num = 1;
						goto end_IL_000c;
					case ValueOneofCase.CaptainStatus:
						num = 9;
						goto end_IL_000c;
					case ValueOneofCase.CharacterExclusiveStatus:
						num = 7;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 2;
						goto end_IL_000c;
					}
					goto IL_00cb;
				}
				case 8:
					((Cfg.IpCharacter.CaptainStatus)(((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus)).MergeFrom((Cfg.IpCharacter.CaptainStatus)(((Cfg.IpCharacter.RewardBase)(other)).CaptainStatus));
					goto IL_00cb;
				case 6:
					((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill = (Cfg.IpCharacter.VtypeSkill)(new VtypeSkill());
					goto IL_0093;
				case 2:
					if (((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus == null)
					{
						num = 13;
						break;
					}
					goto IL_015a;
				case 9:
					if (((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus == null)
					{
						num = 0;
						break;
					}
					goto IL_0115;
				case 7:
					if (((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill == null)
					{
						num = 6;
						break;
					}
					goto IL_0093;
				case 10:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0115:
					num = 4;
					break;
					IL_0093:
					num = 12;
					break;
					IL_015a:
					num = 8;
					break;
					IL_009e:
					num = 3;
					break;
					IL_00cb:
					num = 10;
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
			CharacterModelItem characterModelItem = default;
			CaptainStatus captainStatus = default;
			uint num2 = default;
			VtypeSkill vtypeSkill = default;
			CharacterExclusiveStatus characterExclusiveStatus = default;
			while (true)
			{
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 5:
						((Cfg.IpCharacter.CharacterModelItem)(characterModelItem)).MergeFrom((Cfg.IpCharacter.CharacterModelItem)(((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem));
						goto IL_00df;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterModelItem));
						((Cfg.IpCharacter.RewardBase)(this)).CharacterModelItem = (Cfg.IpCharacter.CharacterModelItem)(characterModelItem);
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(captainStatus));
						((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus = (Cfg.IpCharacter.CaptainStatus)(captainStatus);
						break;
					default:
						num = ((num2 > (uint)18) ? 0 : 2);
						continue;
					case 14:
						((Cfg.IpCharacter.CaptainStatus)(captainStatus)).MergeFrom((Cfg.IpCharacter.CaptainStatus)(((Cfg.IpCharacter.RewardBase)(this)).CaptainStatus));
						goto IL_01f6;
					case 2:
						num = ((num2 != (uint)(10)) ? 17 : 4);
						continue;
					case 17:
						if (num2 != (uint)18)
						{
							goto IL_0076;
						}
						num = 3;
						continue;
					case 10:
						characterModelItem = new CharacterModelItem();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 5;
							continue;
						}
						goto IL_00df;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(vtypeSkill));
						((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill = (Cfg.IpCharacter.VtypeSkill)(vtypeSkill);
						break;
					case 11:
						((Cfg.IpCharacter.CharacterExclusiveStatus)(characterExclusiveStatus)).MergeFrom((Cfg.IpCharacter.CharacterExclusiveStatus)(((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus));
						goto IL_0184;
					case 3:
						characterExclusiveStatus = new CharacterExclusiveStatus();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 11;
							continue;
						}
						goto IL_0184;
					case 9:
						((Cfg.IpCharacter.VtypeSkill)(vtypeSkill)).MergeFrom((Cfg.IpCharacter.VtypeSkill)(((Cfg.IpCharacter.RewardBase)(this)).VtypeSkill));
						goto IL_0064;
					case 4:
						captainStatus = new CaptainStatus();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 14;
							continue;
						}
						goto IL_01f6;
					case 7:
						if (num2 == (uint)34)
						{
							num = 10;
							continue;
						}
						goto IL_0076;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterExclusiveStatus));
						((Cfg.IpCharacter.RewardBase)(this)).CharacterExclusiveStatus = (Cfg.IpCharacter.CharacterExclusiveStatus)(characterExclusiveStatus);
						break;
					case 1:
						vtypeSkill = new VtypeSkill();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 9;
							continue;
						}
						goto IL_0064;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 15;
							continue;
						}
						return;
					case 0:
						{
							num = ((num2 == (uint)(26)) ? 1 : 7);
							continue;
						}
						IL_01f6:
						num = 8;
						continue;
						IL_0064:
						num = 18;
						continue;
						IL_0184:
						num = 6;
						continue;
						IL_00df:
						num = 16;
						continue;
						IL_0076:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
