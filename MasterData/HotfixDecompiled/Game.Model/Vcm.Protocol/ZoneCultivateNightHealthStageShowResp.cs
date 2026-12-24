namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNightHealthStageShowResp : IMessage<ZoneCultivateNightHealthStageShowResp>, IMessage, IEquatable<ZoneCultivateNightHealthStageShowResp>, IDeepCloneable<ZoneCultivateNightHealthStageShowResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNightHealthStageShowResp> _parser = new MessageParser<ZoneCultivateNightHealthStageShowResp>(() => new ZoneCultivateNightHealthStageShowResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneCultivateNightHealthStageShowInfo info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNightHealthStageShowResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[66];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNightHealthStageShowResp.Descriptor;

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
		public ZoneCultivateNightHealthStageShowInfo Info
		{
			get
			{
				return info_;
			}
			set
			{
				info_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowResp(ZoneCultivateNightHealthStageShowResp other)
		{
			int num = 6;
			ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp4 = default;
			ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp6 = default;
			object obj4 = default;
			ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp2 = default;
			ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp3;
				object obj2;
				ZoneCultivateNightHealthStageShowResp zoneCultivateNightHealthStageShowResp5;
				object obj3;
				switch (num)
				{
				case 5:
					zoneCultivateNightHealthStageShowResp3 = zoneCultivateNightHealthStageShowResp4;
					obj2 = null;
					goto IL_00cd;
				case 0:
					zoneCultivateNightHealthStageShowResp3 = zoneCultivateNightHealthStageShowResp4;
					obj2 = ((ZoneCultivateNightHealthStageShowInfo)(other.info_)).Clone();
					goto IL_00cd;
				case 2:
					zoneCultivateNightHealthStageShowResp6.retInfo_ = (RetInfo)obj4;
					if (other.info_ == null)
					{
						zoneCultivateNightHealthStageShowResp4 = this;
						num = 5;
					}
					else
					{
						zoneCultivateNightHealthStageShowResp4 = this;
						num = 0;
					}
					break;
				case 3:
					zoneCultivateNightHealthStageShowResp5 = zoneCultivateNightHealthStageShowResp2;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a6;
				case 1:
					zoneCultivateNightHealthStageShowResp5 = zoneCultivateNightHealthStageShowResp2;
					obj3 = null;
					goto IL_00a6;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateNightHealthStageShowResp2 = this;
						num = 1;
					}
					else
					{
						zoneCultivateNightHealthStageShowResp2 = this;
						num = 3;
					}
					break;
				case 4:
					{
						zoneCultivateNightHealthStageShowResp.info_ = (ZoneCultivateNightHealthStageShowInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00cd:
					obj = obj2;
					zoneCultivateNightHealthStageShowResp = zoneCultivateNightHealthStageShowResp3;
					num = 4;
					break;
					IL_00a6:
					obj4 = obj3;
					zoneCultivateNightHealthStageShowResp6 = zoneCultivateNightHealthStageShowResp5;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightHealthStageShowResp Clone()
		{
			return new ZoneCultivateNightHealthStageShowResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNightHealthStageShowResp)(this)).Equals((ZoneCultivateNightHealthStageShowResp)(other as ZoneCultivateNightHealthStageShowResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNightHealthStageShowResp other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneCultivateNightHealthStageShowResp)(this)).RetInfo, ((ZoneCultivateNightHealthStageShowResp)(other)).RetInfo) ? 7 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 2 : 6);
					break;
				case 7:
					num = (object.Equals(((ZoneCultivateNightHealthStageShowResp)(this)).Info, ((ZoneCultivateNightHealthStageShowResp)(other)).Info) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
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
				case 5:
					num2 ^= ((ZoneCultivateNightHealthStageShowResp)(this)).RetInfo.GetHashCode();
					goto IL_008b;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_008b;
				case 3:
					if (info_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0048;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateNightHealthStageShowResp)(this)).Info.GetHashCode()));
						goto IL_0048;
					}
					IL_008b:
					num = 3;
					continue;
					IL_0048:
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
						goto __obf_state_712_default;
			__obf_state_712_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateNightHealthStageShowResp)(this)).RetInfo));
				goto IL_00bc;
			__obf_state_712_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_712_1:
				if (_unknownFields != null)
				{
					goto __obf_state_712_5;
				}
				return;
			__obf_state_712_default:
				if (retInfo_ != null)
				{
					goto __obf_state_712_2;
				}
				goto IL_00bc;
			__obf_state_712_3:
				if (info_ != null)
				{
					goto __obf_state_712_0;
				}
				goto IL_00a7;
			__obf_state_712_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateNightHealthStageShowResp)(this)).Info));
					goto IL_00a7;
				}
			IL_00a7:
				goto __obf_state_712_1;
			IL_00bc:
				goto __obf_state_712_3;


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
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateNightHealthStageShowResp)(this)).RetInfo))));
					goto IL_007d;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (info_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0058;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_007d;
				case 4:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateNightHealthStageShowResp)(this)).Info))));
						goto IL_0058;
					}
					IL_007d:
					num = 3;
					continue;
					IL_0058:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNightHealthStageShowResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_713_default;
			__obf_state_713_2:
				((ZoneCultivateNightHealthStageShowResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0073;
			__obf_state_713_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_713_1;
				}
				goto IL_0100;
			__obf_state_713_1:
				if (retInfo_ == null)
				{
					goto __obf_state_713_2;
				}
				goto IL_0073;
			__obf_state_713_4:
				((RetInfo)(((ZoneCultivateNightHealthStageShowResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateNightHealthStageShowResp)(other)).RetInfo));
				goto IL_0100;
			__obf_state_713_5:
				((ZoneCultivateNightHealthStageShowInfo)(((ZoneCultivateNightHealthStageShowResp)(this)).Info)).MergeFrom((ZoneCultivateNightHealthStageShowInfo)(((ZoneCultivateNightHealthStageShowResp)(other)).Info));
				goto IL_009d;
			__obf_state_713_3:
				if (info_ == null)
				{
					goto __obf_state_713_7;
				}
				goto IL_00f5;
			__obf_state_713_6:
				if (other.info_ != null)
				{
					goto __obf_state_713_3;
				}
				goto IL_009d;
			__obf_state_713_7:
				((ZoneCultivateNightHealthStageShowResp)(this)).Info = (ZoneCultivateNightHealthStageShowInfo)(new ZoneCultivateNightHealthStageShowInfo());
				goto IL_00f5;
			__obf_state_713_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0073:
				goto __obf_state_713_4;
			IL_0100:
				goto __obf_state_713_6;
			IL_00f5:
				goto __obf_state_713_5;
			IL_009d:
				goto __obf_state_713_0;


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
					default:
						num = ((num2 == (uint)(10)) ? 6 : 7);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateNightHealthStageShowResp)(this)).Info));
						break;
					case 7:
						num = ((num2 != (uint)18) ? 1 : 8);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateNightHealthStageShowResp)(this)).RetInfo));
						break;
					case 8:
						if (info_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00c9;
					case 6:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00f9;
					case 4:
						((ZoneCultivateNightHealthStageShowResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00f9;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 5:
						{
							((ZoneCultivateNightHealthStageShowResp)(this)).Info = (ZoneCultivateNightHealthStageShowInfo)(new ZoneCultivateNightHealthStageShowInfo());
							goto IL_00c9;
						}
						IL_00f9:
						num = 0;
						continue;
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
