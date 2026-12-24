namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpGameEndNotify : IMessage<ZoneFightPvpGameEndNotify>, IMessage, IEquatable<ZoneFightPvpGameEndNotify>, IDeepCloneable<ZoneFightPvpGameEndNotify>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpGameEndNotify> _parser = new MessageParser<ZoneFightPvpGameEndNotify>(() => new ZoneFightPvpGameEndNotify());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int FightTypeFieldNumber = 2;

		private int fightType_;

		public const int ResultListFieldNumber = 3;

		private static readonly FieldCodec<PvpGameResult> _repeated_resultList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<PvpGameResult>)(PvpGameResult.Parser));

		private readonly RepeatedField<PvpGameResult> resultList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpGameEndNotify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpGameEndNotify.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FightType
		{
			get
			{
				return fightType_;
			}
			set
			{
				fightType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PvpGameResult> ResultList => resultList_;

		[DebuggerNonUserCode]
		public ZoneFightPvpGameEndNotify()
		{
			resultList_ = new RepeatedField<PvpGameResult>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpGameEndNotify(ZoneFightPvpGameEndNotify other)
		{
			int num = 2;
			ZoneFightPvpGameEndNotify zoneFightPvpGameEndNotify3 = default;
			ZoneFightPvpGameEndNotify zoneFightPvpGameEndNotify = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvpGameEndNotify zoneFightPvpGameEndNotify2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneFightPvpGameEndNotify2 = zoneFightPvpGameEndNotify3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneFightPvpGameEndNotify2 = zoneFightPvpGameEndNotify3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneFightPvpGameEndNotify.retInfo_ = (RetInfo)obj;
						fightType_ = other.fightType_;
						resultList_ = ((RepeatedField<PvpGameResult>)(other.resultList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFightPvpGameEndNotify = zoneFightPvpGameEndNotify2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneFightPvpGameEndNotify3 = this;
					num = 0;
				}
				else
				{
					zoneFightPvpGameEndNotify3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpGameEndNotify Clone()
		{
			return new ZoneFightPvpGameEndNotify(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpGameEndNotify)(this)).Equals((ZoneFightPvpGameEndNotify)(other as ZoneFightPvpGameEndNotify));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpGameEndNotify other)
		{
			int num = ((other != null) ? 1 : 8);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 9 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneFightPvpGameEndNotify)(this)).FightType != ((ZoneFightPvpGameEndNotify)(other)).FightType) ? 5 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((!((RepeatedField<PvpGameResult>)(resultList_)).Equals((RepeatedField<PvpGameResult>)(other.resultList_))) ? 6 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 9:
					num = (object.Equals(((ZoneFightPvpGameEndNotify)(this)).RetInfo, ((ZoneFightPvpGameEndNotify)(other)).RetInfo) ? 4 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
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
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0061;
				case 0:
					num2 ^= ((ZoneFightPvpGameEndNotify)(this)).RetInfo.GetHashCode();
					goto IL_0061;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPvpGameEndNotify)(this)).FightType.GetHashCode()));
					goto IL_0071;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= resultList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					{
						if (((ZoneFightPvpGameEndNotify)(this)).FightType != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0071;
					}
					IL_0061:
					num = 4;
					continue;
					IL_0071:
					num = 1;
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
						goto __obf_state_1066_default;
			__obf_state_1066_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1066_2:
				if (((ZoneFightPvpGameEndNotify)(this)).FightType != 0)
				{
					goto __obf_state_1066_1;
				}
				goto IL_00dc;
			__obf_state_1066_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpGameEndNotify)(this)).FightType));
				goto IL_00dc;
			__obf_state_1066_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1066_0;
				}
				goto IL_008b;
			__obf_state_1066_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpGameEndNotify)(this)).RetInfo));
				goto IL_008b;
			__obf_state_1066_4:
				{
					((RepeatedField<PvpGameResult>)(resultList_)).WriteTo(ref output, (FieldCodec<PvpGameResult>)(_repeated_resultList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_1066_5;
					}
					return;
				}
			IL_00dc:
				goto __obf_state_1066_4;
			IL_008b:
				goto __obf_state_1066_2;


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
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvpGameEndNotify)(this)).FightType));
					goto IL_00ab;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00cc;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpGameEndNotify)(this)).RetInfo))));
					goto IL_00cc;
				case 2:
					if (((ZoneFightPvpGameEndNotify)(this)).FightType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ab;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						num2 += ((RepeatedField<PvpGameResult>)(resultList_)).CalculateSize((FieldCodec<PvpGameResult>)(_repeated_resultList_codec));
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00cc:
					num = 2;
					continue;
					IL_00ab:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpGameEndNotify other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1067_default;
			__obf_state_1067_4:
				((ZoneFightPvpGameEndNotify)(this)).FightType = (((ZoneFightPvpGameEndNotify)(other)).FightType);
				goto IL_0077;
			__obf_state_1067_0:
				if (retInfo_ == null)
				{
					goto __obf_state_1067_1;
				}
				goto IL_004c;
			__obf_state_1067_1:
				((ZoneFightPvpGameEndNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_004c;
			__obf_state_1067_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1067_0;
				}
				goto IL_0055;
			__obf_state_1067_3:
				((RetInfo)(((ZoneFightPvpGameEndNotify)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPvpGameEndNotify)(other)).RetInfo));
				goto IL_0055;
			__obf_state_1067_6:
				if (((ZoneFightPvpGameEndNotify)(other)).FightType != 0)
				{
					goto __obf_state_1067_4;
				}
				goto IL_0077;
			__obf_state_1067_5:
				{
					((RepeatedField<PvpGameResult>)(resultList_)).Add((IEnumerable<PvpGameResult>)(other.resultList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004c:
				goto __obf_state_1067_3;
			IL_0055:
				goto __obf_state_1067_6;
			IL_0077:
				goto __obf_state_1067_5;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 == (uint)16) ? 7 : 9);
						continue;
					case 5:
						((ZoneFightPvpGameEndNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0153;
					case 7:
						((ZoneFightPvpGameEndNotify)(this)).FightType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpGameEndNotify)(this)).RetInfo));
						break;
					case 9:
						num = ((num2 != (uint)(26)) ? 2 : 8);
						continue;
					case 0:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0153;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 0);
						continue;
					case 8:
						{
							((RepeatedField<PvpGameResult>)(resultList_)).AddEntriesFrom(ref input, (FieldCodec<PvpGameResult>)(_repeated_resultList_codec));
							break;
						}
						IL_0153:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
