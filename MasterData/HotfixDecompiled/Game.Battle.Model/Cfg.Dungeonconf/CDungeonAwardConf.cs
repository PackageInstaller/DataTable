namespace Cfg.Dungeonconf
{
	public sealed class CDungeonAwardConf : IMessage<CDungeonAwardConf>, IMessage, IEquatable<CDungeonAwardConf>, IDeepCloneable<CDungeonAwardConf>, IBufferMessage
	{
		private static readonly MessageParser<CDungeonAwardConf> _parser = new MessageParser<CDungeonAwardConf>(() => new CDungeonAwardConf());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIDFieldNumber = 1;

		private int dungeonID_;

		public const int AwardListFieldNumber = 2;

		private static readonly FieldCodec<RewardConditionBase> _repeated_awardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<RewardConditionBase>)(RewardConditionBase.Parser));

		private readonly RepeatedField<RewardConditionBase> awardList_ = new RepeatedField<RewardConditionBase>();

		[DebuggerNonUserCode]
		public static MessageParser<CDungeonAwardConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CDungeonAwardConf.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonID
		{
			get
			{
				return dungeonID_;
			}
			set
			{
				dungeonID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<RewardConditionBase> AwardList => awardList_;

		[DebuggerNonUserCode]
		public CDungeonAwardConf()
		{
		}

		[DebuggerNonUserCode]
		public CDungeonAwardConf(CDungeonAwardConf other)
			: this()
		{
			dungeonID_ = other.dungeonID_;
			awardList_ = ((RepeatedField<RewardConditionBase>)(other.awardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CDungeonAwardConf Clone()
		{
			return new CDungeonAwardConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CDungeonAwardConf)(this)).Equals((CDungeonAwardConf)(other as CDungeonAwardConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CDungeonAwardConf other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((!((RepeatedField<RewardConditionBase>)(awardList_)).Equals((RepeatedField<RewardConditionBase>)(other.awardList_))) ? 3 : 4);
					break;
				case 1:
					num = ((other == this) ? 2 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((CDungeonAwardConf)(this)).DungeonID != ((CDungeonAwardConf)(other)).DungeonID) ? 6 : 0);
					break;
				case 4:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((CDungeonAwardConf)(this)).DungeonID.GetHashCode();
					goto IL_003f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CDungeonAwardConf)(this)).DungeonID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_003f;
				case 3:
					{
						num2 ^= awardList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_003f:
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
						goto __obf_state_892_default;
			__obf_state_892_default:
				if (((CDungeonAwardConf)(this)).DungeonID != 0)
				{
					goto __obf_state_892_2;
				}
				goto IL_0035;
			__obf_state_892_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDungeonAwardConf)(this)).DungeonID));
				goto IL_0035;
			__obf_state_892_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_892_3:
				{
					((RepeatedField<RewardConditionBase>)(awardList_)).WriteTo(ref output, (FieldCodec<RewardConditionBase>)(_repeated_awardList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_892_0;
					}
					return;
				}
			IL_0035:
				goto __obf_state_892_3;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CDungeonAwardConf)(this)).DungeonID))))));
					goto IL_0039;
				case 3:
					num2 += ((RepeatedField<RewardConditionBase>)(awardList_)).CalculateSize((FieldCodec<RewardConditionBase>)(_repeated_awardList_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((CDungeonAwardConf)(this)).DungeonID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0039;
					}
					IL_0039:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CDungeonAwardConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_893_default;
			__obf_state_893_0:
				((CDungeonAwardConf)(this)).DungeonID = (((CDungeonAwardConf)(other)).DungeonID);
				goto IL_001c;
			__obf_state_893_default:
				if (((CDungeonAwardConf)(other)).DungeonID != 0)
				{
					goto __obf_state_893_0;
				}
				goto IL_001c;
			__obf_state_893_2:
				{
					((RepeatedField<RewardConditionBase>)(awardList_)).Add((IEnumerable<RewardConditionBase>)(other.awardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_893_2;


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
					case 0:
						num = ((num2 != (uint)18) ? 2 : 5);
						continue;
					case 1:
						((CDungeonAwardConf)(this)).DungeonID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 5:
						((RepeatedField<RewardConditionBase>)(awardList_)).AddEntriesFrom(ref input, (FieldCodec<RewardConditionBase>)(_repeated_awardList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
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
