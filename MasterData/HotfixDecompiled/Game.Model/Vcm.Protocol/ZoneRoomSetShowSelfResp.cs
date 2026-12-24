namespace Vcm.Protocol
{
	public sealed class ZoneRoomSetShowSelfResp : IMessage<ZoneRoomSetShowSelfResp>, IMessage, IEquatable<ZoneRoomSetShowSelfResp>, IDeepCloneable<ZoneRoomSetShowSelfResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomSetShowSelfResp> _parser = new MessageParser<ZoneRoomSetShowSelfResp>(() => new ZoneRoomSetShowSelfResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomSetShowSelfResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomSetShowSelfResp.Descriptor;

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
		public ZoneRoomSetShowSelfResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetShowSelfResp(ZoneRoomSetShowSelfResp other)
		{
			int num = 1;
			ZoneRoomSetShowSelfResp zoneRoomSetShowSelfResp3 = default;
			ZoneRoomSetShowSelfResp zoneRoomSetShowSelfResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomSetShowSelfResp zoneRoomSetShowSelfResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneRoomSetShowSelfResp2 = zoneRoomSetShowSelfResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneRoomSetShowSelfResp2 = zoneRoomSetShowSelfResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneRoomSetShowSelfResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneRoomSetShowSelfResp = zoneRoomSetShowSelfResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneRoomSetShowSelfResp3 = this;
					num = 3;
				}
				else
				{
					zoneRoomSetShowSelfResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetShowSelfResp Clone()
		{
			return new ZoneRoomSetShowSelfResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomSetShowSelfResp)(this)).Equals((ZoneRoomSetShowSelfResp)(other as ZoneRoomSetShowSelfResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomSetShowSelfResp other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((ZoneRoomSetShowSelfResp)(this)).RetInfo, ((ZoneRoomSetShowSelfResp)(other)).RetInfo) ? 2 : 5);
					break;
				case 4:
					num = ((other != this) ? 3 : 1);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneRoomSetShowSelfResp)(this)).RetInfo.GetHashCode()));
					goto IL_0056;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0056;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0056:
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
						goto __obf_state_1101_default;
			__obf_state_1101_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1101_2;
				}
				return;
			__obf_state_1101_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1101_0;
				}
				goto IL_001e;
			__obf_state_1101_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomSetShowSelfResp)(this)).RetInfo));
				goto IL_001e;
			__obf_state_1101_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1101_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomSetShowSelfResp)(this)).RetInfo));
						goto IL_001e;
					}
					IL_001e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomSetShowSelfResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1102_default;
			__obf_state_1102_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1102_0;
				}
				goto IL_0092;
			__obf_state_1102_2:
				((ZoneRoomSetShowSelfResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_004e;
			__obf_state_1102_0:
				if (retInfo_ == null)
				{
					goto __obf_state_1102_2;
				}
				goto IL_004e;
			__obf_state_1102_3:
				((RetInfo)(((ZoneRoomSetShowSelfResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomSetShowSelfResp)(other)).RetInfo));
				goto IL_0092;
			__obf_state_1102_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0092:
				goto __obf_state_1102_4;
			IL_004e:
				goto __obf_state_1102_3;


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
						((ZoneRoomSetShowSelfResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0045;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomSetShowSelfResp)(this)).RetInfo));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0045;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 4);
						continue;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_0045:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
