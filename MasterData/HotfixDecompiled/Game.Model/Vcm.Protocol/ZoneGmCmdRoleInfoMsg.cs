namespace Vcm.Protocol
{
	public sealed class ZoneGmCmdRoleInfoMsg : IMessage<ZoneGmCmdRoleInfoMsg>, IMessage, IEquatable<ZoneGmCmdRoleInfoMsg>, IDeepCloneable<ZoneGmCmdRoleInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGmCmdRoleInfoMsg> _parser = new MessageParser<ZoneGmCmdRoleInfoMsg>(() => new ZoneGmCmdRoleInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int CultivateMsgFieldNumber = 1;

		private ZoneGmCmdCultivteInfoMsg cultivateMsg_;

		public const int PlotMsgFieldNumber = 2;

		private ZoneGmCmdPlayMovieInfoMsg plotMsg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGmCmdRoleInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[132];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGmCmdRoleInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public ZoneGmCmdCultivteInfoMsg CultivateMsg
		{
			get
			{
				return cultivateMsg_;
			}
			set
			{
				cultivateMsg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdPlayMovieInfoMsg PlotMsg
		{
			get
			{
				return plotMsg_;
			}
			set
			{
				plotMsg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdRoleInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdRoleInfoMsg(ZoneGmCmdRoleInfoMsg other)
		{
			int num = 1;
			ZoneGmCmdRoleInfoMsg zoneGmCmdRoleInfoMsg6 = default;
			ZoneGmCmdRoleInfoMsg zoneGmCmdRoleInfoMsg3 = default;
			ZoneGmCmdRoleInfoMsg zoneGmCmdRoleInfoMsg4 = default;
			object obj3 = default;
			ZoneGmCmdRoleInfoMsg zoneGmCmdRoleInfoMsg = default;
			object obj = default;
			while (true)
			{
				ZoneGmCmdRoleInfoMsg zoneGmCmdRoleInfoMsg5;
				object obj4;
				ZoneGmCmdRoleInfoMsg zoneGmCmdRoleInfoMsg2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneGmCmdRoleInfoMsg5 = zoneGmCmdRoleInfoMsg6;
					obj4 = ((ZoneGmCmdCultivteInfoMsg)(other.cultivateMsg_)).Clone();
					goto IL_009d;
				default:
					this..ctor();
					if (other.cultivateMsg_ == null)
					{
						zoneGmCmdRoleInfoMsg6 = this;
						num = 4;
					}
					else
					{
						zoneGmCmdRoleInfoMsg6 = this;
						num = 0;
					}
					break;
				case 4:
					zoneGmCmdRoleInfoMsg5 = zoneGmCmdRoleInfoMsg6;
					obj4 = null;
					goto IL_009d;
				case 6:
					zoneGmCmdRoleInfoMsg2 = zoneGmCmdRoleInfoMsg3;
					obj2 = ((ZoneGmCmdPlayMovieInfoMsg)(other.plotMsg_)).Clone();
					goto IL_00c4;
				case 5:
					zoneGmCmdRoleInfoMsg4.cultivateMsg_ = (ZoneGmCmdCultivteInfoMsg)obj3;
					if (other.plotMsg_ == null)
					{
						zoneGmCmdRoleInfoMsg3 = this;
						num = 3;
					}
					else
					{
						zoneGmCmdRoleInfoMsg3 = this;
						num = 6;
					}
					break;
				case 3:
					zoneGmCmdRoleInfoMsg2 = zoneGmCmdRoleInfoMsg3;
					obj2 = null;
					goto IL_00c4;
				case 2:
					{
						zoneGmCmdRoleInfoMsg.plotMsg_ = (ZoneGmCmdPlayMovieInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj4;
					zoneGmCmdRoleInfoMsg4 = zoneGmCmdRoleInfoMsg5;
					num = 5;
					break;
					IL_00c4:
					obj = obj2;
					zoneGmCmdRoleInfoMsg = zoneGmCmdRoleInfoMsg2;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdRoleInfoMsg Clone()
		{
			return new ZoneGmCmdRoleInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGmCmdRoleInfoMsg)(this)).Equals((ZoneGmCmdRoleInfoMsg)(other as ZoneGmCmdRoleInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGmCmdRoleInfoMsg other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = (object.Equals(((ZoneGmCmdRoleInfoMsg)(this)).CultivateMsg, ((ZoneGmCmdRoleInfoMsg)(other)).CultivateMsg) ? 2 : 7);
					break;
				case 2:
					num = (object.Equals(((ZoneGmCmdRoleInfoMsg)(this)).PlotMsg, ((ZoneGmCmdRoleInfoMsg)(other)).PlotMsg) ? 4 : 3);
					break;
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
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneGmCmdRoleInfoMsg)(this)).PlotMsg.GetHashCode();
					goto IL_0033;
				default:
					num2 = 1;
					if (cultivateMsg_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0076;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneGmCmdRoleInfoMsg)(this)).CultivateMsg.GetHashCode()));
					goto IL_0076;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					{
						if (plotMsg_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_0033;
					}
					IL_0033:
					num = 4;
					continue;
					IL_0076:
					num = 1;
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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGmCmdRoleInfoMsg)(this)).CultivateMsg));
					goto IL_003e;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGmCmdRoleInfoMsg)(this)).PlotMsg));
					break;
				case 1:
					if (plotMsg_ != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (cultivateMsg_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_003e;
				case 4:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_003e:
					num = 1;
					continue;
				}
				num = 0;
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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGmCmdRoleInfoMsg)(this)).CultivateMsg))))));
					goto IL_0041;
				case 0:
					if (plotMsg_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00d8;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (cultivateMsg_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0041;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGmCmdRoleInfoMsg)(this)).PlotMsg));
						goto IL_00d8;
					}
					IL_00d8:
					num = 4;
					continue;
					IL_0041:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGmCmdRoleInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_256_default;
			__obf_state_256_2:
				if (other.plotMsg_ != null)
				{
					goto __obf_state_256_7;
				}
				goto IL_012f;
			__obf_state_256_4:
				((ZoneGmCmdPlayMovieInfoMsg)(((ZoneGmCmdRoleInfoMsg)(this)).PlotMsg)).MergeFrom((ZoneGmCmdPlayMovieInfoMsg)(((ZoneGmCmdRoleInfoMsg)(other)).PlotMsg));
				goto IL_012f;
			__obf_state_256_6:
				((ZoneGmCmdRoleInfoMsg)(this)).CultivateMsg = (ZoneGmCmdCultivteInfoMsg)(new ZoneGmCmdCultivteInfoMsg());
				goto IL_0123;
			__obf_state_256_1:
				((ZoneGmCmdCultivteInfoMsg)(((ZoneGmCmdRoleInfoMsg)(this)).CultivateMsg)).MergeFrom((ZoneGmCmdCultivteInfoMsg)(((ZoneGmCmdRoleInfoMsg)(other)).CultivateMsg));
				goto IL_0094;
			__obf_state_256_0:
				((ZoneGmCmdRoleInfoMsg)(this)).PlotMsg = (ZoneGmCmdPlayMovieInfoMsg)(new ZoneGmCmdPlayMovieInfoMsg());
				goto IL_00d7;
			__obf_state_256_default:
				if (other.cultivateMsg_ != null)
				{
					goto __obf_state_256_5;
				}
				goto IL_0094;
			__obf_state_256_5:
				if (cultivateMsg_ == null)
				{
					goto __obf_state_256_6;
				}
				goto IL_0123;
			__obf_state_256_7:
				if (plotMsg_ == null)
				{
					goto __obf_state_256_0;
				}
				goto IL_00d7;
			__obf_state_256_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_012f:
				goto __obf_state_256_8;
			IL_00d7:
				goto __obf_state_256_4;
			IL_0094:
				goto __obf_state_256_2;
			IL_0123:
				goto __obf_state_256_1;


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
					case 9:
						if (cultivateMsg_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_0127;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 9);
						continue;
					case 8:
						((ZoneGmCmdRoleInfoMsg)(this)).CultivateMsg = (ZoneGmCmdCultivteInfoMsg)(new ZoneGmCmdCultivteInfoMsg());
						goto IL_0127;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGmCmdRoleInfoMsg)(this)).CultivateMsg));
						break;
					case 2:
						((ZoneGmCmdRoleInfoMsg)(this)).PlotMsg = (ZoneGmCmdPlayMovieInfoMsg)(new ZoneGmCmdPlayMovieInfoMsg());
						goto IL_00b8;
					case 5:
						if (plotMsg_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00b8;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGmCmdRoleInfoMsg)(this)).PlotMsg));
						break;
					case 1:
						{
							num = ((num2 != (uint)18) ? 7 : 5);
							continue;
						}
						IL_0127:
						num = 3;
						continue;
						IL_00b8:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
