namespace Vcm.Protocol
{
	public sealed class ZoneAct3Output : IMessage<ZoneAct3Output>, IMessage, IEquatable<ZoneAct3Output>, IDeepCloneable<ZoneAct3Output>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct3Output> _parser = new MessageParser<ZoneAct3Output>(() => new ZoneAct3Output());

		private UnknownFieldSet _unknownFields;

		public const int ChangePageInfoFieldNumber = 11;

		private ZoneAct3ChangePageInfo changePageInfo_;

		public const int BlessCenterInfoFieldNumber = 12;

		private ZoneActVtuberBlessIpID blessCenterInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct3Output> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[33];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct3Output.Descriptor;

		[DebuggerNonUserCode]
		public ZoneAct3ChangePageInfo ChangePageInfo
		{
			get
			{
				return changePageInfo_;
			}
			set
			{
				changePageInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessIpID BlessCenterInfo
		{
			get
			{
				return blessCenterInfo_;
			}
			set
			{
				blessCenterInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3Output()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct3Output(ZoneAct3Output other)
		{
			int num = 6;
			ZoneAct3Output zoneAct3Output6 = default;
			ZoneAct3Output zoneAct3Output3 = default;
			ZoneAct3Output zoneAct3Output4 = default;
			object obj3 = default;
			ZoneAct3Output zoneAct3Output = default;
			object obj = default;
			while (true)
			{
				ZoneAct3Output zoneAct3Output5;
				object obj4;
				ZoneAct3Output zoneAct3Output2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneAct3Output5 = zoneAct3Output6;
					obj4 = ((ZoneAct3ChangePageInfo)(other.changePageInfo_)).Clone();
					goto IL_009d;
				default:
					this..ctor();
					if (other.changePageInfo_ == null)
					{
						zoneAct3Output6 = this;
						num = 2;
					}
					else
					{
						zoneAct3Output6 = this;
						num = 0;
					}
					break;
				case 4:
					zoneAct3Output2 = zoneAct3Output3;
					obj2 = null;
					goto IL_00c4;
				case 2:
					zoneAct3Output5 = zoneAct3Output6;
					obj4 = null;
					goto IL_009d;
				case 5:
					zoneAct3Output4.changePageInfo_ = (ZoneAct3ChangePageInfo)obj3;
					if (other.blessCenterInfo_ == null)
					{
						zoneAct3Output3 = this;
						num = 4;
					}
					else
					{
						zoneAct3Output3 = this;
						num = 3;
					}
					break;
				case 3:
					zoneAct3Output2 = zoneAct3Output3;
					obj2 = ((ZoneActVtuberBlessIpID)(other.blessCenterInfo_)).Clone();
					goto IL_00c4;
				case 1:
					{
						zoneAct3Output.blessCenterInfo_ = (ZoneActVtuberBlessIpID)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj4;
					zoneAct3Output4 = zoneAct3Output5;
					num = 5;
					break;
					IL_00c4:
					obj = obj2;
					zoneAct3Output = zoneAct3Output2;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3Output Clone()
		{
			return new ZoneAct3Output(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct3Output)(this)).Equals((ZoneAct3Output)(other as ZoneAct3Output));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct3Output other)
		{
			int num = ((other != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other == this) ? 3 : 5);
					break;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = (object.Equals(((ZoneAct3Output)(this)).BlessCenterInfo, ((ZoneAct3Output)(other)).BlessCenterInfo) ? 4 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((!object.Equals(((ZoneAct3Output)(this)).ChangePageInfo, ((ZoneAct3Output)(other)).ChangePageInfo)) ? 2 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				case 4:
					if (blessCenterInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_009d;
				default:
					num2 = 1;
					if (changePageInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0056;
				case 0:
					num2 ^= ((ZoneAct3Output)(this)).ChangePageInfo.GetHashCode();
					goto IL_0056;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						num2 ^= ((ZoneAct3Output)(this)).BlessCenterInfo.GetHashCode();
						goto IL_009d;
					}
					IL_009d:
					num = 3;
					continue;
					IL_0056:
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
						goto __obf_state_387_default;
			__obf_state_387_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_387_3:
				if (blessCenterInfo_ != null)
				{
					goto __obf_state_387_1;
				}
				goto IL_004e;
			__obf_state_387_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct3Output)(this)).BlessCenterInfo));
				goto IL_004e;
			__obf_state_387_default:
				if (changePageInfo_ != null)
				{
					goto __obf_state_387_5;
				}
				goto IL_0056;
			__obf_state_387_0:
				if (_unknownFields != null)
				{
					goto __obf_state_387_4;
				}
				return;
			__obf_state_387_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct3Output)(this)).ChangePageInfo));
					goto IL_0056;
				}
			IL_004e:
				goto __obf_state_387_0;
			IL_0056:
				goto __obf_state_387_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (blessCenterInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0045;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (changePageInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_004d;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct3Output)(this)).ChangePageInfo));
					goto IL_004d;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct3Output)(this)).BlessCenterInfo))));
						goto IL_0045;
					}
					IL_0045:
					num = 1;
					continue;
					IL_004d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct3Output other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_388_default;
			__obf_state_388_8:
				if (changePageInfo_ == null)
				{
					goto __obf_state_388_3;
				}
				goto IL_0047;
			__obf_state_388_default:
				if (other.changePageInfo_ != null)
				{
					goto __obf_state_388_8;
				}
				goto IL_00dd;
			__obf_state_388_2:
				if (blessCenterInfo_ == null)
				{
					goto __obf_state_388_4;
				}
				goto IL_00d2;
			__obf_state_388_5:
				((ZoneAct3ChangePageInfo)(((ZoneAct3Output)(this)).ChangePageInfo)).MergeFrom((ZoneAct3ChangePageInfo)(((ZoneAct3Output)(other)).ChangePageInfo));
				goto IL_00dd;
			__obf_state_388_6:
				if (other.blessCenterInfo_ != null)
				{
					goto __obf_state_388_2;
				}
				goto IL_0073;
			__obf_state_388_3:
				((ZoneAct3Output)(this)).ChangePageInfo = (ZoneAct3ChangePageInfo)(new ZoneAct3ChangePageInfo());
				goto IL_0047;
			__obf_state_388_4:
				((ZoneAct3Output)(this)).BlessCenterInfo = (ZoneActVtuberBlessIpID)(new ZoneActVtuberBlessIpID());
				goto IL_00d2;
			__obf_state_388_7:
				((ZoneActVtuberBlessIpID)(((ZoneAct3Output)(this)).BlessCenterInfo)).MergeFrom((ZoneActVtuberBlessIpID)(((ZoneAct3Output)(other)).BlessCenterInfo));
				goto IL_0073;
			__obf_state_388_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00dd:
				goto __obf_state_388_6;
			IL_0073:
				goto __obf_state_388_0;
			IL_00d2:
				goto __obf_state_388_7;
			IL_0047:
				goto __obf_state_388_5;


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
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct3Output)(this)).ChangePageInfo));
						break;
					case 1:
						((ZoneAct3Output)(this)).ChangePageInfo = (ZoneAct3ChangePageInfo)(new ZoneAct3ChangePageInfo());
						goto IL_003e;
					case 7:
						num = ((num2 == (uint)98) ? 8 : 4);
						continue;
					case 8:
						if (blessCenterInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_00c6;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						((ZoneAct3Output)(this)).BlessCenterInfo = (ZoneActVtuberBlessIpID)(new ZoneActVtuberBlessIpID());
						goto IL_00c6;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (changePageInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_003e;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct3Output)(this)).BlessCenterInfo));
						break;
					default:
						{
							num = ((num2 != (uint)90) ? 7 : 5);
							continue;
						}
						IL_00c6:
						num = 9;
						continue;
						IL_003e:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
