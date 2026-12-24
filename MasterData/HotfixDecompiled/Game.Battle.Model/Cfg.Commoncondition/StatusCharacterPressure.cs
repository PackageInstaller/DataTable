namespace Cfg.Commoncondition
{
	public sealed class StatusCharacterPressure : IMessage<StatusCharacterPressure>, IMessage, IEquatable<StatusCharacterPressure>, IDeepCloneable<StatusCharacterPressure>, IBufferMessage
	{
		private static readonly MessageParser<StatusCharacterPressure> _parser = new MessageParser<StatusCharacterPressure>(() => new StatusCharacterPressure());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int PressurePercentFieldNumber = 2;

		private int pressurePercent_;

		public const int ScriptIDFieldNumber = 3;

		private int scriptID_;

		[DebuggerNonUserCode]
		public static MessageParser<StatusCharacterPressure> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.StatusCharacterPressure.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PressurePercent
		{
			get
			{
				return pressurePercent_;
			}
			set
			{
				pressurePercent_ = value;
			}
		}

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
		public StatusCharacterPressure()
		{
		}

		[DebuggerNonUserCode]
		public StatusCharacterPressure(StatusCharacterPressure other)
			: this()
		{
			ipId_ = other.ipId_;
			pressurePercent_ = other.pressurePercent_;
			scriptID_ = other.scriptID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StatusCharacterPressure Clone()
		{
			return new StatusCharacterPressure(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.StatusCharacterPressure)(this)).Equals((Cfg.Commoncondition.StatusCharacterPressure)(other as StatusCharacterPressure));
		}

		[DebuggerNonUserCode]
		public bool Equals(StatusCharacterPressure other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Commoncondition.StatusCharacterPressure)(this)).IpId != ((Cfg.Commoncondition.StatusCharacterPressure)(other)).IpId) ? 9 : 3);
					break;
				case 2:
					return (byte)(1) != 0;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoncondition.StatusCharacterPressure)(this)).PressurePercent != ((Cfg.Commoncondition.StatusCharacterPressure)(other)).PressurePercent) ? 8 : 0);
					break;
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Commoncondition.StatusCharacterPressure)(this)).ScriptID == ((Cfg.Commoncondition.StatusCharacterPressure)(other)).ScriptID) ? 6 : 7);
					break;
				case 4:
					num = ((other != this) ? 5 : 2);
					break;
				case 6:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((Cfg.Commoncondition.StatusCharacterPressure)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0101;
				case 6:
					num2 ^= ((Cfg.Commoncondition.StatusCharacterPressure)(this)).PressurePercent.GetHashCode();
					goto IL_00f6;
				case 1:
					num2 ^= ((Cfg.Commoncondition.StatusCharacterPressure)(this)).ScriptID.GetHashCode();
					goto IL_0101;
				case 2:
					num2 ^= ((Cfg.Commoncondition.StatusCharacterPressure)(this)).IpId.GetHashCode();
					goto IL_0049;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.StatusCharacterPressure)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0049;
				case 4:
					if (((Cfg.Commoncondition.StatusCharacterPressure)(this)).PressurePercent != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f6;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0101:
					num = 5;
					continue;
					IL_0049:
					num = 4;
					continue;
					IL_00f6:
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
						goto __obf_state_1223_default;
			__obf_state_1223_7:
				if (((Cfg.Commoncondition.StatusCharacterPressure)(this)).ScriptID != 0)
				{
					goto __obf_state_1223_0;
				}
				goto IL_0121;
			__obf_state_1223_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.StatusCharacterPressure)(this)).PressurePercent));
				goto IL_0116;
			__obf_state_1223_6:
				if (((Cfg.Commoncondition.StatusCharacterPressure)(this)).PressurePercent != 0)
				{
					goto __obf_state_1223_4;
				}
				goto IL_0116;
			__obf_state_1223_default:
				if (((Cfg.Commoncondition.StatusCharacterPressure)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1223_5;
				}
				goto IL_00d2;
			__obf_state_1223_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.StatusCharacterPressure)(this)).IpId));
				goto IL_00d2;
			__obf_state_1223_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.StatusCharacterPressure)(this)).ScriptID));
				goto IL_0121;
			__obf_state_1223_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1223_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1223_1;
					}
					return;
				}
			IL_0116:
				goto __obf_state_1223_7;
			IL_00d2:
				goto __obf_state_1223_6;
			IL_0121:
				goto __obf_state_1223_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Cfg.Commoncondition.StatusCharacterPressure)(this)).PressurePercent != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d4;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.StatusCharacterPressure)(this)).ScriptID))));
					goto IL_0031;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.StatusCharacterPressure)(this)).PressurePercent))));
					goto IL_00d4;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.StatusCharacterPressure)(this)).IpId))));
					goto IL_0063;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((Cfg.Commoncondition.StatusCharacterPressure)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.StatusCharacterPressure)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 0;
							continue;
						}
						goto IL_0063;
					}
					IL_00d4:
					num = 4;
					continue;
					IL_0063:
					num = 2;
					continue;
					IL_0031:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StatusCharacterPressure other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1224_default;
			__obf_state_1224_5:
				((Cfg.Commoncondition.StatusCharacterPressure)(this)).PressurePercent = (((Cfg.Commoncondition.StatusCharacterPressure)(other)).PressurePercent);
				goto IL_0063;
			__obf_state_1224_1:
				if (((Cfg.Commoncondition.StatusCharacterPressure)(other)).ScriptID != 0)
				{
					goto __obf_state_1224_0;
				}
				goto IL_00e3;
			__obf_state_1224_default:
				if (((Cfg.Commoncondition.StatusCharacterPressure)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1224_2;
				}
				goto IL_00cd;
			__obf_state_1224_6:
				if (((Cfg.Commoncondition.StatusCharacterPressure)(other)).PressurePercent != 0)
				{
					goto __obf_state_1224_5;
				}
				goto IL_0063;
			__obf_state_1224_2:
				((Cfg.Commoncondition.StatusCharacterPressure)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoncondition.StatusCharacterPressure)(other)).IpId);
				goto IL_00cd;
			__obf_state_1224_0:
				((Cfg.Commoncondition.StatusCharacterPressure)(this)).ScriptID = (((Cfg.Commoncondition.StatusCharacterPressure)(other)).ScriptID);
				goto IL_00e3;
			__obf_state_1224_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e3:
				goto __obf_state_1224_4;
			IL_00cd:
				goto __obf_state_1224_6;
			IL_0063:
				goto __obf_state_1224_1;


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
					case 2:
						((Cfg.Commoncondition.StatusCharacterPressure)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Commoncondition.StatusCharacterPressure)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						num = ((num2 == (uint)(24)) ? 2 : 1);
						continue;
					default:
						num = ((num2 == (uint)8) ? 7 : 5);
						continue;
					case 6:
						((Cfg.Commoncondition.StatusCharacterPressure)(this)).PressurePercent = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 3 : 6);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
