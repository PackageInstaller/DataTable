namespace Cfg.Assist
{
	public sealed class CAssistStarCfg : IMessage<CAssistStarCfg>, IMessage, IEquatable<CAssistStarCfg>, IDeepCloneable<CAssistStarCfg>, IBufferMessage
	{
		private static readonly MessageParser<CAssistStarCfg> _parser = new MessageParser<CAssistStarCfg>(() => new CAssistStarCfg());

		private UnknownFieldSet _unknownFields;

		public const int StarFieldNumber = 1;

		private int star_;

		public const int ItemIdFieldNumber = 2;

		private int itemId_;

		public const int CountFieldNumber = 3;

		private int count_;

		public const int EquipCostEnergyFieldNumber = 4;

		private int equipCostEnergy_;

		public const int AssistEffectIdListFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_assistEffectIdList_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> assistEffectIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CAssistStarCfg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.CAssistStarCfg.Descriptor;

		[DebuggerNonUserCode]
		public int Star
		{
			get
			{
				return star_;
			}
			set
			{
				star_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemId
		{
			get
			{
				return itemId_;
			}
			set
			{
				itemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EquipCostEnergy
		{
			get
			{
				return equipCostEnergy_;
			}
			set
			{
				equipCostEnergy_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> AssistEffectIdList => assistEffectIdList_;

		[DebuggerNonUserCode]
		public CAssistStarCfg()
		{
		}

		[DebuggerNonUserCode]
		public CAssistStarCfg(CAssistStarCfg other)
			: this()
		{
			star_ = other.star_;
			itemId_ = other.itemId_;
			count_ = other.count_;
			equipCostEnergy_ = other.equipCostEnergy_;
			assistEffectIdList_ = ((RepeatedField<int>)(other.assistEffectIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAssistStarCfg Clone()
		{
			return new CAssistStarCfg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.CAssistStarCfg)(this)).Equals((Cfg.Assist.CAssistStarCfg)(other as CAssistStarCfg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAssistStarCfg other)
		{
			int num = ((other == null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other == this) ? 13 : 9);
					break;
				case 12:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<int>)(assistEffectIdList_)).Equals((RepeatedField<int>)(other.assistEffectIdList_))) ? 12 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Assist.CAssistStarCfg)(this)).ItemId != ((Cfg.Assist.CAssistStarCfg)(other)).ItemId) ? 11 : 2);
					break;
				case 13:
					return (byte)(1) != 0;
				case 11:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy != ((Cfg.Assist.CAssistStarCfg)(other)).EquipCostEnergy) ? 5 : 3);
					break;
				case 9:
					num = ((((Cfg.Assist.CAssistStarCfg)(this)).Star == ((Cfg.Assist.CAssistStarCfg)(other)).Star) ? 0 : 8);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Assist.CAssistStarCfg)(this)).Count == ((Cfg.Assist.CAssistStarCfg)(other)).Count) ? 1 : 10);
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
				case 2:
					num2 ^= ((Cfg.Assist.CAssistStarCfg)(this)).Star.GetHashCode();
					goto IL_014f;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Assist.CAssistStarCfg)(this)).Count.GetHashCode()));
					goto IL_0103;
				case 7:
					num2 ^= assistEffectIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Assist.CAssistStarCfg)(this)).Count != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0103;
				default:
					num2 = 1;
					if (((Cfg.Assist.CAssistStarCfg)(this)).Star != 0)
					{
						num = 2;
						continue;
					}
					goto IL_014f;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((Cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00b8;
				case 5:
					if (((Cfg.Assist.CAssistStarCfg)(this)).ItemId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0054;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Assist.CAssistStarCfg)(this)).ItemId.GetHashCode()));
					goto IL_0054;
				case 8:
					{
						num2 ^= ((Cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy.GetHashCode();
						goto IL_00b8;
					}
					IL_014f:
					num = 5;
					continue;
					IL_0054:
					num = 4;
					continue;
					IL_00b8:
					num = 7;
					continue;
					IL_0103:
					num = 6;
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
						goto __obf_state_1425_default;
			__obf_state_1425_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistStarCfg)(this)).ItemId));
				goto IL_00d9;
			__obf_state_1425_3:
				((RepeatedField<int>)(assistEffectIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_assistEffectIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1425_7;
				}
				return;
			__obf_state_1425_5:
				if (((Cfg.Assist.CAssistStarCfg)(this)).Count != 0)
				{
					goto __obf_state_1425_8;
				}
				goto IL_017c;
			__obf_state_1425_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1425_2:
				if (((Cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy != 0)
				{
					goto __obf_state_1425_9;
				}
				goto IL_00e4;
			__obf_state_1425_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistStarCfg)(this)).Star));
				goto IL_0146;
			__obf_state_1425_4:
				if (((Cfg.Assist.CAssistStarCfg)(this)).ItemId != 0)
				{
					goto __obf_state_1425_6;
				}
				goto IL_00d9;
			__obf_state_1425_default:
				if (((Cfg.Assist.CAssistStarCfg)(this)).Star != 0)
				{
					goto __obf_state_1425_1;
				}
				goto IL_0146;
			__obf_state_1425_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy));
				goto IL_00e4;
			__obf_state_1425_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistStarCfg)(this)).Count));
					goto IL_017c;
				}
			IL_017c:
				goto __obf_state_1425_2;
			IL_0146:
				goto __obf_state_1425_4;
			IL_00d9:
				goto __obf_state_1425_5;
			IL_00e4:
				goto __obf_state_1425_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((RepeatedField<int>)(assistEffectIdList_)).CalculateSize((FieldCodec<int>)(_repeated_assistEffectIdList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Assist.CAssistStarCfg)(this)).Count != 0)
					{
						num = 9;
						continue;
					}
					goto IL_015c;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy));
					goto IL_0151;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistStarCfg)(this)).Count))));
					goto IL_015c;
				case 6:
					if (((Cfg.Assist.CAssistStarCfg)(this)).ItemId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01d5;
				case 5:
					if (((Cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0151;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistStarCfg)(this)).ItemId));
					goto IL_01d5;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistStarCfg)(this)).Star))));
					goto IL_0049;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Assist.CAssistStarCfg)(this)).Star != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0049;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0049:
					num = 6;
					continue;
					IL_015c:
					num = 5;
					continue;
					IL_01d5:
					num = 0;
					continue;
					IL_0151:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAssistStarCfg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1426_default;
			__obf_state_1426_4:
				if (((Cfg.Assist.CAssistStarCfg)(other)).Count != 0)
				{
					goto __obf_state_1426_8;
				}
				goto IL_011f;
			__obf_state_1426_8:
				((Cfg.Assist.CAssistStarCfg)(this)).Count = (((Cfg.Assist.CAssistStarCfg)(other)).Count);
				goto IL_011f;
			__obf_state_1426_0:
				if (((Cfg.Assist.CAssistStarCfg)(other)).EquipCostEnergy != 0)
				{
					goto __obf_state_1426_2;
				}
				goto IL_00cb;
			__obf_state_1426_6:
				if (((Cfg.Assist.CAssistStarCfg)(other)).ItemId != 0)
				{
					goto __obf_state_1426_1;
				}
				goto IL_005d;
			__obf_state_1426_default:
				if (((Cfg.Assist.CAssistStarCfg)(other)).Star != 0)
				{
					goto __obf_state_1426_5;
				}
				goto IL_0114;
			__obf_state_1426_1:
				((Cfg.Assist.CAssistStarCfg)(this)).ItemId = (((Cfg.Assist.CAssistStarCfg)(other)).ItemId);
				goto IL_005d;
			__obf_state_1426_5:
				((Cfg.Assist.CAssistStarCfg)(this)).Star = (((Cfg.Assist.CAssistStarCfg)(other)).Star);
				goto IL_0114;
			__obf_state_1426_2:
				((Cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy = (((Cfg.Assist.CAssistStarCfg)(other)).EquipCostEnergy);
				goto IL_00cb;
			__obf_state_1426_7:
				{
					((RepeatedField<int>)(assistEffectIdList_)).Add((IEnumerable<int>)(other.assistEffectIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0114:
				goto __obf_state_1426_6;
			IL_005d:
				goto __obf_state_1426_4;
			IL_011f:
				goto __obf_state_1426_0;
			IL_00cb:
				goto __obf_state_1426_7;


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
					case 8:
						if (num2 == (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_019e;
						}
						goto IL_0205;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 != (uint)(40))
						{
							num = 8;
							continue;
						}
						goto IL_019e;
					case 12:
						((RepeatedField<int>)(assistEffectIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_assistEffectIdList_codec));
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 9 : 11);
						continue;
					case 5:
						((Cfg.Assist.CAssistStarCfg)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 != (uint)8) ? 6 : 5);
						continue;
					case 10:
						((Cfg.Assist.CAssistStarCfg)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 == (uint)32) ? 13 : 4);
						continue;
					case 13:
						((Cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Assist.CAssistStarCfg)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						if (num2 != (uint)(24))
						{
							goto IL_0205;
						}
						num = 7;
						continue;
					case 6:
						{
							num = ((num2 != (uint)16) ? 0 : 10);
							continue;
						}
						IL_0205:
						num = 2;
						continue;
						IL_019e:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
