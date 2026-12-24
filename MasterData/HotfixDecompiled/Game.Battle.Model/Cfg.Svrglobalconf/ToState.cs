namespace Cfg.Svrglobalconf
{
	public sealed class ToState : IMessage<ToState>, IMessage, IEquatable<ToState>, IDeepCloneable<ToState>, IBufferMessage
	{
		private static readonly MessageParser<ToState> _parser = new MessageParser<ToState>(() => new ToState());

		private UnknownFieldSet _unknownFields;

		public const int StateFieldNumber = 1;

		private int state_;

		public const int YesOrNoFieldNumber = 2;

		private int yesOrNo_;

		[DebuggerNonUserCode]
		public static MessageParser<ToState> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrglobalconfReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ToState.Descriptor;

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
		public int YesOrNo
		{
			get
			{
				return yesOrNo_;
			}
			set
			{
				yesOrNo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ToState()
		{
		}

		[DebuggerNonUserCode]
		public ToState(ToState other)
			: this()
		{
			state_ = other.state_;
			yesOrNo_ = other.yesOrNo_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ToState Clone()
		{
			return new ToState(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ToState)(this)).Equals((ToState)(other as ToState));
		}

		[DebuggerNonUserCode]
		public bool Equals(ToState other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 5 : 6);
					break;
				case 5:
					num = ((((ToState)(this)).State == ((ToState)(other)).State) ? 2 : 1);
					break;
				case 2:
					num = ((((ToState)(this)).YesOrNo != ((ToState)(other)).YesOrNo) ? 4 : 3);
					break;
				case 6:
					return (byte)(1) != 0;
				case 3:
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
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ToState)(this)).State.GetHashCode();
					goto IL_0026;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ToState)(this)).State != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 3:
					if (((ToState)(this)).YesOrNo != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0043;
				case 0:
					{
						num2 ^= ((ToState)(this)).YesOrNo.GetHashCode();
						goto IL_0043;
					}
					IL_0026:
					num = 3;
					continue;
					IL_0043:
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
						goto __obf_state_393_default;
			__obf_state_393_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ToState)(this)).YesOrNo));
				goto IL_0026;
			__obf_state_393_0:
				if (_unknownFields != null)
				{
					goto __obf_state_393_5;
				}
				return;
			__obf_state_393_default:
				if (((ToState)(this)).State != 0)
				{
					goto __obf_state_393_4;
				}
				goto IL_009c;
			__obf_state_393_3:
				if (((ToState)(this)).YesOrNo != 0)
				{
					goto __obf_state_393_2;
				}
				goto IL_0026;
			__obf_state_393_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_393_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ToState)(this)).State));
					goto IL_009c;
				}
			IL_0026:
				goto __obf_state_393_0;
			IL_009c:
				goto __obf_state_393_3;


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
				case 4:
					if (((ToState)(this)).YesOrNo != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0029;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ToState)(this)).YesOrNo));
					goto IL_0029;
				default:
					num2 = 0;
					if (((ToState)(this)).State != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009f;
				case 2:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ToState)(this)).State))));
						goto IL_009f;
					}
					IL_009f:
					num = 4;
					continue;
					IL_0029:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ToState other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_394_default;
			__obf_state_394_0:
				((ToState)(this)).YesOrNo = (((ToState)(other)).YesOrNo);
				goto IL_0093;
			__obf_state_394_3:
				if (((ToState)(other)).YesOrNo != 0)
				{
					goto __obf_state_394_0;
				}
				goto IL_0093;
			__obf_state_394_1:
				((ToState)(this)).State = (((ToState)(other)).State);
				goto IL_0024;
			__obf_state_394_default:
				if (((ToState)(other)).State != 0)
				{
					goto __obf_state_394_1;
				}
				goto IL_0024;
			__obf_state_394_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_394_3;
			IL_0093:
				goto __obf_state_394_4;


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
					case 0:
						num = ((num2 == (uint)16) ? 5 : 3);
						continue;
					case 2:
						((ToState)(this)).State = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 5:
						((ToState)(this)).YesOrNo = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
