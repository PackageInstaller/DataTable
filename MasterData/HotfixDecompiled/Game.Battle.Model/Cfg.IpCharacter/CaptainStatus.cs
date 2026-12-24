namespace Cfg.IpCharacter
{
	public sealed class CaptainStatus : IMessage<CaptainStatus>, IMessage, IEquatable<CaptainStatus>, IDeepCloneable<CaptainStatus>, IBufferMessage
	{
		private static readonly MessageParser<CaptainStatus> _parser = new MessageParser<CaptainStatus>(() => new CaptainStatus());

		private UnknownFieldSet _unknownFields;

		public const int StateIDFieldNumber = 1;

		private int stateID_;

		[DebuggerNonUserCode]
		public static MessageParser<CaptainStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CaptainStatus.Descriptor;

		[DebuggerNonUserCode]
		public int StateID
		{
			get
			{
				return stateID_;
			}
			set
			{
				stateID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CaptainStatus()
		{
		}

		[DebuggerNonUserCode]
		public CaptainStatus(CaptainStatus other)
			: this()
		{
			stateID_ = other.stateID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CaptainStatus Clone()
		{
			return new CaptainStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CaptainStatus)(this)).Equals((Cfg.IpCharacter.CaptainStatus)(other as CaptainStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(CaptainStatus other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.IpCharacter.CaptainStatus)(this)).StateID == ((Cfg.IpCharacter.CaptainStatus)(other)).StateID) ? 2 : 1);
					break;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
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
				case 0:
					num2 ^= ((Cfg.IpCharacter.CaptainStatus)(this)).StateID.GetHashCode();
					goto IL_003e;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CaptainStatus)(this)).StateID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_003e:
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
						goto __obf_state_824_default;
			__obf_state_824_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CaptainStatus)(this)).StateID));
				goto IL_0077;
			__obf_state_824_1:
				if (_unknownFields != null)
				{
					goto __obf_state_824_2;
				}
				return;
			__obf_state_824_default:
				if (((Cfg.IpCharacter.CaptainStatus)(this)).StateID != 0)
				{
					goto __obf_state_824_0;
				}
				goto IL_0077;
			__obf_state_824_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0077:
				goto __obf_state_824_1;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.IpCharacter.CaptainStatus)(this)).StateID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CaptainStatus)(this)).StateID))));
						goto IL_001e;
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
		public void MergeFrom(CaptainStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_825_default;
			__obf_state_825_1:
				((Cfg.IpCharacter.CaptainStatus)(this)).StateID = (((Cfg.IpCharacter.CaptainStatus)(other)).StateID);
				goto IL_001c;
			__obf_state_825_default:
				if (((Cfg.IpCharacter.CaptainStatus)(other)).StateID != 0)
				{
					goto __obf_state_825_1;
				}
				goto IL_001c;
			__obf_state_825_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_825_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((Cfg.IpCharacter.CaptainStatus)(this)).StateID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
