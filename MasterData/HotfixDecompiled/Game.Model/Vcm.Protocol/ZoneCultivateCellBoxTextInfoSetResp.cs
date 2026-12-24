namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCellBoxTextInfoSetResp : IMessage<ZoneCultivateCellBoxTextInfoSetResp>, IMessage, IEquatable<ZoneCultivateCellBoxTextInfoSetResp>, IDeepCloneable<ZoneCultivateCellBoxTextInfoSetResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCellBoxTextInfoSetResp> _parser = new MessageParser<ZoneCultivateCellBoxTextInfoSetResp>(() => new ZoneCultivateCellBoxTextInfoSetResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCellBoxTextInfoSetResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[90];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCellBoxTextInfoSetResp.Descriptor;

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
		public ZoneCultivateCellBoxTextInfoSetResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxTextInfoSetResp(ZoneCultivateCellBoxTextInfoSetResp other)
		{
			int num = 2;
			ZoneCultivateCellBoxTextInfoSetResp zoneCultivateCellBoxTextInfoSetResp3 = default;
			ZoneCultivateCellBoxTextInfoSetResp zoneCultivateCellBoxTextInfoSetResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCellBoxTextInfoSetResp zoneCultivateCellBoxTextInfoSetResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneCultivateCellBoxTextInfoSetResp2 = zoneCultivateCellBoxTextInfoSetResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneCultivateCellBoxTextInfoSetResp2 = zoneCultivateCellBoxTextInfoSetResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneCultivateCellBoxTextInfoSetResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateCellBoxTextInfoSetResp = zoneCultivateCellBoxTextInfoSetResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateCellBoxTextInfoSetResp3 = this;
					num = 1;
				}
				else
				{
					zoneCultivateCellBoxTextInfoSetResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxTextInfoSetResp Clone()
		{
			return new ZoneCultivateCellBoxTextInfoSetResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCellBoxTextInfoSetResp)(this)).Equals((ZoneCultivateCellBoxTextInfoSetResp)(other as ZoneCultivateCellBoxTextInfoSetResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCellBoxTextInfoSetResp other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!object.Equals(((ZoneCultivateCellBoxTextInfoSetResp)(this)).RetInfo, ((ZoneCultivateCellBoxTextInfoSetResp)(other)).RetInfo)) ? 4 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 2 : 3);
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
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
					goto IL_002e;
				case 3:
					{
						num2 ^= ((ZoneCultivateCellBoxTextInfoSetResp)(this)).RetInfo.GetHashCode();
						goto IL_002e;
					}
					IL_002e:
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
			int num = 0;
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
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCellBoxTextInfoSetResp)(this)).RetInfo));
					break;
				default:
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 2;
			}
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCellBoxTextInfoSetResp)(this)).RetInfo))));
					goto IL_00a0;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00a0;
					}
					IL_00a0:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCellBoxTextInfoSetResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_741_default;
			__obf_state_741_0:
				((ZoneCultivateCellBoxTextInfoSetResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0070;
			__obf_state_741_4:
				((RetInfo)(((ZoneCultivateCellBoxTextInfoSetResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCellBoxTextInfoSetResp)(other)).RetInfo));
				goto IL_0024;
			__obf_state_741_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_741_1;
				}
				goto IL_0024;
			__obf_state_741_1:
				if (retInfo_ == null)
				{
					goto __obf_state_741_0;
				}
				goto IL_0070;
			__obf_state_741_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0070:
				goto __obf_state_741_4;
			IL_0024:
				goto __obf_state_741_2;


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
						num = 0;
						continue;
					case 5:
						((ZoneCultivateCellBoxTextInfoSetResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00cf;
					case 4:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00cf;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCellBoxTextInfoSetResp)(this)).RetInfo));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 != (uint)(10)) ? 3 : 4);
							continue;
						}
						IL_00cf:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
