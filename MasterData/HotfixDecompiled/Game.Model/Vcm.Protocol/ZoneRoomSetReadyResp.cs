namespace Vcm.Protocol
{
	public sealed class ZoneRoomSetReadyResp : IMessage<ZoneRoomSetReadyResp>, IMessage, IEquatable<ZoneRoomSetReadyResp>, IDeepCloneable<ZoneRoomSetReadyResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomSetReadyResp> _parser = new MessageParser<ZoneRoomSetReadyResp>(() => new ZoneRoomSetReadyResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomSetReadyResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomSetReadyResp.Descriptor;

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
		public ZoneRoomSetReadyResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetReadyResp(ZoneRoomSetReadyResp other)
		{
			int num = 1;
			ZoneRoomSetReadyResp zoneRoomSetReadyResp3 = default;
			ZoneRoomSetReadyResp zoneRoomSetReadyResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomSetReadyResp zoneRoomSetReadyResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneRoomSetReadyResp2 = zoneRoomSetReadyResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneRoomSetReadyResp2 = zoneRoomSetReadyResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneRoomSetReadyResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneRoomSetReadyResp = zoneRoomSetReadyResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneRoomSetReadyResp3 = this;
					num = 0;
				}
				else
				{
					zoneRoomSetReadyResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetReadyResp Clone()
		{
			return new ZoneRoomSetReadyResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomSetReadyResp)(this)).Equals((ZoneRoomSetReadyResp)(other as ZoneRoomSetReadyResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomSetReadyResp other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 4 : 1);
					break;
				case 4:
					num = (object.Equals(((ZoneRoomSetReadyResp)(this)).RetInfo, ((ZoneRoomSetReadyResp)(other)).RetInfo) ? 2 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneRoomSetReadyResp)(this)).RetInfo.GetHashCode()));
					goto IL_001e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_001e:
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
						goto __obf_state_1093_default;
			__obf_state_1093_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1093_0;
				}
				goto IL_0026;
			__obf_state_1093_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomSetReadyResp)(this)).RetInfo));
				goto IL_0026;
			__obf_state_1093_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1093_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1093_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_1093_3;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomSetReadyResp)(this)).RetInfo));
					goto IL_001e;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomSetReadyResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1094_default;
			__obf_state_1094_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1094_3;
				}
				goto IL_003c;
			__obf_state_1094_2:
				((RetInfo)(((ZoneRoomSetReadyResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomSetReadyResp)(other)).RetInfo));
				goto IL_003c;
			__obf_state_1094_0:
				((ZoneRoomSetReadyResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0054;
			__obf_state_1094_3:
				if (retInfo_ == null)
				{
					goto __obf_state_1094_0;
				}
				goto IL_0054;
			__obf_state_1094_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_1094_4;
			IL_0054:
				goto __obf_state_1094_2;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomSetReadyResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 0);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((ZoneRoomSetReadyResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00ce;
					case 0:
						{
							if (retInfo_ == null)
							{
								num = 4;
								continue;
							}
							goto IL_00ce;
						}
						IL_00ce:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
