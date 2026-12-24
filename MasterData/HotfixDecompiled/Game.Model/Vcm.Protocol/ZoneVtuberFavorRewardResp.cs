namespace Vcm.Protocol
{
	public sealed class ZoneVtuberFavorRewardResp : IMessage<ZoneVtuberFavorRewardResp>, IMessage, IEquatable<ZoneVtuberFavorRewardResp>, IDeepCloneable<ZoneVtuberFavorRewardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberFavorRewardResp> _parser = new MessageParser<ZoneVtuberFavorRewardResp>(() => new ZoneVtuberFavorRewardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int VtuberIpIdFieldNumber = 2;

		private int vtuberIpId_;

		public const int AwardNofityFieldNumber = 3;

		private AwardNotify awardNofity_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberFavorRewardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[ExprUtility.Add((-225272162), (225272183))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberFavorRewardResp.Descriptor;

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
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AwardNotify AwardNofity
		{
			get
			{
				return awardNofity_;
			}
			set
			{
				awardNofity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberFavorRewardResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberFavorRewardResp(ZoneVtuberFavorRewardResp other)
		{
			int num = 5;
			ZoneVtuberFavorRewardResp zoneVtuberFavorRewardResp3 = default;
			object obj2 = default;
			ZoneVtuberFavorRewardResp zoneVtuberFavorRewardResp5 = default;
			ZoneVtuberFavorRewardResp zoneVtuberFavorRewardResp2 = default;
			ZoneVtuberFavorRewardResp zoneVtuberFavorRewardResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberFavorRewardResp zoneVtuberFavorRewardResp4;
				object obj3;
				ZoneVtuberFavorRewardResp zoneVtuberFavorRewardResp6;
				object obj4;
				switch (num)
				{
				case 2:
					zoneVtuberFavorRewardResp3.retInfo_ = (RetInfo)obj2;
					vtuberIpId_ = other.vtuberIpId_;
					if (other.awardNofity_ == null)
					{
						zoneVtuberFavorRewardResp5 = this;
						num = 6;
					}
					else
					{
						zoneVtuberFavorRewardResp5 = this;
						num = 0;
					}
					break;
				case 1:
					zoneVtuberFavorRewardResp4 = zoneVtuberFavorRewardResp2;
					obj3 = null;
					goto IL_00a9;
				case 4:
					zoneVtuberFavorRewardResp4 = zoneVtuberFavorRewardResp2;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a9;
				case 6:
					zoneVtuberFavorRewardResp6 = zoneVtuberFavorRewardResp5;
					obj4 = null;
					goto IL_00d0;
				case 0:
					zoneVtuberFavorRewardResp6 = zoneVtuberFavorRewardResp5;
					obj4 = ((AwardNotify)(other.awardNofity_)).Clone();
					goto IL_00d0;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneVtuberFavorRewardResp2 = this;
						num = 1;
					}
					else
					{
						zoneVtuberFavorRewardResp2 = this;
						num = 4;
					}
					break;
				case 3:
					{
						zoneVtuberFavorRewardResp.awardNofity_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a9:
					obj2 = obj3;
					zoneVtuberFavorRewardResp3 = zoneVtuberFavorRewardResp4;
					num = 2;
					break;
					IL_00d0:
					obj = obj4;
					zoneVtuberFavorRewardResp = zoneVtuberFavorRewardResp6;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberFavorRewardResp Clone()
		{
			return new ZoneVtuberFavorRewardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberFavorRewardResp)(this)).Equals((ZoneVtuberFavorRewardResp)(other as ZoneVtuberFavorRewardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberFavorRewardResp other)
		{
			int num = ((other == null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = (object.Equals(((ZoneVtuberFavorRewardResp)(this)).RetInfo, ((ZoneVtuberFavorRewardResp)(other)).RetInfo) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneVtuberFavorRewardResp)(this)).VtuberIpId == ((ZoneVtuberFavorRewardResp)(other)).VtuberIpId) ? 1 : 8);
					break;
				case 1:
					num = (object.Equals(((ZoneVtuberFavorRewardResp)(this)).AwardNofity, ((ZoneVtuberFavorRewardResp)(other)).AwardNofity) ? 7 : 4);
					break;
				case 6:
					num = ((other == this) ? 5 : 9);
					break;
				case 4:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (awardNofity_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_003e;
				case 0:
					if (((ZoneVtuberFavorRewardResp)(this)).VtuberIpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0058;
				case 3:
					num2 ^= ((ZoneVtuberFavorRewardResp)(this)).RetInfo.GetHashCode();
					goto IL_00ee;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00ee;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberFavorRewardResp)(this)).AwardNofity.GetHashCode()));
					goto IL_003e;
				case 1:
					num2 ^= ((ZoneVtuberFavorRewardResp)(this)).VtuberIpId.GetHashCode();
					goto IL_0058;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_0058:
					num = 5;
					continue;
					IL_00ee:
					num = 0;
					continue;
					IL_003e:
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
						goto __obf_state_1177_default;
			__obf_state_1177_5:
				if (awardNofity_ != null)
				{
					goto __obf_state_1177_7;
				}
				goto IL_0040;
			__obf_state_1177_1:
				if (((ZoneVtuberFavorRewardResp)(this)).VtuberIpId != 0)
				{
					goto __obf_state_1177_2;
				}
				goto IL_0062;
			__obf_state_1177_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberFavorRewardResp)(this)).AwardNofity));
				goto IL_0040;
			__obf_state_1177_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1177_3;
				}
				goto IL_00e7;
			__obf_state_1177_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberFavorRewardResp)(this)).RetInfo));
				goto IL_00e7;
			__obf_state_1177_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberFavorRewardResp)(this)).VtuberIpId));
				goto IL_0062;
			__obf_state_1177_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1177_4;
				}
				return;
			__obf_state_1177_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0062:
				goto __obf_state_1177_5;
			IL_00e7:
				goto __obf_state_1177_1;
			IL_0040:
				goto __obf_state_1177_0;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					if (((ZoneVtuberFavorRewardResp)(this)).VtuberIpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ad;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00b8;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberFavorRewardResp)(this)).RetInfo))));
					goto IL_00b8;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberFavorRewardResp)(this)).AwardNofity))));
					goto IL_00a2;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberFavorRewardResp)(this)).VtuberIpId));
					goto IL_00ad;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					{
						if (awardNofity_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_00a2;
					}
					IL_00a2:
					num = 3;
					continue;
					IL_00ad:
					num = 4;
					continue;
					IL_00b8:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberFavorRewardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1178_default;
			__obf_state_1178_7:
				if (retInfo_ == null)
				{
					goto __obf_state_1178_2;
				}
				goto IL_0111;
			__obf_state_1178_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1178_7;
				}
				goto IL_00f4;
			__obf_state_1178_9:
				if (awardNofity_ == null)
				{
					goto __obf_state_1178_0;
				}
				goto IL_0127;
			__obf_state_1178_2:
				((ZoneVtuberFavorRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0111;
			__obf_state_1178_10:
				if (other.awardNofity_ != null)
				{
					goto __obf_state_1178_9;
				}
				goto IL_0132;
			__obf_state_1178_3:
				((ZoneVtuberFavorRewardResp)(this)).VtuberIpId = (((ZoneVtuberFavorRewardResp)(other)).VtuberIpId);
				goto IL_0086;
			__obf_state_1178_8:
				((RetInfo)(((ZoneVtuberFavorRewardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberFavorRewardResp)(other)).RetInfo));
				goto IL_00f4;
			__obf_state_1178_5:
				if (((ZoneVtuberFavorRewardResp)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1178_3;
				}
				goto IL_0086;
			__obf_state_1178_6:
				((AwardNotify)(((ZoneVtuberFavorRewardResp)(this)).AwardNofity)).MergeFrom((AwardNotify)(((ZoneVtuberFavorRewardResp)(other)).AwardNofity));
				goto IL_0132;
			__obf_state_1178_0:
				((ZoneVtuberFavorRewardResp)(this)).AwardNofity = (AwardNotify)(new AwardNotify());
				goto IL_0127;
			__obf_state_1178_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0111:
				goto __obf_state_1178_8;
			IL_0086:
				goto __obf_state_1178_10;
			IL_00f4:
				goto __obf_state_1178_5;
			IL_0132:
				goto __obf_state_1178_1;
			IL_0127:
				goto __obf_state_1178_6;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberFavorRewardResp)(this)).AwardNofity));
						break;
					case 0:
						((ZoneVtuberFavorRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0072;
					case 10:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0072;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberFavorRewardResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 10 : 7);
						continue;
					case 7:
						num = ((num2 == (uint)16) ? 5 : 4);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 3 : 2);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 3:
						if (awardNofity_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0159;
					case 5:
						((ZoneVtuberFavorRewardResp)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						{
							((ZoneVtuberFavorRewardResp)(this)).AwardNofity = (AwardNotify)(new AwardNotify());
							goto IL_0159;
						}
						IL_0159:
						num = 6;
						continue;
						IL_0072:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
