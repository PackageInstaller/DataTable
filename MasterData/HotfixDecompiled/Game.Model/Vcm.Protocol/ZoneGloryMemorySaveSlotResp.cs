namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemorySaveSlotResp : IMessage<ZoneGloryMemorySaveSlotResp>, IMessage, IEquatable<ZoneGloryMemorySaveSlotResp>, IDeepCloneable<ZoneGloryMemorySaveSlotResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemorySaveSlotResp> _parser = new MessageParser<ZoneGloryMemorySaveSlotResp>(() => new ZoneGloryMemorySaveSlotResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemorySaveSlotResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemorySaveSlotResp.Descriptor;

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
		public ZoneGloryMemorySaveSlotResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySaveSlotResp(ZoneGloryMemorySaveSlotResp other)
		{
			int num = 3;
			ZoneGloryMemorySaveSlotResp zoneGloryMemorySaveSlotResp3 = default;
			ZoneGloryMemorySaveSlotResp zoneGloryMemorySaveSlotResp = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemorySaveSlotResp zoneGloryMemorySaveSlotResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneGloryMemorySaveSlotResp2 = zoneGloryMemorySaveSlotResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneGloryMemorySaveSlotResp2 = zoneGloryMemorySaveSlotResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneGloryMemorySaveSlotResp.retInfo_ = (RetInfo)obj;
						teamId_ = other.teamId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGloryMemorySaveSlotResp = zoneGloryMemorySaveSlotResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGloryMemorySaveSlotResp3 = this;
					num = 1;
				}
				else
				{
					zoneGloryMemorySaveSlotResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySaveSlotResp Clone()
		{
			return new ZoneGloryMemorySaveSlotResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemorySaveSlotResp)(this)).Equals((ZoneGloryMemorySaveSlotResp)(other as ZoneGloryMemorySaveSlotResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemorySaveSlotResp other)
		{
			int num = ((other == null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 4:
					num = ((((ZoneGloryMemorySaveSlotResp)(this)).TeamId != ((ZoneGloryMemorySaveSlotResp)(other)).TeamId) ? 5 : 3);
					break;
				case 6:
					num = ((other != this) ? 2 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!object.Equals(((ZoneGloryMemorySaveSlotResp)(this)).RetInfo, ((ZoneGloryMemorySaveSlotResp)(other)).RetInfo)) ? 0 : 4);
					break;
				case 3:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySaveSlotResp)(this)).TeamId.GetHashCode()));
					goto IL_004f;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((ZoneGloryMemorySaveSlotResp)(this)).RetInfo.GetHashCode();
					goto IL_00cc;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00cc;
				case 2:
					{
						if (((ZoneGloryMemorySaveSlotResp)(this)).TeamId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_004f;
					}
					IL_004f:
					num = 1;
					continue;
					IL_00cc:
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
						goto __obf_state_931_default;
			__obf_state_931_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_931_2:
				if (_unknownFields != null)
				{
					goto __obf_state_931_0;
				}
				return;
			__obf_state_931_4:
				if (((ZoneGloryMemorySaveSlotResp)(this)).TeamId != 0)
				{
					goto __obf_state_931_3;
				}
				goto IL_00a2;
			__obf_state_931_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySaveSlotResp)(this)).TeamId));
				goto IL_00a2;
			__obf_state_931_default:
				if (retInfo_ != null)
				{
					goto __obf_state_931_1;
				}
				goto IL_0044;
			__obf_state_931_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemorySaveSlotResp)(this)).RetInfo));
					goto IL_0044;
				}
			IL_0044:
				goto __obf_state_931_4;
			IL_00a2:
				goto __obf_state_931_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySaveSlotResp)(this)).TeamId));
					goto IL_006c;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_003e;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemorySaveSlotResp)(this)).RetInfo))));
					goto IL_003e;
				case 5:
					if (((ZoneGloryMemorySaveSlotResp)(this)).TeamId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006c;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_006c:
					num = 2;
					continue;
					IL_003e:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemorySaveSlotResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_932_default;
			__obf_state_932_2:
				((RetInfo)(((ZoneGloryMemorySaveSlotResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGloryMemorySaveSlotResp)(other)).RetInfo));
				goto IL_0083;
			__obf_state_932_0:
				if (((ZoneGloryMemorySaveSlotResp)(other)).TeamId != 0)
				{
					goto __obf_state_932_5;
				}
				goto IL_007b;
			__obf_state_932_6:
				if (retInfo_ == null)
				{
					goto __obf_state_932_4;
				}
				goto IL_00d5;
			__obf_state_932_5:
				((ZoneGloryMemorySaveSlotResp)(this)).TeamId = (((ZoneGloryMemorySaveSlotResp)(other)).TeamId);
				goto IL_007b;
			__obf_state_932_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_932_6;
				}
				goto IL_0083;
			__obf_state_932_4:
				((ZoneGloryMemorySaveSlotResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00d5;
			__obf_state_932_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007b:
				goto __obf_state_932_1;
			IL_00d5:
				goto __obf_state_932_2;
			IL_0083:
				goto __obf_state_932_0;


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
					default:
						num = ((num2 != (uint)(10)) ? 0 : 3);
						continue;
					case 3:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0074;
					case 0:
						num = ((num2 != (uint)16) ? 4 : 2);
						continue;
					case 2:
						((ZoneGloryMemorySaveSlotResp)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneGloryMemorySaveSlotResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0074;
					case 7:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemorySaveSlotResp)(this)).RetInfo));
							break;
						}
						IL_0074:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
