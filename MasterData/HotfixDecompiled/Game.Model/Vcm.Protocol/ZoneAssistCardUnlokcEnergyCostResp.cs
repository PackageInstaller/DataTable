namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardUnlokcEnergyCostResp : IMessage<ZoneAssistCardUnlokcEnergyCostResp>, IMessage, IEquatable<ZoneAssistCardUnlokcEnergyCostResp>, IDeepCloneable<ZoneAssistCardUnlokcEnergyCostResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardUnlokcEnergyCostResp> _parser = new MessageParser<ZoneAssistCardUnlokcEnergyCostResp>(() => new ZoneAssistCardUnlokcEnergyCostResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int UnlockEnergyCostFieldNumber = 2;

		private static readonly FieldCodec<ItemMsg> _repeated_unlockEnergyCost_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> unlockEnergyCost_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardUnlokcEnergyCostResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardUnlokcEnergyCostResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> UnlockEnergyCost => unlockEnergyCost_;

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlokcEnergyCostResp()
		{
			unlockEnergyCost_ = new RepeatedField<ItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlokcEnergyCostResp(ZoneAssistCardUnlokcEnergyCostResp other)
		{
			int num = 3;
			ZoneAssistCardUnlokcEnergyCostResp zoneAssistCardUnlokcEnergyCostResp3 = default;
			ZoneAssistCardUnlokcEnergyCostResp zoneAssistCardUnlokcEnergyCostResp = default;
			object obj = default;
			while (true)
			{
				ZoneAssistCardUnlokcEnergyCostResp zoneAssistCardUnlokcEnergyCostResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneAssistCardUnlokcEnergyCostResp2 = zoneAssistCardUnlokcEnergyCostResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneAssistCardUnlokcEnergyCostResp2 = zoneAssistCardUnlokcEnergyCostResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneAssistCardUnlokcEnergyCostResp.retInfo_ = (RetInfo)obj;
						unlockEnergyCost_ = ((RepeatedField<ItemMsg>)(other.unlockEnergyCost_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneAssistCardUnlokcEnergyCostResp = zoneAssistCardUnlokcEnergyCostResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneAssistCardUnlokcEnergyCostResp3 = this;
					num = 2;
				}
				else
				{
					zoneAssistCardUnlokcEnergyCostResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUnlokcEnergyCostResp Clone()
		{
			return new ZoneAssistCardUnlokcEnergyCostResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardUnlokcEnergyCostResp)(this)).Equals((ZoneAssistCardUnlokcEnergyCostResp)(other as ZoneAssistCardUnlokcEnergyCostResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardUnlokcEnergyCostResp other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((!((RepeatedField<ItemMsg>)(unlockEnergyCost_)).Equals((RepeatedField<ItemMsg>)(other.unlockEnergyCost_))) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = (object.Equals(((ZoneAssistCardUnlokcEnergyCostResp)(this)).RetInfo, ((ZoneAssistCardUnlokcEnergyCostResp)(other)).RetInfo) ? 4 : 6);
					break;
				case 5:
					num = ((other == this) ? 2 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 ^= ((ZoneAssistCardUnlokcEnergyCostResp)(this)).RetInfo.GetHashCode();
					goto IL_001e;
				case 3:
					{
						num2 ^= unlockEnergyCost_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_001e:
					num = 3;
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
						goto __obf_state_479_default;
			__obf_state_479_default:
				if (retInfo_ != null)
				{
					goto __obf_state_479_2;
				}
				goto IL_0026;
			__obf_state_479_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardUnlokcEnergyCostResp)(this)).RetInfo));
				goto IL_0026;
			__obf_state_479_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_479_3:
				{
					((RepeatedField<ItemMsg>)(unlockEnergyCost_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_unlockEnergyCost_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_479_0;
					}
					return;
				}
			IL_0026:
				goto __obf_state_479_3;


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
					num2 = ExprUtility.Add((num2), (((RepeatedField<ItemMsg>)(unlockEnergyCost_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_unlockEnergyCost_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardUnlokcEnergyCostResp)(this)).RetInfo));
					goto IL_0069;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0069;
					}
					IL_0069:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardUnlokcEnergyCostResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_480_default;
			__obf_state_480_3:
				((ZoneAssistCardUnlokcEnergyCostResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0031;
			__obf_state_480_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_480_4;
				}
				goto IL_0068;
			__obf_state_480_4:
				if (retInfo_ == null)
				{
					goto __obf_state_480_3;
				}
				goto IL_0031;
			__obf_state_480_2:
				((RetInfo)(((ZoneAssistCardUnlokcEnergyCostResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAssistCardUnlokcEnergyCostResp)(other)).RetInfo));
				goto IL_0068;
			__obf_state_480_1:
				{
					((RepeatedField<ItemMsg>)(unlockEnergyCost_)).Add((IEnumerable<ItemMsg>)(other.unlockEnergyCost_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0031:
				goto __obf_state_480_2;
			IL_0068:
				goto __obf_state_480_1;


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
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardUnlokcEnergyCostResp)(this)).RetInfo));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						num = ((num2 == (uint)18) ? 2 : 3);
						continue;
					case 6:
						if (retInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0115;
					case 7:
						((ZoneAssistCardUnlokcEnergyCostResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0115;
					default:
						num = ((num2 != (uint)(10)) ? 5 : 6);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						{
							((RepeatedField<ItemMsg>)(unlockEnergyCost_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_unlockEnergyCost_codec));
							break;
						}
						IL_0115:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
