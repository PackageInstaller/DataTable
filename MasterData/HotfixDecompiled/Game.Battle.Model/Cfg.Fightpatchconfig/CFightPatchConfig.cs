namespace Cfg.Fightpatchconfig
{
	public sealed class CFightPatchConfig : IMessage<CFightPatchConfig>, IMessage, IEquatable<CFightPatchConfig>, IDeepCloneable<CFightPatchConfig>, IBufferMessage
	{
		private static readonly MessageParser<CFightPatchConfig> _parser = new MessageParser<CFightPatchConfig>(() => new CFightPatchConfig());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private PatchConfigTypeEnum type_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int VersionFieldNumber = 3;

		private string version_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CFightPatchConfig> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgFightpatchconfigReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CFightPatchConfig.Descriptor;

		[DebuggerNonUserCode]
		public PatchConfigTypeEnum Type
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
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Version
		{
			get
			{
				return version_;
			}
			set
			{
				version_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CFightPatchConfig()
		{
		}

		[DebuggerNonUserCode]
		public CFightPatchConfig(CFightPatchConfig other)
			: this()
		{
			type_ = other.type_;
			name_ = other.name_;
			version_ = other.version_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CFightPatchConfig Clone()
		{
			return new CFightPatchConfig(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CFightPatchConfig)(this)).Equals((CFightPatchConfig)(other as CFightPatchConfig));
		}

		[DebuggerNonUserCode]
		public bool Equals(CFightPatchConfig other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!(((CFightPatchConfig)(this)).Name != ((CFightPatchConfig)(other)).Name)) ? 9 : 8);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((CFightPatchConfig)(this)).Type == ((CFightPatchConfig)(other)).Type) ? 7 : 4);
					break;
				case 9:
					num = ((((CFightPatchConfig)(this)).Version != ((CFightPatchConfig)(other)).Version) ? 1 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 6 : 0);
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
				default:
					num2 = 1;
					if (((CFightPatchConfig)(this)).Type != PatchConfigTypeEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_00bf;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((CFightPatchConfig)(this)).Name.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0135;
				case 7:
					num2 = ExprUtility.Xor((num2), (((CFightPatchConfig)(this)).Name.GetHashCode()));
					goto IL_0135;
				case 1:
					if (((CFightPatchConfig)(this)).Version.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_010c;
				case 4:
					num2 ^= ((CFightPatchConfig)(this)).Version.GetHashCode();
					goto IL_010c;
				case 2:
					{
						num2 ^= ((CFightPatchConfig)(this)).Type.GetHashCode();
						goto IL_00bf;
					}
					IL_00bf:
					num = 5;
					continue;
					IL_010c:
					num = 6;
					continue;
					IL_0135:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CFightPatchConfig)(this)).Name));
					break;
				case 1:
					if (((CFightPatchConfig)(this)).Version.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0155;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CFightPatchConfig)(this)).Version));
					goto IL_0155;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CFightPatchConfig)(this)).Type));
					goto IL_0087;
				case 4:
					if (((CFightPatchConfig)(this)).Name.Length != 0)
					{
						num = 7;
						continue;
					}
					break;
				default:
					{
						if (((CFightPatchConfig)(this)).Type != PatchConfigTypeEnum.None)
						{
							num = 2;
							continue;
						}
						goto IL_0087;
					}
					IL_0087:
					num = 4;
					continue;
					IL_0155:
					num = 6;
					continue;
				}
				num = 1;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CFightPatchConfig)(this)).Version));
					goto IL_0164;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CFightPatchConfig)(this)).Type != PatchConfigTypeEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_0036;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CFightPatchConfig)(this)).Name))));
					goto IL_00fa;
				case 0:
					if (((CFightPatchConfig)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00fa;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					if (((CFightPatchConfig)(this)).Version.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0164;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CFightPatchConfig)(this)).Type));
						goto IL_0036;
					}
					IL_0164:
					num = 3;
					continue;
					IL_0036:
					num = 0;
					continue;
					IL_00fa:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CFightPatchConfig other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_879_default;
			__obf_state_879_0:
				((CFightPatchConfig)(this)).Name = (string)(((CFightPatchConfig)(other)).Name);
				goto IL_007d;
			__obf_state_879_default:
				if (((CFightPatchConfig)(other)).Type != PatchConfigTypeEnum.None)
				{
					goto __obf_state_879_6;
				}
				goto IL_009b;
			__obf_state_879_2:
				if (((CFightPatchConfig)(other)).Version.Length != 0)
				{
					goto __obf_state_879_4;
				}
				goto IL_002c;
			__obf_state_879_6:
				((CFightPatchConfig)(this)).Type = (PatchConfigTypeEnum)((int)((CFightPatchConfig)(other)).Type);
				goto IL_009b;
			__obf_state_879_4:
				((CFightPatchConfig)(this)).Version = (string)(((CFightPatchConfig)(other)).Version);
				goto IL_002c;
			__obf_state_879_1:
				if (((CFightPatchConfig)(other)).Name.Length != 0)
				{
					goto __obf_state_879_0;
				}
				goto IL_007d;
			__obf_state_879_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_879_1;
			IL_002c:
				goto __obf_state_879_3;
			IL_007d:
				goto __obf_state_879_2;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 6:
						((CFightPatchConfig)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)(26)) ? 3 : 0);
						continue;
					default:
						num = ((num2 != (uint)8) ? 7 : 5);
						continue;
					case 7:
						num = ((num2 == (uint)18) ? 6 : 1);
						continue;
					case 5:
						((CFightPatchConfig)(this)).Type = (PatchConfigTypeEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((CFightPatchConfig)(this)).Version = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
