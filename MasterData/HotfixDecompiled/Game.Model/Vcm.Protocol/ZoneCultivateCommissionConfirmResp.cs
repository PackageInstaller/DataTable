namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCommissionConfirmResp : IMessage<ZoneCultivateCommissionConfirmResp>, IMessage, IEquatable<ZoneCultivateCommissionConfirmResp>, IDeepCloneable<ZoneCultivateCommissionConfirmResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCommissionConfirmResp> _parser = new MessageParser<ZoneCultivateCommissionConfirmResp>(() => new ZoneCultivateCommissionConfirmResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCommissionConfirmResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[167];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCommissionConfirmResp.Descriptor;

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
		public ZoneCultivateCommissionConfirmResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionConfirmResp(ZoneCultivateCommissionConfirmResp other)
		{
			int num = 1;
			ZoneCultivateCommissionConfirmResp zoneCultivateCommissionConfirmResp3 = default;
			ZoneCultivateCommissionConfirmResp zoneCultivateCommissionConfirmResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCommissionConfirmResp zoneCultivateCommissionConfirmResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCultivateCommissionConfirmResp2 = zoneCultivateCommissionConfirmResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneCultivateCommissionConfirmResp2 = zoneCultivateCommissionConfirmResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneCultivateCommissionConfirmResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateCommissionConfirmResp = zoneCultivateCommissionConfirmResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateCommissionConfirmResp3 = this;
					num = 0;
				}
				else
				{
					zoneCultivateCommissionConfirmResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCommissionConfirmResp Clone()
		{
			return new ZoneCultivateCommissionConfirmResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCommissionConfirmResp)(this)).Equals((ZoneCultivateCommissionConfirmResp)(other as ZoneCultivateCommissionConfirmResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCommissionConfirmResp other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 1 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!object.Equals(((ZoneCultivateCommissionConfirmResp)(this)).RetInfo, ((ZoneCultivateCommissionConfirmResp)(other)).RetInfo)) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0045;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((ZoneCultivateCommissionConfirmResp)(this)).RetInfo.GetHashCode();
					goto IL_0045;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0045:
					num = 3;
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
						goto __obf_state_862_default;
			__obf_state_862_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_862_default:
				if (retInfo_ != null)
				{
					goto __obf_state_862_0;
				}
				goto IL_0081;
			__obf_state_862_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCommissionConfirmResp)(this)).RetInfo));
				goto IL_0081;
			__obf_state_862_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_862_1;
					}
					return;
				}
			IL_0081:
				goto __obf_state_862_3;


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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCommissionConfirmResp)(this)).RetInfo))));
					goto IL_001e;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCommissionConfirmResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_863_default;
			__obf_state_863_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_863_3;
				}
				goto IL_0054;
			__obf_state_863_3:
				if (retInfo_ == null)
				{
					goto __obf_state_863_2;
				}
				goto IL_0036;
			__obf_state_863_2:
				((ZoneCultivateCommissionConfirmResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0036;
			__obf_state_863_0:
				((RetInfo)(((ZoneCultivateCommissionConfirmResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCommissionConfirmResp)(other)).RetInfo));
				goto IL_0054;
			__obf_state_863_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_863_1;
			IL_0036:
				goto __obf_state_863_0;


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
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCommissionConfirmResp)(this)).RetInfo));
						break;
					case 1:
						((ZoneCultivateCommissionConfirmResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00be;
					default:
						num = ((num2 != (uint)(10)) ? 4 : 5);
						continue;
					case 5:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00be;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00be:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
