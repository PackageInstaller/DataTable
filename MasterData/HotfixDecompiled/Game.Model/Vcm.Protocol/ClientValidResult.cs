namespace Vcm.Protocol
{
	public sealed class ClientValidResult : IMessage<ClientValidResult>, IMessage, IEquatable<ClientValidResult>, IDeepCloneable<ClientValidResult>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientValidResult> _parser = new MessageParser<ClientValidResult>(() => new ClientValidResult());

		private UnknownFieldSet _unknownFields;

		public const int WinnerFieldNumber = 1;

		private int winner_;

		public const int RoleResultsFieldNumber = 2;

		private static readonly FieldCodec<ClientValidRoleResult> _repeated_roleResults_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ClientValidRoleResult>)(ClientValidRoleResult.Parser));

		private readonly RepeatedField<ClientValidRoleResult> roleResults_ = new RepeatedField<ClientValidRoleResult>();

		public const int FrameCountFieldNumber = 3;

		private int frameCount_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientValidResult> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientValidResult.Descriptor;

		[DebuggerNonUserCode]
		public int Winner
		{
			get
			{
				return winner_;
			}
			set
			{
				winner_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ClientValidRoleResult> RoleResults => roleResults_;

		[DebuggerNonUserCode]
		public int FrameCount
		{
			get
			{
				return frameCount_;
			}
			set
			{
				frameCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientValidResult()
		{
		}

		[DebuggerNonUserCode]
		public ClientValidResult(ClientValidResult other)
			: this()
		{
			winner_ = other.winner_;
			roleResults_ = ((RepeatedField<ClientValidRoleResult>)(other.roleResults_)).Clone();
			frameCount_ = other.frameCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ClientValidResult Clone()
		{
			return new ClientValidResult(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientValidResult)(this)).Equals((ClientValidResult)(other as ClientValidResult));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientValidResult other)
		{
			int num = ((other == null) ? 1 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((ClientValidResult)(this)).Winner != ((ClientValidResult)(other)).Winner) ? 7 : 4);
					break;
				case 2:
					num = ((((ClientValidResult)(this)).FrameCount == ((ClientValidResult)(other)).FrameCount) ? 8 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 6 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<ClientValidRoleResult>)(roleResults_)).Equals((RepeatedField<ClientValidRoleResult>)(other.roleResults_)) ? 2 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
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
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ClientValidResult)(this)).FrameCount.GetHashCode()));
					goto IL_0044;
				case 3:
					num2 ^= roleResults_.GetHashCode();
					if (((ClientValidResult)(this)).FrameCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0044;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ClientValidResult)(this)).Winner != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004c;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((ClientValidResult)(this)).Winner.GetHashCode()));
						goto IL_004c;
					}
					IL_004c:
					num = 3;
					continue;
					IL_0044:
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
						goto __obf_state_27_default;
			__obf_state_27_3:
				((RepeatedField<ClientValidRoleResult>)(roleResults_)).WriteTo(ref output, (FieldCodec<ClientValidRoleResult>)(_repeated_roleResults_codec));
				if (((ClientValidResult)(this)).FrameCount != 0)
				{
					goto __obf_state_27_0;
				}
				goto IL_008a;
			__obf_state_27_default:
				if (((ClientValidResult)(this)).Winner != 0)
				{
					goto __obf_state_27_2;
				}
				goto IL_0026;
			__obf_state_27_4:
				if (_unknownFields != null)
				{
					goto __obf_state_27_5;
				}
				return;
			__obf_state_27_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidResult)(this)).FrameCount));
				goto IL_008a;
			__obf_state_27_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidResult)(this)).Winner));
				goto IL_0026;
			__obf_state_27_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008a:
				goto __obf_state_27_4;
			IL_0026:
				goto __obf_state_27_3;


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
				case 3:
					num2 += ((RepeatedField<ClientValidRoleResult>)(roleResults_)).CalculateSize((FieldCodec<ClientValidRoleResult>)(_repeated_roleResults_codec));
					if (((ClientValidResult)(this)).FrameCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f3;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ClientValidResult)(this)).Winner));
					goto IL_0097;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ClientValidResult)(this)).Winner != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0097;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ClientValidResult)(this)).FrameCount))));
						goto IL_00f3;
					}
					IL_00f3:
					num = 0;
					continue;
					IL_0097:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientValidResult other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_28_default;
			__obf_state_28_4:
				((ClientValidResult)(this)).FrameCount = (((ClientValidResult)(other)).FrameCount);
				goto IL_0041;
			__obf_state_28_default:
				if (((ClientValidResult)(other)).Winner != 0)
				{
					goto __obf_state_28_1;
				}
				goto IL_00a9;
			__obf_state_28_0:
				((RepeatedField<ClientValidRoleResult>)(roleResults_)).Add((IEnumerable<ClientValidRoleResult>)(other.roleResults_));
				if (((ClientValidResult)(other)).FrameCount != 0)
				{
					goto __obf_state_28_4;
				}
				goto IL_0041;
			__obf_state_28_1:
				((ClientValidResult)(this)).Winner = (((ClientValidResult)(other)).Winner);
				goto IL_00a9;
			__obf_state_28_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_28_2;
			IL_00a9:
				goto __obf_state_28_0;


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
					case 5:
						((RepeatedField<ClientValidRoleResult>)(roleResults_)).AddEntriesFrom(ref input, (FieldCodec<ClientValidRoleResult>)(_repeated_roleResults_codec));
						break;
					case 0:
						((ClientValidResult)(this)).Winner = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)18) ? 5 : 7);
						continue;
					case 7:
						num = ((num2 != (uint)(24)) ? 4 : 3);
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 3:
						((ClientValidResult)(this)).FrameCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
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
