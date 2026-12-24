namespace Vcm.Protocol
{
	public sealed class CellBoxBoardChessInfoMsg : IMessage<CellBoxBoardChessInfoMsg>, IMessage, IEquatable<CellBoxBoardChessInfoMsg>, IDeepCloneable<CellBoxBoardChessInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxBoardChessInfoMsg> _parser = new MessageParser<CellBoxBoardChessInfoMsg>(() => new CellBoxBoardChessInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IdxFieldNumber = 1;

		private int idx_;

		public const int InstanceIdFieldNumber = 2;

		private int instanceId_;

		public const int PosFieldNumber = 3;

		private CellBoxBoardChessPostionInfoMsg pos_;

		public const int InfoFieldNumber = 4;

		private CellBoxChessInfoMsg info_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxBoardChessInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[105];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxBoardChessInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int Idx
		{
			get
			{
				return idx_;
			}
			set
			{
				idx_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxBoardChessPostionInfoMsg Pos
		{
			get
			{
				return pos_;
			}
			set
			{
				pos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxChessInfoMsg Info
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
		public CellBoxBoardChessInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxBoardChessInfoMsg(CellBoxBoardChessInfoMsg other)
		{
			int num = 1;
			CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg5 = default;
			CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg3 = default;
			CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg6 = default;
			object obj4 = default;
			CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg = default;
			object obj = default;
			while (true)
			{
				CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg4;
				object obj3;
				CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg2;
				object obj2;
				switch (num)
				{
				case 4:
					cellBoxBoardChessInfoMsg4 = cellBoxBoardChessInfoMsg5;
					obj3 = null;
					goto IL_00e2;
				case 2:
					cellBoxBoardChessInfoMsg2 = cellBoxBoardChessInfoMsg3;
					obj2 = ((CellBoxBoardChessPostionInfoMsg)(other.pos_)).Clone();
					goto IL_00bb;
				case 0:
					cellBoxBoardChessInfoMsg6.pos_ = (CellBoxBoardChessPostionInfoMsg)obj4;
					if (other.info_ == null)
					{
						cellBoxBoardChessInfoMsg5 = this;
						num = 4;
					}
					else
					{
						cellBoxBoardChessInfoMsg5 = this;
						num = 5;
					}
					continue;
				case 5:
					cellBoxBoardChessInfoMsg4 = cellBoxBoardChessInfoMsg5;
					obj3 = ((CellBoxChessInfoMsg)(other.info_)).Clone();
					goto IL_00e2;
				case 3:
					cellBoxBoardChessInfoMsg2 = cellBoxBoardChessInfoMsg3;
					obj2 = null;
					goto IL_00bb;
				case 6:
					{
						cellBoxBoardChessInfoMsg.info_ = (CellBoxChessInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00e2:
					obj = obj3;
					cellBoxBoardChessInfoMsg = cellBoxBoardChessInfoMsg4;
					num = 6;
					continue;
					IL_00bb:
					obj4 = obj2;
					cellBoxBoardChessInfoMsg6 = cellBoxBoardChessInfoMsg2;
					num = 0;
					continue;
				}
				this..ctor();
				idx_ = other.idx_;
				instanceId_ = other.instanceId_;
				if (other.pos_ == null)
				{
					cellBoxBoardChessInfoMsg3 = this;
					num = 3;
				}
				else
				{
					cellBoxBoardChessInfoMsg3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public CellBoxBoardChessInfoMsg Clone()
		{
			return new CellBoxBoardChessInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxBoardChessInfoMsg)(this)).Equals((CellBoxBoardChessInfoMsg)(other as CellBoxBoardChessInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxBoardChessInfoMsg other)
		{
			int num = ((other != null) ? 4 : 7);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((CellBoxBoardChessInfoMsg)(this)).Pos, ((CellBoxBoardChessInfoMsg)(other)).Pos) ? 9 : 0);
					break;
				case 11:
					num = ((((CellBoxBoardChessInfoMsg)(this)).InstanceId != ((CellBoxBoardChessInfoMsg)(other)).InstanceId) ? 6 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				case 9:
					num = ((!object.Equals(((CellBoxBoardChessInfoMsg)(this)).Info, ((CellBoxBoardChessInfoMsg)(other)).Info)) ? 3 : 1);
					break;
				case 4:
					num = ((other == this) ? 2 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((CellBoxBoardChessInfoMsg)(this)).Idx != ((CellBoxBoardChessInfoMsg)(other)).Idx) ? 8 : 11);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 ^= ((CellBoxBoardChessInfoMsg)(this)).Idx.GetHashCode();
					goto IL_008d;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((CellBoxBoardChessInfoMsg)(this)).InstanceId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00e4;
				case 5:
					num2 = ExprUtility.Xor((num2), (((CellBoxBoardChessInfoMsg)(this)).InstanceId.GetHashCode()));
					goto IL_00e4;
				case 9:
					if (pos_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0059;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CellBoxBoardChessInfoMsg)(this)).Idx != 0)
					{
						num = 8;
						continue;
					}
					goto IL_008d;
				case 6:
					if (info_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0098;
				case 1:
					num2 ^= ((CellBoxBoardChessInfoMsg)(this)).Info.GetHashCode();
					goto IL_0098;
				case 0:
					{
						num2 ^= ((CellBoxBoardChessInfoMsg)(this)).Pos.GetHashCode();
						goto IL_0059;
					}
					IL_00e4:
					num = 9;
					continue;
					IL_0098:
					num = 4;
					continue;
					IL_008d:
					num = 2;
					continue;
					IL_0059:
					num = 6;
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
						goto __obf_state_211_default;
			__obf_state_211_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardChessInfoMsg)(this)).Idx));
				goto IL_00dc;
			__obf_state_211_3:
				if (_unknownFields != null)
				{
					goto __obf_state_211_7;
				}
				return;
			__obf_state_211_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardChessInfoMsg)(this)).InstanceId));
				goto IL_00d1;
			__obf_state_211_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_211_default:
				if (((CellBoxBoardChessInfoMsg)(this)).Idx != 0)
				{
					goto __obf_state_211_8;
				}
				goto IL_00dc;
			__obf_state_211_2:
				if (info_ != null)
				{
					goto __obf_state_211_1;
				}
				goto IL_00f1;
			__obf_state_211_4:
				if (pos_ != null)
				{
					goto __obf_state_211_5;
				}
				goto IL_00bb;
			__obf_state_211_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CellBoxBoardChessInfoMsg)(this)).Pos));
				goto IL_00bb;
			__obf_state_211_0:
				if (((CellBoxBoardChessInfoMsg)(this)).InstanceId != 0)
				{
					goto __obf_state_211_6;
				}
				goto IL_00d1;
			__obf_state_211_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CellBoxBoardChessInfoMsg)(this)).Info));
					goto IL_00f1;
				}
			IL_00d1:
				goto __obf_state_211_4;
			IL_00bb:
				goto __obf_state_211_2;
			IL_00dc:
				goto __obf_state_211_0;
			IL_00f1:
				goto __obf_state_211_3;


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
					if (((CellBoxBoardChessInfoMsg)(this)).Idx != 0)
					{
						num = 6;
						continue;
					}
					goto IL_005c;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardChessInfoMsg)(this)).InstanceId));
					goto IL_0036;
				case 3:
					if (info_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0084;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((CellBoxBoardChessInfoMsg)(this)).Pos))));
					goto IL_00c2;
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardChessInfoMsg)(this)).Idx));
					goto IL_005c;
				case 9:
					if (pos_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00c2;
				case 8:
					if (((CellBoxBoardChessInfoMsg)(this)).InstanceId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0036;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((CellBoxBoardChessInfoMsg)(this)).Info));
						goto IL_0084;
					}
					IL_0036:
					num = 9;
					continue;
					IL_00c2:
					num = 3;
					continue;
					IL_005c:
					num = 8;
					continue;
					IL_0084:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxBoardChessInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_212_default;
			__obf_state_212_default:
				if (((CellBoxBoardChessInfoMsg)(other)).Idx != 0)
				{
					goto __obf_state_212_11;
				}
				goto IL_00ae;
			__obf_state_212_3:
				((CellBoxBoardChessInfoMsg)(this)).InstanceId = (((CellBoxBoardChessInfoMsg)(other)).InstanceId);
				goto IL_01b0;
			__obf_state_212_10:
				if (other.info_ != null)
				{
					goto __obf_state_212_12;
				}
				goto IL_0044;
			__obf_state_212_12:
				if (info_ == null)
				{
					goto __obf_state_212_1;
				}
				goto IL_0099;
			__obf_state_212_1:
				((CellBoxBoardChessInfoMsg)(this)).Info = (CellBoxChessInfoMsg)(new CellBoxChessInfoMsg());
				goto IL_0099;
			__obf_state_212_0:
				((CellBoxBoardChessPostionInfoMsg)(((CellBoxBoardChessInfoMsg)(this)).Pos)).MergeFrom((CellBoxBoardChessPostionInfoMsg)(((CellBoxBoardChessInfoMsg)(other)).Pos));
				goto IL_0076;
			__obf_state_212_5:
				((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(this)).Info)).MergeFrom((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(other)).Info));
				goto IL_0044;
			__obf_state_212_11:
				((CellBoxBoardChessInfoMsg)(this)).Idx = (((CellBoxBoardChessInfoMsg)(other)).Idx);
				goto IL_00ae;
			__obf_state_212_7:
				((CellBoxBoardChessInfoMsg)(this)).Pos = (CellBoxBoardChessPostionInfoMsg)(new CellBoxBoardChessPostionInfoMsg());
				goto IL_019a;
			__obf_state_212_6:
				if (((CellBoxBoardChessInfoMsg)(other)).InstanceId != 0)
				{
					goto __obf_state_212_3;
				}
				goto IL_01b0;
			__obf_state_212_4:
				if (other.pos_ != null)
				{
					goto __obf_state_212_9;
				}
				goto IL_0076;
			__obf_state_212_9:
				if (pos_ == null)
				{
					goto __obf_state_212_7;
				}
				goto IL_019a;
			__obf_state_212_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_212_2;
			IL_01b0:
				goto __obf_state_212_4;
			IL_019a:
				goto __obf_state_212_0;
			IL_0076:
				goto __obf_state_212_10;
			IL_0099:
				goto __obf_state_212_5;
			IL_00ae:
				goto __obf_state_212_6;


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
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CellBoxBoardChessInfoMsg)(this)).Pos));
						break;
					case 10:
						num = ((num2 != (uint)8) ? 12 : 0);
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)16) ? 8 : 10);
						continue;
					case 8:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 6 : 4);
						continue;
					case 6:
						if (pos_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0191;
					case 5:
						((CellBoxBoardChessInfoMsg)(this)).Info = (CellBoxChessInfoMsg)(new CellBoxChessInfoMsg());
						goto IL_01e5;
					case 12:
						if (num2 != (uint)16)
						{
							goto IL_00f3;
						}
						num = 11;
						continue;
					case 11:
						((CellBoxBoardChessInfoMsg)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 14;
							continue;
						}
						return;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CellBoxBoardChessInfoMsg)(this)).Info));
						break;
					case 0:
						((CellBoxBoardChessInfoMsg)(this)).Idx = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)34)
						{
							goto IL_00f3;
						}
						num = 13;
						continue;
					case 2:
						((CellBoxBoardChessInfoMsg)(this)).Pos = (CellBoxBoardChessPostionInfoMsg)(new CellBoxBoardChessPostionInfoMsg());
						goto IL_0191;
					case 13:
						{
							if (info_ == null)
							{
								num = 5;
								continue;
							}
							goto IL_01e5;
						}
						IL_00f3:
						num = 9;
						continue;
						IL_01e5:
						num = 1;
						continue;
						IL_0191:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
