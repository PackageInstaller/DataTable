namespace Vcm.Protocol
{
	public sealed class ZoneArenaRefreshStyleResp : IMessage<ZoneArenaRefreshStyleResp>, IMessage, IEquatable<ZoneArenaRefreshStyleResp>, IDeepCloneable<ZoneArenaRefreshStyleResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaRefreshStyleResp> _parser = new MessageParser<ZoneArenaRefreshStyleResp>(() => new ZoneArenaRefreshStyleResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RemainRefreshCntFieldNumber = 2;

		private int remainRefreshCnt_;

		public const int RandomCharacterFieldNumber = 3;

		private ZoneArenaIpCharacterInfo randomCharacter_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaRefreshStyleResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaRefreshStyleResp.Descriptor;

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
		public int RemainRefreshCnt
		{
			get
			{
				return remainRefreshCnt_;
			}
			set
			{
				remainRefreshCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterInfo RandomCharacter
		{
			get
			{
				return randomCharacter_;
			}
			set
			{
				randomCharacter_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaRefreshStyleResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaRefreshStyleResp(ZoneArenaRefreshStyleResp other)
		{
			int num = 0;
			ZoneArenaRefreshStyleResp zoneArenaRefreshStyleResp5 = default;
			ZoneArenaRefreshStyleResp zoneArenaRefreshStyleResp6 = default;
			object obj4 = default;
			ZoneArenaRefreshStyleResp zoneArenaRefreshStyleResp3 = default;
			ZoneArenaRefreshStyleResp zoneArenaRefreshStyleResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaRefreshStyleResp zoneArenaRefreshStyleResp2;
				object obj2;
				ZoneArenaRefreshStyleResp zoneArenaRefreshStyleResp4;
				object obj3;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaRefreshStyleResp5 = this;
						num = 6;
					}
					else
					{
						zoneArenaRefreshStyleResp5 = this;
						num = 3;
					}
					break;
				case 2:
					zoneArenaRefreshStyleResp6.retInfo_ = (RetInfo)obj4;
					remainRefreshCnt_ = other.remainRefreshCnt_;
					if (other.randomCharacter_ == null)
					{
						zoneArenaRefreshStyleResp3 = this;
						num = 5;
					}
					else
					{
						zoneArenaRefreshStyleResp3 = this;
						num = 1;
					}
					break;
				case 5:
					zoneArenaRefreshStyleResp2 = zoneArenaRefreshStyleResp3;
					obj2 = null;
					goto IL_00d0;
				case 6:
					zoneArenaRefreshStyleResp4 = zoneArenaRefreshStyleResp5;
					obj3 = null;
					goto IL_00a9;
				case 3:
					zoneArenaRefreshStyleResp4 = zoneArenaRefreshStyleResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a9;
				case 1:
					zoneArenaRefreshStyleResp2 = zoneArenaRefreshStyleResp3;
					obj2 = ((ZoneArenaIpCharacterInfo)(other.randomCharacter_)).Clone();
					goto IL_00d0;
				case 4:
					{
						zoneArenaRefreshStyleResp.randomCharacter_ = (ZoneArenaIpCharacterInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a9:
					obj4 = obj3;
					zoneArenaRefreshStyleResp6 = zoneArenaRefreshStyleResp4;
					num = 2;
					break;
					IL_00d0:
					obj = obj2;
					zoneArenaRefreshStyleResp = zoneArenaRefreshStyleResp2;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaRefreshStyleResp Clone()
		{
			return new ZoneArenaRefreshStyleResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaRefreshStyleResp)(this)).Equals((ZoneArenaRefreshStyleResp)(other as ZoneArenaRefreshStyleResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaRefreshStyleResp other)
		{
			int num = ((other != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 8:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneArenaRefreshStyleResp)(this)).RandomCharacter, ((ZoneArenaRefreshStyleResp)(other)).RandomCharacter) ? 7 : 8);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 9 : 5);
					break;
				case 9:
					num = (object.Equals(((ZoneArenaRefreshStyleResp)(this)).RetInfo, ((ZoneArenaRefreshStyleResp)(other)).RetInfo) ? 3 : 6);
					break;
				case 3:
					num = ((((ZoneArenaRefreshStyleResp)(this)).RemainRefreshCnt == ((ZoneArenaRefreshStyleResp)(other)).RemainRefreshCnt) ? 2 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaRefreshStyleResp)(this)).RemainRefreshCnt.GetHashCode()));
					goto IL_00f9;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneArenaRefreshStyleResp)(this)).RetInfo.GetHashCode();
					goto IL_002e;
				case 6:
					if (((ZoneArenaRefreshStyleResp)(this)).RemainRefreshCnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00f9;
				case 5:
					if (randomCharacter_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0124;
				case 3:
					{
						num2 ^= ((ZoneArenaRefreshStyleResp)(this)).RandomCharacter.GetHashCode();
						goto IL_0124;
					}
					IL_002e:
					num = 6;
					continue;
					IL_0124:
					num = 1;
					continue;
					IL_00f9:
					num = 5;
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
						goto __obf_state_421_default;
			__obf_state_421_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaRefreshStyleResp)(this)).RemainRefreshCnt));
				goto IL_00b4;
			__obf_state_421_0:
				if (((ZoneArenaRefreshStyleResp)(this)).RemainRefreshCnt != 0)
				{
					goto __obf_state_421_3;
				}
				goto IL_00b4;
			__obf_state_421_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaRefreshStyleResp)(this)).RandomCharacter));
				goto IL_0148;
			__obf_state_421_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaRefreshStyleResp)(this)).RetInfo));
				goto IL_0059;
			__obf_state_421_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_421_4:
				if (_unknownFields != null)
				{
					goto __obf_state_421_7;
				}
				return;
			__obf_state_421_default:
				if (retInfo_ != null)
				{
					goto __obf_state_421_6;
				}
				goto IL_0059;
			__obf_state_421_1:
				{
					if (randomCharacter_ != null)
					{
						goto __obf_state_421_2;
					}
					goto IL_0148;
				}
			IL_00b4:
				goto __obf_state_421_1;
			IL_0059:
				goto __obf_state_421_0;
			IL_0148:
				goto __obf_state_421_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneArenaRefreshStyleResp)(this)).RemainRefreshCnt))))));
					goto IL_013e;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaRefreshStyleResp)(this)).RetInfo));
					goto IL_00cd;
				case 1:
					if (((ZoneArenaRefreshStyleResp)(this)).RemainRefreshCnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_013e;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00cd;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaRefreshStyleResp)(this)).RandomCharacter));
					goto IL_0153;
				case 5:
					{
						if (randomCharacter_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0153;
					}
					IL_00cd:
					num = 1;
					continue;
					IL_0153:
					num = 0;
					continue;
					IL_013e:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaRefreshStyleResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_422_default;
			__obf_state_422_6:
				((ZoneArenaRefreshStyleResp)(this)).RandomCharacter = (ZoneArenaIpCharacterInfo)(new ZoneArenaIpCharacterInfo());
				goto IL_0119;
			__obf_state_422_2:
				if (randomCharacter_ == null)
				{
					goto __obf_state_422_6;
				}
				goto IL_0119;
			__obf_state_422_9:
				((ZoneArenaIpCharacterInfo)(((ZoneArenaRefreshStyleResp)(this)).RandomCharacter)).MergeFrom((ZoneArenaIpCharacterInfo)(((ZoneArenaRefreshStyleResp)(other)).RandomCharacter));
				goto IL_009e;
			__obf_state_422_4:
				((ZoneArenaRefreshStyleResp)(this)).RemainRefreshCnt = (((ZoneArenaRefreshStyleResp)(other)).RemainRefreshCnt);
				goto IL_0042;
			__obf_state_422_1:
				if (((ZoneArenaRefreshStyleResp)(other)).RemainRefreshCnt != 0)
				{
					goto __obf_state_422_4;
				}
				goto IL_0042;
			__obf_state_422_8:
				((RetInfo)(((ZoneArenaRefreshStyleResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaRefreshStyleResp)(other)).RetInfo));
				goto IL_005f;
			__obf_state_422_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_422_7;
				}
				goto IL_005f;
			__obf_state_422_7:
				if (retInfo_ == null)
				{
					goto __obf_state_422_5;
				}
				goto IL_00d3;
			__obf_state_422_0:
				if (other.randomCharacter_ != null)
				{
					goto __obf_state_422_2;
				}
				goto IL_009e;
			__obf_state_422_5:
				((ZoneArenaRefreshStyleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00d3;
			__obf_state_422_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009e:
				goto __obf_state_422_10;
			IL_00d3:
				goto __obf_state_422_8;
			IL_0119:
				goto __obf_state_422_9;
			IL_005f:
				goto __obf_state_422_1;
			IL_0042:
				goto __obf_state_422_0;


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
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaRefreshStyleResp)(this)).RetInfo));
						break;
					case 7:
						((ZoneArenaRefreshStyleResp)(this)).RemainRefreshCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)(26)) ? 3 : 10);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaRefreshStyleResp)(this)).RandomCharacter));
						break;
					case 8:
						((ZoneArenaRefreshStyleResp)(this)).RandomCharacter = (ZoneArenaIpCharacterInfo)(new ZoneArenaIpCharacterInfo());
						goto IL_0120;
					case 4:
						((ZoneArenaRefreshStyleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0056;
					case 11:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_0056;
					default:
						num = ((num2 == (uint)(10)) ? 11 : 5);
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)16) ? 7 : 2);
						continue;
					case 3:
						{
							if (randomCharacter_ == null)
							{
								num = 8;
								continue;
							}
							goto IL_0120;
						}
						IL_0120:
						num = 1;
						continue;
						IL_0056:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
