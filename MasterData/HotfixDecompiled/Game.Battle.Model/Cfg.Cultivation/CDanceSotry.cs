namespace Cfg.Cultivation
{
	public sealed class CDanceSotry : IMessage<CDanceSotry>, IMessage, IEquatable<CDanceSotry>, IDeepCloneable<CDanceSotry>, IBufferMessage
	{
		private static readonly MessageParser<CDanceSotry> _parser = new MessageParser<CDanceSotry>(() => new CDanceSotry());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int DanceSotryListFieldNumber = 2;

		private static readonly FieldCodec<DanceSotryList> _repeated_danceSotryList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Cultivation.DanceSotryList>)(Cfg.Cultivation.DanceSotryList.Parser));

		private readonly RepeatedField<DanceSotryList> danceSotryList_ = new RepeatedField<DanceSotryList>();

		[DebuggerNonUserCode]
		public static MessageParser<CDanceSotry> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[0x7D30D9B4 ^ 2100353423];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CDanceSotry.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<DanceSotryList> DanceSotryList => danceSotryList_;

		[DebuggerNonUserCode]
		public CDanceSotry()
		{
		}

		[DebuggerNonUserCode]
		public CDanceSotry(CDanceSotry other)
			: this()
		{
			scriptID_ = other.scriptID_;
			danceSotryList_ = ((RepeatedField<Cfg.Cultivation.DanceSotryList>)(other.danceSotryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CDanceSotry Clone()
		{
			return new CDanceSotry(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CDanceSotry)(this)).Equals((Cfg.Cultivation.CDanceSotry)(other as CDanceSotry));
		}

		[DebuggerNonUserCode]
		public bool Equals(CDanceSotry other)
		{
			int num = ((other != null) ? 2 : 7);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((!((RepeatedField<Cfg.Cultivation.DanceSotryList>)(danceSotryList_)).Equals((RepeatedField<Cfg.Cultivation.DanceSotryList>)(other.danceSotryList_))) ? 4 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Cultivation.CDanceSotry)(this)).ScriptID != ((Cfg.Cultivation.CDanceSotry)(other)).ScriptID) ? 1 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
					num = ((other != this) ? 5 : 0);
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
				case 1:
					num2 ^= danceSotryList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Cultivation.CDanceSotry)(this)).ScriptID.GetHashCode();
					goto IL_001e;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CDanceSotry)(this)).ScriptID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_001e:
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
						goto __obf_state_1013_default;
			__obf_state_1013_2:
				((RepeatedField<Cfg.Cultivation.DanceSotryList>)(danceSotryList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.DanceSotryList>)(_repeated_danceSotryList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1013_1;
				}
				return;
			__obf_state_1013_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CDanceSotry)(this)).ScriptID));
				goto IL_0066;
			__obf_state_1013_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1013_default:
				{
					if (((Cfg.Cultivation.CDanceSotry)(this)).ScriptID != 0)
					{
						goto __obf_state_1013_3;
					}
					goto IL_0066;
				}
			IL_0066:
				goto __obf_state_1013_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CDanceSotry)(this)).ScriptID))));
					goto IL_00de;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.CDanceSotry)(this)).ScriptID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00de;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.DanceSotryList>)(danceSotryList_)).CalculateSize((FieldCodec<Cfg.Cultivation.DanceSotryList>)(_repeated_danceSotryList_codec))));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00de:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CDanceSotry other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1014_default;
			__obf_state_1014_1:
				((Cfg.Cultivation.CDanceSotry)(this)).ScriptID = (((Cfg.Cultivation.CDanceSotry)(other)).ScriptID);
				goto IL_001c;
			__obf_state_1014_default:
				if (((Cfg.Cultivation.CDanceSotry)(other)).ScriptID != 0)
				{
					goto __obf_state_1014_1;
				}
				goto IL_001c;
			__obf_state_1014_0:
				{
					((RepeatedField<Cfg.Cultivation.DanceSotryList>)(danceSotryList_)).Add((IEnumerable<Cfg.Cultivation.DanceSotryList>)(other.danceSotryList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1014_0;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 2:
						((RepeatedField<Cfg.Cultivation.DanceSotryList>)(danceSotryList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.DanceSotryList>)(_repeated_danceSotryList_codec));
						break;
					case 3:
						num = ((num2 == (uint)18) ? 2 : 4);
						continue;
					case 1:
						((Cfg.Cultivation.CDanceSotry)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
