namespace Cfg
{
	public sealed class CharacterStyleInfo : IMessage<CharacterStyleInfo>, IMessage, IEquatable<CharacterStyleInfo>, IDeepCloneable<CharacterStyleInfo>, IBufferMessage
	{
		private static readonly MessageParser<CharacterStyleInfo> _parser = new MessageParser<CharacterStyleInfo>(() => new CharacterStyleInfo());

		private UnknownFieldSet _unknownFields;

		public const int VtypeIDFieldNumber = 1;

		private int vtypeID_;

		public const int StyleIDFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_styleID_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> styleID_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CharacterStyleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(TeamExtraBuildDataReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.CharacterStyleInfo.Descriptor;

		[DebuggerNonUserCode]
		public int VtypeID
		{
			get
			{
				return vtypeID_;
			}
			set
			{
				vtypeID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> StyleID => styleID_;

		[DebuggerNonUserCode]
		public CharacterStyleInfo()
		{
		}

		[DebuggerNonUserCode]
		public CharacterStyleInfo(CharacterStyleInfo other)
			: this()
		{
			vtypeID_ = other.vtypeID_;
			styleID_ = ((RepeatedField<int>)(other.styleID_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterStyleInfo Clone()
		{
			return new CharacterStyleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.CharacterStyleInfo)(this)).Equals((Cfg.CharacterStyleInfo)(other as CharacterStyleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterStyleInfo other)
		{
			int num = ((other == null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<int>)(styleID_)).Equals((RepeatedField<int>)(other.styleID_))) ? 0 : 3);
					break;
				case 2:
					num = ((((Cfg.CharacterStyleInfo)(this)).VtypeID == ((Cfg.CharacterStyleInfo)(other)).VtypeID) ? 1 : 5);
					break;
				case 7:
					num = ((other != this) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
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
				case 2:
					num2 ^= ((Cfg.CharacterStyleInfo)(this)).VtypeID.GetHashCode();
					goto IL_0081;
				default:
					num2 = 1;
					if (((Cfg.CharacterStyleInfo)(this)).VtypeID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 0:
					num2 ^= styleID_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0081:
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
						goto __obf_state_10_default;
			__obf_state_10_2:
				((RepeatedField<int>)(styleID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_styleID_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_10_1;
				}
				return;
			__obf_state_10_default:
				if (((Cfg.CharacterStyleInfo)(this)).VtypeID != 0)
				{
					goto __obf_state_10_0;
				}
				goto IL_005d;
			__obf_state_10_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.CharacterStyleInfo)(this)).VtypeID));
				goto IL_005d;
			__obf_state_10_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_005d:
				goto __obf_state_10_2;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.CharacterStyleInfo)(this)).VtypeID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0042;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ((RepeatedField<int>)(styleID_)).CalculateSize((FieldCodec<int>)(_repeated_styleID_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.CharacterStyleInfo)(this)).VtypeID))));
						goto IL_0042;
					}
					IL_0042:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterStyleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_11_default;
			__obf_state_11_default:
				if (((Cfg.CharacterStyleInfo)(other)).VtypeID != 0)
				{
					goto __obf_state_11_0;
				}
				goto IL_002a;
			__obf_state_11_0:
				((Cfg.CharacterStyleInfo)(this)).VtypeID = (((Cfg.CharacterStyleInfo)(other)).VtypeID);
				goto IL_002a;
			__obf_state_11_2:
				{
					((RepeatedField<int>)(styleID_)).Add((IEnumerable<int>)(other.styleID_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002a:
				goto __obf_state_11_2;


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
						num = ((num2 == (uint)8) ? 5 : 6);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (num2 != (uint)16)
						{
							num = 1;
							continue;
						}
						goto IL_00dc;
					case 2:
						((RepeatedField<int>)(styleID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_styleID_codec));
						break;
					case 5:
						((Cfg.CharacterStyleInfo)(this)).VtypeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_00dc;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_00dc:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
