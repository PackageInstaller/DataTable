namespace Cfg.Character
{
	public sealed class CBattleItem : IMessage<CBattleItem>, IMessage, IEquatable<CBattleItem>, IDeepCloneable<CBattleItem>, IBufferMessage
	{
		private static readonly MessageParser<CBattleItem> _parser = new MessageParser<CBattleItem>(() => new CBattleItem());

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
		public static MessageParser<CBattleItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCharacterReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Character.CBattleItem.Descriptor;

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
		public CBattleItem()
		{
		}

		[DebuggerNonUserCode]
		public CBattleItem(CBattleItem other)
			: this()
		{
			id_ = other.id_;
			tags_ = ((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)).Clone();
			editorName_ = other.editorName_;
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBattleItem Clone()
		{
			return new CBattleItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Character.CBattleItem)(this)).Equals((Cfg.Character.CBattleItem)(other as CBattleItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBattleItem other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 11:
					num = (((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Equals((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)) ? 10 : 8);
					break;
				case 0:
					num = ((other != this) ? 3 : 6);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Character.CBattleItem)(this)).Id == ((Cfg.Character.CBattleItem)(other)).Id) ? 11 : 7);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					num = ((((Cfg.Character.CBattleItem)(this)).EditorName != ((Cfg.Character.CBattleItem)(other)).EditorName) ? 2 : 9);
					break;
				case 7:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Character.CBattleItem)(this)).Name != ((Cfg.Character.CBattleItem)(other)).Name) ? 5 : 4);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Character.CBattleItem)(this)).EditorName.GetHashCode();
					goto IL_005b;
				case 1:
					num2 ^= ((Cfg.Character.CBattleItem)(this)).Id.GetHashCode();
					goto IL_012e;
				case 0:
					num2 ^= ((Cfg.Character.CBattleItem)(this)).Name.GetHashCode();
					goto IL_00b2;
				case 5:
					if (((Cfg.Character.CBattleItem)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b2;
				case 2:
					num2 ^= tags_.GetHashCode();
					if (((Cfg.Character.CBattleItem)(this)).EditorName.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005b;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Character.CBattleItem)(this)).Id != 0)
						{
							num = 1;
							continue;
						}
						goto IL_012e;
					}
					IL_005b:
					num = 5;
					continue;
					IL_00b2:
					num = 6;
					continue;
					IL_012e:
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
						goto __obf_state_1383_default;
			__obf_state_1383_5:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
				if (((Cfg.Character.CBattleItem)(this)).EditorName.Length != 0)
				{
					goto __obf_state_1383_3;
				}
				goto IL_0031;
			__obf_state_1383_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CBattleItem)(this)).Name));
				goto IL_0041;
			__obf_state_1383_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Character.CBattleItem)(this)).Id));
				goto IL_0178;
			__obf_state_1383_default:
				if (((Cfg.Character.CBattleItem)(this)).Id != 0)
				{
					goto __obf_state_1383_6;
				}
				goto IL_0178;
			__obf_state_1383_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1383_7;
				}
				return;
			__obf_state_1383_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CBattleItem)(this)).EditorName));
				goto IL_0031;
			__obf_state_1383_0:
				if (((Cfg.Character.CBattleItem)(this)).Name.Length != 0)
				{
					goto __obf_state_1383_2;
				}
				goto IL_0041;
			__obf_state_1383_7:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0041:
				goto __obf_state_1383_1;
			IL_0031:
				goto __obf_state_1383_0;
			IL_0178:
				goto __obf_state_1383_5;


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
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CBattleItem)(this)).Name));
					goto IL_0169;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CBattleItem)(this)).EditorName))))));
					goto IL_019d;
				case 4:
					num2 += ((RepeatedField<Cfg.Tag.ETagId>)(tags_)).CalculateSize((FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
					if (((Cfg.Character.CBattleItem)(this)).EditorName.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_019d;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Character.CBattleItem)(this)).Id));
					goto IL_0132;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (((Cfg.Character.CBattleItem)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0169;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Character.CBattleItem)(this)).Id != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0132;
					}
					IL_019d:
					num = 0;
					continue;
					IL_0132:
					num = 4;
					continue;
					IL_0169:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBattleItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1384_default;
			__obf_state_1384_6:
				((Cfg.Character.CBattleItem)(this)).EditorName = (string)(((Cfg.Character.CBattleItem)(other)).EditorName);
				goto IL_0057;
			__obf_state_1384_default:
				if (((Cfg.Character.CBattleItem)(other)).Id != 0)
				{
					goto __obf_state_1384_1;
				}
				goto IL_0037;
			__obf_state_1384_1:
				((Cfg.Character.CBattleItem)(this)).Id = (((Cfg.Character.CBattleItem)(other)).Id);
				goto IL_0037;
			__obf_state_1384_0:
				if (((Cfg.Character.CBattleItem)(other)).Name.Length != 0)
				{
					goto __obf_state_1384_2;
				}
				goto IL_0109;
			__obf_state_1384_4:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Add((IEnumerable<Cfg.Tag.ETagId>)(other.tags_));
				if (((Cfg.Character.CBattleItem)(other)).EditorName.Length != 0)
				{
					goto __obf_state_1384_6;
				}
				goto IL_0057;
			__obf_state_1384_2:
				((Cfg.Character.CBattleItem)(this)).Name = (string)(((Cfg.Character.CBattleItem)(other)).Name);
				goto IL_0109;
			__obf_state_1384_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_1384_4;
			IL_0109:
				goto __obf_state_1384_5;
			IL_0057:
				goto __obf_state_1384_0;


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
					case 7:
						if (num2 != (uint)18)
						{
							num = 5;
							continue;
						}
						goto IL_005b;
					case 9:
						((Cfg.Character.CBattleItem)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						((RepeatedField<Cfg.Tag.ETagId>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
						break;
					case 3:
						((Cfg.Character.CBattleItem)(this)).EditorName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						((Cfg.Character.CBattleItem)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 10:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							goto IL_0046;
						}
						num = 9;
						continue;
					default:
						num = ((num2 > (uint)16) ? 7 : 1);
						continue;
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_0046;
						}
						goto IL_005b;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)(26)) ? 10 : 3);
						continue;
					case 1:
						{
							num = ((num2 != (uint)8) ? 11 : 4);
							continue;
						}
						IL_005b:
						num = 0;
						continue;
						IL_0046:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
