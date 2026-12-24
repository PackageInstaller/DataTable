namespace Vcm.Protocol
{
	public sealed class ZoneCultivateAssistEffectItemInfo : IMessage<ZoneCultivateAssistEffectItemInfo>, IMessage, IEquatable<ZoneCultivateAssistEffectItemInfo>, IDeepCloneable<ZoneCultivateAssistEffectItemInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateAssistEffectItemInfo> _parser = new MessageParser<ZoneCultivateAssistEffectItemInfo>(() => new ZoneCultivateAssistEffectItemInfo());

		private UnknownFieldSet _unknownFields;

		public const int EffectIdFieldNumber = 1;

		private int effectId_;

		public const int EffectInfoFieldNumber = 11;

		private static readonly FieldCodec<CultivationEffectBase> _repeated_effectInfo_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<CultivationEffectBase>)(CultivationEffectBase.Parser));

		private readonly RepeatedField<CultivationEffectBase> effectInfo_ = new RepeatedField<CultivationEffectBase>();

		public const int AddEffectListFieldNumber = 12;

		private static readonly FieldCodec<CCultivationEffectInfo> _repeated_addEffectList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<CCultivationEffectInfo>)(CCultivationEffectInfo.Parser));

		private readonly RepeatedField<CCultivationEffectInfo> addEffectList_ = new RepeatedField<CCultivationEffectInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateAssistEffectItemInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[50];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateAssistEffectItemInfo.Descriptor;

		[DebuggerNonUserCode]
		public int EffectId
		{
			get
			{
				return effectId_;
			}
			set
			{
				effectId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CultivationEffectBase> EffectInfo => effectInfo_;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationEffectInfo> AddEffectList => addEffectList_;

		[DebuggerNonUserCode]
		public ZoneCultivateAssistEffectItemInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateAssistEffectItemInfo(ZoneCultivateAssistEffectItemInfo other)
			: this()
		{
			effectId_ = other.effectId_;
			effectInfo_ = ((RepeatedField<CultivationEffectBase>)(other.effectInfo_)).Clone();
			addEffectList_ = ((RepeatedField<CCultivationEffectInfo>)(other.addEffectList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateAssistEffectItemInfo Clone()
		{
			return new ZoneCultivateAssistEffectItemInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateAssistEffectItemInfo)(this)).Equals((ZoneCultivateAssistEffectItemInfo)(other as ZoneCultivateAssistEffectItemInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateAssistEffectItemInfo other)
		{
			int num = ((other == null) ? 9 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((RepeatedField<CultivationEffectBase>)(effectInfo_)).Equals((RepeatedField<CultivationEffectBase>)(other.effectInfo_)) ? 3 : 6);
					break;
				case 5:
					num = ((((ZoneCultivateAssistEffectItemInfo)(this)).EffectId != ((ZoneCultivateAssistEffectItemInfo)(other)).EffectId) ? 7 : 0);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 5 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((RepeatedField<CCultivationEffectInfo>)(addEffectList_)).Equals((RepeatedField<CCultivationEffectInfo>)(other.addEffectList_)) ? 8 : 2);
					break;
				case 8:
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
				default:
					num2 = 1;
					if (((ZoneCultivateAssistEffectItemInfo)(this)).EffectId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0081;
				case 2:
					num2 = ExprUtility.Xor((num2), (effectInfo_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (addEffectList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((ZoneCultivateAssistEffectItemInfo)(this)).EffectId.GetHashCode();
						goto IL_0081;
					}
					IL_0081:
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
						goto __obf_state_690_default;
			__obf_state_690_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_690_default:
				if (((ZoneCultivateAssistEffectItemInfo)(this)).EffectId != 0)
				{
					goto __obf_state_690_2;
				}
				goto IL_0091;
			__obf_state_690_0:
				((RepeatedField<CultivationEffectBase>)(effectInfo_)).WriteTo(ref output, (FieldCodec<CultivationEffectBase>)(_repeated_effectInfo_codec));
				((RepeatedField<CCultivationEffectInfo>)(addEffectList_)).WriteTo(ref output, (FieldCodec<CCultivationEffectInfo>)(_repeated_addEffectList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_690_1;
				}
				return;
			__obf_state_690_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateAssistEffectItemInfo)(this)).EffectId));
					goto IL_0091;
				}
			IL_0091:
				goto __obf_state_690_0;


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
				case 1:
					num2 += ((RepeatedField<CultivationEffectBase>)(effectInfo_)).CalculateSize((FieldCodec<CultivationEffectBase>)(_repeated_effectInfo_codec));
					num2 += ((RepeatedField<CCultivationEffectInfo>)(addEffectList_)).CalculateSize((FieldCodec<CCultivationEffectInfo>)(_repeated_addEffectList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateAssistEffectItemInfo)(this)).EffectId))))));
					goto IL_0029;
				default:
					num2 = 0;
					if (((ZoneCultivateAssistEffectItemInfo)(this)).EffectId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0029;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0029:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateAssistEffectItemInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_691_default;
			__obf_state_691_default:
				if (((ZoneCultivateAssistEffectItemInfo)(other)).EffectId != 0)
				{
					goto __obf_state_691_1;
				}
				goto IL_001c;
			__obf_state_691_1:
				((ZoneCultivateAssistEffectItemInfo)(this)).EffectId = (((ZoneCultivateAssistEffectItemInfo)(other)).EffectId);
				goto IL_001c;
			__obf_state_691_2:
				{
					((RepeatedField<CultivationEffectBase>)(effectInfo_)).Add((IEnumerable<CultivationEffectBase>)(other.effectInfo_));
					((RepeatedField<CCultivationEffectInfo>)(addEffectList_)).Add((IEnumerable<CCultivationEffectInfo>)(other.addEffectList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_691_2;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						((RepeatedField<CultivationEffectBase>)(effectInfo_)).AddEntriesFrom(ref input, (FieldCodec<CultivationEffectBase>)(_repeated_effectInfo_codec));
						break;
					case 2:
						((ZoneCultivateAssistEffectItemInfo)(this)).EffectId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)90) ? 1 : 0);
						continue;
					case 7:
						((RepeatedField<CCultivationEffectInfo>)(addEffectList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationEffectInfo>)(_repeated_addEffectList_codec));
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)98) ? 7 : 4);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 6);
						continue;
					}
					break;
				}
			}
		}
	}
}
