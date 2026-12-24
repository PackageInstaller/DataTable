namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardEquipResp : IMessage<ZoneAssistCardEquipResp>, IMessage, IEquatable<ZoneAssistCardEquipResp>, IDeepCloneable<ZoneAssistCardEquipResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardEquipResp> _parser = new MessageParser<ZoneAssistCardEquipResp>(() => new ZoneAssistCardEquipResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneAssistCardInfo info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardEquipResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardEquipResp.Descriptor;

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
		public ZoneAssistCardInfo Info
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
		public ZoneAssistCardEquipResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardEquipResp(ZoneAssistCardEquipResp other)
		{
			int num = 2;
			ZoneAssistCardEquipResp zoneAssistCardEquipResp3 = default;
			ZoneAssistCardEquipResp zoneAssistCardEquipResp5 = default;
			ZoneAssistCardEquipResp zoneAssistCardEquipResp6 = default;
			object obj4 = default;
			ZoneAssistCardEquipResp zoneAssistCardEquipResp = default;
			object obj = default;
			while (true)
			{
				ZoneAssistCardEquipResp zoneAssistCardEquipResp4;
				object obj3;
				ZoneAssistCardEquipResp zoneAssistCardEquipResp2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneAssistCardEquipResp3 = this;
						num = 1;
					}
					else
					{
						zoneAssistCardEquipResp3 = this;
						num = 6;
					}
					break;
				case 3:
					zoneAssistCardEquipResp4 = zoneAssistCardEquipResp5;
					obj3 = ((ZoneAssistCardInfo)(other.info_)).Clone();
					goto IL_00c4;
				case 4:
					zoneAssistCardEquipResp6.retInfo_ = (RetInfo)obj4;
					if (other.info_ == null)
					{
						zoneAssistCardEquipResp5 = this;
						num = 0;
					}
					else
					{
						zoneAssistCardEquipResp5 = this;
						num = 3;
					}
					break;
				case 6:
					zoneAssistCardEquipResp2 = zoneAssistCardEquipResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 0:
					zoneAssistCardEquipResp4 = zoneAssistCardEquipResp5;
					obj3 = null;
					goto IL_00c4;
				case 1:
					zoneAssistCardEquipResp2 = zoneAssistCardEquipResp3;
					obj2 = null;
					goto IL_009d;
				case 5:
					{
						zoneAssistCardEquipResp.info_ = (ZoneAssistCardInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj4 = obj2;
					zoneAssistCardEquipResp6 = zoneAssistCardEquipResp2;
					num = 4;
					break;
					IL_00c4:
					obj = obj3;
					zoneAssistCardEquipResp = zoneAssistCardEquipResp4;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardEquipResp Clone()
		{
			return new ZoneAssistCardEquipResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardEquipResp)(this)).Equals((ZoneAssistCardEquipResp)(other as ZoneAssistCardEquipResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardEquipResp other)
		{
			int num = ((other != null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!object.Equals(((ZoneAssistCardEquipResp)(this)).Info, ((ZoneAssistCardEquipResp)(other)).Info)) ? 0 : 4);
					break;
				case 2:
					num = ((!object.Equals(((ZoneAssistCardEquipResp)(this)).RetInfo, ((ZoneAssistCardEquipResp)(other)).RetInfo)) ? 5 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 4:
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
				case 1:
					num2 ^= ((ZoneAssistCardEquipResp)(this)).RetInfo.GetHashCode();
					goto IL_0026;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 ^= ((ZoneAssistCardEquipResp)(this)).Info.GetHashCode();
					goto IL_0087;
				case 0:
					if (info_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0087;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0026:
					num = 0;
					continue;
					IL_0087:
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
						goto __obf_state_471_default;
			__obf_state_471_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_471_default:
				if (retInfo_ != null)
				{
					goto __obf_state_471_1;
				}
				goto IL_00e7;
			__obf_state_471_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardEquipResp)(this)).Info));
				goto IL_0074;
			__obf_state_471_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardEquipResp)(this)).RetInfo));
				goto IL_00e7;
			__obf_state_471_5:
				if (info_ != null)
				{
					goto __obf_state_471_3;
				}
				goto IL_0074;
			__obf_state_471_4:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_471_0;
					}
					return;
				}
			IL_00e7:
				goto __obf_state_471_5;
			IL_0074:
				goto __obf_state_471_4;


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
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardEquipResp)(this)).RetInfo));
					goto IL_00e8;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (info_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00ac;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00e8;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardEquipResp)(this)).Info));
						goto IL_00ac;
					}
					IL_00ac:
					num = 0;
					continue;
					IL_00e8:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardEquipResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_472_default;
			__obf_state_472_7:
				((ZoneAssistCardEquipResp)(this)).Info = (ZoneAssistCardInfo)(new ZoneAssistCardInfo());
				goto IL_009d;
			__obf_state_472_2:
				if (retInfo_ == null)
				{
					goto __obf_state_472_4;
				}
				goto IL_00d5;
			__obf_state_472_4:
				((ZoneAssistCardEquipResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00d5;
			__obf_state_472_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_472_2;
				}
				goto IL_005d;
			__obf_state_472_8:
				if (info_ == null)
				{
					goto __obf_state_472_7;
				}
				goto IL_009d;
			__obf_state_472_1:
				if (other.info_ != null)
				{
					goto __obf_state_472_8;
				}
				goto IL_0039;
			__obf_state_472_5:
				((ZoneAssistCardInfo)(((ZoneAssistCardEquipResp)(this)).Info)).MergeFrom((ZoneAssistCardInfo)(((ZoneAssistCardEquipResp)(other)).Info));
				goto IL_0039;
			__obf_state_472_3:
				((RetInfo)(((ZoneAssistCardEquipResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAssistCardEquipResp)(other)).RetInfo));
				goto IL_005d;
			__obf_state_472_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009d:
				goto __obf_state_472_5;
			IL_0039:
				goto __obf_state_472_0;
			IL_00d5:
				goto __obf_state_472_3;
			IL_005d:
				goto __obf_state_472_1;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (info_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_00fb;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardEquipResp)(this)).Info));
						break;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardEquipResp)(this)).RetInfo));
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_00e5;
					case 6:
						((ZoneAssistCardEquipResp)(this)).Info = (ZoneAssistCardInfo)(new ZoneAssistCardInfo());
						goto IL_00fb;
					case 1:
						num = ((num2 == (uint)18) ? 5 : 7);
						continue;
					case 3:
						((ZoneAssistCardEquipResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00e5;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 1);
						continue;
					case 8:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_00e5:
						num = 9;
						continue;
						IL_00fb:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
