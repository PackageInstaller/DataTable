namespace Vcm.Protocol
{
	public sealed class ZoneAceJudgeTextResp : IMessage<ZoneAceJudgeTextResp>, IMessage, IEquatable<ZoneAceJudgeTextResp>, IDeepCloneable<ZoneAceJudgeTextResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAceJudgeTextResp> _parser = new MessageParser<ZoneAceJudgeTextResp>(() => new ZoneAceJudgeTextResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int FilterTextFieldNumber = 2;

		private string filterText_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAceJudgeTextResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[2107430259 ^ 0x7D9CD543];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAceJudgeTextResp.Descriptor;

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
		public string FilterText
		{
			get
			{
				return filterText_;
			}
			set
			{
				filterText_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneAceJudgeTextResp()
		{
			filterText_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneAceJudgeTextResp(ZoneAceJudgeTextResp other)
		{
			int num = 0;
			ZoneAceJudgeTextResp zoneAceJudgeTextResp3 = default;
			ZoneAceJudgeTextResp zoneAceJudgeTextResp = default;
			object obj = default;
			while (true)
			{
				ZoneAceJudgeTextResp zoneAceJudgeTextResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneAceJudgeTextResp2 = zoneAceJudgeTextResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneAceJudgeTextResp2 = zoneAceJudgeTextResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					{
						zoneAceJudgeTextResp.retInfo_ = (RetInfo)obj;
						filterText_ = other.filterText_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneAceJudgeTextResp = zoneAceJudgeTextResp2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneAceJudgeTextResp3 = this;
					num = 2;
				}
				else
				{
					zoneAceJudgeTextResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAceJudgeTextResp Clone()
		{
			return new ZoneAceJudgeTextResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAceJudgeTextResp)(this)).Equals((ZoneAceJudgeTextResp)(other as ZoneAceJudgeTextResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAceJudgeTextResp other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 2 : 7);
					break;
				case 2:
					num = (object.Equals(((ZoneAceJudgeTextResp)(this)).RetInfo, ((ZoneAceJudgeTextResp)(other)).RetInfo) ? 0 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!(((ZoneAceJudgeTextResp)(this)).FilterText != ((ZoneAceJudgeTextResp)(other)).FilterText)) ? 3 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneAceJudgeTextResp)(this)).RetInfo.GetHashCode();
					goto IL_00ae;
				case 0:
					if (((ZoneAceJudgeTextResp)(this)).FilterText.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0084;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00ae;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneAceJudgeTextResp)(this)).FilterText.GetHashCode()));
						goto IL_0084;
					}
					IL_00ae:
					num = 0;
					continue;
					IL_0084:
					num = 4;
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
						goto __obf_state_563_default;
			__obf_state_563_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_563_0:
				if (((ZoneAceJudgeTextResp)(this)).FilterText.Length != 0)
				{
					goto __obf_state_563_4;
				}
				goto IL_00ec;
			__obf_state_563_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAceJudgeTextResp)(this)).RetInfo));
				goto IL_008f;
			__obf_state_563_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneAceJudgeTextResp)(this)).FilterText));
				goto IL_00ec;
			__obf_state_563_3:
				if (_unknownFields != null)
				{
					goto __obf_state_563_2;
				}
				return;
			__obf_state_563_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_563_1;
					}
					goto IL_008f;
				}
			IL_00ec:
				goto __obf_state_563_3;
			IL_008f:
				goto __obf_state_563_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAceJudgeTextResp)(this)).RetInfo));
					goto IL_00f5;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneAceJudgeTextResp)(this)).FilterText));
					goto IL_008b;
				case 0:
					if (((ZoneAceJudgeTextResp)(this)).FilterText.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008b;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00f5;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00f5:
					num = 0;
					continue;
					IL_008b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAceJudgeTextResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_564_default;
			__obf_state_564_4:
				if (((ZoneAceJudgeTextResp)(other)).FilterText.Length != 0)
				{
					goto __obf_state_564_0;
				}
				goto IL_002c;
			__obf_state_564_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_564_1;
				}
				goto IL_00cc;
			__obf_state_564_3:
				((ZoneAceJudgeTextResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00e2;
			__obf_state_564_1:
				if (retInfo_ == null)
				{
					goto __obf_state_564_3;
				}
				goto IL_00e2;
			__obf_state_564_6:
				((RetInfo)(((ZoneAceJudgeTextResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAceJudgeTextResp)(other)).RetInfo));
				goto IL_00cc;
			__obf_state_564_0:
				((ZoneAceJudgeTextResp)(this)).FilterText = (string)(((ZoneAceJudgeTextResp)(other)).FilterText);
				goto IL_002c;
			__obf_state_564_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e2:
				goto __obf_state_564_6;
			IL_002c:
				goto __obf_state_564_5;
			IL_00cc:
				goto __obf_state_564_4;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneAceJudgeTextResp)(this)).FilterText = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0043;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAceJudgeTextResp)(this)).RetInfo));
						break;
					case 0:
						num = ((num2 != (uint)18) ? 6 : 5);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 3);
						continue;
					case 1:
						{
							((ZoneAceJudgeTextResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_0043;
						}
						IL_0043:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
