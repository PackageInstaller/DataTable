namespace Cfg.Actbless
{
	public sealed class Reward : IMessage<Reward>, IMessage, IEquatable<Reward>, IDeepCloneable<Reward>, IBufferMessage
	{
		private static readonly MessageParser<Reward> _parser = new MessageParser<Reward>(() => new Reward());

		private UnknownFieldSet _unknownFields;

		public const int ItemIdFieldNumber = 1;

		private int itemId_;

		public const int CountFieldNumber = 2;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<Reward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Actbless.Reward.Descriptor;

		[DebuggerNonUserCode]
		public int ItemId
		{
			get
			{
				return itemId_;
			}
			set
			{
				itemId_ = value;
			}
		}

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
		public Reward()
		{
		}

		[DebuggerNonUserCode]
		public Reward(Reward other)
			: this()
		{
			itemId_ = other.itemId_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Reward Clone()
		{
			return new Reward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Actbless.Reward)(this)).Equals((Cfg.Actbless.Reward)(other as Reward));
		}

		[DebuggerNonUserCode]
		public bool Equals(Reward other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 3 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Actbless.Reward)(this)).ItemId != ((Cfg.Actbless.Reward)(other)).ItemId) ? 6 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Actbless.Reward)(this)).Count == ((Cfg.Actbless.Reward)(other)).Count) ? 7 : 2);
					break;
				case 7:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Actbless.Reward)(this)).Count.GetHashCode();
					goto IL_0091;
				case 4:
					num2 ^= ((Cfg.Actbless.Reward)(this)).ItemId.GetHashCode();
					goto IL_009c;
				case 1:
					if (((Cfg.Actbless.Reward)(this)).Count != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0091;
				default:
					{
						num2 = 1;
						if (((Cfg.Actbless.Reward)(this)).ItemId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_009c;
					}
					IL_009c:
					num = 1;
					continue;
					IL_0091:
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
						goto __obf_state_1455_default;
			__obf_state_1455_default:
				if (((Cfg.Actbless.Reward)(this)).ItemId != 0)
				{
					goto __obf_state_1455_5;
				}
				goto IL_0090;
			__obf_state_1455_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Actbless.Reward)(this)).ItemId));
				goto IL_0090;
			__obf_state_1455_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1455_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Actbless.Reward)(this)).Count));
				goto IL_0075;
			__obf_state_1455_2:
				if (((Cfg.Actbless.Reward)(this)).Count != 0)
				{
					goto __obf_state_1455_4;
				}
				goto IL_0075;
			__obf_state_1455_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1455_0;
					}
					return;
				}
			IL_0090:
				goto __obf_state_1455_2;
			IL_0075:
				goto __obf_state_1455_1;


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
				case 4:
					if (((Cfg.Actbless.Reward)(this)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0029;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Actbless.Reward)(this)).ItemId));
					goto IL_0040;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Actbless.Reward)(this)).Count));
					goto IL_0029;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Actbless.Reward)(this)).ItemId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0040;
					}
					IL_0029:
					num = 0;
					continue;
					IL_0040:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Reward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1456_default;
			__obf_state_1456_1:
				if (((Cfg.Actbless.Reward)(other)).Count != 0)
				{
					goto __obf_state_1456_3;
				}
				goto IL_0044;
			__obf_state_1456_0:
				((Cfg.Actbless.Reward)(this)).ItemId = (((Cfg.Actbless.Reward)(other)).ItemId);
				goto IL_0054;
			__obf_state_1456_default:
				if (((Cfg.Actbless.Reward)(other)).ItemId != 0)
				{
					goto __obf_state_1456_0;
				}
				goto IL_0054;
			__obf_state_1456_3:
				((Cfg.Actbless.Reward)(this)).Count = (((Cfg.Actbless.Reward)(other)).Count);
				goto IL_0044;
			__obf_state_1456_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_1456_4;
			IL_0054:
				goto __obf_state_1456_1;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Actbless.Reward)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					case 3:
						((Cfg.Actbless.Reward)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
