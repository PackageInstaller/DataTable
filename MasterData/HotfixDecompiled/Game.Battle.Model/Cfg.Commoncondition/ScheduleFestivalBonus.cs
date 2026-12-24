namespace Cfg.Commoncondition
{
	public sealed class ScheduleFestivalBonus : IMessage<ScheduleFestivalBonus>, IMessage, IEquatable<ScheduleFestivalBonus>, IDeepCloneable<ScheduleFestivalBonus>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleFestivalBonus> _parser = new MessageParser<ScheduleFestivalBonus>(() => new ScheduleFestivalBonus());

		private UnknownFieldSet _unknownFields;

		public const int FestivalIDFieldNumber = 1;

		private int festivalID_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleFestivalBonus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[0x7D30D9B4 ^ 2100353423];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ScheduleFestivalBonus.Descriptor;

		[DebuggerNonUserCode]
		public int FestivalID
		{
			get
			{
				return festivalID_;
			}
			set
			{
				festivalID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScheduleFestivalBonus()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleFestivalBonus(ScheduleFestivalBonus other)
			: this()
		{
			festivalID_ = other.festivalID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleFestivalBonus Clone()
		{
			return new ScheduleFestivalBonus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).Equals((Cfg.Commoncondition.ScheduleFestivalBonus)(other as ScheduleFestivalBonus));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleFestivalBonus other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 4 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).FestivalID == ((Cfg.Commoncondition.ScheduleFestivalBonus)(other)).FestivalID) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).FestivalID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).FestivalID.GetHashCode();
						goto IL_002e;
					}
					IL_002e:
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
						goto __obf_state_1277_default;
			__obf_state_1277_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1277_default:
				if (((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).FestivalID != 0)
				{
					goto __obf_state_1277_0;
				}
				goto IL_0049;
			__obf_state_1277_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1277_1;
				}
				return;
			__obf_state_1277_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).FestivalID));
					goto IL_0049;
				}
			IL_0049:
				goto __obf_state_1277_2;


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
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).FestivalID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).FestivalID));
					goto IL_0039;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0039:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScheduleFestivalBonus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1278_default;
			__obf_state_1278_default:
				if (((Cfg.Commoncondition.ScheduleFestivalBonus)(other)).FestivalID != 0)
				{
					goto __obf_state_1278_2;
				}
				goto IL_0024;
			__obf_state_1278_2:
				((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).FestivalID = (((Cfg.Commoncondition.ScheduleFestivalBonus)(other)).FestivalID);
				goto IL_0024;
			__obf_state_1278_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1278_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 1:
						((Cfg.Commoncondition.ScheduleFestivalBonus)(this)).FestivalID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
