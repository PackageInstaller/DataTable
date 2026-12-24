namespace Cfg.Commoncondition
{
	public sealed class CharacterUnlockRP : IMessage<CharacterUnlockRP>, IMessage, IEquatable<CharacterUnlockRP>, IDeepCloneable<CharacterUnlockRP>, IBufferMessage
	{
		private static readonly MessageParser<CharacterUnlockRP> _parser = new MessageParser<CharacterUnlockRP>(() => new CharacterUnlockRP());

		private UnknownFieldSet _unknownFields;

		public const int MustUnlockFieldNumber = 1;

		private bool mustUnlock_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterUnlockRP> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[80];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CharacterUnlockRP.Descriptor;

		[DebuggerNonUserCode]
		public bool MustUnlock
		{
			get
			{
				return mustUnlock_;
			}
			set
			{
				mustUnlock_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterUnlockRP()
		{
		}

		[DebuggerNonUserCode]
		public CharacterUnlockRP(CharacterUnlockRP other)
			: this()
		{
			mustUnlock_ = other.mustUnlock_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterUnlockRP Clone()
		{
			return new CharacterUnlockRP(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CharacterUnlockRP)(this)).Equals((Cfg.Commoncondition.CharacterUnlockRP)(other as CharacterUnlockRP));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterUnlockRP other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Commoncondition.CharacterUnlockRP)(this)).MustUnlock == ((Cfg.Commoncondition.CharacterUnlockRP)(other)).MustUnlock) ? 4 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Commoncondition.CharacterUnlockRP)(this)).MustUnlock.GetHashCode();
					goto IL_0083;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CharacterUnlockRP)(this)).MustUnlock)
					{
						num = 3;
						continue;
					}
					goto IL_0083;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0083:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Commoncondition.CharacterUnlockRP)(this)).MustUnlock ? ((byte)1) : ((byte)0))) != 0);
					break;
				default:
					if (((Cfg.Commoncondition.CharacterUnlockRP)(this)).MustUnlock)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 1;
			}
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
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CharacterUnlockRP)(this)).MustUnlock)
					{
						num = 3;
						continue;
					}
					goto IL_0038;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						num2 += 2;
						goto IL_0038;
					}
					IL_0038:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterUnlockRP other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1308_default;
			__obf_state_1308_0:
				((Cfg.Commoncondition.CharacterUnlockRP)(this)).MustUnlock = ((((Cfg.Commoncondition.CharacterUnlockRP)(other)).MustUnlock ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0049;
			__obf_state_1308_default:
				if (((Cfg.Commoncondition.CharacterUnlockRP)(other)).MustUnlock)
				{
					goto __obf_state_1308_0;
				}
				goto IL_0049;
			__obf_state_1308_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_1308_2;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Commoncondition.CharacterUnlockRP)(this)).MustUnlock = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
