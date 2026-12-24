namespace Cfg.Script
{
	public sealed class AT_BattlePointVfx : IMessage<AT_BattlePointVfx>, IMessage, IEquatable<AT_BattlePointVfx>, IDeepCloneable<AT_BattlePointVfx>, IBufferMessage
	{
		private static readonly MessageParser<AT_BattlePointVfx> _parser = new MessageParser<AT_BattlePointVfx>(() => new AT_BattlePointVfx());

		private UnknownFieldSet _unknownFields;

		public const int VfxPathFieldNumber = 1;

		private string vfxPath_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<AT_BattlePointVfx> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_BattlePointVfx.Descriptor;

		[DebuggerNonUserCode]
		public string VfxPath
		{
			get
			{
				return vfxPath_;
			}
			set
			{
				vfxPath_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public AT_BattlePointVfx()
		{
		}

		[DebuggerNonUserCode]
		public AT_BattlePointVfx(AT_BattlePointVfx other)
			: this()
		{
			vfxPath_ = other.vfxPath_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_BattlePointVfx Clone()
		{
			return new AT_BattlePointVfx(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_BattlePointVfx)(this)).Equals((Cfg.Script.AT_BattlePointVfx)(other as AT_BattlePointVfx));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_BattlePointVfx other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((((Cfg.Script.AT_BattlePointVfx)(this)).VfxPath != ((Cfg.Script.AT_BattlePointVfx)(other)).VfxPath) ? 4 : 0);
					break;
				case 5:
					num = ((other != this) ? 2 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Script.AT_BattlePointVfx)(this)).VfxPath.GetHashCode();
					goto IL_0075;
				default:
					num2 = 1;
					if (((Cfg.Script.AT_BattlePointVfx)(this)).VfxPath.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0075;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0075:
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
						goto __obf_state_463_default;
			__obf_state_463_2:
				if (_unknownFields != null)
				{
					goto __obf_state_463_1;
				}
				return;
			__obf_state_463_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Script.AT_BattlePointVfx)(this)).VfxPath));
				goto IL_0062;
			__obf_state_463_default:
				if (((Cfg.Script.AT_BattlePointVfx)(this)).VfxPath.Length != 0)
				{
					goto __obf_state_463_3;
				}
				goto IL_0062;
			__obf_state_463_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0062:
				goto __obf_state_463_2;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.AT_BattlePointVfx)(this)).VfxPath.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a4;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Script.AT_BattlePointVfx)(this)).VfxPath));
						goto IL_00a4;
					}
					IL_00a4:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_BattlePointVfx other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_464_default;
			__obf_state_464_default:
				if (((Cfg.Script.AT_BattlePointVfx)(other)).VfxPath.Length != 0)
				{
					goto __obf_state_464_1;
				}
				goto IL_0040;
			__obf_state_464_1:
				((Cfg.Script.AT_BattlePointVfx)(this)).VfxPath = (string)(((Cfg.Script.AT_BattlePointVfx)(other)).VfxPath);
				goto IL_0040;
			__obf_state_464_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0040:
				goto __obf_state_464_2;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					case 2:
						((Cfg.Script.AT_BattlePointVfx)(this)).VfxPath = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
