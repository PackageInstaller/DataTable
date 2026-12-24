namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionCancelResp : IMessage<ZoneCultivateCommissionCancelResp>, IMessage, IEquatable<ZoneCultivateCommissionCancelResp>, IDeepCloneable<ZoneCultivateCommissionCancelResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionCancelResp> _parser = new MessageParser<ZoneCultivateCommissionCancelResp>(() => new ZoneCultivateCommissionCancelResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionCancelResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[165];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionCancelResp.Descriptor;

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
		public ZoneCultivateCommissionCancelResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionCancelResp(ZoneCultivateCommissionCancelResp other)
		{
			int num = 2;
			ZoneCultivateCommissionCancelResp zoneCultivateCommissionCancelResp3 = default;
			ZoneCultivateCommissionCancelResp zoneCultivateCommissionCancelResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCommissionCancelResp zoneCultivateCommissionCancelResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneCultivateCommissionCancelResp2 = zoneCultivateCommissionCancelResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneCultivateCommissionCancelResp2 = zoneCultivateCommissionCancelResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneCultivateCommissionCancelResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateCommissionCancelResp = zoneCultivateCommissionCancelResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateCommissionCancelResp3 = this;
					num = 1;
				}
				else
				{
					zoneCultivateCommissionCancelResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionCancelResp Clone()
		{
			return new ZoneCultivateCommissionCancelResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionCancelResp)(this)).Equals((ZoneCultivateCommissionCancelResp)(other as ZoneCultivateCommissionCancelResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionCancelResp other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (object.Equals(((ZoneCultivateCommissionCancelResp)(this)).RetInfo, ((ZoneCultivateCommissionCancelResp)(other)).RetInfo) ? 5 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 2:
					num = ((other == this) ? 3 : 0);
					break;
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
				case 2:
					num2 ^= ((ZoneCultivateCommissionCancelResp)(this)).RetInfo.GetHashCode();
					goto IL_001e;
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
						num = 2;
						continue;
					}
					goto IL_001e;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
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
						goto __obf_state_858_default;
			__obf_state_858_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCommissionCancelResp)(this)).RetInfo));
				goto IL_004c;
			__obf_state_858_1:
				if (_unknownFields != null)
				{
					goto __obf_state_858_2;
				}
				return;
			__obf_state_858_default:
				if (retInfo_ != null)
				{
					goto __obf_state_858_0;
				}
				goto IL_004c;
			__obf_state_858_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_004c:
				goto __obf_state_858_1;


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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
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
						num = 2;
						continue;
					}
					goto IL_004c;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCommissionCancelResp)(this)).RetInfo));
						goto IL_004c;
					}
					IL_004c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionCancelResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_859_default;
			__obf_state_859_2:
				((ZoneCultivateCommissionCancelResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0062;
			__obf_state_859_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_859_1;
				}
				goto IL_0024;
			__obf_state_859_1:
				if (retInfo_ == null)
				{
					goto __obf_state_859_2;
				}
				goto IL_0062;
			__obf_state_859_4:
				((RetInfo)(((ZoneCultivateCommissionCancelResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCommissionCancelResp)(other)).RetInfo));
				goto IL_0024;
			__obf_state_859_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0062:
				goto __obf_state_859_4;
			IL_0024:
				goto __obf_state_859_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ZoneCultivateCommissionCancelResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0042;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCommissionCancelResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					case 3:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_0042;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0042:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
