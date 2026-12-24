namespace Cfg.Commoneffect
{
	public sealed class AddStatusEffetInfo : IMessage<AddStatusEffetInfo>, IMessage, IEquatable<AddStatusEffetInfo>, IDeepCloneable<AddStatusEffetInfo>, IBufferMessage
	{
		private static readonly MessageParser<AddStatusEffetInfo> _parser = new MessageParser<AddStatusEffetInfo>(() => new AddStatusEffetInfo());

		private UnknownFieldSet _unknownFields;

		public const int EffectIdFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_effectId_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> effectId_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<AddStatusEffetInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[64];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.AddStatusEffetInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> EffectId => effectId_;

		[DebuggerNonUserCode]
		public AddStatusEffetInfo()
		{
		}

		[DebuggerNonUserCode]
		public AddStatusEffetInfo(AddStatusEffetInfo other)
			: this()
		{
			effectId_ = ((RepeatedField<int>)(other.effectId_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AddStatusEffetInfo Clone()
		{
			return new AddStatusEffetInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.AddStatusEffetInfo)(this)).Equals((Cfg.Commoneffect.AddStatusEffetInfo)(other as AddStatusEffetInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(AddStatusEffetInfo other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 4 : 2);
					break;
				case 4:
					num = ((!((RepeatedField<int>)(effectId_)).Equals((RepeatedField<int>)(other.effectId_))) ? 3 : 0);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= effectId_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_005b:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<int>)(effectId_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_effectId_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(effectId_)).CalculateSize((FieldCodec<int>)(_repeated_effectId_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AddStatusEffetInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(effectId_)).Add((IEnumerable<int>)(other.effectId_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
						if (num2 != (uint)8)
						{
							num = 1;
							continue;
						}
						goto IL_0024;
					case 1:
						if (num2 != (uint)(10))
						{
							num = 4;
							continue;
						}
						goto IL_0024;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						{
							((RepeatedField<int>)(effectId_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_effectId_codec));
							break;
						}
						IL_0024:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
