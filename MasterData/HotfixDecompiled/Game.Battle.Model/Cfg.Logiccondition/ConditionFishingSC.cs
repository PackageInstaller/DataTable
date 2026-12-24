namespace Cfg.Logiccondition
{
	public sealed class ConditionFishingSC : IMessage<ConditionFishingSC>, IMessage, IEquatable<ConditionFishingSC>, IDeepCloneable<ConditionFishingSC>, IBufferMessage
	{
		private static readonly MessageParser<ConditionFishingSC> _parser = new MessageParser<ConditionFishingSC>(() => new ConditionFishingSC());

		private UnknownFieldSet _unknownFields;

		public const int MustFishingFieldNumber = 1;

		private bool mustFishing_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionFishingSC> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((-883016648), (883016679))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionFishingSC.Descriptor;

		[DebuggerNonUserCode]
		public bool MustFishing
		{
			get
			{
				return mustFishing_;
			}
			set
			{
				mustFishing_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionFishingSC()
		{
		}

		[DebuggerNonUserCode]
		public ConditionFishingSC(ConditionFishingSC other)
			: this()
		{
			mustFishing_ = other.mustFishing_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionFishingSC Clone()
		{
			return new ConditionFishingSC(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionFishingSC)(this)).Equals((Cfg.Logiccondition.ConditionFishingSC)(other as ConditionFishingSC));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionFishingSC other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionFishingSC)(this)).MustFishing == ((Cfg.Logiccondition.ConditionFishingSC)(other)).MustFishing) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 4 : 1);
					break;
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
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionFishingSC)(this)).MustFishing)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 0:
					num2 ^= ((Cfg.Logiccondition.ConditionFishingSC)(this)).MustFishing.GetHashCode();
					goto IL_0039;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0039:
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
						goto __obf_state_782_default;
			__obf_state_782_default:
				if (((Cfg.Logiccondition.ConditionFishingSC)(this)).MustFishing)
				{
					goto __obf_state_782_2;
				}
				goto IL_0045;
			__obf_state_782_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Logiccondition.ConditionFishingSC)(this)).MustFishing ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0045;
			__obf_state_782_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_782_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_782_0;
					}
					return;
				}
			IL_0045:
				goto __obf_state_782_3;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0040;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Logiccondition.ConditionFishingSC)(this)).MustFishing)
						{
							num = 2;
							continue;
						}
						goto IL_0040;
					}
					IL_0040:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionFishingSC other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_783_default;
			__obf_state_783_default:
				if (((Cfg.Logiccondition.ConditionFishingSC)(other)).MustFishing)
				{
					goto __obf_state_783_1;
				}
				goto IL_0024;
			__obf_state_783_1:
				((Cfg.Logiccondition.ConditionFishingSC)(this)).MustFishing = ((((Cfg.Logiccondition.ConditionFishingSC)(other)).MustFishing ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0024;
			__obf_state_783_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_783_2;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((Cfg.Logiccondition.ConditionFishingSC)(this)).MustFishing = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
