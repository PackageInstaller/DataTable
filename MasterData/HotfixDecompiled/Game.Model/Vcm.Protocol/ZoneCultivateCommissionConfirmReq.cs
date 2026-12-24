namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionConfirmReq : IMessage<ZoneCultivateCommissionConfirmReq>, IMessage, IEquatable<ZoneCultivateCommissionConfirmReq>, IDeepCloneable<ZoneCultivateCommissionConfirmReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionConfirmReq> _parser = new MessageParser<ZoneCultivateCommissionConfirmReq>(() => new ZoneCultivateCommissionConfirmReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int SaveInfoListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateSaveChessCardInfoMsg> _repeated_saveInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateSaveChessCardInfoMsg>)(ZoneCultivateSaveChessCardInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivateSaveChessCardInfoMsg> saveInfoList_ = new RepeatedField<ZoneCultivateSaveChessCardInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionConfirmReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[166];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionConfirmReq.Descriptor;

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
		public RepeatedField<ZoneCultivateSaveChessCardInfoMsg> SaveInfoList => saveInfoList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionConfirmReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionConfirmReq(ZoneCultivateCommissionConfirmReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			saveInfoList_ = ((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(other.saveInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionConfirmReq Clone()
		{
			return new ZoneCultivateCommissionConfirmReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionConfirmReq)(this)).Equals((ZoneCultivateCommissionConfirmReq)(other as ZoneCultivateCommissionConfirmReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionConfirmReq other)
		{
			int num = ((other != null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 2 : 1);
					break;
				case 4:
					num = (((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(saveInfoList_)).Equals((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(other.saveInfoList_)) ? 3 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((((ZoneCultivateCommissionConfirmReq)(this)).ScriptId != ((ZoneCultivateCommissionConfirmReq)(other)).ScriptId) ? 0 : 4);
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
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= saveInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneCultivateCommissionConfirmReq)(this)).ScriptId.GetHashCode();
					goto IL_0036;
				default:
					num2 = 1;
					if (((ZoneCultivateCommissionConfirmReq)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0036:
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
						goto __obf_state_860_default;
			__obf_state_860_default:
				if (((ZoneCultivateCommissionConfirmReq)(this)).ScriptId != 0)
				{
					goto __obf_state_860_0;
				}
				goto IL_002d;
			__obf_state_860_1:
				((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(saveInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateSaveChessCardInfoMsg>)(_repeated_saveInfoList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_860_2;
				}
				return;
			__obf_state_860_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCommissionConfirmReq)(this)).ScriptId));
				goto IL_002d;
			__obf_state_860_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_002d:
				goto __obf_state_860_1;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(saveInfoList_)).CalculateSize((FieldCodec<ZoneCultivateSaveChessCardInfoMsg>)(_repeated_saveInfoList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateCommissionConfirmReq)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCommissionConfirmReq)(this)).ScriptId))))));
						goto IL_0036;
					}
					IL_0036:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionConfirmReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_861_default;
			__obf_state_861_default:
				if (((ZoneCultivateCommissionConfirmReq)(other)).ScriptId != 0)
				{
					goto __obf_state_861_1;
				}
				goto IL_0025;
			__obf_state_861_1:
				((ZoneCultivateCommissionConfirmReq)(this)).ScriptId = (((ZoneCultivateCommissionConfirmReq)(other)).ScriptId);
				goto IL_0025;
			__obf_state_861_0:
				{
					((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(saveInfoList_)).Add((IEnumerable<ZoneCultivateSaveChessCardInfoMsg>)(other.saveInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_861_0;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((ZoneCultivateCommissionConfirmReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)18) ? 0 : 5);
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(saveInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateSaveChessCardInfoMsg>)(_repeated_saveInfoList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
