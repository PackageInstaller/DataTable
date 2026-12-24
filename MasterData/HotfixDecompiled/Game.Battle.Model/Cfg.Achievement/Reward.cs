namespace Cfg.Achievement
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAchievementReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Achievement.Reward.Descriptor;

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
			return ((Cfg.Achievement.Reward)(this)).Equals((Cfg.Achievement.Reward)(other as Reward));
		}

		[DebuggerNonUserCode]
		public bool Equals(Reward other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Achievement.Reward)(this)).Count == ((Cfg.Achievement.Reward)(other)).Count) ? 6 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Achievement.Reward)(this)).ItemId == ((Cfg.Achievement.Reward)(other)).ItemId) ? 2 : 1);
					break;
				case 0:
					num = ((other == this) ? 3 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Achievement.Reward)(this)).Count != 0)
					{
						num = 5;
						continue;
					}
					goto IL_007d;
				case 0:
					num2 ^= ((Cfg.Achievement.Reward)(this)).ItemId.GetHashCode();
					goto IL_00b6;
				default:
					num2 = 1;
					if (((Cfg.Achievement.Reward)(this)).ItemId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b6;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						num2 ^= ((Cfg.Achievement.Reward)(this)).Count.GetHashCode();
						goto IL_007d;
					}
					IL_007d:
					num = 1;
					continue;
					IL_00b6:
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
						goto __obf_state_1473_default;
			__obf_state_1473_4:
				if (((Cfg.Achievement.Reward)(this)).Count != 0)
				{
					goto __obf_state_1473_0;
				}
				goto IL_0040;
			__obf_state_1473_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1473_2;
				}
				return;
			__obf_state_1473_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Achievement.Reward)(this)).Count));
				goto IL_0040;
			__obf_state_1473_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Achievement.Reward)(this)).ItemId));
				goto IL_00d2;
			__obf_state_1473_default:
				if (((Cfg.Achievement.Reward)(this)).ItemId != 0)
				{
					goto __obf_state_1473_5;
				}
				goto IL_00d2;
			__obf_state_1473_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00d2:
				goto __obf_state_1473_4;
			IL_0040:
				goto __obf_state_1473_3;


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
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Achievement.Reward)(this)).ItemId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c3;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Achievement.Reward)(this)).Count));
					goto IL_00db;
				case 3:
					if (((Cfg.Achievement.Reward)(this)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00db;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Achievement.Reward)(this)).ItemId))));
						goto IL_00c3;
					}
					IL_00c3:
					num = 3;
					continue;
					IL_00db:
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
						goto __obf_state_1474_default;
			__obf_state_1474_default:
				if (((Cfg.Achievement.Reward)(other)).ItemId != 0)
				{
					goto __obf_state_1474_4;
				}
				goto IL_009b;
			__obf_state_1474_2:
				((Cfg.Achievement.Reward)(this)).Count = (((Cfg.Achievement.Reward)(other)).Count);
				goto IL_0068;
			__obf_state_1474_0:
				if (((Cfg.Achievement.Reward)(other)).Count != 0)
				{
					goto __obf_state_1474_2;
				}
				goto IL_0068;
			__obf_state_1474_4:
				((Cfg.Achievement.Reward)(this)).ItemId = (((Cfg.Achievement.Reward)(other)).ItemId);
				goto IL_009b;
			__obf_state_1474_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_1474_0;
			IL_0068:
				goto __obf_state_1474_1;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Achievement.Reward)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 0);
						continue;
					case 2:
						((Cfg.Achievement.Reward)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 2);
						continue;
					case 1:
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
