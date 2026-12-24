namespace Cfg.Logiccondition
{
	public sealed class ConditionRegion : IMessage<ConditionRegion>, IMessage, IEquatable<ConditionRegion>, IDeepCloneable<ConditionRegion>, IBufferMessage
	{
		private static readonly MessageParser<ConditionRegion> _parser = new MessageParser<ConditionRegion>(() => new ConditionRegion());

		private UnknownFieldSet _unknownFields;

		public const int RegionFieldNumber = 1;

		private int region_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionRegion> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[26];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionRegion.Descriptor;

		[DebuggerNonUserCode]
		public int Region
		{
			get
			{
				return region_;
			}
			set
			{
				region_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionRegion()
		{
		}

		[DebuggerNonUserCode]
		public ConditionRegion(ConditionRegion other)
			: this()
		{
			region_ = other.region_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionRegion Clone()
		{
			return new ConditionRegion(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionRegion)(this)).Equals((Cfg.Logiccondition.ConditionRegion)(other as ConditionRegion));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionRegion other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Logiccondition.ConditionRegion)(this)).Region == ((Cfg.Logiccondition.ConditionRegion)(other)).Region) ? 2 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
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
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionRegion)(this)).Region.GetHashCode()));
					goto IL_005c;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Logiccondition.ConditionRegion)(this)).Region != 0)
						{
							num = 0;
							continue;
						}
						goto IL_005c;
					}
					IL_005c:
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
						goto __obf_state_775_default;
			__obf_state_775_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionRegion)(this)).Region));
				goto IL_007b;
			__obf_state_775_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_775_3:
				if (_unknownFields != null)
				{
					goto __obf_state_775_0;
				}
				return;
			__obf_state_775_default:
				{
					if (((Cfg.Logiccondition.ConditionRegion)(this)).Region != 0)
					{
						goto __obf_state_775_2;
					}
					goto IL_007b;
				}
			IL_007b:
				goto __obf_state_775_3;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionRegion)(this)).Region != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003b;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionRegion)(this)).Region));
					goto IL_003b;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_003b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionRegion other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_776_default;
			__obf_state_776_0:
				((Cfg.Logiccondition.ConditionRegion)(this)).Region = (((Cfg.Logiccondition.ConditionRegion)(other)).Region);
				goto IL_0050;
			__obf_state_776_default:
				if (((Cfg.Logiccondition.ConditionRegion)(other)).Region != 0)
				{
					goto __obf_state_776_0;
				}
				goto IL_0050;
			__obf_state_776_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0050:
				goto __obf_state_776_2;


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
					case 2:
						((Cfg.Logiccondition.ConditionRegion)(this)).Region = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
