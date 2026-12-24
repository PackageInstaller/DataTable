namespace Cfg.Cultivation
{
	public sealed class CCultivationStatus : IMessage<CCultivationStatus>, IMessage, IEquatable<CCultivationStatus>, IDeepCloneable<CCultivationStatus>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationStatus> _parser = new MessageParser<CCultivationStatus>(() => new CCultivationStatus());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int NameTextIDFieldNumber = 2;

		private int nameTextID_;

		public const int DescriptionTextIDFieldNumber = 3;

		private int descriptionTextID_;

		public const int InvisibleFieldNumber = 4;

		private int invisible_;

		public const int DurationFieldNumber = 5;

		private int duration_;

		public const int DurationInvisibleFieldNumber = 6;

		private int durationInvisible_;

		public const int IconFieldNumber = 7;

		private string icon_;

		public const int DefaultUnlockFieldNumber = 8;

		private int defaultUnlock_;

		public const int ActionPriorityFieldNumber = 9;

		private int actionPriority_;

		public const int StatusTypeFieldNumber = 10;

		private CultivateStatusTypeBase statusType_;

		public const int BuffTypeFieldNumber = 11;

		private EStatusBuffType buffType_;

		public const int TriggerIDListFieldNumber = 12;

		private static readonly FieldCodec<int> _repeated_triggerIDList_codec = FieldCodec.ForInt32(((uint)98));

		private readonly RepeatedField<int> triggerIDList_;

		public const int EffectIDListFieldNumber = 13;

		private static readonly FieldCodec<int> _repeated_effectIDList_codec = FieldCodec.ForInt32(((uint)106));

		private readonly RepeatedField<int> effectIDList_;

		public const int StatusTagListFieldNumber = 14;

		private static readonly FieldCodec<StatusTagType> _repeated_statusTagList_codec = FieldCodec.ForEnum(((uint)(112)), (Func<Cfg.Cultivation.StatusTagType, int>)((Func<StatusTagType, int>)((StatusTagType x) => (int)x)), (Func<int, Cfg.Cultivation.StatusTagType>)((Func<int, StatusTagType>)((int x) => (StatusTagType)x)));

		private readonly RepeatedField<StatusTagType> statusTagList_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[46];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationStatus.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NameTextID
		{
			get
			{
				return nameTextID_;
			}
			set
			{
				nameTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DescriptionTextID
		{
			get
			{
				return descriptionTextID_;
			}
			set
			{
				descriptionTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Invisible
		{
			get
			{
				return invisible_;
			}
			set
			{
				invisible_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Duration
		{
			get
			{
				return duration_;
			}
			set
			{
				duration_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DurationInvisible
		{
			get
			{
				return durationInvisible_;
			}
			set
			{
				durationInvisible_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int DefaultUnlock
		{
			get
			{
				return defaultUnlock_;
			}
			set
			{
				defaultUnlock_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ActionPriority
		{
			get
			{
				return actionPriority_;
			}
			set
			{
				actionPriority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeBase StatusType
		{
			get
			{
				return statusType_;
			}
			set
			{
				statusType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EStatusBuffType BuffType
		{
			get
			{
				return buffType_;
			}
			set
			{
				buffType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> TriggerIDList => triggerIDList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> EffectIDList => effectIDList_;

		[DebuggerNonUserCode]
		public RepeatedField<StatusTagType> StatusTagList => statusTagList_;

		[DebuggerNonUserCode]
		public CCultivationStatus()
		{
			icon_ = "";
			triggerIDList_ = new RepeatedField<int>();
			effectIDList_ = new RepeatedField<int>();
			statusTagList_ = new RepeatedField<StatusTagType>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public CCultivationStatus(CCultivationStatus other)
		{
			int num = 2;
			CCultivationStatus cCultivationStatus3 = default;
			CCultivationStatus cCultivationStatus = default;
			object obj = default;
			while (true)
			{
				CCultivationStatus cCultivationStatus2;
				object obj2;
				switch (num)
				{
				case 0:
					cCultivationStatus2 = cCultivationStatus3;
					obj2 = null;
					goto IL_00d2;
				case 1:
					cCultivationStatus2 = cCultivationStatus3;
					obj2 = ((Cfg.Cultivation.CultivateStatusTypeBase)(other.statusType_)).Clone();
					goto IL_00d2;
				case 3:
					{
						cCultivationStatus.statusType_ = (CultivateStatusTypeBase)obj;
						buffType_ = other.buffType_;
						triggerIDList_ = ((RepeatedField<int>)(other.triggerIDList_)).Clone();
						effectIDList_ = ((RepeatedField<int>)(other.effectIDList_)).Clone();
						statusTagList_ = ((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.statusTagList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00d2:
					obj = obj2;
					cCultivationStatus = cCultivationStatus2;
					num = 3;
					continue;
				}
				this..ctor();
				iD_ = other.iD_;
				nameTextID_ = other.nameTextID_;
				descriptionTextID_ = other.descriptionTextID_;
				invisible_ = other.invisible_;
				duration_ = other.duration_;
				durationInvisible_ = other.durationInvisible_;
				icon_ = other.icon_;
				defaultUnlock_ = other.defaultUnlock_;
				actionPriority_ = other.actionPriority_;
				if (other.statusType_ == null)
				{
					cCultivationStatus3 = this;
					num = 0;
				}
				else
				{
					cCultivationStatus3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public CCultivationStatus Clone()
		{
			return new CCultivationStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationStatus)(this)).Equals((Cfg.Cultivation.CCultivationStatus)(other as CCultivationStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationStatus other)
		{
			int num = ((other != null) ? 31 : 20);
			while (true)
			{
				switch (num)
				{
				case 23:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).Invisible == ((Cfg.Cultivation.CCultivationStatus)(other)).Invisible) ? 28 : 17);
					break;
				case 7:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).ActionPriority != ((Cfg.Cultivation.CCultivationStatus)(other)).ActionPriority) ? 15 : 14);
					break;
				case 4:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).ID != ((Cfg.Cultivation.CCultivationStatus)(other)).ID) ? 2 : 3);
					break;
				case 6:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible == ((Cfg.Cultivation.CCultivationStatus)(other)).DurationInvisible) ? 16 : 19);
					break;
				case 22:
					return (byte)(0) != 0;
				case 30:
					num = ((!((RepeatedField<Cfg.Cultivation.StatusTagType>)(statusTagList_)).Equals((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.statusTagList_))) ? 11 : 12);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 28:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).Duration != ((Cfg.Cultivation.CCultivationStatus)(other)).Duration) ? 8 : 6);
					break;
				case 18:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock != ((Cfg.Cultivation.CCultivationStatus)(other)).DefaultUnlock) ? 18 : 7);
					break;
				case 16:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).Icon != ((Cfg.Cultivation.CCultivationStatus)(other)).Icon) ? 29 : 10);
					break;
				case 27:
					num = (((RepeatedField<int>)(effectIDList_)).Equals((RepeatedField<int>)(other.effectIDList_)) ? 30 : 21);
					break;
				case 29:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).NameTextID == ((Cfg.Cultivation.CCultivationStatus)(other)).NameTextID) ? 24 : 26);
					break;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					return (byte)(0) != 0;
				case 13:
					return (byte)(1) != 0;
				case 9:
					num = (((RepeatedField<int>)(triggerIDList_)).Equals((RepeatedField<int>)(other.triggerIDList_)) ? 27 : 25);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).BuffType != ((Cfg.Cultivation.CCultivationStatus)(other)).BuffType) ? 1 : 9);
					break;
				case 26:
					return (byte)(0) != 0;
				case 14:
					num = ((!object.Equals(((Cfg.Cultivation.CCultivationStatus)(this)).StatusType, ((Cfg.Cultivation.CCultivationStatus)(other)).StatusType)) ? 22 : 0);
					break;
				case 15:
					return (byte)(0) != 0;
				case 31:
					num = ((other != this) ? 4 : 13);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					num = ((((Cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID != ((Cfg.Cultivation.CCultivationStatus)(other)).DescriptionTextID) ? 5 : 23);
					break;
				case 11:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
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
				case 23:
					num2 ^= ((Cfg.Cultivation.CCultivationStatus)(this)).BuffType.GetHashCode();
					goto IL_00cb;
				case 22:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).NameTextID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01d3;
				case 21:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).Duration != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0135;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CCultivationStatus)(this)).ID != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0118;
				case 14:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00c0;
				case 9:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).Icon.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_015f;
				case 8:
					num2 ^= ((Cfg.Cultivation.CCultivationStatus)(this)).Invisible.GetHashCode();
					goto IL_025f;
				case 5:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00aa;
				case 3:
					num2 ^= ((Cfg.Cultivation.CCultivationStatus)(this)).NameTextID.GetHashCode();
					goto IL_01d3;
				case 18:
					num2 ^= ((Cfg.Cultivation.CCultivationStatus)(this)).ID.GetHashCode();
					goto IL_0118;
				case 15:
					num2 ^= ((Cfg.Cultivation.CCultivationStatus)(this)).StatusType.GetHashCode();
					goto IL_00b5;
				case 7:
					if (statusType_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_00b5;
				case 13:
					num2 ^= ((Cfg.Cultivation.CCultivationStatus)(this)).Duration.GetHashCode();
					goto IL_0135;
				case 10:
					num2 ^= ((Cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible.GetHashCode();
					goto IL_00c0;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationStatus)(this)).ActionPriority.GetHashCode()));
					goto IL_016a;
				case 16:
					num2 ^= ((Cfg.Cultivation.CCultivationStatus)(this)).Icon.GetHashCode();
					goto IL_015f;
				case 12:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_034f;
				case 11:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).ActionPriority != 0)
					{
						num = 0;
						continue;
					}
					goto IL_016a;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID.GetHashCode()));
					goto IL_034f;
				case 17:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).Invisible != 0)
					{
						num = 8;
						continue;
					}
					goto IL_025f;
				case 4:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).BuffType != EStatusBuffType.None)
					{
						num = 23;
						continue;
					}
					goto IL_00cb;
				case 19:
					num2 ^= ((Cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock.GetHashCode();
					goto IL_00aa;
				case 20:
					{
						num2 = ExprUtility.Xor((num2), (triggerIDList_.GetHashCode()));
						num2 = ExprUtility.Xor((num2), (effectIDList_.GetHashCode()));
						num2 = ExprUtility.Xor((num2), (statusTagList_.GetHashCode()));
						if (_unknownFields != null)
						{
							num = 17;
							continue;
						}
						break;
					}
					IL_00c0:
					num = 9;
					continue;
					IL_01d3:
					num = 12;
					continue;
					IL_0118:
					num = 22;
					continue;
					IL_034f:
					num = 6;
					continue;
					IL_016a:
					num = 7;
					continue;
					IL_00b5:
					num = 4;
					continue;
					IL_0135:
					num = 14;
					continue;
					IL_00aa:
					num = 11;
					continue;
					IL_025f:
					num = 21;
					continue;
					IL_015f:
					num = 5;
					continue;
					IL_00cb:
					num = 20;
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
						goto __obf_state_994_default;
			__obf_state_994_4:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).Invisible != 0)
				{
					goto __obf_state_994_14;
				}
				goto IL_0342;
			__obf_state_994_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationStatus)(this)).ID));
				goto IL_03eb;
			__obf_state_994_10:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).Duration != 0)
				{
					goto __obf_state_994_22;
				}
				goto IL_0099;
			__obf_state_994_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationStatus)(this)).ActionPriority));
				goto IL_0322;
			__obf_state_994_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID));
				goto IL_021d;
			__obf_state_994_11:
				((RepeatedField<int>)(triggerIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_triggerIDList_codec));
				((RepeatedField<int>)(effectIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_effectIDList_codec));
				((RepeatedField<Cfg.Cultivation.StatusTagType>)(statusTagList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_statusTagList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_994_17;
				}
				return;
			__obf_state_994_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationStatus)(this)).Invisible));
				goto IL_0342;
			__obf_state_994_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CCultivationStatus)(this)).Icon));
				goto IL_00de;
			__obf_state_994_17:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_994_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationStatus)(this)).NameTextID));
				goto IL_02c7;
			__obf_state_994_8:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).BuffType != EStatusBuffType.None)
				{
					goto __obf_state_994_23;
				}
				goto IL_03c4;
			__obf_state_994_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Cultivation.CCultivationStatus)(this)).StatusType));
				goto IL_03a4;
			__obf_state_994_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationStatus)(this)).Duration));
				goto IL_0099;
			__obf_state_994_9:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID != 0)
				{
					goto __obf_state_994_2;
				}
				goto IL_021d;
			__obf_state_994_5:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).ActionPriority != 0)
				{
					goto __obf_state_994_0;
				}
				goto IL_0322;
			__obf_state_994_3:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible != 0)
				{
					goto __obf_state_994_13;
				}
				goto IL_00e9;
			__obf_state_994_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock));
				goto IL_011f;
			__obf_state_994_1:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).NameTextID != 0)
				{
					goto __obf_state_994_20;
				}
				goto IL_02c7;
			__obf_state_994_default:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).ID != 0)
				{
					goto __obf_state_994_7;
				}
				goto IL_03eb;
			__obf_state_994_21:
				if (statusType_ != null)
				{
					goto __obf_state_994_19;
				}
				goto IL_03a4;
			__obf_state_994_18:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).Icon.Length != 0)
				{
					goto __obf_state_994_16;
				}
				goto IL_00de;
			__obf_state_994_12:
				if (((Cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock != 0)
				{
					goto __obf_state_994_15;
				}
				goto IL_011f;
			__obf_state_994_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible));
				goto IL_00e9;
			__obf_state_994_23:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationStatus)(this)).BuffType));
					goto IL_03c4;
				}
			IL_021d:
				goto __obf_state_994_4;
			IL_0322:
				goto __obf_state_994_21;
			IL_011f:
				goto __obf_state_994_5;
			IL_0342:
				goto __obf_state_994_10;
			IL_00e9:
				goto __obf_state_994_18;
			IL_0099:
				goto __obf_state_994_3;
			IL_03a4:
				goto __obf_state_994_8;
			IL_03eb:
				goto __obf_state_994_1;
			IL_03c4:
				goto __obf_state_994_11;
			IL_02c7:
				goto __obf_state_994_9;
			IL_00de:
				goto __obf_state_994_12;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).NameTextID != 0)
					{
						num = 19;
						continue;
					}
					goto IL_049c;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Cultivation.CCultivationStatus)(this)).StatusType));
					goto IL_030e;
				case 23:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationStatus)(this)).ID))));
					goto IL_0293;
				case 21:
					if (statusType_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_030e;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationStatus)(this)).Duration))))));
					goto IL_03c0;
				case 8:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).ActionPriority != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0071;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationStatus)(this)).NameTextID));
					goto IL_049c;
				case 16:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 14:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).Icon.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0288;
				case 13:
					num2 += ((RepeatedField<int>)(triggerIDList_)).CalculateSize((FieldCodec<int>)(_repeated_triggerIDList_codec));
					num2 += ((RepeatedField<int>)(effectIDList_)).CalculateSize((FieldCodec<int>)(_repeated_effectIDList_codec));
					num2 += ((RepeatedField<Cfg.Cultivation.StatusTagType>)(statusTagList_)).CalculateSize((FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_statusTagList_codec));
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.CCultivationStatus)(this)).ID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0293;
				case 2:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).BuffType != EStatusBuffType.None)
					{
						num = 22;
						continue;
					}
					goto IL_03eb;
				case 20:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).Duration != 0)
					{
						num = 11;
						continue;
					}
					goto IL_03c0;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationStatus)(this)).Invisible))));
					goto IL_03f6;
				case 9:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).Invisible != 0)
					{
						num = 0;
						continue;
					}
					goto IL_03f6;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationStatus)(this)).ActionPriority));
					goto IL_0071;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible));
					goto IL_040c;
				case 22:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationStatus)(this)).BuffType));
					goto IL_03eb;
				case 7:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0079;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID))));
					goto IL_00ac;
				case 6:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00ac;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CCultivationStatus)(this)).Icon));
					goto IL_0288;
				case 10:
					if (((Cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible != 0)
					{
						num = 1;
						continue;
					}
					goto IL_040c;
				case 18:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock))));
						goto IL_0079;
					}
					IL_0071:
					num = 21;
					continue;
					IL_00ac:
					num = 9;
					continue;
					IL_03c0:
					num = 10;
					continue;
					IL_0079:
					num = 8;
					continue;
					IL_040c:
					num = 14;
					continue;
					IL_03f6:
					num = 20;
					continue;
					IL_049c:
					num = 6;
					continue;
					IL_03eb:
					num = 13;
					continue;
					IL_0293:
					num = 5;
					continue;
					IL_030e:
					num = 2;
					continue;
					IL_0288:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_995_default;
			__obf_state_995_19:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).Duration != 0)
				{
					goto __obf_state_995_0;
				}
				goto IL_0185;
			__obf_state_995_2:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).BuffType != EStatusBuffType.None)
				{
					goto __obf_state_995_17;
				}
				goto IL_0304;
			__obf_state_995_13:
				((Cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible = (((Cfg.Cultivation.CCultivationStatus)(other)).DurationInvisible);
				goto IL_0111;
			__obf_state_995_7:
				((Cfg.Cultivation.CCultivationStatus)(this)).StatusType = (Cfg.Cultivation.CultivateStatusTypeBase)(new CultivateStatusTypeBase());
				goto IL_016f;
			__obf_state_995_5:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).DefaultUnlock != 0)
				{
					goto __obf_state_995_6;
				}
				goto IL_0208;
			__obf_state_995_9:
				((Cfg.Cultivation.CCultivationStatus)(this)).ID = (((Cfg.Cultivation.CCultivationStatus)(other)).ID);
				goto IL_0293;
			__obf_state_995_0:
				((Cfg.Cultivation.CCultivationStatus)(this)).Duration = (((Cfg.Cultivation.CCultivationStatus)(other)).Duration);
				goto IL_0185;
			__obf_state_995_default:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).ID != 0)
				{
					goto __obf_state_995_9;
				}
				goto IL_0293;
			__obf_state_995_10:
				((Cfg.Cultivation.CCultivationStatus)(this)).ActionPriority = (((Cfg.Cultivation.CCultivationStatus)(other)).ActionPriority);
				goto IL_00c9;
			__obf_state_995_14:
				((Cfg.Cultivation.CCultivationStatus)(this)).NameTextID = (((Cfg.Cultivation.CCultivationStatus)(other)).NameTextID);
				goto IL_0250;
			__obf_state_995_1:
				((Cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID = (((Cfg.Cultivation.CCultivationStatus)(other)).DescriptionTextID);
				goto IL_0225;
			__obf_state_995_18:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).NameTextID != 0)
				{
					goto __obf_state_995_14;
				}
				goto IL_0250;
			__obf_state_995_23:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).ActionPriority != 0)
				{
					goto __obf_state_995_10;
				}
				goto IL_00c9;
			__obf_state_995_24:
				((Cfg.Cultivation.CCultivationStatus)(this)).Invisible = (((Cfg.Cultivation.CCultivationStatus)(other)).Invisible);
				goto IL_029e;
			__obf_state_995_3:
				if (other.statusType_ != null)
				{
					goto __obf_state_995_4;
				}
				goto IL_0137;
			__obf_state_995_4:
				if (statusType_ == null)
				{
					goto __obf_state_995_7;
				}
				goto IL_016f;
			__obf_state_995_20:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).DescriptionTextID != 0)
				{
					goto __obf_state_995_1;
				}
				goto IL_0225;
			__obf_state_995_21:
				((Cfg.Cultivation.CCultivationStatus)(this)).Icon = (string)(((Cfg.Cultivation.CCultivationStatus)(other)).Icon);
				goto IL_01cd;
			__obf_state_995_11:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).DurationInvisible != 0)
				{
					goto __obf_state_995_13;
				}
				goto IL_0111;
			__obf_state_995_12:
				((Cfg.Cultivation.CultivateStatusTypeBase)(((Cfg.Cultivation.CCultivationStatus)(this)).StatusType)).MergeFrom((Cfg.Cultivation.CultivateStatusTypeBase)(((Cfg.Cultivation.CCultivationStatus)(other)).StatusType));
				goto IL_0137;
			__obf_state_995_15:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).Invisible != 0)
				{
					goto __obf_state_995_24;
				}
				goto IL_029e;
			__obf_state_995_22:
				if (((Cfg.Cultivation.CCultivationStatus)(other)).Icon.Length != 0)
				{
					goto __obf_state_995_21;
				}
				goto IL_01cd;
			__obf_state_995_6:
				((Cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock = (((Cfg.Cultivation.CCultivationStatus)(other)).DefaultUnlock);
				goto IL_0208;
			__obf_state_995_17:
				((Cfg.Cultivation.CCultivationStatus)(this)).BuffType = (Cfg.Cultivation.EStatusBuffType)((int)((Cfg.Cultivation.CCultivationStatus)(other)).BuffType);
				goto IL_0304;
			__obf_state_995_16:
				{
					((RepeatedField<int>)(triggerIDList_)).Add((IEnumerable<int>)(other.triggerIDList_));
					((RepeatedField<int>)(effectIDList_)).Add((IEnumerable<int>)(other.effectIDList_));
					((RepeatedField<Cfg.Cultivation.StatusTagType>)(statusTagList_)).Add((IEnumerable<Cfg.Cultivation.StatusTagType>)(other.statusTagList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0208:
				goto __obf_state_995_23;
			IL_01cd:
				goto __obf_state_995_5;
			IL_016f:
				goto __obf_state_995_12;
			IL_0111:
				goto __obf_state_995_22;
			IL_0137:
				goto __obf_state_995_2;
			IL_029e:
				goto __obf_state_995_19;
			IL_0185:
				goto __obf_state_995_11;
			IL_0225:
				goto __obf_state_995_15;
			IL_0250:
				goto __obf_state_995_20;
			IL_00c9:
				goto __obf_state_995_3;
			IL_0304:
				goto __obf_state_995_16;
			IL_0293:
				goto __obf_state_995_18;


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
				int num = 25;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 > (uint)(537900291 ^ 0x200FB563)) ? 2 : 18);
						continue;
					case 20:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_01aa;
						}
						goto IL_01b5;
					case 27:
						((Cfg.Cultivation.CCultivationStatus)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						num = ((num2 != (uint)(24)) ? 39 : 10);
						continue;
					case 18:
						num = ((num2 <= (uint)82) ? 29 : 11);
						continue;
					case 22:
						((Cfg.Cultivation.CCultivationStatus)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 17:
						num = ((num2 == (uint)8) ? 27 : 31);
						continue;
					case 8:
						if (num2 != (uint)64)
						{
							goto IL_01aa;
						}
						num = 7;
						continue;
					case 2:
						num = ((num2 <= (uint)104) ? 1 : 15);
						continue;
					case 16:
						((Cfg.Cultivation.CCultivationStatus)(this)).NameTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 36:
						((Cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 29:
						num = ((num2 == (uint)72) ? 9 : 3);
						continue;
					case 1:
						if (num2 != (uint)98)
						{
							num = 35;
							continue;
						}
						goto IL_01b5;
					case 23:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_01aa;
						}
						num = 36;
						continue;
					case 14:
						num = ((num2 > (uint)32) ? 41 : 4);
						continue;
					case 40:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Cultivation.CCultivationStatus)(this)).StatusType));
						break;
					case 11:
						num = ((num2 == (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 6 : 20);
						continue;
					case 33:
						((RepeatedField<int>)(triggerIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_triggerIDList_codec));
						break;
					case 15:
						if (num2 != (uint)106)
						{
							num = 21;
							continue;
						}
						goto IL_056f;
					case 39:
						if (num2 == (uint)32)
						{
							num = 32;
							continue;
						}
						goto IL_01aa;
					case 37:
						num = ((num2 != (uint)(58)) ? 8 : 22);
						continue;
					case 6:
						((Cfg.Cultivation.CCultivationStatus)(this)).BuffType = (Cfg.Cultivation.EStatusBuffType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 41:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 26 : 37);
						continue;
					case 25:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 32:
						((Cfg.Cultivation.CCultivationStatus)(this)).Invisible = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((RepeatedField<Cfg.Cultivation.StatusTagType>)(statusTagList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_statusTagList_codec));
						break;
					default:
						num = ((num2 > (uint)64) ? 5 : 14);
						continue;
					case 28:
						if (statusType_ == null)
						{
							num = 34;
							continue;
						}
						goto IL_00be;
					case 38:
						if (num2 != (uint)(114))
						{
							goto IL_01aa;
						}
						goto IL_0545;
					case 31:
						if (num2 == (uint)16)
						{
							num = 16;
							continue;
						}
						goto IL_01aa;
					case 10:
						((Cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((Cfg.Cultivation.CCultivationStatus)(this)).Duration = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 23 : 13);
						continue;
					case 21:
						if (num2 != (uint)(112))
						{
							num = 38;
							continue;
						}
						goto IL_0545;
					case 4:
						num = ((num2 > (uint)16) ? 30 : 17);
						continue;
					case 34:
						((Cfg.Cultivation.CCultivationStatus)(this)).StatusType = (Cfg.Cultivation.CultivateStatusTypeBase)(new CultivateStatusTypeBase());
						goto IL_00be;
					case 24:
						((RepeatedField<int>)(effectIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_effectIDList_codec));
						break;
					case 9:
						((Cfg.Cultivation.CCultivationStatus)(this)).ActionPriority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if (num2 == (uint)82)
						{
							num = 28;
							continue;
						}
						goto IL_01aa;
					case 35:
						{
							if (num2 != (uint)104)
							{
								goto IL_01aa;
							}
							goto IL_056f;
						}
						IL_0545:
						num = 19;
						continue;
						IL_00be:
						num = 40;
						continue;
						IL_01aa:
						num = 0;
						continue;
						IL_056f:
						num = 24;
						continue;
						IL_01b5:
						num = 33;
						continue;
					}
					break;
				}
			}
		}
	}
}
