namespace Vcm.Protocol
{
	public sealed class ZoneVtuberResidentResp : IMessage<ZoneVtuberResidentResp>, IMessage, IEquatable<ZoneVtuberResidentResp>, IDeepCloneable<ZoneVtuberResidentResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberResidentResp> _parser = new MessageParser<ZoneVtuberResidentResp>(() => new ZoneVtuberResidentResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private PlayerCultivateResidentCharacterInfoMsg info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberResidentResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberResidentResp.Descriptor;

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
		public PlayerCultivateResidentCharacterInfoMsg Info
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
		public ZoneVtuberResidentResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberResidentResp(ZoneVtuberResidentResp other)
		{
			int num = 3;
			ZoneVtuberResidentResp zoneVtuberResidentResp6 = default;
			ZoneVtuberResidentResp zoneVtuberResidentResp4 = default;
			object obj3 = default;
			ZoneVtuberResidentResp zoneVtuberResidentResp3 = default;
			ZoneVtuberResidentResp zoneVtuberResidentResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberResidentResp zoneVtuberResidentResp5;
				object obj4;
				ZoneVtuberResidentResp zoneVtuberResidentResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneVtuberResidentResp5 = zoneVtuberResidentResp6;
					obj4 = ((PlayerCultivateResidentCharacterInfoMsg)(other.info_)).Clone();
					goto IL_00c7;
				case 2:
					zoneVtuberResidentResp4.retInfo_ = (RetInfo)obj3;
					if (other.info_ == null)
					{
						zoneVtuberResidentResp6 = this;
						num = 4;
					}
					else
					{
						zoneVtuberResidentResp6 = this;
						num = 0;
					}
					break;
				case 4:
					zoneVtuberResidentResp5 = zoneVtuberResidentResp6;
					obj4 = null;
					goto IL_00c7;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneVtuberResidentResp3 = this;
						num = 1;
					}
					else
					{
						zoneVtuberResidentResp3 = this;
						num = 6;
					}
					break;
				case 6:
					zoneVtuberResidentResp2 = zoneVtuberResidentResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 1:
					zoneVtuberResidentResp2 = zoneVtuberResidentResp3;
					obj2 = null;
					goto IL_00a0;
				case 5:
					{
						zoneVtuberResidentResp.info_ = (PlayerCultivateResidentCharacterInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a0:
					obj3 = obj2;
					zoneVtuberResidentResp4 = zoneVtuberResidentResp2;
					num = 2;
					break;
					IL_00c7:
					obj = obj4;
					zoneVtuberResidentResp = zoneVtuberResidentResp5;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberResidentResp Clone()
		{
			return new ZoneVtuberResidentResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberResidentResp)(this)).Equals((ZoneVtuberResidentResp)(other as ZoneVtuberResidentResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberResidentResp other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 2 : 7);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!object.Equals(((ZoneVtuberResidentResp)(this)).RetInfo, ((ZoneVtuberResidentResp)(other)).RetInfo)) ? 3 : 0);
					break;
				case 0:
					num = (object.Equals(((ZoneVtuberResidentResp)(this)).Info, ((ZoneVtuberResidentResp)(other)).Info) ? 6 : 4);
					break;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (info_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00b2;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0055;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberResidentResp)(this)).Info.GetHashCode()));
					goto IL_00b2;
				case 2:
					{
						num2 ^= ((ZoneVtuberResidentResp)(this)).RetInfo.GetHashCode();
						goto IL_0055;
					}
					IL_0055:
					num = 3;
					continue;
					IL_00b2:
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
						goto __obf_state_1142_default;
			__obf_state_1142_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1142_5;
				}
				goto IL_007d;
			__obf_state_1142_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1142_0;
				}
				return;
			__obf_state_1142_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberResidentResp)(this)).Info));
				goto IL_0090;
			__obf_state_1142_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1142_3:
				if (info_ != null)
				{
					goto __obf_state_1142_2;
				}
				goto IL_0090;
			__obf_state_1142_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberResidentResp)(this)).RetInfo));
					goto IL_007d;
				}
			IL_0090:
				goto __obf_state_1142_4;
			IL_007d:
				goto __obf_state_1142_3;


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
				case 3:
					if (info_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_007c;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberResidentResp)(this)).RetInfo))));
					goto IL_0026;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberResidentResp)(this)).Info))))));
						goto IL_007c;
					}
					IL_007c:
					num = 0;
					continue;
					IL_0026:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberResidentResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1143_default;
			__obf_state_1143_1:
				((ZoneVtuberResidentResp)(this)).Info = (PlayerCultivateResidentCharacterInfoMsg)(new PlayerCultivateResidentCharacterInfoMsg());
				goto IL_00f7;
			__obf_state_1143_7:
				if (other.info_ != null)
				{
					goto __obf_state_1143_8;
				}
				goto IL_00d6;
			__obf_state_1143_2:
				((ZoneVtuberResidentResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0125;
			__obf_state_1143_3:
				if (retInfo_ == null)
				{
					goto __obf_state_1143_2;
				}
				goto IL_0125;
			__obf_state_1143_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1143_3;
				}
				goto IL_00cb;
			__obf_state_1143_5:
				((PlayerCultivateResidentCharacterInfoMsg)(((ZoneVtuberResidentResp)(this)).Info)).MergeFrom((PlayerCultivateResidentCharacterInfoMsg)(((ZoneVtuberResidentResp)(other)).Info));
				goto IL_00d6;
			__obf_state_1143_8:
				if (info_ == null)
				{
					goto __obf_state_1143_1;
				}
				goto IL_00f7;
			__obf_state_1143_6:
				((RetInfo)(((ZoneVtuberResidentResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberResidentResp)(other)).RetInfo));
				goto IL_00cb;
			__obf_state_1143_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f7:
				goto __obf_state_1143_5;
			IL_00d6:
				goto __obf_state_1143_0;
			IL_00cb:
				goto __obf_state_1143_7;
			IL_0125:
				goto __obf_state_1143_6;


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
					case 5:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0092;
					case 3:
						((ZoneVtuberResidentResp)(this)).Info = (PlayerCultivateResidentCharacterInfoMsg)(new PlayerCultivateResidentCharacterInfoMsg());
						goto IL_012a;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberResidentResp)(this)).RetInfo));
						break;
					case 0:
						if (info_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_012a;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 2:
						((ZoneVtuberResidentResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0092;
					case 6:
						num = ((num2 == (uint)18) ? 0 : 4);
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 6);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberResidentResp)(this)).Info));
							break;
						}
						IL_0092:
						num = 7;
						continue;
						IL_012a:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
