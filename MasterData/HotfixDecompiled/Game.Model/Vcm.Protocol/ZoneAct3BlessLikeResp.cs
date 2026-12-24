namespace Vcm.Protocol
{
	public sealed class ZoneAct3BlessLikeResp : IMessage<ZoneAct3BlessLikeResp>, IMessage, IEquatable<ZoneAct3BlessLikeResp>, IDeepCloneable<ZoneAct3BlessLikeResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAct3BlessLikeResp> _parser = new MessageParser<ZoneAct3BlessLikeResp>(() => new ZoneAct3BlessLikeResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct3BlessLikeResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1461353317), (-1461353341))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct3BlessLikeResp.Descriptor;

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
		public ZoneAct3BlessLikeResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessLikeResp(ZoneAct3BlessLikeResp other)
		{
			int num = 2;
			ZoneAct3BlessLikeResp zoneAct3BlessLikeResp3 = default;
			ZoneAct3BlessLikeResp zoneAct3BlessLikeResp = default;
			object obj = default;
			while (true)
			{
				ZoneAct3BlessLikeResp zoneAct3BlessLikeResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneAct3BlessLikeResp2 = zoneAct3BlessLikeResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneAct3BlessLikeResp2 = zoneAct3BlessLikeResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneAct3BlessLikeResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneAct3BlessLikeResp = zoneAct3BlessLikeResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneAct3BlessLikeResp3 = this;
					num = 1;
				}
				else
				{
					zoneAct3BlessLikeResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessLikeResp Clone()
		{
			return new ZoneAct3BlessLikeResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct3BlessLikeResp)(this)).Equals((ZoneAct3BlessLikeResp)(other as ZoneAct3BlessLikeResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct3BlessLikeResp other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((!object.Equals(((ZoneAct3BlessLikeResp)(this)).RetInfo, ((ZoneAct3BlessLikeResp)(other)).RetInfo)) ? 3 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 ^= ((ZoneAct3BlessLikeResp)(this)).RetInfo.GetHashCode();
					goto IL_001e;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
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
						goto __obf_state_372_default;
			__obf_state_372_default:
				if (retInfo_ != null)
				{
					goto __obf_state_372_1;
				}
				goto IL_0030;
			__obf_state_372_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct3BlessLikeResp)(this)).RetInfo));
				goto IL_0030;
			__obf_state_372_2:
				if (_unknownFields != null)
				{
					goto __obf_state_372_3;
				}
				return;
			__obf_state_372_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0030:
				goto __obf_state_372_2;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0045;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct3BlessLikeResp)(this)).RetInfo));
						goto IL_0045;
					}
					IL_0045:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct3BlessLikeResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_373_default;
			__obf_state_373_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_373_1;
				}
				goto IL_0055;
			__obf_state_373_2:
				((ZoneAct3BlessLikeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0088;
			__obf_state_373_0:
				((RetInfo)(((ZoneAct3BlessLikeResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAct3BlessLikeResp)(other)).RetInfo));
				goto IL_0055;
			__obf_state_373_1:
				if (retInfo_ == null)
				{
					goto __obf_state_373_2;
				}
				goto IL_0088;
			__obf_state_373_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0055:
				goto __obf_state_373_3;
			IL_0088:
				goto __obf_state_373_0;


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
					case 2:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_002b;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct3BlessLikeResp)(this)).RetInfo));
						break;
					case 3:
						((ZoneAct3BlessLikeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_002b;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					case 1:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_002b:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
