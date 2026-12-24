namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCellBoxSetResp : IMessage<ZoneCultivateCellBoxSetResp>, IMessage, IEquatable<ZoneCultivateCellBoxSetResp>, IDeepCloneable<ZoneCultivateCellBoxSetResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCellBoxSetResp> _parser = new MessageParser<ZoneCultivateCellBoxSetResp>(() => new ZoneCultivateCellBoxSetResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCellBoxSetResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[88];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCellBoxSetResp.Descriptor;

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
		public ZoneCultivateCellBoxSetResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxSetResp(ZoneCultivateCellBoxSetResp other)
		{
			int num = 3;
			ZoneCultivateCellBoxSetResp zoneCultivateCellBoxSetResp3 = default;
			ZoneCultivateCellBoxSetResp zoneCultivateCellBoxSetResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCellBoxSetResp zoneCultivateCellBoxSetResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateCellBoxSetResp2 = zoneCultivateCellBoxSetResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneCultivateCellBoxSetResp2 = zoneCultivateCellBoxSetResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneCultivateCellBoxSetResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateCellBoxSetResp = zoneCultivateCellBoxSetResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateCellBoxSetResp3 = this;
					num = 1;
				}
				else
				{
					zoneCultivateCellBoxSetResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxSetResp Clone()
		{
			return new ZoneCultivateCellBoxSetResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCellBoxSetResp)(this)).Equals((ZoneCultivateCellBoxSetResp)(other as ZoneCultivateCellBoxSetResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCellBoxSetResp other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 5:
					num = (object.Equals(((ZoneCultivateCellBoxSetResp)(this)).RetInfo, ((ZoneCultivateCellBoxSetResp)(other)).RetInfo) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0040;
				case 0:
					{
						num2 ^= ((ZoneCultivateCellBoxSetResp)(this)).RetInfo.GetHashCode();
						goto IL_0040;
					}
					IL_0040:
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
						goto __obf_state_739_default;
			__obf_state_739_1:
				if (_unknownFields != null)
				{
					goto __obf_state_739_2;
				}
				return;
			__obf_state_739_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_739_default:
				if (retInfo_ != null)
				{
					goto __obf_state_739_0;
				}
				goto IL_003b;
			__obf_state_739_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCellBoxSetResp)(this)).RetInfo));
					goto IL_003b;
				}
			IL_003b:
				goto __obf_state_739_1;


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
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCellBoxSetResp)(this)).RetInfo))));
					goto IL_0055;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0055;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0055:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCellBoxSetResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_740_default;
			__obf_state_740_2:
				if (retInfo_ == null)
				{
					goto __obf_state_740_3;
				}
				goto IL_0080;
			__obf_state_740_1:
				((RetInfo)(((ZoneCultivateCellBoxSetResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCellBoxSetResp)(other)).RetInfo));
				goto IL_0034;
			__obf_state_740_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_740_2;
				}
				goto IL_0034;
			__obf_state_740_3:
				((ZoneCultivateCellBoxSetResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0080;
			__obf_state_740_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_740_1;
			IL_0034:
				goto __obf_state_740_4;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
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
						goto IL_0028;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCellBoxSetResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 4);
						continue;
					case 1:
						{
							((ZoneCultivateCellBoxSetResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_0028;
						}
						IL_0028:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
