namespace Vcm.Protocol
{
	public sealed class ZoneCultivateTrainInfo : IMessage<ZoneCultivateTrainInfo>, IMessage, IEquatable<ZoneCultivateTrainInfo>, IDeepCloneable<ZoneCultivateTrainInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateTrainInfo> _parser = new MessageParser<ZoneCultivateTrainInfo>(() => new ZoneCultivateTrainInfo());

		private UnknownFieldSet _unknownFields;

		public const int TrainIdFieldNumber = 1;

		private int trainId_;

		public const int OriginTypeFieldNumber = 2;

		private int originType_;

		public const int TrainCfgFieldNumber = 21;

		private CCultivationTraining trainCfg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateTrainInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateTrainInfo.Descriptor;

		[DebuggerNonUserCode]
		public int TrainId
		{
			get
			{
				return trainId_;
			}
			set
			{
				trainId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OriginType
		{
			get
			{
				return originType_;
			}
			set
			{
				originType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationTraining TrainCfg
		{
			get
			{
				return trainCfg_;
			}
			set
			{
				trainCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTrainInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTrainInfo(ZoneCultivateTrainInfo other)
		{
			int num = 1;
			ZoneCultivateTrainInfo zoneCultivateTrainInfo3 = default;
			ZoneCultivateTrainInfo zoneCultivateTrainInfo = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateTrainInfo zoneCultivateTrainInfo2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCultivateTrainInfo2 = zoneCultivateTrainInfo3;
					obj2 = null;
					goto IL_0078;
				case 2:
					zoneCultivateTrainInfo2 = zoneCultivateTrainInfo3;
					obj2 = ((CCultivationTraining)(other.trainCfg_)).Clone();
					goto IL_0078;
				case 3:
					{
						zoneCultivateTrainInfo.trainCfg_ = (CCultivationTraining)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0078:
					obj = obj2;
					zoneCultivateTrainInfo = zoneCultivateTrainInfo2;
					num = 3;
					continue;
				}
				this..ctor();
				trainId_ = other.trainId_;
				originType_ = other.originType_;
				if (other.trainCfg_ == null)
				{
					zoneCultivateTrainInfo3 = this;
					num = 0;
				}
				else
				{
					zoneCultivateTrainInfo3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTrainInfo Clone()
		{
			return new ZoneCultivateTrainInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateTrainInfo)(this)).Equals((ZoneCultivateTrainInfo)(other as ZoneCultivateTrainInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateTrainInfo other)
		{
			int num = ((other == null) ? 0 : 9);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((ZoneCultivateTrainInfo)(this)).TrainId == ((ZoneCultivateTrainInfo)(other)).TrainId) ? 1 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					num = ((other == this) ? 3 : 7);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneCultivateTrainInfo)(this)).OriginType == ((ZoneCultivateTrainInfo)(other)).OriginType) ? 2 : 8);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((!object.Equals(((ZoneCultivateTrainInfo)(this)).TrainCfg, ((ZoneCultivateTrainInfo)(other)).TrainCfg)) ? 6 : 4);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateTrainInfo)(this)).OriginType.GetHashCode()));
					goto IL_010e;
				case 1:
					num2 ^= ((ZoneCultivateTrainInfo)(this)).TrainId.GetHashCode();
					goto IL_006a;
				default:
					num2 = 1;
					if (((ZoneCultivateTrainInfo)(this)).TrainId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006a;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					if (trainCfg_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0062;
				case 2:
					num2 ^= ((ZoneCultivateTrainInfo)(this)).TrainCfg.GetHashCode();
					goto IL_0062;
				case 0:
					if (((ZoneCultivateTrainInfo)(this)).OriginType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_010e;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_006a:
					num = 0;
					continue;
					IL_0062:
					num = 6;
					continue;
					IL_010e:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTrainInfo)(this)).OriginType));
					break;
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 6:
					if (((ZoneCultivateTrainInfo)(this)).OriginType != 0)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateTrainInfo)(this)).TrainCfg));
					goto IL_00ed;
				default:
					if (((ZoneCultivateTrainInfo)(this)).TrainId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_014b;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTrainInfo)(this)).TrainId));
					goto IL_014b;
				case 3:
					{
						if (trainCfg_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_00ed;
					}
					IL_014b:
					num = 6;
					continue;
					IL_00ed:
					num = 5;
					continue;
				}
				num = 3;
			}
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
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateTrainInfo)(this)).OriginType))));
					goto IL_009c;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateTrainInfo)(this)).TrainId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0091;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateTrainInfo)(this)).TrainId));
					goto IL_0091;
				case 0:
					if (((ZoneCultivateTrainInfo)(this)).OriginType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_009c;
				case 2:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateTrainInfo)(this)).TrainCfg))));
					goto IL_015e;
				case 5:
					{
						if (trainCfg_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_015e;
					}
					IL_009c:
					num = 5;
					continue;
					IL_015e:
					num = 3;
					continue;
					IL_0091:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateTrainInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_622_default;
			__obf_state_622_7:
				((ZoneCultivateTrainInfo)(this)).TrainCfg = (CCultivationTraining)(new CCultivationTraining());
				goto IL_0110;
			__obf_state_622_8:
				if (((ZoneCultivateTrainInfo)(other)).OriginType != 0)
				{
					goto __obf_state_622_3;
				}
				goto IL_0128;
			__obf_state_622_0:
				((CCultivationTraining)(((ZoneCultivateTrainInfo)(this)).TrainCfg)).MergeFrom((CCultivationTraining)(((ZoneCultivateTrainInfo)(other)).TrainCfg));
				goto IL_013d;
			__obf_state_622_3:
				((ZoneCultivateTrainInfo)(this)).OriginType = (((ZoneCultivateTrainInfo)(other)).OriginType);
				goto IL_0128;
			__obf_state_622_1:
				((ZoneCultivateTrainInfo)(this)).TrainId = (((ZoneCultivateTrainInfo)(other)).TrainId);
				goto IL_009f;
			__obf_state_622_default:
				if (((ZoneCultivateTrainInfo)(other)).TrainId != 0)
				{
					goto __obf_state_622_1;
				}
				goto IL_009f;
			__obf_state_622_2:
				if (other.trainCfg_ != null)
				{
					goto __obf_state_622_4;
				}
				goto IL_013d;
			__obf_state_622_4:
				if (trainCfg_ == null)
				{
					goto __obf_state_622_7;
				}
				goto IL_0110;
			__obf_state_622_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0110:
				goto __obf_state_622_0;
			IL_0128:
				goto __obf_state_622_2;
			IL_009f:
				goto __obf_state_622_8;
			IL_013d:
				goto __obf_state_622_5;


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
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 1:
						num = ((num2 == (uint)16) ? 9 : 7);
						continue;
					case 9:
						((ZoneCultivateTrainInfo)(this)).OriginType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)170) ? 2 : 6);
						continue;
					case 6:
						if (trainCfg_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00d8;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateTrainInfo)(this)).TrainCfg));
						break;
					case 5:
						((ZoneCultivateTrainInfo)(this)).TrainCfg = (CCultivationTraining)(new CCultivationTraining());
						goto IL_00d8;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						{
							((ZoneCultivateTrainInfo)(this)).TrainId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00d8:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
