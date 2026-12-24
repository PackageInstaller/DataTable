namespace Vcm.Protocol
{
	public sealed class FightPatchConfigInfoItem : IMessage<FightPatchConfigInfoItem>, IMessage, IEquatable<FightPatchConfigInfoItem>, IDeepCloneable<FightPatchConfigInfoItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightPatchConfigInfoItem> _parser = new MessageParser<FightPatchConfigInfoItem>(() => new FightPatchConfigInfoItem());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private PatchConfigTypeEnum type_;

		public const int VersionFieldNumber = 2;

		private string version_ = "";

		public const int PatchFieldNumber = 3;

		private ByteString patch_ = ByteString.Empty;

		[DebuggerNonUserCode]
		public static MessageParser<FightPatchConfigInfoItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((392383006), (-392382857))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightPatchConfigInfoItem.Descriptor;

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
		public ByteString Patch
		{
			get
			{
				return patch_;
			}
			set
			{
				patch_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public FightPatchConfigInfoItem()
		{
		}

		[DebuggerNonUserCode]
		public FightPatchConfigInfoItem(FightPatchConfigInfoItem other)
			: this()
		{
			type_ = other.type_;
			version_ = other.version_;
			patch_ = other.patch_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FightPatchConfigInfoItem Clone()
		{
			return new FightPatchConfigInfoItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightPatchConfigInfoItem)(this)).Equals((FightPatchConfigInfoItem)(other as FightPatchConfigInfoItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightPatchConfigInfoItem other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 0 : 6);
					break;
				case 3:
					num = ((!(((FightPatchConfigInfoItem)(this)).Version != ((FightPatchConfigInfoItem)(other)).Version)) ? 8 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 8:
					num = ((ByteString)(((FightPatchConfigInfoItem)(this)).Patch) != (ByteString)(((FightPatchConfigInfoItem)(other)).Patch) ? 1 : 9);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 0:
					num = ((((FightPatchConfigInfoItem)(this)).Type != ((FightPatchConfigInfoItem)(other)).Type) ? 2 : 3);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (((ByteString)(((FightPatchConfigInfoItem)(this)).Patch)).Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_009d;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((FightPatchConfigInfoItem)(this)).Type != PatchConfigTypeEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_00b5;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((FightPatchConfigInfoItem)(this)).Version.GetHashCode();
					goto IL_00e0;
				case 7:
					num2 ^= ((FightPatchConfigInfoItem)(this)).Type.GetHashCode();
					goto IL_00b5;
				case 4:
					num2 = ExprUtility.Xor((num2), (((FightPatchConfigInfoItem)(this)).Patch.GetHashCode()));
					goto IL_009d;
				case 1:
					{
						if (((FightPatchConfigInfoItem)(this)).Version.Length != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00e0;
					}
					IL_00e0:
					num = 0;
					continue;
					IL_009d:
					num = 6;
					continue;
					IL_00b5:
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
						goto __obf_state_285_default;
			__obf_state_285_1:
				if (((FightPatchConfigInfoItem)(this)).Version.Length != 0)
				{
					goto __obf_state_285_4;
				}
				goto IL_00b7;
			__obf_state_285_2:
				if (((ByteString)(((FightPatchConfigInfoItem)(this)).Patch)).Length != 0)
				{
					goto __obf_state_285_0;
				}
				goto IL_0055;
			__obf_state_285_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((FightPatchConfigInfoItem)(this)).Type));
				goto IL_00ac;
			__obf_state_285_6:
				if (_unknownFields != null)
				{
					goto __obf_state_285_3;
				}
				return;
			__obf_state_285_default:
				if (((FightPatchConfigInfoItem)(this)).Type != PatchConfigTypeEnum.None)
				{
					goto __obf_state_285_7;
				}
				goto IL_00ac;
			__obf_state_285_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((FightPatchConfigInfoItem)(this)).Patch));
				goto IL_0055;
			__obf_state_285_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((FightPatchConfigInfoItem)(this)).Version));
				goto IL_00b7;
			__obf_state_285_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0055:
				goto __obf_state_285_6;
			IL_00ac:
				goto __obf_state_285_1;
			IL_00b7:
				goto __obf_state_285_2;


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
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeBytesSize((ByteString)(((FightPatchConfigInfoItem)(this)).Patch))));
					goto IL_0108;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((FightPatchConfigInfoItem)(this)).Type))))));
					goto IL_00be;
				default:
					num2 = 0;
					if (((FightPatchConfigInfoItem)(this)).Type != PatchConfigTypeEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_00be;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (((ByteString)(((FightPatchConfigInfoItem)(this)).Patch)).Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0108;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((FightPatchConfigInfoItem)(this)).Version))));
					goto IL_00c9;
				case 5:
					if (((FightPatchConfigInfoItem)(this)).Version.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00c9;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00c9:
					num = 1;
					continue;
					IL_00be:
					num = 5;
					continue;
					IL_0108:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FightPatchConfigInfoItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_286_default;
			__obf_state_286_5:
				if (((ByteString)(((FightPatchConfigInfoItem)(other)).Patch)).Length != 0)
				{
					goto __obf_state_286_2;
				}
				goto IL_00b7;
			__obf_state_286_0:
				if (((FightPatchConfigInfoItem)(other)).Version.Length != 0)
				{
					goto __obf_state_286_4;
				}
				goto IL_00c2;
			__obf_state_286_default:
				if (((FightPatchConfigInfoItem)(other)).Type != PatchConfigTypeEnum.None)
				{
					goto __obf_state_286_3;
				}
				goto IL_0096;
			__obf_state_286_4:
				((FightPatchConfigInfoItem)(this)).Version = (string)(((FightPatchConfigInfoItem)(other)).Version);
				goto IL_00c2;
			__obf_state_286_2:
				((FightPatchConfigInfoItem)(this)).Patch = (ByteString)(((FightPatchConfigInfoItem)(other)).Patch);
				goto IL_00b7;
			__obf_state_286_3:
				((FightPatchConfigInfoItem)(this)).Type = (PatchConfigTypeEnum)((int)((FightPatchConfigInfoItem)(other)).Type);
				goto IL_0096;
			__obf_state_286_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0096:
				goto __obf_state_286_0;
			IL_00b7:
				goto __obf_state_286_6;
			IL_00c2:
				goto __obf_state_286_5;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((FightPatchConfigInfoItem)(this)).Version = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						num = ((num2 != (uint)(26)) ? 0 : 4);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						((FightPatchConfigInfoItem)(this)).Patch = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 3:
						((FightPatchConfigInfoItem)(this)).Type = (PatchConfigTypeEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 6 : 3);
						continue;
					case 6:
						num = ((num2 == (uint)18) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
