namespace Vcm.Protocol
{
	public sealed class ZoneCultivatesScriptCompleteResp : IMessage<ZoneCultivatesScriptCompleteResp>, IMessage, IEquatable<ZoneCultivatesScriptCompleteResp>, IDeepCloneable<ZoneCultivatesScriptCompleteResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivatesScriptCompleteResp> _parser = new MessageParser<ZoneCultivatesScriptCompleteResp>(() => new ZoneCultivatesScriptCompleteResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CompleteInfoFieldNumber = 2;

		private ZoneCultivatesScriptCompleteMsg completeInfo_;

		public const int AwardNotifyFieldNumber = 3;

		private AwardNotify awardNotify_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatesScriptCompleteResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Add((1094467435), (-1094467299))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatesScriptCompleteResp.Descriptor;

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
		public ZoneCultivatesScriptCompleteMsg CompleteInfo
		{
			get
			{
				return completeInfo_;
			}
			set
			{
				completeInfo_ = value;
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
		public ZoneCultivatesScriptCompleteResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesScriptCompleteResp(ZoneCultivatesScriptCompleteResp other)
		{
			int num = 7;
			ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp3 = default;
			ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp6 = default;
			ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp8 = default;
			ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp7 = default;
			object obj5 = default;
			ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp2 = default;
			object obj2 = default;
			ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp9;
				object obj6;
				ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp5;
				object obj4;
				ZoneCultivatesScriptCompleteResp zoneCultivatesScriptCompleteResp4;
				object obj3;
				switch (num)
				{
				case 2:
					zoneCultivatesScriptCompleteResp9 = zoneCultivatesScriptCompleteResp3;
					obj6 = null;
					goto IL_0138;
				case 6:
					zoneCultivatesScriptCompleteResp9 = zoneCultivatesScriptCompleteResp3;
					obj6 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_0138;
				case 0:
					zoneCultivatesScriptCompleteResp5 = zoneCultivatesScriptCompleteResp6;
					obj4 = null;
					goto IL_00e8;
				case 3:
					zoneCultivatesScriptCompleteResp4 = zoneCultivatesScriptCompleteResp8;
					obj3 = ((ZoneCultivatesScriptCompleteMsg)(other.completeInfo_)).Clone();
					goto IL_010f;
				case 1:
					zoneCultivatesScriptCompleteResp5 = zoneCultivatesScriptCompleteResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00e8;
				case 8:
					zoneCultivatesScriptCompleteResp4 = zoneCultivatesScriptCompleteResp8;
					obj3 = null;
					goto IL_010f;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivatesScriptCompleteResp6 = this;
						num = 0;
					}
					else
					{
						zoneCultivatesScriptCompleteResp6 = this;
						num = 1;
					}
					break;
				case 9:
					zoneCultivatesScriptCompleteResp7.retInfo_ = (RetInfo)obj5;
					if (other.completeInfo_ == null)
					{
						zoneCultivatesScriptCompleteResp8 = this;
						num = 8;
					}
					else
					{
						zoneCultivatesScriptCompleteResp8 = this;
						num = 3;
					}
					break;
				case 4:
					zoneCultivatesScriptCompleteResp2.completeInfo_ = (ZoneCultivatesScriptCompleteMsg)obj2;
					if (other.awardNotify_ == null)
					{
						zoneCultivatesScriptCompleteResp3 = this;
						num = 2;
					}
					else
					{
						zoneCultivatesScriptCompleteResp3 = this;
						num = 6;
					}
					break;
				case 5:
					{
						zoneCultivatesScriptCompleteResp.awardNotify_ = (AwardNotify)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_010f:
					obj2 = obj3;
					zoneCultivatesScriptCompleteResp2 = zoneCultivatesScriptCompleteResp4;
					num = 4;
					break;
					IL_00e8:
					obj5 = obj4;
					zoneCultivatesScriptCompleteResp7 = zoneCultivatesScriptCompleteResp5;
					num = 9;
					break;
					IL_0138:
					obj = obj6;
					zoneCultivatesScriptCompleteResp = zoneCultivatesScriptCompleteResp9;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesScriptCompleteResp Clone()
		{
			return new ZoneCultivatesScriptCompleteResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatesScriptCompleteResp)(this)).Equals((ZoneCultivatesScriptCompleteResp)(other as ZoneCultivatesScriptCompleteResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatesScriptCompleteResp other)
		{
			int num = ((other != null) ? 5 : 9);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = (object.Equals(((ZoneCultivatesScriptCompleteResp)(this)).RetInfo, ((ZoneCultivatesScriptCompleteResp)(other)).RetInfo) ? 4 : 3);
					break;
				case 4:
					num = ((!object.Equals(((ZoneCultivatesScriptCompleteResp)(this)).CompleteInfo, ((ZoneCultivatesScriptCompleteResp)(other)).CompleteInfo)) ? 8 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneCultivatesScriptCompleteResp)(this)).AwardNotify, ((ZoneCultivatesScriptCompleteResp)(other)).AwardNotify) ? 7 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 0 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (awardNotify_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_007f;
				case 7:
					if (completeInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_008a;
				case 2:
					num2 ^= ((ZoneCultivatesScriptCompleteResp)(this)).RetInfo.GetHashCode();
					goto IL_0095;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0095;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatesScriptCompleteResp)(this)).AwardNotify.GetHashCode()));
					goto IL_007f;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivatesScriptCompleteResp)(this)).CompleteInfo.GetHashCode()));
						goto IL_008a;
					}
					IL_008a:
					num = 1;
					continue;
					IL_0095:
					num = 7;
					continue;
					IL_007f:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatesScriptCompleteResp)(this)).RetInfo));
					goto IL_00e2;
				case 0:
					if (awardNotify_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0044;
				default:
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00e2;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatesScriptCompleteResp)(this)).AwardNotify));
					goto IL_0044;
				case 7:
					if (completeInfo_ != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatesScriptCompleteResp)(this)).CompleteInfo));
						break;
					}
					IL_00e2:
					num = 7;
					continue;
					IL_0044:
					num = 6;
					continue;
				}
				num = 0;
			}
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
				case 1:
					if (awardNotify_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0119;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatesScriptCompleteResp)(this)).RetInfo))));
					goto IL_0076;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatesScriptCompleteResp)(this)).CompleteInfo))));
					goto IL_00ce;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0076;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 3:
					if (completeInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00ce;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatesScriptCompleteResp)(this)).AwardNotify));
						goto IL_0119;
					}
					IL_0076:
					num = 3;
					continue;
					IL_0119:
					num = 7;
					continue;
					IL_00ce:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatesScriptCompleteResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_808_default;
			__obf_state_808_2:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_808_12;
				}
				goto IL_0191;
			__obf_state_808_0:
				((ZoneCultivatesScriptCompleteResp)(this)).CompleteInfo = (ZoneCultivatesScriptCompleteMsg)(new ZoneCultivatesScriptCompleteMsg());
				goto IL_009a;
			__obf_state_808_8:
				if (other.completeInfo_ != null)
				{
					goto __obf_state_808_4;
				}
				goto IL_0081;
			__obf_state_808_9:
				((AwardNotify)(((ZoneCultivatesScriptCompleteResp)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneCultivatesScriptCompleteResp)(other)).AwardNotify));
				goto IL_0191;
			__obf_state_808_4:
				if (completeInfo_ == null)
				{
					goto __obf_state_808_0;
				}
				goto IL_009a;
			__obf_state_808_11:
				((ZoneCultivatesScriptCompleteMsg)(((ZoneCultivatesScriptCompleteResp)(this)).CompleteInfo)).MergeFrom((ZoneCultivatesScriptCompleteMsg)(((ZoneCultivatesScriptCompleteResp)(other)).CompleteInfo));
				goto IL_0081;
			__obf_state_808_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_808_3;
				}
				goto IL_0071;
			__obf_state_808_7:
				((ZoneCultivatesScriptCompleteResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_0125;
			__obf_state_808_3:
				if (retInfo_ == null)
				{
					goto __obf_state_808_6;
				}
				goto IL_00a5;
			__obf_state_808_12:
				if (awardNotify_ == null)
				{
					goto __obf_state_808_7;
				}
				goto IL_0125;
			__obf_state_808_6:
				((ZoneCultivatesScriptCompleteResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00a5;
			__obf_state_808_5:
				((RetInfo)(((ZoneCultivatesScriptCompleteResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivatesScriptCompleteResp)(other)).RetInfo));
				goto IL_0071;
			__obf_state_808_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0081:
				goto __obf_state_808_2;
			IL_00a5:
				goto __obf_state_808_5;
			IL_0125:
				goto __obf_state_808_9;
			IL_009a:
				goto __obf_state_808_11;
			IL_0071:
				goto __obf_state_808_8;
			IL_0191:
				goto __obf_state_808_1;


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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 12);
						continue;
					case 4:
						((ZoneCultivatesScriptCompleteResp)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_0081;
					case 7:
						if (completeInfo_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_00c1;
					case 12:
						num = ((num2 != (uint)18) ? 2 : 7);
						continue;
					case 6:
						if (awardNotify_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_0081;
					case 11:
						((ZoneCultivatesScriptCompleteResp)(this)).CompleteInfo = (ZoneCultivatesScriptCompleteMsg)(new ZoneCultivatesScriptCompleteMsg());
						goto IL_00c1;
					case 1:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_01c6;
					case 9:
						((ZoneCultivatesScriptCompleteResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01c6;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatesScriptCompleteResp)(this)).AwardNotify));
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatesScriptCompleteResp)(this)).RetInfo));
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatesScriptCompleteResp)(this)).CompleteInfo));
						break;
					case 2:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 5 : 6);
						continue;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 10;
								continue;
							}
							return;
						}
						IL_0081:
						num = 13;
						continue;
						IL_01c6:
						num = 8;
						continue;
						IL_00c1:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
