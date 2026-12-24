namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterForm : IMessage<ConditionCharacterForm>, IMessage, IEquatable<ConditionCharacterForm>, IDeepCloneable<ConditionCharacterForm>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterForm> _parser = new MessageParser<ConditionCharacterForm>(() => new ConditionCharacterForm());

		private UnknownFieldSet _unknownFields;

		public const int ShowPosFieldNumber = 1;

		private global::Cfg.Bubbledialogue.Position showPos_;

		public const int IpIDFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int StateFieldNumber = 3;

		private int state_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterForm> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterForm.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Bubbledialogue.Position ShowPos
		{
			get
			{
				return showPos_;
			}
			set
			{
				showPos_ = value;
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
		public int State
		{
			get
			{
				return state_;
			}
			set
			{
				state_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterForm()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterForm(ConditionCharacterForm other)
			: this()
		{
			showPos_ = other.showPos_;
			ipID_ = other.ipID_;
			state_ = other.state_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterForm Clone()
		{
			return new ConditionCharacterForm(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterForm)(this)).Equals((Cfg.Logiccondition.ConditionCharacterForm)(other as ConditionCharacterForm));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterForm other)
		{
			int num = ((other != null) ? 5 : 9);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Logiccondition.ConditionCharacterForm)(this)).IpID == ((Cfg.Logiccondition.ConditionCharacterForm)(other)).IpID) ? 2 : 0);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 1 : 6);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Logiccondition.ConditionCharacterForm)(this)).State == ((Cfg.Logiccondition.ConditionCharacterForm)(other)).State) ? 7 : 8);
					break;
				case 6:
					num = ((((Cfg.Logiccondition.ConditionCharacterForm)(this)).ShowPos != ((Cfg.Logiccondition.ConditionCharacterForm)(other)).ShowPos) ? 3 : 4);
					break;
				case 7:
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
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterForm)(this)).IpID.GetHashCode();
					goto IL_006a;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Logiccondition.ConditionCharacterForm)(this)).ShowPos != global::Cfg.Bubbledialogue.Position.Sp1)
					{
						num = 7;
						continue;
					}
					goto IL_0095;
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterForm)(this)).State.GetHashCode();
					goto IL_011c;
				case 7:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterForm)(this)).ShowPos.GetHashCode();
					goto IL_0095;
				case 5:
					if (((Cfg.Logiccondition.ConditionCharacterForm)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_006a;
				case 1:
					{
						if (((Cfg.Logiccondition.ConditionCharacterForm)(this)).State != 0)
						{
							num = 2;
							continue;
						}
						goto IL_011c;
					}
					IL_006a:
					num = 1;
					continue;
					IL_011c:
					num = 6;
					continue;
					IL_0095:
					num = 5;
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
						goto __obf_state_744_default;
			__obf_state_744_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterForm)(this)).IpID));
				goto IL_0138;
			__obf_state_744_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_744_1:
				if (((Cfg.Logiccondition.ConditionCharacterForm)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_744_6;
				}
				goto IL_0138;
			__obf_state_744_4:
				if (((Cfg.Logiccondition.ConditionCharacterForm)(this)).State != 0)
				{
					goto __obf_state_744_0;
				}
				goto IL_00cf;
			__obf_state_744_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterForm)(this)).State));
				goto IL_00cf;
			__obf_state_744_2:
				if (_unknownFields != null)
				{
					goto __obf_state_744_3;
				}
				return;
			__obf_state_744_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterForm)(this)).ShowPos));
				goto IL_00da;
			__obf_state_744_default:
				{
					if (((Cfg.Logiccondition.ConditionCharacterForm)(this)).ShowPos != global::Cfg.Bubbledialogue.Position.Sp1)
					{
						goto __obf_state_744_7;
					}
					goto IL_00da;
				}
			IL_0138:
				goto __obf_state_744_4;
			IL_00da:
				goto __obf_state_744_1;
			IL_00cf:
				goto __obf_state_744_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterForm)(this)).State))))));
					goto IL_0031;
				case 0:
					if (((Cfg.Logiccondition.ConditionCharacterForm)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_00bc;
				case 5:
					if (((Cfg.Logiccondition.ConditionCharacterForm)(this)).State != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0031;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionCharacterForm)(this)).ShowPos != global::Cfg.Bubbledialogue.Position.Sp1)
					{
						num = 3;
						continue;
					}
					goto IL_0051;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterForm)(this)).ShowPos))));
					goto IL_0051;
				case 1:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterForm)(this)).IpID))));
						goto IL_00bc;
					}
					IL_0031:
					num = 4;
					continue;
					IL_0051:
					num = 0;
					continue;
					IL_00bc:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterForm other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_745_default;
			__obf_state_745_0:
				((Cfg.Logiccondition.ConditionCharacterForm)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterForm)(other)).IpID);
				goto IL_00b8;
			__obf_state_745_2:
				if (((Cfg.Logiccondition.ConditionCharacterForm)(other)).State != 0)
				{
					goto __obf_state_745_1;
				}
				goto IL_004f;
			__obf_state_745_3:
				if (((Cfg.Logiccondition.ConditionCharacterForm)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_745_0;
				}
				goto IL_00b8;
			__obf_state_745_5:
				((Cfg.Logiccondition.ConditionCharacterForm)(this)).ShowPos = (Cfg.Bubbledialogue.Position)((int)((Cfg.Logiccondition.ConditionCharacterForm)(other)).ShowPos);
				goto IL_0069;
			__obf_state_745_default:
				if (((Cfg.Logiccondition.ConditionCharacterForm)(other)).ShowPos != global::Cfg.Bubbledialogue.Position.Sp1)
				{
					goto __obf_state_745_5;
				}
				goto IL_0069;
			__obf_state_745_1:
				((Cfg.Logiccondition.ConditionCharacterForm)(this)).State = (((Cfg.Logiccondition.ConditionCharacterForm)(other)).State);
				goto IL_004f;
			__obf_state_745_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004f:
				goto __obf_state_745_6;
			IL_0069:
				goto __obf_state_745_3;
			IL_00b8:
				goto __obf_state_745_2;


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
					case 3:
						num = ((num2 == (uint)16) ? 2 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)(24)) ? 0 : 6);
						continue;
					case 5:
						((Cfg.Logiccondition.ConditionCharacterForm)(this)).ShowPos = (Cfg.Bubbledialogue.Position)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 6:
						((Cfg.Logiccondition.ConditionCharacterForm)(this)).State = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 2:
						((Cfg.Logiccondition.ConditionCharacterForm)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
