namespace Vcm.Protocol
{
	public sealed class ZoneCoachTowerClearRedPointResp : IMessage<ZoneCoachTowerClearRedPointResp>, IMessage, IEquatable<ZoneCoachTowerClearRedPointResp>, IDeepCloneable<ZoneCoachTowerClearRedPointResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCoachTowerClearRedPointResp> _parser = new MessageParser<ZoneCoachTowerClearRedPointResp>(() => new ZoneCoachTowerClearRedPointResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCoachTowerClearRedPointResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCoachTowerReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCoachTowerClearRedPointResp.Descriptor;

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
		public ZoneCoachTowerClearRedPointResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerClearRedPointResp(ZoneCoachTowerClearRedPointResp other)
		{
			int num = 2;
			ZoneCoachTowerClearRedPointResp zoneCoachTowerClearRedPointResp3 = default;
			ZoneCoachTowerClearRedPointResp zoneCoachTowerClearRedPointResp = default;
			object obj = default;
			while (true)
			{
				ZoneCoachTowerClearRedPointResp zoneCoachTowerClearRedPointResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCoachTowerClearRedPointResp2 = zoneCoachTowerClearRedPointResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneCoachTowerClearRedPointResp2 = zoneCoachTowerClearRedPointResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneCoachTowerClearRedPointResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCoachTowerClearRedPointResp = zoneCoachTowerClearRedPointResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCoachTowerClearRedPointResp3 = this;
					num = 0;
				}
				else
				{
					zoneCoachTowerClearRedPointResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerClearRedPointResp Clone()
		{
			return new ZoneCoachTowerClearRedPointResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCoachTowerClearRedPointResp)(this)).Equals((ZoneCoachTowerClearRedPointResp)(other as ZoneCoachTowerClearRedPointResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCoachTowerClearRedPointResp other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = (object.Equals(((ZoneCoachTowerClearRedPointResp)(this)).RetInfo, ((ZoneCoachTowerClearRedPointResp)(other)).RetInfo) ? 4 : 0);
					break;
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 ^= ((ZoneCoachTowerClearRedPointResp)(this)).RetInfo.GetHashCode();
					goto IL_0074;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0074;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0074:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCoachTowerClearRedPointResp)(this)).RetInfo));
					break;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00a0;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCoachTowerClearRedPointResp)(this)).RetInfo))));
					goto IL_00a0;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00a0:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCoachTowerClearRedPointResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_609_default;
			__obf_state_609_3:
				if (retInfo_ == null)
				{
					goto __obf_state_609_1;
				}
				goto IL_0036;
			__obf_state_609_4:
				((RetInfo)(((ZoneCoachTowerClearRedPointResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCoachTowerClearRedPointResp)(other)).RetInfo));
				goto IL_0043;
			__obf_state_609_1:
				((ZoneCoachTowerClearRedPointResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0036;
			__obf_state_609_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_609_3;
				}
				goto IL_0043;
			__obf_state_609_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0036:
				goto __obf_state_609_4;
			IL_0043:
				goto __obf_state_609_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCoachTowerClearRedPointResp)(this)).RetInfo));
						break;
					case 4:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00d5;
					case 1:
						((ZoneCoachTowerClearRedPointResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00d5;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 5);
							continue;
						}
						IL_00d5:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
