namespace Cfg.Commoncondition
{
	public sealed class CharacterHasStatus : IMessage<CharacterHasStatus>, IMessage, IEquatable<CharacterHasStatus>, IDeepCloneable<CharacterHasStatus>, IBufferMessage
	{
		private static readonly MessageParser<CharacterHasStatus> _parser = new MessageParser<CharacterHasStatus>(() => new CharacterHasStatus());

		private UnknownFieldSet _unknownFields;

		public const int StatusIDFieldNumber = 1;

		private int statusID_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterHasStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-2022886147), (-1018384833))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CharacterHasStatus.Descriptor;

		[DebuggerNonUserCode]
		public int StatusID
		{
			get
			{
				return statusID_;
			}
			set
			{
				statusID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterHasStatus()
		{
		}

		[DebuggerNonUserCode]
		public CharacterHasStatus(CharacterHasStatus other)
			: this()
		{
			statusID_ = other.statusID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterHasStatus Clone()
		{
			return new CharacterHasStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CharacterHasStatus)(this)).Equals((Cfg.Commoncondition.CharacterHasStatus)(other as CharacterHasStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterHasStatus other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 1 : 4);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.CharacterHasStatus)(this)).StatusID == ((Cfg.Commoncondition.CharacterHasStatus)(other)).StatusID) ? 3 : 5);
					break;
				case 3:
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
				case 3:
					num2 ^= ((Cfg.Commoncondition.CharacterHasStatus)(this)).StatusID.GetHashCode();
					goto IL_0026;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CharacterHasStatus)(this)).StatusID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0026:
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
						goto __obf_state_1289_default;
			__obf_state_1289_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1289_1;
				}
				return;
			__obf_state_1289_default:
				if (((Cfg.Commoncondition.CharacterHasStatus)(this)).StatusID != 0)
				{
					goto __obf_state_1289_3;
				}
				goto IL_0030;
			__obf_state_1289_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1289_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterHasStatus)(this)).StatusID));
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_1289_0;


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
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterHasStatus)(this)).StatusID));
					goto IL_00a8;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CharacterHasStatus)(this)).StatusID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a8;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00a8:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterHasStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1290_default;
			__obf_state_1290_default:
				if (((Cfg.Commoncondition.CharacterHasStatus)(other)).StatusID != 0)
				{
					goto __obf_state_1290_0;
				}
				goto IL_001c;
			__obf_state_1290_0:
				((Cfg.Commoncondition.CharacterHasStatus)(this)).StatusID = (((Cfg.Commoncondition.CharacterHasStatus)(other)).StatusID);
				goto IL_001c;
			__obf_state_1290_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1290_1;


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
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((Cfg.Commoncondition.CharacterHasStatus)(this)).StatusID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
