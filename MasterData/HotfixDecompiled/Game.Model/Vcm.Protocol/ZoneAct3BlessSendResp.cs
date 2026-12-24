namespace Vcm.Protocol
{
	public sealed class ZoneAct3BlessSendResp : IMessage<ZoneAct3BlessSendResp>, IMessage, IEquatable<ZoneAct3BlessSendResp>, IDeepCloneable<ZoneAct3BlessSendResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAct3BlessSendResp> _parser = new MessageParser<ZoneAct3BlessSendResp>(() => new ZoneAct3BlessSendResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ItemFieldNumber = 2;

		private ZoneActVtuberBlessSendItem item_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct3BlessSendResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct3BlessSendResp.Descriptor;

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
		public ZoneActVtuberBlessSendItem Item
		{
			get
			{
				return item_;
			}
			set
			{
				item_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessSendResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessSendResp(ZoneAct3BlessSendResp other)
		{
			int num = 3;
			ZoneAct3BlessSendResp zoneAct3BlessSendResp6 = default;
			object obj4 = default;
			ZoneAct3BlessSendResp zoneAct3BlessSendResp5 = default;
			ZoneAct3BlessSendResp zoneAct3BlessSendResp3 = default;
			ZoneAct3BlessSendResp zoneAct3BlessSendResp = default;
			object obj = default;
			while (true)
			{
				ZoneAct3BlessSendResp zoneAct3BlessSendResp2;
				object obj2;
				ZoneAct3BlessSendResp zoneAct3BlessSendResp4;
				object obj3;
				switch (num)
				{
				case 4:
					zoneAct3BlessSendResp6.retInfo_ = (RetInfo)obj4;
					if (other.item_ == null)
					{
						zoneAct3BlessSendResp5 = this;
						num = 6;
					}
					else
					{
						zoneAct3BlessSendResp5 = this;
						num = 1;
					}
					break;
				case 2:
					zoneAct3BlessSendResp2 = zoneAct3BlessSendResp3;
					obj2 = null;
					goto IL_009d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneAct3BlessSendResp3 = this;
						num = 2;
					}
					else
					{
						zoneAct3BlessSendResp3 = this;
						num = 5;
					}
					break;
				case 1:
					zoneAct3BlessSendResp4 = zoneAct3BlessSendResp5;
					obj3 = ((ZoneActVtuberBlessSendItem)(other.item_)).Clone();
					goto IL_00c4;
				case 6:
					zoneAct3BlessSendResp4 = zoneAct3BlessSendResp5;
					obj3 = null;
					goto IL_00c4;
				case 5:
					zoneAct3BlessSendResp2 = zoneAct3BlessSendResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 0:
					{
						zoneAct3BlessSendResp.item_ = (ZoneActVtuberBlessSendItem)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj3;
					zoneAct3BlessSendResp = zoneAct3BlessSendResp4;
					num = 0;
					break;
					IL_009d:
					obj4 = obj2;
					zoneAct3BlessSendResp6 = zoneAct3BlessSendResp2;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessSendResp Clone()
		{
			return new ZoneAct3BlessSendResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct3BlessSendResp)(this)).Equals((ZoneAct3BlessSendResp)(other as ZoneAct3BlessSendResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct3BlessSendResp other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!object.Equals(((ZoneAct3BlessSendResp)(this)).Item, ((ZoneAct3BlessSendResp)(other)).Item)) ? 1 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!object.Equals(((ZoneAct3BlessSendResp)(this)).RetInfo, ((ZoneAct3BlessSendResp)(other)).RetInfo)) ? 6 : 4);
					break;
				case 2:
					num = ((other != this) ? 3 : 5);
					break;
				case 7:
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
				case 4:
					if (item_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0070;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneAct3BlessSendResp)(this)).RetInfo.GetHashCode()));
					goto IL_0068;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0068;
				case 5:
					{
						num2 ^= ((ZoneAct3BlessSendResp)(this)).Item.GetHashCode();
						goto IL_0070;
					}
					IL_0068:
					num = 4;
					continue;
					IL_0070:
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
						goto __obf_state_368_default;
			__obf_state_368_3:
				if (item_ != null)
				{
					goto __obf_state_368_0;
				}
				goto IL_0082;
			__obf_state_368_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct3BlessSendResp)(this)).Item));
				goto IL_0082;
			__obf_state_368_default:
				if (retInfo_ != null)
				{
					goto __obf_state_368_5;
				}
				goto IL_0070;
			__obf_state_368_1:
				if (_unknownFields != null)
				{
					goto __obf_state_368_2;
				}
				return;
			__obf_state_368_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_368_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct3BlessSendResp)(this)).RetInfo));
					goto IL_0070;
				}
			IL_0082:
				goto __obf_state_368_1;
			IL_0070:
				goto __obf_state_368_3;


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
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct3BlessSendResp)(this)).Item))));
					goto IL_00c0;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct3BlessSendResp)(this)).RetInfo))));
					goto IL_0026;
				case 4:
					if (item_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00c0;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0026:
					num = 4;
					continue;
					IL_00c0:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct3BlessSendResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_369_default;
			__obf_state_369_5:
				if (other.item_ != null)
				{
					goto __obf_state_369_4;
				}
				goto IL_0109;
			__obf_state_369_8:
				((RetInfo)(((ZoneAct3BlessSendResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAct3BlessSendResp)(other)).RetInfo));
				goto IL_008c;
			__obf_state_369_3:
				if (retInfo_ == null)
				{
					goto __obf_state_369_2;
				}
				goto IL_0081;
			__obf_state_369_0:
				((ZoneAct3BlessSendResp)(this)).Item = (ZoneActVtuberBlessSendItem)(new ZoneActVtuberBlessSendItem());
				goto IL_00c6;
			__obf_state_369_2:
				((ZoneAct3BlessSendResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0081;
			__obf_state_369_6:
				((ZoneActVtuberBlessSendItem)(((ZoneAct3BlessSendResp)(this)).Item)).MergeFrom((ZoneActVtuberBlessSendItem)(((ZoneAct3BlessSendResp)(other)).Item));
				goto IL_0109;
			__obf_state_369_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_369_3;
				}
				goto IL_008c;
			__obf_state_369_4:
				if (item_ == null)
				{
					goto __obf_state_369_0;
				}
				goto IL_00c6;
			__obf_state_369_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008c:
				goto __obf_state_369_5;
			IL_00c6:
				goto __obf_state_369_6;
			IL_0109:
				goto __obf_state_369_1;
			IL_0081:
				goto __obf_state_369_8;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct3BlessSendResp)(this)).Item));
						break;
					case 8:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_00d2;
					case 2:
						if (item_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_00ea;
					case 6:
						((ZoneAct3BlessSendResp)(this)).Item = (ZoneActVtuberBlessSendItem)(new ZoneActVtuberBlessSendItem());
						goto IL_00ea;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 7:
						num = ((num2 == (uint)18) ? 2 : 0);
						continue;
					case 9:
						((ZoneAct3BlessSendResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00d2;
					default:
						num = ((num2 == (uint)(10)) ? 8 : 7);
						continue;
					case 4:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct3BlessSendResp)(this)).RetInfo));
							break;
						}
						IL_00ea:
						num = 5;
						continue;
						IL_00d2:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
