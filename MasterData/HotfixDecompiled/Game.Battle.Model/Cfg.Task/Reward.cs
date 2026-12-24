namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.Reward.Descriptor;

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
			return ((Cfg.Task.Reward)(this)).Equals((Cfg.Task.Reward)(other as Reward));
		}

		[DebuggerNonUserCode]
		public bool Equals(Reward other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 1 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Task.Reward)(this)).ItemId != ((Cfg.Task.Reward)(other)).ItemId) ? 4 : 0);
					break;
				case 7:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Task.Reward)(this)).Count == ((Cfg.Task.Reward)(other)).Count) ? 3 : 2);
					break;
				case 3:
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
					num2 ^= ((Cfg.Task.Reward)(this)).Count.GetHashCode();
					goto IL_0062;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Task.Reward)(this)).ItemId.GetHashCode();
					goto IL_0072;
				case 4:
					if (((Cfg.Task.Reward)(this)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0062;
				default:
					{
						num2 = 1;
						if (((Cfg.Task.Reward)(this)).ItemId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0072;
					}
					IL_0072:
					num = 4;
					continue;
					IL_0062:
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
						goto __obf_state_256_default;
			__obf_state_256_4:
				if (_unknownFields != null)
				{
					goto __obf_state_256_1;
				}
				return;
			__obf_state_256_default:
				if (((Cfg.Task.Reward)(this)).ItemId != 0)
				{
					goto __obf_state_256_2;
				}
				goto IL_007a;
			__obf_state_256_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.Reward)(this)).Count));
				goto IL_00b5;
			__obf_state_256_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.Reward)(this)).ItemId));
				goto IL_007a;
			__obf_state_256_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_256_0:
				{
					if (((Cfg.Task.Reward)(this)).Count != 0)
					{
						goto __obf_state_256_5;
					}
					goto IL_00b5;
				}
			IL_007a:
				goto __obf_state_256_0;
			IL_00b5:
				goto __obf_state_256_4;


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
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.Reward)(this)).Count))));
					goto IL_00ae;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.Reward)(this)).ItemId))))));
					goto IL_00fe;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((Cfg.Task.Reward)(this)).Count != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ae;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Task.Reward)(this)).ItemId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00fe;
					}
					IL_00ae:
					num = 1;
					continue;
					IL_00fe:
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
						goto __obf_state_257_default;
			__obf_state_257_2:
				if (((Cfg.Task.Reward)(other)).Count != 0)
				{
					goto __obf_state_257_0;
				}
				goto IL_006d;
			__obf_state_257_default:
				if (((Cfg.Task.Reward)(other)).ItemId != 0)
				{
					goto __obf_state_257_1;
				}
				goto IL_007d;
			__obf_state_257_1:
				((Cfg.Task.Reward)(this)).ItemId = (((Cfg.Task.Reward)(other)).ItemId);
				goto IL_007d;
			__obf_state_257_0:
				((Cfg.Task.Reward)(this)).Count = (((Cfg.Task.Reward)(other)).Count);
				goto IL_006d;
			__obf_state_257_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006d:
				goto __obf_state_257_3;
			IL_007d:
				goto __obf_state_257_2;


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
					case 2:
						((Cfg.Task.Reward)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						((Cfg.Task.Reward)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 5 : 2);
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
