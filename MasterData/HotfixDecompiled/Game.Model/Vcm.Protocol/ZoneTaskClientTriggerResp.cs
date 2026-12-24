namespace Vcm.Protocol
{
	public sealed class ZoneTaskClientTriggerResp : IMessage<ZoneTaskClientTriggerResp>, IMessage, IEquatable<ZoneTaskClientTriggerResp>, IDeepCloneable<ZoneTaskClientTriggerResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneTaskClientTriggerResp> _parser = new MessageParser<ZoneTaskClientTriggerResp>(() => new ZoneTaskClientTriggerResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneTaskClientTriggerResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleTaskReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneTaskClientTriggerResp.Descriptor;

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
		public ZoneTaskClientTriggerResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneTaskClientTriggerResp(ZoneTaskClientTriggerResp other)
		{
			int num = 3;
			ZoneTaskClientTriggerResp zoneTaskClientTriggerResp3 = default;
			ZoneTaskClientTriggerResp zoneTaskClientTriggerResp = default;
			object obj = default;
			while (true)
			{
				ZoneTaskClientTriggerResp zoneTaskClientTriggerResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneTaskClientTriggerResp2 = zoneTaskClientTriggerResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneTaskClientTriggerResp2 = zoneTaskClientTriggerResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneTaskClientTriggerResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneTaskClientTriggerResp = zoneTaskClientTriggerResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneTaskClientTriggerResp3 = this;
					num = 1;
				}
				else
				{
					zoneTaskClientTriggerResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneTaskClientTriggerResp Clone()
		{
			return new ZoneTaskClientTriggerResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneTaskClientTriggerResp)(this)).Equals((ZoneTaskClientTriggerResp)(other as ZoneTaskClientTriggerResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneTaskClientTriggerResp other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other != this) ? 5 : 2);
					break;
				case 5:
					num = ((!object.Equals(((ZoneTaskClientTriggerResp)(this)).RetInfo, ((ZoneTaskClientTriggerResp)(other)).RetInfo)) ? 3 : 1);
					break;
				case 1:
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_003c;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneTaskClientTriggerResp)(this)).RetInfo.GetHashCode()));
					goto IL_003c;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_003c:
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
						goto __obf_state_1136_default;
			__obf_state_1136_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1136_2;
				}
				goto IL_0078;
			__obf_state_1136_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1136_1;
				}
				return;
			__obf_state_1136_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneTaskClientTriggerResp)(this)).RetInfo));
				goto IL_0078;
			__obf_state_1136_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0078:
				goto __obf_state_1136_0;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0030;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneTaskClientTriggerResp)(this)).RetInfo));
						goto IL_0030;
					}
					IL_0030:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneTaskClientTriggerResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1137_default;
			__obf_state_1137_3:
				((ZoneTaskClientTriggerResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0098;
			__obf_state_1137_1:
				((RetInfo)(((ZoneTaskClientTriggerResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneTaskClientTriggerResp)(other)).RetInfo));
				goto IL_008d;
			__obf_state_1137_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1137_3;
				}
				goto IL_0098;
			__obf_state_1137_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1137_2;
				}
				goto IL_008d;
			__obf_state_1137_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_1137_1;
			IL_008d:
				goto __obf_state_1137_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneTaskClientTriggerResp)(this)).RetInfo));
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0073;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 3);
						continue;
					case 1:
						((ZoneTaskClientTriggerResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0073;
					case 2:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 5;
								continue;
							}
							return;
						}
						IL_0073:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
