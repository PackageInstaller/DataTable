namespace Cfg.Commoneffect
{
	public sealed class LiveMemmerCount : IMessage<LiveMemmerCount>, IMessage, IEquatable<LiveMemmerCount>, IDeepCloneable<LiveMemmerCount>, IBufferMessage
	{
		private static readonly MessageParser<LiveMemmerCount> _parser = new MessageParser<LiveMemmerCount>(() => new LiveMemmerCount());

		private UnknownFieldSet _unknownFields;

		public const int MemberCountFieldNumber = 1;

		private int memberCount_;

		[DebuggerNonUserCode]
		public static MessageParser<LiveMemmerCount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2107430259), (2107430211))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.LiveMemmerCount.Descriptor;

		[DebuggerNonUserCode]
		public int MemberCount
		{
			get
			{
				return memberCount_;
			}
			set
			{
				memberCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public LiveMemmerCount()
		{
		}

		[DebuggerNonUserCode]
		public LiveMemmerCount(LiveMemmerCount other)
			: this()
		{
			memberCount_ = other.memberCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public LiveMemmerCount Clone()
		{
			return new LiveMemmerCount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.LiveMemmerCount)(this)).Equals((Cfg.Commoneffect.LiveMemmerCount)(other as LiveMemmerCount));
		}

		[DebuggerNonUserCode]
		public bool Equals(LiveMemmerCount other)
		{
			int num = ((other == null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Commoneffect.LiveMemmerCount)(this)).MemberCount == ((Cfg.Commoneffect.LiveMemmerCount)(other)).MemberCount) ? 0 : 5);
					break;
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((Cfg.Commoneffect.LiveMemmerCount)(this)).MemberCount.GetHashCode();
					goto IL_0048;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoneffect.LiveMemmerCount)(this)).MemberCount != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0048;
					}
					IL_0048:
					num = 3;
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
						goto __obf_state_1117_default;
			__obf_state_1117_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1117_0;
				}
				return;
			__obf_state_1117_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.LiveMemmerCount)(this)).MemberCount));
				goto IL_0050;
			__obf_state_1117_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1117_default:
				{
					if (((Cfg.Commoneffect.LiveMemmerCount)(this)).MemberCount != 0)
					{
						goto __obf_state_1117_2;
					}
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_1117_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.LiveMemmerCount)(this)).MemberCount));
					goto IL_001e;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.LiveMemmerCount)(this)).MemberCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(LiveMemmerCount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1118_default;
			__obf_state_1118_0:
				((Cfg.Commoneffect.LiveMemmerCount)(this)).MemberCount = (((Cfg.Commoneffect.LiveMemmerCount)(other)).MemberCount);
				goto IL_0044;
			__obf_state_1118_default:
				if (((Cfg.Commoneffect.LiveMemmerCount)(other)).MemberCount != 0)
				{
					goto __obf_state_1118_0;
				}
				goto IL_0044;
			__obf_state_1118_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_1118_2;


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
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Commoneffect.LiveMemmerCount)(this)).MemberCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
