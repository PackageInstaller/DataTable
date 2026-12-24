namespace Vcm.Protocol
{
	public sealed class ZoneVtuberIPCharacterUnlockResp : IMessage<ZoneVtuberIPCharacterUnlockResp>, IMessage, IEquatable<ZoneVtuberIPCharacterUnlockResp>, IDeepCloneable<ZoneVtuberIPCharacterUnlockResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberIPCharacterUnlockResp> _parser = new MessageParser<ZoneVtuberIPCharacterUnlockResp>(() => new ZoneVtuberIPCharacterUnlockResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int IpcharacterInfoFieldNumber = 2;

		private PlayerVtuberIpCharacterInfoMsg ipcharacterInfo_;

		public const int PlayPlotIdFieldNumber = 3;

		private int playPlotId_;

		public const int AwardNofityFieldNumber = 4;

		private AwardNotify awardNofity_;

		public const int VideoKeyInfoFieldNumber = 5;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberIPCharacterUnlockResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberIPCharacterUnlockResp.Descriptor;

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
		public PlayerVtuberIpCharacterInfoMsg IpcharacterInfo
		{
			get
			{
				return ipcharacterInfo_;
			}
			set
			{
				ipcharacterInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PlayPlotId
		{
			get
			{
				return playPlotId_;
			}
			set
			{
				playPlotId_ = value;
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
		public VideoSecretKeyInfoMsg VideoKeyInfo
		{
			get
			{
				return videoKeyInfo_;
			}
			set
			{
				videoKeyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUnlockResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUnlockResp(ZoneVtuberIPCharacterUnlockResp other)
		{
			int num = 1;
			ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp12 = default;
			object obj8 = default;
			ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp5 = default;
			ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp7 = default;
			object obj5 = default;
			ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp8 = default;
			ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp3 = default;
			ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp10 = default;
			ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp6 = default;
			object obj4 = default;
			ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp4;
				object obj3;
				ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp2;
				object obj2;
				ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp9;
				object obj6;
				ZoneVtuberIPCharacterUnlockResp zoneVtuberIPCharacterUnlockResp11;
				object obj7;
				switch (num)
				{
				case 0:
					zoneVtuberIPCharacterUnlockResp12.ipcharacterInfo_ = (PlayerVtuberIpCharacterInfoMsg)obj8;
					playPlotId_ = other.playPlotId_;
					if (other.awardNofity_ == null)
					{
						zoneVtuberIPCharacterUnlockResp5 = this;
						num = 6;
					}
					else
					{
						zoneVtuberIPCharacterUnlockResp5 = this;
						num = 4;
					}
					break;
				case 4:
					zoneVtuberIPCharacterUnlockResp4 = zoneVtuberIPCharacterUnlockResp5;
					obj3 = ((AwardNotify)(other.awardNofity_)).Clone();
					goto IL_0189;
				case 2:
					zoneVtuberIPCharacterUnlockResp7.awardNofity_ = (AwardNotify)obj5;
					if (other.videoKeyInfo_ == null)
					{
						zoneVtuberIPCharacterUnlockResp8 = this;
						num = 5;
					}
					else
					{
						zoneVtuberIPCharacterUnlockResp8 = this;
						num = 9;
					}
					break;
				case 3:
					zoneVtuberIPCharacterUnlockResp2 = zoneVtuberIPCharacterUnlockResp3;
					obj2 = null;
					goto IL_0160;
				case 7:
					zoneVtuberIPCharacterUnlockResp9 = zoneVtuberIPCharacterUnlockResp10;
					obj6 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0139;
				case 5:
					zoneVtuberIPCharacterUnlockResp11 = zoneVtuberIPCharacterUnlockResp8;
					obj7 = null;
					goto IL_01b2;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneVtuberIPCharacterUnlockResp10 = this;
						num = 12;
					}
					else
					{
						zoneVtuberIPCharacterUnlockResp10 = this;
						num = 7;
					}
					break;
				case 9:
					zoneVtuberIPCharacterUnlockResp11 = zoneVtuberIPCharacterUnlockResp8;
					obj7 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_01b2;
				case 12:
					zoneVtuberIPCharacterUnlockResp9 = zoneVtuberIPCharacterUnlockResp10;
					obj6 = null;
					goto IL_0139;
				case 11:
					zoneVtuberIPCharacterUnlockResp6.retInfo_ = (RetInfo)obj4;
					if (other.ipcharacterInfo_ == null)
					{
						zoneVtuberIPCharacterUnlockResp3 = this;
						num = 3;
					}
					else
					{
						zoneVtuberIPCharacterUnlockResp3 = this;
						num = 10;
					}
					break;
				case 6:
					zoneVtuberIPCharacterUnlockResp4 = zoneVtuberIPCharacterUnlockResp5;
					obj3 = null;
					goto IL_0189;
				case 10:
					zoneVtuberIPCharacterUnlockResp2 = zoneVtuberIPCharacterUnlockResp3;
					obj2 = ((PlayerVtuberIpCharacterInfoMsg)(other.ipcharacterInfo_)).Clone();
					goto IL_0160;
				case 8:
					{
						zoneVtuberIPCharacterUnlockResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0189:
					obj5 = obj3;
					zoneVtuberIPCharacterUnlockResp7 = zoneVtuberIPCharacterUnlockResp4;
					num = 2;
					break;
					IL_01b2:
					obj = obj7;
					zoneVtuberIPCharacterUnlockResp = zoneVtuberIPCharacterUnlockResp11;
					num = 8;
					break;
					IL_0139:
					obj4 = obj6;
					zoneVtuberIPCharacterUnlockResp6 = zoneVtuberIPCharacterUnlockResp9;
					num = 11;
					break;
					IL_0160:
					obj8 = obj2;
					zoneVtuberIPCharacterUnlockResp12 = zoneVtuberIPCharacterUnlockResp2;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUnlockResp Clone()
		{
			return new ZoneVtuberIPCharacterUnlockResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberIPCharacterUnlockResp)(this)).Equals((ZoneVtuberIPCharacterUnlockResp)(other as ZoneVtuberIPCharacterUnlockResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberIPCharacterUnlockResp other)
		{
			int num = ((other == null) ? 11 : 8);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneVtuberIPCharacterUnlockResp)(this)).PlayPlotId != ((ZoneVtuberIPCharacterUnlockResp)(other)).PlayPlotId) ? 4 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (object.Equals(((ZoneVtuberIPCharacterUnlockResp)(this)).RetInfo, ((ZoneVtuberIPCharacterUnlockResp)(other)).RetInfo) ? 10 : 12);
					break;
				case 8:
					num = ((other != this) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneVtuberIPCharacterUnlockResp)(this)).VideoKeyInfo, ((ZoneVtuberIPCharacterUnlockResp)(other)).VideoKeyInfo) ? 9 : 7);
					break;
				case 10:
					num = (object.Equals(((ZoneVtuberIPCharacterUnlockResp)(this)).IpcharacterInfo, ((ZoneVtuberIPCharacterUnlockResp)(other)).IpcharacterInfo) ? 1 : 5);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = (object.Equals(((ZoneVtuberIPCharacterUnlockResp)(this)).AwardNofity, ((ZoneVtuberIPCharacterUnlockResp)(other)).AwardNofity) ? 6 : 13);
					break;
				case 9:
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
				case 4:
					if (((ZoneVtuberIPCharacterUnlockResp)(this)).PlayPlotId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0072;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_007a;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberIPCharacterUnlockResp)(this)).RetInfo.GetHashCode()));
					goto IL_007a;
				case 5:
					if (videoKeyInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_014e;
				case 6:
					num2 ^= ((ZoneVtuberIPCharacterUnlockResp)(this)).AwardNofity.GetHashCode();
					goto IL_010b;
				case 8:
					if (awardNofity_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_010b;
				case 1:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 7:
					if (ipcharacterInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0143;
				case 0:
					num2 ^= ((ZoneVtuberIPCharacterUnlockResp)(this)).IpcharacterInfo.GetHashCode();
					goto IL_0143;
				case 9:
					num2 ^= ((ZoneVtuberIPCharacterUnlockResp)(this)).PlayPlotId.GetHashCode();
					goto IL_0072;
				case 2:
					{
						num2 ^= ((ZoneVtuberIPCharacterUnlockResp)(this)).VideoKeyInfo.GetHashCode();
						goto IL_014e;
					}
					IL_0143:
					num = 4;
					continue;
					IL_0072:
					num = 8;
					continue;
					IL_007a:
					num = 7;
					continue;
					IL_010b:
					num = 5;
					continue;
					IL_014e:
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
						goto __obf_state_1148_default;
			__obf_state_1148_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).IpcharacterInfo));
				goto IL_00cf;
			__obf_state_1148_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1148_5:
				if (((ZoneVtuberIPCharacterUnlockResp)(this)).PlayPlotId != 0)
				{
					goto __obf_state_1148_8;
				}
				goto IL_00fa;
			__obf_state_1148_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1148_6;
				}
				goto IL_00c4;
			__obf_state_1148_10:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_1148_0;
				}
				goto IL_00a1;
			__obf_state_1148_7:
				if (ipcharacterInfo_ != null)
				{
					goto __obf_state_1148_11;
				}
				goto IL_00cf;
			__obf_state_1148_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).VideoKeyInfo));
				goto IL_00a1;
			__obf_state_1148_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1148_9;
				}
				return;
			__obf_state_1148_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).AwardNofity));
				goto IL_008b;
			__obf_state_1148_3:
				if (awardNofity_ != null)
				{
					goto __obf_state_1148_1;
				}
				goto IL_008b;
			__obf_state_1148_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberIPCharacterUnlockResp)(this)).PlayPlotId));
				goto IL_00fa;
			__obf_state_1148_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).RetInfo));
					goto IL_00c4;
				}
			IL_008b:
				goto __obf_state_1148_10;
			IL_00cf:
				goto __obf_state_1148_5;
			IL_00fa:
				goto __obf_state_1148_3;
			IL_00a1:
				goto __obf_state_1148_2;
			IL_00c4:
				goto __obf_state_1148_7;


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
					if (videoKeyInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_00f7;
				case 10:
					if (((ZoneVtuberIPCharacterUnlockResp)(this)).PlayPlotId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00bb;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).VideoKeyInfo))))));
					goto IL_00f7;
				case 8:
					if (ipcharacterInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0149;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).AwardNofity));
					goto IL_015f;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).RetInfo));
					goto IL_00c6;
				case 7:
					if (awardNofity_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_015f;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00c6;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).IpcharacterInfo))));
					goto IL_0149;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberIPCharacterUnlockResp)(this)).PlayPlotId));
					goto IL_00bb;
				case 6:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00f7:
					num = 6;
					continue;
					IL_00bb:
					num = 7;
					continue;
					IL_00c6:
					num = 8;
					continue;
					IL_015f:
					num = 0;
					continue;
					IL_0149:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberIPCharacterUnlockResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1149_default;
			__obf_state_1149_5:
				((ZoneVtuberIPCharacterUnlockResp)(this)).IpcharacterInfo = (PlayerVtuberIpCharacterInfoMsg)(new PlayerVtuberIpCharacterInfoMsg());
				goto IL_0208;
			__obf_state_1149_4:
				((ZoneVtuberIPCharacterUnlockResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_02a6;
			__obf_state_1149_7:
				((ZoneVtuberIPCharacterUnlockResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0285;
			__obf_state_1149_9:
				((ZoneVtuberIPCharacterUnlockResp)(this)).AwardNofity = (AwardNotify)(new AwardNotify());
				goto IL_01ed;
			__obf_state_1149_0:
				if (awardNofity_ == null)
				{
					goto __obf_state_1149_9;
				}
				goto IL_01ed;
			__obf_state_1149_6:
				if (ipcharacterInfo_ == null)
				{
					goto __obf_state_1149_5;
				}
				goto IL_0208;
			__obf_state_1149_8:
				((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterUnlockResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterUnlockResp)(other)).VideoKeyInfo));
				goto IL_01a7;
			__obf_state_1149_13:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_1149_4;
				}
				goto IL_02a6;
			__obf_state_1149_15:
				((ZoneVtuberIPCharacterUnlockResp)(this)).PlayPlotId = (((ZoneVtuberIPCharacterUnlockResp)(other)).PlayPlotId);
				goto IL_029b;
			__obf_state_1149_18:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_1149_13;
				}
				goto IL_01a7;
			__obf_state_1149_10:
				((RetInfo)(((ZoneVtuberIPCharacterUnlockResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberIPCharacterUnlockResp)(other)).RetInfo));
				goto IL_0290;
			__obf_state_1149_1:
				if (other.awardNofity_ != null)
				{
					goto __obf_state_1149_0;
				}
				goto IL_016c;
			__obf_state_1149_2:
				if (other.ipcharacterInfo_ != null)
				{
					goto __obf_state_1149_6;
				}
				goto IL_00a1;
			__obf_state_1149_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1149_14;
				}
				goto IL_0290;
			__obf_state_1149_14:
				if (retInfo_ == null)
				{
					goto __obf_state_1149_7;
				}
				goto IL_0285;
			__obf_state_1149_17:
				if (((ZoneVtuberIPCharacterUnlockResp)(other)).PlayPlotId != 0)
				{
					goto __obf_state_1149_15;
				}
				goto IL_029b;
			__obf_state_1149_3:
				((AwardNotify)(((ZoneVtuberIPCharacterUnlockResp)(this)).AwardNofity)).MergeFrom((AwardNotify)(((ZoneVtuberIPCharacterUnlockResp)(other)).AwardNofity));
				goto IL_016c;
			__obf_state_1149_12:
				((PlayerVtuberIpCharacterInfoMsg)(((ZoneVtuberIPCharacterUnlockResp)(this)).IpcharacterInfo)).MergeFrom((PlayerVtuberIpCharacterInfoMsg)(((ZoneVtuberIPCharacterUnlockResp)(other)).IpcharacterInfo));
				goto IL_00a1;
			__obf_state_1149_16:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0208:
				goto __obf_state_1149_12;
			IL_01ed:
				goto __obf_state_1149_3;
			IL_00a1:
				goto __obf_state_1149_17;
			IL_0285:
				goto __obf_state_1149_10;
			IL_016c:
				goto __obf_state_1149_18;
			IL_0290:
				goto __obf_state_1149_2;
			IL_029b:
				goto __obf_state_1149_1;
			IL_02a6:
				goto __obf_state_1149_8;
			IL_01a7:
				goto __obf_state_1149_16;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 <= (uint)18) ? 1 : 5);
						continue;
					case 11:
						if (videoKeyInfo_ == null)
						{
							num = 16;
							continue;
						}
						goto IL_026e;
					case 17:
						((ZoneVtuberIPCharacterUnlockResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0239;
					case 6:
						if (num2 == (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 11;
							continue;
						}
						goto IL_00b0;
					case 10:
						if (ipcharacterInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0218;
					case 14:
						num = ((num2 != (uint)34) ? 6 : 3);
						continue;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).IpcharacterInfo));
						break;
					case 2:
						((ZoneVtuberIPCharacterUnlockResp)(this)).AwardNofity = (AwardNotify)(new AwardNotify());
						goto IL_010e;
					case 0:
						if (retInfo_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_0239;
					case 4:
						((ZoneVtuberIPCharacterUnlockResp)(this)).PlayPlotId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).AwardNofity));
						break;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).RetInfo));
						break;
					case 7:
						((ZoneVtuberIPCharacterUnlockResp)(this)).IpcharacterInfo = (PlayerVtuberIpCharacterInfoMsg)(new PlayerVtuberIpCharacterInfoMsg());
						goto IL_0218;
					case 5:
						num = ((num2 != (uint)(24)) ? 14 : 4);
						continue;
					case 16:
						((ZoneVtuberIPCharacterUnlockResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_026e;
					case 3:
						if (awardNofity_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_010e;
					case 20:
						if (num2 != (uint)18)
						{
							goto IL_00b0;
						}
						num = 10;
						continue;
					case 1:
						num = ((num2 != (uint)(10)) ? 20 : 0);
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 19:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterUnlockResp)(this)).VideoKeyInfo));
							break;
						}
						IL_0218:
						num = 12;
						continue;
						IL_00b0:
						num = 13;
						continue;
						IL_026e:
						num = 19;
						continue;
						IL_010e:
						num = 18;
						continue;
						IL_0239:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}
