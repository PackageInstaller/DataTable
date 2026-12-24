namespace Cfg.Logiccondition
{
	public sealed class ConditionAccountGender : IMessage<ConditionAccountGender>, IMessage, IEquatable<ConditionAccountGender>, IDeepCloneable<ConditionAccountGender>, IBufferMessage
	{
		private static readonly MessageParser<ConditionAccountGender> _parser = new MessageParser<ConditionAccountGender>(() => new ConditionAccountGender());

		private UnknownFieldSet _unknownFields;

		public const int GenderFieldNumber = 1;

		private int gender_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionAccountGender> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1705688535), (-2088206810))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionAccountGender.Descriptor;

		[DebuggerNonUserCode]
		public int Gender
		{
			get
			{
				return gender_;
			}
			set
			{
				gender_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionAccountGender()
		{
		}

		[DebuggerNonUserCode]
		public ConditionAccountGender(ConditionAccountGender other)
			: this()
		{
			gender_ = other.gender_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionAccountGender Clone()
		{
			return new ConditionAccountGender(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionAccountGender)(this)).Equals((Cfg.Logiccondition.ConditionAccountGender)(other as ConditionAccountGender));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionAccountGender other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 1 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionAccountGender)(this)).Gender != ((Cfg.Logiccondition.ConditionAccountGender)(other)).Gender) ? 3 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Logiccondition.ConditionAccountGender)(this)).Gender != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionAccountGender)(this)).Gender.GetHashCode();
					goto IL_001e;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_001e:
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
						goto __obf_state_769_default;
			__obf_state_769_1:
				if (_unknownFields != null)
				{
					goto __obf_state_769_2;
				}
				return;
			__obf_state_769_default:
				if (((Cfg.Logiccondition.ConditionAccountGender)(this)).Gender != 0)
				{
					goto __obf_state_769_0;
				}
				goto IL_0040;
			__obf_state_769_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionAccountGender)(this)).Gender));
				goto IL_0040;
			__obf_state_769_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0040:
				goto __obf_state_769_1;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionAccountGender)(this)).Gender != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0079;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionAccountGender)(this)).Gender));
						goto IL_0079;
					}
					IL_0079:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionAccountGender other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_770_default;
			__obf_state_770_0:
				((Cfg.Logiccondition.ConditionAccountGender)(this)).Gender = (((Cfg.Logiccondition.ConditionAccountGender)(other)).Gender);
				goto IL_002a;
			__obf_state_770_default:
				if (((Cfg.Logiccondition.ConditionAccountGender)(other)).Gender != 0)
				{
					goto __obf_state_770_0;
				}
				goto IL_002a;
			__obf_state_770_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002a:
				goto __obf_state_770_1;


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
						((Cfg.Logiccondition.ConditionAccountGender)(this)).Gender = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
