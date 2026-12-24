namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSettleResp : IMessage<ZoneCultivateSettleResp>, IMessage, IEquatable<ZoneCultivateSettleResp>, IDeepCloneable<ZoneCultivateSettleResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSettleResp> _parser = new MessageParser<ZoneCultivateSettleResp>(() => new ZoneCultivateSettleResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSettleResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[60];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSettleResp.Descriptor;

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
		public ZoneCultivateSettleResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSettleResp(ZoneCultivateSettleResp other)
		{
			int num = 1;
			ZoneCultivateSettleResp zoneCultivateSettleResp3 = default;
			ZoneCultivateSettleResp zoneCultivateSettleResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateSettleResp zoneCultivateSettleResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateSettleResp2 = zoneCultivateSettleResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneCultivateSettleResp2 = zoneCultivateSettleResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneCultivateSettleResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateSettleResp = zoneCultivateSettleResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateSettleResp3 = this;
					num = 2;
				}
				else
				{
					zoneCultivateSettleResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSettleResp Clone()
		{
			return new ZoneCultivateSettleResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSettleResp)(this)).Equals((ZoneCultivateSettleResp)(other as ZoneCultivateSettleResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSettleResp other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 5 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneCultivateSettleResp)(this)).RetInfo, ((ZoneCultivateSettleResp)(other)).RetInfo) ? 1 : 4);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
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
					goto IL_001e;
				case 0:
					{
						num2 ^= ((ZoneCultivateSettleResp)(this)).RetInfo.GetHashCode();
						goto IL_001e;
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
						goto __obf_state_706_default;
			__obf_state_706_default:
				if (retInfo_ != null)
				{
					goto __obf_state_706_0;
				}
				goto IL_0030;
			__obf_state_706_1:
				if (_unknownFields != null)
				{
					goto __obf_state_706_2;
				}
				return;
			__obf_state_706_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_706_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateSettleResp)(this)).RetInfo));
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_706_1;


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
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_004e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateSettleResp)(this)).RetInfo))));
					goto IL_004e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_004e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSettleResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_707_default;
			__obf_state_707_0:
				((RetInfo)(((ZoneCultivateSettleResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateSettleResp)(other)).RetInfo));
				goto IL_0064;
			__obf_state_707_2:
				((ZoneCultivateSettleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0024;
			__obf_state_707_4:
				if (retInfo_ == null)
				{
					goto __obf_state_707_2;
				}
				goto IL_0024;
			__obf_state_707_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_707_4;
				}
				goto IL_0064;
			__obf_state_707_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0064:
				goto __obf_state_707_3;
			IL_0024:
				goto __obf_state_707_0;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						((ZoneCultivateSettleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00c9;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 0);
						continue;
					case 4:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00c9;
					case 3:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateSettleResp)(this)).RetInfo));
							break;
						}
						IL_00c9:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
