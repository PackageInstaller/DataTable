namespace Cfg.Commoncondition
{
	public sealed class LiveSuccess : IMessage<LiveSuccess>, IMessage, IEquatable<LiveSuccess>, IDeepCloneable<LiveSuccess>, IBufferMessage
	{
		private static readonly MessageParser<LiveSuccess> _parser = new MessageParser<LiveSuccess>(() => new LiveSuccess());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<LiveSuccess> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.LiveSuccess.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public LiveSuccess()
		{
		}

		[DebuggerNonUserCode]
		public LiveSuccess(LiveSuccess other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public LiveSuccess Clone()
		{
			return new LiveSuccess(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.LiveSuccess)(this)).Equals((Cfg.Commoncondition.LiveSuccess)(other as LiveSuccess));
		}

		[DebuggerNonUserCode]
		public bool Equals(LiveSuccess other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Cfg.Commoncondition.LiveSuccess)(this)).Num == ((Cfg.Commoncondition.LiveSuccess)(other)).Num) ? 5 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 2:
					num = ((other != this) ? 0 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.LiveSuccess)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0069;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((Cfg.Commoncondition.LiveSuccess)(this)).Num.GetHashCode();
					goto IL_0069;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0069:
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
						goto __obf_state_1199_default;
			__obf_state_1199_default:
				if (((Cfg.Commoncondition.LiveSuccess)(this)).Num != 0)
				{
					goto __obf_state_1199_2;
				}
				goto IL_0078;
			__obf_state_1199_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.LiveSuccess)(this)).Num));
				goto IL_0078;
			__obf_state_1199_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1199_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1199_3;
					}
					return;
				}
			IL_0078:
				goto __obf_state_1199_1;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.LiveSuccess)(this)).Num))));
					goto IL_008f;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.LiveSuccess)(this)).Num != 0)
						{
							num = 2;
							continue;
						}
						goto IL_008f;
					}
					IL_008f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(LiveSuccess other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1200_default;
			__obf_state_1200_1:
				((Cfg.Commoncondition.LiveSuccess)(this)).Num = (((Cfg.Commoncondition.LiveSuccess)(other)).Num);
				goto IL_001c;
			__obf_state_1200_default:
				if (((Cfg.Commoncondition.LiveSuccess)(other)).Num != 0)
				{
					goto __obf_state_1200_1;
				}
				goto IL_001c;
			__obf_state_1200_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1200_2;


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
						((Cfg.Commoncondition.LiveSuccess)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
