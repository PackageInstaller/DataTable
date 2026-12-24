namespace Vcm.Protocol
{
	public sealed class ZoneArenaIpCharacterVtypeInfo : IMessage<ZoneArenaIpCharacterVtypeInfo>, IMessage, IEquatable<ZoneArenaIpCharacterVtypeInfo>, IDeepCloneable<ZoneArenaIpCharacterVtypeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaIpCharacterVtypeInfo> _parser = new MessageParser<ZoneArenaIpCharacterVtypeInfo>(() => new ZoneArenaIpCharacterVtypeInfo());

		private UnknownFieldSet _unknownFields;

		public const int VtypeIdFieldNumber = 1;

		private int vtypeId_;

		public const int SelectStyleIdFieldNumber = 2;

		private int selectStyleId_;

		public const int StyleListFieldNumber = 11;

		private static readonly FieldCodec<ZoneArenaIpCharacterVtypeStyleInfo> _repeated_styleList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneArenaIpCharacterVtypeStyleInfo>)(ZoneArenaIpCharacterVtypeStyleInfo.Parser));

		private readonly RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo> styleList_;

		public const int NumericCfgFieldNumber = 12;

		private Cfg.Numeric.CCharacterNumeric numericCfg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaIpCharacterVtypeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaIpCharacterVtypeInfo.Descriptor;

		[DebuggerNonUserCode]
		public int VtypeId
		{
			get
			{
				return vtypeId_;
			}
			set
			{
				vtypeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SelectStyleId
		{
			get
			{
				return selectStyleId_;
			}
			set
			{
				selectStyleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo> StyleList => styleList_;

		[DebuggerNonUserCode]
		public Cfg.Numeric.CCharacterNumeric NumericCfg
		{
			get
			{
				return numericCfg_;
			}
			set
			{
				numericCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterVtypeInfo()
		{
			styleList_ = new RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterVtypeInfo(ZoneArenaIpCharacterVtypeInfo other)
		{
			int num = 0;
			ZoneArenaIpCharacterVtypeInfo zoneArenaIpCharacterVtypeInfo3 = default;
			ZoneArenaIpCharacterVtypeInfo zoneArenaIpCharacterVtypeInfo = default;
			object obj = default;
			while (true)
			{
				ZoneArenaIpCharacterVtypeInfo zoneArenaIpCharacterVtypeInfo2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneArenaIpCharacterVtypeInfo2 = zoneArenaIpCharacterVtypeInfo3;
					obj2 = null;
					goto IL_0091;
				case 3:
					zoneArenaIpCharacterVtypeInfo2 = zoneArenaIpCharacterVtypeInfo3;
					obj2 = ((Cfg.Numeric.CCharacterNumeric)(other.numericCfg_)).Clone();
					goto IL_0091;
				case 2:
					{
						zoneArenaIpCharacterVtypeInfo.numericCfg_ = (Cfg.Numeric.CCharacterNumeric)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0091:
					obj = obj2;
					zoneArenaIpCharacterVtypeInfo = zoneArenaIpCharacterVtypeInfo2;
					num = 2;
					continue;
				}
				this..ctor();
				vtypeId_ = other.vtypeId_;
				selectStyleId_ = other.selectStyleId_;
				styleList_ = ((RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo>)(other.styleList_)).Clone();
				if (other.numericCfg_ == null)
				{
					zoneArenaIpCharacterVtypeInfo3 = this;
					num = 1;
				}
				else
				{
					zoneArenaIpCharacterVtypeInfo3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaIpCharacterVtypeInfo Clone()
		{
			return new ZoneArenaIpCharacterVtypeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaIpCharacterVtypeInfo)(this)).Equals((ZoneArenaIpCharacterVtypeInfo)(other as ZoneArenaIpCharacterVtypeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaIpCharacterVtypeInfo other)
		{
			int num = ((other != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo>)(styleList_)).Equals((RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo>)(other.styleList_)) ? 2 : 4);
					break;
				case 2:
					num = ((!object.Equals(((ZoneArenaIpCharacterVtypeInfo)(this)).NumericCfg, ((ZoneArenaIpCharacterVtypeInfo)(other)).NumericCfg)) ? 7 : 9);
					break;
				case 11:
					num = ((((ZoneArenaIpCharacterVtypeInfo)(this)).VtypeId == ((ZoneArenaIpCharacterVtypeInfo)(other)).VtypeId) ? 0 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneArenaIpCharacterVtypeInfo)(this)).SelectStyleId == ((ZoneArenaIpCharacterVtypeInfo)(other)).SelectStyleId) ? 5 : 8);
					break;
				case 6:
					num = ((other == this) ? 10 : 11);
					break;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= ((ZoneArenaIpCharacterVtypeInfo)(this)).NumericCfg.GetHashCode();
					goto IL_00b5;
				case 2:
					num2 = ExprUtility.Xor((num2), (styleList_.GetHashCode()));
					if (numericCfg_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00b5;
				default:
					num2 = 1;
					if (((ZoneArenaIpCharacterVtypeInfo)(this)).VtypeId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00aa;
				case 3:
					num2 ^= ((ZoneArenaIpCharacterVtypeInfo)(this)).VtypeId.GetHashCode();
					goto IL_00aa;
				case 5:
					if (((ZoneArenaIpCharacterVtypeInfo)(this)).SelectStyleId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0087;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= ((ZoneArenaIpCharacterVtypeInfo)(this)).SelectStyleId.GetHashCode();
						goto IL_0087;
					}
					IL_00b5:
					num = 0;
					continue;
					IL_0087:
					num = 2;
					continue;
					IL_00aa:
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
						goto __obf_state_404_default;
			__obf_state_404_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaIpCharacterVtypeInfo)(this)).NumericCfg));
				goto IL_009e;
			__obf_state_404_2:
				if (_unknownFields != null)
				{
					goto __obf_state_404_0;
				}
				return;
			__obf_state_404_default:
				if (((ZoneArenaIpCharacterVtypeInfo)(this)).VtypeId != 0)
				{
					goto __obf_state_404_3;
				}
				goto IL_0144;
			__obf_state_404_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_404_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaIpCharacterVtypeInfo)(this)).SelectStyleId));
				goto IL_002e;
			__obf_state_404_5:
				if (((ZoneArenaIpCharacterVtypeInfo)(this)).SelectStyleId != 0)
				{
					goto __obf_state_404_1;
				}
				goto IL_002e;
			__obf_state_404_4:
				((RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo>)(styleList_)).WriteTo(ref output, (FieldCodec<ZoneArenaIpCharacterVtypeStyleInfo>)(_repeated_styleList_codec));
				if (numericCfg_ != null)
				{
					goto __obf_state_404_7;
				}
				goto IL_009e;
			__obf_state_404_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaIpCharacterVtypeInfo)(this)).VtypeId));
					goto IL_0144;
				}
			IL_009e:
				goto __obf_state_404_2;
			IL_002e:
				goto __obf_state_404_4;
			IL_0144:
				goto __obf_state_404_5;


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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ZoneArenaIpCharacterVtypeInfo)(this)).SelectStyleId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0163;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaIpCharacterVtypeInfo)(this)).NumericCfg))));
					goto IL_00b5;
				case 5:
					num2 += ((RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo>)(styleList_)).CalculateSize((FieldCodec<ZoneArenaIpCharacterVtypeStyleInfo>)(_repeated_styleList_codec));
					if (numericCfg_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b5;
				default:
					num2 = 0;
					if (((ZoneArenaIpCharacterVtypeInfo)(this)).VtypeId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0158;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaIpCharacterVtypeInfo)(this)).SelectStyleId));
					goto IL_0163;
				case 7:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaIpCharacterVtypeInfo)(this)).VtypeId))));
						goto IL_0158;
					}
					IL_0158:
					num = 2;
					continue;
					IL_00b5:
					num = 0;
					continue;
					IL_0163:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaIpCharacterVtypeInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_405_default;
			__obf_state_405_0:
				((ZoneArenaIpCharacterVtypeInfo)(this)).VtypeId = (((ZoneArenaIpCharacterVtypeInfo)(other)).VtypeId);
				goto IL_007c;
			__obf_state_405_2:
				((ZoneArenaIpCharacterVtypeInfo)(this)).NumericCfg = (Cfg.Numeric.CCharacterNumeric)(new Cfg.Numeric.CCharacterNumeric());
				goto IL_0074;
			__obf_state_405_8:
				((RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo>)(styleList_)).Add((IEnumerable<ZoneArenaIpCharacterVtypeStyleInfo>)(other.styleList_));
				if (other.numericCfg_ != null)
				{
					goto __obf_state_405_1;
				}
				goto IL_00f9;
			__obf_state_405_7:
				((Cfg.Numeric.CCharacterNumeric)(((ZoneArenaIpCharacterVtypeInfo)(this)).NumericCfg)).MergeFrom((Cfg.Numeric.CCharacterNumeric)(((ZoneArenaIpCharacterVtypeInfo)(other)).NumericCfg));
				goto IL_00f9;
			__obf_state_405_5:
				((ZoneArenaIpCharacterVtypeInfo)(this)).SelectStyleId = (((ZoneArenaIpCharacterVtypeInfo)(other)).SelectStyleId);
				goto IL_00cb;
			__obf_state_405_3:
				if (((ZoneArenaIpCharacterVtypeInfo)(other)).SelectStyleId != 0)
				{
					goto __obf_state_405_5;
				}
				goto IL_00cb;
			__obf_state_405_1:
				if (numericCfg_ == null)
				{
					goto __obf_state_405_2;
				}
				goto IL_0074;
			__obf_state_405_default:
				if (((ZoneArenaIpCharacterVtypeInfo)(other)).VtypeId != 0)
				{
					goto __obf_state_405_0;
				}
				goto IL_007c;
			__obf_state_405_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0074:
				goto __obf_state_405_7;
			IL_00cb:
				goto __obf_state_405_8;
			IL_007c:
				goto __obf_state_405_3;
			IL_00f9:
				goto __obf_state_405_4;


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
						num = ((num2 == (uint)90) ? 2 : 5);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 11:
						num = ((num2 == (uint)8) ? 7 : 12);
						continue;
					case 7:
						((ZoneArenaIpCharacterVtypeInfo)(this)).VtypeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<ZoneArenaIpCharacterVtypeStyleInfo>)(styleList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneArenaIpCharacterVtypeStyleInfo>)(_repeated_styleList_codec));
						break;
					case 12:
						if (num2 != (uint)16)
						{
							goto IL_00e6;
						}
						num = 4;
						continue;
					case 9:
						((ZoneArenaIpCharacterVtypeInfo)(this)).NumericCfg = (Cfg.Numeric.CCharacterNumeric)(new Cfg.Numeric.CCharacterNumeric());
						goto IL_01c2;
					case 5:
						if (num2 != (uint)98)
						{
							goto IL_00e6;
						}
						num = 10;
						continue;
					case 4:
						((ZoneArenaIpCharacterVtypeInfo)(this)).SelectStyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (numericCfg_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_01c2;
					default:
						num = ((num2 <= (uint)16) ? 11 : 0);
						continue;
					case 8:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaIpCharacterVtypeInfo)(this)).NumericCfg));
							break;
						}
						IL_01c2:
						num = 8;
						continue;
						IL_00e6:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
