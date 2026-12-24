namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardRepairResp : IMessage<ZoneMemoryCardRepairResp>, IMessage, IEquatable<ZoneMemoryCardRepairResp>, IDeepCloneable<ZoneMemoryCardRepairResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardRepairResp> _parser = new MessageParser<ZoneMemoryCardRepairResp>(() => new ZoneMemoryCardRepairResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int DurabilityFieldNumber = 2;

		private int durability_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardRepairResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardRepairResp.Descriptor;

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
		public int Durability
		{
			get
			{
				return durability_;
			}
			set
			{
				durability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRepairResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRepairResp(ZoneMemoryCardRepairResp other)
		{
			int num = 1;
			ZoneMemoryCardRepairResp zoneMemoryCardRepairResp3 = default;
			ZoneMemoryCardRepairResp zoneMemoryCardRepairResp = default;
			object obj = default;
			while (true)
			{
				ZoneMemoryCardRepairResp zoneMemoryCardRepairResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneMemoryCardRepairResp2 = zoneMemoryCardRepairResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneMemoryCardRepairResp2 = zoneMemoryCardRepairResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneMemoryCardRepairResp.retInfo_ = (RetInfo)obj;
						durability_ = other.durability_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMemoryCardRepairResp = zoneMemoryCardRepairResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMemoryCardRepairResp3 = this;
					num = 2;
				}
				else
				{
					zoneMemoryCardRepairResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRepairResp Clone()
		{
			return new ZoneMemoryCardRepairResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardRepairResp)(this)).Equals((ZoneMemoryCardRepairResp)(other as ZoneMemoryCardRepairResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardRepairResp other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = (object.Equals(((ZoneMemoryCardRepairResp)(this)).RetInfo, ((ZoneMemoryCardRepairResp)(other)).RetInfo) ? 0 : 2);
					break;
				case 7:
					num = ((other == this) ? 5 : 1);
					break;
				case 0:
					num = ((((ZoneMemoryCardRepairResp)(this)).Durability == ((ZoneMemoryCardRepairResp)(other)).Durability) ? 3 : 4);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 2:
					num2 ^= ((ZoneMemoryCardRepairResp)(this)).RetInfo.GetHashCode();
					goto IL_0085;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((ZoneMemoryCardRepairResp)(this)).Durability.GetHashCode();
					goto IL_002e;
				case 3:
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
						num = 2;
						continue;
					}
					goto IL_0085;
				case 0:
					{
						if (((ZoneMemoryCardRepairResp)(this)).Durability != 0)
						{
							num = 5;
							continue;
						}
						goto IL_002e;
					}
					IL_0085:
					num = 0;
					continue;
					IL_002e:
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
						goto __obf_state_985_default;
			__obf_state_985_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardRepairResp)(this)).Durability));
				goto IL_0026;
			__obf_state_985_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_985_2:
				if (_unknownFields != null)
				{
					goto __obf_state_985_1;
				}
				return;
			__obf_state_985_default:
				if (retInfo_ != null)
				{
					goto __obf_state_985_4;
				}
				goto IL_0089;
			__obf_state_985_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMemoryCardRepairResp)(this)).RetInfo));
				goto IL_0089;
			__obf_state_985_0:
				{
					if (((ZoneMemoryCardRepairResp)(this)).Durability != 0)
					{
						goto __obf_state_985_5;
					}
					goto IL_0026;
				}
			IL_0089:
				goto __obf_state_985_0;
			IL_0026:
				goto __obf_state_985_2;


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
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardRepairResp)(this)).Durability))));
					goto IL_0029;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMemoryCardRepairResp)(this)).RetInfo));
					goto IL_008d;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_008d;
				case 4:
					{
						if (((ZoneMemoryCardRepairResp)(this)).Durability != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0029;
					}
					IL_008d:
					num = 4;
					continue;
					IL_0029:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardRepairResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_986_default;
			__obf_state_986_0:
				((ZoneMemoryCardRepairResp)(this)).Durability = (((ZoneMemoryCardRepairResp)(other)).Durability);
				goto IL_0074;
			__obf_state_986_2:
				if (((ZoneMemoryCardRepairResp)(other)).Durability != 0)
				{
					goto __obf_state_986_0;
				}
				goto IL_0074;
			__obf_state_986_4:
				if (retInfo_ == null)
				{
					goto __obf_state_986_5;
				}
				goto IL_00a6;
			__obf_state_986_6:
				((RetInfo)(((ZoneMemoryCardRepairResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMemoryCardRepairResp)(other)).RetInfo));
				goto IL_00b1;
			__obf_state_986_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_986_4;
				}
				goto IL_00b1;
			__obf_state_986_5:
				((ZoneMemoryCardRepairResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00a6;
			__obf_state_986_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0074:
				goto __obf_state_986_3;
			IL_00b1:
				goto __obf_state_986_2;
			IL_00a6:
				goto __obf_state_986_6;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 2:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00e5;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMemoryCardRepairResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 5 : 2);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ZoneMemoryCardRepairResp)(this)).Durability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)16) ? 6 : 3);
						continue;
					case 4:
						{
							((ZoneMemoryCardRepairResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_00e5;
						}
						IL_00e5:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
