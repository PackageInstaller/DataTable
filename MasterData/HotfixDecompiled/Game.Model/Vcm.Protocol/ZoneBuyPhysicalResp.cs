namespace Vcm.Protocol
{
	public sealed class ZoneBuyPhysicalResp : IMessage<ZoneBuyPhysicalResp>, IMessage, IEquatable<ZoneBuyPhysicalResp>, IDeepCloneable<ZoneBuyPhysicalResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneBuyPhysicalResp> _parser = new MessageParser<ZoneBuyPhysicalResp>(() => new ZoneBuyPhysicalResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AwardNotifyFieldNumber = 2;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneBuyPhysicalResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[33];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneBuyPhysicalResp.Descriptor;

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
		public AwardNotify AwardNotify
		{
			get
			{
				return awardNotify_;
			}
			set
			{
				awardNotify_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneBuyPhysicalResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneBuyPhysicalResp(ZoneBuyPhysicalResp other)
		{
			int num = 1;
			ZoneBuyPhysicalResp zoneBuyPhysicalResp5 = default;
			ZoneBuyPhysicalResp zoneBuyPhysicalResp3 = default;
			ZoneBuyPhysicalResp zoneBuyPhysicalResp4 = default;
			object obj3 = default;
			ZoneBuyPhysicalResp zoneBuyPhysicalResp = default;
			object obj = default;
			while (true)
			{
				ZoneBuyPhysicalResp zoneBuyPhysicalResp6;
				object obj4;
				ZoneBuyPhysicalResp zoneBuyPhysicalResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneBuyPhysicalResp6 = zoneBuyPhysicalResp5;
					obj4 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_00c7;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneBuyPhysicalResp3 = this;
						num = 6;
					}
					else
					{
						zoneBuyPhysicalResp3 = this;
						num = 2;
					}
					break;
				case 4:
					zoneBuyPhysicalResp6 = zoneBuyPhysicalResp5;
					obj4 = null;
					goto IL_00c7;
				case 6:
					zoneBuyPhysicalResp2 = zoneBuyPhysicalResp3;
					obj2 = null;
					goto IL_00a0;
				case 5:
					zoneBuyPhysicalResp4.retInfo_ = (RetInfo)obj3;
					if (other.awardNotify_ == null)
					{
						zoneBuyPhysicalResp5 = this;
						num = 4;
					}
					else
					{
						zoneBuyPhysicalResp5 = this;
						num = 3;
					}
					break;
				case 2:
					zoneBuyPhysicalResp2 = zoneBuyPhysicalResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 0:
					{
						zoneBuyPhysicalResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c7:
					obj = obj4;
					zoneBuyPhysicalResp = zoneBuyPhysicalResp6;
					num = 0;
					break;
					IL_00a0:
					obj3 = obj2;
					zoneBuyPhysicalResp4 = zoneBuyPhysicalResp2;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneBuyPhysicalResp Clone()
		{
			return new ZoneBuyPhysicalResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneBuyPhysicalResp)(this)).Equals((ZoneBuyPhysicalResp)(other as ZoneBuyPhysicalResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneBuyPhysicalResp other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 3 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((ZoneBuyPhysicalResp)(this)).RetInfo, ((ZoneBuyPhysicalResp)(other)).RetInfo) ? 6 : 2);
					break;
				case 6:
					num = (object.Equals(((ZoneBuyPhysicalResp)(this)).AwardNotify, ((ZoneBuyPhysicalResp)(other)).AwardNotify) ? 4 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneBuyPhysicalResp)(this)).RetInfo.GetHashCode()));
					goto IL_005a;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (awardNotify_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_006a;
				case 4:
					num2 ^= ((ZoneBuyPhysicalResp)(this)).AwardNotify.GetHashCode();
					goto IL_006a;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_005a;
					}
					IL_005a:
					num = 5;
					continue;
					IL_006a:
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
						goto __obf_state_537_default;
			__obf_state_537_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneBuyPhysicalResp)(this)).RetInfo));
				goto IL_00a5;
			__obf_state_537_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneBuyPhysicalResp)(this)).AwardNotify));
				goto IL_00da;
			__obf_state_537_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_537_2:
				if (_unknownFields != null)
				{
					goto __obf_state_537_0;
				}
				return;
			__obf_state_537_default:
				if (retInfo_ != null)
				{
					goto __obf_state_537_1;
				}
				goto IL_00a5;
			__obf_state_537_5:
				{
					if (awardNotify_ != null)
					{
						goto __obf_state_537_3;
					}
					goto IL_00da;
				}
			IL_00da:
				goto __obf_state_537_2;
			IL_00a5:
				goto __obf_state_537_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneBuyPhysicalResp)(this)).AwardNotify));
					goto IL_0109;
				case 2:
					if (awardNotify_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0109;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00f1;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneBuyPhysicalResp)(this)).RetInfo))))));
					goto IL_00f1;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0109:
					num = 5;
					continue;
					IL_00f1:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneBuyPhysicalResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_538_default;
			__obf_state_538_0:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_538_2;
				}
				goto IL_00e2;
			__obf_state_538_7:
				((AwardNotify)(((ZoneBuyPhysicalResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneBuyPhysicalResp)(other)).AwardNotify));
				goto IL_00e2;
			__obf_state_538_3:
				((ZoneBuyPhysicalResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00fa;
			__obf_state_538_6:
				((ZoneBuyPhysicalResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0128;
			__obf_state_538_5:
				((RetInfo)(((ZoneBuyPhysicalResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneBuyPhysicalResp)(other)).RetInfo));
				goto IL_0105;
			__obf_state_538_2:
				if (awardNotify_ == null)
				{
					goto __obf_state_538_6;
				}
				goto IL_0128;
			__obf_state_538_4:
				if (retInfo_ == null)
				{
					goto __obf_state_538_3;
				}
				goto IL_00fa;
			__obf_state_538_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_538_4;
				}
				goto IL_0105;
			__obf_state_538_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e2:
				goto __obf_state_538_8;
			IL_0105:
				goto __obf_state_538_0;
			IL_0128:
				goto __obf_state_538_7;
			IL_00fa:
				goto __obf_state_538_5;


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
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneBuyPhysicalResp)(this)).RetInfo));
						break;
					case 0:
						if (awardNotify_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_0078;
					case 9:
						num = ((num2 != (uint)18) ? 7 : 0);
						continue;
					case 4:
						((ZoneBuyPhysicalResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_0078;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 6:
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_00f0;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneBuyPhysicalResp)(this)).AwardNotify));
						break;
					case 8:
						((ZoneBuyPhysicalResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00f0;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 == (uint)(10)) ? 6 : 9);
							continue;
						}
						IL_0078:
						num = 5;
						continue;
						IL_00f0:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
