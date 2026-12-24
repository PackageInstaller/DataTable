namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemorySlotEditResp : IMessage<ZoneGloryMemorySlotEditResp>, IMessage, IEquatable<ZoneGloryMemorySlotEditResp>, IDeepCloneable<ZoneGloryMemorySlotEditResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemorySlotEditResp> _parser = new MessageParser<ZoneGloryMemorySlotEditResp>(() => new ZoneGloryMemorySlotEditResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemorySlotEditResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemorySlotEditResp.Descriptor;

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
		public ZoneGloryMemorySlotEditResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotEditResp(ZoneGloryMemorySlotEditResp other)
		{
			int num = 3;
			ZoneGloryMemorySlotEditResp zoneGloryMemorySlotEditResp3 = default;
			ZoneGloryMemorySlotEditResp zoneGloryMemorySlotEditResp = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemorySlotEditResp zoneGloryMemorySlotEditResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneGloryMemorySlotEditResp2 = zoneGloryMemorySlotEditResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneGloryMemorySlotEditResp2 = zoneGloryMemorySlotEditResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneGloryMemorySlotEditResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGloryMemorySlotEditResp = zoneGloryMemorySlotEditResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGloryMemorySlotEditResp3 = this;
					num = 1;
				}
				else
				{
					zoneGloryMemorySlotEditResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotEditResp Clone()
		{
			return new ZoneGloryMemorySlotEditResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemorySlotEditResp)(this)).Equals((ZoneGloryMemorySlotEditResp)(other as ZoneGloryMemorySlotEditResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemorySlotEditResp other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 5:
					num = (object.Equals(((ZoneGloryMemorySlotEditResp)(this)).RetInfo, ((ZoneGloryMemorySlotEditResp)(other)).RetInfo) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 5 : 0);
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0051;
				case 2:
					{
						num2 ^= ((ZoneGloryMemorySlotEditResp)(this)).RetInfo.GetHashCode();
						goto IL_0051;
					}
					IL_0051:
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
			int num = 3;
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemorySlotEditResp)(this)).RetInfo));
					break;
				}
				num = 2;
			}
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
					goto IL_001e;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemorySlotEditResp)(this)).RetInfo))));
					goto IL_001e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemorySlotEditResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_937_default;
			__obf_state_937_3:
				((ZoneGloryMemorySlotEditResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_007f;
			__obf_state_937_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_937_1;
				}
				goto IL_0041;
			__obf_state_937_2:
				((RetInfo)(((ZoneGloryMemorySlotEditResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGloryMemorySlotEditResp)(other)).RetInfo));
				goto IL_0041;
			__obf_state_937_1:
				if (retInfo_ == null)
				{
					goto __obf_state_937_3;
				}
				goto IL_007f;
			__obf_state_937_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007f:
				goto __obf_state_937_2;
			IL_0041:
				goto __obf_state_937_0;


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
					case 1:
						((ZoneGloryMemorySlotEditResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_005b;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_005b;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemorySlotEditResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 5);
						continue;
					case 4:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 2;
								continue;
							}
							return;
						}
						IL_005b:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
