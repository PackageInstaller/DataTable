namespace Cfg.Assist
{
	public sealed class CAssistEffectConf : IMessage<CAssistEffectConf>, IMessage, IEquatable<CAssistEffectConf>, IDeepCloneable<CAssistEffectConf>, IBufferMessage
	{
		private static readonly MessageParser<CAssistEffectConf> _parser = new MessageParser<CAssistEffectConf>(() => new CAssistEffectConf());

		private UnknownFieldSet _unknownFields;

		public const int AssistEffectIdFieldNumber = 1;

		private int assistEffectId_;

		public const int AssistEffectLvFieldNumber = 2;

		private int assistEffectLv_;

		public const int AssistEffectIconFieldNumber = 3;

		private string assistEffectIcon_;

		public const int AssistEffectTriggerFieldNumber = 4;

		private CAssistEffectTriggerCfg assistEffectTrigger_;

		public const int AssistStoryPriorityFieldNumber = 5;

		private int assistStoryPriority_;

		public const int AssistStarEffectListFieldNumber = 6;

		private static readonly FieldCodec<global::Cfg.Commoneffect.CultivationEffectBase> _repeated_assistStarEffectList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((204414885), (71198922))), (MessageParser<Cfg.Commoneffect.CultivationEffectBase>)(Cfg.Commoneffect.CultivationEffectBase.Parser));

		private readonly RepeatedField<global::Cfg.Commoneffect.CultivationEffectBase> assistStarEffectList_;

		public const int PassiveEffectNotifyFieldNumber = 7;

		private int passiveEffectNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<CAssistEffectConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.CAssistEffectConf.Descriptor;

		[DebuggerNonUserCode]
		public int AssistEffectId
		{
			get
			{
				return assistEffectId_;
			}
			set
			{
				assistEffectId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AssistEffectLv
		{
			get
			{
				return assistEffectLv_;
			}
			set
			{
				assistEffectLv_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string AssistEffectIcon
		{
			get
			{
				return assistEffectIcon_;
			}
			set
			{
				assistEffectIcon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CAssistEffectTriggerCfg AssistEffectTrigger
		{
			get
			{
				return assistEffectTrigger_;
			}
			set
			{
				assistEffectTrigger_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AssistStoryPriority
		{
			get
			{
				return assistStoryPriority_;
			}
			set
			{
				assistStoryPriority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Commoneffect.CultivationEffectBase> AssistStarEffectList => assistStarEffectList_;

		[DebuggerNonUserCode]
		public int PassiveEffectNotify
		{
			get
			{
				return passiveEffectNotify_;
			}
			set
			{
				passiveEffectNotify_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CAssistEffectConf()
		{
			assistEffectIcon_ = "";
			assistStarEffectList_ = new RepeatedField<global::Cfg.Commoneffect.CultivationEffectBase>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public CAssistEffectConf(CAssistEffectConf other)
		{
			int num = 1;
			CAssistEffectConf cAssistEffectConf3 = default;
			CAssistEffectConf cAssistEffectConf = default;
			object obj = default;
			while (true)
			{
				CAssistEffectConf cAssistEffectConf2;
				object obj2;
				switch (num)
				{
				case 3:
					cAssistEffectConf2 = cAssistEffectConf3;
					obj2 = null;
					goto IL_0084;
				case 2:
					cAssistEffectConf2 = cAssistEffectConf3;
					obj2 = ((Cfg.Assist.CAssistEffectTriggerCfg)(other.assistEffectTrigger_)).Clone();
					goto IL_0084;
				case 0:
					{
						cAssistEffectConf.assistEffectTrigger_ = (CAssistEffectTriggerCfg)obj;
						assistStoryPriority_ = other.assistStoryPriority_;
						assistStarEffectList_ = ((RepeatedField<Cfg.Commoneffect.CultivationEffectBase>)(other.assistStarEffectList_)).Clone();
						passiveEffectNotify_ = other.passiveEffectNotify_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0084:
					obj = obj2;
					cAssistEffectConf = cAssistEffectConf2;
					num = 0;
					continue;
				}
				this..ctor();
				assistEffectId_ = other.assistEffectId_;
				assistEffectLv_ = other.assistEffectLv_;
				assistEffectIcon_ = other.assistEffectIcon_;
				if (other.assistEffectTrigger_ == null)
				{
					cAssistEffectConf3 = this;
					num = 3;
				}
				else
				{
					cAssistEffectConf3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public CAssistEffectConf Clone()
		{
			return new CAssistEffectConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.CAssistEffectConf)(this)).Equals((Cfg.Assist.CAssistEffectConf)(other as CAssistEffectConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAssistEffectConf other)
		{
			int num = ((other == null) ? 12 : 1);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((!object.Equals(((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger, ((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectTrigger)) ? 14 : 17);
					break;
				case 3:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv != ((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectLv) ? 6 : 4);
					break;
				case 17:
					num = ((((Cfg.Assist.CAssistEffectConf)(this)).AssistStoryPriority == ((Cfg.Assist.CAssistEffectConf)(other)).AssistStoryPriority) ? 8 : 13);
					break;
				case 1:
					num = ((other != this) ? 5 : 16);
					break;
				case 16:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectId != ((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectId) ? 0 : 11);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((!((RepeatedField<Cfg.Commoneffect.CultivationEffectBase>)(assistStarEffectList_)).Equals((RepeatedField<Cfg.Commoneffect.CultivationEffectBase>)(other.assistStarEffectList_))) ? 15 : 7);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Assist.CAssistEffectConf)(this)).PassiveEffectNotify != ((Cfg.Assist.CAssistEffectConf)(other)).PassiveEffectNotify) ? 3 : 2);
					break;
				case 4:
					num = ((!(((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon != ((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectIcon)) ? 9 : 10);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((Cfg.Assist.CAssistEffectConf)(this)).AssistStoryPriority.GetHashCode();
					goto IL_00db;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Assist.CAssistEffectConf)(this)).PassiveEffectNotify.GetHashCode()));
					goto IL_00d0;
				case 0:
					num2 ^= ((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon.GetHashCode();
					goto IL_0164;
				default:
					num2 = 1;
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_014e;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectId.GetHashCode()));
					goto IL_014e;
				case 13:
					num2 = ExprUtility.Xor((num2), (assistStarEffectList_.GetHashCode()));
					if (((Cfg.Assist.CAssistEffectConf)(this)).PassiveEffectNotify != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00d0;
				case 11:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistStoryPriority != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00db;
				case 6:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0164;
				case 1:
					if (assistEffectTrigger_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_01aa;
				case 10:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv != 0)
					{
						num = 3;
						continue;
					}
					goto IL_011d;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					num2 ^= ((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger.GetHashCode();
					goto IL_01aa;
				case 3:
					{
						num2 ^= ((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv.GetHashCode();
						goto IL_011d;
					}
					IL_014e:
					num = 10;
					continue;
					IL_011d:
					num = 6;
					continue;
					IL_01aa:
					num = 11;
					continue;
					IL_0164:
					num = 1;
					continue;
					IL_00d0:
					num = 4;
					continue;
					IL_00db:
					num = 13;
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
			int num = 11;
			while (true)
			{
				switch (num)
				{
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 12:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon));
					goto IL_01a9;
				case 10:
					((RepeatedField<Cfg.Commoneffect.CultivationEffectBase>)(assistStarEffectList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoneffect.CultivationEffectBase>)(_repeated_assistStarEffectList_codec));
					if (((Cfg.Assist.CAssistEffectConf)(this)).PassiveEffectNotify != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01e5;
				default:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_014a;
				case 8:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01a9;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistEffectConf)(this)).PassiveEffectNotify));
					goto IL_01e5;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectId));
					goto IL_014a;
				case 13:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistStoryPriority != 0)
					{
						num = 9;
						continue;
					}
					break;
				case 6:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01b4;
				case 5:
					if (assistEffectTrigger_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_006f;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger));
					goto IL_006f;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv));
					goto IL_01b4;
				case 9:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistEffectConf)(this)).AssistStoryPriority));
						break;
					}
					IL_006f:
					num = 13;
					continue;
					IL_01e5:
					num = 12;
					continue;
					IL_01b4:
					num = 8;
					continue;
					IL_01a9:
					num = 5;
					continue;
					IL_014a:
					num = 6;
					continue;
				}
				num = 10;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistEffectConf)(this)).AssistStoryPriority));
					goto IL_0135;
				case 5:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0227;
				case 13:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01d2;
				default:
					num2 = 0;
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0077;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon))));
					goto IL_01d2;
				case 10:
					if (((Cfg.Assist.CAssistEffectConf)(this)).AssistStoryPriority != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0135;
				case 6:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Commoneffect.CultivationEffectBase>)(assistStarEffectList_)).CalculateSize((FieldCodec<Cfg.Commoneffect.CultivationEffectBase>)(_repeated_assistStarEffectList_codec))));
					if (((Cfg.Assist.CAssistEffectConf)(this)).PassiveEffectNotify != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0140;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv))));
					goto IL_0227;
				case 1:
					if (assistEffectTrigger_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_012a;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectId));
					goto IL_0077;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger))));
					goto IL_012a;
				case 9:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistEffectConf)(this)).PassiveEffectNotify))));
						goto IL_0140;
					}
					IL_01d2:
					num = 1;
					continue;
					IL_012a:
					num = 10;
					continue;
					IL_0140:
					num = 9;
					continue;
					IL_0135:
					num = 6;
					continue;
					IL_0227:
					num = 13;
					continue;
					IL_0077:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAssistEffectConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1427_default;
			__obf_state_1427_8:
				if (assistEffectTrigger_ == null)
				{
					goto __obf_state_1427_9;
				}
				goto IL_00f7;
			__obf_state_1427_9:
				((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger = (Cfg.Assist.CAssistEffectTriggerCfg)(new CAssistEffectTriggerCfg());
				goto IL_00f7;
			__obf_state_1427_11:
				if (other.assistEffectTrigger_ != null)
				{
					goto __obf_state_1427_8;
				}
				goto IL_01e1;
			__obf_state_1427_10:
				if (((Cfg.Assist.CAssistEffectConf)(other)).AssistStoryPriority != 0)
				{
					goto __obf_state_1427_13;
				}
				goto IL_01b5;
			__obf_state_1427_0:
				((RepeatedField<Cfg.Commoneffect.CultivationEffectBase>)(assistStarEffectList_)).Add((IEnumerable<Cfg.Commoneffect.CultivationEffectBase>)(other.assistStarEffectList_));
				if (((Cfg.Assist.CAssistEffectConf)(other)).PassiveEffectNotify != 0)
				{
					goto __obf_state_1427_2;
				}
				goto IL_00e1;
			__obf_state_1427_default:
				if (((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectId != 0)
				{
					goto __obf_state_1427_12;
				}
				goto IL_01cb;
			__obf_state_1427_12:
				((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectId = (((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectId);
				goto IL_01cb;
			__obf_state_1427_13:
				((Cfg.Assist.CAssistEffectConf)(this)).AssistStoryPriority = (((Cfg.Assist.CAssistEffectConf)(other)).AssistStoryPriority);
				goto IL_01b5;
			__obf_state_1427_14:
				if (((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectIcon.Length != 0)
				{
					goto __obf_state_1427_7;
				}
				goto IL_01c0;
			__obf_state_1427_5:
				((Cfg.Assist.CAssistEffectTriggerCfg)(((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger)).MergeFrom((Cfg.Assist.CAssistEffectTriggerCfg)(((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectTrigger));
				goto IL_01e1;
			__obf_state_1427_2:
				((Cfg.Assist.CAssistEffectConf)(this)).PassiveEffectNotify = (((Cfg.Assist.CAssistEffectConf)(other)).PassiveEffectNotify);
				goto IL_00e1;
			__obf_state_1427_3:
				if (((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectLv != 0)
				{
					goto __obf_state_1427_4;
				}
				goto IL_0230;
			__obf_state_1427_7:
				((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon = (string)(((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectIcon);
				goto IL_01c0;
			__obf_state_1427_4:
				((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv = (((Cfg.Assist.CAssistEffectConf)(other)).AssistEffectLv);
				goto IL_0230;
			__obf_state_1427_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0230:
				goto __obf_state_1427_14;
			IL_00f7:
				goto __obf_state_1427_5;
			IL_01c0:
				goto __obf_state_1427_11;
			IL_01e1:
				goto __obf_state_1427_10;
			IL_01cb:
				goto __obf_state_1427_3;
			IL_00e1:
				goto __obf_state_1427_1;
			IL_01b5:
				goto __obf_state_1427_0;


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
					case 17:
						num = ((num2 == (uint)34) ? 13 : 16);
						continue;
					case 12:
						((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger));
						break;
					case 3:
						((Cfg.Assist.CAssistEffectConf)(this)).AssistStoryPriority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 > (uint)ExprUtility.Add((878968331), (-878968291))) ? 5 : 17);
						continue;
					case 8:
						((RepeatedField<Cfg.Commoneffect.CultivationEffectBase>)(assistStarEffectList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoneffect.CultivationEffectBase>)(_repeated_assistStarEffectList_codec));
						break;
					default:
						num = ((num2 <= (uint)(26)) ? 6 : 11);
						continue;
					case 16:
						if (num2 != (uint)(40))
						{
							goto IL_00fe;
						}
						num = 3;
						continue;
					case 5:
						num = ((num2 == (uint)(50)) ? 8 : 1);
						continue;
					case 1:
						if (num2 == (uint)56)
						{
							num = 7;
							continue;
						}
						goto IL_00fe;
					case 4:
						if (num2 == (uint)(26))
						{
							num = 19;
							continue;
						}
						goto IL_00fe;
					case 15:
						num = ((num2 != (uint)16) ? 4 : 12);
						continue;
					case 13:
						if (assistEffectTrigger_ == null)
						{
							num = 10;
							continue;
						}
						goto IL_017c;
					case 6:
						num = ((num2 != (uint)8) ? 15 : 14);
						continue;
					case 10:
						((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger = (Cfg.Assist.CAssistEffectTriggerCfg)(new CAssistEffectTriggerCfg());
						goto IL_017c;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 19:
						((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						((Cfg.Assist.CAssistEffectConf)(this)).AssistEffectId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						{
							((Cfg.Assist.CAssistEffectConf)(this)).PassiveEffectNotify = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00fe:
						num = 0;
						continue;
						IL_017c:
						num = 18;
						continue;
					}
					break;
				}
			}
		}
	}
}
