namespace Vcm.Protocol
{
	public sealed class ZoneRoomQuitRoomResp : IMessage<ZoneRoomQuitRoomResp>, IMessage, IEquatable<ZoneRoomQuitRoomResp>, IDeepCloneable<ZoneRoomQuitRoomResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomQuitRoomResp> _parser = new MessageParser<ZoneRoomQuitRoomResp>(() => new ZoneRoomQuitRoomResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomQuitRoomResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomQuitRoomResp.Descriptor;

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
		public ZoneRoomQuitRoomResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomQuitRoomResp(ZoneRoomQuitRoomResp other)
		{
			int num = 1;
			ZoneRoomQuitRoomResp zoneRoomQuitRoomResp3 = default;
			ZoneRoomQuitRoomResp zoneRoomQuitRoomResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomQuitRoomResp zoneRoomQuitRoomResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneRoomQuitRoomResp2 = zoneRoomQuitRoomResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneRoomQuitRoomResp2 = zoneRoomQuitRoomResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneRoomQuitRoomResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneRoomQuitRoomResp = zoneRoomQuitRoomResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneRoomQuitRoomResp3 = this;
					num = 0;
				}
				else
				{
					zoneRoomQuitRoomResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomQuitRoomResp Clone()
		{
			return new ZoneRoomQuitRoomResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomQuitRoomResp)(this)).Equals((ZoneRoomQuitRoomResp)(other as ZoneRoomQuitRoomResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomQuitRoomResp other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 2 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!object.Equals(((ZoneRoomQuitRoomResp)(this)).RetInfo, ((ZoneRoomQuitRoomResp)(other)).RetInfo)) ? 3 : 1);
					break;
				case 3:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneRoomQuitRoomResp)(this)).RetInfo.GetHashCode()));
					goto IL_0028;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0028;
					}
					IL_0028:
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
						goto __obf_state_1107_default;
			__obf_state_1107_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1107_1;
				}
				goto IL_0055;
			__obf_state_1107_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1107_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1107_3;
				}
				return;
			__obf_state_1107_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomQuitRoomResp)(this)).RetInfo));
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_1107_2;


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
					goto IL_001e;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomQuitRoomResp)(this)).RetInfo))));
					goto IL_001e;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomQuitRoomResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1108_default;
			__obf_state_1108_3:
				if (retInfo_ == null)
				{
					goto __obf_state_1108_0;
				}
				goto IL_006a;
			__obf_state_1108_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1108_3;
				}
				goto IL_0077;
			__obf_state_1108_2:
				((RetInfo)(((ZoneRoomQuitRoomResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomQuitRoomResp)(other)).RetInfo));
				goto IL_0077;
			__obf_state_1108_0:
				((ZoneRoomQuitRoomResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_006a;
			__obf_state_1108_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006a:
				goto __obf_state_1108_2;
			IL_0077:
				goto __obf_state_1108_4;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomQuitRoomResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 2);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						((ZoneRoomQuitRoomResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0044;
					case 1:
						{
							if (retInfo_ == null)
							{
								num = 5;
								continue;
							}
							goto IL_0044;
						}
						IL_0044:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
