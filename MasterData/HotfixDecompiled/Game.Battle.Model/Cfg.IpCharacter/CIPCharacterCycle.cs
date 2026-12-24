namespace Cfg.IpCharacter
{
	public sealed class CIPCharacterCycle : IMessage<CIPCharacterCycle>, IMessage, IEquatable<CIPCharacterCycle>, IDeepCloneable<CIPCharacterCycle>, IBufferMessage
	{
		private static readonly MessageParser<CIPCharacterCycle> _parser = new MessageParser<CIPCharacterCycle>(() => new CIPCharacterCycle());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int IpidFieldNumber = 2;

		private static readonly FieldCodec<IPCharacterEnum> _repeated_ipid_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<IPCharacterEnum, int>)((IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, IPCharacterEnum>)((int x) => (IPCharacterEnum)x)));

		private readonly RepeatedField<IPCharacterEnum> ipid_ = new RepeatedField<IPCharacterEnum>();

		[DebuggerNonUserCode]
		public static MessageParser<CIPCharacterCycle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CIPCharacterCycle.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IPCharacterEnum> Ipid => ipid_;

		[DebuggerNonUserCode]
		public CIPCharacterCycle()
		{
		}

		[DebuggerNonUserCode]
		public CIPCharacterCycle(CIPCharacterCycle other)
			: this()
		{
			id_ = other.id_;
			ipid_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipid_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CIPCharacterCycle Clone()
		{
			return new CIPCharacterCycle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CIPCharacterCycle)(this)).Equals((Cfg.IpCharacter.CIPCharacterCycle)(other as CIPCharacterCycle));
		}

		[DebuggerNonUserCode]
		public bool Equals(CIPCharacterCycle other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipid_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipid_))) ? 3 : 6);
					break;
				case 2:
					num = ((other == this) ? 4 : 7);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					num = ((((Cfg.IpCharacter.CIPCharacterCycle)(this)).Id != ((Cfg.IpCharacter.CIPCharacterCycle)(other)).Id) ? 5 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 1:
					num2 ^= ipid_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.IpCharacter.CIPCharacterCycle)(this)).Id.GetHashCode();
					goto IL_0089;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CIPCharacterCycle)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0089;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0089:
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
						goto __obf_state_838_default;
			__obf_state_838_default:
				if (((Cfg.IpCharacter.CIPCharacterCycle)(this)).Id != 0)
				{
					goto __obf_state_838_1;
				}
				goto IL_0026;
			__obf_state_838_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_838_2:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipid_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipid_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_838_3;
				}
				return;
			__obf_state_838_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacterCycle)(this)).Id));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_838_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipid_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipid_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacterCycle)(this)).Id))));
					goto IL_00c8;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.IpCharacter.CIPCharacterCycle)(this)).Id != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00c8;
					}
					IL_00c8:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CIPCharacterCycle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_839_default;
			__obf_state_839_0:
				((Cfg.IpCharacter.CIPCharacterCycle)(this)).Id = (((Cfg.IpCharacter.CIPCharacterCycle)(other)).Id);
				goto IL_0059;
			__obf_state_839_default:
				if (((Cfg.IpCharacter.CIPCharacterCycle)(other)).Id != 0)
				{
					goto __obf_state_839_0;
				}
				goto IL_0059;
			__obf_state_839_2:
				{
					((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipid_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.ipid_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_839_2;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 != (uint)18)
						{
							num = 5;
							continue;
						}
						goto IL_004b;
					case 1:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipid_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipid_codec));
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 0:
						((Cfg.IpCharacter.CIPCharacterCycle)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 2:
						{
							if (num2 != (uint)16)
							{
								num = 3;
								continue;
							}
							goto IL_004b;
						}
						IL_004b:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
