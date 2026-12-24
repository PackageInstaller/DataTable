namespace Vcm.Protocol
{
	public sealed class ZoneCultivateLiveInfo : IMessage<ZoneCultivateLiveInfo>, IMessage, IEquatable<ZoneCultivateLiveInfo>, IDeepCloneable<ZoneCultivateLiveInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateLiveInfo> _parser = new MessageParser<ZoneCultivateLiveInfo>(() => new ZoneCultivateLiveInfo());

		private UnknownFieldSet _unknownFields;

		public const int LiveIdFieldNumber = 1;

		private int liveId_;

		public const int RemainScheduleFieldNumber = 2;

		private int remainSchedule_;

		public const int OriginTypeFieldNumber = 3;

		private int originType_;

		public const int LiveCfgFieldNumber = 21;

		private CCultivationLive liveCfg_;

		public const int PreviewExperienceCardFieldNumber = 22;

		private static readonly FieldCodec<ItemMsg> _repeated_previewExperienceCard_codec = FieldCodec.ForMessage(((uint)(178)), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> previewExperienceCard_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateLiveInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateLiveInfo.Descriptor;

		[DebuggerNonUserCode]
		public int LiveId
		{
			get
			{
				return liveId_;
			}
			set
			{
				liveId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainSchedule
		{
			get
			{
				return remainSchedule_;
			}
			set
			{
				remainSchedule_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OriginType
		{
			get
			{
				return originType_;
			}
			set
			{
				originType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationLive LiveCfg
		{
			get
			{
				return liveCfg_;
			}
			set
			{
				liveCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> PreviewExperienceCard => previewExperienceCard_;

		[DebuggerNonUserCode]
		public ZoneCultivateLiveInfo()
		{
			previewExperienceCard_ = new RepeatedField<ItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateLiveInfo(ZoneCultivateLiveInfo other)
		{
			int num = 1;
			ZoneCultivateLiveInfo zoneCultivateLiveInfo3 = default;
			ZoneCultivateLiveInfo zoneCultivateLiveInfo = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateLiveInfo zoneCultivateLiveInfo2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateLiveInfo2 = zoneCultivateLiveInfo3;
					obj2 = null;
					goto IL_0084;
				case 0:
					zoneCultivateLiveInfo2 = zoneCultivateLiveInfo3;
					obj2 = ((CCultivationLive)(other.liveCfg_)).Clone();
					goto IL_0084;
				case 3:
					{
						zoneCultivateLiveInfo.liveCfg_ = (CCultivationLive)obj;
						previewExperienceCard_ = ((RepeatedField<ItemMsg>)(other.previewExperienceCard_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0084:
					obj = obj2;
					zoneCultivateLiveInfo = zoneCultivateLiveInfo2;
					num = 3;
					continue;
				}
				this..ctor();
				liveId_ = other.liveId_;
				remainSchedule_ = other.remainSchedule_;
				originType_ = other.originType_;
				if (other.liveCfg_ == null)
				{
					zoneCultivateLiveInfo3 = this;
					num = 2;
				}
				else
				{
					zoneCultivateLiveInfo3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateLiveInfo Clone()
		{
			return new ZoneCultivateLiveInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateLiveInfo)(this)).Equals((ZoneCultivateLiveInfo)(other as ZoneCultivateLiveInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateLiveInfo other)
		{
			int num = ((other == null) ? 10 : 2);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 11:
					num = ((!((RepeatedField<ItemMsg>)(previewExperienceCard_)).Equals((RepeatedField<ItemMsg>)(other.previewExperienceCard_))) ? 3 : 7);
					break;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneCultivateLiveInfo)(this)).RemainSchedule != ((ZoneCultivateLiveInfo)(other)).RemainSchedule) ? 0 : 13);
					break;
				case 13:
					num = ((((ZoneCultivateLiveInfo)(this)).OriginType == ((ZoneCultivateLiveInfo)(other)).OriginType) ? 6 : 9);
					break;
				case 6:
					num = (object.Equals(((ZoneCultivateLiveInfo)(this)).LiveCfg, ((ZoneCultivateLiveInfo)(other)).LiveCfg) ? 11 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivateLiveInfo)(this)).LiveId == ((ZoneCultivateLiveInfo)(other)).LiveId) ? 5 : 12);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 1 : 8);
					break;
				case 12:
					return (byte)(0) != 0;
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateLiveInfo)(this)).OriginType.GetHashCode()));
					goto IL_00fd;
				case 8:
					num2 ^= previewExperienceCard_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 5:
					if (liveCfg_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_017d;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateLiveInfo)(this)).RemainSchedule.GetHashCode()));
					goto IL_008b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateLiveInfo)(this)).LiveId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 6:
					if (((ZoneCultivateLiveInfo)(this)).OriginType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00fd;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateLiveInfo)(this)).LiveId.GetHashCode()));
					goto IL_0039;
				case 4:
					if (((ZoneCultivateLiveInfo)(this)).RemainSchedule != 0)
					{
						num = 1;
						continue;
					}
					goto IL_008b;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateLiveInfo)(this)).LiveCfg.GetHashCode()));
					goto IL_017d;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_017d:
					num = 8;
					continue;
					IL_00fd:
					num = 5;
					continue;
					IL_0039:
					num = 4;
					continue;
					IL_008b:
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
						goto __obf_state_620_default;
			__obf_state_620_6:
				if (((ZoneCultivateLiveInfo)(this)).RemainSchedule != 0)
				{
					goto __obf_state_620_9;
				}
				goto IL_01c5;
			__obf_state_620_8:
				((RepeatedField<ItemMsg>)(previewExperienceCard_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_previewExperienceCard_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_620_0;
				}
				return;
			__obf_state_620_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateLiveInfo)(this)).RemainSchedule));
				goto IL_01c5;
			__obf_state_620_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_620_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateLiveInfo)(this)).OriginType));
				goto IL_0128;
			__obf_state_620_4:
				if (liveCfg_ != null)
				{
					goto __obf_state_620_7;
				}
				goto IL_00bd;
			__obf_state_620_3:
				if (((ZoneCultivateLiveInfo)(this)).OriginType != 0)
				{
					goto __obf_state_620_2;
				}
				goto IL_0128;
			__obf_state_620_default:
				if (((ZoneCultivateLiveInfo)(this)).LiveId != 0)
				{
					goto __obf_state_620_1;
				}
				goto IL_0133;
			__obf_state_620_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateLiveInfo)(this)).LiveCfg));
				goto IL_00bd;
			__obf_state_620_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateLiveInfo)(this)).LiveId));
					goto IL_0133;
				}
			IL_0133:
				goto __obf_state_620_6;
			IL_01c5:
				goto __obf_state_620_3;
			IL_00bd:
				goto __obf_state_620_8;
			IL_0128:
				goto __obf_state_620_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ItemMsg>)(previewExperienceCard_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_previewExperienceCard_codec))));
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					if (((ZoneCultivateLiveInfo)(this)).OriginType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00da;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateLiveInfo)(this)).OriginType));
					goto IL_00da;
				case 3:
					if (((ZoneCultivateLiveInfo)(this)).RemainSchedule != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0097;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateLiveInfo)(this)).RemainSchedule))));
					goto IL_0097;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (liveCfg_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_008c;
				default:
					num2 = 0;
					if (((ZoneCultivateLiveInfo)(this)).LiveId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0138;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateLiveInfo)(this)).LiveId))))));
					goto IL_0138;
				case 1:
					{
						num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateLiveInfo)(this)).LiveCfg));
						goto IL_008c;
					}
					IL_0138:
					num = 3;
					continue;
					IL_008c:
					num = 6;
					continue;
					IL_00da:
					num = 8;
					continue;
					IL_0097:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateLiveInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_621_default;
			__obf_state_621_0:
				((ZoneCultivateLiveInfo)(this)).RemainSchedule = (((ZoneCultivateLiveInfo)(other)).RemainSchedule);
				goto IL_0134;
			__obf_state_621_5:
				if (((ZoneCultivateLiveInfo)(other)).RemainSchedule != 0)
				{
					goto __obf_state_621_0;
				}
				goto IL_0134;
			__obf_state_621_8:
				if (other.liveCfg_ != null)
				{
					goto __obf_state_621_2;
				}
				goto IL_00c6;
			__obf_state_621_9:
				((ZoneCultivateLiveInfo)(this)).OriginType = (((ZoneCultivateLiveInfo)(other)).OriginType);
				goto IL_004a;
			__obf_state_621_3:
				if (((ZoneCultivateLiveInfo)(other)).OriginType != 0)
				{
					goto __obf_state_621_9;
				}
				goto IL_004a;
			__obf_state_621_4:
				((ZoneCultivateLiveInfo)(this)).LiveCfg = (CCultivationLive)(new CCultivationLive());
				goto IL_006d;
			__obf_state_621_10:
				((CCultivationLive)(((ZoneCultivateLiveInfo)(this)).LiveCfg)).MergeFrom((CCultivationLive)(((ZoneCultivateLiveInfo)(other)).LiveCfg));
				goto IL_00c6;
			__obf_state_621_1:
				((ZoneCultivateLiveInfo)(this)).LiveId = (((ZoneCultivateLiveInfo)(other)).LiveId);
				goto IL_0167;
			__obf_state_621_default:
				if (((ZoneCultivateLiveInfo)(other)).LiveId != 0)
				{
					goto __obf_state_621_1;
				}
				goto IL_0167;
			__obf_state_621_2:
				if (liveCfg_ == null)
				{
					goto __obf_state_621_4;
				}
				goto IL_006d;
			__obf_state_621_7:
				{
					((RepeatedField<ItemMsg>)(previewExperienceCard_)).Add((IEnumerable<ItemMsg>)(other.previewExperienceCard_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c6:
				goto __obf_state_621_7;
			IL_0167:
				goto __obf_state_621_5;
			IL_006d:
				goto __obf_state_621_10;
			IL_0134:
				goto __obf_state_621_3;
			IL_004a:
				goto __obf_state_621_8;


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
					case 14:
						((ZoneCultivateLiveInfo)(this)).LiveId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (liveCfg_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_01ba;
					case 10:
						((RepeatedField<ItemMsg>)(previewExperienceCard_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_previewExperienceCard_codec));
						break;
					case 12:
						num = ((num2 != (uint)(24)) ? 7 : 8);
						continue;
					default:
						num = ((num2 > (uint)16) ? 12 : 3);
						continue;
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_0067;
						}
						num = 9;
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateLiveInfo)(this)).LiveCfg));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 13;
						continue;
					case 9:
						((ZoneCultivateLiveInfo)(this)).RemainSchedule = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneCultivateLiveInfo)(this)).LiveCfg = (CCultivationLive)(new CCultivationLive());
						goto IL_01ba;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (num2 != (uint)(178))
						{
							goto IL_0067;
						}
						num = 10;
						continue;
					case 3:
						num = ((num2 == (uint)8) ? 14 : 11);
						continue;
					case 8:
						((ZoneCultivateLiveInfo)(this)).OriginType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						{
							num = ((num2 != (uint)170) ? 5 : 1);
							continue;
						}
						IL_01ba:
						num = 0;
						continue;
						IL_0067:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
