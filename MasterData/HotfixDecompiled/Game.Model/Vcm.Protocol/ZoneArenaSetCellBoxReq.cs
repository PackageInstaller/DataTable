namespace Vcm.Protocol
{
	public sealed class ZoneArenaSetCellBoxReq : IMessage<ZoneArenaSetCellBoxReq>, IMessage, IEquatable<ZoneArenaSetCellBoxReq>, IDeepCloneable<ZoneArenaSetCellBoxReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaSetCellBoxReq> _parser = new MessageParser<ZoneArenaSetCellBoxReq>(() => new ZoneArenaSetCellBoxReq());

		private UnknownFieldSet _unknownFields;

		public const int CellBoxTeamFieldNumber = 1;

		private CellBoxTeamInfo cellBoxTeam_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaSetCellBoxReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaSetCellBoxReq.Descriptor;

		[DebuggerNonUserCode]
		public CellBoxTeamInfo CellBoxTeam
		{
			get
			{
				return cellBoxTeam_;
			}
			set
			{
				cellBoxTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSetCellBoxReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaSetCellBoxReq(ZoneArenaSetCellBoxReq other)
		{
			int num = 2;
			ZoneArenaSetCellBoxReq zoneArenaSetCellBoxReq3 = default;
			ZoneArenaSetCellBoxReq zoneArenaSetCellBoxReq = default;
			object obj = default;
			while (true)
			{
				ZoneArenaSetCellBoxReq zoneArenaSetCellBoxReq2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneArenaSetCellBoxReq2 = zoneArenaSetCellBoxReq3;
					obj2 = ((CellBoxTeamInfo)(other.cellBoxTeam_)).Clone();
					goto IL_0060;
				case 1:
					zoneArenaSetCellBoxReq2 = zoneArenaSetCellBoxReq3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneArenaSetCellBoxReq.cellBoxTeam_ = (CellBoxTeamInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneArenaSetCellBoxReq = zoneArenaSetCellBoxReq2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.cellBoxTeam_ == null)
				{
					zoneArenaSetCellBoxReq3 = this;
					num = 1;
				}
				else
				{
					zoneArenaSetCellBoxReq3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSetCellBoxReq Clone()
		{
			return new ZoneArenaSetCellBoxReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaSetCellBoxReq)(this)).Equals((ZoneArenaSetCellBoxReq)(other as ZoneArenaSetCellBoxReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaSetCellBoxReq other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 3 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (object.Equals(((ZoneArenaSetCellBoxReq)(this)).CellBoxTeam, ((ZoneArenaSetCellBoxReq)(other)).CellBoxTeam) ? 5 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
				case 2:
					num2 ^= ((ZoneArenaSetCellBoxReq)(this)).CellBoxTeam.GetHashCode();
					goto IL_0043;
				default:
					num2 = 1;
					if (cellBoxTeam_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0043;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0043:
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
						goto __obf_state_431_default;
			__obf_state_431_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_431_default:
				if (cellBoxTeam_ != null)
				{
					goto __obf_state_431_0;
				}
				goto IL_004b;
			__obf_state_431_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaSetCellBoxReq)(this)).CellBoxTeam));
				goto IL_004b;
			__obf_state_431_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_431_1;
					}
					return;
				}
			IL_004b:
				goto __obf_state_431_3;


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
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaSetCellBoxReq)(this)).CellBoxTeam))))));
					goto IL_007a;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (cellBoxTeam_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_007a;
					}
					IL_007a:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaSetCellBoxReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_432_default;
			__obf_state_432_0:
				((CellBoxTeamInfo)(((ZoneArenaSetCellBoxReq)(this)).CellBoxTeam)).MergeFrom((CellBoxTeamInfo)(((ZoneArenaSetCellBoxReq)(other)).CellBoxTeam));
				goto IL_004b;
			__obf_state_432_4:
				if (cellBoxTeam_ == null)
				{
					goto __obf_state_432_2;
				}
				goto IL_008d;
			__obf_state_432_default:
				if (other.cellBoxTeam_ != null)
				{
					goto __obf_state_432_4;
				}
				goto IL_004b;
			__obf_state_432_2:
				((ZoneArenaSetCellBoxReq)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_008d;
			__obf_state_432_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004b:
				goto __obf_state_432_1;
			IL_008d:
				goto __obf_state_432_0;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (cellBoxTeam_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00c1;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 5 : 0);
						continue;
					case 1:
						((ZoneArenaSetCellBoxReq)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_00c1;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaSetCellBoxReq)(this)).CellBoxTeam));
						break;
					case 2:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 3;
								continue;
							}
							return;
						}
						IL_00c1:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
