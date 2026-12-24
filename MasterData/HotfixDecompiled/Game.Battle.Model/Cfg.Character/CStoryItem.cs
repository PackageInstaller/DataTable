namespace Cfg.Character
{
	public sealed class CStoryItem : IMessage<CStoryItem>, IMessage, IEquatable<CStoryItem>, IDeepCloneable<CStoryItem>, IBufferMessage
	{
		private static readonly MessageParser<CStoryItem> _parser = new MessageParser<CStoryItem>(() => new CStoryItem());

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
		public static MessageParser<CStoryItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCharacterReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Character.CStoryItem.Descriptor;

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
		public CStoryItem()
		{
		}

		[DebuggerNonUserCode]
		public CStoryItem(CStoryItem other)
			: this()
		{
			id_ = other.id_;
			tags_ = ((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)).Clone();
			editorName_ = other.editorName_;
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStoryItem Clone()
		{
			return new CStoryItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Character.CStoryItem)(this)).Equals((Cfg.Character.CStoryItem)(other as CStoryItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStoryItem other)
		{
			int num = ((other != null) ? 11 : 7);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(1) != 0;
				case 2:
					num = (((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Equals((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)) ? 5 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!(((Cfg.Character.CStoryItem)(this)).Name != ((Cfg.Character.CStoryItem)(other)).Name)) ? 4 : 1);
					break;
				case 5:
					num = ((((Cfg.Character.CStoryItem)(this)).EditorName != ((Cfg.Character.CStoryItem)(other)).EditorName) ? 10 : 3);
					break;
				case 11:
					num = ((other == this) ? 8 : 9);
					break;
				case 9:
					num = ((((Cfg.Character.CStoryItem)(this)).Id == ((Cfg.Character.CStoryItem)(other)).Id) ? 2 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (tags_.GetHashCode()));
					if (((Cfg.Character.CStoryItem)(this)).EditorName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0054;
				case 0:
					if (((Cfg.Character.CStoryItem)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00b3;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Character.CStoryItem)(this)).Name.GetHashCode();
					goto IL_00b3;
				default:
					num2 = 1;
					if (((Cfg.Character.CStoryItem)(this)).Id != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0031;
				case 6:
					num2 ^= ((Cfg.Character.CStoryItem)(this)).Id.GetHashCode();
					goto IL_0031;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Character.CStoryItem)(this)).EditorName.GetHashCode()));
						goto IL_0054;
					}
					IL_0031:
					num = 7;
					continue;
					IL_0054:
					num = 0;
					continue;
					IL_00b3:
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
						goto __obf_state_1387_default;
			__obf_state_1387_7:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
				if (((Cfg.Character.CStoryItem)(this)).EditorName.Length != 0)
				{
					goto __obf_state_1387_2;
				}
				goto IL_0039;
			__obf_state_1387_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1387_3:
				if (((Cfg.Character.CStoryItem)(this)).Name.Length != 0)
				{
					goto __obf_state_1387_5;
				}
				goto IL_00d7;
			__obf_state_1387_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CStoryItem)(this)).Name));
				goto IL_00d7;
			__obf_state_1387_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1387_4;
				}
				return;
			__obf_state_1387_default:
				if (((Cfg.Character.CStoryItem)(this)).Id != 0)
				{
					goto __obf_state_1387_0;
				}
				goto IL_0041;
			__obf_state_1387_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Character.CStoryItem)(this)).Id));
				goto IL_0041;
			__obf_state_1387_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CStoryItem)(this)).EditorName));
					goto IL_0039;
				}
			IL_0041:
				goto __obf_state_1387_7;
			IL_0039:
				goto __obf_state_1387_3;
			IL_00d7:
				goto __obf_state_1387_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CStoryItem)(this)).EditorName));
					goto IL_0074;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Tag.ETagId>)(tags_)).CalculateSize((FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec))));
					if (((Cfg.Character.CStoryItem)(this)).EditorName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0074;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Character.CStoryItem)(this)).Id))));
					goto IL_0100;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Character.CStoryItem)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0100;
				case 3:
					if (((Cfg.Character.CStoryItem)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_010b;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CStoryItem)(this)).Name))));
						goto IL_010b;
					}
					IL_010b:
					num = 7;
					continue;
					IL_0074:
					num = 3;
					continue;
					IL_0100:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStoryItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1388_default;
			__obf_state_1388_2:
				((Cfg.Character.CStoryItem)(this)).EditorName = (string)(((Cfg.Character.CStoryItem)(other)).EditorName);
				goto IL_0106;
			__obf_state_1388_6:
				if (((Cfg.Character.CStoryItem)(other)).Name.Length != 0)
				{
					goto __obf_state_1388_1;
				}
				goto IL_00f0;
			__obf_state_1388_default:
				if (((Cfg.Character.CStoryItem)(other)).Id != 0)
				{
					goto __obf_state_1388_5;
				}
				goto IL_0074;
			__obf_state_1388_4:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Add((IEnumerable<Cfg.Tag.ETagId>)(other.tags_));
				if (((Cfg.Character.CStoryItem)(other)).EditorName.Length != 0)
				{
					goto __obf_state_1388_2;
				}
				goto IL_0106;
			__obf_state_1388_5:
				((Cfg.Character.CStoryItem)(this)).Id = (((Cfg.Character.CStoryItem)(other)).Id);
				goto IL_0074;
			__obf_state_1388_1:
				((Cfg.Character.CStoryItem)(this)).Name = (string)(((Cfg.Character.CStoryItem)(other)).Name);
				goto IL_00f0;
			__obf_state_1388_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f0:
				goto __obf_state_1388_0;
			IL_0074:
				goto __obf_state_1388_4;
			IL_0106:
				goto __obf_state_1388_6;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cfg.Character.CStoryItem)(this)).EditorName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						num = ((num2 == (uint)8) ? 10 : 3);
						continue;
					case 10:
						((Cfg.Character.CStoryItem)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 0:
						num = ((num2 == (uint)(26)) ? 1 : 2);
						continue;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_0109;
						}
						goto IL_014d;
					default:
						num = ((num2 > (uint)16) ? 11 : 5);
						continue;
					case 4:
						((Cfg.Character.CStoryItem)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						if (num2 != (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_014d;
					case 2:
						if (num2 == (uint)(50))
						{
							num = 4;
							continue;
						}
						goto IL_0109;
					case 6:
						{
							((RepeatedField<Cfg.Tag.ETagId>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
							break;
						}
						IL_0109:
						num = 7;
						continue;
						IL_014d:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
