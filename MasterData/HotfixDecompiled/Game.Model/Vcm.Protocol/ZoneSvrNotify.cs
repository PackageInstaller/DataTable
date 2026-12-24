namespace Vcm.Protocol
{
	public sealed class ZoneSvrNotify : IMessage<ZoneSvrNotify>, IMessage, IEquatable<ZoneSvrNotify>, IDeepCloneable<ZoneSvrNotify>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneSvrNotify> _parser = new MessageParser<ZoneSvrNotify>(() => new ZoneSvrNotify());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int AppUpdateFieldNumber = 2;

		private int appUpdate_;

		public const int ResUpdateFieldNumber = 3;

		private int resUpdate_;

		public const int CurClientVersionFieldNumber = 4;

		private ClientVersionMsg curClientVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneSvrNotify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneSvrNotify.Descriptor;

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
		public int AppUpdate
		{
			get
			{
				return appUpdate_;
			}
			set
			{
				appUpdate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResUpdate
		{
			get
			{
				return resUpdate_;
			}
			set
			{
				resUpdate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionMsg CurClientVersion
		{
			get
			{
				return curClientVersion_;
			}
			set
			{
				curClientVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneSvrNotify()
		{
		}

		[DebuggerNonUserCode]
		public ZoneSvrNotify(ZoneSvrNotify other)
		{
			int num = 1;
			ZoneSvrNotify zoneSvrNotify3 = default;
			ZoneSvrNotify zoneSvrNotify5 = default;
			ZoneSvrNotify zoneSvrNotify4 = default;
			object obj3 = default;
			ZoneSvrNotify zoneSvrNotify = default;
			object obj = default;
			while (true)
			{
				ZoneSvrNotify zoneSvrNotify2;
				object obj2;
				ZoneSvrNotify zoneSvrNotify6;
				object obj4;
				switch (num)
				{
				case 3:
					zoneSvrNotify2 = zoneSvrNotify3;
					obj2 = null;
					goto IL_00bb;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneSvrNotify3 = this;
						num = 3;
					}
					else
					{
						zoneSvrNotify3 = this;
						num = 6;
					}
					break;
				case 0:
					zoneSvrNotify6 = zoneSvrNotify5;
					obj4 = null;
					goto IL_00e2;
				case 5:
					zoneSvrNotify6 = zoneSvrNotify5;
					obj4 = ((ClientVersionMsg)(other.curClientVersion_)).Clone();
					goto IL_00e2;
				case 4:
					zoneSvrNotify4.retInfo_ = (RetInfo)obj3;
					appUpdate_ = other.appUpdate_;
					resUpdate_ = other.resUpdate_;
					if (other.curClientVersion_ == null)
					{
						zoneSvrNotify5 = this;
						num = 0;
					}
					else
					{
						zoneSvrNotify5 = this;
						num = 5;
					}
					break;
				case 6:
					zoneSvrNotify2 = zoneSvrNotify3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00bb;
				case 2:
					{
						zoneSvrNotify.curClientVersion_ = (ClientVersionMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00bb:
					obj3 = obj2;
					zoneSvrNotify4 = zoneSvrNotify2;
					num = 4;
					break;
					IL_00e2:
					obj = obj4;
					zoneSvrNotify = zoneSvrNotify6;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneSvrNotify Clone()
		{
			return new ZoneSvrNotify(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneSvrNotify)(this)).Equals((ZoneSvrNotify)(other as ZoneSvrNotify));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneSvrNotify other)
		{
			int num = ((other != null) ? 8 : 2);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((other == this) ? 1 : 3);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneSvrNotify)(this)).ResUpdate == ((ZoneSvrNotify)(other)).ResUpdate) ? 11 : 4);
					break;
				case 9:
					num = ((((ZoneSvrNotify)(this)).AppUpdate == ((ZoneSvrNotify)(other)).AppUpdate) ? 6 : 5);
					break;
				case 11:
					num = (object.Equals(((ZoneSvrNotify)(this)).CurClientVersion, ((ZoneSvrNotify)(other)).CurClientVersion) ? 0 : 10);
					break;
				case 10:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!object.Equals(((ZoneSvrNotify)(this)).RetInfo, ((ZoneSvrNotify)(other)).RetInfo)) ? 7 : 9);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneSvrNotify)(this)).ResUpdate.GetHashCode();
					goto IL_00f4;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0092;
				case 7:
					if (((ZoneSvrNotify)(this)).ResUpdate != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00f4;
				case 8:
					if (curClientVersion_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00c4;
				case 6:
					if (((ZoneSvrNotify)(this)).AppUpdate != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00cf;
				case 3:
					num2 ^= ((ZoneSvrNotify)(this)).CurClientVersion.GetHashCode();
					goto IL_00c4;
				case 4:
					num2 ^= ((ZoneSvrNotify)(this)).RetInfo.GetHashCode();
					goto IL_0092;
				case 5:
					{
						num2 ^= ((ZoneSvrNotify)(this)).AppUpdate.GetHashCode();
						goto IL_00cf;
					}
					IL_00cf:
					num = 7;
					continue;
					IL_00c4:
					num = 1;
					continue;
					IL_00f4:
					num = 8;
					continue;
					IL_0092:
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
						goto __obf_state_521_default;
			__obf_state_521_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneSvrNotify)(this)).ResUpdate));
				goto IL_0061;
			__obf_state_521_7:
				if (((ZoneSvrNotify)(this)).ResUpdate != 0)
				{
					goto __obf_state_521_5;
				}
				goto IL_0061;
			__obf_state_521_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneSvrNotify)(this)).AppUpdate));
				goto IL_0051;
			__obf_state_521_9:
				if (curClientVersion_ != null)
				{
					goto __obf_state_521_3;
				}
				goto IL_0113;
			__obf_state_521_8:
				if (_unknownFields != null)
				{
					goto __obf_state_521_0;
				}
				return;
			__obf_state_521_1:
				if (((ZoneSvrNotify)(this)).AppUpdate != 0)
				{
					goto __obf_state_521_6;
				}
				goto IL_0051;
			__obf_state_521_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_521_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneSvrNotify)(this)).RetInfo));
				goto IL_00fd;
			__obf_state_521_default:
				if (retInfo_ != null)
				{
					goto __obf_state_521_4;
				}
				goto IL_00fd;
			__obf_state_521_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneSvrNotify)(this)).CurClientVersion));
					goto IL_0113;
				}
			IL_0051:
				goto __obf_state_521_7;
			IL_00fd:
				goto __obf_state_521_1;
			IL_0061:
				goto __obf_state_521_9;
			IL_0113:
				goto __obf_state_521_8;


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
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneSvrNotify)(this)).ResUpdate))));
					goto IL_0167;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneSvrNotify)(this)).AppUpdate))));
					goto IL_00fc;
				case 9:
					if (((ZoneSvrNotify)(this)).AppUpdate != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00fc;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00d2;
				case 3:
					if (((ZoneSvrNotify)(this)).ResUpdate != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0167;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneSvrNotify)(this)).RetInfo))));
					goto IL_00d2;
				case 6:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (curClientVersion_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00b5;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneSvrNotify)(this)).CurClientVersion));
						goto IL_00b5;
					}
					IL_0167:
					num = 5;
					continue;
					IL_00b5:
					num = 6;
					continue;
					IL_00fc:
					num = 3;
					continue;
					IL_00d2:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneSvrNotify other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_522_default;
			__obf_state_522_6:
				((RetInfo)(((ZoneSvrNotify)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneSvrNotify)(other)).RetInfo));
				goto IL_00aa;
			__obf_state_522_8:
				((ZoneSvrNotify)(this)).ResUpdate = (((ZoneSvrNotify)(other)).ResUpdate);
				goto IL_0180;
			__obf_state_522_3:
				if (((ZoneSvrNotify)(other)).ResUpdate != 0)
				{
					goto __obf_state_522_8;
				}
				goto IL_0180;
			__obf_state_522_9:
				((ZoneSvrNotify)(this)).CurClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
				goto IL_005a;
			__obf_state_522_11:
				if (retInfo_ == null)
				{
					goto __obf_state_522_7;
				}
				goto IL_004a;
			__obf_state_522_12:
				if (curClientVersion_ == null)
				{
					goto __obf_state_522_9;
				}
				goto IL_005a;
			__obf_state_522_5:
				((ClientVersionMsg)(((ZoneSvrNotify)(this)).CurClientVersion)).MergeFrom((ClientVersionMsg)(((ZoneSvrNotify)(other)).CurClientVersion));
				goto IL_0160;
			__obf_state_522_0:
				((ZoneSvrNotify)(this)).AppUpdate = (((ZoneSvrNotify)(other)).AppUpdate);
				goto IL_0132;
			__obf_state_522_7:
				((ZoneSvrNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_004a;
			__obf_state_522_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_522_11;
				}
				goto IL_00aa;
			__obf_state_522_1:
				if (((ZoneSvrNotify)(other)).AppUpdate != 0)
				{
					goto __obf_state_522_0;
				}
				goto IL_0132;
			__obf_state_522_2:
				if (other.curClientVersion_ != null)
				{
					goto __obf_state_522_12;
				}
				goto IL_0160;
			__obf_state_522_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00aa:
				goto __obf_state_522_1;
			IL_0132:
				goto __obf_state_522_3;
			IL_0160:
				goto __obf_state_522_10;
			IL_0180:
				goto __obf_state_522_2;
			IL_004a:
				goto __obf_state_522_6;
			IL_005a:
				goto __obf_state_522_5;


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
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneSvrNotify)(this)).CurClientVersion));
						break;
					case 9:
						((ZoneSvrNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00d4;
					case 14:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 1 : 3);
						continue;
					case 4:
						((ZoneSvrNotify)(this)).AppUpdate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 != (uint)(10)) ? 2 : 0);
						continue;
					case 12:
						if (curClientVersion_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_005a;
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_00b0;
						}
						num = 4;
						continue;
					case 1:
						((ZoneSvrNotify)(this)).ResUpdate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 0:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_00d4;
					case 11:
						((ZoneSvrNotify)(this)).CurClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
						goto IL_005a;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneSvrNotify)(this)).RetInfo));
						break;
					default:
						num = ((num2 > (uint)16) ? 14 : 13);
						continue;
					case 3:
						if (num2 == (uint)34)
						{
							num = 12;
							continue;
						}
						goto IL_00b0;
					case 7:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_005a:
						num = 10;
						continue;
						IL_00b0:
						num = 7;
						continue;
						IL_00d4:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
