namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryStatusEffectInfo : IMessage<ZoneGloryMemoryStatusEffectInfo>, IMessage, IEquatable<ZoneGloryMemoryStatusEffectInfo>, IDeepCloneable<ZoneGloryMemoryStatusEffectInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryStatusEffectInfo> _parser = new MessageParser<ZoneGloryMemoryStatusEffectInfo>(() => new ZoneGloryMemoryStatusEffectInfo());

		private UnknownFieldSet _unknownFields;

		public const int SrcIpIdFieldNumber = 1;

		private int srcIpId_;

		public const int StatusIdFieldNumber = 2;

		private int statusId_;

		public const int IsDisableFieldNumber = 3;

		private int isDisable_;

		public const int EffectIdFieldNumber = 4;

		private int effectId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryStatusEffectInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryStatusEffectInfo.Descriptor;

		[DebuggerNonUserCode]
		public int SrcIpId
		{
			get
			{
				return srcIpId_;
			}
			set
			{
				srcIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StatusId
		{
			get
			{
				return statusId_;
			}
			set
			{
				statusId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsDisable
		{
			get
			{
				return isDisable_;
			}
			set
			{
				isDisable_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EffectId
		{
			get
			{
				return effectId_;
			}
			set
			{
				effectId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryStatusEffectInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryStatusEffectInfo(ZoneGloryMemoryStatusEffectInfo other)
			: this()
		{
			srcIpId_ = other.srcIpId_;
			statusId_ = other.statusId_;
			isDisable_ = other.isDisable_;
			effectId_ = other.effectId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryStatusEffectInfo Clone()
		{
			return new ZoneGloryMemoryStatusEffectInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryStatusEffectInfo)(this)).Equals((ZoneGloryMemoryStatusEffectInfo)(other as ZoneGloryMemoryStatusEffectInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryStatusEffectInfo other)
		{
			int num = ((other == null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneGloryMemoryStatusEffectInfo)(this)).IsDisable == ((ZoneGloryMemoryStatusEffectInfo)(other)).IsDisable) ? 9 : 8);
					break;
				case 9:
					num = ((((ZoneGloryMemoryStatusEffectInfo)(this)).EffectId != ((ZoneGloryMemoryStatusEffectInfo)(other)).EffectId) ? 0 : 10);
					break;
				case 11:
					num = ((((ZoneGloryMemoryStatusEffectInfo)(this)).SrcIpId == ((ZoneGloryMemoryStatusEffectInfo)(other)).SrcIpId) ? 2 : 5);
					break;
				case 2:
					num = ((((ZoneGloryMemoryStatusEffectInfo)(this)).StatusId != ((ZoneGloryMemoryStatusEffectInfo)(other)).StatusId) ? 3 : 4);
					break;
				case 6:
					num = ((other != this) ? 11 : 7);
					break;
				case 8:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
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
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryStatusEffectInfo)(this)).EffectId.GetHashCode()));
					goto IL_0127;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((ZoneGloryMemoryStatusEffectInfo)(this)).IsDisable != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00e1;
				case 9:
					num2 ^= ((ZoneGloryMemoryStatusEffectInfo)(this)).StatusId.GetHashCode();
					goto IL_0144;
				case 4:
					if (((ZoneGloryMemoryStatusEffectInfo)(this)).EffectId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0127;
				case 7:
					num2 ^= ((ZoneGloryMemoryStatusEffectInfo)(this)).SrcIpId.GetHashCode();
					goto IL_016a;
				case 2:
					num2 ^= ((ZoneGloryMemoryStatusEffectInfo)(this)).IsDisable.GetHashCode();
					goto IL_00e1;
				case 8:
					if (((ZoneGloryMemoryStatusEffectInfo)(this)).StatusId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0144;
				default:
					{
						num2 = 1;
						if (((ZoneGloryMemoryStatusEffectInfo)(this)).SrcIpId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_016a;
					}
					IL_016a:
					num = 8;
					continue;
					IL_0127:
					num = 5;
					continue;
					IL_0144:
					num = 1;
					continue;
					IL_00e1:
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
						goto __obf_state_886_default;
			__obf_state_886_default:
				if (((ZoneGloryMemoryStatusEffectInfo)(this)).SrcIpId != 0)
				{
					goto __obf_state_886_9;
				}
				goto IL_0125;
			__obf_state_886_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryStatusEffectInfo)(this)).IsDisable));
				goto IL_0081;
			__obf_state_886_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryStatusEffectInfo)(this)).EffectId));
				goto IL_00ce;
			__obf_state_886_5:
				if (((ZoneGloryMemoryStatusEffectInfo)(this)).IsDisable != 0)
				{
					goto __obf_state_886_0;
				}
				goto IL_0081;
			__obf_state_886_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryStatusEffectInfo)(this)).StatusId));
				goto IL_0079;
			__obf_state_886_8:
				if (((ZoneGloryMemoryStatusEffectInfo)(this)).EffectId != 0)
				{
					goto __obf_state_886_1;
				}
				goto IL_00ce;
			__obf_state_886_2:
				if (_unknownFields != null)
				{
					goto __obf_state_886_7;
				}
				return;
			__obf_state_886_6:
				if (((ZoneGloryMemoryStatusEffectInfo)(this)).StatusId != 0)
				{
					goto __obf_state_886_4;
				}
				goto IL_0079;
			__obf_state_886_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryStatusEffectInfo)(this)).SrcIpId));
				goto IL_0125;
			__obf_state_886_7:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0081:
				goto __obf_state_886_8;
			IL_0079:
				goto __obf_state_886_5;
			IL_0125:
				goto __obf_state_886_6;
			IL_00ce:
				goto __obf_state_886_2;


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
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((ZoneGloryMemoryStatusEffectInfo)(this)).EffectId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a2;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryStatusEffectInfo)(this)).SrcIpId))));
					goto IL_004e;
				default:
					num2 = 0;
					if (((ZoneGloryMemoryStatusEffectInfo)(this)).SrcIpId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_004e;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryStatusEffectInfo)(this)).EffectId))));
					goto IL_00a2;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryStatusEffectInfo)(this)).StatusId))));
					goto IL_01d4;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					if (((ZoneGloryMemoryStatusEffectInfo)(this)).StatusId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01d4;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryStatusEffectInfo)(this)).IsDisable));
					goto IL_0158;
				case 5:
					{
						if (((ZoneGloryMemoryStatusEffectInfo)(this)).IsDisable != 0)
						{
							num = 9;
							continue;
						}
						goto IL_0158;
					}
					IL_004e:
					num = 2;
					continue;
					IL_0158:
					num = 0;
					continue;
					IL_01d4:
					num = 5;
					continue;
					IL_00a2:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryStatusEffectInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_887_default;
			__obf_state_887_4:
				if (((ZoneGloryMemoryStatusEffectInfo)(other)).StatusId != 0)
				{
					goto __obf_state_887_5;
				}
				goto IL_0115;
			__obf_state_887_default:
				if (((ZoneGloryMemoryStatusEffectInfo)(other)).SrcIpId != 0)
				{
					goto __obf_state_887_8;
				}
				goto IL_013a;
			__obf_state_887_8:
				((ZoneGloryMemoryStatusEffectInfo)(this)).SrcIpId = (((ZoneGloryMemoryStatusEffectInfo)(other)).SrcIpId);
				goto IL_013a;
			__obf_state_887_2:
				((ZoneGloryMemoryStatusEffectInfo)(this)).IsDisable = (((ZoneGloryMemoryStatusEffectInfo)(other)).IsDisable);
				goto IL_0037;
			__obf_state_887_7:
				((ZoneGloryMemoryStatusEffectInfo)(this)).EffectId = (((ZoneGloryMemoryStatusEffectInfo)(other)).EffectId);
				goto IL_010a;
			__obf_state_887_3:
				if (((ZoneGloryMemoryStatusEffectInfo)(other)).IsDisable != 0)
				{
					goto __obf_state_887_2;
				}
				goto IL_0037;
			__obf_state_887_5:
				((ZoneGloryMemoryStatusEffectInfo)(this)).StatusId = (((ZoneGloryMemoryStatusEffectInfo)(other)).StatusId);
				goto IL_0115;
			__obf_state_887_6:
				if (((ZoneGloryMemoryStatusEffectInfo)(other)).EffectId != 0)
				{
					goto __obf_state_887_7;
				}
				goto IL_010a;
			__obf_state_887_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_013a:
				goto __obf_state_887_4;
			IL_010a:
				goto __obf_state_887_0;
			IL_0037:
				goto __obf_state_887_6;
			IL_0115:
				goto __obf_state_887_3;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_0047;
						}
						num = 4;
						continue;
					case 4:
						((ZoneGloryMemoryStatusEffectInfo)(this)).StatusId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneGloryMemoryStatusEffectInfo)(this)).IsDisable = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)16) ? 5 : 2);
						continue;
					case 5:
						num = ((num2 != (uint)(24)) ? 10 : 7);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 10:
						if (num2 != (uint)32)
						{
							goto IL_0047;
						}
						num = 1;
						continue;
					case 1:
						((ZoneGloryMemoryStatusEffectInfo)(this)).EffectId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)8) ? 6 : 0);
						continue;
					case 6:
						{
							((ZoneGloryMemoryStatusEffectInfo)(this)).SrcIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0047:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
