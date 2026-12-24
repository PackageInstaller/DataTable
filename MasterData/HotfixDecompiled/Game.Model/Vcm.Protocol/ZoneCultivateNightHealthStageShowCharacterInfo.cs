namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNightHealthStageShowCharacterInfo : IMessage<ZoneCultivateNightHealthStageShowCharacterInfo>, IMessage, IEquatable<ZoneCultivateNightHealthStageShowCharacterInfo>, IDeepCloneable<ZoneCultivateNightHealthStageShowCharacterInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNightHealthStageShowCharacterInfo> _parser = new MessageParser<ZoneCultivateNightHealthStageShowCharacterInfo>(() => new ZoneCultivateNightHealthStageShowCharacterInfo());

		private UnknownFieldSet _unknownFields;

		public const int HealthIpIdFieldNumber = 1;

		private int healthIpId_;

		public const int PressureFieldNumber = 2;

		private int pressure_;

		public const int ClearStatusListFieldNumber = 10;

		private static readonly FieldCodec<int> _repeated_clearStatusList_codec = FieldCodec.ForInt32(((uint)82));

		private readonly RepeatedField<int> clearStatusList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNightHealthStageShowCharacterInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNightHealthStageShowCharacterInfo.Descriptor;

		[DebuggerNonUserCode]
		public int HealthIpId
		{
			get
			{
				return healthIpId_;
			}
			set
			{
				healthIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Pressure
		{
			get
			{
				return pressure_;
			}
			set
			{
				pressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ClearStatusList => clearStatusList_;

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowCharacterInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowCharacterInfo(ZoneCultivateNightHealthStageShowCharacterInfo other)
			: this()
		{
			healthIpId_ = other.healthIpId_;
			pressure_ = other.pressure_;
			clearStatusList_ = ((RepeatedField<int>)(other.clearStatusList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowCharacterInfo Clone()
		{
			return new ZoneCultivateNightHealthStageShowCharacterInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Equals((ZoneCultivateNightHealthStageShowCharacterInfo)(other as ZoneCultivateNightHealthStageShowCharacterInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNightHealthStageShowCharacterInfo other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!((RepeatedField<int>)(clearStatusList_)).Equals((RepeatedField<int>)(other.clearStatusList_))) ? 1 : 7);
					break;
				case 4:
					num = ((other != this) ? 0 : 8);
					break;
				case 8:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).HealthIpId != ((ZoneCultivateNightHealthStageShowCharacterInfo)(other)).HealthIpId) ? 2 : 9);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Pressure == ((ZoneCultivateNightHealthStageShowCharacterInfo)(other)).Pressure) ? 3 : 6);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Pressure != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d5;
				case 4:
					num2 ^= clearStatusList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).HealthIpId.GetHashCode()));
					goto IL_006e;
				default:
					num2 = 1;
					if (((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).HealthIpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006e;
				case 1:
					{
						num2 ^= ((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Pressure.GetHashCode();
						goto IL_00d5;
					}
					IL_006e:
					num = 5;
					continue;
					IL_00d5:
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
						goto __obf_state_672_default;
			__obf_state_672_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).HealthIpId));
				goto IL_0056;
			__obf_state_672_1:
				((RepeatedField<int>)(clearStatusList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_clearStatusList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_672_0;
				}
				return;
			__obf_state_672_default:
				if (((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).HealthIpId != 0)
				{
					goto __obf_state_672_3;
				}
				goto IL_0056;
			__obf_state_672_5:
				if (((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Pressure != 0)
				{
					goto __obf_state_672_4;
				}
				goto IL_004e;
			__obf_state_672_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_672_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Pressure));
					goto IL_004e;
				}
			IL_0056:
				goto __obf_state_672_5;
			IL_004e:
				goto __obf_state_672_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).HealthIpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00df;
				case 3:
					num2 += ((RepeatedField<int>)(clearStatusList_)).CalculateSize((FieldCodec<int>)(_repeated_clearStatusList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).HealthIpId));
					goto IL_00df;
				case 5:
					if (((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Pressure != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009f;
				case 1:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Pressure))));
						goto IL_009f;
					}
					IL_009f:
					num = 3;
					continue;
					IL_00df:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNightHealthStageShowCharacterInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_673_default;
			__obf_state_673_4:
				if (((ZoneCultivateNightHealthStageShowCharacterInfo)(other)).Pressure != 0)
				{
					goto __obf_state_673_3;
				}
				goto IL_0035;
			__obf_state_673_default:
				if (((ZoneCultivateNightHealthStageShowCharacterInfo)(other)).HealthIpId != 0)
				{
					goto __obf_state_673_0;
				}
				goto IL_0078;
			__obf_state_673_0:
				((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).HealthIpId = (((ZoneCultivateNightHealthStageShowCharacterInfo)(other)).HealthIpId);
				goto IL_0078;
			__obf_state_673_3:
				((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Pressure = (((ZoneCultivateNightHealthStageShowCharacterInfo)(other)).Pressure);
				goto IL_0035;
			__obf_state_673_2:
				{
					((RepeatedField<int>)(clearStatusList_)).Add((IEnumerable<int>)(other.clearStatusList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0035:
				goto __obf_state_673_2;
			IL_0078:
				goto __obf_state_673_4;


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
					case 1:
						num = ((num2 == (uint)8) ? 0 : 7);
						continue;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_00ec;
						}
						num = 2;
						continue;
					case 0:
						((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).HealthIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((RepeatedField<int>)(clearStatusList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_clearStatusList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 1 : 9);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneCultivateNightHealthStageShowCharacterInfo)(this)).Pressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 != (uint)82)
						{
							goto IL_00ec;
						}
						goto IL_011d;
					case 9:
						{
							if (num2 != (uint)80)
							{
								num = 8;
								continue;
							}
							goto IL_011d;
						}
						IL_011d:
						num = 5;
						continue;
						IL_00ec:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
