namespace Cfg.Item
{
	public sealed class CRewradConf : IMessage<CRewradConf>, IMessage, IEquatable<CRewradConf>, IDeepCloneable<CRewradConf>, IBufferMessage
	{
		private static readonly MessageParser<CRewradConf> _parser = new MessageParser<CRewradConf>(() => new CRewradConf());

		private UnknownFieldSet _unknownFields;

		public const int RewardIDFieldNumber = 1;

		private int rewardID_;

		public const int RewardNameFieldNumber = 2;

		private string rewardName_ = "";

		public const int RandomTypeFieldNumber = 3;

		private int randomType_;

		public const int RandomTimesFieldNumber = 4;

		private int randomTimes_;

		public const int RewardListFieldNumber = 5;

		private static readonly FieldCodec<RewardItem> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-890109571), (890109613))), (MessageParser<RewardItem>)(RewardItem.Parser));

		private readonly RepeatedField<RewardItem> rewardList_ = new RepeatedField<RewardItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CRewradConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgItemReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CRewradConf.Descriptor;

		[DebuggerNonUserCode]
		public int RewardID
		{
			get
			{
				return rewardID_;
			}
			set
			{
				rewardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string RewardName
		{
			get
			{
				return rewardName_;
			}
			set
			{
				rewardName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int RandomType
		{
			get
			{
				return randomType_;
			}
			set
			{
				randomType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RandomTimes
		{
			get
			{
				return randomTimes_;
			}
			set
			{
				randomTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<RewardItem> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public CRewradConf()
		{
		}

		[DebuggerNonUserCode]
		public CRewradConf(CRewradConf other)
			: this()
		{
			rewardID_ = other.rewardID_;
			rewardName_ = other.rewardName_;
			randomType_ = other.randomType_;
			randomTimes_ = other.randomTimes_;
			rewardList_ = ((RepeatedField<RewardItem>)(other.rewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRewradConf Clone()
		{
			return new CRewradConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CRewradConf)(this)).Equals((CRewradConf)(other as CRewradConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRewradConf other)
		{
			int num = ((other != null) ? 12 : 9);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 12:
					num = ((other != this) ? 11 : 4);
					break;
				case 5:
					num = ((!((RepeatedField<RewardItem>)(rewardList_)).Equals((RepeatedField<RewardItem>)(other.rewardList_))) ? 0 : 6);
					break;
				case 7:
					num = ((((CRewradConf)(this)).RandomType == ((CRewradConf)(other)).RandomType) ? 3 : 8);
					break;
				case 13:
					num = ((((CRewradConf)(this)).RewardName != ((CRewradConf)(other)).RewardName) ? 1 : 7);
					break;
				case 4:
					return (byte)(1) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 11:
					num = ((((CRewradConf)(this)).RewardID != ((CRewradConf)(other)).RewardID) ? 10 : 13);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((CRewradConf)(this)).RandomTimes == ((CRewradConf)(other)).RandomTimes) ? 5 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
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
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					num2 ^= ((CRewradConf)(this)).RandomTimes.GetHashCode();
					goto IL_00d8;
				case 5:
					if (((CRewradConf)(this)).RewardName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_017e;
				case 6:
					num2 ^= ((CRewradConf)(this)).RewardID.GetHashCode();
					goto IL_010c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CRewradConf)(this)).RewardID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_010c;
				case 8:
					num2 ^= rewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					if (((CRewradConf)(this)).RandomTimes != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00d8;
				case 0:
					if (((CRewradConf)(this)).RandomType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_007a;
				case 4:
					num2 ^= ((CRewradConf)(this)).RewardName.GetHashCode();
					goto IL_017e;
				case 3:
					{
						num2 ^= ((CRewradConf)(this)).RandomType.GetHashCode();
						goto IL_007a;
					}
					IL_007a:
					num = 1;
					continue;
					IL_017e:
					num = 0;
					continue;
					IL_00d8:
					num = 8;
					continue;
					IL_010c:
					num = 5;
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
						goto __obf_state_800_default;
			__obf_state_800_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRewradConf)(this)).RewardID));
				goto IL_00f9;
			__obf_state_800_8:
				if (((CRewradConf)(this)).RandomType != 0)
				{
					goto __obf_state_800_6;
				}
				goto IL_007c;
			__obf_state_800_3:
				if (((CRewradConf)(this)).RewardName.Length != 0)
				{
					goto __obf_state_800_1;
				}
				goto IL_01a2;
			__obf_state_800_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRewradConf)(this)).RandomType));
				goto IL_007c;
			__obf_state_800_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRewradConf)(this)).RandomTimes));
				goto IL_009e;
			__obf_state_800_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_800_5:
				((RepeatedField<RewardItem>)(rewardList_)).WriteTo(ref output, (FieldCodec<RewardItem>)(_repeated_rewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_800_9;
				}
				return;
			__obf_state_800_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CRewradConf)(this)).RewardName));
				goto IL_01a2;
			__obf_state_800_default:
				if (((CRewradConf)(this)).RewardID != 0)
				{
					goto __obf_state_800_2;
				}
				goto IL_00f9;
			__obf_state_800_4:
				{
					if (((CRewradConf)(this)).RandomTimes != 0)
					{
						goto __obf_state_800_7;
					}
					goto IL_009e;
				}
			IL_00f9:
				goto __obf_state_800_3;
			IL_007c:
				goto __obf_state_800_4;
			IL_009e:
				goto __obf_state_800_5;
			IL_01a2:
				goto __obf_state_800_8;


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
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CRewradConf)(this)).RewardName))))));
					goto IL_013e;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += ((RepeatedField<RewardItem>)(rewardList_)).CalculateSize((FieldCodec<RewardItem>)(_repeated_rewardList_codec));
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 2:
					if (((CRewradConf)(this)).RandomTimes != 0)
					{
						num = 1;
						continue;
					}
					goto IL_019e;
				case 4:
					if (((CRewradConf)(this)).RewardName.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_013e;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CRewradConf)(this)).RandomTimes));
					goto IL_019e;
				case 5:
					if (((CRewradConf)(this)).RandomType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0133;
				default:
					num2 = 0;
					if (((CRewradConf)(this)).RewardID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00df;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CRewradConf)(this)).RewardID));
					goto IL_00df;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CRewradConf)(this)).RandomType))));
						goto IL_0133;
					}
					IL_00df:
					num = 4;
					continue;
					IL_013e:
					num = 5;
					continue;
					IL_0133:
					num = 2;
					continue;
					IL_019e:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRewradConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_801_default;
			__obf_state_801_3:
				((CRewradConf)(this)).RewardName = (string)(((CRewradConf)(other)).RewardName);
				goto IL_00b0;
			__obf_state_801_2:
				((CRewradConf)(this)).RandomType = (((CRewradConf)(other)).RandomType);
				goto IL_007f;
			__obf_state_801_5:
				if (((CRewradConf)(other)).RandomType != 0)
				{
					goto __obf_state_801_2;
				}
				goto IL_007f;
			__obf_state_801_default:
				if (((CRewradConf)(other)).RewardID != 0)
				{
					goto __obf_state_801_1;
				}
				goto IL_00e2;
			__obf_state_801_7:
				if (((CRewradConf)(other)).RewardName.Length != 0)
				{
					goto __obf_state_801_3;
				}
				goto IL_00b0;
			__obf_state_801_8:
				if (((CRewradConf)(other)).RandomTimes != 0)
				{
					goto __obf_state_801_6;
				}
				goto IL_0096;
			__obf_state_801_6:
				((CRewradConf)(this)).RandomTimes = (((CRewradConf)(other)).RandomTimes);
				goto IL_0096;
			__obf_state_801_1:
				((CRewradConf)(this)).RewardID = (((CRewradConf)(other)).RewardID);
				goto IL_00e2;
			__obf_state_801_4:
				{
					((RepeatedField<RewardItem>)(rewardList_)).Add((IEnumerable<RewardItem>)(other.rewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0096:
				goto __obf_state_801_4;
			IL_007f:
				goto __obf_state_801_8;
			IL_00e2:
				goto __obf_state_801_7;
			IL_00b0:
				goto __obf_state_801_5;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 != (uint)32) ? 9 : 1);
						continue;
					case 9:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_0173;
						}
						num = 3;
						continue;
					case 5:
						((CRewradConf)(this)).RewardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)8) ? 5 : 7);
						continue;
					default:
						num = ((num2 > (uint)18) ? 6 : 2);
						continue;
					case 7:
						if (num2 == (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_0173;
					case 3:
						((RepeatedField<RewardItem>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<RewardItem>)(_repeated_rewardList_codec));
						break;
					case 11:
						((CRewradConf)(this)).RandomType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((CRewradConf)(this)).RandomTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 0:
						((CRewradConf)(this)).RewardName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						{
							num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 11 : 4);
							continue;
						}
						IL_0173:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
