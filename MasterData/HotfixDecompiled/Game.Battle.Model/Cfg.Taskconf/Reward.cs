namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.Reward.Descriptor;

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
			return ((Cfg.Taskconf.Reward)(this)).Equals((Cfg.Taskconf.Reward)(other as Reward));
		}

		[DebuggerNonUserCode]
		public bool Equals(Reward other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Taskconf.Reward)(this)).Count != ((Cfg.Taskconf.Reward)(other)).Count) ? 4 : 6);
					break;
				case 1:
					num = ((((Cfg.Taskconf.Reward)(this)).ItemId != ((Cfg.Taskconf.Reward)(other)).ItemId) ? 0 : 7);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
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
				case 1:
					if (((Cfg.Taskconf.Reward)(this)).Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0091;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.Reward)(this)).ItemId.GetHashCode()));
					goto IL_0086;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Taskconf.Reward)(this)).Count.GetHashCode();
					goto IL_0091;
				default:
					{
						num2 = 1;
						if (((Cfg.Taskconf.Reward)(this)).ItemId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0086;
					}
					IL_0091:
					num = 0;
					continue;
					IL_0086:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					if (((Cfg.Taskconf.Reward)(this)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004f;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.Reward)(this)).Count));
					goto IL_004f;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.Reward)(this)).ItemId));
					break;
				default:
					{
						if (((Cfg.Taskconf.Reward)(this)).ItemId != 0)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_004f:
					num = 0;
					continue;
				}
				num = 2;
			}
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((Cfg.Taskconf.Reward)(this)).Count != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bf;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.Reward)(this)).Count))))));
					goto IL_00bf;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.Reward)(this)).ItemId));
					goto IL_00b4;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.Reward)(this)).ItemId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b4;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00bf:
					num = 4;
					continue;
					IL_00b4:
					num = 2;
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
						goto __obf_state_47_default;
			__obf_state_47_0:
				if (((Cfg.Taskconf.Reward)(other)).Count != 0)
				{
					goto __obf_state_47_2;
				}
				goto IL_0046;
			__obf_state_47_3:
				((Cfg.Taskconf.Reward)(this)).ItemId = (((Cfg.Taskconf.Reward)(other)).ItemId);
				goto IL_0027;
			__obf_state_47_default:
				if (((Cfg.Taskconf.Reward)(other)).ItemId != 0)
				{
					goto __obf_state_47_3;
				}
				goto IL_0027;
			__obf_state_47_2:
				((Cfg.Taskconf.Reward)(this)).Count = (((Cfg.Taskconf.Reward)(other)).Count);
				goto IL_0046;
			__obf_state_47_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_47_1;
			IL_0027:
				goto __obf_state_47_0;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 0 : 4);
						continue;
					case 1:
						((Cfg.Taskconf.Reward)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Taskconf.Reward)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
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
