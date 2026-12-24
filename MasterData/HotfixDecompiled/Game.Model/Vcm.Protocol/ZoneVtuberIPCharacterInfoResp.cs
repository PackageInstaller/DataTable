namespace Vcm.Protocol
{
	public sealed class ZoneVtuberIPCharacterInfoResp : IMessage<ZoneVtuberIPCharacterInfoResp>, IMessage, IEquatable<ZoneVtuberIPCharacterInfoResp>, IDeepCloneable<ZoneVtuberIPCharacterInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberIPCharacterInfoResp> _parser = new MessageParser<ZoneVtuberIPCharacterInfoResp>(() => new ZoneVtuberIPCharacterInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int IpcharacterInfoFieldNumber = 2;

		private PlayerVtuberIpCharacterInfoMsg ipcharacterInfo_;

		public const int VideoKeyInfoFieldNumber = 3;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberIPCharacterInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberIPCharacterInfoResp.Descriptor;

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
		public ZoneVtuberIPCharacterInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterInfoResp(ZoneVtuberIPCharacterInfoResp other)
		{
			int num = 1;
			ZoneVtuberIPCharacterInfoResp zoneVtuberIPCharacterInfoResp7 = default;
			ZoneVtuberIPCharacterInfoResp zoneVtuberIPCharacterInfoResp5 = default;
			object obj4 = default;
			ZoneVtuberIPCharacterInfoResp zoneVtuberIPCharacterInfoResp6 = default;
			ZoneVtuberIPCharacterInfoResp zoneVtuberIPCharacterInfoResp3 = default;
			ZoneVtuberIPCharacterInfoResp zoneVtuberIPCharacterInfoResp4 = default;
			object obj3 = default;
			ZoneVtuberIPCharacterInfoResp zoneVtuberIPCharacterInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberIPCharacterInfoResp zoneVtuberIPCharacterInfoResp8;
				object obj5;
				ZoneVtuberIPCharacterInfoResp zoneVtuberIPCharacterInfoResp2;
				object obj2;
				ZoneVtuberIPCharacterInfoResp zoneVtuberIPCharacterInfoResp9;
				object obj6;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneVtuberIPCharacterInfoResp7 = this;
						num = 5;
					}
					else
					{
						zoneVtuberIPCharacterInfoResp7 = this;
						num = 0;
					}
					break;
				case 9:
					zoneVtuberIPCharacterInfoResp5.retInfo_ = (RetInfo)obj4;
					if (other.ipcharacterInfo_ == null)
					{
						zoneVtuberIPCharacterInfoResp6 = this;
						num = 2;
					}
					else
					{
						zoneVtuberIPCharacterInfoResp6 = this;
						num = 8;
					}
					break;
				case 2:
					zoneVtuberIPCharacterInfoResp8 = zoneVtuberIPCharacterInfoResp6;
					obj5 = null;
					goto IL_010f;
				case 6:
					zoneVtuberIPCharacterInfoResp2 = zoneVtuberIPCharacterInfoResp3;
					obj2 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_0138;
				case 0:
					zoneVtuberIPCharacterInfoResp9 = zoneVtuberIPCharacterInfoResp7;
					obj6 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00e8;
				case 5:
					zoneVtuberIPCharacterInfoResp9 = zoneVtuberIPCharacterInfoResp7;
					obj6 = null;
					goto IL_00e8;
				case 8:
					zoneVtuberIPCharacterInfoResp8 = zoneVtuberIPCharacterInfoResp6;
					obj5 = ((PlayerVtuberIpCharacterInfoMsg)(other.ipcharacterInfo_)).Clone();
					goto IL_010f;
				case 7:
					zoneVtuberIPCharacterInfoResp4.ipcharacterInfo_ = (PlayerVtuberIpCharacterInfoMsg)obj3;
					if (other.videoKeyInfo_ == null)
					{
						zoneVtuberIPCharacterInfoResp3 = this;
						num = 3;
					}
					else
					{
						zoneVtuberIPCharacterInfoResp3 = this;
						num = 6;
					}
					break;
				case 3:
					zoneVtuberIPCharacterInfoResp2 = zoneVtuberIPCharacterInfoResp3;
					obj2 = null;
					goto IL_0138;
				case 4:
					{
						zoneVtuberIPCharacterInfoResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00e8:
					obj4 = obj6;
					zoneVtuberIPCharacterInfoResp5 = zoneVtuberIPCharacterInfoResp9;
					num = 9;
					break;
					IL_0138:
					obj = obj2;
					zoneVtuberIPCharacterInfoResp = zoneVtuberIPCharacterInfoResp2;
					num = 4;
					break;
					IL_010f:
					obj3 = obj5;
					zoneVtuberIPCharacterInfoResp4 = zoneVtuberIPCharacterInfoResp8;
					num = 7;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterInfoResp Clone()
		{
			return new ZoneVtuberIPCharacterInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberIPCharacterInfoResp)(this)).Equals((ZoneVtuberIPCharacterInfoResp)(other as ZoneVtuberIPCharacterInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberIPCharacterInfoResp other)
		{
			int num = ((other == null) ? 4 : 8);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 8:
					num = ((other != this) ? 6 : 9);
					break;
				case 2:
					num = ((!object.Equals(((ZoneVtuberIPCharacterInfoResp)(this)).VideoKeyInfo, ((ZoneVtuberIPCharacterInfoResp)(other)).VideoKeyInfo)) ? 5 : 7);
					break;
				case 0:
					num = ((!object.Equals(((ZoneVtuberIPCharacterInfoResp)(this)).IpcharacterInfo, ((ZoneVtuberIPCharacterInfoResp)(other)).IpcharacterInfo)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneVtuberIPCharacterInfoResp)(this)).RetInfo, ((ZoneVtuberIPCharacterInfoResp)(other)).RetInfo) ? 0 : 1);
					break;
				case 7:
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
				case 0:
					if (videoKeyInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_005f;
				case 4:
					num2 ^= ((ZoneVtuberIPCharacterInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_0067;
				case 7:
					if (ipcharacterInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_006f;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0067;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberIPCharacterInfoResp)(this)).VideoKeyInfo.GetHashCode()));
					goto IL_005f;
				case 5:
					{
						num2 ^= ((ZoneVtuberIPCharacterInfoResp)(this)).IpcharacterInfo.GetHashCode();
						goto IL_006f;
					}
					IL_0067:
					num = 7;
					continue;
					IL_005f:
					num = 6;
					continue;
					IL_006f:
					num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterInfoResp)(this)).RetInfo));
					break;
				default:
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					break;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterInfoResp)(this)).VideoKeyInfo));
					goto IL_0059;
				case 7:
					if (ipcharacterInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0092;
				case 3:
					if (videoKeyInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0059;
				case 5:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberIPCharacterInfoResp)(this)).IpcharacterInfo));
						goto IL_0092;
					}
					IL_0092:
					num = 3;
					continue;
					IL_0059:
					num = 2;
					continue;
				}
				num = 7;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterInfoResp)(this)).RetInfo))));
					goto IL_002e;
				case 1:
					if (videoKeyInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00d1;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterInfoResp)(this)).IpcharacterInfo))));
					goto IL_0065;
				case 3:
					if (ipcharacterInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0065;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberIPCharacterInfoResp)(this)).VideoKeyInfo))))));
						goto IL_00d1;
					}
					IL_002e:
					num = 3;
					continue;
					IL_0065:
					num = 1;
					continue;
					IL_00d1:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberIPCharacterInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1164_default;
			__obf_state_1164_5:
				((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterInfoResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneVtuberIPCharacterInfoResp)(other)).VideoKeyInfo));
				goto IL_014c;
			__obf_state_1164_8:
				((ZoneVtuberIPCharacterInfoResp)(this)).IpcharacterInfo = (PlayerVtuberIpCharacterInfoMsg)(new PlayerVtuberIpCharacterInfoMsg());
				goto IL_00d5;
			__obf_state_1164_3:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_1164_7;
				}
				goto IL_0089;
			__obf_state_1164_11:
				if (retInfo_ == null)
				{
					goto __obf_state_1164_2;
				}
				goto IL_00b4;
			__obf_state_1164_2:
				((ZoneVtuberIPCharacterInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00b4;
			__obf_state_1164_12:
				((PlayerVtuberIpCharacterInfoMsg)(((ZoneVtuberIPCharacterInfoResp)(this)).IpcharacterInfo)).MergeFrom((PlayerVtuberIpCharacterInfoMsg)(((ZoneVtuberIPCharacterInfoResp)(other)).IpcharacterInfo));
				goto IL_012a;
			__obf_state_1164_0:
				if (ipcharacterInfo_ == null)
				{
					goto __obf_state_1164_8;
				}
				goto IL_00d5;
			__obf_state_1164_4:
				if (other.ipcharacterInfo_ != null)
				{
					goto __obf_state_1164_0;
				}
				goto IL_012a;
			__obf_state_1164_9:
				((RetInfo)(((ZoneVtuberIPCharacterInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberIPCharacterInfoResp)(other)).RetInfo));
				goto IL_00bf;
			__obf_state_1164_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1164_11;
				}
				goto IL_00bf;
			__obf_state_1164_7:
				((ZoneVtuberIPCharacterInfoResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_0089;
			__obf_state_1164_10:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_1164_3;
				}
				goto IL_014c;
			__obf_state_1164_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_014c:
				goto __obf_state_1164_6;
			IL_0089:
				goto __obf_state_1164_5;
			IL_00bf:
				goto __obf_state_1164_4;
			IL_00d5:
				goto __obf_state_1164_12;
			IL_012a:
				goto __obf_state_1164_10;
			IL_00b4:
				goto __obf_state_1164_9;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterInfoResp)(this)).RetInfo));
						break;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterInfoResp)(this)).IpcharacterInfo));
						break;
					case 12:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 0 : 10);
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberIPCharacterInfoResp)(this)).VideoKeyInfo));
						break;
					case 8:
						((ZoneVtuberIPCharacterInfoResp)(this)).IpcharacterInfo = (PlayerVtuberIpCharacterInfoMsg)(new PlayerVtuberIpCharacterInfoMsg());
						goto IL_011a;
					case 6:
						num = ((num2 == (uint)18) ? 9 : 12);
						continue;
					case 5:
						((ZoneVtuberIPCharacterInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00bf;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneVtuberIPCharacterInfoResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_0066;
					case 9:
						if (ipcharacterInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_011a;
					case 10:
						if (videoKeyInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0066;
					default:
						num = ((num2 != (uint)(10)) ? 6 : 4);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 13;
							continue;
						}
						return;
					case 4:
						{
							if (retInfo_ == null)
							{
								num = 5;
								continue;
							}
							goto IL_00bf;
						}
						IL_011a:
						num = 7;
						continue;
						IL_0066:
						num = 1;
						continue;
						IL_00bf:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
