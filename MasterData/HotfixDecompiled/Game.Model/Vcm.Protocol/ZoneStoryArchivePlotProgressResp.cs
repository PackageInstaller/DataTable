namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchivePlotProgressResp : IMessage<ZoneStoryArchivePlotProgressResp>, IMessage, IEquatable<ZoneStoryArchivePlotProgressResp>, IDeepCloneable<ZoneStoryArchivePlotProgressResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchivePlotProgressResp> _parser = new MessageParser<ZoneStoryArchivePlotProgressResp>(() => new ZoneStoryArchivePlotProgressResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneStoryArchiveModuleInfo info_;

		public const int VideoKeyInfoFieldNumber = 3;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchivePlotProgressResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchivePlotProgressResp.Descriptor;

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
		public ZoneStoryArchiveModuleInfo Info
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
		public ZoneStoryArchivePlotProgressResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchivePlotProgressResp(ZoneStoryArchivePlotProgressResp other)
		{
			int num = 8;
			ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp6 = default;
			ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp8 = default;
			object obj5 = default;
			ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp3 = default;
			ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp5 = default;
			ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp7 = default;
			object obj4 = default;
			ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp = default;
			object obj = default;
			while (true)
			{
				ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp9;
				object obj6;
				ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp2;
				object obj2;
				ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp4;
				object obj3;
				switch (num)
				{
				case 9:
					zoneStoryArchivePlotProgressResp9 = zoneStoryArchivePlotProgressResp6;
					obj6 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00e5;
				case 4:
					zoneStoryArchivePlotProgressResp8.retInfo_ = (RetInfo)obj5;
					if (other.info_ == null)
					{
						zoneStoryArchivePlotProgressResp3 = this;
						num = 0;
					}
					else
					{
						zoneStoryArchivePlotProgressResp3 = this;
						num = 3;
					}
					break;
				case 3:
					zoneStoryArchivePlotProgressResp2 = zoneStoryArchivePlotProgressResp3;
					obj2 = ((ZoneStoryArchiveModuleInfo)(other.info_)).Clone();
					goto IL_010c;
				case 5:
					zoneStoryArchivePlotProgressResp4 = zoneStoryArchivePlotProgressResp5;
					obj3 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_0135;
				case 6:
					zoneStoryArchivePlotProgressResp9 = zoneStoryArchivePlotProgressResp6;
					obj6 = null;
					goto IL_00e5;
				case 1:
					zoneStoryArchivePlotProgressResp7.info_ = (ZoneStoryArchiveModuleInfo)obj4;
					if (other.videoKeyInfo_ == null)
					{
						zoneStoryArchivePlotProgressResp5 = this;
						num = 7;
					}
					else
					{
						zoneStoryArchivePlotProgressResp5 = this;
						num = 5;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneStoryArchivePlotProgressResp6 = this;
						num = 6;
					}
					else
					{
						zoneStoryArchivePlotProgressResp6 = this;
						num = 9;
					}
					break;
				case 7:
					zoneStoryArchivePlotProgressResp4 = zoneStoryArchivePlotProgressResp5;
					obj3 = null;
					goto IL_0135;
				case 0:
					zoneStoryArchivePlotProgressResp2 = zoneStoryArchivePlotProgressResp3;
					obj2 = null;
					goto IL_010c;
				case 2:
					{
						zoneStoryArchivePlotProgressResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_010c:
					obj4 = obj2;
					zoneStoryArchivePlotProgressResp7 = zoneStoryArchivePlotProgressResp2;
					num = 1;
					break;
					IL_00e5:
					obj5 = obj6;
					zoneStoryArchivePlotProgressResp8 = zoneStoryArchivePlotProgressResp9;
					num = 4;
					break;
					IL_0135:
					obj = obj3;
					zoneStoryArchivePlotProgressResp = zoneStoryArchivePlotProgressResp4;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchivePlotProgressResp Clone()
		{
			return new ZoneStoryArchivePlotProgressResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchivePlotProgressResp)(this)).Equals((ZoneStoryArchivePlotProgressResp)(other as ZoneStoryArchivePlotProgressResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchivePlotProgressResp other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (object.Equals(((ZoneStoryArchivePlotProgressResp)(this)).VideoKeyInfo, ((ZoneStoryArchivePlotProgressResp)(other)).VideoKeyInfo) ? 3 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 2 : 6);
					break;
				case 2:
					return (byte)(1) != 0;
				case 6:
					num = ((!object.Equals(((ZoneStoryArchivePlotProgressResp)(this)).RetInfo, ((ZoneStoryArchivePlotProgressResp)(other)).RetInfo)) ? 8 : 9);
					break;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((!object.Equals(((ZoneStoryArchivePlotProgressResp)(this)).Info, ((ZoneStoryArchivePlotProgressResp)(other)).Info)) ? 0 : 1);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (info_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0131;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneStoryArchivePlotProgressResp)(this)).Info.GetHashCode()));
					goto IL_0131;
				case 3:
					if (videoKeyInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_011b;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneStoryArchivePlotProgressResp)(this)).VideoKeyInfo.GetHashCode()));
					goto IL_011b;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneStoryArchivePlotProgressResp)(this)).RetInfo.GetHashCode()));
					goto IL_0126;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0126;
					}
					IL_0126:
					num = 1;
					continue;
					IL_0131:
					num = 3;
					continue;
					IL_011b:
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
						goto __obf_state_1122_default;
			__obf_state_1122_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStoryArchivePlotProgressResp)(this)).VideoKeyInfo));
				goto IL_002e;
			__obf_state_1122_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStoryArchivePlotProgressResp)(this)).Info));
				goto IL_0140;
			__obf_state_1122_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1122_6;
				}
				goto IL_0097;
			__obf_state_1122_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1122_5:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_1122_1;
				}
				goto IL_002e;
			__obf_state_1122_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1122_3;
				}
				return;
			__obf_state_1122_0:
				if (info_ != null)
				{
					goto __obf_state_1122_7;
				}
				goto IL_0140;
			__obf_state_1122_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStoryArchivePlotProgressResp)(this)).RetInfo));
					goto IL_0097;
				}
			IL_0140:
				goto __obf_state_1122_5;
			IL_002e:
				goto __obf_state_1122_4;
			IL_0097:
				goto __obf_state_1122_0;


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
						num = 1;
						continue;
					}
					goto IL_0142;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStoryArchivePlotProgressResp)(this)).Info));
					goto IL_0088;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStoryArchivePlotProgressResp)(this)).VideoKeyInfo))));
					goto IL_015d;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStoryArchivePlotProgressResp)(this)).RetInfo))));
					goto IL_0142;
				case 0:
					if (videoKeyInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_015d;
				case 5:
					{
						if (info_ != null)
						{
							num = 6;
							continue;
						}
						goto IL_0088;
					}
					IL_015d:
					num = 3;
					continue;
					IL_0088:
					num = 0;
					continue;
					IL_0142:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchivePlotProgressResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1123_default;
			__obf_state_1123_5:
				if (other.info_ != null)
				{
					goto __obf_state_1123_2;
				}
				goto IL_0154;
			__obf_state_1123_10:
				((RetInfo)(((ZoneStoryArchivePlotProgressResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneStoryArchivePlotProgressResp)(other)).RetInfo));
				goto IL_0052;
			__obf_state_1123_9:
				((ZoneStoryArchivePlotProgressResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0175;
			__obf_state_1123_0:
				((VideoSecretKeyInfoMsg)(((ZoneStoryArchivePlotProgressResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneStoryArchivePlotProgressResp)(other)).VideoKeyInfo));
				goto IL_0180;
			__obf_state_1123_1:
				if (retInfo_ == null)
				{
					goto __obf_state_1123_9;
				}
				goto IL_0175;
			__obf_state_1123_2:
				if (info_ == null)
				{
					goto __obf_state_1123_3;
				}
				goto IL_011c;
			__obf_state_1123_6:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_1123_4;
				}
				goto IL_015f;
			__obf_state_1123_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1123_1;
				}
				goto IL_0052;
			__obf_state_1123_3:
				((ZoneStoryArchivePlotProgressResp)(this)).Info = (ZoneStoryArchiveModuleInfo)(new ZoneStoryArchiveModuleInfo());
				goto IL_011c;
			__obf_state_1123_4:
				((ZoneStoryArchivePlotProgressResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_015f;
			__obf_state_1123_12:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_1123_6;
				}
				goto IL_0180;
			__obf_state_1123_7:
				((ZoneStoryArchiveModuleInfo)(((ZoneStoryArchivePlotProgressResp)(this)).Info)).MergeFrom((ZoneStoryArchiveModuleInfo)(((ZoneStoryArchivePlotProgressResp)(other)).Info));
				goto IL_0154;
			__obf_state_1123_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0175:
				goto __obf_state_1123_10;
			IL_0052:
				goto __obf_state_1123_5;
			IL_015f:
				goto __obf_state_1123_0;
			IL_011c:
				goto __obf_state_1123_7;
			IL_0154:
				goto __obf_state_1123_12;
			IL_0180:
				goto __obf_state_1123_8;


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
					case 6:
						num = ((num2 != (uint)(26)) ? 13 : 4);
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 2);
						continue;
					case 0:
						((ZoneStoryArchivePlotProgressResp)(this)).Info = (ZoneStoryArchiveModuleInfo)(new ZoneStoryArchiveModuleInfo());
						goto IL_004b;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStoryArchivePlotProgressResp)(this)).VideoKeyInfo));
						break;
					case 12:
						((ZoneStoryArchivePlotProgressResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_012e;
					case 1:
						num = ((num2 != (uint)18) ? 6 : 10);
						continue;
					case 4:
						if (videoKeyInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_0139;
					case 8:
						((ZoneStoryArchivePlotProgressResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_0139;
					case 10:
						if (info_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_004b;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStoryArchivePlotProgressResp)(this)).RetInfo));
						break;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStoryArchivePlotProgressResp)(this)).Info));
						break;
					case 2:
						if (retInfo_ == null)
						{
							num = 12;
							continue;
						}
						goto IL_012e;
					case 11:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 9;
								continue;
							}
							return;
						}
						IL_012e:
						num = 5;
						continue;
						IL_004b:
						num = 7;
						continue;
						IL_0139:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
