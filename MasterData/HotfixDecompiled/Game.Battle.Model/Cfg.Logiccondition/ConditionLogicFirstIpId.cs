namespace Cfg.Logiccondition
{
	public sealed class ConditionLogicFirstIpId : IMessage<ConditionLogicFirstIpId>, IMessage, IEquatable<ConditionLogicFirstIpId>, IDeepCloneable<ConditionLogicFirstIpId>, IBufferMessage
	{
		private static readonly MessageParser<ConditionLogicFirstIpId> _parser = new MessageParser<ConditionLogicFirstIpId>(() => new ConditionLogicFirstIpId());

		private UnknownFieldSet _unknownFields;

		public const int LogicIDFieldNumber = 1;

		private int logicID_;

		public const int IpIDFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionLogicFirstIpId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionLogicFirstIpId.Descriptor;

		[DebuggerNonUserCode]
		public int LogicID
		{
			get
			{
				return logicID_;
			}
			set
			{
				logicID_ = value;
			}
		}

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
		public ConditionLogicFirstIpId()
		{
		}

		[DebuggerNonUserCode]
		public ConditionLogicFirstIpId(ConditionLogicFirstIpId other)
			: this()
		{
			logicID_ = other.logicID_;
			ipID_ = other.ipID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionLogicFirstIpId Clone()
		{
			return new ConditionLogicFirstIpId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).Equals((Cfg.Logiccondition.ConditionLogicFirstIpId)(other as ConditionLogicFirstIpId));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionLogicFirstIpId other)
		{
			int num = ((other == null) ? 4 : 7);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).IpID != ((Cfg.Logiccondition.ConditionLogicFirstIpId)(other)).IpID) ? 0 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 1 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).LogicID != ((Cfg.Logiccondition.ConditionLogicFirstIpId)(other)).LogicID) ? 2 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).IpID.GetHashCode()));
					goto IL_0094;
				case 2:
					if (((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0094;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).LogicID.GetHashCode()));
					goto IL_009f;
				default:
					{
						num2 = 1;
						if (((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).LogicID != 0)
						{
							num = 5;
							continue;
						}
						goto IL_009f;
					}
					IL_0094:
					num = 4;
					continue;
					IL_009f:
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
						goto __obf_state_763_default;
			__obf_state_763_0:
				if (((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_763_1;
				}
				goto IL_0050;
			__obf_state_763_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).IpID));
				goto IL_0050;
			__obf_state_763_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).LogicID));
				goto IL_008b;
			__obf_state_763_default:
				if (((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).LogicID != 0)
				{
					goto __obf_state_763_2;
				}
				goto IL_008b;
			__obf_state_763_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_763_4:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_763_5;
					}
					return;
				}
			IL_0050:
				goto __obf_state_763_4;
			IL_008b:
				goto __obf_state_763_0;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).LogicID))));
					goto IL_0031;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).IpID));
					goto IL_0029;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).LogicID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						if (((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 2;
							continue;
						}
						goto IL_0029;
					}
					IL_0031:
					num = 1;
					continue;
					IL_0029:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionLogicFirstIpId other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_764_default;
			__obf_state_764_default:
				if (((Cfg.Logiccondition.ConditionLogicFirstIpId)(other)).LogicID != 0)
				{
					goto __obf_state_764_4;
				}
				goto IL_0068;
			__obf_state_764_4:
				((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).LogicID = (((Cfg.Logiccondition.ConditionLogicFirstIpId)(other)).LogicID);
				goto IL_0068;
			__obf_state_764_1:
				if (((Cfg.Logiccondition.ConditionLogicFirstIpId)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_764_0;
				}
				goto IL_0024;
			__obf_state_764_0:
				((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionLogicFirstIpId)(other)).IpID);
				goto IL_0024;
			__obf_state_764_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_764_1;
			IL_0024:
				goto __obf_state_764_3;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).LogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 5 : 0);
						continue;
					case 5:
						((Cfg.Logiccondition.ConditionLogicFirstIpId)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
