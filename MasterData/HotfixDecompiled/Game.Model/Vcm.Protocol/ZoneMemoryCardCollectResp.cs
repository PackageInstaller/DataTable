namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardCollectResp : IMessage<ZoneMemoryCardCollectResp>, IMessage, IEquatable<ZoneMemoryCardCollectResp>, IDeepCloneable<ZoneMemoryCardCollectResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardCollectResp> _parser = new MessageParser<ZoneMemoryCardCollectResp>(() => new ZoneMemoryCardCollectResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardCollectResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardCollectResp.Descriptor;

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
		public ZoneMemoryCardCollectResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardCollectResp(ZoneMemoryCardCollectResp other)
		{
			int num = 0;
			ZoneMemoryCardCollectResp zoneMemoryCardCollectResp3 = default;
			ZoneMemoryCardCollectResp zoneMemoryCardCollectResp = default;
			object obj = default;
			while (true)
			{
				ZoneMemoryCardCollectResp zoneMemoryCardCollectResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneMemoryCardCollectResp2 = zoneMemoryCardCollectResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneMemoryCardCollectResp2 = zoneMemoryCardCollectResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneMemoryCardCollectResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMemoryCardCollectResp = zoneMemoryCardCollectResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMemoryCardCollectResp3 = this;
					num = 1;
				}
				else
				{
					zoneMemoryCardCollectResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardCollectResp Clone()
		{
			return new ZoneMemoryCardCollectResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardCollectResp)(this)).Equals((ZoneMemoryCardCollectResp)(other as ZoneMemoryCardCollectResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardCollectResp other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = (object.Equals(((ZoneMemoryCardCollectResp)(this)).RetInfo, ((ZoneMemoryCardCollectResp)(other)).RetInfo) ? 4 : 2);
					break;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				default:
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
				case 3:
					num2 ^= ((ZoneMemoryCardCollectResp)(this)).RetInfo.GetHashCode();
					goto IL_007b;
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
						num = 3;
						continue;
					}
					goto IL_007b;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_007b:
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
						goto __obf_state_992_default;
			__obf_state_992_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMemoryCardCollectResp)(this)).RetInfo));
				goto IL_008e;
			__obf_state_992_2:
				if (_unknownFields != null)
				{
					goto __obf_state_992_1;
				}
				return;
			__obf_state_992_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_992_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_992_3;
					}
					goto IL_008e;
				}
			IL_008e:
				goto __obf_state_992_2;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMemoryCardCollectResp)(this)).RetInfo));
					goto IL_001e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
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
		public void MergeFrom(ZoneMemoryCardCollectResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_993_default;
			__obf_state_993_1:
				((ZoneMemoryCardCollectResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_006b;
			__obf_state_993_2:
				if (retInfo_ == null)
				{
					goto __obf_state_993_1;
				}
				goto IL_006b;
			__obf_state_993_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_993_2;
				}
				goto IL_0024;
			__obf_state_993_4:
				((RetInfo)(((ZoneMemoryCardCollectResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMemoryCardCollectResp)(other)).RetInfo));
				goto IL_0024;
			__obf_state_993_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_993_0;
			IL_006b:
				goto __obf_state_993_4;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 5 : 2);
						continue;
					case 2:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_006e;
					case 1:
						((ZoneMemoryCardCollectResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_006e;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMemoryCardCollectResp)(this)).RetInfo));
						break;
					case 4:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 0;
								continue;
							}
							return;
						}
						IL_006e:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
