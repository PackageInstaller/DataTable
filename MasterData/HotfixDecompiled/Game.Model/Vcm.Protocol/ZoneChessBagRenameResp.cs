namespace Vcm.Protocol
{
	public sealed class ZoneChessBagRenameResp : IMessage<ZoneChessBagRenameResp>, IMessage, IEquatable<ZoneChessBagRenameResp>, IDeepCloneable<ZoneChessBagRenameResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneChessBagRenameResp> _parser = new MessageParser<ZoneChessBagRenameResp>(() => new ZoneChessBagRenameResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int BagSlotFieldNumber = 2;

		private int bagSlot_;

		public const int NameFieldNumber = 3;

		private string name_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChessBagRenameResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChessReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChessBagRenameResp.Descriptor;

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
		public int BagSlot
		{
			get
			{
				return bagSlot_;
			}
			set
			{
				bagSlot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneChessBagRenameResp()
		{
			name_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneChessBagRenameResp(ZoneChessBagRenameResp other)
		{
			int num = 1;
			ZoneChessBagRenameResp zoneChessBagRenameResp3 = default;
			ZoneChessBagRenameResp zoneChessBagRenameResp = default;
			object obj = default;
			while (true)
			{
				ZoneChessBagRenameResp zoneChessBagRenameResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneChessBagRenameResp2 = zoneChessBagRenameResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneChessBagRenameResp2 = zoneChessBagRenameResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneChessBagRenameResp.retInfo_ = (RetInfo)obj;
						bagSlot_ = other.bagSlot_;
						name_ = other.name_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneChessBagRenameResp = zoneChessBagRenameResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneChessBagRenameResp3 = this;
					num = 3;
				}
				else
				{
					zoneChessBagRenameResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneChessBagRenameResp Clone()
		{
			return new ZoneChessBagRenameResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChessBagRenameResp)(this)).Equals((ZoneChessBagRenameResp)(other as ZoneChessBagRenameResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChessBagRenameResp other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = (object.Equals(((ZoneChessBagRenameResp)(this)).RetInfo, ((ZoneChessBagRenameResp)(other)).RetInfo) ? 7 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ZoneChessBagRenameResp)(this)).BagSlot == ((ZoneChessBagRenameResp)(other)).BagSlot) ? 6 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((((ZoneChessBagRenameResp)(this)).Name != ((ZoneChessBagRenameResp)(other)).Name) ? 8 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 5 : 9);
					break;
				case 0:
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
				case 7:
					if (((ZoneChessBagRenameResp)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ce;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneChessBagRenameResp)(this)).BagSlot.GetHashCode()));
					goto IL_00e4;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneChessBagRenameResp)(this)).RetInfo.GetHashCode()));
					goto IL_002e;
				case 0:
					if (((ZoneChessBagRenameResp)(this)).BagSlot != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00e4;
				case 6:
					num2 ^= ((ZoneChessBagRenameResp)(this)).Name.GetHashCode();
					goto IL_00ce;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00ce:
					num = 5;
					continue;
					IL_002e:
					num = 0;
					continue;
					IL_00e4:
					num = 7;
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
						goto __obf_state_599_default;
			__obf_state_599_default:
				if (retInfo_ != null)
				{
					goto __obf_state_599_0;
				}
				goto IL_00e8;
			__obf_state_599_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneChessBagRenameResp)(this)).BagSlot));
				goto IL_00f3;
			__obf_state_599_2:
				if (((ZoneChessBagRenameResp)(this)).BagSlot != 0)
				{
					goto __obf_state_599_5;
				}
				goto IL_00f3;
			__obf_state_599_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneChessBagRenameResp)(this)).Name));
				goto IL_009b;
			__obf_state_599_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_599_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChessBagRenameResp)(this)).RetInfo));
				goto IL_00e8;
			__obf_state_599_7:
				if (((ZoneChessBagRenameResp)(this)).Name.Length != 0)
				{
					goto __obf_state_599_1;
				}
				goto IL_009b;
			__obf_state_599_4:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_599_6;
					}
					return;
				}
			IL_00f3:
				goto __obf_state_599_7;
			IL_009b:
				goto __obf_state_599_4;
			IL_00e8:
				goto __obf_state_599_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChessBagRenameResp)(this)).RetInfo));
					goto IL_0113;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((ZoneChessBagRenameResp)(this)).BagSlot != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneChessBagRenameResp)(this)).Name));
					goto IL_0031;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneChessBagRenameResp)(this)).BagSlot))));
					goto IL_0039;
				case 0:
					if (((ZoneChessBagRenameResp)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0031;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 4;
							continue;
						}
						goto IL_0113;
					}
					IL_0113:
					num = 2;
					continue;
					IL_0031:
					num = 6;
					continue;
					IL_0039:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChessBagRenameResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_600_default;
			__obf_state_600_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_600_4;
				}
				goto IL_00e6;
			__obf_state_600_0:
				((ZoneChessBagRenameResp)(this)).BagSlot = (((ZoneChessBagRenameResp)(other)).BagSlot);
				goto IL_00be;
			__obf_state_600_2:
				((ZoneChessBagRenameResp)(this)).Name = (string)(((ZoneChessBagRenameResp)(other)).Name);
				goto IL_00fc;
			__obf_state_600_3:
				if (((ZoneChessBagRenameResp)(other)).BagSlot != 0)
				{
					goto __obf_state_600_0;
				}
				goto IL_00be;
			__obf_state_600_1:
				((RetInfo)(((ZoneChessBagRenameResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneChessBagRenameResp)(other)).RetInfo));
				goto IL_00e6;
			__obf_state_600_6:
				((ZoneChessBagRenameResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0130;
			__obf_state_600_4:
				if (retInfo_ == null)
				{
					goto __obf_state_600_6;
				}
				goto IL_0130;
			__obf_state_600_8:
				if (((ZoneChessBagRenameResp)(other)).Name.Length != 0)
				{
					goto __obf_state_600_2;
				}
				goto IL_00fc;
			__obf_state_600_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00be:
				goto __obf_state_600_8;
			IL_0130:
				goto __obf_state_600_1;
			IL_00e6:
				goto __obf_state_600_3;
			IL_00fc:
				goto __obf_state_600_5;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 7:
						((ZoneChessBagRenameResp)(this)).BagSlot = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChessBagRenameResp)(this)).RetInfo));
						break;
					case 5:
						((ZoneChessBagRenameResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00ee;
					case 2:
						((ZoneChessBagRenameResp)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 != (uint)(10)) ? 4 : 9);
						continue;
					case 0:
						num = ((num2 != (uint)(26)) ? 8 : 2);
						continue;
					case 9:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00ee;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 7);
						continue;
					case 6:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_00ee:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
