namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryBadgeEditResp : IMessage<ZoneGloryMemoryBadgeEditResp>, IMessage, IEquatable<ZoneGloryMemoryBadgeEditResp>, IDeepCloneable<ZoneGloryMemoryBadgeEditResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryBadgeEditResp> _parser = new MessageParser<ZoneGloryMemoryBadgeEditResp>(() => new ZoneGloryMemoryBadgeEditResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryBadgeEditResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryBadgeEditResp.Descriptor;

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
		public ZoneGloryMemoryBadgeEditResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeEditResp(ZoneGloryMemoryBadgeEditResp other)
		{
			int num = 3;
			ZoneGloryMemoryBadgeEditResp zoneGloryMemoryBadgeEditResp3 = default;
			ZoneGloryMemoryBadgeEditResp zoneGloryMemoryBadgeEditResp = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemoryBadgeEditResp zoneGloryMemoryBadgeEditResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneGloryMemoryBadgeEditResp2 = zoneGloryMemoryBadgeEditResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneGloryMemoryBadgeEditResp2 = zoneGloryMemoryBadgeEditResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneGloryMemoryBadgeEditResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGloryMemoryBadgeEditResp = zoneGloryMemoryBadgeEditResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGloryMemoryBadgeEditResp3 = this;
					num = 1;
				}
				else
				{
					zoneGloryMemoryBadgeEditResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeEditResp Clone()
		{
			return new ZoneGloryMemoryBadgeEditResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryBadgeEditResp)(this)).Equals((ZoneGloryMemoryBadgeEditResp)(other as ZoneGloryMemoryBadgeEditResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryBadgeEditResp other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 2 : 1);
					break;
				case 1:
					num = (object.Equals(((ZoneGloryMemoryBadgeEditResp)(this)).RetInfo, ((ZoneGloryMemoryBadgeEditResp)(other)).RetInfo) ? 4 : 0);
					break;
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
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryBadgeEditResp)(this)).RetInfo.GetHashCode()));
					goto IL_008d;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_008d;
					}
					IL_008d:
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
						goto __obf_state_912_default;
			__obf_state_912_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemoryBadgeEditResp)(this)).RetInfo));
				goto IL_008b;
			__obf_state_912_1:
				if (_unknownFields != null)
				{
					goto __obf_state_912_2;
				}
				return;
			__obf_state_912_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_912_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_912_3;
					}
					goto IL_008b;
				}
			IL_008b:
				goto __obf_state_912_1;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemoryBadgeEditResp)(this)).RetInfo));
					goto IL_002b;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_002b;
					}
					IL_002b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryBadgeEditResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_913_default;
			__obf_state_913_2:
				if (retInfo_ == null)
				{
					goto __obf_state_913_3;
				}
				goto IL_0033;
			__obf_state_913_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_913_2;
				}
				goto IL_004e;
			__obf_state_913_1:
				((RetInfo)(((ZoneGloryMemoryBadgeEditResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGloryMemoryBadgeEditResp)(other)).RetInfo));
				goto IL_004e;
			__obf_state_913_3:
				((ZoneGloryMemoryBadgeEditResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0033;
			__obf_state_913_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_913_1;
			IL_004e:
				goto __obf_state_913_0;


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
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 4:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00a9;
					case 1:
						((ZoneGloryMemoryBadgeEditResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00a9;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 3);
						continue;
					case 0:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemoryBadgeEditResp)(this)).RetInfo));
							break;
						}
						IL_00a9:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
