namespace Cfg.Commoncondition
{
	public sealed class BattleParticipation : IMessage<BattleParticipation>, IMessage, IEquatable<BattleParticipation>, IDeepCloneable<BattleParticipation>, IBufferMessage
	{
		private static readonly MessageParser<BattleParticipation> _parser = new MessageParser<BattleParticipation>(() => new BattleParticipation());

		private UnknownFieldSet _unknownFields;

		public const int CountFieldNumber = 1;

		private int count_;

		public const int CountTypeFieldNumber = 2;

		private int countType_;

		public const int WinTypeFieldNumber = 3;

		private int winType_;

		public const int IsVipFieldNumber = 4;

		private int isVip_;

		[DebuggerNonUserCode]
		public static MessageParser<BattleParticipation> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[46];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.BattleParticipation.Descriptor;

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CountType
		{
			get
			{
				return countType_;
			}
			set
			{
				countType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WinType
		{
			get
			{
				return winType_;
			}
			set
			{
				winType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsVip
		{
			get
			{
				return isVip_;
			}
			set
			{
				isVip_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BattleParticipation()
		{
		}

		[DebuggerNonUserCode]
		public BattleParticipation(BattleParticipation other)
			: this()
		{
			count_ = other.count_;
			countType_ = other.countType_;
			winType_ = other.winType_;
			isVip_ = other.isVip_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BattleParticipation Clone()
		{
			return new BattleParticipation(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.BattleParticipation)(this)).Equals((Cfg.Commoncondition.BattleParticipation)(other as BattleParticipation));
		}

		[DebuggerNonUserCode]
		public bool Equals(BattleParticipation other)
		{
			int num = ((other != null) ? 1 : 11);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Commoncondition.BattleParticipation)(this)).Count != ((Cfg.Commoncondition.BattleParticipation)(other)).Count) ? 2 : 7);
					break;
				case 0:
					num = ((((Cfg.Commoncondition.BattleParticipation)(this)).WinType == ((Cfg.Commoncondition.BattleParticipation)(other)).WinType) ? 5 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.BattleParticipation)(this)).CountType != ((Cfg.Commoncondition.BattleParticipation)(other)).CountType) ? 6 : 0);
					break;
				case 5:
					num = ((((Cfg.Commoncondition.BattleParticipation)(this)).IsVip != ((Cfg.Commoncondition.BattleParticipation)(other)).IsVip) ? 3 : 4);
					break;
				case 1:
					num = ((other == this) ? 10 : 8);
					break;
				case 6:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 ^= ((Cfg.Commoncondition.BattleParticipation)(this)).CountType.GetHashCode();
					goto IL_0049;
				case 1:
					if (((Cfg.Commoncondition.BattleParticipation)(this)).WinType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0188;
				case 4:
					num2 ^= ((Cfg.Commoncondition.BattleParticipation)(this)).IsVip.GetHashCode();
					goto IL_017d;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.BattleParticipation)(this)).WinType.GetHashCode()));
					goto IL_0188;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.BattleParticipation)(this)).Count.GetHashCode()));
					goto IL_0039;
				case 0:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.BattleParticipation)(this)).Count != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 2:
					if (((Cfg.Commoncondition.BattleParticipation)(this)).CountType != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0049;
				case 3:
					{
						if (((Cfg.Commoncondition.BattleParticipation)(this)).IsVip != 0)
						{
							num = 4;
							continue;
						}
						goto IL_017d;
					}
					IL_0049:
					num = 1;
					continue;
					IL_0188:
					num = 3;
					continue;
					IL_0039:
					num = 2;
					continue;
					IL_017d:
					num = 0;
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
						goto __obf_state_1261_default;
			__obf_state_1261_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BattleParticipation)(this)).IsVip));
				goto IL_00ec;
			__obf_state_1261_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BattleParticipation)(this)).WinType));
				goto IL_012a;
			__obf_state_1261_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1261_default:
				if (((Cfg.Commoncondition.BattleParticipation)(this)).Count != 0)
				{
					goto __obf_state_1261_7;
				}
				goto IL_01b0;
			__obf_state_1261_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BattleParticipation)(this)).CountType));
				goto IL_00e1;
			__obf_state_1261_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1261_9;
				}
				return;
			__obf_state_1261_2:
				if (((Cfg.Commoncondition.BattleParticipation)(this)).CountType != 0)
				{
					goto __obf_state_1261_4;
				}
				goto IL_00e1;
			__obf_state_1261_6:
				if (((Cfg.Commoncondition.BattleParticipation)(this)).IsVip != 0)
				{
					goto __obf_state_1261_1;
				}
				goto IL_00ec;
			__obf_state_1261_5:
				if (((Cfg.Commoncondition.BattleParticipation)(this)).WinType != 0)
				{
					goto __obf_state_1261_0;
				}
				goto IL_012a;
			__obf_state_1261_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BattleParticipation)(this)).Count));
					goto IL_01b0;
				}
			IL_012a:
				goto __obf_state_1261_6;
			IL_00e1:
				goto __obf_state_1261_5;
			IL_00ec:
				goto __obf_state_1261_3;
			IL_01b0:
				goto __obf_state_1261_2;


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
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BattleParticipation)(this)).WinType))));
					goto IL_0191;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BattleParticipation)(this)).IsVip));
					goto IL_0041;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Commoncondition.BattleParticipation)(this)).CountType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0083;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BattleParticipation)(this)).Count))))));
					goto IL_007b;
				case 0:
					if (((Cfg.Commoncondition.BattleParticipation)(this)).WinType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0191;
				case 6:
					if (((Cfg.Commoncondition.BattleParticipation)(this)).IsVip != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0041;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.BattleParticipation)(this)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007b;
				case 4:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BattleParticipation)(this)).CountType))));
						goto IL_0083;
					}
					IL_0041:
					num = 5;
					continue;
					IL_007b:
					num = 8;
					continue;
					IL_0083:
					num = 0;
					continue;
					IL_0191:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BattleParticipation other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1262_default;
			__obf_state_1262_6:
				((Cfg.Commoncondition.BattleParticipation)(this)).CountType = (((Cfg.Commoncondition.BattleParticipation)(other)).CountType);
				goto IL_0052;
			__obf_state_1262_3:
				if (((Cfg.Commoncondition.BattleParticipation)(other)).IsVip != 0)
				{
					goto __obf_state_1262_5;
				}
				goto IL_005a;
			__obf_state_1262_8:
				((Cfg.Commoncondition.BattleParticipation)(this)).Count = (((Cfg.Commoncondition.BattleParticipation)(other)).Count);
				goto IL_00a1;
			__obf_state_1262_0:
				if (((Cfg.Commoncondition.BattleParticipation)(other)).WinType != 0)
				{
					goto __obf_state_1262_4;
				}
				goto IL_0115;
			__obf_state_1262_5:
				((Cfg.Commoncondition.BattleParticipation)(this)).IsVip = (((Cfg.Commoncondition.BattleParticipation)(other)).IsVip);
				goto IL_005a;
			__obf_state_1262_default:
				if (((Cfg.Commoncondition.BattleParticipation)(other)).Count != 0)
				{
					goto __obf_state_1262_8;
				}
				goto IL_00a1;
			__obf_state_1262_7:
				if (((Cfg.Commoncondition.BattleParticipation)(other)).CountType != 0)
				{
					goto __obf_state_1262_6;
				}
				goto IL_0052;
			__obf_state_1262_4:
				((Cfg.Commoncondition.BattleParticipation)(this)).WinType = (((Cfg.Commoncondition.BattleParticipation)(other)).WinType);
				goto IL_0115;
			__obf_state_1262_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0052:
				goto __obf_state_1262_0;
			IL_005a:
				goto __obf_state_1262_1;
			IL_0115:
				goto __obf_state_1262_3;
			IL_00a1:
				goto __obf_state_1262_7;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 10:
						num = ((num2 == (uint)8) ? 9 : 8);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((Cfg.Commoncondition.BattleParticipation)(this)).WinType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 != (uint)16)
						{
							goto IL_016a;
						}
						num = 0;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((Cfg.Commoncondition.BattleParticipation)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Commoncondition.BattleParticipation)(this)).IsVip = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Commoncondition.BattleParticipation)(this)).CountType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)(24)) ? 2 : 7);
						continue;
					case 7:
						if (num2 == (uint)32)
						{
							num = 5;
							continue;
						}
						goto IL_016a;
					default:
						{
							num = ((num2 <= (uint)16) ? 10 : 6);
							continue;
						}
						IL_016a:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
