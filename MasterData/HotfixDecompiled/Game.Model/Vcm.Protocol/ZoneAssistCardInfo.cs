namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardInfo : IMessage<ZoneAssistCardInfo>, IMessage, IEquatable<ZoneAssistCardInfo>, IDeepCloneable<ZoneAssistCardInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardInfo> _parser = new MessageParser<ZoneAssistCardInfo>(() => new ZoneAssistCardInfo());

		private UnknownFieldSet _unknownFields;

		public const int CardListFieldNumber = 1;

		private static readonly FieldCodec<ZoneAssistCardCardInfo> _repeated_cardList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneAssistCardCardInfo>)(ZoneAssistCardCardInfo.Parser));

		private readonly RepeatedField<ZoneAssistCardCardInfo> cardList_ = new RepeatedField<ZoneAssistCardCardInfo>();

		public const int EquipAssistIdFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_equipAssistId_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> equipAssistId_ = new RepeatedField<int>();

		public const int EneryLeftFieldNumber = 11;

		private int eneryLeft_;

		public const int EneryTotalFieldNumber = 12;

		private int eneryTotal_;

		public const int EneryPrivilegeFieldNumber = 13;

		private int eneryPrivilege_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneAssistCardCardInfo> CardList => cardList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> EquipAssistId => equipAssistId_;

		[DebuggerNonUserCode]
		public int EneryLeft
		{
			get
			{
				return eneryLeft_;
			}
			set
			{
				eneryLeft_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EneryTotal
		{
			get
			{
				return eneryTotal_;
			}
			set
			{
				eneryTotal_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EneryPrivilege
		{
			get
			{
				return eneryPrivilege_;
			}
			set
			{
				eneryPrivilege_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardInfo(ZoneAssistCardInfo other)
			: this()
		{
			cardList_ = ((RepeatedField<ZoneAssistCardCardInfo>)(other.cardList_)).Clone();
			equipAssistId_ = ((RepeatedField<int>)(other.equipAssistId_)).Clone();
			eneryLeft_ = other.eneryLeft_;
			eneryTotal_ = other.eneryTotal_;
			eneryPrivilege_ = other.eneryPrivilege_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardInfo Clone()
		{
			return new ZoneAssistCardInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardInfo)(this)).Equals((ZoneAssistCardInfo)(other as ZoneAssistCardInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardInfo other)
		{
			int num = ((other == null) ? 1 : 11);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 11:
					num = ((other == this) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneAssistCardInfo)(this)).EneryPrivilege == ((ZoneAssistCardInfo)(other)).EneryPrivilege) ? 2 : 6);
					break;
				case 13:
					num = ((((ZoneAssistCardInfo)(this)).EneryLeft != ((ZoneAssistCardInfo)(other)).EneryLeft) ? 5 : 4);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((((ZoneAssistCardInfo)(this)).EneryTotal == ((ZoneAssistCardInfo)(other)).EneryTotal) ? 7 : 10);
					break;
				case 9:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<ZoneAssistCardCardInfo>)(cardList_)).Equals((RepeatedField<ZoneAssistCardCardInfo>)(other.cardList_)) ? 8 : 9);
					break;
				case 10:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 8:
					num = ((!((RepeatedField<int>)(equipAssistId_)).Equals((RepeatedField<int>)(other.equipAssistId_))) ? 12 : 13);
					break;
				case 2:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardInfo)(this)).EneryTotal.GetHashCode()));
					goto IL_0136;
				default:
					num2 = 1;
					num2 ^= cardList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (equipAssistId_.GetHashCode()));
					if (((ZoneAssistCardInfo)(this)).EneryLeft != 0)
					{
						num = 3;
						continue;
					}
					goto IL_012b;
				case 5:
					if (((ZoneAssistCardInfo)(this)).EneryPrivilege != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00e5;
				case 3:
					num2 ^= ((ZoneAssistCardInfo)(this)).EneryLeft.GetHashCode();
					goto IL_012b;
				case 7:
					num2 ^= ((ZoneAssistCardInfo)(this)).EneryPrivilege.GetHashCode();
					goto IL_00e5;
				case 2:
					{
						if (((ZoneAssistCardInfo)(this)).EneryTotal != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0136;
					}
					IL_0136:
					num = 5;
					continue;
					IL_00e5:
					num = 4;
					continue;
					IL_012b:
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
						goto __obf_state_454_default;
			__obf_state_454_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_454_2:
				if (_unknownFields != null)
				{
					goto __obf_state_454_1;
				}
				return;
			__obf_state_454_5:
				if (((ZoneAssistCardInfo)(this)).EneryTotal != 0)
				{
					goto __obf_state_454_6;
				}
				goto IL_00b1;
			__obf_state_454_default:
				((RepeatedField<ZoneAssistCardCardInfo>)(cardList_)).WriteTo(ref output, (FieldCodec<ZoneAssistCardCardInfo>)(_repeated_cardList_codec));
				((RepeatedField<int>)(equipAssistId_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_equipAssistId_codec));
				if (((ZoneAssistCardInfo)(this)).EneryLeft != 0)
				{
					goto __obf_state_454_3;
				}
				goto IL_0107;
			__obf_state_454_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardInfo)(this)).EneryTotal));
				goto IL_00b1;
			__obf_state_454_4:
				if (((ZoneAssistCardInfo)(this)).EneryPrivilege != 0)
				{
					goto __obf_state_454_7;
				}
				goto IL_006e;
			__obf_state_454_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardInfo)(this)).EneryPrivilege));
				goto IL_006e;
			__obf_state_454_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardInfo)(this)).EneryLeft));
					goto IL_0107;
				}
			IL_00b1:
				goto __obf_state_454_4;
			IL_006e:
				goto __obf_state_454_2;
			IL_0107:
				goto __obf_state_454_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((ZoneAssistCardInfo)(this)).EneryTotal != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004b;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<ZoneAssistCardCardInfo>)(cardList_)).CalculateSize((FieldCodec<ZoneAssistCardCardInfo>)(_repeated_cardList_codec));
					num2 += ((RepeatedField<int>)(equipAssistId_)).CalculateSize((FieldCodec<int>)(_repeated_equipAssistId_codec));
					if (((ZoneAssistCardInfo)(this)).EneryLeft != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0126;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardInfo)(this)).EneryPrivilege))));
					goto IL_015a;
				case 4:
					if (((ZoneAssistCardInfo)(this)).EneryPrivilege != 0)
					{
						num = 6;
						continue;
					}
					goto IL_015a;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardInfo)(this)).EneryTotal));
					goto IL_004b;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardInfo)(this)).EneryLeft))))));
						goto IL_0126;
					}
					IL_015a:
					num = 0;
					continue;
					IL_004b:
					num = 4;
					continue;
					IL_0126:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_455_default;
			__obf_state_455_5:
				if (((ZoneAssistCardInfo)(other)).EneryPrivilege != 0)
				{
					goto __obf_state_455_4;
				}
				goto IL_003e;
			__obf_state_455_default:
				((RepeatedField<ZoneAssistCardCardInfo>)(cardList_)).Add((IEnumerable<ZoneAssistCardCardInfo>)(other.cardList_));
				((RepeatedField<int>)(equipAssistId_)).Add((IEnumerable<int>)(other.equipAssistId_));
				if (((ZoneAssistCardInfo)(other)).EneryLeft != 0)
				{
					goto __obf_state_455_3;
				}
				goto IL_0115;
			__obf_state_455_4:
				((ZoneAssistCardInfo)(this)).EneryPrivilege = (((ZoneAssistCardInfo)(other)).EneryPrivilege);
				goto IL_003e;
			__obf_state_455_3:
				((ZoneAssistCardInfo)(this)).EneryLeft = (((ZoneAssistCardInfo)(other)).EneryLeft);
				goto IL_0115;
			__obf_state_455_6:
				if (((ZoneAssistCardInfo)(other)).EneryTotal != 0)
				{
					goto __obf_state_455_0;
				}
				goto IL_0097;
			__obf_state_455_0:
				((ZoneAssistCardInfo)(this)).EneryTotal = (((ZoneAssistCardInfo)(other)).EneryTotal);
				goto IL_0097;
			__obf_state_455_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0097:
				goto __obf_state_455_5;
			IL_003e:
				goto __obf_state_455_2;
			IL_0115:
				goto __obf_state_455_6;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						((RepeatedField<ZoneAssistCardCardInfo>)(cardList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneAssistCardCardInfo>)(_repeated_cardList_codec));
						break;
					case 12:
						if (num2 != (uint)18)
						{
							goto IL_0142;
						}
						goto IL_017a;
					case 4:
						((ZoneAssistCardInfo)(this)).EneryPrivilege = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 2 : 7);
						continue;
					case 6:
						((RepeatedField<int>)(equipAssistId_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_equipAssistId_codec));
						break;
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 1:
						if (num2 == (uint)104)
						{
							num = 4;
							continue;
						}
						goto IL_0142;
					case 2:
						((ZoneAssistCardInfo)(this)).EneryLeft = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)18) ? 10 : 0);
						continue;
					case 5:
						if (num2 != (uint)16)
						{
							num = 12;
							continue;
						}
						goto IL_017a;
					case 7:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 3 : 1);
						continue;
					case 10:
						num = ((num2 != (uint)(10)) ? 5 : 11);
						continue;
					case 3:
						{
							((ZoneAssistCardInfo)(this)).EneryTotal = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_017a:
						num = 6;
						continue;
						IL_0142:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
