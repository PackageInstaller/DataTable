namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryCellBoxEditReq : IMessage<ZoneGloryMemoryCellBoxEditReq>, IMessage, IEquatable<ZoneGloryMemoryCellBoxEditReq>, IDeepCloneable<ZoneGloryMemoryCellBoxEditReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryCellBoxEditReq> _parser = new MessageParser<ZoneGloryMemoryCellBoxEditReq>(() => new ZoneGloryMemoryCellBoxEditReq());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int SlotIdFieldNumber = 2;

		private int slotId_;

		public const int InfoFieldNumber = 3;

		private CellBoxInfoMsg info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryCellBoxEditReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryCellBoxEditReq.Descriptor;

		[DebuggerNonUserCode]
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SlotId
		{
			get
			{
				return slotId_;
			}
			set
			{
				slotId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxInfoMsg Info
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
		public ZoneGloryMemoryCellBoxEditReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCellBoxEditReq(ZoneGloryMemoryCellBoxEditReq other)
		{
			int num = 3;
			ZoneGloryMemoryCellBoxEditReq zoneGloryMemoryCellBoxEditReq3 = default;
			ZoneGloryMemoryCellBoxEditReq zoneGloryMemoryCellBoxEditReq = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemoryCellBoxEditReq zoneGloryMemoryCellBoxEditReq2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneGloryMemoryCellBoxEditReq2 = zoneGloryMemoryCellBoxEditReq3;
					obj2 = ((CellBoxInfoMsg)(other.info_)).Clone();
					goto IL_0078;
				case 1:
					zoneGloryMemoryCellBoxEditReq2 = zoneGloryMemoryCellBoxEditReq3;
					obj2 = null;
					goto IL_0078;
				case 2:
					{
						zoneGloryMemoryCellBoxEditReq.info_ = (CellBoxInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0078:
					obj = obj2;
					zoneGloryMemoryCellBoxEditReq = zoneGloryMemoryCellBoxEditReq2;
					num = 2;
					continue;
				}
				this..ctor();
				teamId_ = other.teamId_;
				slotId_ = other.slotId_;
				if (other.info_ == null)
				{
					zoneGloryMemoryCellBoxEditReq3 = this;
					num = 1;
				}
				else
				{
					zoneGloryMemoryCellBoxEditReq3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCellBoxEditReq Clone()
		{
			return new ZoneGloryMemoryCellBoxEditReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryCellBoxEditReq)(this)).Equals((ZoneGloryMemoryCellBoxEditReq)(other as ZoneGloryMemoryCellBoxEditReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryCellBoxEditReq other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 8 : 7);
					break;
				case 8:
					num = ((((ZoneGloryMemoryCellBoxEditReq)(this)).TeamId != ((ZoneGloryMemoryCellBoxEditReq)(other)).TeamId) ? 3 : 6);
					break;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneGloryMemoryCellBoxEditReq)(this)).SlotId != ((ZoneGloryMemoryCellBoxEditReq)(other)).SlotId) ? 4 : 1);
					break;
				case 1:
					num = ((!object.Equals(((ZoneGloryMemoryCellBoxEditReq)(this)).Info, ((ZoneGloryMemoryCellBoxEditReq)(other)).Info)) ? 9 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					if (info_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_013b;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryCellBoxEditReq)(this)).Info.GetHashCode()));
					goto IL_013b;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryCellBoxEditReq)(this)).TeamId.GetHashCode()));
					goto IL_004e;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					if (((ZoneGloryMemoryCellBoxEditReq)(this)).SlotId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007f;
				default:
					num2 = 1;
					if (((ZoneGloryMemoryCellBoxEditReq)(this)).TeamId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004e;
				case 4:
					{
						num2 ^= ((ZoneGloryMemoryCellBoxEditReq)(this)).SlotId.GetHashCode();
						goto IL_007f;
					}
					IL_013b:
					num = 6;
					continue;
					IL_007f:
					num = 3;
					continue;
					IL_004e:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemoryCellBoxEditReq)(this)).Info));
					break;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryCellBoxEditReq)(this)).TeamId));
					goto IL_0114;
				case 7:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					if (info_ != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryCellBoxEditReq)(this)).SlotId));
					goto IL_0046;
				case 6:
					if (((ZoneGloryMemoryCellBoxEditReq)(this)).SlotId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0046;
				default:
					{
						if (((ZoneGloryMemoryCellBoxEditReq)(this)).TeamId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0114;
					}
					IL_0114:
					num = 6;
					continue;
					IL_0046:
					num = 3;
					continue;
				}
				num = 1;
			}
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
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryCellBoxEditReq)(this)).SlotId));
					goto IL_0091;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneGloryMemoryCellBoxEditReq)(this)).TeamId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_016e;
				case 3:
					if (info_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00c7;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryCellBoxEditReq)(this)).TeamId))))));
					goto IL_016e;
				case 0:
					if (((ZoneGloryMemoryCellBoxEditReq)(this)).SlotId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0091;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemoryCellBoxEditReq)(this)).Info))));
					goto IL_00c7;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0091:
					num = 3;
					continue;
					IL_00c7:
					num = 1;
					continue;
					IL_016e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryCellBoxEditReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_933_default;
			__obf_state_933_7:
				if (info_ == null)
				{
					goto __obf_state_933_8;
				}
				goto IL_008b;
			__obf_state_933_8:
				((ZoneGloryMemoryCellBoxEditReq)(this)).Info = (CellBoxInfoMsg)(new CellBoxInfoMsg());
				goto IL_008b;
			__obf_state_933_5:
				((CellBoxInfoMsg)(((ZoneGloryMemoryCellBoxEditReq)(this)).Info)).MergeFrom((CellBoxInfoMsg)(((ZoneGloryMemoryCellBoxEditReq)(other)).Info));
				goto IL_00da;
			__obf_state_933_2:
				((ZoneGloryMemoryCellBoxEditReq)(this)).TeamId = (((ZoneGloryMemoryCellBoxEditReq)(other)).TeamId);
				goto IL_010e;
			__obf_state_933_0:
				if (other.info_ != null)
				{
					goto __obf_state_933_7;
				}
				goto IL_00da;
			__obf_state_933_default:
				if (((ZoneGloryMemoryCellBoxEditReq)(other)).TeamId != 0)
				{
					goto __obf_state_933_2;
				}
				goto IL_010e;
			__obf_state_933_4:
				if (((ZoneGloryMemoryCellBoxEditReq)(other)).SlotId != 0)
				{
					goto __obf_state_933_6;
				}
				goto IL_0119;
			__obf_state_933_6:
				((ZoneGloryMemoryCellBoxEditReq)(this)).SlotId = (((ZoneGloryMemoryCellBoxEditReq)(other)).SlotId);
				goto IL_0119;
			__obf_state_933_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0119:
				goto __obf_state_933_0;
			IL_008b:
				goto __obf_state_933_5;
			IL_010e:
				goto __obf_state_933_4;
			IL_00da:
				goto __obf_state_933_1;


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
					default:
						num = ((num2 != (uint)8) ? 8 : 5);
						continue;
					case 8:
						num = ((num2 == (uint)16) ? 4 : 2);
						continue;
					case 7:
						if (info_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0070;
					case 5:
						((ZoneGloryMemoryCellBoxEditReq)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						((ZoneGloryMemoryCellBoxEditReq)(this)).SlotId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemoryCellBoxEditReq)(this)).Info));
						break;
					case 1:
						((ZoneGloryMemoryCellBoxEditReq)(this)).Info = (CellBoxInfoMsg)(new CellBoxInfoMsg());
						goto IL_0070;
					case 2:
						{
							num = ((num2 == (uint)(26)) ? 7 : 9);
							continue;
						}
						IL_0070:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
