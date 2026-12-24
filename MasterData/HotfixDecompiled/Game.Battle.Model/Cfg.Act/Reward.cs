namespace Cfg.Act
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Act.Reward.Descriptor;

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
			return ((Cfg.Act.Reward)(this)).Equals((Cfg.Act.Reward)(other as Reward));
		}

		[DebuggerNonUserCode]
		public bool Equals(Reward other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 4 : 1);
					break;
				case 7:
					num = ((((Cfg.Act.Reward)(this)).Count == ((Cfg.Act.Reward)(other)).Count) ? 6 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Act.Reward)(this)).ItemId == ((Cfg.Act.Reward)(other)).ItemId) ? 7 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 6:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Act.Reward)(this)).ItemId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0055;
				case 2:
					num2 ^= ((Cfg.Act.Reward)(this)).Count.GetHashCode();
					goto IL_008c;
				case 1:
					if (((Cfg.Act.Reward)(this)).Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008c;
				case 3:
					num2 ^= ((Cfg.Act.Reward)(this)).ItemId.GetHashCode();
					goto IL_0055;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0055:
					num = 1;
					continue;
					IL_008c:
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
						goto __obf_state_1467_default;
			__obf_state_1467_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Act.Reward)(this)).Count));
				goto IL_006d;
			__obf_state_1467_5:
				if (((Cfg.Act.Reward)(this)).Count != 0)
				{
					goto __obf_state_1467_1;
				}
				goto IL_006d;
			__obf_state_1467_default:
				if (((Cfg.Act.Reward)(this)).ItemId != 0)
				{
					goto __obf_state_1467_3;
				}
				goto IL_00d4;
			__obf_state_1467_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1467_2;
				}
				return;
			__obf_state_1467_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Act.Reward)(this)).ItemId));
				goto IL_00d4;
			__obf_state_1467_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_006d:
				goto __obf_state_1467_0;
			IL_00d4:
				goto __obf_state_1467_5;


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
				default:
					num2 = 0;
					if (((Cfg.Act.Reward)(this)).ItemId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Act.Reward)(this)).ItemId));
					goto IL_0026;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Act.Reward)(this)).Count))))));
					goto IL_0059;
				case 5:
					if (((Cfg.Act.Reward)(this)).Count != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0059;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0059:
					num = 1;
					continue;
					IL_0026:
					num = 5;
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
						goto __obf_state_1468_default;
			__obf_state_1468_0:
				((Cfg.Act.Reward)(this)).Count = (((Cfg.Act.Reward)(other)).Count);
				goto IL_0098;
			__obf_state_1468_default:
				if (((Cfg.Act.Reward)(other)).ItemId != 0)
				{
					goto __obf_state_1468_3;
				}
				goto IL_0024;
			__obf_state_1468_2:
				if (((Cfg.Act.Reward)(other)).Count != 0)
				{
					goto __obf_state_1468_0;
				}
				goto IL_0098;
			__obf_state_1468_3:
				((Cfg.Act.Reward)(this)).ItemId = (((Cfg.Act.Reward)(other)).ItemId);
				goto IL_0024;
			__obf_state_1468_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_1468_1;
			IL_0024:
				goto __obf_state_1468_2;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 0:
						((Cfg.Act.Reward)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Act.Reward)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						num = ((num2 != (uint)16) ? 4 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
