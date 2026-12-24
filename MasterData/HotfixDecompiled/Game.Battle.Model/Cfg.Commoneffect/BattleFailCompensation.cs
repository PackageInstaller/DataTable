namespace Cfg.Commoneffect
{
	public sealed class BattleFailCompensation : IMessage<BattleFailCompensation>, IMessage, IEquatable<BattleFailCompensation>, IDeepCloneable<BattleFailCompensation>, IBufferMessage
	{
		private static readonly MessageParser<BattleFailCompensation> _parser = new MessageParser<BattleFailCompensation>(() => new BattleFailCompensation());

		private UnknownFieldSet _unknownFields;

		public const int PointsModifyTypeFieldNumber = 1;

		private global::Cfg.Cultivation.EValueModifierType pointsModifyType_;

		public const int PointsValueFieldNumber = 2;

		private int pointsValue_;

		public const int FansModifyTypeFieldNumber = 3;

		private global::Cfg.Cultivation.EValueModifierType fansModifyType_;

		public const int FansValueFieldNumber = 4;

		private int fansValue_;

		public const int PressureModifyTypeFieldNumber = 5;

		private global::Cfg.Cultivation.EValueModifierType pressureModifyType_;

		public const int PressureValueFieldNumber = 6;

		private int pressureValue_;

		[DebuggerNonUserCode]
		public static MessageParser<BattleFailCompensation> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[69];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.BattleFailCompensation.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType PointsModifyType
		{
			get
			{
				return pointsModifyType_;
			}
			set
			{
				pointsModifyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PointsValue
		{
			get
			{
				return pointsValue_;
			}
			set
			{
				pointsValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType FansModifyType
		{
			get
			{
				return fansModifyType_;
			}
			set
			{
				fansModifyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FansValue
		{
			get
			{
				return fansValue_;
			}
			set
			{
				fansValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType PressureModifyType
		{
			get
			{
				return pressureModifyType_;
			}
			set
			{
				pressureModifyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PressureValue
		{
			get
			{
				return pressureValue_;
			}
			set
			{
				pressureValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BattleFailCompensation()
		{
		}

		[DebuggerNonUserCode]
		public BattleFailCompensation(BattleFailCompensation other)
			: this()
		{
			pointsModifyType_ = other.pointsModifyType_;
			pointsValue_ = other.pointsValue_;
			fansModifyType_ = other.fansModifyType_;
			fansValue_ = other.fansValue_;
			pressureModifyType_ = other.pressureModifyType_;
			pressureValue_ = other.pressureValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BattleFailCompensation Clone()
		{
			return new BattleFailCompensation(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.BattleFailCompensation)(this)).Equals((Cfg.Commoneffect.BattleFailCompensation)(other as BattleFailCompensation));
		}

		[DebuggerNonUserCode]
		public bool Equals(BattleFailCompensation other)
		{
			int num = ((other != null) ? 12 : 7);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((other != this) ? 3 : 9);
					break;
				case 10:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 3:
					num = ((((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsModifyType != ((Cfg.Commoneffect.BattleFailCompensation)(other)).PointsModifyType) ? 15 : 14);
					break;
				case 4:
					return (byte)(0) != 0;
				case 14:
					num = ((((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsValue == ((Cfg.Commoneffect.BattleFailCompensation)(other)).PointsValue) ? 13 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Commoneffect.BattleFailCompensation)(this)).FansValue != ((Cfg.Commoneffect.BattleFailCompensation)(other)).FansValue) ? 5 : 8);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((Cfg.Commoneffect.BattleFailCompensation)(this)).FansModifyType != ((Cfg.Commoneffect.BattleFailCompensation)(other)).FansModifyType) ? 10 : 6);
					break;
				case 8:
					num = ((((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureModifyType == ((Cfg.Commoneffect.BattleFailCompensation)(other)).PressureModifyType) ? 1 : 11);
					break;
				case 15:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureValue == ((Cfg.Commoneffect.BattleFailCompensation)(other)).PressureValue) ? 2 : 0);
					break;
				case 2:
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
				case 13:
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_0212;
				case 9:
					num2 ^= ((Cfg.Commoneffect.BattleFailCompensation)(this)).FansModifyType.GetHashCode();
					goto IL_0046;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsModifyType.GetHashCode()));
					goto IL_01f5;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 12;
						continue;
					}
					goto IL_01f5;
				case 2:
					num2 ^= ((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureValue.GetHashCode();
					goto IL_0081;
				case 0:
					num2 ^= ((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureModifyType.GetHashCode();
					goto IL_0212;
				case 11:
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).FansValue != 0)
					{
						num = 6;
						continue;
					}
					goto IL_011b;
				case 8:
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).FansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 9;
						continue;
					}
					goto IL_0046;
				case 1:
					num2 ^= ((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsValue.GetHashCode();
					goto IL_01ea;
				case 6:
					num2 ^= ((Cfg.Commoneffect.BattleFailCompensation)(this)).FansValue.GetHashCode();
					goto IL_011b;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsValue != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01ea;
				case 5:
					{
						if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureValue != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0081;
					}
					IL_01f5:
					num = 7;
					continue;
					IL_01ea:
					num = 8;
					continue;
					IL_0046:
					num = 11;
					continue;
					IL_011b:
					num = 13;
					continue;
					IL_0081:
					num = 3;
					continue;
					IL_0212:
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
						goto __obf_state_1153_default;
			__obf_state_1153_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1153_4;
				}
				return;
			__obf_state_1153_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsValue));
				goto IL_0118;
			__obf_state_1153_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.BattleFailCompensation)(this)).FansModifyType));
				goto IL_0196;
			__obf_state_1153_8:
				if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1153_12;
				}
				goto IL_018b;
			__obf_state_1153_7:
				if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsValue != 0)
				{
					goto __obf_state_1153_1;
				}
				goto IL_0118;
			__obf_state_1153_11:
				if (((Cfg.Commoneffect.BattleFailCompensation)(this)).FansValue != 0)
				{
					goto __obf_state_1153_9;
				}
				goto IL_0123;
			__obf_state_1153_default:
				if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1153_10;
				}
				goto IL_01df;
			__obf_state_1153_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureValue));
				goto IL_0059;
			__obf_state_1153_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1153_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsModifyType));
				goto IL_01df;
			__obf_state_1153_5:
				if (((Cfg.Commoneffect.BattleFailCompensation)(this)).FansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1153_3;
				}
				goto IL_0196;
			__obf_state_1153_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.BattleFailCompensation)(this)).FansValue));
				goto IL_0123;
			__obf_state_1153_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureModifyType));
				goto IL_018b;
			__obf_state_1153_13:
				{
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureValue != 0)
					{
						goto __obf_state_1153_0;
					}
					goto IL_0059;
				}
			IL_018b:
				goto __obf_state_1153_13;
			IL_0059:
				goto __obf_state_1153_6;
			IL_0196:
				goto __obf_state_1153_11;
			IL_01df:
				goto __obf_state_1153_7;
			IL_0123:
				goto __obf_state_1153_8;
			IL_0118:
				goto __obf_state_1153_5;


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
				case 12:
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).FansValue != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00fd;
				case 11:
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01b5;
				case 3:
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).FansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 6;
						continue;
					}
					goto IL_00dd;
				case 9:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsModifyType))));
					goto IL_0255;
				case 13:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureValue != 0)
					{
						num = 5;
						continue;
					}
					goto IL_024a;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.BattleFailCompensation)(this)).FansValue));
					goto IL_00fd;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsValue))));
					goto IL_01b5;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.BattleFailCompensation)(this)).FansModifyType))));
					goto IL_00dd;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureValue))));
					goto IL_024a;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 9;
						continue;
					}
					goto IL_0255;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureModifyType));
					goto IL_0108;
				case 7:
					{
						if (((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
						{
							num = 10;
							continue;
						}
						goto IL_0108;
					}
					IL_00dd:
					num = 12;
					continue;
					IL_0108:
					num = 4;
					continue;
					IL_00fd:
					num = 7;
					continue;
					IL_024a:
					num = 13;
					continue;
					IL_01b5:
					num = 3;
					continue;
					IL_0255:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BattleFailCompensation other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1154_default;
			__obf_state_1154_10:
				((Cfg.Commoneffect.BattleFailCompensation)(this)).FansModifyType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.BattleFailCompensation)(other)).FansModifyType);
				goto IL_0172;
			__obf_state_1154_1:
				((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsModifyType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.BattleFailCompensation)(other)).PointsModifyType);
				goto IL_011d;
			__obf_state_1154_8:
				((Cfg.Commoneffect.BattleFailCompensation)(this)).FansValue = (((Cfg.Commoneffect.BattleFailCompensation)(other)).FansValue);
				goto IL_014d;
			__obf_state_1154_default:
				if (((Cfg.Commoneffect.BattleFailCompensation)(other)).PointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1154_1;
				}
				goto IL_011d;
			__obf_state_1154_3:
				if (((Cfg.Commoneffect.BattleFailCompensation)(other)).PressureValue != 0)
				{
					goto __obf_state_1154_12;
				}
				goto IL_00da;
			__obf_state_1154_7:
				((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsValue = (((Cfg.Commoneffect.BattleFailCompensation)(other)).PointsValue);
				goto IL_01af;
			__obf_state_1154_5:
				if (((Cfg.Commoneffect.BattleFailCompensation)(other)).PointsValue != 0)
				{
					goto __obf_state_1154_7;
				}
				goto IL_01af;
			__obf_state_1154_11:
				if (((Cfg.Commoneffect.BattleFailCompensation)(other)).FansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1154_10;
				}
				goto IL_0172;
			__obf_state_1154_2:
				if (((Cfg.Commoneffect.BattleFailCompensation)(other)).FansValue != 0)
				{
					goto __obf_state_1154_8;
				}
				goto IL_014d;
			__obf_state_1154_4:
				((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureModifyType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.BattleFailCompensation)(other)).PressureModifyType);
				goto IL_0098;
			__obf_state_1154_12:
				((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureValue = (((Cfg.Commoneffect.BattleFailCompensation)(other)).PressureValue);
				goto IL_00da;
			__obf_state_1154_9:
				if (((Cfg.Commoneffect.BattleFailCompensation)(other)).PressureModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1154_4;
				}
				goto IL_0098;
			__obf_state_1154_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_1154_3;
			IL_014d:
				goto __obf_state_1154_9;
			IL_011d:
				goto __obf_state_1154_5;
			IL_01af:
				goto __obf_state_1154_11;
			IL_00da:
				goto __obf_state_1154_6;
			IL_0172:
				goto __obf_state_1154_2;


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
					case 0:
						((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsModifyType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureModifyType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)16) ? 13 : 7);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 4:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 11:
						((Cfg.Commoneffect.BattleFailCompensation)(this)).PressureValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 14 : 8);
						continue;
					default:
						num = ((num2 <= (uint)(24)) ? 4 : 5);
						continue;
					case 7:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_00ee;
						}
						num = 9;
						continue;
					case 5:
						num = ((num2 == (uint)32) ? 10 : 1);
						continue;
					case 10:
						((Cfg.Commoneffect.BattleFailCompensation)(this)).FansValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Commoneffect.BattleFailCompensation)(this)).FansModifyType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						((Cfg.Commoneffect.BattleFailCompensation)(this)).PointsValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						{
							if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
							{
								num = 11;
								continue;
							}
							goto IL_00ee;
						}
						IL_00ee:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
