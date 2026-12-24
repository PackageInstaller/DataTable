namespace Cfg.Item
{
	public sealed class Item : IMessage<Item>, IMessage, IEquatable<Item>, IDeepCloneable<Item>, IBufferMessage
	{
		private static readonly MessageParser<Item> _parser = new MessageParser<Item>(() => new Item());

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
		public static MessageParser<Item> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgItemReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Item.Item.Descriptor;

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
		public Item()
		{
		}

		[DebuggerNonUserCode]
		public Item(Item other)
			: this()
		{
			id_ = other.id_;
			tags_ = ((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)).Clone();
			editorName_ = other.editorName_;
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Item Clone()
		{
			return new Item(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Item.Item)(this)).Equals((Cfg.Item.Item)(other as Item));
		}

		[DebuggerNonUserCode]
		public bool Equals(Item other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 8 : 9);
					break;
				case 8:
					num = ((((Cfg.Item.Item)(this)).Id == ((Cfg.Item.Item)(other)).Id) ? 6 : 11);
					break;
				case 6:
					num = (((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Equals((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)) ? 1 : 10);
					break;
				case 4:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!(((Cfg.Item.Item)(this)).EditorName != ((Cfg.Item.Item)(other)).EditorName)) ? 3 : 5);
					break;
				case 3:
					num = ((((Cfg.Item.Item)(this)).Name != ((Cfg.Item.Item)(other)).Name) ? 4 : 0);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Item.Item)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 2:
					num2 ^= ((Cfg.Item.Item)(this)).Id.GetHashCode();
					goto IL_0071;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.Item)(this)).EditorName.GetHashCode()));
					goto IL_00d8;
				case 4:
					if (((Cfg.Item.Item)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0104;
				case 3:
					num2 ^= tags_.GetHashCode();
					if (((Cfg.Item.Item)(this)).EditorName.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d8;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Item.Item)(this)).Name.GetHashCode()));
						goto IL_0104;
					}
					IL_0104:
					num = 7;
					continue;
					IL_00d8:
					num = 4;
					continue;
					IL_0071:
					num = 3;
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
						goto __obf_state_792_default;
			__obf_state_792_default:
				if (((Cfg.Item.Item)(this)).Id != 0)
				{
					goto __obf_state_792_6;
				}
				goto IL_0097;
			__obf_state_792_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.Item)(this)).Id));
				goto IL_0097;
			__obf_state_792_1:
				if (((Cfg.Item.Item)(this)).Name.Length != 0)
				{
					goto __obf_state_792_2;
				}
				goto IL_00cc;
			__obf_state_792_3:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
				if (((Cfg.Item.Item)(this)).EditorName.Length != 0)
				{
					goto __obf_state_792_0;
				}
				goto IL_008c;
			__obf_state_792_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Item.Item)(this)).EditorName));
				goto IL_008c;
			__obf_state_792_7:
				if (_unknownFields != null)
				{
					goto __obf_state_792_5;
				}
				return;
			__obf_state_792_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_792_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Item.Item)(this)).Name));
					goto IL_00cc;
				}
			IL_008c:
				goto __obf_state_792_1;
			IL_0097:
				goto __obf_state_792_3;
			IL_00cc:
				goto __obf_state_792_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Item.Item)(this)).Name));
					goto IL_006f;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Item.Item)(this)).Id))))));
					goto IL_0031;
				case 7:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Tag.ETagId>)(tags_)).CalculateSize((FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec))));
					if (((Cfg.Item.Item)(this)).EditorName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0039;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Item.Item)(this)).EditorName))))));
					goto IL_0039;
				default:
					num2 = 0;
					if (((Cfg.Item.Item)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0031;
				case 6:
					if (((Cfg.Item.Item)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006f;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_006f:
					num = 2;
					continue;
					IL_0039:
					num = 6;
					continue;
					IL_0031:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Item other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_793_default;
			__obf_state_793_6:
				((Cfg.Item.Item)(this)).Name = (string)(((Cfg.Item.Item)(other)).Name);
				goto IL_00ae;
			__obf_state_793_4:
				if (((Cfg.Item.Item)(other)).Name.Length != 0)
				{
					goto __obf_state_793_6;
				}
				goto IL_00ae;
			__obf_state_793_3:
				((Cfg.Item.Item)(this)).EditorName = (string)(((Cfg.Item.Item)(other)).EditorName);
				goto IL_00a3;
			__obf_state_793_default:
				if (((Cfg.Item.Item)(other)).Id != 0)
				{
					goto __obf_state_793_0;
				}
				goto IL_0057;
			__obf_state_793_2:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Add((IEnumerable<Cfg.Tag.ETagId>)(other.tags_));
				if (((Cfg.Item.Item)(other)).EditorName.Length != 0)
				{
					goto __obf_state_793_3;
				}
				goto IL_00a3;
			__obf_state_793_0:
				((Cfg.Item.Item)(this)).Id = (((Cfg.Item.Item)(other)).Id);
				goto IL_0057;
			__obf_state_793_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ae:
				goto __obf_state_793_1;
			IL_0057:
				goto __obf_state_793_2;
			IL_00a3:
				goto __obf_state_793_4;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 8:
						if (num2 != (uint)16)
						{
							goto IL_008b;
						}
						goto IL_00db;
					case 4:
						((Cfg.Item.Item)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						if (num2 != (uint)18)
						{
							num = 10;
							continue;
						}
						goto IL_00db;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)16) ? 0 : 1);
						continue;
					case 9:
						((RepeatedField<Cfg.Tag.ETagId>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
						break;
					case 5:
						if (num2 == (uint)(50))
						{
							num = 4;
							continue;
						}
						goto IL_008b;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						num = ((num2 == (uint)8) ? 6 : 8);
						continue;
					case 7:
						((Cfg.Item.Item)(this)).EditorName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						num = ((num2 != (uint)(26)) ? 5 : 7);
						continue;
					case 6:
						{
							((Cfg.Item.Item)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_008b:
						num = 3;
						continue;
						IL_00db:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
