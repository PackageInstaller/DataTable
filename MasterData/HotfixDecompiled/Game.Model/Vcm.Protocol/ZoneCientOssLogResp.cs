namespace Vcm.Protocol
{
	public sealed class ZoneCientOssLogResp : IMessage<ZoneCientOssLogResp>, IMessage, IEquatable<ZoneCientOssLogResp>, IDeepCloneable<ZoneCientOssLogResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCientOssLogResp> _parser = new MessageParser<ZoneCientOssLogResp>(() => new ZoneCientOssLogResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCientOssLogResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1468429859), (1466438143))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCientOssLogResp.Descriptor;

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
		public ZoneCientOssLogResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCientOssLogResp(ZoneCientOssLogResp other)
		{
			int num = 3;
			ZoneCientOssLogResp zoneCientOssLogResp3 = default;
			ZoneCientOssLogResp zoneCientOssLogResp = default;
			object obj = default;
			while (true)
			{
				ZoneCientOssLogResp zoneCientOssLogResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCientOssLogResp2 = zoneCientOssLogResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneCientOssLogResp2 = zoneCientOssLogResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneCientOssLogResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCientOssLogResp = zoneCientOssLogResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCientOssLogResp3 = this;
					num = 1;
				}
				else
				{
					zoneCientOssLogResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCientOssLogResp Clone()
		{
			return new ZoneCientOssLogResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCientOssLogResp)(this)).Equals((ZoneCientOssLogResp)(other as ZoneCientOssLogResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCientOssLogResp other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (object.Equals(((ZoneCientOssLogResp)(this)).RetInfo, ((ZoneCientOssLogResp)(other)).RetInfo) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 1 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 5:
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
						num = 2;
						continue;
					}
					goto IL_0046;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCientOssLogResp)(this)).RetInfo.GetHashCode()));
						goto IL_0046;
					}
					IL_0046:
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
						goto __obf_state_541_default;
			__obf_state_541_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_541_2:
				if (_unknownFields != null)
				{
					goto __obf_state_541_1;
				}
				return;
			__obf_state_541_default:
				if (retInfo_ != null)
				{
					goto __obf_state_541_0;
				}
				goto IL_001e;
			__obf_state_541_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCientOssLogResp)(this)).RetInfo));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_541_2;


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
					goto IL_001e;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCientOssLogResp)(this)).RetInfo))));
					goto IL_001e;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCientOssLogResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_542_default;
			__obf_state_542_3:
				((ZoneCientOssLogResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_002f;
			__obf_state_542_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_542_1;
				}
				goto IL_0027;
			__obf_state_542_1:
				if (retInfo_ == null)
				{
					goto __obf_state_542_3;
				}
				goto IL_002f;
			__obf_state_542_2:
				((RetInfo)(((ZoneCientOssLogResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCientOssLogResp)(other)).RetInfo));
				goto IL_0027;
			__obf_state_542_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_542_2;
			IL_0027:
				goto __obf_state_542_0;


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
					case 2:
						((ZoneCientOssLogResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0088;
					case 4:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0088;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCientOssLogResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 4);
						continue;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
							{
								return;
							}
							num = 1;
							continue;
						}
						IL_0088:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
