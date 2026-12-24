namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterStatus : IMessage<ConditionCharacterStatus>, IMessage, IEquatable<ConditionCharacterStatus>, IDeepCloneable<ConditionCharacterStatus>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterStatus> _parser = new MessageParser<ConditionCharacterStatus>(() => new ConditionCharacterStatus());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int ShowOrderFieldNumber = 2;

		private int showOrder_;

		public const int StatusIDFieldNumber = 3;

		private int statusID_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterStatus.Descriptor;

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
		public int ShowOrder
		{
			get
			{
				return showOrder_;
			}
			set
			{
				showOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StatusID
		{
			get
			{
				return statusID_;
			}
			set
			{
				statusID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterStatus()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterStatus(ConditionCharacterStatus other)
			: this()
		{
			ipID_ = other.ipID_;
			showOrder_ = other.showOrder_;
			statusID_ = other.statusID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterStatus Clone()
		{
			return new ConditionCharacterStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterStatus)(this)).Equals((Cfg.Logiccondition.ConditionCharacterStatus)(other as ConditionCharacterStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterStatus other)
		{
			int num = ((other != null) ? 8 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Cfg.Logiccondition.ConditionCharacterStatus)(this)).ShowOrder != ((Cfg.Logiccondition.ConditionCharacterStatus)(other)).ShowOrder) ? 4 : 7);
					break;
				case 9:
					num = ((((Cfg.Logiccondition.ConditionCharacterStatus)(this)).IpID != ((Cfg.Logiccondition.ConditionCharacterStatus)(other)).IpID) ? 6 : 0);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					num = ((other != this) ? 9 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Logiccondition.ConditionCharacterStatus)(this)).StatusID == ((Cfg.Logiccondition.ConditionCharacterStatus)(other)).StatusID) ? 1 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).ShowOrder.GetHashCode()));
					goto IL_010b;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).ShowOrder != 0)
					{
						num = 4;
						continue;
					}
					goto IL_010b;
				case 6:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterStatus)(this)).IpID.GetHashCode();
					goto IL_0055;
				case 5:
					if (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).StatusID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00b7;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterStatus)(this)).StatusID.GetHashCode();
					goto IL_00b7;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 6;
							continue;
						}
						goto IL_0055;
					}
					IL_010b:
					num = 5;
					continue;
					IL_00b7:
					num = 3;
					continue;
					IL_0055:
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
						goto __obf_state_757_default;
			__obf_state_757_0:
				if (_unknownFields != null)
				{
					goto __obf_state_757_2;
				}
				return;
			__obf_state_757_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterStatus)(this)).ShowOrder));
				goto IL_0071;
			__obf_state_757_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterStatus)(this)).IpID));
				goto IL_00f5;
			__obf_state_757_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_757_5:
				if (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).ShowOrder != 0)
				{
					goto __obf_state_757_1;
				}
				goto IL_0071;
			__obf_state_757_default:
				if (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_757_3;
				}
				goto IL_00f5;
			__obf_state_757_4:
				if (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).StatusID != 0)
				{
					goto __obf_state_757_7;
				}
				goto IL_0139;
			__obf_state_757_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterStatus)(this)).StatusID));
					goto IL_0139;
				}
			IL_0139:
				goto __obf_state_757_0;
			IL_0071:
				goto __obf_state_757_4;
			IL_00f5:
				goto __obf_state_757_5;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterStatus)(this)).StatusID));
					goto IL_0134;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterStatus)(this)).IpID));
					goto IL_00b0;
				case 5:
					if (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).StatusID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0134;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterStatus)(this)).ShowOrder));
					goto IL_00a5;
				case 0:
					if (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).ShowOrder != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a5;
				default:
					{
						num2 = 0;
						if (((Cfg.Logiccondition.ConditionCharacterStatus)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 7;
							continue;
						}
						goto IL_00b0;
					}
					IL_0134:
					num = 4;
					continue;
					IL_00a5:
					num = 5;
					continue;
					IL_00b0:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_758_default;
			__obf_state_758_0:
				((Cfg.Logiccondition.ConditionCharacterStatus)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterStatus)(other)).IpID);
				goto IL_0099;
			__obf_state_758_1:
				if (((Cfg.Logiccondition.ConditionCharacterStatus)(other)).ShowOrder != 0)
				{
					goto __obf_state_758_3;
				}
				goto IL_00c3;
			__obf_state_758_2:
				if (((Cfg.Logiccondition.ConditionCharacterStatus)(other)).StatusID != 0)
				{
					goto __obf_state_758_4;
				}
				goto IL_00ce;
			__obf_state_758_4:
				((Cfg.Logiccondition.ConditionCharacterStatus)(this)).StatusID = (((Cfg.Logiccondition.ConditionCharacterStatus)(other)).StatusID);
				goto IL_00ce;
			__obf_state_758_default:
				if (((Cfg.Logiccondition.ConditionCharacterStatus)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_758_0;
				}
				goto IL_0099;
			__obf_state_758_3:
				((Cfg.Logiccondition.ConditionCharacterStatus)(this)).ShowOrder = (((Cfg.Logiccondition.ConditionCharacterStatus)(other)).ShowOrder);
				goto IL_00c3;
			__obf_state_758_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c3:
				goto __obf_state_758_2;
			IL_00ce:
				goto __obf_state_758_6;
			IL_0099:
				goto __obf_state_758_1;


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
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)16) ? 2 : 4);
						continue;
					case 1:
						((Cfg.Logiccondition.ConditionCharacterStatus)(this)).StatusID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Logiccondition.ConditionCharacterStatus)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						((Cfg.Logiccondition.ConditionCharacterStatus)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 1);
						continue;
					default:
						num = ((num2 == (uint)8) ? 6 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
