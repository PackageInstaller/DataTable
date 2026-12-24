namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSaveChessCardReq : IMessage<ZoneCultivateSaveChessCardReq>, IMessage, IEquatable<ZoneCultivateSaveChessCardReq>, IDeepCloneable<ZoneCultivateSaveChessCardReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSaveChessCardReq> _parser = new MessageParser<ZoneCultivateSaveChessCardReq>(() => new ZoneCultivateSaveChessCardReq());

		private UnknownFieldSet _unknownFields;

		public const int InfoListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateSaveChessCardInfoMsg> _repeated_infoList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateSaveChessCardInfoMsg>)(ZoneCultivateSaveChessCardInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivateSaveChessCardInfoMsg> infoList_ = new RepeatedField<ZoneCultivateSaveChessCardInfoMsg>();

		public const int ScriptIdFieldNumber = 2;

		private int scriptId_;

		public const int GiveUpSourceFieldNumber = 3;

		private int giveUpSource_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSaveChessCardReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[139];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSaveChessCardReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateSaveChessCardInfoMsg> InfoList => infoList_;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GiveUpSource
		{
			get
			{
				return giveUpSource_;
			}
			set
			{
				giveUpSource_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardReq(ZoneCultivateSaveChessCardReq other)
			: this()
		{
			infoList_ = ((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(other.infoList_)).Clone();
			scriptId_ = other.scriptId_;
			giveUpSource_ = other.giveUpSource_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardReq Clone()
		{
			return new ZoneCultivateSaveChessCardReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSaveChessCardReq)(this)).Equals((ZoneCultivateSaveChessCardReq)(other as ZoneCultivateSaveChessCardReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSaveChessCardReq other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(infoList_)).Equals((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(other.infoList_)) ? 9 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 9:
					num = ((((ZoneCultivateSaveChessCardReq)(this)).ScriptId == ((ZoneCultivateSaveChessCardReq)(other)).ScriptId) ? 6 : 2);
					break;
				case 1:
					num = ((other != this) ? 0 : 8);
					break;
				case 8:
					return (byte)(1) != 0;
				case 6:
					num = ((((ZoneCultivateSaveChessCardReq)(this)).GiveUpSource == ((ZoneCultivateSaveChessCardReq)(other)).GiveUpSource) ? 7 : 4);
					break;
				case 7:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((ZoneCultivateSaveChessCardReq)(this)).ScriptId.GetHashCode();
					goto IL_009a;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateSaveChessCardReq)(this)).GiveUpSource.GetHashCode()));
					goto IL_0036;
				default:
					num2 = 1;
					num2 ^= infoList_.GetHashCode();
					if (((ZoneCultivateSaveChessCardReq)(this)).ScriptId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009a;
				case 4:
					{
						if (((ZoneCultivateSaveChessCardReq)(this)).GiveUpSource != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0036;
					}
					IL_0036:
					num = 2;
					continue;
					IL_009a:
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
						goto __obf_state_813_default;
			__obf_state_813_4:
				if (_unknownFields != null)
				{
					goto __obf_state_813_0;
				}
				return;
			__obf_state_813_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSaveChessCardReq)(this)).GiveUpSource));
				goto IL_00c6;
			__obf_state_813_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSaveChessCardReq)(this)).ScriptId));
				goto IL_00bb;
			__obf_state_813_2:
				if (((ZoneCultivateSaveChessCardReq)(this)).GiveUpSource != 0)
				{
					goto __obf_state_813_1;
				}
				goto IL_00c6;
			__obf_state_813_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_813_default:
				{
					((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(infoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateSaveChessCardInfoMsg>)(_repeated_infoList_codec));
					if (((ZoneCultivateSaveChessCardReq)(this)).ScriptId != 0)
					{
						goto __obf_state_813_5;
					}
					goto IL_00bb;
				}
			IL_00c6:
				goto __obf_state_813_4;
			IL_00bb:
				goto __obf_state_813_2;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ZoneCultivateSaveChessCardReq)(this)).GiveUpSource != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00cd;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSaveChessCardReq)(this)).GiveUpSource));
					goto IL_00cd;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateSaveChessCardReq)(this)).ScriptId))));
					goto IL_007f;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(infoList_)).CalculateSize((FieldCodec<ZoneCultivateSaveChessCardInfoMsg>)(_repeated_infoList_codec));
					if (((ZoneCultivateSaveChessCardReq)(this)).ScriptId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_007f;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00cd:
					num = 4;
					continue;
					IL_007f:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSaveChessCardReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_814_default;
			__obf_state_814_default:
				((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(infoList_)).Add((IEnumerable<ZoneCultivateSaveChessCardInfoMsg>)(other.infoList_));
				if (((ZoneCultivateSaveChessCardReq)(other)).ScriptId != 0)
				{
					goto __obf_state_814_0;
				}
				goto IL_00ae;
			__obf_state_814_2:
				if (((ZoneCultivateSaveChessCardReq)(other)).GiveUpSource != 0)
				{
					goto __obf_state_814_4;
				}
				goto IL_0060;
			__obf_state_814_4:
				((ZoneCultivateSaveChessCardReq)(this)).GiveUpSource = (((ZoneCultivateSaveChessCardReq)(other)).GiveUpSource);
				goto IL_0060;
			__obf_state_814_0:
				((ZoneCultivateSaveChessCardReq)(this)).ScriptId = (((ZoneCultivateSaveChessCardReq)(other)).ScriptId);
				goto IL_00ae;
			__obf_state_814_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ae:
				goto __obf_state_814_2;
			IL_0060:
				goto __obf_state_814_3;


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
					case 3:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 6);
						continue;
					case 2:
						((ZoneCultivateSaveChessCardReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ZoneCultivateSaveChessCardReq)(this)).GiveUpSource = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 1);
						continue;
					case 1:
						num = ((num2 == (uint)16) ? 2 : 3);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(infoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateSaveChessCardInfoMsg>)(_repeated_infoList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
