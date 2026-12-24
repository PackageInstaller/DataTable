namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNightArrangeInfo : IMessage<ZoneCultivateNightArrangeInfo>, IMessage, IEquatable<ZoneCultivateNightArrangeInfo>, IDeepCloneable<ZoneCultivateNightArrangeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNightArrangeInfo> _parser = new MessageParser<ZoneCultivateNightArrangeInfo>(() => new ZoneCultivateNightArrangeInfo());

		private UnknownFieldSet _unknownFields;

		public const int HealingMeetingAvailableFieldNumber = 1;

		private bool healingMeetingAvailable_;

		public const int NightBattleInstanceIdFieldNumber = 2;

		private int nightBattleInstanceId_;

		public const int NightMeethingFlagFieldNumber = 3;

		private int nightMeethingFlag_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNightArrangeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNightArrangeInfo.Descriptor;

		[DebuggerNonUserCode]
		public bool HealingMeetingAvailable
		{
			get
			{
				return healingMeetingAvailable_;
			}
			set
			{
				healingMeetingAvailable_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightBattleInstanceId
		{
			get
			{
				return nightBattleInstanceId_;
			}
			set
			{
				nightBattleInstanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightMeethingFlag
		{
			get
			{
				return nightMeethingFlag_;
			}
			set
			{
				nightMeethingFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightArrangeInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightArrangeInfo(ZoneCultivateNightArrangeInfo other)
			: this()
		{
			healingMeetingAvailable_ = other.healingMeetingAvailable_;
			nightBattleInstanceId_ = other.nightBattleInstanceId_;
			nightMeethingFlag_ = other.nightMeethingFlag_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightArrangeInfo Clone()
		{
			return new ZoneCultivateNightArrangeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNightArrangeInfo)(this)).Equals((ZoneCultivateNightArrangeInfo)(other as ZoneCultivateNightArrangeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNightArrangeInfo other)
		{
			int num = ((other != null) ? 8 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivateNightArrangeInfo)(this)).NightMeethingFlag == ((ZoneCultivateNightArrangeInfo)(other)).NightMeethingFlag) ? 0 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneCultivateNightArrangeInfo)(this)).HealingMeetingAvailable != ((ZoneCultivateNightArrangeInfo)(other)).HealingMeetingAvailable) ? 4 : 5);
					break;
				case 8:
					num = ((other != this) ? 3 : 2);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((ZoneCultivateNightArrangeInfo)(this)).NightBattleInstanceId != ((ZoneCultivateNightArrangeInfo)(other)).NightBattleInstanceId) ? 7 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNightArrangeInfo)(this)).NightMeethingFlag.GetHashCode()));
					goto IL_0122;
				case 5:
					if (((ZoneCultivateNightArrangeInfo)(this)).NightBattleInstanceId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNightArrangeInfo)(this)).HealingMeetingAvailable.GetHashCode()));
					goto IL_00b1;
				default:
					num2 = 1;
					if (((ZoneCultivateNightArrangeInfo)(this)).HealingMeetingAvailable)
					{
						num = 1;
						continue;
					}
					goto IL_00b1;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNightArrangeInfo)(this)).NightBattleInstanceId.GetHashCode()));
					goto IL_0039;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					{
						if (((ZoneCultivateNightArrangeInfo)(this)).NightMeethingFlag != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0122;
					}
					IL_0122:
					num = 3;
					continue;
					IL_0039:
					num = 2;
					continue;
					IL_00b1:
					num = 5;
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNightArrangeInfo)(this)).NightBattleInstanceId));
					goto IL_0041;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					if (((ZoneCultivateNightArrangeInfo)(this)).NightBattleInstanceId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0041;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateNightArrangeInfo)(this)).HealingMeetingAvailable ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0031;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNightArrangeInfo)(this)).NightMeethingFlag));
					break;
				default:
					if (((ZoneCultivateNightArrangeInfo)(this)).HealingMeetingAvailable)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				case 0:
					{
						if (((ZoneCultivateNightArrangeInfo)(this)).NightMeethingFlag != 0)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0041:
					num = 0;
					continue;
					IL_0031:
					num = 6;
					continue;
				}
				num = 5;
			}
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
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateNightArrangeInfo)(this)).NightBattleInstanceId))))));
					goto IL_00d5;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNightArrangeInfo)(this)).NightMeethingFlag));
					goto IL_00eb;
				default:
					num2 = 0;
					if (((ZoneCultivateNightArrangeInfo)(this)).HealingMeetingAvailable)
					{
						num = 1;
						continue;
					}
					goto IL_014a;
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_014a;
				case 5:
					if (((ZoneCultivateNightArrangeInfo)(this)).NightMeethingFlag != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00eb;
				case 4:
					if (((ZoneCultivateNightArrangeInfo)(this)).NightBattleInstanceId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d5;
				case 6:
					{
						if (_unknownFields != null)
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_00eb:
					num = 6;
					continue;
					IL_00d5:
					num = 5;
					continue;
					IL_014a:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNightArrangeInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_628_default;
			__obf_state_628_2:
				((ZoneCultivateNightArrangeInfo)(this)).HealingMeetingAvailable = ((((ZoneCultivateNightArrangeInfo)(other)).HealingMeetingAvailable ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0031;
			__obf_state_628_default:
				if (((ZoneCultivateNightArrangeInfo)(other)).HealingMeetingAvailable)
				{
					goto __obf_state_628_2;
				}
				goto IL_0031;
			__obf_state_628_4:
				if (((ZoneCultivateNightArrangeInfo)(other)).NightMeethingFlag != 0)
				{
					goto __obf_state_628_6;
				}
				goto IL_00bd;
			__obf_state_628_1:
				if (((ZoneCultivateNightArrangeInfo)(other)).NightBattleInstanceId != 0)
				{
					goto __obf_state_628_5;
				}
				goto IL_008f;
			__obf_state_628_5:
				((ZoneCultivateNightArrangeInfo)(this)).NightBattleInstanceId = (((ZoneCultivateNightArrangeInfo)(other)).NightBattleInstanceId);
				goto IL_008f;
			__obf_state_628_6:
				((ZoneCultivateNightArrangeInfo)(this)).NightMeethingFlag = (((ZoneCultivateNightArrangeInfo)(other)).NightMeethingFlag);
				goto IL_00bd;
			__obf_state_628_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0031:
				goto __obf_state_628_1;
			IL_008f:
				goto __obf_state_628_4;
			IL_00bd:
				goto __obf_state_628_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						((ZoneCultivateNightArrangeInfo)(this)).NightMeethingFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ZoneCultivateNightArrangeInfo)(this)).NightBattleInstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ZoneCultivateNightArrangeInfo)(this)).HealingMeetingAvailable = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 7:
						num = ((num2 == (uint)16) ? 2 : 1);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 7 : 5);
						continue;
					case 1:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
