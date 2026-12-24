namespace Vcm.Protocol
{
	public sealed class ZoneAntiDataReportResp : IMessage<ZoneAntiDataReportResp>, IMessage, IEquatable<ZoneAntiDataReportResp>, IDeepCloneable<ZoneAntiDataReportResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAntiDataReportResp> _parser = new MessageParser<ZoneAntiDataReportResp>(() => new ZoneAntiDataReportResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAntiDataReportResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[54];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAntiDataReportResp.Descriptor;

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
		public ZoneAntiDataReportResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAntiDataReportResp(ZoneAntiDataReportResp other)
		{
			int num = 3;
			ZoneAntiDataReportResp zoneAntiDataReportResp3 = default;
			ZoneAntiDataReportResp zoneAntiDataReportResp = default;
			object obj = default;
			while (true)
			{
				ZoneAntiDataReportResp zoneAntiDataReportResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneAntiDataReportResp2 = zoneAntiDataReportResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneAntiDataReportResp2 = zoneAntiDataReportResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneAntiDataReportResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneAntiDataReportResp = zoneAntiDataReportResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneAntiDataReportResp3 = this;
					num = 2;
				}
				else
				{
					zoneAntiDataReportResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAntiDataReportResp Clone()
		{
			return new ZoneAntiDataReportResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAntiDataReportResp)(this)).Equals((ZoneAntiDataReportResp)(other as ZoneAntiDataReportResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAntiDataReportResp other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = ((!object.Equals(((ZoneAntiDataReportResp)(this)).RetInfo, ((ZoneAntiDataReportResp)(other)).RetInfo)) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 2);
					break;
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneAntiDataReportResp)(this)).RetInfo.GetHashCode();
					goto IL_0045;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0045;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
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
						goto __obf_state_573_default;
			__obf_state_573_default:
				if (retInfo_ != null)
				{
					goto __obf_state_573_0;
				}
				goto IL_0038;
			__obf_state_573_2:
				if (_unknownFields != null)
				{
					goto __obf_state_573_1;
				}
				return;
			__obf_state_573_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAntiDataReportResp)(this)).RetInfo));
				goto IL_0038;
			__obf_state_573_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0038:
				goto __obf_state_573_2;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAntiDataReportResp)(this)).RetInfo));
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
		public void MergeFrom(ZoneAntiDataReportResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_574_default;
			__obf_state_574_1:
				((RetInfo)(((ZoneAntiDataReportResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAntiDataReportResp)(other)).RetInfo));
				goto IL_005b;
			__obf_state_574_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_574_4;
				}
				goto IL_005b;
			__obf_state_574_4:
				if (retInfo_ == null)
				{
					goto __obf_state_574_3;
				}
				goto IL_004b;
			__obf_state_574_3:
				((ZoneAntiDataReportResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_004b;
			__obf_state_574_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004b:
				goto __obf_state_574_1;
			IL_005b:
				goto __obf_state_574_2;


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
						((ZoneAntiDataReportResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00bc;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 4);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_00bc;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAntiDataReportResp)(this)).RetInfo));
						break;
					case 1:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 5;
								continue;
							}
							return;
						}
						IL_00bc:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
