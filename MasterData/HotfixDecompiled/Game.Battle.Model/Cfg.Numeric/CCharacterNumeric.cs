namespace Cfg.Numeric
{
	public sealed class CCharacterNumeric : IMessage<CCharacterNumeric>, IMessage, IEquatable<CCharacterNumeric>, IDeepCloneable<CCharacterNumeric>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterNumeric> _parser = new MessageParser<CCharacterNumeric>(() => new CCharacterNumeric());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int NumericMapFieldNumber = 3;

		private static readonly MapField<int, long>.Codec _map_numericMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(((uint)8), (0)), FieldCodec.ForSFixed64(((uint)17), (0)), (uint)ExprUtility.Add((2138361805), (-2138361779)));

		private readonly MapField<int, long> numericMap_ = new MapField<int, long>();

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterNumeric> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNumericReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Numeric.CCharacterNumeric.Descriptor;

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
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public MapField<int, long> NumericMap => numericMap_;

		[DebuggerNonUserCode]
		public CCharacterNumeric()
		{
		}

		[DebuggerNonUserCode]
		public CCharacterNumeric(CCharacterNumeric other)
			: this()
		{
			id_ = other.id_;
			level_ = other.level_;
			numericMap_ = ((MapField<int, long>)(other.numericMap_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCharacterNumeric Clone()
		{
			return new CCharacterNumeric(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Numeric.CCharacterNumeric)(this)).Equals((Cfg.Numeric.CCharacterNumeric)(other as CCharacterNumeric));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterNumeric other)
		{
			int num = ((other == null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other == this) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = (((MapField<int, long>)(((Cfg.Numeric.CCharacterNumeric)(this)).NumericMap)).Equals((MapField<int, long>)(((Cfg.Numeric.CCharacterNumeric)(other)).NumericMap)) ? 1 : 8);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((((Cfg.Numeric.CCharacterNumeric)(this)).Id != ((Cfg.Numeric.CCharacterNumeric)(other)).Id) ? 0 : 3);
					break;
				case 3:
					num = ((((Cfg.Numeric.CCharacterNumeric)(this)).Level != ((Cfg.Numeric.CCharacterNumeric)(other)).Level) ? 5 : 9);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Numeric.CCharacterNumeric)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_008d;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Numeric.CCharacterNumeric)(this)).Level.GetHashCode()));
					goto IL_005c;
				case 4:
					num2 ^= ((Cfg.Numeric.CCharacterNumeric)(this)).NumericMap.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Numeric.CCharacterNumeric)(this)).Id.GetHashCode();
					goto IL_008d;
				case 2:
					{
						if (((Cfg.Numeric.CCharacterNumeric)(this)).Level != 0)
						{
							num = 1;
							continue;
						}
						goto IL_005c;
					}
					IL_008d:
					num = 2;
					continue;
					IL_005c:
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
						goto __obf_state_661_default;
			__obf_state_661_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_661_default:
				if (((Cfg.Numeric.CCharacterNumeric)(this)).Id != 0)
				{
					goto __obf_state_661_0;
				}
				goto IL_0053;
			__obf_state_661_3:
				((MapField<int, long>)(numericMap_)).WriteTo(ref output, (MapField<int, long>.Codec)(_map_numericMap_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_661_2;
				}
				return;
			__obf_state_661_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Numeric.CCharacterNumeric)(this)).Level));
				goto IL_00bc;
			__obf_state_661_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Numeric.CCharacterNumeric)(this)).Id));
				goto IL_0053;
			__obf_state_661_1:
				{
					if (((Cfg.Numeric.CCharacterNumeric)(this)).Level != 0)
					{
						goto __obf_state_661_5;
					}
					goto IL_00bc;
				}
			IL_00bc:
				goto __obf_state_661_3;
			IL_0053:
				goto __obf_state_661_1;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Numeric.CCharacterNumeric)(this)).Id))));
					goto IL_00bc;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Numeric.CCharacterNumeric)(this)).Level));
					goto IL_0029;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Numeric.CCharacterNumeric)(this)).Id != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bc;
				case 2:
					num2 += ((MapField<int, long>)(numericMap_)).CalculateSize((MapField<int, long>.Codec)(_map_numericMap_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					{
						if (((Cfg.Numeric.CCharacterNumeric)(this)).Level != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0029;
					}
					IL_00bc:
					num = 4;
					continue;
					IL_0029:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterNumeric other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_662_default;
			__obf_state_662_default:
				if (((Cfg.Numeric.CCharacterNumeric)(other)).Id != 0)
				{
					goto __obf_state_662_0;
				}
				goto IL_005a;
			__obf_state_662_4:
				((Cfg.Numeric.CCharacterNumeric)(this)).Level = (((Cfg.Numeric.CCharacterNumeric)(other)).Level);
				goto IL_006a;
			__obf_state_662_2:
				if (((Cfg.Numeric.CCharacterNumeric)(other)).Level != 0)
				{
					goto __obf_state_662_4;
				}
				goto IL_006a;
			__obf_state_662_0:
				((Cfg.Numeric.CCharacterNumeric)(this)).Id = (((Cfg.Numeric.CCharacterNumeric)(other)).Id);
				goto IL_005a;
			__obf_state_662_3:
				{
					((MapField<int, long>)(numericMap_)).Add((IDictionary<int, long>)(other.numericMap_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005a:
				goto __obf_state_662_2;
			IL_006a:
				goto __obf_state_662_3;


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
					case 4:
						((MapField<int, long>)(numericMap_)).AddEntriesFrom(ref input, (MapField<int, long>.Codec)(_map_numericMap_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 7 : 1);
						continue;
					case 5:
						((Cfg.Numeric.CCharacterNumeric)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)(26)) ? 2 : 4);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						num = ((num2 == (uint)16) ? 5 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((Cfg.Numeric.CCharacterNumeric)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
