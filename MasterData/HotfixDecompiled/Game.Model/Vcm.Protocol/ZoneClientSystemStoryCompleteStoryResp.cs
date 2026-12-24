namespace Vcm.Protocol
{
	public sealed class ZoneClientSystemStoryCompleteStoryResp : IMessage<ZoneClientSystemStoryCompleteStoryResp>, IMessage, IEquatable<ZoneClientSystemStoryCompleteStoryResp>, IDeepCloneable<ZoneClientSystemStoryCompleteStoryResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneClientSystemStoryCompleteStoryResp> _parser = new MessageParser<ZoneClientSystemStoryCompleteStoryResp>(() => new ZoneClientSystemStoryCompleteStoryResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneClientSystemStoryCompleteStoryResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[42];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneClientSystemStoryCompleteStoryResp.Descriptor;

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
		public ZoneClientSystemStoryCompleteStoryResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryCompleteStoryResp(ZoneClientSystemStoryCompleteStoryResp other)
		{
			int num = 2;
			ZoneClientSystemStoryCompleteStoryResp zoneClientSystemStoryCompleteStoryResp3 = default;
			ZoneClientSystemStoryCompleteStoryResp zoneClientSystemStoryCompleteStoryResp = default;
			object obj = default;
			while (true)
			{
				ZoneClientSystemStoryCompleteStoryResp zoneClientSystemStoryCompleteStoryResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneClientSystemStoryCompleteStoryResp2 = zoneClientSystemStoryCompleteStoryResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneClientSystemStoryCompleteStoryResp2 = zoneClientSystemStoryCompleteStoryResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneClientSystemStoryCompleteStoryResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneClientSystemStoryCompleteStoryResp = zoneClientSystemStoryCompleteStoryResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneClientSystemStoryCompleteStoryResp3 = this;
					num = 1;
				}
				else
				{
					zoneClientSystemStoryCompleteStoryResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryCompleteStoryResp Clone()
		{
			return new ZoneClientSystemStoryCompleteStoryResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneClientSystemStoryCompleteStoryResp)(this)).Equals((ZoneClientSystemStoryCompleteStoryResp)(other as ZoneClientSystemStoryCompleteStoryResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneClientSystemStoryCompleteStoryResp other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((ZoneClientSystemStoryCompleteStoryResp)(this)).RetInfo, ((ZoneClientSystemStoryCompleteStoryResp)(other)).RetInfo) ? 0 : 1);
					break;
				case 5:
					num = ((other == this) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0044;
				case 2:
					num2 ^= ((ZoneClientSystemStoryCompleteStoryResp)(this)).RetInfo.GetHashCode();
					goto IL_0044;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0044:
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
						goto __obf_state_553_default;
			__obf_state_553_default:
				if (retInfo_ != null)
				{
					goto __obf_state_553_2;
				}
				goto IL_001e;
			__obf_state_553_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneClientSystemStoryCompleteStoryResp)(this)).RetInfo));
				goto IL_001e;
			__obf_state_553_1:
				if (_unknownFields != null)
				{
					goto __obf_state_553_3;
				}
				return;
			__obf_state_553_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_553_1;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0045;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneClientSystemStoryCompleteStoryResp)(this)).RetInfo));
					goto IL_0045;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0045:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneClientSystemStoryCompleteStoryResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_554_default;
			__obf_state_554_4:
				if (retInfo_ == null)
				{
					goto __obf_state_554_2;
				}
				goto IL_0024;
			__obf_state_554_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_554_4;
				}
				goto IL_006b;
			__obf_state_554_2:
				((ZoneClientSystemStoryCompleteStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0024;
			__obf_state_554_0:
				((RetInfo)(((ZoneClientSystemStoryCompleteStoryResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneClientSystemStoryCompleteStoryResp)(other)).RetInfo));
				goto IL_006b;
			__obf_state_554_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_554_0;
			IL_006b:
				goto __obf_state_554_1;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneClientSystemStoryCompleteStoryResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 5);
						continue;
					case 4:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_009d;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						{
							((ZoneClientSystemStoryCompleteStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_009d;
						}
						IL_009d:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
