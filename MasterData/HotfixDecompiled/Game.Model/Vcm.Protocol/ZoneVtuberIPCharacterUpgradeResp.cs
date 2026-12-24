namespace Vcm.Protocol
{
	public sealed class ZoneVtuberIPCharacterUpgradeResp : IMessage<ZoneVtuberIPCharacterUpgradeResp>, IMessage, IEquatable<ZoneVtuberIPCharacterUpgradeResp>, IDeepCloneable<ZoneVtuberIPCharacterUpgradeResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberIPCharacterUpgradeResp> _parser = new MessageParser<ZoneVtuberIPCharacterUpgradeResp>(() => new ZoneVtuberIPCharacterUpgradeResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int UpgradeInfoFieldNumber = 2;

		private ZoneVtuberIPCharacterUpgradeInfo upgradeInfo_;

		public const int AwardNofityFieldNumber = 3;

		private AwardNotify awardNofity_;

		public const int VideoKeyInfoFieldNumber = 4;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberIPCharacterUpgradeResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberIPCharacterUpgradeResp.Descriptor;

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
		public ZoneVtuberIPCharacterUpgradeInfo UpgradeInfo
		{
			get
			{
				return upgradeInfo_;
			}
			set
			{
				upgradeInfo_ = value;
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
		public ZoneVtuberIPCharacterUpgradeResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUpgradeResp(ZoneVtuberIPCharacterUpgradeResp other)
		{
			int num = 7;
			ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp9 = default;
			ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp12 = default;
			ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp5 = default;
			ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp6 = default;
			object obj4 = default;
			ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp10 = default;
			object obj7 = default;
			ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp7 = default;
			object obj5 = default;
			ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp3 = default;
			ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp8;
				object obj6;
				ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp11;
				object obj8;
				ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp4;
				object obj3;
				ZoneVtuberIPCharacterUpgradeResp zoneVtuberIPCharacterUpgradeResp2;
				object obj2;
				switch (num)
				{
				case 8:
					zoneVtuberIPCharacterUpgradeResp8 = zoneVtuberIPCharacterUpgradeResp9;
					obj6 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_01a9;
				case 6:
					zoneVtuberIPCharacterUpgradeResp11 = zoneVtuberIPCharacterUpgradeResp12;
					obj8 = null;
					goto IL_0180;
				case 5:
					zoneVtuberIPCharacterUpgradeResp11 = zoneVtuberIPCharacterUpgradeResp12;
					obj8 = ((AwardNotify)(other.awardNofity_)).Clone();
					goto IL_0180;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneVtuberIPCharacterUpgradeResp5 = this;
						num = 9;
					}
					else
					{
						zoneVtuberIPCharacterUpgradeResp5 = this;
						num = 2;
					}
					break;
				case 1:
					zoneVtuberIPCharacterUpgradeResp6.upgradeInfo_ = (ZoneVtuberIPCharacterUpgradeInfo)obj4;
					if (other.awardNofity_ == null)
					{
						zoneVtuberIPCharacterUpgradeResp12 = this;
						num = 6;
					}
					else
					{
						zoneVtuberIPCharacterUpgradeResp12 = this;
						num = 5;
					}
					break;
				case 11:
					zoneVtuberIPCharacterUpgradeResp10.awardNofity_ = (AwardNotify)obj7;
					if (other.videoKeyInfo_ == null)
					{
						zoneVtuberIPCharacterUpgradeResp9 = this;
						num = 0;
					}
					else
					{
						zoneVtuberIPCharacterUpgradeResp9 = this;
						num = 8;
					}
					break;
				case 0:
					zoneVtuberIPCharacterUpgradeResp8 = zoneVtuberIPCharacterUpgradeResp9;
					obj6 = null;
					goto IL_01a9;
				case 2:
					zoneVtuberIPCharacterUpgradeResp4 = zoneVtuberIPCharacterUpgradeResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0130;
				case 3:
					zoneVtuberIPCharacterUpgradeResp7.retInfo_ = (RetInfo)obj5;
					if (other.upgradeInfo_ == null)
					{
						zoneVtuberIPCharacterUpgradeResp3 = this;
						num = 12;
					}
					else
					{
						zoneVtuberIPCharacterUpgradeResp3 = this;
						num = 4;
					}
					break;
				case 12:
					zoneVtuberIPCharacterUpgradeResp2 = zoneVtuberIPCharacterUpgradeResp3;
					obj2 = null;
					goto IL_0157;
				case 9:
					zoneVtuberIPCharacterUpgradeResp4 = zoneVtuberIPCharacterUpgradeResp5;
					obj3 = null;
					goto IL_0130;
				case 4:
					zoneVtuberIPCharacterUpgradeResp2 = zoneVtuberIPCharacterUpgradeResp3;
					obj2 = ((ZoneVtuberIPCharacterUpgradeInfo)(other.upgradeInfo_)).Clone();
					goto IL_0157;
				case 10:
					{
						zoneVtuberIPCharacterUpgradeResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0157:
					obj4 = obj2;
					zoneVtuberIPCharacterUpgradeResp6 = zoneVtuberIPCharacterUpgradeResp2;
					num = 1;
					break;
					IL_0130:
					obj5 = obj3;
					zoneVtuberIPCharacterUpgradeResp7 = zoneVtuberIPCharacterUpgradeResp4;
					num = 3;
					break;
					IL_01a9:
					obj = obj6;
					zoneVtuberIPCharacterUpgradeResp = zoneVtuberIPCharacterUpgradeResp8;
					num = 10;
					break;
					IL_0180:
					obj7 = obj8;
					zoneVtuberIPCharacterUpgradeResp10 = zoneVtuberIPCharacterUpgradeResp11;
					num = 11;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUpgradeResp Clone()
		{
			return new ZoneVtuberIPCharacterUpgradeResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberIPCharacterUpgradeResp)(this)).Equals((ZoneVtuberIPCharacterUpgradeResp)(other as ZoneVtuberIPCharacterUpgradeResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberIPCharacterUpgradeResp other)
		{
			int num = ((other == null) ? 8 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 6 : 3);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((ZoneVtuberIPCharacterUpgradeResp)(this)).RetInfo, ((ZoneVtuberIPCharacterUpgradeResp)(other)).RetInfo)) ? 7 : 9);
					break;
				case 11:
					num = ((!object.Equals(((ZoneVtuberIPCharacterUpgradeResp)(this)).VideoKeyInfo, ((ZoneVtuberIPCharacterUpgradeResp)(other)).VideoKeyInfo)) ? 5 : 2);
					break;
				case 4:
					num = ((!object.Equals(((ZoneVtuberIPCharacterUpgradeResp)(this)).AwardNofity, ((ZoneVtuberIPCharacterUpgradeResp)(other)).AwardNofity)) ? 1 : 11);
					break;
				case 9:
					num = (object.Equals(((ZoneVtuberIPCharacterUpgradeResp)(this)).UpgradeInfo, ((ZoneVtuberIPCharacterUpgradeResp)(other)).UpgradeInfo) ? 4 : 10);
					break;
				case 6:
					return (byte)(1) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0036;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberIPCharacterUpgradeResp)(this)).UpgradeInfo.GetHashCode()));
					goto IL_00a6;
				case 6:
					num2 ^= ((ZoneVtuberIPCharacterUpgradeResp)(this)).VideoKeyInfo.GetHashCode();
					goto IL_013b;
				case 7:
					if (awardNofity_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 9:
					if (upgradeInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00a6;
				case 3:
					num2 ^= ((ZoneVtuberIPCharacterUpgradeResp)(this)).RetInfo.GetHashCode();
					goto IL_0036;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (videoKeyInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_013b;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneVtuberIPCharacterUpgradeResp)(this)).AwardNofity.GetHashCode()));
						goto IL_003e;
					}
					IL_00a6:
					num = 7;
					continue;
					IL_0036:
					num = 9;
					continue;
					IL_003e:
					num = 2;
					continue;
					IL_013b:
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
						goto __obf_state_1154_default;
			__obf_state_1154_0:
				if (upgradeInfo_ != null)
				{
					goto __obf_state_1154_5;
				}
				goto IL_005b;
			__obf_state_1154_2:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_1154_3;
				}
				goto IL_008d;
			__obf_state_1154_9:
				if (awardNofity_ != null)
				{
					goto __obf_state_1154_6;
				}
				goto IL_0070;
			__obf_state_1154_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).AwardNofity));
				goto IL_0070;
			__obf_state_1154_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1154_4;
				}
				goto IL_0053;
			__obf_state_1154_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).RetInfo));
				goto IL_0053;
			__obf_state_1154_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1154_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).UpgradeInfo));
				goto IL_005b;
			__obf_state_1154_8:
				if (_unknownFields != null)
				{
					goto __obf_state_1154_7;
				}
				return;
			__obf_state_1154_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).VideoKeyInfo));
					goto IL_008d;
				}
			IL_005b:
				goto __obf_state_1154_9;
			IL_008d:
				goto __obf_state_1154_8;
			IL_0053:
				goto __obf_state_1154_0;
			IL_0070:
				goto __obf_state_1154_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_00cf;
				case 9:
					if (upgradeInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00b9;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).RetInfo))))));
					goto IL_00cf;
				case 0:
					if (awardNofity_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00c4;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).AwardNofity))));
					goto IL_00c4;
				case 2:
					if (videoKeyInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0079;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).VideoKeyInfo));
					goto IL_0079;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).UpgradeInfo));
					goto IL_00b9;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00cf:
					num = 9;
					continue;
					IL_0079:
					num = 5;
					continue;
					IL_00b9:
					num = 0;
					continue;
					IL_00c4:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberIPCharacterUpgradeResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1155_default;
			__obf_state_1155_6:
				((AwardNotify)(((ZoneVtuberIPCharacterUpgradeResp)(this)).AwardNofity)).MergeFrom((AwardNotify)(((ZoneVtuberIPCharacterUpgradeResp)(other)).AwardNofity));
				goto IL_00d9;
			__obf_state_1155_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1155_7;
				}
				goto IL_01f2;
			__obf_state_1155_4:
				if (other.upgradeInfo_ != null)
				{
					goto __obf_state_1155_10;
				}
				goto IL_0116;
			__obf_state_1155_15:
				((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterUpgradeResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterUpgradeResp)(other)).VideoKeyInfo));
				goto IL_00ce;
			__obf_state_1155_12:
				if (other.awardNofity_ != null)
				{
					goto __obf_state_1155_16;
				}
				goto IL_00d9;
			__obf_state_1155_9:
				((ZoneVtuberIPCharacterUpgradeResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_0195;
			__obf_state_1155_13:
				((ZoneVtuberIPCharacterUpgradeResp)(this)).AwardNofity = (AwardNotify)(new AwardNotify());
				goto IL_013d;
			__obf_state_1155_10:
				if (upgradeInfo_ == null)
				{
					goto __obf_state_1155_1;
				}
				goto IL_00e4;
			__obf_state_1155_7:
				if (retInfo_ == null)
				{
					goto __obf_state_1155_0;
				}
				goto IL_020d;
			__obf_state_1155_16:
				if (awardNofity_ == null)
				{
					goto __obf_state_1155_13;
				}
				goto IL_013d;
			__obf_state_1155_0:
				((ZoneVtuberIPCharacterUpgradeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_020d;
			__obf_state_1155_2:
				((RetInfo)(((ZoneVtuberIPCharacterUpgradeResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberIPCharacterUpgradeResp)(other)).RetInfo));
				goto IL_01f2;
			__obf_state_1155_14:
				((ZoneVtuberIPCharacterUpgradeInfo)(((ZoneVtuberIPCharacterUpgradeResp)(this)).UpgradeInfo)).MergeFrom((ZoneVtuberIPCharacterUpgradeInfo)(((ZoneVtuberIPCharacterUpgradeResp)(other)).UpgradeInfo));
				goto IL_0116;
			__obf_state_1155_5:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_1155_11;
				}
				goto IL_00ce;
			__obf_state_1155_11:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_1155_9;
				}
				goto IL_0195;
			__obf_state_1155_1:
				((ZoneVtuberIPCharacterUpgradeResp)(this)).UpgradeInfo = (ZoneVtuberIPCharacterUpgradeInfo)(new ZoneVtuberIPCharacterUpgradeInfo());
				goto IL_00e4;
			__obf_state_1155_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0116:
				goto __obf_state_1155_12;
			IL_020d:
				goto __obf_state_1155_2;
			IL_00d9:
				goto __obf_state_1155_5;
			IL_00e4:
				goto __obf_state_1155_14;
			IL_013d:
				goto __obf_state_1155_6;
			IL_0195:
				goto __obf_state_1155_15;
			IL_01f2:
				goto __obf_state_1155_4;
			IL_00ce:
				goto __obf_state_1155_3;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 15 : 0);
						continue;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if (num2 != (uint)18)
						{
							goto IL_0237;
						}
						num = 10;
						continue;
					case 6:
						((ZoneVtuberIPCharacterUpgradeResp)(this)).UpgradeInfo = (ZoneVtuberIPCharacterUpgradeInfo)(new ZoneVtuberIPCharacterUpgradeInfo());
						goto IL_028b;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).AwardNofity));
						break;
					case 14:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 17);
						continue;
					case 15:
						if (num2 != (uint)34)
						{
							goto IL_0237;
						}
						num = 8;
						continue;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).UpgradeInfo));
						break;
					case 10:
						if (upgradeInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_028b;
					default:
						num = ((num2 > (uint)18) ? 2 : 14);
						continue;
					case 1:
						((ZoneVtuberIPCharacterUpgradeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00fd;
					case 8:
						if (videoKeyInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00a7;
					case 9:
						((ZoneVtuberIPCharacterUpgradeResp)(this)).AwardNofity = (AwardNotify)(new AwardNotify());
						goto IL_0113;
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 4:
						((ZoneVtuberIPCharacterUpgradeResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_00a7;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).RetInfo));
						break;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterUpgradeResp)(this)).VideoKeyInfo));
						break;
					case 17:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00fd;
					case 0:
						{
							if (awardNofity_ == null)
							{
								num = 9;
								continue;
							}
							goto IL_0113;
						}
						IL_0113:
						num = 18;
						continue;
						IL_00a7:
						num = 11;
						continue;
						IL_00fd:
						num = 5;
						continue;
						IL_028b:
						num = 16;
						continue;
						IL_0237:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
