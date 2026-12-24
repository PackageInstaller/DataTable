namespace Cfg.Commoncondition
{
	public sealed class LeaderAttributeValue : IMessage<LeaderAttributeValue>, IMessage, IEquatable<LeaderAttributeValue>, IDeepCloneable<LeaderAttributeValue>, IBufferMessage
	{
		private static readonly MessageParser<LeaderAttributeValue> _parser = new MessageParser<LeaderAttributeValue>(() => new LeaderAttributeValue());

		private UnknownFieldSet _unknownFields;

		public const int AttrTypeFieldNumber = 1;

		private int attrType_;

		public const int AttrValueFieldNumber = 2;

		private int attrValue_;

		[DebuggerNonUserCode]
		public static MessageParser<LeaderAttributeValue> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.LeaderAttributeValue.Descriptor;

		[DebuggerNonUserCode]
		public int AttrType
		{
			get
			{
				return attrType_;
			}
			set
			{
				attrType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttrValue
		{
			get
			{
				return attrValue_;
			}
			set
			{
				attrValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public LeaderAttributeValue()
		{
		}

		[DebuggerNonUserCode]
		public LeaderAttributeValue(LeaderAttributeValue other)
			: this()
		{
			attrType_ = other.attrType_;
			attrValue_ = other.attrValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public LeaderAttributeValue Clone()
		{
			return new LeaderAttributeValue(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.LeaderAttributeValue)(this)).Equals((Cfg.Commoncondition.LeaderAttributeValue)(other as LeaderAttributeValue));
		}

		[DebuggerNonUserCode]
		public bool Equals(LeaderAttributeValue other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 6 : 3);
					break;
				case 6:
					num = ((((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrType == ((Cfg.Commoncondition.LeaderAttributeValue)(other)).AttrType) ? 2 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrValue == ((Cfg.Commoncondition.LeaderAttributeValue)(other)).AttrValue) ? 5 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrValue.GetHashCode()));
					goto IL_0026;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0083;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrType.GetHashCode()));
					goto IL_0083;
				case 3:
					if (((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 5:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0083:
					num = 3;
					continue;
					IL_0026:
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
						goto __obf_state_1203_default;
			__obf_state_1203_3:
				if (((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrValue != 0)
				{
					goto __obf_state_1203_0;
				}
				goto IL_0026;
			__obf_state_1203_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1203_default:
				if (((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrType != 0)
				{
					goto __obf_state_1203_2;
				}
				goto IL_004d;
			__obf_state_1203_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrType));
				goto IL_004d;
			__obf_state_1203_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1203_5;
				}
				return;
			__obf_state_1203_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrValue));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_1203_4;
			IL_004d:
				goto __obf_state_1203_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrValue != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrValue));
					goto IL_0026;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0087;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrType));
						goto IL_0087;
					}
					IL_0026:
					num = 2;
					continue;
					IL_0087:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(LeaderAttributeValue other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1204_default;
			__obf_state_1204_0:
				if (((Cfg.Commoncondition.LeaderAttributeValue)(other)).AttrValue != 0)
				{
					goto __obf_state_1204_2;
				}
				goto IL_0057;
			__obf_state_1204_1:
				((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrType = (((Cfg.Commoncondition.LeaderAttributeValue)(other)).AttrType);
				goto IL_0027;
			__obf_state_1204_default:
				if (((Cfg.Commoncondition.LeaderAttributeValue)(other)).AttrType != 0)
				{
					goto __obf_state_1204_1;
				}
				goto IL_0027;
			__obf_state_1204_2:
				((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrValue = (((Cfg.Commoncondition.LeaderAttributeValue)(other)).AttrValue);
				goto IL_0057;
			__obf_state_1204_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0057:
				goto __obf_state_1204_4;
			IL_0027:
				goto __obf_state_1204_0;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 3:
						((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)16) ? 4 : 3);
						continue;
					case 2:
						((Cfg.Commoncondition.LeaderAttributeValue)(this)).AttrType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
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
