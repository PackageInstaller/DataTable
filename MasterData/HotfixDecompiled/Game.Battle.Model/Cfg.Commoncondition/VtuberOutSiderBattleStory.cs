namespace Cfg.Commoncondition
{
	public sealed class VtuberOutSiderBattleStory : IMessage<VtuberOutSiderBattleStory>, IMessage, IEquatable<VtuberOutSiderBattleStory>, IDeepCloneable<VtuberOutSiderBattleStory>, IBufferMessage
	{
		private static readonly MessageParser<VtuberOutSiderBattleStory> _parser = new MessageParser<VtuberOutSiderBattleStory>(() => new VtuberOutSiderBattleStory());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int BattleStoryIdFieldNumber = 2;

		private int battleStoryId_;

		public const int FinishNumFieldNumber = 3;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<VtuberOutSiderBattleStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[0x663CB294 ^ 1715253903];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.VtuberOutSiderBattleStory.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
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
		public int BattleStoryId
		{
			get
			{
				return battleStoryId_;
			}
			set
			{
				battleStoryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishNum
		{
			get
			{
				return finishNum_;
			}
			set
			{
				finishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderBattleStory()
		{
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderBattleStory(VtuberOutSiderBattleStory other)
			: this()
		{
			ipId_ = other.ipId_;
			battleStoryId_ = other.battleStoryId_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderBattleStory Clone()
		{
			return new VtuberOutSiderBattleStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).Equals((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other as VtuberOutSiderBattleStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(VtuberOutSiderBattleStory other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).BattleStoryId != ((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other)).BattleStoryId) ? 2 : 6);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).FinishNum == ((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other)).FinishNum) ? 9 : 8);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 4 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).IpId == ((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other)).IpId) ? 7 : 5);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).IpId.GetHashCode();
					goto IL_00b0;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_00b0;
				case 2:
					if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).FinishNum != 0)
					{
						num = 6;
						continue;
					}
					goto IL_006f;
				case 1:
					num2 ^= ((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).BattleStoryId.GetHashCode();
					goto IL_002e;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).BattleStoryId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 6:
					{
						num2 ^= ((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).FinishNum.GetHashCode();
						goto IL_006f;
					}
					IL_00b0:
					num = 3;
					continue;
					IL_002e:
					num = 2;
					continue;
					IL_006f:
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
						goto __obf_state_1227_default;
			__obf_state_1227_7:
				if (_unknownFields != null)
				{
					goto __obf_state_1227_5;
				}
				return;
			__obf_state_1227_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1227_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).IpId));
				goto IL_00ed;
			__obf_state_1227_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).BattleStoryId));
				goto IL_00e2;
			__obf_state_1227_3:
				if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).BattleStoryId != 0)
				{
					goto __obf_state_1227_2;
				}
				goto IL_00e2;
			__obf_state_1227_default:
				if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1227_0;
				}
				goto IL_00ed;
			__obf_state_1227_1:
				if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).FinishNum != 0)
				{
					goto __obf_state_1227_6;
				}
				goto IL_00a7;
			__obf_state_1227_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).FinishNum));
					goto IL_00a7;
				}
			IL_00ed:
				goto __obf_state_1227_3;
			IL_00a7:
				goto __obf_state_1227_7;
			IL_00e2:
				goto __obf_state_1227_1;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).FinishNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_003e;
				case 7:
					if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).BattleStoryId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_004e;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).IpId))));
					goto IL_0046;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).FinishNum));
					goto IL_003e;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).BattleStoryId));
					goto IL_004e;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0046:
					num = 7;
					continue;
					IL_003e:
					num = 1;
					continue;
					IL_004e:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(VtuberOutSiderBattleStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1228_default;
			__obf_state_1228_0:
				((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).FinishNum = (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other)).FinishNum);
				goto IL_00aa;
			__obf_state_1228_default:
				if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1228_6;
				}
				goto IL_009f;
			__obf_state_1228_4:
				((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).BattleStoryId = (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other)).BattleStoryId);
				goto IL_0034;
			__obf_state_1228_2:
				if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other)).FinishNum != 0)
				{
					goto __obf_state_1228_0;
				}
				goto IL_00aa;
			__obf_state_1228_6:
				((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other)).IpId);
				goto IL_009f;
			__obf_state_1228_5:
				if (((Cfg.Commoncondition.VtuberOutSiderBattleStory)(other)).BattleStoryId != 0)
				{
					goto __obf_state_1228_4;
				}
				goto IL_0034;
			__obf_state_1228_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009f:
				goto __obf_state_1228_5;
			IL_0034:
				goto __obf_state_1228_2;
			IL_00aa:
				goto __obf_state_1228_3;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 7:
						((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)16) ? 6 : 0);
						continue;
					case 0:
						num = ((num2 == (uint)(24)) ? 7 : 5);
						continue;
					case 1:
						((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						((Cfg.Commoncondition.VtuberOutSiderBattleStory)(this)).BattleStoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
