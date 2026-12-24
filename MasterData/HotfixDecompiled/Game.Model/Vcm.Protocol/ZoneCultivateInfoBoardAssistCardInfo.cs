namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInfoBoardAssistCardInfo : IMessage<ZoneCultivateInfoBoardAssistCardInfo>, IMessage, IEquatable<ZoneCultivateInfoBoardAssistCardInfo>, IDeepCloneable<ZoneCultivateInfoBoardAssistCardInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInfoBoardAssistCardInfo> _parser = new MessageParser<ZoneCultivateInfoBoardAssistCardInfo>(() => new ZoneCultivateInfoBoardAssistCardInfo());

		private UnknownFieldSet _unknownFields;

		public const int CardInfoFieldNumber = 1;

		private ZoneAssistCardCardInfo cardInfo_;

		public const int CardOriginFieldNumber = 3;

		private int cardOrigin_;

		public const int EffectListFieldNumber = 4;

		private static readonly FieldCodec<ZoneCultivateAssistEffectItemInfo> _repeated_effectList_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<ZoneCultivateAssistEffectItemInfo>)(ZoneCultivateAssistEffectItemInfo.Parser));

		private readonly RepeatedField<ZoneCultivateAssistEffectItemInfo> effectList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInfoBoardAssistCardInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[51];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInfoBoardAssistCardInfo.Descriptor;

		[DebuggerNonUserCode]
		public ZoneAssistCardCardInfo CardInfo
		{
			get
			{
				return cardInfo_;
			}
			set
			{
				cardInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardOrigin
		{
			get
			{
				return cardOrigin_;
			}
			set
			{
				cardOrigin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateAssistEffectItemInfo> EffectList => effectList_;

		[DebuggerNonUserCode]
		public ZoneCultivateInfoBoardAssistCardInfo()
		{
			effectList_ = new RepeatedField<ZoneCultivateAssistEffectItemInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfoBoardAssistCardInfo(ZoneCultivateInfoBoardAssistCardInfo other)
		{
			int num = 3;
			ZoneCultivateInfoBoardAssistCardInfo zoneCultivateInfoBoardAssistCardInfo3 = default;
			ZoneCultivateInfoBoardAssistCardInfo zoneCultivateInfoBoardAssistCardInfo = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateInfoBoardAssistCardInfo zoneCultivateInfoBoardAssistCardInfo2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneCultivateInfoBoardAssistCardInfo2 = zoneCultivateInfoBoardAssistCardInfo3;
					obj2 = ((ZoneAssistCardCardInfo)(other.cardInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneCultivateInfoBoardAssistCardInfo2 = zoneCultivateInfoBoardAssistCardInfo3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneCultivateInfoBoardAssistCardInfo.cardInfo_ = (ZoneAssistCardCardInfo)obj;
						cardOrigin_ = other.cardOrigin_;
						effectList_ = ((RepeatedField<ZoneCultivateAssistEffectItemInfo>)(other.effectList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateInfoBoardAssistCardInfo = zoneCultivateInfoBoardAssistCardInfo2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.cardInfo_ == null)
				{
					zoneCultivateInfoBoardAssistCardInfo3 = this;
					num = 2;
				}
				else
				{
					zoneCultivateInfoBoardAssistCardInfo3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfoBoardAssistCardInfo Clone()
		{
			return new ZoneCultivateInfoBoardAssistCardInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInfoBoardAssistCardInfo)(this)).Equals((ZoneCultivateInfoBoardAssistCardInfo)(other as ZoneCultivateInfoBoardAssistCardInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInfoBoardAssistCardInfo other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardOrigin != ((ZoneCultivateInfoBoardAssistCardInfo)(other)).CardOrigin) ? 7 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = (object.Equals(((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardInfo, ((ZoneCultivateInfoBoardAssistCardInfo)(other)).CardInfo) ? 0 : 6);
					break;
				case 5:
					num = ((other != this) ? 8 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				case 4:
					num = ((!((RepeatedField<ZoneCultivateAssistEffectItemInfo>)(effectList_)).Equals((RepeatedField<ZoneCultivateAssistEffectItemInfo>)(other.effectList_))) ? 9 : 3);
					break;
				case 3:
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
					if (cardInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0080;
				case 2:
					if (((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardOrigin != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0096;
				case 0:
					num2 ^= ((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardInfo.GetHashCode();
					goto IL_0080;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardOrigin.GetHashCode();
					goto IL_0096;
				case 4:
					{
						num2 ^= effectList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0080:
					num = 2;
					continue;
					IL_0096:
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
						goto __obf_state_692_default;
			__obf_state_692_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_692_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardOrigin));
				goto IL_00a3;
			__obf_state_692_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardInfo));
				goto IL_00fe;
			__obf_state_692_0:
				if (((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardOrigin != 0)
				{
					goto __obf_state_692_5;
				}
				goto IL_00a3;
			__obf_state_692_4:
				((RepeatedField<ZoneCultivateAssistEffectItemInfo>)(effectList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateAssistEffectItemInfo>)(_repeated_effectList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_692_1;
				}
				return;
			__obf_state_692_default:
				{
					if (cardInfo_ != null)
					{
						goto __obf_state_692_2;
					}
					goto IL_00fe;
				}
			IL_00a3:
				goto __obf_state_692_4;
			IL_00fe:
				goto __obf_state_692_0;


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
				case 0:
					if (((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardOrigin != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0096;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardInfo));
					goto IL_00fb;
				case 1:
					num2 += ((RepeatedField<ZoneCultivateAssistEffectItemInfo>)(effectList_)).CalculateSize((FieldCodec<ZoneCultivateAssistEffectItemInfo>)(_repeated_effectList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardOrigin))));
					goto IL_0096;
				default:
					{
						num2 = 0;
						if (cardInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_00fb;
					}
					IL_0096:
					num = 1;
					continue;
					IL_00fb:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInfoBoardAssistCardInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_693_default;
			__obf_state_693_3:
				if (((ZoneCultivateInfoBoardAssistCardInfo)(other)).CardOrigin != 0)
				{
					goto __obf_state_693_6;
				}
				goto IL_00e3;
			__obf_state_693_6:
				((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardOrigin = (((ZoneCultivateInfoBoardAssistCardInfo)(other)).CardOrigin);
				goto IL_00e3;
			__obf_state_693_1:
				if (cardInfo_ == null)
				{
					goto __obf_state_693_2;
				}
				goto IL_00d8;
			__obf_state_693_2:
				((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardInfo = (ZoneAssistCardCardInfo)(new ZoneAssistCardCardInfo());
				goto IL_00d8;
			__obf_state_693_5:
				((ZoneAssistCardCardInfo)(((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardInfo)).MergeFrom((ZoneAssistCardCardInfo)(((ZoneCultivateInfoBoardAssistCardInfo)(other)).CardInfo));
				goto IL_0079;
			__obf_state_693_default:
				if (other.cardInfo_ != null)
				{
					goto __obf_state_693_1;
				}
				goto IL_0079;
			__obf_state_693_0:
				{
					((RepeatedField<ZoneCultivateAssistEffectItemInfo>)(effectList_)).Add((IEnumerable<ZoneCultivateAssistEffectItemInfo>)(other.effectList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0079:
				goto __obf_state_693_3;
			IL_00e3:
				goto __obf_state_693_0;
			IL_00d8:
				goto __obf_state_693_5;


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
					case 4:
						if (cardInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0099;
					case 7:
						((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardOrigin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 9:
						num = ((num2 != (uint)34) ? 5 : 6);
						continue;
					case 6:
						((RepeatedField<ZoneCultivateAssistEffectItemInfo>)(effectList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateAssistEffectItemInfo>)(_repeated_effectList_codec));
						break;
					case 3:
						num = ((num2 != (uint)(24)) ? 9 : 7);
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 3);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardInfo));
						break;
					case 0:
						{
							((ZoneCultivateInfoBoardAssistCardInfo)(this)).CardInfo = (ZoneAssistCardCardInfo)(new ZoneAssistCardCardInfo());
							goto IL_0099;
						}
						IL_0099:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
