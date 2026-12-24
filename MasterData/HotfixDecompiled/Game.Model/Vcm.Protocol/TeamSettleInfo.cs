namespace Vcm.Protocol
{
	public sealed class TeamSettleInfo : IMessage<TeamSettleInfo>, IMessage, IEquatable<TeamSettleInfo>, IDeepCloneable<TeamSettleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<TeamSettleInfo> _parser = new MessageParser<TeamSettleInfo>(() => new TeamSettleInfo());

		private UnknownFieldSet _unknownFields;

		public const int TeamSideFieldNumber = 1;

		private int teamSide_;

		public const int RemainHpFieldNumber = 2;

		private int remainHp_;

		public const int MaxHpFieldNumber = 3;

		private int maxHp_;

		[DebuggerNonUserCode]
		public static MessageParser<TeamSettleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[119];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TeamSettleInfo.Descriptor;

		[DebuggerNonUserCode]
		public int TeamSide
		{
			get
			{
				return teamSide_;
			}
			set
			{
				teamSide_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainHp
		{
			get
			{
				return remainHp_;
			}
			set
			{
				remainHp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxHp
		{
			get
			{
				return maxHp_;
			}
			set
			{
				maxHp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TeamSettleInfo()
		{
		}

		[DebuggerNonUserCode]
		public TeamSettleInfo(TeamSettleInfo other)
			: this()
		{
			teamSide_ = other.teamSide_;
			remainHp_ = other.remainHp_;
			maxHp_ = other.maxHp_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TeamSettleInfo Clone()
		{
			return new TeamSettleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TeamSettleInfo)(this)).Equals((TeamSettleInfo)(other as TeamSettleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(TeamSettleInfo other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((TeamSettleInfo)(this)).MaxHp == ((TeamSettleInfo)(other)).MaxHp) ? 0 : 2);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((TeamSettleInfo)(this)).TeamSide != ((TeamSettleInfo)(other)).TeamSide) ? 9 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 3:
					num = ((((TeamSettleInfo)(this)).RemainHp == ((TeamSettleInfo)(other)).RemainHp) ? 8 : 7);
					break;
				case 4:
					num = ((other == this) ? 6 : 5);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((TeamSettleInfo)(this)).TeamSide.GetHashCode();
					goto IL_006a;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((TeamSettleInfo)(this)).TeamSide != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006a;
				case 7:
					if (((TeamSettleInfo)(this)).RemainHp != 0)
					{
						num = 4;
						continue;
					}
					goto IL_004a;
				case 5:
					num2 ^= ((TeamSettleInfo)(this)).MaxHp.GetHashCode();
					goto IL_005a;
				case 0:
					if (((TeamSettleInfo)(this)).MaxHp != 0)
					{
						num = 5;
						continue;
					}
					goto IL_005a;
				case 4:
					{
						num2 ^= ((TeamSettleInfo)(this)).RemainHp.GetHashCode();
						goto IL_004a;
					}
					IL_005a:
					num = 1;
					continue;
					IL_004a:
					num = 0;
					continue;
					IL_006a:
					num = 7;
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
						goto __obf_state_237_default;
			__obf_state_237_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_237_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TeamSettleInfo)(this)).MaxHp));
				goto IL_00e4;
			__obf_state_237_1:
				if (((TeamSettleInfo)(this)).MaxHp != 0)
				{
					goto __obf_state_237_6;
				}
				goto IL_00e4;
			__obf_state_237_default:
				if (((TeamSettleInfo)(this)).TeamSide != 0)
				{
					goto __obf_state_237_5;
				}
				goto IL_007a;
			__obf_state_237_2:
				if (_unknownFields != null)
				{
					goto __obf_state_237_3;
				}
				return;
			__obf_state_237_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TeamSettleInfo)(this)).TeamSide));
				goto IL_007a;
			__obf_state_237_7:
				if (((TeamSettleInfo)(this)).RemainHp != 0)
				{
					goto __obf_state_237_0;
				}
				goto IL_0072;
			__obf_state_237_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TeamSettleInfo)(this)).RemainHp));
					goto IL_0072;
				}
			IL_0072:
				goto __obf_state_237_1;
			IL_00e4:
				goto __obf_state_237_2;
			IL_007a:
				goto __obf_state_237_7;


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
				default:
					num2 = 0;
					if (((TeamSettleInfo)(this)).TeamSide != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b6;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TeamSettleInfo)(this)).TeamSide));
					goto IL_00b6;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TeamSettleInfo)(this)).RemainHp))));
					goto IL_00f1;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((TeamSettleInfo)(this)).RemainHp != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00f1;
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					if (((TeamSettleInfo)(this)).MaxHp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00fc;
				case 1:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TeamSettleInfo)(this)).MaxHp))));
						goto IL_00fc;
					}
					IL_00fc:
					num = 7;
					continue;
					IL_00b6:
					num = 3;
					continue;
					IL_00f1:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TeamSettleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_238_default;
			__obf_state_238_4:
				if (((TeamSettleInfo)(other)).MaxHp != 0)
				{
					goto __obf_state_238_6;
				}
				goto IL_00e9;
			__obf_state_238_1:
				((TeamSettleInfo)(this)).TeamSide = (((TeamSettleInfo)(other)).TeamSide);
				goto IL_0096;
			__obf_state_238_5:
				((TeamSettleInfo)(this)).RemainHp = (((TeamSettleInfo)(other)).RemainHp);
				goto IL_003d;
			__obf_state_238_0:
				if (((TeamSettleInfo)(other)).RemainHp != 0)
				{
					goto __obf_state_238_5;
				}
				goto IL_003d;
			__obf_state_238_default:
				if (((TeamSettleInfo)(other)).TeamSide != 0)
				{
					goto __obf_state_238_1;
				}
				goto IL_0096;
			__obf_state_238_6:
				((TeamSettleInfo)(this)).MaxHp = (((TeamSettleInfo)(other)).MaxHp);
				goto IL_00e9;
			__obf_state_238_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e9:
				goto __obf_state_238_2;
			IL_003d:
				goto __obf_state_238_4;
			IL_0096:
				goto __obf_state_238_0;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((TeamSettleInfo)(this)).MaxHp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 7 : 4);
						continue;
					case 7:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 0);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((TeamSettleInfo)(this)).RemainHp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((TeamSettleInfo)(this)).TeamSide = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 2);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
