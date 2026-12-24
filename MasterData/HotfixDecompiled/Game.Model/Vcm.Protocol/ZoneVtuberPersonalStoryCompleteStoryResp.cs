namespace Vcm.Protocol
{
	public sealed class ZoneVtuberPersonalStoryCompleteStoryResp : IMessage<ZoneVtuberPersonalStoryCompleteStoryResp>, IMessage, IEquatable<ZoneVtuberPersonalStoryCompleteStoryResp>, IDeepCloneable<ZoneVtuberPersonalStoryCompleteStoryResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberPersonalStoryCompleteStoryResp> _parser = new MessageParser<ZoneVtuberPersonalStoryCompleteStoryResp>(() => new ZoneVtuberPersonalStoryCompleteStoryResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberPersonalStoryCompleteStoryResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberPersonalStoryCompleteStoryResp.Descriptor;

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
		public ZoneVtuberPersonalStoryCompleteStoryResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberPersonalStoryCompleteStoryResp(ZoneVtuberPersonalStoryCompleteStoryResp other)
		{
			int num = 2;
			ZoneVtuberPersonalStoryCompleteStoryResp zoneVtuberPersonalStoryCompleteStoryResp3 = default;
			ZoneVtuberPersonalStoryCompleteStoryResp zoneVtuberPersonalStoryCompleteStoryResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberPersonalStoryCompleteStoryResp zoneVtuberPersonalStoryCompleteStoryResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneVtuberPersonalStoryCompleteStoryResp2 = zoneVtuberPersonalStoryCompleteStoryResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneVtuberPersonalStoryCompleteStoryResp2 = zoneVtuberPersonalStoryCompleteStoryResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneVtuberPersonalStoryCompleteStoryResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneVtuberPersonalStoryCompleteStoryResp = zoneVtuberPersonalStoryCompleteStoryResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneVtuberPersonalStoryCompleteStoryResp3 = this;
					num = 0;
				}
				else
				{
					zoneVtuberPersonalStoryCompleteStoryResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberPersonalStoryCompleteStoryResp Clone()
		{
			return new ZoneVtuberPersonalStoryCompleteStoryResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberPersonalStoryCompleteStoryResp)(this)).Equals((ZoneVtuberPersonalStoryCompleteStoryResp)(other as ZoneVtuberPersonalStoryCompleteStoryResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberPersonalStoryCompleteStoryResp other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((!object.Equals(((ZoneVtuberPersonalStoryCompleteStoryResp)(this)).RetInfo, ((ZoneVtuberPersonalStoryCompleteStoryResp)(other)).RetInfo)) ? 3 : 0);
					break;
				case 4:
					num = ((other != this) ? 2 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberPersonalStoryCompleteStoryResp)(this)).RetInfo.GetHashCode()));
					goto IL_008d;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_008d;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_008d:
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
						goto __obf_state_1181_default;
			__obf_state_1181_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberPersonalStoryCompleteStoryResp)(this)).RetInfo));
				goto IL_0097;
			__obf_state_1181_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1181_3;
				}
				goto IL_0097;
			__obf_state_1181_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1181_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1181_1;
					}
					return;
				}
			IL_0097:
				goto __obf_state_1181_0;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0063;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberPersonalStoryCompleteStoryResp)(this)).RetInfo));
						goto IL_0063;
					}
					IL_0063:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberPersonalStoryCompleteStoryResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1182_default;
			__obf_state_1182_2:
				((RetInfo)(((ZoneVtuberPersonalStoryCompleteStoryResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberPersonalStoryCompleteStoryResp)(other)).RetInfo));
				goto IL_0038;
			__obf_state_1182_0:
				((ZoneVtuberPersonalStoryCompleteStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0095;
			__obf_state_1182_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1182_3;
				}
				goto IL_0038;
			__obf_state_1182_3:
				if (retInfo_ == null)
				{
					goto __obf_state_1182_0;
				}
				goto IL_0095;
			__obf_state_1182_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_1182_4;
			IL_0095:
				goto __obf_state_1182_2;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((ZoneVtuberPersonalStoryCompleteStoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0032;
					default:
						num = ((num2 != (uint)(10)) ? 4 : 0);
						continue;
					case 0:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0032;
					case 3:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberPersonalStoryCompleteStoryResp)(this)).RetInfo));
							break;
						}
						IL_0032:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
