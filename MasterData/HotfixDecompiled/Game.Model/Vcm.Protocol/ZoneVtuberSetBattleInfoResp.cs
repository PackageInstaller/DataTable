namespace Vcm.Protocol
{
	public sealed class ZoneVtuberSetBattleInfoResp : IMessage<ZoneVtuberSetBattleInfoResp>, IMessage, IEquatable<ZoneVtuberSetBattleInfoResp>, IDeepCloneable<ZoneVtuberSetBattleInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberSetBattleInfoResp> _parser = new MessageParser<ZoneVtuberSetBattleInfoResp>(() => new ZoneVtuberSetBattleInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberSetBattleInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberSetBattleInfoResp.Descriptor;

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
		public ZoneVtuberSetBattleInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberSetBattleInfoResp(ZoneVtuberSetBattleInfoResp other)
		{
			int num = 0;
			ZoneVtuberSetBattleInfoResp zoneVtuberSetBattleInfoResp3 = default;
			ZoneVtuberSetBattleInfoResp zoneVtuberSetBattleInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberSetBattleInfoResp zoneVtuberSetBattleInfoResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneVtuberSetBattleInfoResp2 = zoneVtuberSetBattleInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneVtuberSetBattleInfoResp2 = zoneVtuberSetBattleInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneVtuberSetBattleInfoResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneVtuberSetBattleInfoResp = zoneVtuberSetBattleInfoResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneVtuberSetBattleInfoResp3 = this;
					num = 1;
				}
				else
				{
					zoneVtuberSetBattleInfoResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberSetBattleInfoResp Clone()
		{
			return new ZoneVtuberSetBattleInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberSetBattleInfoResp)(this)).Equals((ZoneVtuberSetBattleInfoResp)(other as ZoneVtuberSetBattleInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberSetBattleInfoResp other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (object.Equals(((ZoneVtuberSetBattleInfoResp)(this)).RetInfo, ((ZoneVtuberSetBattleInfoResp)(other)).RetInfo) ? 5 : 3);
					break;
				case 0:
					num = ((other != this) ? 2 : 4);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 5:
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
					num2 ^= ((ZoneVtuberSetBattleInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_003b;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_003b;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_003b:
					num = 3;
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
						goto __obf_state_1171_default;
			__obf_state_1171_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1171_0;
				}
				goto IL_0038;
			__obf_state_1171_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberSetBattleInfoResp)(this)).RetInfo));
				goto IL_0038;
			__obf_state_1171_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1171_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1171_1;
					}
					return;
				}
			IL_0038:
				goto __obf_state_1171_3;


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
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberSetBattleInfoResp)(this)).RetInfo));
					goto IL_0026;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0026;
					}
					IL_0026:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberSetBattleInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1172_default;
			__obf_state_1172_0:
				((RetInfo)(((ZoneVtuberSetBattleInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberSetBattleInfoResp)(other)).RetInfo));
				goto IL_0098;
			__obf_state_1172_1:
				((ZoneVtuberSetBattleInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0066;
			__obf_state_1172_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1172_4;
				}
				goto IL_0098;
			__obf_state_1172_4:
				if (retInfo_ == null)
				{
					goto __obf_state_1172_1;
				}
				goto IL_0066;
			__obf_state_1172_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_1172_2;
			IL_0066:
				goto __obf_state_1172_0;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberSetBattleInfoResp)(this)).RetInfo));
						break;
					case 1:
						((ZoneVtuberSetBattleInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0064;
					case 4:
						{
							if (retInfo_ == null)
							{
								num = 1;
								continue;
							}
							goto IL_0064;
						}
						IL_0064:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
