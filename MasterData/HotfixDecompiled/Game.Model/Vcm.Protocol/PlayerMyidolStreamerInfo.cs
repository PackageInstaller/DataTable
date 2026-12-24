namespace Vcm.Protocol
{
	public sealed class PlayerMyidolStreamerInfo : IMessage<PlayerMyidolStreamerInfo>, IMessage, IEquatable<PlayerMyidolStreamerInfo>, IDeepCloneable<PlayerMyidolStreamerInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerMyidolStreamerInfo> _parser = new MessageParser<PlayerMyidolStreamerInfo>(() => new PlayerMyidolStreamerInfo());

		private UnknownFieldSet _unknownFields;

		public const int LastCalcTimestampFieldNumber = 1;

		private long lastCalcTimestamp_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerMyidolStreamerInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[141];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerMyidolStreamerInfo.Descriptor;

		[DebuggerNonUserCode]
		public long LastCalcTimestamp
		{
			get
			{
				return lastCalcTimestamp_;
			}
			set
			{
				lastCalcTimestamp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerMyidolStreamerInfo()
		{
		}

		[DebuggerNonUserCode]
		public PlayerMyidolStreamerInfo(PlayerMyidolStreamerInfo other)
			: this()
		{
			lastCalcTimestamp_ = other.lastCalcTimestamp_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerMyidolStreamerInfo Clone()
		{
			return new PlayerMyidolStreamerInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerMyidolStreamerInfo)(this)).Equals((PlayerMyidolStreamerInfo)(other as PlayerMyidolStreamerInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerMyidolStreamerInfo other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 4:
					num = ((((PlayerMyidolStreamerInfo)(this)).LastCalcTimestamp != ((PlayerMyidolStreamerInfo)(other)).LastCalcTimestamp) ? 5 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 1 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
					if (((PlayerMyidolStreamerInfo)(this)).LastCalcTimestamp != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0062;
				case 0:
					num2 = ExprUtility.Xor((num2), (((PlayerMyidolStreamerInfo)(this)).LastCalcTimestamp.GetHashCode()));
					goto IL_0062;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0062:
					num = 1;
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
						goto __obf_state_273_default;
			__obf_state_273_default:
				if (((PlayerMyidolStreamerInfo)(this)).LastCalcTimestamp != 0L)
				{
					goto __obf_state_273_0;
				}
				goto IL_0077;
			__obf_state_273_1:
				if (_unknownFields != null)
				{
					goto __obf_state_273_2;
				}
				return;
			__obf_state_273_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((PlayerMyidolStreamerInfo)(this)).LastCalcTimestamp));
				goto IL_0077;
			__obf_state_273_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0077:
				goto __obf_state_273_1;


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
					if (((PlayerMyidolStreamerInfo)(this)).LastCalcTimestamp != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0041;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((PlayerMyidolStreamerInfo)(this)).LastCalcTimestamp));
						goto IL_0041;
					}
					IL_0041:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerMyidolStreamerInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_274_default;
			__obf_state_274_default:
				if (((PlayerMyidolStreamerInfo)(other)).LastCalcTimestamp != 0L)
				{
					goto __obf_state_274_2;
				}
				goto IL_0022;
			__obf_state_274_2:
				((PlayerMyidolStreamerInfo)(this)).LastCalcTimestamp = (((PlayerMyidolStreamerInfo)(other)).LastCalcTimestamp);
				goto IL_0022;
			__obf_state_274_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0022:
				goto __obf_state_274_0;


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
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 0:
						((PlayerMyidolStreamerInfo)(this)).LastCalcTimestamp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
