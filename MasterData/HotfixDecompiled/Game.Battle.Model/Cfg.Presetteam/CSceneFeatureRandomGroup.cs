namespace Cfg.Presetteam
{
	public sealed class CSceneFeatureRandomGroup : IMessage<CSceneFeatureRandomGroup>, IMessage, IEquatable<CSceneFeatureRandomGroup>, IDeepCloneable<CSceneFeatureRandomGroup>, IBufferMessage
	{
		private static readonly MessageParser<CSceneFeatureRandomGroup> _parser = new MessageParser<CSceneFeatureRandomGroup>(() => new CSceneFeatureRandomGroup());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int DataFieldNumber = 3;

		private static readonly FieldCodec<SceneFeatureRandomData> _repeated_data_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<Cfg.Presetteam.SceneFeatureRandomData>)(Cfg.Presetteam.SceneFeatureRandomData.Parser));

		private readonly RepeatedField<SceneFeatureRandomData> data_ = new RepeatedField<SceneFeatureRandomData>();

		[DebuggerNonUserCode]
		public static MessageParser<CSceneFeatureRandomGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.CSceneFeatureRandomGroup.Descriptor;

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
		public RepeatedField<SceneFeatureRandomData> Data => data_;

		[DebuggerNonUserCode]
		public CSceneFeatureRandomGroup()
		{
		}

		[DebuggerNonUserCode]
		public CSceneFeatureRandomGroup(CSceneFeatureRandomGroup other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			data_ = ((RepeatedField<Cfg.Presetteam.SceneFeatureRandomData>)(other.data_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSceneFeatureRandomGroup Clone()
		{
			return new CSceneFeatureRandomGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Equals((Cfg.Presetteam.CSceneFeatureRandomGroup)(other as CSceneFeatureRandomGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSceneFeatureRandomGroup other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 9 : 2);
					break;
				case 7:
					num = ((!(((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Name != ((Cfg.Presetteam.CSceneFeatureRandomGroup)(other)).Name)) ? 4 : 8);
					break;
				case 8:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Id != ((Cfg.Presetteam.CSceneFeatureRandomGroup)(other)).Id) ? 5 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = (((RepeatedField<Cfg.Presetteam.SceneFeatureRandomData>)(data_)).Equals((RepeatedField<Cfg.Presetteam.SceneFeatureRandomData>)(other.data_)) ? 0 : 6);
					break;
				case 0:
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
				default:
					num2 = 1;
					if (((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 ^= data_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c1;
				case 3:
					num2 ^= ((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Id.GetHashCode();
					goto IL_0026;
				case 4:
					{
						num2 ^= ((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Name.GetHashCode();
						goto IL_00c1;
					}
					IL_00c1:
					num = 1;
					continue;
					IL_0026:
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
						goto __obf_state_618_default;
			__obf_state_618_5:
				if (((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Name.Length != 0)
				{
					goto __obf_state_618_1;
				}
				goto IL_00f9;
			__obf_state_618_0:
				((RepeatedField<Cfg.Presetteam.SceneFeatureRandomData>)(data_)).WriteTo(ref output, (FieldCodec<Cfg.Presetteam.SceneFeatureRandomData>)(_repeated_data_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_618_2;
				}
				return;
			__obf_state_618_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_618_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Name));
				goto IL_00f9;
			__obf_state_618_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Id));
				goto IL_007c;
			__obf_state_618_default:
				{
					if (((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Id != 0)
					{
						goto __obf_state_618_3;
					}
					goto IL_007c;
				}
			IL_007c:
				goto __obf_state_618_5;
			IL_00f9:
				goto __obf_state_618_0;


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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ((RepeatedField<Cfg.Presetteam.SceneFeatureRandomData>)(data_)).CalculateSize((FieldCodec<Cfg.Presetteam.SceneFeatureRandomData>)(_repeated_data_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e5;
				case 5:
					if (((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00ab;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Name))));
					goto IL_00ab;
				case 3:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Id))));
						goto IL_00e5;
					}
					IL_00ab:
					num = 1;
					continue;
					IL_00e5:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSceneFeatureRandomGroup other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_619_default;
			__obf_state_619_3:
				((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Name = (string)(((Cfg.Presetteam.CSceneFeatureRandomGroup)(other)).Name);
				goto IL_0044;
			__obf_state_619_0:
				((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Id = (((Cfg.Presetteam.CSceneFeatureRandomGroup)(other)).Id);
				goto IL_005c;
			__obf_state_619_default:
				if (((Cfg.Presetteam.CSceneFeatureRandomGroup)(other)).Id != 0)
				{
					goto __obf_state_619_0;
				}
				goto IL_005c;
			__obf_state_619_1:
				if (((Cfg.Presetteam.CSceneFeatureRandomGroup)(other)).Name.Length != 0)
				{
					goto __obf_state_619_3;
				}
				goto IL_0044;
			__obf_state_619_2:
				{
					((RepeatedField<Cfg.Presetteam.SceneFeatureRandomData>)(data_)).Add((IEnumerable<Cfg.Presetteam.SceneFeatureRandomData>)(other.data_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_619_2;
			IL_005c:
				goto __obf_state_619_1;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 5:
						((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)18) ? 6 : 1);
						continue;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 1:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 2 : 7);
						continue;
					case 6:
						((Cfg.Presetteam.CSceneFeatureRandomGroup)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						((RepeatedField<Cfg.Presetteam.SceneFeatureRandomData>)(data_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Presetteam.SceneFeatureRandomData>)(_repeated_data_codec));
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
