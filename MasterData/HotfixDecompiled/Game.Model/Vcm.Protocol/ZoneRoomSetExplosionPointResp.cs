namespace Vcm.Protocol
{
	public sealed class ZoneRoomSetExplosionPointResp : IMessage<ZoneRoomSetExplosionPointResp>, IMessage, IEquatable<ZoneRoomSetExplosionPointResp>, IDeepCloneable<ZoneRoomSetExplosionPointResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomSetExplosionPointResp> _parser = new MessageParser<ZoneRoomSetExplosionPointResp>(() => new ZoneRoomSetExplosionPointResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomSetExplosionPointResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomSetExplosionPointResp.Descriptor;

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
		public ZoneRoomSetExplosionPointResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetExplosionPointResp(ZoneRoomSetExplosionPointResp other)
		{
			int num = 1;
			ZoneRoomSetExplosionPointResp zoneRoomSetExplosionPointResp3 = default;
			ZoneRoomSetExplosionPointResp zoneRoomSetExplosionPointResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomSetExplosionPointResp zoneRoomSetExplosionPointResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneRoomSetExplosionPointResp2 = zoneRoomSetExplosionPointResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneRoomSetExplosionPointResp2 = zoneRoomSetExplosionPointResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneRoomSetExplosionPointResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneRoomSetExplosionPointResp = zoneRoomSetExplosionPointResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneRoomSetExplosionPointResp3 = this;
					num = 3;
				}
				else
				{
					zoneRoomSetExplosionPointResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetExplosionPointResp Clone()
		{
			return new ZoneRoomSetExplosionPointResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomSetExplosionPointResp)(this)).Equals((ZoneRoomSetExplosionPointResp)(other as ZoneRoomSetExplosionPointResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomSetExplosionPointResp other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!object.Equals(((ZoneRoomSetExplosionPointResp)(this)).RetInfo, ((ZoneRoomSetExplosionPointResp)(other)).RetInfo)) ? 0 : 1);
					break;
				case 2:
					num = ((other == this) ? 5 : 3);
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneRoomSetExplosionPointResp)(this)).RetInfo.GetHashCode();
					goto IL_0074;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0074;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0074:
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
						goto __obf_state_1097_default;
			__obf_state_1097_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomSetExplosionPointResp)(this)).RetInfo));
				goto IL_0054;
			__obf_state_1097_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1097_2;
				}
				goto IL_0054;
			__obf_state_1097_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1097_1;
				}
				return;
			__obf_state_1097_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0054:
				goto __obf_state_1097_0;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_003c;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomSetExplosionPointResp)(this)).RetInfo));
						goto IL_003c;
					}
					IL_003c:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomSetExplosionPointResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1098_default;
			__obf_state_1098_3:
				((RetInfo)(((ZoneRoomSetExplosionPointResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomSetExplosionPointResp)(other)).RetInfo));
				goto IL_0092;
			__obf_state_1098_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1098_2;
				}
				goto IL_0092;
			__obf_state_1098_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1098_0;
				}
				goto IL_0077;
			__obf_state_1098_0:
				((ZoneRoomSetExplosionPointResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0077;
			__obf_state_1098_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0077:
				goto __obf_state_1098_3;
			IL_0092:
				goto __obf_state_1098_1;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 5);
						continue;
					case 4:
						((ZoneRoomSetExplosionPointResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00b4;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomSetExplosionPointResp)(this)).RetInfo));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 5:
						{
							if (retInfo_ == null)
							{
								num = 4;
								continue;
							}
							goto IL_00b4;
						}
						IL_00b4:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
