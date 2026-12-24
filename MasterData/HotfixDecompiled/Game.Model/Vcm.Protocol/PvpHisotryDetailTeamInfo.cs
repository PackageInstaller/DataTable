namespace Vcm.Protocol
{
	public sealed class PvpHisotryDetailTeamInfo : IMessage<PvpHisotryDetailTeamInfo>, IMessage, IEquatable<PvpHisotryDetailTeamInfo>, IDeepCloneable<PvpHisotryDetailTeamInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpHisotryDetailTeamInfo> _parser = new MessageParser<PvpHisotryDetailTeamInfo>(() => new PvpHisotryDetailTeamInfo());

		private UnknownFieldSet _unknownFields;

		public const int GidFieldNumber = 1;

		private ulong gid_;

		public const int CellBoxTeamFieldNumber = 2;

		private CellBoxTeamInfo cellBoxTeam_;

		[DebuggerNonUserCode]
		public static MessageParser<PvpHisotryDetailTeamInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[47];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpHisotryDetailTeamInfo.Descriptor;

		[DebuggerNonUserCode]
		public ulong Gid
		{
			get
			{
				return gid_;
			}
			set
			{
				gid_ = value;
			}
		}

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
		public PvpHisotryDetailTeamInfo()
		{
		}

		[DebuggerNonUserCode]
		public PvpHisotryDetailTeamInfo(PvpHisotryDetailTeamInfo other)
		{
			int num = 1;
			PvpHisotryDetailTeamInfo pvpHisotryDetailTeamInfo3 = default;
			PvpHisotryDetailTeamInfo pvpHisotryDetailTeamInfo = default;
			object obj = default;
			while (true)
			{
				PvpHisotryDetailTeamInfo pvpHisotryDetailTeamInfo2;
				object obj2;
				switch (num)
				{
				case 3:
					pvpHisotryDetailTeamInfo2 = pvpHisotryDetailTeamInfo3;
					obj2 = null;
					goto IL_006c;
				case 2:
					pvpHisotryDetailTeamInfo2 = pvpHisotryDetailTeamInfo3;
					obj2 = ((CellBoxTeamInfo)(other.cellBoxTeam_)).Clone();
					goto IL_006c;
				case 0:
					{
						pvpHisotryDetailTeamInfo.cellBoxTeam_ = (CellBoxTeamInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					pvpHisotryDetailTeamInfo = pvpHisotryDetailTeamInfo2;
					num = 0;
					continue;
				}
				this..ctor();
				gid_ = other.gid_;
				if (other.cellBoxTeam_ == null)
				{
					pvpHisotryDetailTeamInfo3 = this;
					num = 3;
				}
				else
				{
					pvpHisotryDetailTeamInfo3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public PvpHisotryDetailTeamInfo Clone()
		{
			return new PvpHisotryDetailTeamInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpHisotryDetailTeamInfo)(this)).Equals((PvpHisotryDetailTeamInfo)(other as PvpHisotryDetailTeamInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpHisotryDetailTeamInfo other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (object.Equals(((PvpHisotryDetailTeamInfo)(this)).CellBoxTeam, ((PvpHisotryDetailTeamInfo)(other)).CellBoxTeam) ? 3 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
				case 4:
					num = ((other != this) ? 7 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((((PvpHisotryDetailTeamInfo)(this)).Gid != ((PvpHisotryDetailTeamInfo)(other)).Gid) ? 1 : 2);
					break;
				case 3:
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
				case 5:
					num2 = ExprUtility.Xor((num2), (((PvpHisotryDetailTeamInfo)(this)).CellBoxTeam.GetHashCode()));
					goto IL_0026;
				default:
					num2 = 1;
					if (((PvpHisotryDetailTeamInfo)(this)).Gid != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_0067;
				case 0:
					if (cellBoxTeam_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 ^= ((PvpHisotryDetailTeamInfo)(this)).Gid.GetHashCode();
					goto IL_0067;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0067:
					num = 0;
					continue;
					IL_0026:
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
						goto __obf_state_114_default;
			__obf_state_114_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_114_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PvpHisotryDetailTeamInfo)(this)).CellBoxTeam));
				goto IL_006f;
			__obf_state_114_2:
				if (cellBoxTeam_ != null)
				{
					goto __obf_state_114_1;
				}
				goto IL_006f;
			__obf_state_114_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((PvpHisotryDetailTeamInfo)(this)).Gid));
				goto IL_00d4;
			__obf_state_114_3:
				if (_unknownFields != null)
				{
					goto __obf_state_114_5;
				}
				return;
			__obf_state_114_default:
				{
					if (((PvpHisotryDetailTeamInfo)(this)).Gid != 0L)
					{
						goto __obf_state_114_0;
					}
					goto IL_00d4;
				}
			IL_006f:
				goto __obf_state_114_3;
			IL_00d4:
				goto __obf_state_114_2;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PvpHisotryDetailTeamInfo)(this)).Gid != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_00aa;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt64Size((((PvpHisotryDetailTeamInfo)(this)).Gid))));
					goto IL_00aa;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((PvpHisotryDetailTeamInfo)(this)).CellBoxTeam))))));
					goto IL_0052;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (cellBoxTeam_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0052;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00aa:
					num = 1;
					continue;
					IL_0052:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpHisotryDetailTeamInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_115_default;
			__obf_state_115_1:
				if (other.cellBoxTeam_ != null)
				{
					goto __obf_state_115_4;
				}
				goto IL_00a9;
			__obf_state_115_default:
				if (((PvpHisotryDetailTeamInfo)(other)).Gid != 0L)
				{
					goto __obf_state_115_3;
				}
				goto IL_0041;
			__obf_state_115_4:
				if (cellBoxTeam_ == null)
				{
					goto __obf_state_115_0;
				}
				goto IL_002f;
			__obf_state_115_3:
				((PvpHisotryDetailTeamInfo)(this)).Gid = (((PvpHisotryDetailTeamInfo)(other)).Gid);
				goto IL_0041;
			__obf_state_115_0:
				((PvpHisotryDetailTeamInfo)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_002f;
			__obf_state_115_2:
				((CellBoxTeamInfo)(((PvpHisotryDetailTeamInfo)(this)).CellBoxTeam)).MergeFrom((CellBoxTeamInfo)(((PvpHisotryDetailTeamInfo)(other)).CellBoxTeam));
				goto IL_00a9;
			__obf_state_115_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_115_2;
			IL_00a9:
				goto __obf_state_115_6;
			IL_0041:
				goto __obf_state_115_1;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PvpHisotryDetailTeamInfo)(this)).CellBoxTeam));
						break;
					case 7:
						if (cellBoxTeam_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0033;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 == (uint)18) ? 7 : 4);
						continue;
					default:
						num = ((num2 == (uint)8) ? 6 : 1);
						continue;
					case 6:
						((PvpHisotryDetailTeamInfo)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 5:
						{
							((PvpHisotryDetailTeamInfo)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
							goto IL_0033;
						}
						IL_0033:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
