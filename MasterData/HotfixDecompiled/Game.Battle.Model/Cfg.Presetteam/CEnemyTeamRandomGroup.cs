namespace Cfg.Presetteam
{
	public sealed class CEnemyTeamRandomGroup : IMessage<CEnemyTeamRandomGroup>, IMessage, IEquatable<CEnemyTeamRandomGroup>, IDeepCloneable<CEnemyTeamRandomGroup>, IBufferMessage
	{
		private static readonly MessageParser<CEnemyTeamRandomGroup> _parser = new MessageParser<CEnemyTeamRandomGroup>(() => new CEnemyTeamRandomGroup());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int DataFieldNumber = 3;

		private static readonly FieldCodec<EnemyTeamRandomData> _repeated_data_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<EnemyTeamRandomData>)(EnemyTeamRandomData.Parser));

		private readonly RepeatedField<EnemyTeamRandomData> data_ = new RepeatedField<EnemyTeamRandomData>();

		[DebuggerNonUserCode]
		public static MessageParser<CEnemyTeamRandomGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CEnemyTeamRandomGroup.Descriptor;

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
		public RepeatedField<EnemyTeamRandomData> Data => data_;

		[DebuggerNonUserCode]
		public CEnemyTeamRandomGroup()
		{
		}

		[DebuggerNonUserCode]
		public CEnemyTeamRandomGroup(CEnemyTeamRandomGroup other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			data_ = ((RepeatedField<EnemyTeamRandomData>)(other.data_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CEnemyTeamRandomGroup Clone()
		{
			return new CEnemyTeamRandomGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CEnemyTeamRandomGroup)(this)).Equals((CEnemyTeamRandomGroup)(other as CEnemyTeamRandomGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(CEnemyTeamRandomGroup other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((other == this) ? 8 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((((CEnemyTeamRandomGroup)(this)).Id == ((CEnemyTeamRandomGroup)(other)).Id) ? 9 : 0);
					break;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<EnemyTeamRandomData>)(data_)).Equals((RepeatedField<EnemyTeamRandomData>)(other.data_)) ? 3 : 6);
					break;
				case 9:
					num = ((!(((CEnemyTeamRandomGroup)(this)).Name != ((CEnemyTeamRandomGroup)(other)).Name)) ? 1 : 4);
					break;
				case 3:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (((CEnemyTeamRandomGroup)(this)).Name.GetHashCode()));
					goto IL_004c;
				default:
					num2 = 1;
					if (((CEnemyTeamRandomGroup)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00b5;
				case 5:
					num2 ^= ((CEnemyTeamRandomGroup)(this)).Id.GetHashCode();
					goto IL_00b5;
				case 2:
					num2 ^= data_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((CEnemyTeamRandomGroup)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004c;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00b5:
					num = 3;
					continue;
					IL_004c:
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
						goto __obf_state_614_default;
			__obf_state_614_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CEnemyTeamRandomGroup)(this)).Id));
				goto IL_004e;
			__obf_state_614_default:
				if (((CEnemyTeamRandomGroup)(this)).Id != 0)
				{
					goto __obf_state_614_2;
				}
				goto IL_004e;
			__obf_state_614_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CEnemyTeamRandomGroup)(this)).Name));
				goto IL_00b6;
			__obf_state_614_3:
				((RepeatedField<EnemyTeamRandomData>)(data_)).WriteTo(ref output, (FieldCodec<EnemyTeamRandomData>)(_repeated_data_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_614_5;
				}
				return;
			__obf_state_614_4:
				if (((CEnemyTeamRandomGroup)(this)).Name.Length != 0)
				{
					goto __obf_state_614_0;
				}
				goto IL_00b6;
			__obf_state_614_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_004e:
				goto __obf_state_614_4;
			IL_00b6:
				goto __obf_state_614_3;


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
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CEnemyTeamRandomGroup)(this)).Id));
					goto IL_004f;
				case 4:
					if (((CEnemyTeamRandomGroup)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010c;
				case 3:
					num2 += ((RepeatedField<EnemyTeamRandomData>)(data_)).CalculateSize((FieldCodec<EnemyTeamRandomData>)(_repeated_data_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CEnemyTeamRandomGroup)(this)).Name));
					goto IL_010c;
				default:
					num2 = 0;
					if (((CEnemyTeamRandomGroup)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_004f;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_010c:
					num = 3;
					continue;
					IL_004f:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CEnemyTeamRandomGroup other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_615_default;
			__obf_state_615_3:
				((CEnemyTeamRandomGroup)(this)).Name = (string)(((CEnemyTeamRandomGroup)(other)).Name);
				goto IL_0076;
			__obf_state_615_0:
				if (((CEnemyTeamRandomGroup)(other)).Name.Length != 0)
				{
					goto __obf_state_615_3;
				}
				goto IL_0076;
			__obf_state_615_4:
				((CEnemyTeamRandomGroup)(this)).Id = (((CEnemyTeamRandomGroup)(other)).Id);
				goto IL_0068;
			__obf_state_615_default:
				if (((CEnemyTeamRandomGroup)(other)).Id != 0)
				{
					goto __obf_state_615_4;
				}
				goto IL_0068;
			__obf_state_615_2:
				{
					((RepeatedField<EnemyTeamRandomData>)(data_)).Add((IEnumerable<EnemyTeamRandomData>)(other.data_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_615_0;
			IL_0076:
				goto __obf_state_615_2;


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
					default:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 5:
						((CEnemyTeamRandomGroup)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						num = ((num2 != (uint)18) ? 4 : 5);
						continue;
					case 0:
						((CEnemyTeamRandomGroup)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)(26)) ? 7 : 2);
						continue;
					case 7:
						((RepeatedField<EnemyTeamRandomData>)(data_)).AddEntriesFrom(ref input, (FieldCodec<EnemyTeamRandomData>)(_repeated_data_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
