namespace Cfg.Pvparena
{
	public sealed class CRandomAttribute : IMessage<CRandomAttribute>, IMessage, IEquatable<CRandomAttribute>, IDeepCloneable<CRandomAttribute>, IBufferMessage
	{
		private static readonly MessageParser<CRandomAttribute> _parser = new MessageParser<CRandomAttribute>(() => new CRandomAttribute());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int AttributeListFieldNumber = 2;

		private static readonly FieldCodec<RandomAttributeItem> _repeated_attributeList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<RandomAttributeItem>)(RandomAttributeItem.Parser));

		private readonly RepeatedField<RandomAttributeItem> attributeList_ = new RepeatedField<RandomAttributeItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CRandomAttribute> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CRandomAttribute.Descriptor;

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
		public RepeatedField<RandomAttributeItem> AttributeList => attributeList_;

		[DebuggerNonUserCode]
		public CRandomAttribute()
		{
		}

		[DebuggerNonUserCode]
		public CRandomAttribute(CRandomAttribute other)
			: this()
		{
			id_ = other.id_;
			attributeList_ = ((RepeatedField<RandomAttributeItem>)(other.attributeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRandomAttribute Clone()
		{
			return new CRandomAttribute(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CRandomAttribute)(this)).Equals((CRandomAttribute)(other as CRandomAttribute));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRandomAttribute other)
		{
			int num = ((other != null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 0 : 4);
					break;
				case 0:
					num = ((((CRandomAttribute)(this)).Id == ((CRandomAttribute)(other)).Id) ? 5 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (((RepeatedField<RandomAttributeItem>)(attributeList_)).Equals((RepeatedField<RandomAttributeItem>)(other.attributeList_)) ? 1 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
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
				case 0:
					num2 ^= attributeList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CRandomAttribute)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0046;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 ^= ((CRandomAttribute)(this)).Id.GetHashCode();
						goto IL_0046;
					}
					IL_0046:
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
						goto __obf_state_596_default;
			__obf_state_596_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_596_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomAttribute)(this)).Id));
				goto IL_0084;
			__obf_state_596_0:
				((RepeatedField<RandomAttributeItem>)(attributeList_)).WriteTo(ref output, (FieldCodec<RandomAttributeItem>)(_repeated_attributeList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_596_1;
				}
				return;
			__obf_state_596_default:
				{
					if (((CRandomAttribute)(this)).Id != 0)
					{
						goto __obf_state_596_3;
					}
					goto IL_0084;
				}
			IL_0084:
				goto __obf_state_596_0;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 += ((RepeatedField<RandomAttributeItem>)(attributeList_)).CalculateSize((FieldCodec<RandomAttributeItem>)(_repeated_attributeList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CRandomAttribute)(this)).Id))));
					goto IL_00c9;
				default:
					{
						num2 = 0;
						if (((CRandomAttribute)(this)).Id != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00c9;
					}
					IL_00c9:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRandomAttribute other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_597_default;
			__obf_state_597_default:
				if (((CRandomAttribute)(other)).Id != 0)
				{
					goto __obf_state_597_1;
				}
				goto IL_0059;
			__obf_state_597_1:
				((CRandomAttribute)(this)).Id = (((CRandomAttribute)(other)).Id);
				goto IL_0059;
			__obf_state_597_2:
				{
					((RepeatedField<RandomAttributeItem>)(attributeList_)).Add((IEnumerable<RandomAttributeItem>)(other.attributeList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_597_2;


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
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						((CRandomAttribute)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)18) ? 2 : 3);
						continue;
					case 3:
						((RepeatedField<RandomAttributeItem>)(attributeList_)).AddEntriesFrom(ref input, (FieldCodec<RandomAttributeItem>)(_repeated_attributeList_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
