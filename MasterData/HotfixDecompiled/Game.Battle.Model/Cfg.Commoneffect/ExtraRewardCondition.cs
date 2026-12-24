namespace Cfg.Commoneffect
{
	public sealed class ExtraRewardCondition : IMessage<ExtraRewardCondition>, IMessage, IEquatable<ExtraRewardCondition>, IDeepCloneable<ExtraRewardCondition>, IBufferMessage
	{
		private static readonly MessageParser<ExtraRewardCondition> _parser = new MessageParser<ExtraRewardCondition>(() => new ExtraRewardCondition());

		private UnknownFieldSet _unknownFields;

		public const int LiveIdFieldNumber = 1;

		private int liveId_;

		public const int SingFieldNumber = 2;

		private int sing_;

		public const int DanceFieldNumber = 3;

		private int dance_;

		public const int TalkFieldNumber = 4;

		private int talk_;

		public const int GameFieldNumber = 5;

		private int game_;

		[DebuggerNonUserCode]
		public static MessageParser<ExtraRewardCondition> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ExtraRewardCondition.Descriptor;

		[DebuggerNonUserCode]
		public int LiveId
		{
			get
			{
				return liveId_;
			}
			set
			{
				liveId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Sing
		{
			get
			{
				return sing_;
			}
			set
			{
				sing_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Dance
		{
			get
			{
				return dance_;
			}
			set
			{
				dance_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Talk
		{
			get
			{
				return talk_;
			}
			set
			{
				talk_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Game
		{
			get
			{
				return game_;
			}
			set
			{
				game_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ExtraRewardCondition()
		{
		}

		[DebuggerNonUserCode]
		public ExtraRewardCondition(ExtraRewardCondition other)
			: this()
		{
			liveId_ = other.liveId_;
			sing_ = other.sing_;
			dance_ = other.dance_;
			talk_ = other.talk_;
			game_ = other.game_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ExtraRewardCondition Clone()
		{
			return new ExtraRewardCondition(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ExtraRewardCondition)(this)).Equals((Cfg.Commoneffect.ExtraRewardCondition)(other as ExtraRewardCondition));
		}

		[DebuggerNonUserCode]
		public bool Equals(ExtraRewardCondition other)
		{
			int num = ((other == null) ? 4 : 8);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((other == this) ? 3 : 0);
					break;
				case 7:
					num = ((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Sing == ((Cfg.Commoneffect.ExtraRewardCondition)(other)).Sing) ? 13 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 13:
					num = ((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Dance != ((Cfg.Commoneffect.ExtraRewardCondition)(other)).Dance) ? 5 : 11);
					break;
				case 11:
					num = ((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Talk != ((Cfg.Commoneffect.ExtraRewardCondition)(other)).Talk) ? 6 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Game != ((Cfg.Commoneffect.ExtraRewardCondition)(other)).Game) ? 10 : 12);
					break;
				case 0:
					num = ((((Cfg.Commoneffect.ExtraRewardCondition)(this)).LiveId == ((Cfg.Commoneffect.ExtraRewardCondition)(other)).LiveId) ? 7 : 9);
					break;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Game != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0068;
				case 7:
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Talk != 0)
					{
						num = 6;
						continue;
					}
					goto IL_013b;
				case 5:
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Sing != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0109;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Talk.GetHashCode()));
					goto IL_013b;
				case 0:
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Dance != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0130;
				case 9:
					num2 ^= ((Cfg.Commoneffect.ExtraRewardCondition)(this)).Game.GetHashCode();
					goto IL_0068;
				case 8:
					num2 ^= ((Cfg.Commoneffect.ExtraRewardCondition)(this)).Dance.GetHashCode();
					goto IL_0130;
				case 11:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Commoneffect.ExtraRewardCondition)(this)).LiveId.GetHashCode();
					goto IL_00bc;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).LiveId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00bc;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Sing.GetHashCode()));
						goto IL_0109;
					}
					IL_00bc:
					num = 5;
					continue;
					IL_0068:
					num = 2;
					continue;
					IL_013b:
					num = 10;
					continue;
					IL_0130:
					num = 7;
					continue;
					IL_0109:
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
						goto __obf_state_1065_default;
			__obf_state_1065_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1065_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Dance));
				goto IL_007f;
			__obf_state_1065_5:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Sing != 0)
				{
					goto __obf_state_1065_9;
				}
				goto IL_0051;
			__obf_state_1065_7:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Talk != 0)
				{
					goto __obf_state_1065_11;
				}
				goto IL_00ef;
			__obf_state_1065_4:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Game != 0)
				{
					goto __obf_state_1065_0;
				}
				goto IL_0117;
			__obf_state_1065_8:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Dance != 0)
				{
					goto __obf_state_1065_1;
				}
				goto IL_007f;
			__obf_state_1065_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Game));
				goto IL_0117;
			__obf_state_1065_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1065_6;
				}
				return;
			__obf_state_1065_default:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).LiveId != 0)
				{
					goto __obf_state_1065_10;
				}
				goto IL_00e4;
			__obf_state_1065_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ExtraRewardCondition)(this)).LiveId));
				goto IL_00e4;
			__obf_state_1065_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Talk));
				goto IL_00ef;
			__obf_state_1065_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Sing));
					goto IL_0051;
				}
			IL_00e4:
				goto __obf_state_1065_5;
			IL_0051:
				goto __obf_state_1065_8;
			IL_0117:
				goto __obf_state_1065_3;
			IL_007f:
				goto __obf_state_1065_7;
			IL_00ef:
				goto __obf_state_1065_4;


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
				case 5:
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Dance != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00f7;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).LiveId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00ec;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Sing))));
					goto IL_0071;
				case 7:
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Sing != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0071;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Talk));
					goto IL_00c4;
				case 10:
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Talk != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c4;
				case 3:
					if (((Cfg.Commoneffect.ExtraRewardCondition)(this)).Game != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00cf;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Game))));
					goto IL_00cf;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ExtraRewardCondition)(this)).LiveId));
					goto IL_00ec;
				case 6:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 9:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ExtraRewardCondition)(this)).Dance))));
						goto IL_00f7;
					}
					IL_00f7:
					num = 10;
					continue;
					IL_00cf:
					num = 6;
					continue;
					IL_00ec:
					num = 7;
					continue;
					IL_00c4:
					num = 3;
					continue;
					IL_0071:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ExtraRewardCondition other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1066_default;
			__obf_state_1066_4:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(other)).Sing != 0)
				{
					goto __obf_state_1066_7;
				}
				goto IL_005c;
			__obf_state_1066_0:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(other)).Game != 0)
				{
					goto __obf_state_1066_1;
				}
				goto IL_0064;
			__obf_state_1066_1:
				((Cfg.Commoneffect.ExtraRewardCondition)(this)).Game = (((Cfg.Commoneffect.ExtraRewardCondition)(other)).Game);
				goto IL_0064;
			__obf_state_1066_default:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(other)).LiveId != 0)
				{
					goto __obf_state_1066_10;
				}
				goto IL_00e9;
			__obf_state_1066_6:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(other)).Dance != 0)
				{
					goto __obf_state_1066_8;
				}
				goto IL_013d;
			__obf_state_1066_3:
				if (((Cfg.Commoneffect.ExtraRewardCondition)(other)).Talk != 0)
				{
					goto __obf_state_1066_9;
				}
				goto IL_003d;
			__obf_state_1066_7:
				((Cfg.Commoneffect.ExtraRewardCondition)(this)).Sing = (((Cfg.Commoneffect.ExtraRewardCondition)(other)).Sing);
				goto IL_005c;
			__obf_state_1066_10:
				((Cfg.Commoneffect.ExtraRewardCondition)(this)).LiveId = (((Cfg.Commoneffect.ExtraRewardCondition)(other)).LiveId);
				goto IL_00e9;
			__obf_state_1066_9:
				((Cfg.Commoneffect.ExtraRewardCondition)(this)).Talk = (((Cfg.Commoneffect.ExtraRewardCondition)(other)).Talk);
				goto IL_003d;
			__obf_state_1066_8:
				((Cfg.Commoneffect.ExtraRewardCondition)(this)).Dance = (((Cfg.Commoneffect.ExtraRewardCondition)(other)).Dance);
				goto IL_013d;
			__obf_state_1066_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005c:
				goto __obf_state_1066_6;
			IL_003d:
				goto __obf_state_1066_0;
			IL_0064:
				goto __obf_state_1066_2;
			IL_013d:
				goto __obf_state_1066_3;
			IL_00e9:
				goto __obf_state_1066_4;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						num = ((num2 == (uint)8) ? 8 : 1);
						continue;
					case 6:
						num = ((num2 == (uint)(24)) ? 7 : 2);
						continue;
					case 5:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_014d;
						}
						num = 9;
						continue;
					case 1:
						if (num2 == (uint)16)
						{
							num = 11;
							continue;
						}
						goto IL_014d;
					case 11:
						((Cfg.Commoneffect.ExtraRewardCondition)(this)).Sing = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((Cfg.Commoneffect.ExtraRewardCondition)(this)).LiveId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Commoneffect.ExtraRewardCondition)(this)).Dance = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)32) ? 5 : 4);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 10 : 6);
						continue;
					case 4:
						((Cfg.Commoneffect.ExtraRewardCondition)(this)).Talk = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						{
							((Cfg.Commoneffect.ExtraRewardCondition)(this)).Game = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_014d:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
