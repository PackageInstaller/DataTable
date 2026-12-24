namespace Vcm.Protocol
{
	public sealed class ZoneVtuberSetStoryInfoResp : IMessage<ZoneVtuberSetStoryInfoResp>, IMessage, IEquatable<ZoneVtuberSetStoryInfoResp>, IDeepCloneable<ZoneVtuberSetStoryInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneVtuberSetStoryInfoResp> _parser = new MessageParser<ZoneVtuberSetStoryInfoResp>(() => new ZoneVtuberSetStoryInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberSetStoryInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2145438344), (2145438343))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberSetStoryInfoResp.Descriptor;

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
		public ZoneVtuberSetStoryInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberSetStoryInfoResp(ZoneVtuberSetStoryInfoResp other)
		{
			int num = 3;
			ZoneVtuberSetStoryInfoResp zoneVtuberSetStoryInfoResp3 = default;
			ZoneVtuberSetStoryInfoResp zoneVtuberSetStoryInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneVtuberSetStoryInfoResp zoneVtuberSetStoryInfoResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneVtuberSetStoryInfoResp2 = zoneVtuberSetStoryInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneVtuberSetStoryInfoResp2 = zoneVtuberSetStoryInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneVtuberSetStoryInfoResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneVtuberSetStoryInfoResp = zoneVtuberSetStoryInfoResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneVtuberSetStoryInfoResp3 = this;
					num = 1;
				}
				else
				{
					zoneVtuberSetStoryInfoResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberSetStoryInfoResp Clone()
		{
			return new ZoneVtuberSetStoryInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberSetStoryInfoResp)(this)).Equals((ZoneVtuberSetStoryInfoResp)(other as ZoneVtuberSetStoryInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberSetStoryInfoResp other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((!object.Equals(((ZoneVtuberSetStoryInfoResp)(this)).RetInfo, ((ZoneVtuberSetStoryInfoResp)(other)).RetInfo)) ? 3 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 1 : 2);
					break;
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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneVtuberSetStoryInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_0038;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0038;
					}
					IL_0038:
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
						goto __obf_state_1167_default;
			__obf_state_1167_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1167_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1167_1;
				}
				goto IL_0083;
			__obf_state_1167_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneVtuberSetStoryInfoResp)(this)).RetInfo));
				goto IL_0083;
			__obf_state_1167_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1167_3;
					}
					return;
				}
			IL_0083:
				goto __obf_state_1167_2;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneVtuberSetStoryInfoResp)(this)).RetInfo))));
					goto IL_002b;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_002b;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_002b:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberSetStoryInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1168_default;
			__obf_state_1168_1:
				if (retInfo_ == null)
				{
					goto __obf_state_1168_3;
				}
				goto IL_008a;
			__obf_state_1168_2:
				((RetInfo)(((ZoneVtuberSetStoryInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneVtuberSetStoryInfoResp)(other)).RetInfo));
				goto IL_0024;
			__obf_state_1168_3:
				((ZoneVtuberSetStoryInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_008a;
			__obf_state_1168_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1168_1;
				}
				goto IL_0024;
			__obf_state_1168_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008a:
				goto __obf_state_1168_2;
			IL_0024:
				goto __obf_state_1168_4;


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
						num = 0;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 5);
						continue;
					case 4:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_002b;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneVtuberSetStoryInfoResp)(this)).RetInfo));
						break;
					case 3:
						{
							((ZoneVtuberSetStoryInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_002b;
						}
						IL_002b:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
