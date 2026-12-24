namespace Vcm.Protocol
{
	public sealed class ZoneCultivateMakeupPhysicalResp : IMessage<ZoneCultivateMakeupPhysicalResp>, IMessage, IEquatable<ZoneCultivateMakeupPhysicalResp>, IDeepCloneable<ZoneCultivateMakeupPhysicalResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateMakeupPhysicalResp> _parser = new MessageParser<ZoneCultivateMakeupPhysicalResp>(() => new ZoneCultivateMakeupPhysicalResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateMakeupPhysicalResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[144];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateMakeupPhysicalResp.Descriptor;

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
		public ZoneCultivateMakeupPhysicalResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMakeupPhysicalResp(ZoneCultivateMakeupPhysicalResp other)
		{
			int num = 1;
			ZoneCultivateMakeupPhysicalResp zoneCultivateMakeupPhysicalResp3 = default;
			ZoneCultivateMakeupPhysicalResp zoneCultivateMakeupPhysicalResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateMakeupPhysicalResp zoneCultivateMakeupPhysicalResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateMakeupPhysicalResp2 = zoneCultivateMakeupPhysicalResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneCultivateMakeupPhysicalResp2 = zoneCultivateMakeupPhysicalResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneCultivateMakeupPhysicalResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateMakeupPhysicalResp = zoneCultivateMakeupPhysicalResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateMakeupPhysicalResp3 = this;
					num = 3;
				}
				else
				{
					zoneCultivateMakeupPhysicalResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMakeupPhysicalResp Clone()
		{
			return new ZoneCultivateMakeupPhysicalResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateMakeupPhysicalResp)(this)).Equals((ZoneCultivateMakeupPhysicalResp)(other as ZoneCultivateMakeupPhysicalResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateMakeupPhysicalResp other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 3:
					num = ((!object.Equals(((ZoneCultivateMakeupPhysicalResp)(this)).RetInfo, ((ZoneCultivateMakeupPhysicalResp)(other)).RetInfo)) ? 5 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 4:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_007b;
				case 3:
					{
						num2 ^= ((ZoneCultivateMakeupPhysicalResp)(this)).RetInfo.GetHashCode();
						goto IL_007b;
					}
					IL_007b:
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
						goto __obf_state_821_default;
			__obf_state_821_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateMakeupPhysicalResp)(this)).RetInfo));
				goto IL_008e;
			__obf_state_821_1:
				if (_unknownFields != null)
				{
					goto __obf_state_821_2;
				}
				return;
			__obf_state_821_default:
				if (retInfo_ != null)
				{
					goto __obf_state_821_3;
				}
				goto IL_008e;
			__obf_state_821_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008e:
				goto __obf_state_821_1;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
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
						num = 3;
						continue;
					}
					goto IL_003d;
				case 3:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateMakeupPhysicalResp)(this)).RetInfo))));
						goto IL_003d;
					}
					IL_003d:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateMakeupPhysicalResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_822_default;
			__obf_state_822_1:
				((ZoneCultivateMakeupPhysicalResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0048;
			__obf_state_822_4:
				if (retInfo_ == null)
				{
					goto __obf_state_822_1;
				}
				goto IL_0048;
			__obf_state_822_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_822_4;
				}
				goto IL_0067;
			__obf_state_822_3:
				((RetInfo)(((ZoneCultivateMakeupPhysicalResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateMakeupPhysicalResp)(other)).RetInfo));
				goto IL_0067;
			__obf_state_822_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0067:
				goto __obf_state_822_0;
			IL_0048:
				goto __obf_state_822_3;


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
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneCultivateMakeupPhysicalResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_007c;
					case 4:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_007c;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateMakeupPhysicalResp)(this)).RetInfo));
						break;
					default:
						{
							num = ((num2 == (uint)(10)) ? 4 : 3);
							continue;
						}
						IL_007c:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
