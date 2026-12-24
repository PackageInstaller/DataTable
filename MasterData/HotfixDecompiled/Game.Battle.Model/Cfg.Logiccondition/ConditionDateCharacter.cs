namespace Cfg.Logiccondition
{
	public sealed class ConditionDateCharacter : IMessage<ConditionDateCharacter>, IMessage, IEquatable<ConditionDateCharacter>, IDeepCloneable<ConditionDateCharacter>, IBufferMessage
	{
		private static readonly MessageParser<ConditionDateCharacter> _parser = new MessageParser<ConditionDateCharacter>(() => new ConditionDateCharacter());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionDateCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionDateCharacter.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionDateCharacter()
		{
		}

		[DebuggerNonUserCode]
		public ConditionDateCharacter(ConditionDateCharacter other)
			: this()
		{
			ipID_ = other.ipID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionDateCharacter Clone()
		{
			return new ConditionDateCharacter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionDateCharacter)(this)).Equals((Cfg.Logiccondition.ConditionDateCharacter)(other as ConditionDateCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionDateCharacter other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionDateCharacter)(this)).IpID == ((Cfg.Logiccondition.ConditionDateCharacter)(other)).IpID) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 3 : 1);
					break;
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Logiccondition.ConditionDateCharacter)(this)).IpID.GetHashCode();
					goto IL_0098;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Logiccondition.ConditionDateCharacter)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 3;
							continue;
						}
						goto IL_0098;
					}
					IL_0098:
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
						goto __obf_state_761_default;
			__obf_state_761_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionDateCharacter)(this)).IpID));
				goto IL_008d;
			__obf_state_761_2:
				if (_unknownFields != null)
				{
					goto __obf_state_761_1;
				}
				return;
			__obf_state_761_default:
				if (((Cfg.Logiccondition.ConditionDateCharacter)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_761_3;
				}
				goto IL_008d;
			__obf_state_761_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008d:
				goto __obf_state_761_2;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionDateCharacter)(this)).IpID))))));
					goto IL_007c;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Logiccondition.ConditionDateCharacter)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 3;
							continue;
						}
						goto IL_007c;
					}
					IL_007c:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionDateCharacter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_762_default;
			__obf_state_762_1:
				((Cfg.Logiccondition.ConditionDateCharacter)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionDateCharacter)(other)).IpID);
				goto IL_0045;
			__obf_state_762_default:
				if (((Cfg.Logiccondition.ConditionDateCharacter)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_762_1;
				}
				goto IL_0045;
			__obf_state_762_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0045:
				goto __obf_state_762_2;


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
					case 1:
						((Cfg.Logiccondition.ConditionDateCharacter)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
