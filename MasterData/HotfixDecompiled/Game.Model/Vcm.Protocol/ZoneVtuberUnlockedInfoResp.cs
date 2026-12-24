namespace Vcm.Protocol
{
	public sealed class ZoneVtuberUnlockedInfoResp : IMessage<ZoneVtuberUnlockedInfoResp>, IMessage, IEquatable<ZoneVtuberUnlockedInfoResp>, IDeepCloneable<ZoneVtuberUnlockedInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberUnlockedInfoResp> _parser = new MessageParser<ZoneVtuberUnlockedInfoResp>(() => new ZoneVtuberUnlockedInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int LockedListFieldNumber = 2;

		private static readonly FieldCodec<CUnlockIPCharacterCost> _repeated_lockedList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CUnlockIPCharacterCost>)(CUnlockIPCharacterCost.Parser));

		private readonly RepeatedField<CUnlockIPCharacterCost> lockedList_;

		public const int IpidCycleListFieldNumber = 4;

		private static readonly FieldCodec<Cfg.IpCharacter.CIPCharacterCycle> _repeated_ipidCycleList_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<Cfg.IpCharacter.CIPCharacterCycle>)(Cfg.IpCharacter.CIPCharacterCycle.Parser));

		private readonly RepeatedField<Cfg.IpCharacter.CIPCharacterCycle> ipidCycleList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberUnlockedInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberUnlockedInfoResp.Descriptor;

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
		public RepeatedField<CUnlockIPCharacterCost> LockedList => lockedList_;

		[DebuggerNonUserCode]
		public RepeatedField<Cfg.IpCharacter.CIPCharacterCycle> IpidCycleList => ipidCycleList_;

		[DebuggerNonUserCode]
		public ZoneVtuberUnlockedInfoResp()
		{
			lockedList_ = new RepeatedField<CUnlockIPCharacterCost>();
			ipidCycleList_ = new RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUnlockedInfoResp(ZoneVtuberUnlockedInfoResp other)
		{
			int num = 0;
			ZoneVtuberUnlockedInfoResp zoneVtuberUnlockedInfoResp3 = default;
			ZoneVtuberUnlockedInfoResp zoneVtuberUnlockedInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberUnlockedInfoResp zoneVtuberUnlockedInfoResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneVtuberUnlockedInfoResp2 = zoneVtuberUnlockedInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneVtuberUnlockedInfoResp2 = zoneVtuberUnlockedInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					{
						zoneVtuberUnlockedInfoResp.retInfo_ = (RetInfo)obj;
						lockedList_ = ((RepeatedField<CUnlockIPCharacterCost>)(other.lockedList_)).Clone();
						ipidCycleList_ = ((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(other.ipidCycleList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneVtuberUnlockedInfoResp = zoneVtuberUnlockedInfoResp2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneVtuberUnlockedInfoResp3 = this;
					num = 2;
				}
				else
				{
					zoneVtuberUnlockedInfoResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberUnlockedInfoResp Clone()
		{
			return new ZoneVtuberUnlockedInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberUnlockedInfoResp)(this)).Equals((ZoneVtuberUnlockedInfoResp)(other as ZoneVtuberUnlockedInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberUnlockedInfoResp other)
		{
			int num = ((other != null) ? 3 : 7);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(ipidCycleList_)).Equals((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(other.ipidCycleList_)) ? 2 : 9);
					break;
				case 8:
					num = ((!object.Equals(((ZoneVtuberUnlockedInfoResp)(this)).RetInfo, ((ZoneVtuberUnlockedInfoResp)(other)).RetInfo)) ? 4 : 6);
					break;
				case 0:
					return (byte)(1) != 0;
				case 9:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 0 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((!((RepeatedField<CUnlockIPCharacterCost>)(lockedList_)).Equals((RepeatedField<CUnlockIPCharacterCost>)(other.lockedList_))) ? 5 : 1);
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= lockedList_.GetHashCode();
					num2 ^= ipidCycleList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneVtuberUnlockedInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_0079;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0079;
					}
					IL_0079:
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
						goto __obf_state_1144_default;
			__obf_state_1144_0:
				((RepeatedField<CUnlockIPCharacterCost>)(lockedList_)).WriteTo(ref output, (FieldCodec<CUnlockIPCharacterCost>)(_repeated_lockedList_codec));
				((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(ipidCycleList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CIPCharacterCycle>)(_repeated_ipidCycleList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1144_3;
				}
				return;
			__obf_state_1144_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1144_1;
				}
				goto IL_00b5;
			__obf_state_1144_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1144_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberUnlockedInfoResp)(this)).RetInfo));
					goto IL_00b5;
				}
			IL_00b5:
				goto __obf_state_1144_0;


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
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<CUnlockIPCharacterCost>)(lockedList_)).CalculateSize((FieldCodec<CUnlockIPCharacterCost>)(_repeated_lockedList_codec))));
					num2 += ((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(ipidCycleList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CIPCharacterCycle>)(_repeated_ipidCycleList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberUnlockedInfoResp)(this)).RetInfo));
					goto IL_00be;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_00be;
					}
					IL_00be:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberUnlockedInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1145_default;
			__obf_state_1145_0:
				((RetInfo)(((ZoneVtuberUnlockedInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberUnlockedInfoResp)(other)).RetInfo));
				goto IL_0027;
			__obf_state_1145_2:
				((ZoneVtuberUnlockedInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_006e;
			__obf_state_1145_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1145_1;
				}
				goto IL_0027;
			__obf_state_1145_1:
				if (retInfo_ == null)
				{
					goto __obf_state_1145_2;
				}
				goto IL_006e;
			__obf_state_1145_4:
				{
					((RepeatedField<CUnlockIPCharacterCost>)(lockedList_)).Add((IEnumerable<CUnlockIPCharacterCost>)(other.lockedList_));
					((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(ipidCycleList_)).Add((IEnumerable<Cfg.IpCharacter.CIPCharacterCycle>)(other.ipidCycleList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_1145_4;
			IL_006e:
				goto __obf_state_1145_0;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 3:
						((ZoneVtuberUnlockedInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_011c;
					case 5:
						num = ((num2 != (uint)34) ? 6 : 0);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberUnlockedInfoResp)(this)).RetInfo));
						break;
					case 8:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_011c;
					case 4:
						((RepeatedField<CUnlockIPCharacterCost>)(lockedList_)).AddEntriesFrom(ref input, (FieldCodec<CUnlockIPCharacterCost>)(_repeated_lockedList_codec));
						break;
					case 0:
						((RepeatedField<Cfg.IpCharacter.CIPCharacterCycle>)(ipidCycleList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CIPCharacterCycle>)(_repeated_ipidCycleList_codec));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 8 : 9);
						continue;
					case 9:
						{
							num = ((num2 != (uint)18) ? 5 : 4);
							continue;
						}
						IL_011c:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
