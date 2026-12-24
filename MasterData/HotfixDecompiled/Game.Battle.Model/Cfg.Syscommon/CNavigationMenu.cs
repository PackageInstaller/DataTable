namespace Cfg.Syscommon
{
	public sealed class CNavigationMenu : IMessage<CNavigationMenu>, IMessage, IEquatable<CNavigationMenu>, IDeepCloneable<CNavigationMenu>, IBufferMessage
	{
		private static readonly MessageParser<CNavigationMenu> _parser = new MessageParser<CNavigationMenu>(() => new CNavigationMenu());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private ESystemType type_;

		public const int SequenceFieldNumber = 2;

		private int sequence_;

		[DebuggerNonUserCode]
		public static MessageParser<CNavigationMenu> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Syscommon.CNavigationMenu.Descriptor;

		[DebuggerNonUserCode]
		public ESystemType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Sequence
		{
			get
			{
				return sequence_;
			}
			set
			{
				sequence_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CNavigationMenu()
		{
		}

		[DebuggerNonUserCode]
		public CNavigationMenu(CNavigationMenu other)
			: this()
		{
			type_ = other.type_;
			sequence_ = other.sequence_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CNavigationMenu Clone()
		{
			return new CNavigationMenu(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Syscommon.CNavigationMenu)(this)).Equals((Cfg.Syscommon.CNavigationMenu)(other as CNavigationMenu));
		}

		[DebuggerNonUserCode]
		public bool Equals(CNavigationMenu other)
		{
			int num = ((other == null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Syscommon.CNavigationMenu)(this)).Sequence != ((Cfg.Syscommon.CNavigationMenu)(other)).Sequence) ? 3 : 6);
					break;
				case 4:
					num = ((other != this) ? 5 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Syscommon.CNavigationMenu)(this)).Type == ((Cfg.Syscommon.CNavigationMenu)(other)).Type) ? 1 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 6:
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
					num2 = 1;
					if (((Cfg.Syscommon.CNavigationMenu)(this)).Type != ESystemType.Unknown)
					{
						num = 5;
						continue;
					}
					goto IL_00a3;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CNavigationMenu)(this)).Sequence.GetHashCode()));
					goto IL_0044;
				case 5:
					num2 ^= ((Cfg.Syscommon.CNavigationMenu)(this)).Type.GetHashCode();
					goto IL_00a3;
				case 4:
					{
						if (((Cfg.Syscommon.CNavigationMenu)(this)).Sequence != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0044;
					}
					IL_0044:
					num = 1;
					continue;
					IL_00a3:
					num = 4;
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
						goto __obf_state_369_default;
			__obf_state_369_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_369_default:
				if (((Cfg.Syscommon.CNavigationMenu)(this)).Type != ESystemType.Unknown)
				{
					goto __obf_state_369_4;
				}
				goto IL_0096;
			__obf_state_369_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Syscommon.CNavigationMenu)(this)).Sequence));
				goto IL_0053;
			__obf_state_369_0:
				if (_unknownFields != null)
				{
					goto __obf_state_369_5;
				}
				return;
			__obf_state_369_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Syscommon.CNavigationMenu)(this)).Type));
				goto IL_0096;
			__obf_state_369_1:
				{
					if (((Cfg.Syscommon.CNavigationMenu)(this)).Sequence != 0)
					{
						goto __obf_state_369_2;
					}
					goto IL_0053;
				}
			IL_0096:
				goto __obf_state_369_1;
			IL_0053:
				goto __obf_state_369_0;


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
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Syscommon.CNavigationMenu)(this)).Sequence))));
					goto IL_0080;
				case 2:
					if (((Cfg.Syscommon.CNavigationMenu)(this)).Sequence != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0080;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Syscommon.CNavigationMenu)(this)).Type));
					goto IL_008b;
				default:
					{
						num2 = 0;
						if (((Cfg.Syscommon.CNavigationMenu)(this)).Type != ESystemType.Unknown)
						{
							num = 5;
							continue;
						}
						goto IL_008b;
					}
					IL_0080:
					num = 1;
					continue;
					IL_008b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CNavigationMenu other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_370_default;
			__obf_state_370_default:
				if (((Cfg.Syscommon.CNavigationMenu)(other)).Type != ESystemType.Unknown)
				{
					goto __obf_state_370_1;
				}
				goto IL_0077;
			__obf_state_370_0:
				((Cfg.Syscommon.CNavigationMenu)(this)).Sequence = (((Cfg.Syscommon.CNavigationMenu)(other)).Sequence);
				goto IL_0027;
			__obf_state_370_1:
				((Cfg.Syscommon.CNavigationMenu)(this)).Type = (Cfg.Syscommon.ESystemType)((int)((Cfg.Syscommon.CNavigationMenu)(other)).Type);
				goto IL_0077;
			__obf_state_370_4:
				if (((Cfg.Syscommon.CNavigationMenu)(other)).Sequence != 0)
				{
					goto __obf_state_370_0;
				}
				goto IL_0027;
			__obf_state_370_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0077:
				goto __obf_state_370_4;
			IL_0027:
				goto __obf_state_370_3;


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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						((Cfg.Syscommon.CNavigationMenu)(this)).Type = (Cfg.Syscommon.ESystemType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						((Cfg.Syscommon.CNavigationMenu)(this)).Sequence = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)16) ? 2 : 1);
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
