namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSetNightHealthResp : IMessage<ZoneCultivateSetNightHealthResp>, IMessage, IEquatable<ZoneCultivateSetNightHealthResp>, IDeepCloneable<ZoneCultivateSetNightHealthResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSetNightHealthResp> _parser = new MessageParser<ZoneCultivateSetNightHealthResp>(() => new ZoneCultivateSetNightHealthResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSetNightHealthResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[56];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSetNightHealthResp.Descriptor;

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
		public ZoneCultivateSetNightHealthResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSetNightHealthResp(ZoneCultivateSetNightHealthResp other)
		{
			int num = 1;
			ZoneCultivateSetNightHealthResp zoneCultivateSetNightHealthResp3 = default;
			ZoneCultivateSetNightHealthResp zoneCultivateSetNightHealthResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateSetNightHealthResp zoneCultivateSetNightHealthResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateSetNightHealthResp2 = zoneCultivateSetNightHealthResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					zoneCultivateSetNightHealthResp2 = zoneCultivateSetNightHealthResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneCultivateSetNightHealthResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateSetNightHealthResp = zoneCultivateSetNightHealthResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateSetNightHealthResp3 = this;
					num = 3;
				}
				else
				{
					zoneCultivateSetNightHealthResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSetNightHealthResp Clone()
		{
			return new ZoneCultivateSetNightHealthResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSetNightHealthResp)(this)).Equals((ZoneCultivateSetNightHealthResp)(other as ZoneCultivateSetNightHealthResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSetNightHealthResp other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((!object.Equals(((ZoneCultivateSetNightHealthResp)(this)).RetInfo, ((ZoneCultivateSetNightHealthResp)(other)).RetInfo)) ? 3 : 0);
					break;
				case 1:
					num = ((other != this) ? 4 : 5);
					break;
				case 0:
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
				case 3:
					num2 ^= ((ZoneCultivateSetNightHealthResp)(this)).RetInfo.GetHashCode();
					goto IL_007c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_007c;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_007c:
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
						goto __obf_state_700_default;
			__obf_state_700_2:
				if (_unknownFields != null)
				{
					goto __obf_state_700_1;
				}
				return;
			__obf_state_700_default:
				if (retInfo_ != null)
				{
					goto __obf_state_700_3;
				}
				goto IL_0028;
			__obf_state_700_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_700_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateSetNightHealthResp)(this)).RetInfo));
					goto IL_0028;
				}
			IL_0028:
				goto __obf_state_700_2;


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
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateSetNightHealthResp)(this)).RetInfo))));
					goto IL_00ac;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00ac;
					}
					IL_00ac:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSetNightHealthResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_701_default;
			__obf_state_701_4:
				((RetInfo)(((ZoneCultivateSetNightHealthResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateSetNightHealthResp)(other)).RetInfo));
				goto IL_006b;
			__obf_state_701_2:
				if (retInfo_ == null)
				{
					goto __obf_state_701_0;
				}
				goto IL_002c;
			__obf_state_701_0:
				((ZoneCultivateSetNightHealthResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_002c;
			__obf_state_701_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_701_2;
				}
				goto IL_006b;
			__obf_state_701_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006b:
				goto __obf_state_701_3;
			IL_002c:
				goto __obf_state_701_4;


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
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateSetNightHealthResp)(this)).RetInfo));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 5 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_0028;
					case 4:
						{
							((ZoneCultivateSetNightHealthResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_0028;
						}
						IL_0028:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
