namespace Cfg.Player
{
	public sealed class CPlayer : IMessage<CPlayer>, IMessage, IEquatable<CPlayer>, IDeepCloneable<CPlayer>, IBufferMessage
	{
		private static readonly MessageParser<CPlayer> _parser = new MessageParser<CPlayer>(() => new CPlayer());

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
		public static MessageParser<CPlayer> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPlayerReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Player.CPlayer.Descriptor;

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
		public CPlayer()
		{
		}

		[DebuggerNonUserCode]
		public CPlayer(CPlayer other)
			: this()
		{
			id_ = other.id_;
			tags_ = ((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)).Clone();
			editorName_ = other.editorName_;
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPlayer Clone()
		{
			return new CPlayer(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Player.CPlayer)(this)).Equals((Cfg.Player.CPlayer)(other as CPlayer));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPlayer other)
		{
			int num = ((other == null) ? 5 : 8);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Player.CPlayer)(this)).Id == ((Cfg.Player.CPlayer)(other)).Id) ? 1 : 10);
					break;
				case 7:
					return (byte)(1) != 0;
				case 2:
					num = ((!(((Cfg.Player.CPlayer)(this)).Name != ((Cfg.Player.CPlayer)(other)).Name)) ? 11 : 6);
					break;
				case 0:
					num = ((!(((Cfg.Player.CPlayer)(this)).EditorName != ((Cfg.Player.CPlayer)(other)).EditorName)) ? 2 : 3);
					break;
				case 8:
					num = ((other == this) ? 7 : 9);
					break;
				case 1:
					num = ((!((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Equals((RepeatedField<Cfg.Tag.ETagId>)(other.tags_))) ? 4 : 0);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((Cfg.Player.CPlayer)(this)).Name.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00e0;
				default:
					num2 = 1;
					if (((Cfg.Player.CPlayer)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0036;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 ^= tags_.GetHashCode();
					if (((Cfg.Player.CPlayer)(this)).EditorName.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0051;
				case 3:
					num2 ^= ((Cfg.Player.CPlayer)(this)).Id.GetHashCode();
					goto IL_0036;
				case 7:
					num2 ^= ((Cfg.Player.CPlayer)(this)).Name.GetHashCode();
					goto IL_00e0;
				case 6:
					{
						num2 ^= ((Cfg.Player.CPlayer)(this)).EditorName.GetHashCode();
						goto IL_0051;
					}
					IL_0051:
					num = 2;
					continue;
					IL_00e0:
					num = 1;
					continue;
					IL_0036:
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
						goto __obf_state_630_default;
			__obf_state_630_6:
				if (((Cfg.Player.CPlayer)(this)).Name.Length != 0)
				{
					goto __obf_state_630_7;
				}
				goto IL_0045;
			__obf_state_630_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_630_2:
				if (_unknownFields != null)
				{
					goto __obf_state_630_0;
				}
				return;
			__obf_state_630_default:
				if (((Cfg.Player.CPlayer)(this)).Id != 0)
				{
					goto __obf_state_630_3;
				}
				goto IL_0087;
			__obf_state_630_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Player.CPlayer)(this)).Name));
				goto IL_0045;
			__obf_state_630_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Player.CPlayer)(this)).EditorName));
				goto IL_0092;
			__obf_state_630_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Player.CPlayer)(this)).Id));
				goto IL_0087;
			__obf_state_630_4:
				{
					((RepeatedField<Cfg.Tag.ETagId>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
					if (((Cfg.Player.CPlayer)(this)).EditorName.Length != 0)
					{
						goto __obf_state_630_1;
					}
					goto IL_0092;
				}
			IL_0092:
				goto __obf_state_630_6;
			IL_0087:
				goto __obf_state_630_4;
			IL_0045:
				goto __obf_state_630_2;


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
				case 2:
					num2 += ((RepeatedField<Cfg.Tag.ETagId>)(tags_)).CalculateSize((FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
					if (((Cfg.Player.CPlayer)(this)).EditorName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0172;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Player.CPlayer)(this)).EditorName));
					goto IL_0172;
				case 5:
					if (((Cfg.Player.CPlayer)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00d4;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Player.CPlayer)(this)).Id != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00df;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Player.CPlayer)(this)).Id));
					goto IL_00df;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Player.CPlayer)(this)).Name))));
					goto IL_00d4;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00df:
					num = 2;
					continue;
					IL_0172:
					num = 5;
					continue;
					IL_00d4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPlayer other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_631_default;
			__obf_state_631_4:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Add((IEnumerable<Cfg.Tag.ETagId>)(other.tags_));
				if (((Cfg.Player.CPlayer)(other)).EditorName.Length != 0)
				{
					goto __obf_state_631_2;
				}
				goto IL_00f0;
			__obf_state_631_6:
				((Cfg.Player.CPlayer)(this)).Name = (string)(((Cfg.Player.CPlayer)(other)).Name);
				goto IL_0032;
			__obf_state_631_1:
				((Cfg.Player.CPlayer)(this)).Id = (((Cfg.Player.CPlayer)(other)).Id);
				goto IL_0092;
			__obf_state_631_2:
				((Cfg.Player.CPlayer)(this)).EditorName = (string)(((Cfg.Player.CPlayer)(other)).EditorName);
				goto IL_00f0;
			__obf_state_631_3:
				if (((Cfg.Player.CPlayer)(other)).Name.Length != 0)
				{
					goto __obf_state_631_6;
				}
				goto IL_0032;
			__obf_state_631_default:
				if (((Cfg.Player.CPlayer)(other)).Id != 0)
				{
					goto __obf_state_631_1;
				}
				goto IL_0092;
			__obf_state_631_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f0:
				goto __obf_state_631_3;
			IL_0092:
				goto __obf_state_631_4;
			IL_0032:
				goto __obf_state_631_5;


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
					case 10:
						if (num2 != (uint)(50))
						{
							goto IL_0066;
						}
						num = 4;
						continue;
					case 2:
						num = ((num2 == (uint)(26)) ? 3 : 10);
						continue;
					case 4:
						((Cfg.Player.CPlayer)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						if (num2 != (uint)18)
						{
							num = 2;
							continue;
						}
						goto IL_004e;
					case 3:
						((Cfg.Player.CPlayer)(this)).EditorName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 5:
						if (num2 == (uint)16)
						{
							goto IL_004e;
						}
						goto IL_0066;
					default:
						num = ((num2 <= (uint)16) ? 7 : 1);
						continue;
					case 9:
						((Cfg.Player.CPlayer)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						((RepeatedField<Cfg.Tag.ETagId>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
						break;
					case 7:
						{
							num = ((num2 == (uint)8) ? 9 : 5);
							continue;
						}
						IL_0066:
						num = 8;
						continue;
						IL_004e:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
