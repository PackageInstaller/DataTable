namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterPressureByIpId : IMessage<ConditionCharacterPressureByIpId>, IMessage, IEquatable<ConditionCharacterPressureByIpId>, IDeepCloneable<ConditionCharacterPressureByIpId>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterPressureByIpId> _parser = new MessageParser<ConditionCharacterPressureByIpId>(() => new ConditionCharacterPressureByIpId());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int MinValueFieldNumber = 2;

		private int minValue_;

		public const int MaxValueFieldNumber = 3;

		private int maxValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterPressureByIpId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterPressureByIpId.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MinValue
		{
			get
			{
				return minValue_;
			}
			set
			{
				minValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxValue
		{
			get
			{
				return maxValue_;
			}
			set
			{
				maxValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterPressureByIpId()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterPressureByIpId(ConditionCharacterPressureByIpId other)
			: this()
		{
			ipID_ = other.ipID_;
			minValue_ = other.minValue_;
			maxValue_ = other.maxValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterPressureByIpId Clone()
		{
			return new ConditionCharacterPressureByIpId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).Equals((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other as ConditionCharacterPressureByIpId));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterPressureByIpId other)
		{
			int num = ((other == null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MinValue != ((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other)).MinValue) ? 2 : 7);
					break;
				case 4:
					num = ((other != this) ? 0 : 5);
					break;
				case 7:
					num = ((((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MaxValue != ((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other)).MaxValue) ? 1 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).IpID == ((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other)).IpID) ? 9 : 8);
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
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).IpID.GetHashCode()));
					goto IL_00ab;
				case 4:
					if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MinValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004d;
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MinValue.GetHashCode();
					goto IL_004d;
				case 6:
					if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MaxValue != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b6;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MaxValue.GetHashCode()));
					goto IL_00b6;
				default:
					{
						num2 = 1;
						if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 7;
							continue;
						}
						goto IL_00ab;
					}
					IL_00ab:
					num = 4;
					continue;
					IL_00b6:
					num = 5;
					continue;
					IL_004d:
					num = 6;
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
						goto __obf_state_750_default;
			__obf_state_750_5:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MaxValue != 0)
				{
					goto __obf_state_750_1;
				}
				goto IL_0041;
			__obf_state_750_3:
				if (_unknownFields != null)
				{
					goto __obf_state_750_6;
				}
				return;
			__obf_state_750_2:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MinValue != 0)
				{
					goto __obf_state_750_4;
				}
				goto IL_0113;
			__obf_state_750_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MaxValue));
				goto IL_0041;
			__obf_state_750_default:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_750_7;
				}
				goto IL_00a8;
			__obf_state_750_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_750_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MinValue));
				goto IL_0113;
			__obf_state_750_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).IpID));
					goto IL_00a8;
				}
			IL_0041:
				goto __obf_state_750_3;
			IL_00a8:
				goto __obf_state_750_2;
			IL_0113:
				goto __obf_state_750_5;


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
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MaxValue))));
					goto IL_00ad;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 6:
					if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MaxValue != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00ad;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).IpID));
					goto IL_0060;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_0060;
				case 1:
					if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MinValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_010a;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MinValue));
						goto IL_010a;
					}
					IL_00ad:
					num = 5;
					continue;
					IL_010a:
					num = 6;
					continue;
					IL_0060:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterPressureByIpId other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_751_default;
			__obf_state_751_6:
				((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MinValue = (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other)).MinValue);
				goto IL_002f;
			__obf_state_751_2:
				((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other)).IpID);
				goto IL_008d;
			__obf_state_751_default:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_751_2;
				}
				goto IL_008d;
			__obf_state_751_5:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other)).MinValue != 0)
				{
					goto __obf_state_751_6;
				}
				goto IL_002f;
			__obf_state_751_0:
				((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MaxValue = (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other)).MaxValue);
				goto IL_0037;
			__obf_state_751_1:
				if (((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(other)).MaxValue != 0)
				{
					goto __obf_state_751_0;
				}
				goto IL_0037;
			__obf_state_751_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008d:
				goto __obf_state_751_5;
			IL_0037:
				goto __obf_state_751_3;
			IL_002f:
				goto __obf_state_751_1;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 2:
						((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MaxValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 0 : 1);
						continue;
					case 0:
						num = ((num2 != (uint)(24)) ? 6 : 2);
						continue;
					case 1:
						((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(this)).MinValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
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
