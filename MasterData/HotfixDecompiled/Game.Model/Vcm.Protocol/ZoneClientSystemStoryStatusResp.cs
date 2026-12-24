namespace Vcm.Protocol
{
	public sealed class ZoneClientSystemStoryStatusResp : IMessage<ZoneClientSystemStoryStatusResp>, IMessage, IEquatable<ZoneClientSystemStoryStatusResp>, IDeepCloneable<ZoneClientSystemStoryStatusResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneClientSystemStoryStatusResp> _parser = new MessageParser<ZoneClientSystemStoryStatusResp>(() => new ZoneClientSystemStoryStatusResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneClientSystemStoryStatusResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[ExprUtility.Add((878968331), (-878968291))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneClientSystemStoryStatusResp.Descriptor;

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
		public ZoneClientSystemStoryStatusResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryStatusResp(ZoneClientSystemStoryStatusResp other)
		{
			int num = 3;
			ZoneClientSystemStoryStatusResp zoneClientSystemStoryStatusResp3 = default;
			ZoneClientSystemStoryStatusResp zoneClientSystemStoryStatusResp = default;
			object obj = default;
			while (true)
			{
				ZoneClientSystemStoryStatusResp zoneClientSystemStoryStatusResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneClientSystemStoryStatusResp2 = zoneClientSystemStoryStatusResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneClientSystemStoryStatusResp2 = zoneClientSystemStoryStatusResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneClientSystemStoryStatusResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneClientSystemStoryStatusResp = zoneClientSystemStoryStatusResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneClientSystemStoryStatusResp3 = this;
					num = 1;
				}
				else
				{
					zoneClientSystemStoryStatusResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryStatusResp Clone()
		{
			return new ZoneClientSystemStoryStatusResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneClientSystemStoryStatusResp)(this)).Equals((ZoneClientSystemStoryStatusResp)(other as ZoneClientSystemStoryStatusResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneClientSystemStoryStatusResp other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 5 : 0);
					break;
				case 5:
					num = ((!object.Equals(((ZoneClientSystemStoryStatusResp)(this)).RetInfo, ((ZoneClientSystemStoryStatusResp)(other)).RetInfo)) ? 3 : 1);
					break;
				case 1:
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
					goto IL_0028;
				case 3:
					num2 ^= ((ZoneClientSystemStoryStatusResp)(this)).RetInfo.GetHashCode();
					goto IL_0028;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0028:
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
						goto __obf_state_549_default;
			__obf_state_549_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_549_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneClientSystemStoryStatusResp)(this)).RetInfo));
				goto IL_007b;
			__obf_state_549_default:
				if (retInfo_ != null)
				{
					goto __obf_state_549_3;
				}
				goto IL_007b;
			__obf_state_549_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_549_1;
					}
					return;
				}
			IL_007b:
				goto __obf_state_549_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneClientSystemStoryStatusResp)(this)).RetInfo))));
					goto IL_009a;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_009a;
				case 2:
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
					IL_009a:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneClientSystemStoryStatusResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_550_default;
			__obf_state_550_3:
				((ZoneClientSystemStoryStatusResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0039;
			__obf_state_550_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_550_4;
				}
				goto IL_0098;
			__obf_state_550_4:
				if (retInfo_ == null)
				{
					goto __obf_state_550_3;
				}
				goto IL_0039;
			__obf_state_550_2:
				((RetInfo)(((ZoneClientSystemStoryStatusResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneClientSystemStoryStatusResp)(other)).RetInfo));
				goto IL_0098;
			__obf_state_550_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_550_2;
			IL_0098:
				goto __obf_state_550_1;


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
					case 0:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00d8;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 0);
						continue;
					case 5:
						((ZoneClientSystemStoryStatusResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00d8;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneClientSystemStoryStatusResp)(this)).RetInfo));
							break;
						}
						IL_00d8:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
