namespace Vcm.Protocol
{
	public sealed class CellBoxTeamInfo : IMessage<CellBoxTeamInfo>, IMessage, IEquatable<CellBoxTeamInfo>, IDeepCloneable<CellBoxTeamInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxTeamInfo> _parser = new MessageParser<CellBoxTeamInfo>(() => new CellBoxTeamInfo());

		private UnknownFieldSet _unknownFields;

		public const int InfoFieldNumber = 1;

		private CellBoxInfoMsg info_;

		public const int TeamExtraBuildDataFieldNumber = 2;

		private Cfg.TeamExtraBuildData teamExtraBuildData_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxTeamInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[110];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxTeamInfo.Descriptor;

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
		public Cfg.TeamExtraBuildData TeamExtraBuildData
		{
			get
			{
				return teamExtraBuildData_;
			}
			set
			{
				teamExtraBuildData_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo(CellBoxTeamInfo other)
		{
			int num = 3;
			CellBoxTeamInfo cellBoxTeamInfo6 = default;
			CellBoxTeamInfo cellBoxTeamInfo4 = default;
			object obj3 = default;
			CellBoxTeamInfo cellBoxTeamInfo3 = default;
			CellBoxTeamInfo cellBoxTeamInfo = default;
			object obj = default;
			while (true)
			{
				CellBoxTeamInfo cellBoxTeamInfo5;
				object obj4;
				CellBoxTeamInfo cellBoxTeamInfo2;
				object obj2;
				switch (num)
				{
				case 6:
					cellBoxTeamInfo5 = cellBoxTeamInfo6;
					obj4 = null;
					goto IL_00c7;
				case 4:
					cellBoxTeamInfo4.info_ = (CellBoxInfoMsg)obj3;
					if (other.teamExtraBuildData_ == null)
					{
						cellBoxTeamInfo6 = this;
						num = 6;
					}
					else
					{
						cellBoxTeamInfo6 = this;
						num = 0;
					}
					break;
				case 0:
					cellBoxTeamInfo5 = cellBoxTeamInfo6;
					obj4 = ((Cfg.TeamExtraBuildData)(other.teamExtraBuildData_)).Clone();
					goto IL_00c7;
				default:
					this..ctor();
					if (other.info_ == null)
					{
						cellBoxTeamInfo3 = this;
						num = 1;
					}
					else
					{
						cellBoxTeamInfo3 = this;
						num = 5;
					}
					break;
				case 5:
					cellBoxTeamInfo2 = cellBoxTeamInfo3;
					obj2 = ((CellBoxInfoMsg)(other.info_)).Clone();
					goto IL_00a0;
				case 1:
					cellBoxTeamInfo2 = cellBoxTeamInfo3;
					obj2 = null;
					goto IL_00a0;
				case 2:
					{
						cellBoxTeamInfo.teamExtraBuildData_ = (Cfg.TeamExtraBuildData)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a0:
					obj3 = obj2;
					cellBoxTeamInfo4 = cellBoxTeamInfo2;
					num = 4;
					break;
					IL_00c7:
					obj = obj4;
					cellBoxTeamInfo = cellBoxTeamInfo5;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo Clone()
		{
			return new CellBoxTeamInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxTeamInfo)(this)).Equals((CellBoxTeamInfo)(other as CellBoxTeamInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxTeamInfo other)
		{
			int num = ((other == null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = ((!object.Equals(((CellBoxTeamInfo)(this)).Info, ((CellBoxTeamInfo)(other)).Info)) ? 5 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!object.Equals(((CellBoxTeamInfo)(this)).TeamExtraBuildData, ((CellBoxTeamInfo)(other)).TeamExtraBuildData)) ? 0 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 1 : 3);
					break;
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
				case 2:
					if (teamExtraBuildData_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_006e;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (info_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0066;
				case 0:
					num2 ^= ((CellBoxTeamInfo)(this)).Info.GetHashCode();
					goto IL_0066;
				case 1:
					num2 ^= ((CellBoxTeamInfo)(this)).TeamExtraBuildData.GetHashCode();
					goto IL_006e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_006e:
					num = 3;
					continue;
					IL_0066:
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
						goto __obf_state_221_default;
			__obf_state_221_2:
				if (teamExtraBuildData_ != null)
				{
					goto __obf_state_221_4;
				}
				goto IL_008e;
			__obf_state_221_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CellBoxTeamInfo)(this)).Info));
				goto IL_0029;
			__obf_state_221_1:
				if (_unknownFields != null)
				{
					goto __obf_state_221_5;
				}
				return;
			__obf_state_221_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_221_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CellBoxTeamInfo)(this)).TeamExtraBuildData));
				goto IL_008e;
			__obf_state_221_default:
				{
					if (info_ != null)
					{
						goto __obf_state_221_0;
					}
					goto IL_0029;
				}
			IL_008e:
				goto __obf_state_221_1;
			IL_0029:
				goto __obf_state_221_2;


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
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((CellBoxTeamInfo)(this)).Info));
					goto IL_00bb;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((CellBoxTeamInfo)(this)).TeamExtraBuildData))));
					goto IL_0031;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (info_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00bb;
				case 1:
					{
						if (teamExtraBuildData_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0031;
					}
					IL_0031:
					num = 0;
					continue;
					IL_00bb:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxTeamInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_222_default;
			__obf_state_222_4:
				if (info_ == null)
				{
					goto __obf_state_222_5;
				}
				goto IL_0082;
			__obf_state_222_1:
				((CellBoxInfoMsg)(((CellBoxTeamInfo)(this)).Info)).MergeFrom((CellBoxInfoMsg)(((CellBoxTeamInfo)(other)).Info));
				goto IL_00d6;
			__obf_state_222_default:
				if (other.info_ != null)
				{
					goto __obf_state_222_4;
				}
				goto IL_00d6;
			__obf_state_222_5:
				((CellBoxTeamInfo)(this)).Info = (CellBoxInfoMsg)(new CellBoxInfoMsg());
				goto IL_0082;
			__obf_state_222_3:
				if (other.teamExtraBuildData_ != null)
				{
					goto __obf_state_222_2;
				}
				goto IL_00c0;
			__obf_state_222_2:
				if (teamExtraBuildData_ == null)
				{
					goto __obf_state_222_0;
				}
				goto IL_00e1;
			__obf_state_222_6:
				((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(this)).TeamExtraBuildData)).MergeFrom((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(other)).TeamExtraBuildData));
				goto IL_00c0;
			__obf_state_222_0:
				((CellBoxTeamInfo)(this)).TeamExtraBuildData = (Cfg.TeamExtraBuildData)(new Cfg.TeamExtraBuildData());
				goto IL_00e1;
			__obf_state_222_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d6:
				goto __obf_state_222_3;
			IL_00e1:
				goto __obf_state_222_6;
			IL_00c0:
				goto __obf_state_222_7;
			IL_0082:
				goto __obf_state_222_1;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CellBoxTeamInfo)(this)).Info));
						break;
					case 7:
						((CellBoxTeamInfo)(this)).TeamExtraBuildData = (Cfg.TeamExtraBuildData)(new Cfg.TeamExtraBuildData());
						goto IL_0150;
					case 9:
						if (teamExtraBuildData_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0150;
					default:
						num = ((num2 != (uint)(10)) ? 5 : 0);
						continue;
					case 5:
						num = ((num2 != (uint)18) ? 6 : 9);
						continue;
					case 2:
						((CellBoxTeamInfo)(this)).Info = (CellBoxInfoMsg)(new CellBoxInfoMsg());
						goto IL_007f;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CellBoxTeamInfo)(this)).TeamExtraBuildData));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 0:
						{
							if (info_ == null)
							{
								num = 2;
								continue;
							}
							goto IL_007f;
						}
						IL_007f:
						num = 3;
						continue;
						IL_0150:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
