namespace Cfg.Character
{
	public sealed class CPuppet : IMessage<CPuppet>, IMessage, IEquatable<CPuppet>, IDeepCloneable<CPuppet>, IBufferMessage
	{
		private static readonly MessageParser<CPuppet> _parser = new MessageParser<CPuppet>(() => new CPuppet());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int TagsFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Tag.ETagId> _repeated_tags_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.Tag.ETagId, int>)((Func<global::Cfg.Tag.ETagId, int>)((global::Cfg.Tag.ETagId x) => (int)x)), (Func<int, Cfg.Tag.ETagId>)((Func<int, global::Cfg.Tag.ETagId>)((int x) => (global::Cfg.Tag.ETagId)x)));

		private readonly RepeatedField<global::Cfg.Tag.ETagId> tags_ = new RepeatedField<global::Cfg.Tag.ETagId>();

		public const int EditorNameFieldNumber = 3;

		private string editorName_ = "";

		public const int NameFieldNumber = 6;

		private string name_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CPuppet> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCharacterReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Character.CPuppet.Descriptor;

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
		public RepeatedField<global::Cfg.Tag.ETagId> Tags => tags_;

		[DebuggerNonUserCode]
		public string EditorName
		{
			get
			{
				return editorName_;
			}
			set
			{
				editorName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public CPuppet()
		{
		}

		[DebuggerNonUserCode]
		public CPuppet(CPuppet other)
			: this()
		{
			id_ = other.id_;
			tags_ = ((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)).Clone();
			editorName_ = other.editorName_;
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPuppet Clone()
		{
			return new CPuppet(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Character.CPuppet)(this)).Equals((Cfg.Character.CPuppet)(other as CPuppet));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPuppet other)
		{
			int num = ((other != null) ? 5 : 0);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((!(((Cfg.Character.CPuppet)(this)).EditorName != ((Cfg.Character.CPuppet)(other)).EditorName)) ? 2 : 9);
					break;
				case 6:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Character.CPuppet)(this)).Id == ((Cfg.Character.CPuppet)(other)).Id) ? 7 : 11);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 4 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 7:
					num = (((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Equals((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)) ? 8 : 3);
					break;
				case 2:
					num = ((((Cfg.Character.CPuppet)(this)).Name != ((Cfg.Character.CPuppet)(other)).Name) ? 10 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Character.CPuppet)(this)).Id.GetHashCode()));
					goto IL_0096;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Character.CPuppet)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Character.CPuppet)(this)).EditorName.GetHashCode()));
					goto IL_010c;
				case 6:
					num2 ^= ((Cfg.Character.CPuppet)(this)).Name.GetHashCode();
					goto IL_0101;
				case 4:
					num2 ^= tags_.GetHashCode();
					if (((Cfg.Character.CPuppet)(this)).EditorName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010c;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					{
						if (((Cfg.Character.CPuppet)(this)).Name.Length != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0101;
					}
					IL_0096:
					num = 4;
					continue;
					IL_0101:
					num = 5;
					continue;
					IL_010c:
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
						goto __obf_state_1385_default;
			__obf_state_1385_6:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
				if (((Cfg.Character.CPuppet)(this)).EditorName.Length != 0)
				{
					goto __obf_state_1385_5;
				}
				goto IL_00be;
			__obf_state_1385_default:
				if (((Cfg.Character.CPuppet)(this)).Id != 0)
				{
					goto __obf_state_1385_2;
				}
				goto IL_00f7;
			__obf_state_1385_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CPuppet)(this)).Name));
				goto IL_002e;
			__obf_state_1385_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CPuppet)(this)).EditorName));
				goto IL_00be;
			__obf_state_1385_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1385_3;
				}
				return;
			__obf_state_1385_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Character.CPuppet)(this)).Id));
				goto IL_00f7;
			__obf_state_1385_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1385_4:
				{
					if (((Cfg.Character.CPuppet)(this)).Name.Length != 0)
					{
						goto __obf_state_1385_1;
					}
					goto IL_002e;
				}
			IL_00f7:
				goto __obf_state_1385_6;
			IL_002e:
				goto __obf_state_1385_0;
			IL_00be:
				goto __obf_state_1385_4;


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
				default:
					num2 = 0;
					if (((Cfg.Character.CPuppet)(this)).Id != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
				case 7:
					if (((Cfg.Character.CPuppet)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0059;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Character.CPuppet)(this)).Id))))));
					goto IL_0049;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CPuppet)(this)).Name));
					goto IL_0059;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CPuppet)(this)).EditorName));
					goto IL_0061;
				case 4:
					num2 += ((RepeatedField<Cfg.Tag.ETagId>)(tags_)).CalculateSize((FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
					if (((Cfg.Character.CPuppet)(this)).EditorName.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_0059:
					num = 1;
					continue;
					IL_0061:
					num = 7;
					continue;
					IL_0049:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPuppet other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1386_default;
			__obf_state_1386_4:
				((Cfg.Character.CPuppet)(this)).EditorName = (string)(((Cfg.Character.CPuppet)(other)).EditorName);
				goto IL_004c;
			__obf_state_1386_1:
				((Cfg.Character.CPuppet)(this)).Name = (string)(((Cfg.Character.CPuppet)(other)).Name);
				goto IL_0106;
			__obf_state_1386_0:
				((Cfg.Character.CPuppet)(this)).Id = (((Cfg.Character.CPuppet)(other)).Id);
				goto IL_0070;
			__obf_state_1386_default:
				if (((Cfg.Character.CPuppet)(other)).Id != 0)
				{
					goto __obf_state_1386_0;
				}
				goto IL_0070;
			__obf_state_1386_3:
				if (((Cfg.Character.CPuppet)(other)).Name.Length != 0)
				{
					goto __obf_state_1386_1;
				}
				goto IL_0106;
			__obf_state_1386_5:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Add((IEnumerable<Cfg.Tag.ETagId>)(other.tags_));
				if (((Cfg.Character.CPuppet)(other)).EditorName.Length != 0)
				{
					goto __obf_state_1386_4;
				}
				goto IL_004c;
			__obf_state_1386_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0106:
				goto __obf_state_1386_2;
			IL_004c:
				goto __obf_state_1386_3;
			IL_0070:
				goto __obf_state_1386_5;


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
					default:
						num = ((num2 > (uint)16) ? 4 : 8);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((RepeatedField<Cfg.Tag.ETagId>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
						break;
					case 2:
						((Cfg.Character.CPuppet)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)18)
						{
							num = 7;
							continue;
						}
						goto IL_007f;
					case 10:
						if (num2 != (uint)(50))
						{
							goto IL_014f;
						}
						num = 0;
						continue;
					case 1:
						if (num2 == (uint)16)
						{
							goto IL_007f;
						}
						goto IL_014f;
					case 8:
						num = ((num2 == (uint)8) ? 2 : 1);
						continue;
					case 11:
						((Cfg.Character.CPuppet)(this)).EditorName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 7:
						num = ((num2 != (uint)(26)) ? 10 : 11);
						continue;
					case 0:
						{
							((Cfg.Character.CPuppet)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_007f:
						num = 9;
						continue;
						IL_014f:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
