namespace Cfg.Commoneffect
{
	public sealed class IAmFree : IMessage<IAmFree>, IMessage, IEquatable<IAmFree>, IDeepCloneable<IAmFree>, IBufferMessage
	{
		private static readonly MessageParser<IAmFree> _parser = new MessageParser<IAmFree>(() => new IAmFree());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int LiveStreamWeightFieldNumber = 2;

		private int liveStreamWeight_;

		public const int TrainingWeightFieldNumber = 3;

		private int trainingWeight_;

		public const int RelaxationWeightFieldNumber = 4;

		private int relaxationWeight_;

		public const int ExtraScheduleProbabilityFieldNumber = 5;

		private int extraScheduleProbability_;

		public const int ResumingWorkStatusIDFieldNumber = 6;

		private int resumingWorkStatusID_;

		public const int ResumingWorkStoryIDFieldNumber = 7;

		private int resumingWorkStoryID_;

		public const int LiveStreamEffectListFieldNumber = 8;

		private static readonly FieldCodec<int> _repeated_liveStreamEffectList_codec = FieldCodec.ForInt32(((uint)66));

		private readonly RepeatedField<int> liveStreamEffectList_ = new RepeatedField<int>();

		public const int TrainingEffectListFieldNumber = 9;

		private static readonly FieldCodec<int> _repeated_trainingEffectList_codec = FieldCodec.ForInt32(((uint)(0x21E7AF9D ^ 568831959)));

		private readonly RepeatedField<int> trainingEffectList_ = new RepeatedField<int>();

		public const int RelaxationEffectListFieldNumber = 10;

		private static readonly FieldCodec<int> _repeated_relaxationEffectList_codec = FieldCodec.ForInt32(((uint)82));

		private readonly RepeatedField<int> relaxationEffectList_ = new RepeatedField<int>();

		public const int AdvancedFreeProbabilityFieldNumber = 11;

		private int advancedFreeProbability_;

		public const int AdvancedFreeStatusFieldNumber = 12;

		private int advancedFreeStatus_;

		[DebuggerNonUserCode]
		public static MessageParser<IAmFree> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[63];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.IAmFree.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LiveStreamWeight
		{
			get
			{
				return liveStreamWeight_;
			}
			set
			{
				liveStreamWeight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TrainingWeight
		{
			get
			{
				return trainingWeight_;
			}
			set
			{
				trainingWeight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RelaxationWeight
		{
			get
			{
				return relaxationWeight_;
			}
			set
			{
				relaxationWeight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExtraScheduleProbability
		{
			get
			{
				return extraScheduleProbability_;
			}
			set
			{
				extraScheduleProbability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResumingWorkStatusID
		{
			get
			{
				return resumingWorkStatusID_;
			}
			set
			{
				resumingWorkStatusID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResumingWorkStoryID
		{
			get
			{
				return resumingWorkStoryID_;
			}
			set
			{
				resumingWorkStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> LiveStreamEffectList => liveStreamEffectList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> TrainingEffectList => trainingEffectList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> RelaxationEffectList => relaxationEffectList_;

		[DebuggerNonUserCode]
		public int AdvancedFreeProbability
		{
			get
			{
				return advancedFreeProbability_;
			}
			set
			{
				advancedFreeProbability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AdvancedFreeStatus
		{
			get
			{
				return advancedFreeStatus_;
			}
			set
			{
				advancedFreeStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public IAmFree()
		{
		}

		[DebuggerNonUserCode]
		public IAmFree(IAmFree other)
			: this()
		{
			ipId_ = other.ipId_;
			liveStreamWeight_ = other.liveStreamWeight_;
			trainingWeight_ = other.trainingWeight_;
			relaxationWeight_ = other.relaxationWeight_;
			extraScheduleProbability_ = other.extraScheduleProbability_;
			resumingWorkStatusID_ = other.resumingWorkStatusID_;
			resumingWorkStoryID_ = other.resumingWorkStoryID_;
			liveStreamEffectList_ = ((RepeatedField<int>)(other.liveStreamEffectList_)).Clone();
			trainingEffectList_ = ((RepeatedField<int>)(other.trainingEffectList_)).Clone();
			relaxationEffectList_ = ((RepeatedField<int>)(other.relaxationEffectList_)).Clone();
			advancedFreeProbability_ = other.advancedFreeProbability_;
			advancedFreeStatus_ = other.advancedFreeStatus_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public IAmFree Clone()
		{
			return new IAmFree(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.IAmFree)(this)).Equals((Cfg.Commoneffect.IAmFree)(other as IAmFree));
		}

		[DebuggerNonUserCode]
		public bool Equals(IAmFree other)
		{
			int num = ((other == null) ? 24 : 21);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStoryID == ((Cfg.Commoneffect.IAmFree)(other)).ResumingWorkStoryID) ? 10 : 1);
					break;
				case 27:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Commoneffect.IAmFree)(this)).ExtraScheduleProbability != ((Cfg.Commoneffect.IAmFree)(other)).ExtraScheduleProbability) ? 23 : 12);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					num = (((RepeatedField<int>)(trainingEffectList_)).Equals((RepeatedField<int>)(other.trainingEffectList_)) ? 17 : 25);
					break;
				case 5:
					return (byte)(0) != 0;
				case 26:
					return (byte)(0) != 0;
				case 17:
					num = ((!((RepeatedField<int>)(relaxationEffectList_)).Equals((RepeatedField<int>)(other.relaxationEffectList_))) ? 3 : 19);
					break;
				case 14:
					num = ((((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeStatus != ((Cfg.Commoneffect.IAmFree)(other)).AdvancedFreeStatus) ? 26 : 18);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = (((RepeatedField<int>)(liveStreamEffectList_)).Equals((RepeatedField<int>)(other.liveStreamEffectList_)) ? 22 : 6);
					break;
				case 0:
					num = ((((Cfg.Commoneffect.IAmFree)(this)).RelaxationWeight != ((Cfg.Commoneffect.IAmFree)(other)).RelaxationWeight) ? 5 : 9);
					break;
				case 7:
					num = ((((Cfg.Commoneffect.IAmFree)(this)).TrainingWeight == ((Cfg.Commoneffect.IAmFree)(other)).TrainingWeight) ? 0 : 4);
					break;
				case 19:
					num = ((((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeProbability != ((Cfg.Commoneffect.IAmFree)(other)).AdvancedFreeProbability) ? 20 : 14);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Commoneffect.IAmFree)(this)).IpId != ((Cfg.Commoneffect.IAmFree)(other)).IpId) ? 16 : 13);
					break;
				case 3:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Commoneffect.IAmFree)(this)).LiveStreamWeight == ((Cfg.Commoneffect.IAmFree)(other)).LiveStreamWeight) ? 7 : 15);
					break;
				case 16:
					return (byte)(0) != 0;
				case 25:
					return (byte)(0) != 0;
				case 21:
					num = ((other == this) ? 27 : 2);
					break;
				case 12:
					num = ((((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStatusID == ((Cfg.Commoneffect.IAmFree)(other)).ResumingWorkStatusID) ? 8 : 11);
					break;
				case 23:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 18:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.IAmFree)(this)).IpId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01e5;
				case 13:
					if (((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStatusID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_033c;
				case 18:
					num2 = ExprUtility.Xor((num2), (liveStreamEffectList_.GetHashCode()));
					num2 ^= trainingEffectList_.GetHashCode();
					num2 ^= relaxationEffectList_.GetHashCode();
					if (((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeProbability != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0169;
				case 5:
					if (((Cfg.Commoneffect.IAmFree)(this)).LiveStreamWeight != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01cf;
				case 7:
					num2 ^= ((Cfg.Commoneffect.IAmFree)(this)).TrainingWeight.GetHashCode();
					goto IL_015e;
				case 17:
					num2 ^= ((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStoryID.GetHashCode();
					goto IL_0347;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStatusID.GetHashCode()));
					goto IL_033c;
				case 6:
					num2 ^= ((Cfg.Commoneffect.IAmFree)(this)).ExtraScheduleProbability.GetHashCode();
					goto IL_01da;
				case 16:
					num2 ^= ((Cfg.Commoneffect.IAmFree)(this)).LiveStreamWeight.GetHashCode();
					goto IL_01cf;
				case 11:
					if (((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStoryID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0347;
				case 19:
					if (((Cfg.Commoneffect.IAmFree)(this)).TrainingWeight != 0)
					{
						num = 7;
						continue;
					}
					goto IL_015e;
				case 3:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.IAmFree)(this)).RelaxationWeight.GetHashCode()));
					goto IL_0326;
				case 9:
					if (((Cfg.Commoneffect.IAmFree)(this)).RelaxationWeight != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0326;
				case 14:
					num2 ^= ((Cfg.Commoneffect.IAmFree)(this)).IpId.GetHashCode();
					goto IL_01e5;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeStatus.GetHashCode();
					goto IL_0212;
				case 2:
					num2 ^= ((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeProbability.GetHashCode();
					goto IL_0169;
				case 12:
					if (((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeStatus != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0212;
				case 0:
					{
						if (((Cfg.Commoneffect.IAmFree)(this)).ExtraScheduleProbability != 0)
						{
							num = 6;
							continue;
						}
						goto IL_01da;
					}
					IL_01cf:
					num = 19;
					continue;
					IL_0212:
					num = 3;
					continue;
					IL_0326:
					num = 0;
					continue;
					IL_0169:
					num = 12;
					continue;
					IL_01e5:
					num = 5;
					continue;
					IL_01da:
					num = 13;
					continue;
					IL_0347:
					num = 18;
					continue;
					IL_015e:
					num = 9;
					continue;
					IL_033c:
					num = 11;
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
						goto __obf_state_1143_default;
			__obf_state_1143_19:
				if (((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStoryID != 0)
				{
					goto __obf_state_1143_12;
				}
				goto IL_0177;
			__obf_state_1143_16:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1143_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFree)(this)).LiveStreamWeight));
				goto IL_03e8;
			__obf_state_1143_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStatusID));
				goto IL_01d3;
			__obf_state_1143_8:
				if (((Cfg.Commoneffect.IAmFree)(this)).RelaxationWeight != 0)
				{
					goto __obf_state_1143_15;
				}
				goto IL_0212;
			__obf_state_1143_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeStatus));
				goto IL_00d5;
			__obf_state_1143_default:
				if (((Cfg.Commoneffect.IAmFree)(this)).IpId != 0)
				{
					goto __obf_state_1143_3;
				}
				goto IL_03fe;
			__obf_state_1143_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeProbability));
				goto IL_0350;
			__obf_state_1143_10:
				if (((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeStatus != 0)
				{
					goto __obf_state_1143_7;
				}
				goto IL_00d5;
			__obf_state_1143_9:
				if (((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStatusID != 0)
				{
					goto __obf_state_1143_14;
				}
				goto IL_01d3;
			__obf_state_1143_18:
				if (_unknownFields != null)
				{
					goto __obf_state_1143_16;
				}
				return;
			__obf_state_1143_13:
				if (((Cfg.Commoneffect.IAmFree)(this)).TrainingWeight != 0)
				{
					goto __obf_state_1143_17;
				}
				goto IL_02aa;
			__obf_state_1143_11:
				((RepeatedField<int>)(liveStreamEffectList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_liveStreamEffectList_codec));
				((RepeatedField<int>)(trainingEffectList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_trainingEffectList_codec));
				((RepeatedField<int>)(relaxationEffectList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_relaxationEffectList_codec));
				if (((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeProbability != 0)
				{
					goto __obf_state_1143_0;
				}
				goto IL_0350;
			__obf_state_1143_6:
				if (((Cfg.Commoneffect.IAmFree)(this)).LiveStreamWeight != 0)
				{
					goto __obf_state_1143_4;
				}
				goto IL_03e8;
			__obf_state_1143_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFree)(this)).IpId));
				goto IL_03fe;
			__obf_state_1143_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFree)(this)).RelaxationWeight));
				goto IL_0212;
			__obf_state_1143_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFree)(this)).TrainingWeight));
				goto IL_02aa;
			__obf_state_1143_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFree)(this)).ExtraScheduleProbability));
				goto IL_0228;
			__obf_state_1143_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStoryID));
				goto IL_0177;
			__obf_state_1143_2:
				{
					if (((Cfg.Commoneffect.IAmFree)(this)).ExtraScheduleProbability != 0)
					{
						goto __obf_state_1143_1;
					}
					goto IL_0228;
				}
			IL_0177:
				goto __obf_state_1143_11;
			IL_0228:
				goto __obf_state_1143_9;
			IL_0212:
				goto __obf_state_1143_2;
			IL_01d3:
				goto __obf_state_1143_19;
			IL_02aa:
				goto __obf_state_1143_8;
			IL_03e8:
				goto __obf_state_1143_13;
			IL_0350:
				goto __obf_state_1143_10;
			IL_03fe:
				goto __obf_state_1143_6;
			IL_00d5:
				goto __obf_state_1143_18;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeStatus));
					goto IL_0193;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.IAmFree)(this)).IpId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0188;
				case 12:
					if (((Cfg.Commoneffect.IAmFree)(this)).ExtraScheduleProbability != 0)
					{
						num = 17;
						continue;
					}
					goto IL_017d;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFree)(this)).LiveStreamWeight))))));
					goto IL_0092;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFree)(this)).TrainingWeight))));
					goto IL_01c6;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStatusID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_019e;
				case 13:
					if (((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStoryID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02a6;
				case 8:
					if (((Cfg.Commoneffect.IAmFree)(this)).TrainingWeight != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01c6;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeProbability));
					goto IL_0404;
				case 17:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFree)(this)).ExtraScheduleProbability))));
					goto IL_017d;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFree)(this)).IpId))));
					goto IL_0188;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFree)(this)).RelaxationWeight));
					goto IL_03be;
				case 14:
					num2 += ((RepeatedField<int>)(liveStreamEffectList_)).CalculateSize((FieldCodec<int>)(_repeated_liveStreamEffectList_codec));
					num2 += ((RepeatedField<int>)(trainingEffectList_)).CalculateSize((FieldCodec<int>)(_repeated_trainingEffectList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(relaxationEffectList_)).CalculateSize((FieldCodec<int>)(_repeated_relaxationEffectList_codec))));
					if (((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeProbability != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0404;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 19:
					if (((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeStatus != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0193;
				case 15:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStatusID))));
					goto IL_019e;
				case 6:
					if (((Cfg.Commoneffect.IAmFree)(this)).LiveStreamWeight != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0092;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStoryID));
					goto IL_02a6;
				case 4:
					{
						if (((Cfg.Commoneffect.IAmFree)(this)).RelaxationWeight != 0)
						{
							num = 18;
							continue;
						}
						goto IL_03be;
					}
					IL_0092:
					num = 8;
					continue;
					IL_03be:
					num = 12;
					continue;
					IL_0404:
					num = 19;
					continue;
					IL_017d:
					num = 1;
					continue;
					IL_02a6:
					num = 14;
					continue;
					IL_0193:
					num = 3;
					continue;
					IL_019e:
					num = 13;
					continue;
					IL_0188:
					num = 6;
					continue;
					IL_01c6:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(IAmFree other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1144_default;
			__obf_state_1144_2:
				((Cfg.Commoneffect.IAmFree)(this)).TrainingWeight = (((Cfg.Commoneffect.IAmFree)(other)).TrainingWeight);
				goto IL_00e0;
			__obf_state_1144_3:
				((Cfg.Commoneffect.IAmFree)(this)).RelaxationWeight = (((Cfg.Commoneffect.IAmFree)(other)).RelaxationWeight);
				goto IL_0113;
			__obf_state_1144_1:
				if (((Cfg.Commoneffect.IAmFree)(other)).TrainingWeight != 0)
				{
					goto __obf_state_1144_2;
				}
				goto IL_00e0;
			__obf_state_1144_9:
				if (((Cfg.Commoneffect.IAmFree)(other)).ResumingWorkStoryID != 0)
				{
					goto __obf_state_1144_16;
				}
				goto IL_0108;
			__obf_state_1144_11:
				if (((Cfg.Commoneffect.IAmFree)(other)).RelaxationWeight != 0)
				{
					goto __obf_state_1144_3;
				}
				goto IL_0113;
			__obf_state_1144_13:
				((Cfg.Commoneffect.IAmFree)(this)).ExtraScheduleProbability = (((Cfg.Commoneffect.IAmFree)(other)).ExtraScheduleProbability);
				goto IL_02e2;
			__obf_state_1144_10:
				if (((Cfg.Commoneffect.IAmFree)(other)).ExtraScheduleProbability != 0)
				{
					goto __obf_state_1144_13;
				}
				goto IL_02e2;
			__obf_state_1144_5:
				((Cfg.Commoneffect.IAmFree)(this)).IpId = (((Cfg.Commoneffect.IAmFree)(other)).IpId);
				goto IL_0062;
			__obf_state_1144_14:
				((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeStatus = (((Cfg.Commoneffect.IAmFree)(other)).AdvancedFreeStatus);
				goto IL_00a2;
			__obf_state_1144_0:
				((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStatusID = (((Cfg.Commoneffect.IAmFree)(other)).ResumingWorkStatusID);
				goto IL_01bd;
			__obf_state_1144_4:
				if (((Cfg.Commoneffect.IAmFree)(other)).ResumingWorkStatusID != 0)
				{
					goto __obf_state_1144_0;
				}
				goto IL_01bd;
			__obf_state_1144_6:
				if (((Cfg.Commoneffect.IAmFree)(other)).AdvancedFreeStatus != 0)
				{
					goto __obf_state_1144_14;
				}
				goto IL_00a2;
			__obf_state_1144_15:
				((Cfg.Commoneffect.IAmFree)(this)).LiveStreamWeight = (((Cfg.Commoneffect.IAmFree)(other)).LiveStreamWeight);
				goto IL_0216;
			__obf_state_1144_16:
				((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStoryID = (((Cfg.Commoneffect.IAmFree)(other)).ResumingWorkStoryID);
				goto IL_0108;
			__obf_state_1144_12:
				((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeProbability = (((Cfg.Commoneffect.IAmFree)(other)).AdvancedFreeProbability);
				goto IL_00c3;
			__obf_state_1144_default:
				if (((Cfg.Commoneffect.IAmFree)(other)).IpId != 0)
				{
					goto __obf_state_1144_5;
				}
				goto IL_0062;
			__obf_state_1144_8:
				((RepeatedField<int>)(liveStreamEffectList_)).Add((IEnumerable<int>)(other.liveStreamEffectList_));
				((RepeatedField<int>)(trainingEffectList_)).Add((IEnumerable<int>)(other.trainingEffectList_));
				((RepeatedField<int>)(relaxationEffectList_)).Add((IEnumerable<int>)(other.relaxationEffectList_));
				if (((Cfg.Commoneffect.IAmFree)(other)).AdvancedFreeProbability != 0)
				{
					goto __obf_state_1144_12;
				}
				goto IL_00c3;
			__obf_state_1144_17:
				if (((Cfg.Commoneffect.IAmFree)(other)).LiveStreamWeight != 0)
				{
					goto __obf_state_1144_15;
				}
				goto IL_0216;
			__obf_state_1144_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0108:
				goto __obf_state_1144_8;
			IL_00c3:
				goto __obf_state_1144_6;
			IL_0216:
				goto __obf_state_1144_1;
			IL_00e0:
				goto __obf_state_1144_11;
			IL_01bd:
				goto __obf_state_1144_9;
			IL_00a2:
				goto __obf_state_1144_7;
			IL_0062:
				goto __obf_state_1144_17;
			IL_02e2:
				goto __obf_state_1144_4;
			IL_0113:
				goto __obf_state_1144_10;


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
					case 13:
						num = ((num2 == (uint)32) ? 16 : 4);
						continue;
					case 25:
						num = ((num2 <= (uint)82) ? 1 : 20);
						continue;
					case 12:
						((Cfg.Commoneffect.IAmFree)(this)).LiveStreamWeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						if (num2 == (uint)66)
						{
							goto IL_00c8;
						}
						goto IL_0455;
					default:
						num = ((num2 <= (uint)56) ? 22 : 17);
						continue;
					case 18:
						if (num2 != (uint)64)
						{
							num = 21;
							continue;
						}
						goto IL_00c8;
					case 24:
						((RepeatedField<int>)(liveStreamEffectList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_liveStreamEffectList_codec));
						break;
					case 1:
						if (num2 != (uint)80)
						{
							num = 33;
							continue;
						}
						goto IL_01b2;
					case 3:
						num = ((num2 <= (uint)(40)) ? 13 : 6);
						continue;
					case 6:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 23 : 19);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 32:
						((RepeatedField<int>)(trainingEffectList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_trainingEffectList_codec));
						break;
					case 27:
						((Cfg.Commoneffect.IAmFree)(this)).TrainingWeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						num = ((num2 != (uint)8) ? 8 : 5);
						continue;
					case 9:
						if (num2 == (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_00d3;
						}
						goto IL_0455;
					case 29:
						if (num2 != (uint)(24))
						{
							goto IL_0455;
						}
						num = 27;
						continue;
					case 16:
						((Cfg.Commoneffect.IAmFree)(this)).RelaxationWeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)16) ? 12 : 29);
						continue;
					case 17:
						num = ((num2 > (uint)(0x21E7AF9D ^ 568831959)) ? 25 : 11);
						continue;
					case 33:
						if (num2 == (uint)82)
						{
							goto IL_01b2;
						}
						goto IL_0455;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 23:
						((Cfg.Commoneffect.IAmFree)(this)).ResumingWorkStatusID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)(88)) ? 26 : 31);
						continue;
					case 31:
						if (num2 == (uint)(537900291 ^ 0x200FB563))
						{
							num = 15;
							continue;
						}
						goto IL_0455;
					case 5:
						((Cfg.Commoneffect.IAmFree)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if (num2 != (uint)56)
						{
							goto IL_0455;
						}
						num = 7;
						continue;
					case 26:
						((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 > (uint)66) ? 28 : 18);
						continue;
					case 30:
						((RepeatedField<int>)(relaxationEffectList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_relaxationEffectList_codec));
						break;
					case 22:
						num = ((num2 <= (uint)(24)) ? 34 : 3);
						continue;
					case 4:
						if (num2 != (uint)(40))
						{
							goto IL_0455;
						}
						num = 14;
						continue;
					case 14:
						((Cfg.Commoneffect.IAmFree)(this)).ExtraScheduleProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((Cfg.Commoneffect.IAmFree)(this)).AdvancedFreeStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						{
							if (num2 != (uint)72)
							{
								num = 9;
								continue;
							}
							goto IL_00d3;
						}
						IL_0455:
						num = 10;
						continue;
						IL_00c8:
						num = 24;
						continue;
						IL_01b2:
						num = 30;
						continue;
						IL_00d3:
						num = 32;
						continue;
					}
					break;
				}
			}
		}
	}
}
