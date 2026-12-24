namespace Cfg.Pvparena
{
	public sealed class CTbTacticCard : IMessage<CTbTacticCard>, IMessage, IEquatable<CTbTacticCard>, IDeepCloneable<CTbTacticCard>, IBufferMessage
	{
		private static readonly MessageParser<CTbTacticCard> _parser = new MessageParser<CTbTacticCard>(() => new CTbTacticCard());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int PicFieldNumber = 2;

		private string pic_ = "";

		public const int TextFieldNumber = 3;

		private string text_ = "";

		public const int RewardFieldNumber = 4;

		private int reward_;

		[DebuggerNonUserCode]
		public static MessageParser<CTbTacticCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CTbTacticCard.Descriptor;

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
		public string Pic
		{
			get
			{
				return pic_;
			}
			set
			{
				pic_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Text
		{
			get
			{
				return text_;
			}
			set
			{
				text_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Reward
		{
			get
			{
				return reward_;
			}
			set
			{
				reward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CTbTacticCard()
		{
		}

		[DebuggerNonUserCode]
		public CTbTacticCard(CTbTacticCard other)
			: this()
		{
			id_ = other.id_;
			pic_ = other.pic_;
			text_ = other.text_;
			reward_ = other.reward_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CTbTacticCard Clone()
		{
			return new CTbTacticCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CTbTacticCard)(this)).Equals((CTbTacticCard)(other as CTbTacticCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(CTbTacticCard other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 0 : 5);
					break;
				case 5:
					num = ((((CTbTacticCard)(this)).Id != ((CTbTacticCard)(other)).Id) ? 10 : 4);
					break;
				case 8:
					num = ((((CTbTacticCard)(this)).Reward == ((CTbTacticCard)(other)).Reward) ? 2 : 9);
					break;
				case 7:
					num = ((((CTbTacticCard)(this)).Text != ((CTbTacticCard)(other)).Text) ? 6 : 8);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 9:
					return (byte)(0) != 0;
				case 4:
					num = ((((CTbTacticCard)(this)).Pic != ((CTbTacticCard)(other)).Pic) ? 11 : 7);
					break;
				case 10:
					return (byte)(0) != 0;
				case 2:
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
				case 2:
					if (((CTbTacticCard)(this)).Text.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0133;
				case 1:
					num2 ^= ((CTbTacticCard)(this)).Reward.GetHashCode();
					goto IL_003e;
				case 5:
					num2 ^= ((CTbTacticCard)(this)).Pic.GetHashCode();
					goto IL_013e;
				default:
					num2 = 1;
					if (((CTbTacticCard)(this)).Id != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 3:
					num2 ^= ((CTbTacticCard)(this)).Text.GetHashCode();
					goto IL_0133;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CTbTacticCard)(this)).Id.GetHashCode()));
					goto IL_0036;
				case 4:
					if (((CTbTacticCard)(this)).Pic.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_013e;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 9:
					{
						if (((CTbTacticCard)(this)).Reward != 0)
						{
							num = 1;
							continue;
						}
						goto IL_003e;
					}
					IL_003e:
					num = 6;
					continue;
					IL_0133:
					num = 9;
					continue;
					IL_0036:
					num = 4;
					continue;
					IL_013e:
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
						goto __obf_state_606_default;
			__obf_state_606_default:
				if (((CTbTacticCard)(this)).Id != 0)
				{
					goto __obf_state_606_5;
				}
				goto IL_015c;
			__obf_state_606_6:
				if (((CTbTacticCard)(this)).Text.Length != 0)
				{
					goto __obf_state_606_2;
				}
				goto IL_0151;
			__obf_state_606_7:
				if (((CTbTacticCard)(this)).Reward != 0)
				{
					goto __obf_state_606_1;
				}
				goto IL_0081;
			__obf_state_606_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CTbTacticCard)(this)).Reward));
				goto IL_0081;
			__obf_state_606_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CTbTacticCard)(this)).Text));
				goto IL_0151;
			__obf_state_606_9:
				if (_unknownFields != null)
				{
					goto __obf_state_606_0;
				}
				return;
			__obf_state_606_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CTbTacticCard)(this)).Pic));
				goto IL_0146;
			__obf_state_606_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_606_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CTbTacticCard)(this)).Id));
				goto IL_015c;
			__obf_state_606_8:
				{
					if (((CTbTacticCard)(this)).Pic.Length != 0)
					{
						goto __obf_state_606_3;
					}
					goto IL_0146;
				}
			IL_015c:
				goto __obf_state_606_8;
			IL_0146:
				goto __obf_state_606_6;
			IL_0151:
				goto __obf_state_606_7;
			IL_0081:
				goto __obf_state_606_9;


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
				case 4:
					if (((CTbTacticCard)(this)).Text.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0039;
				case 1:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CTbTacticCard)(this)).Reward));
					goto IL_007d;
				case 0:
					if (((CTbTacticCard)(this)).Reward != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007d;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CTbTacticCard)(this)).Id))));
					goto IL_0075;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CTbTacticCard)(this)).Text));
					goto IL_0039;
				default:
					num2 = 0;
					if (((CTbTacticCard)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0075;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CTbTacticCard)(this)).Pic));
					goto IL_00b6;
				case 7:
					{
						if (((CTbTacticCard)(this)).Pic.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00b6;
					}
					IL_00b6:
					num = 4;
					continue;
					IL_0039:
					num = 0;
					continue;
					IL_0075:
					num = 7;
					continue;
					IL_007d:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CTbTacticCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_607_default;
			__obf_state_607_7:
				if (((CTbTacticCard)(other)).Text.Length != 0)
				{
					goto __obf_state_607_0;
				}
				goto IL_00b0;
			__obf_state_607_6:
				((CTbTacticCard)(this)).Id = (((CTbTacticCard)(other)).Id);
				goto IL_00e5;
			__obf_state_607_3:
				((CTbTacticCard)(this)).Reward = (((CTbTacticCard)(other)).Reward);
				goto IL_0037;
			__obf_state_607_default:
				if (((CTbTacticCard)(other)).Id != 0)
				{
					goto __obf_state_607_6;
				}
				goto IL_00e5;
			__obf_state_607_0:
				((CTbTacticCard)(this)).Text = (string)(((CTbTacticCard)(other)).Text);
				goto IL_00b0;
			__obf_state_607_4:
				if (((CTbTacticCard)(other)).Reward != 0)
				{
					goto __obf_state_607_3;
				}
				goto IL_0037;
			__obf_state_607_8:
				((CTbTacticCard)(this)).Pic = (string)(((CTbTacticCard)(other)).Pic);
				goto IL_006b;
			__obf_state_607_5:
				if (((CTbTacticCard)(other)).Pic.Length != 0)
				{
					goto __obf_state_607_8;
				}
				goto IL_006b;
			__obf_state_607_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e5:
				goto __obf_state_607_5;
			IL_006b:
				goto __obf_state_607_7;
			IL_00b0:
				goto __obf_state_607_4;
			IL_0037:
				goto __obf_state_607_1;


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
					case 9:
						((CTbTacticCard)(this)).Pic = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 8:
						((CTbTacticCard)(this)).Reward = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((CTbTacticCard)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if (num2 == (uint)32)
						{
							num = 8;
							continue;
						}
						goto IL_0120;
					case 4:
						if (num2 == (uint)18)
						{
							num = 9;
							continue;
						}
						goto IL_0120;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)18) ? 0 : 1);
						continue;
					case 1:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					case 0:
						num = ((num2 != (uint)(26)) ? 3 : 2);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 2:
						{
							((CTbTacticCard)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_0120:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
