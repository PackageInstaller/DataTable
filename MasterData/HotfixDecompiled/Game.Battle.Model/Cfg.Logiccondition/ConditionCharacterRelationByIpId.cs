namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterRelationByIpId : IMessage<ConditionCharacterRelationByIpId>, IMessage, IEquatable<ConditionCharacterRelationByIpId>, IDeepCloneable<ConditionCharacterRelationByIpId>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterRelationByIpId> _parser = new MessageParser<ConditionCharacterRelationByIpId>(() => new ConditionCharacterRelationByIpId());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int TargetIpIDFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum targetIpID_;

		public const int MinRelationFieldNumber = 3;

		private int minRelation_;

		public const int MaxRelationFieldNumber = 4;

		private int maxRelation_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterRelationByIpId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((1343776737), (-1343776723))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterRelationByIpId.Descriptor;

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
		public global::Cfg.IpCharacter.IPCharacterEnum TargetIpID
		{
			get
			{
				return targetIpID_;
			}
			set
			{
				targetIpID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MinRelation
		{
			get
			{
				return minRelation_;
			}
			set
			{
				minRelation_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxRelation
		{
			get
			{
				return maxRelation_;
			}
			set
			{
				maxRelation_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterRelationByIpId()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterRelationByIpId(ConditionCharacterRelationByIpId other)
			: this()
		{
			ipID_ = other.ipID_;
			targetIpID_ = other.targetIpID_;
			minRelation_ = other.minRelation_;
			maxRelation_ = other.maxRelation_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterRelationByIpId Clone()
		{
			return new ConditionCharacterRelationByIpId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).Equals((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other as ConditionCharacterRelationByIpId));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterRelationByIpId other)
		{
			int num = ((other == null) ? 7 : 10);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((other != this) ? 4 : 6);
					break;
				case 11:
					num = ((((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MaxRelation != ((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).MaxRelation) ? 0 : 9);
					break;
				case 4:
					num = ((((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).IpID != ((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).IpID) ? 5 : 8);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 2:
					num = ((((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MinRelation == ((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).MinRelation) ? 11 : 3);
					break;
				case 8:
					num = ((((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).TargetIpID != ((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).TargetIpID) ? 1 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MinRelation != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0036;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 8;
						continue;
					}
					goto IL_004e;
				case 8:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).IpID.GetHashCode();
					goto IL_004e;
				case 1:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MaxRelation != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00ce;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MaxRelation.GetHashCode()));
					goto IL_00ce;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MinRelation.GetHashCode()));
					goto IL_0036;
				case 3:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).TargetIpID.GetHashCode();
					goto IL_0102;
				case 7:
					{
						if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).TargetIpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 3;
							continue;
						}
						goto IL_0102;
					}
					IL_0102:
					num = 0;
					continue;
					IL_00ce:
					num = 9;
					continue;
					IL_0036:
					num = 1;
					continue;
					IL_004e:
					num = 7;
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
						goto __obf_state_754_default;
			__obf_state_754_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).IpID));
				goto IL_0069;
			__obf_state_754_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MinRelation));
				goto IL_00ec;
			__obf_state_754_7:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).TargetIpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_754_6;
				}
				goto IL_0061;
			__obf_state_754_3:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MaxRelation != 0)
				{
					goto __obf_state_754_2;
				}
				goto IL_00d2;
			__obf_state_754_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).TargetIpID));
				goto IL_0061;
			__obf_state_754_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_754_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MaxRelation));
				goto IL_00d2;
			__obf_state_754_default:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_754_8;
				}
				goto IL_0069;
			__obf_state_754_9:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MinRelation != 0)
				{
					goto __obf_state_754_5;
				}
				goto IL_00ec;
			__obf_state_754_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_754_4;
					}
					return;
				}
			IL_0061:
				goto __obf_state_754_9;
			IL_00ec:
				goto __obf_state_754_3;
			IL_00d2:
				goto __obf_state_754_0;
			IL_0069:
				goto __obf_state_754_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MaxRelation))))));
					goto IL_00f6;
				case 0:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).TargetIpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_0090;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MinRelation));
					goto IL_0160;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).IpID));
					goto IL_0176;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_0176;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).TargetIpID));
					goto IL_0090;
				case 3:
					if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MinRelation != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0160;
				case 9:
					{
						if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MaxRelation != 0)
						{
							num = 8;
							continue;
						}
						goto IL_00f6;
					}
					IL_00f6:
					num = 2;
					continue;
					IL_0090:
					num = 3;
					continue;
					IL_0176:
					num = 0;
					continue;
					IL_0160:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterRelationByIpId other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_755_default;
			__obf_state_755_6:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).MinRelation != 0)
				{
					goto __obf_state_755_7;
				}
				goto IL_0102;
			__obf_state_755_8:
				((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MaxRelation = (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).MaxRelation);
				goto IL_010d;
			__obf_state_755_0:
				((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).IpID);
				goto IL_0123;
			__obf_state_755_5:
				((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).TargetIpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).TargetIpID);
				goto IL_00af;
			__obf_state_755_3:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).MaxRelation != 0)
				{
					goto __obf_state_755_8;
				}
				goto IL_010d;
			__obf_state_755_7:
				((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MinRelation = (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).MinRelation);
				goto IL_0102;
			__obf_state_755_default:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_755_0;
				}
				goto IL_0123;
			__obf_state_755_2:
				if (((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(other)).TargetIpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_755_5;
				}
				goto IL_00af;
			__obf_state_755_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_010d:
				goto __obf_state_755_1;
			IL_0102:
				goto __obf_state_755_3;
			IL_00af:
				goto __obf_state_755_6;
			IL_0123:
				goto __obf_state_755_2;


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
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 10:
						((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MinRelation = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).MaxRelation = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).TargetIpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (num2 != (uint)32)
						{
							goto IL_010d;
						}
						num = 4;
						continue;
					case 7:
						num = ((num2 != (uint)8) ? 5 : 0);
						continue;
					case 1:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 10);
						continue;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_010d;
						}
						num = 9;
						continue;
					default:
						num = ((num2 > (uint)16) ? 1 : 7);
						continue;
					case 0:
						{
							((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_010d:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
