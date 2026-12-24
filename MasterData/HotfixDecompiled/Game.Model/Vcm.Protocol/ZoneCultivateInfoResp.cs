namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInfoResp : IMessage<ZoneCultivateInfoResp>, IMessage, IEquatable<ZoneCultivateInfoResp>, IDeepCloneable<ZoneCultivateInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInfoResp> _parser = new MessageParser<ZoneCultivateInfoResp>(() => new ZoneCultivateInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneCultivateInfo info_;

		public const int VideoKeyInfoFieldNumber = 3;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[43];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInfoResp.Descriptor;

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
		public ZoneCultivateInfo Info
		{
			get
			{
				return info_;
			}
			set
			{
				info_ = value;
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
		public ZoneCultivateInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfoResp(ZoneCultivateInfoResp other)
		{
			int num = 5;
			ZoneCultivateInfoResp zoneCultivateInfoResp7 = default;
			ZoneCultivateInfoResp zoneCultivateInfoResp5 = default;
			ZoneCultivateInfoResp zoneCultivateInfoResp3 = default;
			ZoneCultivateInfoResp zoneCultivateInfoResp9 = default;
			object obj6 = default;
			ZoneCultivateInfoResp zoneCultivateInfoResp4 = default;
			object obj3 = default;
			ZoneCultivateInfoResp zoneCultivateInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateInfoResp zoneCultivateInfoResp6;
				object obj4;
				ZoneCultivateInfoResp zoneCultivateInfoResp8;
				object obj5;
				ZoneCultivateInfoResp zoneCultivateInfoResp2;
				object obj2;
				switch (num)
				{
				case 4:
					zoneCultivateInfoResp6 = zoneCultivateInfoResp7;
					obj4 = null;
					goto IL_010c;
				case 3:
					zoneCultivateInfoResp8 = zoneCultivateInfoResp5;
					obj5 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_0135;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateInfoResp3 = this;
						num = 7;
					}
					else
					{
						zoneCultivateInfoResp3 = this;
						num = 9;
					}
					break;
				case 7:
					zoneCultivateInfoResp2 = zoneCultivateInfoResp3;
					obj2 = null;
					goto IL_00e5;
				case 0:
					zoneCultivateInfoResp9.retInfo_ = (RetInfo)obj6;
					if (other.info_ == null)
					{
						zoneCultivateInfoResp7 = this;
						num = 4;
					}
					else
					{
						zoneCultivateInfoResp7 = this;
						num = 2;
					}
					break;
				case 2:
					zoneCultivateInfoResp6 = zoneCultivateInfoResp7;
					obj4 = ((ZoneCultivateInfo)(other.info_)).Clone();
					goto IL_010c;
				case 6:
					zoneCultivateInfoResp8 = zoneCultivateInfoResp5;
					obj5 = null;
					goto IL_0135;
				case 1:
					zoneCultivateInfoResp4.info_ = (ZoneCultivateInfo)obj3;
					if (other.videoKeyInfo_ == null)
					{
						zoneCultivateInfoResp5 = this;
						num = 6;
					}
					else
					{
						zoneCultivateInfoResp5 = this;
						num = 3;
					}
					break;
				case 9:
					zoneCultivateInfoResp2 = zoneCultivateInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00e5;
				case 8:
					{
						zoneCultivateInfoResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_010c:
					obj3 = obj4;
					zoneCultivateInfoResp4 = zoneCultivateInfoResp6;
					num = 1;
					break;
					IL_0135:
					obj = obj5;
					zoneCultivateInfoResp = zoneCultivateInfoResp8;
					num = 8;
					break;
					IL_00e5:
					obj6 = obj2;
					zoneCultivateInfoResp9 = zoneCultivateInfoResp2;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfoResp Clone()
		{
			return new ZoneCultivateInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInfoResp)(this)).Equals((ZoneCultivateInfoResp)(other as ZoneCultivateInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInfoResp other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 7:
					num = ((!object.Equals(((ZoneCultivateInfoResp)(this)).VideoKeyInfo, ((ZoneCultivateInfoResp)(other)).VideoKeyInfo)) ? 8 : 1);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((other == this) ? 6 : 9);
					break;
				case 3:
					num = (object.Equals(((ZoneCultivateInfoResp)(this)).Info, ((ZoneCultivateInfoResp)(other)).Info) ? 7 : 5);
					break;
				case 9:
					num = (object.Equals(((ZoneCultivateInfoResp)(this)).RetInfo, ((ZoneCultivateInfoResp)(other)).RetInfo) ? 3 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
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
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (info_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0094;
				case 5:
					if (videoKeyInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00bf;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfoResp)(this)).RetInfo.GetHashCode()));
					goto IL_011c;
				case 3:
					num2 ^= ((ZoneCultivateInfoResp)(this)).VideoKeyInfo.GetHashCode();
					goto IL_00bf;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_011c;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfoResp)(this)).Info.GetHashCode()));
					goto IL_0094;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_011c:
					num = 6;
					continue;
					IL_0094:
					num = 5;
					continue;
					IL_00bf:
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
						goto __obf_state_678_default;
			__obf_state_678_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfoResp)(this)).Info));
				goto IL_00b8;
			__obf_state_678_4:
				if (_unknownFields != null)
				{
					goto __obf_state_678_7;
				}
				return;
			__obf_state_678_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfoResp)(this)).RetInfo));
				goto IL_0149;
			__obf_state_678_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfoResp)(this)).VideoKeyInfo));
				goto IL_00ad;
			__obf_state_678_6:
				if (info_ != null)
				{
					goto __obf_state_678_3;
				}
				goto IL_00b8;
			__obf_state_678_default:
				if (retInfo_ != null)
				{
					goto __obf_state_678_2;
				}
				goto IL_0149;
			__obf_state_678_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_678_5:
				{
					if (videoKeyInfo_ != null)
					{
						goto __obf_state_678_1;
					}
					goto IL_00ad;
				}
			IL_00b8:
				goto __obf_state_678_5;
			IL_00ad:
				goto __obf_state_678_4;
			IL_0149:
				goto __obf_state_678_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0124;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfoResp)(this)).Info));
					goto IL_0139;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfoResp)(this)).RetInfo));
					goto IL_0124;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (videoKeyInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00b1;
				case 0:
					if (info_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0139;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfoResp)(this)).VideoKeyInfo));
					goto IL_00b1;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0139:
					num = 6;
					continue;
					IL_0124:
					num = 0;
					continue;
					IL_00b1:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_679_default;
			__obf_state_679_6:
				((ZoneCultivateInfoResp)(this)).Info = (ZoneCultivateInfo)(new ZoneCultivateInfo());
				goto IL_017e;
			__obf_state_679_10:
				if (other.info_ != null)
				{
					goto __obf_state_679_2;
				}
				goto IL_0189;
			__obf_state_679_0:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_679_5;
				}
				goto IL_005f;
			__obf_state_679_11:
				((ZoneCultivateInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0116;
			__obf_state_679_8:
				((VideoSecretKeyInfoMsg)(((ZoneCultivateInfoResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneCultivateInfoResp)(other)).VideoKeyInfo));
				goto IL_005f;
			__obf_state_679_4:
				((RetInfo)(((ZoneCultivateInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateInfoResp)(other)).RetInfo));
				goto IL_0100;
			__obf_state_679_1:
				((ZoneCultivateInfo)(((ZoneCultivateInfoResp)(this)).Info)).MergeFrom((ZoneCultivateInfo)(((ZoneCultivateInfoResp)(other)).Info));
				goto IL_0189;
			__obf_state_679_12:
				if (retInfo_ == null)
				{
					goto __obf_state_679_11;
				}
				goto IL_0116;
			__obf_state_679_5:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_679_9;
				}
				goto IL_010b;
			__obf_state_679_2:
				if (info_ == null)
				{
					goto __obf_state_679_6;
				}
				goto IL_017e;
			__obf_state_679_9:
				((ZoneCultivateInfoResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_010b;
			__obf_state_679_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_679_12;
				}
				goto IL_0100;
			__obf_state_679_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005f:
				goto __obf_state_679_7;
			IL_017e:
				goto __obf_state_679_1;
			IL_010b:
				goto __obf_state_679_8;
			IL_0189:
				goto __obf_state_679_0;
			IL_0100:
				goto __obf_state_679_10;
			IL_0116:
				goto __obf_state_679_4;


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
						((ZoneCultivateInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0178;
					case 12:
						num = ((num2 == (uint)(26)) ? 4 : 8);
						continue;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfoResp)(this)).Info));
						break;
					case 13:
						((ZoneCultivateInfoResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_00e4;
					case 1:
						num = ((num2 != (uint)18) ? 12 : 10);
						continue;
					case 2:
						((ZoneCultivateInfoResp)(this)).Info = (ZoneCultivateInfo)(new ZoneCultivateInfo());
						goto IL_00ce;
					case 10:
						if (info_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00ce;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (videoKeyInfo_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_00e4;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 7);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfoResp)(this)).VideoKeyInfo));
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfoResp)(this)).RetInfo));
						break;
					case 7:
						{
							if (retInfo_ == null)
							{
								num = 3;
								continue;
							}
							goto IL_0178;
						}
						IL_0178:
						num = 0;
						continue;
						IL_00e4:
						num = 5;
						continue;
						IL_00ce:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
