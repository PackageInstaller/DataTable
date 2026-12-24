namespace Vcm.Protocol
{
	public sealed class ZoneRoomSetGloryMemoryResp : IMessage<ZoneRoomSetGloryMemoryResp>, IMessage, IEquatable<ZoneRoomSetGloryMemoryResp>, IDeepCloneable<ZoneRoomSetGloryMemoryResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomSetGloryMemoryResp> _parser = new MessageParser<ZoneRoomSetGloryMemoryResp>(() => new ZoneRoomSetGloryMemoryResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomSetGloryMemoryResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomSetGloryMemoryResp.Descriptor;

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
		public ZoneRoomSetGloryMemoryResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetGloryMemoryResp(ZoneRoomSetGloryMemoryResp other)
		{
			int num = 3;
			ZoneRoomSetGloryMemoryResp zoneRoomSetGloryMemoryResp3 = default;
			ZoneRoomSetGloryMemoryResp zoneRoomSetGloryMemoryResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomSetGloryMemoryResp zoneRoomSetGloryMemoryResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneRoomSetGloryMemoryResp2 = zoneRoomSetGloryMemoryResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneRoomSetGloryMemoryResp2 = zoneRoomSetGloryMemoryResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneRoomSetGloryMemoryResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneRoomSetGloryMemoryResp = zoneRoomSetGloryMemoryResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneRoomSetGloryMemoryResp3 = this;
					num = 1;
				}
				else
				{
					zoneRoomSetGloryMemoryResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetGloryMemoryResp Clone()
		{
			return new ZoneRoomSetGloryMemoryResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomSetGloryMemoryResp)(this)).Equals((ZoneRoomSetGloryMemoryResp)(other as ZoneRoomSetGloryMemoryResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomSetGloryMemoryResp other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 2 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((!object.Equals(((ZoneRoomSetGloryMemoryResp)(this)).RetInfo, ((ZoneRoomSetGloryMemoryResp)(other)).RetInfo)) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneRoomSetGloryMemoryResp)(this)).RetInfo.GetHashCode()));
					goto IL_0084;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_0084;
					}
					IL_0084:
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
						goto __obf_state_1089_default;
			__obf_state_1089_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomSetGloryMemoryResp)(this)).RetInfo));
				goto IL_008e;
			__obf_state_1089_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1089_1;
				}
				return;
			__obf_state_1089_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1089_3;
				}
				goto IL_008e;
			__obf_state_1089_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008e:
				goto __obf_state_1089_0;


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
				case 1:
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
						num = 3;
						continue;
					}
					goto IL_0038;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomSetGloryMemoryResp)(this)).RetInfo));
						goto IL_0038;
					}
					IL_0038:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomSetGloryMemoryResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1090_default;
			__obf_state_1090_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1090_2;
				}
				goto IL_002f;
			__obf_state_1090_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1090_3;
				}
				goto IL_008d;
			__obf_state_1090_3:
				((ZoneRoomSetGloryMemoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_008d;
			__obf_state_1090_1:
				((RetInfo)(((ZoneRoomSetGloryMemoryResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomSetGloryMemoryResp)(other)).RetInfo));
				goto IL_002f;
			__obf_state_1090_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_1090_0;
			IL_008d:
				goto __obf_state_1090_1;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ZoneRoomSetGloryMemoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_006e;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_006e;
					case 1:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomSetGloryMemoryResp)(this)).RetInfo));
							break;
						}
						IL_006e:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
